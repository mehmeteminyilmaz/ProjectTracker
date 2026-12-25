using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.Core.Enums;
using ProjectTracker.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectTracker.UI.Forms.Dashboard.Content
{
    /// <summary>
    /// Projects content UserControl - Displays all projects with filtering
    /// </summary>
    public partial class ProjectsContent : UserControl
    {
        #region Fields

        private readonly IProjectService _projectService;
        private readonly ITeamService _teamService;
        private readonly ITaskService? _taskService;
        private List<ProjectDto> _allProjects;
        private List<ProjectDto> _filteredProjects;

        #endregion


        #region Constructor

        /// <summary>
        /// Initializes a new instance of the ProjectsContent class
        /// </summary>
        /// <param name="projectService">Project service instance</param>
        /// <param name="teamService">Team service instance</param>
        /// <param name="taskService">Task service instance (optional)</param>
        public ProjectsContent(IProjectService projectService, ITeamService teamService, ITaskService? taskService = null)
        {
            InitializeComponent();
            _projectService = projectService;
            _teamService = teamService;
            _taskService = taskService;

            // Initialize
            SetupGrid();
            SetupEventHandlers();

            // Load data when control is loaded
            this.Load += async (s, e) => await LoadProjectsAsync();
        }

        /// <summary>
        /// Parameterless constructor for Designer
        /// </summary>
        public ProjectsContent()
        {
            InitializeComponent();
        }

        #endregion


        #region Setup Methods

        /// <summary>
        /// Setup grid columns and appearance
        /// </summary>
        private void SetupGrid()
        {
            // Get GridView
            var gridView = grdProjects.MainView as GridView;
            if (gridView == null) return;

            // Setup action buttons with colors - no background
            repositoryItemButtonEdit.Buttons.Clear();
            repositoryItemButtonEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph) { 
                    Caption = "✎", 
                    ToolTip = "Projeyi Düzenle", 
                    Width = 28
                },
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph) { 
                    Caption = "✕", 
                    ToolTip = "Projeyi Sil", 
                    Width = 28
                }
            });
            repositoryItemButtonEdit.Buttons[0].Appearance.ForeColor = Color.FromArgb(91, 141, 239);
            repositoryItemButtonEdit.Buttons[0].Appearance.BackColor = Color.Transparent;
            repositoryItemButtonEdit.Buttons[0].Appearance.Options.UseBackColor = true;
            repositoryItemButtonEdit.Buttons[1].Appearance.ForeColor = Color.FromArgb(220, 80, 80);
            repositoryItemButtonEdit.Buttons[1].Appearance.BackColor = Color.Transparent;
            repositoryItemButtonEdit.Buttons[1].Appearance.Options.UseBackColor = true;
            
            // Assign the event handler for action buttons
            repositoryItemButtonEdit.ButtonClick += ActionButtonsRepository_ButtonClick;

            // Custom draw for Status column
            gridView.CustomDrawCell += gridView1_CustomDrawCell;

            // Translate status/priority display text to Turkish (FIX-6)
            gridView.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Column.FieldName == "Status")
                    e.DisplayText = TurkishTextHelper.TranslateStatus(e.Value?.ToString());
                else if (e.Column.FieldName == "Priority")
                    e.DisplayText = TurkishTextHelper.TranslatePriority(e.Value?.ToString());
            };

            // Row click event
            gridView.RowClick += gridView1_RowClick;
        }

        /// <summary>
        /// Setup all event handlers
        /// </summary>
        private void SetupEventHandlers()
        {
            // Developer için New Project butonunu gizle
            if (SessionManager.IsDeveloper)
            {
                btnNewProject.Visible = false;
            }

            // New Project button
            btnNewProject.Click += btnNewProject_Click;

            // Search text changed
            txtSearch.EditValueChanged += txtSearch_EditValueChanged;

            // Filter dropdowns
            cmbStatusFilter.SelectedIndexChanged += Filter_Changed;
            cmbPriorityFilter.SelectedIndexChanged += Filter_Changed;

            // Clear filters
            btnClearFilters.Click += btnClearFilters_Click;

            // Refresh
            btnRefresh.Click += async (s, e) => await LoadProjectsAsync();

            // Hover effects
            SetupHoverEffects();
        }

        /// <summary>
        /// Setup button hover effects
        /// </summary>
        private void SetupHoverEffects()
        {
            // New Project button
            btnNewProject.MouseEnter += (s, e) =>
            {
                btnNewProject.Appearance.BackColor = ColorPalette.AccentSkyBlue;
            };
            btnNewProject.MouseLeave += (s, e) =>
            {
                btnNewProject.Appearance.BackColor = ColorPalette.AccentRoyalBlue;
            };

            // Clear filters button
            btnClearFilters.MouseEnter += (s, e) =>
            {
                btnClearFilters.Appearance.ForeColor = ColorPalette.TextPrimary;
            };
            btnClearFilters.MouseLeave += (s, e) =>
            {
                btnClearFilters.Appearance.ForeColor = ColorPalette.TextSecondary;
            };

            // Refresh button
            btnRefresh.MouseEnter += (s, e) =>
            {
                btnRefresh.Appearance.ForeColor = ColorPalette.TextPrimary;
            };
            btnRefresh.MouseLeave += (s, e) =>
            {
                btnRefresh.Appearance.ForeColor = ColorPalette.TextSecondary;
            };
        }

        #endregion

        #region Data Loading

        /// <summary>
        /// Load all projects from database
        /// </summary>
        private async Task LoadProjectsAsync()
        {
            try
            {
                // Show loading
                Cursor = Cursors.WaitCursor;

                // ROL BAZLI FİLTRELEME
                if (SessionManager.IsAdmin)
                {
                    // Admin: Tüm projeleri göster
                    var projects = await _projectService.GetAllAsync();
                    _allProjects = projects.ToList();
                }
                else
                {
                    // ProjectManager/Developer: Sadece üye oldukları takımlara ait projeler
                    var projects = await _projectService.GetUserProjectsAsync(SessionManager.CurrentUserId);
                    _allProjects = projects.ToList();
                }

                // Apply filters
                ApplyFilters();
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Projeler yüklenirken hata oluştu: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Apply current filters to projects list
        /// </summary>
        private void ApplyFilters()
        {
            if (_allProjects == null) return;

            // Create a new list to avoid reference issues
            _filteredProjects = _allProjects.ToList();

            // Search filter
            string searchText = txtSearch.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                _filteredProjects = _filteredProjects
                    .Where(p => p.ProjectName.ToLower().Contains(searchText) ||
                               (p.Description?.ToLower().Contains(searchText) ?? false))
                    .ToList();
            }

            // Status filter
            string statusFilter = cmbStatusFilter.Text;
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Tüm Durumlar" && statusFilter != "All Status")
            {
                string mappedStatus = statusFilter switch
                {
                    "Planlandı" or "Planning" => "Planned",
                    "Aktif" => "Active",
                    "Beklemede" or "On Hold" => "OnHold",
                    "Tamamlandı" => "Completed",
                    "İptal Edildi" => "Cancelled",
                    _ => statusFilter.Replace(" ", "")
                };
                if (Enum.TryParse<ProjectStatus>(mappedStatus, out var status))
                {
                    _filteredProjects = _filteredProjects
                        .Where(p => p.Status == status)
                        .ToList();
                }
            }

            // Priority filter
            string priorityFilter = cmbPriorityFilter.Text;
            if (!string.IsNullOrEmpty(priorityFilter) && priorityFilter != "Tüm Öncelikler" && priorityFilter != "All Priority")
            {
                string mappedPriority = priorityFilter switch
                {
                    "Kritik" => "Critical",
                    "Yüksek" => "High",
                    "Orta" => "Medium",
                    "Düşük" => "Low",
                    _ => priorityFilter
                };
                if (Enum.TryParse<Priority>(mappedPriority, out var priority))
                {
                    _filteredProjects = _filteredProjects
                        .Where(p => p.Priority == priority)
                        .ToList();
                }
            }

            // Clear and rebind to grid to avoid tracking issues
            grdProjects.DataSource = null;
            grdProjects.DataSource = _filteredProjects.ToList();

            // Update record count
            UpdateRecordCount();
        }

        /// <summary>
        /// Update the record count label
        /// </summary>
        private void UpdateRecordCount()
        {
            int showing = _filteredProjects?.Count ?? 0;
            int total = _allProjects?.Count ?? 0;
            lblRecordCount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Default;
            lblRecordCount.Text = $"Toplam {total} projeden {showing} tanesi gösteriliyor";
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// New Project button click
        /// </summary>
        private void btnNewProject_Click(object? sender, EventArgs e)
        {
            OpenProjectDetail(null); // null = new project
        }

        /// <summary>
        /// Search text changed
        /// </summary>
        private void txtSearch_EditValueChanged(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Clear filters button click
        /// </summary>
        private void btnClearFilters_Click(object? sender, EventArgs e)
        {
            txtSearch.EditValue = null;
            cmbStatusFilter.SelectedIndex = 0;
            cmbPriorityFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        /// <summary>
        /// Grid row click event
        /// </summary>
        private void gridView1_RowClick(object? sender, RowClickEventArgs e)
        {
            // Double click to edit
            if (e.Clicks == 2 && e.RowHandle >= 0)
            {
                var gridView = sender as GridView;
                var project = gridView?.GetFocusedRow() as ProjectDto;
                if (project != null)
                {
                    OpenProjectDetail(project);
                }
            }
        }

        /// <summary>
        /// Filter dropdown changed
        /// </summary>
        private void Filter_Changed(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Action button click (Edit/Delete)
        /// </summary>
        private void ActionButtonsRepository_ButtonClick(object? sender,
            DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            var gridView = grdProjects.MainView as GridView;
            if (gridView == null) return;

            // Get selected project
            var project = gridView.GetFocusedRow() as ProjectDto;
            if (project == null) return;

            // Check which button was clicked
            int buttonIndex = repositoryItemButtonEdit.Buttons.IndexOf(e.Button);

            if (buttonIndex == 0) // Edit
            {
                OpenProjectDetail(project);
            }
            else if (buttonIndex == 1) // Delete
            {
                DeleteProject(project);
            }
        }

        #endregion


        #region Custom Draw

        /// <summary>
        /// Custom draw cell for Status column (colored badges)
        /// </summary>
        private void gridView1_CustomDrawCell(object? sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName != "Status") return;

            var project = (sender as GridView)?.GetRow(e.RowHandle) as ProjectDto;
            if (project == null) return;

            // Draw custom status badge
            e.Handled = true;

            // Get status color
            Color badgeColor = GetStatusColor(project.Status);

            // Draw background
            using (var brush = new SolidBrush(ColorPalette.BackgroundSlateDark))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            // Draw badge - dynamically sized based on cell bounds
            int padding = 6;
            int badgeWidth = Math.Min(100, e.Bounds.Width - padding * 2);
            int badgeHeight = Math.Min(24, e.Bounds.Height - padding);
            int badgeX = e.Bounds.X + (e.Bounds.Width - badgeWidth) / 2;
            int badgeY = e.Bounds.Y + (e.Bounds.Height - badgeHeight) / 2;

            var badgeRect = new Rectangle(badgeX, badgeY, badgeWidth, badgeHeight);

            using (var brush = new SolidBrush(Color.FromArgb(40, badgeColor)))
            {
                // Rounded rectangle background
                e.Graphics.FillRectangle(brush, badgeRect);
            }

            // Draw circle indicator - sized relative to badge
            int circleSize = Math.Min(8, badgeHeight - 8);
            int circleX = badgeX + 8;
            int circleY = badgeY + (badgeHeight - circleSize) / 2;

            using (var brush = new SolidBrush(badgeColor))
            {
                e.Graphics.FillEllipse(brush, circleX, circleY, circleSize, circleSize);
            }

            // Draw text (Turkish)
            string statusText = TurkishTextHelper.TranslateStatus(project.Status.ToString());
            using (var brush = new SolidBrush(badgeColor))
            using (var font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                var textRect = new Rectangle(circleX + circleSize + 5, badgeY, badgeWidth - circleSize - 18, badgeHeight);
                var format = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString(statusText, font, brush, textRect, format);
            }
        }

        /// <summary>
        /// Get color for project status
        /// </summary>
        private Color GetStatusColor(ProjectStatus status)
        {
            return status switch
            {
                ProjectStatus.Planned => Color.FromArgb(255, 184, 0),   // Yellow
                ProjectStatus.Active => Color.FromArgb(0, 208, 132),     // Green
                ProjectStatus.OnHold => Color.FromArgb(128, 128, 128),   // Gray
                ProjectStatus.Completed => Color.FromArgb(0, 102, 255),  // Blue
                ProjectStatus.Cancelled => Color.FromArgb(255, 77, 77),  // Red
                _ => Color.FromArgb(161, 161, 161)                       // Default gray
            };
        }

        #endregion


        #region Project Operations

        /// <summary>
        /// Open project detail form for add/edit
        /// </summary>
        /// <param name="project">Project to edit, or null for new project</param>
        private void OpenProjectDetail(ProjectDto? project)
        {
            var detailControl = new ProjectDetailControl(_projectService, _teamService, project, _taskService);

            detailControl.ProjectSaved += async (s, e) =>
            {
                await LoadProjectsAsync();
            };

            var parentForm = this.FindForm() as FrmDashboard;
            parentForm?.LoadContent(detailControl);
        }

        /// <summary>
        /// Delete a project
        /// </summary>
        private async void DeleteProject(ProjectDto project)
        {
            // YETKİ KONTROLÜ
            if (SessionManager.IsDeveloper)
            {
                FormStyleHelper.ShowWarning("Proje silme yetkiniz bulunmuyor.");
                return;
            }
            
            // ProjectManager sadece kendi oluşturduğu projeleri silebilir
            if (SessionManager.IsProjectManager && project.CreatedByUserId != SessionManager.CurrentUserId)
            {
                FormStyleHelper.ShowWarning("Yalnızca kendi oluşturduğunuz projeleri silebilirsiniz.");
                return;
            }

            // Confirm deletion
            if (!FormStyleHelper.ShowQuestion($"Are you sure you want to delete project '{project.ProjectName}'?\n\nThis action cannot be undone."))
                return;

            try
            {
                await _projectService.DeleteProjectAsync(project.ProjectId);

                FormStyleHelper.ShowSuccess("Proje başarıyla silindi.");

                // Reload
                await LoadProjectsAsync();
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Proje silinirken hata oluştu: {ex.Message}");
            }
        }

        #endregion
    }
}
