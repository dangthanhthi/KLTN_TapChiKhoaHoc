﻿using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmCheBanBanInThu : Form, IProofProductionView
{
    private ProofProductionSnapshot? _snapshot;
    private ProofProductionRecovery _recovery = ProofProductionRecovery.None;
    private bool _busy;
    private bool _editingNewVersion;
    private bool _bindingFiles;
    private string? _selectedFileKey;
    private string? _localPdfPath;
    private Action? _languageChangedHandler;
    private Form? _activeConfirmDialog;

    #region IProofProductionView Events & Properties

    public event EventHandler? ReloadRequested;
    public event EventHandler? UploadRequested;
    public event EventHandler? SendRequested;
    public event EventHandler? CompleteRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    public ProofProductionUploadDraft UploadDraft => new(
        _localPdfPath ?? string.Empty,
        chkSourceCompared.Checked,
        chkFormattingOnly.Checked,
        txtUploadInternalNote.Text ?? string.Empty
    );

    public ProofProductionSendDraft SendDraft => new(
        dtpDeadline.Value,
        txtSendInstructions.Text ?? string.Empty
    );

    public string? SelectedFileKey => _selectedFileKey;

    #endregion

    public FrmCheBanBanInThu()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        btnUploadAndSend.Click += OnUploadAndSendClicked;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        ConfigureResponsiveLayout();
        ClearSnapshot();
        WireEvents();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableProduction();
        ConfigureSmoothScrolling();
        FormClosing += (_, e) => { if (_busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; };
    }

    private void WireEvents()
    {
        Resize += (s, e) => HandleFormResize();

        // Header and banner buttons
        btnReload.Click += (s, e) => ReloadRequested?.Invoke(this, EventArgs.Empty);
        btnClose.Click += (s, e) => Close();
                    btnCloseFooter.Click += (s, e) => Close();
            btnViewDossier.Click += (s, e) =>
            {
                if (_snapshot != null && _snapshot.ArticleId > 0)
                {
                    using var frm = new FrmChiTietBaiBao(_snapshot.ArticleId);
                    frm.ShowDialog(this);
                }
            };
        btnRetry.Click += (s, e) => RetryRequested?.Invoke(this, EventArgs.Empty);

        // File picker
        btnSelectPdf.Click += OnSelectPdfClicked;

        // Counters
        txtUploadInternalNote.TextChanged += (s, e) => UpdateCounters();
        txtSendInstructions.TextChanged += (s, e) => UpdateCounters();

        // Upload actions
        btnSavePdf.Click += OnSavePdfClicked;
        btnUploadFooter.Click += (s, e) =>
        {
            tabControl.SelectedTab = tabProduction;
            pnlProductionScroll.ScrollControlIntoView(pnlUploadCard);
            OnSavePdfClicked(s, e);
        };
        btnNewVersion.Click += OnNewVersionClicked;

        // Send actions
        btnSendProof.Click += OnSendProofClicked;
        btnSendFooter.Click += (s, e) =>
        {
            tabControl.SelectedTab = tabProduction;
            pnlProductionScroll.ScrollControlIntoView(pnlSendCard);
            OnSendProofClicked(s, e);
        };

        // Complete action
        btnComplete.Click += OnCompleteClicked;

        // Grid file actions
        dgvFiles.SelectionChanged += OnFilesSelectionChanged;
        btnOpenFile.Click += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(_selectedFileKey))
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };
        btnDownloadFile.Click += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(_selectedFileKey))
            {
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        tabControl.SelectedIndexChanged += (_, _) => UpdateControlPermissions();
        dgvHistory.CurrentCellChanged += (_, _) => { RenderSelectedHistoryDetails(); UpdateControlPermissions(); };
        // History selection & download
        dgvHistory.SelectionChanged += (s, e) => RenderSelectedHistoryDetails();
        btnDownloadHistoryFile.Click += OnDownloadHistoryFileClicked;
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

    #region Action Handlers

    private void OnSelectPdfClicked(object? sender, EventArgs e)
    {
        if (_busy || _recovery != ProofProductionRecovery.None || ViewingOldHistory || !ProofProductionService.GetPermissions(_snapshot).CanUpload) return;
        var source = _snapshot;
        bool isEn = LanguageService.CurrentLanguage == "en";
        using var openDlg = new OpenFileDialog
        {
            Filter = isEn ? "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*" : "File PDF (*.pdf)|*.pdf|Tất cả file (*.*)|*.*",
            Title = isEn ? "Select Galley Proof PDF" : "Chọn file PDF bản in thử",
            CheckFileExists = true,
            Multiselect = false
        };

        if (openDlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
        {
            if (!ReferenceEquals(source, _snapshot) || source == null || !ProofProductionService.IsCurrent(source)
                || !ProofProductionService.GetPermissions(source).CanUpload) return;
            try
            {
                var fileInfo = new FileInfo(openDlg.FileName);
                if (fileInfo.Length < 5 || fileInfo.Length > 30 * 1024 * 1024)
                {
                    SetError(isEn
                        ? "Selected PDF file size must be between 1 byte and 30 MB."
                        : "File PDF phải có dung lượng lớn hơn 0 và không quá 30 MB.");
                    return;
                }

                if (!string.Equals(fileInfo.Extension, ".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    SetError(isEn ? "The selected file must have a .pdf extension." : "File được chọn phải có phần mở rộng .pdf.");
                    return;
                }

                _localPdfPath = openDlg.FileName;
                chkSourceCompared.Checked = chkFormattingOnly.Checked = false;
                lblSelectedPdfName.Text = Path.GetFileName(_localPdfPath);
                lblSelectedPdfSize.Text = $"({FormatFileSize(fileInfo.Length)})";
                SetError(null);
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
            }
        }
    }

    private void OnNewVersionClicked(object? sender, EventArgs e)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_busy || _recovery != ProofProductionRecovery.None || ViewingOldHistory) return;
        var perms = ProofProductionService.GetPermissions(_snapshot);
        if (!perms.CanUpload)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot prepare new galley proof." : "Hiện chưa thể tạo bản in thử mới."));
            return;
        }

        _editingNewVersion = true;
        UpdateControlPermissions();
        chkSourceCompared.Checked = false;
        chkFormattingOnly.Checked = false;
        _localPdfPath = null;
        lblSelectedPdfName.Text = isEn ? "Select new PDF file (max 30 MB)..." : "Chưa chọn file PDF mới (tối đa 30 MB)";
        lblSelectedPdfSize.Text = "";
        txtUploadInternalNote.Clear();
        pnlProductionScroll.ScrollControlIntoView(pnlUploadCard);
        btnSelectPdf.Focus();
    }

    private bool ValidateUploadInput()
    {
        if (_busy || _recovery != ProofProductionRecovery.None || ViewingOldHistory) return false;
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null)
        {
            SetError(isEn ? "No manuscript loaded." : "Chưa có thông tin bài báo.");
            return false;
        }

        var perms = ProofProductionService.GetPermissions(_snapshot);
        if (!perms.CanUpload)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot upload proof PDF." : "Không có quyền lưu bản in thử."));
            return false;
        }

        if (string.IsNullOrWhiteSpace(_localPdfPath) || !File.Exists(_localPdfPath))
        {
            SetError(isEn ? "Please select a valid PDF file (max 30 MB)." : "Vui lòng chọn file PDF bản in thử (tối đa 30 MB).");
            btnSelectPdf.Focus();
            return false;
        }

        if (!chkSourceCompared.Checked)
        {
            SetError(isEn
                ? "Please verify that the proof has been compared with the accepted manuscript."
                : "Vui lòng xác nhận đã đối chiếu đúng với bản được Tổng biên tập chấp nhận.");
            chkSourceCompared.Focus();
            return false;
        }

        if (!chkFormattingOnly.Checked)
        {
            SetError(isEn
                ? "Please verify that adjustments are formatting-only and do not alter scientific content."
                : "Vui lòng xác nhận chỉ chỉnh sửa hình thức trình bày, không thay đổi nội dung khoa học.");
            chkFormattingOnly.Focus();
            return false;
        }

        string note = txtUploadInternalNote.Text?.Trim() ?? string.Empty;
        if (note.Length < 10 || note.Length > 2000)
        {
            SetError(isEn
                ? "Editor internal note must be between 10 and 2000 characters."
                : "Ghi chú nội bộ Biên tập viên phải từ 10 đến 2000 ký tự.");
            txtUploadInternalNote.Focus();
            return false;
        }

        SetError(null);

        return true;
    }

    private void OnSavePdfClicked(object? sender, EventArgs e)
    {
        if (!ValidateUploadInput()) return;
        var confirmed = _snapshot!; var upload = UploadDraft; var send = SendDraft;
        using var dialog = new FrmXacNhanCheBan(confirmed, "Upload", upload);
        _activeConfirmDialog = dialog;
        try
        {
            if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
            {
                if (ConfirmationCurrent(confirmed, upload, send, "Upload") && dialog.HasConfirmedPdf)
                {
                    UploadRequested?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        finally
        {
            _activeConfirmDialog = null;
        }
    }

    private bool ValidateSendInput(bool requireSavedPdf = true)
    {
        if (_busy || _recovery != ProofProductionRecovery.None || ViewingOldHistory) return false;
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null)
        {
            SetError(isEn ? "No manuscript loaded." : "Chưa có thông tin bài báo.");
            return false;
        }

        var perms = ProofProductionService.GetPermissions(_snapshot);
        if (requireSavedPdf ? !perms.CanSend : !perms.CanUpload)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot send proof to author." : "Không có quyền gửi bản in thử cho tác giả."));
            return false;
        }

        if (requireSavedPdf && _snapshot.Version == null)
        {
            SetError(isEn ? "No saved PDF version available to send." : "Chưa có phiên bản PDF đã lưu để gửi.");
            return false;
        }

        if (requireSavedPdf && _snapshot.Version!.ProofId.HasValue)
        {
            SetError(isEn ? "This galley proof version has already been sent to the author." : "Bản in thử này đã được gửi cho tác giả trước đó.");
            return false;
        }

        var minDeadline = TimeZoneHelper.VietnamNow.AddHours(2);
        var maxDeadline = TimeZoneHelper.VietnamNow.AddDays(30);
        if (dtpDeadline.Value < minDeadline || dtpDeadline.Value > maxDeadline)
        {
            SetError(isEn
                ? "Response deadline must be between 2 hours and 30 days from now."
                : "Hạn phản hồi phải từ 2 giờ đến 30 ngày kể từ hiện tại.");
            dtpDeadline.Focus();
            return false;
        }

        string instructions = txtSendInstructions.Text?.Trim() ?? string.Empty;
        if (instructions.Length < 10 || instructions.Length > 2000)
        {
            SetError(isEn
                ? "Instructions to author must be between 10 and 2000 characters."
                : "Hướng dẫn gửi tác giả phải từ 10 đến 2000 ký tự.");
            txtSendInstructions.Focus();
            return false;
        }

        SetError(null);

        return true;
    }

    private void OnSendProofClicked(object? sender, EventArgs e)
    {
        if (!ValidateSendInput()) return;
        var confirmed = _snapshot!; var upload = UploadDraft; var send = SendDraft;
        using var dialog = new FrmXacNhanCheBan(confirmed, "Send", sendDraft: send);
        _activeConfirmDialog = dialog;
        try
        {
            if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
            {
                if (ConfirmationCurrent(confirmed, upload, send, "Send"))
                {
                    SendRequested?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        finally
        {
            _activeConfirmDialog = null;
        }
    }

    private void OnCompleteClicked(object? sender, EventArgs e)
    {
        if (_busy || _recovery != ProofProductionRecovery.None || ViewingOldHistory) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null)
        {
            SetError(isEn ? "No manuscript loaded." : "Chưa có thông tin bài báo.");
            return;
        }

        var perms = ProofProductionService.GetPermissions(_snapshot);
        if (!perms.CanComplete)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot complete proof production." : "Chưa đủ điều kiện hoàn tất chế bản."));
            return;
        }

        SetError(null);

        var confirmed = _snapshot!; var upload = UploadDraft; var send = SendDraft;
        using var dialog = new FrmXacNhanCheBan(_snapshot, "Complete");
        _activeConfirmDialog = dialog;
        try
        {
            if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
            {
                if (ConfirmationCurrent(confirmed, upload, send, "Complete"))
                {
                    CompleteRequested?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        finally
        {
            _activeConfirmDialog = null;
        }
    }

    private void OnFilesSelectionChanged(object? sender, EventArgs e)
    {
        if (_bindingFiles) return;
        if (dgvFiles.SelectedRows.Count > 0)
        {
            _selectedFileKey = dgvFiles.SelectedRows[0].Cells["colFileKey"].Value?.ToString();
        }
        else
        {
            _selectedFileKey = null;
        }

        var perms = ProofProductionService.GetPermissions(_snapshot);
        btnOpenFile.Enabled = !_busy && _recovery == ProofProductionRecovery.None && perms.CanDownloadFile && !string.IsNullOrWhiteSpace(_selectedFileKey);
        btnDownloadFile.Enabled = btnOpenFile.Enabled;
    }

    private void OnDownloadHistoryFileClicked(object? sender, EventArgs e)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_busy || _recovery != ProofProductionRecovery.None || !ProofProductionService.GetPermissions(_snapshot).CanDownloadFile) return;
        if (_snapshot?.History == null || dgvHistory.SelectedRows.Count == 0) return;

        if (dgvHistory.SelectedRows[0].Tag is not ProofProductionVersion v) return;
        var fileInFiles = _snapshot.Files?.FirstOrDefault(f => f.Key == "proof-" + v.Id.ToString("N"));
        if (fileInFiles == null)
        {
            SetError(isEn ? "File not found in attached files list." : "Không tìm thấy file tương ứng trong danh sách file đính kèm.");
            return;
        }

        _selectedFileKey = fileInFiles.Key;
        DownloadFileRequested?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    #region IProofProductionView Implementation

    public void BindSnapshot(ProofProductionSnapshot snapshot, bool preserveDraft = false)
    {
        if (!ProofProductionService.IsCurrent(snapshot)) { ClearSnapshot(); return; }
        bool same = _snapshot != null && _snapshot.ArticleId == snapshot.ArticleId && _snapshot.Basis == snapshot.Basis
            && _snapshot.Revision == snapshot.Revision && _snapshot.Version?.Id == snapshot.Version?.Id;
        preserveDraft = preserveDraft && same;
        if (!same) { _selectedFileKey = null; dgvHistory.ClearSelection(); dgvHistory.CurrentCell = null; }
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        if (!preserveDraft) _editingNewVersion = false;

        if (!preserveDraft)
        {
            chkSourceCompared.Checked = false;
            chkFormattingOnly.Checked = false;
            _localPdfPath = null;
            lblSelectedPdfName.Text = LanguageService.CurrentLanguage == "en"
                ? "No PDF selected (max 30 MB)"
                : "Chưa chọn file PDF (tối đa 30 MB)";
            lblSelectedPdfSize.Text = "";
            txtUploadInternalNote.Clear();

            dtpDeadline.Value = TimeZoneHelper.VietnamNow.AddDays(3);
            txtSendInstructions.Clear();
        }

        bool hadSelectedFile = !string.IsNullOrWhiteSpace(_selectedFileKey);
        UpdateStageBadge();
        RenderFilesGrid();
        RenderHistoryGrid();
        UpdateControlPermissions();
        UpdateCounters();
        if (!hadSelectedFile)
        {
            void ClearAutomaticSelection()
            {
                if (IsDisposed || !ReferenceEquals(_snapshot, snapshot)) return;
                _bindingFiles = true;
                dgvFiles.CurrentCell = null;
                dgvFiles.ClearSelection();
                _selectedFileKey = null;
                _bindingFiles = false;
                btnOpenFile.Enabled = btnDownloadFile.Enabled = false;
            }
            ClearAutomaticSelection();
            if (IsHandleCreated) BeginInvoke((Action)ClearAutomaticSelection);
        }
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        _snapshot = null;
        _editingNewVersion = false;
        _recovery = ProofProductionRecovery.None;
        _selectedFileKey = null;
        _localPdfPath = null;

        if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
        {
            _activeConfirmDialog.DialogResult = DialogResult.Cancel;
            _activeConfirmDialog.Close();
            _activeConfirmDialog = null;
        }

        lblArticleCode.Text = "Mã bài: —";
        lblArticleTitle.Text = "Tiêu đề: —";
        lblStatusBadge.Text = "Trạng thái: —";
        lblStageBadge.Text = "CHẾ BẢN: —";
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleBadge.Text = "Vai trò: —";

        lblBasisKindValue.Text = "—";
        lblBasisDecisionValue.Text = "—";
        lblBasisAcceptedValue.Text = "—";
        lblBasisSourceFileValue.Text = "—";
        lblBasisWarning.Visible = false;

        lblSavedVersionValue.Text = "—";
        lblSavedFileNameValue.Text = "—";
        lblSavedEditorValue.Text = "—";
        lblSavedAtValue.Text = "—";
        txtSavedInternalNote.Clear();

        chkSourceCompared.Checked = false;
        chkFormattingOnly.Checked = false;
        lblSelectedPdfName.Text = "Chưa chọn file PDF (tối đa 30 MB)";
        lblSelectedPdfSize.Text = "";
        txtUploadInternalNote.Clear();

        lblProofStateValue.Text = "—";
        lblProofSentValue.Text = "—";
        lblProofDeadlineValue.Text = "—";
        lblProofRespondedValue.Text = "—";
        txtProofInstructions.Clear();
        txtProofResponseNote.Clear();

        txtSendInstructions.Clear();
        txtHistDetailText.Clear();

        dgvFiles.Rows.Clear();
        dgvHistory.Rows.Clear();

        pnlErrorBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlRecoveryBanner.Visible = false;
        pnlNoticeBanner.Visible = false;

        UpdateControlPermissions();
        UpdateCounters();
    }

    public void SetBusy(bool busy)
    {
        _busy = busy;
        btnClose.Enabled = btnCloseFooter.Enabled = btnViewDossier.Enabled = !busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        UpdateControlPermissions();
    }

    public void SetRecovery(ProofProductionRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
    }

    public void SetError(string? message)
    {
        pnlErrorBanner.Visible = !string.IsNullOrWhiteSpace(message);
        lblErrorMessage.Text = message ?? string.Empty;
    }

    public void SetOutcome(string? message)
    {
        pnlOutcomeBanner.Visible = !string.IsNullOrWhiteSpace(message);
        lblOutcomeMessage.Text = message ?? string.Empty;
    }

    #endregion
}
