using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmQuyetDinhBanSua : Form, IRevisionDecisionView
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
#pragma warning disable CS0067
    public event EventHandler? SaveProposalRequested;
    public event EventHandler? SubmitRequested;
#pragma warning restore CS0067
    public event EventHandler? DecideRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    #endregion

    #region Public Properties (IRevisionDecisionView)

    public int? SelectedFileId => _selectedFileId;

    public RevisionProposalDraft ProposalDraft => new(string.Empty, string.Empty);

    public RevisionDecisionDraft DecisionDraft => BuildDecisionDraft();

    #endregion

    #region Constructor & Lifecycle

    public FrmQuyetDinhBanSua()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        ConfigureSupplementalEntry();

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableRevisionDecision();
        QL_TapChi_WinForms.UI.Styles.EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage),
            (pnlRereviewNoticeBanner,lblRereviewNotice),(pnlStaleBanner,lblStaleNotice));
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

        btnHistory.Click += (s, e) => OpenHistoryDialog();
        btnDecide.Click += BtnDecide_Click;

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
        bool sameProposal=_snapshot?.Proposal?.Id==snapshot.Proposal?.Id&&_snapshot?.Proposal?.Evidence.SubmissionId==snapshot.Proposal?.Evidence.SubmissionId;
        preserveDraft&=sameProposal;
        if(!sameProposal){_selectedFileId=null;dgvSourceReviews.CurrentCell=null;dgvSourceReviews.ClearSelection();}
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        PopulateDecisionCombo();
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblArticleStatus.Text = TranslateStatus(snapshot.ArticleStatus);
        lblRevisionRound.Text = RevisionDecisionRoundCaption(snapshot);

        lblArticleTitle.Text = snapshot.Proposal?.Evidence.Title ?? snapshot.Title;

        RenderEvidence();

        if (preserveDraft)
        {
            // Preserve user-entered draft values
        }
        else
        {
            if (snapshot.Proposal?.Decision?.Draft != null)
            {
                var d = snapshot.Proposal.Decision.Draft;
                SetSelectedDecisionCode(d.Decision);
                txtInternalReason.Text = d.InternalReason ?? string.Empty;
                txtAuthorNotice.Text = d.AuthorNotice ?? string.Empty;
                if (d.RevisionScope == "Major") rdoScopeMajor.Checked = true;
                else rdoScopeMinor.Checked = true;

                if (d.RevisionDue.HasValue && d.RevisionDue.Value >= dtpRevisionDue.MinDate&&d.RevisionDue.Value<=dtpRevisionDue.MaxDate)
                {
                    dtpRevisionDue.Value = d.RevisionDue.Value;
                }
                else
                {
                    dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);
                }

                if (d.RereviewRequired == true) rdoRereviewYes.Checked = true;
                else rdoRereviewNo.Checked = true;

                txtRereviewInstructions.Text = d.RereviewInstructions ?? string.Empty;
                UpdateDecisionFormVisibility();
            }
            else
            {
                SetSelectedDecisionCode(string.Empty);
                txtInternalReason.Text = string.Empty;
                txtAuthorNotice.Text = string.Empty;
                rdoScopeMinor.Checked = true;
                dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);
                rdoRereviewYes.Checked = false;
                rdoRereviewNo.Checked = false;
                txtRereviewInstructions.Text = string.Empty;
                UpdateDecisionFormVisibility();
            }
        }

        btnHistory.Text = isEn ? "View proposals" : "Xem tờ trình";

        PopulateDecisionCombo();
        UpdateControlPermissions();
        UpdateRecoveryUi();
        if (!preserveDraft && IsHandleCreated) BeginInvoke(new Action(() => {
            if (!IsDisposed) { pnlScrollContainer.AutoScrollPosition = Point.Empty; ActiveControl = btnHistory; }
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

        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;
        pnlStaleBanner.Visible = false;
        pnlRereviewNoticeBanner.Visible = false;

        lblBtvMeta.Text = "—";
        txtBtvSummary.Text = string.Empty;
        txtAuthorSummary.Text = string.Empty;
        txtCheckFindings.Text = string.Empty;
        lblCheckMeta.Text = "—";

        _isBindingFiles = true;
        try { dgvFiles.Rows.Clear(); } finally { _isBindingFiles = false; }
        dgvSourceReviews.Rows.Clear();

        SetSelectedDecisionCode(string.Empty);
        txtInternalReason.Text = string.Empty;
        txtAuthorNotice.Text = string.Empty;
        txtRereviewInstructions.Text = string.Empty;
        rdoScopeMinor.Checked = true;
        rdoRereviewYes.Checked = false;
        rdoRereviewNo.Checked = false;
        UpdateDecisionFormVisibility();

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
                    ? "The prior decision request outcome is not confirmed. Click 'Retry' to check this request."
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
        if (_isBusy || dgvSourceReviews.CurrentRow?.Tag is not RevisionSourceReview review || _snapshot?.Proposal == null
            || !RevisionDecisionService.GetPermissions(_snapshot).CanView)
            return;

        using var dlg = new FrmNhanXetNguonBanSua(review, _snapshot.Proposal!.Evidence.SourceReviewRound);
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

    private void BtnDecide_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RevisionDecisionRecovery.None || _snapshot == null) return;
        if (!CanSaveSelectedDecision()) return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        string decision = GetSelectedDecisionCode();

        if (string.IsNullOrEmpty(decision))
        {
            SetError(isEn ? "Please select an Editor-in-Chief decision." : "Vui lòng chọn quyết định của Tổng biên tập.");
            cboDecision.ShowForCorrection();
            return;
        }

        if (!_snapshot.EvidenceCurrent && decision != "ReturnToEditor")
        {
            SetError(isEn
                ? "Dossier evidence has changed. Only returning to Editor is permitted."
                : "Hồ sơ đã thay đổi. Chỉ có thể trả lại Biên tập viên để bổ sung.");
            return;
        }

        string internalReason = txtInternalReason.Text.Trim();
        if (internalReason.Length < 10)
        {
            SetError(isEn
                ? "Internal basis/reasoning must be at least 10 characters."
                : "Vui lòng nhập căn cứ nội bộ và lý do tối thiểu 10 ký tự.");
            txtInternalReason.Focus();
            return;
        }
        if (internalReason.Length > 4000)
        {
            SetError(isEn
                ? "Internal basis/reasoning cannot exceed 4000 characters."
                : "Căn cứ nội bộ và lý do không được vượt quá 4000 ký tự.");
            txtInternalReason.Focus();
            return;
        }

        if (decision is "Accept" or "Reject" or "RequestRevision")
        {
            string notice = txtAuthorNotice.Text.Trim();
            if (notice.Length < 10)
            {
                SetError(isEn
                    ? "Decision notification letter to author must be at least 10 characters."
                    : "Nội dung quyết định gửi tác giả phải có tối thiểu 10 ký tự.");
                txtAuthorNotice.Focus();
                return;
            }
            if (notice.Length > 2000)
            {
                SetError(isEn
                    ? "Decision notification letter cannot exceed 2000 characters."
                    : "Nội dung quyết định gửi tác giả không được vượt quá 2000 ký tự.");
                txtAuthorNotice.Focus();
                return;
            }
        }

        if (decision == "RequestRevision")
        {
            if (!rdoRereviewYes.Checked && !rdoRereviewNo.Checked)
            {
                SetError(isEn ? "Select whether re-review is required." : "Vui lòng chọn có hoặc không yêu cầu tái phản biện.");
                return;
            }
            if (!rdoScopeMinor.Checked && !rdoScopeMajor.Checked)
            {
                SetError(isEn ? "Please select revision scope (Minor or Major)." : "Vui lòng chọn phạm vi Chỉnh sửa nhỏ hoặc Chỉnh sửa lớn.");
                return;
            }

            if (dtpRevisionDue.Value.Date <= TimeZoneHelper.VietnamToday)
            {
                SetError(isEn ? "Revision due date must be in the future." : "Hạn nộp bản sửa phải là một ngày trong tương lai.");
                dtpRevisionDue.Focus();
                return;
            }

            if (rdoScopeMajor.Checked && !rdoRereviewYes.Checked)
            {
                SetError(isEn
                    ? "Major revision strictly requires a re-review round."
                    : "Chỉnh sửa lớn bắt buộc phải tổ chức tái phản biện.");
                return;
            }

            if (rdoRereviewYes.Checked)
            {
                string inst = txtRereviewInstructions.Text.Trim();
                if (inst.Length < 10)
                {
                    SetError(isEn
                        ? "Re-review scope & instructions must be at least 10 characters."
                        : "Vui lòng nhập phạm vi và chỉ đạo tái phản biện tối thiểu 10 ký tự.");
                    txtRereviewInstructions.Focus();
                    return;
                }
                if (inst.Length > 4000)
                {
                    SetError(isEn
                        ? "Re-review instructions cannot exceed 4000 characters."
                        : "Chỉ đạo tái phản biện không được vượt quá 4000 ký tự.");
                    txtRereviewInstructions.Focus();
                    return;
                }
            }
        }
        else if (decision == "RequireRereview")
        {
            string inst = txtRereviewInstructions.Text.Trim();
            if (inst.Length < 10)
            {
                SetError(isEn
                    ? "Re-review scope & instructions must be at least 10 characters."
                    : "Vui lòng nhập phạm vi và chỉ đạo tái phản biện tối thiểu 10 ký tự.");
                txtRereviewInstructions.Focus();
                return;
            }
            if (inst.Length > 4000)
            {
                SetError(isEn
                    ? "Re-review instructions cannot exceed 4000 characters."
                    : "Chỉ đạo tái phản biện không được vượt quá 4000 ký tự.");
                txtRereviewInstructions.Focus();
                return;
            }
        }

        var draft = BuildDecisionDraft();
        var submittedSnapshot = _snapshot;
        using var dlg = new FrmXacNhanToTrinhBanSua(
            "Decide",
            submittedSnapshot,
            null,
            draft
        );

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, submittedSnapshot)
            && RevisionDecisionService.IsCurrent(submittedSnapshot) && AuthService.IsLoggedIn
            && !_isBusy && _recovery == RevisionDecisionRecovery.None && DecisionDraft == draft && CanSaveSelectedDecision())
        {
            SetError(null);
            DecideRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private static string TranslateStatus(string status) => LanguageService.TranslateStatus(status);

    #endregion
}
