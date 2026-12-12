using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanToTrinhSauPhanBien : Form
{
    private InitialReviewDecisionSnapshot? _snapshot;
    private object? _draft;
    private string? _action;
    private Action? _languageChanged;
    public FrmXacNhanToTrinhSauPhanBien()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ApplyLocalizedTexts();
        ConfigureConfirmationLayout();
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Enabled = false;
        lblSubtitle.Text = lblActionTypeValue.Text = lblSecondaryValue.Text = "";
        lblNoticeText.Text = LanguageService.CurrentLanguage == "en" ? "No dossier is available to confirm." : "Chưa có hồ sơ để xác nhận.";
        btnConfirm.Click += (_, _) => { if (CanConfirmAction()) { DialogResult = DialogResult.OK; Close(); } else InvalidateConfirmation(); };
        AuthService.OnRoleModeChanged += InvalidateConfirmation;
        JournalApiClient.OnSessionExpired += InvalidateConfirmation;
        _languageChanged = () => {
            if (IsDisposed) return;
            void RefreshText() { if (IsDisposed) return; ApplyLocalizedTexts(); if (_snapshot != null && _draft != null && _action != null) BindAction(_snapshot, _draft, _action); }
            if (InvokeRequired) { try { BeginInvoke((Action)RefreshText); } catch (InvalidOperationException) { } } else RefreshText();
        };
        LanguageService.OnLanguageChanged += _languageChanged;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= _languageChanged; AuthService.OnRoleModeChanged -= InvalidateConfirmation; JournalApiClient.OnSessionExpired -= InvalidateConfirmation; };
    }

    public FrmXacNhanToTrinhSauPhanBien(InitialReviewDecisionSnapshot snapshot, object draft, string action) : this()
    {
        _snapshot = snapshot; _draft = draft; _action = action;
        BindAction(snapshot, draft, action);
    }

    private void BindAction(InitialReviewDecisionSnapshot snapshot, object draft, string action)
    {
        if (!CanConfirmAction()) { InvalidateConfirmation(); return; }
        txtMainText.Clear(); txtSecondaryText.Clear(); lblRevisionMetaValue.Text = "";
        bool isEn = LanguageService.CurrentLanguage == "en";
        string code = string.IsNullOrWhiteSpace(snapshot.ArticleCode) ? $"#{snapshot.ArticleId}" : snapshot.ArticleCode;

        string proposalTime = snapshot.Proposal == null || snapshot.Proposal.AtUtc == DateTime.MinValue ? ""
            : TimeZoneHelper.UtcToVietnamTime(snapshot.Proposal.AtUtc).ToString("dd/MM/yyyy HH:mm");
        lblSubtitle.Text = isEn ? $"Article: {code} · Round 1" : $"Bài: {code} · Vòng 1";
        if (proposalTime.Length > 0) lblSubtitle.Text += (isEn ? " · Proposal: " : " · Tờ trình: ") + proposalTime;
        _confirmationArticle.Text = (action == "Decide" ? snapshot.Proposal?.Evidence.Title : snapshot.Evidence.Title) ?? snapshot.Title;

        if (action == "Submit" && draft is InitialReviewProposalDraft proposal)
        {
            lblDialogTitle.Text = isEn
                ? "Confirm proposal submission"
                : "Xác nhận trình Tổng biên tập";

            Text = isEn ? "Confirm Proposal Submission · JST HUIT" : "Xác nhận gửi tờ trình · Tạp chí Khoa học và Công nghệ HUIT";
            lblActionTypeTitle.Text = isEn ? "Editor Recommendation:" : "Đề xuất của Biên tập viên:";
            lblActionTypeValue.Text = TranslateRecommendation(proposal.Recommendation);

            var checks = new List<string>();
            if (proposal.ManuscriptChecked) checks.Add(isEn ? "Manuscript checked" : "Đã đọc bản thảo");
            if (proposal.ReviewsCompared) checks.Add(isEn ? "Reviews compared" : "Đã đối chiếu phiếu");

            lblSecondaryTitle.Text = isEn ? "Verification Items:" : "Xác nhận đối chiếu:";
            lblSecondaryValue.Text = checks.Count > 0 ? string.Join(" · ", checks) : "—";

            lblMainTextHeader.Text = isEn ? "Proposal Summary:" : "Nội dung tổng hợp tờ trình:";
            txtMainText.Text = proposal.Summary ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(proposal.DisagreementSummary))
            {
                lblSecondaryTextHeader.Visible = true;
                txtSecondaryText.Visible = true;
                lblSecondaryTextHeader.Text = isEn ? "Disagreement Justification:" : "Giải trình kiến nghị khác biệt:";
                txtSecondaryText.Text = proposal.DisagreementSummary;
            }
            else
            {
                lblSecondaryTextHeader.Visible = false;
                txtSecondaryText.Visible = false;
            }

            lblRevisionMetaHeader.Visible = false;
            lblRevisionMetaValue.Visible = false;

            lblNoticeText.Text = isEn
                ? "Submit to the Editor-in-Chief; no author decision is issued at this step."
                : "Gửi tờ trình để Tổng biên tập xem xét; chưa ra quyết định gửi tác giả.";

            btnConfirm.Text = isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập";
        }
        else if (action == "Decide" && draft is InitialReviewDecisionDraft decisionWrapper)
        {
            var decision = decisionWrapper.Decision;
            string decCode = decision.Decision ?? string.Empty;

            lblDialogTitle.Text = isEn
                ? "Confirm decision"
                : "Xác nhận quyết định của Tổng biên tập";

            Text = isEn ? "Confirm Editorial Decision · JST HUIT" : "Xác nhận quyết định của Tổng biên tập · Tạp chí Khoa học và Công nghệ HUIT";
            lblActionTypeTitle.Text = isEn ? "Editor-in-Chief Decision:" : "Quyết định biên tập:";
            lblActionTypeValue.Text = TranslateDecision(decCode);

            lblSecondaryTitle.Text = isEn ? "Scope / Outcome:" : "Phạm vi / Kết quả:";
            lblSecondaryValue.Text = decCode switch
            {
                "ReturnToEditor" => isEn ? "Internal return to editor" : "Yêu cầu bổ sung (trả Biên tập viên)",
                "Accept" => isEn ? "Accepted for publication" : "Chấp nhận đăng bài",
                "Reject" => isEn ? "Rejected" : "Từ chối đăng",
                "RequestRevision" => isEn ? "Author revision required" : "Yêu cầu sửa bản thảo",
                _ => decCode
            };

            lblMainTextHeader.Text = isEn ? "Internal Reason and Instructions:" : "Ý kiến nội bộ và Chỉ đạo:";
            txtMainText.Text = decision.InternalReason ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(decisionWrapper.DisagreementResolution))
                txtMainText.Text += Environment.NewLine + Environment.NewLine
                    + (isEn ? "Disagreement resolution (internal):" : "Giải trình xử lý khác biệt (nội bộ):")
                    + Environment.NewLine + decisionWrapper.DisagreementResolution;

            if (decCode == "ReturnToEditor")
            {
                lblNoticeText.Text = isEn
                    ? "Return to the editor; no author notice will be sent."
                    : "Yêu cầu Biên tập viên bổ sung hồ sơ; không gửi thông báo cho tác giả.";

                lblSecondaryTextHeader.Visible = false;
                txtSecondaryText.Visible = false;
                lblRevisionMetaHeader.Visible = false;
                lblRevisionMetaValue.Visible = false;
            }
            else
            {
                lblNoticeText.Text = isEn
                    ? "Confirm to record the decision and queue its author notification."
                    : "Xác nhận để lưu quyết định và xếp thông báo chờ gửi tác giả.";

                if (!string.IsNullOrWhiteSpace(decision.AuthorNotice))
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
                }

                if (decCode == "RequestRevision")
                {
                    lblRevisionMetaHeader.Visible = true;
                    lblRevisionMetaValue.Visible = true;

                    var metaList = new List<string>();
                    string scopeText = decision.RevisionScope == "Major"
                        ? (isEn ? "Major Revision" : "Chỉnh sửa lớn")
                        : (isEn ? "Minor Revision" : "Chỉnh sửa nhỏ");
                    metaList.Add(scopeText);

                    if (decision.RevisionDue.HasValue)
                    {
                        metaList.Add(isEn
                            ? $"Due date: {decision.RevisionDue.Value:dd/MM/yyyy}"
                            : $"Hạn nộp: {decision.RevisionDue.Value:dd/MM/yyyy}");
                    }

                    if (decision.RereviewRequired.HasValue)
                    {
                        metaList.Add(decision.RereviewRequired.Value
                            ? (isEn ? "Re-review: Yes" : "Tái phản biện: Có")
                            : (isEn ? "Re-review: No" : "Tái phản biện: Không"));
                    }

                    if (!string.IsNullOrWhiteSpace(decision.RereviewInstructions))
                    {
                        metaList.Add(isEn
                            ? $"Instructions: {decision.RereviewInstructions}"
                            : $"Chỉ đạo tái phản biện: {decision.RereviewInstructions}");
                    }

                    lblRevisionMetaValue.Text = string.Join(" · ", metaList);
                }
                else
                {
                    lblRevisionMetaHeader.Visible = false;
                    lblRevisionMetaValue.Visible = false;
                }
            }

            btnConfirm.Text = TranslateDecision(decCode);
        }
        btnConfirm.Enabled = CanConfirmAction(); ConfigureReadableConfirmation(); FitConfirmationText();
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
            ("RequestRevision", true) => "Request Revision",
            ("RequestRevision", false) => "Yêu cầu sửa bản thảo",
            ("SeekGuidance", true) => "Seek Editor-in-Chief Guidance",
            ("SeekGuidance", false) => "Xin ý kiến Tổng biên tập",
            _ => rec
        };
    }

    private static string TranslateDecision(string dec)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (dec, isEn) switch
        {
            ("ReturnToEditor", true) => "Return to Editor",
            ("ReturnToEditor", false) => "Yêu cầu bổ sung",
            ("Accept", true) => "Accept Manuscript",
            ("Accept", false) => "Chấp nhận đăng bài",
            ("Reject", true) => "Reject Manuscript",
            ("Reject", false) => "Từ chối đăng",
            ("RequestRevision", true) => "Request Revision",
            ("RequestRevision", false) => "Yêu cầu sửa bản thảo",
            _ => dec
        };
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        bool isDecide = _action == "Decide" || AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief;
        Text = isEn
            ? (isDecide ? "Confirm Decision · JST HUIT" : "Confirm Proposal Submission · JST HUIT")
            : (isDecide ? "Xác nhận quyết định của Tổng biên tập · Tạp chí Khoa học và Công nghệ HUIT" : "Xác nhận gửi tờ trình · Tạp chí Khoa học và Công nghệ HUIT");
        btnCancel.Text = isEn ? "Back" : "Quay lại";
    }

    private void ConfigureReadableConfirmation()
    {
        var ink = _draft is InitialReviewDecisionDraft { Decision.Decision: "Reject" }
            ? Color.FromArgb(185, 28, 28) : _draft is InitialReviewDecisionDraft { Decision.Decision: "Accept" }
            ? Color.FromArgb(21, 128, 61) : Color.FromArgb(2, 132, 199);
        btnConfirm.ForeColor = btnConfirm.Enabled ? ink : Color.FromArgb(100, 116, 139);
    }
}
