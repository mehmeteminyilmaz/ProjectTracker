using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using ProjectTracker.Business.DTOs.AI;
using ProjectTracker.Business.Interfaces;

namespace ProjectTracker.Business.Services
{
    /// <summary>
    /// Google Gemini ücretsiz katman (Free Tier) kota sınırlarına uyumlu yapay zeka servisi.
    /// Özellikler:
    /// - Dakikalık istek sınırı (sliding window)
    /// - İstekler arası minimum bekleme süresi (cooldown)
    /// - Tekrarlayan istekler için bellek içi önbellek (cache)
    /// - HTTP 429 / kota aşımı ve ağ hatalarında anlaşılır Türkçe yanıtlar
    /// </summary>
    public class GeminiAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly object _quotaLock = new();
        private readonly Queue<DateTime> _requestTimestamps = new();
        private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();

        private string _apiKey;
        private string _model;
        private readonly int _maxRequestsPerMinute;
        private readonly int _cooldownSeconds;
        private readonly int _cacheMinutes;
        private readonly int _maxOutputTokens;
        private DateTime _lastRequestTime = DateTime.MinValue;

        private sealed class CacheEntry
        {
            public string Content { get; set; } = string.Empty;
            public DateTime ExpiresAt { get; set; }
        }

        public GeminiAIService(IConfiguration configuration)
            : this(configuration, new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
        {
        }

        public GeminiAIService(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;
            _apiKey = (configuration["AI:ApiKey"] ?? string.Empty).Trim();
            _model = string.IsNullOrWhiteSpace(configuration["AI:Model"])
                ? "gemini-3.5-flash-lite"
                : configuration["AI:Model"]!.Trim();

            _maxRequestsPerMinute = ParsePositiveInt(configuration["AI:MaxRequestsPerMinute"], 10);
            _cooldownSeconds = ParsePositiveInt(configuration["AI:CooldownSeconds"], 3);
            _cacheMinutes = ParsePositiveInt(configuration["AI:CacheMinutes"], 10);
            _maxOutputTokens = ParsePositiveInt(configuration["AI:MaxOutputTokens"], 650);
        }

        public async Task<AIResponseDto> AskAsync(string question, string projectContext)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return CreateError("Lütfen bir soru yazın.");
            }

            var prompt =
                "Sen Project Tracker masaüstü uygulaması içinde çalışan kısa ve net Türkçe yanıt veren bir proje yönetimi asistanısın. " +
                "Ücretsiz API kotasını korumak için yanıtını özlü ve maddeler halinde tut.\n\n" +
                $"Mevcut Proje Özeti:\n{projectContext}\n\n" +
                $"Kullanıcı Sorusu: {question.Trim()}";

