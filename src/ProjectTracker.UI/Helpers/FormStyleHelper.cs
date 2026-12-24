using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ProjectTracker.UI.Forms.Common;

namespace ProjectTracker.UI.Helpers
{
    /// <summary>
    /// Helper class for applying consistent modern dark theme styling to form controls
    /// </summary>
    public static class FormStyleHelper
    {
        #region Color Constants
        
        // Background colors
        public static readonly Color FormBackground = Color.FromArgb(26, 31, 38);      // #1A1F26
        public static readonly Color PanelBackground = Color.FromArgb(36, 43, 61);     // #242B3D
        public static readonly Color InputBackground = Color.FromArgb(30, 42, 58);     // #1E2A3A
        public static readonly Color InputBorder = Color.FromArgb(51, 65, 85);         // #334155
        
        // Text colors
        public static readonly Color TextWhite = Color.FromArgb(248, 250, 252);        // #F8FAFC
        public static readonly Color TextLabel = Color.FromArgb(203, 213, 225);        // #CBD5E1
        public static readonly Color TextPlaceholder = Color.FromArgb(148, 163, 184);  // #94A3B8
        
        // Button colors
        public static readonly Color ButtonPrimary = Color.FromArgb(91, 141, 239);     // #5B8DEF
        public static readonly Color ButtonSecondary = Color.FromArgb(51, 65, 85);     // #334155
        public static readonly Color ButtonDanger = Color.FromArgb(239, 68, 68);       // #EF4444
        
        // Accent
        public static readonly Color AccentBlue = Color.FromArgb(91, 141, 239);        // #5B8DEF
        
        // Message colors (from ColorPalette)
        public static readonly Color SuccessGreen = Color.FromArgb(16, 185, 129);      // #10B981
        public static readonly Color WarningOrange = Color.FromArgb(249, 115, 22);     // #F97316
        public static readonly Color InfoBlue = Color.FromArgb(91, 141, 239);          // #5B8DEF
        public static readonly Color ErrorRed = Color.FromArgb(239, 68, 68);           // #EF4444
        
        #endregion

        #region TextEdit Styling
        
