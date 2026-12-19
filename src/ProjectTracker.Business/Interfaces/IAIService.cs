using ProjectTracker.Business.DTOs.AI;

namespace ProjectTracker.Business.Interfaces
{
    /// <summary>
    /// Kota korumalı yapay zeka asistan servisi arayüzü (Gemini Free Tier uyumlu)
    /// </summary>
    public interface IAIService
    {
        /// <summary>
        /// Mevcut proje bağlamıyla serbest Türkçe soru-cevap
        /// </summary>
        Task<AIResponseDto> AskAsync(string question, string projectContext);

        /// <summary>
        /// Proje ve görev verilerini analiz ederek Türkçe risk raporu ve öneri üretir
        /// </summary>
        Task<AIResponseDto> AnalyzeRisksAsync(string riskSummaryData);

        /// <summary>
        /// Verilen proje fikrinden alt görevler, öncelikler ve tahmini süre önerisi üretir
        /// </summary>
        Task<AIResponseDto> SuggestTasksAsync(string projectName, string projectDescription);

        /// <summary>
        /// Anlık kota, bekleme süresi ve önbellek durumunu döndürür
        /// </summary>
        AIQuotaStatusDto GetQuotaStatus();

        /// <summary>
        /// Kullanıcının API anahtarı ile erişilebilen güncel Gemini modellerini listeler
        /// </summary>
        Task<List<string>> GetAvailableModelsAsync();

        /// <summary>
        /// Önbelleği temizler
        /// </summary>
        void ClearCache();

        /// <summary>
        /// Çalışma zamanında API anahtarı veya model adını günceller
        /// </summary>
        void UpdateSettings(string apiKey, string model);
    }
}
