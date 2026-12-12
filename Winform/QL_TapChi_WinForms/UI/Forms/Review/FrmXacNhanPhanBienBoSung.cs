using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanPhanBienBoSung : Form
{
    private readonly SupplementalReviewSnapshot? _snapshot;
    private readonly SupplementalReviewDraft? _draft;
    private readonly string _action;
    private readonly string? _decisionReason;
    private Action? _languageChangedHandler;

    public FrmXacNhanPhanBienBoSung()
    {
        InitializeComponent();
        _action = "Propose";
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureSupplementConfirmationLayout();
        ConfigureSupplementGuard();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConfirmation();
    }

    public FrmXacNhanPhanBienBoSung(SupplementalReviewSnapshot snapshot, SupplementalReviewDraft? draft, string action, string? decisionReason)
    {
        InitializeComponent();
        _snapshot = snapshot;
        _draft = draft;
        _action = action;
        _decisionReason = decisionReason;

        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureSupplementConfirmationLayout();
        ConfigureSupplementGuard();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConfirmation();
    }

    private void SetupLanguageSubscription()
    {
        _languageChangedHandler = () =>
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(ApplyLocalizedTexts)); }
                catch (InvalidOperationException) { }
            }
            else
            {
                ApplyLocalizedTexts();
            }
        };

        LanguageService.OnLanguageChanged += _languageChangedHandler;

        Disposed += (s, e) =>
        {
            if (_languageChangedHandler != null)
            {
                LanguageService.OnLanguageChanged -= _languageChangedHandler;
                _languageChangedHandler = null;
            }
        };
    }

    private void ApplyLocalizedTexts()
    {
        if (!CanConfirmSupplement()) { InvalidateSupplement(); return; }
        bool isEn = LanguageService.CurrentLanguage == "en";

        btnConfirm.Text = isEn ? "Confirm" : "Xác nhận";
        btnCancelAction.Text = isEn ? "Back" : "Quay lại";

        if (_snapshot != null)
        {
            lblArticleCode.Text = isEn
                ? $"Article: {_snapshot.ArticleCode}"
                : $"Mã bài: {_snapshot.ArticleCode}";
            lblArticleTitle.Text = isEn
                ? $"Title: {_snapshot.Title}"
                : $"Tiêu đề: {_snapshot.Title}";
            lblRound.Text = isEn
                ? $"Source Review Round: {_snapshot.Round}"
                : $"Vòng phản biện trước: {_snapshot.Round}";
        }

        var candidate = _snapshot?.Candidates?.FirstOrDefault(c => c.ReviewerId == _draft?.ReviewerId);
        string candidateName = candidate?.Name ?? (_snapshot?.Assignment?.ReviewerId == _draft?.ReviewerId ? _snapshot?.Assignment?.Name : null)
            ?? (isEn ? "Reviewer name not available" : "Chưa có tên chuyên gia");
        string candidateDetails = candidate != null && !string.IsNullOrWhiteSpace(candidate.Affiliation)
            ? $"{candidateName} ({candidate.Affiliation} · {(isEn ? "Workload:" : "Số bài đang làm:")} {candidate.ActiveWorkload})"
            : candidateName;

        lblReviewerTitle.Text = isEn ? "Proposed Reviewer:" : "Chuyên gia đề xuất:";
        lblReviewerValue.Text = candidateDetails;

        if (_draft != null && _draft.ResponseDue != default && _draft.CompletionDue != default)
        {
            lblDatesTitle.Text = isEn ? "Due Dates (Response / Review):" : "Hạn trả lời / Hoàn thành:";
            lblDatesValue.Text = isEn
                ? $"{_draft.ResponseDue:dd/MM/yyyy} / {_draft.CompletionDue:dd/MM/yyyy}"
                : $"{_draft.ResponseDue:dd/MM/yyyy} / {_draft.CompletionDue:dd/MM/yyyy}";
        }
        else
        {
            lblDatesTitle.Text = isEn ? "Due Dates:" : "Hạn trả lời / nộp:";
            lblDatesValue.Text = "—";
        }

        txtReason.Text = _draft?.Reason ?? string.Empty;
        txtScope.Text = _draft?.Scope ?? string.Empty;
        txtDecisionReason.Text = _decisionReason ?? string.Empty;

        lblReasonTitle.Text = isEn ? "Editor Internal Reason:" : "Lý do đề nghị:";
        lblScopeTitle.Text = isEn ? "Evaluation Scope for Reviewer:" : "Phạm vi yêu cầu chuyên gia nhận xét:";
        lblDecisionReasonTitle.Text = isEn ? "Editor-in-Chief Grounds and Directives:" : "Ý kiến xử lý của Tổng biên tập:";

        switch (_action)
        {
            case "Propose":
                Text = isEn ? "Confirm Submit Supplemental Review" : "Xác nhận đề nghị phản biện bổ sung";
                lblDialogTitle.Text = isEn
                    ? "Submit supplemental review"
                    : "Đề nghị phản biện bổ sung";
                lblActionBadge.Text = isEn ? "SUBMIT TO Editor-in-Chief" : "TRÌNH TỔNG BIÊN TẬP";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                tblReviewerInfo.Visible = true;
                pnlReasonSection.Visible = true;
                pnlScopeSection.Visible = true;
                pnlDecisionReasonSection.Visible = false;

                lblNotice.Text = isEn
                    ? "Notice: The request will be submitted to the Editor-in-Chief for approval. No invitation or assignment is created at this step."
                    : "Lưu ý: Đề xuất sẽ được trình Tổng biên tập phê duyệt. Chưa tạo lời mời hay phân công chuyên gia ở bước này.";
                break;

            case "Approve":
                Text = isEn ? "Confirm Approve Supplemental Review" : "Xác nhận duyệt đề nghị phản biện bổ sung";
                lblDialogTitle.Text = isEn
                    ? "Approve Supplemental Review Request"
                    : "Phê duyệt đề nghị phản biện bổ sung";
                lblActionBadge.Text = isEn ? "APPROVE REQUEST" : "PHÊ DUYỆT YÊU CẦU";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                tblReviewerInfo.Visible = true;
                pnlReasonSection.Visible = false;
                pnlScopeSection.Visible = true;
                pnlDecisionReasonSection.Visible = true;

                lblNotice.Text = isEn
                    ? "Notice: Upon approval, the Editor will proceed with sending the formal invitation to the designated reviewer."
                    : "Lưu ý: Sau khi phê duyệt, Biên tập viên sẽ thực hiện gửi lời mời đến chuyên gia được chỉ định.";
                break;

            case "Return":
                Text = isEn ? "Confirm Return to Editor" : "Xác nhận trả hồ sơ cho Biên tập viên";
                lblDialogTitle.Text = isEn
                    ? "Request dossier updates"
                    : "Trả hồ sơ yêu cầu điều chỉnh";
                lblActionBadge.Text = isEn ? "RETURN TO EDITOR" : "TRẢ BIÊN TẬP VIÊN";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                tblReviewerInfo.Visible = true;
                pnlReasonSection.Visible = false;
                pnlScopeSection.Visible = false;
                pnlDecisionReasonSection.Visible = true;

                lblNotice.Text = isEn
                    ? "Notice: The request will be returned to the Editor to adjust the reviewer, scope, or due dates and resubmit."
                    : "Lưu ý: Yêu cầu sẽ được chuyển lại cho Biên tập viên để điều chỉnh người phản biện, phạm vi hoặc thời hạn rồi gửi lại.";
                break;

            case "Invite":
                Text = isEn ? "Confirm Send Invitation" : "Xác nhận gửi lời mời phản biện bổ sung";
                lblDialogTitle.Text = isEn
                    ? "Send review invitation"
                    : "Gửi lời mời phản biện bổ sung";
                lblActionBadge.Text = isEn ? "SEND INVITATION" : "GỬI LỜI MỜI";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                tblReviewerInfo.Visible = true;
                pnlReasonSection.Visible = false;
                pnlScopeSection.Visible = true;
                pnlDecisionReasonSection.Visible = false;

                lblNotice.Text = isEn
                    ? "Notice: An assignment will be created and an invitation email will be queued for delivery (email dispatch is pending)."
                    : "Tạo phân công và xếp thư mời chờ gửi. Chưa xác nhận thư đã gửi.";
                break;

            case "Cancel":
                Text = isEn ? "Confirm Cancel Supplemental Review" : "Xác nhận hủy đề nghị phản biện bổ sung";
                lblDialogTitle.Text = isEn
                    ? "Cancel Supplemental Review Request"
                    : "Hủy đề nghị phản biện bổ sung";
                lblActionBadge.Text = isEn ? "CANCEL REQUEST" : "HỦY YÊU CẦU";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                tblReviewerInfo.Visible = true;
                pnlReasonSection.Visible = false;
                pnlScopeSection.Visible = false;
                pnlDecisionReasonSection.Visible = true;

                lblNotice.Text = isEn
                    ? "Notice: Ends the supplemental review request/assignment without evaluation. The Editor will re-synthesize the dossier before a final decision."
                    : "Lưu ý: Kết thúc yêu cầu/nhiệm vụ phản biện bổ sung chưa có phiếu. Biên tập viên cần tổng hợp lại hồ sơ trước khi có quyết định tiếp theo.";
                break;

            default:
                break;
        }
        btnConfirm.Text = _action switch { "Propose" => isEn ? "Propose supplemental review" : "Trình đề xuất mời phản biện thứ 3", "Approve" => isEn ? "Approve proposal" : "Duyệt đề nghị", "Return" => isEn ? "Request dossier updates" : "Trả hồ sơ yêu cầu điều chỉnh", "Invite" => isEn ? "Send review invitation" : "Gửi lời mời phản biện", "Cancel" => isEn ? "Cancel proposal" : "Hủy đề nghị", _ => isEn ? "Confirm" : "Xác nhận" };
        var basis = _action == "Propose" ? _snapshot?.Basis : _snapshot?.Plan?.Basis;
        if (basis != null) { lblArticleTitle.Text = basis.Title; _supplementContext.Text = (isEn ? "Article: " : "Bài: ") + basis.ArticleCode + (isEn ? " · Round " : " · Vòng ") + basis.Round; }
        btnConfirm.Enabled = CanConfirmSupplement(); ConfigureReadableConfirmation(); FitSupplementText();
    }

    private void ConfigureReadableConfirmation()
    {
        AccountDialogLayout.Button(btnConfirm, primary:true, danger:_action=="Cancel", success:_action=="Approve");
        AccountDialogLayout.Button(btnCancelAction);
        if (btnConfirm.Enabled && _action == "Approve") { btnConfirm.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary; btnConfirm.ForeColor = Color.White; btnConfirm.FlatAppearance.BorderColor = btnConfirm.BackColor; }
    }
}