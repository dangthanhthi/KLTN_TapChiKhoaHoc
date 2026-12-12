using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmPhanCongTaiPhanBien : Form, IRereviewAssignmentView
{
    #region Fields

    private void SetInputError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private RereviewAssignmentSnapshot? _snapshot;
    private RereviewAssignmentRecovery _recovery = RereviewAssignmentRecovery.None;
    private bool _isBusy;
    private Action? _languageChangedHandler;
    private bool _isBindingCandidates;
    private readonly bool _hasCustomDesignerTitle;

    #endregion

    #region Public Events (IRereviewAssignmentView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? ProposeRequested;
    public event EventHandler? ApproveRequested;
    public event EventHandler? ReturnRequested;
    public event EventHandler? InviteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? ViewPackageRequested;
    public event EventHandler? MonitoringRequested;

    #endregion

    #region Public Properties (IRereviewAssignmentView)

    public RereviewAssignmentDraft Draft
    {
        get
        {
            var ids = new System.Collections.Generic.List<int>();
            int r1 = GetSelectedReviewerId(cboReviewer1);
            int r2 = GetSelectedReviewerId(cboReviewer2);
            int r3 = GetSelectedReviewerId(cboReviewer3);
            int r4 = GetSelectedReviewerId(cboReviewer4);

            if (r1 > 0) ids.Add(r1);
            if (r2 > 0) ids.Add(r2);
            if (r3 > 0) ids.Add(r3);
            if (r4 > 0) ids.Add(r4);

            return new RereviewAssignmentDraft(
                ids,
                dtpResponseDue.Value.Date,
                dtpCompletionDue.Value.Date,
                txtReason.Text.Trim()
            );
        }
    }

    #endregion

    #region Constructor & Lifecycle

    public FrmPhanCongTaiPhanBien()
    {
        InitializeComponent();
        _hasCustomDesignerTitle = Text != "Phân công tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureCustomLayout();
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);

        WireEventHandlers();
        FormClosing += (_, e) => { if (_isBusy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; };
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableAssignmentFonts();
        QL_TapChi_WinForms.UI.Styles.EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage), (pnlNoticeBanner,lblNoticeBannerText), (pnlReturnBanner,lblReturnBannerText));
    }

    private void WireEventHandlers()
    {
        // Header & Navigation
        btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => { if (!_isBusy && _recovery == RereviewAssignmentRecovery.RetryPending) RetryRequested?.Invoke(this, EventArgs.Empty); };

        btnViewPackage.Click += (s, e) => { if (!_isBusy && btnViewPackage.Enabled) ViewPackageRequested?.Invoke(this, EventArgs.Empty); };
        btnMonitoring.Click += (s, e) => { if (!_isBusy && btnMonitoring.Enabled) MonitoringRequested?.Invoke(this, EventArgs.Empty); };

        // Candidate filter & selection
        txtSearchCandidate.TextChanged += (s, e) =>
        {
            if (_snapshot != null)
            {
                PopulateCandidateComboboxes(_snapshot.Candidates, preserveSelection: true);
            }
        };

        cboReviewer1.SelectedIndexChanged += (s, e) => HandleReviewerSelected(cboReviewer1);
        cboReviewer2.SelectedIndexChanged += (s, e) => HandleReviewerSelected(cboReviewer2);
        cboReviewer3.SelectedIndexChanged += (s, e) => HandleReviewerSelected(cboReviewer3);
        cboReviewer4.SelectedIndexChanged += (s, e) => HandleReviewerSelected(cboReviewer4);

        // Dates & Reason
        dtpResponseDue.ValueChanged += (s, e) => UpdateControlPermissions();
        dtpCompletionDue.ValueChanged += (s, e) => UpdateControlPermissions();

        txtReason.TextChanged += (s, e) =>
        {
            lblReasonCounter.Text = $"{txtReason.Text.Length} / 2000";
            UpdateControlPermissions();
        };

        // Actions
        btnPrimaryPropose.Click += BtnPrimaryPropose_Click;
        btnInvite.Click += BtnInvite_Click;
        btnApprove.Click += BtnApprove_Click;
        btnReturn.Click += BtnReturn_Click;

        // Resize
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

    private void HandleReviewerSelected(ComboBox cbo)
    {
        if (_isBindingCandidates) return;

        if (cbo.SelectedItem is CandidateItem item && !item.CanSelect && item.ReviewerId > 0)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            SetError(isEn
                ? $"Cannot select {item.DisplayText}: {item.UnavailableReason ?? "Unavailable"}"
                : $"Không thể chọn người phản biện này: {item.UnavailableReason ?? "Chưa thể chọn"}");
            cbo.SelectedIndex = 0;
            return;
        }

        UpdateAllReviewerSubInfo();
        CheckDuplicateReviewers(silent: false);
        UpdateControlPermissions();
    }

    #endregion

    #region IRereviewAssignmentView Implementation

    public void BindSnapshot(RereviewAssignmentSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if (!RereviewAssignmentService.IsCurrent(snapshot)) { ClearSnapshot(); return; }
        preserveDraft = preserveDraft && _snapshot != null
            && _snapshot.ArticleId == snapshot.ArticleId && _snapshot.PackageId == snapshot.PackageId
            && _snapshot.DecisionId == snapshot.DecisionId && _snapshot.SubmissionId == snapshot.SubmissionId
            && _snapshot.SourceReviewRound == snapshot.SourceReviewRound && _snapshot.TargetReviewRound == snapshot.TargetReviewRound
            && _snapshot.Revision == snapshot.Revision && _snapshot.Plan?.Id == snapshot.Plan?.Id;
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblRoundTransition.Text = AssignmentRoundCaption(snapshot);

        bool isEic = snapshot.WorkRole == "EIC";
        lblRoleNotice.Text = isEic
            ? (isEn ? "Editor-in-Chief (Approval Role)" : "Tổng biên tập: Duyệt danh sách")
            : (isEn ? "Editor" : "Biên tập viên");

        lblArticleTitle.Text = snapshot.Title ?? string.Empty;

        // Instructions
        txtInstructions.Text = snapshot.Instructions ?? string.Empty;

        // Render assignments grid if any
        RenderAssignmentsGrid();

        // Candidates and Plan binding
        if (preserveDraft)
        {
            PopulateCandidateComboboxes(snapshot.Candidates, preserveSelection: true);
        }
        else
        {
            if (snapshot.Plan != null && snapshot.Plan.ReviewerIds.Count > 0)
            {
                var pIds = snapshot.Plan.ReviewerIds;
                int r1 = pIds.ElementAtOrDefault(0);
                int r2 = pIds.ElementAtOrDefault(1);
                int r3 = pIds.ElementAtOrDefault(2);
                int r4 = pIds.ElementAtOrDefault(3);

                PopulateCandidateComboboxes(snapshot.Candidates, preserveSelection: false);

                _isBindingCandidates = true;
                try
                {
                    SetSelectedReviewerId(cboReviewer1, r1);
                    SetSelectedReviewerId(cboReviewer2, r2);
                    SetSelectedReviewerId(cboReviewer3, r3);
                    SetSelectedReviewerId(cboReviewer4, r4);
                }
                finally { _isBindingCandidates = false; }

                dtpResponseDue.Value = snapshot.Plan.ResponseDue != default
                    ? snapshot.Plan.ResponseDue
                    : TimeZoneHelper.VietnamToday.AddDays(7);
                dtpCompletionDue.Value = snapshot.Plan.CompletionDue != default
                    ? snapshot.Plan.CompletionDue
                    : TimeZoneHelper.VietnamToday.AddDays(21);

                txtReason.Text = isEic ? snapshot.Plan.ReturnReason ?? string.Empty : snapshot.Plan.Reason ?? string.Empty;
            }
            else
            {
                dtpResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);
                dtpCompletionDue.Value = TimeZoneHelper.VietnamToday.AddDays(21);
                txtReason.Text = string.Empty;

                PopulateCandidateComboboxes(snapshot.Candidates, preserveSelection: false);
            }
        }

        UpdateAllReviewerSubInfo();
        UpdateEditorReason();
        UpdateStageBadge();
        UpdateRecoveryUi();
        UpdateControlPermissions();

        if (!preserveDraft) ResetAssignmentViewport(snapshot);
        if (!preserveDraft) _workspaceDraft.Accept(Draft);
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        _workspaceDraft.Clear();
        ++_assignmentViewportRevision;
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = null;
        _recovery = RereviewAssignmentRecovery.None;

        foreach (Form owned in OwnedForms.ToArray())
        {
            owned.DialogResult = DialogResult.Cancel;
            owned.Close();
        }

        lblArticleCode.Text = "—";
        lblRoundTransition.Text = "—";
        lblStageBadge.Text = "—";
        lblRoleNotice.Text = string.Empty;
        lblArticleTitle.Text = LanguageService.CurrentLanguage == "en" ? "No article loaded." : "Chưa tải bài.";
        txtInstructions.Text = string.Empty;
        _editorReasonView.Text = string.Empty;
        _editorReasonView.Visible = false;

        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;
        pnlNoticeBanner.Visible = false;
        pnlReturnBanner.Visible = false;
        pnlAssignmentsCard.Visible = false;

        txtSearchCandidate.Text = string.Empty;
        _isBindingCandidates = true;
        try
        {
            cboReviewer1.Items.Clear();
            cboReviewer2.Items.Clear();
            cboReviewer3.Items.Clear();
            cboReviewer4.Items.Clear();
        }
        finally
        {
            _isBindingCandidates = false;
        }

        lblReviewerInfo1.Text = string.Empty;
        lblReviewerInfo2.Text = string.Empty;
        lblReviewerInfo3.Text = string.Empty;
        lblReviewerInfo4.Text = string.Empty;

        dtpResponseDue.Value = TimeZoneHelper.VietnamToday.AddDays(7);
        dtpCompletionDue.Value = TimeZoneHelper.VietnamToday.AddDays(21);
        txtReason.Text = string.Empty;

        dgvAssignments.Rows.Clear();
        UpdateControlPermissions();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        btnClose.Enabled = btnCloseFooter.Enabled = !busy;
        btnReload.Enabled = !busy;
        btnRetry.Enabled = !busy && _recovery == RereviewAssignmentRecovery.RetryPending;
        UseWaitCursor = busy;

        UpdateControlPermissions();
    }

    public void SetRecovery(RereviewAssignmentRecovery recovery)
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

    #region Action & Dialog Handlers

    private void UpdateRecoveryUi()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        switch (_recovery)
        {
            case RereviewAssignmentRecovery.RetryPending:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The prior assignment request outcome is not confirmed. Click 'Retry' to check this request."
                    : "Chưa rõ kết quả thao tác trước. Bấm 'Thử lại' để kiểm tra yêu cầu đó.";
                btnRetry.Visible = true;
                btnRetry.Enabled = !_isBusy;
                break;

            case RereviewAssignmentRecovery.ReloadRequired:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The dossier has changed or is out of date. Close and reopen the dossier before continuing."
                    : "Hồ sơ đã thay đổi hoặc chưa cập nhật. Đóng và mở lại hồ sơ để tiếp tục.";
                btnRetry.Visible = false;
                break;

            default:
                pnlRecoveryBanner.Visible = false;
                btnRetry.Visible = false;
                break;
        }

        UpdateControlPermissions();
    }

    private void UpdateControlPermissions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var permissions = RereviewAssignmentService.GetPermissions(_snapshot);

        bool isEic = _snapshot?.WorkRole == "EIC";
        bool isInvited = _snapshot?.Stage == "Invited";
        bool isRecoveryLocked = _recovery != RereviewAssignmentRecovery.None;

        var currentDraft = Draft;
        bool hasNewReviewer = currentDraft.ReviewerIds.Any(id =>
        {
            var candidate = _snapshot?.Candidates?.FirstOrDefault(c => c.ReviewerId == id);
            return candidate != null && !candidate.PreviousReviewer;
        });
        bool draftMatchesPlan = _snapshot?.Plan != null
            && _snapshot.Plan.ReviewerIds.SequenceEqual(currentDraft.ReviewerIds)
            && _snapshot.Plan.ResponseDue.Date == currentDraft.ResponseDue.Date
            && _snapshot.Plan.CompletionDue.Date == currentDraft.CompletionDue.Date
            && string.Equals(_snapshot.Plan.Reason.Trim(), currentDraft.Reason, StringComparison.Ordinal);

        btnMonitoring.Visible = permissions.CanMonitor || isInvited;
        lblRosterSubtitle.Text = _snapshot?.Stage == "PendingEic"
            ? (isEn ? "The list is awaiting Editor-in-Chief approval. Invitations have not been created."
                : "Danh sách đang chờ Tổng biên tập duyệt. Chưa tạo lời mời.")
            : _snapshot?.Stage == "Approved" && draftMatchesPlan
            ? (isEic ? (isEn ? "The list is approved. The editor can create invitations."
                : "Danh sách đã được duyệt. Biên tập viên có thể tạo lời mời.")
                : (isEn ? "The saved list is ready. Click Create Invitations."
                : "Danh sách đã lưu và sẵn sàng. Bấm Tạo lời mời."))
            : hasNewReviewer
            ? (isEn ? "The list includes a reviewer who did not review the previous round. Submit it to the Editor-in-Chief before creating invitations."
                : "Có người chưa phản biện vòng trước. Gửi Tổng biên tập duyệt danh sách trước khi tạo lời mời.")
            : (isEn ? "Select two primary reviewers. Save the list before creating invitations."
                : "Chọn đủ hai người phản biện chính. Lưu danh sách trước khi tạo lời mời.");
        btnMonitoring.Enabled = !_isBusy && !isRecoveryLocked && permissions.CanMonitor;
        btnViewPackage.Enabled = !_isBusy && !isRecoveryLocked && permissions.CanView && _snapshot?.PackageId != null;
        pnlInstructionsCard.Visible=_snapshot!=null&&!string.IsNullOrWhiteSpace(_snapshot.Instructions);
        pnlRosterCard.Visible = _snapshot?.PackageId != null && !isInvited;

        if (isEic)
        {
            // EIC View: Selection and dates are read-only
            pnlSearchReviewer.Enabled = false;
            cboReviewer1.Enabled = false;
            cboReviewer2.Enabled = false;
            cboReviewer3.Enabled = false;
            cboReviewer4.Enabled = false;
            dtpResponseDue.Enabled = false;
            dtpCompletionDue.Enabled = false;

            btnPrimaryPropose.Visible = false;
            btnInvite.Visible = false;

            btnApprove.Visible = permissions.CanApprove;
            btnApprove.Enabled = !_isBusy && !isRecoveryLocked && permissions.CanApprove;

            btnReturn.Visible = permissions.CanReturn;
            bool canReturn = !_isBusy && !isRecoveryLocked && permissions.CanReturn;
            btnReturn.Enabled = canReturn;

            txtReason.ReadOnly = !canReturn;
            lblReasonTitle.Text = isEn ? "Editor-in-Chief Return Reason:" : "Lý do yêu cầu bổ sung:";
            lblReasonSubtitle.Text = isEn
                ? "Required if returning list to editor."
                : "Nhập nội dung cần bổ sung.";

            if (permissions.CanApprove || permissions.CanReturn)
            {
                lblFooterHint.Text = isEn
                    ? "Editor-in-Chief approval mode: Review proposed roster and Approve or Return."
                    : "Kiểm tra danh sách rồi chọn Duyệt hoặc Yêu cầu bổ sung.";
            }
            else
            {
                lblFooterHint.Text = !string.IsNullOrWhiteSpace(permissions.BlockReason)
                    ? permissions.BlockReason
                    : (isEn ? "Editor-in-Chief view-only mode." : "Tổng biên tập chỉ xem được hồ sơ này.");
            }
        }
        else
        {
            // Editor (BTV) View
            btnApprove.Visible = false;
            btnReturn.Visible = false;

            lblReasonTitle.Text = isEn ? "Proposal Reason / Justification:" : "Lý do đề xuất:";
            lblReasonSubtitle.Text = isEn
                ? "Required when selecting reviewers outside source round."
                : "Nhập lý do chọn người chưa phản biện vòng trước.";

            if (isInvited)
            {
                pnlSearchReviewer.Enabled = false;
                cboReviewer1.Enabled = false;
                cboReviewer2.Enabled = false;
                cboReviewer3.Enabled = false;
                cboReviewer4.Enabled = false;
                dtpResponseDue.Enabled = false;
                dtpCompletionDue.Enabled = false;
                txtReason.ReadOnly = true;

                btnPrimaryPropose.Visible = false;
                btnInvite.Visible = false;

                lblFooterHint.Text = isEn
                    ? "Assignments and invitation requests created. Monitor reviewer responses."
                    : "Đã tạo phân công và yêu cầu gửi lời mời. Theo dõi trả lời của người phản biện.";
            }
            else
            {
                bool canEdit = !_isBusy && !isRecoveryLocked && permissions.CanPropose;

                pnlSearchReviewer.Enabled = canEdit;
                cboReviewer1.Enabled = canEdit;
                cboReviewer2.Enabled = canEdit;
                cboReviewer3.Enabled = canEdit;
                cboReviewer4.Enabled = canEdit;
                dtpResponseDue.Enabled = canEdit;
                dtpCompletionDue.Enabled = canEdit;
                txtReason.ReadOnly = !canEdit;

                btnPrimaryPropose.Visible = permissions.CanPropose;
                btnPrimaryPropose.Text = hasNewReviewer
                    ? (isEn ? "Submit List for Editor-in-Chief Approval" : "Gửi Tổng biên tập")
                    : (isEn ? "Save Reviewer List" : "Lưu danh sách");

                bool hasRequired = GetSelectedReviewerId(cboReviewer1) > 0 && GetSelectedReviewerId(cboReviewer2) > 0;
                bool noDuplicates = !CheckDuplicateReviewers(silent: true);
                bool validDates = dtpResponseDue.Value.Date >= TimeZoneHelper.VietnamToday
                    && dtpResponseDue.Value.Date <= TimeZoneHelper.VietnamToday.AddDays(180)
                    && dtpCompletionDue.Value.Date >= dtpResponseDue.Value.Date.AddDays(3)
                    && dtpCompletionDue.Value.Date <= TimeZoneHelper.VietnamToday.AddDays(365);
                bool reasonValid = !hasNewReviewer || (txtReason.Text.Trim().Length >= 10 && txtReason.Text.Trim().Length <= 2000);

                bool eligible = currentDraft.ReviewerIds.All(id => _snapshot?.Candidates.Any(c => c.ReviewerId == id && c.CanSelect) == true);
                btnPrimaryPropose.Enabled = canEdit && !(_snapshot?.Stage == "Approved" && draftMatchesPlan);

                // Invite button validation per contract:
                // "N?u Draft khác danh sách/ngày/lý do Plan dã luu, khóa T?o l?i m?i cho t?i khi Propose luu thành công."
                btnInvite.Visible = _snapshot?.Plan?.State == "Approved" || permissions.CanInvite;
                btnInvite.Enabled = !_isBusy && !isRecoveryLocked && permissions.CanInvite && draftMatchesPlan;

                if (isRecoveryLocked)
                {
                    lblFooterHint.Text = isEn
                        ? "The previous result still needs checking. Click Retry to check it."
                        : "Chưa rõ kết quả. Bấm 'Thử lại' để kiểm tra yêu cầu trước.";
                }
                else if (!permissions.CanPropose && !permissions.CanInvite)
                {
                    lblFooterHint.Text = !string.IsNullOrWhiteSpace(permissions.BlockReason)
                        ? permissions.BlockReason
                        : (isEn ? "Assignment operations are locked." : "Hiện chưa thể phân công phản biện.");
                }
                else if (_snapshot?.Stage == "Approved" && !draftMatchesPlan)
                {
                    lblFooterHint.Text = isEn
                        ? "Roster or deadlines modified. Please save/submit proposal before creating invitations."
                        : "Danh sách hoặc thời hạn đã đổi. Lưu hoặc gửi duyệt lại trước khi tạo lời mời.";
                }
                else if (_snapshot?.Stage == "Approved" && permissions.CanInvite)
                {
                    lblFooterHint.Text = isEn
                        ? "Roster is approved and ready. Click 'Create Invitations' to issue assignments."
                        : "Danh sách đã sẵn sàng. Bấm 'Tạo lời mời' để phân công.";
                }
                else if (!hasRequired)
                {
                    lblFooterHint.Text = isEn
                        ? "Select both Primary Reviewer 1 and Primary Reviewer 2."
                        : "Chọn đủ 2 người ở vị trí Phản biện 1 và Phản biện 2.";
                }
                else if (!validDates)
                {
                    lblFooterHint.Text = isEn
                        ? "Review completion due must be at least 3 days after invitation response due."
                        : "Hạn nộp phiếu phải sau hạn trả lời ít nhất 3 ngày.";
                }
                else if (hasNewReviewer)
                {
                    lblFooterHint.Text = isEn
                        ? "The list includes a reviewer who did not review the previous round. Submit it to the Editor-in-Chief before creating invitations."
                        : "Danh sách có chuyên gia mới ngoài vòng 1: cần gửi Tổng biên tập phê duyệt trước khi phát lời mời.";
                    if (txtReason.Text.Trim().Length < 10)
                        lblFooterHint.Text += isEn ? " Enter a reason of at least 10 characters." : " Nhập lý do ít nhất 10 ký tự.";
                }
                else
                {
                    lblFooterHint.Text = isEn
                        ? "Roster is valid. Click to save or submit to Editor-in-Chief."
                        : "Danh sách đã đủ thông tin. Bấm Lưu hoặc Gửi duyệt.";
                }
            }
        }
        lblFooterHint.Visible = !string.IsNullOrWhiteSpace(lblFooterHint.Text);
    }

    private void BtnPrimaryPropose_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RereviewAssignmentRecovery.None || _snapshot == null) return;
        var permissions = RereviewAssignmentService.GetPermissions(_snapshot);
        if (!permissions.CanPropose) return;

        bool isEn = LanguageService.CurrentLanguage == "en";

        int r1 = GetSelectedReviewerId(cboReviewer1);
        int r2 = GetSelectedReviewerId(cboReviewer2);

        if (r1 <= 0 || r2 <= 0)
        {
            SetInputError(r1<=0?cboReviewer1:cboReviewer2,isEn
                ? "Please select both Primary Reviewer 1 and Primary Reviewer 2."
                : "Chọn đủ 2 người phản biện mời trước.");
            return;
        }

        if (CheckDuplicateReviewers(silent: false)) return;

        if (dtpCompletionDue.Value.Date < dtpResponseDue.Value.Date.AddDays(3))
        {
            SetInputError(dtpCompletionDue,isEn
                ? "Review completion due must be at least 3 days after invitation response due."
                : "Hạn nộp phiếu phải sau hạn trả lời ít nhất 3 ngày.");
            return;
        }

        var today=TimeZoneHelper.VietnamToday;
        if(dtpResponseDue.Value.Date<today||dtpResponseDue.Value.Date>today.AddDays(180))
        {SetInputError(dtpResponseDue,isEn?"Response deadline must be within the next 180 days.":"Hạn trả lời phải từ hôm nay đến 180 ngày tới.");return;}
        if(dtpCompletionDue.Value.Date>today.AddDays(365))
        {SetInputError(dtpCompletionDue,isEn?"Review deadline must be within the next 365 days.":"Hạn nộp phiếu không được quá 365 ngày tới.");return;}
        var draft = Draft;
        if(draft.ReviewerIds.Any(id=>!_snapshot.Candidates.Any(c=>c.ReviewerId==id&&c.CanSelect)))
        {SetInputError(cboReviewer1,isEn?"Select eligible reviewers.":"Chọn người phản biện đủ điều kiện.");return;}
        bool hasNewReviewer = draft.ReviewerIds.Any(id =>
        {
            var candidate = _snapshot.Candidates?.FirstOrDefault(c => c.ReviewerId == id);
            return candidate != null && !candidate.PreviousReviewer;
        });

        if (hasNewReviewer)
        {
            if (string.IsNullOrWhiteSpace(draft.Reason) || draft.Reason.Length < 10)
            {
                SetInputError(txtReason,isEn
                    ? "Please enter a proposal reason of at least 10 characters for new reviewers."
                    : "Nhập lý do đề xuất người phản biện mới (ít nhất 10 ký tự).");
                txtReason.Focus();
                return;
            }

            if (draft.Reason.Length > 2000)
            {
                SetInputError(txtReason,isEn ? "Reason cannot exceed 2000 characters." : "Lý do không được quá 2000 ký tự.");
                txtReason.Focus();
                return;
            }
        }

        var savedSnapshot = _snapshot;
        using var dlg = new FrmXacNhanPhanCongTaiPhanBien(_snapshot, draft, "Propose");

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, savedSnapshot)
            && AssignmentConfirmationCurrent(savedSnapshot, draft) && RereviewAssignmentService.GetPermissions(savedSnapshot).CanPropose)
        {
            SetError(null);
            ProposeRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BtnInvite_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RereviewAssignmentRecovery.None || _snapshot == null) return;
        var permissions = RereviewAssignmentService.GetPermissions(_snapshot);
        if (!permissions.CanInvite) return;

        var currentDraft = Draft;
        bool draftMatchesPlan = _snapshot.Plan != null
            && _snapshot.Plan.ReviewerIds.SequenceEqual(currentDraft.ReviewerIds)
            && _snapshot.Plan.ResponseDue.Date == currentDraft.ResponseDue.Date
            && _snapshot.Plan.CompletionDue.Date == currentDraft.CompletionDue.Date
            && string.Equals(_snapshot.Plan.Reason.Trim(), currentDraft.Reason, StringComparison.Ordinal);

        if (!draftMatchesPlan)
        {
            SetError(LanguageService.CurrentLanguage == "en"
                ? "Roster or deadlines modified. Please save/submit proposal before creating invitations."
                : "Danh sách hoặc thời hạn đã đổi. Lưu hoặc gửi duyệt lại trước khi tạo lời mời.");
            return;
        }

        var savedSnapshot = _snapshot;
        using var dlg = new FrmXacNhanPhanCongTaiPhanBien(_snapshot, currentDraft, "Invite");

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, savedSnapshot)
            && AssignmentConfirmationCurrent(savedSnapshot, currentDraft) && RereviewAssignmentService.GetPermissions(savedSnapshot).CanInvite)
        {
            SetError(null);
            InviteRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BtnApprove_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RereviewAssignmentRecovery.None || _snapshot == null) return;
        var permissions = RereviewAssignmentService.GetPermissions(_snapshot);
        if (!permissions.CanApprove) return;

        var savedSnapshot = _snapshot;
        var savedDraft = Draft;
        using var dlg = new FrmXacNhanPhanCongTaiPhanBien(_snapshot, savedDraft, "Approve");

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, savedSnapshot)
            && AssignmentConfirmationCurrent(savedSnapshot, savedDraft) && RereviewAssignmentService.GetPermissions(savedSnapshot).CanApprove)
        {
            SetError(null);
            ApproveRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BtnReturn_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RereviewAssignmentRecovery.None || _snapshot == null) return;
        var permissions = RereviewAssignmentService.GetPermissions(_snapshot);
        if (!permissions.CanReturn) return;

        string returnReason = txtReason.Text.Trim();
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (string.IsNullOrWhiteSpace(returnReason) || returnReason.Length < 10)
        {
            SetInputError(txtReason,isEn
                ? "Please enter a return reason of at least 10 characters."
                : "Nhập lý do trả lại cho Biên tập viên (ít nhất 10 ký tự).");
            txtReason.Focus();
            return;
        }

        if (returnReason.Length > 2000)
        {
            SetInputError(txtReason,isEn ? "Reason cannot exceed 2000 characters." : "Lý do không được quá 2000 ký tự.");
            txtReason.Focus();
            return;
        }

        var savedSnapshot = _snapshot;
        var savedDraft = Draft;
        using var dlg = new FrmXacNhanPhanCongTaiPhanBien(_snapshot, savedDraft, "Return");

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, savedSnapshot)
            && AssignmentConfirmationCurrent(savedSnapshot, savedDraft) && RereviewAssignmentService.GetPermissions(savedSnapshot).CanReturn)
        {
            SetError(null);
            ReturnRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool AssignmentConfirmationCurrent(RereviewAssignmentSnapshot snapshot, RereviewAssignmentDraft confirmed)
    {
        var current = Draft;
        return AuthService.IsLoggedIn && !_isBusy && _recovery == RereviewAssignmentRecovery.None && RereviewAssignmentService.IsCurrent(snapshot)
            && current.ReviewerIds.SequenceEqual(confirmed.ReviewerIds) && current.ResponseDue == confirmed.ResponseDue
            && current.CompletionDue == confirmed.CompletionDue && current.Reason == confirmed.Reason;
    }

    #endregion
}
