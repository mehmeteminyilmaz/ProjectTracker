using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using ProjectTracker.Business.Services;
using Xunit;

namespace ProjectTracker.Tests.Services
{
    public class GeminiAIServiceTests
    {
        private sealed class FakeHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;
            public int CallCount { get; private set; }

            public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                CallCount++;
                return Task.FromResult(_handler(request));
            }
        }

        private static IConfiguration BuildConfig(string apiKey = "test-key", string maxPerMin = "10", string cooldown = "0", string cacheMin = "10")
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AI:ApiKey"] = apiKey,
                    ["AI:Model"] = "gemini-2.0-flash",
                    ["AI:MaxRequestsPerMinute"] = maxPerMin,
                    ["AI:CooldownSeconds"] = cooldown,
                    ["AI:CacheMinutes"] = cacheMin
                })
                .Build();
        }

        private static HttpResponseMessage CreateGeminiSuccessResponse(string text)
        {
            var json = $"{{\"candidates\":[{{\"content\":{{\"parts\":[{{\"text\":\"{text}\"}}]}}}}]}}";
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }

        [Fact]
        public async Task AskAsync_WithoutApiKey_ShouldReturnFriendlyTurkishError()
        {
            var service = new GeminiAIService(BuildConfig(apiKey: ""));
            var result = await service.AskAsync("Merhaba?", "Proje özeti");

            result.Success.Should().BeFalse();
            result.ErrorMessage.Should().Contain("Gemini API anahtarı");
        }

        [Fact]
        public async Task AskAsync_WithValidResponse_ShouldCacheRepeatedQuestion()
        {
            var handler = new FakeHttpMessageHandler(_ => CreateGeminiSuccessResponse("Öncelikli görevler belirlendi."));
            var service = new GeminiAIService(BuildConfig(cooldown: "0"), new HttpClient(handler));

            var first = await service.AskAsync("Hangi görevler öncelikli?", "Proje A");
            var second = await service.AskAsync("Hangi görevler öncelikli?", "Proje A");

            first.Success.Should().BeTrue();
            first.FromCache.Should().BeFalse();
            second.Success.Should().BeTrue();
            second.FromCache.Should().BeTrue();
            handler.CallCount.Should().Be(1);
        }

        [Fact]
        public async Task AnalyzeRisksAsync_WhenQuotaExceeded429_ShouldReturnRateLimitedMessage()
        {
            var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests));
            var service = new GeminiAIService(BuildConfig(cooldown: "0"), new HttpClient(handler));

            var result = await service.AnalyzeRisksAsync("Proje: Test, Risk: Yüksek");

            result.Success.Should().BeFalse();
            result.IsRateLimited.Should().BeTrue();
            result.ErrorMessage.Should().Contain("429");
        }

        [Fact]
        public async Task SuggestTasksAsync_WhenMinuteLimitReached_ShouldBlockExtraRequest()
        {
            var handler = new FakeHttpMessageHandler(_ => CreateGeminiSuccessResponse("- [Yüksek] Görev 1 (Tahmini: 2 saat)"));
            var service = new GeminiAIService(BuildConfig(maxPerMin: "1", cooldown: "0"), new HttpClient(handler));

            var first = await service.SuggestTasksAsync("Proje 1", "Açıklama 1");
            var second = await service.SuggestTasksAsync("Proje 2", "Açıklama 2");

            first.Success.Should().BeTrue();
            second.Success.Should().BeFalse();
            second.IsRateLimited.Should().BeTrue();
            handler.CallCount.Should().Be(1);
        }

        [Fact]
        public async Task GetAvailableModelsAsync_ShouldFilterAndPrioritizeFlashLiteModels()
        {
            var json = @"{
              ""models"": [
                { ""name"": ""models/gemini-embedding-001"", ""supportedGenerationMethods"": [""embedContent""] },
                { ""name"": ""models/gemini-3.6-flash"", ""supportedGenerationMethods"": [""generateContent""] },
                { ""name"": ""models/gemini-3.5-flash-lite"", ""supportedGenerationMethods"": [""generateContent""] },
                { ""name"": ""models/gemini-3.5-pro"", ""supportedGenerationMethods"": [""generateContent""] }
              ]
            }";
            var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
            var service = new GeminiAIService(BuildConfig(), new HttpClient(handler));

            var models = await service.GetAvailableModelsAsync();

            models.Should().HaveCount(3);
            models[0].Should().Be("gemini-3.5-flash-lite");
            models[1].Should().Be("gemini-3.6-flash");
            models[2].Should().Be("gemini-3.5-pro");
        }

        [Fact]
        public async Task UpdateSettings_ShouldUpdateConfiguredStatusAndModel()
        {
            var service = new GeminiAIService(BuildConfig(apiKey: ""));
            service.GetQuotaStatus().IsConfigured.Should().BeFalse();

            service.UpdateSettings("new-key", "gemini-1.5-flash");
            var status = service.GetQuotaStatus();
            status.IsConfigured.Should().BeTrue();
            status.Model.Should().Be("gemini-1.5-flash");

            await Task.CompletedTask;
        }
    }
}
