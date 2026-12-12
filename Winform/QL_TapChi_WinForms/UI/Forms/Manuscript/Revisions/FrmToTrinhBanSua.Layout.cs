using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhBanSua
{
    private sealed record RecommendationItem(string Code, string Text)
    {
        public override string ToString() => Text;
    }

    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 580);


        UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
        dgvFiles.RowTemplate.Height = 32;
        dgvFiles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvSourceReviews, enableContentSizing: false);
        dgvSourceReviews.RowTemplate.Height = 32;
        dgvSourceReviews.ColumnHeadersHeight = 34;

        PopulateRecommendationCombo();
        RevisionProposalLayout.Files(dgvFiles, colFileName, colFileGroup, colFileKind, colFileSize);
        RevisionProposalLayout.Reviews(dgvSourceReviews, colRevName, colRevDate, colRevRec);
        HandleFormResize();
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
        FitReadableRevisionProposal();
    }

    #endregion

    #region Recommendation Combo Helpers

    private void PopulateRecommendationCombo()
    {
        string current = GetSelectedRecommendationCode();
        bool isEn = LanguageService.CurrentLanguage == "en";

        cboRecommendation.Items.Clear();
        cboRecommendation.Items.Add(new RecommendationItem("", isEn ? "— Select editor recommendation —" : "— Chọn đề xuất của Biên tập viên —"));
        cboRecommendation.Items.Add(new RecommendationItem("Accept", isEn ? "Accept Manuscript" : "Chấp nhận đăng bài"));
        cboRecommendation.Items.Add(new RecommendationItem("Reject", isEn ? "Reject Manuscript" : "Từ chối đăng"));
        cboRecommendation.Items.Add(new RecommendationItem("RequestRevision", isEn ? "Request Further Revision" : "Yêu cầu sửa bản thảo"));
        cboRecommendation.Items.Add(new RecommendationItem("RequireRereview", isEn ? "Require Re-review" : "Tổ chức tái phản biện"));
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

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        _supplementalEntry?.Refresh();
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Author Revision Editorial Proposal · JST HUIT"
            : "Lập tờ trình bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        lblEvidenceTitle.Text = isEn
            ? "Current revision dossier:"
            : "Tài liệu bản sửa hiện tại:";

        lblSummaryTitle.Text = isEn
            ? "Author response and rebuttal summary:"
            : "Tóm tắt giải trình của tác giả:";

        lblFilesTitle.Text = isEn
            ? "Revised manuscript and accompanying files:"
            : "File bản đã sửa và tài liệu đính kèm:";

        colFileName.HeaderText = isEn ? "File Name" : "Tên file";
        colFileGroup.HeaderText = isEn ? "Document type" : "Loại tài liệu";
        colFileKind.HeaderText = isEn ? "Kind" : "Loại file";
        colFileSize.HeaderText = isEn ? "Size" : "Dung lượng";

        btnOpenFile.Text = isEn ? "Open" : "Mở file";
        btnDownloadFile.Text = isEn ? "Download" : "Tải về";

        lblReviewsTitle.Text = isEn
            ? "Reviewer evaluation reports from source round:"
            : "Phiếu nhận xét làm căn cứ:";

        colRevName.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
        colRevDate.HeaderText = isEn ? "Date" : "Ngày nộp";
        colRevRec.HeaderText = isEn ? "Recommendation" : "Kiến nghị";

        btnViewReview.Text = isEn ? "View Detailed Comments" : "Xem nhận xét chi tiết";

        lblCheckTitle.Text = isEn
            ? "Latest revision check result:"
            : "Kết quả kiểm tra bản sửa gần nhất:";

        lblProposalCardTitle.Text = isEn
            ? "Proposal to Editor-in-Chief:"
            : "Nội dung tờ trình gửi Tổng biên tập:";

        lblRecommendationTitle.Text = isEn
            ? "Editor's Recommendation:"
            : "Đề xuất của Biên tập viên:";

        lblProposalSummaryTitle.Text = isEn
            ? "Proposal Summary and Synthesis:"
            : "Nội dung tổng hợp tờ trình:";

        txtProposalSummary.PlaceholderText = isEn
            ? "Enter synthesized proposal content, evaluation comparison, and recommendation basis..."
            : "Tóm tắt bản sửa, kết quả đối chiếu và lý do đề xuất...";

        btnSaveProposal.Text = isEn ? "Save Draft Proposal" : "Lưu nháp tờ trình";
        btnSubmit.Text = isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập";

        PopulateRecommendationCombo();
        UpdateSummaryCounter();

        if (_snapshot != null)
        {
            lblRevisionRound.Text = RevisionProposalRoundCaption(_snapshot);

            btnHistory.Text = isEn
                ? "View proposals"
                : "Xem tờ trình";
        }

        if (_snapshot != null) lblArticleStatus.Text = TranslateStatus(_snapshot.ArticleStatus);
        RenderFilesGrid();
        RenderSourceReviewsGrid();
        RenderLatestCheck();
        UpdateControlPermissions();
    }

    #endregion

    #region Evidence Grids & Latest Check

    private void RenderFilesGrid()
    {
        _isBindingFiles = true;
        try
        {
            dgvFiles.Rows.Clear();
            var files = _snapshot?.Intake?.Files;
            if (files == null || files.Count == 0)
            {
                _selectedFileId = null;
                UpdateFileButtons();
                return;
            }

            int selectedRowIndex = -1;
            foreach (var f in files)
            {
                int idx = dgvFiles.Rows.Add(
                    f.Name,
                    TranslateFileGroup(f.Group),
                    f.Kind,
                    FormatFileSize(f.Size)
                );

                var row = dgvFiles.Rows[idx];
                row.Tag = f;

                if (_selectedFileId.HasValue && f.FileId == _selectedFileId.Value)
                {
                    selectedRowIndex = idx;
                }
            }

            if (selectedRowIndex >= 0 && selectedRowIndex < dgvFiles.Rows.Count)
            {
                dgvFiles.ClearSelection();
                dgvFiles.Rows[selectedRowIndex].Selected = true;
                dgvFiles.CurrentCell = dgvFiles.Rows[selectedRowIndex].Cells[0];
            }
            else
            {
                _selectedFileId = null;dgvFiles.CurrentCell=null;dgvFiles.ClearSelection();
            }

            UpdateFileButtons();
        }
        finally
        {
            _isBindingFiles = false;
            FitReadableRevisionProposal();
        }
    }

    private void DgvFiles_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingFiles) return;

        if (dgvFiles.CurrentRow?.Tag is RevisionIntakeFile file)
        {
            _selectedFileId = file.FileId;
        }
        else
        {
            _selectedFileId = null;
        }

        UpdateFileButtons();
    }

    private void UpdateFileButtons()
    {
        bool canDownload = RevisionDecisionService.GetPermissions(_snapshot).CanDownloadFile && !_isBusy &&_recovery==RevisionDecisionRecovery.None&& _selectedFileId.HasValue;
        btnOpenFile.Enabled = canDownload;
        btnDownloadFile.Enabled = canDownload;
    }

    private void RenderSourceReviewsGrid()
    {
        int? selected=(dgvSourceReviews.CurrentRow?.Tag as RevisionSourceReview)?.EvaluationId;
        dgvSourceReviews.Rows.Clear();
        var reviews = _snapshot?.Intake?.SourceReviews;
        if (reviews == null || reviews.Count == 0)
        {
            btnViewReview.Enabled = false;
            return;
        }

        foreach (var r in reviews)
        {
            var local = r.EvaluatedAt.ToVietnamTime();
            int idx = dgvSourceReviews.Rows.Add(
                r.ReviewerName,
                r.EvaluatedAt==default?"—":local.ToString("dd/MM/yyyy"),
                r.Recommendation ?? "—"
            );
            dgvSourceReviews.Rows[idx].Tag = r;
        }

        var target=dgvSourceReviews.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>(r.Tag as RevisionSourceReview)?.EvaluationId==selected);
        if (selected.HasValue&&target!=null)
        {
            dgvSourceReviews.CurrentCell=target.Cells[0];target.Selected = true;
            btnViewReview.Enabled = !_isBusy;
        }
        else
        {
            dgvSourceReviews.CurrentCell=null;dgvSourceReviews.ClearSelection();btnViewReview.Enabled = false;
        }
    }

    private void RenderLatestCheck()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var checks = _snapshot?.Intake?.Checks;
        var subId = _snapshot?.Intake?.SubmissionId;

        var latestCheck = subId.HasValue
            ? checks?.Where(c => c.SubmissionId == subId.Value).OrderByDescending(c => c.AtUtc).FirstOrDefault()
            : null;

        if (latestCheck != null)
        {
            string date=latestCheck.AtUtc==default?"—":latestCheck.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm");
            lblCheckMeta.Text = isEn
                ? $"Checked by: {latestCheck.EditorName} ({date}) · Outcome: {TranslateCheckOutcome(latestCheck.Draft.Outcome)}"
                : $"Người đối chiếu: {latestCheck.EditorName} ({date}) · Kết luận: {TranslateCheckOutcome(latestCheck.Draft.Outcome)}";

            txtCheckFindings.Text = latestCheck.Draft.Findings;
        }
        else
        {
            lblCheckMeta.Text = isEn
                ? "No check result recorded for current submission"
                : "Chưa có kết quả đối chiếu cho lần nộp hiện tại";
            txtCheckFindings.Text = string.Empty;
        }
    }

    #endregion

    #region Permissions & State Handling

    private void UpdateControlPermissions()
    {
        _supplementalEntry?.Refresh();
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (_snapshot == null)
        {
            cboRecommendation.Enabled = false;
            txtProposalSummary.ReadOnly = true;
            btnSaveProposal.Enabled = false;
            btnSubmit.Enabled = false;
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
            btnViewReview.Enabled = false;
            btnHistory.Enabled = false;
            lblProposalStateBadge.Text = isEn ? "Status: No proposal" : "Trạng thái: Chưa có tờ trình";
            pnlPendingBanner.Visible = false;
            pnlReturnBanner.Visible = false;
            btnSaveProposal.Visible=btnSubmit.Visible=false;
            if(_supplementalButton!=null)_supplementalButton.Visible=false;
            FitReadableRevisionProposal();
            return;
        }

        var perms = RevisionDecisionService.GetPermissions(_snapshot);
        btnSaveProposal.Visible=perms.CanSaveProposal;btnSubmit.Visible=perms.CanSubmit;
        string state = _snapshot.Stage;

        // State Badge
        lblProposalStateBadge.Text = isEn
            ? $"Proposal Status: {TranslateProposalState(state)}"
            : $"Trạng thái tờ trình: {TranslateProposalState(state)}";

        // Pending EIC banner
        if (state == "PendingEic")
        {
            pnlPendingBanner.Visible = true;
            var local = _snapshot.Proposal!.AtUtc.UtcToVietnamTime();
            lblPendingNotice.Text = isEn
                ? $"Proposal submitted by {_snapshot.Proposal.EditorName} on {local:dd/MM/yyyy HH:mm} is pending Editor-in-Chief review. Content is read-only."
                : $"Tờ trình do {_snapshot.Proposal.EditorName} lập vào {local:dd/MM/yyyy HH:mm} đang chờ Tổng biên tập duyệt nên chưa thể sửa.";
        }
        else
        {
            pnlPendingBanner.Visible = false;
        }
        if (state != "PendingEic" && !string.IsNullOrWhiteSpace(perms.BlockReason))
        { pnlPendingBanner.Visible = true; lblPendingNotice.Text = perms.BlockReason; }

        // Returned banner
        if (state == "Returned")
        {
            pnlReturnBanner.Visible = true;
            string reason = _snapshot.Proposal?.Decision?.Draft?.InternalReason ?? "";
            lblReturnNotice.Text = isEn
                ? $"Proposal was returned by Editor-in-Chief for revision/supplementation.\r\nReason: {reason}"
                : $"Tờ trình đã bị Tổng biên tập trả lại để bổ sung/chỉnh sửa.\r\nChỉ đạo của Tổng biên tập: {reason}";
        }
        else
        {
            pnlReturnBanner.Visible = false;
        }

        // Editable condition
        bool canEdit = (state != "PendingEic") && perms.CanSaveProposal && !_isBusy && _recovery == RevisionDecisionRecovery.None;

        cboRecommendation.Enabled = canEdit;
        txtProposalSummary.ReadOnly = !canEdit;
        txtProposalSummary.BackColor = canEdit ? Color.White : Color.FromArgb(248, 250, 252);

        btnSaveProposal.Enabled = perms.CanSaveProposal && (state != "PendingEic") && !_isBusy && _recovery == RevisionDecisionRecovery.None;
        btnSubmit.Enabled = perms.CanSubmit && (state != "PendingEic") && !_isBusy && _recovery == RevisionDecisionRecovery.None;

        btnHistory.Enabled = !_isBusy &&perms.CanView&& _snapshot.History?.Count > 0;
        btnViewReview.Enabled = !_isBusy &&perms.CanView&& dgvSourceReviews.CurrentRow != null;

        UpdateFileButtons();
        FitReadableRevisionProposal();
    }

    private void UpdateSummaryCounter()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        int len = txtProposalSummary.Text.Length;
        lblSummaryCounter.Text = isEn
            ? $"{len} / 4000 characters (minimum 10)"
            : $"{len} / 4000 ký tự (tối thiểu 10 ký tự)";

        lblSummaryCounter.ForeColor = (len is >0 and <10 || len > 4000)
            ? Color.FromArgb(220, 38, 38)
            : UITheme.TextSecondary;
    }

    #endregion

    #region Formatting & Translations

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }

    private static string TranslateFileGroup(string group)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (group, isEn) switch
        {
            ("Clean", true) => "Clean Revision",
            ("Clean", false) => "Bản đã sửa",
            ("Response", true) => "Response Letter",
            ("Response", false) => "Bản giải trình",
            ("Tracked", true) => "Tracked Changes",
            ("Tracked", false) => "Bản có đánh dấu chỗ sửa",
            ("Previous", true) => "Previous File",
            ("Previous", false) => "Bản cũ",
            ("History", true) => "History",
            ("History", false) => "Lịch sử nộp",
            _ => group
        };
    }

    private static string TranslateProposalState(string state) => RevisionProposalLayout.State(state);

    private static string TranslateCheckOutcome(string outcome)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (outcome, isEn) switch
        {
            ("Complete", true) => "Complete / Fully Addressed",
            ("Complete", false) => "Đã đối chiếu đủ nội dung",
            ("NeedsSupplement", true) => "Needs Supplement",
            ("NeedsSupplement", false) => "Còn thiếu / Yêu cầu bổ sung",
            ("NeedsEicClarification", true) => "Needs Editor-in-Chief Clarification",
            ("NeedsEicClarification", false) => "Cần Tổng biên tập làm rõ",
            _ => outcome
        };
    }

    #endregion
}
