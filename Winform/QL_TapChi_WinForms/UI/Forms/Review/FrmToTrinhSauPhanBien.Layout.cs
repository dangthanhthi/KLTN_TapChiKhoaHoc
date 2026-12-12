using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
{
    private sealed record RecommendationItem(string Code, string Text)
    {
        public override string ToString() => Text;
    }

    private sealed record DecisionItem(string Code, string Text)
    {
        public override string ToString() => Text;
    }

    private sealed record ScopeItem(string Code, string Text)
    {
        public override string ToString() => Text;
    }

    private sealed record RereviewItem(bool Value, string Text)
    {
        public override string ToString() => Text;
    }

    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 680);

        UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
        dgvFiles.RowTemplate.Height = 32;
        dgvFiles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvReviews, enableContentSizing: false);
        dgvReviews.RowTemplate.Height = 32;
        dgvReviews.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistory, enableContentSizing: false);
        dgvHistory.RowTemplate.Height = 32;
        dgvHistory.ColumnHeadersHeight = 34;

        PopulateRecommendationCombo();
        PopulateDecisionCombo();
        PopulateRevisionScopeCombo();
        PopulateRereviewCombo();

        dtpRevisionDue.MinDate = TimeZoneHelper.VietnamToday.AddDays(1);
        dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);

        HandleFormResize();
    }

    private void HandleFormResize()
    {
        ArrangeResponsiveLayout();
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
    }

    #endregion

    #region Combo Helpers

    private void PopulateRecommendationCombo()
    {
        string current = GetSelectedRecommendationCode();
        bool isEn = LanguageService.CurrentLanguage == "en";



        cboRecommendation.Items.Clear();
        cboRecommendation.Items.Add(new RecommendationItem("", isEn ? "— Select editor recommendation —" : "— Chọn đề xuất của Biên tập viên —"));
        cboRecommendation.Items.Add(new RecommendationItem("Accept", isEn ? "Accept Manuscript" : "Chấp nhận đăng bài"));
        cboRecommendation.Items.Add(new RecommendationItem("Reject", isEn ? "Reject Manuscript" : "Từ chối đăng"));
        cboRecommendation.Items.Add(new RecommendationItem("RequestRevision", isEn ? "Request Revision" : "Yêu cầu sửa bản thảo"));
        cboRecommendation.Items.Add(new RecommendationItem("SeekGuidance", isEn ? "Seek Editor-in-Chief Guidance" : "Xin ý kiến chỉ đạo của Tổng biên tập"));

        SetSelectedRecommendationCode(current);
    }

    private string GetSelectedRecommendationCode()
    {
        if (cboRecommendation.SelectedItem is RecommendationItem item)
        {
            return item.Code;
        }
        return string.Empty;
    }

    private void SetSelectedRecommendationCode(string code)
    {
        for (int i = 0; i < cboRecommendation.Items.Count; i++)
        {
            if (cboRecommendation.Items[i] is RecommendationItem item && item.Code == code)
            {
                cboRecommendation.SelectedIndex = i;
                return;
            }
        }
        cboRecommendation.SelectedIndex = 0;
    }

    private void PopulateDecisionCombo()
    {
        string current = GetSelectedDecisionCode();
        bool isEn = LanguageService.CurrentLanguage == "en";

        cboDecision.Items.Clear();
        cboDecision.Items.Add(new DecisionItem("", isEn ? "— Select Editor-in-Chief decision —" : "— Chọn quyết định của Tổng biên tập —"));
        cboDecision.Items.Add(new DecisionItem("ReturnToEditor", isEn ? "Return to Editor (Supplement proposal)" : "Yêu cầu bổ sung"));
        cboDecision.Items.Add(new DecisionItem("Accept", isEn ? "Accept Manuscript" : "Chấp nhận đăng bài"));
        cboDecision.Items.Add(new DecisionItem("Reject", isEn ? "Reject Manuscript" : "Từ chối đăng"));
        cboDecision.Items.Add(new DecisionItem("RequestRevision", isEn ? "Request Author Revision" : "Yêu cầu sửa bản thảo"));

        SetSelectedDecisionCode(current);
    }

    private string GetSelectedDecisionCode()
    {
        if (cboDecision.SelectedItem is DecisionItem item)
        {
            return item.Code;
        }
        return string.Empty;
    }

    private void SetSelectedDecisionCode(string code)
    {
        for (int i = 0; i < cboDecision.Items.Count; i++)
        {
            if (cboDecision.Items[i] is DecisionItem item && item.Code == code)
            {
                cboDecision.SelectedIndex = i;
                return;
            }
        }
        cboDecision.SelectedIndex = 0;
    }

    private void PopulateRevisionScopeCombo()
    {
        string current = GetSelectedRevisionScope();
        bool isEn = LanguageService.CurrentLanguage == "en";

        cboRevisionScope.Items.Clear();
        cboRevisionScope.Items.Add(new ScopeItem("Minor", isEn ? "Minor Revision" : "Chỉnh sửa nhỏ"));
        cboRevisionScope.Items.Add(new ScopeItem("Major", isEn ? "Major Revision" : "Chỉnh sửa lớn"));

        SetSelectedRevisionScope(current);
    }

    private string GetSelectedRevisionScope()
    {
        if (cboRevisionScope.SelectedItem is ScopeItem item)
        {
            return item.Code;
        }
        return "Minor";
    }

    private void SetSelectedRevisionScope(string scope)
    {
        for (int i = 0; i < cboRevisionScope.Items.Count; i++)
        {
            if (cboRevisionScope.Items[i] is ScopeItem item && item.Code == scope)
            {
                cboRevisionScope.SelectedIndex = i;
                return;
            }
        }
        cboRevisionScope.SelectedIndex = 0;
    }

    private void PopulateRereviewCombo()
    {
        bool current = GetSelectedRereviewRequired();
        bool isEn = LanguageService.CurrentLanguage == "en";

        cboRereviewRequired.Items.Clear();
        cboRereviewRequired.Items.Add(new RereviewItem(false, isEn ? "No" : "Không"));
        cboRereviewRequired.Items.Add(new RereviewItem(true, isEn ? "Yes" : "Có"));

        SetSelectedRereviewRequired(current);
    }

    private bool GetSelectedRereviewRequired()
    {
        if (cboRereviewRequired.SelectedItem is RereviewItem item)
        {
            return item.Value;
        }
        return false;
    }

    private void SetSelectedRereviewRequired(bool required)
    {
        for (int i = 0; i < cboRereviewRequired.Items.Count; i++)
        {
            if (cboRereviewRequired.Items[i] is RereviewItem item && item.Value == required)
            {
                cboRereviewRequired.SelectedIndex = i;
                return;
            }
        }
        cboRereviewRequired.SelectedIndex = required ? 1 : 0;
    }

    #endregion

    #region Visibility & Counter Helpers

    private void UpdateDecisionFormVisibility()
    {
        string decision = GetSelectedDecisionCode();
        bool isRequestRevision = decision == "RequestRevision";
        bool isReturn = decision == "ReturnToEditor";
        bool hasDisagreement = CurrentEvidence?.HasDisagreement == true;

        pnlAuthorNotice.Visible = !isReturn && !string.IsNullOrEmpty(decision);
        pnlDisagreementResolution.Visible = hasDisagreement && !isReturn && !string.IsNullOrEmpty(decision);
        pnlRevisionOptions.Visible = isRequestRevision;

        if (isRequestRevision && GetSelectedRevisionScope() == "Major")
        {
            SetSelectedRereviewRequired(true);
            cboRereviewRequired.Enabled = false;
        }
        else if (isRequestRevision)
        {
            var access = InitialReviewDecisionService.GetPermissions(_snapshot);
            cboRereviewRequired.Enabled = !_isBusy && _recovery == InitialReviewDecisionRecovery.None
                && InitialReviewDecisionService.GetPermissions(_snapshot).CanRequestRevision && !ViewingOldHistory;
        }

        pnlRereviewInstructions.Visible = isRequestRevision && GetSelectedRereviewRequired();
    }

    private void UpdateSummaryCounter()
    {
        int length = txtProposalSummary.Text?.Length ?? 0;
        lblSummaryCounter.Text = $"{length} / 4000";
        lblSummaryCounter.ForeColor = length is < 10 or > 4000
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(100, 116, 139);
    }

    private void UpdateInternalReasonCounter()
    {
        int length = txtInternalReason.Text?.Length ?? 0;
        lblInternalReasonCounter.Text = $"{length} / 4000";
        lblInternalReasonCounter.ForeColor = length is < 10 or > 4000
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(100, 116, 139);
    }

    private void UpdateAuthorNoticeCounter()
    {
        int length = txtAuthorNotice.Text?.Length ?? 0;
        lblAuthorNoticeCounter.Text = $"{length} / 2000";
        lblAuthorNoticeCounter.ForeColor = length is < 10 or > 2000
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(100, 116, 139);
    }

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        _supplementalEntry?.Refresh();
        bool isEic = _snapshot?.WorkRole == "EIC" || AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief || AuthService.ActiveRoleMode == "EIC";

        bool isEn = LanguageService.CurrentLanguage == "en";


        Text = isEn
            ? (isEic ? "Post-Review Decision · HUIT Journal of Science and Technology" : "Proposal After Round 1 Review · HUIT Journal of Science and Technology")
            : (isEic ? "Ra quyết định sau phản biện · Tạp chí Khoa học và Công nghệ HUIT" : "Tờ trình sau phản biện · Tạp chí Khoa học và Công nghệ HUIT");

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        lblRoundBadge.Text = isEn ? "Round 1 Review" : "Phản biện vòng 1";

        tabDossier.Text = isEn ? "Reviews and Files" : "Phiếu phản biện và File";

        tabProposal.Text = isEn
            ? (isEic ? "Decision" : "Proposal")
            : (isEic ? "Quyết định" : "Tờ trình");
        tabHistory.Text = isEn ? "History" : "Lịch sử";

        lblFilesHeader.Text = isEn ? "Manuscript Files:" : "File bản thảo phản biện:";
        colFileName.HeaderText = isEn ? "File Name" : "Tên file";
        colFileKind.HeaderText = isEn ? "File Kind" : "Phân loại file";
        colFileSize.HeaderText = isEn ? "Size" : "Kích thước";
        btnOpenFile.Text = isEn ? "Open File" : "Mở file";
        btnDownloadFile.Text = isEn ? "Download" : "Tải xuống";

        lblReviewsHeader.Text = isEn ? "Submitted Independent Reviews:" : "Danh sách phiếu phản biện đã nộp:";
        colRevReviewer.HeaderText = isEn ? "Reviewer" : "Chuyên gia phản biện";
        colRevDate.HeaderText = isEn ? "Evaluation Date" : "Ngày đánh giá";
        colRevRec.HeaderText = isEn ? "Recommendation" : "Kiến nghị";
        colRevScores.HeaderText = isEn ? "Score" : "Điểm";

        lblAuthorComments.Text = isEn ? "Author Comments (Transmitted to Author):" : "Nhận xét cho tác giả (Sẽ chuyển đến tác giả):";
        lblConfidentialComments.Text = isEn ? "Private comments to the Editorial Board:" : "Nhận xét riêng gửi Ban biên tập:";

        lblProposalCardTitle.Text = isEn ? "Editor-in-Charge Proposal" : "Tờ trình của Biên tập viên";
        lblRecommendation.Text = isEn ? "Recommendation:" : "Đề xuất của Biên tập viên:";
        lblProposalSummary.Text = isEn ? "Review Synthesis Summary (10–4000 chars):" : "Nội dung tổng hợp tờ trình:";
        chkManuscriptChecked.Text = isEn ? "I have thoroughly reviewed the manuscript and attachments." : "Đã kiểm tra kỹ bản thảo và các file đính kèm.";
        chkReviewsCompared.Text = isEn ? "I have compared all independent review evaluations." : "Đã đối chiếu đầy đủ các phiếu phản biện.";
        lblDisagreementTitle.Text = isEn ? "Explanation for differing review recommendations (10–4000 chars):" : "Giải trình kiến nghị khác nhau của các chuyên gia:";

        lblDecisionCardTitle.Text = isEn ? "Editor-in-Chief Decision" : "Quyết định của Tổng biên tập";
        lblDecision.Text = isEn ? "Editor-in-Chief Decision:" : "Quyết định của Tổng biên tập:";
        lblInternalReason.Text = isEn ? "Internal Directive and Grounds (10–4000 chars):" : "Ý kiến nội bộ và Chỉ đạo:";
        lblAuthorNotice.Text = isEn ? "Notice to Author (10–2000 chars):" : "Thông báo gửi tác giả:";
        lblDisagreementResolution.Text = isEn ? "Disagreement Resolution Explanation (10–4000 chars):" : "Giải trình xử lý kiến nghị khác biệt:";
        lblRevisionScope.Text = isEn ? "Revision Scope:" : "Phạm vi sửa:";
        lblRevisionDue.Text = isEn ? "Revision Due Date:" : "Hạn nộp bản sửa:";
        lblRereviewRequired.Text = isEn ? "Re-review:" : "Tái phản biện:";
        lblRereviewInstructions.Text = isEn ? "Re-review Internal Directive (10–4000 chars):" : "Chỉ đạo tái phản biện nội bộ:";

        lblHistoryHeader.Text = isEn ? "Proposal and Decision Version History:" : "Lịch sử tờ trình:";
        colHistVersion.HeaderText = isEn ? "Version" : "Bản tờ trình";
        colHistEditor.HeaderText = isEn ? "Editor" : "Người trình";
        colHistDate.HeaderText = isEn ? "Submission Date" : "Ngày trình";
        colHistRec.HeaderText = isEn ? "Recommendation" : "Kiến nghị";
        colHistStatus.HeaderText = isEn ? "Status" : "Trạng thái";
        lblHistoryDetailsTitle.Text = isEn ? "Selected Version Details:" : "Nội dung tờ trình:";

        btnSaveProposal.Text = isEn ? "Save Draft Proposal" : "Lưu nháp tờ trình";
        btnSubmitProposal.Text = isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập";
        btnDecide.Text = isEn ? "Issue Decision" : "Ban hành quyết định";

        PopulateRecommendationCombo();
        PopulateDecisionCombo();
        PopulateRevisionScopeCombo();
        PopulateRereviewCombo();

        if (_snapshot != null)
        {
            lblArticleCode.Text = _snapshot.ArticleCode ?? $"#{_snapshot.ArticleId}";
            lblArticleStatus.Text = TranslateStatus(_snapshot.ArticleStatus);
            lblStageBadge.Text = StageBadgeText(_snapshot);
            lblRoleNotice.Text = _snapshot.WorkRole == "EIC"
                ? (isEn ? "Role: Editor-in-Chief" : "Vai trò: Tổng biên tập")
                : (isEn ? "Role: Editor" : "Vai trò: Biên tập viên");

            UpdateStageBadge(_snapshot.Stage, _snapshot.Stage == "Stale");
            RenderFilesGrid();
            RenderReviewsGrid();
            RenderHistoryGrid();
            UpdateControlPermissions();
        }
    }

    private static string TranslateStatus(string? status)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return status switch
        {
            "Đang phản biện" => isEn ? "Under Review" : "Đang phản biện",
            "Chờ quyết định" => isEn ? "Awaiting Decision" : "Chờ quyết định",
            "Chờ chỉnh sửa" => isEn ? "Revision Requested" : "Chờ chỉnh sửa",
            "Đã chấp nhận" => isEn ? "Accepted" : "Đã chấp nhận",
            "Từ chối" => isEn ? "Rejected" : "Từ chối",
            _ => status ?? "—"
        };
    }

    // The proposal keeps the "additional review" state until the editor resubmits it; once the extra report is in,
    // the badge names the next step instead of still waiting for a reviewer.
    private static string StageBadgeText(InitialReviewDecisionSnapshot snapshot) =>
        snapshot.Stage == "AdditionalReviewRequired" && snapshot.Evidence.SourceReviews.Count >= 3
            ? (LanguageService.CurrentLanguage == "en" ? "Supplemental report received; update the proposal" : "Đã có phiếu bổ sung, cần lập lại tờ trình")
            : TranslateStage(snapshot.Stage);

    private static string TranslateStage(string? stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return stage switch
        {
            "Editing" => isEn ? "Editing Draft" : "Đang lập tờ trình",
            "AdditionalReviewRequired" => isEn ? "Supplemental review required" : "Chờ phản biện bổ sung",
            "PendingEic" => isEn ? "Pending Editor-in-Chief" : "Chờ Tổng biên tập quyết định",
            "Returned" => isEn ? "Returned to Editor" : "Đã trả Biên tập viên bổ sung",
            "Accepted" => isEn ? "Accepted" : "Đã chấp nhận",
            "Rejected" => isEn ? "Rejected" : "Đã từ chối",
            "RevisionRequested" => isEn ? "Revision Requested" : "Yêu cầu sửa bản thảo",
            "Stale" => isEn ? "Dossier has changed" : "Hồ sơ đã thay đổi sau khi gửi duyệt",
            _ => stage ?? "—"
        };
    }

    private static string TranslateRecommendation(string? code)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return code switch
        {
            "RequireAdditionalReview" => isEn ? "Require supplemental review" : "Yêu cầu phản biện bổ sung",
            "Accept" => isEn ? "Accept Manuscript" : "Chấp nhận đăng bài",
            "Reject" => isEn ? "Reject Manuscript" : "Từ chối đăng",
            "RequestRevision" => isEn ? "Request Revision" : "Yêu cầu sửa bản thảo",
            "MinorRevision" => isEn ? "Minor Revision" : "Chỉnh sửa nhỏ",
            "MajorRevision" => isEn ? "Major Revision" : "Chỉnh sửa lớn",
            "SeekGuidance" => isEn ? "Seek Editor-in-Chief Guidance" : "Xin ý kiến chỉ đạo Tổng biên tập",
            _ => code ?? "—"
        };
    }

    private static string TranslateDecision(string? code)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return code switch
        {
            "ReturnToEditor" => isEn ? "Return to Editor" : "Yêu cầu bổ sung",
            "RequireAdditionalReview" => isEn ? "Require supplemental review" : "Yêu cầu phản biện bổ sung",
            "Accept" => isEn ? "Accept Manuscript" : "Chấp nhận đăng bài",
            "Reject" => isEn ? "Reject Manuscript" : "Từ chối đăng",
            "RequestRevision" => isEn ? "Request Author Revision" : "Yêu cầu sửa bản thảo",
            _ => code ?? "—"
        };
    }

    private void UpdateStageBadge(string? stage, bool stale)
    {
        if (stale)
        {
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            return;
        }

        switch (stage)
        {
            case "PendingEic":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Accepted":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Rejected":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "RevisionRequested":
            case "Returned":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            default:
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
        }
    }

    #endregion
}
