using Octokit;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.UI.Helpers;

namespace ProjectTracker.UI.Forms.Dashboard.Content
{
    /// <summary>
    /// User Settings content - Profile and GitHub token management
    /// </summary>
    public partial class UserSettingsContent : UserControl
    {
        private readonly ITokenPoolService _tokenPoolService;
        private readonly IUserService _userService;
        private readonly ICurrentUserService _currentUserService;
        private bool _isTokenVisible = false;
        private bool _hasExistingToken = false;
        private int? _existingTokenId = null;

        // Programmatic controls for token reset & password change
        private DevExpress.XtraEditors.SimpleButton _btnDeleteToken = null!;
        private DevExpress.XtraEditors.PanelControl _pnlSecuritySection = null!;
        private DevExpress.XtraEditors.TextEdit _txtCurrentPassword = null!;
        private DevExpress.XtraEditors.TextEdit _txtNewPassword = null!;
        private DevExpress.XtraEditors.TextEdit _txtConfirmPassword = null!;
        private DevExpress.XtraEditors.SimpleButton _btnChangePassword = null!;

        public UserSettingsContent(
            ITokenPoolService tokenPoolService,
            IUserService userService,
            ICurrentUserService currentUserService)
        {
            _tokenPoolService = tokenPoolService;
            _userService = userService;
            _currentUserService = currentUserService;
            
            InitializeComponent();
            SetupControls();
            SetupEvents();
        }

        private void SetupControls()
        {
            // Email is read-only (cannot be changed)
            txtEmail.Properties.ReadOnly = true;
            txtEmail.Properties.Appearance.ForeColor = ColorPalette.TextMuted;
            txtEmail.Properties.Appearance.Options.UseForeColor = true;

            pnlContent.AutoScroll = true;

            // Add Delete / Replace Token button to GitHub section
            _btnDeleteToken = new DevExpress.XtraEditors.SimpleButton
            {
                Name = "btnDeleteToken",
                Text = "Token Sil / Değiştir",
                Location = new Point(btnValidateToken.Right + 10, btnValidateToken.Top),
                Size = new Size(145, btnValidateToken.Height),
                Visible = false
            };
            _btnDeleteToken.Appearance.BackColor = ColorPalette.DangerRed;
            _btnDeleteToken.Appearance.ForeColor = Color.White;
            _btnDeleteToken.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _btnDeleteToken.Appearance.Options.UseBackColor = true;
            _btnDeleteToken.Appearance.Options.UseForeColor = true;
            _btnDeleteToken.Appearance.Options.UseFont = true;
            _btnDeleteToken.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlGitHubSection.Controls.Add(_btnDeleteToken);

            // Build Security / Password Change panel
            _pnlSecuritySection = new DevExpress.XtraEditors.PanelControl
            {
                Name = "pnlSecuritySection",
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Location = new Point(0, pnlGitHubSection.Bottom + 20),
                Size = new Size(600, 235),
                Padding = new Padding(20)
            };
            _pnlSecuritySection.Appearance.BackColor = Color.FromArgb(36, 43, 61);
            _pnlSecuritySection.Appearance.Options.UseBackColor = true;

            var lblSecTitle = new DevExpress.XtraEditors.LabelControl
            {
                Text = "Güvenlik ve Şifre Değiştir",
                Location = new Point(20, 15),
                Size = new Size(280, 25)
            };
            lblSecTitle.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSecTitle.Appearance.ForeColor = Color.FromArgb(91, 141, 239);
            lblSecTitle.Appearance.Options.UseFont = true;
            lblSecTitle.Appearance.Options.UseForeColor = true;

            DevExpress.XtraEditors.LabelControl MakeLabel(string text, int y)
            {
                var lbl = new DevExpress.XtraEditors.LabelControl { Text = text, Location = new Point(20, y), Size = new Size(148, 20) };
                lbl.Appearance.Font = new Font("Segoe UI", 9F);
                lbl.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
                lbl.Appearance.Options.UseFont = true;
                lbl.Appearance.Options.UseForeColor = true;
                return lbl;
            }

            DevExpress.XtraEditors.TextEdit MakePassInput(string name, int y)
            {
                var txt = new DevExpress.XtraEditors.TextEdit { Name = name, Location = new Point(175, y - 3), Size = new Size(420, 28) };
                txt.Properties.Appearance.BackColor = Color.FromArgb(30, 42, 58);
                txt.Properties.Appearance.BorderColor = Color.FromArgb(51, 65, 85);
                txt.Properties.Appearance.ForeColor = Color.White;
                txt.Properties.Appearance.Options.UseBackColor = true;
                txt.Properties.Appearance.Options.UseBorderColor = true;
                txt.Properties.Appearance.Options.UseForeColor = true;
                txt.Properties.AutoHeight = false;
                txt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
                txt.Properties.UseSystemPasswordChar = true;
                return txt;
            }

            _txtCurrentPassword = MakePassInput("txtCurrentPassword", 55);
            _txtNewPassword = MakePassInput("txtNewPassword", 95);
            _txtConfirmPassword = MakePassInput("txtConfirmPassword", 135);

            _btnChangePassword = new DevExpress.XtraEditors.SimpleButton
            {
                Name = "btnChangePassword",
                Text = "Şifreyi Güncelle",
                Location = new Point(175, 178),
                Size = new Size(160, 34),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            _btnChangePassword.Appearance.BackColor = ColorPalette.AccentRoyalBlue;
            _btnChangePassword.Appearance.ForeColor = Color.White;
            _btnChangePassword.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnChangePassword.Appearance.Options.UseBackColor = true;
            _btnChangePassword.Appearance.Options.UseForeColor = true;
            _btnChangePassword.Appearance.Options.UseFont = true;

            _pnlSecuritySection.Controls.Add(lblSecTitle);
            _pnlSecuritySection.Controls.Add(MakeLabel("Mevcut Şifre:", 55));
            _pnlSecuritySection.Controls.Add(_txtCurrentPassword);
            _pnlSecuritySection.Controls.Add(MakeLabel("Yeni Şifre:", 95));
            _pnlSecuritySection.Controls.Add(_txtNewPassword);
            _pnlSecuritySection.Controls.Add(MakeLabel("Yeni Şifre (Tekrar):", 135));
            _pnlSecuritySection.Controls.Add(_txtConfirmPassword);
            _pnlSecuritySection.Controls.Add(_btnChangePassword);

            pnlContent.Controls.Add(_pnlSecuritySection);

            // Modern kart kenarlığı ve responsive genişlik
            lblTitle.Text = "Kullanıcı Ayarları";
            lblProfileTitle.Text = "Profil Bilgileri";
            lblGitHubTitle.Text = "GitHub Entegrasyonu";
            btnSaveChanges.Text = "Değişiklikleri Kaydet";
            btnToggleToken.Text = "Göster";
            btnToggleToken.Width = 65;

            // Tüm kartlardaki inputları 175px dikey çizgisine hizala
            txtFullName.Left = 175;
            txtEmail.Left = 175;
            txtDepartment.Left = 175;
            txtGitHubUsername.Left = 175;
            txtGitHubToken.Left = 175;
            btnToggleToken.Left = txtGitHubToken.Right + 8;
            lblTokenStatus.Left = 175;
            btnValidateToken.Left = 175;
            _btnDeleteToken.Left = btnValidateToken.Right + 10;

            var cards = new Control[] { pnlProfileSection, pnlGitHubSection, _pnlSecuritySection };
            foreach (var c in cards)
            {
                FormStyleHelper.ApplyModernCardStyle(c, 8);
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }

            void StretchCards()
            {
                int w = Math.Max(620, Math.Min(920, pnlContent.ClientSize.Width - 40));
                foreach (var c in cards)
                {
                    c.Width = w;
                    c.Invalidate();
                }
            }
            pnlContent.Resize += (s, e) => StretchCards();
            this.Load += (s, e) => StretchCards();
        }

        /// <summary>
        /// Load data when control becomes visible
        /// </summary>
        protected override async void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                await LoadDataAsync();
            }
        }

