# PROJECT TRACKER

**Kurumsal Proje Yönetim Sistemi**  
C# Windows Forms · DevExpress · Entity Framework Core 8.0 · ASP.NET Core Web API

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![DevExpress](https://img.shields.io/badge/DevExpress-25.1.7-FF7200?style=flat-square&logo=devexpress)](https://www.devexpress.com/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2019+-CC2927?style=flat-square&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/License-Apache_2.0-2563EB?style=flat-square)](LICENSE.txt)

---

## İçindekiler

- [Proje Özeti](#proje-özeti)
- [Canlı Demo & Linkler](#canlı-demo--linkler)
- [Özellikler](#özellikler)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Sistem Mimarisi](#sistem-mimarisi)
- [Teknoloji Stack](#teknoloji-stack)
- [Veritabanı Tasarımı](#veritabanı-tasarımı)
- [Proje Yapısı](#proje-yapısı)
- [Kurulum](#kurulum)
- [API Dokümantasyonu](#api-dokümantasyonu)
- [Kullanıcı Rolleri](#kullanıcı-rolleri)
- [Tasarım Kalıpları](#tasarım-kalıpları)
- [UI Tema Sistemi](#ui-tema-sistemi)
- [Sürüm Notları](#sürüm-notları)
- [Ek Dokümantasyon](#ek-dokümantasyon)
- [Geliştirici](#geliştirici)
- [Lisans](#lisans)

---

## Proje Özeti

**Project Tracker**, projelerin planlama, yürütme ve izleme süreçlerini tek bir merkezi yapı altında toplayan, akademik ve kurumsal gereksinimleri karşılayan bütünleşik bir yazılım çözümüdür.

### Temel Hedefler

- Projelerin merkezi yönetimi ve takibi
- Görevlerin hiyerarşik organizasyonu (ana görev - alt görev)
- Takım işbirliği ve üye yönetimi
- Veri odaklı karar destek mekanizmaları
- Rol tabanlı yetkilendirme sistemi
- GitHub entegrasyonu ile geliştirici performans analizi

### Akademik Gereksinimler

Bu proje **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiştir:

- 5 Katmanlı Mimari (N-Tier Architecture)
- SOLID Prensipleri
- Repository & Unit of Work Pattern
- Dependency Injection
- Akıllı Algoritmalar (Risk Skoru, Task-Commit Eşleştirme)
- Kapsamlı Unit Test Desteği
- UML Diyagramları (UseCase, Class, Sequence, Activity, ER)
- Kapsamlı Teknik Dokümantasyon

---

## Canlı Demo & Linkler

| Platform | Bağlantı | Açıklama |
|----------|----------|----------|
| **Web Sitesi** | [pt.mehmeteminyilmaz.com](https://pt.mehmeteminyilmaz.com) | Özel alan adı ile barındırılan tanıtım sitesi |
| **API** | [mehmeteminyilmaz.com/api](https://mehmeteminyilmaz.com/api) | Plesk üzerinde barındırılan ASP.NET Core Web API |
| **İndirme** | [GitHub Releases](https://github.com/mehmeteminyilmaz/ProjectTracker/releases/tag/v1.0.0) | Windows masaüstü uygulaması kurulum paketi |
| **Kaynak Kod** | [github.com/mehmeteminyilmaz/ProjectTracker](https://github.com/mehmeteminyilmaz/ProjectTracker) | Ana GitHub deposu |
| **Web Branch** | [web-github-pages](https://github.com/mehmeteminyilmaz/ProjectTracker/tree/web-github-pages) | Web sitesi kaynak kodları |

---

## Özellikler

### Proje Yönetimi

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Proje CRUD | Proje oluşturma, düzenleme, silme | Aktif |
| Durum Takibi | Planned, Active, OnHold, Completed, Cancelled | Aktif |
| Önceliklendirme | Low, Medium, High, Critical seviyeleri | Aktif |
| Bütçe Yönetimi | Proje bütçesi ve maliyet takibi | Aktif |
| İlerleme Takibi | Otomatik tamamlanma yüzdesi hesaplama | Aktif |
| Risk Analizi | Akıllı risk skoru algoritması (0-100) | Aktif |
| GitHub Bağlantısı | Repository URL ile entegrasyon | Aktif |

### Görev Yönetimi

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Görev CRUD | Görev oluşturma, atama, güncelleme | Aktif |
| Alt Görevler | Hiyerarşik görev yapısı (Parent-Child) | Aktif |
| Kanban Board | Sürükle-bırak ile durum değiştirme | Aktif |
| Grid View | Filtrelenebilir ve sıralanabilir liste | Aktif |
| Zaman Takibi | Tahmini ve gerçek süre karşılaştırması | Aktif |
| Görev Yorumları | Görevlere yorum ekleme | Aktif |
| Kritik Yol | CPM algoritması ile kritik görev belirleme | Planlandı |

### Takım Yönetimi

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Takım Oluşturma | Yeni takım/workspace oluşturma | Aktif |
| Üye Yönetimi | Üye ekleme, çıkarma, rol değiştirme | Aktif |
| E-posta Davet | Gmail SMTP ile HTML davet e-postası | Aktif |
| Web Davet Kabul | GitHub Pages üzerinden davet kabul | Aktif |
| Takım Rolleri | Owner, Admin, Member rolleri | Aktif |
| Davet Durumu | Pending, Accepted, Rejected, Expired | Aktif |

### GitHub Entegrasyonu

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Repository Bağlama | Projeye GitHub repo bağlama | Aktif |
| Commit Senkronizasyonu | Commit kayıtlarını yerel veritabanına çekme | Aktif |
| Task-Commit Eşleştirme | Akıllı algoritma ile otomatik eşleştirme | Aktif |
| Geliştirici Analizi | Commit sayısı ve kod değişiklikleri | Aktif |
| Token Havuzu | Çoklu GitHub token yönetimi | Aktif |
| Rate Limit Yönetimi | API limit takibi ve optimizasyonu | Aktif |

### Raporlama & Analitik

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Dashboard KPI'ları | Anlık proje ve görev istatistikleri | Aktif |
| Durum Grafikleri | Pasta grafik ile durum dağılımı | Aktif |
| Trend Analizi | Zaman bazlı ilerleme grafikleri | Aktif |
| PDF Export | iTextSharp ile rapor oluşturma | Aktif |
| Excel Export | EPPlus ile veri dışa aktarma | Aktif |
| Audit Log | Tüm sistem aktivitelerinin kaydı | Aktif |

### Güvenlik & Yetkilendirme

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Rol Tabanlı Erişim | Admin, ProjectManager, Developer, Pending | Aktif |
| Şifre Hashleme | BCrypt algoritması | Aktif |
| Session Yönetimi | Güvenli oturum kontrolü | Aktif |
| Takım Bazlı İzinler | Takım üyeliğine göre veri erişimi | Aktif |

### Kullanıcı Arayüzü

| Özellik | Açıklama | Durum |
|---------|----------|-------|
| Modern Dark Theme | Slate Blue renk paleti | Aktif |
| DevExpress Kontrolleri | Profesyonel masaüstü UI bileşenleri | Aktif |
| Responsive Tasarım | Farklı ekran boyutlarına uyum | Aktif |
| Özel Mesaj Kutusu | Koyu temalı, hata kodlu mesaj pencereleri | Aktif |
| WCAG 2.1 Uyumlu | Erişilebilirlik ve kontrast standartları | Aktif |

---

## Ekran Görüntüleri

### Giriş Modülü

| Giriş Ekranı | Kayıt Ekranı | Onay Bekleme |
|:---:|:---:|:---:|
| ![Login](docs/Screenshots/ProjectTracker.UI_Login.png) | ![Register](docs/Screenshots/ProjectTracker.UI_Register.png) | ![Pending](docs/Screenshots/ProjectTracker.UI_UserPending.png) |

### Dashboard

| Ana Panel |
|:---:|
| ![Dashboard](docs/Screenshots/ProjectTracker.UI_Dashboard.png) |

### Proje Yönetimi

| Proje Listesi | Proje Oluşturma | Proje Düzenleme |
|:---:|:---:|:---:|
| ![Projects](docs/Screenshots/ProjectTracker.UI_ProjectsList.png) | ![Create](docs/Screenshots/ProjectTracker.UI_ProjectCreate.png) | ![Edit](docs/Screenshots/ProjectTracker.UI_ProjectEdit.png) |

### Görev Yönetimi

| Görev Listesi | Kanban Board | Görev Düzenleme |
|:---:|:---:|:---:|
| ![Tasks](docs/Screenshots/ProjectTracker.UI_TasksList.png) | ![Kanban](docs/Screenshots/ProjectTracker.UI_TasksCanban.png) | ![Edit](docs/Screenshots/ProjectTracker.UI_TaskEdit.png) |

### Takım Yönetimi

| Takım Listesi | Takım Oluşturma | Takım Düzenleme |
|:---:|:---:|:---:|
| ![Teams](docs/Screenshots/ProjectTracker.UI_Team.png) | ![Create](docs/Screenshots/ProjectTracker.UI_TeamCreate.png) | ![Edit](docs/Screenshots/ProjectTracker.UI_TeamEdit.png) |

| Takım Üyeleri | Davetler | Gelen Davetler |
|:---:|:---:|:---:|
| ![Members](docs/Screenshots/ProjectTracker.UI_TeamMember.png) | ![Invitations](docs/Screenshots/ProjectTracker.UI_TeamInvitations.png) | ![My](docs/Screenshots/ProjectTracker.UI_MyInvitations.png) |

### GitHub Analytics

| Commit Listesi | Contributor İstatistikleri | File Hotspots |
|:---:|:---:|:---:|
| ![GitHub1](docs/Screenshots/ProjectTracker.UI_GithubAnalytics1.png) | ![GitHub2](docs/Screenshots/ProjectTracker.UI_GithubAnalytics2.png) | ![GitHub3](docs/Screenshots/ProjectTracker.UI_GithubAnalytics3.png) |

### Raporlama

| Proje Raporu | Kullanıcı Raporu | Takım Raporu |
|:---:|:---:|:---:|
| ![Report1](docs/Screenshots/ProjectTracker.UI_Reports1.png) | ![Report2](docs/Screenshots/ProjectTracker.UI_Reports2.png) | ![Report3](docs/Screenshots/ProjectTracker.UI_Reports3.png) |

### Ayarlar & Hata Yönetimi

| Kullanıcı Ayarları | Hata Mesajı |
|:---:|:---:|
| ![Settings](docs/Screenshots/ProjectTracker.UI_Settings.png) | ![Error](docs/Screenshots/ProjectTracker.UI_Error.png) |

---

## Sistem Mimarisi

### Genel Bakış

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                         1. KULLANICI ARAYÜZÜ (UI)                           │
├─────────────────────────────────────────────────────────────────────────────┤
│  Windows Forms (WinForms)              │  Web Sitesi (GitHub Pages)         │
│  ├── FrmLogin                          │  ├── index.html (Tanıtım)          │
│  ├── FrmRegister                       │  └── accept-invite.html (Davet)    │
│  ├── FrmDashboard                      │                                    │
│  │   ├── DashboardContent              │  Teknoloji:                        │
│  │   ├── ProjectsContent               │  • HTML5 / CSS3 / JavaScript       │
│  │   ├── TasksContent (Kanban/Grid)    │  • Vanilla JS (Framework yok)      │
│  │   ├── TeamsContent                  │  • Responsive Design               │
│  │   ├── ReportsContent                │                                    │
│  │   ├── GitHubContent                 │                                    │
│  │   └── UserSettingsContent           │                                    │
│  └── DevExpress UI Controls            │                                    │
└─────────────────────────────────────────────────────────────────────────────┘
                         │                                    │
                         ▼                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                      2. İŞ MANTIĞI KATMANI (BUSINESS)                       │
├─────────────────────────────────────────────────────────────────────────────┤
│  Business Layer (14 Service)           │  Web API (ASP.NET Core 8.0)        │
│  ├── ProjectService                    │  ├── InvitationsController         │
│  ├── TaskService                       │  │   ├── POST /create              │
│  ├── TeamService                       │  │   ├── GET /validate             │
│  ├── UserService                       │  │   ├── POST /accept              │
│  ├── InvitationService                 │  │   ├── POST /decline             │
│  ├── EmailService (Gmail SMTP)         │  │   └── GET /health               │
│  ├── RemoteInvitationService           │  │                                 │
│  ├── GitHubSyncService                 │  └── Swagger UI (Development)      │
│  ├── GitHubAnalyticsService            │                                    │
│  ├── TokenPoolService                  │  Hosting: Plesk (IIS)              │
│  ├── TaskMatchingService               │  URL: mehmeteminyilmaz.com/api     │
│  ├── ReportService                     │                                    │
│  ├── AuditLogService                   │                                    │
│  └── AdvancedReportService             │                                    │
└─────────────────────────────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                      3. VERİ ERİŞİM KATMANI (DATA)                          │
├─────────────────────────────────────────────────────────────────────────────┤
│  Repository Implementations            │  Database Context                  │
│  ├── Repository<T> (Generic)           │  ├── AppDbContext (18 DbSet)       │
│  ├── ProjectRepository                 │  ├── InvitationDbContext (API)     │
│  ├── TaskRepository                    │  └── AppDbContextFactory           │
│  ├── GitHubTokenRepository             │                                    │
│  ├── GitRepositoryRepository           │  Migrations                        │
│  ├── GitCommitRepository               │  ├── AddTeamManagementSystem       │
│  └── GitFileChangeRepository           │  ├── AddAdvancedAnalyticsTables    │
│                                        │  ├── AddRoleEdit                   │
│  UnitOfWork                            │  └── GitHubIntegration             │
│  └── Transaction yönetimi              │                                    │
└─────────────────────────────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                       4. ÇEKİRDEK KATMAN (CORE)                             │
├─────────────────────────────────────────────────────────────────────────────┤
│  Entities (18 Entity)                  │  Interfaces                        │
│  ├── User, Role                        │  ├── IRepository<T>                │
│  ├── Team, TeamMember, TeamInvitation  │  ├── IUnitOfWork                   │
│  ├── Project, ProjectRisk, Snapshot    │  ├── IProjectRepository            │
│  ├── Task, TaskComment                 │  ├── ITaskRepository               │
│  ├── AuditLog, Notification            │  ├── IGitHubTokenRepository        │
│  ├── TimeEntry                         │  ├── IGitRepositoryRepository      │
│  └── GitHubToken, GitRepository,       │  ├── IGitCommitRepository          │
│      GitCommit, GitFileChange          │  └── IGitFileChangeRepository      │
│                                        │                                    │
│  Enums (7 Enum)                        │  Hiçbir katmana bağımlı değil      │
│  ├── ProjectStatus, TaskStatus         │  (Zero Dependencies)               │
│  ├── Priority, TeamRole                │                                    │
│  ├── InvitationStatus                  │                                    │
│  ├── ActivityType, NotificationType    │                                    │
└─────────────────────────────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                          VERİTABANI (DATABASE)                              │
├─────────────────────────────────────────────────────────────────────────────┤
│  Yerel SQL Server                      │  Uzak SQL Server (Plesk)           │
│  ├── 18 Tablo                          │  └── Invitations (tek tablo)       │
│  ├── Entity Framework Core 8.0         │                                    │
│  ├── Code-First Migrations             │  EnsureCreated() ile               │
│  └── Lazy Loading (Proxies)            │  otomatik tablo oluşturma          │
└─────────────────────────────────────────────────────────────────────────────┘
```

### Davet Sistemi Akışı

```text
┌──────────────┐     ┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   WinForms   │────▶│ EmailService │────▶│  Gmail SMTP  │────▶│  Kullanıcı   │
│ Davet Oluştur│     │ (HTML Email) │     │  (Port 587)  │     │  E-postası   │
└──────────────┘     └──────────────┘     └──────────────┘     └──────────────┘
       │                                                              │
       ▼                                                              ▼
┌──────────────┐                                              ┌──────────────┐
│ RemoteApi    │                                              │ GitHub Pages │
│ Service      │                                              │ Web Sitesi   │
│ (HTTP POST)  │                                              │  (Tanıtım &  │
└──────────────┘                                              │ Davet Sayfa) │
       │                                                      └──────────────┘
       ▼                                                              │
┌──────────────┐     ┌──────────────┐     ┌──────────────┐           │
│  Plesk API   │◀────│  Invitations │◀────│  JavaScript  │◀──────────┘
│   (Remote    │     │  Controller  │     │  fetch()     │
│   /api/...)  │     │              │     │              │
└──────────────┘     └──────────────┘     └──────────────┘
```

---

## Teknoloji Stack

### Framework & Runtime

| Teknoloji | Versiyon | Açıklama |
|-----------|----------|----------|
| .NET | 8.0 LTS | Cross-platform uygulama geliştirme platformu |
| ASP.NET Core | 8.0 | Web API framework (Minimal API) |
| Windows Forms | .NET 8.0 | Native Windows masaüstü uygulama arayüzü |
| C# | 12.0 | Modern dil özellikleri (primary constructors, collection expressions) |

### UI Framework

| Teknoloji | Versiyon | Kullanım Alanı |
|-----------|----------|----------------|
| DevExpress WinForms | 25.1.7 | Profesyonel UI bileşenleri |
| DevExpress GridControl | 25.1.7 | Veri tabloları ve Kanban görünümü |
| DevExpress Charts | 25.1.7 | Pasta, sütun ve çizgi grafikleri |
| DevExpress Gauges | 25.1.7 | KPI göstergeleri |
| DevExpress XtraEditors | 25.1.7 | TextEdit, DateEdit, ComboBox kontrolleri |

### Veritabanı & ORM

| Teknoloji | Versiyon | Açıklama |
|-----------|----------|----------|
| SQL Server | 2019+ | İlişkisel veritabanı (Yerel + Plesk) |
| Entity Framework Core | 8.0.0 | Code-First ORM |
| EF Core Proxies | 8.0.0 | Lazy Loading desteği |
| EF Core SqlServer | 8.0.0 | SQL Server sağlayıcısı |

### Kütüphaneler

| Kütüphane | Versiyon | Kullanım Amacı |
|-----------|----------|----------------|
| AutoMapper | 12.0.1 | Entity - DTO dönüşümleri |
| FluentValidation | 11.9.0 | İş kuralları doğrulama |
| BCrypt.Net-Next | 4.0.3 | Güvenli şifre hashleme |
| EPPlus | 6.2.4 | Excel dosya oluşturma ve dışa aktarma |
| iTextSharp | 5.5.13.3 | PDF rapor oluşturma |
| Octokit | 9.1.2 | GitHub API istemcisi |
| Swashbuckle | 6.5.0 | Swagger / OpenAPI dokümantasyonu |

### Dependency Injection

| Paket | Versiyon | Açıklama |
|-------|----------|----------|
| Microsoft.Extensions.DependencyInjection | 8.0.1 | IoC Container |
| Microsoft.Extensions.Configuration | 8.0.0 | Yapılandırma yönetimi |
| Microsoft.Extensions.Hosting | 8.0.0 | Host builder ve arka plan servisleri |

---

## Veritabanı Tasarımı

### Entity Relationship Özeti

```text
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│    Users    │────▶│    Roles    │     │    Teams    │
│             │     │             │     │             │
│ UserId (PK) │     │ RoleId (PK) │     │ TeamId (PK) │
│ RoleId (FK) │     │ RoleName    │     │ OwnerId(FK) │
│ Username    │     │ Description │     │ TeamName    │
│ PasswordHash│     └─────────────┘     │ Description │
│ FullName    │                         └──────┬──────┘
│ Email       │◀────────────────────────────────┘
│ GitHubUser  │
└──────┬──────┘
       │
       │ 1:N
       ▼
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│ TeamMembers │     │  Projects   │     │    Tasks    │
│             │     │             │     │             │
│ TeamMemberId│     │ ProjectId   │     │ TaskId (PK) │
│ TeamId (FK) │     │ TeamId (FK) │     │ ProjectId   │
│ UserId (FK) │     │ CreatedBy   │     │ AssignedTo  │
│ Role        │     │ ProjectName │     │ ParentTaskId│
│ JoinedAt    │     │ Description │     │ TaskName    │
└─────────────┘     │ StartDate   │     │ Status      │
                    │ EndDate     │     │ Priority    │
                    │ Budget      │     │ DueDate     │
                    │ Status      │     └─────────────┘
                    │ RiskScore   │
                    │ GitHubRepo  │
                    └─────────────┘
```

### Tablo Listesi (18 Tablo)

| Tablo | Açıklama | İlişkiler |
|-------|----------|-----------|
| **Users** | Kullanıcı bilgileri | Roles, Teams, Tasks |
| **Roles** | Sistem rolleri (Admin, PM, Dev, Pending) | Users |
| **Teams** | Takım/workspace bilgileri | Users, Projects |
| **TeamMembers** | Takım üyelikleri (M:N) | Teams, Users |
| **TeamInvitations** | Takım davetleri | Teams, Users |
| **Projects** | Proje bilgileri | Teams, Users, Tasks |
| **Tasks** | Görev bilgileri | Projects, Users |
| **TaskComments** | Görev yorumları | Tasks, Users |
| **ProjectTeamMembers** | Proje-Kullanıcı ilişkileri | Projects, Users |
| **ProjectRisks** | Risk kayıtları | Projects |
| **ProjectSnapshots** | Günlük anlık görüntüler | Projects |
| **Notifications** | Bildirimler | Users |
| **TimeEntries** | Zaman kayıtları | Tasks, Users |
| **AuditLogs** | Denetim kayıtları | Users, Teams |
| **GitHubTokens** | GitHub token havuzu | Users |
| **GitRepositories** | GitHub repo bağlantıları | Projects |
| **GitCommits** | Commit önbelleği | GitRepositories, Tasks |
| **GitFileChanges** | Dosya değişiklikleri | GitCommits |

### Enum Tanımları

```csharp
// ProjectStatus
Planned, Active, OnHold, Completed, Cancelled

// TaskStatus
Pending, InProgress, Completed, Blocked

// Priority
Low, Medium, High, Critical

// TeamRole
Owner, Admin, Member

// InvitationStatus
Pending, Accepted, Rejected, Expired

// ActivityType
ProjectCreated, ProjectUpdated, ProjectCompleted, ProjectDeleted,
TaskCreated, TaskAssigned, TaskStatusChanged, TaskCompleted,
TeamCreated, MemberAdded, MemberRemoved, MemberRoleChanged, ...
```

---

## Proje Yapısı

```text
ProjectTracker/
│
├── src/                                       [Kaynak Kod]
│   │
│   ├── ProjectTracker.Core/                   [Domain Layer - Entity & Interface]
│   │   ├── Entities/                          [18 Entity Sınıfı]
│   │   │   ├── User.cs                        # Kullanıcı entity
│   │   │   ├── Role.cs                        # Rol entity
│   │   │   ├── Team.cs                        # Takım entity
│   │   │   ├── TeamMember.cs                  # Takım üyeliği
│   │   │   ├── TeamInvitation.cs              # Takım daveti
│   │   │   ├── Project.cs                     # Proje entity
│   │   │   ├── Task.cs                        # Görev entity
│   │   │   ├── TaskComment.cs                 # Görev yorumu
│   │   │   ├── ProjectTeamMember.cs           # Proje-Kullanıcı ilişkisi
│   │   │   ├── ProjectRisk.cs                 # Risk kaydı
│   │   │   ├── ProjectSnapshot.cs             # Günlük snapshot
│   │   │   ├── Notification.cs                # Bildirim
│   │   │   ├── TimeEntry.cs                   # Zaman kaydı
│   │   │   ├── AuditLog.cs                    # Denetim kaydı
│   │   │   ├── GitHubToken.cs                 # GitHub token
│   │   │   ├── GitRepository.cs               # GitHub repo
│   │   │   ├── GitCommit.cs                   # Commit cache
│   │   │   └── GitFileChange.cs               # Dosya değişikliği
│   │   │
│   │   ├── Enums/                             [7 Enum Tanımı]
│   │   │   ├── ProjectStatus.cs
│   │   │   ├── TaskStatus.cs
│   │   │   ├── Priority.cs
│   │   │   ├── TeamRole.cs
│   │   │   ├── InvitationStatus.cs
│   │   │   ├── ActivityType.cs
│   │   │   └── NotificationType.cs
│   │   │
│   │   └── Interfaces/                        [Repository Interfaces]
│   │       └── Repositories/
│   │           ├── IRepository.cs             # Generic repository
│   │           ├── IUnitOfWork.cs             # Unit of Work
│   │           ├── IProjectRepository.cs
│   │           ├── ITaskRepository.cs
│   │           ├── IGitHubTokenRepository.cs
│   │           ├── IGitRepositoryRepository.cs
│   │           ├── IGitCommitRepository.cs
│   │           └── IGitFileChangeRepository.cs
│   │
│   ├── ProjectTracker.Data/                   [Data Access Layer]
│   │   ├── Context/
│   │   │   ├── AppDbContext.cs                # Ana DbContext (18 DbSet)
│   │   │   └── AppDbContextFactory.cs         # Design-time factory
│   │   │
│   │   ├── Repositories/                      [Repository Implementations]
│   │   │   ├── Repository.cs                  # Generic repository
│   │   │   ├── ProjectRepository.cs
│   │   │   ├── TaskRepository.cs
│   │   │   ├── GitHubTokenRepository.cs
│   │   │   ├── GitRepositoryRepository.cs
│   │   │   ├── GitCommitRepository.cs
│   │   │   └── GitFileChangeRepository.cs
│   │   │
│   │   ├── Migrations/                        [EF Core Migrations]
│   │   │   ├── 20251229_AddTeamManagementSystem.cs
│   │   │   ├── 20260101_AddAdvancedAnalyticsTables.cs
│   │   │   ├── 20260102_AddRoleEdit.cs
│   │   │   ├── 20260103_GitHubIntegration.cs
│   │   │   └── AppDbContextModelSnapshot.cs
│   │   │
│   │   └── UnitOfWork.cs                      # Unit of Work implementation
│   │
│   ├── ProjectTracker.Business/               [Business Logic Layer]
│   │   ├── DTOs/                              [Data Transfer Objects]
│   │   │   ├── UserDto.cs, LoginDto.cs, RegisterDto.cs
│   │   │   ├── ProjectDto.cs, CreateProjectDto.cs, UpdateProjectDto.cs
│   │   │   ├── TaskDto.cs, CreateTaskDto.cs, UpdateTaskDto.cs
│   │   │   ├── TeamDto.cs, CreateTeamDto.cs, UpdateTeamDto.cs
│   │   │   ├── TeamMemberDto.cs, TeamInvitationDto.cs
│   │   │   ├── GitHubDtos.cs                  # GitHub DTO tanımları
│   │   │   ├── ActivityDto.cs, RoleDto.cs
│   │   │   └── Analytics/                     # Analitik DTO tanımları
│   │   │       ├── BurndownChartDto.cs
│   │   │       ├── VelocityDto.cs
│   │   │       ├── EarnedValueDto.cs
│   │   │       └── FinancialOverviewDto.cs
│   │   │
│   │   ├── Interfaces/                        [Service Interfaces]
│   │   │   ├── Services/
│   │   │   │   ├── IUserService.cs
│   │   │   │   ├── IProjectService.cs
│   │   │   │   ├── ITaskService.cs
│   │   │   │   ├── ITeamService.cs
│   │   │   │   ├── IInvitationService.cs
│   │   │   │   ├── IEmailService.cs
│   │   │   │   ├── IAuditLogService.cs
│   │   │   │   └── ICurrentUserService.cs
│   │   │   ├── IReportService.cs
│   │   │   ├── IAdvancedReportService.cs
│   │   │   └── IGitHubService.cs
│   │   │
│   │   ├── Services/                          [Service Implementations]
│   │   │   ├── UserService.cs                 # Kullanıcı işlemleri
│   │   │   ├── ProjectService.cs              # Proje CRUD + Risk hesaplama
│   │   │   ├── TaskService.cs                 # Görev CRUD + Kanban
│   │   │   ├── TeamService.cs                 # Takım yönetimi
│   │   │   ├── InvitationService.cs           # Davet yönetimi
│   │   │   ├── EmailService.cs                # Gmail SMTP (HTML templates)
│   │   │   ├── RemoteInvitationService.cs     # API'ye davet gönderimi
│   │   │   ├── AuditLogService.cs             # Aktivite kaydı
│   │   │   ├── ReportService.cs               # PDF/Excel export
│   │   │   ├── AdvancedReportService.cs       # Gelişmiş analitik
│   │   │   ├── GitHubSyncService.cs           # GitHub senkronizasyonu
│   │   │   ├── GitHubAnalyticsService.cs      # GitHub analizi
│   │   │   ├── TokenPoolService.cs            # Token havuzu yönetimi
│   │   │   └── TaskMatchingService.cs         # Task-Commit eşleştirme
│   │   │
│   │   ├── Validators/                        [FluentValidation Rules]
│   │   │   ├── LoginValidator.cs
│   │   │   ├── RegisterValidator.cs
│   │   │   └── ProjectValidator.cs
│   │   │
│   │   ├── Mappings/
│   │   │   └── MappingProfile.cs              # AutoMapper profili
│   │   │
│   │   └── BackgroundServices/
│   │       └── SnapshotBackgroundService.cs   # Günlük snapshot servisi
│   │
│   ├── ProjectTracker.UI/                     [Presentation Layer - WinForms]
│   │   ├── Forms/
│   │   │   ├── Login/
│   │   │   │   ├── FrmLogin.cs                # Giriş formu
│   │   │   │   ├── FrmRegister.cs             # Kayıt formu
│   │   │   │   └── FrmPendingWaitlist.cs      # Onay bekleme ekranı
│   │   │   │
│   │   │   ├── Dashboard/
│   │   │   │   ├── FrmDashboard.cs            # Ana dashboard (sidebar + content)
│   │   │   │   └── Content/                   [UserControl Görünümleri]
│   │   │   │       ├── DashboardContent.cs    # Ana sayfa KPI'ları
│   │   │   │       ├── ProjectsContent.cs     # Proje listesi
│   │   │   │       ├── ProjectDetailControl.cs# Proje detayı
│   │   │   │       ├── TasksContent.cs        # Görev listesi (Kanban/Grid)
│   │   │   │       ├── TaskDetailControl.cs   # Görev detayı
│   │   │   │       ├── TeamsContent.cs        # Takım listesi
│   │   │   │       ├── TeamDetailControl.cs   # Takım detayı
│   │   │   │       ├── TeamMembersContent.cs  # Üye yönetimi
│   │   │   │       ├── InvitationsContent.cs  # Davet yönetimi
│   │   │   │       ├── MyInvitationsContent.cs# Gelen davetler
│   │   │   │       ├── ReportsContent.cs      # Raporlar
│   │   │   │       ├── GitHubContent.cs       # GitHub analytics
│   │   │   │       └── UserSettingsContent.cs # Kullanıcı ayarları
│   │   │   │
│   │   │   └── Common/
│   │   │       └── FrmMessage.cs              # Özel mesaj kutusu
│   │   │
│   │   ├── Helpers/
│   │   │   ├── ColorPalette.cs                # Renk paleti (Slate Blue Theme)
│   │   │   ├── FormStyleHelper.cs             # Form stil yardımcıları
│   │   │   ├── SessionManager.cs              # Oturum yönetimi
│   │   │   └── CurrentUserService.cs          # Mevcut kullanıcı servisi
│   │   │
│   │   ├── Resources/
│   │   │   └── LoginFormLeft.png              # Giriş ekranı görseli
│   │   │
│   │   ├── Program.cs                         # DI Container yapılandırması
│   │   └── appsettings.example.json           # Örnek yapılandırma
│   │
│   └── ProjectTracker.API/                    [Web API Layer]
│       ├── Controllers/
│       │   └── InvitationsController.cs       # Davet API endpoint'leri
│       │
│       ├── Data/
│       │   └── InvitationDbContext.cs         # Invitations için DbContext
│       │
│       ├── Models/
│       │   └── InvitationModel.cs             # API model
│       │
│       ├── Program.cs                         # Minimal API yapılandırması
│       ├── appsettings.json
│       └── appsettings.Production.json
│
├── tests/
│   └── ProjectTracker.Tests/                  [Unit Test Projesi]
│       └── Services/                          [Service Test Sınıfları]
│           ├── UserServiceTests.cs
│           ├── ProjectServiceTests.cs
│           ├── TaskServiceTests.cs
│           ├── TeamServiceTests.cs
│           ├── InvitationServiceTests.cs
│           ├── EmailServiceTests.cs
│           ├── AuditLogServiceTests.cs
│           ├── ReportServiceTests.cs
│           ├── AdvancedReportServiceTests.cs
│           ├── GitHubSyncServiceTests.cs
│           ├── GitHubAnalyticsServiceTests.cs
│           ├── TokenPoolServiceTests.cs
│           ├── TaskMatchingServiceTests.cs
│           └── RemoteInvitationServiceTests.cs
│
├── docs/                                      [GitHub Pages + Dokümantasyon]
│   ├── index.html                             # Tanıtım sayfası
│   ├── accept-invite.html                     # Davet kabul sayfası
│   ├── CNAME                                  # pt.mehmeteminyilmaz.com
│   ├── css/
│   ├── js/
│   │   └── config.js                          # API URL yapılandırması
│   ├── UML/
│   ├── Screenshots/
│   └── Reports/
│
├── web/                                       [Web Sitesi - Geliştirme]
│   ├── index.html
│   ├── accept-invite.html
│   ├── css/
│   └── js/
│
├── bank/                                      [Geliştirme Notları]
│   ├── GITHUB_INTEGRATION_README.md
│   ├── GITHUB_INTEGRATION_ROADMAP.md
│   ├── PROJE_TANITIM_RAPORU.md
│   └── ... (diğer faz dokümanları)
│
├── SeedDataScript/
│   ├── seed.sql                               # Başlangıç verileri
│   ├── add_pending_role.sql                   # Pending rol ekleme
│   └── plesk_invitations_table.sql            # Plesk veritabanı scripti
│
├── publish/
│   └── api/                                   # API yayın çıktısı
│
├── ProjectTracker.sln                         # Solution dosyası
├── README.md                                  # Proje dokümantasyonu
├── CODING_STANDARDS.md                        # Kod standartları
├── TEKNOLOJI_KARARLARI.md                     # Teknoloji kararları
└── LICENSE.txt                                # Apache 2.0 Lisansı
```

---

## Kurulum

### Son Kullanıcı Kurulumu (Setup.exe)

Uygulamayı doğrudan çalıştırmak için aşağıdaki adımları takip edebilirsiniz:

1. **Kurulum Paketi:** [ProjectTracker v1.0.0 İndir](https://github.com/mehmeteminyilmaz/ProjectTracker/releases/tag/v1.0.0) bağlantısından kurulum dosyasını indirin.
2. **Kurulum Sihirbazı:** `ProjectTrackerSetup.exe` dosyasını çalıştırın ve kurulum adımlarını tamamlayın (**Next > Next > Install > Finish**).
3. **SQL Server Gereksinimi:** Sisteminizde SQL Server yüklü değilse ücretsiz [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) sürümünü kurun.
4. **Veritabanı Bağlantısı:** Uygulama klasöründeki `appsettings.json` dosyasını açarak bağlantı cümlenizi yapılandırın:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ProjectTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

- Yerel örnekler: `Server=.` veya `Server=(localdb)\MSSQLLocalDB`
- SQL Express: `Server=.\SQLEXPRESS`

5. **Uygulamayı Başlatma:** Masaüstü kısayolundan uygulamayı açın. Veritabanı ve tablolar ilk açılışta otomatik olarak oluşturulur.

#### Varsayılan Giriş Bilgileri

| Alan | Değer |
|------|-------|
| Kullanıcı Adı | `admin` |
| Şifre | `admin123` |

> [!IMPORTANT]
> Güvenliğiniz için ilk girişten sonra varsayılan yönetici şifresini değiştirmeniz önerilir.

---

### Geliştirici Kurulumu (Kaynak Koddan)

Projeyi yerel ortamınızda derlemek veya geliştirmek için aşağıdaki adımları izleyin.

#### Gereksinimler

| Gereksinim | Minimum Versiyon | Açıklama |
|------------|------------------|----------|
| Windows | 10 / 11 (64-bit) | İşletim sistemi |
| Visual Studio | 2022 (17.8+) | Geliştirme ortamı (IDE) |
| .NET SDK | 8.0 | Runtime ve SDK |
| SQL Server | 2019+ | Veritabanı (LocalDB veya Express yeterli) |
| DevExpress | 25.1.7 | WinForms UI bileşenleri (Trial veya Tam Sürüm) |

#### Adım Adım Kurulum

##### 1. Depoyu Klonlayın

```bash
git clone https://github.com/mehmeteminyilmaz/ProjectTracker.git
cd ProjectTracker
```

##### 2. NuGet Paketlerini Geri Yükleyin

```bash
dotnet restore
```

##### 3. Yapılandırma Dosyasını Oluşturun

```bash
copy src\ProjectTracker.UI\appsettings.example.json src\ProjectTracker.UI\appsettings.json
```

`src\ProjectTracker.UI\appsettings.json` dosyasını ortamınıza göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ProjectTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Email": {
    "Enabled": true,
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "your-email@gmail.com",
    "FromName": "ProjectTracker",
    "EnableSsl": true
  },
  "RemoteApi": {
    "Enabled": true,
    "BaseUrl": "https://mehmeteminyilmaz.com/api"
  },
  "AppSettings": {
    "InvitationBaseUrl": "https://pt.mehmeteminyilmaz.com/accept-invite.html"
  }
}
```

##### 4. Projeyi Çalıştırın

```bash
dotnet run --project src/ProjectTracker.UI
```

> [!NOTE]
> Uygulama ilk çalıştırıldığında veritabanı ve tablolar `EnsureCreated()` ile otomatik oluşturulur. Manuel migration işlemi gerekmez.

#### Gmail Uygulama Şifresi Oluşturma

E-posta davet sistemini kullanmak için Gmail Uygulama Şifresi gereklidir:

1. [Google Hesabı](https://myaccount.google.com/) > **Güvenlik** sekmesine gidin.
2. **2 Adımlı Doğrulama** özelliğini etkinleştirin.
3. **Uygulama Şifreleri** bölümünden yeni bir şifre oluşturun.
4. Oluşturulan 16 karakterlik şifreyi `appsettings.json` dosyasındaki `Email:Password` alanına tanımlayın.

---

## API Dokümantasyonu

### Genel Bilgiler

| Özellik | Değer |
|---------|-------|
| **Framework** | ASP.NET Core 8.0 Minimal API |
| **Hosting** | Plesk (Windows Server + IIS) |
| **Production URL** | https://mehmeteminyilmaz.com/api |
| **Swagger** | Development ortamında aktif |

### Endpoint Listesi

| Metot | Endpoint | Açıklama | İstek Gövdesi |
|-------|----------|----------|---------------|
| `GET` | `/` | API durum bilgisi | - |
| `GET` | `/ping` | Sağlık kontrolü (veritabanı gerektirmez) | - |
| `GET` | `/api/invitations/health` | Veritabanı sağlık kontrolü | - |
| `GET` | `/api/invitations/validate?token=xxx` | Davet doğrulama | - |
| `POST` | `/api/invitations/create` | Davet oluşturma | `CreateInvitationRequest` |
| `POST` | `/api/invitations/accept` | Davet kabul etme | `AcceptInvitationRequest` |
| `POST` | `/api/invitations/decline` | Davet reddetme | `DeclineInvitationRequest` |

### İstek ve Yanıt Örnekleri

#### Davet Doğrulama

```http
GET /api/invitations/validate?token=abc123def456
```

```json
{
  "isValid": true,
  "teamName": "Development Team",
  "invitedBy": "Mehmet Emin Yılmaz",
  "proposedRole": "Developer",
  "expiresAt": "2026-01-12T00:00:00",
  "email": "user@example.com"
}
```

#### Davet Oluşturma

```http
POST /api/invitations/create
Content-Type: application/json

{
  "email": "newuser@example.com",
  "teamName": "Development Team",
  "invitedByName": "Mehmet Emin Yılmaz",
  "proposedRole": "Developer",
  "expiresAt": "2026-01-12T00:00:00"
}
```

```json
{
  "success": true,
  "token": "abc123def456",
  "message": "Invitation created successfully"
}
```

#### Davet Kabul

```http
POST /api/invitations/accept
Content-Type: application/json

{
  "token": "abc123def456"
}
```

```json
{
  "success": true,
  "message": "Davet kabul edildi!",
  "email": "user@example.com"
}
```

### API Dağıtımı (Plesk)

```bash
# 1. API projesini derleyin ve yayınlayın
dotnet publish src/ProjectTracker.API -c Release -o publish/api

# 2. publish/api/ içeriğini Plesk sunucusuna yükleyin
# 3. .NET Core uygulama havuzu ayarlarını yapılandırın
# 4. appsettings.Production.json bağlantı ayarlarını düzenleyin
```

---

## Kullanıcı Rolleri

### Sistem Rolleri

| Rol | Açıklama | Yetkiler |
|-----|----------|----------|
| **Admin** | Sistem yöneticisi | Tüm yetkiler, kullanıcı yönetimi, sistem ayarları, denetim kayıtları |
| **ProjectManager** | Proje yöneticisi | Proje CRUD, görev atama, takım yönetimi, raporlar |
| **Developer** | Geliştirici | Atanan görevleri güncelleme, yorum yazma, kişisel istatistikler |
| **Pending** | Onay bekleyen | Sisteme erişim kısıtlı, yönetici onayı bekliyor |

### Takım Rolleri

| Rol | Açıklama | Yetkiler |
|-----|----------|----------|
| **Owner** | Takım sahibi | Takımı silme ve tüm yönetim yetkileri |
| **Admin** | Takım yöneticisi | Üye ekleme/çıkarma ve rol değiştirme |
| **Member** | Takım üyesi | Projelere erişim ve görev güncelleme |

### Yetki Matrisi

| İşlem | Admin | ProjectManager | Developer | Pending |
|-------|:-----:|:--------------:|:---------:|:-------:|
| Kullanıcı Yönetimi | Evet | Hayır | Hayır | Hayır |
| Proje Oluşturma | Evet | Evet | Hayır | Hayır |
| Proje Düzenleme | Evet | Evet | Hayır | Hayır |
| Görev Oluşturma | Evet | Evet | Hayır | Hayır |
| Görev Güncelleme | Evet | Evet | Kısıtlı* | Hayır |
| Takım Oluşturma | Evet | Evet | Hayır | Hayır |
| Raporları Görme | Evet | Evet | Kısıtlı* | Hayır |
| Audit Log | Evet | Hayır | Hayır | Hayır |

*\*Sadece atanan görevler ve üyesi olduğu takımlar için geçerlidir.*

---

## Tasarım Kalıpları

### Uygulanan Kalıplar

| Kalıp | Katman | Açıklama |
|-------|--------|----------|
| **Repository Pattern** | Data | Veri erişim mantığının soyutlanması |
| **Unit of Work** | Data | Transaction yönetimi ve toplu kaydetme |
| **Dependency Injection** | Tüm Katmanlar | Gevşek bağlı (loosely coupled) mimari |
| **DTO Pattern** | Business | Katmanlar arası güvenli veri transferi |
| **Service Layer** | Business | İş mantığının merkezi yönetimi |
| **Singleton** | UI | Oturum ve yapılandırma yönetimi |
| **Factory** | Data | Design-time DbContext üretimi |
| **Observer** | UI | Olay tabanlı arayüz güncellemeleri |

### Kod Örnekleri

#### Repository Pattern

```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
```

#### Unit of Work

```csharp
public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Project> Projects { get; }
    IRepository<Task> Tasks { get; }
    IRepository<Team> Teams { get; }
    // ... diğer repository'ler

    Task<int> SaveChangesAsync();
}
```

#### Dependency Injection (`Program.cs`)

```csharp
// Services
services.AddScoped<IUserService, UserService>();
services.AddScoped<IProjectService, ProjectService>();
services.AddScoped<ITaskService, TaskService>();
services.AddScoped<ITeamService, TeamService>();
services.AddScoped<IEmailService, EmailService>();
services.AddScoped<IGitHubSyncService, GitHubSyncService>();

// Validators
services.AddValidatorsFromAssemblyContaining<LoginValidator>();

// AutoMapper
services.AddAutoMapper(typeof(MappingProfile));
```

---

## UI Tema Sistemi

### Renk Paleti (Slate Blue Theme)

```csharp
// Background Colors
BackgroundDeepNavy    = #1A1F26  // Ana arka plan
BackgroundSlateDark   = #242B3D  // Panel, sidebar
BackgroundSlateMedium = #1E2A3A  // Modal, yükseltilmiş paneller
BackgroundSlateLight  = #2A3F5F  // Giriş kontrolleri
BorderSlate           = #334155  // Kenarlıklar ve ayırıcılar

// Accent Colors
AccentRoyalBlue = #5B8DEF  // Birincil butonlar, aksiyonlar
AccentSkyBlue   = #7BA8F7  // Hover durumları
AccentLightBlue = #8ABAFC  // Bağlantılar, aktif sekmeler
AccentBlueGlow  = #4A6FD4  // Basılı / aktif durum

// Semantic Colors
SuccessGreen  = #10B981  // Tamamlandı, başarılı
WarningOrange = #F97316  // Beklemede, uyarılar
WarningAmber  = #FBB034  // Devam ediyor
DangerRed     = #EF4444  // Hatalar, iptal edildi

// Text Colors
TextPrimary   = #F8FAFC  // Başlıklar (AAA kontrast)
TextSecondary = #CBD5E1  // Açıklamalar (AA kontrast)
TextTertiary  = #94A3B8  // İpucu metinleri
TextMuted     = #64748B  // Pasif öğeler
```

### Kullanım Örneği

```csharp
// Panel arka planı
panel.BackColor = ColorPalette.BackgroundSlateDark;

// Başlık metni
label.ForeColor = ColorPalette.TextPrimary;

// Birincil buton
button.BackColor = ColorPalette.AccentRoyalBlue;

// Durum rengi
var statusColor = ColorPalette.GetProjectStatusColor(project.Status);
```

---

## Sürüm Notları

### v1.2.0 (8 Ocak 2026) - Final Release

#### Yeni Özellikler
- 14 servis için kapsamlı unit test kapsamı
- UML diyagramları (UseCase, Class, Sequence, Activity, ER)
- GANTT iş akış diyagramı
- Maliyet kestirim raporu
- Test dokümantasyonu
- Akademik proje raporu (Markdown)

#### Dokümantasyon
- Tüm UML diyagramları tamamlandı
- Ekran görüntüleri güncellendi (24 adet)
- README kapsamlı şekilde yenilendi

### v1.1.0 (5 Ocak 2026) - Web API & Davet Sistemi

#### Yeni Özellikler
- ASP.NET Core 8.0 Web API - Davet yönetimi için RESTful API
- GitHub Pages Web Sitesi - Tanıtım ve davet kabul sayfası
- Gmail SMTP Entegrasyonu - HTML şablonlu e-posta gönderimi
- Çift Veritabanı Mimarisi - Yerel + Uzak (Plesk) veritabanı desteği
- RemoteInvitationService - Masaüstü uygulamasından API'ye davet gönderimi
- Özel Alan Adı - `pt.mehmeteminyilmaz.com`

#### Teknik Detaylar
- Minimal API mimarisi
- CORS desteği (`AllowAll` politikası)
- `EnsureCreated()` ile otomatik tablo oluşturma
- Asenkron arka plan bildirim akışı

### v1.0.0 (3 Ocak 2026) - İlk Sürüm

#### Temel Özellikler
- Proje, görev ve takım yönetimi
- GitHub entegrasyonu (Octokit)
- Rol tabanlı yetkilendirme
- Audit log sistemi
- DevExpress UI (Dark Theme)
- PDF ve Excel dışa aktarma
- Kanban board

---

## Ek Dokümantasyon

### Proje Raporları

| Dosya | Açıklama |
|-------|----------|
| [docs/Reports/FINAL_RAPOR.md](docs/Reports/FINAL_RAPOR.md) | Akademik proje raporu |
| [docs/WORD_RAPOR_FINAL.md](docs/WORD_RAPOR_FINAL.md) | Detaylı proje dokümantasyonu |

### Teknik Dokümantasyon

| Dosya | Açıklama |
|-------|----------|
| [CODING_STANDARDS.md](CODING_STANDARDS.md) | Kod standartları ve iyi pratikler |
| [TEKNOLOJI_KARARLARI.md](TEKNOLOJI_KARARLARI.md) | Teknoloji seçim kararları |

### UML Diyagramları

| Dosya | Açıklama |
|-------|----------|
| [docs/UML/UseCase_Diagram.md](docs/UML/UseCase_Diagram.md) | Kullanım senaryoları diyagramı |
| [docs/UML/Class_Diagram.md](docs/UML/Class_Diagram.md) | Sınıf diyagramı |
| [docs/UML/Sequence_Diagram.md](docs/UML/Sequence_Diagram.md) | Sıralama diyagramı |
| [docs/UML/Activity_Diagram.md](docs/UML/Activity_Diagram.md) | Aktivite diyagramı |
| [docs/UML/ER_Diagram.md](docs/UML/ER_Diagram.md) | Entity-Relationship diyagramı |

### Test ve Planlama Dokümantasyonu

| Dosya | Açıklama |
|-------|----------|
| [docs/Reports/TEST_DOKUMANI.md](docs/Reports/TEST_DOKUMANI.md) | Unit test dokümantasyonu |
| [docs/Reports/MALIYET_KESTIRIM.md](docs/Reports/MALIYET_KESTIRIM.md) | Maliyet kestirim raporu |

---

## Geliştirici

| Alan | Bilgi |
|------|-------|
| **Proje** | YMH 219 Nesne Tabanlı Programlama |
| **Dönem** | 2024-2025 Güz |
| **Üniversite** | Fırat Üniversitesi - Teknoloji Fakültesi |
| **Bölüm** | Yazılım Mühendisliği |
| **Öğrenci No** | 235541078 |
| **Geliştirici** | Mehmet Emin Yılmaz |
| **GitHub** | [@mehmeteminyilmaz](https://github.com/mehmeteminyilmaz) |

---

## Lisans

Bu proje [Apache License 2.0](LICENSE.txt) altında lisanslanmıştır.
