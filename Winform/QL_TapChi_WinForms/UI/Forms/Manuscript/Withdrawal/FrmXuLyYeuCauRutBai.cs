using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXuLyYeuCauRutBai : Form, IWithdrawalView
{
    public event EventHandler? ReloadRequested;
    public event EventHandler? ExecuteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    private WithdrawalSnapshot? _snapshot;
    private WithdrawalRecovery _recovery = WithdrawalRecovery.None;
    private bool _busy;
    private bool _rendering;
    private TextBox txtSubmissionNote = new() { Multiline=true, Dock=DockStyle.Top, Height=70, ScrollBars=ScrollBars.Vertical, MaxLength=2000 };
    private TextBox txtDecisionNote = new() { Multiline=true, Dock=DockStyle.Top, Height=70, ScrollBars=ScrollBars.Vertical, MaxLength=2000 };
    private TextBox CurrentNote => GetSelectedAction() switch { "Submit"=>txtSubmissionNote, "Return" or "Approve" or "Reject"=>txtDecisionNote, _=>txtActionNote };
    private string? _selectedFileKey;
    private string? _errorMessage;
    private string? _outcomeMessage;
    private string _localPdfPath = string.Empty;
    private Form? _activeConfirmDialog;
    private Action? _languageChangedHandler;

    public WithdrawalDraft Draft => new(
        GetSelectedAction(),
        chkRequestReviewed.Checked,
        GetSelectedConsentStatus(),
        txtConsentNote.Text.Trim(),
        GetSelectedRecommendation(),
        CurrentNote.Text.Trim(),
        txtAuthorMessage.Text.Trim(),
        _localPdfPath
    );

    public string? SelectedFileKey => _selectedFileKey;

    public FrmXuLyYeuCauRutBai()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        pnlNotesSection.Controls.Add(txtSubmissionNote); pnlNotesSection.Controls.Add(txtDecisionNote);
        pnlNotesSection.Controls.SetChildIndex(txtSubmissionNote,1); pnlNotesSection.Controls.SetChildIndex(txtDecisionNote,1);
        txtActionNote.MaxLength=txtConsentNote.MaxLength=txtAuthorMessage.MaxLength=2000;
        foreach(var note in new[]{txtSubmissionNote,txtDecisionNote}) note.TextChanged+=(_,_)=>{if(!_rendering)chkRequestReviewed.Checked=false;UpdateCounters();UpdateFooterButton();};
        WireEventHandlers();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableWithdrawal();
        FormClosing+=(_,e)=>{if(_busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
    }

    private void WireEventHandlers()
    {
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnReload.Click += (s, e) => ReloadRequested?.Invoke(this, EventArgs.Empty);
        btnRetry.Click += (s, e) => RetryRequested?.Invoke(this, EventArgs.Empty);

        // Action radios
        radSave.CheckedChanged += OnActionRadioChanged;
        radSubmit.CheckedChanged += OnActionRadioChanged;
        radReturn.CheckedChanged += OnActionRadioChanged;
        radApprove.CheckedChanged += OnActionRadioChanged;
        radReject.CheckedChanged += OnActionRadioChanged;

        chkRequestReviewed.CheckedChanged += (s, e) => UpdateFooterButton();
        txtConsentNote.TextChanged += (s, e) =>
        {
            if(!_rendering)chkRequestReviewed.Checked=false;
            UpdateCounters();
            UpdateFooterButton();
        };
        txtActionNote.TextChanged += (s, e) =>
        {
            if(!_rendering)chkRequestReviewed.Checked=false;
            UpdateCounters();
            UpdateFooterButton();
        };
        txtAuthorMessage.TextChanged += (s, e) =>
        {
            if(!_rendering)chkRequestReviewed.Checked=false;
            UpdateCounters();
            UpdateFooterButton();
        };

        cboConsentStatus.SelectedIndexChanged += (s, e) =>
        {
            if(!_rendering)chkRequestReviewed.Checked = false;
            UpdateFooterButton();
        };
        cboRecommendation.SelectedIndexChanged += (s, e) =>
        {
            if(!_rendering)chkRequestReviewed.Checked = false;
            UpdateFooterButton();
        };

        // Local evidence buttons
        btnBrowseLocalPdf.Click += OnBrowseLocalPdfClicked;
        btnClearLocalPdf.Click += OnClearLocalPdfClicked;

        // Server Evidence buttons (Tab 1)
        btnOpenFile.Click += (s, e) =>
        {
            var key = _snapshot?.Version?.Evidence?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadFile.Click += (s, e) =>
        {
            var key = _snapshot?.Version?.Evidence?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        // History Evidence buttons (Tab 3)
        btnOpenFileHistory.Click += (s, e) =>
        {
            var audit = dgvActions.CurrentRow?.Tag as WithdrawalAudit;
            var key = audit?.Version?.Evidence?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadHistoryFile.Click += (s, e) =>
        {
            var audit = dgvActions.CurrentRow?.Tag as WithdrawalAudit;
            var key = audit?.Version?.Evidence?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        dgvActions.SelectionChanged += (s, e) => RenderHistoryDetails();
        tabControl.SelectedIndexChanged += (s, e) => {UpdateControlPermissions();UpdateFooterButton();};
        tabControl.Selecting+=(_,e)=>{
            if(e.TabPage!=tabHistory||dgvActions.CurrentCell!=null||!IsHandleCreated)return;
            BeginInvoke((Action)(()=>{if(IsDisposed||tabControl.SelectedTab!=tabHistory)return;dgvActions.ClearSelection();dgvActions.CurrentCell=null;RenderHistoryDetails();UpdateHistoryEvidenceButtons();}));
        };

        btnExecute.Click += OnExecuteClicked;
    }

    private void OnActionRadioChanged(object? sender, EventArgs e)
    {
        if (!_rendering && sender is RadioButton { Checked: true })
        {
            // Reset verification checkbox when switching actions
            chkRequestReviewed.Checked = false;
            UpdateControlPermissions();
            UpdateFooterButton();
        }
    }

    private void OnBrowseLocalPdfClicked(object? sender, EventArgs e)
    {
        if(_busy||_recovery!=WithdrawalRecovery.None||tabControl.SelectedTab==tabHistory||!WithdrawalService.GetPermissions(_snapshot).CanSave)return;
        var source=_snapshot;
        bool isEn = LanguageService.CurrentLanguage == "en";
        using var ofd = new OpenFileDialog
        {
            Filter = "PDF files (*.pdf)|*.pdf",
            Title = isEn ? "Select Evidence PDF Document" : "Ch?n file PDF b?ng ch?ng th?m tra",
            Multiselect = false
        };

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            if(source==null||!ReferenceEquals(source,_snapshot)||!WithdrawalService.IsCurrent(source)||!WithdrawalService.GetPermissions(source).CanSave)return;
            var fi = new FileInfo(ofd.FileName);
            if (fi.Length < 5 || fi.Length > 30 * 1024 * 1024)
            {
                SetError(isEn ? "PDF file size must be between 5 bytes and 30 MB." : "File PDF ph?i t? 5 bytes d?n t?i da 30 MB.");
                return;
            }

            _localPdfPath = ofd.FileName;
            chkRequestReviewed.Checked = false;
            lblLocalPdfStatus.Text = $"{fi.Name} ({fi.Length / 1024} KB - {(isEn ? "Unsaved local file" : "File trên máy, chua luu")})";
            btnClearLocalPdf.Enabled = true;
            UpdateFooterButton();
        }
    }

    private void OnClearLocalPdfClicked(object? sender, EventArgs e)
    {
        if(_busy||_recovery!=WithdrawalRecovery.None||!WithdrawalService.GetPermissions(_snapshot).CanSave)return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        _localPdfPath = string.Empty;
        chkRequestReviewed.Checked = false;
        lblLocalPdfStatus.Text = _snapshot?.Version?.Evidence != null
            ? (isEn ? "Using previously saved evidence PDF" : "Gi? file b?ng ch?ng dã luu trên h? th?ng")
            : (isEn ? "No local file selected" : "Chua ch?n file trên máy");
        btnClearLocalPdf.Enabled = false;
        UpdateFooterButton();
    }

    private string GetSelectedAction()
    {
        if (radSave.Checked) return "Save";
        if (radSubmit.Checked) return "Submit";
        if (radReturn.Checked) return "Return";
        if (radApprove.Checked) return "Approve";
        if (radReject.Checked) return "Reject";
        return string.Empty;
    }

    private string GetSelectedConsentStatus()
    {
        if (cboConsentStatus.SelectedItem is DropdownItem item)
            return item.Value;
        return "Incomplete";
    }

    private string GetSelectedRecommendation()
    {
        if (cboRecommendation.SelectedItem is DropdownItem item)
            return item.Value;
        return "ApproveWithdrawal";
    }

    private void SetDropdownValue(QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cbo, string value)
    {
        for (int i = 0; i < cbo.Items.Count; i++)
        {
            if (cbo.Items[i] is DropdownItem item && item.Value == value)
            {
                cbo.SelectedIndex = i;
                return;
            }
        }
    }

    private void OnExecuteClicked(object? sender, EventArgs e)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();
        if(_busy||_recovery!=WithdrawalRecovery.None||tabControl.SelectedTab==tabHistory)return;
        if (string.IsNullOrEmpty(action))
        {
            SetError(isEn ? "Please select an action." : "Vui lòng ch?n cách x? lý.");
            return;
        }

        if (!chkRequestReviewed.Checked)
        {
            SetError(isEn
                ? "Please confirm the verification checkbox before proceeding."
                : "Ki?m tra yêu c?u, danh sách tác gi? và tài li?u r?i dánh d?u xác nh?n.");
            chkRequestReviewed.Focus();
            return;
        }

        string note = CurrentNote.Text.Trim();
        if (note.Length is < 10 or > 2000)
        {
            SetError(isEn
                ? "Internal grounds note must be between 10 and 2000 characters."
                : "Ghi chú/can c? n?i b? ph?i t? 10 d?n 2000 ký t?.");
            CurrentNote.Focus();
            return;
        }

        if (_snapshot == null || !WithdrawalService.IsCurrent(_snapshot))
        {
            SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin dang nh?p ho?c h? so dã thay d?i. Ðóng và m? l?i h? so.");
            return;
        }

        var access = WithdrawalService.GetPermissions(_snapshot);
        bool permitted = action switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Approve" => access.CanApprove,
            "Reject" => access.CanReject,
            _ => false
        };

        if (!permitted)
        {
            SetError(isEn ? "This action is not permitted on the current dossier." : "B?n chua th? th?c hi?n thao tác này trên h? so hi?n t?i.");
            return;
        }

        // Specific validation per Action
        if (action == "Save")
        {
            string consentNote = txtConsentNote.Text.Trim();
            if (consentNote.Length is < 20 or > 2000)
            {
                SetError(isEn
                    ? "Consent verification note must be between 20 and 2000 characters."
                    : "Ghi nh?n ý ki?n tác gi? ph?i t? 20 d?n 2000 ký t?.");
                tabControl.SelectedTab = tabProcessing;
                txtConsentNote.Focus();
                return;
            }

            if ((_snapshot.Version == null || _snapshot.Version.Basis.RequestId != _snapshot.Basis?.RequestId) && string.IsNullOrEmpty(_localPdfPath))
            {
                SetError(isEn
                    ? "A valid evidence PDF document must be selected for the initial dossier version."
                    : "H? so m?i c?n tài li?u th?m tra (PDF).");
                tabControl.SelectedTab = tabBasisAndEvidence;
                btnBrowseLocalPdf.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(_localPdfPath) && !File.Exists(_localPdfPath))
            {
                SetError(isEn ? "Selected local PDF file does not exist." : "Không tìm th?y file PDF dã ch?n. Ch?n l?i file.");
                return;
            }
        }
        else if (action == "Submit")
        {
            if (_snapshot.Version == null)
            {
                SetError(isEn ? "Cannot submit before saving an evidence dossier version." : "Luu h? so tru?c khi g?i T?ng biên t?p duy?t.");
                return;
            }

            if (!string.IsNullOrEmpty(_localPdfPath))
            {
                SetError(isEn
                    ? "You have an unsaved local PDF file. Please save the dossier first before submitting."
                    : "Có PDF b?ng ch?ng m?i chua luu. B?m Luu h? so tru?c khi g?i T?ng biên t?p duy?t.");
                return;
            }

            if (GetSelectedConsentStatus() != _snapshot.Version.ConsentStatus ||
                txtConsentNote.Text.Trim() != _snapshot.Version.ConsentNote ||
                GetSelectedRecommendation() != _snapshot.Version.Recommendation)
            {
                SetError(isEn
                    ? "Evaluation fields have been modified. Please save the dossier version before submitting."
                    : "Ý ki?n tác gi? ho?c d? ngh? dã thay d?i. Luu h? so tru?c khi g?i duy?t.");
                return;
            }

            if (_snapshot.Version.Recommendation == "ApproveWithdrawal" && _snapshot.Version.ConsentStatus != "AllAgreed")
            {
                SetError(isEn
                    ? "Submitting a recommendation to approve withdrawal requires 'All Authors Agreed' consent status."
                    : "Ch? g?i d? ngh? cho rút bài khi t?t c? tác gi? dã d?ng ý.");
                return;
            }
        }
        else if (action is "Approve" or "Reject")
        {
            string authMsg = txtAuthorMessage.Text.Trim();
            if (authMsg.Length is < 10 or > 2000)
            {
                SetError(isEn
                    ? "Official message to author must be between 10 and 2000 characters."
                    : "Thông báo g?i tác gi? ph?i t? 10 d?n 2000 ký t?.");
                tabControl.SelectedTab = tabProcessing;
                txtAuthorMessage.Focus();
                return;
            }
        }

        // Freeze local file state if present
        long? fileLen = !string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath) ? new FileInfo(_localPdfPath).Length : null;
        DateTime? fileTime = !string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath) ? new FileInfo(_localPdfPath).LastWriteTimeUtc : null;

        var confirmedDraft = Draft;
        var confirmedSnapshot = _snapshot;

        using var confirmDlg = new FrmXacNhanRutBai(_snapshot, confirmedDraft);
        _activeConfirmDialog = confirmDlg;
        var dialogResult = confirmDlg.ShowDialog(this);
        _activeConfirmDialog = null;

        if (dialogResult == DialogResult.OK)
        {
            if (!confirmDlg.HasCurrentConfirmation || !ReferenceEquals(_snapshot,confirmedSnapshot) || _snapshot == null || !WithdrawalService.IsCurrent(_snapshot) || !WithdrawalService.Permitted(_snapshot,confirmedDraft.Action))
            {
                SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin dang nh?p ho?c h? so dã thay d?i. Ðóng và m? l?i h? so.");
                return;
            }

            if (_busy || _recovery != WithdrawalRecovery.None || tabControl.SelectedTab == tabHistory)
            {
                SetError(isEn ? "Wait for processing to finish, check the previous result, or return from history before continuing." : "Chua th? th?c hi?n khi dang x? lý, ch? ki?m tra l?i k?t qu? ho?c xem l?ch s?.");
                return;
            }

            // Strictly verify all fields match confirmed draft
            if (confirmedDraft.Action != Draft.Action ||
                confirmedDraft.RequestReviewed != Draft.RequestReviewed ||
                confirmedDraft.ConsentStatus != Draft.ConsentStatus ||
                confirmedDraft.ConsentNote != Draft.ConsentNote ||
                confirmedDraft.Recommendation != Draft.Recommendation ||
                confirmedDraft.Note != Draft.Note ||
                confirmedDraft.AuthorMessage != Draft.AuthorMessage ||
                confirmedDraft.EvidencePath != Draft.EvidencePath)
            {
                SetError(isEn ? "Draft was modified after confirmation. Please re-confirm." : "B?n nháp dã thay d?i sau khi xác nh?n. Vui lòng xác nh?n l?i.");
                return;
            }

            // Verify local file hasn't changed on disk
            if (!string.IsNullOrEmpty(_localPdfPath))
            {
                var curFi = new FileInfo(_localPdfPath);
                if (!curFi.Exists || curFi.Length != fileLen || curFi.LastWriteTimeUtc != fileTime)
                {
                    SetError(isEn ? "Local PDF file was modified on disk while confirmation was open." : "File PDF dã thay d?i. Ch?n l?i file và ki?m tra tru?c khi xác nh?n.");
                    return;
                }
            }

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

    public void BindSnapshot(WithdrawalSnapshot snapshot, bool preserveDraft = false)
    {
        if(!WithdrawalService.IsCurrent(snapshot)){ClearSnapshot();return;}
        preserveDraft=preserveDraft&&_snapshot!=null&&_snapshot.ArticleId==snapshot.ArticleId&&_snapshot.Revision==snapshot.Revision
            &&SameBasis(_snapshot.Basis,snapshot.Basis)&&_snapshot.Version?.Id==snapshot.Version?.Id;
        if(_snapshot?.ArticleId!=snapshot.ArticleId){_selectedFileKey=null;dgvActions.ClearSelection();dgvActions.CurrentCell=null;}
        _snapshot = snapshot;

        if (!preserveDraft)
        {
            _localPdfPath = string.Empty;
            chkRequestReviewed.Checked = false;
            txtActionNote.Text = string.Empty;
            txtSubmissionNote.Clear();txtDecisionNote.Clear();
            txtAuthorMessage.Text = string.Empty;

            if (snapshot.Version != null)
            {
                SetDropdownValue(cboConsentStatus, snapshot.Version.ConsentStatus);
                txtConsentNote.Text = snapshot.Version.ConsentNote;
                SetDropdownValue(cboRecommendation, snapshot.Version.Recommendation);
            }
            else
            {
                cboConsentStatus.SelectedIndex = 1; // Incomplete
                txtConsentNote.Text = string.Empty;
                cboRecommendation.SelectedIndex = 0; // ApproveWithdrawal
            }
        }

        ApplyLocalizedTexts();
        if(!preserveDraft)chkRequestReviewed.Checked=false;
    }

    private static bool SameBasis(WithdrawalBasis? left, WithdrawalBasis? right)
        => left == null ? right == null : right != null
            && left with { Authors = right.Authors } == right
            && left.Authors.SequenceEqual(right.Authors);

    public void ClearSnapshot()
    {
        _snapshot = null;
        _selectedFileKey = null;
        _localPdfPath = string.Empty;

        if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
        {
            _activeConfirmDialog.DialogResult = DialogResult.Cancel;
            _activeConfirmDialog.Close();
            _activeConfirmDialog = null;
        }

        chkRequestReviewed.Checked = false;
        txtConsentNote.Text = string.Empty;
        txtActionNote.Text = string.Empty;
            txtSubmissionNote.Clear();txtDecisionNote.Clear();
        txtAuthorMessage.Text = string.Empty;
        lblArticleTitle.Text = string.Empty;
        lblArticleCodeAndStatus.Text = string.Empty;
        lblStageBadge.Text = "—";
        lblStatusBadge.Text = "—";
        lblRoleBadge.Text = "—";
        lblServerEvidenceInfo.Text = "—";
        lblLocalPdfStatus.Text = "—";
        txtBasisReason.Text = string.Empty;

        dgvAuthors.Rows.Clear();
        dgvActions.Rows.Clear();
        dgvHistoryAuthors.Rows.Clear();
        pnlActionCard.Visible = false;

        foreach(var radio in new[]{radSave,radSubmit,radReturn,radApprove,radReject}){radio.Checked=false;radio.Enabled=false;}
        UpdateControlPermissions();UpdateEvidenceButtons();UpdateHistoryEvidenceButtons();
        UpdateFooterButton();
    }

    public void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        btnReload.Enabled = !busy;
        btnClose.Enabled = !busy;
        btnCloseFooter.Enabled = !busy;
        btnRetry.Enabled = !busy && _recovery == WithdrawalRecovery.RetryPending;
        UpdateControlPermissions();
        UpdateEvidenceButtons();
        UpdateHistoryEvidenceButtons();
        UpdateFooterButton();
    }

    public void SetRecovery(WithdrawalRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
        UpdateEvidenceButtons();
        UpdateHistoryEvidenceButtons();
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
