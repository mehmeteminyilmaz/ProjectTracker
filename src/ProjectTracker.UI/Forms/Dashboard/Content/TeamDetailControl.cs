using DevExpress.XtraEditors;
using Microsoft.Extensions.DependencyInjection;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.UI.Helpers;
using System;
using System.Windows.Forms;

namespace ProjectTracker.UI.Forms.Dashboard.Content
{
    /// <summary>
    /// Team detail control - Create and edit teams
    /// </summary>
    public partial class TeamDetailControl : UserControl
    {
        private readonly ITeamService _teamService;
        private int? _editTeamId;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        public TeamDetailControl(ITeamService teamService)
        {
            InitializeComponent();
            _teamService = teamService;
            ApplyGroupControlStyling();
        }

        /// <summary>
        /// Parameterless constructor for Designer
        /// </summary>
        public TeamDetailControl()
        {
            InitializeComponent();
            ApplyGroupControlStyling();
        }

        /// <summary>
        /// Apply dark theme styling to GroupControls
        /// </summary>
        private void ApplyGroupControlStyling()
        {
            // Fix GroupControl content area background using LookAndFeel
            grpTeamInfo.LookAndFeel.UseDefaultLookAndFeel = false;
            grpTeamInfo.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            
            grpStatistics.LookAndFeel.UseDefaultLookAndFeel = false;
            grpStatistics.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        }

        /// <summary>
        /// Load team for editing
        /// </summary>
        public async void LoadTeamForEdit(int teamId)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _editTeamId = teamId;

                // Load team data
                var team = await _teamService.GetTeamByIdAsync(teamId);
                if (team == null)
                {
                    FormStyleHelper.ShowError("Takım bulunamadı.");
                    return;
                }

                // Populate form
                txtTeamName.Text = team.TeamName;
                txtDescription.Text = team.Description;

                // Update UI for edit mode
                lblTitle.Text = "✏️ Takımı Düzenle";
                btnSave.Text = "💾 Güncelle";
                btnDelete.Visible = true;
                
                // Enable action buttons in edit mode
                btnViewMembers.Enabled = true;
                btnViewInvitations.Enabled = true;

                // Update statistics
                lblStats.Text = $"📊 Team Overview:\r\n\r\n" +
                               $"• Members: {team.MemberCount}\r\n" +
                               $"• Active Projects: {team.ProjectCount}\r\n" +
                               $"• Created: {team.CreatedAt:dd MMM yyyy}\r\n" +
                               $"• Owner: {team.OwnerName}";
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Takım yüklenirken hata oluştu: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Back button click
        /// </summary>
        private void btnBack_Click(object? sender, EventArgs e)
        {
            var teamsContent = Program.ServiceProvider.GetRequiredService<TeamsContent>();
            ((FrmDashboard)this.ParentForm)?.LoadContent(teamsContent);
        }

        /// <summary>
        /// Save button click
        /// </summary>
        private async void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtTeamName.Text))
                {
                    FormStyleHelper.ShowWarning("Takım adı zorunludur.");
                    txtTeamName.Focus();
                    return;
                }

                Cursor = Cursors.WaitCursor;
                btnSave.Enabled = false;

                if (_editTeamId.HasValue)
                {
                    // Update existing team
                    var updateDto = new UpdateTeamDto
                    {
                        TeamId = _editTeamId.Value,
                        TeamName = txtTeamName.Text.Trim(),
                        Description = txtDescription.Text.Trim()
                    };

                    await _teamService.UpdateTeamAsync(updateDto);

                    FormStyleHelper.ShowSuccess("Takım başarıyla güncellendi!");
                }
                else
                {
                    // Create new team
                    var createDto = new CreateTeamDto
                    {
                        TeamName = txtTeamName.Text.Trim(),
                        Description = txtDescription.Text.Trim()
                    };

                    await _teamService.CreateTeamAsync(createDto);

                    FormStyleHelper.ShowSuccess("Takım başarıyla oluşturuldu!");
                }

                // Navigate back to teams list
                btnBack_Click(sender, e);
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Takım kaydedilirken hata oluştu: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnSave.Enabled = true;
            }
        }

        /// <summary>
        /// Cancel button click
        /// </summary>
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            btnBack_Click(sender, e);
        }

        /// <summary>
        /// Delete button click
        /// </summary>
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!_editTeamId.HasValue) return;

                if (!FormStyleHelper.ShowQuestion("Are you sure you want to delete this team?\nThis action cannot be undone."))
                    return;

                Cursor = Cursors.WaitCursor;
                btnDelete.Enabled = false;

                await _teamService.DeleteTeamAsync(_editTeamId.Value);

                FormStyleHelper.ShowSuccess("Takım başarıyla silindi.");

                // Navigate back
                btnBack_Click(sender, e);
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Takım silinirken hata oluştu: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnDelete.Enabled = true;
            }
        }
        /// <summary>
        /// View Members button click
        /// </summary>
        private void btnViewMembers_Click(object? sender, EventArgs e)
        {
            if (!_editTeamId.HasValue)
            {
                FormStyleHelper.ShowInfo("Lütfen önce takımı kaydedin.");
                return;
            }

            try
            {
                var membersContent = Program.ServiceProvider.GetRequiredService<TeamMembersContent>();
                ((FrmDashboard)this.ParentForm)?.LoadContent(membersContent);
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Üyeler ekranı açılamadı: {ex.Message}");
            }
        }

        /// <summary>
        /// View Invitations button click
        /// </summary>
        private void btnViewInvitations_Click(object? sender, EventArgs e)
        {
            if (!_editTeamId.HasValue)
            {
                FormStyleHelper.ShowInfo("Lütfen önce takımı kaydedin.");
                return;
            }

            try
            {
                var invitationsContent = Program.ServiceProvider.GetRequiredService<InvitationsContent>();
                invitationsContent.SetTeamContext(_editTeamId.Value, txtTeamName.Text);
                ((FrmDashboard)this.ParentForm)?.LoadContent(invitationsContent);
            }
            catch (Exception ex)
            {
                FormStyleHelper.ShowError($"Davetler ekranı açılamadı: {ex.Message}");
            }
        }
    }
}
