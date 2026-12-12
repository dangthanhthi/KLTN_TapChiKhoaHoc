using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmKiemTraBanSua : Form, IRevisionIntakeView, IRevisionIntakeContinuationView
{
    #region Fields

    private RevisionIntakeSnapshot? _snapshot;
    private RevisionIntakeRecovery _recovery = RevisionIntakeRecovery.None;
    private bool _isBusy;
    private int? _selectedFileId;
    private string _activeFileFilter = "Current"; // "Current", "All", "History"
    private Action? _languageChangedHandler;
    private bool _isBindingFiles;

    #endregion

    #region Public Events (IRevisionIntakeView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? SaveCheckRequested;
    public event EventHandler? SaveAndOpenProposalRequested;
    public event EventHandler? OpenProposalRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    #endregion

    #region Public Properties (IRevisionIntakeView)

    public int? SelectedFileId => _selectedFileId;

    public RevisionIntakeDraft Draft => new(
        chkFilesChecked.Checked,
        chkResponseChecked.Checked,
        chkCommentsCompared.Checked,
        GetSelectedOutcomeCode(),
        txtFindings.Text?.Trim() ?? string.Empty
    );

    #endregion

    #region Constructor & Lifecycle

    public FrmKiemTraBanSua()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableRevisionIntake();
        QL_TapChi_WinForms.UI.Styles.EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage),
            (pnlMissingBanner,lblMissingNotice),(pnlNextStepBanner,lblNextStep));
    }

    private void WireEventHandlers()
    {
        // Header
        btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
        btnClose.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => { if (!_isBusy && _recovery == RevisionIntakeRecovery.RetryPending) RetryRequested?.Invoke(this, EventArgs.Empty); };

        // Files
        btnFileFilterCurrent.Click += (s, e) => SwitchFileFilter("Current");
        btnFileFilterAll.Click += (s, e) => SwitchFileFilter("All");
        btnFileFilterHistory.Click += (s, e) => SwitchFileFilter("History");

        dgvFiles.CurrentCellChanged += DgvFiles_SelectionChanged;
        dgvFiles.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0 && btnOpenFile.Enabled)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnOpenFile.Click += (s, e) => { if (btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnDownloadFile.Click += (s, e) => { if (btnDownloadFile.Enabled) DownloadFileRequested?.Invoke(this, EventArgs.Empty); };

        // Reviews
        dgvSourceReviews.CurrentCellChanged += (s, e) => UpdateControlPermissions();
        dgvSourceReviews.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenReviewDialog(); };
        btnViewReview.Click += (s, e) => OpenReviewDialog();

        // Findings Counter
        txtFindings.TextChanged += (s, e) => UpdateFindingsCounter();

        // Footer Actions
        btnViewHistory.Click += (s, e) => OpenHistoryDialog();
        btnSaveCheck.Click += BtnSaveCheck_Click;
        btnSaveAndOpenProposal.Click += (_, _) => RequestSaveCheck(true);
        btnOpenProposal.Click += (_, _) => { if (btnOpenProposal.Enabled) OpenProposalRequested?.Invoke(this, EventArgs.Empty); };
        foreach (var check in new[] { chkFilesChecked, chkResponseChecked, chkCommentsCompared })
            check.CheckedChanged += (_, _) => UpdateProposalContinuation();
        cboOutcome.SelectedIndexChanged += (_, _) => UpdateProposalContinuation();
        txtFindings.TextChanged += (_, _) => UpdateProposalContinuation();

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

    #endregion

    #region IRevisionIntakeView Implementation

    public void BindSnapshot(RevisionIntakeSnapshot snapshot, bool preserveDraft = false)
    {
        if(!RevisionIntakeService.IsCurrent(snapshot)){ClearSnapshot();SetError(LanguageService.CurrentLanguage=="en"?"The dossier session has changed. Reopen it.":"Hồ sơ đã thay đổi. Hãy mở lại để cập nhật.");return;}
        bool sameSubmission=_snapshot?.SubmissionId==snapshot.SubmissionId;
        preserveDraft&=sameSubmission;
        if(!sameSubmission)_selectedFileId=null;
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        bool isEn = LanguageService.CurrentLanguage == "en";

        // Header metadata
        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblArticleStatus.Text = TranslateStatus(snapshot.ArticleStatus);
        lblRevisionRound.Text=RevisionRoundCaption(snapshot);

        if (snapshot.ReceivedAt.HasValue)
        {
            var local = snapshot.ReceivedAt.Value.ToVietnamTime();
            lblReceivedAt.Text = isEn ? $"Received: {local:dd/MM/yyyy HH:mm}" : $"Ngày nhận: {local:dd/MM/yyyy HH:mm}";
        }
        else
        {
            lblReceivedAt.Text = isEn ? "Received: —" : "Ngày nhận: —";
        }

        lblArticleTitle.Text = snapshot.Title ?? string.Empty;

        // Next Step Banner
        if (!string.IsNullOrWhiteSpace(snapshot.Access?.NextStepReason))
        {
            pnlNextStepBanner.Visible = true;
            lblNextStep.Text = NextStepText(snapshot.Access);
        }
        else
        {
            pnlNextStepBanner.Visible = false;
        }

        // Missing Items Banner
        if (snapshot.MissingItems != null && snapshot.MissingItems.Count > 0)
        {
            pnlMissingBanner.Visible = true;
            lblMissingNotice.Text = isEn
                ? $"Unverified items: {string.Join(", ", snapshot.MissingItems)}"
                : $"Hồ sơ còn thiếu thông tin cần kiểm tra: {string.Join(", ", snapshot.MissingItems)}";
        }
        else
        {
            pnlMissingBanner.Visible = false;
        }

        // Author Summary
        txtAuthorSummary.Text = !string.IsNullOrWhiteSpace(snapshot.Summary)
            ? snapshot.Summary
            : (isEn ? "(No author revision summary provided)" : "(Tác giả không ghi tóm tắt giải trình)");

        // Source Reviews & Decisions
        RenderSourceReviewsGrid();
        RenderDecisions();

        // Files & Pinned Summary
        if (preserveDraft && _selectedFileId.HasValue && !snapshot.Files.Any(f => f.FileId == _selectedFileId.Value))
        {
            _selectedFileId = null;
        }
        RenderFilesGrid();
        UpdatePinnedFilesSummary();

        // Check & Draft binding
        if (preserveDraft)
        {
            // Keep existing input
        }
        else
        {
            // Prompt requirement: "dùng kết quả mới nhất của Checks cùng SubmissionId, nếu chưa có thì bỏ chọn hết/nhận xét rỗng; kết quả bản trước chỉ nằm lịch sử"
            var latestCheck = snapshot.SubmissionId.HasValue
                ? snapshot.Checks?.Where(c => c.SubmissionId == snapshot.SubmissionId.Value).OrderByDescending(c => c.AtUtc).FirstOrDefault()
                : null;

            if (latestCheck != null)
            {
                chkFilesChecked.Checked = latestCheck.Draft.FilesChecked;
                chkResponseChecked.Checked = latestCheck.Draft.ResponseChecked;
                chkCommentsCompared.Checked = latestCheck.Draft.CommentsCompared;
                SetSelectedOutcomeCode(latestCheck.Draft.Outcome);
                txtFindings.Text = latestCheck.Draft.Findings ?? string.Empty;
            }
            else
            {
                chkFilesChecked.Checked = false;
                chkResponseChecked.Checked = false;
                chkCommentsCompared.Checked = false;
                cboOutcome.SelectedIndex = 0;
                txtFindings.Text = string.Empty;
            }
        }

        btnViewHistory.Text = isEn
            ? $"Revision Check History ({snapshot.Checks?.Count ?? 0})"
            : $"Xem lịch sử kiểm tra ({snapshot.Checks?.Count ?? 0})";

        UpdateControlPermissions();
        UpdateRecoveryUi();
        if (!preserveDraft) _workspaceDraft.Accept(Draft);
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        _workspaceDraft.Clear();
        _snapshot = null;
        foreach (var dialog in OwnedForms) { dialog.DialogResult = DialogResult.Cancel; dialog.Close(); }
        _recovery = RevisionIntakeRecovery.None;
        _selectedFileId = null;

        lblArticleCode.Text = "—";
        lblArticleStatus.Text = "—";
        lblRevisionRound.Text = "—";
        lblReceivedAt.Text = "—";
        lblArticleTitle.Text = LanguageService.CurrentLanguage == "en" ? "No article loaded." : "Chưa tải bản thảo.";
        lblRoleNotice.Text = string.Empty;
        lblRoleNotice.Visible = false;

        pnlNextStepBanner.Visible = false;
        pnlMissingBanner.Visible = false;
        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;

        txtAuthorSummary.Text = string.Empty;
        txtDecisions.Text = string.Empty;

        _isBindingFiles = true;
        try { dgvFiles.Rows.Clear(); } finally { _isBindingFiles = false; }
        dgvSourceReviews.Rows.Clear();
        UpdatePinnedFilesSummary();

        chkFilesChecked.Checked = false;
        chkResponseChecked.Checked = false;
        chkCommentsCompared.Checked = false;
        cboOutcome.SelectedIndex = 0;
        txtFindings.Text = string.Empty;

        btnViewHistory.Text = LanguageService.CurrentLanguage == "en"
            ? "Revision Check History (0)"
            : "Xem lịch sử kiểm tra (0)";

        UpdateControlPermissions();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        btnReload.Enabled = !busy;
        btnRetry.Enabled = !busy && _recovery == RevisionIntakeRecovery.RetryPending;
        UseWaitCursor = busy;

        UpdateControlPermissions();
    }

    public void SetRecovery(RevisionIntakeRecovery recovery)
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

    #region Action & Dialog Helpers

    private void UpdateRecoveryUi()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        switch (_recovery)
        {
            case RevisionIntakeRecovery.RetryPending:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The prior check request outcome is not confirmed. Click 'Retry' to check this request."
                    : "Chưa xác nhận kết quả lưu của yêu cầu trước. Bấm 'Thử lại' để gửi lại yêu cầu này.";
                btnRetry.Visible = true;
                btnRetry.Enabled = !_isBusy;
                break;

            case RevisionIntakeRecovery.ReloadRequired:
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
        if (_isBusy || dgvSourceReviews.CurrentRow?.Tag is not RevisionSourceReview review || _snapshot == null||!RevisionIntakeService.GetPermissions(_snapshot).CanView)
            return;

        using var dlg = new FrmNhanXetNguonBanSua(review, _snapshot.SourceReviewRound);
        dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
    }

    private void OpenHistoryDialog()
    {
        if (!QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.HistoryEnabled) return;
        if (_isBusy || _snapshot == null||!RevisionIntakeService.GetPermissions(_snapshot).CanView) return;

        using var dlg = new FrmLichSuKiemTraBanSua(
            _snapshot.ArticleId,
            _snapshot.ArticleCode ?? $"#{_snapshot.ArticleId}",
            _snapshot.RevisionNumber,
            _snapshot.Checks ?? Array.Empty<RevisionIntakeCheck>(),
            _snapshot.SubmissionId
        );
        dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
    }

    private void BtnSaveCheck_Click(object? sender, EventArgs e)
        => RequestSaveCheck(false);

    private void RequestSaveCheck(bool openProposal)
    {
        if (_isBusy || _recovery != RevisionIntakeRecovery.None || _snapshot == null
            || !RevisionIntakeService.GetPermissions(_snapshot).CanSaveCheck)
            return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        string outcome = GetSelectedOutcomeCode();

        if (string.IsNullOrEmpty(outcome))
        {
            SetError(isEn ? "Please select a comparison outcome." : "Vui lòng chọn kết luận đối chiếu.");
            cboOutcome.ShowForCorrection();
            return;
        }

        if (outcome == "Complete" && (!chkFilesChecked.Checked || !chkResponseChecked.Checked || !chkCommentsCompared.Checked))
        {
            SetError(isEn
                ? "To conclude as 'Fully addressed / Complete', all three verification checkboxes must be checked."
                : "Để kết luận 'Đã đối chiếu đủ nội dung', bắt buộc phải xác nhận đủ cả 3 mục đối chiếu.");
            return;
        }

        string findings = txtFindings.Text.Trim();
        if (findings.Length < 10)
        {
            SetError(isEn
                ? "Please enter detailed findings of at least 10 characters."
                : "Vui lòng nhập nhận xét đối chiếu tối thiểu 10 ký tự.");
            txtFindings.Focus();
            return;
        }

        if (findings.Length > 4000)
        {
            SetError(isEn
                ? "Findings cannot exceed 4000 characters."
                : "Nhận xét không được vượt quá 4000 ký tự.");
            txtFindings.Focus();
            return;
        }

        // Open Confirmation Dialog
        var confirmedSnapshot = _snapshot;
        var confirmedDraft = Draft;
        using var confirmDlg = new FrmXacNhanKiemTraBanSua(
            confirmedSnapshot,
            confirmedDraft
        );

        if (confirmDlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, confirmedSnapshot)
            && RevisionIntakeService.IsCurrent(confirmedSnapshot) && AuthService.IsLoggedIn
            && !_isBusy && _recovery == RevisionIntakeRecovery.None
            && RevisionIntakeService.GetPermissions(confirmedSnapshot).CanSaveCheck && Draft == confirmedDraft)
        {
            SetError(null);
            if (openProposal) SaveAndOpenProposalRequested?.Invoke(this, EventArgs.Empty);
            else SaveCheckRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private static string TranslateStatus(string status)
    {
        return LanguageService.TranslateStatus(status);
    }

    #endregion
}