        /// <summary>
        /// Apply modern dark theme to TextEdit control
        /// </summary>
        public static void ApplyTextEditStyle(TextEdit textEdit)
        {
            textEdit.Properties.Appearance.BackColor = InputBackground;
            textEdit.Properties.Appearance.BorderColor = InputBorder;
            textEdit.Properties.Appearance.ForeColor = TextWhite;
            textEdit.Properties.Appearance.Options.UseBackColor = true;
            textEdit.Properties.Appearance.Options.UseBorderColor = true;
            textEdit.Properties.Appearance.Options.UseForeColor = true;
            textEdit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        /// <summary>
        /// Apply modern dark theme to MemoEdit control
        /// </summary>
        public static void ApplyMemoEditStyle(MemoEdit memoEdit)
        {
            memoEdit.Properties.Appearance.BackColor = InputBackground;
            memoEdit.Properties.Appearance.BorderColor = InputBorder;
            memoEdit.Properties.Appearance.ForeColor = TextWhite;
            memoEdit.Properties.Appearance.Options.UseBackColor = true;
            memoEdit.Properties.Appearance.Options.UseBorderColor = true;
            memoEdit.Properties.Appearance.Options.UseForeColor = true;
            memoEdit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        #endregion

        #region ComboBox/LookUpEdit Styling

        /// <summary>
        /// Apply modern dark theme to ComboBoxEdit control
        /// </summary>
        public static void ApplyComboBoxStyle(ComboBoxEdit comboBox)
        {
            comboBox.Properties.Appearance.BackColor = InputBackground;
            comboBox.Properties.Appearance.BorderColor = InputBorder;
            comboBox.Properties.Appearance.ForeColor = TextWhite;
            comboBox.Properties.Appearance.Options.UseBackColor = true;
            comboBox.Properties.Appearance.Options.UseBorderColor = true;
            comboBox.Properties.Appearance.Options.UseForeColor = true;
            comboBox.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        /// <summary>
        /// Apply modern dark theme to LookUpEdit control
        /// </summary>
        public static void ApplyLookUpEditStyle(LookUpEdit lookUpEdit)
        {
            lookUpEdit.Properties.Appearance.BackColor = InputBackground;
            lookUpEdit.Properties.Appearance.BorderColor = InputBorder;
            lookUpEdit.Properties.Appearance.ForeColor = TextWhite;
            lookUpEdit.Properties.Appearance.Options.UseBackColor = true;
            lookUpEdit.Properties.Appearance.Options.UseBorderColor = true;
            lookUpEdit.Properties.Appearance.Options.UseForeColor = true;
            lookUpEdit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        #endregion

        #region DateEdit Styling

        /// <summary>
        /// Apply modern dark theme to DateEdit control
        /// </summary>
        public static void ApplyDateEditStyle(DateEdit dateEdit)
        {
            dateEdit.Properties.Appearance.BackColor = InputBackground;
            dateEdit.Properties.Appearance.BorderColor = InputBorder;
            dateEdit.Properties.Appearance.ForeColor = TextWhite;
            dateEdit.Properties.Appearance.Options.UseBackColor = true;
            dateEdit.Properties.Appearance.Options.UseBorderColor = true;
            dateEdit.Properties.Appearance.Options.UseForeColor = true;
            dateEdit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        #endregion

        #region SpinEdit Styling

        /// <summary>
        /// Apply modern dark theme to SpinEdit control
        /// </summary>
        public static void ApplySpinEditStyle(SpinEdit spinEdit)
        {
            spinEdit.Properties.Appearance.BackColor = InputBackground;
            spinEdit.Properties.Appearance.BorderColor = InputBorder;
            spinEdit.Properties.Appearance.ForeColor = TextWhite;
            spinEdit.Properties.Appearance.Options.UseBackColor = true;
            spinEdit.Properties.Appearance.Options.UseBorderColor = true;
            spinEdit.Properties.Appearance.Options.UseForeColor = true;
            spinEdit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        #endregion

        #region Button Styling

        /// <summary>
        /// Apply primary button style (blue accent)
        /// </summary>
        public static void ApplyPrimaryButtonStyle(SimpleButton button)
        {
            button.Appearance.BackColor = ButtonPrimary;
            button.Appearance.BorderColor = ButtonPrimary;
            button.Appearance.ForeColor = TextWhite;
            button.Appearance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseBorderColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
        }

        /// <summary>
        /// Apply secondary button style (slate gray)
        /// </summary>
        public static void ApplySecondaryButtonStyle(SimpleButton button)
        {
            button.Appearance.BackColor = ButtonSecondary;
            button.Appearance.BorderColor = ButtonSecondary;
            button.Appearance.ForeColor = TextLabel;
            button.Appearance.Font = new Font("Segoe UI", 9.75F);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseBorderColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
        }

        /// <summary>
        /// Apply danger button style (red)
        /// </summary>
        public static void ApplyDangerButtonStyle(SimpleButton button)
        {
            button.Appearance.BackColor = ButtonDanger;
            button.Appearance.BorderColor = ButtonDanger;
            button.Appearance.ForeColor = TextWhite;
            button.Appearance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseBorderColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
        }

        #endregion

        #region Label Styling

        /// <summary>
        /// Apply label style for form field labels
        /// </summary>
        public static void ApplyLabelStyle(LabelControl label)
        {
            label.Appearance.ForeColor = TextLabel;
            label.Appearance.Font = new Font("Segoe UI", 9F);
            label.Appearance.Options.UseForeColor = true;
            label.Appearance.Options.UseFont = true;
        }

        /// <summary>
        /// Apply title style for section headers
        /// </summary>
        public static void ApplyTitleStyle(LabelControl label)
        {
            label.Appearance.ForeColor = TextWhite;
            label.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label.Appearance.Options.UseForeColor = true;
            label.Appearance.Options.UseFont = true;
        }

        /// <summary>
        /// Apply subtitle style
        /// </summary>
        public static void ApplySubtitleStyle(LabelControl label)
        {
            label.Appearance.ForeColor = TextLabel;
            label.Appearance.Font = new Font("Segoe UI", 9.75F);
            label.Appearance.Options.UseForeColor = true;
            label.Appearance.Options.UseFont = true;
        }

        #endregion

        #region Panel/GroupControl Styling

        /// <summary>
        /// Apply header panel style
        /// </summary>
        public static void ApplyHeaderPanelStyle(PanelControl panel)
        {
            panel.Appearance.BackColor = FormBackground;
            panel.Appearance.Options.UseBackColor = true;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        /// <summary>
        /// Apply form panel style
        /// </summary>
        public static void ApplyFormPanelStyle(PanelControl panel)
        {
            panel.Appearance.BackColor = PanelBackground;
            panel.Appearance.Options.UseBackColor = true;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        /// <summary>
        /// Apply group control style
        /// </summary>
        public static void ApplyGroupControlStyle(GroupControl groupControl)
        {
            groupControl.Appearance.BackColor = FormBackground;
            groupControl.Appearance.Options.UseBackColor = true;
            groupControl.AppearanceCaption.ForeColor = AccentBlue;
            groupControl.AppearanceCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupControl.AppearanceCaption.Options.UseForeColor = true;
            groupControl.AppearanceCaption.Options.UseFont = true;
            groupControl.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        }

        #endregion

        #region Message Box Methods

        /// <summary>
        /// Mesaj türleri
        /// </summary>
        public enum MessageType
        {
            Success,
            Warning,
            Error,
            Info,
            Question
        }

        /// <summary>
        /// Shows a success message
        /// </summary>
        public static void ShowSuccess(string message, string title = "Başarılı")
        {
            FrmMessage.Show(message, title, MessageBoxButtons.OK, MessageType.Success);
        }

        /// <summary>
        /// Shows a warning message
        /// </summary>
        public static void ShowWarning(string message, string title = "Uyarı")
        {
            FrmMessage.Show(message, title, MessageBoxButtons.OK, MessageType.Warning);
        }

        /// <summary>
        /// Shows an error message
        /// </summary>
        public static void ShowError(string message, string title = "Hata")
        {
            FrmMessage.Show(message, title, MessageBoxButtons.OK, MessageType.Error);
        }

        /// <summary>
        /// Shows an info message
        /// </summary>
        public static void ShowInfo(string message, string title = "Bilgi")
        {
            FrmMessage.Show(message, title, MessageBoxButtons.OK, MessageType.Info);
        }

        /// <summary>
        /// Shows a confirmation question (Yes/No)
        /// </summary>
        public static bool ShowQuestion(string message, string title = "Onay")
        {
            var result = FrmMessage.Show(message, title, MessageBoxButtons.YesNo, MessageType.Question);
            return result == DialogResult.Yes;
        }

        /// <summary>
        /// Shows a confirmation question (Yes/No/Cancel)
        /// </summary>
        public static DialogResult ShowQuestionWithCancel(string message, string title = "Onay")
        {
            return FrmMessage.Show(message, title, MessageBoxButtons.YesNoCancel, MessageType.Question);
        }

        /// <summary>
        /// Shows a delete confirmation dialog
        /// </summary>
        public static bool ShowDeleteConfirmation(string itemName = "bu öğeyi")
        {
            return ShowQuestion(
                $"{itemName} silmek istediğinizden emin misiniz?\nBu işlem geri alınamaz.",
                "Silme Onayı");
        }

        /// <summary>
        /// Shows a save confirmation dialog
        /// </summary>
        public static DialogResult ShowSaveConfirmation(string itemName = "değişiklikler")
        {
            return ShowQuestionWithCancel(
                $"Kaydedilmemiş {itemName} var. Kaydetmek ister misiniz?",
                "Kaydet");
        }

        /// <summary>
        /// Mesaj türüne göre renk döndürür
        /// </summary>
        public static Color GetMessageColor(MessageType type)
        {
            return type switch
            {
                MessageType.Success => SuccessGreen,
                MessageType.Warning => WarningOrange,
                MessageType.Error => ErrorRed,
                MessageType.Info => InfoBlue,
                MessageType.Question => InfoBlue,
                _ => TextWhite
            };
        }

        /// <summary>
        /// Mesaj türüne göre ikon döndürür
        /// </summary>
        public static MessageBoxIcon GetMessageIcon(MessageType type)
        {
            return type switch
            {
                MessageType.Success => MessageBoxIcon.Information,
                MessageType.Warning => MessageBoxIcon.Warning,
                MessageType.Error => MessageBoxIcon.Error,
                MessageType.Info => MessageBoxIcon.Information,
                MessageType.Question => MessageBoxIcon.Question,
                _ => MessageBoxIcon.None
            };
        }

        #endregion

        #region Inline Message Panel

        /// <summary>
        /// Form içi mesaj paneli oluşturur (toast benzeri)
        /// </summary>
        public static PanelControl CreateMessagePanel(Control parent, string message, MessageType type)
        {
            var panel = new PanelControl
            {
                Height = 45,
                Dock = DockStyle.Top,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };

            var accentColor = GetMessageColor(type);
            panel.Appearance.BackColor = Color.FromArgb(40, accentColor.R, accentColor.G, accentColor.B);
            panel.Appearance.Options.UseBackColor = true;

            // Sol kenar accent çizgisi
            var accentBar = new PanelControl
            {
                Width = 4,
                Dock = DockStyle.Left,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            accentBar.Appearance.BackColor = accentColor;
            accentBar.Appearance.Options.UseBackColor = true;

            // Mesaj label
            var label = new LabelControl
            {
                Text = message,
                AutoSizeMode = LabelAutoSizeMode.None,
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 0, 0)
            };
            label.Appearance.ForeColor = TextWhite;
            label.Appearance.Font = new Font("Segoe UI", 9.75F);
            label.Appearance.Options.UseForeColor = true;
            label.Appearance.Options.UseFont = true;
            label.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            // Kapatma butonu
            var closeButton = new SimpleButton
            {
                Text = "✕",
                Width = 30,
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand
            };
            closeButton.Appearance.BackColor = Color.Transparent;
            closeButton.Appearance.BorderColor = Color.Transparent;
            closeButton.Appearance.ForeColor = TextLabel;
            closeButton.Appearance.Options.UseBackColor = true;
            closeButton.Appearance.Options.UseBorderColor = true;
            closeButton.Appearance.Options.UseForeColor = true;
            closeButton.Click += (s, e) =>
            {
                panel.Visible = false;
                parent.Controls.Remove(panel);
                panel.Dispose();
            };

            panel.Controls.Add(label);
            panel.Controls.Add(accentBar);
            panel.Controls.Add(closeButton);

            return panel;
        }

        /// <summary>
        /// Form içi başarı mesajı gösterir
        /// </summary>
        public static void ShowInlineSuccess(Control parent, string message)
        {
            var panel = CreateMessagePanel(parent, message, MessageType.Success);
            parent.Controls.Add(panel);
            panel.BringToFront();
        }

        /// <summary>
        /// Form içi hata mesajı gösterir
        /// </summary>
        public static void ShowInlineError(Control parent, string message)
        {
            var panel = CreateMessagePanel(parent, message, MessageType.Error);
            parent.Controls.Add(panel);
            panel.BringToFront();
        }

        /// <summary>
        /// Form içi uyarı mesajı gösterir
        /// </summary>
        public static void ShowInlineWarning(Control parent, string message)
        {
            var panel = CreateMessagePanel(parent, message, MessageType.Warning);
            parent.Controls.Add(panel);
            panel.BringToFront();
        }

        /// <summary>
        /// Form içi bilgi mesajı gösterir
        /// </summary>
        public static void ShowInlineInfo(Control parent, string message)
        {
            var panel = CreateMessagePanel(parent, message, MessageType.Info);
            parent.Controls.Add(panel);
            panel.BringToFront();
        }

        /// <summary>
        /// Bir kontrol içindeki tüm DevExpress SimpleButton bileşenlerine
        /// koyu temaya uyumlu düz (flat) stil uygular ve okunabilir kontrast sağlar.
        /// </summary>
        public static void ApplyDarkButtonsRecursive(Control root)
        {
            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is SimpleButton btn)
                {
                    btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                    btn.Cursor = Cursors.Hand;

                    // Renkli (birincil/başarı/tehlike) butonların arka planını koru
                    var bg = btn.Appearance.BackColor;
                    bool isLightOrEmpty = bg == Color.Empty || bg == Color.Transparent || (bg.R > 210 && bg.G > 210 && bg.B > 210);

                    if (isLightOrEmpty)
                    {
                        btn.Appearance.BackColor = ColorPalette.BackgroundSlateLight;
                        btn.Appearance.ForeColor = ColorPalette.TextPrimary;
                        btn.Appearance.Options.UseBackColor = true;
                        btn.Appearance.Options.UseForeColor = true;
                        btn.AppearanceHovered.BackColor = ColorPalette.BorderSlate;
                        btn.AppearanceHovered.Options.UseBackColor = true;
                    }
                    else
                    {
                        btn.Appearance.Options.UseBackColor = true;
                        btn.Appearance.ForeColor = Color.White;
                        btn.Appearance.Options.UseForeColor = true;
                    }
                }

                if (ctrl.HasChildren)
                {
                    ApplyDarkButtonsRecursive(ctrl);
                }
            }
        }

        /// <summary>
        /// Bir kart paneline yuvarlatılmış köşe ve ince 1px Slate kenarlık uygular.
        /// </summary>
        public static void ApplyModernCardStyle(Control card, int cornerRadius = 8)
        {
            if (card is PanelControl pc)
            {
                pc.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                pc.Appearance.BackColor = ColorPalette.BackgroundSlateDark;
                pc.Appearance.Options.UseBackColor = true;
            }

            card.Paint += (s, e) =>
            {
                if (card.Width <= 2 || card.Height <= 2) return;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = CreateRoundedPath(rect, cornerRadius);
                using var pen = new Pen(ColorPalette.BorderSlate, 1f);
                e.Graphics.DrawPath(pen, path);
            };
        }

        /// <summary>
        /// Giriş ve Kayıt formları için koyu lacivert-mavi kurumsal degrade kapak görseli üretir.
        /// </summary>
        public static Bitmap CreateNavyGradientBitmap(int width, int height)
        {
            int w = Math.Max(width, 400);
            int h = Math.Max(height, 500);
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, w, h);
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    rect,
                    Color.FromArgb(18, 24, 38),
                    Color.FromArgb(37, 63, 117),
                    135f))
                {
                    g.FillRectangle(brush, rect);
                }

                // Dekoratif hafif geometrik halkalar
                using (var pen1 = new Pen(Color.FromArgb(32, 123, 168, 247), 1.5f))
                using (var pen2 = new Pen(Color.FromArgb(20, 91, 141, 239), 1.5f))
                using (var glow = new SolidBrush(Color.FromArgb(22, 91, 141, 239)))
                {
                    g.FillEllipse(glow, -80, -80, 320, 320);
                    g.DrawEllipse(pen1, -40, -40, 260, 260);
                    g.FillEllipse(glow, w - 180, h - 200, 300, 300);
                    g.DrawEllipse(pen2, w - 220, h - 240, 360, 360);
                }
            }
            return bmp;
        }

        private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion
    }
}
