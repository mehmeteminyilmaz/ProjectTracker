# PROJECT TRACKER - CODING STANDARDS

Bu dokümanda ProjectTracker projesi için kullanılan kod standartları belirtilmiştir.

---

## İÇİNDEKİLER

1. [Genel Standartlar](#-genel-standartlar)
2. [İsimlendirme Kuralları](#-isimlendirme-kuralları)
3. [Color Palette](#-color-palette)
4. [Form İsimlendirmeleri](#-form-isimlendirmeleri)
5. [DevExpress Kontrol İsimlendirmeleri](#-devexpress-kontrol-isimlendirmeleri)
6. [Service Katmanı Standartları](#-service-katmanı-standartları)
7. [Web API Standartları](#-web-api-standartları)
8. [E-posta Servisi Standartları](#-e-posta-servisi-standartları)
9. [Mesaj Kutusu Kullanımı](#-mesaj-kutusu-kullanımı)
10. [Async/Await Kuralları](#-asyncawait-kuralları)
11. [Exception Handling](#-exception-handling)
12. [Veritabanı Standartları](#-veritabanı-standartları)

---

## GENEL STANDARTLAR

### Proje Yapısı

```
ProjectTracker/
├── ProjectTracker.Core/        → Domain Layer (Entities, Enums, Interfaces)
├── ProjectTracker.Data/        → Data Access Layer (Context, Repositories, Migrations)
├── ProjectTracker.Business/    → Business Logic Layer (Services, DTOs, Validators)
├── ProjectTracker.UI/          → Presentation Layer (Forms, Helpers)
└── ProjectTracker.Tests/       → Unit Tests
```

### Katman Bağımlılıkları

```
UI → Business → Data → Core
     ↓
   Core (tüm katmanlar Core'a bağımlı olabilir)
```

---

## İSİMLENDİRME KURALLARI

### Class İsimleri
- **PascalCase** kullanılır

```csharp
[Tamamlandı] DOĞRU:
public class ProjectService { }
public class TeamMemberDto { }
public class AuditLogService { }

[Kapsam Dışı] YANLIŞ:
public class projectService { }
public class teamMemberDTO { }
```

### Method İsimleri
- **PascalCase** kullanılır
- Async metodlar **Async** suffix alır

```csharp
[Tamamlandı] DOĞRU:
public async Task<ProjectDto> GetProjectByIdAsync(int projectId)
public void CalculateRiskScore()
public async Task LoadTeamsAsync()

[Kapsam Dışı] YANLIŞ:
public async Task<ProjectDto> getProject(int id)
public void calc()
```

### Property İsimleri
- **PascalCase** kullanılır

```csharp
[Tamamlandı] DOĞRU:
public string ProjectName { get; set; }
public int TeamId { get; set; }
public bool IsActive { get; set; }

[Kapsam Dışı] YANLIŞ:
public string projectName { get; set; }
public int team_id { get; set; }
```

### Private Değişkenler
- **_** (underscore) ile başlar
- **camelCase** kullanılır

```csharp
[Tamamlandı] DOĞRU:
private readonly IProjectService _projectService;
private readonly ITeamService _teamService;
private List<ProjectDto> _allProjects;
private bool _isEditMode;

[Kapsam Dışı] YANLIŞ:
private IProjectService projectService;
private List<ProjectDto> AllProjects;
```

### Parametreler ve Local Değişkenler
- **camelCase** kullanılır

```csharp
[Tamamlandı] DOĞRU:
public void UpdateProject(int projectId, string projectName)
var filteredTasks = tasks.Where(t => t.Status == "Active");
int completionPercentage = CalculateCompletion();

[Kapsam Dışı] YANLIŞ:
public void UpdateProject(int ProjectId, string project_name)
var FilteredTasks = tasks.Where(t => t.Status == "Active");
```

---

## COLOR PALETTE

### Renk Yönetimi

Proje genelinde tutarlı renk kullanımı için `ColorPalette.cs` helper class kullanılır:

```csharp
using ProjectTracker.UI.Helpers;

// [Tamamlandı] DOĞRU - ColorPalette kullan
this.BackColor = ColorPalette.BackgroundDeepNavy;
panel.BackColor = ColorPalette.BackgroundSlateDark;
btnSave.Appearance.BackColor = ColorPalette.AccentRoyalBlue;
lblTitle.ForeColor = ColorPalette.TextPrimary;

// [Kapsam Dışı] YANLIŞ - Hardcoded renk kullanma
this.BackColor = Color.FromArgb(26, 31, 38);
panel.BackColor = Color.FromArgb(36, 43, 61);
```

### Ana Renk Kategorileri

#### Background Colors
| Renk | Hex | Kullanım |
|------|-----|----------|
| `BackgroundDeepNavy` | #1A1F26 | Form arka planları |
| `BackgroundSlateDark` | #242B3D | Kart ve paneller |
| `BackgroundSlateMedium` | #1E2A3A | Input kontrolları |
| `BorderSlate` | #334155 | Border ve ayırıcılar |

#### Accent Colors
| Renk | Hex | Kullanım |
|------|-----|----------|
| `AccentRoyalBlue` | #5B8DEF | Primary butonlar |
| `AccentSkyBlue` | #7BA8F7 | Hover durumları |

#### Semantic Colors
| Renk | Hex | Kullanım |
|------|-----|----------|
| `SuccessGreen` | #22C55E | Başarılı işlemler |
| `WarningOrange` | #F59E0B | Uyarılar |
| `DangerRed` | #EF4444 | Hatalar, silme |
| `InfoBlue` | #3B82F6 | Bilgi mesajları |

#### Text Colors
| Renk | Hex | Kullanım |
|------|-----|----------|
| `TextPrimary` | #F8FAFC | Başlıklar |
| `TextSecondary` | #CBD5E1 | Label'lar |
| `TextMuted` | #64748B | Disabled |

### Helper Methods

```csharp
// Priority rengi
Color priorityColor = ColorPalette.GetPriorityColor(Priority.High);

// Status rengi
Color statusColor = ColorPalette.GetStatusColor(ProjectStatus.Active);
```

---

## FORM İSİMLENDİRMELERİ

### Form Class İsimleri
- **Frm** prefix kullanılır

```csharp
[Tamamlandı] DOĞRU:
public partial class FrmLogin : XtraForm
public partial class FrmDashboard : XtraForm
public partial class FrmPendingWaitlist : XtraForm
public partial class FrmMessage : XtraForm

[Kapsam Dışı] YANLIŞ:
public partial class LoginForm : XtraForm
public partial class Dashboard : XtraForm
```

### UserControl Class İsimleri
- **Prefix kullanılmaz**
- **Content** veya **Control** suffix kullanılır

```csharp
[Tamamlandı] DOĞRU:
public partial class DashboardContent : UserControl      // Liste/Ana içerik
public partial class ProjectsContent : UserControl       // Liste içeriği
public partial class ProjectDetailControl : UserControl  // Detay/Edit formu
public partial class TasksContent : UserControl          // Liste + Kanban
public partial class ReportsContent : UserControl        // Raporlar
public partial class GitHubContent : UserControl         // GitHub Analytics
public partial class UserSettingsContent : UserControl   // Kullanıcı ayarları

[Kapsam Dışı] YANLIŞ:
public partial class FrmProjectsContent : UserControl    // UserControl'de Frm kullanma
public partial class ucProjects : UserControl            // Anlaşılmaz kısaltma
```

---

## DEVEXPRESS KONTROL İSİMLENDİRMELERİ

### Standart Prefix'ler

| Kontrol Tipi | Prefix | Örnek |
|--------------|--------|-------|
| SimpleButton | btn | `btnSave`, `btnCancel`, `btnDelete` |
| TextEdit | txt | `txtProjectName`, `txtSearch` |
| MemoEdit | memo | `memoDescription` |
| DateEdit | date | `dateStartDate`, `dateEndDate` |
| LookUpEdit | lue | `lueManager`, `lueTeam` |
| ComboBoxEdit | cmb | `cmbStatus`, `cmbPriority`, `cmbProjectFilter` |
| GridControl | grd | `grdProjects`, `grdTasks` |
| GridView | gridView | `gridView1` |
| CheckEdit | chk | `chkIsActive` |
| SpinEdit | spin | `spinBudget` |
| LabelControl | lbl | `lblTitle`, `lblSubtitle` |
| PanelControl | pnl | `pnlHeader`, `pnlFilters` |
| FlowLayoutPanel | pnl | `pnlTasksList`, `pnlCommitsList` |
| ChartControl | chart | `chartCommitTrend` |
| LayoutView | layoutView | `layoutViewTasks` |

### Örnek Form Yapısı

```csharp
public partial class ProjectDetailControl : UserControl
{
    // Private fields
    private readonly IProjectService _projectService;
    private readonly ITeamService _teamService;
    private ProjectDto? _currentProject;
    private bool _isEditMode;
    
    // Constructor with DI
    public ProjectDetailControl(IProjectService projectService, ITeamService teamService)
    {
        InitializeComponent();
        _projectService = projectService;
        _teamService = teamService;
        
        SetupEventHandlers();
        SetupForm();
        
        this.Load += async (s, e) => await LoadTeamsAsync();
    }
}
```

---

## GÖRSEL KART OLUŞTURMA (FlowLayoutPanel)

### Neden FlowLayoutPanel?

DevExpress LayoutView yerine FlowLayoutPanel kullanılması önerilir çünkü:
- Daha iyi dark theme desteği
- Tam kontrol üzerinde özelleştirme
- Hover efektleri kolayca eklenebilir
- Renk ve stil tutarlılığı

### Standart Kart Yapısı

```csharp
private Panel CreateTaskCard(TaskDto task)
{
    var card = new Panel
    {
        Width = 405,
        Height = 85,
        BackColor = Color.FromArgb(30, 42, 58),  // BackgroundSlateMedium
        Margin = new Padding(0, 0, 0, 8),
        Padding = new Padding(12)
    };

    // Başlık
    var lblName = new Label
    {
        Text = task.TaskName,
        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
        ForeColor = Color.FromArgb(248, 250, 252),  // TextPrimary
        Location = new Point(12, 10),
        AutoSize = true
    };

    // Status badge
    var statusColor = GetStatusColor(task.Status);
    var lblStatus = new Label
    {
        Text = task.Status,
        Font = new Font("Segoe UI", 8F, FontStyle.Bold),
        ForeColor = statusColor,
        BackColor = Color.FromArgb(30, statusColor),
        Location = new Point(12, 35),
        AutoSize = true,
        Padding = new Padding(6, 2, 6, 2)
    };

    card.Controls.AddRange(new Control[] { lblName, lblStatus });

    // Hover efekti
    card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(40, 52, 68);
    card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(30, 42, 58);

    return card;
}
```

### FlowLayoutPanel Ayarları

```csharp
pnlTasksList.AutoScroll = true;
pnlTasksList.BackColor = Color.FromArgb(36, 43, 61);
pnlTasksList.FlowDirection = FlowDirection.TopDown;
pnlTasksList.WrapContents = false;
```

---

## SERVICE KATMANI STANDARTLARI

### Service Class Yapısı

```csharp
public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAuditLogService _auditLogService;
    private readonly ICurrentUserService _currentUserService;

    public ProjectService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAuditLogService auditLogService,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _auditLogService = auditLogService;
        _currentUserService = currentUserService;
    }
}
```

### Audit Log Kullanımı

Audit log çağrıları **fire-and-forget** yapılmalıdır (DbContext concurrency hatası önlemek için):

```csharp
// [Tamamlandı] DOĞRU - Fire-and-forget
await _unitOfWork.SaveChangesAsync();

_ = System.Threading.Tasks.Task.Run(async () =>
{
    try
    {
        await _auditLogService.LogActivityAsync(
            ActivityType.ProjectCreated,
            "Projects",
            project.ProjectId,
            _currentUserService.CurrentUserId,
            teamId: project.TeamId);
    }
    catch { /* Ignore audit log errors */ }
});

// [Kapsam Dışı] YANLIŞ - Direkt await
await _unitOfWork.SaveChangesAsync();
await _auditLogService.LogActivityAsync(...); // DbContext hatası verebilir!
```

### GitHub Service Kullanımı

```csharp
// [Tamamlandı] DOĞRU - Optional dependency injection
public ProjectDetailControl(
    IProjectService projectService, 
    ITeamService teamService, 
    ProjectDto? project = null, 
    ITaskService? taskService = null)  // Optional
{
    _taskService = taskService;
    // ...
}

// Null check ile kullanım
if (_taskService != null)
{
    var tasks = await _taskService.GetTasksByProjectsAsync(new[] { projectId });
}
```

---

## WEB API STANDARTLARI

### Controller Yapısı

```csharp
[ApiController]
[Route("api/[controller]")]
public class InvitationsController : ControllerBase
{
    private readonly InvitationDbContext _context;

    public InvitationsController(InvitationDbContext context)
    {
        _context = context;
    }

    [HttpGet("validate")]
    public async Task<IActionResult> ValidateInvitation([FromQuery] string token)
    {
        // Implementation
    }

    [HttpPost("accept")]
    public async Task<IActionResult> AcceptInvitation([FromBody] TokenRequest request)
    {
        // Implementation
    }
}
```

### Response Formatları

```csharp
// [Tamamlandı] DOĞRU - Tutarlı response format
return Ok(new { isValid = true, teamName = "...", message = "..." });
return Ok(new { success = true, message = "İşlem başarılı." });
return BadRequest(new { success = false, message = "Hata mesajı." });
return StatusCode(500, new { success = false, message = ex.Message });

// [Kapsam Dışı] YANLIŞ - Tutarsız format
return Ok("Success");
return BadRequest("Error");
```

### CORS Yapılandırması

```csharp
// Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

### Veritabanı Başlatma

```csharp
// [Tamamlandı] DOĞRU - Try-catch ile
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<InvitationDbContext>();
    db.Database.EnsureCreated();
}
catch (Exception ex)
{
    Console.WriteLine($"Database initialization failed: {ex.Message}");
}
```

---

## E-POSTA SERVİSİ STANDARTLARI

### EmailService Yapısı

```csharp
public class EmailService
{
    private readonly SmtpClient _smtpClient;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly bool _isEnabled;
    private readonly string _invitationBaseUrl;

    public EmailService(IConfiguration configuration)
    {
        _isEnabled = bool.Parse(configuration["Email:Enabled"] ?? "false");
        _invitationBaseUrl = configuration["AppSettings:InvitationBaseUrl"] 
            ?? "https://mehmeteminyilmaz.github.io/projecttracker/accept-invite.html";
        // ...
    }
}
```

### E-posta Gönderimi

```csharp
// [Tamamlandı] DOĞRU - Async ve try-catch ile
public async Task<bool> SendEmailAsync(string to, string subject, string body)
{
    if (!_isEnabled)
    {
        Debug.WriteLine(" Email disabled, skipping...");
        return true;
    }

    try
    {
        var message = new MailMessage(_fromEmail, to, subject, body)
        {
            IsBodyHtml = true
        };
        
        await _smtpClient.SendMailAsync(message);
        Debug.WriteLine($"[Tamamlandı] EMAIL SENT: To={to}, Subject={subject}");
        return true;
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"[Kapsam Dışı] EMAIL FAILED: {ex.Message}");
        return false;
    }
}
```

### RemoteInvitationService Kullanımı

```csharp
// [Tamamlandı] DOĞRU - Enabled kontrolü ile
public async Task<bool> SendInvitationToRemoteAsync(...)
{
    if (!_isEnabled)
    {
        Debug.WriteLine(" Remote API disabled, skipping...");
        return true;  // Disabled ise başarılı say
    }

    try
    {
        var response = await _httpClient.PostAsJsonAsync(url, payload);
        return response.IsSuccessStatusCode;
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"[Kapsam Dışı] Remote API error: {ex.Message}");
        return false;  // Hata olsa bile uygulama devam etsin
    }
}
```

### appsettings.json Yapılandırması

```json
{
  "Email": {
    "Enabled": true,
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "Username": "email@gmail.com",
    "Password": "xxxx xxxx xxxx xxxx",
    "FromEmail": "email@gmail.com",
    "FromName": "ProjectTracker",
    "EnableSsl": true
  },
  "RemoteApi": {
    "Enabled": true,
    "BaseUrl": "http://localhost:5000/api"
  },
  "AppSettings": {
    "InvitationBaseUrl": "https://mehmeteminyilmaz.github.io/projecttracker/accept-invite.html"
  }
}
```

---

## MESAJ KUTUSU KULLANIMI

### FormStyleHelper Metodları

**XtraMessageBox.Show() kullanmayın!** Bunun yerine `FormStyleHelper` metodlarını kullanın:

```csharp
using ProjectTracker.UI.Helpers;

// [Tamamlandı] DOĞRU - FormStyleHelper kullan
FormStyleHelper.ShowSuccess("Project created successfully!");
FormStyleHelper.ShowError($"Error: {ex.Message}");
FormStyleHelper.ShowWarning("You don't have permission.");
FormStyleHelper.ShowInfo("Operation completed.");

if (FormStyleHelper.ShowQuestion("Are you sure you want to delete?"))
{
    await DeleteAsync();
}

// [Kapsam Dışı] YANLIŞ - XtraMessageBox kullanma
XtraMessageBox.Show("Success!", "Info", MessageBoxButtons.OK);
MessageBox.Show("Error occurred");
```

### Mevcut Metodlar

| Metod | Kullanım |
|-------|----------|
| `ShowSuccess(message)` | Başarılı işlemler |
| `ShowError(message)` | Hata mesajları |
| `ShowWarning(message)` | Uyarılar |
| `ShowInfo(message)` | Bilgi mesajları |
| `ShowQuestion(message)` | Yes/No sorusu (bool döner) |
| `ShowQuestionWithCancel(message)` | Yes/No/Cancel sorusu |
| `ShowDeleteConfirmation(itemName)` | Silme onayı |
| `ShowSaveConfirmation()` | Kaydetme onayı |

---

## ASYNC/AWAIT KURALLARI

### Async Void Metodlar

Async void metodlar **sadece event handler'larda** kullanılmalı ve **mutlaka try-catch** içermelidir:

```csharp
// [Tamamlandı] DOĞRU
private async void btnSave_Click(object sender, EventArgs e)
{
    try
    {
        await SaveProjectAsync();
        FormStyleHelper.ShowSuccess("Saved!");
    }
    catch (Exception ex)
    {
        FormStyleHelper.ShowError($"Error: {ex.Message}");
    }
}

// [Kapsam Dışı] YANLIŞ - Try-catch yok
private async void btnSave_Click(object sender, EventArgs e)
{
    await SaveProjectAsync(); // Exception yakalanmaz!
}
```

### Load Event Kullanımı

Constructor'da fire-and-forget yerine Load event kullanın:

```csharp
// [Tamamlandı] DOĞRU
public ProjectsContent(IProjectService projectService)
{
    InitializeComponent();
    _projectService = projectService;
    
    this.Load += async (s, e) => await LoadProjectsAsync();
}

// [Kapsam Dışı] YANLIŞ - Fire-and-forget
public ProjectsContent(IProjectService projectService)
{
    InitializeComponent();
    _projectService = projectService;
    
    _ = LoadProjectsAsync(); // Hata yakalanmaz!
}
```

---

## EXCEPTION HANDLING

### Standart Yapı

```csharp
try
{
    Cursor = Cursors.WaitCursor;
    btnSave.Enabled = false;
    
    await _projectService.CreateProjectAsync(dto);
    
    FormStyleHelper.ShowSuccess("Project created!");
    NavigateBack();
}
catch (ValidationException vex)
{
    FormStyleHelper.ShowWarning($"Validation: {vex.Message}");
}
catch (UnauthorizedAccessException)
{
    FormStyleHelper.ShowWarning("You don't have permission.");
}
catch (Exception ex)
{
    FormStyleHelper.ShowError($"Error: {ex.Message}");
}
finally
{
    Cursor = Cursors.Default;
    btnSave.Enabled = true;
}
```

---

## VERİTABANI STANDARTLARI

### Veritabanı Adı
```
DboProjectTracker
```

### Tablo İsimleri
- **PascalCase** ve **çoğul**

```sql
[Tamamlandı] DOĞRU: Users, Projects, Tasks, Teams, TeamMembers, AuditLogs
[Kapsam Dışı] YANLIŞ: user, project, task, team_member
```

### Kolon İsimleri
- **PascalCase**

```sql
[Tamamlandı] DOĞRU: ProjectId, ProjectName, TeamId, CreatedAt, IsActive
[Kapsam Dışı] YANLIŞ: project_id, projectName, created_at
```

### Foreign Key İsimleri
- **[TableName]Id** formatı

```csharp
public int ProjectId { get; set; }  // Projects tablosuna FK
public int TeamId { get; set; }     // Teams tablosuna FK
public int CreatedByUserId { get; set; } // Users tablosuna FK
```

---

## [Tamamlandı] KOD YAZMA ÖNCESİ KONTROL LİSTESİ

- [ ] Class isimleri PascalCase mi?
- [ ] Method isimleri PascalCase mi?
- [ ] Async metodlar "Async" suffix'i var mı?
- [ ] Private değişkenler _ ile başlıyor mu?
- [ ] ColorPalette kullanılıyor mu (hardcoded renk yok)?
- [ ] FormStyleHelper mesaj metodları kullanılıyor mu?
- [ ] Async void metodlarda try-catch var mı?
- [ ] Audit log fire-and-forget yapılıyor mu?
- [ ] DevExpress kontroller doğru prefix ile mi?
- [ ] XML comments var mı?
- [ ] FlowLayoutPanel kartlarında hover efekti var mı?
- [ ] Optional dependency'ler null check yapılıyor mu?

---

**Proje:** ProjectTracker - Smart Project Management System  
**Color Theme:** Modern Slate Blue (ColorPalette.cs)
