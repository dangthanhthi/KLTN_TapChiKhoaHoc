using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmSoDuyetBaiBao : Form, IScreeningWorkflowView
    {
        #region Public Events

        public event EventHandler? ReloadRequested;
        public event EventHandler? StepChanged;
        public event EventHandler? DraftChanged;
        public event EventHandler? OpenFileRequested;
        public event EventHandler? DownloadFileRequested;
        public event EventHandler? RequestSupplementRequested;
        public event EventHandler? SubmitRequested;
        public event EventHandler? OpenSimilarityWebsiteRequested;
        public event EventHandler? SaveSimilarityRequested;

        #endregion

        #region Public Readonly Properties

        public int SelectedStepIndex => _selectedStepIndex;

        public int? SelectedFileId
        {
            get
            {
                if (dgvDossierFiles.CurrentRow == null || dgvDossierFiles.CurrentRow.Index < 0) return null;
                if (dgvDossierFiles.CurrentRow.DataBoundItem is ScreeningFileInfo fileInfo)
                {
                    return fileInfo.WorkflowFileId.HasValue ? null : fileInfo.FileId;
                }
                if (dgvDossierFiles.CurrentRow.Tag is int tagId) return tagId;
                return null;
            }
        }

        public string? SelectedFileKey => (dgvDossierFiles.CurrentRow?.DataBoundItem as ScreeningFileInfo)?.Key;

        public ScreeningDossierDraft Draft => new ScreeningDossierDraft(
            MetadataReviewed: chkMetadataReviewed.Checked,
            OriginalFileReviewed: chkOriginalFileReviewed.Checked,
            AttachmentsReviewed: chkAttachmentsReviewed.Checked,
            Recommendation: rdoRecommendRejection.Checked ? ScreeningRecommendation.RecommendRejection
                          : rdoRequestException.Checked ? ScreeningRecommendation.HoldForVerification
                          : _rdoRequestSupplement.Checked ? ScreeningRecommendation.RequestSupplement
                          : ScreeningRecommendation.TransferToReview,
            Notes: txtProposalNotes.Text.Trim(),
            Similarity: GetManualSimilarityDraft(),
            SupplementDueDate: _rdoRequestSupplement.Checked ? _supplementDue.Value.Date : null,
            EvidenceFilePath: _evidencePath.Text.Trim()
        );

        #endregion

        #region Public Methods

        public void RefreshSimilarityActions()
        {
            UpdateSimilarityActionButtons();
        }

        #endregion

        #region Private State

        private int _selectedStepIndex = 0;
        private bool _isBusy = false;
        private bool _isInitializing = false;
        private bool _isResetting = false;
        private bool _isPreviewMode = false;
        private Guid? _serverReportId = null;
        private decimal? _serverSimilarityPercent;
        private string? _workflowStage;

        private ScreeningDossierSnapshot? _snapshot;
        private ScreeningWorkflowAccess? _access;
        private readonly Action _languageChangedHandler;

        private string? _abstractVi;
        private string? _abstractEn;
        private string? _keywords;

        private bool _isCoauthorsExpanded = false;
        private bool _isHistoryExpanded = false;
        private int? _coauthorCount;
        private int? _historyCount;

        #endregion

        public FrmSoDuyetBaiBao()
        {
            _isInitializing = true;
            try
            {
                InitializeComponent(); _languageChangedHandler = static () => { }; if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, null, () => _snapshot != null);
                AdjustInitialWindowBounds();
                ConfigureFormLayout();
                ConfigureSubmissionMetadata();
                AttachEvents();
                ConfigureRoutingFields();
                ConfigureReadableTypography(this);
                ApplyLanguage();
                UpdateControlPermissions();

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
            }
            finally
            {
                _isInitializing = false;
            }
        }

        #region Public Presentation Methods

        public void BindDossier(ScreeningDossierSnapshot snapshot, ScreeningWorkflowAccess access)
        {
            _snapshot = snapshot;
            _access = access;

            if (snapshot == null || !snapshot.Success || !access.CanView)
            {
                _snapshot = null;
                _access = null;
                ClearDossierCore(keepSnapshotInfo: false);
                string errorMsg = snapshot?.Error
                    ?? (LanguageService.CurrentLanguage == "en" ? access.BlockReasonEn : access.BlockReasonVi);
                SetError(errorMsg);
                UpdateActionAvailabilityText();
                return;
            }

            SetError(null);
            ClearDossierCore(keepSnapshotInfo: true);

            // 1. Bind Article Basic Info
            var art = snapshot.Article!;
            lblArticleCode.Text = $"JST-{snapshot.ArticleId:D4}";
            lblArticleStatus.Text = art.Status;
            stepperControl.CurrentStatus = art.Status;
            articleProgress.Bind(snapshot.ArticleId, art.Status);

            bool isEn = LanguageService.CurrentLanguage == "en";
            string dateStr = art.ReceivedAt.HasValue
                ? art.ReceivedAt.Value.ToString("dd/MM/yyyy")
                : "—";
            lblReceivedAt.Text = isEn ? $"Received: {dateStr}" : $"Nhận ngày: {dateStr}";

            lblTitleVi.Text = !string.IsNullOrWhiteSpace(art.Title) ? art.Title : "(Chưa có tiêu đề)";
            lblTitleEn.Text = !string.IsNullOrWhiteSpace(art.EnglishTitle) ? art.EnglishTitle : "—";

            string subEmail = !string.IsNullOrWhiteSpace(art.SubmitterEmail) ? $" ({art.SubmitterEmail})" : string.Empty;
            string subAff = !string.IsNullOrWhiteSpace(art.SubmitterAffiliation) ? $" - {art.SubmitterAffiliation}" : string.Empty;
            lblSubmitter.Text = (isEn ? "Submitter: " : "Người gửi: ") + $"{art.SubmitterName}{subEmail}{subAff}";
            lblField.Text = (isEn ? "Field: " : "Chuyên ngành: ") + art.FieldName;

            // 2. Bind Abstracts
            _abstractVi = HuitJournal.Shared.RichTextPlain.ToPlainText(art.Abstract, Environment.NewLine);
            _abstractEn = HuitJournal.Shared.RichTextPlain.ToPlainText(art.EnglishAbstract, Environment.NewLine);
            _keywords = art.Keywords;
            UpdateAbstractDisplay();
            UpdateSubmissionMetadata();

            // 3. Bind Files
            dgvDossierFiles.DataSource = null;
            if (snapshot.AllFiles.Count > 0)
            {
                dgvDossierFiles.DataSource = snapshot.AllFiles.ToList();
                if (snapshot.AllFiles.Count > 0)
                {
                    dgvDossierFiles.ClearSelection();
                    dgvDossierFiles.Rows[0].Selected = true;
                    dgvDossierFiles.CurrentCell = dgvDossierFiles.Rows[0].Cells[0];
                }
            }
            else if (snapshot.Files.State == ScreeningReadState.Failed)
            {
                SetError(snapshot.Files.Error);
            }
            else if (snapshot.Files.State == ScreeningReadState.NotLoaded)
                SetError(isEn ? "The file list has not been loaded." : "Chưa tải danh sách file.");
            var readErrors = new[] { snapshot.Files.Error, snapshot.Workflow.Error }.Where(e => !string.IsNullOrWhiteSpace(e));
            SetError(string.Join(Environment.NewLine, readErrors));

            // 4. Bind Coauthors
            RenderCoauthors(snapshot.Coauthors);

            // 5. Bind History
            RenderHistory(snapshot.History);

            // 6. Update control states according to permissions
            UpdateControlPermissions();
            UpdateStep3Summary();
            UpdateActionAvailabilityText();
            FitDossierLayout();
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            UpdateControlPermissions();
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            btnReload.Enabled = !busy;

            if (busy)
            {
                btnOpenFile.Enabled = false;
                btnDownloadFile.Enabled = false;
                btnRequestSupplement.Enabled = false;
                btnSubmit.Enabled = false;
                btnNext.Enabled = false;
                btnBack.Enabled = false;
                dgvDossierFiles.Cursor = Cursors.WaitCursor;
            }
            else
            {
                dgvDossierFiles.Cursor = Cursors.Default;
                UpdateControlPermissions();
            }
        }

        public void SetError(string? message)
        {
            lblLoadError.Visible = !string.IsNullOrWhiteSpace(message);
            lblLoadError.Text = message ?? string.Empty;
        }

        public void SetPreviewMode(bool enabled)
        {
            _isPreviewMode = enabled;
            bool isEn = LanguageService.CurrentLanguage == "en";
            Text = (isEn ? "Manuscript Screening Dossier" : "Sơ duyệt bản thảo")
                + (enabled ? (isEn ? " · Preview" : " · Chạy thử") : "");
            if (!enabled)
            {
                _serverReportId = null;
                _serverSimilarityPercent = null;
            }
        }

        public void BindPreviewResult(ScreeningPreviewRecord record, ScreeningWorkflowAccess access)
        {
            if (record == null) return;
            _workflowStage = record.Stage switch
            {
                ScreeningPreviewStage.AwaitingAuthor => "PendingAuthor",
                ScreeningPreviewStage.AwaitingEic => "PendingEic",
                ScreeningPreviewStage.HeldForVerification => "HeldForVerification",
                _ => "Editing"
            };
            _access = access;
            _isResetting = true;
            try
            {
                var draft = record.Draft;
                chkMetadataReviewed.Checked = draft.MetadataReviewed;
                chkOriginalFileReviewed.Checked = draft.OriginalFileReviewed;
                chkAttachmentsReviewed.Checked = draft.AttachmentsReviewed;

                switch (draft.Recommendation)
                {
                    case ScreeningRecommendation.RecommendRejection:
                        rdoRecommendRejection.Checked = true;
                        break;
                    case ScreeningRecommendation.HoldForVerification:
                        rdoRequestException.Checked = true;
                        break;
                    case ScreeningRecommendation.RequestSupplement:
                        _rdoRequestSupplement.Checked = true;
                        break;
                    default:
                        // TransferToReview is also the stored default; show it as chosen only once the conclusion was written.
                        if (!string.IsNullOrWhiteSpace(draft.Notes)) rdoTransferToReview.Checked = true; else ClearRecommendationChoice();
                        break;
                }

                if (draft.SupplementDueDate.HasValue)
                {
                    _supplementDue.Value = draft.SupplementDueDate.Value;
                }

                if (!string.IsNullOrEmpty(draft.Notes))
                {
                    txtProposalNotes.Text = draft.Notes;
                    txtProposalNotes.Visible = true;
                }

                if (!string.IsNullOrEmpty(draft.EvidenceFilePath))
                {
                    _evidencePath.Text = draft.EvidenceFilePath;
                }

                if (draft.Similarity != null)
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    var culture = System.Globalization.CultureInfo.GetCultureInfo(isEn ? "en-US" : "vi-VN");
                    txtSimilarityPercent.Text = draft.Similarity.Percent?.ToString("0.############################", culture) ?? "";
                    txtSimilarityReportPath.Text = draft.Similarity.ReportFilePath ?? "";
                    txtSimilarityCheckerName.Text = draft.Similarity.CheckerName ?? "";
                }

                // Update UI stage short text in action availability or badge if applicable
                bool isEnLang = LanguageService.CurrentLanguage == "en";
                string stageStr = record.Stage switch
                {
                    ScreeningPreviewStage.Editing => isEnLang ? "Drafting (Preview)" : "Đang sơ duyệt (Chạy thử)",
                    ScreeningPreviewStage.AwaitingAuthor => isEnLang ? "Awaiting author supplement (Preview)" : "Chờ tác giả bổ sung (Chạy thử)",
                    ScreeningPreviewStage.AwaitingEic => isEnLang ? "Awaiting Editor-in-Chief decision (Preview)" : "Chờ Tổng biên tập xử lý (Chạy thử)",
                    ScreeningPreviewStage.HeldForVerification => isEnLang ? "Held for verification (Preview)" : "Chờ xác minh (Chạy thử)",
                    _ => ""
                };
                if (!string.IsNullOrEmpty(stageStr) && record.Stage != ScreeningPreviewStage.Editing)
                {
                    lblActionAvailability.Text = stageStr;
                    lblActionAvailability.Visible = true;
                }
            }
            finally
            {
                _isResetting = false;
            }

            UpdateControlPermissions();
            UpdateManualSimilarityResult();
            UpdateSimilarityActionButtons();
            UpdateStep3Summary();
            FitDossierLayout();
        }

        public void ShowSubmissionResult(string message)
        {
            if (IsDisposed || Disposing) return;
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowStatus(this, message);
        }

        public void BindServerResult(ScreeningServerDocument document, ScreeningWorkflowAccess access)
        {
            if (document == null) return;
            if (_snapshot?.ArticleId == document.ArticleId) _snapshot = _snapshot.WithServerFlow(document);
            _isPreviewMode = false;
            _workflowStage = document.Stage;
            _serverReportId = document.Draft?.ReportFileId;
            _serverSimilarityPercent = document.Draft?.SimilarityPercent;
            UpdateEicFeedback(document);
            _access = access;
            articleProgress.Bind(_snapshot?.ArticleId == document.ArticleId && access.CanView ? document.ArticleId : 0, null, readStatusOnExpand: true, sourceVersion: document.Revision);

            bool isEn = LanguageService.CurrentLanguage == "en";
            Text = isEn ? "Manuscript Screening Dossier" : "Sơ duyệt bản thảo";

            if (document.Draft != null)
            {
                _isResetting = true;
                try
                {
                    var draft = document.Draft.ToLocalDraft();
                    chkMetadataReviewed.Checked = draft.MetadataReviewed;
                    chkOriginalFileReviewed.Checked = draft.OriginalFileReviewed;
                    chkAttachmentsReviewed.Checked = draft.AttachmentsReviewed;

                    switch (draft.Recommendation)
                    {
                        case ScreeningRecommendation.RecommendRejection:
                            rdoRecommendRejection.Checked = true;
                            break;
                        case ScreeningRecommendation.HoldForVerification:
                            rdoRequestException.Checked = true;
                            break;
                        case ScreeningRecommendation.RequestSupplement:
                            _rdoRequestSupplement.Checked = true;
                            break;
                        default:
                            if (!string.IsNullOrWhiteSpace(draft.Notes)) rdoTransferToReview.Checked = true; else ClearRecommendationChoice();
                            break;
                    }

                    if (draft.SupplementDueDate.HasValue)
                    {
                        _supplementDue.Value = draft.SupplementDueDate.Value;
                    }

                    txtProposalNotes.Text = draft.Notes;
                    txtProposalNotes.Visible = true;
                    // The receipt owns the uploaded files; never upload the old local paths again on Submit.
                    txtSimilarityReportPath.Clear();
                    _evidencePath.Clear();
                    txtSimilarityPercent.Clear();
                    txtSimilarityCheckerName.Text = document.Draft.CheckerName ?? "";

                    if (document.Draft.SimilarityPercent.HasValue)
                    {
                        var culture = System.Globalization.CultureInfo.GetCultureInfo(isEn ? "en-US" : "vi-VN");
                        txtSimilarityPercent.Text = document.Draft.SimilarityPercent.Value.ToString("0.############################", culture);
                    }
                    if (!string.IsNullOrEmpty(document.Draft.CheckerName))
                    {
                        txtSimilarityCheckerName.Text = document.Draft.CheckerName;
                    }

                    string stageDisplay = document.Stage switch
                    {
                        "Editing" => isEn ? "Screening in progress" : "Đang sơ duyệt",
                        "PendingAuthor" => isEn ? "Awaiting author" : "Chờ tác giả",
                        "PendingEic" => isEn ? "Awaiting Editor-in-Chief" : "Chờ Tổng biên tập",
                        "HeldForVerification" => isEn ? "Held for verification" : "Chờ xác minh",
                        "ApprovedForReview" => isEn ? "Approved for review" : "Đã duyệt phản biện",
                        "Rejected" => isEn ? "Rejected" : "Từ chối",
                        _ => document.Stage
                    };
                    if (!string.IsNullOrEmpty(stageDisplay) && document.Stage != "Editing")
                    {
                        lblActionAvailability.Text = stageDisplay;
                        lblActionAvailability.Visible = true;
                    }
                }
                finally
                {
                    _isResetting = false;
                }
            }

            UpdateControlPermissions();
            UpdateManualSimilarityResult();
            UpdateSimilarityActionButtons();
            UpdateStep3Summary();
            FitDossierLayout();
        }

        public void ClearDossier()
        {
            _snapshot = null;
            _access = null;
            ClearDossierCore(keepSnapshotInfo: false);
        }

        #endregion

        #region Private Core Logic

        private void ClearDossierCore(bool keepSnapshotInfo)
        {
            articleProgress.Clear();
            _serverReportId = null;
            _serverSimilarityPercent = null;
            _workflowStage = null;
            _isResetting = true;
            try
            {
                lblArticleCode.Text = "JST-0000";
                lblArticleStatus.Text = "—";
                lblReceivedAt.Text = "—";
                lblTitleVi.Text = "—";
                lblTitleEn.Text = "—";
                lblSubmitter.Text = "Người gửi: —";
                lblField.Text = "Chuyên ngành: —";

                dgvDossierFiles.DataSource = null;
                txtAbstract.Text = string.Empty;
                lblKeywords.Text = "Từ khóa: —";
                lblCoauthorsList.Text = "Không có đồng tác giả ghi nhận.";
                lblHistoryList.Text = "Chưa có lịch sử trạng thái.";

                _abstractVi = null;
                _abstractEn = null;
                _keywords = null;
                ClearSubmissionMetadata();
                ClearRoutingFields();
                stepperControl.CurrentStatus = string.Empty;

                // Reset draft checks
                chkMetadataReviewed.Checked = false;
                chkOriginalFileReviewed.Checked = false;
                chkAttachmentsReviewed.Checked = false;
                ClearRecommendationChoice();
                txtProposalNotes.Text = string.Empty;
                txtProposalNotes.Visible = true;

                txtSimilarityPercent.Text = string.Empty;
                txtSimilarityReportPath.Text = string.Empty;
                txtSimilarityCheckerName.Text = string.Empty;
                UpdateManualSimilarityResult();
                UpdateSimilarityActionButtons();

                _isCoauthorsExpanded = false;
                _isHistoryExpanded = false;
                _coauthorCount = null;
                _historyCount = null;
                pnlCoauthorsContent.Visible = false;
                pnlHistoryContent.Visible = false;
                UpdateCoauthorsHeaderText();
                UpdateHistoryHeaderText();

                _selectedStepIndex = 0;
                UpdateStepButtons();
                UpdateStepContentPanels();
                UpdateStep3Summary();

                btnOpenFile.Enabled = false;
                btnDownloadFile.Enabled = false;
                btnRequestSupplement.Enabled = false;
                btnSubmit.Enabled = false;
                UpdateControlPermissions();

                if (!keepSnapshotInfo)
                {
                    SetError(null);
                    lblActionAvailability.Text = string.Empty;
                    lblActionAvailability.Visible = false;
                }
            }
            finally
            {
                _isResetting = false;
            }
        }

        private void AttachEvents()
        {
            // Files Grid selection change
            dgvDossierFiles.SelectionChanged += (s, e) =>
            {
                bool hasFile = SelectedFileKey != null;
                btnOpenFile.Enabled = !_isBusy && (_access?.CanOpenFile == true) && hasFile;
                btnDownloadFile.Enabled = !_isBusy && (_access?.CanDownloadFile == true) && hasFile;
            };

            // Double-click file to open
            dgvDossierFiles.CellDoubleClick += (s, e) =>
            {
                if (_isBusy || e.RowIndex < 0) return;
                if (_access?.CanOpenFile == true && SelectedFileKey != null)
                {
                    OpenFileRequested?.Invoke(this, EventArgs.Empty);
                }
            };

            // Open & Download buttons
            btnOpenFile.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_access?.CanOpenFile == true && SelectedFileKey != null)
                {
                    OpenFileRequested?.Invoke(this, EventArgs.Empty);
                }
            };

            btnDownloadFile.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_access?.CanDownloadFile == true && SelectedFileKey != null)
                {
                    DownloadFileRequested?.Invoke(this, EventArgs.Empty);
                }
            };

            // Reload
            btnReload.Click += (s, e) =>
            {
                if (_isBusy) return;
                ReloadRequested?.Invoke(this, EventArgs.Empty);
            };

            // Abstract toggles
            btnAbstractVi.Click += (s, e) =>
            {
                _currentAbstractLang = "vi";
                UpdateAbstractButtons();
                UpdateAbstractDisplay();
            };

            btnAbstractEn.Click += (s, e) =>
            {
                _currentAbstractLang = "en";
                UpdateAbstractButtons();
                UpdateAbstractDisplay();
            };

            // Steps tabs
            btnStepProfile.Click += (s, e) => SelectStep(0);
            btnStepSimilarity.Click += (s, e) => SelectStep(1);
            btnStepProposal.Click += (s, e) => SelectStep(2);
            btnStepSubmit.Click += (s, e) => SelectStep(3);

            // Navigation
            btnBack.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_selectedStepIndex > 0) SelectStep(_selectedStepIndex - 1);
            };

            btnNext.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_selectedStepIndex < 2) SelectStep(_selectedStepIndex + 1);
            };

            // Actions
            btnRequestSupplement.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_access?.CanRequestSupplement == true)
                {
                    RequestSupplementRequested?.Invoke(this, EventArgs.Empty);
                }
            };

            lblProposalNotesTitle.Cursor = Cursors.Hand;
            lblProposalNotesTitle.Click += (s, e) => ToggleProposalNotes();
            lblProposalNotesTitle.KeyDown += (s, e) =>
            {
                if (e.KeyCode is Keys.Enter or Keys.Space) { ToggleProposalNotes(); e.Handled = true; }
            };

            btnSubmit.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (!HasRecommendationChoice())
                {
                    _selectedStepIndex = 2;
                    UpdateStepButtons();
                    UpdateStepContentPanels();
                    FitDossierLayout();
                    SetError(LanguageService.CurrentLanguage == "en"
                        ? "Choose the editor's recommendation."
                        : "Vui lòng chọn phương án đề xuất của Biên tập viên.");
                    return;
                }
                if (txtProposalNotes.Text.Trim().Length < 10)
                {
                    _selectedStepIndex = 2;
                    UpdateStepButtons();
                    UpdateStepContentPanels();
                    txtProposalNotes.Visible = true;
                    FitDossierLayout();
                    txtProposalNotes.Focus();
                    SetError(LanguageService.CurrentLanguage == "en"
                        ? "Enter a recommendation reason of at least 10 characters."
                        : "Nhập nhận xét/lý do đề xuất ít nhất 10 ký tự.");
                    return;
                }
                if (!ManualSimilarityService.TryParsePercent(txtSimilarityPercent.Text, out var enteredPercent)
                    || enteredPercent is < 0m or > 100m)
                {
                    SetError(LanguageService.CurrentLanguage == "en"
                        ? "Enter a valid similarity percentage between 0 and 100."
                        : "Nhập tỷ lệ tương đồng hợp lệ từ 0 đến 100%.");
                    return;
                }
                bool english = LanguageService.CurrentLanguage == "en";
                var similarity = GetManualSimilarityAssessment();
                if (!similarity.IsComplete && (Draft.Recommendation == ScreeningRecommendation.TransferToReview
                    || Draft.Similarity?.Percent != _serverSimilarityPercent))
                {
                    _selectedStepIndex = 1;
                    UpdateStepButtons(); UpdateStepContentPanels(); FitDossierLayout();
                    string message = english ? similarity.MessageEn : similarity.MessageVi;
                    if (!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,
                        similarity.HasReport ? txtSimilarityPercent : txtSimilarityReportPath, message)) SetError(message);
                    return;
                }
                var routing = ScreeningRoutingPolicy.Evaluate(_snapshot, Draft, TimeZoneHelper.VietnamToday, english);
                if (!routing.InputReady)
                {
                    SetError(string.Join(Environment.NewLine, routing.Errors));
                    return;
                }
                if (_access?.CanSubmitToEic == true)
                {
                    SubmitRequested?.Invoke(this, EventArgs.Empty);
                }
            };

            btnClose.Click += (s, e) => Close();
            FormClosing += (_, e) =>
            {
                if (_isBusy) e.Cancel = true;
            };

            // Step 1: Similarity actions
            btnOpenSimilarityWebsite.Click += (s, e) =>
            {
                if (_isBusy || _access?.CanView != true) return;
                OpenSimilarityWebsiteRequested?.Invoke(this, EventArgs.Empty);
            };

            btnSelectSimilarityReport.Click += (s, e) =>
            {
                if (_isBusy || _access?.CanEditLocalDraft != true) return;
                using var ofd = new OpenFileDialog();
                ofd.Filter = LanguageService.CurrentLanguage == "en"
                    ? "Report files (*.pdf;*.docx;*.doc)|*.pdf;*.docx;*.doc|All files (*.*)|*.*"
                    : "File báo cáo (*.pdf;*.docx;*.doc)|*.pdf;*.docx;*.doc|Tất cả file (*.*)|*.*";
                ofd.Title = LanguageService.CurrentLanguage == "en"
                    ? "Select Similarity Report"
                    : "Chọn file báo cáo độ tương đồng";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    if (ManualSimilarityService.ValidateUpload(ofd.FileName) is {} error)
                    {
                        string message = LanguageService.CurrentLanguage == "en" ? error.En : error.Vi;
                        if (!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this, txtSimilarityReportPath, message)) SetError(message);
                        return;
                    }
                    txtSimilarityReportPath.Text = ofd.FileName;
                }
            };

            btnSaveSimilarity.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_access?.CanSaveSimilarity == true && SaveSimilarityRequested != null && GetManualSimilarityAssessment().IsComplete)
                {
                    SaveSimilarityRequested.Invoke(this, EventArgs.Empty);
                }
            };

            // Draft tracking
            chkMetadataReviewed.CheckedChanged += OnDraftControlChanged;
            chkOriginalFileReviewed.CheckedChanged += OnDraftControlChanged;
            chkAttachmentsReviewed.CheckedChanged += OnDraftControlChanged;
            rdoTransferToReview.CheckedChanged += OnDraftControlChanged;
            rdoRecommendRejection.CheckedChanged += OnDraftControlChanged;
            rdoRequestException.CheckedChanged += OnDraftControlChanged;
            txtProposalNotes.TextChanged += OnDraftControlChanged;
            txtSimilarityPercent.TextChanged += OnDraftControlChanged;
            txtSimilarityReportPath.TextChanged += OnDraftControlChanged;
            txtSimilarityCheckerName.TextChanged += OnDraftControlChanged;

            // Coauthors & History expanders
            lblCoauthorsHeader.Cursor = Cursors.Hand;
            lblCoauthorsHeader.Click += (s, e) => ToggleCoauthors();
            lblCoauthorsHeader.KeyDown += (s, e) =>
            {
                if (e.KeyCode is Keys.Enter or Keys.Space) { ToggleCoauthors(); e.Handled = true; }
            };

            lblHistoryHeader.Cursor = Cursors.Hand;
            lblHistoryHeader.Click += (s, e) => ToggleHistory();
            lblHistoryHeader.KeyDown += (s, e) =>
            {
                if (e.KeyCode is Keys.Enter or Keys.Space) { ToggleHistory(); e.Handled = true; }
            };

            // Unsubscribe on close
            Disposed += (s, e) =>
            {
                if (_languageChangedHandler != null)
                {
                    LanguageService.OnLanguageChanged -= _languageChangedHandler;
                }
            };
        }

        // No recommendation is preselected: the Editor must choose one explicitly before submitting.
        private bool HasRecommendationChoice() =>
            rdoTransferToReview.Checked || rdoRecommendRejection.Checked || rdoRequestException.Checked || _rdoRequestSupplement.Checked;

        private void ClearRecommendationChoice()
        {
            foreach (var radio in new[] { rdoTransferToReview, rdoRecommendRejection, rdoRequestException, _rdoRequestSupplement })
                radio.Checked = false;
        }

        private void SelectStep(int index)
        {
            if (index == 3) index = 2;
            if (_isBusy || index < 0 || index > 2 || index == _selectedStepIndex) return;
            _selectedStepIndex = index;
            // Hiding the panel that holds the focus would move it to the first radio button of the
            // proposal step, and Windows checks a radio button when it receives focus.
            ActiveControl = null;
            UpdateStepButtons();
            UpdateStepContentPanels();
            UpdateStep3Summary();
            var stepButton = new Control[] { btnStepProfile, btnStepSimilarity, btnStepProposal }[index];
            if (stepButton.CanFocus) stepButton.Focus();
            StepChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnDraftControlChanged(object? sender, EventArgs e)
        {
            if (_isInitializing || _isResetting || _isBusy) return;
            UpdateRoutingFields();
            UpdateManualSimilarityResult();
            UpdateSimilarityActionButtons();
            UpdateStep3Summary();
            DraftChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateControlPermissions()
        {
            UpdateRoutingFields();
            if (_access == null)
            {
                btnBack.Enabled = !_isBusy && _selectedStepIndex > 0;
                btnNext.Enabled = !_isBusy;
                btnOpenFile.Enabled = false;
                btnDownloadFile.Enabled = false;
                chkMetadataReviewed.Enabled = false;
                chkOriginalFileReviewed.Enabled = false;
                chkAttachmentsReviewed.Enabled = false;
                rdoTransferToReview.Enabled = false;
                rdoRecommendRejection.Enabled = false;
                rdoRequestException.Enabled = false;
                txtProposalNotes.ReadOnly = true;
                txtSimilarityPercent.ReadOnly = true;
                txtSimilarityCheckerName.ReadOnly = true;
                btnSelectSimilarityReport.Enabled = false;
                btnRequestSupplement.Enabled = false;
                btnSubmit.Enabled = false;
                UpdateSimilarityActionButtons();
                return;
            }

            bool hasFile = SelectedFileKey != null;
            btnOpenFile.Enabled = !_isBusy && _access.CanOpenFile && hasFile;
            btnDownloadFile.Enabled = !_isBusy && _access.CanDownloadFile && hasFile;

            bool canEdit = !_isBusy && !_reloadRequired && _access.CanEditLocalDraft;
            chkMetadataReviewed.Enabled = canEdit;
            chkOriginalFileReviewed.Enabled = canEdit;
            chkAttachmentsReviewed.Enabled = canEdit;
            rdoTransferToReview.Enabled = canEdit;
            rdoRecommendRejection.Enabled = canEdit;
            rdoRequestException.Enabled = canEdit;
            txtProposalNotes.ReadOnly = !canEdit;

            txtSimilarityPercent.ReadOnly = !canEdit;
            txtSimilarityCheckerName.ReadOnly = !canEdit;
            btnSelectSimilarityReport.Enabled = canEdit;

            btnRequestSupplement.Enabled = !_isBusy && !_reloadRequired && _access.CanRequestSupplement;
            btnSubmit.Enabled = !_isBusy && !_reloadRequired && _access.CanSubmitToEic;
            btnSubmit.Visible = _selectedStepIndex == 2 && _access.CanSubmitToEic;

            btnBack.Enabled = !_isBusy && (_selectedStepIndex > 0);
            btnNext.Enabled = !_isBusy;

            UpdateSimilarityActionButtons();
            UpdateActionAvailabilityText();
        }

        private void UpdateAbstractDisplay()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_currentAbstractLang == "vi")
            {
                txtAbstract.Text = !string.IsNullOrWhiteSpace(_abstractVi)
                    ? _abstractVi
                    : (isEn ? "(No Vietnamese abstract available)" : "(Chưa có bản tóm tắt tiếng Việt)");
            }
            else
            {
                txtAbstract.Text = !string.IsNullOrWhiteSpace(_abstractEn)
                    ? _abstractEn
                    : (isEn ? "(No English abstract available)" : "(Chưa có bản tóm tắt tiếng Anh)");
            }

            bool english = _currentAbstractLang == "en";
            string kwLabel = english ? (isEn ? "English keywords: " : "Từ khóa tiếng Anh: ")
                : (isEn ? "Vietnamese keywords: " : "Từ khóa tiếng Việt: ");
            string? keywords = english ? _snapshot?.Workflow.Metadata?.EnglishKeywords : _keywords;
            lblKeywords.Text = kwLabel + (!string.IsNullOrWhiteSpace(keywords) ? keywords : "—");
        }

        private void UpdateArticleInfoDisplay()
        {
            if (_snapshot?.Article == null) return;
            var art = _snapshot.Article;
            bool isEn = LanguageService.CurrentLanguage == "en";

            string dateStr = art.ReceivedAt.HasValue
                ? art.ReceivedAt.Value.ToString("dd/MM/yyyy")
                : "—";
            lblReceivedAt.Text = isEn ? $"Received: {dateStr}" : $"Nhận ngày: {dateStr}";

            string subEmail = !string.IsNullOrWhiteSpace(art.SubmitterEmail) ? $" ({art.SubmitterEmail})" : string.Empty;
            string subAff = !string.IsNullOrWhiteSpace(art.SubmitterAffiliation) ? $" - {art.SubmitterAffiliation}" : string.Empty;
            lblSubmitter.Text = (isEn ? "Submitter: " : "Người gửi: ") + $"{art.SubmitterName}{subEmail}{subAff}";
            lblField.Text = (isEn ? "Field: " : "Chuyên ngành: ") + art.FieldName;
        }

        private void UpdateActionAvailabilityText()
        {
            if (_access == null)
            {
                lblActionAvailability.Visible = false;
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_workflowStage != null)
            {
                string stage = _workflowStage switch
                {
                    "Editing" => isEn ? "Screening in progress" : "Đang sơ duyệt",
                    "PendingAuthor" => isEn ? "Awaiting author supplement" : "Chờ tác giả bổ sung",
                    "PendingEic" => isEn ? "Awaiting Editor-in-Chief" : "Chờ Tổng biên tập",
                    "HeldForVerification" => isEn ? "Held for verification" : "Chờ xác minh",
                    "ApprovedForReview" => isEn ? "Approved for peer review" : "Đã duyệt chuyển phản biện",
                    "Rejected" => isEn ? "Rejected" : "Từ chối",
                    _ => _workflowStage
                };
                lblArticleStatus.Text = stage;
                lblActionAvailability.Text = stage;
                lblActionAvailability.Visible = _workflowStage != "Editing";
                return;
            }
            string reason = isEn ? _access.BlockReasonEn : _access.BlockReasonVi;

            if (!string.IsNullOrWhiteSpace(reason))
            {
                if (reason.Contains("lưu/gửi theo phiên bản") || reason.Contains("Versioned save"))
                {
                    lblActionAvailability.Text = isEn
                        ? "Dossier review mode: Changes are held locally for this session. Submission to Editor-in-Chief is locked."
                        : "Đang xem để kiểm tra. Nội dung nhập chưa được lưu và chưa thể gửi duyệt.";
                }
                else
                {
                    lblActionAvailability.Text = reason;
                }
                lblActionAvailability.Visible = true;
            }
            else
            {
                lblActionAvailability.Visible = false;
            }
        }

        private void RenderCoauthors(ScreeningSection<ScreeningCoauthorInfo> coauthors)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            _coauthorCount = coauthors.Count;
            UpdateCoauthorsHeaderText();
            pnlCoauthorsContent.Visible = _isCoauthorsExpanded;

            if (coauthors.State == ScreeningReadState.Loaded && coauthors.Items.Count > 0)
            {
                var sb = new StringBuilder();
                foreach (var author in coauthors.Items)
                {
                    if (sb.Length > 0) sb.AppendLine();
                    string aff = !string.IsNullOrWhiteSpace(author.Affiliation) ? $" ({author.Affiliation})" : string.Empty;
                    string email = !string.IsNullOrWhiteSpace(author.Email) ? $" - {author.Email}" : string.Empty;
                    sb.Append($"{author.Order}. {author.Name}{aff}{email}");
                }
                lblCoauthorsList.Text = sb.ToString();
            }
            else if (coauthors.State == ScreeningReadState.Failed)
            {
                lblCoauthorsList.Text = isEn
                    ? $"[Error loading co-authors: {coauthors.Error}]"
                    : $"[Lỗi tải đồng tác giả: {coauthors.Error}]";
            }
            else if (coauthors.State == ScreeningReadState.Loaded)
            {
                lblCoauthorsList.Text = isEn ? "No co-authors recorded." : "Không có đồng tác giả ghi nhận.";
            }
            else lblCoauthorsList.Text = isEn ? "Co-authors have not been loaded." : "Chưa tải danh sách đồng tác giả.";
        }

        private void RenderHistory(ScreeningSection<ScreeningHistoryInfo> history)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            _historyCount = history.Count;
            UpdateHistoryHeaderText();
            pnlHistoryContent.Visible = _isHistoryExpanded;

            if (history.State == ScreeningReadState.Loaded && history.Items.Count > 0)
            {
                var sb = new StringBuilder();
                foreach (var h in history.Items)
                {
                    if (sb.Length > 0) sb.AppendLine();
                    string date = h.ChangedAt.HasValue ? h.ChangedAt.Value.ToString("dd/MM/yyyy HH:mm") : "—";
                    string actor = !string.IsNullOrWhiteSpace(h.ActorName) ? $" ({h.ActorName})" : string.Empty;
                    string note = !string.IsNullOrWhiteSpace(h.Note) ? $": {h.Note}" : string.Empty;
                    sb.Append($"[{date}] {h.NewStatus}{actor}{note}");
                }
                lblHistoryList.Text = sb.ToString();
            }
            else if (history.State == ScreeningReadState.Failed)
            {
                lblHistoryList.Text = isEn
                    ? $"[Error loading history: {history.Error}]"
                    : $"[Lỗi tải lịch sử: {history.Error}]";
            }
            else if (history.State == ScreeningReadState.Loaded)
            {
                lblHistoryList.Text = isEn ? "No status history recorded." : "Chưa có lịch sử trạng thái.";
            }
            else lblHistoryList.Text = isEn ? "History has not been loaded." : "Chưa tải lịch sử trạng thái.";
        }

        private void AdjustInitialWindowBounds()
        {
            if (StartPosition == FormStartPosition.Manual && Location.X < -1000) return;

            var screen = Screen.FromControl(this) ?? Screen.PrimaryScreen;
            if (screen == null) return;

            Rectangle workingArea = screen.WorkingArea;
            MinimumSize = new Size(Math.Min(1000, workingArea.Width), Math.Min(580, workingArea.Height));
            int targetW = Math.Min(workingArea.Width, Math.Min(1400, Math.Max(MinimumSize.Width, (int)(workingArea.Width * 0.92))));
            int targetH = Math.Min(workingArea.Height, Math.Min(900, Math.Max(MinimumSize.Height, (int)(workingArea.Height * 0.92))));

            Size = new Size(targetW, targetH);
            Location = new Point(
                workingArea.Left + Math.Max(0, (workingArea.Width - Width) / 2),
                workingArea.Top + Math.Max(0, (workingArea.Height - Height) / 2)
            );
        }

        private void ToggleCoauthors()
        {
            _isCoauthorsExpanded = !_isCoauthorsExpanded;
            pnlCoauthorsContent.Visible = _isCoauthorsExpanded;
            UpdateCoauthorsHeaderText();
            FitDossierLayout();
        }

        private void ToggleHistory()
        {
            _isHistoryExpanded = !_isHistoryExpanded;
            pnlHistoryContent.Visible = _isHistoryExpanded;
            UpdateHistoryHeaderText();
            FitDossierLayout();
        }

        private void UpdateCoauthorsHeaderText()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string icon = _isCoauthorsExpanded ? "▾ " : "▸ ";
            string title = isEn ? "Co-authors" : "Đồng tác giả";
            lblCoauthorsHeader.Text = $"{icon}{title} ({(_coauthorCount.HasValue ? _coauthorCount.Value.ToString() : "—")})";
        }

        private void UpdateHistoryHeaderText()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string icon = _isHistoryExpanded ? "▾ " : "▸ ";
            string title = isEn ? "Dossier History" : "Lịch sử hồ sơ";
            lblHistoryHeader.Text = $"{icon}{title} ({(_historyCount.HasValue ? _historyCount.Value.ToString() : "—")})";
        }

        private void ToggleProposalNotes()
        {
            txtProposalNotes.Visible = !txtProposalNotes.Visible;
            if (txtProposalNotes.Visible) txtProposalNotes.Focus();
            FitDossierLayout();
        }

        private ManualSimilarityDraft? GetManualSimilarityDraft()
        {
            ManualSimilarityService.TryParsePercent(txtSimilarityPercent.Text, out decimal? percent);
            string report = txtSimilarityReportPath.Text.Trim();
            string checker = txtSimilarityCheckerName.Text.Trim();
            if (!percent.HasValue && string.IsNullOrEmpty(report) && string.IsNullOrEmpty(checker))
            {
                return null;
            }
            return new ManualSimilarityDraft(percent, report, checker);
        }

        private ManualSimilarityAssessment GetManualSimilarityAssessment()
        {
            return ManualSimilarityService.EvaluateWithStoredReport(txtSimilarityPercent.Text,
                txtSimilarityReportPath.Text.Trim(), _serverSimilarityPercent, _serverReportId.HasValue);
        }

        private void UpdateManualSimilarityResult()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            txtSimilarityReportPath.PlaceholderText = _serverReportId.HasValue
                ? (isEn ? "Report already saved" : "Báo cáo đã lưu")
                : (isEn ? "No report file selected" : "Chưa chọn file báo cáo");
            var assessment = GetManualSimilarityAssessment();

            string msg = isEn ? assessment.MessageEn : assessment.MessageVi;
            lblManualSimilarityResult.Text = msg;

            switch (assessment.State)
            {
                case ManualSimilarityState.BelowThreshold:
                    lblManualSimilarityResult.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                    pnlManualSimilarityResult.BackColor = System.Drawing.Color.White;
                    break;
                case ManualSimilarityState.AtOrAboveThreshold:
                    lblManualSimilarityResult.ForeColor = Color.FromArgb(220, 38, 38);
                    pnlManualSimilarityResult.BackColor = Color.White;
                    break;
                case ManualSimilarityState.Invalid:
                    lblManualSimilarityResult.ForeColor = Color.FromArgb(220, 38, 38);
                    pnlManualSimilarityResult.BackColor = System.Drawing.Color.White;
                    break;
                default:
                    lblManualSimilarityResult.ForeColor = Color.FromArgb(107, 118, 132);
                    pnlManualSimilarityResult.BackColor = Color.FromArgb(243, 248, 253);
                    break;
            }
        }

        private void UpdateSimilarityActionButtons()
        {
            btnOpenSimilarityWebsite.Enabled = !_isBusy && (_access?.CanView == true) && (OpenSimilarityWebsiteRequested != null);

            var assessment = GetManualSimilarityAssessment();

            bool canSave = !_isBusy && !_reloadRequired && (_access?.CanSaveSimilarity == true)
                && (SaveSimilarityRequested != null)
                && assessment.IsComplete;
            btnSaveSimilarity.Enabled = canSave;
        }

        #endregion
    }
}
