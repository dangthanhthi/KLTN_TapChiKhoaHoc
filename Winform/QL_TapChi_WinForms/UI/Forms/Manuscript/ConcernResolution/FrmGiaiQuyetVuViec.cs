using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmGiaiQuyetVuViec : Form, IConcernResolutionView
{
    public event EventHandler? ReloadRequested;
    public event EventHandler? ExecuteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    private ConcernResolutionSnapshot? _snapshot;
    private ConcernResolutionRecovery _recovery = ConcernResolutionRecovery.None;
    private bool _busy;
    private bool _rendering;
    private bool _bindFresh;
    private string? _selectedFileKey;
    private string? _errorMessage;
    private string? _outcomeMessage;
    private string _localPdfPath = string.Empty;
    private Form? _activeConfirmDialog;
    private Action? _languageChangedHandler;

    public ConcernResolutionDraft Draft => new(
        GetSelectedAction(),
        chkAcknowledged.Checked,
        GetSelectedAuthorityId(),
        txtProcessBasis.Text.Trim(),
        GetSelectedResponseState(),
        txtResponseNote.Text.Trim(),
        GetSelectedFinding(),
        txtFindings.Text.Trim(),
        GetSelectedProposedOutcome(),
        GetSelectedReconsiderDecisionId(),
        GetSelectedNote().Trim(),
        GetSelectedDecisionOutcome(),
        txtAuthorMessage.Text.Trim(),
        _localPdfPath
    );

    public string? SelectedFileKey => _selectedFileKey;

    public FrmGiaiQuyetVuViec()
    {
        InitializeComponent();
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            return;
        ConfigureCustomLayout();
        ConfigureReadableConcernResolution();
        WireEventHandlers();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        FormClosing += (_, e) => { if (_busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; };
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
        radDecide.CheckedChanged += OnActionRadioChanged;

        chkAcknowledged.CheckedChanged += (s, e) => UpdateFooterButton();

        // Text inputs
        txtProcessBasis.TextChanged += OnFormInputChanged;
        txtResponseNote.TextChanged += OnFormInputChanged;
        txtFindings.TextChanged += OnFormInputChanged;
        txtAuthorMessage.TextChanged += OnFormInputChanged;
        txtSaveNote.TextChanged += OnFormInputChanged;
        txtSubmitNote.TextChanged += OnFormInputChanged;
        txtReturnNote.TextChanged += OnFormInputChanged;
        txtDecideNote.TextChanged += OnFormInputChanged;

        // Dropdowns
        cboResponseState.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                PopulateProposedOutcomes();
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboFinding.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                PopulateProposedOutcomes();
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboProposedOutcome.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering) chkAcknowledged.Checked = false;
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboDecisionOutcome.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering) chkAcknowledged.Checked = false;
            UpdateOutcomeConsequenceText();
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboAuthorities.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering) chkAcknowledged.Checked = false;
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboReconsiderDecision.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                PopulateAuthoritiesDropdown();
                PopulateProposedOutcomes();
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        // Local evidence buttons
        btnBrowseLocalPdf.Click += OnBrowseLocalPdfClicked;
        btnClearLocalPdf.Click += OnClearLocalPdfClicked;

        // Intake evidence PDF B1
        btnOpenIntakePdf.Click += (s, e) =>
        {
            var key = _snapshot?.Basis.Intake.Evidence?.Key;
            if (!_busy && ConcernResolutionService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadIntakePdf.Click += (s, e) =>
        {
            var key = _snapshot?.Basis.Intake.Evidence?.Key;
            if (!_busy && ConcernResolutionService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        // Server evidence PDF B2
        btnOpenFile.Click += (s, e) =>
        {
            var key = _snapshot?.Version?.Evidence?.Key;
            if (!_busy && ConcernResolutionService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadFile.Click += (s, e) =>
        {
            var key = _snapshot?.Version?.Evidence?.Key;
            if (!_busy && ConcernResolutionService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        // History evidence buttons
        btnOpenFileHistory.Click += (s, e) =>
        {
            var audit = dgvActions.CurrentRow?.Tag as ConcernResolutionAudit;
            var key = audit?.Version?.Evidence?.Key;
            if (!_busy && ConcernResolutionService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        btnDownloadHistoryFile.Click += (s, e) =>
        {
            var audit = dgvActions.CurrentRow?.Tag as ConcernResolutionAudit;
            var key = audit?.Version?.Evidence?.Key;
            if (!_busy && ConcernResolutionService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrEmpty(key))
            {
                _selectedFileKey = key;
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        dgvActions.CurrentCellChanged += (s, e) =>
        {
            if (_rendering) return;
            var audit = dgvActions.CurrentRow?.Tag as ConcernResolutionAudit;
            RenderHistoryDetails(audit);
        };

        tabControl.Selecting += (_, e) =>
        {
            if (e.TabPage != tabHistory || dgvActions.CurrentCell != null || !IsHandleCreated) return;
            BeginInvoke((Action)(() =>
            {
                if (IsDisposed || tabControl.SelectedTab != tabHistory) return;
                dgvActions.ClearSelection();
                dgvActions.CurrentCell = null;
                RenderHistoryDetails(null);
            }));
        };
        tabControl.SelectedIndexChanged += (s, e) =>
        {
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        btnExecute.Click += OnExecuteClicked;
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
        if (_busy || _recovery != ConcernResolutionRecovery.None || !ConcernResolutionService.GetPermissions(_snapshot).CanSave) return;
        var source = _snapshot;
        bool isEn = LanguageService.CurrentLanguage == "en";
        using var ofd = new OpenFileDialog
        {
            Filter = "PDF files (*.pdf)|*.pdf",
            Title = isEn ? "Select Verification Dossier PDF Document" : "Chọn file PDF hồ sơ xác minh",
            Multiselect = false
        };

        if (ofd.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (_busy || !ReferenceEquals(source, _snapshot) || !ConcernResolutionService.GetPermissions(source).CanSave) return;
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
        if (_busy || _recovery != ConcernResolutionRecovery.None || !ConcernResolutionService.GetPermissions(_snapshot).CanSave) return;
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
        if (radDecide.Checked) return "Decide";
        return string.Empty;
    }

    private Control CurrentNoteField() => radSave.Checked ? txtSaveNote : radSubmit.Checked ? txtSubmitNote : radReturn.Checked ? txtReturnNote : txtDecideNote;
    private void SetFieldError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private int GetSelectedAuthorityId() => _snapshot==null ? 0 : QL_TapChi_WinForms.UI.Styles.WorkflowAuthority.Resolve(
        cboAuthorities.Items.Cast<AuthorityItem>().Select(item=>item.Id), _snapshot?.Version?.AuthorityId ?? _snapshot?.Basis.Intake.AuthorityId ?? 0);

    private string GetSelectedResponseState()
    {
        if (cboResponseState.SelectedItem is DropdownItem item)
            return item.Value;
        return "Pending";
    }

    private string GetSelectedFinding()
    {
        if (cboFinding.SelectedItem is DropdownItem item)
            return item.Value;
        return "Unresolved";
    }

    private string GetSelectedProposedOutcome()
    {
        if (cboProposedOutcome.SelectedItem is DropdownItem item)
            return item.Value;
        return string.Empty;
    }

    private Guid? GetSelectedReconsiderDecisionId()
    {
        if (cboReconsiderDecision.SelectedItem is DecisionItem di)
            return di.Id;
        return null;
    }

    private string GetSelectedDecisionOutcome()
    {
        if (radDecide.Checked && cboDecisionOutcome.SelectedItem is DropdownItem item)
            return item.Value;
        return string.Empty;
    }

    private string GetSelectedNote()
    {
        if (radSave.Checked) return txtSaveNote.Text;
        if (radSubmit.Checked) return txtSubmitNote.Text;
        if (radReturn.Checked) return txtReturnNote.Text;
        if (radDecide.Checked) return txtDecideNote.Text;
        return string.Empty;
    }

    private bool IsDirtyComparedToSavedVersion()
    {
        if (_snapshot?.Version == null) return true;

        var v = _snapshot.Version;
        if (GetSelectedAuthorityId() != v.AuthorityId) return true;
        if (txtProcessBasis.Text.Trim() != v.ProcessBasis) return true;
        if (GetSelectedResponseState() != v.ResponseState) return true;
        if (txtResponseNote.Text.Trim() != v.ResponseNote) return true;
        if (GetSelectedFinding() != v.Finding) return true;
        if (txtFindings.Text.Trim() != v.Findings) return true;
        if (GetSelectedProposedOutcome() != v.ProposedOutcome) return true;
        if (GetSelectedReconsiderDecisionId() != v.ReconsiderDecisionId) return true;
        if (!string.IsNullOrEmpty(_localPdfPath)) return true;

        return false;
    }

    private void OnExecuteClicked(object? sender, EventArgs e)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        if (_busy || _recovery != ConcernResolutionRecovery.None || tabControl.SelectedTab == tabHistory) return;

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

        if (_snapshot == null || !ConcernResolutionService.IsCurrent(_snapshot))
        {
            SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ.");
            return;
        }

        var access = ConcernResolutionService.GetPermissions(_snapshot);
        bool permitted = action switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Decide" => access.CanDecide,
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
            int authorityId = GetSelectedAuthorityId();
            if (authorityId <= 0)
            {
                SetError(isEn ? "The responsible Editor-in-Chief could not be identified from the current dossier." : "Chưa xác định được tài khoản Tổng biên tập phụ trách hồ sơ.");
                tabControl.SelectedTab = tabResolution;

                return;
            }

            string processBasis = txtProcessBasis.Text.Trim();
            if (processBasis.Length is < 20 or > 4000)
            {
                SetFieldError(txtProcessBasis,isEn
                    ? "Policy and authority assignment basis must be between 20 and 4000 characters."
                    : "Nhập căn cứ xử lý và việc phân công người duyệt.");
                tabControl.SelectedTab = tabResolution;
                txtProcessBasis.Focus();
                return;
            }

            string responseNote = txtResponseNote.Text.Trim();
            if (responseNote.Length is < 20 or > 4000)
            {
                SetFieldError(txtResponseNote,isEn
                    ? "Response verification note must be between 20 and 4000 characters."
                    : "Nhập ý kiến giải trình và kết quả đối chiếu quy định.");
                tabControl.SelectedTab = tabResolution;
                txtResponseNote.Focus();
                return;
            }

            string findings = txtFindings.Text.Trim();
            if (findings.Length is < 20 or > 4000)
            {
                SetFieldError(txtFindings,isEn
                    ? "Verification findings detail must be between 20 and 4000 characters."
                    : "Chi tiết căn cứ và kết quả xác minh phải từ 20 đến 4000 ký tự.");
                tabControl.SelectedTab = tabResolution;
                txtFindings.Focus();
                return;
            }

            string respState = GetSelectedResponseState();
            string finding = GetSelectedFinding();

            // First version requires PDF
            if (_snapshot.Version == null && string.IsNullOrEmpty(_localPdfPath))
            {
                SetError(isEn ? "A valid verification PDF document is required for the initial dossier version." : "Hồ sơ mới cần tài liệu xác minh và giải trình (PDF).");
                tabControl.SelectedTab = tabResolution;
                btnBrowseLocalPdf.Focus();
                return;
            }

            // Changing ResponseState, Finding, or Authority requires new PDF
            if (_snapshot.Version != null && (respState != _snapshot.Version.ResponseState || finding != _snapshot.Version.Finding || authorityId != _snapshot.Version.AuthorityId))
            {
                if (string.IsNullOrEmpty(_localPdfPath))
                {
                    SetError(isEn
                        ? "Changing response status, finding, or authority requires a new supporting verification PDF."
                        : "Thay đổi tình trạng giải trình, kết quả xác minh hoặc Tổng biên tập bắt buộc phải tải lên file PDF mới.");
                    tabControl.SelectedTab = tabResolution;
                    btnBrowseLocalPdf.Focus();
                    return;
                }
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
                SetError(isEn ? "Cannot submit before saving a verification dossier version." : "Lưu hồ sơ trước khi trình duyệt.");
                return;
            }

            if (IsDirtyComparedToSavedVersion())
            {
                SetError(isEn ? "Dossier details have unsaved modifications. Please save evidence first." : "Thông tin hồ sơ đã thay đổi chưa lưu. Vui lòng bấm 'Lưu hồ sơ xác minh' trước khi trình.");
                return;
            }

            if (cboAuthorities.Items.Count == 0 || GetSelectedAuthorityId() <= 0)
            {
                SetError(isEn ? "No eligible independent Editor-in-Chief available to submit to." : "Chưa có người đủ quyền duyệt hồ sơ này.");
                return;
            }
        }
        else if (action == "Decide")
        {
            string decOutcome = GetSelectedDecisionOutcome();
            if (string.IsNullOrEmpty(decOutcome))
            {
                SetError(isEn ? "Please select an independent resolution decision outcome." : "Chọn kết quả xử lý.");
                tabControl.SelectedTab = tabResolution;
                cboDecisionOutcome.ShowForCorrection();
                return;
            }

            string authMsg = txtAuthorMessage.Text.Trim();
            if (authMsg.Length is < 10 or > 4000)
            {
                SetFieldError(txtAuthorMessage,isEn
                    ? "Official author notice message must be between 10 and 4000 characters."
                    : "Thông báo chính thức gửi tác giả phải từ 10 đến 4000 ký tự.");
                tabControl.SelectedTab = tabResolution;
                txtAuthorMessage.Focus();
                return;
            }

            if (_snapshot.Basis.WithdrawalPending && decOutcome is "ReopenDecision" or "RejectForViolation")
            {
                SetError(isEn
                    ? "Cannot enact this decision while a pre-publication withdrawal request is pending."
                    : "Không thể ban hành kết quả này khi có yêu cầu rút bài trước xuất bản đang chờ xử lý.");
                return;
            }
        }

        // Freeze local file state if present
        long? fileLen = !string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath) ? new FileInfo(_localPdfPath).Length : null;
        DateTime? fileTime = !string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath) ? new FileInfo(_localPdfPath).LastWriteTimeUtc : null;

        var confirmedDraft = Draft;
        var confirmedSnapshot = _snapshot;

        using var confirmDlg = new FrmXacNhanGiaiQuyetVuViec(_snapshot, confirmedDraft);
        _activeConfirmDialog = confirmDlg;
        var dialogResult = confirmDlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
        _activeConfirmDialog = null;

        if (dialogResult == DialogResult.OK)
        {
            if (!confirmDlg.HasCurrentConfirmation || !ReferenceEquals(_snapshot, confirmedSnapshot) || _snapshot == null || !ConcernResolutionService.IsCurrent(_snapshot) || !ConcernResolutionService.Permitted(_snapshot, confirmedDraft.Action))
            {
                SetError(isEn ? "Session or dossier changed. Close and reopen the dossier." : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ.");
                return;
            }

            if (_busy || _recovery != ConcernResolutionRecovery.None || tabControl.SelectedTab == tabHistory)
            {
                SetError(isEn ? "Wait for processing to finish, check the previous result, or return from history before continuing." : "Chưa thể thực hiện khi đang xử lý, chờ kiểm tra lại kết quả hoặc xem lịch sử.");
                return;
            }

            // Strictly verify all fields match confirmed draft
            if (confirmedDraft.Action != Draft.Action ||
                confirmedDraft.Acknowledged != Draft.Acknowledged ||
                confirmedDraft.AuthorityId != Draft.AuthorityId ||
                confirmedDraft.ProcessBasis != Draft.ProcessBasis ||
                confirmedDraft.ResponseState != Draft.ResponseState ||
                confirmedDraft.ResponseNote != Draft.ResponseNote ||
                confirmedDraft.Finding != Draft.Finding ||
                confirmedDraft.Findings != Draft.Findings ||
                confirmedDraft.ProposedOutcome != Draft.ProposedOutcome ||
                confirmedDraft.ReconsiderDecisionId != Draft.ReconsiderDecisionId ||
                confirmedDraft.Note != Draft.Note ||
                confirmedDraft.DecisionOutcome != Draft.DecisionOutcome ||
                confirmedDraft.AuthorMessage != Draft.AuthorMessage ||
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

    public void BindSnapshot(ConcernResolutionSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if (!ConcernResolutionService.GetPermissions(snapshot).CanView) { ClearSnapshot(); return; }
        preserveDraft = preserveDraft && _snapshot != null
            && _snapshot.ArticleId == snapshot.ArticleId && _snapshot.Revision == snapshot.Revision
            && _snapshot.Basis.Revision == snapshot.Basis.Revision
            && _snapshot.Basis.Source.Revision == snapshot.Basis.Source.Revision
            && _snapshot.Basis.Intake.Id == snapshot.Basis.Intake.Id
            && _snapshot.Basis.Intake.CaseId == snapshot.Basis.Intake.CaseId
            && _snapshot.Version?.Id == snapshot.Version?.Id
            && _snapshot.Version?.CaseId == snapshot.Version?.CaseId;
        if (!preserveDraft)
        {
            _selectedFileKey = null;
            dgvActions.ClearSelection();
            dgvActions.CurrentCell = null;
        }
        _snapshot = snapshot;
        _bindFresh = !preserveDraft;
        if (_bindFresh) { _rendering = true; radSave.Checked = radSubmit.Checked = radReturn.Checked = radDecide.Checked = false; }

        if (!preserveDraft)
        {
            _localPdfPath = string.Empty;
            chkAcknowledged.Checked = false;
            txtSaveNote.Clear();
            txtSubmitNote.Clear();
            txtReturnNote.Clear();
            txtDecideNote.Clear();

            if (snapshot.Version != null)
            {
                txtProcessBasis.Text = snapshot.Version.ProcessBasis;
                txtResponseNote.Text = snapshot.Version.ResponseNote;
                txtFindings.Text = snapshot.Version.Findings;
                txtAuthorMessage.Text = snapshot.Version.AuthorMessage ?? string.Empty;
            }
            else
            {
                txtProcessBasis.Clear();
                txtResponseNote.Clear();
                txtFindings.Clear();
                txtAuthorMessage.Clear();
            }
        }

        ApplyLocalizedTexts();
        _bindFresh = false;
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
        _errorMessage = _outcomeMessage = null;
        pnlErrorBanner.Visible = pnlOutcomeBanner.Visible = false;
        lblErrorMessage.Text = lblOutcomeMessage.Text = "";
        foreach (var label in ControlsRecursive(this).OfType<Label>()) if (label.Name.EndsWith("Value") || label.Name.StartsWith("lblHist")) label.Text = "";
        txtIntakeReport.Clear(); txtIntakeVerification.Clear(); txtHistProcessBasis.Clear(); txtHistResponseNote.Clear(); txtHistFindings.Clear(); txtHistAuthorMessage.Clear();
        txtProcessBasis.Clear();
        txtResponseNote.Clear();
        txtFindings.Clear();
        txtAuthorMessage.Clear();
        txtSaveNote.Clear();
        txtSubmitNote.Clear();
        txtReturnNote.Clear();
        txtDecideNote.Clear();

        lblArticleTitle.Text = string.Empty;
        lblArticleCodeAndStatus.Text = string.Empty;
        lblStageBadge.Text = "—";
        lblRoleBadge.Text = "—";
        lblWithdrawalBadge.Visible = false;
        lblServerEvidenceInfo.Text = "—";
        lblLocalPdfStatus.Text = "—";
        lblAuthorityStatus.Text = "—";
        lblIntakeEvidenceInfo.Text = "—";

        dgvAuthors.Rows.Clear();
        dgvTasks.Rows.Clear();
        dgvActions.Rows.Clear();
        cboAuthorities.Items.Clear();
        cboSourceDecisions.Items.Clear();
        cboReconsiderDecision.Items.Clear();
        cboProposedOutcome.Items.Clear();
        cboDecisionOutcome.Items.Clear();

        foreach (var radio in new[] { radSave, radSubmit, radReturn, radDecide })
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
        btnRetry.Enabled = !busy && _recovery == ConcernResolutionRecovery.RetryPending;
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    public void SetRecovery(ConcernResolutionRecovery recovery)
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
