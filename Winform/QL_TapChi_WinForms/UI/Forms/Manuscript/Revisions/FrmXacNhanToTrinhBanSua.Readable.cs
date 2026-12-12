using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanToTrinhBanSua
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _evidenceTitle = new() { AutoSize = true };
    private bool _invalid, _fitting;
    private TableLayoutPanel _rows = null!;

    private bool CanConfirm()
    {
        var s = _snapshot;
        if (_invalid || !_pin.IsCurrent || s == null || s.ArticleId <= 0 || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision)
            || s.Intake?.ArticleId != s.ArticleId || s.Intake.SubmissionId == null || s.Intake.SubmissionId == Guid.Empty || !RevisionDecisionService.IsCurrent(s)) return false;
        var a = RevisionDecisionService.GetPermissions(s); if (!a.CanView) return false;
        if (_action == "Submit") return a.CanSubmit && s.Intake.RevisionNumber > 0 && s.Intake.SourceReviewRound > 0
            && s.Intake.MissingItems?.Count == 0 && _proposal?.Recommendation is "Accept" or "Reject" or "RequestRevision" or "RequireRereview" or "SeekGuidance"
            && _proposal.Summary?.Trim().Length is >= 10 and <= 4000;
        if (_action != "Decide" || _decision == null || s.Proposal == null || s.Proposal.Id == Guid.Empty || s.Proposal.Evidence.ArticleId != s.ArticleId
            || s.Proposal.Evidence.SubmissionId == null || s.Proposal.Evidence.SubmissionId == Guid.Empty || s.Proposal.Evidence.RevisionNumber <= 0 || s.Proposal.Evidence.SourceReviewRound <= 0
            || _decision.Decision != "ReturnToEditor" && s.Proposal.Evidence.SubmissionId != s.Intake.SubmissionId) return false;
        var d = _decision; string reason = d.InternalReason?.Trim() ?? "", notice = d.AuthorNotice?.Trim() ?? "", instructions = d.RereviewInstructions?.Trim() ?? "";
        bool allowed = d.Decision switch { "ReturnToEditor" => a.CanReturnToEditor, "Accept" => a.CanAccept, "Reject" => a.CanReject, "RequestRevision" => a.CanRequestRevision, "RequireRereview" => a.CanRequireRereview, _ => false };
        bool author = d.Decision is "Accept" or "Reject" or "RequestRevision", rereview = d.Decision == "RequireRereview" || d.RereviewRequired == true;
        if (!allowed || reason.Length is < 10 or > 4000 || notice.Length > 2000 || (author ? notice.Length < 10 : notice.Length != 0)) return false;
        if (d.Decision == "RequestRevision")
        {
            if (d.RevisionScope is not ("Minor" or "Major") || d.RevisionDue == null || d.RevisionDue.Value.Date <= TimeZoneHelper.VietnamToday
                || d.RereviewRequired == null || d.RevisionScope == "Major" && d.RereviewRequired != true) return false;
        }
        else if (d.RevisionScope != null || d.RevisionDue != null || d.RereviewRequired != null) return false;
        return rereview ? instructions.Length is >= 10 and <= 4000 : instructions.Length == 0;
    }

    private void ConfigureRevisionConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirm()) { DialogResult = DialogResult.OK; Close(); } else InvalidateSource(); };
        LanguageService.OnLanguageChanged += RefreshConfirmation; AuthService.OnRoleModeChanged += InvalidateSource; JournalApiClient.OnSessionExpired += InvalidateSource;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= RefreshConfirmation; AuthService.OnRoleModeChanged -= InvalidateSource; JournalApiClient.OnSessionExpired -= InvalidateSource; };
    }

    private void InvalidateSource()
    {
        _invalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtMainText.Clear(); txtSecondaryText.Clear(); lblSubtitle.Text = _evidenceTitle.Text = lblActionTypeValue.Text = lblSecondaryValue.Text = "";
            btnConfirm.Enabled = false; ApplyLocalizedTexts(_action);
            bool en = LanguageService.CurrentLanguage == "en";
            lblDialogTitle.Text = en ? "Confirm revision proposal / decision" : "Xác nhận tờ trình / quyết định bản sửa";
            lblNoticeText.Text = en ? "The dossier or session is not valid for this action. Go back and reopen it." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            btnConfirm.Text = en ? "Confirm" : "Xác nhận"; ConfigureReadableConfirmation(); FitContent();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }

    private void RefreshConfirmation()
    {
        if (!CanConfirm()) { InvalidateSource(); return; }
        var s = _snapshot!; var evidence = _action == "Submit" ? s.Intake : s.Proposal!.Evidence;
        BindAction(_action, s.ArticleCode, evidence.RevisionNumber, _proposal, _decision); ApplyLocalizedTexts(_action);
        bool en = LanguageService.CurrentLanguage == "en";
        lblDialogTitle.Text = _action == "Submit" ? (en ? "Submit revision proposal" : "Trình tờ trình bản sửa") : TranslateDecision(_decision!.Decision);
        _evidenceTitle.Text = evidence.Title;
        lblSubtitle.Text += en ? $" · Source round {evidence.SourceReviewRound}" : $" · Nhận xét vòng {evidence.SourceReviewRound}";
        if (_action == "Decide" && s.Proposal!.AtUtc != default) lblSubtitle.Text += (en ? " · Submitted " : " · Trình lúc ") + s.Proposal.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm");
        btnConfirm.Text = _action == "Submit" ? (en ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập") : TranslateDecision(_decision!.Decision);
        btnConfirm.Enabled = true; ConfigureReadableConfirmation(); FitContent();
    }

    private void ConfigureRevisionConfirmationLayout()
    {
        MinimumSize = new Size(760, 570); Size = new Size(950, 760);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = lblSubtitle.Dock = DockStyle.None; lblSubtitle.Padding = Padding.Empty;
        flpFooterButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancel);
        pnlContent.Controls.Clear(); pnlContent.AutoScroll = true; pnlContent.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlContent.Controls.Add(_rows);
        foreach (var label in new[] { lblNoticeText, _evidenceTitle, lblActionTypeTitle, lblActionTypeValue, lblSecondaryTitle, lblSecondaryValue, lblMainTextHeader })
        { StyleLabel(label); AccountDialogLayout.Add(_rows, label); }
        foreach (var text in new[] { txtMainText, txtSecondaryText })
        { text.ReadOnly = true; text.WordWrap = true; text.ScrollBars = ScrollBars.None; text.Font = new Font("Segoe UI", 11F); text.Margin = new Padding(0, 0, 0, 12); }
        AccountDialogLayout.Add(_rows, txtMainText); StyleLabel(lblSecondaryTextHeader); AccountDialogLayout.Add(_rows, lblSecondaryTextHeader); AccountDialogLayout.Add(_rows, txtSecondaryText);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, lblSubtitle, pnlFooter, btnConfirm, btnCancel);
        _rows.SizeChanged += (_, _) => FitContent(); Resize += (_, _) => { FitContent(); ConfigureReadableConfirmation(); };
        ActiveControl = btnCancel; Shown += (_, _) => { FitContent(); ConfigureReadableConfirmation(); ActiveControl = btnCancel; pnlContent.AutoScrollPosition = Point.Empty; };
    }

    private void StyleLabel(Label label)
    {
        label.AutoSize = true; label.UseMnemonic = false; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
        label.Font = new Font("Segoe UI", 11F, label == _evidenceTitle || label == lblActionTypeTitle || label == lblSecondaryTitle || label == lblMainTextHeader || label == lblSecondaryTextHeader ? FontStyle.Bold : FontStyle.Regular);
    }

    private void FitContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in new[] { lblNoticeText, _evidenceTitle, lblActionTypeTitle, lblActionTypeValue, lblSecondaryTitle, lblSecondaryValue, lblMainTextHeader, lblSecondaryTextHeader }) label.MaximumSize = new Size(width, 0);
            foreach (var text in new[] { txtMainText, txtSecondaryText }) text.Height = Math.Max(EditorialDialogLayout.Px(this, 80), TextRenderer.MeasureText(text.Text.Length == 0 ? " " : text.Text, text.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _fitting = false; }
    }
}
