# Project Tracker — Geliştirme, Eksiklik Giderme ve Yapay Zeka Entegrasyon Planı

**Tarih:** 24 Aralık 2026

**Geliştirici:** Mehmet Emin Yılmaz (`235541078`)  
**Depo:** `https://github.com/mehmeteminyilmaz/ProjectTracker.git`

---

## 1. Mevcut Durum Özeti

* `.NET 8.0`, `DevExpress WinForms v25.1.7` ve `SQL Server LocalDB` kurulumu tamamlandı.
* Proje **0 hata** ile derleniyor ve **177 / 177** birim testi başarıyla geçiyor.
* `AppDbContext.cs` ve `seed.sql` içerisindeki hatalı `admin123` BCrypt hash'i düzeltildi.
* `Program.cs` içerisindeki `appsettings.json` arama yolu `AppContext.BaseDirectory` olarak güncellendi.
* Tüm ekran başlıkları, butonlar, kolonlar, uyarı/onay pencereleri ve mesaj kutuları Türkçeleştirildi.

---

## 2. Yapay Zeka (AI) Entegrasyon Planı

Mevcut kod tabanında **gerçek bir yapay zeka / LLM entegrasyonu bulunmamaktadır**. Yalnızca kural tabanlı risk puanı ve metin benzerliği (Levenshtein) algoritmaları vardır.

### Önerilen Mimari

`ProjectTracker.Business` katmanına sağlayıcıdan bağımsız (provider-agnostic) bir servis eklenecektir:

```text
ProjectTracker.Business/
├── Interfaces/
│   └── IAIService.cs
├── Services/
│   ├── GeminiAIService.cs       (Önerilen: ücretsiz kota desteği)
│   └── OpenAIService.cs         (Alternatif sağlayıcı)
└── DTOs/AI/
    ├── AIProjectRiskDto.cs
    ├── AITaskSuggestionDto.cs
    └── AIChatMessageDto.cs
```

### Aşama Bazlı Plan

| Faz | Özellik | Açıklama | Öncelik |
|---|---|---|---|
| **AI-1** | Altyapı & Ayarlar | `IAIService` arayüzü, `appsettings.json` içinde `AI:Provider`, `AI:ApiKey`, `AI:Model` ayarları ve *Kullanıcı Ayarları* ekranından API anahtarı girişi | Yüksek |
| **AI-2** | Akıllı Görev Bölme | Proje adı/açıklaması girildiğinde otomatik **alt görevler, öncelik ve tahmini saat** önerisi üreten buton (`ProjectDetailControl`) | Yüksek |
| **AI-3** | Akıllı Risk Analizi & Öneri | Mevcut sayısal risk puanını geciken görevler, bütçe ve commit yoğunluğuyla birlikte LLM'e vererek **Türkçe risk raporu ve çözüm önerileri** üretme | Yüksek |
| **AI-4** | Commit Özeti & Akıllı Eşleştirme | GitHub commit mesajlarını doğal dilde özetleme ve Levenshtein skoruna ek olarak anlamsal görev eşleştirme | Orta |
| **AI-5** | Uygulama İçi AI Asistanı | Sol menüye **"AI Asistan"** paneli ekleyerek *"Hangi görevler gecikiyor?"*, *"Bu hafta ekip yükü nasıl?"* gibi soruları proje verileri üzerinden yanıtlama | Orta |
| **AI-6** | Birim Testleri | `IAIService` için mock'lu HTTP birim testleri ve hata/kota aşımı (rate-limit) senaryolarının doğrulanması | Orta |

---

## 3. Eksiklikler ve İyileştirme Planı

| Faz | Alan | Tespit Edilen Eksik / Sorun | Yapılacak İşlem | Öncelik |
|---|---|---|---|---|
| **FIX-1** | Tema / Kontrast | Üst bardaki kullanıcı butonu (`Admin User`), bildirim zili ve sol menü ikonları koyu tema üzerinde beyaz DevExpress buton stiliyle görünüyor | `SimpleButton` bileşenlerine `BorderStyles.NoBorder` + koyu arka plan/hover renkleri uygulanacak | Yüksek |
| **FIX-2** | Arama & Bildirimler | Üst arama çubuğu (`txtSearch`) işlevsiz; bildirim rozetinde sabit `"3"` yazıyor | Arama kutusu aktif ekranı filtreleyecek; bildirim rozeti gerçek bekleyen davet/görev sayısını gösterecek | Yüksek |
| **FIX-3** | Güvenlik & Paketler | `AutoMapper 12.0.1` güvenlik açığı uyarısı (`NU1903`), `iTextSharp 5.5.13.3` uyumluluk uyarısı (`NU1701`) ve `UserService.cs` içindeki geçici plain-text şifre karşılaştırma bloğu | `UserService.cs` plain-text fallback kaldırılacak; `AutoMapper` güncellenecek; PDF çıktısı için `QuestPDF` değerlendirilecek | Yüksek |
| **FIX-4** | Yarım Kalan (`TODO`) Kodlar | `InvitationService.cs:238` (davet e-posta bildirimi), `ProjectService.cs:214` (gelişmiş risk), `TeamService.cs:119, 299` (aktif takım tercihi) | Eksik metotlar tamamlanacak ve kullanıcı tercihleri veritabanında saklanacak | Orta |
| **FIX-5** | Başlangıç Verileri | İlk girişte *Son Aktiviteler* tablosu boş geliyor; `seed.sql` verileri otomatik yüklenmiyor | `appsettings.json` opsiyonuna bağlı örnek demo veri (takım, görev, aktivite logu) yükleyici eklenecek | Orta |
| **FIX-6** | Kalan İç Metinler | Veri tabanı durum/rol değerlerinin (`Active`, `Pending`, `InProgress`, `High`, `Critical`) arayüzde Türkçe etiketlerle gösterilmesi | Durum ve öncelik rozetleri için Türkçe görüntüleme dönüştürücüsü (`DisplayText`) eklenecek | Orta |
| **FIX-7** | Sürüm & Yayın | `v1.1.0` / `v1.2.0` tutarsızlıkları ve kurulum sihirbazı eksikliği | Sürüm numarası tek kaynaktan yönetilecek, Windows Setup/publish betiği hazırlanacak | Düşük |

---

## 4. Önerilen Uygulama Sırası

1. **FIX-1 & FIX-6:** Üst/sol menü kontrast düzeltmesi ve durum/öncelik etiketlerinin tamamen Türkçeleştirilmesi.
2. **FIX-2 & FIX-3:** Gerçek bildirim sayısı, çalışan arama çubuğu ve güvenlik temizliği.
3. **AI-1 & AI-2:** `IAIService` (Gemini API) kurulumu ve otomatik alt görev önerisi.
4. **AI-3 & AI-5:** Akıllı risk analizi raporu ve uygulama içi Türkçe AI Asistan ekranı.
5. **FIX-4, FIX-5 & AI-6:** Yarım kalan `TODO` maddeleri, demo veri ve birim testlerin güncellenmesi.
