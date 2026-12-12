using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmPhanBienBoSung : Form, ISupplementalReviewView
{
    #region Fields

    private SupplementalReviewSnapshot? _snapshot;
    private SupplementalReviewRecovery _recovery = SupplementalReviewRecovery.None;
    private bool _isBusy;
    private string? _selectedFileKey;
    private Action? _languageChangedHandler;
    private bool _isBindingFiles;
    private bool _isBindingCandidates;

    #endregion

    #region Public Events (ISupplementalReviewView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? ProposeRequested;
    public event EventHandler? ApproveRequested;
    public event EventHandler? ReturnRequested;
    public event EventHandler? InviteRequested;
    public event EventHandler? CancelRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;
    public event EventHandler? MonitoringRequested;
    public event EventHandler? ProposalRequested;

    #endregion

    #region Public Properties (ISupplementalReviewView)

    public SupplementalReviewDraft Draft => BuildDraft();

    public string DecisionReason => txtDecisionReason.Text?.Trim() ?? string.Empty;

    public string? SelectedFileKey => _selectedFileKey;

    #endregion

    #region Private Properties

    private SupplementalReviewBasis? CurrentBasis =>
        _snapshot?.Plan != null && (_snapshot.WorkRole == "EIC"||!_snapshot.Access.CanPropose)
            ? _snapshot.Plan.Basis
            : _snapshot?.Basis;

    #endregion

    #region Constructor & Lifecycle

    public FrmPhanBienBoSung()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureCustomLayout();
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        tabControlMain.SelectedIndexChanged += (_, _) => UpdateControlPermissions();

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableSupplement();
    }

    private void WireEventHandlers()
    {
        btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => { if (!_isBusy && _recovery == SupplementalReviewRecovery.RetryPending) RetryRequested?.Invoke(this, EventArgs.Empty); };

        dgvFiles.CurrentCellChanged += DgvFiles_SelectionChanged;
        dgvFiles.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnOpenFile.Click += (s, e) => { if (btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnDownloadFile.Click += (s, e) => { if (btnDownloadFile.Enabled) DownloadFileRequested?.Invoke(this, EventArgs.Empty); };

        dgvSourceReviews.CurrentCellChanged += (s, e) => RenderSelectedReviewDetails();
        dgvHistory.CurrentCellChanged += (s, e) => { RenderSelectedHistoryDetails(); UpdateControlPermissions(); };

        txtSearchCandidate.TextChanged += (s, e) => FilterCandidates();
        cboCandidate.SelectedIndexChanged += (s, e) => HandleCandidateSelected();

        dtpResponseDue.ValueChanged += (s, e) =>
        {
            dtpCompletionDue.MinDate = dtpResponseDue.Value.Date.AddDays(3);
            if (dtpCompletionDue.Value < dtpCompletionDue.MinDate)
            {
                dtpCompletionDue.Value = dtpCompletionDue.MinDate;
            }
        };

        txtReason.TextChanged += (s, e) => UpdateReasonCounter();
        txtScope.TextChanged += (s, e) => UpdateScopeCounter();
        txtDecisionReason.TextChanged += (s, e) => UpdateDecisionReasonCounter();

        btnMonitor.Click += (s, e) => { if (btnMonitor.Enabled) MonitoringRequested?.Invoke(this, EventArgs.Empty); };
        btnOpenSynthesis.Click += (s, e) => { if (btnOpenSynthesis.Enabled) ProposalRequested?.Invoke(this, EventArgs.Empty); };

        btnPropose.Click += BtnPropose_Click;
        btnApprove.Click += BtnApprove_Click;
        btnReturn.Click += BtnReturn_Click;
        btnInvite.Click += BtnInvite_Click;
        btnCancel.Click += BtnCancel_Click;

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

    #region Draft Builder

    private SupplementalReviewDraft BuildDraft()
    {
        return new SupplementalReviewDraft(
            GetSelectedReviewerId(),
            dtpResponseDue.Value.Date,
            dtpCompletionDue.Value.Date,
            txtReason.Text?.Trim() ?? string.Empty,
            txtScope.Text?.Trim() ?? string.Empty
        );
    }

    #endregion

    #region ISupplementalReviewView Implementation

    public void BindSnapshot(SupplementalReviewSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblRoundBadge.Text = isEn
            ? $"Supplemental Review (Round {snapshot.Round})"
            : $"Phản biện bổ sung (Vòng {snapshot.Round})";
        lblStageBadge.Text = TranslateStage(snapshot.Stage);
        lblRoleNotice.Text = snapshot.WorkRole == "EIC"
            ? (isEn ? "Role: Editor-in-Chief" : "Vai trò: Tổng biên tập")
            : (isEn ? "Role: Editor" : "Vai trò: Biên tập viên");

        lblArticleTitle.Text = snapshot.Title ?? string.Empty;
        UpdateStageBadge(snapshot.Stage, !snapshot.EvidenceCurrent);

        RenderFilesGrid();
        RenderSourceReviewsGrid();
        RenderHistoryGrid();
        PopulateCandidateCombo(snapshot.Candidates, preserveSelection: preserveDraft);

        txtProposalSummary.Text = !string.IsNullOrWhiteSpace(CurrentBasis?.ProposalSummary)
            ? CurrentBasis.ProposalSummary
            : (isEn ? "(No proposal summary provided)" : "(Không có tóm tắt tờ trình đối chiếu)");

        if (snapshot.Plan != null)
        {
            txtPlanReadOnly.Text = FormatPlanReadOnly(snapshot.Plan, isEn);
        }
        else
        {
            txtPlanReadOnly.Text = isEn
                ? "(No supplemental plan currently saved)"
                : "(Chưa có kế hoạch bổ sung được lưu)";
        }

        txtAssignmentDetails.Text = FormatAssignmentDetails(snapshot.Assignment, snapshot.Plan, isEn);

        if (!preserveDraft)
        {
            if (snapshot.WorkRole == "Editor")
            {
                if (snapshot.Plan != null && snapshot.Plan.State == "Returned")
                {
                    SetSelectedReviewerId(snapshot.Plan.Draft.ReviewerId);
                    if (snapshot.Plan.Draft.ResponseDue >= dtpResponseDue.MinDate && snapshot.Plan.Draft.ResponseDue <= dtpResponseDue.MaxDate)
                    {
                        dtpResponseDue.Value = snapshot.Plan.Draft.ResponseDue;
                    }
                    else
                    {
                        dtpResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);
                    }

                    if (snapshot.Plan.Draft.CompletionDue >= dtpCompletionDue.MinDate && snapshot.Plan.Draft.CompletionDue <= dtpCompletionDue.MaxDate)
                    {
                        dtpCompletionDue.Value = snapshot.Plan.Draft.CompletionDue;
                    }
                    else
                    {
                        dtpCompletionDue.Value = dtpResponseDue.Value.Date.AddDays(21);
                    }

                    txtReason.Text = snapshot.Plan.Draft.Reason ?? string.Empty;
                    txtScope.Text = snapshot.Plan.Draft.Scope ?? string.Empty;
                }
                else
                {
                    SetSelectedReviewerId(0);
                    dtpResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);
                    dtpCompletionDue.Value = dtpResponseDue.Value.Date.AddDays(21);
                    txtReason.Text = string.Empty;
                    txtScope.Text = string.Empty;
                }
            }
            else if (snapshot.WorkRole == "EIC")
            {
                txtDecisionReason.Text = string.Empty;
            }
        }

        UpdateControlPermissions();
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        foreach (Form owned in OwnedForms)
        {
            try
            {
                owned.DialogResult = DialogResult.Cancel;
                owned.Close();
            }
            catch { }
        }

        _snapshot = null;
        cboCandidate.Items.Clear();
        _selectedFileKey = null;
        _recovery = SupplementalReviewRecovery.None;

        lblArticleCode.Text = "—";
        lblRoundBadge.Text = LanguageService.CurrentLanguage == "en" ? "Supplemental Review (Round 1)" : "Phản biện bổ sung (Vòng 1)";
        lblStageBadge.Text = "—";
        lblRoleNotice.Text = "—";
        lblArticleTitle.Text = string.Empty;

        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;
        pnlNoticeBanner.Visible = false;

        dgvFiles.Rows.Clear();
        dgvSourceReviews.Rows.Clear();
        dgvHistory.Rows.Clear();

        ClearSelectedReviewDetails();
        txtProposalSummary.Text = string.Empty;
        txtAssignmentDetails.Text = string.Empty;
        txtPlanReadOnly.Text = string.Empty;
        ClearHistoryDetails();

        SetSelectedReviewerId(0);
        txtSearchCandidate.Text = string.Empty;
        dtpResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);
        dtpCompletionDue.Value = dtpResponseDue.Value.Date.AddDays(21);
        txtReason.Text = string.Empty;
        txtScope.Text = string.Empty;
        txtDecisionReason.Text = string.Empty;

        UpdateControlPermissions();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        UpdateControlPermissions();
    }

    public void SetRecovery(SupplementalReviewRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
    }

    private void SetFieldError(Control field, string message)
    {
        SetError(null);
        if (!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this, field, message)) SetError(message);
    }

    public void SetError(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
            pnlErrorBanner.Visible = false;
            lblErrorMessage.Text = string.Empty;
        }
        else
        {
            pnlErrorBanner.Visible = true;
            lblErrorMessage.Text = message;
            pnlErrorBanner.BringToFront();
        }
    }

    public void SetOutcome(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            pnlOutcomeBanner.Visible = false;
            lblOutcomeMessage.Text = string.Empty;
        }
        else
        {
            pnlOutcomeBanner.Visible = true;
            lblOutcomeMessage.Text = message;
            pnlOutcomeBanner.BringToFront();
        }
    }

    #endregion

    #region Grid & Details Rendering

    private void DgvFiles_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingFiles) return;
        _selectedFileKey = dgvFiles.CurrentRow?.Tag as string;
        UpdateFileButtons();
    }

    private void UpdateFileButtons()
    {
        bool hasSelection = !string.IsNullOrWhiteSpace(_selectedFileKey);
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        btnOpenFile.Enabled = !_isBusy && _recovery == SupplementalReviewRecovery.None && !ViewingOldHistory && hasSelection && access.CanDownloadFile;
        btnDownloadFile.Enabled = btnOpenFile.Enabled;
    }

    private void RenderFilesGrid()
    {
        var selected = _selectedFileKey;
        _isBindingFiles = true;
        try
        {
            dgvFiles.Rows.Clear();
            var files = CurrentBasis?.Files;
            if (files == null || files.Count == 0)
            {
                _selectedFileKey = null;
                btnOpenFile.Enabled = false;
                btnDownloadFile.Enabled = false;
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            foreach (var file in files)
            {
                string kindText = file.Kind switch
                {
                    "Manuscript" => isEn ? "Anonymous Manuscript" : "Bản thảo ẩn danh",
                    "Response" => isEn ? "Anonymous Response" : "Giải trình ẩn danh",
                    _ => file.Kind
                };

                string sizeText = file.Size >= 1048576
                    ? $"{file.Size / 1048576.0:F1} MB"
                    : $"{Math.Max(1, file.Size / 1024)} KB";

                int rowIdx = dgvFiles.Rows.Add(file.Name, kindText, sizeText);
                dgvFiles.Rows[rowIdx].Tag = file.Key;
            }

            if (dgvFiles.Rows.Count > 0)
            {
                var row = dgvFiles.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (string?)r.Tag == selected) ?? dgvFiles.Rows[0];
                dgvFiles.CurrentCell = row.Cells[0]; row.Selected = true;
                _selectedFileKey = row.Tag as string;
            }
            else
            {
                _selectedFileKey = null;
            }
            UpdateFileButtons();
        }
        finally
        {
            _isBindingFiles = false;
        }
    }

    private void RenderSourceReviewsGrid()
    {
        var selected = (dgvSourceReviews.CurrentRow?.Tag as RevisionSourceReview)?.EvaluationId;
        dgvSourceReviews.Rows.Clear();
        var reviews = CurrentBasis?.SourceReviews;
        if (reviews == null || reviews.Count == 0)
        {
            ClearSelectedReviewDetails();
            return;
        }

        foreach (var r in reviews)
        {
            int rowIdx = dgvSourceReviews.Rows.Add(
                r.ReviewerName ?? $"#{r.ReviewerId}",
                r.EvaluatedAt==default?"—":r.EvaluatedAt.ToString("dd/MM/yyyy HH:mm"),
                TranslateRecommendation(r.Recommendation)
            );
            dgvSourceReviews.Rows[rowIdx].Tag = r;
        }

        if (dgvSourceReviews.Rows.Count > 0)
        {
            var row = dgvSourceReviews.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as RevisionSourceReview)?.EvaluationId == selected) ?? dgvSourceReviews.Rows[0];
            dgvSourceReviews.CurrentCell = row.Cells[0]; row.Selected = true;
            RenderSelectedReviewDetails();
        }
        else
        {
            ClearSelectedReviewDetails();
        }
    }

    private void RenderSelectedReviewDetails()
    {
        if (dgvSourceReviews.CurrentRow?.Tag is not RevisionSourceReview r)
        {
            ClearSelectedReviewDetails();
            return;
        }

        txtAuthorComments.Text = !string.IsNullOrWhiteSpace(r.AuthorComments) ? r.AuthorComments : "—";
        txtConfidentialComments.Text = !string.IsNullOrWhiteSpace(r.ConfidentialComments) ? r.ConfidentialComments : "—";
    }

    private void ClearSelectedReviewDetails()
    {
        txtAuthorComments.Text = "—";
        txtConfidentialComments.Text = "—";
    }

    private void RenderHistoryGrid()
    {
        var selected = (dgvHistory.CurrentRow?.Tag as SupplementalReviewPlan)?.Id;
        dgvHistory.Rows.Clear();
        if (_snapshot?.History == null || _snapshot.History.Count == 0)
        {
            ClearHistoryDetails();
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        int index = _snapshot.History.Count;
        foreach (var item in _snapshot.History)
        {
            int rowIdx = dgvHistory.Rows.Add(
                isEn ? $"Plan v{index}" : $"Lần {index}",
                item.EditorName ?? $"#{item.EditorId}",
                item.ProposedAtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                TranslateStage(item.State),
                item.ApprovedName ?? "—",
                item.ApprovedAtUtc?.ToVietnamTime().ToString("dd/MM/yyyy HH:mm") ?? "—"
            );
            dgvHistory.Rows[rowIdx].Tag = item;
            index--;
        }

        if (dgvHistory.Rows.Count > 0)
        {
            var row = dgvHistory.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as SupplementalReviewPlan)?.Id == selected) ?? dgvHistory.Rows[0];
            dgvHistory.CurrentCell = row.Cells[0]; row.Selected = true;
            RenderSelectedHistoryDetails();
        }
        else
        {
            ClearHistoryDetails();
        }
    }

    private void RenderSelectedHistoryDetails()
    {
        RenderStructuredHistory(dgvHistory.CurrentRow?.Tag as SupplementalReviewPlan);
        UpdateControlPermissions();
    }

    private string FormatPlanReadOnly(SupplementalReviewPlan plan, bool isEn)
    {
        var sb = new StringBuilder();
        sb.AppendLine(isEn
            ? $"Proposed by: {plan.EditorName} on {plan.ProposedAtUtc.ToVietnamTime():dd/MM/yyyy HH:mm}"
            : $"Người đề nghị: {plan.EditorName} lúc {plan.ProposedAtUtc.ToVietnamTime():dd/MM/yyyy HH:mm}");
        sb.AppendLine(isEn
            ? $"Status: {TranslateStage(plan.State)}"
            : $"Trạng thái: {TranslateStage(plan.State)}");

        var reviewer = _snapshot?.Candidates?.FirstOrDefault(c => c.ReviewerId == plan.Draft.ReviewerId);
        string reviewerName = reviewer?.Name ?? (isEn ? $"Reviewer #{plan.Draft.ReviewerId}" : $"Chuyên gia #{plan.Draft.ReviewerId}");
        string reviewerDetails = reviewer != null && !string.IsNullOrWhiteSpace(reviewer.Affiliation)
            ? $"{reviewerName} ({reviewer.Affiliation})"
            : reviewerName;

        sb.AppendLine(isEn ? $"Reviewer: {reviewerDetails}" : $"Chuyên gia: {reviewerDetails}");
        sb.AppendLine(isEn
            ? $"Response Due: {plan.Draft.ResponseDue:dd/MM/yyyy} | Review Due: {plan.Draft.CompletionDue:dd/MM/yyyy}"
            : $"Hạn trả lời: {plan.Draft.ResponseDue:dd/MM/yyyy} | Hạn nộp nhận xét: {plan.Draft.CompletionDue:dd/MM/yyyy}");

        sb.AppendLine();
        sb.AppendLine(isEn ? "Internal proposal reason:" : "Lý do đề nghị (nội bộ):");
        sb.AppendLine(plan.Draft.Reason);

        sb.AppendLine();
        sb.AppendLine(isEn ? "Instructions for reviewer:" : "Yêu cầu nhận xét (gửi chuyên gia):");
        sb.AppendLine(plan.Draft.Scope);

        if (plan.ApprovedAtUtc.HasValue && !string.IsNullOrWhiteSpace(plan.ApprovalReason))
        {
            sb.AppendLine();
            sb.AppendLine(isEn
                ? $"--- Editor-in-Chief APPROVAL ({plan.ApprovedName}, {plan.ApprovedAtUtc.Value.ToVietnamTime():dd/MM/yyyy HH:mm}) ---"
                : $"--- TỔNG BIÊN TẬP DUYỆT ({plan.ApprovedName}, lúc {plan.ApprovedAtUtc.Value.ToVietnamTime():dd/MM/yyyy HH:mm}) ---");
            sb.AppendLine(plan.ApprovalReason);
        }

        if (!string.IsNullOrWhiteSpace(plan.ReturnReason))
        {
            sb.AppendLine();
            sb.AppendLine(isEn ? "--- Editor-in-Chief RETURN DIRECTIVE ---" : "Nội dung cần bổ sung:");
            sb.AppendLine(plan.ReturnReason);
        }

        if (!string.IsNullOrWhiteSpace(plan.CancellationReason))
        {
            sb.AppendLine();
            sb.AppendLine(isEn ? "--- Editor-in-Chief CANCELLATION DIRECTIVE ---" : "Lý do hủy đề nghị:");
            sb.AppendLine(plan.CancellationReason);
        }

        return sb.ToString();
    }

    private string FormatAssignmentDetails(SupplementalReviewAssignment? assignment, SupplementalReviewPlan? plan, bool isEn)
    {
        var sb = new StringBuilder();
        if (assignment == null)
        {
            if (plan != null)
            {
                sb.AppendLine(isEn
                    ? $"Current Plan: {TranslateStage(plan.State)}"
                    : $"Kế hoạch hiện tại: {TranslateStage(plan.State)}");
                if (plan.State == "Approved")
                {
                    sb.AppendLine(isEn
                        ? "The request was approved by the Editor-in-Chief. The Editor can now send the invitation."
                        : "Đề nghị đã được Tổng biên tập duyệt. Biên tập viên có thể gửi lời mời phản biện.");
                }
                else if (plan.State == "PendingEic")
                {
                    sb.AppendLine(isEn
                        ? "The request is awaiting Editor-in-Chief review and approval."
                        : "Đề nghị đang chờ Tổng biên tập xem xét và duyệt.");
                }
                else if (plan.State == "Returned")
                {
                    sb.AppendLine(isEn
                        ? $"The request was returned by the Editor-in-Chief: {plan.ReturnReason}"
                        : $"Tổng biên tập yêu cầu bổ sung hồ sơ: {plan.ReturnReason}");
                }
                else if (plan.State == "Cancelled")
                {
                    sb.AppendLine(isEn
                        ? $"The request was cancelled by the Editor-in-Chief: {plan.CancellationReason}"
                        : $"Đề nghị đã được Tổng biên tập hủy: {plan.CancellationReason}");
                }
            }
            else
            {
                sb.AppendLine(isEn
                    ? "No supplemental review plan has been saved."
                    : "Chưa có kế hoạch phản biện bổ sung được lưu.");
            }
            return sb.ToString();
        }

        sb.AppendLine(isEn
            ? $"Assignment ID: #{assignment.AssignmentId} | Reviewer: {assignment.Name}"
            : $"Mã phân công: #{assignment.AssignmentId} | Chuyên gia: {assignment.Name}");
        sb.AppendLine(isEn
            ? $"Assignment Status: {TranslateAssignmentStatus(assignment.Status)}"
            : $"Trạng thái phân công: {TranslateAssignmentStatus(assignment.Status)}");
        sb.AppendLine(isEn
            ? $"Response Due: {assignment.ResponseDue?.ToString("dd/MM/yyyy") ?? "—"} | Review Due: {assignment.CompletionDue?.ToString("dd/MM/yyyy") ?? "—"}"
            : $"Hạn trả lời: {assignment.ResponseDue?.ToString("dd/MM/yyyy") ?? "—"} | Hạn nộp nhận xét: {assignment.CompletionDue?.ToString("dd/MM/yyyy") ?? "—"}");

        if (assignment.Status == "Đã đánh giá")
        {
            sb.AppendLine(isEn
                ? $"Evaluated Date: {assignment.EvaluatedAt?.ToString("dd/MM/yyyy HH:mm") ?? "—"} | Recommendation: {TranslateRecommendation(assignment.Recommendation)}"
                : $"Ngày đánh giá: {assignment.EvaluatedAt?.ToString("dd/MM/yyyy HH:mm") ?? "—"} | Kiến nghị: {TranslateRecommendation(assignment.Recommendation)}");
            sb.AppendLine();
            sb.AppendLine(isEn
                ? "Notice: Review evaluation has been submitted. The Editor must re-synthesize and reconcile the editorial dossier before submitting to the Editor-in-Chief. No final decision has been issued to the author."
                : "Lưu ý: Chuyên gia đã nộp phiếu đánh giá. Biên tập viên cần tổng hợp/đối chiếu lại hồ sơ trước khi trình Tổng biên tập. Chưa có quyết định cuối cho tác giả.");
        }
        else if (assignment.Status == "Từ chối phản biện")
        {
            sb.AppendLine();
            sb.AppendLine(isEn
                ? "Notice: Reviewer declined the assignment. The Editor-in-Chief may cancel the request so the Editor can re-evaluate and propose a new plan."
                : "Lưu ý: Người phản biện đã từ chối lời mời. Tổng biên tập có thể hủy đề nghị có căn cứ để Biên tập viên lập lại hồ sơ.");
        }

        return sb.ToString();
    }

    #endregion

    #region Candidate Selection Handler

    private void HandleCandidateSelected()
    {
        if (_isBindingCandidates) return;
        if (cboCandidate.SelectedItem is CandidateItem item)
        {
            if (!item.CanSelect && item.ReviewerId > 0)
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                SetError(isEn
                    ? $"Cannot select {item.DisplayText}: {item.UnavailableReason ?? "Unavailable"}"
                    : $"Không thể chọn chuyên gia này: {item.UnavailableReason ?? "Chưa thể chọn"}");
            }
            else
            {
                SetError(null);
            }
        }
        UpdateCandidateSubInfo();
    }

    #endregion

    #region Permissions & Banners

    private void UpdateControlPermissions()
    {
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        bool isEn = LanguageService.CurrentLanguage == "en";
        bool locked = _recovery != SupplementalReviewRecovery.None || _isBusy || ViewingOldHistory;

        btnReload.Enabled = !_isBusy;
        btnClose.Enabled = !_isBusy;

        btnRetry.Enabled = !_isBusy && _recovery == SupplementalReviewRecovery.RetryPending;
        btnRetry.Visible = _recovery == SupplementalReviewRecovery.RetryPending;

        pnlRecoveryBanner.Visible = _recovery != SupplementalReviewRecovery.None;
        if (_recovery == SupplementalReviewRecovery.RetryPending)
        {
            pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
            lblRecoveryNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblRecoveryNotice.Text = isEn
                ? "Previous request outcome was not confirmed. Click 'Retry' to resend this exact request."
                : "Kết quả gửi trước chưa được xác nhận. Vui lòng bấm 'Thử lại' để gửi lại đúng yêu cầu này.";
        }
        else if (_recovery == SupplementalReviewRecovery.ReloadRequired)
        {
            pnlRecoveryBanner.BackColor = Color.FromArgb(254, 226, 226);
            lblRecoveryNotice.ForeColor = Color.FromArgb(153, 27, 27);
            lblRecoveryNotice.Text = isEn
                ? "Dossier data or session has changed. Close and reopen the dossier."
                : "Dữ liệu hồ sơ hoặc thông tin đăng nhập đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục.";
        }

        UpdateNoticeBanner();

        bool isEic = _snapshot?.WorkRole == "EIC";
        bool isEditor = _snapshot?.WorkRole == "Editor";

        pnlStatusAssignmentCard.Visible = _snapshot != null;
        btnMonitor.Visible = _snapshot?.Assignment != null && access.CanMonitor;
        btnMonitor.Enabled = !locked && access.CanMonitor;
        btnOpenSynthesis.Visible = _snapshot?.Stage is "Completed" or "Cancelled";
        btnOpenSynthesis.Enabled = !locked && access.CanView;
        flpAssignmentActions.Visible=(_snapshot?.Assignment!=null&&access.CanMonitor)||_snapshot?.Stage is "Completed" or "Cancelled";

        if (isEditor)
        {
            bool canPropose = access.CanPropose;
            pnlEditorInputCard.Visible = canPropose;
            pnlPlanReadOnlyCard.Visible = !canPropose && _snapshot?.Plan != null;

            txtSearchCandidate.Enabled = canPropose && !locked;
            cboCandidate.Enabled = canPropose && !locked;
            dtpResponseDue.Enabled = canPropose && !locked;
            dtpCompletionDue.Enabled = canPropose && !locked;
            txtReason.ReadOnly = !canPropose || locked;
            txtScope.ReadOnly = !canPropose || locked;

            pnlEicDecisionCard.Visible = false;

            btnPropose.Visible = access.CanPropose;
            btnPropose.Enabled = access.CanPropose && !locked;

            btnInvite.Visible = access.CanInvite;
            btnInvite.Enabled = access.CanInvite && !locked;

            btnApprove.Visible = false;
            btnReturn.Visible = false;
            btnCancel.Visible = false;
        }
        else if (isEic)
        {
            pnlEditorInputCard.Visible = false;
            pnlPlanReadOnlyCard.Visible = _snapshot?.Plan != null;

            bool canEicAction = access.CanApprove || access.CanReturn || access.CanCancel;
            pnlEicDecisionCard.Visible = canEicAction;
            txtDecisionReason.ReadOnly = !canEicAction || locked;

            btnPropose.Visible = false;
            btnInvite.Visible = false;

            btnApprove.Visible = access.CanApprove;
            btnApprove.Enabled = access.CanApprove && !locked;

            btnReturn.Visible = access.CanReturn;
            btnReturn.Enabled = access.CanReturn && !locked;

            btnCancel.Visible = access.CanCancel;
            btnCancel.Enabled = access.CanCancel && !locked;
        }
        else
        {
            pnlEditorInputCard.Visible = false;
            pnlPlanReadOnlyCard.Visible = false;
            pnlEicDecisionCard.Visible = false;
            btnPropose.Visible = false;
            btnInvite.Visible = false;
            btnApprove.Visible = false;
            btnReturn.Visible = false;
            btnCancel.Visible = false;
        }

        UpdateFileButtons();
        UpdateReasonCounter();
        UpdateScopeCounter();
        UpdateDecisionReasonCounter();
        UpdateFooterHint();
        bool planTab=tabControlMain.SelectedTab==tabPlan;
        if(!planTab&&tabControlMain.SelectedTab!=tabHistory&&string.IsNullOrWhiteSpace(access.BlockReason))
            lblFooterHint.Text = string.Empty;
        foreach(var button in new[]{btnPropose,btnInvite,btnApprove,btnReturn,btnCancel})
        {button.Visible&=planTab;button.Enabled&=button.Visible&&!locked;}
        btnCloseFooter.Enabled=!_isBusy;
        ArrangeResponsiveLayout();
    }

    private void UpdateNoticeBanner()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = SupplementalReviewService.GetPermissions(_snapshot);

        if (_snapshot != null && !_snapshot.EvidenceCurrent && _snapshot.Stage == "Stale")
        {
            pnlNoticeBanner.Visible = true;
            pnlNoticeBanner.BackColor = System.Drawing.Color.White;
            lblNoticeBannerText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblNoticeBannerText.Text = isEn
                ? "Dossier or reviews changed after proposal. Editor-in-Chief may only return or cancel according to permissions."
                : "Tờ trình, bản thảo hoặc phiếu nhận xét đối chiếu đã đổi sau khi lập. Tổng biên tập chỉ có thể trả hoặc hủy theo quyền để xử lý lại.";
        }
        else if (!string.IsNullOrWhiteSpace(access.BlockReason) && !access.CanPropose && !access.CanApprove
                 && !access.CanReturn && !access.CanInvite && !access.CanCancel)
        {
            pnlNoticeBanner.Visible = true;
            pnlNoticeBanner.BackColor = Color.FromArgb(241, 245, 249);
            lblNoticeBannerText.ForeColor = Color.FromArgb(71, 85, 105);
            lblNoticeBannerText.Text = access.BlockReason;
        }
        else
        {
            pnlNoticeBanner.Visible = false;
        }
    }

    private void UpdateFooterHint()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        if (!string.IsNullOrWhiteSpace(access.BlockReason))
        {
            lblFooterHint.Text = access.BlockReason;
        }
        else if (_snapshot?.WorkRole == "Editor")
        {
            lblFooterHint.Text = isEn
                ? "Select a candidate, define dates and scope, then submit to Editor-in-Chief. Invitations require prior Editor-in-Chief approval."
                : "Chọn người phản biện, nhập thời hạn và phạm vi rồi gửi đề nghị đến Tổng biên tập. Gửi lời mời chỉ thực hiện sau khi Tổng biên tập đã duyệt.";
        }
        else if (_snapshot?.WorkRole == "EIC")
        {
            lblFooterHint.Text = isEn
                ? "Review supplemental plan and provide grounds before approving, returning, or cancelling."
                : "Xem xét kỹ kế hoạch bổ sung và nhập ý kiến xử lý trước khi phê duyệt, trả lại hoặc hủy.";
        }
        else
        {
            lblFooterHint.Text = string.Empty;
        }
    }

    #endregion

    #region Action Handlers

    private bool ViewingOldHistory => tabControlMain.SelectedTab == tabHistory
        && dgvHistory.CurrentRow?.Tag is SupplementalReviewPlan p && p.Id != _snapshot?.Plan?.Id;

    private bool ConfirmedStillCurrent(SupplementalReviewSnapshot snapshot, SupplementalReviewDraft draft, string reason, string action)
    {
        if (_snapshot != snapshot || !SupplementalReviewService.IsCurrent(snapshot) || _isBusy || ViewingOldHistory
            || _recovery != SupplementalReviewRecovery.None || Draft != draft || DecisionReason != reason) return false;
        var a = SupplementalReviewService.GetPermissions(snapshot);
        return action switch { "Propose" => a.CanPropose, "Approve" => a.CanApprove, "Return" => a.CanReturn,
            "Invite" => a.CanInvite, "Cancel" => a.CanCancel, _ => false };
    }

    private void BtnPropose_Click(object? sender, EventArgs e)
    {
        if (_isBusy || ViewingOldHistory || _recovery != SupplementalReviewRecovery.None || _snapshot == null) return;
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        if (!access.CanPropose)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot propose supplemental review." : "Không thể gửi đề nghị phản biện bổ sung."));
            return;
        }

        int reviewerId = GetSelectedReviewerId();
        if (reviewerId <= 0)
        {
            SetError(LanguageService.CurrentLanguage == "en" ? "Please select a supplemental reviewer." : "Vui lòng chọn một chuyên gia phản biện bổ sung.");
            return;
        }

        var candidate = _snapshot.Candidates.FirstOrDefault(c => c.ReviewerId == reviewerId);
        if (candidate == null || !candidate.CanSelect)
        {
            SetError(candidate?.UnavailableReason ?? (LanguageService.CurrentLanguage == "en" ? "Selected reviewer is unavailable." : "Chuyên gia được chọn không đủ điều kiện."));
            return;
        }

        string reason = txtReason.Text?.Trim() ?? string.Empty;
        if (reason.Length < 10 || reason.Length > 2000)
        {
            SetFieldError(txtReason, LanguageService.CurrentLanguage == "en" ? "Internal reason must be between 10 and 2000 characters." : "Lý do đề nghị phải từ 10 đến 2000 ký tự.");
            return;
        }

        string scope = txtScope.Text?.Trim() ?? string.Empty;
        if (scope.Length < 10 || scope.Length > 4000)
        {
            SetFieldError(txtScope, LanguageService.CurrentLanguage == "en" ? "Evaluation scope must be between 10 and 4000 characters." : "Phạm vi yêu cầu chuyên gia nhận xét phải từ 10 đến 4000 ký tự.");
            return;
        }

        DateTime respDue = dtpResponseDue.Value.Date;
        DateTime compDue = dtpCompletionDue.Value.Date;
        DateTime today = TimeZoneHelper.VietnamToday;

        if (respDue < today || respDue > today.AddDays(180))
        {
            SetError(LanguageService.CurrentLanguage == "en" ? "Response due date must be from today within 180 days." : "Hạn trả lời từ hôm nay trong vòng 180 ngày.");
            return;
        }

        if (compDue < respDue.AddDays(3) || compDue > today.AddDays(365))
        {
            SetError(LanguageService.CurrentLanguage == "en" ? "Completion due date must be at least 3 days after response due date and within 365 days." : "Hạn nộp nhận xét phải sau hạn trả lời ít nhất 3 ngày và trong vòng 365 ngày.");
            return;
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = Draft; var confirmedReason = DecisionReason;
        const string dialogAction = "Propose";
        using var dialog = new FrmXacNhanPhanBienBoSung(_snapshot, Draft, "Propose", null);
        if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (ConfirmedStillCurrent(confirmedSnapshot, confirmedDraft, confirmedReason, dialogAction))
            {
                ProposeRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void BtnApprove_Click(object? sender, EventArgs e)
    {
        if (_isBusy || ViewingOldHistory || _recovery != SupplementalReviewRecovery.None || _snapshot == null) return;
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        if (!access.CanApprove)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot approve supplemental review." : "Không thể phê duyệt đề nghị phản biện bổ sung."));
            return;
        }

        string reason = txtDecisionReason.Text?.Trim() ?? string.Empty;
        if (reason.Length < 10 || reason.Length > 4000)
        {
            SetFieldError(txtDecisionReason, LanguageService.CurrentLanguage == "en" ? "Editor-in-Chief grounds must be between 10 and 4000 characters." : "Ý kiến xử lý của Tổng biên tập phải từ 10 đến 4000 ký tự.");
            return;
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = Draft; var confirmedReason = DecisionReason;
        const string dialogAction = "Approve";
        using var dialog = new FrmXacNhanPhanBienBoSung(_snapshot, _snapshot.Plan?.Draft, "Approve", DecisionReason);
        if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (ConfirmedStillCurrent(confirmedSnapshot, confirmedDraft, confirmedReason, dialogAction))
            {
                ApproveRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void BtnReturn_Click(object? sender, EventArgs e)
    {
        if (_isBusy || ViewingOldHistory || _recovery != SupplementalReviewRecovery.None || _snapshot == null) return;
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        if (!access.CanReturn)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot return request to editor." : "Không thể trả lại hồ sơ cho Biên tập viên."));
            return;
        }

        string reason = txtDecisionReason.Text?.Trim() ?? string.Empty;
        if (reason.Length < 10 || reason.Length > 4000)
        {
            SetFieldError(txtDecisionReason, LanguageService.CurrentLanguage == "en" ? "Editor-in-Chief grounds must be between 10 and 4000 characters." : "Ý kiến xử lý của Tổng biên tập phải từ 10 đến 4000 ký tự.");
            return;
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = Draft; var confirmedReason = DecisionReason;
        const string dialogAction = "Return";
        using var dialog = new FrmXacNhanPhanBienBoSung(_snapshot, _snapshot.Plan?.Draft, "Return", DecisionReason);
        if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (ConfirmedStillCurrent(confirmedSnapshot, confirmedDraft, confirmedReason, dialogAction))
            {
                ReturnRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void BtnInvite_Click(object? sender, EventArgs e)
    {
        if (_isBusy || ViewingOldHistory || _recovery != SupplementalReviewRecovery.None || _snapshot == null) return;
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        if (!access.CanInvite)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot send invitation." : "Không thể gửi lời mời phản biện bổ sung."));
            return;
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = Draft; var confirmedReason = DecisionReason;
        const string dialogAction = "Invite";
        using var dialog = new FrmXacNhanPhanBienBoSung(_snapshot, _snapshot.Plan?.Draft, "Invite", null);
        if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (ConfirmedStillCurrent(confirmedSnapshot, confirmedDraft, confirmedReason, dialogAction))
            {
                InviteRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        if (_isBusy || ViewingOldHistory || _recovery != SupplementalReviewRecovery.None || _snapshot == null) return;
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        if (!access.CanCancel)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot cancel supplemental review." : "Không thể hủy đề nghị phản biện bổ sung."));
            return;
        }

        string reason = txtDecisionReason.Text?.Trim() ?? string.Empty;
        if (reason.Length < 10 || reason.Length > 4000)
        {
            SetFieldError(txtDecisionReason, LanguageService.CurrentLanguage == "en" ? "Editor-in-Chief grounds must be between 10 and 4000 characters." : "Ý kiến xử lý của Tổng biên tập phải từ 10 đến 4000 ký tự.");
            return;
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = Draft; var confirmedReason = DecisionReason;
        const string dialogAction = "Cancel";
        using var dialog = new FrmXacNhanPhanBienBoSung(_snapshot, _snapshot.Plan?.Draft, "Cancel", DecisionReason);
        if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (ConfirmedStillCurrent(confirmedSnapshot, confirmedDraft, confirmedReason, dialogAction))
            {
                CancelRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    #endregion
}