            return await SendPromptAsync(prompt);
        }

        public async Task<AIResponseDto> AnalyzeRisksAsync(string riskSummaryData)
        {
            if (string.IsNullOrWhiteSpace(riskSummaryData))
            {
                return CreateError("Analiz edilecek proje verisi bulunamadı.");
            }

            var prompt =
                "Aşağıdaki proje ve görev verilerini analiz et. Türkçe olarak kısa bir risk raporu oluştur:\n" +
                "1) En riskli 1-3 alan\n" +
                "2) Olası gecikme nedenleri\n" +
                "3) Hemen uygulanabilecek 3 somut aksiyon\n\n" +
                $"Veriler:\n{riskSummaryData}";

            return await SendPromptAsync(prompt);
        }

        public async Task<AIResponseDto> SuggestTasksAsync(string projectName, string projectDescription)
        {
            if (string.IsNullOrWhiteSpace(projectName))
            {
                return CreateError("Görev önerisi almak için proje adı girin.");
            }

            var prompt =
                "Aşağıdaki proje için Türkçe olarak 5-7 arası uygulanabilir alt görev öner. " +
                "Her satırda şu biçimi kullan: '- [Öncelik: Düşük/Orta/Yüksek/Kritik] Görev Adı (Tahmini: X saat)'. " +
                "Ekstra uzun açıklama yazma.\n\n" +
                $"Proje Adı: {projectName.Trim()}\n" +
                $"Açıklama: {projectDescription?.Trim() ?? "Belirtilmedi"}";

            return await SendPromptAsync(prompt);
        }

        public AIQuotaStatusDto GetQuotaStatus()
        {
            lock (_quotaLock)
            {
                PruneOldTimestamps(DateTime.UtcNow);
                var elapsed = (DateTime.UtcNow - _lastRequestTime).TotalSeconds;
                var cooldownLeft = _lastRequestTime == DateTime.MinValue
                    ? 0
                    : Math.Max(0, (int)Math.Ceiling(_cooldownSeconds - elapsed));

                return new AIQuotaStatusDto
                {
                    IsConfigured = !string.IsNullOrWhiteSpace(_apiKey),
                    Model = _model,
                    UsedRequestsThisMinute = _requestTimestamps.Count,
                    MaxRequestsPerMinute = _maxRequestsPerMinute,
                    CooldownSecondsRemaining = cooldownLeft,
                    CacheEntryCount = _cache.Count
                };
            }
        }

        public async Task<List<string>> GetAvailableModelsAsync()
        {
            string currentApiKey;
            lock (_quotaLock)
            {
                currentApiKey = _apiKey;
            }

            if (string.IsNullOrWhiteSpace(currentApiKey))
            {
                return new List<string>();
            }

            try
            {
                var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models?key={Uri.EscapeDataString(currentApiKey)}";
                using var response = await _httpClient.GetAsync(endpoint);
                if (!response.IsSuccessStatusCode)
                {
                    return new List<string>();
                }

                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("models", out var modelsElement))
                {
                    return new List<string>();
                }

                var excludedTokens = new[] { "embedding", "imagen", "veo", "tts", "audio", "aqa", "robotics", "computer-use" };
                var result = new List<string>();

                foreach (var modelObj in modelsElement.EnumerateArray())
                {
                    if (!modelObj.TryGetProperty("name", out var nameProp)) continue;
                    var rawName = nameProp.GetString() ?? string.Empty;
                    if (!rawName.StartsWith("models/gemini-", StringComparison.OrdinalIgnoreCase)) continue;

                    if (modelObj.TryGetProperty("supportedGenerationMethods", out var methodsProp))
                    {
                        var supportsGenerate = methodsProp.EnumerateArray()
                            .Any(m => string.Equals(m.GetString(), "generateContent", StringComparison.OrdinalIgnoreCase));
                        if (!supportsGenerate) continue;
                    }

                    var shortName = rawName["models/".Length..];
                    if (excludedTokens.Any(tok => shortName.Contains(tok, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    result.Add(shortName);
                }

                // Flash-Lite ve Flash modellerini (ücretsiz katman için en uygun olanlar) üst sıraya al
                return result
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(m => m.Contains("flash-lite", StringComparison.OrdinalIgnoreCase) ? 0
                                : m.Contains("flash", StringComparison.OrdinalIgnoreCase) ? 1 : 2)
                    .ThenByDescending(m => m, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public void ClearCache()
        {
            _cache.Clear();
        }

        public void UpdateSettings(string apiKey, string model)
        {
            lock (_quotaLock)
            {
                _apiKey = (apiKey ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(model))
                {
                    _model = model.Trim();
                }
            }
        }

        private async Task<AIResponseDto> SendPromptAsync(string prompt)
        {
            var cacheKey = ComputeHash($"{_model}:{prompt}");
            if (_cache.TryGetValue(cacheKey, out var cached) && cached.ExpiresAt > DateTime.UtcNow)
            {
                var status = GetQuotaStatus();
                return new AIResponseDto
                {
                    Success = true,
                    Content = cached.Content,
                    FromCache = true,
                    RemainingRequestsThisMinute = status.RemainingRequestsThisMinute,
                    MaxRequestsPerMinute = status.MaxRequestsPerMinute
                };
            }

            string currentApiKey;
            string currentModel;
            lock (_quotaLock)
            {
                currentApiKey = _apiKey;
                currentModel = _model;

                if (string.IsNullOrWhiteSpace(currentApiKey))
                {
                    return CreateError(
                        "Gemini API anahtarı henüz girilmedi.\n" +
                        "Ücretsiz anahtar almak için: https://aistudio.google.com/apikey\n" +
                        "Ardından sol alttaki Ayarlar ekranından 'Gemini API Anahtarı' alanına yapıştırıp kaydedin.");
                }

                var now = DateTime.UtcNow;
                PruneOldTimestamps(now);

                if (_lastRequestTime != DateTime.MinValue)
                {
                    var elapsed = (now - _lastRequestTime).TotalSeconds;
                    if (elapsed < _cooldownSeconds)
                    {
                        var wait = (int)Math.Ceiling(_cooldownSeconds - elapsed);
                        return CreateError($"Kota koruması aktif: Lütfen yeni istek göndermeden önce {wait} saniye bekleyin.", isRateLimited: true);
                    }
                }

                if (_requestTimestamps.Count >= _maxRequestsPerMinute)
                {
                    return CreateError(
                        $"Dakikalık ücretsiz kota sınırına ({_maxRequestsPerMinute} istek/dk) ulaşıldı. " +
                        "Lütfen 1 dakika bekleyip tekrar deneyin.",
                        isRateLimited: true);
                }

                _requestTimestamps.Enqueue(now);
                _lastRequestTime = now;
            }

            try
            {
                var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{currentModel}:generateContent?key={Uri.EscapeDataString(currentApiKey)}";

                var payload = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[] { new { text = prompt } }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.4,
                        maxOutputTokens = _maxOutputTokens
                    }
                };

                var json = JsonSerializer.Serialize(payload);
                using var requestContent = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = await _httpClient.PostAsync(endpoint, requestContent);
                var body = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    return CreateError(
                        "Google Gemini ücretsiz API kotası geçici olarak doldu (HTTP 429). " +
                        "Birkaç saniye veya dakika sonra tekrar deneyin.",
                        isRateLimited: true);
                }

                if (response.StatusCode == HttpStatusCode.BadRequest ||
                    response.StatusCode == HttpStatusCode.Unauthorized ||
                    response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return CreateError(
                        "Gemini API anahtarı geçersiz veya seçilen model kullanılamıyor. " +
                        "Lütfen Ayarlar ekranından API anahtarınızı ve model adını kontrol edin.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    return CreateError($"Gemini API hatası (HTTP {(int)response.StatusCode}). Lütfen daha sonra tekrar deneyin.");
                }

                var text = ExtractResponseText(body);
                if (string.IsNullOrWhiteSpace(text))
                {
                    return CreateError("Gemini boş bir yanıt döndürdü. Lütfen sorunuzu biraz daha açık yazıp tekrar deneyin.");
                }

                _cache[cacheKey] = new CacheEntry
                {
                    Content = text,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(_cacheMinutes)
                };

                var status = GetQuotaStatus();
                return new AIResponseDto
                {
                    Success = true,
                    Content = text,
                    FromCache = false,
                    RemainingRequestsThisMinute = status.RemainingRequestsThisMinute,
                    MaxRequestsPerMinute = status.MaxRequestsPerMinute
                };
            }
            catch (TaskCanceledException)
            {
                return CreateError("İstek zaman aşımına uğradı. İnternet bağlantınızı kontrol edip tekrar deneyin.");
            }
            catch (HttpRequestException)
            {
                return CreateError("Gemini API sunucusuna bağlanılamadı. İnternet bağlantınızı kontrol edin.");
            }
            catch (Exception ex)
            {
                return CreateError($"Yapay zeka isteği sırasında hata oluştu: {ex.Message}");
            }
        }

        private void PruneOldTimestamps(DateTime now)
        {
            var cutoff = now.AddMinutes(-1);
            while (_requestTimestamps.Count > 0 && _requestTimestamps.Peek() < cutoff)
            {
                _requestTimestamps.Dequeue();
            }
        }

        private AIResponseDto CreateError(string message, bool isRateLimited = false)
        {
            var status = GetQuotaStatus();
            return new AIResponseDto
            {
                Success = false,
                ErrorMessage = message,
                IsRateLimited = isRateLimited,
                RemainingRequestsThisMinute = status.RemainingRequestsThisMinute,
                MaxRequestsPerMinute = status.MaxRequestsPerMinute
            };
        }

        private static string ExtractResponseText(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) ||
                candidates.GetArrayLength() == 0)
            {
                return string.Empty;
            }

            var first = candidates[0];
            if (!first.TryGetProperty("content", out var content) ||
                !content.TryGetProperty("parts", out var parts) ||
                parts.GetArrayLength() == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder();
            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var t))
                {
                    sb.Append(t.GetString());
                }
            }

            return sb.ToString().Trim();
        }

        private static string ComputeHash(string input)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        private static int ParsePositiveInt(string? value, int fallback)
        {
            return int.TryParse(value, out var parsed) && parsed > 0 ? parsed : fallback;
        }
    }
}
