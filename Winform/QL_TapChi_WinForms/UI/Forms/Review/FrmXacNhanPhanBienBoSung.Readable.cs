using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanPhanBienBoSung
{
    private readonly NguoiDungService.SelfProfilePin _supplementPin = new();
    private readonly Label _supplementContext = new() { AutoSize = true };
    private bool _supplementInvalid, _supplementFitting;
    private TableLayoutPanel _supplementRows = null!;
    private bool CanConfirmSupplement()
    {
        var s = _snapshot;
        if (_supplementInvalid || !_supplementPin.IsCurrent || s == null || s.ArticleId <= 0 || s.Round <= 0 || s.Basis?.ArticleId != s.ArticleId
            || string.IsNullOrWhiteSpace(s.Revision) || s.Candidates == null || s.Candidates.Any(c => c == null) || s.Candidates.Select(c => c.ReviewerId).Distinct().Count() != s.Candidates.Count
            || !SupplementalReviewService.IsCurrent(s)) return false;
        var access = SupplementalReviewService.GetPermissions(s); if (!access.CanView || _draft == null || _draft.ReviewerId <= 0) return false;
        var candidate = s.Candidates.SingleOrDefault(c => c.ReviewerId == _draft.ReviewerId);
        bool named = !string.IsNullOrWhiteSpace(candidate?.Name) || (s.Assignment?.ReviewerId == _draft.ReviewerId && !string.IsNullOrWhiteSpace(s.Assignment.Name));
        if (_action == "Propose") return access.CanPropose && s.EvidenceCurrent && candidate?.CanSelect == true && named
            && _draft.ResponseDue != default && _draft.CompletionDue >= _draft.ResponseDue && !string.IsNullOrWhiteSpace(_draft.Reason) && !string.IsNullOrWhiteSpace(_draft.Scope);
        if (s.Plan == null || s.Plan.Id == Guid.Empty || s.Plan.Basis.ArticleId != s.ArticleId || s.Plan.Draft != _draft) return false;
        return _action switch {
            "Approve" => access.CanApprove && s.EvidenceCurrent && named && !string.IsNullOrWhiteSpace(_decisionReason),
            "Return" => access.CanReturn && !string.IsNullOrWhiteSpace(_decisionReason),
            "Invite" => access.CanInvite && s.EvidenceCurrent && named,
            "Cancel" => access.CanCancel && !string.IsNullOrWhiteSpace(_decisionReason), _ => false };
    }
    private void ConfigureSupplementGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirmSupplement()) { DialogResult = DialogResult.OK; Close(); } else InvalidateSupplement(); };
        AuthService.OnRoleModeChanged += InvalidateSupplement; JournalApiClient.OnSessionExpired += InvalidateSupplement;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateSupplement; JournalApiClient.OnSessionExpired -= InvalidateSupplement; };
    }
    private void InvalidateSupplement()
    {
        _supplementInvalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtReason.Clear(); txtScope.Clear(); txtDecisionReason.Clear(); lblArticleCode.Text = lblArticleTitle.Text = lblRound.Text = _supplementContext.Text = lblReviewerValue.Text = lblDatesValue.Text = "";
            btnConfirm.Enabled = false; lblDialogTitle.Text = LanguageService.CurrentLanguage == "en" ? "Confirm supplemental review" : "Xác nhận phản biện bổ sung";
            lblNotice.Text = LanguageService.CurrentLanguage == "en" ? "The dossier or session is not valid for this action. Go back and reopen it." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            btnCancelAction.Text = LanguageService.CurrentLanguage == "en" ? "Back" : "Quay lại";
            ConfigureReadableConfirmation(); FitSupplementText();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void ConfigureSupplementConfirmationLayout()
    {
        FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimumSize = new Size(760, 570); Size = new Size(950, 760);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = DockStyle.None;
        flpHeaderBadges.Visible = false; pnlHeader.Controls.Add(_supplementContext);
        flpButtons.Visible = false; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction); pnlFooter.Padding = Padding.Empty;
        pnlBody.Padding = Padding.Empty; pnlScroll.Controls.Clear(); pnlScroll.Padding = Padding.Empty;
        _supplementRows = AccountDialogLayout.Stack(this); _supplementRows.Margin = Padding.Empty; pnlScroll.Controls.Add(_supplementRows);
        foreach (var label in new[] { lblArticleTitle, lblReviewerTitle, lblReviewerValue, lblDatesTitle, lblDatesValue, lblReasonTitle, lblScopeTitle, lblDecisionReasonTitle, lblNotice })
        {
            label.AutoSize = true; label.Dock = DockStyle.Top; label.Padding = Padding.Empty; label.MaximumSize = Size.Empty; label.Margin = new Padding(0, 4, 0, 8);
            label.Font = new Font("Segoe UI", 11F, label == lblArticleTitle || label == lblReviewerTitle || label == lblDatesTitle || label == lblReasonTitle || label == lblScopeTitle || label == lblDecisionReasonTitle ? FontStyle.Bold : FontStyle.Regular);
        }
        foreach (var text in new[] { txtReason, txtScope, txtDecisionReason }) { text.ReadOnly = true; text.Multiline = true; text.WordWrap = true; text.ScrollBars = ScrollBars.None; text.Font = new Font("Segoe UI", 11F); text.BackColor = Color.White; text.Margin = new Padding(0, 0, 0, 12); }
        // Keep the existing visibility groups used by each command.
        foreach (var group in new[] { pnlReasonSection, pnlScopeSection, pnlDecisionReasonSection }) { group.Controls.Clear(); group.AutoSize = true; group.Dock = DockStyle.Top; group.Padding = Padding.Empty; group.Margin = Padding.Empty; }
        pnlReasonSection.Controls.Add(txtReason); pnlReasonSection.Controls.Add(lblReasonTitle);
        pnlScopeSection.Controls.Add(txtScope); pnlScopeSection.Controls.Add(lblScopeTitle);
        pnlDecisionReasonSection.Controls.Add(txtDecisionReason); pnlDecisionReasonSection.Controls.Add(lblDecisionReasonTitle);
        foreach (var control in new Control[] { lblNotice, lblArticleTitle, lblReviewerTitle, lblReviewerValue, lblDatesTitle, lblDatesValue, pnlReasonSection, pnlScopeSection, pnlDecisionReasonSection }) AccountDialogLayout.Add(_supplementRows, control);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, _supplementContext, pnlFooter, btnConfirm, btnCancelAction);
        _supplementRows.SizeChanged += (_, _) => FitSupplementText();
        Resize += (_, _) => { FitSupplementText(); ConfigureReadableConfirmation(); };
        btnConfirm.EnabledChanged += (_, _) => ConfigureReadableConfirmation();
        ActiveControl = btnCancelAction;
        Shown += (_, _) => { FitSupplementText(); ConfigureReadableConfirmation(); ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; };
    }
    private void FitSupplementText()
    {
        if (_supplementFitting || _supplementRows == null || IsDisposed) return;
        _supplementFitting = true;
        try
        {
            int width = Math.Max(200, _supplementRows.ClientSize.Width - _supplementRows.Padding.Horizontal - 8);
            foreach (var label in new[] { lblArticleTitle, lblReviewerTitle, lblReviewerValue, lblDatesTitle, lblDatesValue, lblReasonTitle, lblScopeTitle, lblDecisionReasonTitle, lblNotice }) label.MaximumSize = new Size(width, 0);
            foreach (var text in new[] { txtReason, txtScope, txtDecisionReason }) text.Height = Math.Max(EditorialDialogLayout.Px(this, 60), TextRenderer.MeasureText(text.Text.Length == 0 ? " " : text.Text, text.Font, new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _supplementFitting = false; }
    }
}
