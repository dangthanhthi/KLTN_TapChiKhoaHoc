using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmDinhChinhThuHoi : Form, IPublicationAmendmentView
{
    public event EventHandler? ReloadRequested;
    public event EventHandler? ExecuteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    private PublicationAmendmentSnapshot? _snapshot;
    private PublicationAmendmentRecovery _recovery = PublicationAmendmentRecovery.None;
    private bool _busy;
    private bool _rendering;
    private bool _newDossier;
    private string? _selectedFileKey;
    private string? _errorMessage;
    private bool _draftConfirmationNotice;
    private string? _outcomeMessage;
    private string _localEvidencePath = string.Empty;
    private string _localNoticePdfPath = string.Empty;
    private string _localCorrectedPdfPath = string.Empty;
    private Form? _activeConfirmDialog;
    private Action? _languageChangedHandler;

    public PublicationAmendmentDraft Draft => new(
        GetSelectedAction(),
        chkAcknowledged.Checked,
        chkPublicFilesReviewed.Checked,
        GetSelectedAuthorityId(),
        GetSelectedKind(),
        txtProcessBasis.Text.Trim(),
        GetSelectedResponseState(),
        txtResponseNote.Text.Trim(),
        txtFindings.Text.Trim(),
        txtPublicTitle.Text.Trim(),
        txtPublicText.Text.Trim(),
        txtAuthorMessage.Text.Trim(),
        GetSelectedNote().Trim(),
        _localEvidencePath,
        _localNoticePdfPath,
        _localCorrectedPdfPath
    );

    public string? SelectedFileKey => _selectedFileKey;

    public FrmDinhChinhThuHoi()
    {
        InitializeComponent();
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureCustomLayout();
        ConfigureReadablePublicationAmendment();
        WireEventHandlers();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
    }

    private void WireEventHandlers()
    {
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnReload.Click += (s, e) => ReloadRequested?.Invoke(this, EventArgs.Empty);
        btnRetry.Click += (s, e) => RetryRequested?.Invoke(this, EventArgs.Empty);
        btnNewDossier.Click += OnNewDossierClicked;

        // Action radios
        radSave.CheckedChanged += OnActionRadioChanged;
        radSubmit.CheckedChanged += OnActionRadioChanged;
        radReturn.CheckedChanged += OnActionRadioChanged;
        radApprove.CheckedChanged += OnActionRadioChanged;
        radPublish.CheckedChanged += OnActionRadioChanged;

        // Checkboxes
        chkAcknowledged.CheckedChanged += (s, e) => UpdateFooterButton();
        chkPublicFilesReviewed.CheckedChanged += (s, e) => UpdateFooterButton();

        // Text inputs
        txtProcessBasis.TextChanged += OnFormInputChanged;
        txtResponseNote.TextChanged += OnFormInputChanged;
        txtFindings.TextChanged += OnFormInputChanged;
        txtPublicTitle.TextChanged += OnFormInputChanged;
        txtPublicText.TextChanged += OnFormInputChanged;
        txtAuthorMessage.TextChanged += OnFormInputChanged;

        txtSaveNote.TextChanged += OnFormInputChanged;
        txtSubmitNote.TextChanged += OnFormInputChanged;
        txtReturnNote.TextChanged += OnFormInputChanged;
        txtApproveNote.TextChanged += OnFormInputChanged;
        txtPublishNote.TextChanged += OnFormInputChanged;

        // Dropdowns
        cboKind.SelectedIndexChanged += OnKindSelectedIndexChanged;
        cboAuthorities.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                chkPublicFilesReviewed.Checked = false;
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        cboResponseState.SelectedIndexChanged += (s, e) =>
        {
            if (!_rendering)
            {
                chkAcknowledged.Checked = false;
                chkPublicFilesReviewed.Checked = false;
            }
            UpdateControlPermissions();
            UpdateFooterButton();
        };

        // File buttons: Browse & Clear
        btnBrowseEvidence.Click += (s, e) => BrowsePdf(p => _localEvidencePath = p);
        btnClearEvidence.Click += (s, e) => ClearPdf(() => _localEvidencePath = string.Empty);

        btnBrowseNoticePdf.Click += (s, e) => BrowsePdf(p => _localNoticePdfPath = p);
        btnClearNoticePdf.Click += (s, e) => ClearPdf(() => _localNoticePdfPath = string.Empty);

        btnBrowseCorrectedPdf.Click += (s, e) => BrowsePdf(p => _localCorrectedPdfPath = p);
        btnClearCorrectedPdf.Click += (s, e) => ClearPdf(() => _localCorrectedPdfPath = string.Empty);

        // File buttons: Open & Download
        btnOpenEvidence.Click += (s, e) => OpenOrRequestFile(_localEvidencePath, _snapshot?.Version?.Evidence?.Key);
        btnDownloadEvidence.Click += (s, e) => RequestDownload(_snapshot?.Version?.Evidence?.Key);

        btnOpenNoticePdf.Click += (s, e) => OpenOrRequestFile(_localNoticePdfPath, _snapshot?.Version?.NoticePdf?.Key);
        btnDownloadNoticePdf.Click += (s, e) => RequestDownload(_snapshot?.Version?.NoticePdf?.Key);

        btnOpenCorrectedPdf.Click += (s, e) => OpenOrRequestFile(_localCorrectedPdfPath, _snapshot?.Version?.CorrectedPdf?.Key);
        btnDownloadCorrectedPdf.Click += (s, e) => RequestDownload(_snapshot?.Version?.CorrectedPdf?.Key);

        btnOpenOriginalPdf.Click += (s, e) => RequestOpenFile(_snapshot?.Basis?.OriginalPdf?.Key);
        btnDownloadOriginalPdf.Click += (s, e) => RequestDownload(_snapshot?.Basis?.OriginalPdf?.Key);

        // History grid selection
        dgvActions.CurrentCellChanged += (_, e) => { if (!_rendering) OnHistoryActionSelected(this, e); };
        tabControl.Selecting += (_, e) =>
        {
            if (e.TabPage != tabHistory || dgvActions.CurrentCell != null || !IsHandleCreated) return;
            BeginInvoke((Action)(() =>
            {
                if (IsDisposed || tabControl.SelectedTab != tabHistory) return;
                dgvActions.ClearSelection();
                dgvActions.CurrentCell = null;
                ClearHistoryDetail();
            }));
        };

        // History file buttons
        btnHistEvidence.Click += OnHistoryEvidenceClicked;
        btnHistNoticePdf.Click += OnHistoryNoticePdfClicked;
        btnHistCorrectedPdf.Click += OnHistoryCorrectedPdfClicked;

        // Footer execute button
        btnExecute.Click += OnExecuteClicked;
        tabControl.SelectedIndexChanged += (_,_) => { UpdateControlPermissions(); UpdateFooterButton(); };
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

    private void OnActionRadioChanged(object? sender, EventArgs e)
    {
        if (_rendering) return;

        chkAcknowledged.Checked = false;
        chkPublicFilesReviewed.Checked = false;

        UpdateActionNoteVisibility();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    private void OnFormInputChanged(object? sender, EventArgs e)
    {
        if (_rendering) return;

        chkAcknowledged.Checked = false;
        chkPublicFilesReviewed.Checked = false;

        UpdateCounters();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    private void OnKindSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_rendering) return;

        chkAcknowledged.Checked = false;
        chkPublicFilesReviewed.Checked = false;

        string kind = GetSelectedKind();
        if (kind == "Retraction" && !string.IsNullOrEmpty(_localCorrectedPdfPath))
        {
            _localCorrectedPdfPath = string.Empty;
            bool isEn = LanguageService.CurrentLanguage == "en";
            MessageBox.Show(
                this,
                isEn
                    ? "Local corrected manuscript PDF was cleared because Retraction retains original PDF and does not accept corrected manuscripts."
                    : "Đã bỏ file bản sửa vừa chọn. Thu hồi bài giữ nguyên bản gốc, không dùng bản sửa.",
                isEn ? "Notification" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        UpdateBadges();
        UpdateFileLabels();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    private void BrowsePdf(Action<string> setPath)
    {
        if (_busy || _recovery != PublicationAmendmentRecovery.None || !PublicationAmendmentService.GetPermissions(_snapshot).CanSave) return;
        var source = _snapshot;

        using var ofd = new OpenFileDialog
        {
            Filter = "PDF Files (*.pdf)|*.pdf",
            Title = LanguageService.CurrentLanguage == "en" ? "Select PDF File" : "Chọn file PDF"
        };

        if (ofd.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (_busy || !ReferenceEquals(source, _snapshot) || !PublicationAmendmentService.GetPermissions(source).CanSave) return;
            try
            {
                var fi = new FileInfo(ofd.FileName);
                if (fi.Length < 5 || fi.Length > 30 * 1024 * 1024)
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    SetError(isEn ? "PDF file size must be between 5 bytes and 30 MB." : "Dung lượng file PDF phải từ 5 byte đến 30 MB.");
                    return;
                }

                setPath(ofd.FileName);
                chkAcknowledged.Checked = false;
                chkPublicFilesReviewed.Checked = false;
                SetError(null);
                UpdateFileLabels();
                UpdateControlPermissions();
                UpdateFooterButton();
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
            }
        }
    }

    private void ClearPdf(Action clearAction)
    {
        if (_busy || _recovery != PublicationAmendmentRecovery.None || !PublicationAmendmentService.GetPermissions(_snapshot).CanSave) return;

        clearAction();
        chkAcknowledged.Checked = false;
        chkPublicFilesReviewed.Checked = false;
        UpdateFileLabels();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    private void OpenOrRequestFile(string localPath, string? serverKey)
    {
        if (_busy || !PublicationAmendmentService.GetPermissions(_snapshot).CanView) return;
        if (!string.IsNullOrEmpty(localPath) && File.Exists(localPath))
        {
            try
            {
                Process.Start(new ProcessStartInfo(localPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
            }
            return;
        }

        RequestOpenFile(serverKey);
    }

    private void RequestOpenFile(string? key)
    {
        if (_busy || !PublicationAmendmentService.GetPermissions(_snapshot).CanDownloadFile || string.IsNullOrEmpty(key)) return;
        _selectedFileKey = key;
        OpenFileRequested?.Invoke(this, EventArgs.Empty);
    }

    private void RequestDownload(string? key)
    {
        if (_busy || !PublicationAmendmentService.GetPermissions(_snapshot).CanDownloadFile || string.IsNullOrEmpty(key)) return;
        _selectedFileKey = key;
        DownloadFileRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnNewDossierClicked(object? sender, EventArgs e)
    {
        if (_busy || _recovery != PublicationAmendmentRecovery.None || !PublicationAmendmentService.GetPermissions(_snapshot).CanSave || _snapshot?.Version?.State != "Published") return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        var confirm = MessageBox.Show(
            this,
            isEn
                ? "Start a new amendment dossier for this published article? (Requires fresh PDFs and independent verification grounds)"
                : "Lập hồ sơ đính chính hoặc thu hồi mới? Bạn cần chọn lại file PDF và nhập căn cứ xử lý.",
            isEn ? "Confirm New Dossier" : "Xác nhận lập hồ sơ mới",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (confirm != DialogResult.Yes) return;

        _rendering = true;
        try
        {
            _localEvidencePath = string.Empty;
            _localNoticePdfPath = string.Empty;
            _localCorrectedPdfPath = string.Empty;
            chkAcknowledged.Checked = false;
            chkPublicFilesReviewed.Checked = false;

            txtProcessBasis.Clear();
            txtResponseNote.Clear();
            txtFindings.Clear();
            txtPublicTitle.Clear();
            txtPublicText.Clear();
            txtAuthorMessage.Clear();
            txtSaveNote.Clear();
            txtSubmitNote.Clear();
            txtReturnNote.Clear();
            txtApproveNote.Clear();
            txtPublishNote.Clear();

            cboKind.SelectedIndex = 0;
            cboResponseState.SelectedIndex = 2;

            radSave.Checked = true;
            radSubmit.Checked = false;
            radReturn.Checked = false;
            radApprove.Checked = false;
            radPublish.Checked = false;

            _newDossier = true;
            cboAuthorities.SelectedIndex = -1;
        }
        finally
        {
            _rendering = false;
        }

        UpdateCounters();
        UpdateBadges();
        UpdateFileLabels();
        UpdateControlPermissions();
        UpdateFooterButton();
        tabControl.SelectedTab = tabDossier;
    }

    private void OnHistoryActionSelected(object? sender, EventArgs e)
    {
        if (dgvActions.CurrentRow?.Tag is not PublicationAmendmentAudit audit)
        {
            ClearHistoryDetail();
            return;
        }

        var v = audit.Version;
        lblHistMetaVersionValue.Text = $"#{v.Number}";
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblHistMetaKindValue.Text = v.Kind == "Retraction" ? (isEn ? "Retraction" : "Thu hồi sau xuất bản") : (isEn ? "Correction" : "Đính chính bài báo");
        lblHistMetaEditorValue.Text = v.EditorName;
        lblHistMetaAuthorityValue.Text = v.AuthorityName;
        lblHistMetaSavedValue.Text = v.SavedUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
        lblHistMetaStateValue.Text = v.State switch
        {
            "Editing"=>isEn?"Editing":"Đang soạn", "PendingAuthority"=>isEn?"Pending approval":"Chờ duyệt",
            "Returned"=>isEn?"Updates requested":"Cần bổ sung", "Approved"=>isEn?"Approved":"Đã duyệt",
            "Published"=>isEn?"Published":"Đã công bố", "Superseded"=>isEn?"Superseded":"Đã thay thế", _=>v.State
        };

        txtHistProcessBasis.Text = v.ProcessBasis;
        txtHistResponseNote.Text = $"[{v.ResponseState}] {v.ResponseNote}";
        txtHistFindings.Text = v.Findings;
        txtHistPublicTitle.Text = v.PublicTitle;
        txtHistPublicText.Text = v.PublicText;
        txtHistAuthorMessage.Text = v.AuthorMessage;
        txtHistActionNote.Text = audit.Note + "\r\n" + (v.SubmissionNote ?? "") + "\r\n" + (v.DecisionNote ?? "") + "\r\n" + v.Basis.Source.Title + " · " + v.Basis.Doi + " · " + v.Basis.IssueTitle + "\r\n" + string.Join("; ",v.Basis.Source.Authors.Select(a=>a.Name+" ("+a.Email+")"));

        bool canDownload = !_busy && PublicationAmendmentService.GetPermissions(_snapshot).CanDownloadFile;
        btnHistEvidence.Enabled = canDownload && v.Evidence != null;
        btnHistEvidence.Tag = v.Evidence?.Key;

        btnHistNoticePdf.Enabled = canDownload && v.NoticePdf != null;
        btnHistNoticePdf.Tag = v.NoticePdf?.Key;

        btnHistCorrectedPdf.Enabled = canDownload && v.CorrectedPdf != null;
        btnHistCorrectedPdf.Tag = v.CorrectedPdf?.Key;
        btnHistCorrectedPdf.Visible = v.CorrectedPdf != null;
    }

    private void ClearHistoryDetail()
    {
        lblHistMetaVersionValue.Text = "—";
        lblHistMetaKindValue.Text = "—";
        lblHistMetaEditorValue.Text = "—";
        lblHistMetaAuthorityValue.Text = "—";
        lblHistMetaSavedValue.Text = "—";
        lblHistMetaStateValue.Text = "—";

        txtHistProcessBasis.Clear();
        txtHistResponseNote.Clear();
        txtHistFindings.Clear();
        txtHistPublicTitle.Clear();
        txtHistPublicText.Clear();
        txtHistAuthorMessage.Clear();
        txtHistActionNote.Clear();

        btnHistEvidence.Enabled = false;
        btnHistEvidence.Tag = null;
        btnHistNoticePdf.Enabled = false;
        btnHistNoticePdf.Tag = null;
        btnHistCorrectedPdf.Enabled = false;
        btnHistCorrectedPdf.Tag = null;
    }

    private void OnHistoryEvidenceClicked(object? sender, EventArgs e)
    {
        if (btnHistEvidence.Tag is string key) RequestOpenFile(key);
    }

    private void OnHistoryNoticePdfClicked(object? sender, EventArgs e)
    {
        if (btnHistNoticePdf.Tag is string key) RequestOpenFile(key);
    }

    private void OnHistoryCorrectedPdfClicked(object? sender, EventArgs e)
    {
        if (btnHistCorrectedPdf.Tag is string key) RequestOpenFile(key);
    }

    private string GetSelectedAction()
    {
        if (radSave.Checked) return "Save";
        if (radSubmit.Checked) return "Submit";
        if (radReturn.Checked) return "Return";
        if (radApprove.Checked) return "Approve";
        if (radPublish.Checked) return "Publish";
        return string.Empty;
    }

    private string GetSelectedKind() => (cboKind.SelectedItem as DropdownItem)?.Value ?? "Correction";

    private string GetSelectedResponseState() => (cboResponseState.SelectedItem as DropdownItem)?.Value ?? "Received";

    private Control CurrentNoteField() => radSave.Checked ? txtSaveNote : radSubmit.Checked ? txtSubmitNote : radReturn.Checked ? txtReturnNote : radApprove.Checked ? txtApproveNote : txtPublishNote;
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
        if (radReturn.Checked) return txtReturnNote.Text;
        if (radApprove.Checked) return txtApproveNote.Text;
        if (radPublish.Checked) return txtPublishNote.Text;
        return string.Empty;
    }

    private bool IsDirtyComparedToSavedVersion()
    {
        if (_snapshot?.Version == null) return true;
        if (_snapshot.Version.State == "Published") return true;

        var v = _snapshot.Version;
        if (GetSelectedKind() != v.Kind) return true;
        if (GetSelectedAuthorityId() != v.AuthorityId) return true;
        if (txtProcessBasis.Text.Trim() != v.ProcessBasis) return true;
        if (GetSelectedResponseState() != v.ResponseState) return true;
        if (txtResponseNote.Text.Trim() != v.ResponseNote) return true;
        if (txtFindings.Text.Trim() != v.Findings) return true;
        if (txtPublicTitle.Text.Trim() != v.PublicTitle) return true;
        if (txtPublicText.Text.Trim() != v.PublicText) return true;
        if (txtAuthorMessage.Text.Trim() != v.AuthorMessage) return true;
        if (!string.IsNullOrEmpty(_localEvidencePath)) return true;
        if (!string.IsNullOrEmpty(_localNoticePdfPath)) return true;
        if (!string.IsNullOrEmpty(_localCorrectedPdfPath)) return true;

        return false;
    }

    private void OnExecuteClicked(object? sender, EventArgs e)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        if (_busy || _recovery != PublicationAmendmentRecovery.None || tabControl.SelectedTab == tabHistory) return;

        if (string.IsNullOrEmpty(action))
        {
            SetError(isEn ? "Please select a workflow action." : "");
            return;
        }

        if (action != "Return" && !chkPublicFilesReviewed.Checked)
        {
            SetFieldError(chkPublicFilesReviewed,isEn
                ? "Confirm that you checked the public content and files."
                : "Đánh dấu xác nhận đã kiểm tra nội dung và file công khai.");
            return;
        }

        if (!chkAcknowledged.Checked)
        {
            SetFieldError(chkAcknowledged,isEn
                ? "Confirm the dossier and your authority before continuing."
                : "Đánh dấu xác nhận đã kiểm tra hồ sơ và người phê duyệt.");
            return;
        }

        string note = GetSelectedNote().Trim();
        if (note.Length < 10 || note.Length > 4000)
        {
            SetFieldError(CurrentNoteField(),isEn
                ? "Action note must be between 10 and 4000 characters."
                : "Ý kiến xử lý phải từ 10 đến 4000 ký tự.");
            return;
        }

        if (action == "Save")
        {
            string kind = GetSelectedKind();
            if (kind is not ("Correction" or "Retraction"))
            {
                SetError(isEn ? "Select a valid amendment kind." : "Chọn hình thức xử lý hợp lệ.");
                return;
            }

            if (GetSelectedAuthorityId() <= 0)
            {
                SetError(isEn ? "The responsible Editor-in-Chief could not be identified from the current dossier." : "Chưa xác định được tài khoản Tổng biên tập phụ trách hồ sơ.");
                return;
            }

            string pb = txtProcessBasis.Text.Trim();
            if (pb.Length < 20 || pb.Length > 4000)
            {
                SetFieldError(txtProcessBasis,isEn
                    ? "Process basis must be between 20 and 4000 characters."
                    : "Căn cứ xử lý phải từ 20 đến 4000 ký tự.");
                return;
            }

            string rs = GetSelectedResponseState();
            if (rs is not ("Received" or "NotApplicableByPolicy" or "Pending"))
            {
                SetFieldError(cboResponseState,isEn ? "Select author response state." : "Chọn tình trạng giải trình tác giả.");
                return;
            }

            string rn = txtResponseNote.Text.Trim();
            if (rn.Length < 20 || rn.Length > 4000)
            {
                SetFieldError(txtResponseNote,isEn
                    ? "Response note must be between 20 and 4000 characters."
                    : "Chi tiết giải trình hoặc căn cứ không áp dụng phải từ 20 đến 4000 ký tự.");
                return;
            }

            string fd = txtFindings.Text.Trim();
            if (fd.Length < 20 || fd.Length > 4000)
            {
                SetFieldError(txtFindings,isEn
                    ? "Verification findings must be between 20 and 4000 characters."
                    : "Kết luận xác minh phải từ 20 đến 4000 ký tự.");
                return;
            }

            string pt = txtPublicTitle.Text.Trim();
            if (pt.Length < 10 || pt.Length > 250)
            {
                SetFieldError(txtPublicTitle,isEn
                    ? "Public notice title must be between 10 and 250 characters."
                    : "Tiêu đề thông báo công khai phải từ 10 đến 250 ký tự.");
                return;
            }

            string px = txtPublicText.Text.Trim();
            if (px.Length < 20 || px.Length > 10000)
            {
                SetFieldError(txtPublicText,isEn
                    ? "Public notice text must be between 20 and 10000 characters."
                    : "Nội dung thông báo công khai phải từ 20 đến 10000 ký tự.");
                return;
            }

            string am = txtAuthorMessage.Text.Trim();
            if (am.Length < 10 || am.Length > 4000)
            {
                SetFieldError(txtAuthorMessage,isEn
                    ? "Author notification message must be between 10 and 4000 characters."
                    : "Thông báo gửi tác giả phải từ 10 đến 4000 ký tự.");
                return;
            }

            bool isNew = _snapshot?.Version == null || _snapshot.Version.State == "Published";
            if (isNew)
            {
                if (string.IsNullOrEmpty(_localEvidencePath))
                {
                    SetError(isEn
                        ? "New amendment dossier requires an internal evidence PDF."
                        : "Hồ sơ mới bắt buộc chọn file PDF bằng chứng nội bộ.");
                    return;
                }

                if (string.IsNullOrEmpty(_localNoticePdfPath))
                {
                    SetError(isEn
                        ? "New amendment dossier requires a public notice PDF."
                        : "Hồ sơ mới bắt buộc chọn file PDF thông báo công khai.");
                    return;
                }

                if (kind == "Correction" && string.IsNullOrEmpty(_localCorrectedPdfPath))
                {
                    SetError(isEn
                        ? "Correction amendment requires a corrected manuscript PDF."
                        : "Hình thức Đính chính bắt buộc chọn file PDF bản thảo sửa.");
                    return;
                }
            }
            else
            {
                var v = _snapshot!.Version!;
                bool groundsChanged = kind != v.Kind ||
                                      GetSelectedAuthorityId() != v.AuthorityId ||
                                      pb != v.ProcessBasis ||
                                      rs != v.ResponseState ||
                                      rn != v.ResponseNote ||
                                      fd != v.Findings;

                if (groundsChanged && string.IsNullOrEmpty(_localEvidencePath))
                {
                    SetError(isEn
                        ? "Grounds or verification findings changed; a fresh internal evidence PDF is required."
                        : "Căn cứ hoặc kết luận đã đổi. Hãy đính kèm tài liệu xác minh mới (PDF).");
                    return;
                }

                bool publicContentChanged = kind != v.Kind || pt != v.PublicTitle || px != v.PublicText;
                if (publicContentChanged && string.IsNullOrEmpty(_localNoticePdfPath))
                {
                    SetError(isEn
                        ? "Public notice title or text changed; a fresh public notice PDF is required."
                        : "Tiêu đề hoặc nội dung công khai đã thay đổi; bắt buộc đính kèm file PDF thông báo mới.");
                    return;
                }

                if (kind == "Correction" && v.CorrectedPdf == null && string.IsNullOrEmpty(_localCorrectedPdfPath))
                {
                    SetError(isEn
                        ? "Correction amendment requires a corrected manuscript PDF."
                        : "Hình thức Đính chính bắt buộc đính kèm file PDF bản thảo sửa.");
                    return;
                }
            }
        }
        else if (action == "Submit")
        {
            if (IsDirtyComparedToSavedVersion())
            {
                SetError(isEn
                    ? "Dossier details have unsaved modifications. Please save dossier before submitting."
                    : "Lưu thay đổi trước khi trình duyệt.");
                return;
            }
        }
        else if (action == "Approve")
        {
            if (_snapshot?.Version?.ResponseState == "Pending")
            {
                SetError(isEn
                    ? "Dossier has pending author explanation and cannot be approved."
                    : "Chưa hoàn tất giải trình với tác giả nên Tổng biên tập chưa thể duyệt.");
                return;
            }
        }

        // Capture local file metadata
        var capturedMeta = new Dictionary<string, (long Size, DateTime Utc)>();
        foreach (var (k, p) in new[]
        {
            ("Evidence", _localEvidencePath),
            ("NoticePdf", _localNoticePdfPath),
            ("CorrectedPdf", _localCorrectedPdfPath)
        })
        {
            if (!string.IsNullOrEmpty(p))
            {
                if (!File.Exists(p))
                {
                    SetError(isEn ? $"File not found: {p}" : $"Không tìm thấy file: {p}");
                    return;
                }
                var fi = new FileInfo(p);
                if (fi.Length < 5 || fi.Length > 30 * 1024 * 1024)
                {
                    SetError(isEn ? "Each PDF file must be at most 30MB." : "Mỗi file PDF tối đa 30MB.");
                    return;
                }
                capturedMeta[k] = (fi.Length, fi.LastWriteTimeUtc);
            }
        }

        var confirmedDraft = Draft;
        using var dlg = new FrmXacNhanDinhChinhThuHoi(_snapshot!, confirmedDraft);
        _activeConfirmDialog = dlg;
        var dialogResult = dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
        _activeConfirmDialog = null;

        if (dialogResult != DialogResult.OK) return;

        // Post-dialog security and integrity verifications
        if (!ReferenceEquals(_snapshot, dlg.Snapshot))
        {
            SetError(isEn ? "The dossier changed after confirmation." : "Dữ liệu hồ sơ đã thay đổi trong quá trình xác nhận.");
            return;
        }

        if (!PublicationAmendmentService.IsCurrent(_snapshot!))
        {
            SetError(isEn ? "Session or user role has expired." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
            return;
        }

        if (_busy || _recovery != PublicationAmendmentRecovery.None || tabControl.SelectedTab == tabHistory)
        {
            SetError(isEn ? "Processing is in progress or the previous result still needs checking." : "Hệ thống đang xử lý hoặc chờ kiểm tra lại kết quả.");
            return;
        }

        if (!PublicationAmendmentService.Permitted(_snapshot!, confirmedDraft.Action))
        {
            SetError(isEn ? "Action not permitted by access policy." : "Không có quyền thực hiện thao tác này.");
            return;
        }

        if (Draft != confirmedDraft)
        {
            SetError(isEn ? "Draft values were modified after confirmation." : "Dữ liệu nháp đã thay đổi sau khi xác nhận.");
            _draftConfirmationNotice = true;
            return;
        }

        // Verify file integrity
        foreach (var (k, p) in new[]
        {
            ("Evidence", _localEvidencePath),
            ("NoticePdf", _localNoticePdfPath),
            ("CorrectedPdf", _localCorrectedPdfPath)
        })
        {
            if (!string.IsNullOrEmpty(p))
            {
                if (!File.Exists(p) || !capturedMeta.TryGetValue(k, out var meta))
                {
                    SetError(isEn ? "Local PDF file modified or deleted." : "File PDF đã thay đổi hoặc bị xóa. Chọn lại file.");
                    return;
                }
                var fi = new FileInfo(p);
                if (fi.Length != meta.Size || fi.LastWriteTimeUtc != meta.Utc)
                {
                    SetError(isEn ? "Local PDF file content changed." : "File PDF đã thay đổi. Chọn lại file.");
                    return;
                }
            }
        }

        SetError(null);
        ExecuteRequested?.Invoke(this, EventArgs.Empty);
    }

    public void BindSnapshot(PublicationAmendmentSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if (!PublicationAmendmentService.GetPermissions(snapshot).CanView) { ClearSnapshot(); return; }
        bool sameSource = _snapshot != null && _snapshot.ArticleId == snapshot.ArticleId
            && _snapshot.Revision == snapshot.Revision && _snapshot.Basis.Revision == snapshot.Basis.Revision
            && _snapshot.Basis.Source.Revision == snapshot.Basis.Source.Revision
            && _snapshot.Basis.ReleaseId == snapshot.Basis.ReleaseId && _snapshot.Version?.Id == snapshot.Version?.Id;
        preserveDraft = preserveDraft && sameSource;
        var selectedAudit = sameSource && dgvActions.CurrentCell != null ? dgvActions.CurrentRow?.Tag as PublicationAmendmentAudit : null;
        if (!sameSource) _selectedFileKey = null;
        if (!preserveDraft) _newDossier = false;
        _snapshot = snapshot;
        _rendering = true;

        try
        {
            // Populate Published Basis Tab
            lblArticleCodeAndStatus.Text = $"{snapshot.ArticleCode} — {snapshot.Basis.Source.ArticleStatus}";
            lblArticleTitle.Text = snapshot.Basis.Source.Title;

            RenderPublishedMetadata();
            lblMetaDoiValue.Text = string.IsNullOrEmpty(snapshot.Basis.Doi) ? "—" : snapshot.Basis.Doi;
            lblMetaPagesValue.Text = snapshot.Basis.StartPage.HasValue && snapshot.Basis.EndPage.HasValue
                ? $"{snapshot.Basis.StartPage} - {snapshot.Basis.EndPage}"
                : "—";

            // Bind authors grid
            dgvAuthors.Rows.Clear();
            if (snapshot.Basis.Source.Authors != null)
            {
                foreach (var author in snapshot.Basis.Source.Authors)
                {
                    dgvAuthors.Rows.Add(author.Id, author.Name, author.Email);
                }
            }

            // Populate authorities combo
            PopulateAuthorities();

            if (!preserveDraft)
            {
                _localEvidencePath = string.Empty;
                _localNoticePdfPath = string.Empty;
                _localCorrectedPdfPath = string.Empty;
                chkAcknowledged.Checked = false;
                chkPublicFilesReviewed.Checked = false;

                radSave.Checked = false;
                radSubmit.Checked = false;
                radReturn.Checked = false;
                radApprove.Checked = false;
                radPublish.Checked = false;

                txtSaveNote.Clear();
                txtSubmitNote.Clear();
                txtReturnNote.Clear();
                txtApproveNote.Clear();
                txtPublishNote.Clear();

                if (snapshot.Version != null)
                {
                    var v = snapshot.Version;

                    // Set Kind
                    for (int i = 0; i < cboKind.Items.Count; i++)
                    {
                        if ((cboKind.Items[i] as DropdownItem)?.Value == v.Kind)
                        {
                            cboKind.SelectedIndex = i;
                            break;
                        }
                    }

                    // Set Authority
                    for (int i = 0; i < cboAuthorities.Items.Count; i++)
                    {
                        if ((cboAuthorities.Items[i] as AuthorityItem)?.Id == v.AuthorityId)
                        {
                            cboAuthorities.SelectedIndex = i;
                            break;
                        }
                    }

                    // Set Response State
                    for (int i = 0; i < cboResponseState.Items.Count; i++)
                    {
                        if ((cboResponseState.Items[i] as DropdownItem)?.Value == v.ResponseState)
                        {
                            cboResponseState.SelectedIndex = i;
                            break;
                        }
                    }

                    txtProcessBasis.Text = v.ProcessBasis;
                    txtResponseNote.Text = v.ResponseNote;
                    txtFindings.Text = v.Findings;
                    txtPublicTitle.Text = v.PublicTitle;
                    txtPublicText.Text = v.PublicText;
                    txtAuthorMessage.Text = v.AuthorMessage;
                }
                else
                {
                    cboKind.SelectedIndex = 0;
                    cboResponseState.SelectedIndex = 0;
                    txtProcessBasis.Clear();
                    txtResponseNote.Clear();
                    txtFindings.Clear();
                    txtPublicTitle.Clear();
                    txtPublicText.Clear();
                    txtAuthorMessage.Clear();
                }

                // Default action based on permissions
                var perm = PublicationAmendmentService.GetPermissions(snapshot);
                if (perm.CanPublish) radPublish.Checked = true;
                else if (perm.CanApprove) radApprove.Checked = true;
                else if (perm.CanReturn) radReturn.Checked = true;
                else if (perm.CanSubmit && snapshot.Version != null && snapshot.Version.State != "Published") radSubmit.Checked = true;
                else if (perm.CanSave && (snapshot.Version == null || snapshot.Version.State != "Published")) radSave.Checked = true;
            }

            // Bind Actions History Grid
            dgvActions.DataSource = null;
            dgvActions.Rows.Clear();
            if (snapshot.Actions != null && snapshot.Actions.Count > 0)
            {
                foreach (var action in snapshot.Actions)
                {
                    int rowIdx = dgvActions.Rows.Add(
                        action.Action switch
                        {
                            "Save" => "Lưu",
                            "Submit" => "Gửi Tổng biên tập",
                            "Return" => "Trả hồ sơ",
                            "Approve" => "Phê duyệt",
                            "Publish" => "Công bố",
                            _ => action.Action
                        },
                        action.ActorName,
                        action.AtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                        action.Note
                    );
                    dgvActions.Rows[rowIdx].Tag = action;
                }

                var selected = selectedAudit == null ? null : dgvActions.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
                    r.Tag is PublicationAmendmentAudit a && a.Version.Id == selectedAudit.Version.Id
                    && a.AtUtc == selectedAudit.AtUtc && a.Action == selectedAudit.Action && a.ActorId == selectedAudit.ActorId);
                if (selected != null)
                {
                    dgvActions.CurrentCell=selected.Cells[0];
                    OnHistoryActionSelected(this,EventArgs.Empty);
                }
                else
                {
                    dgvActions.ClearSelection();
                    dgvActions.CurrentCell = null;
                    ClearHistoryDetail();
                }
            }
            else
            {
                ClearHistoryDetail();
            }
        }
        finally
        {
            _rendering = false;
        }

        UpdateCounters();
        UpdateBadges();
        UpdateFileLabels();
        UpdateActionNoteVisibility();
        UpdateControlPermissions();
        UpdateFooterButton();
        FitReadablePublicationAmendment();
    }

    public void ClearSnapshot()
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
        {
            try { _activeConfirmDialog.Close(); }
            catch { }
            _activeConfirmDialog = null;
        }

        _snapshot = null;
        _newDossier = false;
        _errorMessage = _outcomeMessage = null;
        _localEvidencePath = string.Empty;
        _localNoticePdfPath = string.Empty;
        _localCorrectedPdfPath = string.Empty;
        _selectedFileKey = null;

        _rendering = true;
        try
        {
            lblArticleCodeAndStatus.Text = "Mã bài: ...";
            lblArticleTitle.Text = "Tiêu đề: ...";

            lblMetaIssueValue.Text = "—";
            lblMetaDoiValue.Text = "—";
            lblMetaPagesValue.Text = "—";
            lblMetaPublishedValue.Text = "—";
            lblMetaHoldValue.Text = "—";
            lblMetaRetractedValue.Text = "—";

            dgvAuthors.Rows.Clear();
            dgvActions.Rows.Clear();
            cboAuthorities.Items.Clear();

            txtProcessBasis.Clear();
            txtResponseNote.Clear();
            txtFindings.Clear();
            txtPublicTitle.Clear();
            txtPublicText.Clear();
            txtAuthorMessage.Clear();

            txtSaveNote.Clear();
            txtSubmitNote.Clear();
            txtReturnNote.Clear();
            txtApproveNote.Clear();
            txtPublishNote.Clear();

            chkAcknowledged.Checked = false;
            chkPublicFilesReviewed.Checked = false;

            radSave.Checked = false;
            radSubmit.Checked = false;
            radReturn.Checked = false;
            radApprove.Checked = false;
            radPublish.Checked = false;

            ClearHistoryDetail();
        }
        finally
        {
            _rendering = false;
        }

        UpdateCounters();
        UpdateBadges();
        UpdateFileLabels();
        UpdateActionNoteVisibility();
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    public void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    public void SetRecovery(PublicationAmendmentRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
        UpdateFooterButton();
    }

    public void SetError(string? message)
    {
        _draftConfirmationNotice = false;
        _errorMessage = message;
        UpdateControlPermissions();
    }

    public void SetOutcome(string? message)
    {
        _outcomeMessage = message;
        UpdateControlPermissions();
    }
}