        #region Events

        private void SetupEvents()
        {
            btnToggleToken.Click += BtnToggleToken_Click;
            btnValidateToken.Click += async (s, e) => await ValidateTokenAsync();
            btnSaveChanges.Click += async (s, e) => await SaveChangesAsync();
            _btnDeleteToken.Click += async (s, e) => await DeleteOrUnlockTokenAsync();
            _btnChangePassword.Click += async (s, e) => await ChangePasswordAsync();
        }

        private void BtnToggleToken_Click(object? sender, EventArgs e)
        {
            _isTokenVisible = !_isTokenVisible;
            txtGitHubToken.Properties.UseSystemPasswordChar = !_isTokenVisible;
            btnToggleToken.Text = _isTokenVisible ? "Gizle" : "Göster";
        }

        #endregion

        #region Data Operations

        private async Task LoadDataAsync()
        {
            try
            {
                var userId = _currentUserService.CurrentUserId;
                
                // Load user profile
                var user = await _userService.GetUserByIdAsync(userId);
                if (user != null)
                {
                    txtFullName.Text = user.FullName ?? string.Empty;
                    txtEmail.Text = user.Email ?? string.Empty;
                    txtDepartment.Text = user.Department ?? string.Empty;
                    txtGitHubUsername.Text = user.GitHubUsername ?? string.Empty;
                }

                // Load existing token
                var tokens = await _tokenPoolService.GetUserTokensAsync(userId);
                var existingToken = tokens.FirstOrDefault();
                
                if (existingToken != null)
                {
                    _hasExistingToken = true;
                    _existingTokenId = existingToken.GitHubTokenId;
                    txtGitHubToken.Text = "••••••••••••••••••••"; // Masked
                    txtGitHubToken.Properties.ReadOnly = true;
                    _btnDeleteToken.Visible = true;
                    
                    UpdateTokenStatus(existingToken.RateLimitRemaining, existingToken.IsActive);
                }
                else
                {
                    _hasExistingToken = false;
                    _existingTokenId = null;
                    txtGitHubToken.Text = string.Empty;
                    txtGitHubToken.Properties.ReadOnly = false;
                    _btnDeleteToken.Visible = false;
                    lblTokenStatus.Text = "Token Durumu: Yapılandırılmadı";
                    lblTokenStatus.Appearance.ForeColor = ColorPalette.TextMuted;
                    lblTokenStatus.Appearance.Options.UseForeColor = true;
                }
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Ayarlar yüklenemedi: {ex.Message}");
            }
        }

