using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmChuanBiPhanBien : Form, IReviewPreparationView
    {
        #region Private Fields

        private void SetInputError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private ReviewPreparationSnapshot? _snapshot;
        private bool _isBusy;
        internal bool ReloadRequired { get; private set; }
        private bool _isBindingCandidates;
        private int _currentStep = 1;
        private Action? _languageChangedHandler;

        #endregion

        #region Public Events

        public event EventHandler? ReloadRequested;
        public event EventHandler? UploadAnonymousRequested;
        public event EventHandler? InviteRequested;
        public event EventHandler? OpenFileRequested;
        public event EventHandler? DownloadFileRequested;

        #endregion

        #region Public Properties

        public int? SelectedFileId
        {
            get
            {
                if (dgvFiles.CurrentRow == null || dgvFiles.CurrentRow.Index < 0) return null;
                if (dgvFiles.CurrentRow.DataBoundItem is ReviewPreparationFile file)
                {
                    return file.FileId;
                }
                return null;
            }
        }

        public ReviewPreparationDraft Draft => new ReviewPreparationDraft(
            AnonymousFilePath: txtAnonymousFilePath.Text.Trim(),
            AuthorsRemoved: chkAuthorsRemoved.Checked,
            MetadataRemoved: chkMetadataRemoved.Checked,
            ManuscriptChecked: chkManuscriptChecked.Checked,
            ReviewerIds: new[]
            {
                GetSelectedReviewerId(cboReviewer1),
                GetSelectedReviewerId(cboReviewer2),
                GetSelectedReviewerId(cboReviewer3),
                GetSelectedReviewerId(cboReviewer4)
            },
            ResponseDue: dtpResponseDue.Value.Date,
            CompletionDue: dtpCompletionDue.Value.Date
        );

        #endregion

        #region Constructor & Initialization

        public FrmChuanBiPhanBien()
        {
            InitializeComponent();
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
            ConfigureFormLayout();
            ConfigureReadablePreparation();
            FormClosing += (_, e) => { if (_isBusy) e.Cancel = true; };

            // Wire events
            btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
            btnClose.Click += (s, e) => Close();
            btnBack.Click += (s, e) => { if (!_isBusy) SwitchStep(1); };
            btnNext.Click += (s, e) => { if (!_isBusy) SwitchStep(2); };
            btnStep1.Click += (s, e) => { if (!_isBusy) SwitchStep(1); };
            btnStep2.Click += (s, e) => { if (!_isBusy) SwitchStep(2); };

            btnOpenFile.Click += btnOpenFile_Click;
            btnDownloadFile.Click += btnDownloadFile_Click;
            dgvFiles.CellDoubleClick += dgvFiles_CellDoubleClick;
            dgvFiles.SelectionChanged += (s, e) => UpdateFileActionButtons();

            btnBrowseFile.Click += btnBrowseFile_Click;
            txtAnonymousFilePath.TextChanged += (_, _) => UpdatePrimaryButtonState();
            btnPrimaryAction.Click += btnPrimaryAction_Click;

            // Checkbox changes in Step 1
            chkAuthorsRemoved.CheckedChanged += (s, e) => UpdatePrimaryButtonState();
            chkMetadataRemoved.CheckedChanged += (s, e) => UpdatePrimaryButtonState();
            chkManuscriptChecked.CheckedChanged += (s, e) => UpdatePrimaryButtonState();

            // Candidate search in Step 2
            txtSearchReviewer.TextChanged += (s, e) => FilterCandidates();

            // Combobox changes in Step 2
            cboReviewer1.SelectedIndexChanged += cboReviewer_SelectedIndexChanged;
            cboReviewer2.SelectedIndexChanged += cboReviewer_SelectedIndexChanged;
            cboReviewer3.SelectedIndexChanged += cboReviewer_SelectedIndexChanged;
            cboReviewer4.SelectedIndexChanged += cboReviewer_SelectedIndexChanged;

            dtpResponseDue.ValueChanged += (s, e) => UpdatePrimaryButtonState();
            dtpCompletionDue.ValueChanged += (s, e) => UpdatePrimaryButtonState();

            // Language changes
            _languageChangedHandler = () =>
            {
                if (IsDisposed) return;
                if (IsHandleCreated)
                {
                    try { BeginInvoke(new Action(() => { if (!IsDisposed) ApplyLanguage(); })); }
                    catch (InvalidOperationException) { }
                }
                else ApplyLanguage();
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

            AdjustInitialWindowBounds();
            ClearSnapshot();
            ApplyLanguage();
        }

        #endregion

        #region IReviewPreparationView Implementation

        public void BindSnapshot(ReviewPreparationSnapshot snapshot, bool preserveDraft = false)
        {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
            if (!snapshot.Access.CanView)
            {
                ClearSnapshot();
                SetError(snapshot.Access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Access denied." : "Không có quyền xem hồ sơ."));
                return;
            }
            bool anonymousFileChanged = _snapshot?.AnonymousFileId != snapshot.AnonymousFileId;
            _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, null, readStatusOnExpand: true, sourceVersion: snapshot.Revision);

            // Header info
            lblArticleCode.Text = snapshot.ArticleCode ?? $"JST-{snapshot.ArticleId:D4}";
            lblArticleTitle.Text = snapshot.Title ?? "—";
            lblRound.Text = LanguageService.CurrentLanguage == "en" ? $"Round {snapshot.Round}" : $"Vòng {snapshot.Round}";
            lblStage.Text = FormatStage(snapshot.Stage);

            bool isEn = LanguageService.CurrentLanguage == "en";
            lblMetaSummary.Text = isEn
                ? $"Field: {snapshot.Field}"
                : $"Chuyên ngành: {snapshot.Field}";

            // Files Grid
            dgvFiles.AutoGenerateColumns = false;
            dgvFiles.DataSource = snapshot.Files?.ToList() ?? new List<ReviewPreparationFile>();
            dgvFiles.ClearSelection();
            if (dgvFiles.Rows.Count > 0)
            {
                dgvFiles.Rows[0].Selected = true;
            }
            UpdateFileActionButtons();
            FitFileRows();

            // Anonymous status badge
            UpdateAnonymousStatusBadge();

            // Candidates
            PopulateCandidateComboboxes(snapshot.Candidates, preserveSelection: preserveDraft);

            // Existing assignments
            bool hasAssignments = snapshot.Assignments != null && snapshot.Assignments.Count > 0;
            if (hasAssignments)
            {
                pnlStep2InputGroup.Visible = false;
                pnlAssignmentsContainer.Visible = true;
                lblInviteSummary.Visible = false;
                dgvAssignments.AutoGenerateColumns = false;
                dgvAssignments.DataSource = snapshot.Assignments?.ToList() ?? new List<ReviewPreparationAssignment>();

                FitAssignmentRows();

                lblAssignmentsNotice.Text = isEn
                    ? "Review invitations created."
                    : "Đã tạo lời mời phản biện.";
            }
            else
            {
                pnlStep2InputGroup.Visible = true;
                pnlAssignmentsContainer.Visible = false;
                lblInviteSummary.Visible = true;
                dgvAssignments.DataSource = null;
            }

            // Draft state handling
            if (!preserveDraft)
            {
                if (hasAssignments)
                {
                    SwitchStep(2);
                }
                else
                {
                    SwitchStep(1);
                }
                txtAnonymousFilePath.Text = string.Empty;
                chkAuthorsRemoved.Checked = false;
                chkMetadataRemoved.Checked = false;
                chkManuscriptChecked.Checked = false;
                dtpResponseDue.Value = DateTime.Today.AddDays(7);
                dtpCompletionDue.Value = DateTime.Today.AddDays(21);
            }
            else
            {
                // If new anonymous file has been saved, clear local upload path
                if (snapshot.AnonymousFileId.HasValue && anonymousFileChanged)
                {
                    txtAnonymousFilePath.Text = string.Empty;
                }
                SwitchStep(hasAssignments ? 2 : _currentStep);
            }

            // Access check
            if (!snapshot.Access.CanView)
            {
                SetError(snapshot.Access.BlockReason ?? (isEn
                    ? "You do not have permission to view review preparation."
                    : "Bạn không có quyền chuẩn bị phản biện cho bài báo này."));
            }
            else if (snapshot.Assignments?.Count == 0 && !string.IsNullOrEmpty(snapshot.Access.BlockReason))
            {
                SetError(snapshot.Access.BlockReason);
            }
            else
            {
                SetError(null);
            }

            SetBusy(false);
        }

        public void ClearSnapshot()
        {
        articleProgress.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
            _snapshot = null;

            bool isEn = LanguageService.CurrentLanguage == "en";
            lblArticleCode.Text = "JST-0000";
            lblArticleTitle.Text = "—";
            lblRound.Text = isEn ? "Round 1" : "Vòng 1";
            lblStage.Text = "—";
            lblMetaSummary.Text = "—";

            dgvFiles.DataSource = null;
            UpdateFileActionButtons();
            FitFileRows();

            lblAnonymousStatus.Text = isEn ? "No anonymous manuscript saved" : "Chưa lưu bản ẩn danh";
            lblAnonymousStatus.BackColor = System.Drawing.Color.Transparent;
            lblAnonymousStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            txtAnonymousFilePath.Text = string.Empty;
            chkAuthorsRemoved.Checked = false;
            chkMetadataRemoved.Checked = false;
            chkManuscriptChecked.Checked = false;

            cboReviewer1.Items.Clear();
            cboReviewer2.Items.Clear();
            cboReviewer3.Items.Clear();
            cboReviewer4.Items.Clear();

            txtSearchReviewer.Text = string.Empty;
            lblReviewerInfo1.Text = string.Empty;
            lblReviewerInfo2.Text = string.Empty;
            lblReviewerInfo3.Text = string.Empty;
            lblReviewerInfo4.Text = string.Empty;

            dtpResponseDue.Value = DateTime.Today.AddDays(7);
            dtpCompletionDue.Value = DateTime.Today.AddDays(21);

            pnlStep2InputGroup.Visible = true;
            pnlAssignmentsContainer.Visible = false;
            dgvAssignments.DataSource = null;

            SwitchStep(1);
            SetError(null);
            UpdatePrimaryButtonState();
            SetBusy(_isBusy);
        }

        internal void RequireReload(bool required)
        {
            ReloadRequired = required;
            UpdatePrimaryButtonState();
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            btnReload.Enabled = !busy;
            btnClose.Enabled = !busy;
            bool canView = _snapshot?.Access.CanView == true;
            bool canUpload = !busy && canView && _snapshot!.Access.CanUploadAnonymous;
            bool hasAssignments = _snapshot?.Assignments != null && _snapshot.Assignments.Count > 0;
            bool canPrepare = !busy && canView && !hasAssignments
                && (_snapshot!.Access.CanUploadAnonymous || _snapshot.Access.CanInvite);
            btnBack.Enabled = btnNext.Enabled = btnStep1.Enabled = btnStep2.Enabled = !busy && canView;
            btnBrowseFile.Enabled = canUpload;
            btnOpenFile.Enabled = btnDownloadFile.Enabled = !busy && canView && SelectedFileId != null
                && _snapshot!.Access.CanDownloadFile;
            chkAuthorsRemoved.Enabled = chkMetadataRemoved.Enabled = chkManuscriptChecked.Enabled = canUpload;
            txtSearchReviewer.Enabled = !busy && canView && !hasAssignments;
            cboReviewer1.Enabled = cboReviewer2.Enabled = cboReviewer3.Enabled = cboReviewer4.Enabled = canPrepare;
            dtpResponseDue.Enabled = dtpCompletionDue.Enabled = canPrepare;

            UpdatePrimaryButtonState();
            FitReadablePreparation();
        }

        public void SetError(string? message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                pnlError.Visible = false;
                lblErrorMessage.Text = string.Empty;
            }
            else
            {
                pnlError.Visible = true;
                lblErrorMessage.Text = message;
            }
            FitReadablePreparation();
        }

        #endregion

        #region Step Navigation & UI Actions

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ActiveControl = btnClose;
            pnlScrollContainer.AutoScrollPosition = Point.Empty;
        }

        private void SwitchStep(int step)
        {
            _currentStep = step;
            bool isStep1 = step == 1;
            bool isEn = LanguageService.CurrentLanguage == "en";
            bool hasAssignments = _snapshot?.Assignments != null && _snapshot.Assignments.Count > 0;

            pnlStep1.Visible = isStep1;
            pnlStep2.Visible = !isStep1;

            if (isStep1)
            {
                btnStep1.NormalColor = UITheme.Primary;
                btnStep1.ForeColor = Color.White;
                btnStep2.NormalColor = Color.White;
                btnStep2.ForeColor = Color.FromArgb(61, 74, 87);

                btnBack.Visible = false;
                btnNext.Visible = false; // Primary action button handles navigation in Step 1

                // If assignments already exist, hide upload & checklist form in Step 1
                pnlUploadSection.Visible = !hasAssignments;
                pnlChecklist.Visible = !hasAssignments;
            }
            else
            {
                btnStep1.NormalColor = Color.White;
                btnStep1.ForeColor = Color.FromArgb(61, 74, 87);
                btnStep2.NormalColor = UITheme.Primary;
                btnStep2.ForeColor = Color.White;

                btnBack.Visible = true;
                btnNext.Visible = false;

                btnBack.Text = hasAssignments
                    ? (isEn ? "← View Anonymous Manuscript" : "← Xem bản ẩn danh")
                    : (isEn ? "← Back" : "← Quay lại");
            }

            UpdatePrimaryButtonText();
            UpdatePrimaryButtonState();
            FitReadablePreparation();
            if (IsHandleCreated)
                BeginInvoke(new Action(() => { if (!IsDisposed && _currentStep == step) pnlScrollContainer.AutoScrollPosition = Point.Empty; }));
            else pnlScrollContainer.AutoScrollPosition = Point.Empty;
        }

        private void UpdatePrimaryButtonText()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_currentStep == 1)
            {
                if (_snapshot?.AnonymousFileId.HasValue == true && string.IsNullOrWhiteSpace(txtAnonymousFilePath.Text))
                {
                    btnPrimaryAction.Text = isEn ? "Continue →" : "Tiếp tục →";
                }
                else
                {
                    btnPrimaryAction.Text = isEn ? "Save Anonymous Manuscript" : "Lưu bản ẩn danh";
                }
            }
            else
            {
                btnPrimaryAction.Text = isEn ? "Create Invitations" : "Tạo lời mời";
            }
        }

        private void UpdatePrimaryButtonState()
        {
            if (_isBusy || ReloadRequired || _snapshot == null)
            {
                btnPrimaryAction.Enabled = false;
                return;
            }

            if (_currentStep == 1)
            {
                btnPrimaryAction.Visible = true;
                if (_snapshot.AnonymousFileId.HasValue && string.IsNullOrWhiteSpace(txtAnonymousFilePath.Text))
                {
                    // Existing anonymous manuscript: allow direct transition to Step 2
                    btnPrimaryAction.Enabled = true;
                }
                else
                {
                    bool canUpload = _snapshot.Access.CanUploadAnonymous;
                    bool hasPath = !string.IsNullOrWhiteSpace(txtAnonymousFilePath.Text);
                    bool checkedAll = chkAuthorsRemoved.Checked && chkMetadataRemoved.Checked && chkManuscriptChecked.Checked;
                    btnPrimaryAction.Enabled = canUpload;
                }
            }
            else
            {
                bool hasAssignments = _snapshot.Assignments != null && _snapshot.Assignments.Count > 0;
                if (hasAssignments)
                {
                    btnPrimaryAction.Visible = false;
                    return;
                }

                btnPrimaryAction.Visible = true;
                bool canInvite = _snapshot.Access.CanInvite;
                var ids = Draft.ReviewerIds;
                bool hasAllReviewers = ids.Count == 4 && ids.All(id => id > 0
                    && _snapshot.Candidates.Any(candidate => candidate.ReviewerId == id && candidate.CanSelect));
                bool hasDuplicates = CheckDuplicateReviewers(silent: true);
                var today = TimeZoneHelper.VietnamToday;
                bool validDates = dtpResponseDue.Value.Date >= today && dtpResponseDue.Value.Date <= today.AddDays(180)
                    && dtpCompletionDue.Value.Date >= dtpResponseDue.Value.Date.AddDays(3)
                    && dtpCompletionDue.Value.Date <= today.AddDays(365);
                btnPrimaryAction.Enabled = canInvite;
            }
        }

        private void btnPrimaryAction_Click(object? sender, EventArgs e)
        {
            if (_isBusy || _snapshot == null) return;
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (_currentStep == 1)
            {
                // If anonymous manuscript is already present and user didn't choose a new file, advance to Step 2
                if (_snapshot.AnonymousFileId.HasValue && string.IsNullOrWhiteSpace(txtAnonymousFilePath.Text))
                {
                    SwitchStep(2);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAnonymousFilePath.Text))
                {
                    SetInputError(txtAnonymousFilePath,isEn
                        ? "Please select an anonymous manuscript file to upload."
                        : "Vui lòng chọn file bản thảo ẩn danh để lưu.");
                    return;
                }

                if (!chkAuthorsRemoved.Checked || !chkMetadataRemoved.Checked || !chkManuscriptChecked.Checked)
                {
                    SetInputError(!chkAuthorsRemoved.Checked?chkAuthorsRemoved:!chkMetadataRemoved.Checked?chkMetadataRemoved:chkManuscriptChecked,isEn
                        ? "Please check all 3 verification checklist items before saving."
                        : "Vui lòng xác nhận đủ 3 tiêu chí rà soát bản thảo ẩn danh.");
                    return;
                }

                if (!_snapshot.Access.CanUploadAnonymous)
                {
                    SetError(_snapshot.Access.BlockReason ?? (isEn
                        ? "You do not have permission to upload anonymous manuscripts."
                        : "Không có quyền lưu bản thảo ẩn danh."));
                    return;
                }

                SetError(null);
                UploadAnonymousRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                if (CheckDuplicateReviewers(silent: false))
                {
                    return;
                }

                if (Draft.ReviewerIds.Any(id => id <= 0))
                {
                    SetInputError(new[]{cboReviewer1,cboReviewer2,cboReviewer3,cboReviewer4}[Array.FindIndex(Draft.ReviewerIds.ToArray(),id=>id<=0)],isEn
                        ? "Select 2 primary reviewers and 2 standby reviewers."
                        : "Chọn đủ 2 chuyên gia mời trước và 2 người dự phòng.");
                    return;
                }

                if (!_snapshot.Access.CanInvite)
                {
                    SetError(_snapshot.Access.BlockReason ?? (isEn
                        ? "You do not have permission to create review invitations."
                        : "Không có quyền tạo lời mời phản biện."));
                    return;
                }

                if (dtpCompletionDue.Value.Date < dtpResponseDue.Value.Date.AddDays(3))
                {
                    SetInputError(dtpCompletionDue,isEn
                        ? "Review deadline must be at least 3 days after the response deadline."
                        : "Hạn nộp phiếu phải sau hạn trả lời ít nhất 3 ngày.");
                    return;
                }

                var today=TimeZoneHelper.VietnamToday;
                if(dtpResponseDue.Value.Date<today||dtpResponseDue.Value.Date>today.AddDays(180))
                {SetInputError(dtpResponseDue,isEn?"Response deadline must be within the next 180 days.":"Hạn trả lời phải từ hôm nay đến 180 ngày tới.");return;}
                if(dtpCompletionDue.Value.Date>today.AddDays(365))
                {SetInputError(dtpCompletionDue,isEn?"Review deadline must be within the next 365 days.":"Hạn nộp phiếu không quá 365 ngày tới.");return;}
                if(Draft.ReviewerIds.Count!=4||Draft.ReviewerIds.Any(id=>!_snapshot.Candidates.Any(c=>c.ReviewerId==id&&c.CanSelect)))
                {SetInputError(cboReviewer1,isEn?"Select four eligible, distinct reviewers.":"Chọn đủ bốn phản biện hợp lệ, không trùng nhau.");return;}
                SetError(null);
                InviteRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnBrowseFile_Click(object? sender, EventArgs e)
        {
            if (_isBusy || _snapshot?.Access.CanUploadAnonymous != true) return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            using var ofd = new OpenFileDialog
            {
                Title = isEn ? "Select Anonymous Manuscript" : "Chọn file bản thảo ẩn danh",
                Filter = "Supported files (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|PDF files (*.pdf)|*.pdf|Word documents (*.doc;*.docx)|*.doc;*.docx|All files (*.*)|*.*",
                CheckFileExists = true
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                var fi = new System.IO.FileInfo(ofd.FileName);
                if (fi.Length > 30 * 1024 * 1024)
                {
                    SetError(isEn
                        ? "File exceeds the 30MB limit. Please choose a smaller file."
                        : "File vượt quá giới hạn 30MB. Vui lòng chọn file nhỏ hơn.");
                    UpdatePrimaryButtonState();
                    return;
                }

                txtAnonymousFilePath.Text = ofd.FileName;
                SetError(null);
                UpdatePrimaryButtonState();
            }
        }

        private void btnOpenFile_Click(object? sender, EventArgs e)
        {
            if (SelectedFileId != null && !_isBusy)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnDownloadFile_Click(object? sender, EventArgs e)
        {
            if (SelectedFileId != null && !_isBusy)
            {
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void dgvFiles_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && SelectedFileId != null && !_isBusy)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void cboReviewer_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isBindingCandidates) return;
            if (sender is ComboBox cbo && cbo.SelectedItem is CandidateItem item)
            {
                if (!item.CanSelect && item.ReviewerId > 0)
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    SetError(isEn
                        ? $"Cannot select {item.DisplayText}: {item.UnavailableReason ?? "Unavailable"}"
                        : $"Không thể chọn chuyên gia này: {item.UnavailableReason ?? "Chưa thể chọn"}");
                    cbo.SelectedIndex = 0;
                    return;
                }
            }

            // Rebuild all four lists immediately so a person already selected in
            // either primary or standby position cannot be chosen elsewhere.
            FilterCandidates();
            CheckDuplicateReviewers(silent: false);
            UpdatePrimaryButtonState();
        }

        private void FilterCandidates()
        {
            if (_snapshot == null) return;
            PopulateCandidateComboboxes(_snapshot.Candidates, preserveSelection: true);
        }

        private bool CheckDuplicateReviewers(bool silent)
        {
            int r1 = GetSelectedReviewerId(cboReviewer1);
            int r2 = GetSelectedReviewerId(cboReviewer2);
            int r3 = GetSelectedReviewerId(cboReviewer3);
            int r4 = GetSelectedReviewerId(cboReviewer4);

            var list = new List<int> { r1, r2, r3, r4 }.Where(id => id > 0).ToList();
            var duplicates = list.GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();

            if (duplicates.Any())
            {
                if (!silent)
                {
                    int dupId = duplicates.First();
                    string name = _snapshot?.Candidates?.FirstOrDefault(c => c.ReviewerId == dupId)?.Name ?? $"ID {dupId}";
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    SetError(isEn
                        ? $"Reviewer '{name}' is selected in multiple positions. Each reviewer can only be assigned once."
                        : $"Chuyên gia '{name}' bị trùng ở nhiều vị trí. Mỗi chuyên gia chỉ được chọn một lần.");
                }
                return true;
            }

            if (!silent && pnlError.Visible && lblErrorMessage.Text.Contains("trùng"))
            {
                SetError(null);
            }
            return false;
        }

        private void UpdateFileActionButtons()
        {
            bool hasSelection = SelectedFileId != null && _snapshot?.Access.CanDownloadFile == true;
            btnOpenFile.Enabled = hasSelection && !_isBusy;
            btnDownloadFile.Enabled = hasSelection && !_isBusy && _snapshot?.Access?.CanDownloadFile == true;
        }

        private void UpdateAnonymousStatusBadge()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_snapshot?.AnonymousFileId.HasValue == true)
            {
                lblAnonymousStatus.Text = isEn
                    ? "Anonymous manuscript available"
                    : "Đã có bản ẩn danh";
                lblAnonymousStatus.BackColor = System.Drawing.Color.Transparent;
                lblAnonymousStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else
            {
                lblAnonymousStatus.Text = isEn
                    ? "No anonymous manuscript saved"
                    : "Chưa lưu bản ẩn danh";
                lblAnonymousStatus.BackColor = System.Drawing.Color.Transparent;
                lblAnonymousStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
        }

        private void PopulateCandidateComboboxes(IReadOnlyList<ReviewCandidate>? candidates, bool preserveSelection)
        {
            _isBindingCandidates = true;
            try
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                string emptyText = isEn ? "(Not selected / None)" : "(Chưa chọn)";
                string query = txtSearchReviewer.Text.Trim();
                var combos = new[] { cboReviewer1, cboReviewer2, cboReviewer3, cboReviewer4 };
                // Capture every ID before clearing any ComboBox. Rebinding one
                // list must not erase the choices used to filter another list.
                var savedIds = combos.Select(combo => preserveSelection ? GetSelectedReviewerId(combo) : 0).ToArray();
                var selectedIds = new HashSet<int>();
                for (int i = 0; i < savedIds.Length; i++)
                {
                    if (savedIds[i] > 0 && candidates?.Any(c => c.ReviewerId == savedIds[i] && c.CanSelect) != true)
                        savedIds[i] = 0;
                    if (savedIds[i] > 0 && !selectedIds.Add(savedIds[i])) savedIds[i] = 0;
                }
                for (int i = 0; i < combos.Length; i++)
                {
                    PopulateSingleCandidateCombo(combos[i], candidates, savedIds[i], selectedIds, emptyText, query);
                }

                UpdateAllReviewerSubInfo();
                UpdateCandidateAvailabilityHint();
            }
            finally { _isBindingCandidates = false; }
        }

        private static void PopulateSingleCandidateCombo(ComboBox cbo, IReadOnlyList<ReviewCandidate>? candidates,
            int savedId, ISet<int> selectedIds, string emptyText, string searchQuery)
        {
            cbo.Items.Clear();
            cbo.Items.Add(new CandidateItem(0, emptyText, true));

            if (candidates != null)
            {
                foreach (var c in candidates)
                {
                    // The server checks specialty and conflicts of interest.
                    // Do not offer ineligible people as disabled-looking choices.
                    if (!c.CanSelect) continue;
                    if (c.ReviewerId != savedId && selectedIds.Contains(c.ReviewerId)) continue;
                    bool match = string.IsNullOrEmpty(searchQuery)
                        || (c.Name != null && c.Name.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (c.Fields != null && c.Fields.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (c.Affiliation != null && c.Affiliation.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (c.ReviewerId == savedId);

                    if (!match) continue;

                    string text = c.Name ?? string.Empty;
                    if (!c.CanSelect && !string.IsNullOrWhiteSpace(c.UnavailableReason))
                    {
                        text += $" [{c.UnavailableReason}]";
                    }
                    cbo.Items.Add(new CandidateItem(c.ReviewerId, text, c.CanSelect, c.UnavailableReason));
                }
            }

            int targetIndex = 0;
            if (savedId > 0)
            {
                for (int i = 0; i < cbo.Items.Count; i++)
                {
                    if (cbo.Items[i] is CandidateItem item && item.ReviewerId == savedId)
                    {
                        targetIndex = i;
                        break;
                    }
                }
            }

            cbo.SelectedIndex = targetIndex;
        }

        private void UpdateAllReviewerSubInfo()
        {
            UpdateReviewerSubInfo(cboReviewer1, lblReviewerInfo1);
            UpdateReviewerSubInfo(cboReviewer2, lblReviewerInfo2);
            UpdateReviewerSubInfo(cboReviewer3, lblReviewerInfo3);
            UpdateReviewerSubInfo(cboReviewer4, lblReviewerInfo4);
        }

        private void UpdateCandidateAvailabilityHint()
        {
            if(_snapshot==null||lblInviteSummary.Tag is not string summary)return;
            bool en=LanguageService.CurrentLanguage=="en";
            var eligible=_snapshot.Candidates.Where(c=>c.CanSelect).ToArray();
            string query=txtSearchReviewer.Text.Trim();
            bool matched=eligible.Any(c=>(c.Name??"").Contains(query,StringComparison.OrdinalIgnoreCase)
                ||(c.Fields??"").Contains(query,StringComparison.OrdinalIgnoreCase)||(c.Affiliation??"").Contains(query,StringComparison.OrdinalIgnoreCase));
            string? notice=query.Length>0&&!matched?(en?"No reviewers match the search.":"Không có chuyên gia phù hợp với từ khóa.")
                :eligible.Length<4?(en?$"{eligible.Length} eligible reviewers; four distinct reviewers are required.":$"Có {eligible.Length} chuyên gia đủ điều kiện; cần chọn 4 người khác nhau."):null;
            lblInviteSummary.Text=notice==null?summary:summary+Environment.NewLine+notice;
            FitReadablePreparation();
        }

        private void UpdateReviewerSubInfo(ComboBox cbo, Label lbl)
        {
            int id = GetSelectedReviewerId(cbo);
            if (id <= 0 || _snapshot?.Candidates == null)
            {
                lbl.Text = "—";
                return;
            }
            var c = _snapshot.Candidates.FirstOrDefault(x => x.ReviewerId == id);
            if (c == null)
            {
                lbl.Text = "—";
                return;
            }
            bool isEn = LanguageService.CurrentLanguage == "en";
            string affil = string.IsNullOrWhiteSpace(c.Affiliation) ? "—" : c.Affiliation;
            string fields = string.IsNullOrWhiteSpace(c.Fields) ? "—" : c.Fields;
            lbl.Text = isEn
                ? $"Active assignments: {c.ActiveWorkload}\n{fields} · {affil}"
                : $"Đang nhận: {c.ActiveWorkload} bài\n{fields} · {affil}";
            FitReadablePreparation();
        }

        private static int GetSelectedReviewerId(ComboBox cbo)
        {
            if (cbo.SelectedItem is CandidateItem item)
            {
                return item.ReviewerId;
            }
            return 0;
        }

        private void AdjustInitialWindowBounds()
        {
            var screen = Screen.FromControl(this) ?? Screen.PrimaryScreen;
            if (screen == null) return;
            var workingArea = screen.WorkingArea;

            int targetWidth = Math.Min(1200, (int)(workingArea.Width * 0.92f));
            int targetHeight = Math.Min(800, (int)(workingArea.Height * 0.90f));

            targetWidth = Math.Max(targetWidth, 1000);
            targetHeight = Math.Max(targetHeight, 580);

            Size = new Size(targetWidth, targetHeight);
            Location = new Point(
                workingArea.Left + Math.Max(0, (workingArea.Width - targetWidth) / 2),
                workingArea.Top + Math.Max(0, (workingArea.Height - targetHeight) / 2)
            );
        }

        #endregion

        #region Helper Candidate Item

        private sealed class CandidateItem
        {
            public int ReviewerId { get; }
            public string DisplayText { get; }
            public bool CanSelect { get; }
            public string? UnavailableReason { get; }

            public CandidateItem(int reviewerId, string displayText, bool canSelect = true, string? unavailableReason = null)
            {
                ReviewerId = reviewerId;
                DisplayText = displayText;
                CanSelect = canSelect;
                UnavailableReason = unavailableReason;
            }

            public override string ToString() => DisplayText;
        }

        #endregion
    }
}
