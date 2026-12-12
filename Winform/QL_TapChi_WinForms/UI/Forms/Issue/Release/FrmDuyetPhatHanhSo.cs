using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmDuyetPhatHanhSo : Form, IIssueReleaseView
{
    public event EventHandler? ReloadRequested;
    public event EventHandler? ExecuteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    private void SetInputError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private IssueReleaseSnapshot? _snapshot;
    private IssueReleaseRecovery _recovery = IssueReleaseRecovery.None;
    private bool _busy;
    private bool _rendering;
    private string? _selectedFileKey;
    private string? _errorMessage;
    private string? _outcomeMessage;
    private Form? _activeConfirmDialog;
    private Action? _languageChangedHandler;

    public IssueReleaseDraft Draft => new(GetSelectedAction(), chkContentsChecked.Checked, txtActionNote.Text.Trim());

    public string? SelectedFileKey => _selectedFileKey;

    public FrmDuyetPhatHanhSo()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        WireEventHandlers();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableRelease();
        FormClosing+=(_,e)=>{if(_busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
    }

    private void WireEventHandlers()
    {
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnReload.Click += (s, e) => ReloadRequested?.Invoke(this, EventArgs.Empty);
        btnRetry.Click += (s, e) => RetryRequested?.Invoke(this, EventArgs.Empty);

        // Action radios
        radSubmit.CheckedChanged += OnActionRadioChanged;
        radReturn.CheckedChanged += OnActionRadioChanged;
        radApprove.CheckedChanged += OnActionRadioChanged;
        radPublish.CheckedChanged += OnActionRadioChanged;

        // Dossier toggle
        radSubmissionDossier.CheckedChanged += OnDossierToggleChanged;
        radCurrentDossier.CheckedChanged += OnDossierToggleChanged;

        chkContentsChecked.CheckedChanged += (s, e) => UpdateFooterButton();
        txtActionNote.TextChanged += (s, e) =>
        {
            UpdateCounters();
            UpdateFooterButton();
        };

        // File buttons (Tab 1: Current/Submission Dossier)
        btnOpenFile.Click += (s, e) =>
        {
            if (_busy || _recovery!=IssueReleaseRecovery.None || !IssueReleaseService.GetPermissions(_snapshot).CanDownloadFile) return;
            var art = dgvArticles.CurrentRow?.Tag as IssuePreparationArticle;
            if (art != null && !string.IsNullOrEmpty(art.FileKey))
            {
                _selectedFileKey = art.FileKey;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadFile.Click += (s, e) =>
        {
            if (_busy || _recovery!=IssueReleaseRecovery.None || !IssueReleaseService.GetPermissions(_snapshot).CanDownloadFile) return;
            var art = dgvArticles.CurrentRow?.Tag as IssuePreparationArticle;
            if (art != null && !string.IsNullOrEmpty(art.FileKey))
            {
                _selectedFileKey = art.FileKey;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        // File buttons (Tab 3: Immutable History)
        btnOpenFileHistory.Click += (s, e) =>
        {
            if (_busy || _recovery!=IssueReleaseRecovery.None || !IssueReleaseService.GetPermissions(_snapshot).CanDownloadFile) return;
            var art = dgvHistoryArticles.CurrentRow?.Tag as IssuePreparationArticle;
            if (art != null && !string.IsNullOrEmpty(art.FileKey))
            {
                _selectedFileKey = art.FileKey;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadHistoryFile.Click += (s, e) =>
        {
            if (_busy || _recovery!=IssueReleaseRecovery.None || !IssueReleaseService.GetPermissions(_snapshot).CanDownloadFile) return;
            var art = dgvHistoryArticles.CurrentRow?.Tag as IssuePreparationArticle;
            if (art != null && !string.IsNullOrEmpty(art.FileKey))
            {
                _selectedFileKey = art.FileKey;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        dgvArticles.SelectionChanged += (s, e) => UpdateArticleButtons();
        dgvArticles.CurrentCellChanged += (s, e) => UpdateArticleButtons();
        dgvActions.SelectionChanged += (s, e) => RenderHistoryDetails();
        dgvHistoryArticles.SelectionChanged += (s, e) => UpdateHistoryArticleButtons();

        tabControl.SelectedIndexChanged += (s, e) => { UpdateControlPermissions(); _selectedFileKey=null; };

        btnExecute.Click += OnExecuteClicked;
    }

    private void OnActionRadioChanged(object? sender, EventArgs e)
    {
        if (!_rendering && sender is RadioButton { Checked: true })
        {
            // Reset verification checkbox when switching actions
            chkContentsChecked.Checked = false;
            if(GetSelectedAction()=="Submit")radCurrentDossier.Checked=true;
            else radSubmissionDossier.Checked=true;
            RenderDossier();
            UpdateVerificationCheckboxText();
            UpdateFooterButton();
        }
    }

    private void OnDossierToggleChanged(object? sender, EventArgs e)
    {
        if (!_rendering && sender is RadioButton { Checked: true })
        {
            // Reset verification checkbox when toggling dossier view
            chkContentsChecked.Checked = false;
            RenderDossier();
            UpdateVerificationCheckboxText();
            UpdateFooterButton();
        }
    }

    private string GetSelectedAction()
    {
        if (radPublish.Checked) return IssueReleaseService.GetPermissions(_snapshot).CanSchedule ? "Schedule" : "Publish";
        if (radApprove.Checked) return "Approve";
        if (radSubmit.Checked) return "Submit";
        if (radReturn.Checked) return "Return";
        return string.Empty;
    }

    private void OnExecuteClicked(object? sender, EventArgs e)
    {
        if (_busy || _recovery!=IssueReleaseRecovery.None || tabControl.SelectedTab==tabHistory || !ViewingActionDossier) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        if (string.IsNullOrEmpty(action))
        {
            SetError(isEn ? "Please select an editorial action." : "Vui lòng chọn cách xử lý.");
            return;
        }

        if (!chkContentsChecked.Checked)
        {
            SetInputError(chkContentsChecked,isEn
                ? "Please confirm the verification checkbox before proceeding."
                : "Vui lòng đánh dấu xác nhận đối chiếu nội dung bộ hồ sơ trước khi thực hiện.");
            chkContentsChecked.Focus();
            return;
        }

        string note = txtActionNote.Text.Trim();
        if (note.Length is < 10 or > 2000)
        {
            SetInputError(txtActionNote,isEn
                ? "Internal grounds note must be between 10 and 2000 characters."
                : "Ghi chú/căn cứ nội bộ phải từ 10 đến 2000 ký tự.");
            txtActionNote.Focus();
            return;
        }

        if (_snapshot == null || !IssueReleaseService.IsCurrent(_snapshot))
        {
            SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ.");
            return;
        }

        var access = IssueReleaseService.GetPermissions(_snapshot);
        bool permitted = action switch
        {
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Approve" => access.CanApprove,
            "Publish" => access.CanPublish,
            _ => false
        };

        if (!permitted)
        {
            SetError(isEn ? "This action is not permitted on the current dossier." : "Bạn chưa thể thực hiện thao tác này trên hồ sơ hiện tại.");
            return;
        }

        // Frozen snapshot copy of the draft
        var confirmedDraft = new IssueReleaseDraft(action, chkContentsChecked.Checked, note);

        var confirmedSnapshot=_snapshot;
        using var confirmDlg = new FrmXacNhanPhatHanhSo(_snapshot, confirmedDraft);
        _activeConfirmDialog = confirmDlg;
        var dialogResult = confirmDlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
        _activeConfirmDialog = null;

        if (dialogResult == DialogResult.OK)
        {
            // Re-verify preconditions after modal return
            if (!confirmDlg.HasCurrentConfirmation || !ReferenceEquals(_snapshot,confirmedSnapshot) || _snapshot == null || !IssueReleaseService.IsCurrent(_snapshot))
            {
                SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ.");
                return;
            }

            if (_busy || _recovery != IssueReleaseRecovery.None || tabControl.SelectedTab == tabHistory)
            {
                SetError(isEn ? "Wait for processing to finish, check the previous result, or return from history before continuing." : "Chưa thể thực hiện khi đang xử lý, chờ kiểm tra lại kết quả hoặc xem lịch sử.");
                return;
            }

            // Strictly verify all fields match confirmed draft
            if (confirmedDraft.Action != Draft.Action ||
                confirmedDraft.ContentsChecked != Draft.ContentsChecked ||
                confirmedDraft.Note != Draft.Note)
            {
                SetError(isEn ? "Draft was modified after confirmation. Please re-confirm." : "Bản nháp đã thay đổi sau khi xác nhận. Vui lòng xác nhận lại.");
                return;
            }

            var current=IssueReleaseService.GetPermissions(_snapshot);
            if (!ViewingActionDossier || !(action switch {"Submit"=>current.CanSubmit,"Return"=>current.CanReturn,"Approve"=>current.CanApprove,"Publish"=>current.CanPublish,_=>false})) return;
            ExecuteRequested?.Invoke(this, EventArgs.Empty);
        }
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
            if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
            {
                _activeConfirmDialog.DialogResult = DialogResult.Cancel;
                _activeConfirmDialog.Close();
                _activeConfirmDialog = null;
            }
        };
    }

    public void BindSnapshot(IssueReleaseSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!IssueReleaseService.IsCurrent(snapshot)){ClearSnapshot();return;}
        preserveDraft=preserveDraft&&_snapshot!=null&&_snapshot.IssueId==snapshot.IssueId&&_snapshot.Revision==snapshot.Revision
            &&_snapshot.CurrentContents?.Id==snapshot.CurrentContents?.Id&&_snapshot.Submission?.Id==snapshot.Submission?.Id;
        if(_snapshot?.IssueId!=snapshot.IssueId){_selectedFileKey=null;dgvArticles.ClearSelection();dgvArticles.CurrentCell=null;dgvActions.ClearSelection();dgvActions.CurrentCell=null;}
        _rendering=true;
        _snapshot = snapshot;

        if (!preserveDraft)
        {
            chkContentsChecked.Checked = false;
            txtActionNote.Text = string.Empty;
        }

        ApplyLocalizedTexts();
        _rendering=false;
        if (!preserveDraft) AcceptWorkspaceDraft();
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        _workspaceDraft.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _rendering=true;
        _snapshot = null;
        _selectedFileKey = null;

        if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
        {
            _activeConfirmDialog.DialogResult = DialogResult.Cancel;
            _activeConfirmDialog.Close();
            _activeConfirmDialog = null;
        }

        chkContentsChecked.Checked = false;
        txtActionNote.Text = string.Empty;
        lblIssueTitle.Text = string.Empty;
        lblIssueMeta.Text = string.Empty;
        lblStageBadge.Text = "—";
        lblStatusBadge.Text = "—";
        lblRoleBadge.Text = "—";
        txtSubmissionNote.Text = string.Empty;
        dgvArticles.Rows.Clear();
        dgvFindings.Rows.Clear();
        dgvActions.Rows.Clear();
        dgvHistoryArticles.Rows.Clear();
        pnlActionCard.Visible = false;
        radSubmit.Checked=radReturn.Checked=radApprove.Checked=radPublish.Checked=false;
        radCurrentDossier.Checked=radSubmissionDossier.Checked=false;
        lblMetaDossierVersionValue.Text=lblMetaSubmissionInfoValue.Text=lblMetaDecisionInfoValue.Text=lblMetaPublicationInfoValue.Text=lblHistActionNote.Text="";
        _rendering=false;
        UpdateControlPermissions();UpdateArticleButtons();UpdateHistoryArticleButtons();
        UpdateFooterButton();
    }

    public void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        btnReload.Enabled = !busy;
        btnClose.Enabled = !busy;
        btnCloseFooter.Enabled = !busy;
        btnRetry.Enabled = !busy && _recovery == IssueReleaseRecovery.RetryPending;
        UpdateControlPermissions();
        UpdateArticleButtons();
        UpdateHistoryArticleButtons();
        UpdateFooterButton();
    }

    public void SetRecovery(IssueReleaseRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
        UpdateArticleButtons();
        UpdateHistoryArticleButtons();
        UpdateFooterButton();
    }

    public void SetError(string? message)
    {
        _errorMessage = message;
        pnlErrorBanner.Visible = !string.IsNullOrWhiteSpace(message);
        lblErrorMessage.Text = message ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(message))
        {
            _outcomeMessage = null;
            pnlOutcomeBanner.Visible = false;
        }
    }

    public void SetOutcome(string? message)
    {
        _outcomeMessage = message;
        pnlOutcomeBanner.Visible = !string.IsNullOrWhiteSpace(message);
        lblOutcomeMessage.Text = message ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(message))
        {
            _errorMessage = null;
            pnlErrorBanner.Visible = false;
        }
    }
}
