namespace ProjectTracker.UI.Helpers
{
    /// <summary>
    /// Veritabanı enum ve durum değerlerini kullanıcı dostu Türkçe etiketlere dönüştürür.
    /// </summary>
    public static class TurkishTextHelper
    {
        public static string TranslateStatus(string? status) => status?.Trim() switch
        {
            "Planned" => "Planlandı",
            "Active" => "Aktif",
            "OnHold" => "Beklemede",
            "Completed" => "Tamamlandı",
            "Cancelled" => "İptal Edildi",
            "Pending" => "Bekliyor",
            "ToDo" => "Yapılacak",
            "InProgress" => "Devam Ediyor",
            "Done" => "Tamamlandı",
            "Blocked" => "Engellendi",
            "Accepted" => "Kabul Edildi",
            "Declined" => "Reddedildi",
            "Rejected" => "Reddedildi",
            "Expired" => "Süresi Doldu",
            _ => status ?? "-"
        };

        public static string TranslatePriority(string? priority) => priority?.Trim() switch
        {
            "Low" => "Düşük",
            "Medium" => "Orta",
            "High" => "Yüksek",
            "Critical" => "Kritik",
            _ => priority ?? "-"
        };

        public static string TranslateRole(string? role) => role?.Trim() switch
        {
            "Admin" => "Yönetici",
            "ProjectManager" => "Proje Yöneticisi",
            "Developer" => "Geliştirici",
            "Owner" => "Takım Sahibi",
            "Member" => "Üye",
            "Pending" => "Onay Bekliyor",
            _ => role ?? "-"
        };
    }
}