        private void UpdateTokenStatus(int rateLimit, bool isActive)
        {
            if (!isActive)
            {
                lblTokenStatus.Text = "Token Durumu: Pasif";
                lblTokenStatus.Appearance.ForeColor = ColorPalette.DangerRed;
            }
            else if (rateLimit > 1000)
            {
                lblTokenStatus.Text = $"Token Durumu: Geçerli ({rateLimit:N0}/5.000 kalan istek)";
                lblTokenStatus.Appearance.ForeColor = ColorPalette.SuccessGreen;
            }
            else if (rateLimit > 100)
            {
                lblTokenStatus.Text = $"Token Durumu: Düşük Limit ({rateLimit:N0}/5.000 kalan istek)";
                lblTokenStatus.Appearance.ForeColor = ColorPalette.WarningOrange;
            }
            else
            {
                lblTokenStatus.Text = $"Token Durumu: Limit Doldu ({rateLimit:N0}/5.000 kalan istek)";
                lblTokenStatus.Appearance.ForeColor = ColorPalette.DangerRed;
            }
            lblTokenStatus.Appearance.Options.UseForeColor = true;
        }

        private async Task DeleteOrUnlockTokenAsync()
        {
            if (!_hasExistingToken || !_existingTokenId.HasValue)
            {
                txtGitHubToken.Properties.ReadOnly = false;
                txtGitHubToken.Text = string.Empty;
                txtGitHubToken.Focus();
                return;
            }

            if (!FormStyleHelper.ShowQuestion("Mevcut GitHub token kaydını silip yeni bir token girmek istiyor musunuz?"))
                return;

            try
            {
                _btnDeleteToken.Enabled = false;
                await _tokenPoolService.RemoveTokenAsync(_existingTokenId.Value, _currentUserService.CurrentUserId);
                _hasExistingToken = false;
                _existingTokenId = null;
                txtGitHubToken.Properties.ReadOnly = false;
                txtGitHubToken.Text = string.Empty;
                _btnDeleteToken.Visible = false;
                lblTokenStatus.Text = "Token Durumu: Silindi - Yeni token girebilirsiniz";
                lblTokenStatus.Appearance.ForeColor = ColorPalette.WarningAmber;
                lblTokenStatus.Appearance.Options.UseForeColor = true;
                txtGitHubToken.Focus();
                FormStyleHelper.ShowSuccess("GitHub token silindi. Yeni bir token girip kaydedebilirsiniz.");
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Token silinemedi: {ex.Message}");
            }
            finally
            {
                _btnDeleteToken.Enabled = true;
            }
        }

        private async Task ChangePasswordAsync()
        {
            var currentPass = _txtCurrentPassword.Text ?? string.Empty;
            var newPass = _txtNewPassword.Text ?? string.Empty;
            var confirmPass = _txtConfirmPassword.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(currentPass) || string.IsNullOrWhiteSpace(newPass))
            {
                FormStyleHelper.ShowWarning("Lütfen mevcut şifrenizi ve yeni şifrenizi girin.");
                return;
            }

            if (newPass.Length < 6)
            {
                FormStyleHelper.ShowWarning("Yeni şifre en az 6 karakter olmalıdır.");
                _txtNewPassword.Focus();
                return;
            }

            if (newPass != confirmPass)
            {
                FormStyleHelper.ShowWarning("Yeni şifre ve tekrar alanı birbiriyle eşleşmiyor.");
                _txtConfirmPassword.Focus();
                return;
            }

