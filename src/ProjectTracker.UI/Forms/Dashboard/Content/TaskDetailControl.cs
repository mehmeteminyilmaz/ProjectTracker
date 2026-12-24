using DevExpress.XtraEditors;
using Microsoft.Extensions.DependencyInjection;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.Core.Enums;
using ProjectTracker.UI.Forms.Dashboard;
using ProjectTracker.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskStatus = ProjectTracker.Core.Enums.TaskStatus;

namespace ProjectTracker.UI.Forms.Dashboard.Content
{
    public partial class TaskDetailControl : UserControl
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;
        private readonly ITeamService _teamService;
        private readonly IGitHubAnalyticsService? _analyticsService;

        private int? _editingTaskId = null; // Edit mode indicator
        private List<TeamMemberDto>? _teamMembers; // Cache for team members

        // Collaboration UI (Comments & Time Tracking)
        private DevExpress.XtraEditors.PanelControl? _pnlCollaboration;
        private ListBox? _lstComments;
        private DevExpress.XtraEditors.TextEdit? _txtNewComment;
        private DevExpress.XtraEditors.SimpleButton? _btnAddComment;
        private DevExpress.XtraEditors.SpinEdit? _spnHours;
        private DevExpress.XtraEditors.TextEdit? _txtTimeNote;
        private DevExpress.XtraEditors.SimpleButton? _btnLogTime;
        private DevExpress.XtraEditors.LabelControl? _lblTotalHours;

        public TaskDetailControl(ITaskService taskService, IProjectService projectService, ITeamService teamService, IGitHubAnalyticsService? analyticsService = null)
        {
            InitializeComponent();
            _taskService = taskService;
            _projectService = projectService;
            _teamService = teamService;
            _analyticsService = analyticsService;

            // Fill ComboBox Enums
            cmbStatus.Properties.Items.AddRange(Enum.GetValues(typeof(TaskStatus)));
            cmbPriority.Properties.Items.AddRange(Enum.GetValues(typeof(Priority)));

            // Set default values
            cmbStatus.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 2; // Medium

            // Events
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            btnBack.Click += BtnCancel_Click;
            
            // Project selection changed - load team members
            lueProject.EditValueChanged += LueProject_EditValueChanged;

            BuildCollaborationPanel();

            this.Load += async (s, e) => await LoadDropdownsAsync();
        }

        public TaskDetailControl()
        {
            InitializeComponent();
        }

        private async System.Threading.Tasks.Task LoadDropdownsAsync()
        {
            try
            {
                // ROL BAZLI PROJE LİSTESİ - Sadece task eklenebilir projeler
                IEnumerable<ProjectDto> projects;
                if (SessionManager.IsAdmin)
                {
                    projects = await _projectService.GetAllAsync();
                }
                else
                {
                    projects = await _projectService.GetUserProjectsAsync(SessionManager.CurrentUserId);
                }
                
                // Sadece aktif projeleri filtrele (Completed ve Cancelled hariç)
                var activeProjects = projects.Where(p => 
                    p.Status != Core.Enums.ProjectStatus.Completed && 
                    p.Status != Core.Enums.ProjectStatus.Cancelled)
                    .OrderBy(p => p.ProjectName)
                    .ToList();
                
                lueProject.Properties.DataSource = activeProjects;
                lueProject.Properties.DisplayMember = "ProjectName";
                lueProject.Properties.ValueMember = "ProjectId";

                // Configure Project LookUpEdit columns
                lueProject.Properties.Columns.Clear();
                lueProject.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ProjectName", "Proje Adı", 250));
                lueProject.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Status", "Durum", 80));
                lueProject.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TeamName", "Takım", 120));
                lueProject.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("EndDate", "Teslim Tarihi", 100) 
                { 
                    FormatString = "dd MMM yyyy", 
                    FormatType = DevExpress.Utils.FormatType.DateTime 
                });

                // Configure Assignee LookUpEdit columns
                lueAssignee.Properties.Columns.Clear();
                lueAssignee.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UserName", "Ad Soyad", 180));
                lueAssignee.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Email", "E-posta", 200));
                lueAssignee.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("RoleName", "Role", 100));
                lueAssignee.Properties.DisplayMember = "UserName";
                lueAssignee.Properties.ValueMember = "UserId";
                lueAssignee.Properties.NullText = "Kişi seçin...";
                lueAssignee.Properties.PopupWidth = 500;
                lueAssignee.Properties.ShowFooter = false;
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Veriler yüklenirken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// When project is selected, load team members for assignee dropdown
        /// </summary>
        private async void LueProject_EditValueChanged(object? sender, EventArgs e)
        {
            await LoadAssigneesForProjectAsync();
        }

