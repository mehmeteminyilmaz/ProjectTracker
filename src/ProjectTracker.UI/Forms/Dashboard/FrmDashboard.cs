using DevExpress.XtraEditors;
using Microsoft.Extensions.DependencyInjection;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.UI.Helpers;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ProjectTracker.UI.Forms.Dashboard
{
    public partial class FrmDashboard : DevExpress.XtraEditors.XtraForm
    {
        // Current loaded content
        private UserControl? _currentContent;
        private readonly IServiceProvider _serviceProvider;
        // Drag to move fields
        private bool _dragging = false;
        private Point _dragCursorPoint;
        private Point _dragFormPoint;

        // Current active button (for indicator animation)
        private SimpleButton _activeButton;

        /// <summary>
        /// Initializes a new instance of the FrmDashboard class
        /// </summary>
        public FrmDashboard(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            // Setup rounded corners for notification badge
            SetupRoundedBadge();

            // Store service provider
            _serviceProvider = serviceProvider;

            btnDashboard.ToolTip = "Ana Panel";
            btnProjects.ToolTip = "Projeler";
            btnTasks.ToolTip = "Görevler";
            btnTeam.ToolTip = "Takımlar";
            btnReports.ToolTip = "Raporlar ve Analiz";
            btnAnalytics.ToolTip = "GitHub Analizleri";
            btnSettings.ToolTip = "Ayarlar";
            btnNotification.ToolTip = "Gelen Davetler";

            // Setup event handlers
            SetupEventHandlers();

            // Apply flat dark theme styling to topbar & sidebar buttons (FIX-1)
            SetupDarkChromeButtons();

            // Add Gemini AI Assistant button to sidebar
            SetupAIAssistantButton();

            // Load real pending invitation badge count (FIX-2)
            _ = LoadNotificationCountAsync();

            // Wire global search bar (FIX-2)
            txtSearch.KeyDown += TxtSearch_KeyDown;
            
            // Setup role-based access control
            SetupRoleBasedAccess();

            // Load initial content (Dashboard)
            LoadContent(_serviceProvider.GetRequiredService<Content.DashboardContent>());

            // Set dashboard as active
            UpdateSidebarSelection(btnDashboard);
            
            // Update user display
            UpdateUserDisplay();
        }
        
        /// <summary>
        /// Setup role-based access control for sidebar buttons
        /// </summary>
        private void SetupRoleBasedAccess()
        {
            // Admin: Full access to everything
            // ProjectManager: No Settings access
            // Developer: No Reports, Settings, GitHub Analytics access
            
            // Settings - Admin only
            btnSettings.Visible = SessionManager.IsAdmin;
            
            // Reports - Admin and ProjectManager only
            btnReports.Visible = SessionManager.HasManagementAccess;
            
            // GitHub Analytics - Admin and ProjectManager only
            // Developers don't need to see repository-level analytics
            btnAnalytics.Visible = SessionManager.HasManagementAccess;
            
            // Team - Everyone can see, but functionality is limited inside
            // btnTeam.Visible = true;
            
            System.Diagnostics.Debug.WriteLine($"🔐 DASHBOARD: Role-based access configured for {SessionManager.CurrentRoleName}");
            System.Diagnostics.Debug.WriteLine($"   - Settings: {btnSettings.Visible}");
            System.Diagnostics.Debug.WriteLine($"   - Reports: {btnReports.Visible}");
            System.Diagnostics.Debug.WriteLine($"   - GitHub Analytics: {btnAnalytics.Visible}");
        }
        
        /// <summary>
        /// Update user display in top bar
        /// </summary>
        private void UpdateUserDisplay()
        {
            if (SessionManager.IsLoggedIn)
            {
                btnUser.Text = SessionManager.CurrentUserFullName;
            }
        }

        /// <summary>
        /// Setup rounded corners for notification badge
        /// </summary>
        private void SetupRoundedBadge()
        {
            lblNotificationBadge.Paint += (s, e) =>
            {
                // Draw rounded rectangle
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(ColorPalette.AccentRoyalBlue)) // Blue badge
                {
                    e.Graphics.FillEllipse(brush, 0, 0, 16, 16);
                }

                // Draw text
                using (var textBrush = new SolidBrush(ColorPalette.TextPrimary))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString(lblNotificationBadge.Text,
                        lblNotificationBadge.Font, textBrush,
                        new RectangleF(0, 0, 16, 16), sf);
                }
            };
        }

        /// <summary>
        /// Setup all event handlers
        /// </summary>
        private void SetupEventHandlers()
        {
            // Close button
            btnClose.Click += (s, e) => Application.Exit();
            
            // Minimize button
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            // Top bar hover effects
            SetupTopBarHoverEffects();

            // Notification button - opens My Invitations
            btnNotification.Click += btnNotification_Click;
            
            // User button - dropdown menu
            btnUser.Click += btnUser_Click;
            lblUserArrow.Click += btnUser_Click;

            // Sidebar navigation
            btnDashboard.Click += btnDashboard_Click;
            btnProjects.Click += btnProjects_Click;
            btnTasks.Click += btnTasks_Click;
            btnTeam.Click += btnTeam_Click;
            btnReports.Click += btnReports_Click;
            btnSettings.Click += btnSettings_Click;

            // Sidebar hover effects
            SetupSidebarHoverEffects();

            // Drag to move
            pnlTopBar.MouseDown += FrmDashboard_MouseDown;
            pnlTopBar.MouseMove += FrmDashboard_MouseMove;
            pnlTopBar.MouseUp += FrmDashboard_MouseUp;

            lblLogo.MouseDown += FrmDashboard_MouseDown;
            lblLogo.MouseMove += FrmDashboard_MouseMove;
            lblLogo.MouseUp += FrmDashboard_MouseUp;

            lblLogoTitle.MouseDown += FrmDashboard_MouseDown;
            lblLogoTitle.MouseMove += FrmDashboard_MouseMove;
            lblLogoTitle.MouseUp += FrmDashboard_MouseUp;

            // Rounded search container
            pnlSearchContainer.Paint += PnlSearchContainer_Paint;
        }
        
        /// <summary>
        /// User button click - show dropdown menu
        /// </summary>
        private void btnUser_Click(object? sender, EventArgs e)
        {
            var menu = new ContextMenuStrip();
            menu.BackColor = ColorPalette.BackgroundSlateDark;
            menu.ForeColor = ColorPalette.TextPrimary;
            menu.Font = new Font("Segoe UI", 9F);
            menu.ShowImageMargin = false;
            
            var logoutItem = new ToolStripMenuItem("Çıkış Yap");
            logoutItem.BackColor = ColorPalette.BackgroundSlateDark;
            logoutItem.ForeColor = ColorPalette.TextPrimary;
            logoutItem.Click += (s, args) =>
            {
                SessionManager.Logout();
                var loginForm = Program.ServiceProvider.GetRequiredService<Forms.Login.FrmLogin>();
                loginForm.Show();
                this.Hide();
            };
            
            menu.Items.Add(logoutItem);
            
            // Show menu below user button
            var location = btnUser.PointToScreen(new Point(0, btnUser.Height));
            menu.Show(location);
        }

        /// <summary>
        /// Paint rounded search container
        /// </summary>
        private void PnlSearchContainer_Paint(object? sender, PaintEventArgs e)
        {
            // Draw rounded rectangle
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(ColorPalette.BackgroundSlateMedium))
            using (var path = GetRoundedRect(pnlSearchContainer.ClientRectangle, 6))
            {
                e.Graphics.FillPath(brush, path);
            }
        }

        /// <summary>
        /// Get rounded rectangle path
        /// </summary>
        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Setup hover effects for top bar buttons
        /// </summary>
        private void SetupTopBarHoverEffects()
        {
            // Close button hover (Red)
            btnClose.MouseEnter += (s, e) =>
                btnClose.Appearance.ForeColor = ColorPalette.DangerRed;
            btnClose.MouseLeave += (s, e) =>
                btnClose.Appearance.ForeColor = ColorPalette.TextSecondary;
                
            // Minimize button hover (Blue)
            btnMinimize.MouseEnter += (s, e) =>
                btnMinimize.Appearance.ForeColor = ColorPalette.AccentRoyalBlue;
            btnMinimize.MouseLeave += (s, e) =>
                btnMinimize.Appearance.ForeColor = ColorPalette.TextSecondary;

            // Notification button hover (White)
            btnNotification.MouseEnter += (s, e) =>
                btnNotification.Appearance.ForeColor = ColorPalette.TextPrimary;
            btnNotification.MouseLeave += (s, e) =>
                btnNotification.Appearance.ForeColor = ColorPalette.TextSecondary;

            // User button hover (White)
            btnUser.MouseEnter += (s, e) =>
            {
                btnUser.Appearance.ForeColor = ColorPalette.TextPrimary;
                lblUserArrow.Appearance.ForeColor = ColorPalette.TextPrimary;
            };
            btnUser.MouseLeave += (s, e) =>
            {
                btnUser.Appearance.ForeColor = ColorPalette.TextSecondary;
                lblUserArrow.Appearance.ForeColor = ColorPalette.TextSecondary;
            };
        }

        /// <summary>
        /// Setup hover effects for sidebar buttons
        /// </summary>
        private void SetupSidebarHoverEffects()
        {
            var sidebarButtons = new[]
            {
                btnDashboard, btnProjects, btnTasks,
                btnTeam, btnReports, btnSettings, btnAnalytics
            };

            foreach (var btn in sidebarButtons)
            {
                btn.MouseEnter += SidebarButton_MouseEnter;
                btn.MouseLeave += SidebarButton_MouseLeave;
            }
        }

        /// <summary>
        /// Sidebar button hover enter
        /// </summary>
        private void SidebarButton_MouseEnter(object? sender, EventArgs e)
        {
            var btn = sender as SimpleButton;
            if (btn == null) return;

            // Don't change color if active (already blue)
            if (btn != _activeButton)
            {
                btn.Appearance.ForeColor = ColorPalette.TextPrimary; // White on hover
            }
        }

        /// <summary>
        /// Sidebar button hover leave
        /// </summary>
        private void SidebarButton_MouseLeave(object? sender, EventArgs e)
        {
            var btn = sender as SimpleButton;
            if (btn == null) return;

            // Don't change color if active (keep blue)
            if (btn != _activeButton)
            {
                btn.Appearance.ForeColor = ColorPalette.TextSecondary; // Gray
            }
        }

        /// <summary>
        /// Load UserControl into content panel
        /// </summary>
        public void LoadContent(UserControl content)
        {
            // Clear existing content
            pnlContent.Controls.Clear();

            // Dispose old content
            _currentContent?.Dispose();

            // Load new content
            content.Dock = DockStyle.Fill;
            FormStyleHelper.ApplyDarkButtonsRecursive(content);
            pnlContent.Controls.Add(content);

            _currentContent = content;

            // Sol menü aktif sekmesini yüklenen ekrana göre otomatik senkronize et
            SimpleButton? targetBtn = content switch
            {
                Content.DashboardContent => btnDashboard,
                Content.ProjectsContent or Content.ProjectDetailControl => btnProjects,
                Content.TasksContent or Content.TaskDetailControl => btnTasks,
                Content.TeamsContent or Content.TeamDetailControl or Content.TeamMembersContent or Content.InvitationsContent or Content.MyInvitationsContent => btnTeam,
                Content.ReportsContent => btnReports,
                Content.GitHubContent => btnAnalytics,
                Content.AIAsistanContent => _btnAI,
                Content.UserSettingsContent => btnSettings,
                _ => null
            };
            if (targetBtn != null && targetBtn != _activeButton)
            {
                UpdateSidebarSelection(targetBtn);
            }
        }

        /// <summary>
        /// Dashboard button click
        /// </summary>
        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            var dashboardContent = _serviceProvider.GetRequiredService<Content.DashboardContent>();
            LoadContent(dashboardContent);
            UpdateSidebarSelection(btnDashboard);
        }

        /// <summary>
        /// Projects button click
        /// </summary>
        private void btnProjects_Click(object? sender, EventArgs e)
        {
            var projectsContent = _serviceProvider.GetRequiredService<Content.ProjectsContent>();
            LoadContent(projectsContent);
            UpdateSidebarSelection(btnProjects);
        }

        /// <summary>
        /// Notification button click - Opens My Invitations
        /// </summary>
        private void btnNotification_Click(object? sender, EventArgs e)
        {
            var myInvitationsContent = _serviceProvider.GetRequiredService<Content.MyInvitationsContent>();
            LoadContent(myInvitationsContent);
            // Clear sidebar selection since this is from top bar
            foreach (var btn in pnlSidebar.Controls.OfType<SimpleButton>())
            {
                btn.Appearance.ForeColor = ColorPalette.TextSecondary;
            }
            _activeButton = null!;
        }

        /// <summary>
        /// Tasks button click
        /// </summary>
        private void btnTasks_Click(object? sender, EventArgs e)
        {
            var tasksContent = _serviceProvider.GetRequiredService<Content.TasksContent>();
            LoadContent(tasksContent);
            UpdateSidebarSelection(btnTasks);
        }

        /// <summary>
        /// Team button click
        /// </summary>
        private void btnTeam_Click(object? sender, EventArgs e)
        {
            var teamsContent = Program.ServiceProvider.GetRequiredService<Content.TeamsContent>();
            LoadContent(teamsContent);
            UpdateSidebarSelection(btnTeam);
        }

        /// <summary>
        /// Reports button click
        /// </summary>
        private void btnReports_Click(object? sender, EventArgs e)
        {
            var reportsContent = _serviceProvider.GetRequiredService<Content.ReportsContent>();
            LoadContent(reportsContent);
            UpdateSidebarSelection(btnReports);
        }

        /// <summary>
        /// GitHub Analytics button click
        /// </summary>
        private void btnAnalytics_Click(object? sender, EventArgs e)
        {
            var gitHubContent = _serviceProvider.GetRequiredService<Content.GitHubContent>();
            LoadContent(gitHubContent);
            UpdateSidebarSelection(btnAnalytics);
        }

        /// <summary>
        /// Settings button click
        /// </summary>
        private void btnSettings_Click(object? sender, EventArgs e)
        {
            var settingsContent = _serviceProvider.GetRequiredService<Content.UserSettingsContent>();
            LoadContent(settingsContent);
            UpdateSidebarSelection(btnSettings);
        }

        /// <summary>
        /// Update sidebar active state with animated indicator
        /// </summary>
        private void UpdateSidebarSelection(SimpleButton activeButton)
        {
            // Reset all buttons
            foreach (var btn in pnlSidebar.Controls.OfType<SimpleButton>())
            {
                btn.Appearance.ForeColor = ColorPalette.TextSecondary;
                btn.Appearance.BackColor = Color.Transparent;
                btn.Appearance.Options.UseBackColor = true;
            }

            // Highlight active button
            activeButton.Appearance.ForeColor = ColorPalette.TextPrimary;
            activeButton.Appearance.BackColor = ColorPalette.BackgroundSlateMedium;
            activeButton.Appearance.Options.UseBackColor = true;
            _activeButton = activeButton;

            // Animate indicator to active button position
            pnlActiveIndicator.Height = activeButton.Height - 8;
            pnlActiveIndicator.Width = 4;
            pnlActiveIndicator.Left = 0;
            pnlActiveIndicator.BringToFront();
            AnimateIndicator(activeButton.Top + 4);
        }

        /// <summary>
        /// Animate active indicator to target position
        /// </summary>
        private void AnimateIndicator(int targetY)
        {
            // Stop any existing animation
            _animationTimer?.Stop();
            _animationTimer?.Dispose();
            
            var currentY = pnlActiveIndicator.Top;
            
            // If already at target, no animation needed
            if (currentY == targetY)
                return;
            
            var distance = targetY - currentY;
            var steps = 10;
            var stepSize = distance / steps;
            
            // If step is 0, just set directly
            if (stepSize == 0)
            {
                pnlActiveIndicator.Top = targetY;
                return;
            }
            
            _animationTimer = new System.Windows.Forms.Timer { Interval = 15 };
            var currentStep = 0;
            
            _animationTimer.Tick += (s, e) =>
            {
                currentStep++;
                
                if (currentStep >= steps || Math.Abs(pnlActiveIndicator.Top - targetY) <= Math.Abs(stepSize))
                {
                    pnlActiveIndicator.Top = targetY;
                    _animationTimer.Stop();
                    _animationTimer.Dispose();
                    _animationTimer = null;
                }
                else
                {
                    pnlActiveIndicator.Top += stepSize;
                }
            };

            _animationTimer.Start();
        }
        
        // Animation timer field
        private System.Windows.Forms.Timer? _animationTimer;

        /// <summary>
        /// Mouse down - Start dragging
        /// </summary>
        private void FrmDashboard_MouseDown(object? sender, MouseEventArgs e)
        {
            _dragging = true;
            _dragCursorPoint = Cursor.Position;
            _dragFormPoint = this.Location;
        }

        /// <summary>
        /// Mouse move - Dragging
        /// </summary>
        private void FrmDashboard_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(_dragCursorPoint));
                this.Location = Point.Add(_dragFormPoint, new Size(diff));
            }
        }

        /// <summary>
        /// Mouse up - Stop dragging
        /// </summary>
        private void FrmDashboard_MouseUp(object? sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void btnDashboard_Click_1(object? sender, EventArgs e)
        {

        }

        private SimpleButton? _btnAI;
        private SimpleButton? _btnMaximize;

        /// <summary>
        /// Üst bar ve sol menü butonlarına koyu tema düz (flat) görünüm uygular (FIX-1)
        /// </summary>
        private void SetupDarkChromeButtons()
        {
            var chromeButtons = new[]
            {
                btnDashboard, btnProjects, btnTasks, btnTeam,
                btnReports, btnAnalytics, btnSettings,
                btnNotification, btnUser, btnMinimize, btnClose
            };

            foreach (var btn in chromeButtons)
            {
                btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                btn.Appearance.BackColor = Color.Transparent;
                btn.Appearance.BorderColor = Color.Transparent;
                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.Options.UseBorderColor = true;
                btn.AppearanceHovered.BackColor = ColorPalette.BackgroundSlateMedium;
                btn.AppearanceHovered.Options.UseBackColor = true;
                btn.AppearancePressed.BackColor = ColorPalette.BorderSlate;
                btn.AppearancePressed.Options.UseBackColor = true;
                btn.Cursor = Cursors.Hand;
            }

            // Modern Windows 11 vektör pencere/ikon simgeleri (Segoe MDL2 Assets)
            lblLogo.Text = "PT";
            lblLogo.Appearance.ForeColor = ColorPalette.AccentRoyalBlue;
            lblLogo.Appearance.Options.UseForeColor = true;
            lblLogoTitle.Appearance.ForeColor = ColorPalette.TextPrimary;
            lblLogoTitle.Appearance.Options.UseForeColor = true;

            lblSearchIcon.Text = "\uE721";
            lblSearchIcon.Appearance.Font = new Font("Segoe MDL2 Assets", 10F);
            lblSearchIcon.Appearance.Options.UseFont = true;

            btnNotification.Text = "\uEA8F";
            btnNotification.Appearance.Font = new Font("Segoe MDL2 Assets", 12.5F);
            btnNotification.Appearance.Options.UseFont = true;
            btnNotification.ToolTip = "Bildirimler ve Davetler";

            btnUser.Appearance.ForeColor = ColorPalette.TextPrimary;
            btnUser.Appearance.Options.UseForeColor = true;
            lblNotificationBadge.ForeColor = Color.White;
            lblNotificationBadge.Appearance.ForeColor = Color.White;
            lblNotificationBadge.Appearance.Options.UseForeColor = true;

            // Tam Ekran (Maximize / Restore) butonu ekle
            btnMinimize.Text = "\uE921";
            btnMinimize.Appearance.Font = new Font("Segoe MDL2 Assets", 9.5F);
            btnMinimize.Appearance.Options.UseFont = true;
            btnClose.Text = "\uE8BB";
            btnClose.Appearance.Font = new Font("Segoe MDL2 Assets", 9.5F);
            btnClose.Appearance.Options.UseFont = true;

            btnMinimize.Location = new Point(btnClose.Left - 80, btnMinimize.Top);
            _btnMaximize = new SimpleButton
            {
                Name = "btnMaximize",
                Text = "\uE922",
                ToolTip = "Ekranı Kapla / Geri Yükle",
                Location = new Point(btnClose.Left - 40, btnMinimize.Top),
                Size = btnMinimize.Size,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            _btnMaximize.Appearance.BackColor = Color.Transparent;
            _btnMaximize.Appearance.BorderColor = Color.Transparent;
            _btnMaximize.Appearance.ForeColor = ColorPalette.TextSecondary;
            _btnMaximize.Appearance.Font = new Font("Segoe MDL2 Assets", 9.5F);
            _btnMaximize.Appearance.Options.UseBackColor = true;
            _btnMaximize.Appearance.Options.UseBorderColor = true;
            _btnMaximize.Appearance.Options.UseForeColor = true;
            _btnMaximize.Appearance.Options.UseFont = true;
            _btnMaximize.AppearanceHovered.BackColor = ColorPalette.BackgroundSlateMedium;
            _btnMaximize.AppearanceHovered.Options.UseBackColor = true;
            _btnMaximize.Click += (s, e) => ToggleMaximize();
            pnlTopBar.Controls.Add(_btnMaximize);
            pnlTopBar.DoubleClick += (s, e) => ToggleMaximize();

            // Geniş ve okunabilir etiketli modern sol menü
            pnlSidebar.Width = 200;
            StyleSidebarNavButton(btnDashboard, "   Ana Sayfa", 16);
            StyleSidebarNavButton(btnProjects, "   Projeler", 64);
            StyleSidebarNavButton(btnTasks, "   Görevler", 112);
            StyleSidebarNavButton(btnTeam, "   Takımlar", 160);
            StyleSidebarNavButton(btnReports, "   Raporlar", 208);
            StyleSidebarNavButton(btnAnalytics, "   GitHub", 256);

            btnSettings.Text = "   Ayarlar";
            btnSettings.Size = new Size(184, 42);
            btnSettings.Left = 8;
            btnSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSettings.Top = pnlSidebar.ClientSize.Height - 58;
            btnSettings.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnSettings.Appearance.Options.UseFont = true;
            btnSettings.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            btnSettings.Appearance.Options.UseTextOptions = true;

            pnlSidebar.Resize += (s, e) =>
            {
                btnSettings.Top = pnlSidebar.ClientSize.Height - 58;
            };

            void LayoutTopBarButtons()
            {
                int w = pnlTopBar.ClientSize.Width;
                if (w < 400) return;
                btnClose.Left = w - 44;
                if (_btnMaximize != null)
                {
                    _btnMaximize.Left = w - 84;
                    _btnMaximize.Top = btnClose.Top;
                    _btnMaximize.BringToFront();
                }
                btnMinimize.Left = w - 124;
                btnUser.Left = w - 134 - btnUser.Width;
                btnNotification.Left = btnUser.Left - 50;
                lblNotificationBadge.Left = btnNotification.Right - 14;
                lblNotificationBadge.Top = btnNotification.Top + 2;
            }

            pnlTopBar.Resize += (s, e) => LayoutTopBarButtons();
            this.Load += (s, e) => LayoutTopBarButtons();
            LayoutTopBarButtons();
        }

        private void StyleSidebarNavButton(SimpleButton btn, string label, int top)
        {
            btn.Text = label;
            btn.Location = new Point(8, top);
            btn.Size = new Size(184, 42);
            btn.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btn.Appearance.Options.UseFont = true;
            btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            btn.Appearance.Options.UseTextOptions = true;
        }

        private void ToggleMaximize()
        {
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                if (_btnMaximize != null) _btnMaximize.Text = "\uE922";
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                if (_btnMaximize != null) _btnMaximize.Text = "\uE923";
            }
        }

        /// <summary>
        /// Sol menüye Gemini AI Asistan butonunu ekler (AI-5)
        /// </summary>
        private void SetupAIAssistantButton()
        {
            _btnAI = new SimpleButton
            {
                Name = "btnAI",
                Text = "   Yapay Zeka",
                ToolTip = "Yapay Zeka Asistanı (Gemini)",
                Location = new Point(8, 304),
                Size = new Size(184, 42),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            _btnAI.Appearance.BackColor = Color.Transparent;
            _btnAI.Appearance.BorderColor = Color.Transparent;
            _btnAI.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnAI.Appearance.ForeColor = ColorPalette.AccentSkyBlue;
            _btnAI.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            _btnAI.Appearance.Options.UseBackColor = true;
            _btnAI.Appearance.Options.UseBorderColor = true;
            _btnAI.Appearance.Options.UseFont = true;
            _btnAI.Appearance.Options.UseForeColor = true;
            _btnAI.Appearance.Options.UseTextOptions = true;
            _btnAI.AppearanceHovered.BackColor = ColorPalette.BackgroundSlateMedium;
            _btnAI.AppearanceHovered.Options.UseBackColor = true;
            _btnAI.Click += (s, e) =>
            {
                var aiContent = _serviceProvider.GetRequiredService<Content.AIAsistanContent>();
                LoadContent(aiContent);
                UpdateSidebarSelection(_btnAI);
            };
            _btnAI.MouseEnter += SidebarButton_MouseEnter;
            _btnAI.MouseLeave += SidebarButton_MouseLeave;
            pnlSidebar.Controls.Add(_btnAI);
        }

        /// <summary>
        /// Gerçek bekleyen davet sayısını bildirim rozetine yükler (FIX-2)
        /// </summary>
        private async System.Threading.Tasks.Task LoadNotificationCountAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SessionManager.CurrentUser?.Email))
                {
                    lblNotificationBadge.Visible = false;
                    return;
                }

                var invitationService = _serviceProvider.GetRequiredService<IInvitationService>();
                var pending = await invitationService.GetUserPendingInvitationsAsync(SessionManager.CurrentUser.Email);
                var count = pending.Count();

                var notificationService = _serviceProvider.GetService<INotificationService>();
                if (notificationService != null && SessionManager.CurrentUserId > 0)
                {
                    count += await notificationService.GetUnreadCountAsync(SessionManager.CurrentUserId);
                }

                lblNotificationBadge.Text = count > 9 ? "9+" : count.ToString();
                lblNotificationBadge.Visible = count > 0;
            }
            catch
            {
                lblNotificationBadge.Visible = false;
            }
        }

        /// <summary>
        /// Üst arama çubuğunda Enter'a basıldığında ilgili modülde arama yapar (FIX-2)
        /// </summary>
        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            var query = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) return;

            // Açık olan içeriğin içindeki ilk TextEdit (txtSearch) alanına sorguyu aktar
            if (_currentContent != null)
            {
                var innerSearch = _currentContent.Controls.Find("txtSearch", true).OfType<TextEdit>().FirstOrDefault();
                if (innerSearch != null)
                {
                    innerSearch.Text = query;
                    return;
                }
            }

            // Ana paneldeyse Projeler ekranını açıp aramayı aktar
            var projectsContent = _serviceProvider.GetRequiredService<Content.ProjectsContent>();
            LoadContent(projectsContent);
            UpdateSidebarSelection(btnProjects);
            var projSearch = projectsContent.Controls.Find("txtSearch", true).OfType<TextEdit>().FirstOrDefault();
            if (projSearch != null)
            {
                projSearch.Text = query;
            }
        }
    }
}