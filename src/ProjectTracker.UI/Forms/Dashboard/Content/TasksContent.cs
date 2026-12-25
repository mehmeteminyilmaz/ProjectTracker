using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Tile;
using Microsoft.Extensions.DependencyInjection;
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
using TaskStatus = ProjectTracker.Core.Enums.TaskStatus;

namespace ProjectTracker.UI.Forms.Dashboard.Content
{
    public partial class TasksContent : UserControl
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;
        private List<TaskDto> _allTasks;
        private List<ProjectDto> _userProjects;

        // View State
        private bool _isKanbanView = false;

        public TasksContent(ITaskService taskService, IProjectService projectService)
        {
            InitializeComponent();
            _taskService = taskService;
            _projectService = projectService;

            InitializeGrid();
            InitializeKanban();
            SetupEvents();

            // Ilk yükleme
            this.Load += async (s, e) => await LoadDataAsync();
        }

        public TasksContent()
        {
            InitializeComponent();
        }

        private void InitializeGrid()
        {
            // Setup action buttons with colors - no background
            repositoryItemButtonEdit.Buttons.Clear();
            repositoryItemButtonEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph) { 
                    Caption = "✎", 
                    ToolTip = "Edit Task", 
                    Width = 28
                },
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph) { 
                    Caption = "✕", 
                    ToolTip = "Delete Task", 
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
        }

        private void SetupEvents()
        {
            if (_taskService == null) return; // Designer mode check

            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnNewTask.Click += BtnNewTask_Click;
            btnClearFilters.Click += BtnClearFilters_Click;
            btnViewSwitcher.Click += BtnViewSwitcher_Click;

            gridView1.CustomDrawCell += GridView1_CustomDrawCell;
            gridView1.RowClick += GridView1_RowClick;

            // Translate status/priority display text to Turkish (FIX-6)
            gridView1.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Column.FieldName == "Status")
                    e.DisplayText = TurkishTextHelper.TranslateStatus(e.Value?.ToString());
                else if (e.Column.FieldName == "Priority")
                    e.DisplayText = TurkishTextHelper.TranslatePriority(e.Value?.ToString());
            };

            // Search & Filter Events
            txtSearch.EditValueChanged += (s, e) => ApplyFilters();
            cmbProjectFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbPriorityFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
        }

        // --- Data Loading & Filtering ---
        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                
                // Load user's accessible projects for filter
                await LoadProjectFilterAsync();
                
                // ROL BAZLI FİLTRELEME
                if (SessionManager.IsAdmin)
                {
                    // Admin: Tüm taskleri göster
                    var tasks = await _taskService.GetAllTasksAsync();
                    _allTasks = tasks.ToList();
                }
                else
                {
                    // ProjectManager/Developer: Sadece üye oldukları takımlara ait projelerin taskleri
                    var tasks = await _taskService.GetUserTasksAsync(SessionManager.CurrentUserId);
                    _allTasks = tasks.ToList();
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Hata: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async System.Threading.Tasks.Task LoadProjectFilterAsync()
        {
            try
            {
                // Load projects based on user role
                if (SessionManager.IsAdmin)
                {
                    var projects = await _projectService.GetAllAsync();
                    _userProjects = projects.ToList();
                }
                else
                {
                    var projects = await _projectService.GetUserProjectsAsync(SessionManager.CurrentUserId);
                    _userProjects = projects.ToList();
                }

                // Add project names to ComboBox
                cmbProjectFilter.Properties.Items.Clear();
                cmbProjectFilter.Properties.Items.Add("Tüm Projeler");
                foreach (var project in _userProjects)
                {
                    cmbProjectFilter.Properties.Items.Add(project.ProjectName);
                }
                cmbProjectFilter.SelectedIndex = 0; // Default to "Tüm Projeler"
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Projeler yüklenirken hata oluştu: {ex.Message}");
            }
        }

        private void ApplyFilters()
        {
            if (_allTasks == null) return;

            var filtered = _allTasks.AsEnumerable();

            // Search Text
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                filtered = filtered.Where(t =>
                    t.TaskName.ToLower().Contains(search) ||
                    (t.ProjectName != null && t.ProjectName.ToLower().Contains(search)));
            }

            // Project Filter
            if (cmbProjectFilter.SelectedIndex > 0 && cmbProjectFilter.Text != "Tüm Projeler" && cmbProjectFilter.Text != "All Projects")
            {
                string selectedProjectName = cmbProjectFilter.Text;
                filtered = filtered.Where(t => t.ProjectName == selectedProjectName);
            }

            // Priority Filter
            if (cmbPriorityFilter.SelectedIndex > 0 && cmbPriorityFilter.Text != "All Priority" && cmbPriorityFilter.Text != "Tüm Öncelikler")
            {
                string priorityValue = cmbPriorityFilter.Text;
                filtered = filtered.Where(t => t.Priority == priorityValue || TurkishTextHelper.TranslatePriority(t.Priority) == priorityValue);
            }

            var resultList = filtered.ToList();

            // Update Grid
            grdTasks.DataSource = resultList;
            lblRecordCount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Default;
            lblRecordCount.Text = $"Toplam {_allTasks.Count} görevden {resultList.Count} tanesi gösteriliyor";

            // Update Kanban if visible
            if (_isKanbanView)
            {
                BindKanbanData(resultList);
            }
        }

        // --- Event Handlers ---
        private void BtnClearFilters_Click(object? sender, EventArgs e)
        {
            txtSearch.Text = "";
            cmbProjectFilter.SelectedIndex = 0; // Reset to "All Projects"
            cmbPriorityFilter.SelectedIndex = 0;
        }

        private void BtnViewSwitcher_Click(object? sender, EventArgs e)
        {
            _isKanbanView = !_isKanbanView;

            if (_isKanbanView)
            {
                btnViewSwitcher.Text = "📄 Liste Görünümü";
                grdKanban.Visible = true;
                grdTasks.Visible = false;
                
                // Bind data to Kanban
                if (_allTasks != null)
                {
                    ApplyFilters();
                }
            }
            else
            {
                btnViewSwitcher.Text = "📊 Kanban Görünümü";
                grdKanban.Visible = false;
                grdTasks.Visible = true;
            }
        }

        private void BtnNewTask_Click(object? sender, EventArgs e)
        {
            // Open TaskDetailControl
            var detailControl = Program.ServiceProvider.GetRequiredService<TaskDetailControl>();
            ((FrmDashboard)this.ParentForm).LoadContent(detailControl);
        }

        private async void ActionButtonsRepository_ButtonClick(object? sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            try
            {
                var view = gridView1;
                var rowHandle = view.FocusedRowHandle;
                if (rowHandle < 0) return;

                var task = view.GetRow(rowHandle) as TaskDto;
                if (task == null) return;

                // Check button index instead of caption
                int buttonIndex = repositoryItemButtonEdit.Buttons.IndexOf(e.Button);

                if (buttonIndex == 0) // Edit
                {
                    // Edit Task
                    var detailControl = Program.ServiceProvider.GetRequiredService<TaskDetailControl>();
                    detailControl.LoadTaskForEdit(task.TaskId);
                    ((FrmDashboard)this.ParentForm).LoadContent(detailControl);
                }
                else if (buttonIndex == 1) // Delete
                {
                    // YETKİ KONTROLÜ: Developer task silemez
                    if (SessionManager.IsDeveloper)
                    {
                        FormStyleHelper.ShowWarning("Görev silme yetkiniz bulunmuyor.");
                        return;
                    }

                    if (FormStyleHelper.ShowQuestion($"'{task.TaskName}' görevini silmek istediğinize emin misiniz?"))
                    {
                        await _taskService.DeleteTaskAsync(task.TaskId);
                        await LoadDataAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Hata: {ex.Message}");
            }
        }

        // --- Custom Drawing (Badges) ---
        private void GridView1_CustomDrawCell(object? sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName == "Status")
            {
                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                string status = e.CellValue?.ToString() ?? "";
                Color color = (status == "Completed" || status == "Done") ? ColorPalette.SuccessGreen :
                              status == "InProgress" ? ColorPalette.WarningAmber :
                              (status == "Pending" || status == "ToDo") ? ColorPalette.AccentRoyalBlue :
                              ColorPalette.DangerRed;

                string statusTr = TurkishTextHelper.TranslateStatus(status);

                // Draw badge (Circle)
                e.Cache.FillEllipse(color, new Rectangle(e.Bounds.X + 6, e.Bounds.Y + (e.Bounds.Height - 10) / 2, 10, 10));

                // Draw Turkish text
                e.Appearance.DrawString(e.Cache, statusTr, new Rectangle(e.Bounds.X + 22, e.Bounds.Y, e.Bounds.Width - 22, e.Bounds.Height));

                e.Handled = true;
            }
            else if (e.Column.FieldName == "Priority")
            {
                string priority = e.CellValue?.ToString() ?? "";
                Color color = ColorPalette.GetPriorityColor(Enum.TryParse<Priority>(priority, out var p) ? p : Priority.Medium);
                string priorityTr = TurkishTextHelper.TranslatePriority(priority);

                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                using var brush = new SolidBrush(color);
                e.Cache.DrawString(priorityTr, e.Appearance.Font, brush, e.Bounds, e.Appearance.GetStringFormat());
                e.Handled = true;
            }
        }

        #region Kanban View Methods (TileView)

        /// <summary>
        /// Initializes DevExpress TileView Kanban
        /// </summary>
        private void InitializeKanban()
        {
            // ===== CREATE TILE COLUMNS =====
            tileViewKanban.Columns.Clear();
            
            // First add Status column (needed for grouping)
            var colStatus = tileViewKanban.Columns.AddField("Status");
            colStatus.Caption = "Durum";
            colStatus.Visible = false; // Hidden, used only for grouping
            
            // Set as group column
            tileViewKanban.ColumnSet.GroupColumn = colStatus;
            
            // Add other tile columns
            var colTaskName = tileViewKanban.Columns.AddField("TaskName");
            colTaskName.Caption = "Görev";
            colTaskName.Visible = true;
            
            var colProject = tileViewKanban.Columns.AddField("ProjectName");
            colProject.Caption = "Proje";
            colProject.Visible = true;
            
            var colPriority = tileViewKanban.Columns.AddField("Priority");
            colPriority.Caption = "Öncelik";
            colPriority.Visible = true;
            
            var colDueDate = tileViewKanban.Columns.AddField("DueDate");
            colDueDate.Caption = "Bitiş Tarihi";
            colDueDate.DisplayFormat.FormatString = "dd MMM yyyy";
            colDueDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colDueDate.Visible = true;
            
            // ===== CREATE MANUAL KANBAN GROUPS =====
            tileViewKanban.OptionsKanban.Groups.Clear();
            
            tileViewKanban.OptionsKanban.Groups.Add(new KanbanGroup 
            { 
                Caption = "TO DO",
                GroupValue = "Pending",
                AllowItemDrag = true
            });
            tileViewKanban.OptionsKanban.Groups.Add(new KanbanGroup 
            { 
                Caption = "IN PROGRESS",
                GroupValue = "InProgress",
                AllowItemDrag = true
            });
            tileViewKanban.OptionsKanban.Groups.Add(new KanbanGroup 
            { 
                Caption = "COMPLETED",
                GroupValue = "Completed",
                AllowItemDrag = true
            });
            tileViewKanban.OptionsKanban.Groups.Add(new KanbanGroup 
            { 
                Caption = "BLOCKED",
                GroupValue = "Blocked",
                AllowItemDrag = true
            });
            
            // Note: Appearance settings and tile size are configured in Designer
            
            // ===== EVENTS =====
            tileViewKanban.BeforeItemDrop += TileViewKanban_BeforeItemDrop;
            tileViewKanban.ItemDoubleClick += TileViewKanban_ItemDoubleClick;
            tileViewKanban.ItemCustomize += TileViewKanban_ItemCustomize;
        }
        


        /// <summary>
        /// Binds tasks to TileView Kanban
        /// </summary>
        private void BindKanbanData(List<TaskDto> tasks)
        {
            grdKanban.DataSource = tasks;
            tileViewKanban.RefreshData();
        }

        /// <summary>
        /// Handles tile drop event before drop completes (drag & drop)
        /// </summary>
        private async void TileViewKanban_BeforeItemDrop(object? sender, EventArgs e)
        {
            try
            {
                // Use reflection to access event args properties
                var eventType = e.GetType();
                var rowHandleProperty = eventType.GetProperty("RowHandle");
                var newGroupColumnValueProperty = eventType.GetProperty("NewGroupColumnValue");
                var cancelProperty = eventType.GetProperty("Cancel");
                
                if (rowHandleProperty == null || newGroupColumnValueProperty == null)
                    return;
                
                int rowHandle = (int)rowHandleProperty.GetValue(e);
                var task = tileViewKanban.GetRow(rowHandle) as TaskDto;
                
                if (task == null)
                {
                    if (cancelProperty != null)
                        cancelProperty.SetValue(e, true);
                    return;
                }
                
                // Get target group (new status) from NewGroupColumnValue
                string newStatus = newGroupColumnValueProperty.GetValue(e)?.ToString() ?? "";
                
                // Check if status actually changed
                if (task.Status == newStatus)
                    return; // No change needed
                
                // Parse status and priority strings to enums
                if (!Enum.TryParse<TaskStatus>(task.Status, out var currentStatus))
                    currentStatus = TaskStatus.Pending;
                    
                if (!Enum.TryParse<TaskStatus>(newStatus, out var newStatusEnum))
                    newStatusEnum = TaskStatus.Pending;
                    
                if (!Enum.TryParse<Priority>(task.Priority, out var priority))
                    priority = Priority.Medium;
                
                // Update task status via service
                var updateDto = new UpdateTaskDto
                {
                    TaskId = task.TaskId,
                    TaskName = task.TaskName,
                    Description = task.Description,
                    ProjectId = task.ProjectId,
                    AssignedUserId = task.AssignedToUserId,
                    StartDate = task.StartDate,
                    DueDate = task.DueDate,
                    Priority = priority,
                    Status = newStatusEnum
                };
                
                await _taskService.UpdateTaskAsync(task.TaskId, updateDto);
                
                // Update local data
                task.Status = newStatus;
                
                // Refresh to show updated counts
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Görev durumu güncellenemedi: {ex.Message}");
                
                // Try to cancel drag operation
                try 
                { 
                    var cancelProperty = e.GetType().GetProperty("Cancel");
                    if (cancelProperty != null)
                        cancelProperty.SetValue(e, true);
                } 
                catch { /* Ignore */ }
            }
        }

        /// <summary>
        /// Handles tile double-click event
        /// </summary>
        private void TileViewKanban_ItemDoubleClick(object? sender, TileViewItemClickEventArgs e)
        {
            var task = tileViewKanban.GetFocusedRow() as TaskDto;
            if (task != null)
            {
                OpenTaskForEdit(task.TaskId);
            }
        }

        /// <summary>
        /// Customizes tile appearance based on task properties
        /// </summary>
        private void TileViewKanban_ItemCustomize(object? sender, DevExpress.XtraGrid.Views.Tile.TileViewItemCustomizeEventArgs e)
        {
            var task = tileViewKanban.GetRow(e.RowHandle) as TaskDto;
            if (task == null) return;
            
            // Get priority color (Modern palette)
            Color priorityColor = ColorPalette.GetPriorityColor(Enum.TryParse<Priority>(task.Priority, out var p) ? p : Priority.Medium);
            
            // Apply border color
            e.Item.AppearanceItem.Normal.BorderColor = priorityColor;
            e.Item.AppearanceItem.Normal.Options.UseBorderColor = true;
            
            // Create only 2 elements to prevent overlap
            var elements = new List<DevExpress.XtraEditors.TileItemElement>();

            // Top: Task Name + Project (combined)
            var titleText = task.TaskName;
            if (!string.IsNullOrEmpty(task.ProjectName))
            {
                titleText += $"\n{task.ProjectName}";
            }
            
            var titleElement = new DevExpress.XtraEditors.TileItemElement();
            titleElement.Text = "  " + titleText;
            titleElement.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            titleElement.Appearance.Normal.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            titleElement.Appearance.Normal.ForeColor = Color.White;
            titleElement.Appearance.Normal.Options.UseFont = true;
            titleElement.Appearance.Normal.Options.UseForeColor = true;
            elements.Add(titleElement);

            // Bottom: Priority + Due Date
            var bottomText = TurkishTextHelper.TranslatePriority(task.Priority);
            if (task.DueDate.HasValue)
            {
                bottomText += "  •  " + task.DueDate.Value.ToString("dd MMM");
            }
            
            var bottomElement = new DevExpress.XtraEditors.TileItemElement();
            bottomElement.Text = "  " + bottomText;
            bottomElement.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            bottomElement.Appearance.Normal.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            bottomElement.Appearance.Normal.ForeColor = priorityColor;
            bottomElement.Appearance.Normal.Options.UseFont = true;
            bottomElement.Appearance.Normal.Options.UseForeColor = true;
            elements.Add(bottomElement);

            e.Item.Elements.Clear();
            foreach (var element in elements)
            {
                e.Item.Elements.Add(element);
            }
        }

        /// <summary>
        /// Opens task detail form for editing
        /// </summary>
        private void OpenTaskForEdit(int taskId)
        {
            var detailControl = Program.ServiceProvider.GetRequiredService<TaskDetailControl>();
            detailControl.LoadTaskForEdit(taskId);
            ((FrmDashboard)this.ParentForm).LoadContent(detailControl);
        }

        /// <summary>
        /// Grid row click event - double click to edit
        /// </summary>
        private void GridView1_RowClick(object? sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.Clicks == 2 && e.RowHandle >= 0)
            {
                var task = gridView1.GetFocusedRow() as TaskDto;
                if (task != null)
                {
                    OpenTaskForEdit(task.TaskId);
                }
            }
        }

        #endregion
      

    }
}