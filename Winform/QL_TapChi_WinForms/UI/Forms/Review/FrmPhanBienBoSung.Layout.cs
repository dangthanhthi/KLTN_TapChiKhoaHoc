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

partial class FrmPhanBienBoSung
{
    private sealed record CandidateItem(int ReviewerId, string DisplayText, bool CanSelect, string? UnavailableReason)
    {
        public override string ToString() => DisplayText;
    }

    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(940, 640);

        UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
        dgvFiles.RowTemplate.MinimumHeight = 30;
        dgvFiles.RowTemplate.Height = 38;
        dgvFiles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvSourceReviews, enableContentSizing: false);
        dgvSourceReviews.RowTemplate.MinimumHeight = 30;
        dgvSourceReviews.RowTemplate.Height = 38;
        dgvSourceReviews.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistory, enableContentSizing: false);
        dgvHistory.RowTemplate.MinimumHeight = 30;
        dgvHistory.RowTemplate.Height = 38;
        dgvHistory.ColumnHeadersHeight = 34;

        dtpResponseDue.MinDate = DateTimePicker.MinimumDateTime;
        dtpResponseDue.MaxDate = TimeZoneHelper.VietnamToday.AddDays(180);
        dtpResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);

        dtpCompletionDue.MinDate = dtpResponseDue.Value.Date.AddDays(3);
        dtpCompletionDue.MaxDate = TimeZoneHelper.VietnamToday.AddDays(365);
        dtpCompletionDue.Value = dtpResponseDue.Value.Date.AddDays(21);

        ConfigureResponsiveLayout();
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

    #region Candidate Combo & Filter

    private void PopulateCandidateCombo(IReadOnlyList<SupplementalReviewCandidate>? candidates, bool preserveSelection)
    {
        _isBindingCandidates = true;
        try
        {
            int currentId = preserveSelection ? GetSelectedReviewerId() : 0;
            bool isEn = LanguageService.CurrentLanguage == "en";
            string query = txtSearchCandidate.Text?.Trim() ?? string.Empty;

            cboCandidate.Items.Clear();
            cboCandidate.IntegralHeight = false;
            cboCandidate.MaxDropDownItems = 8;
            cboCandidate.DropDownHeight = EditorialDialogLayout.Px(this, 240);
            cboCandidate.Items.Add(new CandidateItem(0, isEn ? "— Select a supplemental reviewer —" : "— Chọn một chuyên gia phản biện bổ sung —", true, null));

            if (candidates != null)
            {
                foreach (var c in candidates)
                {
                    // Ẩn các chuyên gia khác chuyên ngành hoặc không đủ điều kiện (giống màn chuẩn bị 4 phản biện),
                    // chỉ giữ lại nếu chuyên gia đó đã được chọn trước đó (currentId).
                    if (!c.CanSelect && c.ReviewerId != currentId) continue;

                    bool match = string.IsNullOrEmpty(query)
                        || (c.Name != null && c.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (c.Fields != null && c.Fields.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (c.Affiliation != null && c.Affiliation.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (c.ReviewerId == currentId);

                    if (!match) continue;

                    string statusTag = !c.CanSelect
                        ? (isEn ? $" [Locked: {c.UnavailableReason ?? "Unavailable"}]" : $" [Khóa: {c.UnavailableReason ?? "Chưa thể chọn"}]")
                        : string.Empty;

                    string text = $"{c.Name} (ID: {c.ReviewerId}){statusTag}";
                    cboCandidate.Items.Add(new CandidateItem(c.ReviewerId, text, c.CanSelect, c.UnavailableReason));
                }
            }

            if (currentId > 0)
            {
                SetSelectedReviewerId(currentId);
            }
            else
            {
                cboCandidate.SelectedIndex = 0;
            }

            UpdateCandidateSubInfo();
        }
        finally
        {
            _isBindingCandidates = false;
        }
    }

    private int GetSelectedReviewerId()
    {
        if (cboCandidate.SelectedItem is CandidateItem item)
        {
            return item.ReviewerId;
        }
        return 0;
    }

    private void SetSelectedReviewerId(int reviewerId)
    {
        for (int i = 0; i < cboCandidate.Items.Count; i++)
        {
            if (cboCandidate.Items[i] is CandidateItem item && item.ReviewerId == reviewerId)
            {
                cboCandidate.SelectedIndex = i;
                UpdateCandidateSubInfo();
                return;
            }
        }
        cboCandidate.SelectedIndex = cboCandidate.Items.Count > 0 ? 0 : -1;
        UpdateCandidateSubInfo();
    }

    private void FilterCandidates()
    {
        if (_snapshot == null) return;
        PopulateCandidateCombo(_snapshot.Candidates, preserveSelection: true);
    }

    private void UpdateCandidateSubInfo()
    {
        int id = GetSelectedReviewerId();
        if (id <= 0 || _snapshot?.Candidates == null)
        {
            lblCandidateInfo.Text = "—";
            return;
        }

        var candidate = _snapshot.Candidates.FirstOrDefault(c => c.ReviewerId == id);
        if (candidate == null)
        {
            lblCandidateInfo.Text = "—";
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        var parts = new System.Collections.Generic.List<string>();

        if (!string.IsNullOrWhiteSpace(candidate.Affiliation))
            parts.Add(isEn ? $"Affiliation: {candidate.Affiliation}" : $"Đơn vị: {candidate.Affiliation}");

        if (!string.IsNullOrWhiteSpace(candidate.Fields))
            parts.Add(isEn ? $"Fields: {candidate.Fields}" : $"Chuyên môn: {candidate.Fields}");

        parts.Add(isEn ? $"Workload: {candidate.ActiveWorkload}" : $"Đang phụ trách: {candidate.ActiveWorkload} bài");

        if (!candidate.CanSelect && !string.IsNullOrWhiteSpace(candidate.UnavailableReason))
        {
            parts.Add(isEn ? $"Reason: {candidate.UnavailableReason}" : $"Lý do: {candidate.UnavailableReason}");
        }

        lblCandidateInfo.Text = string.Join(" · ", parts);
        lblCandidateInfo.ForeColor = candidate.CanSelect
            ? Color.FromArgb(71, 85, 105)
            : Color.FromArgb(220, 38, 38);
    }

    #endregion

    #region Counters

    private void UpdateReasonCounter()
    {
        int length = txtReason.Text?.Length ?? 0;
        lblReasonCounter.Text = $"{length} / 2000";
        lblReasonCounter.ForeColor = length is < 10 or > 2000
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(100, 116, 139);
    }

    private void UpdateScopeCounter()
    {
        int length = txtScope.Text?.Length ?? 0;
        lblScopeCounter.Text = $"{length} / 4000";
        lblScopeCounter.ForeColor = length is < 10 or > 4000
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(100, 116, 139);
    }

    private void UpdateDecisionReasonCounter()
    {
        int length = txtDecisionReason.Text?.Length ?? 0;
        lblDecisionReasonCounter.Text = $"{length} / 4000";
        lblDecisionReasonCounter.ForeColor = length is < 10 or > 4000
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(100, 116, 139);
    }

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Supplemental Review - HUIT Journal of Science and Technology"
            : "Phản biện bổ sung - Tạp chí Khoa học và Công nghệ HUIT";

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        tabSource.Text = isEn ? "Dossier and Reviews" : "Hồ sơ và phiếu phản biện";
        tabPlan.Text = isEn ? "Supplemental Plan" : "Kế hoạch bổ sung";
        tabHistory.Text = isEn ? "History" : "Lịch sử";

        lblFilesHeader.Text = isEn
            ? "Review Dossier Files (Anonymous Manuscript and Anonymous Response):"
            : "Bản thảo và giải trình dùng cho phản biện:";
        colFileName.HeaderText = isEn ? "File Name" : "Tên file";
        colFileKind.HeaderText = isEn ? "File Kind" : "Phân loại";
        colFileSize.HeaderText = isEn ? "Size" : "Kích thước";
        btnOpenFile.Text = isEn ? "Open File" : "Mở file";
        btnDownloadFile.Text = isEn ? "Download" : "Tải xuống";

        lblProposalSummaryHeader.Text = isEn
            ? "Source Proposal Synthesis Summary:"
            : "Tờ trình đối chiếu:";
        lblReviewsHeader.Text = isEn
            ? "Submitted Source Round Evaluations:"
            : "Phiếu nhận xét đã nhận:";
        colRevReviewer.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
        colRevDate.HeaderText = isEn ? "Evaluation Date" : "Ngày đánh giá";
        colRevRec.HeaderText = isEn ? "Recommendation" : "Kiến nghị";

        lblAuthorComments.Text = isEn
            ? "Comments to the author:"
            : "Nhận xét gửi tác giả:";
        lblConfidentialComments.Text = isEn
            ? "Private comments to the Editorial Board:"
            : "Nhận xét riêng gửi Ban biên tập:";

        lblStatusCardTitle.Text = isEn
            ? "Assignment Progress and Plan Status:"
            : "Tiến độ phản biện:";
        btnMonitor.Text = isEn ? "Review progress" : "Tiến độ phản biện";
        btnOpenSynthesis.Text = isEn ? "Open Dossier Synthesis" : "Mở hồ sơ tổng hợp";

        lblPlanReadOnlyTitle.Text = isEn
            ? "Saved Supplemental Review Plan Details:"
            : "Đề nghị đã lưu:";

        lblEditorCardTitle.Text = isEn
            ? "Editor Proposal (Supplemental Reviewer and Scope):"
            : "Đề nghị phản biện bổ sung:";
        lblCandidate.Text = isEn
            ? "Select one supplemental reviewer:"
            : "Chuyên gia phản biện:";
        NetCompatibility.SetSearchPlaceholder(txtSearchCandidate, isEn
            ? "Search reviewers by name, affiliation, fields..."
            : "Tìm nhanh chuyên gia theo tên, đơn vị, chuyên ngành...");
        lblResponseDue.Text = isEn
            ? "Invitation response deadline:"
            : "Hạn trả lời:";
        lblCompletionDue.Text = isEn
            ? "Review submission deadline:"
            : "Hạn nộp phiếu phản biện:";
        lblReasonHeader.Text = isEn
            ? "Editor Internal Reason (10–2000 chars):"
            : "Lý do đề nghị (10–2000 ký tự):";
        lblScopeHeader.Text = isEn
            ? "Evaluation Scope for Reviewer (10–4000 chars):"
            : "Nội dung yêu cầu phản biện (10–4000 ký tự):";

        lblEicCardTitle.Text = isEn ? "Editor-in-Chief Action:" : "Xử lý của Tổng biên tập:";
        lblDecisionReason.Text = isEn
            ? "Decision comments:"
            : "Ý kiến xử lý:";

        lblHistoryHeader.Text = isEn
            ? "Supplemental Review Proposal History:"
            : "Lịch sử xử lý:";
        colHistPlan.HeaderText = isEn ? "Version" : "Lần đề nghị";
        colHistEditor.HeaderText = isEn ? "Editor" : "Biên tập viên đề nghị";
        colHistProposedAt.HeaderText = isEn ? "Proposed Date" : "Ngày đề nghị";
        colHistState.HeaderText = isEn ? "State" : "Trạng thái";
        colHistEic.HeaderText = isEn ? "Editor-in-Chief Action" : "Tổng biên tập xử lý";
        colHistApprovedAt.HeaderText = isEn ? "Action Date" : "Ngày xử lý";
        lblHistoryDetailsTitle.Text = isEn ? "Selected Proposal Details:" : "Nội dung đề nghị:";

        btnCancel.Text = isEn ? "Cancel proposal" : "Hủy đề nghị";
        btnReturn.Text = isEn ? "Request dossier updates" : "Trả hồ sơ yêu cầu điều chỉnh";
        btnApprove.Text = isEn ? "Approve proposal" : "Duyệt đề nghị";
        btnInvite.Text = isEn ? "Send review invitation" : "Gửi lời mời phản biện";
        btnPropose.Text = isEn ? "Propose supplemental review" : "Trình đề xuất mời phản biện thứ 3";

        if (_snapshot != null)
        {
            lblArticleCode.Text = _snapshot.ArticleCode ?? $"#{_snapshot.ArticleId}";
            lblRoundBadge.Text = isEn
                ? $"Supplemental Review (Round {_snapshot.Round})"
                : $"Phản biện bổ sung (Vòng {_snapshot.Round})";
            lblStageBadge.Text = TranslateStage(_snapshot.Stage);
            lblRoleNotice.Text = _snapshot.WorkRole == "EIC"
                ? (isEn ? "Role: Editor-in-Chief" : "Vai trò: Tổng biên tập")
                : (isEn ? "Role: Editor" : "Vai trò: Biên tập viên");

            UpdateStageBadge(_snapshot.Stage, !_snapshot.EvidenceCurrent);
            PopulateCandidateCombo(_snapshot.Candidates, preserveSelection: true);
            RenderFilesGrid();
            RenderSourceReviewsGrid();
            RenderHistoryGrid();
            txtPlanReadOnly.Text = _snapshot.Plan == null ? (isEn ? "No saved request." : "Chưa có đề nghị đã lưu.") : FormatPlanReadOnly(_snapshot.Plan, isEn);
            txtAssignmentDetails.Text = FormatAssignmentDetails(_snapshot.Assignment, _snapshot.Plan, isEn);
            UpdateControlPermissions();
        }
        ArrangeResponsiveLayout();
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

    private static string TranslateStage(string? stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return stage switch
        {
            "Preparing" => isEn ? "Preparing Proposal" : "Đang lập đề nghị",
            "PendingEic" => isEn ? "Pending Editor-in-Chief Approval" : "Chờ duyệt đề nghị",
            "Returned" => isEn ? "Returned to Editor" : "Chờ bổ sung hồ sơ",
            "Approved" => isEn ? "Approved (Pending Invite)" : "Đã duyệt (Chờ gửi lời mời)",
            "Invited" => isEn ? "Invitation Sent" : "Đã gửi lời mời",
            "Reviewing" => isEn ? "Under Review" : "Đang phản biện",
            "Declined" => EditorialUiText.ReviewStatus("Từ chối phản biện",isEn),
            "Completed" => isEn ? "Review Completed" : "Hoàn tất phản biện",
            "Cancelled" => isEn ? "Request Cancelled" : "Đã hủy đề nghị",
            "Stale" => isEn ? "Dossier has changed" : "Hồ sơ đã đổi",
            _ => stage ?? "—"
        };
    }

    private static string TranslateRecommendation(string? code)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return code switch
        {
            "Accept" => isEn ? "Accept Manuscript" : "Chấp nhận đăng bài",
            "Reject" => isEn ? "Reject Manuscript" : "Từ chối đăng",
            "RequestRevision" => isEn ? "Request Revision" : "Yêu cầu sửa bản thảo",
            "MinorRevision" => isEn ? "Minor Revision" : "Chỉnh sửa nhỏ",
            "MajorRevision" => isEn ? "Major Revision" : "Chỉnh sửa lớn",
            "SeekGuidance" => isEn ? "Seek Guidance" : "Xin ý kiến chỉ đạo",
            _ => code ?? "—"
        };
    }

    private static string TranslateAssignmentStatus(string? status)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return status switch
        {
            "Chờ phản hồi" => isEn ? "Awaiting Response" : "Chờ phản hồi",
            "Đồng ý phản biện" => isEn ? "Agreed to Review" : "Đồng ý phản biện",
            "Đang đánh giá" => isEn ? "Review in Progress" : "Đang đánh giá",
            "Từ chối phản biện" => EditorialUiText.ReviewStatus(status,isEn),
            "Đã đánh giá" => isEn ? "Evaluation Submitted" : "Đã đánh giá",
            "Đã hủy" => isEn ? "Cancelled" : "Đã hủy",
            _ => status ?? "—"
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
            case "Approved":
            case "Completed":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Invited":
            case "Reviewing":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Returned":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Declined":
            case "Cancelled":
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
