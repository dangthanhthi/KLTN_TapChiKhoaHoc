using QL_TapChi_WinForms.UI.Styles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanToTrinhBanSua : Form
{
    private readonly string _action = "Submit";
    private readonly RevisionDecisionDraft? _decision;
    private readonly RevisionProposalDraft? _proposal;
    private readonly RevisionDecisionSnapshot? _snapshot;

    public FrmXacNhanToTrinhBanSua() : this("Submit", null, null, null) { }

    public FrmXacNhanToTrinhBanSua(string action, RevisionDecisionSnapshot? snapshot,
        RevisionProposalDraft? proposal, RevisionDecisionDraft? decision)
    {
        _action = action; _snapshot = snapshot; _proposal = proposal; _decision = decision;
        InitializeComponent();
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureRevisionConfirmationLayout();
        ConfigureRevisionConfirmationGuard();
        RefreshConfirmation();
    }

    public FrmXacNhanToTrinhBanSua(string action, string articleCode, int revisionNumber,
        RevisionProposalDraft? proposal, RevisionDecisionDraft? decision) : this(action, null, proposal, decision) { }

    private void BindAction(string action, string articleCode, int revisionNumber,
        RevisionProposalDraft? proposal, RevisionDecisionDraft? decision)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string code = string.IsNullOrWhiteSpace(articleCode) ? "—" : articleCode;

        lblSubtitle.Text = isEn
            ? $"Article: {code} · Revision: #{revisionNumber}"
            : $"Bài báo: {code} · Bản sửa số: {revisionNumber}";

        if (action == "Submit")
        {
            lblDialogTitle.Text = isEn
                ? "Confirm Proposal Submission to Editor-in-Chief"
                : "Xác nhận gửi tờ trình bản sửa";
            Text = isEn ? "Confirm Revision Proposal · JST HUIT" : "Xác nhận gửi tờ trình bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

            lblActionTypeTitle.Text = isEn ? "Editor Recommendation:" : "Đề xuất của Biên tập viên:";
            lblActionTypeValue.Text = TranslateRecommendation(proposal?.Recommendation ?? "");

            lblSecondaryTitle.Text = isEn ? "Submission Scope:" : "Phạm vi trình:";
            lblSecondaryValue.Text = isEn
                ? $"Revision #{revisionNumber} Dossier and Check Findings"
                : $"Bản sửa số {revisionNumber} và Kết quả kiểm tra";

            lblMainTextHeader.Text = isEn
                ? "Editor Proposal Summary:"
                : "Nội dung tổng hợp tờ trình:";
            txtMainText.Text = proposal?.Summary ?? "";

            lblSecondaryTextHeader.Visible = false;
            txtSecondaryText.Visible = false;

            lblNoticeText.Text = isEn
                ? "This action submits the revision proposal to the Editor-in-Chief. No final author decision has been issued."
                : "Gửi tờ trình cho Tổng biên tập xem xét. Chưa có quyết định gửi tác giả.";

            btnConfirm.Text = isEn ? "Confirm Submit" : "Xác nhận trình Tổng biên tập";
        }
        else // "Decide"
        {
            lblDialogTitle.Text = isEn
                ? "Confirm Editor-in-Chief Decision"
                : "Xác nhận ban hành quyết định của Tổng biên tập";
            Text = isEn ? "Confirm Revision Decision · JST HUIT" : "Xác nhận quyết định bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

            lblActionTypeTitle.Text = isEn ? "Editor-in-Chief Decision:" : "Quyết định biên tập:";
            lblActionTypeValue.Text = TranslateDecision(decision?.Decision ?? "");

            var metaList = new List<string>();
            if (!string.IsNullOrEmpty(decision?.RevisionScope))
            {
                metaList.Add(decision.RevisionScope == "Major" ? (isEn ? "Major Revision" : "Chỉnh sửa lớn") : (isEn ? "Minor Revision" : "Chỉnh sửa nhỏ"));
            }
            if (decision?.RevisionDue.HasValue == true)
            {
                metaList.Add(isEn ? $"Due: {decision.RevisionDue.Value:dd/MM/yyyy}" : $"Hạn nộp: {decision.RevisionDue.Value:dd/MM/yyyy}");
            }
            if (decision?.RereviewRequired.HasValue == true)
            {
                metaList.Add(decision.RereviewRequired.Value ? (isEn ? "Re-review: Yes" : "Tái phản biện: Có") : (isEn ? "Re-review: No" : "Tái phản biện: Không"));
            }

            lblSecondaryTitle.Text = isEn ? "Decision Details:" : "Thông tin kèm theo:";
            lblSecondaryValue.Text = metaList.Count > 0 ? string.Join(" · ", metaList) : "—";

            lblMainTextHeader.Text = isEn
                ? "Internal Reason and Instructions:"
                : "Căn cứ nội bộ và Chỉ đạo:";
            txtMainText.Text = decision?.InternalReason ?? "";
            if (!string.IsNullOrWhiteSpace(decision?.RereviewInstructions))
                txtMainText.Text += (isEn ? "\r\n\r\nInternal re-review instructions:\r\n" : "\r\n\r\nPhạm vi tái phản biện nội bộ:\r\n") + decision.RereviewInstructions;

            if (!string.IsNullOrWhiteSpace(decision?.AuthorNotice))
            {
                lblSecondaryTextHeader.Visible = true;
                txtSecondaryText.Visible = true;
                lblSecondaryTextHeader.Text = isEn ? "Notification Letter to Author:" : "Thông báo gửi tác giả:";
                txtSecondaryText.Text = decision.AuthorNotice;
            }
            else
            {
                lblSecondaryTextHeader.Visible = false;
                txtSecondaryText.Visible = false;
                txtSecondaryText.Clear();
            }

            bool authorDecision = decision?.Decision is "Accept" or "Reject" or "RequestRevision";
            lblNoticeText.Text = authorDecision
                ? (isEn ? "The decision will be recorded and author notifications queued for delivery." : "Quyết định sẽ được ghi nhận và thông báo tác giả được xếp chờ gửi.")
                : (isEn ? "This is an internal instruction for the editor. No author notification or reviewer invitation is created."
                    : "Đây là yêu cầu nội bộ cho Biên tập viên. Chưa tạo thông báo tác giả hoặc lời mời chuyên gia.");

            btnConfirm.Text = isEn ? "Confirm Decision" : "Xác nhận lưu quyết định";
        }
    }

    private static string TranslateRecommendation(string rec)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (rec, isEn) switch
        {
            ("Accept", true) => "Accept Manuscript",
            ("Accept", false) => "Chấp nhận đăng",
            ("Reject", true) => "Reject Manuscript",
            ("Reject", false) => "Từ chối đăng",
            ("RequestRevision", true) => "Request Further Revision",
            ("RequestRevision", false) => "Yêu cầu sửa bản thảo",
            ("RequireRereview", true) => "Require Re-review",
            ("RequireRereview", false) => "Tổ chức tái phản biện",
            ("SeekGuidance", true) => "Seek Editor-in-Chief Guidance",
            ("SeekGuidance", false) => "Xin ý kiến chỉ đạo Tổng biên tập",
            _ => rec
        };
    }

    private static string TranslateDecision(string dec)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (dec, isEn) switch
        {
            ("RequireAdditionalReview", true) => "Require supplemental review",
            ("RequireAdditionalReview", false) => "Yêu cầu phản biện bổ sung",
            ("ReturnToEditor", true) => "Return to Editor",
            ("ReturnToEditor", false) => "Yêu cầu bổ sung",
            ("Accept", true) => "Accept Manuscript",
            ("Accept", false) => "Chấp nhận đăng bài",
            ("Reject", true) => "Reject Manuscript",
            ("Reject", false) => "Từ chối đăng",
            ("RequestRevision", true) => "Request Revision",
            ("RequestRevision", false) => "Yêu cầu sửa bản thảo",
            ("RequireRereview", true) => "Require Re-review",
            ("RequireRereview", false) => "Yêu cầu tái phản biện",
            _ => dec
        };
    }

    private void ApplyLocalizedTexts(string action)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        Text = isEn
            ? ((action == "Decide" || _action == "Decide" || AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief) ? "Confirm Revision Decision · JST HUIT" : "Confirm Revision Proposal · JST HUIT")
            : ((action == "Decide" || _action == "Decide" || AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief) ? "Xác nhận quyết định bản sửa · Tạp chí Khoa học và Công nghệ HUIT" : "Xác nhận gửi tờ trình bản sửa · Tạp chí Khoa học và Công nghệ HUIT");
        btnCancel.Text = isEn ? "Back" : "Quay lại";
    }

    private void ConfigureReadableConfirmation()
    {
        UI.Styles.AccountDialogLayout.Button(btnConfirm,true,
            danger:_action=="Decide"&&_decision?.Decision=="Reject",
            success:_action=="Decide"&&_decision?.Decision=="Accept");
        UI.Styles.AccountDialogLayout.Button(btnCancel);
    }

}
