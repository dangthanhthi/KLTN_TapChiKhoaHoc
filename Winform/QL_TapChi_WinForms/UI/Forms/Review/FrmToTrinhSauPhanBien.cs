using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmToTrinhSauPhanBien : Form, IInitialReviewDecisionView
{
    #region Fields

    private InitialReviewDecisionSnapshot? _snapshot;
    private InitialReviewDecisionRecovery _recovery = InitialReviewDecisionRecovery.None;
    private bool _isBusy;
    private int? _selectedFileId;
    private Action? _languageChangedHandler;
    private bool _isBindingFiles;

    #endregion

    #region Public Events (IInitialReviewDecisionView)

    public event EventHandler? ReloadRequested;
    public event EventHandler? SaveProposalRequested;
    public event EventHandler? SubmitRequested;
    public event EventHandler? DecideRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    #endregion

    #region Public Properties (IInitialReviewDecisionView)

    public int? SelectedFileId => _selectedFileId;

    public InitialReviewProposalDraft ProposalDraft => BuildProposalDraft();

    public InitialReviewDecisionDraft DecisionDraft => BuildDecisionDraft();

    #endregion

    #region Private Properties

    private InitialReviewEvidence? CurrentEvidence =>
        _snapshot?.Proposal != null && (_snapshot.WorkRole == "EIC" || !_snapshot.Access.CanSaveProposal)
            ? _snapshot.Proposal.Evidence
            : _snapshot?.Evidence;

    #endregion

    #region Constructor & Lifecycle

    public FrmToTrinhSauPhanBien()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        ConfigureSupplementalEntry();
        ConfigureResponsiveLayout();

        WireEventHandlers();
        SetupLanguageSubscription();

        ClearSnapshot();
        ApplyLocalizedTexts();
        ConfigureReadableProposal();
        splitProposalReviews.SizeChanged += (_, _) => ArrangeParallelReviews();
        splitProposalReviews.SplitterMoved += (_, _) => ArrangeParallelReviews();
        splitProposalReviews.Layout += (_, _) => ArrangeParallelReviews();
        ArrangeParallelReviews();
    }

    private void WireEventHandlers()
    {
        btnReload.Click += (s, e) => { if (!_isBusy) ReloadRequested?.Invoke(this, EventArgs.Empty); };
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => { if (!_isBusy && _recovery == InitialReviewDecisionRecovery.RetryPending) RetryRequested?.Invoke(this, EventArgs.Empty); };

        dgvFiles.CurrentCellChanged += DgvFiles_SelectionChanged;
        dgvFiles.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnOpenFile.Click += (s, e) => { if (btnOpenFile.Enabled) OpenFileRequested?.Invoke(this, EventArgs.Empty); };
        btnDownloadFile.Click += (s, e) => { if (btnDownloadFile.Enabled) DownloadFileRequested?.Invoke(this, EventArgs.Empty); };

        dgvReviews.CurrentCellChanged += (s, e) => RenderSelectedReviewDetails();
        dgvHistory.CurrentCellChanged += (s, e) => RenderSelectedHistoryDetails();
        tabControlMain.SelectedIndexChanged += (_, _) => UpdateControlPermissions();

        cboRecommendation.SelectedIndexChanged += (s, e) => UpdateControlPermissions();
        txtProposalSummary.TextChanged += (s, e) => UpdateSummaryCounter();
        chkManuscriptChecked.CheckedChanged += (s, e) => UpdateControlPermissions();
        chkReviewsCompared.CheckedChanged += (s, e) => UpdateControlPermissions();

        cboDecision.SelectedIndexChanged += (s, e) =>
        {
            UpdateDecisionFormVisibility();
            UpdateControlPermissions();
        };

        cboRevisionScope.SelectedIndexChanged += (s, e) => UpdateDecisionFormVisibility();
        cboRereviewRequired.SelectedIndexChanged += (s, e) => UpdateDecisionFormVisibility();

        txtInternalReason.TextChanged += (s, e) => UpdateInternalReasonCounter();
        txtAuthorNotice.TextChanged += (s, e) => UpdateAuthorNoticeCounter();

        btnSaveProposal.Click += BtnSaveProposal_Click;
        btnSubmitProposal.Click += BtnSubmitProposal_Click;
        btnDecide.Click += BtnDecide_Click;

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

    #region Draft Builders

    private InitialReviewProposalDraft BuildProposalDraft()
    {
        return new InitialReviewProposalDraft(
            GetSelectedRecommendationCode(),
            txtProposalSummary.Text?.Trim() ?? string.Empty,
            chkManuscriptChecked.Checked,
            chkReviewsCompared.Checked,
            txtDisagreementSummary.Text?.Trim() ?? string.Empty
        );
    }

    private InitialReviewDecisionDraft BuildDecisionDraft()
    {
        string decision = GetSelectedDecisionCode();
        string internalReason = txtInternalReason.Text?.Trim() ?? string.Empty;
        string authorNotice = decision == "ReturnToEditor" ? string.Empty : (txtAuthorNotice.Text?.Trim() ?? string.Empty);
        string disagreementResolution = txtDisagreementResolution.Text?.Trim() ?? string.Empty;

        if (decision != "RequestRevision")
        {
            return new InitialReviewDecisionDraft(
                new RevisionDecisionDraft(decision, internalReason, authorNotice, null, null, null, null),
                disagreementResolution
            );
        }

        string scope = GetSelectedRevisionScope();
        DateTime due = dtpRevisionDue.Value.Date;
        bool rereview = GetSelectedRereviewRequired();
        string? instructions = rereview ? (txtRereviewInstructions.Text?.Trim() ?? string.Empty) : null;

        return new InitialReviewDecisionDraft(
            new RevisionDecisionDraft(decision, internalReason, authorNotice, scope, due, rereview, instructions),
            disagreementResolution
        );
    }

    #endregion

    #region IInitialReviewDecisionView Implementation

    public void BindSnapshot(InitialReviewDecisionSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _snapshot = snapshot;
        articleProgress.Bind(snapshot.Access.CanView ? snapshot.ArticleId : 0, snapshot.ArticleStatus);
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCode.Text = snapshot.ArticleCode ?? $"#{snapshot.ArticleId}";
        lblArticleStatus.Text = TranslateStatus(snapshot.ArticleStatus);
        lblStageBadge.Text = StageBadgeText(snapshot);
        lblRoundBadge.Text = isEn ? "Round 1 Review" : "Phản biện vòng 1";
        lblRoleNotice.Text = snapshot.WorkRole == "EIC"
            ? (isEn ? "Role: Editor-in-Chief" : "Vai trò: Tổng biên tập")
            : (isEn ? "Role: Editor" : "Vai trò: Biên tập viên");

        bool isEic = snapshot.WorkRole == "EIC" || AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief || AuthService.ActiveRoleMode == "EIC";
        Text = isEn
            ? (isEic ? "Post-Review Decision · HUIT Journal of Science and Technology" : "Proposal After Round 1 Review · HUIT Journal of Science and Technology")
            : (isEic ? "Ra quyết định sau phản biện · Tạp chí Khoa học và Công nghệ HUIT" : "Tờ trình sau phản biện · Tạp chí Khoa học và Công nghệ HUIT");
        tabProposal.Text = isEn
            ? (isEic ? "Decision" : "Proposal")
            : (isEic ? "Quyết định" : "Tờ trình");

        lblArticleTitle.Text = CurrentEvidence?.Title ?? snapshot.Title ?? string.Empty;
        UpdateStageBadge(snapshot.Stage, snapshot.Stage == "Stale");

        RenderFilesGrid();
        RenderReviewsGrid();
        RenderHistoryGrid();

        if (!preserveDraft)
        {
            if (snapshot.WorkRole == "Editor")
            {
                if (snapshot.Proposal?.Draft != null)
                {
                    var d = snapshot.Proposal.Draft;
                    SetSelectedRecommendationCode(d.Recommendation);
                    txtProposalSummary.Text = d.Summary ?? string.Empty;
                    txtDisagreementSummary.Text = d.DisagreementSummary ?? string.Empty;

                    if (snapshot.EvidenceCurrent && snapshot.Proposal.State != "Returned")
                    {
                        chkManuscriptChecked.Checked = d.ManuscriptChecked;
                        chkReviewsCompared.Checked = d.ReviewsCompared;
                    }
                    else
                    {
                        chkManuscriptChecked.Checked = false;
                        chkReviewsCompared.Checked = false;
                    }
                }
                else
                {
                    SetSelectedRecommendationCode("");
                    txtProposalSummary.Text = string.Empty;
                    chkManuscriptChecked.Checked = false;
                    chkReviewsCompared.Checked = false;
                    txtDisagreementSummary.Text = string.Empty;
                }
            }
            else if (snapshot.WorkRole == "EIC")
            {
                if (snapshot.Proposal?.Decision != null)
                {
                    var dec = snapshot.Proposal.Decision.Draft;
                    SetSelectedDecisionCode(dec.Decision);
                    txtInternalReason.Text = dec.InternalReason ?? string.Empty;
                    txtAuthorNotice.Text = dec.AuthorNotice ?? string.Empty;
                    txtDisagreementResolution.Text = snapshot.Proposal.DisagreementResolution ?? string.Empty;
                    SetSelectedRevisionScope(dec.RevisionScope ?? "Minor");
                    if (dec.RevisionDue.HasValue && dec.RevisionDue.Value >= dtpRevisionDue.MinDate)
                    {
                        dtpRevisionDue.Value = dec.RevisionDue.Value;
                    }
                    else
                    {
                        dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);
                    }
                    SetSelectedRereviewRequired(dec.RereviewRequired == true);
                    txtRereviewInstructions.Text = dec.RereviewInstructions ?? string.Empty;
                }
                else
                {
                    SetSelectedDecisionCode("");
                    txtInternalReason.Text = string.Empty;
                    txtAuthorNotice.Text = string.Empty;
                    txtDisagreementResolution.Text = string.Empty;
                    SetSelectedRevisionScope("Minor");
                    dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);
                    SetSelectedRereviewRequired(false);
                    txtRereviewInstructions.Text = string.Empty;
                }
            }
        }

        UpdateControlPermissions();
    }

    public void ClearSnapshot()
    {
        articleProgress.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        foreach (Form owned in OwnedForms)
        {
            try
            {
                owned.DialogResult = DialogResult.Cancel;
                owned.Close();
            }
            catch { }
        }

        _snapshot = null;
        _selectedFileId = null;
        _recovery = InitialReviewDecisionRecovery.None;

        lblArticleCode.Text = "—";
        lblArticleStatus.Text = "—";
        lblRoundBadge.Text = LanguageService.CurrentLanguage == "en" ? "Round 1 Review" : "Phản biện vòng 1";
        lblStageBadge.Text = "—";
        lblRoleNotice.Text = "—";
        bool clearEn = LanguageService.CurrentLanguage == "en";
        bool clearEic = AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief || AuthService.ActiveRoleMode == "EIC";
        Text = clearEn
            ? (clearEic ? "Post-Review Decision · HUIT Journal of Science and Technology" : "Proposal After Round 1 Review · HUIT Journal of Science and Technology")
            : (clearEic ? "Ra quyết định sau phản biện · Tạp chí Khoa học và Công nghệ HUIT" : "Tờ trình sau phản biện · Tạp chí Khoa học và Công nghệ HUIT");
        tabProposal.Text = clearEn
            ? (clearEic ? "Decision" : "Proposal")
            : (clearEic ? "Quyết định" : "Tờ trình");
        lblArticleTitle.Text = string.Empty;

        pnlRecoveryBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlErrorBanner.Visible = false;
        pnlNoticeBanner.Visible = false;

        dgvFiles.Rows.Clear();
        dgvReviews.Rows.Clear();
        dgvHistory.Rows.Clear();

        ClearSelectedReviewDetails();
        ClearHistoryDetails();

        SetSelectedRecommendationCode("");
        txtProposalSummary.Text = string.Empty;
        chkManuscriptChecked.Checked = false;
        chkReviewsCompared.Checked = false;
        txtDisagreementSummary.Text = string.Empty;
        txtProposalReadOnly.Text = string.Empty;

        SetSelectedDecisionCode("");
        txtInternalReason.Text = string.Empty;
        txtAuthorNotice.Text = string.Empty;
        txtDisagreementResolution.Text = string.Empty;
        SetSelectedRevisionScope("Minor");
        dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);
        SetSelectedRereviewRequired(false);
        txtRereviewInstructions.Text = string.Empty;
        txtDecisionReadOnly.Text = string.Empty;

        UpdateControlPermissions();
    }

    public void SetBusy(bool busy)
    {
        _isBusy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        UpdateControlPermissions();
    }

    public void SetRecovery(InitialReviewDecisionRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
    }

    private void SetFieldError(Control field, string message)
    {
        SetError(null);
        if (!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this, field, message)) SetError(message);
    }

    public void SetError(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
            pnlErrorBanner.Visible = false;
            lblErrorMessage.Text = string.Empty;
        }
        else
        {
            pnlErrorBanner.Visible = true;
            lblErrorMessage.Text = message;
            pnlErrorBanner.BringToFront();
        }
    }

    public void SetOutcome(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            pnlOutcomeBanner.Visible = false;
            lblOutcomeMessage.Text = string.Empty;
        }
        else
        {
            pnlOutcomeBanner.Visible = true;
            lblOutcomeMessage.Text = message;
            pnlOutcomeBanner.BringToFront();
        }
    }

    #endregion

    #region Grid & Details Rendering

    private void DgvFiles_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingFiles) return;
        _selectedFileId = dgvFiles.CurrentRow?.Tag as int?;
        UpdateFileButtons();
    }

    private void UpdateFileButtons()
    {
        bool hasSelection = _selectedFileId.HasValue && _selectedFileId.Value > 0;
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);
        btnOpenFile.Enabled = !_isBusy && _recovery == InitialReviewDecisionRecovery.None && !ViewingOldHistory && hasSelection && access.CanDownloadFile;
        btnDownloadFile.Enabled = btnOpenFile.Enabled;
    }

    private void RenderFilesGrid()
    {
        int? selected = _selectedFileId;
        _isBindingFiles = true;
        try
        {
            dgvFiles.Rows.Clear();
            var files = CurrentEvidence?.Files;
            if (files == null || files.Count == 0)
            {
                _selectedFileId = null;
                btnOpenFile.Enabled = false;
                btnDownloadFile.Enabled = false;
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            foreach (var file in files)
            {
                string kindText = file.Group switch
                {
                    "Original" or "SourceManuscript" => isEn ? "Source Manuscript" : "Bản thảo nguồn",
                    "Anonymous" or "AnonymousManuscript" => isEn ? "Anonymous Manuscript" : "Bản thảo ẩn danh",
                    _ => file.Kind
                };

                string sizeText = file.Size >= 1048576
                    ? $"{file.Size / 1048576.0:F1} MB"
                    : $"{Math.Max(1, file.Size / 1024)} KB";

                int rowIdx = dgvFiles.Rows.Add(file.Name, kindText, sizeText);
                dgvFiles.Rows[rowIdx].Tag = file.FileId;
            }

            if (dgvFiles.Rows.Count > 0)
            {
                var row = dgvFiles.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Tag as int? == selected) ?? dgvFiles.Rows[0];
                dgvFiles.CurrentCell = row.Cells[0]; row.Selected = true;
                _selectedFileId = row.Tag as int?;
            }
            else
            {
                _selectedFileId = null;
            }
            UpdateFileButtons();
        }
        finally
        {
            _isBindingFiles = false;
        }
    }

    private void RenderReviewsGrid()
    {
        int? selected = (dgvReviews.CurrentRow?.Tag as RevisionSourceReview)?.EvaluationId;
        dgvReviews.Rows.Clear();
        var reviews = CurrentEvidence?.SourceReviews;
        if (reviews == null || reviews.Count == 0)
        {
            ClearSelectedReviewDetails();
            return;
        }

        var scores = CurrentEvidence?.Scores;
        foreach (var r in reviews)
        {
            var sc = scores?.FirstOrDefault(s => s.EvaluationId == r.EvaluationId);
            string scoreText = sc?.Total.HasValue == true ? $"{sc.Total.Value:0.#}" : "—";
            int rowIdx = dgvReviews.Rows.Add(
                r.ReviewerName ?? $"#{r.ReviewerId}",
                r.EvaluatedAt==default?"—":r.EvaluatedAt.ToString("dd/MM/yyyy HH:mm"),
                TranslateRecommendation(r.Recommendation),
                scoreText
            );
            dgvReviews.Rows[rowIdx].Tag = r;
        }

        if (dgvReviews.Rows.Count > 0)
        {
            var row = dgvReviews.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as RevisionSourceReview)?.EvaluationId == selected) ?? dgvReviews.Rows[0];
            dgvReviews.CurrentCell = row.Cells[0]; row.Selected = true;
            RenderSelectedReviewDetails();
        }
        else
        {
            ClearSelectedReviewDetails();
        }
    }

    private void RenderSelectedReviewDetails()
    {
        if (dgvReviews.CurrentRow?.Tag is not RevisionSourceReview r)
        {
            ClearSelectedReviewDetails();
            return;
        }

        txtAuthorComments.Text = ReviewEvaluationContent.ForDisplay(r.AuthorComments, LanguageService.CurrentLanguage == "en");
        txtConfidentialComments.Text = !string.IsNullOrWhiteSpace(r.ConfidentialComments) ? r.ConfidentialComments.ReplaceLineEndings("\r\n") : "—";

        var sc = CurrentEvidence?.Scores?.FirstOrDefault(s => s.EvaluationId == r.EvaluationId);
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblScoreNovelty.Text = isEn
            ? $"Novelty: {(sc?.Novelty.HasValue == true ? sc.Novelty.Value.ToString("0.#") : "—")}"
            : $"Tính mới: {(sc?.Novelty.HasValue == true ? sc.Novelty.Value.ToString("0.#") : "—")}";
        lblScoreMethods.Text = isEn
            ? $"Methods: {(sc?.Methods.HasValue == true ? sc.Methods.Value.ToString("0.#") : "—")}"
            : $"Phương pháp: {(sc?.Methods.HasValue == true ? sc.Methods.Value.ToString("0.#") : "—")}";
        lblScoreResults.Text = isEn
            ? $"Results: {(sc?.Results.HasValue == true ? sc.Results.Value.ToString("0.#") : "—")}"
            : $"Kết quả: {(sc?.Results.HasValue == true ? sc.Results.Value.ToString("0.#") : "—")}";
        lblScorePresentation.Text = isEn
            ? $"Presentation: {(sc?.Presentation.HasValue == true ? sc.Presentation.Value.ToString("0.#") : "—")}"
            : $"Trình bày: {(sc?.Presentation.HasValue == true ? sc.Presentation.Value.ToString("0.#") : "—")}";
        lblScoreTotal.Text = isEn
            ? $"Total: {(sc?.Total.HasValue == true ? sc.Total.Value.ToString("0.#") : "—")}"
            : $"Tổng điểm: {(sc?.Total.HasValue == true ? sc.Total.Value.ToString("0.#") : "—")}";
    }

    private void ClearSelectedReviewDetails()
    {
        txtAuthorComments.Text = "—";
        txtConfidentialComments.Text = "—";
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblScoreNovelty.Text = isEn ? "Novelty: —" : "Tính mới: —";
        lblScoreMethods.Text = isEn ? "Methods: —" : "Phương pháp: —";
        lblScoreResults.Text = isEn ? "Results: —" : "Kết quả: —";
        lblScorePresentation.Text = isEn ? "Presentation: —" : "Trình bày: —";
        lblScoreTotal.Text = isEn ? "Total: —" : "Tổng điểm: —";
    }

    private void RenderHistoryGrid()
    {
        Guid? selected = (dgvHistory.CurrentRow?.Tag as InitialReviewProposal)?.Id;
        dgvHistory.Rows.Clear();
        if (_snapshot?.History == null || _snapshot.History.Count == 0)
        {
            ClearHistoryDetails();
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        int index = _snapshot.History.Count;
        foreach (var item in _snapshot.History)
        {
            int rowIdx = dgvHistory.Rows.Add(
                isEn ? $"Proposal v{index}" : $"Bản {index}",
                item.EditorName ?? $"#{item.EditorId}",
                item.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                TranslateRecommendation(item.Draft.Recommendation),
                TranslateStage(item.State)
            );
            dgvHistory.Rows[rowIdx].Tag = item;
            index--;
        }

        if (dgvHistory.Rows.Count > 0)
        {
            var row = dgvHistory.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as InitialReviewProposal)?.Id == selected) ?? dgvHistory.Rows[0];
            dgvHistory.CurrentCell = row.Cells[0]; row.Selected = true;
            RenderSelectedHistoryDetails();
        }
        else
        {
            ClearHistoryDetails();
        }
    }

    private void RenderSelectedHistoryDetails()
    {
        RenderStructuredHistory(dgvHistory.CurrentRow?.Tag as InitialReviewProposal);
        UpdateControlPermissions();
    }

    private string FormatProposalReadOnly(InitialReviewProposal proposal, bool isEn)
    {
        var sb = new StringBuilder();
        sb.AppendLine(isEn
            ? $"Editor: {proposal.EditorName}"
            : $"Biên tập viên: {proposal.EditorName}");
        sb.AppendLine(isEn
            ? $"Submitted: {proposal.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm} "
            : $"Thời điểm trình: {proposal.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm} ");
        sb.AppendLine(isEn
            ? $"Recommendation: {TranslateRecommendation(proposal.Draft.Recommendation)}"
            : $"Kiến nghị: {TranslateRecommendation(proposal.Draft.Recommendation)}");
        sb.AppendLine(isEn
            ? $"Status: {TranslateStage(proposal.State)}"
            : $"Trạng thái tờ trình: {TranslateStage(proposal.State)}");
        sb.AppendLine();
        sb.AppendLine(isEn ? "--- SUMMARY OF REVIEWS AND DOSSIER ---" : "--- TỔNG HỢP HỒ SƠ VÀ PHIẾU ĐÁNH GIÁ ---");
        sb.AppendLine(proposal.Draft.Summary);

        if (!string.IsNullOrWhiteSpace(proposal.Draft.DisagreementSummary))
        {
            sb.AppendLine();
            sb.AppendLine(isEn ? "--- DISAGREEMENT EXPLANATION ---" : "--- GIẢI TRÌNH KIẾN NGHỊ KHÁC BIỆT ---");
            sb.AppendLine(proposal.Draft.DisagreementSummary);
        }

        return sb.ToString();
    }

    private string FormatDecisionReadOnly(RevisionDecisionReceipt receipt, string disagreementResolution, bool isEn)
    {
        var sb = new StringBuilder();
        sb.AppendLine(isEn
            ? $"Decided by: {receipt.ActorName}"
            : $"Người quyết định: {receipt.ActorName}");
        sb.AppendLine(isEn
            ? $"Decision Time: {receipt.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm} "
            : $"Thời điểm quyết định: {receipt.AtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm} ");
        sb.AppendLine(isEn
            ? $"Decision: {TranslateDecision(receipt.Draft.Decision)}"
            : $"Quyết định: {TranslateDecision(receipt.Draft.Decision)}");
        sb.AppendLine();
        sb.AppendLine(isEn ? "--- INTERNAL REASONS AND DIRECTIVES ---" : "--- Ý KIẾN NỘI BỘ VÀ CHỈ ĐẠO ---");
        sb.AppendLine(receipt.Draft.InternalReason);

        if (!string.IsNullOrWhiteSpace(receipt.Draft.AuthorNotice))
        {
            sb.AppendLine();
            sb.AppendLine(isEn ? "--- AUTHOR NOTIFICATION ---" : "--- THÔNG BÁO GỬI TÁC GIẢ ---");
            sb.AppendLine(receipt.Draft.AuthorNotice);
        }

        if (!string.IsNullOrWhiteSpace(disagreementResolution))
        {
            sb.AppendLine();
            sb.AppendLine(isEn ? "--- DISAGREEMENT RESOLUTION ---" : "--- GIẢI TRÌNH XỬ LÝ KHÁC BIỆT ---");
            sb.AppendLine(disagreementResolution);
        }

        if (receipt.Draft.Decision == "RequestRevision")
        {
            sb.AppendLine();
            sb.AppendLine(isEn ? "--- REVISION REQUIREMENTS ---" : "--- YÊU CẦU CHỈNH SỬA ---");
            sb.AppendLine(isEn
                ? $"Scope: {(receipt.Draft.RevisionScope == "Major" ? "Major revision" : "Minor revision")}"
                : $"Phạm vi: {(receipt.Draft.RevisionScope == "Major" ? "Chỉnh sửa lớn" : "Chỉnh sửa nhỏ")}");
            sb.AppendLine(isEn
                ? $"Due Date: {receipt.Draft.RevisionDue?.ToString("dd/MM/yyyy") ?? "—"}"
                : $"Hạn nộp: {receipt.Draft.RevisionDue?.ToString("dd/MM/yyyy") ?? "—"}");
            sb.AppendLine(isEn
                ? $"Re-review Required: {(receipt.Draft.RereviewRequired == true ? "Yes" : "No")}"
                : $"Tái phản biện: {(receipt.Draft.RereviewRequired == true ? "Có" : "Không")}");

            if (receipt.Draft.RereviewRequired == true && !string.IsNullOrWhiteSpace(receipt.Draft.RereviewInstructions))
            {
                sb.AppendLine(isEn ? "Re-review Instructions:" : "Chỉ đạo tái phản biện:");
                sb.AppendLine(receipt.Draft.RereviewInstructions);
            }
        }

        return sb.ToString();
    }

    #endregion

    #region Permissions & Banners

    private bool ViewingOldHistory => tabControlMain.SelectedTab == tabHistory
        && dgvHistory.CurrentRow?.Tag is InitialReviewProposal p && p.Id != _snapshot?.Proposal?.Id;

    private void UpdateControlPermissions()
    {
        _supplementalEntry?.Refresh();
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);
        bool isEn = LanguageService.CurrentLanguage == "en";

        btnReload.Enabled = !_isBusy;
        btnClose.Enabled = !_isBusy;

        btnRetry.Enabled = !_isBusy && _recovery == InitialReviewDecisionRecovery.RetryPending;
        btnRetry.Visible = _recovery == InitialReviewDecisionRecovery.RetryPending;

        pnlRecoveryBanner.Visible = _recovery != InitialReviewDecisionRecovery.None;
        if (_recovery == InitialReviewDecisionRecovery.RetryPending)
        {
            pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
            lblRecoveryNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblRecoveryNotice.Text = isEn
                ? "Previous request outcome was not confirmed. Click 'Retry' to resend this exact request."
                : "Kết quả gửi trước chưa được xác nhận. Vui lòng bấm 'Thử lại' để gửi lại đúng yêu cầu này.";
        }
        else if (_recovery == InitialReviewDecisionRecovery.ReloadRequired)
        {
            pnlRecoveryBanner.BackColor = Color.FromArgb(254, 226, 226);
            lblRecoveryNotice.ForeColor = Color.FromArgb(153, 27, 27);
            lblRecoveryNotice.Text = isEn
                ? "Dossier data or session has changed. Close and reopen the dossier."
                : "Dữ liệu hồ sơ hoặc thông tin đăng nhập đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục.";
        }

        UpdateNoticeBanner();

        bool isEic = _snapshot?.WorkRole == "EIC";
        bool isEditor = _snapshot?.WorkRole == "Editor";

        if (isEditor)
        {
            pnlEditorProposalCard.Visible = true;
            bool canEdit = access.CanSaveProposal || access.CanSubmit;
            bool locked = _recovery != InitialReviewDecisionRecovery.None || _isBusy;

            pnlProposalInput.Visible = canEdit;
            txtProposalReadOnly.Visible = !canEdit;
            if (!canEdit && _snapshot?.Proposal != null) txtProposalReadOnly.Text = FormatProposalReadOnly(_snapshot.Proposal, isEn);

            cboRecommendation.Enabled = canEdit && !locked;
            txtProposalSummary.ReadOnly = !canEdit || locked;
            chkManuscriptChecked.Enabled = canEdit && !locked;
            chkReviewsCompared.Enabled = canEdit && !locked;
            txtDisagreementSummary.ReadOnly = !canEdit || locked;

            pnlDisagreement.Visible = CurrentEvidence?.HasDisagreement == true;

            if (_snapshot?.Proposal?.Decision != null)
            {
                pnlEicDecisionCard.Visible = true;
                pnlDecisionInput.Visible = false;
                txtDecisionReadOnly.Visible = true;
                txtDecisionReadOnly.Text = FormatDecisionReadOnly(_snapshot.Proposal.Decision, _snapshot.Proposal.DisagreementResolution, isEn);
            }
            else
            {
                pnlEicDecisionCard.Visible = false;
            }

            btnSaveProposal.Visible = access.CanSaveProposal;
            btnSaveProposal.Enabled = access.CanSaveProposal && !locked;

            btnSubmitProposal.Visible = access.CanSubmit;
            btnSubmitProposal.Enabled = access.CanSubmit && !locked;

            btnDecide.Visible = false;
        }
        else if (isEic)
        {
            pnlEditorProposalCard.Visible = true;
            pnlProposalInput.Visible = false;
            txtProposalReadOnly.Visible = true;

            if (_snapshot?.Proposal != null)
            {
                txtProposalReadOnly.Text = FormatProposalReadOnly(_snapshot.Proposal, isEn);
            }
            else
            {
                txtProposalReadOnly.Text = isEn
                    ? "(No editor proposal submitted yet)"
                    : "(Chưa có tờ trình của Biên tập viên)";
            }

            pnlEicDecisionCard.Visible = true;
            bool canDecide = access.CanReturnToEditor || access.CanAccept || access.CanReject || access.CanRequestRevision;
            bool locked = _recovery != InitialReviewDecisionRecovery.None || _isBusy || ViewingOldHistory;

            if (canDecide)
            {
                pnlDecisionInput.Visible = true;
                txtDecisionReadOnly.Visible = false;

                cboDecision.Enabled = !locked;
                txtInternalReason.ReadOnly = locked;
                txtAuthorNotice.ReadOnly = locked;
                txtDisagreementResolution.ReadOnly = locked;
                cboRevisionScope.Enabled = !locked;
                dtpRevisionDue.Enabled = !locked;
                cboRereviewRequired.Enabled = !locked && GetSelectedRevisionScope() != "Major";
                txtRereviewInstructions.ReadOnly = locked;

                btnDecide.Visible = true;
                btnDecide.Enabled = !locked && (GetSelectedDecisionCode() switch { "ReturnToEditor" => access.CanReturnToEditor,
                    "Accept" => access.CanAccept, "Reject" => access.CanReject, "RequestRevision" => access.CanRequestRevision, _ => false });
            }
            else
            {
                pnlDecisionInput.Visible = false;
                txtDecisionReadOnly.Visible = true;
                btnDecide.Visible = false;

                if (_snapshot?.Proposal?.Decision != null)
                {
                    txtDecisionReadOnly.Text = FormatDecisionReadOnly(_snapshot.Proposal.Decision, _snapshot.Proposal.DisagreementResolution, isEn);
                }
                else
                {
                    txtDecisionReadOnly.Text = isEn
                        ? "(No decision recorded yet)"
                        : "(Chưa có quyết định của Tổng biên tập)";
                }
            }

            btnSaveProposal.Visible = false;
            btnSubmitProposal.Visible = false;
        }
        else
        {
            pnlProposalInput.Visible = false;
            txtProposalReadOnly.Visible = false;
            pnlDecisionInput.Visible = false;
            txtDecisionReadOnly.Visible = false;
            btnSaveProposal.Visible = false;
            btnSubmitProposal.Visible = false;
            btnDecide.Visible = false;
        }

        UpdateFileButtons();
        UpdateDecisionFormVisibility();
        UpdateSummaryCounter();
        UpdateInternalReasonCounter();
        UpdateAuthorNoticeCounter();
        UpdateFooterHint();
        if (ViewingOldHistory)
        {
            btnSaveProposal.Enabled = btnSubmitProposal.Enabled = btnDecide.Enabled = false;
            lblFooterHint.Text = isEn ? "Viewing a historical version. Return to the current dossier to act." : "Đang xem lịch sử. Mở lại hồ sơ hiện tại để xử lý.";
        }
        bool proposalTab=tabControlMain.SelectedTab==tabProposal;
        if(!proposalTab&&tabControlMain.SelectedTab!=tabHistory&&string.IsNullOrWhiteSpace(access.BlockReason))
            lblFooterHint.Text = string.Empty;
        btnSaveProposal.Visible&=proposalTab;
        btnSubmitProposal.Visible&=proposalTab;
        btnDecide.Visible&=proposalTab;
        btnSaveProposal.Enabled&=btnSaveProposal.Visible&&!_isBusy&&_recovery==InitialReviewDecisionRecovery.None;
        btnSubmitProposal.Enabled&=btnSubmitProposal.Visible&&!_isBusy&&_recovery==InitialReviewDecisionRecovery.None;
        btnDecide.Enabled&=btnDecide.Visible&&!_isBusy&&_recovery==InitialReviewDecisionRecovery.None;
        btnCloseFooter.Enabled=!_isBusy;
        RenderParallelReviews();
        ArrangeParallelReviews();
        ArrangeResponsiveLayout();
    }

    private void UpdateNoticeBanner()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);

        if (_snapshot != null && !_snapshot.EvidenceCurrent && _snapshot.Stage == "Stale")
        {
            pnlNoticeBanner.Visible = true;
            pnlNoticeBanner.BackColor = System.Drawing.Color.White;
            lblNoticeBannerText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblNoticeBannerText.Text = isEn
                ? "Evidence has changed after submission. Editor-in-Chief views the sealed proposal and can only return it to the Editor."
                : "Hồ sơ đã đổi sau khi trình. Tổng biên tập đang xem bản đã gửi và chỉ có thể trả lại để Biên tập viên bổ sung.";
        }
        else if (_snapshot?.Evidence != null && _snapshot.Evidence.MissingItems.Count > 0)
        {
            pnlNoticeBanner.Visible = true;
            pnlNoticeBanner.BackColor = Color.FromArgb(254, 242, 242);
            lblNoticeBannerText.ForeColor = Color.FromArgb(185, 28, 28);
            lblNoticeBannerText.Text = string.Join(" · ", _snapshot.Evidence.MissingItems);
        }
        else if (!string.IsNullOrWhiteSpace(access.BlockReason) && !access.CanSaveProposal && !access.CanSubmit
                 && !access.CanReturnToEditor && !access.CanAccept && !access.CanReject && !access.CanRequestRevision)
        {
            pnlNoticeBanner.Visible = true;
            pnlNoticeBanner.BackColor = Color.FromArgb(241, 245, 249);
            lblNoticeBannerText.ForeColor = Color.FromArgb(71, 85, 105);
            lblNoticeBannerText.Text = access.BlockReason;
        }
        else
        {
            pnlNoticeBanner.Visible = false;
        }
    }

    private void UpdateFooterHint()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);
        if (!string.IsNullOrWhiteSpace(access.BlockReason))
        {
            lblFooterHint.Text = access.BlockReason;
        }
        else if (_snapshot?.WorkRole == "Editor" && _snapshot.Proposal?.State == "Returned" && _snapshot.Evidence.HasDisagreement)
        {
            // A supplemental review is proposed on a proposal waiting for the chief, so a returned one must be resubmitted first.
            lblFooterHint.Text = isEn
                ? "To request an additional reviewer: resubmit this proposal (Seek Editor-in-Chief guidance), then use 'Supplemental review'."
                : "Cần phản biện bổ sung: trình lại tờ trình (chọn 'Xin ý kiến chỉ đạo của Tổng biên tập'), sau đó bấm nút 'Phản biện bổ sung' để đề nghị mời chuyên gia thứ ba.";
        }
        else if (_snapshot?.WorkRole == "Editor")
        {
            lblFooterHint.Text = isEn
                ? "Save draft to keep progress. Submit sends proposal to Editor-in-Chief."
                : "Bấm Lưu nháp để giữ nội dung đang soạn. Bấm Gửi Tổng biên tập để trình duyệt.";
        }
        else if (_snapshot?.WorkRole == "EIC")
        {
            lblFooterHint.Text = isEn
                ? "Review proposal and evidence, then issue final decision or return to editor."
                : "Xem kỹ tờ trình và hồ sơ trước khi ban hành quyết định hoặc trả lại Biên tập viên.";
        }
        else
        {
            lblFooterHint.Text = string.Empty;
        }
    }

    #endregion

    #region Action Handlers

    private void BtnSaveProposal_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != InitialReviewDecisionRecovery.None || _snapshot == null) return;
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);
        if (!access.CanSaveProposal)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot save proposal draft." : "Không thể lưu nháp tờ trình."));
            return;
        }

        string rec = GetSelectedRecommendationCode();
        if (string.IsNullOrEmpty(rec))
        {
            SetError(LanguageService.CurrentLanguage == "en" ? "Please select an editor recommendation." : "Vui lòng chọn đề xuất của Biên tập viên.");
            return;
        }

        string summary = txtProposalSummary.Text?.Trim() ?? string.Empty;
        if (summary.Length < 10 || summary.Length > 4000)
        {
            SetFieldError(txtProposalSummary, LanguageService.CurrentLanguage == "en" ? "Summary must be between 10 and 4000 characters." : "Nội dung tổng hợp phải từ 10 đến 4000 ký tự.");
            return;
        }

        string disag = txtDisagreementSummary.Text?.Trim() ?? string.Empty;
        if (disag.Length > 4000)
        {
            SetFieldError(txtDisagreementSummary, LanguageService.CurrentLanguage == "en" ? "Disagreement explanation cannot exceed 4000 characters." : "Giải trình kiến nghị khác nhau không được vượt quá 4000 ký tự.");
            return;
        }

        SetError(null);
        SaveProposalRequested?.Invoke(this, EventArgs.Empty);
    }

    private void BtnSubmitProposal_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != InitialReviewDecisionRecovery.None || _snapshot == null) return;
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);
        if (!access.CanSubmit)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Cannot submit proposal at this stage." : "Không thể trình tờ trình ở trạng thái hiện tại."));
            return;
        }

        string rec = GetSelectedRecommendationCode();
        if (string.IsNullOrEmpty(rec))
        {
            SetError(LanguageService.CurrentLanguage == "en" ? "Please select an editor recommendation." : "Vui lòng chọn đề xuất của Biên tập viên.");
            return;
        }

        string summary = txtProposalSummary.Text?.Trim() ?? string.Empty;
        if (summary.Length < 10 || summary.Length > 4000)
        {
            SetFieldError(txtProposalSummary, LanguageService.CurrentLanguage == "en" ? "Summary must be between 10 and 4000 characters." : "Nội dung tổng hợp phải từ 10 đến 4000 ký tự.");
            return;
        }

        if (!chkManuscriptChecked.Checked || !chkReviewsCompared.Checked)
        {
            SetError(LanguageService.CurrentLanguage == "en"
                ? "Please verify that you have read the manuscript and compared all review evaluations."
                : "Vui lòng xác nhận đã đọc bản thảo và đối chiếu đầy đủ các phiếu phản biện trước khi trình.");
            return;
        }

        if (CurrentEvidence?.HasDisagreement == true)
        {
            string disag = txtDisagreementSummary.Text?.Trim() ?? string.Empty;
            if (disag.Length < 10 || disag.Length > 4000)
            {
                SetFieldError(txtDisagreementSummary, LanguageService.CurrentLanguage == "en"
                    ? "Please provide an explanation (10–4000 chars) for differing review recommendations."
                    : "Các chuyên gia có kiến nghị khác nhau. Vui lòng giải trình trước khi trình.");
                return;
            }
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = ProposalDraft;
        using var dialog = new FrmXacNhanToTrinhSauPhanBien(confirmedSnapshot, confirmedDraft, "Submit");
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            if (_snapshot == confirmedSnapshot && InitialReviewDecisionService.IsCurrent(confirmedSnapshot)
                && InitialReviewDecisionService.GetPermissions(confirmedSnapshot).CanSubmit && ProposalDraft == confirmedDraft
                && !_isBusy && _recovery == InitialReviewDecisionRecovery.None && !ViewingOldHistory)
            {
                SubmitRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void BtnDecide_Click(object? sender, EventArgs e)
    {
        if (_isBusy || _recovery != InitialReviewDecisionRecovery.None || _snapshot == null) return;
        var access = InitialReviewDecisionService.GetPermissions(_snapshot);

        string dec = GetSelectedDecisionCode();
        if (string.IsNullOrEmpty(dec))
        {
            SetError(LanguageService.CurrentLanguage == "en" ? "Please select an Editor-in-Chief decision." : "Vui lòng chọn quyết định của Tổng biên tập.");
            return;
        }

        bool allowed = dec switch
        {
            "ReturnToEditor" => access.CanReturnToEditor,
            "Accept" => access.CanAccept,
            "Reject" => access.CanReject,
            "RequestRevision" => access.CanRequestRevision,
            _ => false
        };

        if (!allowed)
        {
            SetError(access.BlockReason ?? (LanguageService.CurrentLanguage == "en" ? "Decision not permitted." : "Không được ban hành quyết định này."));
            return;
        }

        string reason = txtInternalReason.Text?.Trim() ?? string.Empty;
        if (reason.Length < 10 || reason.Length > 4000)
        {
            SetFieldError(txtInternalReason, LanguageService.CurrentLanguage == "en" ? "Internal grounds and directive must be between 10 and 4000 characters." : "Ý kiến nội bộ và chỉ đạo phải từ 10 đến 4000 ký tự.");
            return;
        }

        bool authorDecision = dec != "ReturnToEditor";
        if (authorDecision)
        {
            string notice = txtAuthorNotice.Text?.Trim() ?? string.Empty;
            if (notice.Length < 10 || notice.Length > 2000)
            {
                SetFieldError(txtAuthorNotice, LanguageService.CurrentLanguage == "en" ? "Notice to author must be between 10 and 2000 characters." : "Thông báo gửi tác giả phải từ 10 đến 2000 ký tự.");
                return;
            }

            if (CurrentEvidence?.HasDisagreement == true)
            {
                string resol = txtDisagreementResolution.Text?.Trim() ?? string.Empty;
                if (resol.Length < 10 || resol.Length > 4000)
                {
                    SetFieldError(txtDisagreementResolution, LanguageService.CurrentLanguage == "en"
                        ? "Please provide an explanation (10–4000 chars) for resolving differing review recommendations."
                        : "Các chuyên gia có kiến nghị khác nhau. Vui lòng nhập giải trình nội bộ về cách xử lý khác biệt.");
                    return;
                }
            }
        }

        if (dec == "RequestRevision")
        {
            string scope = GetSelectedRevisionScope();
            if (scope is not ("Minor" or "Major"))
            {
                SetError(LanguageService.CurrentLanguage == "en" ? "Please select revision scope." : "Vui lòng chọn phạm vi chỉnh sửa.");
                return;
            }

            if (dtpRevisionDue.Value.Date <= TimeZoneHelper.VietnamToday)
            {
                SetError(LanguageService.CurrentLanguage == "en" ? "Due date must be in the future." : "Hạn nộp bản sửa phải là ngày trong tương lai.");
                return;
            }

            bool rereview = GetSelectedRereviewRequired();
            if (scope == "Major" && !rereview)
            {
                SetError(LanguageService.CurrentLanguage == "en" ? "Major revision requires re-review." : "Chỉnh sửa lớn bắt buộc phải tổ chức tái phản biện.");
                return;
            }

            if (rereview)
            {
                string inst = txtRereviewInstructions.Text?.Trim() ?? string.Empty;
                if (inst.Length < 10 || inst.Length > 4000)
                {
                    SetFieldError(txtRereviewInstructions, LanguageService.CurrentLanguage == "en"
                        ? "Re-review internal directive must be between 10 and 4000 characters."
                        : "Chỉ đạo tái phản biện nội bộ phải từ 10 đến 4000 ký tự.");
                    return;
                }
            }
        }

        SetError(null);

        var confirmedSnapshot = _snapshot; var confirmedDraft = DecisionDraft;
        using var dialog = new FrmXacNhanToTrinhSauPhanBien(confirmedSnapshot, confirmedDraft, "Decide");
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var current = InitialReviewDecisionService.GetPermissions(_snapshot);
            bool permitted = dec switch { "ReturnToEditor" => current.CanReturnToEditor, "Accept" => current.CanAccept,
                "Reject" => current.CanReject, "RequestRevision" => current.CanRequestRevision, _ => false };
            if (_snapshot == confirmedSnapshot && InitialReviewDecisionService.IsCurrent(confirmedSnapshot)
                && permitted && DecisionDraft == confirmedDraft && !_isBusy && _recovery == InitialReviewDecisionRecovery.None && !ViewingOldHistory)
            {
                DecideRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    #endregion
}
