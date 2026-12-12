using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmDuyetSoDuyetBaiBao : Form, IScreeningDecisionView
    {
        #region Private Fields

        private ScreeningDossierSnapshot? _snapshot;
        private ScreeningServerDocument? _document;
        private ScreeningDecisionAccess? _access;
        private bool _isBusy;
        private bool _isDecided;
        private bool _updatingDecisionChoices;
        private bool _isReasonExpanded;
        private bool _isAbstractExpanded = true;
        private bool _isCoauthorsExpanded;
        private bool _isHistoryExpanded;
        private string _currentAbstractLang = "vi";
        private Action? _languageChangedHandler;

        #endregion

        #region Public Events

        public event EventHandler? ReloadRequested;
        public event EventHandler? DecideRequested;
        public event EventHandler? OpenFileRequested;
        public event EventHandler? DownloadFileRequested;

        #endregion

        #region Public Properties

        public string? SelectedFileKey
        {
            get
            {
                if (dgvFiles.CurrentRow == null || dgvFiles.CurrentRow.Index < 0) return null;
                if (dgvFiles.CurrentRow.DataBoundItem is ScreeningFileInfo fileInfo)
                {
                    return fileInfo.Key;
                }
                return null;
            }
        }

        private RadioButton[] DecisionChoices => [radApproveReview, radReturnToEditor, radReject, radContinueVerification];

        private static bool IsDecisionAllowed(string? code, ScreeningDecisionAccess? access) => access?.CanView == true && (code switch
        {
            "ApproveReview" => access.CanApproveReview,
            "ReturnToEditor" => access.CanReturnToEditor,
            "Reject" => access.CanReject,
            "ContinueVerification" => access.CanContinueVerification,
            _ => false
        });

        private bool HasDecisionChoices => DecisionChoices.Any(choice => IsDecisionAllowed(choice.Tag as string, _access));

        public string? DecisionCode => DecisionChoices.FirstOrDefault(choice => choice.Checked
            && IsDecisionAllowed(choice.Tag as string, _access))?.Tag as string;

        public string DecisionReason => txtDecisionReason.Text?.Trim() ?? string.Empty;

        #endregion

        #region Constructor & Initialization

        public FrmDuyetSoDuyetBaiBao()
        {
            InitializeComponent();
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
            ConfigureFormLayout();
            ConfigureReadableDecision();
            FormClosing += (_, e) => { if (_isBusy) e.Cancel = true; };

            // Wire UI events
            btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
            btnClose.Click += (s, e) => Close();
            btnConfirm.Click += btnConfirm_Click;
            btnOpenFile.Click += btnOpenFile_Click;
            btnDownloadFile.Click += btnDownloadFile_Click;
            dgvFiles.CellDoubleClick += dgvFiles_CellDoubleClick;
            dgvFiles.SelectionChanged += (s, e) => UpdateFileActionButtons();
            foreach (var choice in DecisionChoices) choice.CheckedChanged += DecisionChoice_CheckedChanged;
            btnToggleReason.Click += (s, e) => ToggleReasonBox(!_isReasonExpanded);

            btnToggleAbstract.Click += (s, e) => ToggleAbstractBox(!_isAbstractExpanded);
            btnAbstractVi.Click += (s, e) => SwitchAbstractLanguage("vi");
            btnAbstractEn.Click += (s, e) => SwitchAbstractLanguage("en");

            btnToggleCoauthors.Click += (s, e) => ToggleCoauthorsBox(!_isCoauthorsExpanded);
            btnToggleHistory.Click += (s, e) => ToggleHistoryBox(!_isHistoryExpanded);

            // Subscribe to language changes safely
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
            ClearDossier();
            ApplyLanguage();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UpdateTitleWrapping();
            pnlScrollContainer.AutoScrollPosition = new Point(0, 0);
            ActiveControl = btnOpenFile;
        }

        #endregion

        #region IScreeningDecisionView Implementation

        public void BindDossier(ScreeningDossierSnapshot snapshot, ScreeningServerDocument document, ScreeningDecisionAccess access)
        {
            _snapshot = snapshot;
            _document = document;
            _access = access;
            _isDecided = false;

            SetError(null);

            if (!access.CanView)
            {
                ClearDossier();
                SetError(LanguageService.CurrentLanguage == "en"
                    ? "You do not have permission to view or review this manuscript dossier."
                    : "Bạn không có quyền xem hoặc duyệt hồ sơ bản thảo này.");
                return;
            }

            // Article header
            lblArticleCode.Text = snapshot.Article != null
                ? $"JST-{snapshot.Article.ArticleId:D4}"
                : (snapshot.ArticleId > 0 ? $"JST-{snapshot.ArticleId:D4}" : "—");

            lblArticleTitle.Text = snapshot.Article?.Title ?? "—";

            // Stage badge
            UpdateStageLabel(document.Stage ?? snapshot.Article?.Status);
            articleProgress.Bind(snapshot.ArticleId, snapshot.Article?.Status);

            // Submitter & Field
            string author = snapshot.Article?.SubmitterName ?? "—";
            string field = snapshot.Article?.FieldName ?? "—";
            string received = snapshot.Article?.ReceivedAt.HasValue == true
                ? snapshot.Article.ReceivedAt.Value.ToString("dd/MM/yyyy")
                : "—";

            bool isEn = LanguageService.CurrentLanguage == "en";
            lblMetaSummary.Text = isEn
                ? $"Author: {author} • Field: {field}"
                : $"Tác giả: {author} • Chuyên ngành: {field}";
            lblReceivedAt.Text = isEn ? $"Received: {received}" : $"Ngày nhận: {received}";

            // Files Grid
            dgvFiles.AutoGenerateColumns = false;
            dgvFiles.DataSource = snapshot.AllFiles?.ToList() ?? new List<ScreeningFileInfo>();
            dgvFiles.ClearSelection();
            if (dgvFiles.Rows.Count > 0)
            {
                dgvFiles.Rows[0].Selected = true;
            }
            UpdateFileActionButtons();

            // Abstract
            _currentAbstractLang = "vi";
            UpdateAbstractContent();

            // Coauthors & History
            UpdateCoauthorsContent();
            UpdateHistoryContent();

            // Editor review card
            UpdateEditorScreeningSection();

            // Decision combobox
            foreach (var choice in DecisionChoices) choice.Checked = false;
            PopulateDecisions(access);

            // Reason box reset
            txtDecisionReason.Text = string.Empty;
            txtDecisionReason.ReadOnly = false;
            btnToggleReason.Enabled = true;
            ToggleReasonBox(false);

            // Hide decision result banner until server confirms
            pnlDecisionResult.Visible = false;
            lblDecisionHeader.Visible = true;
            pnlDecisionChoices.Visible = true;
            btnToggleReason.Visible = true;
            pnlDivider.Visible = true;
            btnConfirm.Visible = true;

            // Confirm button initial state
            btnConfirm.Enabled = false;

            SetBusy(false);
        }

        public void BindDecisionResult(ScreeningServerDocument document, ScreeningDecisionAccess access)
        {
            _document = document;
            _access = access;
            articleProgress.Bind(_snapshot?.ArticleId == document.ArticleId && access.CanView ? document.ArticleId : 0, null, readStatusOnExpand: true, sourceVersion: document.Revision);
            _isDecided = true;

            UpdateStageLabel(document.Stage);
            UpdateDecisionResultBanner(document);

            pnlDecisionChoices.Enabled = false;
            btnConfirm.Enabled = false;
            btnConfirm.Visible = false;
            txtDecisionReason.ReadOnly = true;
            btnToggleReason.Enabled = false;

            SetBusy(false);
        }

        internal string DecisionResultSummary => lblDecisionOutcome.Text;

        public void ClearDossier()
        {
            articleProgress.Clear();
            _snapshot = null;
            _document = null;
            _access = null;
            _isDecided = false;

            bool isEn = LanguageService.CurrentLanguage == "en";
            lblArticleCode.Text = "JST-0000";
            lblArticleTitle.Text = "—";
            lblStage.Text = "—";
            lblMetaSummary.Text = "—";
            lblReceivedAt.Text = "—";

            dgvFiles.DataSource = null;
            UpdateFileActionButtons();

            txtAbstract.Text = string.Empty;
            lblKeywords.Text = isEn ? "Keywords: —" : "Từ khóa: —";

            btnToggleCoauthors.Text = isEn ? "▸ Co-authors (0)" : "▸ Đồng tác giả (0)";
            lblCoauthorsList.Text = string.Empty;
            pnlCoauthorsContent.Visible = false;
            _isCoauthorsExpanded = false;

            btnToggleHistory.Text = isEn ? "▸ Dossier History (0)" : "▸ Lịch sử hồ sơ (0)";
            lblHistoryList.Text = string.Empty;
            pnlHistoryContent.Visible = false;
            _isHistoryExpanded = false;

            lblEditorRecommendation.Text = "—";
            lblEditorRecommendation.BackColor = System.Drawing.Color.Transparent;
            lblEditorRecommendation.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            txtEditorNotes.Text = string.Empty;

            ApplyChecklistBadge(chkMetadataReviewed, false, "", isEn ? "Metadata not verified" : "Chưa kiểm tra thông tin bài");
            ApplyChecklistBadge(chkOriginalFileReviewed, false, "", isEn ? "Original manuscript not verified" : "Chưa kiểm tra bản thảo gốc");
            ApplyChecklistBadge(chkAttachmentsReviewed, false, "", isEn ? "Attachments not verified" : "Chưa kiểm tra file kèm theo");

            lblSimilarityPercent.Text = isEn ? "• Similarity rate: —" : "• Tỷ lệ tương đồng: —";
            lblSimilarityPercent.ForeColor = Color.FromArgb(107, 114, 128);
            lblSimilarityChecker.Text = isEn ? "• Tool / Platform: —" : "• Công cụ: —";
            lblSimilarityReport.Text = isEn ? "• Report file: —" : "• File báo cáo: —";

            foreach (var choice in DecisionChoices) { choice.Checked = false; choice.Visible = false; }
            pnlDecisionChoices.Enabled = false;

            txtDecisionReason.Text = string.Empty;
            ToggleReasonBox(false);

            pnlDecisionResult.Visible = false;
            lblDecisionHeader.Visible = true;
            pnlDecisionChoices.Visible = true;
            btnToggleReason.Visible = true;
            pnlDivider.Visible = true;
            btnConfirm.Enabled = false;
            btnConfirm.Visible = true;

            SetError(null);
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            btnReload.Enabled = !busy;
            btnClose.Enabled = !busy;
            btnOpenFile.Enabled = !busy && _access?.CanView == true && SelectedFileKey != null;
            btnDownloadFile.Enabled = !busy && _access?.CanView == true && SelectedFileKey != null;

            pnlDecisionChoices.Enabled = !busy && !_reloadRequired && !_isDecided && HasDecisionChoices;
            txtDecisionReason.ReadOnly = busy || _reloadRequired || _isDecided || _access?.CanView != true;
            btnToggleReason.Enabled = !busy && !_reloadRequired && !_isDecided && _access?.CanView == true;

            btnConfirm.Enabled = !busy && !_reloadRequired && !_isDecided && DecisionCode != null;
            FitReadableDecision();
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
        }

        #endregion

        #region UI Event Handlers & Helpers

        private void btnConfirm_Click(object? sender, EventArgs e)
        {
            if (_isBusy || _isDecided) return;

            if (string.IsNullOrEmpty(DecisionCode))
            {
                SetError(LanguageService.CurrentLanguage == "en"
                    ? "Please select a decision before confirming."
                    : "Vui lòng chọn quyết định trước khi xác nhận.");
                // Scroll to the choices instead of focusing one: a focused radio button gets checked by Windows.
                if (DecisionChoices.FirstOrDefault(choice => choice.Visible && choice.Enabled) is Control first)
                    for (Control? parent = first.Parent; parent != null; parent = parent.Parent)
                        if (parent is ScrollableControl { AutoScroll: true } scroll) { scroll.ScrollControlIntoView(first); break; }
                return;
            }

            string reason = DecisionReason;
            if (string.IsNullOrWhiteSpace(reason))
            {
                if (!_isReasonExpanded)
                {
                    ToggleReasonBox(true);
                }
                txtDecisionReason.Focus();
                SetError(LanguageService.CurrentLanguage == "en"
                    ? "Please enter the decision reason (at least 10 characters)."
                    : "Vui lòng nhập lý do quyết định (tối thiểu 10 ký tự).");
                return;
            }

            if (reason.Length < 10)
            {
                if (!_isReasonExpanded)
                {
                    ToggleReasonBox(true);
                }
                txtDecisionReason.Focus();
                SetError(LanguageService.CurrentLanguage == "en"
                    ? "Decision reason must be at least 10 characters."
                    : "Lý do quyết định phải có ít nhất 10 ký tự.");
                return;
            }

            SetError(null);
            // Rejection ends the manuscript and informs the author; it cannot be undone, so ask first.
            if (DecisionCode == "Reject" && MessageBox.Show(this,
                    LanguageService.CurrentLanguage == "en"
                        ? "Reject this manuscript? The author is notified and the decision cannot be undone."
                        : "Từ chối bản thảo này? Tác giả sẽ nhận thông báo và quyết định không thể hoàn tác.",
                    LanguageService.CurrentLanguage == "en" ? "Confirm rejection" : "Xác nhận từ chối bản thảo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            DecideRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnOpenFile_Click(object? sender, EventArgs e)
        {
            if (SelectedFileKey != null && !_isBusy)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnDownloadFile_Click(object? sender, EventArgs e)
        {
            if (SelectedFileKey != null && !_isBusy)
            {
                DownloadFileRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void dgvFiles_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && SelectedFileKey != null && !_isBusy)
            {
                OpenFileRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void DecisionChoice_CheckedChanged(object? sender, EventArgs e)
        {
            if (_updatingDecisionChoices) return;
            FitReadableDecision();
            btnConfirm.Enabled = !_isBusy && !_isDecided && DecisionCode != null;
            if (DecisionCode != null)
            {
                SetError(null);
            }
        }

        private void UpdateFileActionButtons()
        {
            bool hasSelection = _access?.CanView == true && SelectedFileKey != null;
            btnOpenFile.Enabled = hasSelection && !_isBusy;
            btnDownloadFile.Enabled = hasSelection && !_isBusy;
        }

        private void UpdateStageLabel(string? stage)
        {
            lblStage.Text = FormatStage(stage);
            if (stage is "ApprovedForReview" or "InReview" or "ApproveReview")
            {
                lblStage.BackColor = System.Drawing.Color.Transparent;
                lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else if (stage is "Rejected" or "Reject")
            {
                lblStage.BackColor = System.Drawing.Color.Transparent;
                lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else if (stage is "Editing" or "ReturnedToEditor" or "ReturnToEditor")
            {
                lblStage.BackColor = System.Drawing.Color.Transparent;
                lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else
            {
                lblStage.BackColor = System.Drawing.Color.Transparent;
                lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
        }

        private void UpdateEditorScreeningSection()
        {
            if (_document?.Draft == null) return;
            var draft = _document.Draft;

            // Recommendation badge
            lblEditorRecommendation.Text = FormatRecommendation(draft.Recommendation);
            if (draft.Recommendation == "TransferToReview")
            {
                lblEditorRecommendation.BackColor = System.Drawing.Color.Transparent;
                lblEditorRecommendation.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else if (draft.Recommendation == "RecommendRejection")
            {
                lblEditorRecommendation.BackColor = System.Drawing.Color.Transparent;
                lblEditorRecommendation.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else
            {
                lblEditorRecommendation.BackColor = System.Drawing.Color.Transparent;
                lblEditorRecommendation.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }

            // Notes / Reason
            txtEditorNotes.Text = string.IsNullOrWhiteSpace(draft.Reason) ? "—" : draft.Reason;

            // Checklist
            bool isEn = LanguageService.CurrentLanguage == "en";
            ApplyChecklistBadge(chkMetadataReviewed, draft.MetadataReviewed,
                isEn ? "Verified manuscript metadata (title, abstract, keywords)" : "Đã kiểm tra thông tin bài báo",
                isEn ? "Metadata not verified" : "Chưa kiểm tra thông tin bài");
            ApplyChecklistBadge(chkOriginalFileReviewed, draft.OriginalFileReviewed,
                isEn ? "Verified original manuscript (full text, structure)" : "Đã kiểm tra bản thảo gốc",
                isEn ? "Original manuscript not verified" : "Chưa kiểm tra bản thảo gốc");
            ApplyChecklistBadge(chkAttachmentsReviewed, draft.AttachmentsReviewed,
                isEn ? "Verified attachments & supplements (guarantee, appendices)" : "Đã kiểm tra file kèm theo",
                isEn ? "Attachments not verified" : "Chưa kiểm tra file kèm theo");

            // Similarity
            if (draft.SimilarityPercent.HasValue)
            {
                decimal pct = draft.SimilarityPercent.Value;
                var assessment = ManualSimilarityService.EvaluateWithStoredReport(pct.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "", pct, draft.ReportFileId.HasValue);
                string percentText = pct.ToString("0.############################",
                    System.Globalization.CultureInfo.GetCultureInfo(isEn ? "en-US" : "vi-VN"));
                if (assessment.MeetsThreshold)
                {
                    lblSimilarityPercent.Text = isEn
                        ? $"• Similarity: {percentText}% — Below 20%"
                        : $"• Tỷ lệ tương đồng: {percentText}% — Đạt yêu cầu: dưới 20%";
                    lblSimilarityPercent.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                }
                else
                {
                    lblSimilarityPercent.Text = isEn
                        ? $"• Similarity: {percentText}% — {assessment.MessageEn}"
                        : $"• Tỷ lệ tương đồng: {percentText}% — {assessment.MessageVi}";
                    lblSimilarityPercent.ForeColor = Color.FromArgb(220, 38, 38);
                }
            }
            else
            {
                lblSimilarityPercent.Text = isEn
                    ? "• Similarity rate: Not entered or unverified"
                    : "• Tỷ lệ tương đồng: Chưa có kết quả được kiểm tra";
                lblSimilarityPercent.ForeColor = Color.FromArgb(107, 114, 128);
            }

            string tool = draft.CheckerName;
            lblSimilarityChecker.Visible = !string.IsNullOrWhiteSpace(tool);
            lblSimilarityChecker.Text = isEn
                ? $"• Tool / Platform: {(string.IsNullOrWhiteSpace(tool) ? "—" : tool)}"
                : $"• Công cụ kiểm tra: {(string.IsNullOrWhiteSpace(tool) ? "—" : tool)}";

            bool hasReport = draft.ReportFileId.HasValue;
            lblSimilarityReport.Text = hasReport
                ? (isEn
                    ? "• Report file: Attached (available in left file list)"
                    : "• Báo cáo đã đính kèm trong danh sách file")
                : (isEn
                    ? "• Report file: None attached"
                    : "• Chưa đính kèm báo cáo kiểm tra tương đồng");
            if (draft.EvidenceFileId.HasValue)
                lblSimilarityReport.Text += isEn ? "\r\n• Verification evidence attached" : "\r\n• Có file bằng chứng xác minh";
        }

        private static void ApplyChecklistBadge(CheckBox chk, bool isChecked, string textChecked, string textUnchecked)
        {
            chk.Checked = isChecked;
            if (isChecked)
            {
                chk.Text = textChecked;
                chk.BackColor = System.Drawing.Color.Transparent;
                chk.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                chk.FlatAppearance.BorderColor = QL_TapChi_WinForms.UI.Styles.UITheme.BorderColor;
            }
            else
            {
                chk.Text = textUnchecked;
                chk.BackColor = Color.FromArgb(249, 250, 251);
                chk.ForeColor = Color.FromArgb(107, 114, 128);
                chk.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            }
        }

        private void UpdateDecisionResultBanner(ScreeningServerDocument document)
        {
            pnlDecisionResult.Visible = true;
            bool isEn = LanguageService.CurrentLanguage == "en";
            string decText = FormatDecision(document.Draft?.Decision);
            string? reason = document.Draft?.DecisionReason;

            lblDecisionOutcome.Text = isEn
                ? $"Decision recorded: {decText}"
                : $"Đã ghi nhận quyết định: {decText}";

            lblDecisionResultReasonHeader.Text = isEn
                ? "Editor-in-Chief Decision Reason:"
                : "Lý do của Tổng biên tập:";

            txtDecisionResultReason.Text = string.IsNullOrWhiteSpace(reason) ? "—" : reason;
            txtDecisionResultReason.Visible = true;
            lblDecisionResultReasonHeader.Visible = !string.IsNullOrWhiteSpace(reason);

            // Hide the decision input section
            lblDecisionHeader.Visible = false;
            pnlDecisionChoices.Visible = false;
            btnToggleReason.Visible = false;
            pnlReasonBox.Visible = false;
            pnlDivider.Visible = false;
            btnConfirm.Visible = false;
        }

        private void PopulateDecisions(ScreeningDecisionAccess access)
        {
            string? savedCode = DecisionCode;
            bool en = LanguageService.CurrentLanguage == "en";
            _updatingDecisionChoices = true;
            try
            {
                radApproveReview.Text = en ? "Approve for peer review" : "Duyệt chuyển phản biện";
                radReturnToEditor.Text = en ? "Return to editor for re-checking" : "Trả Biên tập viên kiểm tra lại";
                radReject.Text = en ? "Reject manuscript" : "Từ chối bản thảo";
                radContinueVerification.Text = en ? "Hold for further checks" : "Tạm dừng để kiểm tra thêm";
                foreach (var choice in DecisionChoices)
                {
                    bool allowed = IsDecisionAllowed(choice.Tag as string, access);
                    choice.Visible = allowed;
                    choice.Checked = allowed && savedCode == (choice.Tag as string);
                    choice.TabStop = choice.Checked;
                }
                if (DecisionCode == null && DecisionChoices.FirstOrDefault(choice => IsDecisionAllowed(choice.Tag as string, access)) is { } first)
                    first.TabStop = true;
            }
            finally { _updatingDecisionChoices = false; }
            pnlDecisionChoices.Enabled = !_isBusy && !_isDecided && HasDecisionChoices;
            btnConfirm.Enabled = !_isBusy && !_isDecided && DecisionCode != null;
        }

        private void ToggleReasonBox(bool expand)
        {
            _isReasonExpanded = expand;
            pnlReasonBox.Visible = expand;
            bool isEn = LanguageService.CurrentLanguage == "en";
            btnToggleReason.Text = expand
                ? (isEn ? "— Collapse reason" : "— Thu gọn lý do")
                : (isEn ? "+ Enter decision reason" : "+ Nhập lý do quyết định");

            if (expand)
            {
                txtDecisionReason.Focus();
            }
        }

        private void ToggleAbstractBox(bool expand)
        {
            _isAbstractExpanded = expand;
            txtAbstract.Visible = expand;
            lblKeywords.Visible = expand;
            btnAbstractVi.Visible = expand;
            btnAbstractEn.Visible = expand;

            bool isEn = LanguageService.CurrentLanguage == "en";
            btnToggleAbstract.Text = expand
                ? (isEn ? "▾ Manuscript Abstract" : "▾ Tóm tắt bản thảo")
                : (isEn ? "▸ Manuscript Abstract" : "▸ Tóm tắt bản thảo");
        }

        private void SwitchAbstractLanguage(string lang)
        {
            _currentAbstractLang = lang;
            UpdateAbstractButtonsStyle();
            UpdateAbstractContent();
        }

        private void UpdateAbstractContent()
        {
            if (_snapshot?.Article == null)
            {
                txtAbstract.Text = string.Empty;
                lblKeywords.Text = LanguageService.CurrentLanguage == "en" ? "Keywords: —" : "Từ khóa: —";
                return;
            }

            if (_currentAbstractLang == "vi")
            {
                txtAbstract.Text = string.IsNullOrWhiteSpace(_snapshot.Article.Abstract)
                    ? "—"
                    : HuitJournal.Shared.RichTextPlain.ToPlainText(_snapshot.Article.Abstract, Environment.NewLine);
            }
            else
            {
                txtAbstract.Text = string.IsNullOrWhiteSpace(_snapshot.Article.EnglishAbstract)
                    ? "—"
                    : HuitJournal.Shared.RichTextPlain.ToPlainText(_snapshot.Article.EnglishAbstract, Environment.NewLine);
            }

            string? kw = _currentAbstractLang == "en" ? _snapshot.Workflow.Metadata?.EnglishKeywords : _snapshot.Article.Keywords;
            lblKeywords.Text = LanguageService.CurrentLanguage == "en"
                ? $"Keywords: {(string.IsNullOrWhiteSpace(kw) ? "—" : kw)}"
                : $"Từ khóa: {(string.IsNullOrWhiteSpace(kw) ? "—" : kw)}";
        }

        private void ToggleCoauthorsBox(bool expand)
        {
            _isCoauthorsExpanded = expand;
            pnlCoauthorsContent.Visible = expand;
            int count = _snapshot?.Coauthors?.Items?.Count ?? 0;
            bool isEn = LanguageService.CurrentLanguage == "en";
            btnToggleCoauthors.Text = expand
                ? (isEn ? $"▾ Co-authors ({count})" : $"▾ Đồng tác giả ({count})")
                : (isEn ? $"▸ Co-authors ({count})" : $"▸ Đồng tác giả ({count})");
        }

        private void UpdateCoauthorsContent()
        {
            int count = _snapshot?.Coauthors?.Items?.Count ?? 0;
            bool isEn = LanguageService.CurrentLanguage == "en";
            btnToggleCoauthors.Text = _isCoauthorsExpanded
                ? (isEn ? $"▾ Co-authors ({count})" : $"▾ Đồng tác giả ({count})")
                : (isEn ? $"▸ Co-authors ({count})" : $"▸ Đồng tác giả ({count})");

            if (_snapshot?.Coauthors?.Items == null || count == 0)
            {
                lblCoauthorsList.Text = isEn ? "No co-authors recorded." : "Không có đồng tác giả ghi nhận.";
                return;
            }

            var lines = _snapshot.Coauthors.Items.Select(c =>
                $"{c.Order}. {c.Name} ({(string.IsNullOrWhiteSpace(c.Affiliation) ? "—" : c.Affiliation)}) • {(string.IsNullOrWhiteSpace(c.Email) ? "—" : c.Email)}");
            lblCoauthorsList.Text = string.Join(Environment.NewLine, lines);
        }

        private void ToggleHistoryBox(bool expand)
        {
            _isHistoryExpanded = expand;
            pnlHistoryContent.Visible = expand;
            int count = _snapshot?.History?.Items?.Count ?? 0;
            bool isEn = LanguageService.CurrentLanguage == "en";
            btnToggleHistory.Text = expand
                ? (isEn ? $"▾ Dossier History ({count})" : $"▾ Lịch sử hồ sơ ({count})")
                : (isEn ? $"▸ Dossier History ({count})" : $"▸ Lịch sử hồ sơ ({count})");
        }

        private void UpdateHistoryContent()
        {
            int count = _snapshot?.History?.Items?.Count ?? 0;
            bool isEn = LanguageService.CurrentLanguage == "en";
            btnToggleHistory.Text = _isHistoryExpanded
                ? (isEn ? $"▾ Dossier History ({count})" : $"▾ Lịch sử hồ sơ ({count})")
                : (isEn ? $"▸ Dossier History ({count})" : $"▸ Lịch sử hồ sơ ({count})");

            if (_snapshot?.History?.Items == null || count == 0)
            {
                lblHistoryList.Text = isEn ? "No history entries recorded." : "Không có lịch sử xử lý ghi nhận.";
                return;
            }

            var lines = _snapshot.History.Items.Select(h =>
            {
                string dt = h.ChangedAt.HasValue ? h.ChangedAt.Value.ToString("dd/MM/yyyy HH:mm") : "—";
                string actor = string.IsNullOrWhiteSpace(h.ActorName) ? "—" : h.ActorName;
                string note = string.IsNullOrWhiteSpace(h.Note) ? "" : $" ({h.Note})";
                return $"[{dt}] {h.NewStatus} — {actor}{note}";
            });
            lblHistoryList.Text = string.Join(Environment.NewLine, lines);
        }

        private void AdjustInitialWindowBounds()
        {
            var screen = Screen.FromControl(this) ?? Screen.PrimaryScreen;
            if (screen == null) return;
            var workingArea = screen.WorkingArea;

            int targetWidth = Math.Min(1200, (int)(workingArea.Width * 0.92f));
            // Use the screen height so the decision options are not hidden below the fold.
            int targetHeight = (int)(workingArea.Height * 0.92f);

            targetWidth = Math.Max(targetWidth, 1000);
            targetHeight = Math.Max(targetHeight, 580);

            Size = new Size(targetWidth, targetHeight);
            Location = new Point(
                workingArea.Left + Math.Max(0, (workingArea.Width - targetWidth) / 2),
                workingArea.Top + Math.Max(0, (workingArea.Height - targetHeight) / 2)
            );
        }

        #endregion

    }
}
