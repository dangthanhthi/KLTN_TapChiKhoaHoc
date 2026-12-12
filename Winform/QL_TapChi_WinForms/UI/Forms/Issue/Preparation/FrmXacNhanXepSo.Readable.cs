using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanXepSo
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _issueContext = new() { AutoSize = true };
    private TableLayoutPanel _rows = null!;
    private bool _invalid, _fitting;
    private bool CanConfirmIssue()
    {
        var s = _snapshot; var d = _draft;
        if (_invalid || !_pin.IsCurrent || s == null || d == null || s.IssueId <= 0 || string.IsNullOrWhiteSpace(s.Title) || string.IsNullOrWhiteSpace(s.Revision)
            || !IssuePreparationService.IsCurrent(s) || !IssuePreparationService.GetPermissions(s).CanView || !IssuePreparationService.GetPermissions(s).CanSave
            || !d.ProofsChecked || d.Note?.Trim().Length is not (>= 10 and <= 2000) || _sourceDraft?.Rows == null || !_sourceDraft.Rows.SequenceEqual(d.Rows)
            || d.Rows.Count > 200 || d.Rows.Any(r => r == null || r.ArticleId <= 0) || d.Rows.Select(r => r.ArticleId).Distinct().Count() != d.Rows.Count
            || s.Candidates.Any(c => c == null || c.ArticleId <= 0) || s.Candidates.Select(c => c.ArticleId).Distinct().Count() != s.Candidates.Count
            || s.Rows.Any(r => r == null || !s.Candidates.Any(c => c.ArticleId == r.ArticleId)) || s.Rows.Select(r => r.ArticleId).Distinct().Count() != s.Rows.Count) return false;
        foreach (var r in d.Rows)
        {
            var c = s.Candidates.SingleOrDefault(c => c.ArticleId == r.ArticleId);
            if (c?.CanSelect != true || string.IsNullOrWhiteSpace(c.ArticleCode) || string.IsNullOrWhiteSpace(c.Title) || string.IsNullOrWhiteSpace(r.EvidenceRevision) || c.EvidenceRevision != r.EvidenceRevision
                || r.StartPage.HasValue != r.EndPage.HasValue || r.StartPage < 1 || r.EndPage < r.StartPage || r.EndPage > 1000000) return false;
        }
        var pages = d.Rows.Where(r => r.StartPage != null).OrderBy(r => r.StartPage).ToArray();
        for (int i = 1; i < pages.Length; i++) if (pages[i].StartPage <= pages[i - 1].EndPage) return false;
        return true;
    }
    private void ConfigureIssueConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirmIssue()) { DialogResult = DialogResult.OK; Close(); } else InvalidateIssue(); };
        AuthService.OnRoleModeChanged += InvalidateIssue; JournalApiClient.OnSessionExpired += InvalidateIssue;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateIssue; JournalApiClient.OnSessionExpired -= InvalidateIssue; };
    }
    private void InvalidateIssue()
    {
        _invalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtNote.Clear(); dgvDraftArticles.Rows.Clear(); foreach (var label in new[] { lblIssueTitle, lblIssueMeta, lblIssueStatus, _issueContext, lblMetaArticleCountValue, lblMetaPageRangeValue, lblMetaProofCheckValue, lblMetaChangesValue }) label.Text = "";
            btnConfirm.Enabled = false; bool en = LanguageService.CurrentLanguage == "en";
            lblDialogTitle.Text = en ? "Confirm issue draft" : "Xác nhận hồ sơ xếp số";
            lblNotice.Text = en ? "The issue, article list or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra số và danh sách bài rồi mở xác nhận lại.";
            btnConfirm.Text = en ? "Save draft" : "Lưu nháp"; btnCancelAction.Text = en ? "Back" : "Quay lại";
            ConfigureReadableConfirmation(); FitIssueContent();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void ConfigureIssueConfirmationLayout()
    {
        MinimumSize = new Size(800, 600); Size = new Size(1100, 820);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = DockStyle.None;
        flpHeaderBadges.Visible = false; pnlHeader.Controls.Add(_issueContext);
        flpButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction);
        pnlBody.Padding = Padding.Empty; pnlScroll.Controls.Clear(); pnlScroll.AutoScroll = true; pnlScroll.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlScroll.Controls.Add(_rows);
        foreach (var label in IssueLabels())
        {
            label.AutoSize = true; label.UseMnemonic = false; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
            label.Font = new Font("Segoe UI", 11F, label == lblIssueTitle || label == lblSummaryTitle || label == lblMetaArticleCountTitle || label == lblMetaPageRangeTitle || label == lblMetaProofCheckTitle || label == lblMetaChangesTitle || label == lblArticlesListTitle || label == lblNoteTitle ? FontStyle.Bold : FontStyle.Regular);
        }
        foreach (var label in new[] { lblNotice, lblIssueTitle, lblIssueMeta, lblIssueStatus, lblMetaArticleCountTitle, lblMetaArticleCountValue, lblMetaPageRangeTitle, lblMetaPageRangeValue, lblMetaProofCheckTitle, lblMetaProofCheckValue, lblMetaChangesTitle, lblMetaChangesValue, lblArticlesListTitle }) AccountDialogLayout.Add(_rows, label);
        dgvDraftArticles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; dgvDraftArticles.Font = new Font("Segoe UI", 11F);
        dgvDraftArticles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); dgvDraftArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; dgvDraftArticles.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 44);
        dgvDraftArticles.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgvDraftArticles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; dgvDraftArticles.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 48);
        colArtCode.Width = EditorialDialogLayout.Px(this, 110); colArtPages.Width = EditorialDialogLayout.Px(this, 100); colArtDoi.Width = EditorialDialogLayout.Px(this, 240); colArtChange.Width = EditorialDialogLayout.Px(this, 130); colArtTitle.Width = EditorialDialogLayout.Px(this, 320);
        colArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colArtTitle.MinimumWidth = EditorialDialogLayout.Px(this, 240);
        dgvDraftArticles.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, dgvDraftArticles);
        AccountDialogLayout.Add(_rows, lblNoteTitle); txtNote.Font = new Font("Segoe UI", 11F); txtNote.ReadOnly = true; txtNote.WordWrap = true; txtNote.ScrollBars = ScrollBars.None; txtNote.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, txtNote);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, _issueContext, pnlFooter, btnConfirm, btnCancelAction);
        _rows.SizeChanged += (_, _) => FitIssueContent(); Resize += (_, _) => FitIssueContent(); ActiveControl = btnCancelAction;
        Shown += (_, _) => { FitIssueContent(); dgvDraftArticles.ClearSelection(); dgvDraftArticles.CurrentCell = null; ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; };
    }
    private Label[] IssueLabels() => new[] { lblNotice, lblIssueTitle, lblIssueMeta, lblIssueStatus, lblSummaryTitle, lblMetaArticleCountTitle, lblMetaArticleCountValue, lblMetaPageRangeTitle, lblMetaPageRangeValue, lblMetaProofCheckTitle, lblMetaProofCheckValue, lblMetaChangesTitle, lblMetaChangesValue, lblArticlesListTitle, lblNoteTitle };
    private void FitIssueContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in IssueLabels()) label.MaximumSize = new Size(width, 0);
            if (!_invalid && _snapshot != null) _issueContext.Text = (LanguageService.CurrentLanguage == "en" ? "Issue: " : "Số báo: ") + _snapshot.Volume + "/" + _snapshot.Number + " · " + _snapshot.Year;
            txtNote.Height = Math.Max(EditorialDialogLayout.Px(this, 80), TextRenderer.MeasureText(txtNote.Text.Length == 0 ? " " : txtNote.Text, txtNote.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
            dgvDraftArticles.Height = dgvDraftArticles.ColumnHeadersHeight + dgvDraftArticles.Rows.Cast<DataGridViewRow>().Take(6).Sum(r => r.Height) + EditorialDialogLayout.Px(this, 24);
        }
        finally { _fitting = false; }
    }
}
