using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmToTrinhBanSua : Form, IRevisionDecisionView
{
    #region Fields

    private RevisionDecisionSnapshot? _snapshot;
    private RevisionDecisionRecovery _recovery = RevisionDecisionRecovery.None;
    private bool _isBusy;
    private int? _selectedFileId;
    private Action? _languageChangedHandler;
    private bool _isBindingFiles;

    #endregion

    #region Public Events (IRevisionDecisionView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? SaveProposalRequested;
    public event EventHandler? SubmitRequested;
#pragma warning disable CS0067
    public event EventHandler? DecideRequested;
#pragma warning restore CS0067
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    #endregion

    #region Public Properties (IRevisionDecisionView)

    public int? SelectedFileId => _selectedFileId;

    public RevisionProposalDraft ProposalDraft => new(
        GetSelectedRecommendationCode(),
        txtProposalSummary.Text?.Trim() ?? string.Empty
    );

    public RevisionDecisionDraft DecisionDraft => new(string.Empty, string.Empty, string.Empty);

    #endregion

    #region Constructor & Lifecycle

    public FrmToTrinhBanSua()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        ConfigureSupplementalEntry();

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableRevisionProposal();
        QL_TapChi_WinForms.UI.Styles.EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage),
            (pnlPendingBanner,lblPendingNotice),(pnlReturnBanner,lblReturnNotice));
    }

    private void WireEventHandlers()
    {
        btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
        btnClose.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => { if (!_isBusy && _recovery == RevisionDecisionRecovery.RetryPending) RetryRequested?.Invoke(this, EventArgs.Empty); };

        dgvFiles.CurrentCellChanged += DgvFiles_SelectionChanged;
        dgvFiles.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };

        btnOpenFile.Click += (s, e) => { if (btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnDownloadFile.Click += (s, e) => { if (btnDownloadFile.Enabled) DownloadFileRequested?.Invoke(this, EventArgs.Empty); };

        dgvSourceReviews.CurrentCellChanged += (s, e) => UpdateControlPermissions();
        dgvSourceReviews.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenReviewDialog(); };
        btnViewReview.Click += (s, e) => OpenReviewDialog();

        txtProposalSummary.TextChanged += (s, e) => UpdateSummaryCounter();

        btnHistory.Click += (s, e) => OpenHistoryDialog();
        btnSaveProposal.Click += BtnSaveProposal_Click;
        btnSubmit.Click += BtnSubmit_Click;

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

    #region IRevisionDecisionView Implementation

    public void BindSnapshot(RevisionDecisionSnapshot snapshot, bool preserveDraft = false)
    {
        if(!RevisionDecisionService.IsCurrent(snapshot)){ClearSnapshot();SetError(LanguageService.CurrentLanguage=="en"?"Source or session changed. Close and reopen the dossier.":"Tài liệu hoặc thông tin đăng nhập đã thay đổi. Đóng và mở lại hồ sơ.");return;}
        bool sameSubmission=_snapshot?.Intake.SubmissionId==snapshot.Intake.SubmissionId;
        preserveDraft&=sameSubmission;
        if(!sameSubmission){_selectedFileId=null;dgvSourceReviews.CurrentCell=null;dgvSourceReviews.ClearSelection();}
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblArticleStatus.Text = TranslateStatus(snapshot.ArticleStatus);
        lblRevisionRound.Text = RevisionProposalRoundCaption(snapshot);

        lblArticleTitle.Text = snapshot.Title ?? string.Empty;

        txtAuthorSummary.Text = !string.IsNullOrWhiteSpace(snapshot.Intake?.Summary)
            ? snapshot.Intake.Summary
            : (isEn ? "(No author revision summary provided)" : "(Tác giả không ghi tóm tắt giải trình)");

        RenderFilesGrid();
        RenderSourceReviewsGrid();
        RenderLatestCheck();

        if (preserveDraft)
        {
            // Keep current inputs
        }
        else
        {
            // "Bản mới không lấy tờ trình bản trước làm nháp mặc định."
            // Bind existing proposal draft if one exists for current session
            // A proposal from an earlier review round (e.g. the one that asked for re-review) is shown read-only,
            // but a new editable proposal for the next round starts empty.
            if (snapshot.Proposal is { Draft: not null } proposal && snapshot.Intake is { } intake
                && proposal.Evidence.SubmissionId == intake.SubmissionId
                && (proposal.Evidence.SourceReviewRound == intake.SourceReviewRound
                    || !RevisionDecisionService.GetPermissions(snapshot).CanSaveProposal))
            {
                SetSelectedRecommendationCode(snapshot.Proposal.Draft.Recommendation);
                txtProposalSummary.Text = snapshot.Proposal.Draft.Summary ?? string.Empty;
            }
            else
            {
                SetSelectedRecommendationCode(string.Empty);
                txtProposalSummary.Text = string.Empty;
            }
        }

        btnHistory.Text = isEn ? "View proposals" : "Xem tờ trình";

        UpdateControlPermissions();
        UpdateRecoveryUi();
        if (!preserveDraft && IsHandleCreated) BeginInvoke(new Action(() => {
            if (!IsDisposed) { pnlScrollContainer.AutoScrollPosition = Point.Empty; ActiveControl = btnReload; }
        }));
        if (!preserveDraft) _workspaceDraft.Accept(new { ProposalDraft, DecisionDraft });
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        _workspaceDraft.Clear();
        _snapshot = null;
        _recovery = RevisionDecisionRecovery.None;
        _selectedFileId = null;

        // Close all owned dialogs (sub-forms) per contract rule
        foreach (Form owned in OwnedForms.ToArray())
        {
            owned.DialogResult = DialogResult.Cancel;
            owned.Close();
        }

        lblArticleCode.Text = "—";
        lblArticleStatus.Text = "—";
        lblRevisionRound.Text = "—";
        lblArticleTitle.Text = LanguageService.CurrentLanguage == "en" ? "No article loaded." : "Chưa tải bản thảo.";

        pnlPendingBanner.Visible = false;
        pnlReturnBanner.Visible = false;
        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;

        txtAuthorSummary.Text = string.Empty;
        txtCheckFindings.Text = string.Empty;
        lblCheckMeta.Text = "—";

        _isBindingFiles = true;
        try { dgvFiles.Rows.Clear(); } finally { _isBindingFiles = false; }
        dgvSourceReviews.Rows.Clear();

        SetSelectedRecommendationCode(string.Empty);
        txtProposalSummary.Text = string.Empty;

        UpdateControlPermissions();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        btnReload.Enabled = !busy;
        btnClose.Enabled=!busy;
        btnRetry.Enabled = !busy && _recovery == RevisionDecisionRecovery.RetryPending;
        UseWaitCursor = busy;

        UpdateControlPermissions();
    }

    public void SetRecovery(RevisionDecisionRecovery recovery)
    {
        _recovery = recovery;
        UpdateRecoveryUi();
    }

    public void SetError(string? message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            lblErrorMessage.Text = "" + message;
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
            case RevisionDecisionRecovery.RetryPending:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The prior proposal request outcome is not confirmed. Click 'Retry' to check this request."
                    : "Chưa xác nhận kết quả của yêu cầu trước. Bấm 'Thử lại' để gửi lại yêu cầu này.";
                btnRetry.Visible = true;
                btnRetry.Enabled = !_isBusy;
                break;

            case RevisionDecisionRecovery.ReloadRequired:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The dossier has changed or is out of date. Close and reopen the dossier before continuing."
                    : "Hồ sơ đã thay đổi hoặc không đồng bộ. Đóng và mở lại hồ sơ để tiếp tục.";
                btnRetry.Visible = false;
                break;

            default:
                pnlRecoveryBanner.Visible = false;
                btnRetry.Visible = false;
                break;
        }

        UpdateControlPermissions();
    }

    private void OpenReviewDialog()
    {
        if (_isBusy || dgvSourceReviews.CurrentRow?.Tag is not RevisionSourceReview review || _snapshot?.Intake == null
            || !RevisionDecisionService.GetPermissions(_snapshot).CanView)
            return;

        using var dlg = new FrmNhanXetNguonBanSua(review, _snapshot.Intake.SourceReviewRound);
        dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
    }

    private void OpenHistoryDialog()
    {
        if (!QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.HistoryEnabled) return;
        if (_isBusy || _snapshot == null||!RevisionDecisionService.GetPermissions(_snapshot).CanView) return;

        using var dlg = new FrmLichSuToTrinhBanSua(
            _snapshot.History ?? Array.Empty<RevisionProposal>(),
            _snapshot.Proposal?.Id
        );
        dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
    }

    private void BtnSaveProposal_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RevisionDecisionRecovery.None || _snapshot == null) return;
        if (!RevisionDecisionService.GetPermissions(_snapshot).CanSaveProposal) return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        string rec = GetSelectedRecommendationCode();

        if (string.IsNullOrEmpty(rec))
        {
            SetError(isEn ? "Please select an editor recommendation." : "Vui lòng chọn đề xuất của Biên tập viên.");
            cboRecommendation.ShowForCorrection();
            return;
        }

        string summary = txtProposalSummary.Text.Trim();
        if (summary.Length < 10)
        {
            SetError(isEn ? "Please enter a proposal summary of at least 10 characters." : "Vui lòng nhập nội dung tổng hợp tờ trình tối thiểu 10 ký tự.");
            txtProposalSummary.Focus();
            return;
        }

        if (summary.Length > 4000)
        {
            SetError(isEn ? "Summary cannot exceed 4000 characters." : "Nội dung tổng hợp không được vượt quá 4000 ký tự.");
            txtProposalSummary.Focus();
            return;
        }

        SetError(null);
        SaveProposalRequested?.Invoke(this, EventArgs.Empty);
    }

    private void BtnSubmit_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RevisionDecisionRecovery.None || _snapshot == null) return;
        if (!RevisionDecisionService.GetPermissions(_snapshot).CanSubmit) return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        string rec = GetSelectedRecommendationCode();

        if (string.IsNullOrEmpty(rec))
        {
            SetError(isEn ? "Please select an editor recommendation." : "Vui lòng chọn đề xuất của Biên tập viên.");
            cboRecommendation.ShowForCorrection();
            return;
        }

        string summary = txtProposalSummary.Text.Trim();
        if (summary.Length < 10)
        {
            SetError(isEn ? "Please enter a proposal summary of at least 10 characters." : "Vui lòng nhập nội dung tổng hợp tờ trình tối thiểu 10 ký tự.");
            txtProposalSummary.Focus();
            return;
        }

        if (summary.Length > 4000)
        {
            SetError(isEn ? "Summary cannot exceed 4000 characters." : "Nội dung tổng hợp không được vượt quá 4000 ký tự.");
            txtProposalSummary.Focus();
            return;
        }

        var submittedSnapshot = _snapshot;
        var submittedDraft = ProposalDraft;
        using var dlg = new FrmXacNhanToTrinhBanSua(
            "Submit",
            submittedSnapshot,
            submittedDraft,
            null
        );

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, submittedSnapshot)
            && RevisionDecisionService.IsCurrent(submittedSnapshot) && AuthService.IsLoggedIn
            && !_isBusy && _recovery == RevisionDecisionRecovery.None && ProposalDraft == submittedDraft
            && RevisionDecisionService.GetPermissions(submittedSnapshot).CanSubmit)
        {
            SetError(null);
            SubmitRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private static string TranslateStatus(string status) => LanguageService.TranslateStatus(status);

    #endregion
}
