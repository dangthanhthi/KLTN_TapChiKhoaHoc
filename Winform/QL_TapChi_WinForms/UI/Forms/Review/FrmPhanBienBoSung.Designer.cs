using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanBienBoSung
{
    private QL_TapChi_WinForms.UI.Components.ArticleProgressControl articleProgress = null!;
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        articleProgress = new QL_TapChi_WinForms.UI.Components.ArticleProgressControl();
        articleProgress.Dock = DockStyle.Top;
        pnlHeader = new Panel();
        pnlHeaderTop = new TableLayoutPanel();
        pnlHeaderTop.BackColor = Color.White;
        pnlHeaderTop.ColumnCount = 2;
        pnlHeaderTop.RowCount = 1;
        pnlHeaderTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        pnlHeaderTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        pnlHeaderTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHeaderTop.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;

        flpBadges = new FlowLayoutPanel();
        flpBadges.BackColor = Color.White;
        flpBadges.FlowDirection = FlowDirection.LeftToRight;
        flpBadges.Margin = new Padding(0);
        lblArticleCode = new Label();
        lblRoundBadge = new Label();
        lblStageBadge = new Label();
        lblRoleNotice = new Label();
        flpHeaderButtons = new FlowLayoutPanel();
        flpHeaderButtons.BackColor = Color.White;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderButtons.Margin = new Padding(0);
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReload.Visible = false;
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblArticleTitle = new Label();

        pnlRecoveryBanner = new Panel();
        lblRecoveryNotice = new Label();
        btnRetry = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlOutcomeBanner = new Panel();
        lblOutcomeMessage = new Label();

        pnlErrorBanner = new Panel();
        lblErrorMessage = new Label();

        pnlNoticeBanner = new Panel();
        lblNoticeBannerText = new Label();

        tabControlMain = new TabControl();

        // Tab 1: Source Dossier & Reviews
        tabSource = new TabPage();
        tabSource.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlSourceScroll = new Panel();
        pnlSourceScroll.BackColor = Color.White;
        pnlSourceScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlReviewsSection = new Panel();
        pnlReviewsSection.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlReviewDetails = new Panel();
        pnlReviewDetails.BackColor = Color.White;
        pnlReviewDetails.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtConfidentialComments = new TextBox();
        lblConfidentialComments = new Label();
        txtAuthorComments = new TextBox();
        lblAuthorComments = new Label();
        dgvSourceReviews = new DataGridView();
        colRevReviewer = new DataGridViewTextBoxColumn();
        colRevDate = new DataGridViewTextBoxColumn();
        colRevRec = new DataGridViewTextBoxColumn();
        lblReviewsHeader = new Label();
        pnlProposalSummarySection = new Panel();
        pnlProposalSummarySection.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtProposalSummary = new TextBox();
        lblProposalSummaryHeader = new Label();
        pnlFilesSection = new Panel();
        pnlFilesSection.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        flpFileActions = new FlowLayoutPanel();
        flpFileActions.BackColor = Color.White;
        flpFileActions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        dgvFiles = new DataGridView();
        colFileName = new DataGridViewTextBoxColumn();
        colFileKind = new DataGridViewTextBoxColumn();
        colFileSize = new DataGridViewTextBoxColumn();
        lblFilesHeader = new Label();

        // Tab 2: Plan & Proposal
        tabPlan = new TabPage();
        tabPlan.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlPlanScroll = new Panel();
        pnlPlanScroll.BackColor = Color.White;
        pnlPlanScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlEicDecisionCard = new Panel();
        pnlEicDecisionCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtDecisionReason = new TextBox();
        txtDecisionReason.BorderStyle = BorderStyle.None;
        pnlDecisionReasonHeader = new Panel();
        pnlDecisionReasonHeader.BackColor = Color.White;
        pnlDecisionReasonHeader.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblDecisionReasonCounter = new Label();
        lblDecisionReason = new Label();
        lblEicCardTitle = new Label();

        pnlEditorInputCard = new Panel();
        pnlEditorInputCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlScope = new Panel();
        pnlScope.BackColor = Color.White;
        pnlScope.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtScope = new TextBox();
        txtScope.BorderStyle = BorderStyle.None;
        pnlScopeHeader = new Panel();
        pnlScopeHeader.BackColor = Color.White;
        pnlScopeHeader.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblScopeCounter = new Label();
        lblScopeHeader = new Label();
        pnlReason = new Panel();
        pnlReason.BackColor = Color.White;
        pnlReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReason = new TextBox();
        txtReason.BorderStyle = BorderStyle.None;
        pnlReasonHeader = new Panel();
        pnlReasonHeader.BackColor = Color.White;
        pnlReasonHeader.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReasonCounter = new Label();
        lblReasonHeader = new Label();
        tblDatesPicker = new TableLayoutPanel();
        tblDatesPicker.BackColor = Color.White;
        tblDatesPicker.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblResponseDue = new Label();
        dtpResponseDue = new DateTimePicker();
        lblCompletionDue = new Label();
        dtpCompletionDue = new DateTimePicker();
        pnlCandidatePicker = new Panel();
        pnlCandidatePicker.BackColor = Color.White;
        pnlCandidatePicker.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblCandidateInfo = new Label();
        cboCandidate = new ComboBox();
        txtSearchCandidate = new TextBox();
        txtSearchCandidate.BorderStyle = BorderStyle.None;
        pnlCandidateSearchSpacer = new Panel();
        lblCandidate = new Label();
        lblEditorCardTitle = new Label();

        pnlPlanReadOnlyCard = new Panel();
        pnlPlanReadOnlyCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtPlanReadOnly = new TextBox();
        lblPlanReadOnlyTitle = new Label();

        pnlStatusAssignmentCard = new Panel();
        pnlStatusAssignmentCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        flpAssignmentActions = new FlowLayoutPanel();
        flpAssignmentActions.Visible = false;
        flpAssignmentActions.BackColor = Color.White;
        flpAssignmentActions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnMonitor = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnMonitor.Dock = DockStyle.None;
        btnOpenSynthesis = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenSynthesis.Dock = DockStyle.None;

        _savedPlanDetails = new TableLayoutPanel();
        _savedPlanDetails.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        _assignmentMetadata = new TableLayoutPanel();
        _assignmentMetadata.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAssignmentDetails = new TextBox();
        lblStatusCardTitle = new Label();

        // Tab 3: History
        tabHistory = new TabPage();
        tabHistory.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlHistoryScroll = new Panel();
        pnlHistoryScroll.BackColor = Color.White;
        pnlHistoryScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlHistoryDetails = new Panel();
        pnlHistoryDetails.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtHistoryDetails = new TextBox();
        lblHistoryDetailsTitle = new Label();
        dgvHistory = new DataGridView();
        colHistPlan = new DataGridViewTextBoxColumn();
        colHistEditor = new DataGridViewTextBoxColumn();
        colHistProposedAt = new DataGridViewTextBoxColumn();
        colHistState = new DataGridViewTextBoxColumn();
        colHistEic = new DataGridViewTextBoxColumn();
        colHistApprovedAt = new DataGridViewTextBoxColumn();
        lblHistoryHeader = new Label();

        // Footer
        pnlFooter = new Panel();
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.AutoSize = true;
        lblFooterHint = new Label();
        lblFooterHint.Visible = false;
        flpFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        flpFooterActions.BackColor = Color.White;
        flpFooterActions.MinimumSize = new Size(0, 40);
        flpFooterActions.Padding = new Padding(0);
        btnCancel = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReturn = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnApprove = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnInvite = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnPropose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSourceReviews).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();

        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlNoticeBanner.SuspendLayout();
        tabControlMain.SuspendLayout();

        tabSource.SuspendLayout();
        pnlSourceScroll.SuspendLayout();
        pnlReviewsSection.SuspendLayout();
        pnlReviewDetails.SuspendLayout();
        pnlProposalSummarySection.SuspendLayout();
        pnlFilesSection.SuspendLayout();
        flpFileActions.SuspendLayout();

        tabPlan.SuspendLayout();
        pnlPlanScroll.SuspendLayout();
        pnlEicDecisionCard.SuspendLayout();
        pnlDecisionReasonHeader.SuspendLayout();
        pnlEditorInputCard.SuspendLayout();
        pnlScope.SuspendLayout();
        pnlScopeHeader.SuspendLayout();
        pnlReason.SuspendLayout();
        pnlReasonHeader.SuspendLayout();
        tblDatesPicker.SuspendLayout();
        pnlCandidatePicker.SuspendLayout();
        pnlPlanReadOnlyCard.SuspendLayout();
        pnlStatusAssignmentCard.SuspendLayout();
        flpAssignmentActions.SuspendLayout();

        tabHistory.SuspendLayout();
        pnlHistoryScroll.SuspendLayout();
        pnlHistoryDetails.SuspendLayout();

        pnlFooter.SuspendLayout();
        flpFooterActions.SuspendLayout();
        SuspendLayout();
        pnlSearchInput = new Panel();
        pnlSearchInput.Name = "txtSearchCandidateFrame";
        pnlSearchInput.Dock = DockStyle.Top;
        pnlSearchInput.BackColor = Color.White;
        pnlSearchInput.BorderStyle = BorderStyle.FixedSingle;
        pnlSearchInput.Height = 40;
        pnlSearchInput.Padding = new Padding(12, 7, 12, 7);

        pnlCandidateSearchSpacer.Name = "pnlCandidateSearchSpacer";
        pnlCandidateSearchSpacer.Dock = DockStyle.Top;
        pnlCandidateSearchSpacer.Height = 8;
        pnlCandidateSearchSpacer.BackColor = Color.White;

        pnlDecisionReasonInput = new Panel();
        pnlDecisionReasonInput.Name = "txtDecisionReasonFrame";
        pnlDecisionReasonInput.Dock = DockStyle.Top;
        pnlDecisionReasonInput.BackColor = Color.White;
        pnlDecisionReasonInput.BorderStyle = BorderStyle.FixedSingle;
        pnlDecisionReasonInput.Height = 112;
        pnlDecisionReasonInput.Padding = new Padding(12, 10, 12, 10);

        pnlScopeInput = new Panel();
        pnlScopeInput.Name = "txtScopeFrame";
        pnlScopeInput.Dock = DockStyle.Top;
        pnlScopeInput.BackColor = Color.White;
        pnlScopeInput.BorderStyle = BorderStyle.FixedSingle;
        pnlScopeInput.Height = 112;
        pnlScopeInput.Padding = new Padding(12, 10, 12, 10);

        pnlReasonInput = new Panel();
        pnlReasonInput.Name = "txtReasonFrame";
        pnlReasonInput.Dock = DockStyle.Top;
        pnlReasonInput.BackColor = Color.White;
        pnlReasonInput.BorderStyle = BorderStyle.FixedSingle;
        pnlReasonInput.Height = 112;
        pnlReasonInput.Padding = new Padding(12, 10, 12, 10);


        // pnlHeader
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 14, 20, 12);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(pnlHeaderTop);

        // pnlHeaderTop
        pnlHeaderTop.Dock = DockStyle.Top;
        pnlHeaderTop.AutoSize = true;
        pnlHeaderTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeaderTop.Margin = new Padding(0, 0, 0, 8);
        pnlHeaderTop.Controls.Add(flpHeaderButtons, 1, 0);
        pnlHeaderTop.Controls.Add(flpBadges, 0, 0);

        // flpBadges
        flpBadges.Dock = DockStyle.Fill;
        flpBadges.AutoSize = true;
        flpBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBadges.WrapContents = true;
        flpBadges.Controls.Add(lblArticleCode);
        flpBadges.Controls.Add(lblRoundBadge);
        flpBadges.Controls.Add(lblStageBadge);
        flpBadges.Controls.Add(lblRoleNotice);

        // lblArticleCode
        lblArticleCode.AutoSize = true;
        lblArticleCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblArticleCode.ForeColor = Color.White;
        lblArticleCode.BackColor = Color.FromArgb(15, 23, 42);
        lblArticleCode.Padding = new Padding(8, 4, 8, 4);
        lblArticleCode.Margin = new Padding(0, 0, 8, 4);
        lblArticleCode.Text = "—";
        lblArticleCode.UseMnemonic = false;


        // lblRoundBadge
        lblRoundBadge.AutoSize = true;
        lblRoundBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoundBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoundBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoundBadge.Padding = new Padding(8, 4, 8, 4);
        lblRoundBadge.Margin = new Padding(0, 0, 8, 4);
        lblRoundBadge.Text = "Phản biện bổ sung (Vòng 1)";
        lblRoundBadge.UseMnemonic = false;

        // lblStageBadge
        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Margin = new Padding(0, 0, 8, 4);
        lblStageBadge.Text = "—";
        lblStageBadge.UseMnemonic = false;

        // lblRoleNotice
        lblRoleNotice.AutoSize = true;
        lblRoleNotice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleNotice.ForeColor = Color.FromArgb(71, 85, 105);
        lblRoleNotice.BackColor = Color.FromArgb(248, 250, 252);
        lblRoleNotice.Padding = new Padding(8, 4, 8, 4);
        lblRoleNotice.Margin = new Padding(0, 0, 8, 4);
        lblRoleNotice.Text = "—";

        lblRoleNotice.Visible = false;

        lblRoleNotice.Visible = false;
        lblRoleNotice.UseMnemonic = false;

        // flpHeaderButtons
        flpHeaderButtons.Dock = DockStyle.Fill;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.WrapContents = true;

        flpHeaderButtons.Controls.Add(btnOpenSynthesis);
        flpHeaderButtons.Controls.Add(btnMonitor);
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnClose);

        // btnReload
        btnReload.Name = "btnReload";
        btnReload.Text = "Tải lại";
        btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.BackColor = Color.White;
        btnReload.ForeColor = Color.FromArgb(51, 65, 85);
        btnReload.Padding = new Padding(10, 4, 10, 4);
        btnReload.Margin = new Padding(0, 0, 6, 0);
        btnReload.Height = 40;
        btnReload.AutoSize = true;
        btnReload.Cursor = Cursors.Hand;

        // btnClose
        btnClose.Name = "btnClose";
        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Padding = new Padding(10, 4, 10, 4);
        btnClose.Margin = new Padding(0);
        btnClose.Height = 40;

        btnClose.Visible = false;
        btnClose.AutoSize = true;
        btnClose.Cursor = Cursors.Hand;

        // lblArticleTitle
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 4, 0, 0);
        lblArticleTitle.Text = "—";
        lblArticleTitle.UseMnemonic = false;

        // pnlRecoveryBanner
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = Color.White;
        pnlRecoveryBanner.Padding = new Padding(20, 10, 20, 10);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryNotice);

        // lblRecoveryNotice
        lblRecoveryNotice.Dock = DockStyle.Fill;
        lblRecoveryNotice.AutoSize = true;
        lblRecoveryNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblRecoveryNotice.ForeColor = Color.Black;
        lblRecoveryNotice.Text = "";

        // btnRetry
        btnRetry.Dock = DockStyle.Right;
        btnRetry.Text = "Thử lại";
        btnRetry.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.Padding = new Padding(12, 2, 12, 2);
        btnRetry.Height = 30;
        btnRetry.AutoSize = true;
        btnRetry.Cursor = Cursors.Hand;

        // pnlOutcomeBanner
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = Color.White;
        pnlOutcomeBanner.Padding = new Padding(20, 10, 20, 10);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        // lblOutcomeMessage
        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOutcomeMessage.ForeColor = Color.Black;
        lblOutcomeMessage.Text = "";

        // pnlErrorBanner
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.White;
        pnlErrorBanner.Padding = new Padding(20, 10, 20, 10);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        // lblErrorMessage
        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblErrorMessage.ForeColor = Color.Black;
        lblErrorMessage.Text = "";

        // pnlNoticeBanner
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.White;
        pnlNoticeBanner.Padding = new Padding(20, 8, 20, 8);
        pnlNoticeBanner.Visible = false;
        pnlNoticeBanner.Controls.Add(lblNoticeBannerText);

        // lblNoticeBannerText
        lblNoticeBannerText.Dock = DockStyle.Top;
        lblNoticeBannerText.AutoSize = true;
        lblNoticeBannerText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticeBannerText.ForeColor = Color.Black;
        lblNoticeBannerText.Text = "";

        // tabControlMain
        tabControlMain.Dock = DockStyle.Fill;
        tabControlMain.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        tabControlMain.Controls.Add(tabSource);
        tabControlMain.Controls.Add(tabPlan);
        tabControlMain.Padding = new Point(14, 8);

        // Tab 1: tabSource
        tabSource.Text = "Hồ sơ và phiếu nhận xét đối chiếu";
        tabSource.BackColor = Color.FromArgb(243, 248, 253);
        tabSource.Padding = new Padding(12);
        tabSource.Controls.Add(pnlSourceScroll);

        // pnlSourceScroll
        pnlSourceScroll.Dock = DockStyle.Fill;
        pnlSourceScroll.AutoScroll = true;
        pnlSourceScroll.Controls.Add(pnlReviewsSection);
        pnlSourceScroll.Controls.Add(pnlProposalSummarySection);
        pnlSourceScroll.Controls.Add(pnlFilesSection);

        // pnlFilesSection
        pnlFilesSection.Dock = DockStyle.Top;
        pnlFilesSection.AutoSize = true;
        pnlFilesSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFilesSection.BackColor = Color.White;
        pnlFilesSection.Padding = new Padding(14);
        pnlFilesSection.Margin = new Padding(0, 0, 0, 10);
        pnlFilesSection.Controls.Add(flpFileActions);
        pnlFilesSection.Controls.Add(dgvFiles);
        pnlFilesSection.Controls.Add(lblFilesHeader);

        lblFilesHeader.Dock = DockStyle.Top;
        lblFilesHeader.AutoSize = true;
        lblFilesHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFilesHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblFilesHeader.Padding = new Padding(0, 0, 0, 8);
        lblFilesHeader.Text = "Bản thảo và bản giải trình đã dùng để phản biện:";

        dgvFiles.Dock = DockStyle.Top;
        dgvFiles.Height = 100;
        dgvFiles.AllowUserToAddRows = false;
        dgvFiles.AllowUserToDeleteRows = false;
        dgvFiles.ReadOnly = true;
        dgvFiles.MultiSelect = false;
        dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFiles.BackgroundColor = Color.White;
        dgvFiles.BorderStyle = BorderStyle.FixedSingle;
        dgvFiles.Columns.AddRange(new DataGridViewColumn[] { colFileName, colFileKind, colFileSize });

        colFileName.Name = "colFileName";
        colFileName.HeaderText = "Tên file";
        colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileName.FillWeight = 50F;

        colFileKind.Name = "colFileKind";
        colFileKind.HeaderText = "Phân loại";
        colFileKind.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileKind.FillWeight = 30F;

        colFileSize.Name = "colFileSize";
        colFileSize.HeaderText = "Kích thước";
        colFileSize.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileSize.FillWeight = 20F;

        flpFileActions.Dock = DockStyle.Top;
        flpFileActions.AutoSize = true;
        flpFileActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFileActions.Padding = new Padding(0, 8, 0, 0);
        flpFileActions.Controls.Add(btnOpenFile);
        flpFileActions.Controls.Add(btnDownloadFile);

        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Text = "Mở file";
        btnOpenFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFile.BackColor = Color.White;
        btnOpenFile.ForeColor = Color.FromArgb(51, 65, 85);
        btnOpenFile.Padding = new Padding(10, 3, 10, 3);
        btnOpenFile.Margin = new Padding(0, 0, 6, 0);
        btnOpenFile.Height = 30;
        btnOpenFile.AutoSize = true;
        btnOpenFile.Cursor = Cursors.Hand;

        btnDownloadFile.Name = "btnDownloadFile";
        btnDownloadFile.Text = "Tải xuống";
        btnDownloadFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFile.BackColor = Color.White;
        btnDownloadFile.ForeColor = Color.FromArgb(51, 65, 85);
        btnDownloadFile.Padding = new Padding(10, 3, 10, 3);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Height = 30;
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Cursor = Cursors.Hand;

        // pnlProposalSummarySection
        pnlProposalSummarySection.Dock = DockStyle.Top;
        pnlProposalSummarySection.AutoSize = true;
        pnlProposalSummarySection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProposalSummarySection.BackColor = Color.White;
        pnlProposalSummarySection.Padding = new Padding(14);
        pnlProposalSummarySection.Margin = new Padding(0, 0, 0, 10);
        pnlProposalSummarySection.Controls.Add(txtProposalSummary);
        pnlProposalSummarySection.Controls.Add(lblProposalSummaryHeader);

        lblProposalSummaryHeader.Dock = DockStyle.Top;
        lblProposalSummaryHeader.AutoSize = true;
        lblProposalSummaryHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblProposalSummaryHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblProposalSummaryHeader.Padding = new Padding(0, 0, 0, 6);
        lblProposalSummaryHeader.Text = "Tờ trình đối chiếu:";

        txtProposalSummary.Dock = DockStyle.Top;
        txtProposalSummary.Height = 85;
        txtProposalSummary.Multiline = true;
        txtProposalSummary.ReadOnly = true;
        txtProposalSummary.ScrollBars = ScrollBars.Vertical;
        txtProposalSummary.BackColor = Color.White;
        txtProposalSummary.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtProposalSummary.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlReviewsSection
        pnlReviewsSection.Dock = DockStyle.Top;
        pnlReviewsSection.AutoSize = true;
        pnlReviewsSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewsSection.BackColor = Color.White;
        pnlReviewsSection.Padding = new Padding(14);
        pnlReviewsSection.Margin = new Padding(0, 0, 0, 10);
        pnlReviewsSection.Controls.Add(pnlReviewDetails);
        pnlReviewsSection.Controls.Add(dgvSourceReviews);
        pnlReviewsSection.Controls.Add(lblReviewsHeader);

        lblReviewsHeader.Dock = DockStyle.Top;
        lblReviewsHeader.AutoSize = true;
        lblReviewsHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblReviewsHeader.Padding = new Padding(0, 0, 0, 8);
        lblReviewsHeader.Text = "Phiếu nhận xét đã nộp ở vòng trước:";

        dgvSourceReviews.Dock = DockStyle.Top;
        dgvSourceReviews.Height = 110;
        dgvSourceReviews.AllowUserToAddRows = false;
        dgvSourceReviews.AllowUserToDeleteRows = false;
        dgvSourceReviews.ReadOnly = true;
        dgvSourceReviews.MultiSelect = false;
        dgvSourceReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSourceReviews.BackgroundColor = Color.White;
        dgvSourceReviews.BorderStyle = BorderStyle.FixedSingle;
        dgvSourceReviews.Columns.AddRange(new DataGridViewColumn[] { colRevReviewer, colRevDate, colRevRec });

        colRevReviewer.Name = "colRevReviewer";
        colRevReviewer.HeaderText = "Chuyên gia";
        colRevReviewer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevReviewer.FillWeight = 40F;

        colRevDate.Name = "colRevDate";
        colRevDate.HeaderText = "Ngày đánh giá";
        colRevDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevDate.FillWeight = 30F;

        colRevRec.Name = "colRevRec";
        colRevRec.HeaderText = "Kiến nghị";
        colRevRec.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevRec.FillWeight = 30F;

        // pnlReviewDetails
        pnlReviewDetails.Dock = DockStyle.Top;
        pnlReviewDetails.AutoSize = true;
        pnlReviewDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewDetails.Padding = new Padding(0, 10, 0, 0);
        pnlReviewDetails.Controls.Add(txtConfidentialComments);
        pnlReviewDetails.Controls.Add(lblConfidentialComments);
        pnlReviewDetails.Controls.Add(txtAuthorComments);
        pnlReviewDetails.Controls.Add(lblAuthorComments);

        lblAuthorComments.Dock = DockStyle.Top;
        lblAuthorComments.AutoSize = true;
        lblAuthorComments.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuthorComments.ForeColor = Color.FromArgb(51, 65, 85);
        lblAuthorComments.Padding = new Padding(0, 0, 0, 4);
        lblAuthorComments.Text = "Nhận xét gửi tác giả:";

        txtAuthorComments.Dock = DockStyle.Top;
        txtAuthorComments.Height = 70;
        txtAuthorComments.Multiline = true;
        txtAuthorComments.ReadOnly = true;
        txtAuthorComments.ScrollBars = ScrollBars.Vertical;
        txtAuthorComments.BackColor = Color.White;
        txtAuthorComments.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAuthorComments.ForeColor = Color.FromArgb(15, 23, 42);

        lblConfidentialComments.Dock = DockStyle.Top;
        lblConfidentialComments.AutoSize = true;
        lblConfidentialComments.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblConfidentialComments.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblConfidentialComments.Padding = new Padding(0, 8, 0, 4);
        lblConfidentialComments.Text = "Nhận xét riêng gửi Ban biên tập:";

        txtConfidentialComments.Dock = DockStyle.Top;
        txtConfidentialComments.Height = 70;
        txtConfidentialComments.Multiline = true;
        txtConfidentialComments.ReadOnly = true;
        txtConfidentialComments.ScrollBars = ScrollBars.Vertical;
        txtConfidentialComments.BackColor = Color.White;
        txtConfidentialComments.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtConfidentialComments.ForeColor = Color.FromArgb(15, 23, 42);

        // Tab 2: tabPlan
        tabPlan.Text = "Kế hoạch bổ sung";
        tabPlan.BackColor = Color.FromArgb(243, 248, 253);
        tabPlan.Padding = new Padding(12);
        tabPlan.Controls.Add(pnlPlanScroll);

        // pnlPlanScroll
        pnlPlanScroll.Dock = DockStyle.Fill;
        pnlPlanScroll.AutoScroll = true;
        pnlPlanScroll.Controls.Add(pnlEicDecisionCard);
        pnlPlanScroll.Controls.Add(pnlEditorInputCard);
        pnlPlanScroll.Controls.Add(pnlPlanReadOnlyCard);
        pnlPlanScroll.Controls.Add(pnlStatusAssignmentCard);

        // pnlStatusAssignmentCard
        pnlStatusAssignmentCard.Dock = DockStyle.Top;
        pnlStatusAssignmentCard.AutoSize = true;
        pnlStatusAssignmentCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlStatusAssignmentCard.BackColor = Color.White;
        pnlStatusAssignmentCard.Padding = new Padding(14);
        pnlStatusAssignmentCard.Margin = new Padding(0, 0, 0, 10);
        pnlStatusAssignmentCard.Controls.Add(flpAssignmentActions);
        pnlStatusAssignmentCard.Controls.Add(_assignmentMetadata);
        pnlStatusAssignmentCard.Controls.Add(_assignmentMetadata);
        pnlStatusAssignmentCard.Controls.Add(txtAssignmentDetails);
        pnlStatusAssignmentCard.Controls.Add(lblStatusCardTitle);

        lblStatusCardTitle.Dock = DockStyle.Top;
        lblStatusCardTitle.AutoSize = true;
        lblStatusCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStatusCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblStatusCardTitle.Padding = new Padding(0, 0, 0, 6);
        lblStatusCardTitle.Text = "Tiến độ nhiệm vụ & Trạng thái kế hoạch:";

        txtAssignmentDetails.Dock = DockStyle.Top;
        txtAssignmentDetails.Height = 85;
        txtAssignmentDetails.Multiline = true;
        txtAssignmentDetails.ReadOnly = true;
        txtAssignmentDetails.ScrollBars = ScrollBars.Vertical;

        txtAssignmentDetails.Visible = false;

        txtAssignmentDetails.Visible = false;
        txtAssignmentDetails.BackColor = Color.White;
        txtAssignmentDetails.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAssignmentDetails.ForeColor = Color.FromArgb(15, 23, 42);

        flpAssignmentActions.Dock = DockStyle.Top;
        flpAssignmentActions.AutoSize = true;
        flpAssignmentActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpAssignmentActions.Padding = new Padding(0, 8, 0, 0);
                
        btnMonitor.Name = "btnMonitor";
        btnMonitor.Text = "Theo dõi tiến độ phản biện";
        btnMonitor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnMonitor.FlatStyle = FlatStyle.Flat;
        btnMonitor.FlatAppearance.BorderSize = 0;
        btnMonitor.BackColor = Color.FromArgb(224, 242, 254);
        btnMonitor.ForeColor = Color.FromArgb(3, 105, 161);
        btnMonitor.Padding = new Padding(12, 3, 12, 3);
        btnMonitor.Margin = new Padding(0, 0, 8, 0);
        btnMonitor.Height = 40;
        btnMonitor.AutoSize = true;
        btnMonitor.Cursor = Cursors.Hand;
        btnMonitor.Visible = false;

        btnOpenSynthesis.Name = "btnOpenSynthesis";
        btnOpenSynthesis.Text = "Mở hồ sơ tổng hợp";
        btnOpenSynthesis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenSynthesis.FlatStyle = FlatStyle.Flat;
        btnOpenSynthesis.FlatAppearance.BorderSize = 0;
        btnOpenSynthesis.BackColor = System.Drawing.Color.White;
        btnOpenSynthesis.ForeColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnOpenSynthesis.Padding = new Padding(12, 3, 12, 3);
        btnOpenSynthesis.Margin = new Padding(0);
        btnOpenSynthesis.Height = 40;
        btnOpenSynthesis.AutoSize = true;
        btnOpenSynthesis.Cursor = Cursors.Hand;
        btnOpenSynthesis.Visible = false;

        // pnlPlanReadOnlyCard
        pnlPlanReadOnlyCard.Dock = DockStyle.Top;
        pnlPlanReadOnlyCard.AutoSize = true;
        pnlPlanReadOnlyCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPlanReadOnlyCard.BackColor = Color.White;
        pnlPlanReadOnlyCard.Padding = new Padding(14);
        pnlPlanReadOnlyCard.Margin = new Padding(0, 0, 0, 10);
        pnlPlanReadOnlyCard.Controls.Add(_savedPlanDetails);
        pnlPlanReadOnlyCard.Controls.Add(_savedPlanDetails);
        pnlPlanReadOnlyCard.Controls.Add(txtPlanReadOnly);
        pnlPlanReadOnlyCard.Controls.Add(lblPlanReadOnlyTitle);

        lblPlanReadOnlyTitle.Dock = DockStyle.Top;
        lblPlanReadOnlyTitle.AutoSize = true;
        lblPlanReadOnlyTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPlanReadOnlyTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblPlanReadOnlyTitle.Padding = new Padding(0, 0, 0, 6);
        lblPlanReadOnlyTitle.Text = "Nội dung kế hoạch bổ sung đã lưu:";

                _savedPlanDetails.Name = "savedPlanDetails";
        _savedPlanDetails.Dock = DockStyle.Top;
        _savedPlanDetails.AutoSize = true;
        _savedPlanDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _savedPlanDetails.ColumnCount = 1;
        _savedPlanDetails.BackColor = Color.White;

        _assignmentMetadata.Name = "assignmentMetadata";
        _assignmentMetadata.Dock = DockStyle.Top;
        _assignmentMetadata.AutoSize = true;
        _assignmentMetadata.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _assignmentMetadata.ColumnCount = 2;
        _assignmentMetadata.BackColor = Color.White;
        txtPlanReadOnly.Dock = DockStyle.Top;
        txtPlanReadOnly.Height = 110;
        txtPlanReadOnly.Multiline = true;
        txtPlanReadOnly.ReadOnly = true;
        txtPlanReadOnly.ScrollBars = ScrollBars.Vertical;

        txtPlanReadOnly.Visible = false;

        txtPlanReadOnly.Visible = false;
        txtPlanReadOnly.BackColor = Color.White;
        txtPlanReadOnly.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtPlanReadOnly.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlEditorInputCard
        pnlEditorInputCard.Dock = DockStyle.Top;
        pnlEditorInputCard.AutoSize = true;
        pnlEditorInputCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEditorInputCard.BackColor = Color.White;
        pnlEditorInputCard.Padding = new Padding(14);
        pnlEditorInputCard.Margin = new Padding(0, 0, 0, 10);
        pnlEditorInputCard.Controls.Add(pnlScope);
        pnlEditorInputCard.Controls.Add(pnlReason);
        pnlEditorInputCard.Controls.Add(tblDatesPicker);
        pnlEditorInputCard.Controls.Add(pnlCandidatePicker);
        pnlEditorInputCard.Controls.Add(lblEditorCardTitle);

        lblEditorCardTitle.Dock = DockStyle.Top;
        lblEditorCardTitle.AutoSize = true;
        lblEditorCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEditorCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblEditorCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblEditorCardTitle.Text = "Đề nghị phản biện bổ sung:";

        // pnlCandidatePicker
        pnlCandidatePicker.Dock = DockStyle.Top;
        pnlCandidatePicker.AutoSize = true;
        pnlCandidatePicker.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCandidatePicker.Padding = new Padding(0, 0, 0, 8);
        pnlCandidatePicker.Controls.Add(lblCandidateInfo);
        pnlCandidatePicker.Controls.Add(cboCandidate);
        pnlCandidatePicker.Controls.Add(pnlCandidateSearchSpacer);
        pnlCandidatePicker.Controls.Add(pnlSearchInput);
        pnlSearchInput.Controls.Add(txtSearchCandidate);
        pnlCandidatePicker.Controls.Add(lblCandidate);

        lblCandidate.Dock = DockStyle.Top;
        lblCandidate.AutoSize = true;
        lblCandidate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCandidate.ForeColor = Color.FromArgb(51, 65, 85);
        lblCandidate.Padding = new Padding(0, 0, 0, 4);
        lblCandidate.Text = "Chọn một chuyên gia phản biện bổ sung:";

        txtSearchCandidate.Dock = DockStyle.Top;
        txtSearchCandidate.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtSearchCandidate.Height = 28;
        txtSearchCandidate.Margin = new Padding(0, 0, 0, 4);
        txtSearchCandidate.PlaceholderText = "Tìm nhanh chuyên gia theo tên, đơn vị, chuyên ngành...";

        cboCandidate.Dock = DockStyle.Top;
        cboCandidate.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCandidate.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboCandidate.Height = 28;
        cboCandidate.IntegralHeight = false;
        cboCandidate.MaxDropDownItems = 8;
        cboCandidate.DropDownHeight = 240;

        lblCandidateInfo.Dock = DockStyle.Top;
        lblCandidateInfo.AutoSize = true;
        lblCandidateInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblCandidateInfo.ForeColor = Color.FromArgb(100, 116, 139);
        lblCandidateInfo.Padding = new Padding(2, 4, 0, 2);
        lblCandidateInfo.Text = "—";
        lblCandidateInfo.UseMnemonic = false;

        // tblDatesPicker
        tblDatesPicker.Dock = DockStyle.Top;
        tblDatesPicker.AutoSize = true;
        tblDatesPicker.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDatesPicker.ColumnCount = 2;
        tblDatesPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblDatesPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblDatesPicker.RowCount = 2;
        tblDatesPicker.RowStyles.Add(new RowStyle());
        tblDatesPicker.RowStyles.Add(new RowStyle());
        tblDatesPicker.Controls.Add(lblResponseDue, 0, 0);
        tblDatesPicker.Controls.Add(dtpResponseDue, 0, 1);
        tblDatesPicker.Controls.Add(lblCompletionDue, 1, 0);
        tblDatesPicker.Controls.Add(dtpCompletionDue, 1, 1);
        tblDatesPicker.Margin = new Padding(0, 0, 0, 8);

        lblResponseDue.Dock = DockStyle.Top;
        lblResponseDue.AutoSize = true;
        lblResponseDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseDue.ForeColor = Color.FromArgb(51, 65, 85);
        lblResponseDue.Padding = new Padding(0, 0, 6, 4);
        lblResponseDue.Text = "Hạn trả lời:";

        dtpResponseDue.Dock = DockStyle.Top;
        dtpResponseDue.Format = DateTimePickerFormat.Custom;
        dtpResponseDue.CustomFormat = "dd/MM/yyyy";
        dtpResponseDue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        dtpResponseDue.Margin = new Padding(0, 0, 8, 4);

        lblCompletionDue.Dock = DockStyle.Top;
        lblCompletionDue.AutoSize = true;
        lblCompletionDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCompletionDue.ForeColor = Color.FromArgb(51, 65, 85);
        lblCompletionDue.Padding = new Padding(6, 0, 0, 4);
        lblCompletionDue.Text = "Hạn nộp phiếu phản biện:";

        dtpCompletionDue.Dock = DockStyle.Top;
        dtpCompletionDue.Format = DateTimePickerFormat.Custom;
        dtpCompletionDue.CustomFormat = "dd/MM/yyyy";
        dtpCompletionDue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        dtpCompletionDue.Margin = new Padding(6, 0, 0, 4);

        // pnlReason
        pnlReason.Dock = DockStyle.Top;
        pnlReason.AutoSize = true;
        pnlReason.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReason.Margin = new Padding(0, 4, 0, 6);

        pnlReason.Controls.Add(pnlReasonInput);
        pnlReasonInput.Controls.Add(txtReason);
        pnlReason.Controls.Add(pnlReasonHeader);

        pnlReasonHeader.Dock = DockStyle.Top;
        pnlReasonHeader.AutoSize = true;
        pnlReasonHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReasonHeader.Controls.Add(lblReasonCounter);
        pnlReasonHeader.Controls.Add(lblReasonHeader);

        lblReasonHeader.Dock = DockStyle.Left;
        lblReasonHeader.AutoSize = true;
        lblReasonHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReasonHeader.ForeColor = Color.FromArgb(51, 65, 85);
        lblReasonHeader.Text = "Lý do đề nghị (10–2000 ký tự):";

        lblReasonCounter.Dock = DockStyle.Right;
        lblReasonCounter.AutoSize = true;
        lblReasonCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReasonCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblReasonCounter.Text = "0 / 2000";
        lblReasonCounter.Visible = false;

        txtReason.Dock = DockStyle.Fill;
        txtReason.Height = 65;
        txtReason.Multiline = true;
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.BackColor = Color.White;
        txtReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReason.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlScope
        pnlScope.Dock = DockStyle.Top;
        pnlScope.AutoSize = true;
        pnlScope.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlScope.Margin = new Padding(0, 4, 0, 6);

        pnlScope.Controls.Add(pnlScopeInput);
        pnlScopeInput.Controls.Add(txtScope);
        pnlScope.Controls.Add(pnlScopeHeader);

        pnlScopeHeader.Dock = DockStyle.Top;
        pnlScopeHeader.AutoSize = true;
        pnlScopeHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlScopeHeader.Controls.Add(lblScopeCounter);
        pnlScopeHeader.Controls.Add(lblScopeHeader);

        lblScopeHeader.Dock = DockStyle.Left;
        lblScopeHeader.AutoSize = true;
        lblScopeHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblScopeHeader.ForeColor = Color.FromArgb(51, 65, 85);
        lblScopeHeader.Text = "Nội dung yêu cầu phản biện (10–4000 ký tự):";

        lblScopeCounter.Dock = DockStyle.Right;
        lblScopeCounter.AutoSize = true;
        lblScopeCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblScopeCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblScopeCounter.Text = "0 / 4000";
        lblScopeCounter.Visible = false;

        txtScope.Dock = DockStyle.Fill;
        txtScope.Height = 70;
        txtScope.Multiline = true;
        txtScope.ScrollBars = ScrollBars.Vertical;
        txtScope.BackColor = Color.White;
        txtScope.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtScope.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlEicDecisionCard
        pnlEicDecisionCard.Dock = DockStyle.Top;
        pnlEicDecisionCard.AutoSize = true;
        pnlEicDecisionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEicDecisionCard.BackColor = Color.White;
        pnlEicDecisionCard.Padding = new Padding(14);
        pnlEicDecisionCard.Margin = new Padding(0, 0, 0, 10);

        pnlEicDecisionCard.Controls.Add(pnlDecisionReasonInput);
        pnlDecisionReasonInput.Controls.Add(txtDecisionReason);
        pnlEicDecisionCard.Controls.Add(pnlDecisionReasonHeader);
        pnlEicDecisionCard.Controls.Add(lblEicCardTitle);

        lblEicCardTitle.Dock = DockStyle.Top;
        lblEicCardTitle.AutoSize = true;
        lblEicCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEicCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblEicCardTitle.Padding = new Padding(0, 0, 0, 6);
        lblEicCardTitle.Text = "Xử lý của Tổng biên tập:";

        pnlDecisionReasonHeader.Dock = DockStyle.Top;
        pnlDecisionReasonHeader.AutoSize = true;
        pnlDecisionReasonHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDecisionReasonHeader.Controls.Add(lblDecisionReasonCounter);
        pnlDecisionReasonHeader.Controls.Add(lblDecisionReason);

        lblDecisionReason.Dock = DockStyle.Left;
        lblDecisionReason.AutoSize = true;
        lblDecisionReason.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDecisionReason.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblDecisionReason.Text = "Ý kiến xử lý của Tổng biên tập:";

        lblDecisionReasonCounter.Dock = DockStyle.Right;
        lblDecisionReasonCounter.AutoSize = true;
        lblDecisionReasonCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblDecisionReasonCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblDecisionReasonCounter.Text = "0 / 4000";
        lblDecisionReasonCounter.Visible = false;

        txtDecisionReason.Dock = DockStyle.Fill;
        txtDecisionReason.Height = 70;
        txtDecisionReason.Multiline = true;
        txtDecisionReason.ScrollBars = ScrollBars.Vertical;
        txtDecisionReason.BackColor = Color.White;
        txtDecisionReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtDecisionReason.ForeColor = Color.FromArgb(15, 23, 42);

        // Tab 3: tabHistory
        tabHistory.Text = "Lịch sử";
        tabHistory.BackColor = Color.FromArgb(243, 248, 253);
        tabHistory.Padding = new Padding(12);
        tabHistory.Controls.Add(pnlHistoryScroll);

        // pnlHistoryScroll
        pnlHistoryScroll.Dock = DockStyle.Fill;
        pnlHistoryScroll.AutoScroll = true;
        pnlHistoryScroll.Controls.Add(pnlHistoryDetails);
        pnlHistoryScroll.Controls.Add(dgvHistory);
        pnlHistoryScroll.Controls.Add(lblHistoryHeader);

        lblHistoryHeader.Dock = DockStyle.Top;
        lblHistoryHeader.AutoSize = true;
        lblHistoryHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistoryHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistoryHeader.Padding = new Padding(0, 0, 0, 8);
        lblHistoryHeader.Text = "Lịch sử các lần đề xuất & xử lý phản biện bổ sung:";

        dgvHistory.Dock = DockStyle.Top;
        dgvHistory.Height = 120;
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.ReadOnly = true;
        dgvHistory.MultiSelect = false;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.BackgroundColor = Color.White;
        dgvHistory.BorderStyle = BorderStyle.FixedSingle;
        dgvHistory.Columns.AddRange(new DataGridViewColumn[] {
            colHistPlan, colHistEditor, colHistProposedAt, colHistState, colHistEic, colHistApprovedAt
        });

        colHistPlan.Name = "colHistPlan";
        colHistPlan.HeaderText = "Lần đề xuất";
        colHistPlan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistPlan.FillWeight = 18F;

        colHistEditor.Name = "colHistEditor";
        colHistEditor.HeaderText = "Biên tập viên đề xuất";
        colHistEditor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistEditor.FillWeight = 20F;

        colHistProposedAt.Name = "colHistProposedAt";
        colHistProposedAt.HeaderText = "Ngày đề xuất";
        colHistProposedAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistProposedAt.FillWeight = 20F;

        colHistState.Name = "colHistState";
        colHistState.HeaderText = "Trạng thái";
        colHistState.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistState.FillWeight = 16F;

        colHistEic.Name = "colHistEic";
        colHistEic.HeaderText = "Tổng biên tập xử lý";
        colHistEic.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistEic.FillWeight = 16F;

        colHistApprovedAt.Name = "colHistApprovedAt";
        colHistApprovedAt.HeaderText = "Ngày xử lý";
        colHistApprovedAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistApprovedAt.FillWeight = 20F;

        // pnlHistoryDetails
        pnlHistoryDetails.Dock = DockStyle.Top;
        pnlHistoryDetails.AutoSize = true;
        pnlHistoryDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHistoryDetails.BackColor = Color.White;
        pnlHistoryDetails.Padding = new Padding(14);
        pnlHistoryDetails.Margin = new Padding(0, 10, 0, 10);
        pnlHistoryDetails.Controls.Add(txtHistoryDetails);
        pnlHistoryDetails.Controls.Add(lblHistoryDetailsTitle);

        lblHistoryDetailsTitle.Dock = DockStyle.Top;
        lblHistoryDetailsTitle.AutoSize = true;
        lblHistoryDetailsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistoryDetailsTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistoryDetailsTitle.Padding = new Padding(0, 0, 0, 6);
        lblHistoryDetailsTitle.Text = "Chi tiết lần đề xuất được chọn:";

        txtHistoryDetails.Dock = DockStyle.Top;
        txtHistoryDetails.Height = 120;
        txtHistoryDetails.Multiline = true;
        txtHistoryDetails.ReadOnly = true;
        txtHistoryDetails.ScrollBars = ScrollBars.Vertical;
        txtHistoryDetails.BackColor = Color.White;
        txtHistoryDetails.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtHistoryDetails.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 58;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(20, 10, 20, 10);
        pnlFooter.Controls.Add(lblFooterHint);
        pnlFooter.Controls.Add(flpFooterActions);

        // lblFooterHint
        lblFooterHint.Dock = DockStyle.Left;
        lblFooterHint.AutoSize = true;
        lblFooterHint.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterHint.Padding = new Padding(0, 8, 0, 0);
        lblFooterHint.Text = "—";
        lblFooterHint.UseMnemonic = false;

        // flpFooterActions
        flpFooterActions.Dock = DockStyle.Top;
        flpFooterActions.AutoSize = true;
        flpFooterActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterActions.WrapContents = true;
        flpFooterActions.FlowDirection = FlowDirection.LeftToRight;
        flpFooterActions.Controls.Add(btnCancel);
        flpFooterActions.Controls.Add(btnReturn);
        flpFooterActions.Controls.Add(btnApprove);
        flpFooterActions.Controls.Add(btnInvite);
        flpFooterActions.Controls.Add(btnPropose);
        flpFooterActions.Controls.Add(btnCloseFooter);

        // btnCancel
        btnCancel.Name = "btnCancel";
        btnCancel.Text = "Hủy yêu cầu";
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.BackColor = Color.FromArgb(220, 38, 38);
        btnCancel.ForeColor = Color.White;
        btnCancel.Padding = new Padding(14, 4, 14, 4);
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Height = 38;
        btnCancel.AutoSize = true;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.Visible = false;

        // btnReturn
        btnReturn.Name = "btnReturn";
        btnReturn.Text = "Trả Biên tập viên";
        btnReturn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReturn.FlatStyle = FlatStyle.Flat;
        btnReturn.FlatAppearance.BorderSize = 0;
        btnReturn.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnReturn.ForeColor = Color.White;
        btnReturn.Padding = new Padding(14, 4, 14, 4);
        btnReturn.Margin = new Padding(0, 0, 8, 0);
        btnReturn.Height = 38;
        btnReturn.AutoSize = true;
        btnReturn.Cursor = Cursors.Hand;
        btnReturn.Visible = false;

        // btnApprove
        btnApprove.Name = "btnApprove";
        btnApprove.Text = "Duyệt yêu cầu";
        btnApprove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.FlatAppearance.BorderSize = 0;
        btnApprove.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnApprove.ForeColor = Color.White;
        btnApprove.Padding = new Padding(14, 4, 14, 4);
        btnApprove.Margin = new Padding(0, 0, 8, 0);
        btnApprove.Height = 38;
        btnApprove.AutoSize = true;
        btnApprove.Cursor = Cursors.Hand;
        btnApprove.Visible = false;

        // btnInvite
        btnInvite.Name = "btnInvite";
        btnInvite.Text = "Gửi lời mời";
        btnInvite.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnInvite.FlatStyle = FlatStyle.Flat;
        btnInvite.FlatAppearance.BorderSize = 0;
        btnInvite.BackColor = Color.FromArgb(29, 161, 242);
        btnInvite.ForeColor = Color.White;
        btnInvite.Padding = new Padding(14, 4, 14, 4);
        btnInvite.Margin = new Padding(0, 0, 8, 0);
        btnInvite.Height = 38;
        btnInvite.AutoSize = true;
        btnInvite.Cursor = Cursors.Hand;
        btnInvite.Visible = false;

        // btnPropose
        btnPropose.Name = "btnPropose";
        btnPropose.Text = "Trình duyệt bổ sung";
        btnPropose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPropose.FlatStyle = FlatStyle.Flat;
        btnPropose.FlatAppearance.BorderSize = 0;
        btnPropose.BackColor = Color.FromArgb(29, 161, 242);
        btnPropose.ForeColor = Color.White;
        btnPropose.Padding = new Padding(14, 4, 14, 4);
        btnPropose.Margin = new Padding(0, 0, 8, 0);
        btnPropose.Height = 38;
        btnPropose.AutoSize = true;
        btnPropose.Cursor = Cursors.Hand;
        btnPropose.Visible = false;

        // btnCloseFooter
        btnCloseFooter.Name = "btnCloseFooter";
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCloseFooter.BackColor = Color.White;
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.Padding = new Padding(14, 4, 14, 4);
        btnCloseFooter.Margin = new Padding(0);
        btnCloseFooter.Height = 38;
        btnCloseFooter.AutoSize = true;
        btnCloseFooter.Cursor = Cursors.Hand;

        // Form setup
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1060, 760);
        MinimumSize = new Size(940, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phản biện bổ sung - Tạp chí Khoa học và Công nghệ HUIT";

        Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        Controls.Add(tabControlMain);
        Controls.Add(pnlNoticeBanner);
        Controls.Add(pnlErrorBanner);
        Controls.Add(pnlOutcomeBanner);
        Controls.Add(pnlRecoveryBanner);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);

        ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvSourceReviews).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlHeaderTop.ResumeLayout(false);
        pnlHeaderTop.PerformLayout();
        flpBadges.ResumeLayout(false);
        flpBadges.PerformLayout();
        flpHeaderButtons.ResumeLayout(false);
        flpHeaderButtons.PerformLayout();
        pnlRecoveryBanner.ResumeLayout(false);
        pnlRecoveryBanner.PerformLayout();
        pnlOutcomeBanner.ResumeLayout(false);
        pnlOutcomeBanner.PerformLayout();
        pnlErrorBanner.ResumeLayout(false);
        pnlErrorBanner.PerformLayout();
        pnlNoticeBanner.ResumeLayout(false);
        pnlNoticeBanner.PerformLayout();
        tabControlMain.ResumeLayout(false);

        tabSource.ResumeLayout(false);
        pnlSourceScroll.ResumeLayout(false);
        pnlSourceScroll.PerformLayout();
        pnlReviewsSection.ResumeLayout(false);
        pnlReviewsSection.PerformLayout();
        pnlReviewDetails.ResumeLayout(false);
        pnlReviewDetails.PerformLayout();
        pnlProposalSummarySection.ResumeLayout(false);
        pnlProposalSummarySection.PerformLayout();
        pnlFilesSection.ResumeLayout(false);
        pnlFilesSection.PerformLayout();
        flpFileActions.ResumeLayout(false);
        flpFileActions.PerformLayout();

        tabPlan.ResumeLayout(false);
        pnlPlanScroll.ResumeLayout(false);
        pnlPlanScroll.PerformLayout();
        pnlEicDecisionCard.ResumeLayout(false);
        pnlEicDecisionCard.PerformLayout();
        pnlDecisionReasonHeader.ResumeLayout(false);
        pnlDecisionReasonHeader.PerformLayout();
        pnlEditorInputCard.ResumeLayout(false);
        pnlEditorInputCard.PerformLayout();
        pnlScope.ResumeLayout(false);
        pnlScope.PerformLayout();
        pnlScopeHeader.ResumeLayout(false);
        pnlScopeHeader.PerformLayout();
        pnlReason.ResumeLayout(false);
        pnlReason.PerformLayout();
        pnlReasonHeader.ResumeLayout(false);
        pnlReasonHeader.PerformLayout();
        tblDatesPicker.ResumeLayout(false);
        tblDatesPicker.PerformLayout();
        pnlCandidatePicker.ResumeLayout(false);
        pnlCandidatePicker.PerformLayout();
        pnlPlanReadOnlyCard.ResumeLayout(false);
        pnlPlanReadOnlyCard.PerformLayout();
        pnlStatusAssignmentCard.ResumeLayout(false);
        pnlStatusAssignmentCard.PerformLayout();
        flpAssignmentActions.ResumeLayout(false);
        flpAssignmentActions.PerformLayout();

        tabHistory.ResumeLayout(false);
        pnlHistoryScroll.ResumeLayout(false);
        pnlHistoryScroll.PerformLayout();
        pnlHistoryDetails.ResumeLayout(false);
        pnlHistoryDetails.PerformLayout();

        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterActions.ResumeLayout(false);
        flpFooterActions.PerformLayout();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private TableLayoutPanel pnlHeaderTop;
    private FlowLayoutPanel flpBadges;
    private Label lblArticleCode;
    private Label lblRoundBadge;
    private Label lblStageBadge;
    private Label lblRoleNotice;
    private FlowLayoutPanel flpHeaderButtons;
    private Button btnReload;
    private Button btnClose;
    private Label lblArticleTitle;

    private Panel pnlRecoveryBanner;
    private Label lblRecoveryNotice;
    private Button btnRetry;

    private Panel pnlOutcomeBanner;
    private Label lblOutcomeMessage;

    private Panel pnlErrorBanner;
    private Label lblErrorMessage;

    private Panel pnlNoticeBanner;
    private Label lblNoticeBannerText;

    private TabControl tabControlMain;

    // Tab 1: Source
    private TabPage tabSource;
    private Panel pnlSourceScroll;
    private Panel pnlFilesSection;
    private Label lblFilesHeader;
    private DataGridView dgvFiles;
    private DataGridViewTextBoxColumn colFileName;
    private DataGridViewTextBoxColumn colFileKind;
    private DataGridViewTextBoxColumn colFileSize;
    private FlowLayoutPanel flpFileActions;
    private Button btnOpenFile;
    private Button btnDownloadFile;
    private Panel pnlProposalSummarySection;
    private Label lblProposalSummaryHeader;
    private TextBox txtProposalSummary;
    private Panel pnlReviewsSection;
    private Label lblReviewsHeader;
    private DataGridView dgvSourceReviews;
    private DataGridViewTextBoxColumn colRevReviewer;
    private DataGridViewTextBoxColumn colRevDate;
    private DataGridViewTextBoxColumn colRevRec;
    private Panel pnlReviewDetails;
    private Label lblAuthorComments;
    private TextBox txtAuthorComments;
    private Label lblConfidentialComments;
    private TextBox txtConfidentialComments;

    // Tab 2: Plan
    private TabPage tabPlan;
    private Panel pnlPlanScroll;
    private Panel pnlStatusAssignmentCard;
    private Label lblStatusCardTitle;
    private TextBox txtAssignmentDetails;
    private FlowLayoutPanel flpAssignmentActions;
    private Button btnMonitor;
    private Button btnOpenSynthesis;
    private Panel pnlPlanReadOnlyCard;
    private Label lblPlanReadOnlyTitle;
    private TextBox txtPlanReadOnly;
    private Panel pnlEditorInputCard;
    private Label lblEditorCardTitle;
    private Panel pnlCandidatePicker;
    private Label lblCandidate;
    private TextBox txtSearchCandidate;
    private ComboBox cboCandidate;
    private Label lblCandidateInfo;
    private TableLayoutPanel tblDatesPicker;
    private Label lblResponseDue;
    private DateTimePicker dtpResponseDue;
    private Label lblCompletionDue;
    private DateTimePicker dtpCompletionDue;
    private Panel pnlReason;
    private Panel pnlReasonHeader;
    private Label lblReasonHeader;
    private Label lblReasonCounter;
    private TextBox txtReason;
    private Panel pnlScope;
    private Panel pnlScopeHeader;
    private Label lblScopeHeader;
    private Label lblScopeCounter;
    private TextBox txtScope;
    private Panel pnlEicDecisionCard;
    private Label lblEicCardTitle;
    private Panel pnlDecisionReasonHeader;
    private Label lblDecisionReason;
    private Label lblDecisionReasonCounter;
    private TextBox txtDecisionReason;

    // Tab 3: History
    private TabPage tabHistory;
    private Panel pnlHistoryScroll;
    private Label lblHistoryHeader;
    private DataGridView dgvHistory;
    private DataGridViewTextBoxColumn colHistPlan;
    private DataGridViewTextBoxColumn colHistEditor;
    private DataGridViewTextBoxColumn colHistProposedAt;
    private DataGridViewTextBoxColumn colHistState;
    private DataGridViewTextBoxColumn colHistEic;
    private DataGridViewTextBoxColumn colHistApprovedAt;
    private Panel pnlHistoryDetails;
    private Label lblHistoryDetailsTitle;
    private TextBox txtHistoryDetails;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterActions;
    private Button btnCancel;
    private Button btnReturn;
    private Button btnApprove;
    private Button btnInvite;
    private Button btnPropose;
    private Button btnCloseFooter;

    private TableLayoutPanel _savedPlanDetails;

    private TableLayoutPanel _assignmentMetadata;
    private Panel pnlReasonInput;
    private Panel pnlScopeInput;
    private Panel pnlDecisionReasonInput;
    private Panel pnlSearchInput;
    private Panel pnlCandidateSearchSpacer;
}
