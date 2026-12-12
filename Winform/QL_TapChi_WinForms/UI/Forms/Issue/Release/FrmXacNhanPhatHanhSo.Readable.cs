using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanPhatHanhSo
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _releaseContext = new() { AutoSize = true };
    private TableLayoutPanel _rows = null!;
    private bool _invalid, _fitting, _compactScheduleSized;
    private static bool SameContents(IssuePreparationVersion? a, IssuePreparationVersion? b) => a != null && b != null && a.Articles != null && b.Articles != null
        && (a with { Articles = b.Articles }) == b && a.Articles.SequenceEqual(b.Articles);
    private static bool SameSubmission(IssueReleaseSubmission? a, IssueReleaseSubmission? b) => a != null && b != null
        && (a with { Contents = b.Contents }) == b && SameContents(a.Contents, b.Contents);
    private bool CanConfirmRelease()
    {
        var s = _snapshot; var d = _draft; var target = Target;
        if (_invalid || !_pin.IsCurrent || s == null || d == null || target == null || _sourceSnapshot == null
            || s.IssueId <= 0 || string.IsNullOrWhiteSpace(s.Revision) || !IssueReleaseService.GetPermissions(s).CanView || !IssueReleaseService.Permitted(s, d.Action)
            || !d.ContentsChecked || d.Note?.Trim().Length is not (>= 10 and <= 2000)
            || !SameContents(target, d.Action == "Submit" ? _sourceSnapshot.CurrentContents : _sourceSnapshot.Submission?.Contents)
            || target.Id == Guid.Empty || target.IssueId != s.IssueId || target.Number <= 0 || target.EditorId <= 0 || string.IsNullOrWhiteSpace(target.EditorName)
            || string.IsNullOrWhiteSpace(target.IssueTitle) || target.Volume <= 0 || target.IssueNumber <= 0 || target.Year <= 0
            || target.Articles.Count is < 1 or > 200 || target.Articles.Any(a => a == null || a.ArticleId <= 0 || a.IssueId != s.IssueId || string.IsNullOrWhiteSpace(a.ArticleCode) || string.IsNullOrWhiteSpace(a.Title) || string.IsNullOrWhiteSpace(a.EvidenceRevision))
            || target.Articles.Select(a => a.ArticleId).Distinct().Count() != target.Articles.Count) return false;
        bool stage = d.Action switch
        {
            "Submit" => s.Stage is "Draft" or "Returned" && s.Status is "Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa",
            "Return" => s.Stage is "Pending" or "Approved" && s.Submission?.State == s.Stage,
            "Approve" => s.Stage == "Pending" && s.Submission?.State == "Pending" && s.Status == "Chờ duyệt phát hành",
            "Publish" or "Schedule" => s.Stage == "Approved" && s.Submission?.State == "Approved" && s.Status == "Đã duyệt phát hành",
            _ => false
        };
        if (!stage) return false;
        if (d.Action != "Submit")
        {
            var sub = s.Submission;
            if (sub == null || sub.Id == Guid.Empty || sub.IssueId != s.IssueId || sub.Number <= 0 || sub.EditorId <= 0 || string.IsNullOrWhiteSpace(sub.EditorName)
                || s.History.Any(h => h == null || h.IssueId != s.IssueId) || s.History.Select(h => h.Id).Distinct().Count() != s.History.Count
                || !s.History.Any(h => SameSubmission(h, sub)) || !SameSubmission(_sourceSnapshot.Submission, sub)
                || _sourceSnapshot.History == null || !_sourceSnapshot.History.Any(h => SameSubmission(h, sub))) return false;
        }
        if (d.Action is "Approve" or "Publish" or "Schedule" && !SameContents(s.CurrentContents, target)) return false;
        if (d.Action is "Publish" or "Schedule" && (s.Submission?.DecisionActorId is not > 0 || string.IsNullOrWhiteSpace(s.Submission.DecisionActorName)
            || s.Submission.DecisionUtc == null || s.Submission.DecisionUtc == default(DateTime) || string.IsNullOrWhiteSpace(s.Submission.DecisionNote) || s.Submission.PublishedUtc != null)) return false;
        // Returning must remain possible when live sources no longer match the saved submission.
        if (d.Action != "Return")
        {
            if (!target.ProofsChecked || target.Articles.Any(a => !a.CanSelect || a.StartPage is not > 0 || a.EndPage < a.StartPage || a.EndPage == null || a.EndPage > 1000000
                || a.ProofVersionId == null || a.ProofVersionId == Guid.Empty || a.ProofNumber is not > 0 || string.IsNullOrWhiteSpace(a.PdfName)
                || a.FileKey != "proof-" + a.ProofVersionId.Value.ToString("N") || a.PdfHash?.Length != 64 || !a.PdfHash.All(Uri.IsHexDigit))) return false;
            var pages = target.Articles.OrderBy(a => a.StartPage).ToArray();
            for (int i = 1; i < pages.Length; i++) if (pages[i].StartPage != pages[i - 1].EndPage + 1) return false;
        }
        return true;
    }
    private void ConfigureReleaseConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirmRelease()) { DialogResult = DialogResult.OK; Close(); } else InvalidateRelease(); };
        AuthService.OnRoleModeChanged += InvalidateRelease; JournalApiClient.OnSessionExpired += InvalidateRelease;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateRelease; JournalApiClient.OnSessionExpired -= InvalidateRelease; };
    }
    private void InvalidateRelease()
    {
        _invalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtNote.Clear(); dgvArticles.Rows.Clear();
            foreach (var label in new[] { lblIssueTitle, lblIssueMeta, lblIssueStatus, _releaseContext, lblMetaVersionValue, lblMetaArticleCountValue, lblMetaPageRangeValue, lblMetaVerificationValue, lblConsequenceText }) label.Text = "";
            btnConfirm.Enabled = false; bool en = LanguageService.CurrentLanguage == "en";
            Text = lblDialogTitle.Text = en ? "Confirm issue action" : "Xác nhận thao tác với số tạp chí";
            lblNotice.Text = en ? "The dossier, action or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            btnConfirm.Text = en ? "Confirm" : "Xác nhận"; btnCancelAction.Text = en ? "Back" : "Quay lại";
            ConfigureReleaseActionButton(); FitReleaseContent();
        }
        if (IsHandleCreated && InvokeRequired) { try { BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private void ConfigureReleaseActionButton()
    {
        AccountDialogLayout.Button(btnConfirm, true); AccountDialogLayout.Button(btnCancelAction);
        if (btnConfirm.Enabled && _draft?.Action is "Approve" or "Publish")
        {
            btnConfirm.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary; btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatAppearance.BorderColor = btnConfirm.BackColor;
            btnConfirm.FlatAppearance.MouseOverBackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover; btnConfirm.FlatAppearance.MouseDownBackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryPressed;
        }
        else { btnConfirm.FlatAppearance.MouseOverBackColor = ButtonPalette.PrimaryHover; btnConfirm.FlatAppearance.MouseDownBackColor = ButtonPalette.PrimaryPressed; }
    }
    private void ConfigureReleaseConfirmationLayout()
    {
        MinimumSize = new Size(800, 600); Size = new Size(1120, 820);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = DockStyle.None;
        flpHeaderBadges.Visible = false; pnlHeader.Controls.Add(_releaseContext);
        flpButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction);
        pnlBody.Padding = Padding.Empty; pnlScroll.Controls.Clear(); pnlScroll.AutoScroll = true; pnlScroll.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlScroll.Controls.Add(_rows);
        foreach (var label in ReleaseLabels())
        {
            label.AutoSize = true; label.UseMnemonic = false; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
            label.Font = new Font("Segoe UI", 11F, new[] { lblIssueTitle, lblDossierCardTitle, lblMetaVersionTitle, lblMetaArticleCountTitle, lblMetaPageRangeTitle, lblMetaVerificationTitle, lblArticlesListTitle, lblConsequenceTitle }.Contains(label) ? FontStyle.Bold : FontStyle.Regular);
            AccountDialogLayout.Add(_rows, label);
        }
        // Insert the table and note at their reading positions, before consequences.
        _rows.Controls.Remove(lblConsequenceTitle); _rows.Controls.Remove(lblConsequenceText);
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPdf", HeaderText = "PDF" });
        dgvArticles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; dgvArticles.Font = new Font("Segoe UI", 11F);
        dgvArticles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); dgvArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; dgvArticles.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 44);
        dgvArticles.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgvArticles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; dgvArticles.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 48);
        colArtCode.Width = EditorialDialogLayout.Px(this, 110); colArtPages.Width = EditorialDialogLayout.Px(this, 100); colArtDoi.Width = EditorialDialogLayout.Px(this, 220); dgvArticles.Columns["colPdf"].Width = EditorialDialogLayout.Px(this, 220);
        colArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colArtTitle.MinimumWidth = EditorialDialogLayout.Px(this, 260);
        dgvArticles.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, dgvArticles);
        lblNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblNoteTitle.AutoSize = true; lblNoteTitle.UseMnemonic = false; lblNoteTitle.Margin = new Padding(0, 4, 0, 8);
        AccountDialogLayout.Add(_rows, lblNoteTitle); txtNote.Font = new Font("Segoe UI", 11F); txtNote.ReadOnly = true; txtNote.WordWrap = true; txtNote.ScrollBars = ScrollBars.None; txtNote.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, txtNote);
        AccountDialogLayout.Add(_rows, lblConsequenceTitle); AccountDialogLayout.Add(_rows, lblConsequenceText);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, _releaseContext, pnlFooter, btnConfirm, btnCancelAction);
        Resize += (_, _) => { ConfigureReleaseActionButton(); FitReleaseContent(); }; _rows.SizeChanged += (_, _) => FitReleaseContent();
        btnConfirm.TextChanged += (_, _) => ConfigureReleaseActionButton();
        Shown += (_, _) => { ConfigureReleaseActionButton(); FitReleaseContent(); dgvArticles.ClearSelection(); dgvArticles.CurrentCell = null; ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; };
        ActiveControl = btnCancelAction;
    }
    private Label[] ReleaseLabels() => new[] { lblNotice, lblIssueTitle, lblIssueMeta, lblIssueStatus, lblDossierCardTitle, lblMetaVersionTitle, lblMetaVersionValue, lblMetaArticleCountTitle, lblMetaArticleCountValue, lblMetaPageRangeTitle, lblMetaPageRangeValue, lblMetaVerificationTitle, lblMetaVerificationValue, lblArticlesListTitle, lblConsequenceTitle, lblConsequenceText };
    private void ConfigureCompactSchedule(IssuePreparationVersion target, bool en)
    {
        pnlBody.BackColor = pnlScroll.BackColor = Color.White;
        _releaseContext.Visible = false;
        foreach (var label in ReleaseLabels()) label.Visible = label == lblIssueTitle || label == lblIssueMeta || label == lblMetaArticleCountValue;
        dgvArticles.Visible = false;
        lblIssueTitle.Text = (en ? "Volume " : "Tập ") + target.Volume + (en ? ", Issue " : ", Số ") + target.IssueNumber + " (" + target.Year + ")\n" + target.IssueTitle;
        lblIssueMeta.Text = (en ? "Publish at: " : "Phát hành lúc: ") + target.PlannedDate?.ToString("dd/MM/yyyy HH:mm") + (en ? "" : "");
        lblMetaArticleCountValue.Text = (en ? "Articles: " : "Số bài: ") + target.Articles.Count;
        lblNoteTitle.Text = en ? "Note" : "Ghi chú";
        lblNoteTitle.Visible = txtNote.Visible = !string.IsNullOrWhiteSpace(txtNote.Text);
        if (!_compactScheduleSized)
        {
            _compactScheduleSized = true;
            MinimumSize = new Size(EditorialDialogLayout.Px(this, 600), EditorialDialogLayout.Px(this, 380));
            ClientSize = new Size(EditorialDialogLayout.Px(this, 700), EditorialDialogLayout.Px(this, 400));
        }
    }
    private void FitReleaseContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            lblNotice.Visible = !string.IsNullOrWhiteSpace(lblNotice.Text);
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in ReleaseLabels().Append(lblNoteTitle)) label.MaximumSize = new Size(width, 0);
            if (_draft?.Action != "Schedule" && !_invalid && Target is { } target) _releaseContext.Text = (LanguageService.CurrentLanguage == "en" ? "Issue: " : "Số báo: ") + target.Volume + "/" + target.IssueNumber + " · " + target.Year;
            txtNote.Height = Math.Max(EditorialDialogLayout.Px(this, _draft?.Action == "Schedule" ? 52 : 80), TextRenderer.MeasureText(txtNote.Text.Length == 0 ? " " : txtNote.Text, txtNote.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
            dgvArticles.Height = dgvArticles.ColumnHeadersHeight + dgvArticles.Rows.Cast<DataGridViewRow>().Take(6).Sum(r => r.Height) + EditorialDialogLayout.Px(this, 24);
        }
        finally { _fitting = false; }
    }
}
