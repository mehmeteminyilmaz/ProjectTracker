using DevExpress.XtraEditors;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.UI.Helpers;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectTracker.UI.Forms.Dashboard.Content
{
    /// <summary>
    /// Kota korumalı Google Gemini ücretsiz katman (Free Tier) yapay zeka asistan ekranı.
    /// </summary>
    public class AIAsistanContent : UserControl
    {
        private readonly IAIService _aiService;
        private readonly IProjectService _projectService;
        private readonly ITaskService _taskService;

        private LabelControl _lblQuota = null!;
        private TextEdit _txtApiKey = null!;
        private ComboBoxEdit _cmbModel = null!;
        private ComboBoxEdit _cmbTargetProject = null!;
        private List<ProjectTracker.Business.DTOs.ProjectDto> _projects = new();
        private TextEdit _txtPrompt = null!;
        private MemoEdit _memoOutput = null!;
        private SimpleButton _btnAsk = null!;
        private SimpleButton _btnRisk = null!;
        private SimpleButton _btnSuggest = null!;
        private SimpleButton _btnAddSuggested = null!;
        private SimpleButton _btnSaveKey = null!;
        private SimpleButton _btnClearCache = null!;
        private string _lastSuggestionText = string.Empty;

        public AIAsistanContent(
            IAIService aiService,
            IProjectService projectService,
            ITaskService taskService)
        {
            _aiService = aiService;
            _projectService = projectService;
            _taskService = taskService;

            BuildUI();
            RefreshQuotaLabel();
            _ = LoadTargetProjectsAsync();
        }

        private void BuildUI()
        {
            BackColor = ColorPalette.BackgroundDeepNavy;
            ForeColor = ColorPalette.TextPrimary;
            Padding = new Padding(4);

            // Header
            var lblTitle = new LabelControl
            {
                Text = "Yapay Zeka Asistanı (Gemini Ücretsiz Katman)",
                Location = new Point(0, 4),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(760, 32)
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = ColorPalette.TextPrimary;
            Controls.Add(lblTitle);

            var lblSubtitle = new LabelControl
            {
                Text = "Kota korumalı proje analizi, risk raporu ve otomatik alt görev önerileri",
                Location = new Point(0, 38),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(760, 20)
            };
            lblSubtitle.Appearance.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.Appearance.ForeColor = ColorPalette.TextSecondary;
            Controls.Add(lblSubtitle);

            _lblQuota = new LabelControl
            {
                Text = "",
                Location = new Point(0, 62),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(920, 20)
            };
            _lblQuota.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblQuota.Appearance.ForeColor = ColorPalette.AccentSkyBlue;
            Controls.Add(_lblQuota);

            // API Key Panel
            var pnlConfig = new PanelControl
            {
                Location = new Point(0, 92),
                Size = new Size(980, 64),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            FormStyleHelper.ApplyModernCardStyle(pnlConfig, 8);
            Controls.Add(pnlConfig);

            var lblKey = new LabelControl
            {
                Text = "Gemini API Anahtarı:",
                Location = new Point(14, 22),
                ForeColor = ColorPalette.TextSecondary
            };
            pnlConfig.Controls.Add(lblKey);

            _txtApiKey = new TextEdit
            {
                Location = new Point(142, 18),
                Size = new Size(220, 26)
            };
            _txtApiKey.Properties.PasswordChar = '*';
            _txtApiKey.Properties.NullText = "aistudio.google.com/apikey adresinden ücretsiz alın...";
            FormStyleHelper.ApplyTextEditStyle(_txtApiKey);
            pnlConfig.Controls.Add(_txtApiKey);

            var lblModel = new LabelControl
            {
                Text = "Model:",
                Location = new Point(372, 22),
                ForeColor = ColorPalette.TextSecondary
            };
            pnlConfig.Controls.Add(lblModel);

            _cmbModel = new ComboBoxEdit
            {
                Location = new Point(416, 18),
                Size = new Size(175, 26)
            };
            _cmbModel.Properties.Items.AddRange(new object[]
            {
                "gemini-3.5-flash-lite",
                "gemini-3.1-flash-lite",
                "gemini-2.5-flash-lite",
                "gemini-3.6-flash",
                "gemini-3.8-flash"
            });
            _cmbModel.Text = _aiService.GetQuotaStatus().Model;
            _cmbModel.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            FormStyleHelper.ApplyComboBoxStyle(_cmbModel);
            pnlConfig.Controls.Add(_cmbModel);

            var btnLoadModels = CreateButton("Modelleri Yenile", new Point(600, 16), new Size(116, 30), ColorPalette.BackgroundSlateLight);
            btnLoadModels.ToolTip = "API anahtarınızla erişilebilen güncel Gemini modellerini Google'dan çeker";
            btnLoadModels.Click += async (s, e) => await RefreshModelsFromApiAsync(showFeedback: true);
            pnlConfig.Controls.Add(btnLoadModels);

            _btnSaveKey = CreateButton("Anahtarı Kaydet", new Point(724, 16), new Size(116, 30), ColorPalette.AccentRoyalBlue);
            _btnSaveKey.Click += BtnSaveKey_Click;
            pnlConfig.Controls.Add(_btnSaveKey);

            _btnClearCache = CreateButton("Önbellek Temizle", new Point(848, 16), new Size(118, 30), ColorPalette.BorderSlate);
            _btnClearCache.Click += (s, e) =>
            {
                _aiService.ClearCache();
                RefreshQuotaLabel();
                FormStyleHelper.ShowInfo("Yapay zeka yanıt önbelleği temizlendi.");
            };
            pnlConfig.Controls.Add(_btnClearCache);

            // Action & Prompt Panel
            var pnlPrompt = new PanelControl
            {
                Location = new Point(0, 168),
                Size = new Size(980, 108),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            FormStyleHelper.ApplyModernCardStyle(pnlPrompt, 8);
            Controls.Add(pnlPrompt);

            _txtPrompt = new TextEdit
            {
                Location = new Point(14, 16),
                Size = new Size(810, 32)
            };
            _txtPrompt.Properties.NullText = "Sorunuzu veya görev önerisi istediğiniz proje fikrini yazın... (Örn: Hangi görevler öncelikli?)";
            _txtPrompt.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await RunAskAsync();
                }
            };
            FormStyleHelper.ApplyTextEditStyle(_txtPrompt);
            pnlPrompt.Controls.Add(_txtPrompt);

            _btnAsk = CreateButton("Gönder", new Point(834, 16), new Size(132, 32), ColorPalette.AccentRoyalBlue);
            _btnAsk.Click += async (s, e) => await RunAskAsync();
            pnlPrompt.Controls.Add(_btnAsk);

            _btnRisk = CreateButton("Risk Analizi Oluştur", new Point(14, 60), new Size(172, 34), ColorPalette.WarningOrange);
            _btnRisk.Click += async (s, e) => await RunRiskAnalysisAsync();
            pnlPrompt.Controls.Add(_btnRisk);

            _btnSuggest = CreateButton("Görev Önerisi Al", new Point(196, 60), new Size(156, 34), ColorPalette.SuccessGreen);
            _btnSuggest.Click += async (s, e) => await RunTaskSuggestionAsync();
            pnlPrompt.Controls.Add(_btnSuggest);

            _btnAddSuggested = CreateButton("Önerileri Projeye Ekle", new Point(362, 60), new Size(176, 34), ColorPalette.AccentBlueGlow);
            _btnAddSuggested.ToolTip = "Gemini'nin önerdiği alt görevleri seçilen projeye gerçek görev olarak kaydeder";
            _btnAddSuggested.Enabled = false;
            _btnAddSuggested.Click += async (s, e) => await AddSuggestedTasksToProjectAsync();
            pnlPrompt.Controls.Add(_btnAddSuggested);

            var lblTarget = new LabelControl
            {
                Text = "Hedef:",
                Location = new Point(550, 69),
                ForeColor = ColorPalette.TextSecondary
            };
            pnlPrompt.Controls.Add(lblTarget);

            _cmbTargetProject = new ComboBoxEdit
            {
                Location = new Point(596, 64),
                Size = new Size(370, 26)
            };
            _cmbTargetProject.Properties.NullText = "Hedef proje seçin...";
            _cmbTargetProject.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            FormStyleHelper.ApplyComboBoxStyle(_cmbTargetProject);
            pnlPrompt.Controls.Add(_cmbTargetProject);

            // Output Area
            _memoOutput = new MemoEdit
            {
                Location = new Point(0, 290),
                Size = new Size(980, 370),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Properties = { ReadOnly = true }
            };
            _memoOutput.Properties.Appearance.Font = new Font("Segoe UI", 10F);
            _memoOutput.Text =
                "Merhaba! Ben Project Tracker Yapay Zeka Asistanıyım.\r\n\r\n" +
                "• Yukarıdan ücretsiz Gemini API anahtarınızı kaydedin (https://aistudio.google.com/apikey).\r\n" +
                "• 'Risk Analizi Oluştur' butonuyla veritabanındaki projelerinizi analiz ettirin.\r\n" +
                "• Bir proje fikri yazıp 'Görev Önerisi Al' butonuna tıklayın.\r\n" +
                "• Ya da doğrudan Türkçe sorularınızı yazıp 'Gönder' deyin.";
            FormStyleHelper.ApplyMemoEditStyle(_memoOutput);
            Controls.Add(_memoOutput);

            void LayoutResponsive()
            {
                int w = Math.Max(780, this.ClientSize.Width - 16);
                pnlConfig.Width = w;
                pnlPrompt.Width = w;
                _memoOutput.Width = w;
                _memoOutput.Height = Math.Max(200, this.ClientSize.Height - _memoOutput.Top - 12);

                // Config satırı sağdan sola hizalama (normal ve tam ekranda taşma olmaz)
                int right = w - 14;
                _btnClearCache.Left = right - _btnClearCache.Width;
                _btnSaveKey.Left = _btnClearCache.Left - 8 - _btnSaveKey.Width;
                btnLoadModels.Left = _btnSaveKey.Left - 8 - btnLoadModels.Width;
                _cmbModel.Left = btnLoadModels.Left - 10 - _cmbModel.Width;
                lblModel.Left = _cmbModel.Left - 44;
                _txtApiKey.Left = 142;
                _txtApiKey.Width = Math.Max(120, lblModel.Left - _txtApiKey.Left - 12);

                // Prompt satırı üst (soru kutusu + Gönder)
                _btnAsk.Left = w - 14 - _btnAsk.Width;
                _txtPrompt.Left = 14;
                _txtPrompt.Width = Math.Max(200, _btnAsk.Left - _txtPrompt.Left - 10);

                // Prompt satırı alt (aksiyon butonları + hedef proje seçici)
                lblTarget.Left = _btnAddSuggested.Right + 14;
                _cmbTargetProject.Left = lblTarget.Left + 46;
                _cmbTargetProject.Width = Math.Max(150, w - 14 - _cmbTargetProject.Left);

                pnlConfig.Invalidate();
                pnlPrompt.Invalidate();
            }

            this.Resize += (s, e) => LayoutResponsive();
            this.Load += (s, e) => LayoutResponsive();
            LayoutResponsive();
        }

        private SimpleButton CreateButton(string text, Point loc, Size size, Color bg)
        {
            var btn = new SimpleButton
            {
                Text = text,
                Location = loc,
                Size = size,
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            btn.Appearance.BackColor = bg;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            return btn;
        }

        private async void BtnSaveKey_Click(object? sender, EventArgs e)
        {
            var key = _txtApiKey.Text.Trim();
            var model = _cmbModel.Text.Trim();

            _aiService.UpdateSettings(key, model);
            PersistAISettings(key, model);
            RefreshQuotaLabel();
            await RefreshModelsFromApiAsync(showFeedback: false);
            FormStyleHelper.ShowSuccess("Gemini AI ayarları kaydedildi ve güncel model listesi güncellendi.");
        }

        private async Task RefreshModelsFromApiAsync(bool showFeedback)
        {
            var key = _txtApiKey.Text.Trim();
            if (!string.IsNullOrWhiteSpace(key))
            {
                _aiService.UpdateSettings(key, _cmbModel.Text.Trim());
            }

            if (!_aiService.GetQuotaStatus().IsConfigured)
            {
                if (showFeedback)
                    FormStyleHelper.ShowWarning("Canlı modelleri çekmek için önce Gemini API anahtarınızı girin.");
                return;
            }

            var models = await _aiService.GetAvailableModelsAsync();
            if (models.Count == 0)
            {
                if (showFeedback)
                    FormStyleHelper.ShowWarning("Google API'den model listesi alınamadı. API anahtarınızı ve internet bağlantınızı kontrol edin.");
                return;
            }

            var previous = _cmbModel.Text.Trim();
            _cmbModel.Properties.Items.Clear();
            foreach (var m in models)
            {
                _cmbModel.Properties.Items.Add(m);
            }

            if (models.Contains(previous, StringComparer.OrdinalIgnoreCase))
            {
                _cmbModel.Text = previous;
            }
            else
            {
                _cmbModel.Text = models[0];
                _aiService.UpdateSettings(_txtApiKey.Text.Trim(), models[0]);
                PersistAISettings(_txtApiKey.Text.Trim(), models[0]);
            }

            RefreshQuotaLabel();
            if (showFeedback)
            {
                FormStyleHelper.ShowSuccess($"{models.Count} güncel Gemini modeli başarıyla getirildi.");
            }
        }

        private void PersistAISettings(string apiKey, string model)
        {
            var targets = new[]
            {
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "appsettings.json"))
            };

            foreach (var path in targets.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    if (!File.Exists(path)) continue;

                    var node = JsonNode.Parse(File.ReadAllText(path)) as JsonObject ?? new JsonObject();
                    var aiNode = node["AI"] as JsonObject ?? new JsonObject();
                    if (!string.IsNullOrWhiteSpace(apiKey))
                        aiNode["ApiKey"] = apiKey;
                    aiNode["Model"] = model;
                    node["AI"] = aiNode;

                    File.WriteAllText(path, node.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
                }
                catch
                {
                    // Çalışma zamanı ayarı zaten bellekte güncellendi
                }
            }
        }

        private async Task RunAskAsync()
        {
            var question = _txtPrompt.Text.Trim();
            if (string.IsNullOrWhiteSpace(question))
            {
                FormStyleHelper.ShowWarning("Lütfen bir soru yazın.");
                return;
            }

            await ExecuteAICallAsync(async () =>
            {
                var context = await BuildProjectSummaryContextAsync();
                return await _aiService.AskAsync(question, context);
            });
        }

        private async Task RunRiskAnalysisAsync()
        {
            await ExecuteAICallAsync(async () =>
            {
                var context = await BuildProjectSummaryContextAsync();
                return await _aiService.AnalyzeRisksAsync(context);
            });
        }

        private async Task RunTaskSuggestionAsync()
        {
            var idea = _txtPrompt.Text.Trim();
            if (string.IsNullOrWhiteSpace(idea))
            {
                FormStyleHelper.ShowWarning("Lütfen üst kutuya görev önerisi istediğiniz proje adını veya fikrini yazın.");
                return;
            }

            await ExecuteAICallAsync(async () =>
            {
                var res = await _aiService.SuggestTasksAsync(idea, idea);
                if (res.Success)
                {
                    _lastSuggestionText = res.Content;
                    _btnAddSuggested.Enabled = true;
                }
                return res;
            });
        }

        private async Task LoadTargetProjectsAsync()
        {
            try
            {
                _projects = (await _projectService.GetAllAsync()).ToList();
                _cmbTargetProject.Properties.Items.Clear();
                foreach (var p in _projects)
                {
                    _cmbTargetProject.Properties.Items.Add(p.ProjectName);
                }
                if (_projects.Count > 0)
                {
                    _cmbTargetProject.SelectedIndex = 0;
                }
            }
            catch
            {
                // Proje listesi yüklenemezse kullanıcıya ekleme anında uyarı verilir
            }
        }

        private async Task AddSuggestedTasksToProjectAsync()
        {
            if (string.IsNullOrWhiteSpace(_lastSuggestionText))
            {
                FormStyleHelper.ShowWarning("Önce 'Görev Önerisi Al' butonuna tıklayarak görev önerisi üretin.");
                return;
            }

            if (_projects.Count == 0)
            {
                _projects = (await _projectService.GetAllAsync()).ToList();
            }

            var selectedIndex = _cmbTargetProject.SelectedIndex;
            var targetProject = (selectedIndex >= 0 && selectedIndex < _projects.Count)
                ? _projects[selectedIndex]
                : _projects.FirstOrDefault();
            if (targetProject == null)
            {
                FormStyleHelper.ShowWarning("Önce en az bir proje oluşturmalısınız.");
                return;
            }

            var lines = _lastSuggestionText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(l => l.TrimStart().StartsWith("-") || l.TrimStart().StartsWith("•"))
                .Take(7)
                .ToList();

            if (lines.Count == 0)
            {
                FormStyleHelper.ShowWarning("Eklenebilir madde formatında görev bulunamadı.");
                return;
            }

            if (!FormStyleHelper.ShowQuestion(
                $"{lines.Count} önerilen görev '{targetProject.ProjectName}' projesine eklensin mi?"))
            {
                return;
            }

            SetBusy(true);
            int added = 0;
            try
            {
                foreach (var raw in lines)
                {
                    var clean = raw.TrimStart('-', '•', ' ', '*').Trim();
                    var priority = clean.Contains("Kritik", StringComparison.OrdinalIgnoreCase) ? ProjectTracker.Core.Enums.Priority.Critical
                                 : clean.Contains("Yüksek", StringComparison.OrdinalIgnoreCase) ? ProjectTracker.Core.Enums.Priority.High
                                 : clean.Contains("Düşük", StringComparison.OrdinalIgnoreCase) ? ProjectTracker.Core.Enums.Priority.Low
                                 : ProjectTracker.Core.Enums.Priority.Medium;

                    var name = clean;
                    var closeBracket = clean.IndexOf(']');
                    if (closeBracket >= 0 && closeBracket + 1 < clean.Length)
                        name = clean[(closeBracket + 1)..].Trim();
                    var openParen = name.IndexOf("(Tahmini", StringComparison.OrdinalIgnoreCase);
                    if (openParen > 0)
                        name = name[..openParen].Trim();
                    if (name.Length > 180)
                        name = name[..180];
                    if (string.IsNullOrWhiteSpace(name))
                        continue;

                    await _taskService.CreateTaskAsync(new ProjectTracker.Business.DTOs.CreateTaskDto
                    {
                        ProjectId = targetProject.ProjectId,
                        TaskName = name,
                        Description = "Gemini Yapay Zeka Asistanı tarafından önerildi.",
                        Priority = priority,
                        Status = ProjectTracker.Core.Enums.TaskStatus.Pending,
                        StartDate = DateTime.Today,
                        DueDate = DateTime.Today.AddDays(7)
                    });
                    added++;
                }

                _btnAddSuggested.Enabled = false;
                FormStyleHelper.ShowSuccess($"{added} görev '{targetProject.ProjectName}' projesine başarıyla eklendi!");
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Görevler eklenirken hata oluştu: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task ExecuteAICallAsync(Func<Task<ProjectTracker.Business.DTOs.AI.AIResponseDto>> call)
        {
            SetBusy(true);
            _memoOutput.Text = "Gemini yanıtı hazırlanıyor...";
            try
            {
                var res = await call();
                if (res.Success)
                {
                    var badge = res.FromCache ? "[ÖNBELLEKTEN — Kota Harcanmadı]\r\n\r\n" : "[CANLI GEMINI YANITI]\r\n\r\n";
                    _memoOutput.Text = badge + res.Content;
                }
                else
                {
                    _memoOutput.Text = $"⚠️ {res.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                _memoOutput.Text = $"⚠️ Hata: {ex.Message}";
            }
            finally
            {
                SetBusy(false);
                RefreshQuotaLabel();
            }
        }

        private async Task<string> BuildProjectSummaryContextAsync()
        {
            var projects = (await _projectService.GetAllAsync()).Take(10).ToList();
            var tasks = (await _taskService.GetAllTasksAsync()).Take(25).ToList();

            var sb = new StringBuilder();
            sb.AppendLine($"Toplam Proje: {projects.Count}, Toplam Görev: {tasks.Count}");
            foreach (var p in projects)
            {
                sb.AppendLine($"- Proje: {p.ProjectName} | Durum: {TurkishTextHelper.TranslateStatus(p.Status.ToString())} | İlerleme: %{p.CompletionPercentage:0} | Bütçe: {p.Budget ?? 0}");
            }
            sb.AppendLine("Öne Çıkan Görevler:");
            foreach (var t in tasks.Take(12))
            {
                sb.AppendLine($"- {t.TaskName} | Durum: {TurkishTextHelper.TranslateStatus(t.Status)} | Öncelik: {TurkishTextHelper.TranslatePriority(t.Priority)}");
            }
            return sb.ToString();
        }

        private void SetBusy(bool busy)
        {
            _btnAsk.Enabled = !busy;
            _btnRisk.Enabled = !busy;
            _btnSuggest.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void RefreshQuotaLabel()
        {
            var q = _aiService.GetQuotaStatus();
            var keyStatus = q.IsConfigured ? "Bağlı" : "API Anahtarı Yok";
            _lblQuota.Text =
                $"Durum: {keyStatus}  |  Model: {q.Model}  |  Kalan Dakikalık Kota: {q.RemainingRequestsThisMinute}/{q.MaxRequestsPerMinute}  |  Önbellek: {q.CacheEntryCount} kayıt";
            _lblQuota.Appearance.ForeColor = q.IsConfigured ? ColorPalette.SuccessGreen : ColorPalette.WarningOrange;
        }
    }
}
