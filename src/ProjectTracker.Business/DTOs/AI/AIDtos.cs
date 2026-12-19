namespace ProjectTracker.Business.DTOs.AI
{
    /// <summary>
    /// AI servisinden dönen genel yanıt modeli
    /// </summary>
    public class AIResponseDto
    {
        public bool Success { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public bool FromCache { get; set; }
        public bool IsRateLimited { get; set; }
        public int RemainingRequestsThisMinute { get; set; }
        public int MaxRequestsPerMinute { get; set; }
    }

    /// <summary>
    /// Anlık ücretsiz Gemini API kota durumu
    /// </summary>
    public class AIQuotaStatusDto
    {
        public bool IsConfigured { get; set; }
        public string Model { get; set; } = "gemini-3.5-flash-lite";
        public int UsedRequestsThisMinute { get; set; }
        public int MaxRequestsPerMinute { get; set; } = 10;
        public int RemainingRequestsThisMinute => Math.Max(0, MaxRequestsPerMinute - UsedRequestsThisMinute);
        public int CooldownSecondsRemaining { get; set; }
        public int CacheEntryCount { get; set; }
    }
}
