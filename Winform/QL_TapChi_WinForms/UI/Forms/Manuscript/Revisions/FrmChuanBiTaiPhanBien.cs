using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChuanBiTaiPhanBien : Form, IRereviewPackageView
{
    #region Fields

    private void SetInputError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private RereviewPackageSnapshot? _snapshot;
    private RereviewPackageRecovery _recovery = RereviewPackageRecovery.None;
    private bool _isBusy;
    private string? _selectedFileKey;
    private Action? _languageChangedHandler;
    private bool _isBindingGrids;
    private bool _repreparing;
    private string _manuscriptPath = string.Empty;
    private string _responsePath = string.Empty;

    #endregion

    #region Public Events (IRereviewPackageView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? SavePackageRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    #endregion

    #region Public Properties (IRereviewPackageView)

    public string? SelectedFileKey => _selectedFileKey;

    public RereviewPackageDraft Draft => new(
        _manuscriptPath,
        _responsePath,
        chkAuthorsRemoved.Checked,
        chkMetadataRemoved.Checked,
        chkResponseAnonymized.Checked,
        chkContentMatched.Checked
    );

    #endregion

    #region Constructor & Lifecycle

    public FrmChuanBiTaiPhanBien()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableRereviewPackage();
        QL_TapChi_WinForms.UI.Styles.EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage), (pnlNoticeBanner,lblNoticeBannerText));
    }

    private void WireEventHandlers()
    {
        // Header & Navigation
        btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => { if (!_isBusy && _recovery == RereviewPackageRecovery.RetryPending) RetryRequested?.Invoke(this, EventArgs.Empty); };

        // Grids & Selection Sync
        dgvSourceFiles.CurrentCellChanged += DgvSourceFiles_SelectionChanged;
        dgvSourceFiles.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0 && btnOpenSourceFile.Enabled)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        dgvPackageFiles.CurrentCellChanged += DgvPackageFiles_SelectionChanged;
        dgvPackageFiles.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0 && btnOpenPackageFile.Enabled)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        // File Actions
        btnOpenSourceFile.Click += (s, e) => { if (btnOpenSourceFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnDownloadSourceFile.Click += (s, e) => { if (btnDownloadSourceFile.Enabled) DownloadFileRequested?.Invoke(this, EventArgs.Empty); };

        btnOpenPackageFile.Click += (s, e) => { if (btnOpenPackageFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnDownloadPackageFile.Click += (s, e) => { if (btnDownloadPackageFile.Enabled) DownloadFileRequested?.Invoke(this, EventArgs.Empty); };

        btnRepreparePackage.Click += (s, e) =>
        {
            if(_isBusy||_recovery!=RereviewPackageRecovery.None||!RereviewPackageService.GetPermissions(_snapshot).CanUpload)return;
            _repreparing = true;
            UpdateControlPermissions();
            pnlScrollContainer.ScrollControlIntoView(pnlPrepareCard);
            btnBrowseManuscript.Focus();
        };

        // File Pickers
        btnBrowseManuscript.Click += (s, e) => BrowseManuscriptFile();
        btnBrowseResponse.Click += (s, e) => BrowseResponseFile();

        // Checkboxes & Path text changes
        txtManuscriptPath.TextChanged += (s, e) => UpdateControlPermissions();
        txtResponsePath.TextChanged += (s, e) => UpdateControlPermissions();
        chkAuthorsRemoved.CheckedChanged += (s, e) => UpdateControlPermissions();
        chkMetadataRemoved.CheckedChanged += (s, e) => UpdateControlPermissions();
        chkResponseAnonymized.CheckedChanged += (s, e) => UpdateControlPermissions();
        chkContentMatched.CheckedChanged += (s, e) => UpdateControlPermissions();

        // Save Button
        btnSavePackage.Click += BtnSavePackage_Click;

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

    #region IRereviewPackageView Implementation

    public void BindSnapshot(RereviewPackageSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!RereviewPackageService.IsCurrent(snapshot)){ClearSnapshot();SetError(LanguageService.CurrentLanguage=="en"?"Source or session changed. Close and reopen the dossier.":"Tài liệu hoặc thông tin đăng nhập đã thay đổi. Đóng và mở lại hồ sơ.");return;}
        bool sameBasis=_snapshot?.DecisionId==snapshot.DecisionId&&_snapshot?.SubmissionId==snapshot.SubmissionId&&_snapshot?.CleanFileId==snapshot.CleanFileId&&_snapshot?.ResponseFileId==snapshot.ResponseFileId&&_snapshot?.SourceReviewRound==snapshot.SourceReviewRound&&_snapshot?.TargetReviewRound==snapshot.TargetReviewRound;
        preserveDraft&=sameBasis;if(!sameBasis)_selectedFileKey=null;
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblArticleStatus.Text = LanguageService.TranslateStatus(snapshot.ArticleStatus);
        lblRoundTransition.Text = RereviewRoundCaption(snapshot);

        bool isEic = snapshot.WorkRole == "EIC";
        lblRoleNotice.Text = isEic
            ? (isEn ? "Editor-in-Chief (Read-only)" : "Tổng biên tập: Chỉ đọc hồ sơ")
            : (isEn ? "Editor" : "Biên tập viên");

        lblArticleTitle.Text = snapshot.Title ?? string.Empty;

        // EIC Instructions
        string instructions = snapshot.Instructions ?? string.Empty;
        if (snapshot.DecisionAtUtc.HasValue)
        {
            lblInstructionsTime.Text = snapshot.DecisionAtUtc.Value.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
        }
        else
        {
            lblInstructionsTime.Text = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(instructions))
        {
            instructions = !string.IsNullOrWhiteSpace(snapshot.Access.BlockReason)
                ? snapshot.Access.BlockReason
                : (isEn ? "(No specific Editor-in-Chief instructions)" : "(Không có chỉ đạo bổ sung)");
        }
        txtInstructions.Text = instructions;

        // Check selected file key validity
        if (_selectedFileKey != null && (snapshot.Files == null || !snapshot.Files.Any(f => f.Key == _selectedFileKey)))
        {
            _selectedFileKey = null;
        }

        RenderSourceFilesGrid();
        RenderPackageFilesGrid();
        UpdateStageBadge();

        if (preserveDraft)
        {
            // Keep current draft inputs
        }
        else
        {
            _repreparing = false;
            _manuscriptPath = _responsePath = string.Empty;
            txtManuscriptPath.Text = string.Empty;
            txtResponsePath.Text = string.Empty;
            chkAuthorsRemoved.Checked = false;
            chkMetadataRemoved.Checked = false;
            chkResponseAnonymized.Checked = false;
            chkContentMatched.Checked = false;
        }

        UpdateControlPermissions();
        UpdateRecoveryUi();

        if (!preserveDraft && IsHandleCreated)
        {
            BeginInvoke(new Action(() =>
            {
                if (!IsDisposed)
                {
                    pnlScrollContainer.AutoScrollPosition = Point.Empty;
                    ActiveControl = btnReload;
                }
            }));
        }
        if (!preserveDraft) _workspaceDraft.Accept(Draft);
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        _workspaceDraft.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = null;
        _recovery = RereviewPackageRecovery.None;
        _selectedFileKey = null;
        _repreparing = false;
        _manuscriptPath = _responsePath = string.Empty;

        // Close all owned dialogs (sub-forms) per contract rule
        foreach (Form owned in OwnedForms.ToArray())
        {
            owned.DialogResult = DialogResult.Cancel;
            owned.Close();
        }

        lblArticleCode.Text = "—";
        lblArticleStatus.Text = "—";
        lblRoundTransition.Text = "—";
        lblStageBadge.Text = "—";
        lblRoleNotice.Text = string.Empty;
        lblArticleTitle.Text = LanguageService.CurrentLanguage == "en" ? "No article loaded." : "Chưa tải bản thảo.";
        txtInstructions.Text = string.Empty;
        lblInstructionsTime.Text = string.Empty;

        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;
        pnlNoticeBanner.Visible = false;
        pnlPackageFilesCard.Visible = false;

        txtManuscriptPath.Text = string.Empty;
        txtResponsePath.Text = string.Empty;
        chkAuthorsRemoved.Checked = false;
        chkMetadataRemoved.Checked = false;
        chkResponseAnonymized.Checked = false;
        chkContentMatched.Checked = false;

        _isBindingGrids = true;
        try
        {
            dgvSourceFiles.Rows.Clear();
            dgvPackageFiles.Rows.Clear();
        }
        finally
        {
            _isBindingGrids = false;
        }

        UpdateControlPermissions();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        btnReload.Enabled = !busy;
        btnClose.Enabled=btnCloseFooter.Enabled=!busy;
        btnRetry.Enabled = !busy && _recovery == RereviewPackageRecovery.RetryPending;
        UseWaitCursor = busy;

        UpdateControlPermissions();
    }

    public void SetRecovery(RereviewPackageRecovery recovery)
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
            case RereviewPackageRecovery.RetryPending:
                pnlRecoveryBanner.Visible = true;
                lblRecoveryNotice.Text = isEn
                    ? "The prior package save request outcome is not confirmed. Click 'Retry' to check this request."
                    : "Chưa xác nhận kết quả của yêu cầu lưu bộ file trước. Bấm 'Thử lại' để gửi lại yêu cầu này.";
                btnRetry.Visible = true;
                btnRetry.Enabled = !_isBusy;
                break;

            case RereviewPackageRecovery.ReloadRequired:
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

    private void DgvSourceFiles_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingGrids) return;

        if (dgvSourceFiles.CurrentRow?.Tag is RereviewPackageFile file)
        {
            _selectedFileKey = file.Key;

            _isBindingGrids = true;
            try
            {
                dgvPackageFiles.ClearSelection();
                dgvPackageFiles.CurrentCell = null;
            }
            finally
            {
                _isBindingGrids = false;
            }
        }

        UpdateControlPermissions();
    }

    private void DgvPackageFiles_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingGrids) return;

        if (dgvPackageFiles.CurrentRow?.Tag is RereviewPackageFile file)
        {
            _selectedFileKey = file.Key;

            _isBindingGrids = true;
            try
            {
                dgvSourceFiles.ClearSelection();
                dgvSourceFiles.CurrentCell = null;
            }
            finally
            {
                _isBindingGrids = false;
            }
        }

        UpdateControlPermissions();
    }

    private void UpdateControlPermissions()
    {
        UpdateAssignmentAction();
        bool isEn = LanguageService.CurrentLanguage == "en";
        var permissions = RereviewPackageService.GetPermissions(_snapshot);

        bool canDownload = !_isBusy && _recovery == RereviewPackageRecovery.None && permissions.CanDownload && !string.IsNullOrWhiteSpace(_selectedFileKey)&&_snapshot?.Files.SingleOrDefault(f=>f.Key==_selectedFileKey)?.Size>0;

        string? selectedKind = _snapshot?.Files.SingleOrDefault(f => f.Key == _selectedFileKey)?.Kind;
        bool sourceFileSelected = selectedKind is "SourceManuscript" or "SourceResponse";
        bool packageFileSelected = selectedKind is "RereviewManuscript" or "RereviewResponse";

        btnOpenSourceFile.Enabled = canDownload && sourceFileSelected;
        btnDownloadSourceFile.Enabled = canDownload && sourceFileSelected;

        btnOpenPackageFile.Enabled = canDownload && packageFileSelected;
        btnDownloadPackageFile.Enabled = canDownload && packageFileSelected;

        bool isEic = _snapshot?.WorkRole == "EIC";
        bool isRecoveryLocked = _recovery != RereviewPackageRecovery.None;
        bool canUpload = !_isBusy && !isRecoveryLocked && permissions.CanUpload && !isEic;

        btnBrowseManuscript.Enabled = canUpload;
        btnBrowseResponse.Enabled = canUpload;
        txtManuscriptPath.ReadOnly = txtResponsePath.ReadOnly = true;
        chkAuthorsRemoved.Enabled = canUpload;
        chkMetadataRemoved.Enabled = canUpload;
        chkResponseAnonymized.Enabled = canUpload;
        chkContentMatched.Enabled = canUpload;

        bool hasDraftFiles = !string.IsNullOrWhiteSpace(_manuscriptPath) && !string.IsNullOrWhiteSpace(_responsePath);
        bool allChecked = chkAuthorsRemoved.Checked && chkMetadataRemoved.Checked && chkResponseAnonymized.Checked && chkContentMatched.Checked;

        btnSavePackage.Enabled = canUpload;
        btnSavePackage.Visible = !isEic && permissions.CanUpload&& _snapshot != null
            && (_repreparing || !_snapshot.PackageCurrent || isRecoveryLocked);

        if (isEic)
        {
            pnlPrepareCard.Visible = false;
            btnRepreparePackage.Visible = false;
            lblFooterHint.Text = isEn
                ? "Editor-in-Chief view-only mode. Saving re-review package is not permitted."
                : "Chế độ xem của Tổng biên tập. Không được phép chỉnh sửa hoặc lưu bộ file.";
        }
        else
        {
            pnlPrepareCard.Visible = _snapshot != null &&permissions.CanView&&(permissions.CanUpload||isRecoveryLocked)&& (_repreparing || !_snapshot.PackageCurrent || _recovery != RereviewPackageRecovery.None);
            btnRepreparePackage.Visible = _snapshot?.PackageCurrent == true && _snapshot?.Stage == "Ready" && permissions.CanUpload && !_repreparing;
            btnRepreparePackage.Enabled = canUpload;

            if (isRecoveryLocked)
            {
                lblFooterHint.Text = isEn
                    ? "The previous result still needs checking. Click Retry to check it."
                    : "Cần kiểm tra lại kết quả lần lưu trước. Bấm 'Thử lại' để kiểm tra yêu cầu trước.";
            }
            else if (!permissions.CanUpload)
            {
                lblFooterHint.Text = !string.IsNullOrWhiteSpace(permissions.BlockReason)
                    ? permissions.BlockReason
                    : (isEn ? "Package saving is locked for current status." : "Chưa đủ điều kiện để lưu bộ file gửi phản biện lại.");
            }
            else if (_snapshot?.PackageCurrent == true && !_repreparing)
            {
                lblFooterHint.Text = isEn ? "Anonymous files saved. No reviewer has been invited yet." : "Đã lưu. Chưa gửi lời mời phản biện.";
            }
            else if (!hasDraftFiles)
            {
                lblFooterHint.Text = isEn
                    ? "Step 1: choose the two anonymous files (revised manuscript and author response)."
                    : "Bước 1: chọn 2 file ẩn danh (bản sửa và bản giải trình).";
            }
            else if (!allChecked)
            {
                lblFooterHint.Text = isEn
                    ? "Step 2: tick the 4 verification checks, then save."
                    : "Bước 2: đánh dấu đủ 4 xác nhận đối chiếu và ẩn danh, sau đó lưu.";
            }
            else
            {
                lblFooterHint.Text = isEn
                    ? "Ready to save anonymous re-review package."
                    : "Đã đủ điều kiện lưu bộ file ẩn danh gửi phản biện lại.";
            }
        }
        FitReadableRereviewPackage();
    }

    private void BtnSavePackage_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != RereviewPackageRecovery.None || _snapshot == null) return;
        var permissions = RereviewPackageService.GetPermissions(_snapshot);
        if (!permissions.CanUpload) return;

        bool isEn = LanguageService.CurrentLanguage == "en";

        string msPath = _manuscriptPath;
        if (string.IsNullOrWhiteSpace(msPath) || !File.Exists(msPath))
        {
            SetInputError(txtManuscriptPath,isEn ? "Please select a valid anonymous revised manuscript file." : "Vui lòng chọn file bản sửa ẩn danh hợp lệ.");
            btnBrowseManuscript.Focus();
            return;
        }

        string msExt = Path.GetExtension(msPath).ToLowerInvariant();
        if (!new[] { ".pdf", ".doc", ".docx" }.Contains(msExt))
        {
            SetInputError(txtManuscriptPath,isEn ? "Revised manuscript must be PDF, DOC, or DOCX." : "Bản sửa ẩn danh phải có định dạng PDF, DOC hoặc DOCX.");
            btnBrowseManuscript.Focus();
            return;
        }

        var msInfo = new FileInfo(msPath);
        if (msInfo.Length < 1 || msInfo.Length > 30L * 1024 * 1024)
        {
            SetInputError(txtManuscriptPath,isEn ? "Manuscript file size must be between 1 byte and 30 MB." : "Dung lượng bản sửa phải lớn hơn 0 và không quá 30 MB.");
            btnBrowseManuscript.Focus();
            return;
        }

        string respPath = _responsePath;
        if (string.IsNullOrWhiteSpace(respPath) || !File.Exists(respPath))
        {
            SetInputError(txtResponsePath,isEn ? "Please select a valid anonymous author response PDF file." : "Vui lòng chọn file giải trình ẩn danh hợp lệ.");
            btnBrowseResponse.Focus();
            return;
        }

        string respExt = Path.GetExtension(respPath).ToLowerInvariant();
        if (respExt != ".pdf")
        {
            SetInputError(txtResponsePath,isEn ? "Anonymous author response must strictly be a PDF file." : "Bản giải trình ẩn danh bắt buộc phải là file PDF.");
            btnBrowseResponse.Focus();
            return;
        }

        var respInfo = new FileInfo(respPath);
        if (respInfo.Length < 1 || respInfo.Length > 30L * 1024 * 1024)
        {
            SetInputError(txtResponsePath,isEn ? "Response file size must be between 1 byte and 30 MB." : "Dung lượng bản giải trình phải lớn hơn 0 và không quá 30 MB.");
            btnBrowseResponse.Focus();
            return;
        }

        if (!chkAuthorsRemoved.Checked || !chkMetadataRemoved.Checked || !chkResponseAnonymized.Checked || !chkContentMatched.Checked)
        {
            SetInputError(!chkAuthorsRemoved.Checked?chkAuthorsRemoved:!chkMetadataRemoved.Checked?chkMetadataRemoved:!chkResponseAnonymized.Checked?chkResponseAnonymized:chkContentMatched,isEn
                ? "All four anonymization and content match checkboxes must be confirmed."
                : "Cần đánh dấu đủ cả 4 xác nhận đã ẩn danh, rà thuộc tính và đối chiếu nội dung.");
            return;
        }

        var savedSnapshot = _snapshot;
        var savedDraft = Draft;
        using var dlg = new FrmXacNhanGoiTaiPhanBien(savedSnapshot, savedDraft);

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && ReferenceEquals(_snapshot, savedSnapshot)
            && RereviewPackageService.IsCurrent(savedSnapshot) && !_isBusy && _recovery == RereviewPackageRecovery.None
            && Draft == savedDraft && dlg.HasConfirmedFiles && RereviewPackageService.GetPermissions(savedSnapshot).CanUpload)
        {
            SetError(null);
            SavePackageRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    #endregion
}
