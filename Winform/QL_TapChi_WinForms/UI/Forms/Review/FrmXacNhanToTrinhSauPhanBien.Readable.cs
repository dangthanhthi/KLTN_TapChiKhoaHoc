using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanToTrinhSauPhanBien
{
    private readonly NguoiDungService.SelfProfilePin _confirmationPin = new();
    private bool _confirmationInvalid, _fittingConfirmation;
    private bool CanConfirmAction()
    {
        var s = _snapshot;
        if (_confirmationInvalid || !_confirmationPin.IsCurrent || s == null || s.ArticleId <= 0 || s.Evidence?.ArticleId != s.ArticleId
            || string.IsNullOrWhiteSpace(s.Revision) || !InitialReviewDecisionService.IsCurrent(s)) return false;
        var access = InitialReviewDecisionService.GetPermissions(s); if (!access.CanView) return false;
        if (_action == "Submit" && _draft is InitialReviewProposalDraft proposal)
            // EvidenceCurrent compares a saved proposal with current evidence; a first submission has no saved proposal.
            return access.CanSubmit && s.Evidence.MissingItems?.Count == 0 && proposal.Recommendation is "Accept" or "Reject" or "RequestRevision" or "SeekGuidance" && !string.IsNullOrWhiteSpace(proposal.Summary);
        if (_action == "Decide" && _draft is InitialReviewDecisionDraft decision && decision.Decision != null && s.Proposal?.Id != Guid.Empty && s.Proposal != null)
        {
            if (string.IsNullOrWhiteSpace(decision.Decision.InternalReason) || (decision.Decision.Decision != "ReturnToEditor" && (!s.EvidenceCurrent || string.IsNullOrWhiteSpace(decision.Decision.AuthorNotice)))) return false;
            if (decision.Decision.Decision == "RequestRevision" && (decision.Decision.RevisionScope is not ("Minor" or "Major") || !decision.Decision.RevisionDue.HasValue || !decision.Decision.RereviewRequired.HasValue)) return false;
            return decision.Decision.Decision switch { "ReturnToEditor" => access.CanReturnToEditor, "Accept" => access.CanAccept,
                "Reject" => access.CanReject, "RequestRevision" => access.CanRequestRevision, _ => false };
        }
        return false;
    }
    private void InvalidateConfirmation()
    {
        _confirmationInvalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            _snapshot = null; _draft = null; _action = null; btnConfirm.Enabled = false;
            txtMainText.Clear(); txtSecondaryText.Clear(); lblRevisionMetaValue.Text = lblActionTypeValue.Text = lblSecondaryValue.Text = lblSubtitle.Text = _confirmationArticle.Text = "";
            lblNoticeText.Text = LanguageService.CurrentLanguage == "en" ? "The source or session changed. Go back and reopen this confirmation." : "Hồ sơ hoặc thông tin đăng nhập đã thay đổi. Quay lại và mở xác nhận mới.";
            ConfigureReadableConfirmation(); FitConfirmationText();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void ConfigureConfirmationLayout()
    {
        _confirmationBody.SizeChanged += (_, _) => FitConfirmationText();
        lblSubtitle.VisibleChanged += (_, _) => FitConfirmationText();
        Resize += (_, _) => { FitConfirmationText(); ConfigureReadableConfirmation(); };
        ActiveControl = btnCancel;
        Shown += (_, _) => { if (_snapshot == null) btnConfirm.Enabled = false; FitConfirmationText(); ConfigureReadableConfirmation(); ActiveControl = btnCancel; pnlContent.AutoScrollPosition = Point.Empty; };
        btnConfirm.EnabledChanged += (_, _) => ConfigureReadableConfirmation();
    }
    private void FitConfirmationText()
    {
        if (_fittingConfirmation || _confirmationBody == null || IsDisposed) return;
        _fittingConfirmation = true;
        try
        {
            int width = Math.Max(200, _confirmationBody.ClientSize.Width - _confirmationBody.Padding.Horizontal - 8);
            foreach (var label in _confirmationBody.Controls.OfType<Label>()) label.MaximumSize = new Size(width, 0);
            foreach (var text in new[] { txtMainText, txtSecondaryText })
                text.Height = Math.Max(EditorialDialogLayout.Px(this, 60), TextRenderer.MeasureText(text.Text.Length == 0 ? " " : text.Text, text.Font,
                    new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _fittingConfirmation = false; }
    }
}
