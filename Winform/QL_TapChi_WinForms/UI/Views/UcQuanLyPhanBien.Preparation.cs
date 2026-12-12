using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _openingPreparation;
    private int? _recentlyInvitedArticleId;
    private bool _focusInvitedArticlePending;
    private async Task OpenPreparationQueueAsync(int? selectedArticleId = null)
    {
        if (_openingPreparation || IsDisposed || !ReviewPreparationService.CanOpen) return;
        _openingPreparation = true;
        bool changed=false;
        int? invitedArticleId = null;
        btnAssignNew.Enabled = false;
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration;
        try
        {
            var result = await Task.Run(ReviewPreparationService.GetQueue);
            if (IsDisposed || !ReviewPreparationService.CanOpen) return;
            bool en = LanguageService.CurrentLanguage == "en";
            if (!result.Success)
            { MessageBox.Show(this, result.Error, en ? "Review preparation" : "Chọn và mời phản biện", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (result.Items.Count == 0)
            { MessageBox.Show(this, en ? "No approved manuscript awaits initial review preparation." : "Chưa có bài được Tổng biên tập duyệt đang chờ chuẩn bị lời mời ban đầu.",
                en ? "Review preparation" : "Chọn và mời phản biện", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            int id;
            if (selectedArticleId.HasValue)
            {
                if(!result.Items.Any(row=>row.ArticleId==selectedArticleId.Value))
                {MessageBox.Show(this,en?"This manuscript is no longer awaiting invitation.":"Bài này không còn chờ mời phản biện.");return;}
                id=selectedArticleId.Value;
            }
            else if (result.Items.Count == 1) id = result.Items[0].ArticleId;
            else
            {
                using var picker = new Form { Text = en ? "Select an approved manuscript" : "Chọn bài đã được Tổng biên tập duyệt",
                    StartPosition = FormStartPosition.CenterParent, Size = new Size(900, 460), MinimumSize = new Size(640, 320),
                    Font = new Font("Segoe UI", 12F), BackColor = Color.White, ShowInTaskbar = false };
                var grid = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true,
                    MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false, RowHeadersVisible = false, BackgroundColor = Color.White, RowTemplate = { Height = 40 } };
                grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ArticleCode", HeaderText = en ? "Code" : "Mã bài", Width = 120 });
                grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = en ? "Title" : "Tiêu đề", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                grid.DataSource = result.Items.ToList();
                var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(8), FlowDirection = FlowDirection.RightToLeft };
                var open = new QL_TapChi_WinForms.UI.Components.ActionButton { Text = en ? "Open" : "Mở hồ sơ", AutoSize = true, Height = 42, DialogResult = DialogResult.OK };
                var cancel = new QL_TapChi_WinForms.UI.Components.ActionButton { Text = en ? "Cancel" : "Hủy", AutoSize = true, Height = 42, DialogResult = DialogResult.Cancel };
                footer.Controls.Add(open); footer.Controls.Add(cancel);
                picker.Controls.Add(grid); picker.Controls.Add(footer); picker.AcceptButton = open; picker.CancelButton = cancel;
                grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) picker.DialogResult = DialogResult.OK; };
                if (picker.ShowDialog(this.FindForm()) != DialogResult.OK || grid.CurrentRow?.DataBoundItem is not ReviewPreparationQueueItem selected) return;
                id = selected.ArticleId;
            }
            if (!ReviewPreparationService.CanOpen || IsDisposed || actor != AuthService.CurrentUser?.MaNguoiDung
                || session != JournalApiClient.CurrentSessionGeneration) return;
            using var dialog = new FrmChuanBiPhanBien();
            using var presenter = new ReviewPreparationPresenter(dialog, id);
            dialog.Shown += async (_, _) => await presenter.LoadAsync();
            dialog.ShowDialog(FindForm());
            changed=presenter.ParentRefreshRequired;
            invitedArticleId=presenter.InvitedArticleId;
        }
        finally
        {
            _openingPreparation = false;
            if (!IsDisposed)
            {
                btnAssignNew.Enabled = true;
                if (actor == AuthService.CurrentUser?.MaNguoiDung && session == JournalApiClient.CurrentSessionGeneration
                    && ReviewPreparationService.CanOpen)
                {
                    if (invitedArticleId.HasValue)
                    {
                        _recentlyInvitedArticleId = invitedArticleId;
                        _focusInvitedArticlePending = true;
                        _awaitingInvitationsOnly = false;
                        SetViewMode(ReviewViewMode.ByArticle);
                        ResetFilters();
                        UpdateInvitationQueueActions();
                    }
                    if (changed) LoadData();
                }
            }
        }
    }
}
