using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTheoDoiPhanBien
{
    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        var area = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(1000, area.Width), Math.Min(620, area.Height));
        Size = new Size(Math.Min(1500, (int)(area.Width * .93)), Math.Min(920, (int)(area.Height * .91)));

        // Grid styles
        pnlKpiBar.Height = 88;
        tblKpi.AutoSize = false;
        tblKpi.RowStyles.Clear();
        tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        flpHeaderButtons.WrapContents = false;
        foreach (var (card, title, count) in new[] {
            (pnlKpiWaiting, lblKpiWaitingTitle, lblWaitingCount),
            (pnlKpiAccepted, lblKpiAcceptedTitle, lblAcceptedCount),
            (pnlKpiCompleted, lblKpiCompletedTitle, lblCompletedCount),
            (pnlKpiReserve, lblKpiReserveTitle, lblReserveCount) })
        {
            title.AutoSize = false;
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleLeft;
            count.Dock = DockStyle.Right;
            count.Width = 56;
            count.TextAlign = ContentAlignment.MiddleRight;
            card.Controls.SetChildIndex(title, 0);
            card.Controls.SetChildIndex(count, 1);
        }
        pnlHeaderTop.Height = Math.Max(48, btnReload.PreferredSize.Height + 8);
        tblDetailMeta.ColumnStyles[0].Width = 150;
        tblDetailMeta.RowStyles.Clear();
        for (int row = 0; row < tblDetailMeta.RowCount; row++)
            tblDetailMeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        foreach (Control label in tblDetailMeta.Controls) label.AutoSize = true;
        UITheme.ApplyModernGridStyle(dgvAssignments);
        dgvAssignments.Font = new Font("Segoe UI", 12F);
        dgvAssignments.DefaultCellStyle.Font = dgvAssignments.Font;
        dgvAssignments.RowTemplate.Height = 44;
        dgvAssignments.ColumnHeadersHeight = 48;
        dgvAssignments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        dgvAssignments.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvAssignments.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvAssignments.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        // The detail card already shows affiliation, both dates and evaluation metadata.
        colAffiliation.Visible = false;
        colResponseDue.Visible = false;
        colEvaluation.Visible = false;
        colReviewerName.Name = nameof(colReviewerName);
        colRole.Name = nameof(colRole);
        colStatus.Name = nameof(colStatus);
        colCompletionDue.Name = nameof(colCompletionDue);
        foreach (DataGridViewColumn column in dgvAssignments.Columns)
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvAssignments.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
        dgvAssignments.AllowUserToResizeColumns=true;
        dgvAssignments.ScrollBars=ScrollBars.Both;
        dgvAssignments.CellFormatting += DgvAssignments_CellFormatting;

        UITheme.ApplyModernGridStyle(dgvHistory);
        dgvHistory.RowTemplate.Height = 32;
        dgvHistory.ColumnHeadersHeight = 34;

        // Date picker listeners
        dtpNewResponseDue.ValueChanged += (s, e) =>
        {
            if (_activeAction == MonitoringActionType.ExtendResponse)
            {
                var minComp = dtpNewResponseDue.Value.Date.AddDays(3);
                dtpNewCompletionDue.MinDate = minComp;
                if (dtpNewCompletionDue.Value.Date < minComp)
                {
                    dtpNewCompletionDue.Value = minComp.AddDays(11);
                }
            }
        };

        // Initial bounds & sizing
        HandleFormResize();
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
        lblArticleTitle.MaximumSize = Size.Empty;
        }
    }

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        // Form title
        Text = isEn
            ? "Peer Review Progress Monitoring · JST HUIT"
            : "Theo dõi tiến độ phản biện bài báo · Tạp chí Khoa học và Công nghệ HUIT";

        // Header buttons
        btnReload.Text = isEn ? "Update progress" : "Cập nhật tiến độ";
        btnReload.Visible = true;
        btnReload.TabStop = true;
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        // KPI Titles
        lblKpiWaitingTitle.Text = isEn ? "Waiting Response" : "Chờ phản hồi";
        lblKpiAcceptedTitle.Text = isEn ? "Reviewing" : "Đang đánh giá";
        lblKpiCompletedTitle.Text = isEn ? "Evaluated" : "Đã nộp phiếu";
        lblKpiReserveTitle.Text = isEn ? "Standby" : "Dự phòng";

        // Left Panel
        lblGridTitle.Text = isEn ? "Reviewers and Review Status:" : "Chuyên gia phản biện:";
        txtSearch.PlaceholderText = isEn ? "Search reviewer by name, affiliation..." : "Tìm chuyên gia theo tên, đơn vị...";

        btnFilterAll.Text = isEn ? "All" : "Tất cả";
        btnFilterWaiting.Text = isEn ? "Waiting" : "Chờ phản hồi";
        btnFilterReviewing.Text = isEn ? "Reviewing" : "Đang đánh giá";
        btnFilterCompleted.Text = isEn ? "Completed" : "Đã nộp phiếu";
        btnFilterReserve.Text = isEn ? "Standby" : "Dự phòng";

        colReviewerName.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
        colAffiliation.HeaderText = isEn ? "Affiliation" : "Đơn vị";
        colRole.HeaderText = isEn ? "Role" : "Vị trí mời";
        colStatus.HeaderText = isEn ? "Status" : "Trạng thái";
        colResponseDue.HeaderText = isEn ? "Response Due" : "Hạn trả lời";
        colCompletionDue.HeaderText = isEn ? "Due date" : "Hạn trả lời hoặc nộp phiếu";
        colEvaluation.HeaderText = isEn ? "Result" : "Phiếu";

        // Right Panel Detail
        lblDetailHeader.Text = isEn ? "Selected Reviewer Details:" : "Chi tiết phản biện:";
        lblMetaRoleTitle.Text = isEn ? "Invitation slot:" : "Vị trí mời:";
        lblMetaStatusTitle.Text = isEn ? "Status:" : "Trạng thái:";
        lblMetaResponseTitle.Text = isEn ? "Response due:" : "Hạn trả lời:";
        lblMetaCompletionTitle.Text = isEn ? "Review due:" : "Hạn nộp phiếu:";
        lblMetaEvaluationTitle.Text = isEn ? "Evaluation:" : "Phiếu nhận xét:";
        lblMetaRecTitle.Text = isEn ? "Recommendation:" : "Kiến nghị:";
        lblMetaReminderTitle.Text = isEn ? "Last reminder:" : "Nhắc gần nhất:";

        // Actions
        lblActionsHeader.Text = isEn ? "Available Actions:" : "Thao tác:";
        btnActionRemind.Text = isEn ? "Remind" : "Nhắc hạn";
        btnActionExtendResponse.Text = isEn ? "Extend response" : "Gia hạn trả lời";
        btnActionExtendReview.Text = isEn ? "Extend review" : "Gia hạn nộp phiếu";
        btnActionReplace.Text = isEn ? "Replace with standby" : "Thay bằng dự phòng";

        // Action Form
        lblNewResponseDue.Text = isEn ? "New response due:" : "Hạn trả lời mới:";
        lblNewCompletionDue.Text = isEn ? "New review due:" : "Hạn nộp phiếu mới:";
        lblActionReasonTitle.Text = isEn ? "Reason:" : "Lý do:";
        txtActionReason.PlaceholderText = isEn ? "Enter a reason..." : "Nhập lý do...";
        btnConfirmAction.Text = isEn ? "Confirm" : "Xác nhận";
        btnCancelAction.Text = isEn ? "Cancel" : "Hủy";
        if (_activeAction != MonitoringActionType.None)
        {
            bool replace = _activeAction == MonitoringActionType.ReplaceWithReserve;
            lblActionFormTitle.Text = replace ? (isEn ? "Replace with standby" : "Thay bằng dự phòng")
                : _activeAction == MonitoringActionType.ExtendResponse ? (isEn ? "Extend response deadline" : "Gia hạn trả lời")
                : (isEn ? "Extend review deadline" : "Gia hạn nộp phiếu");
            lblActionFormDesc.Text = replace
                ? (isEn ? "End this overdue assignment and invite the next approved standby reviewer." : "Kết thúc phân công quá hạn và mời người dự phòng tiếp theo đã được duyệt.")
                : (isEn ? "Choose the new deadline and enter a reason." : "Chọn hạn mới và nhập lý do gia hạn.");
            btnConfirmAction.Text = replace ? (isEn ? "Confirm replacement" : "Xác nhận thay chuyên gia")
                : (isEn ? "Confirm extension" : "Xác nhận gia hạn");
        }

        // History
        colHistTime.HeaderText = isEn ? "Timestamp" : "Thời gian";
        colHistAction.HeaderText = isEn ? "Action" : "Thao tác";
        colHistReason.HeaderText = isEn ? "Details / Reason" : "Nội dung / Lý do";

        btnToggleHistory.Text = _isHistoryExpanded
            ? (isEn ? $"▲ Hide history ({_currentHistoryCount})" : $"▲ Thu gọn lịch sử ({_currentHistoryCount})")
            : (isEn ? $"▼ History ({_currentHistoryCount})" : $"▼ Lịch sử ({_currentHistoryCount})");

        // Re-render
        if (_snapshot != null)
        {
            lblRound.Text = isEn ? $"Round {_snapshot.Round}" : $"Vòng {_snapshot.Round}";
            lblStage.Text = TranslateStage(_snapshot.Stage);

        }
        UpdateMonitoringReadOnlyReason();

        ApplyFilterStyles();
        RenderGridRows();
        UpdateDetailsPanel();
        UpdateActionButtons();
        UpdateRecoveryUi();
        UpdateReasonCounter();
        FitReadableMonitoring();
    }

    #endregion

    #region Grid & Filters

    private void SwitchFilter(string filter)
    {
        if (_isBusy || _recovery != ReviewMonitoringRecovery.None) return;
        _currentFilter = filter;
        ApplyFilterStyles();
        RenderGridRows();
        pnlScrollContainer.AutoScrollPosition = Point.Empty;
        FitReadableMonitoring();
    }

    private void ApplyFilterStyles()
    {
        var buttons = new[]
        {
            (btnFilterAll, "All"),
            (btnFilterWaiting, "Waiting"),
            (btnFilterReviewing, "Reviewing"),
            (btnFilterCompleted, "Completed"),
            (btnFilterReserve, "Reserve")
        };

        foreach (var (btn, f) in buttons)
        {
            bool isActive = f == _currentFilter;
            QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(btn, isActive);
            btn.BackColor = isActive ? Color.FromArgb(29, 161, 242) : Color.White;
            btn.ForeColor = isActive ? Color.White : Color.FromArgb(51, 65, 85);
            btn.FlatAppearance.BorderColor = isActive ? Color.FromArgb(186, 230, 253) : Color.FromArgb(226, 232, 240);
            btn.Font = new Font("Segoe UI", 11.5F, isActive ? FontStyle.Bold : FontStyle.Regular);
        }

    }

    private void RenderGridRows()
    {
        int? previous = _selectedAssignmentId;
        _isBindingRows = true;
        try
        {
            dgvAssignments.Rows.Clear();
            if (_snapshot == null || _snapshot.Assignments == null) return;

            var items = _snapshot.Assignments.AsEnumerable();

            // Filter by category
            items = _currentFilter switch
            {
                "Waiting" => items.Where(a => a.Status == "Chờ phản hồi"),
                "Reviewing" => items.Where(a => a.Status is "Đồng ý phản biện" or "Đang đánh giá"),
                "Completed" => items.Where(a => a.HasEvaluation && a.Status == "Đã đánh giá"),
                "Reserve" => items.Where(a => a.Status == "Trong hàng đợi"),
                _ => items
            };

            // Filter by search keyword
            if (!string.IsNullOrWhiteSpace(_searchKeyword))
            {
                items = items.Where(a =>
                    (a.Name?.IndexOf(_searchKeyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (a.Affiliation?.IndexOf(_searchKeyword, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            int selectedRowIndex = -1;

            foreach (var a in items)
            {
                int rowIndex = dgvAssignments.Rows.Add(
                    a.Name,
                    string.IsNullOrWhiteSpace(a.Affiliation) ? "—" : a.Affiliation,
                    FormatRole(a.Priority, a.Status),
                    FormatStatus(a.Status, a.IsOverdue, a.IsDirectAssignment),
                    a.ResponseDue?.ToString("dd/MM/yyyy") ?? "—",
                    (a.Status == "Chờ phản hồi" ? a.ResponseDue : a.Status is "Đồng ý phản biện" or "Đang đánh giá" ? a.CompletionDue : null)?.ToString("dd/MM/yyyy") ?? "—",
                    FormatEvaluation(a)
                );

                var row = dgvAssignments.Rows[rowIndex];
                row.Tag = a;

                if (_selectedAssignmentId.HasValue && a.AssignmentId == _selectedAssignmentId.Value)
                {
                    selectedRowIndex = rowIndex;
                }
            }

            if (selectedRowIndex >= 0 && selectedRowIndex < dgvAssignments.Rows.Count)
            {
                dgvAssignments.ClearSelection();
                dgvAssignments.Rows[selectedRowIndex].Selected = true;
                dgvAssignments.CurrentCell = dgvAssignments.Rows[selectedRowIndex].Cells[0];
            }
            else if (dgvAssignments.Rows.Count > 0)
            {
                dgvAssignments.ClearSelection();
                dgvAssignments.CurrentCell = null;
                _selectedAssignmentId = null;
            }
            else
            {
                _selectedAssignmentId = null;
            }
        }
        finally
        {
            _isBindingRows = false;
            if (previous != _selectedAssignmentId) HideActionForm();
            UpdateDetailsPanel();
            UpdateActionButtons();
        }
    }

    private void DgvAssignments_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingRows) return;
        int? previous = _selectedAssignmentId;
        if (dgvAssignments.CurrentRow?.Tag is ReviewMonitoringAssignment item)
        {
            _selectedAssignmentId = item.AssignmentId;
        }
        else
        {
            _selectedAssignmentId = null;
        }

        if (previous != _selectedAssignmentId) HideActionForm();
        UpdateDetailsPanel();
        UpdateActionButtons();
    }

    private void DgvAssignments_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvAssignments.Rows.Count) return;

        var row = dgvAssignments.Rows[e.RowIndex];
        if (row.Tag is not ReviewMonitoringAssignment item) return;

        // Tooltip for long name / affiliation
        if (e.ColumnIndex == colReviewerName.Index || e.ColumnIndex == colAffiliation.Index)
        {
            row.Cells[e.ColumnIndex].ToolTipText = $"{item.Name} ({item.Affiliation ?? "—"})";
        }

        // Highlight overdue
        if (item.IsOverdue && e.CellStyle != null)
        {
            if (e.ColumnIndex == colStatus.Index)
            {
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                e.CellStyle.Font = new Font(dgvAssignments.Font, FontStyle.Bold);
            }
        }
    }

    #endregion

    #region Details Panel

    private void UpdateDetailsPanel()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (_snapshot == null || _selectedAssignmentId is not int id)
        {
            ClearDetailsPanel();
            return;
        }

        var item = _snapshot.Assignments.FirstOrDefault(a => a.AssignmentId == id);
        if (item == null)
        {
            ClearDetailsPanel();
            return;
        }

        lblDetailName.Text = item.Name;
        lblDetailAffiliation.Text = string.IsNullOrWhiteSpace(item.Affiliation) ? "—" : item.Affiliation;
        lblDetailRole.Text = FormatRole(item.Priority, item.Status);
        lblDetailStatus.Text = FormatStatus(item.Status, item.IsOverdue, item.IsDirectAssignment);
        lblDetailStatus.ForeColor = item.IsOverdue ? Color.FromArgb(185, 28, 28) : Color.FromArgb(15, 23, 42);

        lblDetailResponseDue.Text = item.ResponseDue?.ToString("dd/MM/yyyy") ?? "—";
        lblDetailCompletionDue.Text = item.CompletionDue?.ToString("dd/MM/yyyy") ?? "—";

        if (item.HasEvaluation)
        {
            lblDetailEvaluation.Text = isEn
                ? $"Submitted (ID: #{item.EvaluationId})"
                : $"Đã nộp phiếu (Mã: #{item.EvaluationId})";
            lblDetailEvaluation.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        }
        else
        {
            lblDetailEvaluation.Text = isEn ? "Not submitted" : "Chưa có phiếu";
            lblDetailEvaluation.ForeColor = Color.FromArgb(100, 116, 139);
        }

        lblDetailRecommendation.Text = !string.IsNullOrWhiteSpace(item.Recommendation) ? item.Recommendation : "—";

        lblDetailLastReminder.Text = item.LastReminderDate.HasValue
            ? item.LastReminderDate.Value.ToString("dd/MM/yyyy")
            : (isEn ? "No reminders yet" : "Chưa nhắc hạn");
        var access = ReviewMonitoringService.GetAssignmentPermissions(_snapshot, id);
        lblActionsHeader.Text = access.CanRemind || access.CanExtendResponse || access.CanExtendReview || access.CanReplaceWithReserve
            ? (isEn ? "Actions" : "Thao tác")
            : _snapshot.Stage == "ReviewsReady" ? (isEn ? "Review reports complete" : "Đã đủ phiếu phản biện")
            : _snapshot.Stage == "NeedsReviewer" ? (isEn ? "No standby reviewers left. Assign a reviewer." : "Hết người dự phòng. Chỉ định phản biện")
            : (isEn ? "No action currently available" : "Hiện không có thao tác phù hợp");

        RenderHistoryGrid(item.AssignmentId);
    }

    private void ClearDetailsPanel()
    {
        lblDetailName.Text = "—";
        lblDetailAffiliation.Text = "—";
        lblDetailRole.Text = "—";
        lblDetailStatus.Text = "—";
        lblDetailStatus.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailResponseDue.Text = "—";
        lblDetailCompletionDue.Text = "—";
        lblDetailEvaluation.Text = "—";
        lblDetailEvaluation.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailRecommendation.Text = "—";
        lblDetailLastReminder.Text = "—";

        dgvHistory.Rows.Clear();
        _currentHistoryCount = 0;
        bool isEn = LanguageService.CurrentLanguage == "en";
        btnToggleHistory.Text = isEn
            ? "▼ Action History (0)"
            : "▼ Lịch sử (0)";
    }

    #endregion

    #region Action Buttons & Action Form

    private void UpdateActionButtons()
    {
        UpdateBatchExtensionEntry();
        bool canEdit = _snapshot!=null && !_isBusy && _recovery == ReviewMonitoringRecovery.None;
        dgvAssignments.Enabled = canEdit;
        txtSearch.Enabled = canEdit;
        foreach (var button in new[] { btnFilterAll, btnFilterWaiting, btnFilterReviewing, btnFilterCompleted, btnFilterReserve })
            button.Enabled = canEdit;
        btnConfirmAction.Enabled = canEdit;
        btnCancelAction.Enabled = canEdit;
        txtActionReason.Enabled = canEdit;
        tblActionDates.Enabled = canEdit;
        if (_snapshot == null || _selectedAssignmentId is not int assignmentId)
        {
            flpActionButtons.Visible = false;
            pnlActionForm.Visible = false;
            FitReadableMonitoring();
            return;
        }

        var access = ReviewMonitoringService.GetAssignmentPermissions(_snapshot, assignmentId);
        bool canAct = !_isBusy && _recovery == ReviewMonitoringRecovery.None;

        btnActionRemind.Visible = access.CanRemind;
        btnActionRemind.Enabled = canAct && access.CanRemind;

        btnActionExtendResponse.Visible = access.CanExtendResponse;
        btnActionExtendResponse.Enabled = canAct && access.CanExtendResponse;

        btnActionExtendReview.Visible = access.CanExtendReview;
        btnActionExtendReview.Enabled = canAct && access.CanExtendReview;

        btnActionReplace.Visible = access.CanReplaceWithReserve;
        btnActionReplace.Enabled = canAct && access.CanReplaceWithReserve;

        bool hasAnyAction = access.CanRemind || access.CanExtendResponse || access.CanExtendReview || access.CanReplaceWithReserve;
        flpActionButtons.Visible = hasAnyAction;

        if (!hasAnyAction)
        {
            pnlActionForm.Visible = false;
        }
        else pnlActionForm.Visible = _activeAction is MonitoringActionType.ExtendResponse or MonitoringActionType.ExtendReview or MonitoringActionType.ReplaceWithReserve;
        FitReadableMonitoring();
    }

    private void ShowActionForm(MonitoringActionType action)
    {
        if (_isBusy || _recovery != ReviewMonitoringRecovery.None || _snapshot == null || _selectedAssignmentId is not int id)
            return;

        var assignment = _snapshot.Assignments.FirstOrDefault(a => a.AssignmentId == id);
        if (assignment == null) return;
        var access = ReviewMonitoringService.GetAssignmentPermissions(_snapshot, id);
        if (!(action switch { MonitoringActionType.ExtendResponse => access.CanExtendResponse,
            MonitoringActionType.ExtendReview => access.CanExtendReview,
            MonitoringActionType.ReplaceWithReserve => access.CanReplaceWithReserve, _ => false })) return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        var today = TimeZoneHelper.VietnamToday;

        _activeAction = action;
        pnlActionForm.Visible = true;

        switch (action)
        {
            case MonitoringActionType.ExtendResponse:
            {
                lblActionFormTitle.Text = isEn
                    ? "Extend response deadline"
                    : "Gia hạn trả lời";
                lblActionFormDesc.Text = isEn
                    ? "Choose a new response deadline and a review deadline at least 3 days later."
                    : "Chọn hạn trả lời mới và hạn nộp phiếu, cách nhau ít nhất 3 ngày.";

                tblActionDates.Visible = true;
                lblNewResponseDue.Visible = true;
                dtpNewResponseDue.Visible = true;
                lblNewCompletionDue.Visible = true;
                dtpNewCompletionDue.Visible = true;

                var curResp = assignment.ResponseDue ?? today;
                var curComp = assignment.CompletionDue ?? today.AddDays(14);

                dtpNewResponseDue.MinDate = today.AddDays(1);
                DateTime defaultResp = curResp > today ? curResp.AddDays(7) : today.AddDays(7);
                dtpNewResponseDue.Value = defaultResp;

                dtpNewCompletionDue.MinDate = defaultResp.AddDays(3);
                DateTime defaultComp = curComp > defaultResp.AddDays(3) ? curComp.AddDays(7) : defaultResp.AddDays(14);
                dtpNewCompletionDue.Value = defaultComp;

                btnConfirmAction.Text = isEn ? "Confirm Extension" : "Xác nhận gia hạn";
                break;
            }

            case MonitoringActionType.ExtendReview:
            {
                lblActionFormTitle.Text = isEn
                    ? "Extend Review Evaluation Deadline"
                    : "Gia hạn thời gian nộp phiếu đánh giá";
                lblActionFormDesc.Text = isEn
                    ? "Extend review submission deadline for this reviewer. New deadline must be later than the current deadline."
                    : "Gia hạn thời gian nộp phiếu cho chuyên gia đã đồng ý phản biện. Hạn nộp mới phải muộn hơn hạn nộp hiện tại.";

                tblActionDates.Visible = true;
                lblNewResponseDue.Visible = false;
                dtpNewResponseDue.Visible = false;
                lblNewCompletionDue.Visible = true;
                dtpNewCompletionDue.Visible = true;

                var curComp = assignment.CompletionDue ?? today;
                DateTime minComp = (curComp > today ? curComp : today).AddDays(1);
                dtpNewCompletionDue.MinDate = minComp;
                dtpNewCompletionDue.Value = minComp.AddDays(13);

                btnConfirmAction.Text = isEn ? "Confirm Extension" : "Xác nhận gia hạn";
                break;
            }

            case MonitoringActionType.ReplaceWithReserve:
            {
                lblActionFormTitle.Text = isEn
                    ? "Invite a standby reviewer"
                    : "Mời người dự phòng";
                lblActionFormDesc.Text = isEn
                    ? "The system will end this overdue assignment and automatically invite the next approved standby reviewer in queue."
                    : "Kết thúc phân công quá hạn và tự mời người dự phòng tiếp theo trong danh sách đã duyệt.";

                tblActionDates.Visible = false;

                btnConfirmAction.Text = isEn ? "Confirm Replacement" : "Xác nhận thay chuyên gia";
                break;
            }

            default:
                HideActionForm();
                return;
        }

        txtActionReason.Focus();
        UpdateReasonCounter();
        FitReadableMonitoring();
        _monitoringDetailsScroll.ScrollControlIntoView(pnlActionForm);
        RevealMonitoringAction();
        if(IsHandleCreated)BeginInvoke((Action)(()=>{if(!IsDisposed)RevealMonitoringAction();}));
    }

    private void RevealMonitoringAction()
    {
        if(!_monitoringReadableReady||IsDisposed||_activeAction==MonitoringActionType.None||!pnlActionForm.Visible)return;
        pnlActionForm.PerformLayout();pnlRightCard.PerformLayout();_monitoringDetailsScroll.PerformLayout();
        _monitoringDetailsScroll.ScrollControlIntoView(btnCancelAction);
    }

    private void HideActionForm()
    {
        _activeAction = MonitoringActionType.None;
        pnlActionForm.Visible = false;
        txtActionReason.Text = string.Empty;
        UpdateReasonCounter();
    }

    private void UpdateReasonCounter()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        int len = txtActionReason.Text.Length;

        if (_activeAction == MonitoringActionType.Remind)
        {
            lblReasonCounter.Text = isEn
                ? $"{len} / 2000 characters (optional)"
                : $"{len} / 2000 ký tự (tùy chọn)";
            lblReasonCounter.ForeColor = len > 2000 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(100, 116, 139);
        }
        else
        {
            lblReasonCounter.Text = isEn
                ? $"{len} / 2000 characters (minimum 10)"
                : $"{len} / 2000 ký tự (tối thiểu 10 ký tự)";
            lblReasonCounter.ForeColor = (len < 10 || len > 2000) ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74);
        }
    }

    #endregion

    #region Recovery & Banners

    private void UpdateRecoveryUi()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        switch (_recovery)
        {
            case ReviewMonitoringRecovery.RetryPending:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The prior request outcome is not confirmed. Click 'Retry' to check this request."
                    : "Chưa xác nhận kết quả của yêu cầu trước. Bấm 'Thử lại' để kiểm tra yêu cầu này.";
                btnRetry.Visible = true;
                btnRetry.Enabled = !_isBusy;
                pnlActionForm.Visible = false;
                break;

            case ReviewMonitoringRecovery.ReloadRequired:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "Data has changed. Please reload or reopen to continue."
                    : "Dữ liệu đã thay đổi. Vui lòng tải lại hoặc mở lại để tiếp tục.";
                btnRetry.Visible = false;
                pnlActionForm.Visible = false;
                break;

            default:
                pnlRecoveryBanner.Visible = false;
                btnRetry.Visible = false;
                break;
        }

        UpdateActionButtons();
    }

    #endregion

    #region History

    private void RenderHistoryGrid(int assignmentId)
    {
        dgvHistory.Rows.Clear();
        if (_snapshot?.Events == null)
        {
            _currentHistoryCount = 0;
            return;
        }

        var events = _snapshot.Events
            .Where(e => e.AssignmentId == assignmentId)
            .OrderByDescending(e => e.AtUtc)
            .ToList();

        _currentHistoryCount = events.Count;

        foreach (var ev in events)
        {
            var localTime = DateTime.SpecifyKind(ev.AtUtc, DateTimeKind.Utc).ToVietnamTime();
            dgvHistory.Rows.Add(
                localTime.ToString("dd/MM/yyyy HH:mm"),
                TranslateEventAction(ev.Action),
                ev.Reason
            );
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        btnToggleHistory.Text = _isHistoryExpanded
            ? (isEn ? $"▲ Hide history ({_currentHistoryCount})" : $"▲ Thu gọn lịch sử ({_currentHistoryCount})")
            : (isEn ? $"▼ History ({_currentHistoryCount})" : $"▼ Lịch sử ({_currentHistoryCount})");
    }

    private void ToggleHistory()
    {
        _isHistoryExpanded = !_isHistoryExpanded;
        dgvHistory.Visible = _isHistoryExpanded;

        bool isEn = LanguageService.CurrentLanguage == "en";
        btnToggleHistory.Text = _isHistoryExpanded
            ? (isEn ? $"▲ Hide history ({_currentHistoryCount})" : $"▲ Thu gọn lịch sử ({_currentHistoryCount})")
            : (isEn ? $"▼ History ({_currentHistoryCount})" : $"▼ Lịch sử ({_currentHistoryCount})");
    }

    #endregion

    #region Format & Translation Helpers

    private static string FormatRole(int? priority, string status)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (!priority.HasValue) return "—";
        return priority.Value switch
        {
            1 or 2 => isEn ? $"Reviewer {priority.Value}" : $"Phản biện {priority.Value}",
            3 or 4 => isEn ? $"Standby {priority.Value-2}" : $"Dự phòng {priority.Value-2}",
            _ => isEn ? $"Invitation {priority.Value}" : $"Vị trí mời {priority.Value}"
        };
    }

    private static string FormatStatus(string status, bool isOverdue, bool direct = false)
    {
        if (direct && status == "Đồng ý phản biện") return LanguageService.CurrentLanguage == "en" ? (isOverdue ? "Assigned (overdue)" : "Assigned") : (isOverdue ? "Được phân công (quá hạn)" : "Được phân công");
        bool isEn = LanguageService.CurrentLanguage == "en";
        string translated = TranslateStatus(status);
        if (isOverdue)
        {
            return isEn ? $"{translated} [Overdue]" : $"{translated} [Quá hạn]";
        }
        return translated;
    }

    private static string FormatEvaluation(ReviewMonitoringAssignment a)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (a.HasEvaluation)
        {
            return !string.IsNullOrWhiteSpace(a.Recommendation)
                ? a.Recommendation
                : (isEn ? "Submitted" : "Đã nộp");
        }
        return "—";
    }

    private static string TranslateStage(string stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (stage, isEn) switch
        {
            ("SupplementalReview", true) => "Supplemental review in progress",
            ("SupplementalReview", false) => "Đang phản biện bổ sung",
            ("WaitingResponses", true) => "Waiting for Responses",
            ("WaitingResponses", false) => "Chờ phản hồi lời mời",
            ("Reviewing", true) => "Under Review",
            ("Reviewing", false) => "Đang phản biện",
            ("ReviewsReady", true) => "Reviews Ready",
            ("ReviewsReady", false) => "Đã đủ phiếu phản biện",
            ("NeedsReviewer", true) => "Reviewer Needed",
            ("NeedsReviewer", false) => "Cần bổ sung chuyên gia",
            ("IncompleteEvaluation", true) => "Evaluation Incomplete",
            ("IncompleteEvaluation", false) => "Phiếu chưa hoàn tất",
            ("Paused", true) => "Paused",
            ("Paused", false) => "Tạm dừng",
            ("ReadOnly", true) => "Read Only",
            ("ReadOnly", false) => "Chỉ xem",
            _ => stage
        };
    }

    private static string TranslateStatus(string status)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (status is "Từ chối phản biện" or "Đã từ chối" or "Review Declined" or "Declined") return EditorialUiText.ReviewStatus(status,isEn);
        if (!isEn) return status;

        return status switch
        {
            "Chờ phản hồi" => "Waiting Response",
            "Đồng ý phản biện" => "Accepted",
            "Đang đánh giá" => "Reviewing",
            "Đã đánh giá" => "Evaluated",
            "Trong hàng đợi" => "In Standby Queue",
            "Đã từ chối" => "Declined",
            _ => status
        };
    }

    private static string TranslateEventAction(string action)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (action, isEn) switch
        {
            ("Remind", true) => "Reminder Sent",
            ("Remind", false) => "Gửi nhắc hạn",
            ("ExtendResponse", true) => "Extended Response Due",
            ("ExtendResponse", false) => "Gia hạn trả lời",
            ("ExtendReview", true) => "Extended Review Due",
            ("ExtendReview", false) => "Gia hạn nộp phiếu",
            ("ReplaceWithReserve", true) => "Replaced with Standby",
            ("ReplaceWithReserve", false) => "Thay bằng dự phòng",
            _ => action
        };
    }

    #endregion
}