            try
            {
                _btnChangePassword.Enabled = false;
                _btnChangePassword.Text = "Güncelleniyor...";
                await _userService.ChangePasswordAsync(_currentUserService.CurrentUserId, currentPass, newPass);
                _txtCurrentPassword.Text = string.Empty;
                _txtNewPassword.Text = string.Empty;
                _txtConfirmPassword.Text = string.Empty;
                FormStyleHelper.ShowSuccess("Şifreniz başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Şifre güncellenemedi: {ex.Message}");
            }
            finally
            {
                _btnChangePassword.Enabled = true;
                _btnChangePassword.Text = "Şifreyi Güncelle";
            }
        }

        private async Task ValidateTokenAsync()
        {
            var token = txtGitHubToken.Text?.Trim();
            
            if (string.IsNullOrEmpty(token) || token.StartsWith("••"))
            {
                // If masked, validate existing token
                if (_hasExistingToken)
                {
                    FormStyleHelper.ShowInfo("Token zaten yapılandırılmış. Değiştirmek için 'Token Sil / Değiştir' butonunu kullanın.");
                    return;
                }
                FormStyleHelper.ShowWarning("Lütfen doğrulamak için bir GitHub token girin.");
                return;
            }

            // Basic format check
            if (!token.StartsWith("ghp_") && !token.StartsWith("github_pat_"))
            {
                FormStyleHelper.ShowWarning("Geçersiz token biçimi. Token 'ghp_' veya 'github_pat_' ile başlamalıdır.");
                return;
            }

            try
            {
                btnValidateToken.Enabled = false;
                btnValidateToken.Text = "Kontrol ediliyor...";

                // Test token with GitHub API
                var client = new GitHubClient(new ProductHeaderValue("ProjectTracker"));
                client.Credentials = new Credentials(token);
                
                var user = await client.User.Current();
                var rateLimit = await client.RateLimit.GetRateLimits();
                
                var remaining = rateLimit.Resources.Core.Remaining;
                
                FormStyleHelper.ShowSuccess($"Token geçerli! GitHub kullanıcısı: {user.Login}, kalan API isteği: {remaining}");
                UpdateTokenStatus(remaining, true);
                
                // Auto-fill username if empty
                if (string.IsNullOrEmpty(txtGitHubUsername.Text))
                {
                    txtGitHubUsername.Text = user.Login;
                }
            }
            catch (AuthorizationException)
            {
                FormStyleHelper.ShowError("Geçersiz token. Lütfen GitHub Kişisel Erişim Belirtecinizi (PAT) kontrol edin.");
                lblTokenStatus.Text = "Token Durumu: Geçersiz token";
                lblTokenStatus.Appearance.ForeColor = ColorPalette.DangerRed;
                lblTokenStatus.Appearance.Options.UseForeColor = true;
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Doğrulama başarısız: {ex.Message}");
            }
            finally
            {
                btnValidateToken.Enabled = true;
                btnValidateToken.Text = "Doğrula";
            }
        }

        private async Task SaveChangesAsync()
        {
            var fullName = txtFullName.Text?.Trim();
            var department = txtDepartment.Text?.Trim();
            var gitHubUsername = txtGitHubUsername.Text?.Trim();
            var gitHubToken = txtGitHubToken.Text?.Trim();

            // Validation
            if (string.IsNullOrEmpty(fullName))
            {
                FormStyleHelper.ShowWarning("Ad soyad zorunludur.");
                txtFullName.Focus();
                return;
            }

            try
            {
                btnSaveChanges.Enabled = false;
                btnSaveChanges.Text = "Kaydediliyor...";

                var userId = _currentUserService.CurrentUserId;

                // Update user profile (email is not updated - read only)
                var updateDto = new UpdateUserDto
                {
                    FullName = fullName,
                    Email = txtEmail.Text ?? string.Empty, // Keep existing email
                    Department = department,
                    GitHubUsername = gitHubUsername
                };

                await _userService.UpdateUserProfileAsync(userId, updateDto);

                // Handle GitHub token
                if (!string.IsNullOrEmpty(gitHubToken) && !gitHubToken.StartsWith("••"))
                {
                    // New token entered
                    if (gitHubToken.StartsWith("ghp_") || gitHubToken.StartsWith("github_pat_"))
                    {
                        // Remove existing token if any
                        if (_hasExistingToken && _existingTokenId.HasValue)
                        {
                            await _tokenPoolService.RemoveTokenAsync(_existingTokenId.Value, userId);
                        }

                        // Add new token
                        var tokenDto = new SaveGitHubTokenDto
                        {
                            Token = gitHubToken,
                            GitHubUsername = gitHubUsername
                        };
                        await _tokenPoolService.AddTokenAsync(userId, tokenDto);
                    }
                }

                FormStyleHelper.ShowSuccess("Ayarlar başarıyla kaydedildi!");
                
                // Reload to refresh token status
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Ayarlar kaydedilemedi: {ex.Message}");
            }
            finally
            {
                btnSaveChanges.Enabled = true;
                btnSaveChanges.Text = "Değişiklikleri Kaydet";
            }
        }

        #endregion
    }
}
