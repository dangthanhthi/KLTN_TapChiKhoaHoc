using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanPhanCongTaiPhanBien
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private TableLayoutPanel _rows = null!;
    private bool _invalid, _fitting;
    private bool CanConfirmAssignment()
    {
        var s = _snapshot; var d = _draft;
        if (_invalid || !_pin.IsCurrent || s == null || d == null || s.ArticleId <= 0 || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision)
            || s.SourceReviewRound <= 0 || s.TargetReviewRound != s.SourceReviewRound + 1 || s.DecisionId is null || s.DecisionId == Guid.Empty || s.SubmissionId is null || s.SubmissionId == Guid.Empty
            || s.PackageId is null || s.PackageId == Guid.Empty || s.Candidates.Any(c => c == null || c.ReviewerId <= 0) || s.Candidates.Select(c => c.ReviewerId).Distinct().Count() != s.Candidates.Count
            || _sourceSnapshot?.Candidates == null || !_sourceSnapshot.Candidates.SequenceEqual(s.Candidates) || _sourceDraft?.ReviewerIds == null || !_sourceDraft.ReviewerIds.SequenceEqual(d.ReviewerIds)
            || !RereviewAssignmentService.IsCurrent(s)) return false;
        var a = RereviewAssignmentService.GetPermissions(s); if (!a.CanView) return false;
        var ids = _action == "Propose" ? d.ReviewerIds : s.Plan?.ReviewerIds;
        if (ids == null || ids.Count is < 2 or > 4 || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Count) return false;
        bool named = ids.All(id => s.Candidates.Any(c => c.ReviewerId == id && !string.IsNullOrWhiteSpace(c.Name)));
        if (_action == "Propose")
        {
            bool newReviewer = ids.Any(id => s.Candidates.Any(c => c.ReviewerId == id && !c.PreviousReviewer));
            return a.CanPropose && s.PackageCurrent && named && ids.All(id => s.Candidates.Any(c => c.ReviewerId == id && c.CanSelect))
                && d.ResponseDue.Date >= TimeZoneHelper.VietnamToday && d.ResponseDue.Date <= TimeZoneHelper.VietnamToday.AddDays(180)
                && d.CompletionDue.Date >= d.ResponseDue.Date.AddDays(3) && d.CompletionDue.Date <= TimeZoneHelper.VietnamToday.AddDays(365)
                && (d.Reason?.Trim().Length ?? 0) <= 2000 && (!newReviewer || d.Reason?.Trim().Length >= 10);
        }
        var p = s.Plan;
        if (p == null || p.Id == Guid.Empty || p.Package == null || p.Package.Id != s.PackageId || p.Package.DecisionId != s.DecisionId || p.Package.SubmissionId != s.SubmissionId
            || _sourceSnapshot.Plan?.ReviewerIds == null || !_sourceSnapshot.Plan.ReviewerIds.SequenceEqual(p.ReviewerIds)
            || p.ResponseDue.Year is < 1753 or > 9998 || p.CompletionDue < p.ResponseDue.AddDays(3)) return false;
        bool eligible = ids.All(id => s.Candidates.Any(c => c.ReviewerId == id && c.CanSelect));
        return _action switch {
            "Approve" => a.CanApprove && s.PackageCurrent && p.State == "PendingEic" && named && eligible,
            "Return" => a.CanReturn && p.State == "PendingEic" && d.Reason?.Trim().Length is >= 10 and <= 2000,
            "Invite" => a.CanInvite && s.PackageCurrent && p.State == "Approved" && named && eligible && p.ResponseDue.Date >= TimeZoneHelper.VietnamToday
                && d.ReviewerIds.SequenceEqual(p.ReviewerIds) && d.ResponseDue.Date == p.ResponseDue.Date && d.CompletionDue.Date == p.CompletionDue.Date && d.Reason?.Trim() == p.Reason?.Trim(),
            _ => false };
    }
    private void ConfigureAssignmentConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirmAssignment()) { DialogResult = DialogResult.OK; Close(); } else InvalidateAssignment(); };
        AuthService.OnRoleModeChanged += InvalidateAssignment; JournalApiClient.OnSessionExpired += InvalidateAssignment;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateAssignment; JournalApiClient.OnSessionExpired -= InvalidateAssignment; };
    }
    private void InvalidateAssignment()
    {
        _invalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtReason.Clear(); lblSubtitle.Text = lblTitleValue.Text = lblRoundValue.Text = lblResponseDueValue.Text = lblCompletionDueValue.Text = "";
            var old = tblReviewers.Controls.Cast<Control>().ToArray(); tblReviewers.Controls.Clear(); foreach (var c in old) c.Dispose();
            btnConfirm.Enabled = false; ApplyLocalizedTexts(); bool en = LanguageService.CurrentLanguage == "en";
            lblDialogTitle.Text = en ? "Confirm re-review assignment" : "Xác nhận phân công tái phản biện";
            lblNoticeText.Text = en ? "The dossier, roster or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra danh sách rồi mở xác nhận lại.";
            btnConfirm.Text = en ? "Confirm" : "Xác nhận"; ConfigureReadableConfirmation(); FitAssignmentContent();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void SetAssignmentCommandCaption()
    {
        bool en = LanguageService.CurrentLanguage == "en";
        bool newReviewer = _draft!.ReviewerIds.Any(id => _snapshot!.Candidates.Any(c => c.ReviewerId == id && !c.PreviousReviewer));
        string caption = _action switch { "Propose" => newReviewer ? (en ? "Submit to Editor-in-Chief" : "Gửi Tổng biên tập") : (en ? "Save list" : "Lưu danh sách"),
            "Approve" => en ? "Approve list" : "Duyệt danh sách", "Return" => en ? "Return to editor" : "Yêu cầu bổ sung", _ => en ? "Create invitations" : "Tạo lời mời" };
        btnConfirm.Text = caption;
        lblDialogTitle.Text = _action == "Propose" ? (newReviewer ? (en ? "Submit reviewer list" : "Trình danh sách chuyên gia") : (en ? "Save reviewer list" : "Lưu danh sách chuyên gia")) : caption;
    }
    private void ConfigureAssignmentConfirmationLayout()
    {
        MinimumSize = new Size(760, 570); Size = new Size(950, 760);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = lblSubtitle.Dock = DockStyle.None; lblSubtitle.Padding = Padding.Empty;
        flpFooterButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancel);
        pnlContent.Controls.Clear(); pnlContent.AutoScroll = true; pnlContent.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlContent.Controls.Add(_rows);
        foreach (var label in AssignmentLabels())
        {
            label.AutoSize = true; label.UseMnemonic = false; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
            label.Font = new Font("Segoe UI", 11F, label == lblTitleLabel || label == lblRoundLabel || label == lblReviewersHeader || label == lblDatesHeader || label == lblResponseDueLabel || label == lblCompletionDueLabel || label == lblReasonHeader ? FontStyle.Bold : FontStyle.Regular);
        }
        foreach (var label in new[] { lblNoticeText, lblTitleLabel, lblTitleValue, lblRoundLabel, lblRoundValue, lblReviewersHeader }) AccountDialogLayout.Add(_rows, label);
        tblReviewers.AutoSize = true; tblReviewers.Padding = Padding.Empty; tblReviewers.Margin = new Padding(0, 0, 0, 12);
        tblReviewers.ColumnStyles.Clear(); tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, EditorialDialogLayout.Px(this, 155))); tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); AccountDialogLayout.Add(_rows, tblReviewers);
        foreach (var label in new[] { lblDatesHeader, lblResponseDueLabel, lblResponseDueValue, lblCompletionDueLabel, lblCompletionDueValue, lblReasonHeader }) AccountDialogLayout.Add(_rows, label);
        txtReason.Font = new Font("Segoe UI", 11F); txtReason.ReadOnly = true; txtReason.WordWrap = true; txtReason.ScrollBars = ScrollBars.None; txtReason.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, txtReason);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, lblSubtitle, pnlFooter, btnConfirm, btnCancel);
        _rows.SizeChanged += (_, _) => FitAssignmentContent(); Resize += (_, _) => { FitAssignmentContent(); ConfigureReadableConfirmation(); }; ActiveControl = btnCancel;
        Shown += (_, _) => { FitAssignmentContent(); ConfigureReadableConfirmation(); ActiveControl = btnCancel; pnlContent.AutoScrollPosition = Point.Empty; };
    }
    private Label[] AssignmentLabels() => new[] { lblNoticeText, lblTitleLabel, lblTitleValue, lblRoundLabel, lblRoundValue, lblReviewersHeader, lblDatesHeader, lblResponseDueLabel, lblResponseDueValue, lblCompletionDueLabel, lblCompletionDueValue, lblReasonHeader };
    private void FitAssignmentContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in AssignmentLabels()) label.MaximumSize = new Size(width, 0);
            foreach (var label in tblReviewers.Controls.OfType<Label>()) label.MaximumSize = new Size(Math.Max(100, width - EditorialDialogLayout.Px(this, 180)), 0);
            txtReason.Height = Math.Max(EditorialDialogLayout.Px(this, 80), TextRenderer.MeasureText(txtReason.Text.Length == 0 ? " " : txtReason.Text, txtReason.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _fitting = false; }
    }
}