        /// <summary>
        /// Load team members for the selected project
        /// </summary>
        private async System.Threading.Tasks.Task LoadAssigneesForProjectAsync()
        {
            try
            {
                if (lueProject.EditValue == null)
                {
                    lueAssignee.Properties.DataSource = null;
                    lueAssignee.EditValue = null;
                    return;
                }

                int projectId = Convert.ToInt32(lueProject.EditValue);
                
                // Get project to find team
                var project = await _projectService.GetProjectByIdAsync(projectId);
                if (project == null || project.TeamId == 0)
                {
                    lueAssignee.Properties.DataSource = null;
                    lueAssignee.EditValue = null;
                    return;
                }

                // Get team members
                _teamMembers = (await _teamService.GetTeamMembersAsync(project.TeamId)).ToList();
                
                lueAssignee.Properties.DataSource = _teamMembers;
                
                // If editing and assignee was set, keep it
                if (_editingTaskId.HasValue && lueAssignee.EditValue != null)
                {
                    // Verify assignee is still in team
                    var assigneeId = Convert.ToInt32(lueAssignee.EditValue);
                    if (!_teamMembers.Any(m => m.UserId == assigneeId))
                    {
                        lueAssignee.EditValue = null;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading assignees: {ex.Message}");
                lueAssignee.Properties.DataSource = null;
            }
        }

        /// <summary>
        /// Load task data for editing mode
        /// </summary>
        public async void LoadTaskForEdit(int taskId)
        {
            try
            {
                _editingTaskId = taskId;
                lblTitle.Text = "Görevi Düzenle";
                btnSave.Text = "Görevi Güncelle";

                var task = await _taskService.GetTaskByIdAsync(taskId);

                txtTaskName.Text = task.TaskName;
                txtDescription.Text = task.Description;
                lueProject.EditValue = task.ProjectId;
                
                // Load assignees for this project first
                await LoadAssigneesForProjectAsync();
                
                // Then set the assignee
                lueAssignee.EditValue = task.AssignedToUserId;
                
                dateStart.DateTime = task.StartDate ?? DateTime.Today;
                dateDue.DateTime = task.DueDate ?? DateTime.Today.AddDays(7);
                
                // Parse string to enum for ComboBoxes
                if (Enum.TryParse<TaskStatus>(task.Status, out var taskStatus))
                    cmbStatus.SelectedItem = taskStatus;
                    
                if (Enum.TryParse<Priority>(task.Priority, out var taskPriority))
                    cmbPriority.SelectedItem = taskPriority;

                // Load related commits panel
                await LoadRelatedCommitsAsync(taskId);
                await LoadCollaborationDataAsync(taskId);
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Görev yüklenirken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Load commits linked to this task
        /// </summary>
        private async System.Threading.Tasks.Task LoadRelatedCommitsAsync(int taskId)
        {
            if (_analyticsService == null)
            {
                pnlRelatedCommits.Visible = false;
                return;
            }

            try
            {
                var commits = await _analyticsService.GetCommitsByTaskAsync(taskId);
                var commitList = commits?.ToList() ?? new List<GitCommitDto>();

                pnlCommitsList.Controls.Clear();

                if (commitList.Count == 0)
                {
                    lblNoCommits.Visible = true;
                    lblCommitsSummary.Text = "Bağlı commit yok";
                }
                else
                {
                    lblNoCommits.Visible = false;

                    int totalAdditions = 0;
                    int totalDeletions = 0;

                    foreach (var commit in commitList.Take(20)) // Max 20 commits
                    {
                        var card = CreateCommitCard(commit);
                        pnlCommitsList.Controls.Add(card);
                        totalAdditions += commit.Additions;
                        totalDeletions += commit.Deletions;
                    }

                    lblCommitsSummary.Text = $"Toplam: {commitList.Count} commit, +{totalAdditions} / -{totalDeletions} satır";
                }

                pnlRelatedCommits.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading commits: {ex.Message}");
                pnlRelatedCommits.Visible = false;
            }
        }

        /// <summary>
        /// Create a visual card for a commit
        /// </summary>
        private Panel CreateCommitCard(GitCommitDto commit)
        {
            var card = new Panel
            {
                Width = 350,
                Height = 70,
                BackColor = Color.FromArgb(30, 42, 58),
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(10)
            };

            // SHA label (short hash)
            var lblSha = new Label
            {
                Text = $"[{commit.ShortSha}]",
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(91, 141, 239),
                Location = new Point(10, 8),
                AutoSize = true
            };

            // Message label
            var message = commit.Message?.Length > 40 
                ? commit.Message.Substring(0, 40) + "..." 
                : commit.Message ?? "No message";
            var lblMessage = new Label
            {
                Text = message,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(248, 250, 252),
                Location = new Point(85, 8),
                Size = new Size(255, 20),
                AutoEllipsis = true
            };

            // Author and date
            var timeAgo = GetTimeAgo(commit.CommitDate);
            var lblAuthor = new Label
            {
                Text = $"{commit.AuthorName ?? "Unknown"} - {timeAgo}",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(10, 30),
                AutoSize = true
            };

            // Lines changed
            var lblLines = new Label
            {
                Text = $"+{commit.Additions} / -{commit.Deletions}",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(10, 48),
                AutoSize = true
            };

            // Color indicator for additions/deletions
            var addColor = commit.Additions > 0 ? Color.FromArgb(34, 197, 94) : Color.FromArgb(100, 116, 139);
            var delColor = commit.Deletions > 0 ? Color.FromArgb(239, 68, 68) : Color.FromArgb(100, 116, 139);

            var lblAdd = new Label
            {
                Text = $"+{commit.Additions}",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = addColor,
                Location = new Point(280, 48),
                AutoSize = true
            };

            var lblDel = new Label
            {
                Text = $"-{commit.Deletions}",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = delColor,
                Location = new Point(315, 48),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { lblSha, lblMessage, lblAuthor, lblAdd, lblDel });

            // Hover effect
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(40, 52, 68);
            card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(30, 42, 58);

            return card;
        }

        /// <summary>
        /// Get human-readable time ago string
        /// </summary>
        private string GetTimeAgo(DateTime date)
        {
            var span = DateTime.UtcNow - date;

            if (span.TotalMinutes < 1) return "just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays}d ago";
            if (span.TotalDays < 30) return $"{(int)(span.TotalDays / 7)}w ago";
            return date.ToString("MMM dd");
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtTaskName.Text))
            {
                FormStyleHelper.ShowWarning("Görev adı zorunludur!");
                txtTaskName.Focus();
                return;
            }

            if (lueProject.EditValue == null)
            {
                FormStyleHelper.ShowWarning("Lütfen bir proje seçin!");
                lueProject.Focus();
                return;
            }

            if (dateStart.DateTime == DateTime.MinValue || dateDue.DateTime == DateTime.MinValue)
            {
                FormStyleHelper.ShowWarning("Lütfen başlangıç ve bitiş tarihlerini seçin!");
                return;
            }

            if (dateDue.DateTime < dateStart.DateTime)
            {
                FormStyleHelper.ShowWarning("Bitiş tarihi başlangıç tarihinden önce olamaz!");
                return;
            }

            try
            {
                if (_editingTaskId.HasValue)
                {
                    // Update existing task
                    var updateDto = new UpdateTaskDto
                    {
                        TaskId = _editingTaskId.Value,
                        TaskName = txtTaskName.Text.Trim(),
                        Description = txtDescription.Text?.Trim(),
                        ProjectId = (int)lueProject.EditValue,
                        AssignedUserId = (int?)lueAssignee.EditValue,
                        StartDate = dateStart.EditValue != null ? dateStart.DateTime : (DateTime?)null,
                        DueDate = dateDue.EditValue != null ? dateDue.DateTime : (DateTime?)null,
                        Status = (TaskStatus)cmbStatus.SelectedItem,
                        Priority = (Priority)cmbPriority.SelectedItem
                    };

                    await _taskService.UpdateTaskAsync(_editingTaskId.Value, updateDto);
                    FormStyleHelper.ShowSuccess("Görev başarıyla güncellendi!");
                }
                else
                {
                    // Create new task
                    var createDto = new CreateTaskDto
                    {
                        TaskName = txtTaskName.Text.Trim(),
                        Description = txtDescription.Text?.Trim(),
                        ProjectId = (int)lueProject.EditValue,
                        AssignedUserId = (int?)lueAssignee.EditValue,
                        StartDate = dateStart.EditValue != null ? dateStart.DateTime : (DateTime?)null,
                        DueDate = dateDue.EditValue != null ? dateDue.DateTime : (DateTime?)null,
                        Status = (TaskStatus)cmbStatus.SelectedItem,
                        Priority = (Priority)cmbPriority.SelectedItem
                    };

                    await _taskService.CreateTaskAsync(createDto);
                    FormStyleHelper.ShowSuccess("Görev başarıyla oluşturuldu!");
                }

                // Navigate back
                GoBack();
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Görev kaydedilirken hata oluştu: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            GoBack();
        }

        private void GoBack()
        {
            var tasksContent = Program.ServiceProvider.GetRequiredService<TasksContent>();
            ((FrmDashboard)this.ParentForm!).LoadContent(tasksContent);
        }

        private void BuildCollaborationPanel()
        {
            this.AutoScroll = true;

            _pnlCollaboration = new DevExpress.XtraEditors.PanelControl
            {
                Name = "pnlCollaboration",
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Location = new Point(pnlRelatedCommits.Left, pnlRelatedCommits.Bottom + 16),
                Size = new Size(Math.Max(pnlRelatedCommits.Width, 680), 255),
                Visible = false
            };
            _pnlCollaboration.Appearance.BackColor = ColorPalette.BackgroundSlateDark;
            _pnlCollaboration.Appearance.Options.UseBackColor = true;

            var lblCollabTitle = new DevExpress.XtraEditors.LabelControl
            {
                Text = "Görev Yorumları ve Süre Kaydı",
                Location = new Point(16, 12),
                Size = new Size(320, 22)
            };
            lblCollabTitle.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCollabTitle.Appearance.ForeColor = ColorPalette.AccentRoyalBlue;
            lblCollabTitle.Appearance.Options.UseFont = true;
            lblCollabTitle.Appearance.Options.UseForeColor = true;

            _lblTotalHours = new DevExpress.XtraEditors.LabelControl
            {
                Text = "Toplam Kayıtlı Süre: 0 saat",
                Location = new Point(440, 14),
                Size = new Size(220, 20)
            };
            _lblTotalHours.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblTotalHours.Appearance.ForeColor = ColorPalette.SuccessGreen;
            _lblTotalHours.Appearance.Options.UseFont = true;
            _lblTotalHours.Appearance.Options.UseForeColor = true;

            _lstComments = new ListBox
            {
                Location = new Point(16, 42),
                Size = new Size(645, 105),
                BackColor = ColorPalette.BackgroundDeepNavy,
                ForeColor = ColorPalette.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F)
            };

            _txtNewComment = new DevExpress.XtraEditors.TextEdit
            {
                Location = new Point(16, 156),
                Size = new Size(515, 28)
            };
            _txtNewComment.Properties.NullValuePrompt = "Görev için yorum yazın...";
            _txtNewComment.Properties.Appearance.BackColor = ColorPalette.BackgroundSlateMedium;
            _txtNewComment.Properties.Appearance.ForeColor = Color.White;
            _txtNewComment.Properties.Appearance.Options.UseBackColor = true;
            _txtNewComment.Properties.Appearance.Options.UseForeColor = true;

            _btnAddComment = new DevExpress.XtraEditors.SimpleButton
            {
                Text = "Yorum Ekle",
                Location = new Point(540, 156),
                Size = new Size(120, 28),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            _btnAddComment.Appearance.BackColor = ColorPalette.AccentRoyalBlue;
            _btnAddComment.Appearance.ForeColor = Color.White;
            _btnAddComment.Appearance.Options.UseBackColor = true;
            _btnAddComment.Appearance.Options.UseForeColor = true;
            _btnAddComment.Click += async (s, e) => await AddCommentAsync();

            _spnHours = new DevExpress.XtraEditors.SpinEdit
            {
                Location = new Point(16, 198),
                Size = new Size(90, 28),
                Value = 1.0m
            };
            _spnHours.Properties.MinValue = 0.25m;
            _spnHours.Properties.MaxValue = 100m;
            _spnHours.Properties.Increment = 0.5m;
            _spnHours.Properties.Appearance.BackColor = ColorPalette.BackgroundSlateMedium;
            _spnHours.Properties.Appearance.ForeColor = Color.White;
            _spnHours.Properties.Appearance.Options.UseBackColor = true;
            _spnHours.Properties.Appearance.Options.UseForeColor = true;

            _txtTimeNote = new DevExpress.XtraEditors.TextEdit
            {
                Location = new Point(116, 198),
                Size = new Size(415, 28)
            };
            _txtTimeNote.Properties.NullValuePrompt = "Çalışma açıklaması (isteğe bağlı)...";
            _txtTimeNote.Properties.Appearance.BackColor = ColorPalette.BackgroundSlateMedium;
            _txtTimeNote.Properties.Appearance.ForeColor = Color.White;
            _txtTimeNote.Properties.Appearance.Options.UseBackColor = true;
            _txtTimeNote.Properties.Appearance.Options.UseForeColor = true;

            _btnLogTime = new DevExpress.XtraEditors.SimpleButton
            {
                Text = "Süre Kaydet",
                Location = new Point(540, 198),
                Size = new Size(120, 28),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            _btnLogTime.Appearance.BackColor = ColorPalette.SuccessGreen;
            _btnLogTime.Appearance.ForeColor = Color.White;
            _btnLogTime.Appearance.Options.UseBackColor = true;
            _btnLogTime.Appearance.Options.UseForeColor = true;
            _btnLogTime.Click += async (s, e) => await LogTimeAsync();

            _pnlCollaboration.Controls.Add(lblCollabTitle);
            _pnlCollaboration.Controls.Add(_lblTotalHours);
            _pnlCollaboration.Controls.Add(_lstComments);
            _pnlCollaboration.Controls.Add(_txtNewComment);
            _pnlCollaboration.Controls.Add(_btnAddComment);
            _pnlCollaboration.Controls.Add(_spnHours);
            _pnlCollaboration.Controls.Add(_txtTimeNote);
            _pnlCollaboration.Controls.Add(_btnLogTime);

            this.Controls.Add(_pnlCollaboration);
        }

        private async System.Threading.Tasks.Task LoadCollaborationDataAsync(int taskId)
        {
            if (_pnlCollaboration == null || _lstComments == null || _lblTotalHours == null) return;

            _pnlCollaboration.Visible = true;
            try
            {
                var comments = (await _taskService.GetTaskCommentsAsync(taskId)).ToList();
                var timeEntries = (await _taskService.GetTaskTimeEntriesAsync(taskId)).ToList();

                _lstComments.Items.Clear();
                if (comments.Count == 0)
                {
                    _lstComments.Items.Add("Henüz yorum eklenmemiş.");
                }
                else
                {
                    foreach (var c in comments)
                    {
                        _lstComments.Items.Add($"[{c.CreatedAt:dd.MM.yyyy HH:mm}] {c.UserName}: {c.CommentText}");
                    }
                }

                var totalHours = timeEntries.Sum(e => e.HoursSpent);
                _lblTotalHours.Text = $"Toplam Kayıtlı Süre: {totalHours:0.##} saat ({timeEntries.Count} kayıt)";
            }
            catch { /* Yorum/süre paneli ana formu engellemesin */ }
        }

        private async System.Threading.Tasks.Task AddCommentAsync()
        {
            if (!_editingTaskId.HasValue || _txtNewComment == null) return;
            var text = _txtNewComment.Text?.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                FormStyleHelper.ShowWarning("Lütfen bir yorum yazın.");
                return;
            }

            try
            {
                await _taskService.AddTaskCommentAsync(_editingTaskId.Value, SessionManager.CurrentUserId, text);
                _txtNewComment.Text = string.Empty;
                await LoadCollaborationDataAsync(_editingTaskId.Value);
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Yorum eklenemedi: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task LogTimeAsync()
        {
            if (!_editingTaskId.HasValue || _spnHours == null || _txtTimeNote == null) return;
            try
            {
                await _taskService.LogTimeAsync(_editingTaskId.Value, SessionManager.CurrentUserId, _spnHours.Value, _txtTimeNote.Text);
                _txtTimeNote.Text = string.Empty;
                await LoadCollaborationDataAsync(_editingTaskId.Value);
                FormStyleHelper.ShowSuccess("Çalışma süresi kaydedildi.");
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Süre kaydedilemedi: {ex.Message}");
            }
        }
    }
}
