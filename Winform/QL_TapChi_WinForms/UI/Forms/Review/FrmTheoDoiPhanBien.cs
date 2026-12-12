using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmTheoDoiPhanBien : Form, IReviewMonitoringView
{
    #region Internal Enums & Fields

    public enum MonitoringActionType
    {
        None,
        Remind,
        ExtendResponse,
        ExtendReview,
        ReplaceWithReserve
    }

    private ReviewMonitoringSnapshot? _snapshot;
    private ReviewMonitoringRecovery _recovery = ReviewMonitoringRecovery.None;
    private bool _isBusy;
    private int? _selectedAssignmentId;
    private MonitoringActionType _activeAction = MonitoringActionType.None;
    private string _currentFilter = "All"; // "All", "Waiting", "Reviewing", "Completed", "Reserve"
    private string _searchKeyword = "";
    private Action? _languageChangedHandler;
    private bool _isHistoryExpanded;
    private bool _isBindingRows;
    private int _currentHistoryCount;

    #endregion

    #region Public Events (IReviewMonitoringView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? RemindRequested;
    public event EventHandler? ExtendResponseRequested;
    public event EventHandler? ExtendReviewRequested;
    public event EventHandler? ReplaceWithReserveRequested;
    public event EventHandler? RetryRequested;

    #endregion

    #region Public Properties (IReviewMonitoringView)

    public int? SelectedAssignmentId => _selectedAssignmentId;
    internal bool CanAutoRefresh => !_isBusy && _recovery == ReviewMonitoringRecovery.None
        && _activeAction == MonitoringActionType.None;

    internal void SelectAssignment(int assignmentId)
    {
        var row = dgvAssignments.Rows.Cast<DataGridViewRow>()
            .FirstOrDefault(r => r.Tag is ReviewMonitoringAssignment a && a.AssignmentId == assignmentId);
        if (row != null) dgvAssignments.CurrentCell = row.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
        else
        {
            _selectedAssignmentId=null;_activeAction=MonitoringActionType.None;
            dgvAssignments.ClearSelection();dgvAssignments.CurrentCell=null;
            pnlActionForm.Visible=false;ClearDetailsPanel();UpdateActionButtons();
            SetError(LanguageService.CurrentLanguage=="en"?"This invitation is no longer available.":"Lời mời này không còn khả dụng.");
        }
    }

    public ReviewMonitoringDraft Draft => new(
        GetDraftResponseDue(),
        GetDraftCompletionDue(),
        txtActionReason.Text?.Trim() ?? string.Empty
    );

    #endregion

    #region Constructor & Lifecycle

    public FrmTheoDoiPhanBien()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        ConfigureReadableMonitoring();
        ConfigureBatchExtensionEntry();
        FormClosing += (_, e) => { if (_isBusy) e.Cancel = true; };

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
    }

    private void WireEventHandlers()
    {
        // Header actions
        btnReload.Click += (s, e) =>
        {
            if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty);
        };

        btnClose.Click += (s, e) => Close();

        btnRetry.Click += (s, e) =>
        {
            if (!_isBusy && _recovery == ReviewMonitoringRecovery.RetryPending)
            {
                RetryRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        // Search & Filters
        txtSearch.TextChanged += (s, e) =>
        {
            if (_isBusy || _recovery != ReviewMonitoringRecovery.None) return;
            _searchKeyword = txtSearch.Text?.Trim() ?? string.Empty;
            RenderGridRows();
        };

        btnFilterAll.Click += (s, e) => SwitchFilter("All");
        btnFilterWaiting.Click += (s, e) => SwitchFilter("Waiting");
        btnFilterReviewing.Click += (s, e) => SwitchFilter("Reviewing");
        btnFilterCompleted.Click += (s, e) => SwitchFilter("Completed");
        btnFilterReserve.Click += (s, e) => SwitchFilter("Reserve");

        // Grid selection
        // SelectionChanged can run before CurrentRow switches to the clicked row.
        dgvAssignments.CurrentCellChanged += DgvAssignments_SelectionChanged;

        // Action buttons
        btnActionRemind.Click += BtnActionRemind_Click;
        btnActionExtendResponse.Click += (s, e) => ShowActionForm(MonitoringActionType.ExtendResponse);
        btnActionExtendReview.Click += (s, e) => ShowActionForm(MonitoringActionType.ExtendReview);
        btnActionReplace.Click += (s, e) => ShowActionForm(MonitoringActionType.ReplaceWithReserve);

        // Action form actions
        btnConfirmAction.Click += BtnConfirmAction_Click;
        btnCancelAction.Click += (s, e) => HideActionForm();

        txtActionReason.TextChanged += (s, e) => UpdateReasonCounter();

        // History toggle
        btnToggleHistory.Click += (s, e) => ToggleHistory();

        // Responsive resize
        Resize += (s, e) => HandleFormResize();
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

    #endregion

    #region IReviewMonitoringView Implementation

    public void BindSnapshot(ReviewMonitoringSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, null, readStatusOnExpand: true, sourceVersion: snapshot.Revision);

        // Header badges & title
        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblRound.Text = LanguageService.CurrentLanguage == "en" ? $"Round {snapshot.Round}" : $"Vòng {snapshot.Round}";
        lblStage.Text = TranslateStage(snapshot.Stage);
        lblArticleTitle.Text = snapshot.Title ?? string.Empty;

        UpdateMonitoringReadOnlyReason();

        // Match the Reviewing filter: accepted assignments that have not submitted an evaluation.
        lblWaitingCount.Text = snapshot.WaitingCount.ToString();
        lblAcceptedCount.Text = snapshot.Assignments.Count(a => a.Status is "Đồng ý phản biện" or "Đang đánh giá").ToString();
        lblCompletedCount.Text = snapshot.CompletedCount.ToString();
        lblReserveCount.Text = snapshot.ReserveCount.ToString();

        // Preserve selection & draft if requested
        if (preserveDraft)
        {
            if (_selectedAssignmentId.HasValue && !snapshot.Assignments.Any(a => a.AssignmentId == _selectedAssignmentId.Value))
            {
                _selectedAssignmentId = null;
            }
        }
        else
        {
            if (_selectedAssignmentId.HasValue && snapshot.Assignments.Any(a => a.AssignmentId == _selectedAssignmentId.Value))
            {
                // Keep selected assignment
            }
            else
            {
                _selectedAssignmentId = null;
            }

            _activeAction = MonitoringActionType.None;
            pnlActionForm.Visible = false;
            txtActionReason.Text = string.Empty;
        }

        RenderGridRows();
        UpdateDetailsPanel();
        UpdateActionButtons();
        UpdateRecoveryUi();
        if (!preserveDraft) pnlScrollContainer.AutoScrollPosition = Point.Empty;
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = null;
        _selectedAssignmentId = null;
        _activeAction = MonitoringActionType.None;

        lblArticleCode.Text = "—";
        lblRound.Text = "—";
        lblStage.Text = "—";
        lblArticleTitle.Text = LanguageService.CurrentLanguage == "en" ? "No article loaded." : "Chưa tải bài báo.";
        lblRoleNotice.Text = string.Empty;
        lblRoleNotice.Visible = false;

        // Reset KPIs to "—" (not "0" when snapshot is null)
        lblWaitingCount.Text = "—";
        lblAcceptedCount.Text = "—";
        lblCompletedCount.Text = "—";
        lblReserveCount.Text = "—";

        _isBindingRows = true;
        try { dgvAssignments.Rows.Clear(); }
        finally { _isBindingRows = false; _selectedAssignmentId = null; }
        _recovery = ReviewMonitoringRecovery.None;
        _currentFilter = "All";
        _searchKeyword = string.Empty;
        txtSearch.Clear();
        dtpNewResponseDue.MinDate = DateTimePicker.MinimumDateTime;
        dtpNewCompletionDue.MinDate = DateTimePicker.MinimumDateTime;
        dtpNewResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);
        dtpNewCompletionDue.Value = TimeZoneHelper.VietnamToday.AddDays(21);
        ClearDetailsPanel();

        dgvHistory.Rows.Clear();
        _currentHistoryCount = 0;
        btnToggleHistory.Text = LanguageService.CurrentLanguage == "en"
            ? "▼ Action History (0)"
            : "▼ Lịch sử (0)";

        pnlActionForm.Visible = false;
        txtActionReason.Text = string.Empty;
        flpActionButtons.Visible = false;
        SetError(null);
        SetOutcome(null);
        UpdateRecoveryUi();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        btnReload.Enabled = !busy;
        btnRetry.Enabled = !busy && _recovery == ReviewMonitoringRecovery.RetryPending;
        UseWaitCursor = busy;

        UpdateActionButtons();
    }

    public void SetRecovery(ReviewMonitoringRecovery recovery)
    {
        _recovery = recovery;
        UpdateRecoveryUi();
    }

    public void SetError(string? message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            lblErrorMessage.Text = message;
            pnlErrorBanner.Visible = true;
        }
        else
        {
            lblErrorMessage.Text = string.Empty;
            pnlErrorBanner.Visible = false;
        }
    }

    public void SetOutcome(string? message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            lblOutcomeMessage.Text = message;
            pnlOutcomeBanner.Visible = true;
        }
        else
        {
            lblOutcomeMessage.Text = string.Empty;
            pnlOutcomeBanner.Visible = false;
        }
    }

    #endregion

    #region Action Execution Handlers

    private void BtnActionRemind_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != ReviewMonitoringRecovery.None || _snapshot == null || _selectedAssignmentId is not int id)
            return;

        var access = ReviewMonitoringService.GetAssignmentPermissions(_snapshot, id);
        if (!access.CanRemind) return;

        HideActionForm();
        _activeAction = MonitoringActionType.Remind;
        RemindRequested?.Invoke(this, EventArgs.Empty);
    }

    private void SetInputError(Control field,string message)
    {
        SetError(null);QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }
    private void BtnConfirmAction_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != ReviewMonitoringRecovery.None || _snapshot == null || _selectedAssignmentId is not int id)
            return;

        var access=ReviewMonitoringService.GetAssignmentPermissions(_snapshot,id);
        if(!(_activeAction switch{MonitoringActionType.ExtendResponse=>access.CanExtendResponse,MonitoringActionType.ExtendReview=>access.CanExtendReview,MonitoringActionType.ReplaceWithReserve=>access.CanReplaceWithReserve,_=>false}))return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        string reason = txtActionReason.Text.Trim();

        // Reason validation for actions requiring reason
        if (_activeAction != MonitoringActionType.Remind && reason.Length < 10)
        {
            SetInputError(txtActionReason,isEn ? "Please provide a reason of at least 10 characters." : "Vui lòng nêu lý do tối thiểu 10 ký tự.");
            txtActionReason.Focus();
            return;
        }

        if (reason.Length > 2000)
        {
            SetInputError(txtActionReason,isEn ? "Reason cannot exceed 2000 characters." : "Lý do không được vượt quá 2000 ký tự.");
            txtActionReason.Focus();
            return;
        }

        var assignment = _snapshot.Assignments.FirstOrDefault(a => a.AssignmentId == id);
        if (assignment == null)
        {
            SetError(isEn ? "Assignment not found." : "Không tìm thấy phân công.");
            return;
        }

        var today = TimeZoneHelper.VietnamToday;

        switch (_activeAction)
        {
            case MonitoringActionType.ExtendResponse:
            {
                DateTime resp = dtpNewResponseDue.Value.Date;
                DateTime comp = dtpNewCompletionDue.Value.Date;

                if (resp <= today)
                {
                    SetInputError(dtpNewResponseDue,isEn ? "New response deadline must be after today." : "Hạn trả lời mới phải sau hôm nay.");
                    return;
                }
                if (assignment.ResponseDue.HasValue && resp <= assignment.ResponseDue.Value.Date)
                {
                    SetInputError(dtpNewResponseDue,isEn ? "New response deadline must be later than current deadline." : "Hạn trả lời mới phải muộn hơn hạn cũ.");
                    return;
                }
                if (comp < resp.AddDays(3))
                {
                    SetInputError(dtpNewCompletionDue,isEn ? "Review deadline must be at least 3 days after response deadline." : "Hạn nộp phải sau hạn trả lời ít nhất 3 ngày.");
                    return;
                }
                if (assignment.CompletionDue.HasValue && comp < assignment.CompletionDue.Value.Date)
                {
                    SetInputError(dtpNewCompletionDue,isEn ? "Cannot reduce the existing review completion deadline." : "Không thể rút ngắn hạn nộp đánh giá hiện tại.");
                    return;
                }

                SetError(null);
                ExtendResponseRequested?.Invoke(this, EventArgs.Empty);
                break;
            }

            case MonitoringActionType.ExtendReview:
            {
                DateTime comp = dtpNewCompletionDue.Value.Date;

                if (comp <= today)
                {
                    SetInputError(dtpNewCompletionDue,isEn ? "New review deadline must be after today." : "Hạn nộp mới phải sau hôm nay.");
                    return;
                }
                if (assignment.CompletionDue.HasValue && comp <= assignment.CompletionDue.Value.Date)
                {
                    SetInputError(dtpNewCompletionDue,isEn ? "New review deadline must be later than current deadline." : "Hạn nộp mới phải muộn hơn hạn nộp cũ.");
                    return;
                }

                SetError(null);
                ExtendReviewRequested?.Invoke(this, EventArgs.Empty);
                break;
            }

            case MonitoringActionType.ReplaceWithReserve:
            {
                SetError(null);
                ReplaceWithReserveRequested?.Invoke(this, EventArgs.Empty);
                break;
            }

            case MonitoringActionType.Remind:
            {
                SetError(null);
                RemindRequested?.Invoke(this, EventArgs.Empty);
                break;
            }
        }
    }

    private DateTime? GetDraftResponseDue()
    {
        if (_activeAction == MonitoringActionType.ExtendResponse)
            return dtpNewResponseDue.Value.Date;
        return null;
    }

    private DateTime? GetDraftCompletionDue()
    {
        if (_activeAction == MonitoringActionType.ExtendResponse || _activeAction == MonitoringActionType.ExtendReview)
            return dtpNewCompletionDue.Value.Date;
        return null;
    }

    #endregion
}
