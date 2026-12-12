using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanCongTaiPhanBien
{
    private sealed record CandidateItem(int ReviewerId, string DisplayText, bool CanSelect, string? UnavailableReason)
    {
        public override string ToString() => DisplayText;
    }

    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        // Grid styling
        UITheme.ApplyModernGridStyle(dgvAssignments, enableContentSizing: false);
        dgvAssignments.RowTemplate.Height = EditorialDialogLayout.Px(this, 38);
        dgvAssignments.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 36);
        dgvAssignments.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 38);
        IntakeGridColumnLayout.Configure(dgvAssignments, colAsgReviewer.Name, 220,
            (colAsgRole.Name, 110), (colAsgStatus.Name, 175), (colAsgResponseDue.Name, 125), (colAsgCompletionDue.Name, 125));
        dgvAssignments.Height = EditorialDialogLayout.Px(this, 265);
        txtReason.MaxLength = 2000;
        _editorReasonView.Height = EditorialDialogLayout.Px(this, 90);

        // Watch for responsive resizing
        EditorialDialogLayout.Watch(this, HandleFormResize, 1020, 740,
            lblArticleTitle, lblRecoveryNotice, lblOutcomeMessage, lblErrorMessage,
            lblNoticeBannerText, lblReturnBannerText);

        HandleFormResize();
    }

    private void HandleFormResize()
    {
        pnlInstructionsHeader.AutoSize = pnlReasonHeader.AutoSize = false;
        pnlInstructionsHeader.Height = lblInstructionsTitle.PreferredHeight + EditorialDialogLayout.Px(this, 6);
        pnlReasonHeader.Height = Math.Max(lblReasonTitle.PreferredHeight, lblReasonCounter.PreferredHeight) + EditorialDialogLayout.Px(this, 6);
        if (pnlHeader.Width > 280)
        {
            int width = pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal;
            lblArticleTitle.MaximumSize = Size.Empty;

        }

        foreach (var label in new[] { lblRecoveryNotice, lblOutcomeMessage, lblErrorMessage, lblNoticeBannerText, lblReturnBannerText })
        {
            if (label.Parent != null)
            {
                int subtract = (label == lblRecoveryNotice && btnRetry.Visible) ? btnRetry.Width + 24 : 0;
                label.MaximumSize = new Size(Math.Max(100, label.Parent.ClientSize.Width - label.Parent.Padding.Horizontal - subtract), 0);
            }
        }
    }

    #endregion

    #region Candidate Comboboxes Helpers

    private void PopulateCandidateComboboxes(IReadOnlyList<RereviewAssignmentCandidate>? candidates, bool preserveSelection)
    {
        _isBindingCandidates = true;
        try
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string emptyOptional = isEn ? "(None)" : "(Không chọn)";
            string emptyRequired = isEn ? "(Select reviewer)" : "(Chọn chuyên gia)";
            string query = txtSearchCandidate.Text.Trim();

            int r1 = preserveSelection ? GetSelectedReviewerId(cboReviewer1) : 0;
            int r2 = preserveSelection ? GetSelectedReviewerId(cboReviewer2) : 0;
            int r3 = preserveSelection ? GetSelectedReviewerId(cboReviewer3) : 0;
            int r4 = preserveSelection ? GetSelectedReviewerId(cboReviewer4) : 0;

            PopulateSingleCandidateCombo(cboReviewer1, candidates, r1, emptyRequired, query, isEn);
            PopulateSingleCandidateCombo(cboReviewer2, candidates, r2, emptyRequired, query, isEn);
            PopulateSingleCandidateCombo(cboReviewer3, candidates, r3, emptyOptional, query, isEn);
            PopulateSingleCandidateCombo(cboReviewer4, candidates, r4, emptyOptional, query, isEn);

            UpdateAllReviewerSubInfo();
        }
        finally
        {
            _isBindingCandidates = false;
        }
    }

    private static void PopulateSingleCandidateCombo(ComboBox cbo, IReadOnlyList<RereviewAssignmentCandidate>? candidates,
        int savedId, string emptyText, string searchQuery, bool isEn)
    {
        cbo.Items.Clear();
        cbo.Items.Add(new CandidateItem(0, emptyText, true, null));

        if (candidates != null)
        {
            foreach (var c in candidates)
            {
                bool match = string.IsNullOrEmpty(searchQuery)
                    || (c.Name != null && c.Name.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (c.Fields != null && c.Fields.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (c.Affiliation != null && c.Affiliation.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (c.ReviewerId == savedId);

                if (!match) continue;

                string badge = "";
                string workload = isEn ? $" ({c.ActiveWorkload} active articles)" : $" (đang phụ trách {c.ActiveWorkload} bài)";
                string unavail = (!c.CanSelect && !string.IsNullOrWhiteSpace(c.UnavailableReason)) ? $" - {c.UnavailableReason}" : "";

                cbo.Items.Add(new CandidateItem(c.ReviewerId, $"{c.Name}{badge}{workload}{unavail}", c.CanSelect, c.UnavailableReason));
            }
        }

        int targetIndex = 0;
        if (savedId > 0)
        {
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                if (cbo.Items[i] is CandidateItem item && item.ReviewerId == savedId)
                {
                    targetIndex = i;
                    break;
                }
            }
        }
        cbo.SelectedIndex = targetIndex;
        if (savedId > 0 && targetIndex == 0)
        {
            cbo.Items.Add(new CandidateItem(savedId, $"#{savedId} — " + (isEn ? "No longer eligible" : "Không còn đủ điều kiện"), false, null));
            cbo.SelectedIndex = cbo.Items.Count - 1;
        }
    }

    private static int GetSelectedReviewerId(ComboBox cbo)
    {
        if (cbo.SelectedItem is CandidateItem item && item.ReviewerId > 0)
        {
            return item.ReviewerId;
        }
        return 0;
    }

    private void SetSelectedReviewerId(ComboBox cbo, int id)
    {
        for (int i = 0; i < cbo.Items.Count; i++)
        {
            if (cbo.Items[i] is CandidateItem item && item.ReviewerId == id)
            {
                cbo.SelectedIndex = i;
                return;
            }
        }
        if (id > 0)
        {
            string name = _snapshot?.Assignments.FirstOrDefault(a => a.ReviewerId == id)?.Name ?? $"Chuyên gia #{id}";
            cbo.Items.Add(new CandidateItem(id, name, false, "Không còn trong danh sách đủ điều kiện."));
            cbo.SelectedIndex = cbo.Items.Count - 1;
        }
        else cbo.SelectedIndex = 0;
    }

    private void UpdateAllReviewerSubInfo()
    {
        UpdateReviewerSubInfo(cboReviewer1, lblReviewerInfo1);
        UpdateReviewerSubInfo(cboReviewer2, lblReviewerInfo2);
        UpdateReviewerSubInfo(cboReviewer3, lblReviewerInfo3);
        UpdateReviewerSubInfo(cboReviewer4, lblReviewerInfo4);
    }

    private void UpdateReviewerSubInfo(ComboBox cbo, Label lbl)
    {
        int id = GetSelectedReviewerId(cbo);
        if (id <= 0 || _snapshot?.Candidates == null)
        {
            lbl.Text = string.Empty;
            return;
        }

        var candidate = _snapshot.Candidates.FirstOrDefault(c => c.ReviewerId == id);
        if (candidate == null)
        {
            lbl.Text = string.Empty;
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        var parts = new List<string>();

        if (candidate.PreviousReviewer)
        {
            parts.Add(isEn ? "Reviewed the previous round" : "Đã phản biện vòng trước");
        }
        if (!string.IsNullOrWhiteSpace(candidate.Affiliation))
        {
            parts.Add(candidate.Affiliation);
        }
        if (!string.IsNullOrWhiteSpace(candidate.Fields))
        {
            parts.Add(candidate.Fields);
        }


        lbl.Text = string.Join(" · ", parts);
    }

    private bool CheckDuplicateReviewers(bool silent)
    {
        int r1 = GetSelectedReviewerId(cboReviewer1);
        int r2 = GetSelectedReviewerId(cboReviewer2);
        int r3 = GetSelectedReviewerId(cboReviewer3);
        int r4 = GetSelectedReviewerId(cboReviewer4);

        bool isEn = LanguageService.CurrentLanguage == "en";

        // Check rule: "Không để dự phòng thứ hai khi bỏ trống dự phòng thứ nhất."
        if (r3 <= 0 && r4 > 0)
        {
            if (!silent)
            {
                SetError(isEn
                    ? "Cannot assign Alternate Reviewer 2 when Alternate Reviewer 1 is empty."
                    : "Không thể chọn dự phòng thứ hai khi bỏ trống dự phòng thứ nhất.");
            }
            return true;
        }

        var list = new List<int> { r1, r2, r3, r4 }.Where(id => id > 0).ToList();
        var duplicates = list.GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();

        if (duplicates.Any())
        {
            if (!silent)
            {
                int dupId = duplicates.First();
                string name = _snapshot?.Candidates?.FirstOrDefault(c => c.ReviewerId == dupId)?.Name ?? $"ID {dupId}";
                SetError(isEn
                    ? $"Reviewer '{name}' is selected in multiple positions. Each reviewer can only be assigned once."
                    : $"Chuyên gia '{name}' bị trùng ở nhiều vị trí. Mỗi chuyên gia chỉ được chọn một lần.");
            }
            return true;
        }

        if (!silent && pnlErrorBanner.Visible && lblErrorMessage.Text.Contains("trùng"))
        {
            SetError(null);
        }
        return false;
    }

    #endregion

    #region Assignments Grid Rendering

    private void RenderAssignmentsGrid()
    {
        dgvAssignments.Rows.Clear();
        if (_snapshot?.Assignments == null || _snapshot.Assignments.Count == 0)
        {
            pnlAssignmentsCard.Visible = false;
            return;
        }

        pnlAssignmentsCard.Visible = true;
        bool isEn = LanguageService.CurrentLanguage == "en";

        foreach (var asg in _snapshot.Assignments)
        {
            string roleText = asg.Priority switch
            {
                1 or 2 => isEn ? "Primary" : "Mời trước",
                3 or 4 => isEn ? "Alternate" : "Dự phòng",
                _ => isEn ? "Reviewer" : "Chuyên gia"
            };

            string statusText = LanguageService.TranslateStatus(asg.Status);
            string responseDue = asg.ResponseDue.HasValue ? asg.ResponseDue.Value.ToVietnamTime().ToString("dd/MM/yyyy") : "—";
            string completionDue = asg.CompletionDue.HasValue ? asg.CompletionDue.Value.ToVietnamTime().ToString("dd/MM/yyyy") : "—";

            dgvAssignments.Rows.Add(asg.Name, roleText, statusText, responseDue, completionDue);
        }
    }

    #endregion

    #region Stage Badge & Notices

    private void UpdateStageBadge()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null)
        {
            lblStageBadge.Text = isEn ? "Not loaded" : "Chưa tải";
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            pnlNoticeBanner.Visible = false;
            pnlReturnBanner.Visible = false;
            return;
        }

        // Return banner
        if (_snapshot.Stage == "Returned" && _snapshot.Plan != null && !string.IsNullOrWhiteSpace(_snapshot.Plan.ReturnReason))
        {
            pnlReturnBanner.Visible = true;
            lblReturnBannerText.Text = isEn
                ? $"Editor-in-Chief Return Reason: {_snapshot.Plan.ReturnReason}"
                : $"Lý do Tổng biên tập trả lại danh sách: {_snapshot.Plan.ReturnReason}";
        }
        else
        {
            pnlReturnBanner.Visible = false;
        }

        switch (_snapshot.Stage)
        {
            case "PendingEic":
                lblStageBadge.Text = isEn ? "Pending Editor-in-Chief Approval" : "Chờ Tổng biên tập duyệt danh sách";
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                pnlNoticeBanner.BackColor = System.Drawing.Color.White;
                lblNoticeBannerText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                lblNoticeBannerText.Text = isEn
                    ? "No review invitations have been sent yet."
                    : "Chưa gửi lời mời phản biện.";
                pnlNoticeBanner.Visible = true;
                break;

            case "Approved":
                bool isSourceReviewersOnly = _snapshot.Plan?.ApprovedBy == null;
                if (isSourceReviewersOnly)
                {
                    lblStageBadge.Text = isEn ? "Source Reviewers List Saved" : "Đã lưu danh sách phản biện";
                    lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                    lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                    pnlNoticeBanner.BackColor = System.Drawing.Color.White;
                    lblNoticeBannerText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                    lblNoticeBannerText.Text = string.Empty;
                    pnlNoticeBanner.Visible = false;
                }
                else
                {
                    lblStageBadge.Text = isEn ? "Roster Approved by Editor-in-Chief" : "Tổng biên tập đã duyệt danh sách";
                    lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                    lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                    pnlNoticeBanner.BackColor = System.Drawing.Color.White;
                    lblNoticeBannerText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                    lblNoticeBannerText.Text = string.Empty;
                    pnlNoticeBanner.Visible = false;
                }
                break;

            case "Returned":
                lblStageBadge.Text = isEn ? "Roster Returned by Editor-in-Chief" : "Tổng biên tập yêu cầu điều chỉnh danh sách";
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                pnlNoticeBanner.Visible = false;
                break;

            case "Invited":
                lblStageBadge.Text = isEn ? "Assignments and Invitations Created" : "Đã tạo phân công và lời mời";
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                pnlNoticeBanner.BackColor = Color.FromArgb(240, 249, 255);
                lblNoticeBannerText.ForeColor = Color.FromArgb(3, 105, 161);
                lblNoticeBannerText.Text = isEn
                    ? "Assignments and invitation requests have been created. Email delivery is pending."
                    : "Đã tạo phân công và yêu cầu gửi lời mời. Chưa xác nhận email đã gửi.";
                pnlNoticeBanner.Visible = true;
                break;

            case "Blocked":
                lblStageBadge.Text = isEn ? "Preparation Blocked" : "Chưa thể chuẩn bị danh sách";
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                if (!string.IsNullOrWhiteSpace(_snapshot.Access.BlockReason))
                {
                    pnlNoticeBanner.BackColor = Color.FromArgb(254, 242, 242);
                    lblNoticeBannerText.ForeColor = Color.FromArgb(185, 28, 28);
                    lblNoticeBannerText.Text = $"{_snapshot.Access.BlockReason}";
                    pnlNoticeBanner.Visible = true;
                }
                else
                {
                    pnlNoticeBanner.Visible = false;
                }
                break;

            default: // Preparing
                lblStageBadge.Text = isEn ? "Preparing Reviewer Roster" : "Đang chuẩn bị danh sách";
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                pnlNoticeBanner.Visible = false;
                break;
        }
    }

    #endregion

    #region Localization

    private void UpdateEditorReason()
    {
        _editorReasonView.Visible = _snapshot?.WorkRole == "EIC" && _snapshot.Plan != null;
        _editorReasonView.Text = _snapshot?.Plan == null ? "" : (LanguageService.CurrentLanguage == "en" ? "Editor's proposal reason:\r\n" : "Lý do Biên tập viên đề xuất:\r\n") + _snapshot.Plan.Reason;
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (!_hasCustomDesignerTitle) Text = isEn
            ? "Re-review Assignment · JST HUIT"
            : "Phân công tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        lblInstructionsTitle.Text = isEn ? "Re-review requirements:" : "Yêu cầu tái phản biện:";
        btnViewPackage.Text = isEn ? "View revision and response" : "Xem bản sửa và giải trình";

        lblAssignmentsTitle.Text = isEn ? "Assignments and Review Status" : "Danh sách phân công và trạng thái phản biện";
        lblAssignmentsSubtitle.Text = isEn
            ? "Assignments and review invitation requests created for reviewers"
            : "Đã tạo phân công và gửi yêu cầu lời mời cho chuyên gia";
        colAsgReviewer.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
        colAsgRole.HeaderText = isEn ? "Role" : "Vai trò";
        colAsgStatus.HeaderText = isEn ? "Status" : "Trạng thái";
        colAsgResponseDue.HeaderText = isEn ? "Response Due" : "Hạn trả lời";
        colAsgCompletionDue.HeaderText = isEn ? "Completion Due" : "Hạn nộp";
        btnMonitoring.Text = isEn ? "Review Monitoring" : "Theo dõi phản biện";

        lblRosterTitle.Text = isEn ? "Prepare Re-review Reviewer Roster" : "Lập danh sách chuyên gia tái phản biện";
        lblRosterSubtitle.Text = isEn
            ? "Prioritize source round reviewers. If new reviewers are selected, Editor-in-Chief approval is required."
            : "Ưu tiên người đã phản biện vòng trước. Chuyên gia mới cần Tổng biên tập duyệt.";

        lblSearchLabel.Text = isEn ? "Search Reviewers:" : "Tìm chuyên gia:";
        lblReviewer1.Text = isEn ? "Primary 1 *:" : "Chuyên gia phản biện 1 *:";
        lblReviewer2.Text = isEn ? "Primary 2 *:" : "Chuyên gia phản biện 2 *:";
        lblReviewer3.Text = isEn ? "Alternate 1:" : "Chuyên gia dự phòng 1:";
        lblReviewer4.Text = isEn ? "Alternate 2:" : "Chuyên gia dự phòng 2:";

        lblResponseDue.Text = isEn ? "Invitation Response Due:" : "Hạn trả lời:";
        lblCompletionDue.Text = isEn ? "Review Completion Due:" : "Hạn nộp phiếu đánh giá:";

        lblReasonTitle.Text = isEn ? "Proposal Reason / Justification:" : "Lý do đề xuất:";
        lblReasonSubtitle.Text = isEn
            ? "Required when selecting reviewers outside source round."
            : "Nhập lý do khi chọn người chưa phản biện vòng trước.";

        btnInvite.Text = isEn ? "Create Invitations" : "Tạo lời mời";
        btnApprove.Text = isEn ? "Approve Roster" : "Duyệt danh sách";
        btnReturn.Text = isEn ? "Return to Editor" : "Trả Biên tập viên kiểm tra lại";

        if (_snapshot != null)
        {
            lblRoundTransition.Text = AssignmentRoundCaption(_snapshot);

            bool isEic = _snapshot.WorkRole == "EIC";
            lblRoleNotice.Text = isEic
                ? (isEn ? "Editor-in-Chief (Approval Role)" : "Tổng biên tập: Duyệt danh sách")
                : (isEn ? "Editor" : "Biên tập viên");

            UpdateStageBadge();
            RenderAssignmentsGrid();
            PopulateCandidateComboboxes(_snapshot.Candidates, preserveSelection: true);
        }
        else
        {
            lblArticleCode.Text = "—";
            lblRoundTransition.Text = "—";
            lblRoleNotice.Text = string.Empty;
            lblArticleTitle.Text = isEn ? "No article loaded." : "Chưa tải bản thảo.";
        }

        UpdateControlPermissions();
        UpdateEditorReason();
    }

    #endregion
}
