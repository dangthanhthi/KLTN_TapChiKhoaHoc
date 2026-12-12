using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmKiemTraBanSua
{
    private sealed record OutcomeItem(string Code, string Text)
    {
        public override string ToString() => Text;
    }

    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 620);

        // Grids
        UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
        dgvFiles.RowTemplate.Height = 34;
        dgvFiles.ColumnHeadersHeight = 36;
        dgvFiles.CellFormatting += DgvFiles_CellFormatting;

        UITheme.ApplyModernGridStyle(dgvSourceReviews, enableContentSizing: false);
        dgvSourceReviews.RowTemplate.Height = 32;
        dgvSourceReviews.ColumnHeadersHeight = 34;

        colFileName.Name = nameof(colFileName); colFileGroup.Name = nameof(colFileGroup);
        colFileRound.Name = nameof(colFileRound); colFileSize.Name = nameof(colFileSize);
        colFileKind.Visible = false; // The group already identifies the file's purpose.
        IntakeGridColumnLayout.Configure(dgvFiles, nameof(colFileName), 220,
            (nameof(colFileGroup), 140), (nameof(colFileRound), 65), (nameof(colFileSize), 105));
        colRevName.Name = nameof(colRevName); colRevDate.Name = nameof(colRevDate); colRevRecommendation.Name = nameof(colRevRecommendation);
        IntakeGridColumnLayout.Configure(dgvSourceReviews, nameof(colRevName), 200,
            (nameof(colRevDate), 125), (nameof(colRevRecommendation), 150));
        flpHeaderButtons.WrapContents = false;

        PopulateOutcomeCombo();
        EditorialDialogLayout.Watch(this, HandleFormResize, 1160, 740,
            lblArticleTitle, lblNextStep, lblMissingNotice, lblRecoveryNotice, lblErrorMessage, lblOutcomeMessage);
        HandleFormResize();
    }

    private void HandleFormResize()
    {
        pnlFooter.Height = new[] { btnViewHistory, btnSaveCheck }.Max(b => Math.Max(EditorialDialogLayout.Px(this, 48),
            TextRenderer.MeasureText("Ag", b.Font).Height + b.Padding.Vertical + EditorialDialogLayout.Px(this, 20)))
            + pnlFooter.Padding.Vertical + 4;
        if (pnlHeader.Width > 280)
        {
            int width = pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal;
            lblArticleTitle.MaximumSize = Size.Empty;
            flpHeaderButtons.AutoSize = false;
            flpHeaderButtons.Width = btnReload.GetPreferredSize(Size.Empty).Width + btnClose.GetPreferredSize(Size.Empty).Width
                + btnReload.Margin.Horizontal + btnClose.Margin.Horizontal;
            flpHeaderButtons.Height = Math.Max(btnReload.Height, btnClose.Height) + 4;
            int available = Math.Max(200, width - flpHeaderButtons.Width), used = 0, rowHeight = 0, total = 0;
            flpBadges.AutoSize = false;
            foreach (Control badge in flpBadges.Controls)
            {
                if (!badge.Visible) continue;
                int w = badge.GetPreferredSize(Size.Empty).Width + badge.Margin.Horizontal;
                int h = badge.GetPreferredSize(Size.Empty).Height + badge.Margin.Vertical;
                if (used > 0 && used + w > available) { total += rowHeight; used = 0; rowHeight = 0; }
                used += w; rowHeight = Math.Max(rowHeight, h);
            }
            pnlHeaderTop.Height = Math.Max(flpHeaderButtons.Height, total + rowHeight);
        }
        foreach (var label in new[] { lblNextStep, lblMissingNotice, lblErrorMessage, lblOutcomeMessage, lblRecoveryNotice })
            label.MaximumSize = new Size(Math.Max(100, label.Parent!.ClientSize.Width - label.Parent.Padding.Horizontal
                - (label == lblRecoveryNotice && btnRetry.Visible ? btnRetry.Width + 12 : 0)), 0);
        foreach (var label in new[] { lblPinnedClean, lblPinnedResponse, lblPinnedTracked, lblPinnedPrevious })
            label.MaximumSize = new Size(Math.Max(100, flpPinnedBadges.ClientSize.Width - 12), 0);
        foreach (var label in new[] { lblFilesHeader, lblSummaryHeader, lblSourceReviewsHeader, lblDecisionsHeader,
            lblCheckSectionTitle, lblFindingsTitle, lblPinnedTitle })
            label.MaximumSize = new Size(Math.Max(100, label.Parent!.ClientSize.Width - label.Parent.Padding.Horizontal), 0);
        foreach (var check in new[] { chkFilesChecked, chkResponseChecked, chkCommentsCompared })
        {
            check.AutoSize = false;
            int width = Math.Max(100, pnlCheckSection.ClientSize.Width - pnlCheckSection.Padding.Horizontal);
            check.Height = TextRenderer.MeasureText(check.Text, check.Font, new Size(width - 26, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + check.Padding.Vertical + 8;
        }
        FitReadableRevisionIntake();
    }

    #endregion

    #region Outcome Combo Helpers

    private void PopulateOutcomeCombo()
    {
        string currentCode = GetSelectedOutcomeCode();
        bool isEn = LanguageService.CurrentLanguage == "en";

        cboOutcome.Items.Clear();
        cboOutcome.Items.Add(new OutcomeItem("", isEn ? "— Select comparison outcome —" : "— Chọn kết luận đối chiếu —"));
        cboOutcome.Items.Add(new OutcomeItem("Complete", isEn ? "Fully addressed / Complete" : "Đã đối chiếu đủ nội dung"));
        cboOutcome.Items.Add(new OutcomeItem("NeedsSupplement", isEn ? "Needs revision / Supplement" : "Còn thiếu / Yêu cầu bổ sung"));
        cboOutcome.Items.Add(new OutcomeItem("NeedsEicClarification", isEn ? "Needs Editor-in-Chief clarification" : "Cần Tổng biên tập làm rõ"));

        SetSelectedOutcomeCode(currentCode);
    }

    private string GetSelectedOutcomeCode()
    {
        if (cboOutcome.SelectedItem is OutcomeItem item)
        {
            return item.Code;
        }
        return string.Empty;
    }

    private void SetSelectedOutcomeCode(string code)
    {
        for (int i = 0; i < cboOutcome.Items.Count; i++)
        {
            if (cboOutcome.Items[i] is OutcomeItem item && item.Code == code)
            {
                cboOutcome.SelectedIndex = i;
                return;
            }
        }
        cboOutcome.SelectedIndex = 0;
    }

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Author Revision Intake and Comparison · JST HUIT"
            : "Kiểm tra bản sửa của tác giả · Tạp chí Khoa học và Công nghệ HUIT";

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        lblFilesHeader.Text = isEn
            ? "Revision files and accompanying materials:"
            : "File bản đã sửa và tài liệu đính kèm:";

        btnFileFilterCurrent.Text = isEn ? "Current Revision Files" : "Bản sửa hiện tại";
        btnFileFilterAll.Text = isEn ? "All Files" : "Tất cả file";
        btnFileFilterHistory.Text = isEn ? "File History" : "Lịch sử file";

        colFileName.HeaderText = isEn ? "File Name" : "Tên file";
        colFileGroup.HeaderText = isEn ? "Document type" : "Loại tài liệu";
        colFileKind.HeaderText = isEn ? "Kind" : "Loại file";
        colFileRound.HeaderText = isEn ? "Round" : "Vòng";
        colFileSize.HeaderText = isEn ? "Size" : "Dung lượng";

        btnOpenFile.Text = isEn ? "Open File" : "Mở file";
        btnDownloadFile.Text = isEn ? "Download" : "Tải về máy";

        lblPinnedTitle.Text = isEn
            ? "Pinned files for this submission:"
            : "Các file của lần nộp này:";

        lblSummaryHeader.Text = isEn
            ? "Author response and revision summary:"
            : "Tóm tắt giải trình của tác giả:";

        lblSourceReviewsHeader.Text = isEn
            ? "Reviewer evaluation reports from source round:"
            : "Phiếu nhận xét làm căn cứ:";

        colRevName.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
        colRevDate.HeaderText = isEn ? "Date" : "Ngày nộp";
        colRevRecommendation.HeaderText = isEn ? "Recommendation" : "Kiến nghị";

        btnViewReview.Text = isEn ? "View Detailed Comments" : "Xem nhận xét chi tiết";

        lblDecisionsHeader.Text = isEn
            ? "Recorded revision instructions history:"
            : "Yêu cầu sửa đổi đã ghi nhận:";

        lblCheckSectionTitle.Text = isEn
            ? "Comparison Checklist and Verification Result:"
            : "Kết quả kiểm tra bản sửa:";

        chkFilesChecked.Text = isEn
            ? "Verified clean revised manuscript and accompanying files"
            : "Đã kiểm tra bản đã sửa và file đính kèm";

        chkResponseChecked.Text = isEn
            ? "Verified author rebuttal / revision response letter"
            : "Đã kiểm tra bản giải trình / tiếp thu ý kiến tác giả";

        chkCommentsCompared.Text = isEn
            ? "Compared reviewer comments against revised sections"
            : "Đã đối chiếu nhận xét chuyên gia với nội dung đã sửa";

        lblOutcomeTitle.Text = isEn ? "Comparison Outcome:" : "Kết quả kiểm tra:";
        lblFindingsTitle.Text = isEn
            ? "Detailed Findings and Comments:"
            : "Nhận xét khi kiểm tra:";

        txtFindings.PlaceholderText = isEn
            ? "Enter detailed verification findings regarding the revision..."
            : "Nhập nhận xét cụ thể về kết quả đối chiếu bản sửa...";

        btnSaveCheck.Text = isEn ? "Save Check Result" : "Lưu kết quả kiểm tra bản sửa";
        btnSaveAndOpenProposal.Text = isEn ? "Save and prepare proposal" : "Lưu và lập tờ trình";
        btnOpenProposal.Text = isEn ? "Prepare revision proposal" : "Lập tờ trình bản sửa";

        PopulateOutcomeCombo();
        UpdateFindingsCounter();

        if (_snapshot != null)
        {
            lblArticleStatus.Text = TranslateStatus(_snapshot.ArticleStatus);
            lblRevisionRound.Text=RevisionRoundCaption(_snapshot);

            if (_snapshot.ReceivedAt.HasValue)
            {
                var local = _snapshot.ReceivedAt.Value.ToVietnamTime();
                lblReceivedAt.Text = isEn ? $"Received: {local:dd/MM/yyyy HH:mm}" : $"Ngày nhận: {local:dd/MM/yyyy HH:mm}";
            }

            btnViewHistory.Text = isEn
                ? $"Revision Check History ({_snapshot.Checks?.Count ?? 0})"
                : $"Xem lịch sử kiểm tra ({_snapshot.Checks?.Count ?? 0})";

            if (!string.IsNullOrWhiteSpace(_snapshot.Access?.NextStepReason))
            {
                lblNextStep.Text = NextStepText(_snapshot.Access);
            }
        }

        RenderFilesGrid();
        RenderSourceReviewsGrid();
        RenderDecisions();
        UpdatePinnedFilesSummary();
        UpdateControlPermissions();
        HandleFormResize();
    }

    #endregion

    #region Files Grid & Filters

    private void SwitchFileFilter(string filter)
    {
        _activeFileFilter = filter;

        var buttons = new[]
        {
            (btnFileFilterCurrent, "Current"),
            (btnFileFilterAll, "All"),
            (btnFileFilterHistory, "History")
        };

        foreach (var (btn, f) in buttons)
        {
            bool isActive = f == filter;
            QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(btn, isActive);
            btn.BackColor = isActive ? Color.FromArgb(224, 242, 254) : Color.FromArgb(248, 250, 252);
            btn.ForeColor = isActive ? Color.FromArgb(3, 105, 161) : Color.FromArgb(51, 65, 85);
            btn.FlatAppearance.BorderColor = isActive ? Color.FromArgb(186, 230, 253) : Color.FromArgb(226, 232, 240);
            btn.Font = new Font("Segoe UI", 11F, isActive ? FontStyle.Bold : FontStyle.Regular);
        }

        RenderFilesGrid();
    }

    private void RenderFilesGrid()
    {
        _isBindingFiles = true;
        try
        {
            dgvFiles.Rows.Clear();
            if (_snapshot?.Files == null || _snapshot.Files.Count == 0)
            {
                _selectedFileId = null;
                UpdateFileButtons();
                return;
            }

            var files = _snapshot.Files.AsEnumerable();

            // Filter
            files = _activeFileFilter switch
            {
                "Current" => files.Where(f => f.Group is "Clean" or "Response" or "Tracked" or "Previous"),
                "History" => files.Where(f => f.Group == "History"),
                _ => files
            };

            // Sorting: Clean, Response, Tracked, Previous, then History
            files = files.OrderBy(f => GetGroupPriority(f.Group)).ThenByDescending(f => f.Round);

            int selectedRowIndex = -1;

            foreach (var f in files)
            {
                int rowIndex = dgvFiles.Rows.Add(
                    f.Name,
                    TranslateFileGroup(f.Group),
                    f.Kind,
                    f.Round.ToString(),
                    FormatFileSize(f.Size)
                );

                var row = dgvFiles.Rows[rowIndex];
                row.Tag = f;

                if (_selectedFileId.HasValue && f.FileId == _selectedFileId.Value)
                {
                    selectedRowIndex = rowIndex;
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
                dgvFiles.ClearSelection();dgvFiles.CurrentCell=null;
                _selectedFileId = null;
            }

            UpdateFileButtons();
        }
        finally
        {
            _isBindingFiles = false;
            FitReadableRevisionIntake();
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

    private void DgvFiles_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvFiles.Rows.Count) return;

        var row = dgvFiles.Rows[e.RowIndex];
        if (row.Tag is not RevisionIntakeFile file) return;

        if (e.ColumnIndex == colFileName.Index)
        {
            row.Cells[e.ColumnIndex].ToolTipText = file.Name;
        }

        if (e.ColumnIndex == colFileGroup.Index && e.CellStyle != null)
        {
            e.CellStyle.ForeColor=UITheme.TextPrimary;e.CellStyle.Font=dgvFiles.Font;
        }
    }

    private void UpdateFileButtons()
    {
        bool canDownload = RevisionIntakeService.GetPermissions(_snapshot).CanDownloadFile && !_isBusy && _recovery==RevisionIntakeRecovery.None&&_selectedFileId.HasValue;
        btnOpenFile.Enabled = canDownload;
        btnDownloadFile.Enabled = canDownload;
    }

    private static int GetGroupPriority(string group) => group switch
    {
        "Clean" => 1,
        "Response" => 2,
        "Tracked" => 3,
        "Previous" => 4,
        _ => 5
    };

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
            ("Response", true) => "Response / Rebuttal",
            ("Response", false) => "Bản giải trình",
            ("Tracked", true) => "Tracked Changes",
            ("Tracked", false) => "Bản có đánh dấu chỗ sửa",
            ("Previous", true) => "Previous File",
            ("Previous", false) => "Bản thảo cũ",
            ("History", true) => "History",
            ("History", false) => "Lịch sử nộp",
            _ => group
        };
    }

    #endregion

    #region Source Reviews & Decisions

    private void RenderSourceReviewsGrid()
    {
        int? selected=(dgvSourceReviews.CurrentRow?.Tag as RevisionSourceReview)?.EvaluationId;
        dgvSourceReviews.Rows.Clear();
        if (_snapshot?.SourceReviews == null || _snapshot.SourceReviews.Count == 0)
        {
            btnViewReview.Enabled = false;
            return;
        }

        foreach (var r in _snapshot.SourceReviews)
        {
            var local = r.EvaluatedAt.ToVietnamTime();
            int idx = dgvSourceReviews.Rows.Add(
                r.ReviewerName,
                r.EvaluatedAt==default?"—":local.ToString("dd/MM/yyyy"),
                r.Recommendation ?? "—"
            );
            dgvSourceReviews.Rows[idx].Tag = r;
        }

        var selectedRow=dgvSourceReviews.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>(r.Tag as RevisionSourceReview)?.EvaluationId==selected);
        if (selectedRow!=null)
        {
            dgvSourceReviews.CurrentCell=selectedRow.Cells[0];selectedRow.Selected=true;
            btnViewReview.Enabled = true;
        }
        else
        {
            dgvSourceReviews.ClearSelection();dgvSourceReviews.CurrentCell=null;
            btnViewReview.Enabled = false;
        }
    }

    private void RenderDecisions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot?.Decisions == null || _snapshot.Decisions.Count == 0)
        {
            txtDecisions.Text = isEn
                ? "(No recorded revision instructions)"
                : "(Không có yêu cầu chỉnh sửa nào được ghi nhận trước đó)";
            return;
        }

        var lines = _snapshot.Decisions
            .OrderByDescending(d => d.At)
            .Select(d =>
            {
                string actor = !string.IsNullOrWhiteSpace(d.ActorName) ? d.ActorName : "Ban biên tập";
                string inst = !string.IsNullOrWhiteSpace(d.Instructions) ? d.Instructions : "(Không có ghi chú thêm)";
                return $"• [{d.At.ToVietnamTime():dd/MM/yyyy HH:mm}] {actor} ({LanguageService.TranslateStatus(d.OldStatus)} → {LanguageService.TranslateStatus(d.NewStatus)}): {inst}";
            });

        txtDecisions.Text = string.Join(Environment.NewLine, lines);
    }

    private void UpdatePinnedFilesSummary()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null)
        {
            lblPinnedClean.Text = isEn ? "Clean: —" : "Bản sửa hoàn chỉnh: —";
            lblPinnedResponse.Text = isEn ? "Response: —" : "Bản giải trình: —";
            lblPinnedTracked.Text = isEn ? "Tracked: —" : "Bản đánh dấu thay đổi: —";
            lblPinnedPrevious.Text = isEn ? "Previous: —" : "Bản nộp trước đó: —";
            return;
        }

        var clean = _snapshot.Files.FirstOrDefault(f => f.FileId == _snapshot.CleanFileId);
        var resp = _snapshot.Files.FirstOrDefault(f => f.FileId == _snapshot.ResponseFileId);
        var track = _snapshot.Files.FirstOrDefault(f => f.FileId == _snapshot.TrackedFileId);
        var prev = _snapshot.Files.FirstOrDefault(f => f.FileId == _snapshot.PreviousFileId);

        lblPinnedClean.Text = clean != null
            ? (isEn ? $"Clean: {clean.Name}" : $"Bản đã sửa: {clean.Name}")
            : (isEn ? "Clean: (None)" : "Bản đã sửa: (Chưa có)");

        lblPinnedResponse.Text = resp != null
            ? (isEn ? $"Response: {resp.Name}" : $"Giải trình: {resp.Name}")
            : (isEn ? "Response: (None)" : "Giải trình: (Chưa có)");

        lblPinnedTracked.Text = track != null
            ? (isEn ? $"Tracked: {track.Name}" : $"Bản đánh dấu chỗ sửa: {track.Name}")
            : (isEn ? "Tracked: (None)" : "Bản đánh dấu chỗ sửa: (Không)");

        lblPinnedPrevious.Text = prev != null
            ? (isEn ? $"Previous: {prev.Name}" : $"Bản cũ: {prev.Name}")
            : (isEn ? "Previous: (None)" : "Bản cũ: (—)");
    }

    #endregion

    #region Permissions & Control States

    private void UpdateControlPermissions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        UpdateProposalContinuation();

        if (_snapshot == null)
        {
            SetInputSectionEnabled(false);
            btnSaveCheck.Enabled = false;
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
            btnViewReview.Enabled = false;
            btnViewHistory.Enabled = false;
            btnSaveCheck.Visible=false;
            FitReadableRevisionIntake();
            return;
        }

        var perms = RevisionIntakeService.GetPermissions(_snapshot);
        pnlNextStepBanner.Visible = !string.IsNullOrWhiteSpace(perms.NextStepReason) && perms.CanSaveCheck;
        if (pnlNextStepBanner.Visible) lblNextStep.Text = NextStepText(perms);
        bool canAct = perms.CanSaveCheck && !_isBusy && _recovery == RevisionIntakeRecovery.None;

        SetInputSectionEnabled(canAct);
        btnSaveCheck.Enabled = canAct;
        btnSaveCheck.Visible=perms.CanSaveCheck;

        btnViewHistory.Enabled = !_isBusy && _snapshot.Checks?.Count > 0;
        btnViewReview.Enabled = perms.CanView&&!_isBusy && dgvSourceReviews.CurrentRow != null;

        UpdateFileButtons();

        if (!perms.CanSaveCheck)
        {
            lblRoleNotice.Visible = true;
            lblRoleNotice.Text = isEn ? "Read-only mode" : "Chế độ chỉ xem";
        }
        else
        {
            lblRoleNotice.Visible = false;
        }
        FitReadableRevisionIntake();
    }

    private void SetInputSectionEnabled(bool enabled)
    {
        chkFilesChecked.Enabled = enabled;
        chkResponseChecked.Enabled = enabled;
        chkCommentsCompared.Enabled = enabled;
        cboOutcome.Enabled = enabled;
        txtFindings.ReadOnly = !enabled;
        txtFindings.BackColor = enabled ? Color.White : Color.FromArgb(248, 250, 252);
    }

    private void UpdateFindingsCounter()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        int len = txtFindings.Text.Length;
        lblFindingsCounter.Text = isEn
            ? $"{len} / 4000 characters (minimum 10)"
            : $"{len} / 4000 ký tự (tối thiểu 10 ký tự)";

        lblFindingsCounter.ForeColor = (len < 10 || len > 4000)
            ? Color.FromArgb(220, 38, 38)
            : Color.FromArgb(22, 163, 74);
    }

    #endregion

    private static string RevisionRoundCaption(RevisionIntakeSnapshot s)
    {
        string revision=s.RevisionNumber>0?s.RevisionNumber.ToString():"—",round=s.SourceReviewRound>0?s.SourceReviewRound.ToString():"—";
        return LanguageService.CurrentLanguage=="en"?$"Revision: {revision} · Source round: {round}":$"Bản sửa: {revision} · Nhận xét vòng: {round}";
    }
    private static string NextStepText(RevisionIntakeAccess access) =>
        !access.CanReturnAuthor && !access.CanSubmitToEic && !access.CanSendRereview
            ? (LanguageService.CurrentLanguage == "en"
                ? "Save the comparison, then select Prepare revision proposal. Review and submit the proposal in the next form."
                : "Lưu kết quả kiểm tra, sau đó chọn Lập tờ trình bản sửa. Kiểm tra và trình Tổng biên tập ở form tiếp theo.")
            : access.NextStepReason;
}
