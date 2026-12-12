using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmTiepNhanVuViec : Form, IConcernView
{
    public event EventHandler? ReloadRequested;
    public event EventHandler? ExecuteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    private ConcernSnapshot? _snapshot;
    private ConcernRecovery _recovery = ConcernRecovery.None;
    private bool _busy;
    private bool _rendering;
    private bool _bindFresh;
    private string? _selectedFileKey;
    private string? _errorMessage;
    private string? _outcomeMessage;
    private string _localPdfPath = string.Empty;
    private Form? _activeConfirmDialog;
    private Action? _languageChangedHandler;

    public ConcernDraft Draft => new(
        GetSelectedAction(),
        chkAcknowledged.Checked,
        GetSelectedCaseType(),
        txtReporterName.Text.Trim(),
        txtContactInfo.Text.Trim(),
        txtReportContent.Text.Trim(),
        txtVerificationNote.Text.Trim(),
        GetSelectedImplicatedIds(),
        GetSelectedDecisionId(),
        GetSelectedAuthorityId(),
        GetSelectedNote().Trim(),
        GetSelectedAssessment(),
        _localPdfPath
    );

    public string? SelectedFileKey => _selectedFileKey;

    public FrmTiepNhanVuViec()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        WireEventHandlers();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConcern();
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
        radAssess.CheckedChanged += OnActionRadioChanged;

        chkAcknowledged.CheckedChanged += (s, e) => UpdateFooterButton();

        // Text inputs
        txtReporterName.TextChanged += OnFormInputChanged;
        txtContactInfo.TextChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                PopulateAuthoritiesDropdown();
            }
            UpdateCounters();
            UpdateControlPermissions();
            UpdateFooterButton();
        };
        txtReportContent.TextChanged += OnFormInputChanged;
        txtVerificationNote.TextChanged += OnFormInputChanged;
        txtSaveNote.TextChanged += OnFormInputChanged;
        txtSubmitNote.TextChanged += OnFormInputChanged;
        txtAssessNote.TextChanged += OnFormInputChanged;

        // Dropdowns
        cboCaseType.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                bool isAppeal = (cboCaseType.SelectedItem as DropdownItem)?.Value == "Appeal";
                cboDecisions.Enabled = isAppeal && _snapshot?.Version == null;
                if (!isAppeal) cboDecisions.SelectedIndex = -1;
                PopulateAuthoritiesDropdown();
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboDecisions.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                PopulateAuthoritiesDropdown();
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboAuthorities.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering) chkAcknowledged.Checked = false;
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboAssessment.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering) chkAcknowledged.Checked = false;
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        // Implicated checked list
        clbImplicated.ItemCheck += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                BeginInvoke(new Action(() =>
                {
                    PopulateAuthoritiesDropdown();
                    UpdateControlPermissions();
                    UpdateFooterButton();
                }));
            }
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
            var audit = dgvActions.CurrentRow?.Tag as ConcernAudit;
            var key = audit?.Version?.Evidence?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadHistoryFile.Click += (s, e) =>
        {
            var audit = dgvActions.CurrentRow?.Tag as ConcernAudit;
            var key = audit?.Version?.Evidence?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        dgvActions.SelectionChanged += (s, e) =>
        {
            var audit = dgvActions.CurrentRow?.Tag as ConcernAudit;
            RenderHistoryDetails(audit);
        };

        tabControl.SelectedIndexChanged += (s, e) =>
        {
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        btnExecute.Click += OnExecuteClicked;
        tabControl.Selecting+=(_,e)=>{if(e.TabPage!=tabHistory||dgvActions.CurrentCell!=null||!IsHandleCreated)return;BeginInvoke((Action)(()=>{if(IsDisposed||tabControl.SelectedTab!=tabHistory)return;dgvActions.ClearSelection();dgvActions.CurrentCell=null;RenderHistoryDetails(null);}));};
    }

    private void OnActionRadioChanged(object? sender, EventArgs e)
    {
        if (!_rendering && sender is RadioButton { Checked: true })
        {
            chkAcknowledged.Checked = false;
            UpdateControlPermissions();
            UpdateCounters();
            UpdateFooterButton();
        }
    }

    private void OnFormInputChanged(object? sender, EventArgs e)
    {
        if (!_rendering) chkAcknowledged.Checked = false;
        UpdateCounters();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    private void OnBrowseLocalPdfClicked(object? sender, EventArgs e)
    {
        if(_busy||_recovery!=ConcernRecovery.None||tabControl.SelectedTab==tabHistory||!ConcernService.GetPermissions(_snapshot).CanSave)return;
        var source=_snapshot;
        bool isEn = LanguageService.CurrentLanguage == "en";
        using var ofd = new OpenFileDialog
        {
            Filter = "PDF files (*.pdf)|*.pdf",
            Title = isEn ? "Select Concern Evidence Document (PDF)" : "Chọn file PDF bằng chứng phản ánh",
            Multiselect = false
        };

        if (ofd.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if(source==null||!ReferenceEquals(source,_snapshot)||!ConcernService.IsCurrent(source)||!ConcernService.GetPermissions(source).CanSave)return;
            var fi = new FileInfo(ofd.FileName);
            if (fi.Length < 5 || fi.Length > 30 * 1024 * 1024)
            {
                SetError(isEn ? "PDF file size must be between 5 bytes and 30 MB." : "File PDF phải từ 5 bytes đến tối đa 30 MB.");
                return;
            }

            _localPdfPath = ofd.FileName;
            chkAcknowledged.Checked = false;
            UpdateLocalPdfStatus();
            UpdateControlPermissions();
            UpdateFooterButton();
        }
    }

    private void OnClearLocalPdfClicked(object? sender, EventArgs e)
    {
        if(_busy||_recovery!=ConcernRecovery.None||!ConcernService.GetPermissions(_snapshot).CanSave)return;
        _localPdfPath = string.Empty;
        chkAcknowledged.Checked = false;
        UpdateLocalPdfStatus();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    private string GetSelectedAction()
    {
        if (radSave.Checked) return "Save";
        if (radSubmit.Checked) return "Submit";
        if (radReturn.Checked) return "Return";
        if (radAssess.Checked) return "Assess";
        return string.Empty;
    }

    private string GetSelectedCaseType()
    {
        if (cboCaseType.SelectedItem is DropdownItem item)
            return item.Value;
        return "Conflict";
    }

    private Guid? GetSelectedDecisionId()
    {
        string caseType = GetSelectedCaseType();
        if (caseType == "Appeal" && cboDecisions.SelectedItem is DecisionItem di)
            return di.Id;
        return null;
    }

    private Control CurrentNoteField() => radSave.Checked ? txtSaveNote : radSubmit.Checked ? txtSubmitNote : txtAssessNote;
    private void SetFieldError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private int GetSelectedAuthorityId() => _snapshot==null ? 0 : QL_TapChi_WinForms.UI.Styles.WorkflowAuthority.Resolve(
        cboAuthorities.Items.Cast<AuthorityItem>().Select(item=>item.Id), _snapshot?.Version?.AuthorityId ?? 0);

    private string GetSelectedNote()
    {
        if (radSave.Checked) return txtSaveNote.Text;
        if (radSubmit.Checked) return txtSubmitNote.Text;
        if (radReturn.Checked || radAssess.Checked) return txtAssessNote.Text;
        return string.Empty;
    }

    private string GetSelectedAssessment()
    {
        if (radAssess.Checked && cboAssessment.SelectedItem is DropdownItem item)
            return item.Value;
        return string.Empty;
    }

    private IReadOnlyList<int> GetSelectedImplicatedIds()
    {
        return clbImplicated.CheckedItems
            .OfType<ParticipantItem>()
            .Select(p => p.Id)
            .Distinct()
            .OrderBy(id => id)
            .ToArray();
    }

    private bool IsDirtyComparedToSavedVersion()
    {
        if (_snapshot?.Version == null) return true;

        var v = _snapshot.Version;
        if(GetSelectedCaseType()!=v.Type||GetSelectedDecisionId()!=v.DecisionId)return true;
        if (txtReporterName.Text.Trim() != v.Reporter) return true;
        if (txtContactInfo.Text.Trim() != v.Contact) return true;
        if (txtReportContent.Text.Trim() != v.Report) return true;
        if (txtVerificationNote.Text.Trim() != v.VerificationNote) return true;
        if (!GetSelectedImplicatedIds().SequenceEqual(v.ImplicatedIds)) return true;
        if (GetSelectedAuthorityId() != v.AuthorityId) return true;
        if (!string.IsNullOrEmpty(_localPdfPath)) return true;

        return false;
    }

    private void OnExecuteClicked(object? sender, EventArgs e)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        if (_busy || _recovery != ConcernRecovery.None || tabControl.SelectedTab == tabHistory) return;

        if (string.IsNullOrEmpty(action))
        {
            SetError(isEn ? "Please select an action." : "Vui lòng chọn cách xử lý.");
            return;
        }

        if (!chkAcknowledged.Checked)
        {
            SetFieldError(chkAcknowledged,isEn
                ? "Please confirm the verification checkbox before proceeding."
                : "Xác nhận đã kiểm tra hồ sơ và bằng chứng.");
            chkAcknowledged.Focus();
            return;
        }

        string note = GetSelectedNote().Trim();
        if (note.Length is < 10 or > 4000)
        {
            SetFieldError(CurrentNoteField(),isEn
                ? "Action note must be between 10 and 4000 characters."
                : "Căn cứ / Ghi chú phải từ 10 đến 4000 ký tự.");
            return;
        }

        if (_snapshot == null || !ConcernService.IsCurrent(_snapshot))
        {
            SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ.");
            return;
        }

        var access = ConcernService.GetPermissions(_snapshot);
        bool permitted = action switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Assess" => access.CanAssess,
            _ => false
        };

        if (!permitted)
        {
            SetError(isEn ? "This action is not permitted on the current dossier." : "Bạn chưa thể thực hiện thao tác này trên hồ sơ hiện tại.");
            return;
        }

        // Specific validation per Action
        if (action == "Save")
        {
            string reporter = txtReporterName.Text.Trim();
            if (reporter.Length is < 3 or > 200)
            {
                SetFieldError(txtReporterName,isEn ? "Reporter name must be between 3 and 200 characters." : "Tên người hoặc đơn vị phản ánh phải từ 3 đến 200 ký tự.");
                tabControl.SelectedTab = tabIntakeSource;
                txtReporterName.Focus();
                return;
            }

            string contact = txtContactInfo.Text.Trim();
            if (contact.Length is < 5 or > 300)
            {
                SetFieldError(txtContactInfo,isEn ? "Contact info must be between 5 and 300 characters." : "Thông tin liên hệ phải từ 5 đến 300 ký tự.");
                tabControl.SelectedTab = tabIntakeSource;
                txtContactInfo.Focus();
                return;
            }

            string report = txtReportContent.Text.Trim();
            if (report.Length is < 20 or > 4000)
            {
                SetFieldError(txtReportContent,isEn ? "Concern report content must be between 20 and 4000 characters." : "Nội dung phản ánh phải từ 20 đến 4000 ký tự.");
                tabControl.SelectedTab = tabIntakeSource;
                txtReportContent.Focus();
                return;
            }

            string verificationNote = txtVerificationNote.Text.Trim();
            if (verificationNote.Length is < 20 or > 4000)
            {
                SetFieldError(txtVerificationNote,isEn ? "Verification findings note must be between 20 and 4000 characters." : "Ghi nhận thẩm tra Biên tập viên phải từ 20 đến 4000 ký tự.");
                tabControl.SelectedTab = tabVerification;
                txtVerificationNote.Focus();
                return;
            }

            string caseType = GetSelectedCaseType();
            if (caseType == "Appeal" && GetSelectedDecisionId() == null)
            {
                SetFieldError(cboDecisions,isEn ? "Please select the appealed editorial decision." : "Chọn quyết định bị khiếu nại.");
                tabControl.SelectedTab = tabIntakeSource;
                cboDecisions.Focus();
                return;
            }

            int authorityId = GetSelectedAuthorityId();
            if (authorityId <= 0)
            {
                SetError(isEn ? "The responsible Editor-in-Chief could not be identified from the current dossier." : "Chưa xác định được tài khoản Tổng biên tập phụ trách hồ sơ.");
                tabControl.SelectedTab = tabVerification;

                return;
            }

            if (_snapshot.Version == null && string.IsNullOrEmpty(_localPdfPath))
            {
                SetError(isEn ? "A valid evidence PDF document must be selected for the initial concern case." : "Chọn tài liệu tiếp nhận phản ánh (PDF).");
                tabControl.SelectedTab = tabIntakeSource;
                btnBrowseLocalPdf.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(_localPdfPath) && !File.Exists(_localPdfPath))
            {
                SetError(isEn ? "Selected local PDF file does not exist on disk." : "Không tìm thấy file PDF đã chọn. Chọn lại file.");
                return;
            }
        }
        else if (action == "Submit")
        {
            if (_snapshot.Version == null)
            {
                SetError(isEn ? "Cannot submit before saving an evidence dossier version." : "Lưu hồ sơ trước khi trình duyệt.");
                return;
            }

            if (IsDirtyComparedToSavedVersion())
            {
                SetError(isEn ? "Dossier details have unsaved modifications. Please save evidence first." : "Lưu thay đổi trước khi trình duyệt.");
                return;
            }

            if (cboAuthorities.Items.Count == 0 || GetSelectedAuthorityId() <= 0)
            {
                SetError(isEn ? "No eligible independent Editor-in-Chief available to submit to." : "Chưa có người đủ quyền duyệt hồ sơ này.");
                return;
            }
        }
        else if (action == "Assess")
        {
            string assessment = GetSelectedAssessment();
            if (assessment is not ("NeedClarification" or "ReferInvestigation" or "ReadyForIndependentDecision"))
            {
                SetFieldError(cboAssessment,isEn ? "Please select a triage direction." : "Chọn hướng xử lý.");
                tabControl.SelectedTab = tabVerification;
                cboAssessment.ShowForCorrection();
                return;
            }
        }

        // Freeze local file state if present
        long? fileLen = !string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath) ? new FileInfo(_localPdfPath).Length : null;
        DateTime? fileTime = !string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath) ? new FileInfo(_localPdfPath).LastWriteTimeUtc : null;

        var confirmedDraft = Draft with { ImplicatedIds = Draft.ImplicatedIds.ToArray() };
        var confirmedSnapshot = _snapshot;

        using var confirmDlg = new FrmXacNhanThamTra(_snapshot, confirmedDraft);
        _activeConfirmDialog = confirmDlg;
        var dialogResult = confirmDlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
        _activeConfirmDialog = null;

        if (dialogResult == DialogResult.OK)
        {
            if (!confirmDlg.HasCurrentConfirmation || !ReferenceEquals(_snapshot, confirmedSnapshot) || _snapshot == null || !ConcernService.IsCurrent(_snapshot) || !ConcernService.Permitted(_snapshot, confirmedDraft.Action))
            {
                SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ.");
                return;
            }

            if (_busy || _recovery != ConcernRecovery.None || tabControl.SelectedTab == tabHistory)
            {
                SetError(isEn ? "Wait for processing to finish, check the previous result, or return from history before continuing." : "Chưa thể thực hiện khi đang xử lý, chờ kiểm tra lại kết quả hoặc xem lịch sử.");
                return;
            }

            // Strictly verify all fields match confirmed draft
            if (confirmedDraft.Action != Draft.Action ||
                confirmedDraft.Acknowledged != Draft.Acknowledged ||
                confirmedDraft.Type != Draft.Type ||
                confirmedDraft.Reporter != Draft.Reporter ||
                confirmedDraft.Contact != Draft.Contact ||
                confirmedDraft.Report != Draft.Report ||
                confirmedDraft.VerificationNote != Draft.VerificationNote ||
                !confirmedDraft.ImplicatedIds.SequenceEqual(Draft.ImplicatedIds) ||
                confirmedDraft.DecisionId != Draft.DecisionId ||
                confirmedDraft.AuthorityId != Draft.AuthorityId ||
                confirmedDraft.Note != Draft.Note ||
                confirmedDraft.Assessment != Draft.Assessment ||
                confirmedDraft.EvidencePath != Draft.EvidencePath)
            {
                SetError(isEn ? "Draft was modified after confirmation. Please re-confirm." : "Bản nháp đã thay đổi sau khi xác nhận. Vui lòng xác nhận lại.");
                return;
            }

            // Verify local file hasn't changed on disk
            if (!string.IsNullOrEmpty(_localPdfPath))
            {
                var curFi = new FileInfo(_localPdfPath);
                if (!curFi.Exists || curFi.Length != fileLen || curFi.LastWriteTimeUtc != fileTime)
                {
                    SetError(isEn ? "Local PDF file was modified on disk while confirmation was open." : "File PDF đã thay đổi. Chọn lại file và kiểm tra trước khi xác nhận.");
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

    public void BindSnapshot(ConcernSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!ConcernService.IsCurrent(snapshot)){ClearSnapshot();return;}
        preserveDraft=preserveDraft&&_snapshot!=null&&_snapshot.ArticleId==snapshot.ArticleId&&_snapshot.Revision==snapshot.Revision
            &&_snapshot.Source.Revision==snapshot.Source.Revision&&_snapshot.Version?.Id==snapshot.Version?.Id&&_snapshot.Version?.CaseId==snapshot.Version?.CaseId;
        if(_snapshot?.ArticleId!=snapshot.ArticleId||_snapshot?.Version?.CaseId!=snapshot.Version?.CaseId){_selectedFileKey=null;dgvActions.ClearSelection();dgvActions.CurrentCell=null;}
        _snapshot = snapshot;
        _rendering=true;_bindFresh=!preserveDraft;
        if (!preserveDraft)
        {
            _localPdfPath = string.Empty;
            chkAcknowledged.Checked = false;
            txtSaveNote.Clear();
            txtSubmitNote.Clear();
            txtAssessNote.Clear();

            if (snapshot.Version != null)
            {
                txtReporterName.Text = snapshot.Version.Reporter;
                txtContactInfo.Text = snapshot.Version.Contact;
                txtReportContent.Text = snapshot.Version.Report;
                txtVerificationNote.Text = snapshot.Version.VerificationNote;
            }
            else
            {
                txtReporterName.Clear();
                txtContactInfo.Clear();
                txtReportContent.Clear();
                txtVerificationNote.Clear();
            }
        }

        ApplyLocalizedTexts();
        _bindFresh=false;_rendering=false;
        if (!preserveDraft) chkAcknowledged.Checked = false;
        if (!preserveDraft) AcceptWorkspaceDraft();
    }

    public void ClearSnapshot()
    {
        _workspaceDraft.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = null;
        _selectedFileKey = null;
        _localPdfPath = string.Empty;

        if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
        {
            _activeConfirmDialog.DialogResult = DialogResult.Cancel;
            _activeConfirmDialog.Close();
            _activeConfirmDialog = null;
        }

        chkAcknowledged.Checked = false;
        txtReporterName.Clear();
        txtContactInfo.Clear();
        txtReportContent.Clear();
        txtVerificationNote.Clear();
        txtSaveNote.Clear();
        txtSubmitNote.Clear();
        txtAssessNote.Clear();

        lblArticleTitle.Text = string.Empty;
        lblArticleCodeAndStatus.Text = string.Empty;
        lblStageBadge.Text = "—";
        lblRoleBadge.Text = "—";
        lblServerEvidenceInfo.Text = "—";
        lblLocalPdfStatus.Text = "—";
        lblAuthorityStatus.Text = "—";

        dgvAuthors.Rows.Clear();
        dgvActions.Rows.Clear();
        dgvHistoryImplicated.Rows.Clear();
        clbImplicated.Items.Clear();
        cboDecisions.Items.Clear();
        cboAuthorities.Items.Clear();

        foreach (var radio in new[] { radSave, radSubmit, radReturn, radAssess })
        {
            radio.Checked = false;
            radio.Enabled = false;
        }

        UpdateControlPermissions();
        UpdateFooterButton();
    }

    public void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        btnReload.Enabled = !busy;
        btnClose.Enabled = !busy;
        btnCloseFooter.Enabled = !busy;
        btnRetry.Enabled = !busy && _recovery == ConcernRecovery.RetryPending;
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    public void SetRecovery(ConcernRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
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
