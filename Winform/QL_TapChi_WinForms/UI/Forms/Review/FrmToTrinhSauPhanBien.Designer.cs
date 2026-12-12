namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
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
        pnlHeaderTop = new Panel();
        flpBadges = new FlowLayoutPanel();
        lblArticleCode = new Label();
        lblArticleStatus = new Label();
        lblRoundBadge = new Label();
        lblStageBadge = new Label();
        lblRoleNotice = new Label();
        flpHeaderButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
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
        tabDossier = new TabPage();
        pnlDossierScroll = new Panel();
        pnlReviewsSection = new Panel();
        pnlReviewDetails = new Panel();
        tblScores = new TableLayoutPanel();
        lblScoreNovelty = new Label();
        lblScoreMethods = new Label();
        lblScoreResults = new Label();
        lblScorePresentation = new Label();
        lblScoreTotal = new Label();
        txtConfidentialComments = new TextBox();
        lblConfidentialComments = new Label();
        txtAuthorComments = new TextBox();
        lblAuthorComments = new Label();
        dgvReviews = new DataGridView();
        colRevReviewer = new DataGridViewTextBoxColumn();
        colRevDate = new DataGridViewTextBoxColumn();
        colRevRec = new DataGridViewTextBoxColumn();
        colRevScores = new DataGridViewTextBoxColumn();
        lblReviewsHeader = new Label();
        pnlFilesSection = new Panel();
        flpFileActions = new FlowLayoutPanel();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        dgvFiles = new DataGridView();
        colFileName = new DataGridViewTextBoxColumn();
        colFileKind = new DataGridViewTextBoxColumn();
        colFileSize = new DataGridViewTextBoxColumn();
        lblFilesHeader = new Label();

        tabProposal = new TabPage();
        splitProposalReviews = new SplitContainer();
        lblParallelReviews = new Label();
        txtParallelReviews = new RichTextBox();
        pnlProposalScroll = new Panel();
        pnlEicDecisionCard = new Panel();
        txtDecisionReadOnly = new TextBox();
        pnlDecisionInput = new Panel();
        pnlRereviewInstructions = new Panel();
        txtRereviewInstructions = new TextBox();
        lblRereviewInstructions = new Label();
        pnlRevisionOptions = new Panel();
        tblRevisionMeta = new TableLayoutPanel();
        lblRevisionScope = new Label();
        cboRevisionScope = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboRevisionScope.Name = "cboRevisionScope";
        cboRevisionScope.AccessibleName = "Mức độ sửa bản thảo";
        lblRevisionDue = new Label();
        dtpRevisionDue = new DateTimePicker();
        lblRereviewRequired = new Label();
        cboRereviewRequired = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboRereviewRequired.Name = "cboRereviewRequired";
        cboRereviewRequired.AccessibleName = "Yêu cầu tái phản biện";
        pnlDisagreementResolution = new Panel();
        txtDisagreementResolution = new TextBox();
        lblDisagreementResolution = new Label();
        pnlAuthorNotice = new Panel();
        pnlAuthorNoticeHeader = new Panel();
        lblAuthorNoticeCounter = new Label();
        lblAuthorNotice = new Label();
        txtAuthorNotice = new TextBox();
        pnlInternalReason = new Panel();
        pnlInternalReasonHeader = new Panel();
        lblInternalReasonCounter = new Label();
        lblInternalReason = new Label();
        txtInternalReason = new TextBox();
        tblDecisionPicker = new TableLayoutPanel();
        lblDecision = new Label();
        cboDecision = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboDecision.Name = "cboDecision";
        cboDecision.AccessibleName = "Quyết định của Tổng biên tập";
        cboDecision.FirstItemIsPlaceholder = true;
        lblDecisionCardTitle = new Label();

        pnlEditorProposalCard = new Panel();
        txtProposalReadOnly = new TextBox();
        pnlProposalInput = new Panel();
        pnlDisagreement = new Panel();
        txtDisagreementSummary = new TextBox();
        lblDisagreementTitle = new Label();
        pnlVerificationChecks = new Panel();
        chkReviewsCompared = new CheckBox();
        chkManuscriptChecked = new CheckBox();
        pnlProposalSummary = new Panel();
        pnlProposalSummaryHeader = new Panel();
        lblSummaryCounter = new Label();
        lblProposalSummary = new Label();
        txtProposalSummary = new TextBox();
        tblRecommendation = new TableLayoutPanel();
        lblRecommendation = new Label();
        cboRecommendation = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboRecommendation.Name = "cboRecommendation";
        cboRecommendation.AccessibleName = "Đề xuất của Biên tập viên";
        cboRecommendation.FirstItemIsPlaceholder = true;
        pnlProposalHeader = new Panel();
        lblProposalMeta = new Label();
        lblProposalCardTitle = new Label();

        tabHistory = new TabPage();
        pnlHistoryScroll = new Panel();
        pnlHistoryDetailsCard = new Panel();
        txtHistoryDetails = new TextBox();
        lblHistoryDetailsTitle = new Label();
        dgvHistory = new DataGridView();
        colHistVersion = new DataGridViewTextBoxColumn();
        colHistEditor = new DataGridViewTextBoxColumn();
        colHistDate = new DataGridViewTextBoxColumn();
        colHistRec = new DataGridViewTextBoxColumn();
        colHistStatus = new DataGridViewTextBoxColumn();
        lblHistoryHeader = new Label();

        pnlFooter = new Panel();
        lblFooterHint = new Label();
        flpFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnDecide = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnSubmitProposal = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnSaveProposal = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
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
        tabDossier.SuspendLayout();
        pnlDossierScroll.SuspendLayout();
        pnlReviewsSection.SuspendLayout();
        pnlReviewDetails.SuspendLayout();
        tblScores.SuspendLayout();
        pnlFilesSection.SuspendLayout();
        flpFileActions.SuspendLayout();
        tabProposal.SuspendLayout();
        pnlProposalScroll.SuspendLayout();
        pnlEicDecisionCard.SuspendLayout();
        pnlDecisionInput.SuspendLayout();
        pnlRereviewInstructions.SuspendLayout();
        pnlRevisionOptions.SuspendLayout();
        tblRevisionMeta.SuspendLayout();
        pnlDisagreementResolution.SuspendLayout();
        pnlAuthorNotice.SuspendLayout();
        pnlAuthorNoticeHeader.SuspendLayout();
        pnlInternalReason.SuspendLayout();
        pnlInternalReasonHeader.SuspendLayout();
        tblDecisionPicker.SuspendLayout();
        pnlEditorProposalCard.SuspendLayout();
        pnlProposalInput.SuspendLayout();
        pnlDisagreement.SuspendLayout();
        pnlVerificationChecks.SuspendLayout();
        pnlProposalSummary.SuspendLayout();
        pnlProposalSummaryHeader.SuspendLayout();
        tblRecommendation.SuspendLayout();
        pnlProposalHeader.SuspendLayout();
        tabHistory.SuspendLayout();
        pnlHistoryScroll.SuspendLayout();
        pnlHistoryDetailsCard.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterActions.SuspendLayout();
        SuspendLayout();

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
        pnlHeaderTop.Controls.Add(flpHeaderButtons);
        pnlHeaderTop.Controls.Add(flpBadges);

        // flpBadges
        flpBadges.Dock = DockStyle.Left;
        flpBadges.AutoSize = true;
        flpBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBadges.WrapContents = true;
        flpBadges.Controls.Add(lblArticleCode);
        flpBadges.Controls.Add(lblArticleStatus);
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

        // lblArticleStatus
        lblArticleStatus.AutoSize = true;
        lblArticleStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblArticleStatus.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticleStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblArticleStatus.Padding = new Padding(8, 4, 8, 4);
        lblArticleStatus.Margin = new Padding(0, 0, 8, 4);
        lblArticleStatus.Text = "—";
        lblArticleStatus.UseMnemonic = false;

        // lblRoundBadge
        lblRoundBadge.AutoSize = true;
        lblRoundBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoundBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoundBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoundBadge.Padding = new Padding(8, 4, 8, 4);
        lblRoundBadge.Margin = new Padding(0, 0, 8, 4);
        lblRoundBadge.Text = "Phản biện vòng 1";
        lblRoundBadge.UseMnemonic = false;

        // lblStageBadge
        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Margin = new Padding(0, 0, 8, 4);
        lblStageBadge.Text = "Đang soạn tờ trình";
        lblStageBadge.UseMnemonic = false;

        // lblRoleNotice
        lblRoleNotice.AutoSize = true;
        lblRoleNotice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleNotice.ForeColor = Color.FromArgb(100, 116, 139);
        lblRoleNotice.Padding = new Padding(4, 4, 4, 4);
        lblRoleNotice.Margin = new Padding(0, 0, 8, 4);
        lblRoleNotice.Text = "";
        lblRoleNotice.UseMnemonic = false;

        // flpHeaderButtons
        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.WrapContents = false;
        flpHeaderButtons.FlowDirection = FlowDirection.RightToLeft;
        flpHeaderButtons.Controls.Add(btnClose);
        flpHeaderButtons.Controls.Add(btnReload);

        // btnClose
        btnClose.Name = "btnClose";
        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Padding = new Padding(12, 3, 12, 3);
        btnClose.Margin = new Padding(4, 0, 0, 0);
        btnClose.Height = 32;
        btnClose.AutoSize = true;
        btnClose.Cursor = Cursors.Hand;

        // btnReload
        btnReload.Name = "btnReload";
        btnReload.Text = "Tải lại";
        btnReload.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.BackColor = Color.White;
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.Padding = new Padding(12, 3, 12, 3);
        btnReload.Margin = new Padding(4, 0, 0, 0);
        btnReload.Height = 32;
        btnReload.AutoSize = true;
        btnReload.Cursor = Cursors.Hand;

        // lblArticleTitle
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 6, 0, 0);
        lblArticleTitle.Text = "Chưa tải bản thảo.";
        lblArticleTitle.UseMnemonic = false;

        // pnlRecoveryBanner
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
        pnlRecoveryBanner.Padding = new Padding(16, 8, 16, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryNotice);

        // lblRecoveryNotice
        lblRecoveryNotice.Dock = DockStyle.Left;
        lblRecoveryNotice.AutoSize = true;
        lblRecoveryNotice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblRecoveryNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryNotice.Padding = new Padding(0, 4, 10, 4);
        lblRecoveryNotice.Text = "Chưa xác nhận kết quả yêu cầu trước. Bấm 'Thử lại' để kiểm tra yêu cầu trước.";
        lblRecoveryNotice.UseMnemonic = false;

        // btnRetry
        btnRetry.Name = "btnRetry";
        btnRetry.Text = "Thử lại";
        btnRetry.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.Padding = new Padding(12, 3, 12, 3);
        btnRetry.Height = 30;
        btnRetry.AutoSize = true;
        btnRetry.Cursor = Cursors.Hand;

        // pnlOutcomeBanner
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = System.Drawing.Color.White;
        pnlOutcomeBanner.Padding = new Padding(16, 8, 16, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        // lblOutcomeMessage
        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Text = "Thao tác thành công.";
        lblOutcomeMessage.UseMnemonic = false;

        // pnlErrorBanner
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 242, 242);
        pnlErrorBanner.Padding = new Padding(16, 8, 16, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        // lblErrorMessage
        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblErrorMessage.ForeColor = Color.FromArgb(185, 28, 28);
        lblErrorMessage.Text = "Lỗi.";
        lblErrorMessage.UseMnemonic = false;

        // pnlNoticeBanner
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.FromArgb(240, 249, 255);
        pnlNoticeBanner.Padding = new Padding(16, 8, 16, 8);
        pnlNoticeBanner.Visible = false;
        pnlNoticeBanner.Controls.Add(lblNoticeBannerText);

        // lblNoticeBannerText
        lblNoticeBannerText.Dock = DockStyle.Top;
        lblNoticeBannerText.AutoSize = true;
        lblNoticeBannerText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNoticeBannerText.ForeColor = Color.FromArgb(3, 105, 161);
        lblNoticeBannerText.Text = "Thông báo tiến độ bài báo.";
        lblNoticeBannerText.UseMnemonic = false;

        // tabControlMain
        tabControlMain.Name = "tabControlMain";
        tabControlMain.Dock = DockStyle.Fill;
        tabControlMain.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        tabControlMain.Padding = new Point(16, 8);
        tabControlMain.Controls.Add(tabDossier);
        tabControlMain.Controls.Add(tabProposal);

        // tabDossier
        tabDossier.Name = "tabDossier";
        tabDossier.Text = "Phiếu phản biện và File";
        tabDossier.BackColor = Color.FromArgb(243, 248, 253);
        tabDossier.Padding = new Padding(12);
        tabDossier.Controls.Add(pnlDossierScroll);

        // pnlDossierScroll
        pnlDossierScroll.Dock = DockStyle.Fill;
        pnlDossierScroll.AutoScroll = true;
        pnlDossierScroll.Controls.Add(pnlReviewsSection);
        pnlDossierScroll.Controls.Add(pnlFilesSection);

        // pnlFilesSection
        pnlFilesSection.Dock = DockStyle.Top;
        pnlFilesSection.AutoSize = true;
        pnlFilesSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFilesSection.BackColor = Color.White;
        pnlFilesSection.Padding = new Padding(14);
        pnlFilesSection.Margin = new Padding(0, 0, 0, 12);
        pnlFilesSection.Controls.Add(flpFileActions);
        pnlFilesSection.Controls.Add(dgvFiles);
        pnlFilesSection.Controls.Add(lblFilesHeader);

        lblFilesHeader.Dock = DockStyle.Top;
        lblFilesHeader.AutoSize = true;
        lblFilesHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblFilesHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblFilesHeader.Padding = new Padding(0, 0, 0, 8);
        lblFilesHeader.Text = "File bản thảo phản biện:";

        dgvFiles.Dock = DockStyle.Top;
        dgvFiles.Height = 90;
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
        colFileName.FillWeight = 55F;

        colFileKind.Name = "colFileKind";
        colFileKind.HeaderText = "Phân loại";
        colFileKind.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileKind.FillWeight = 25F;

        colFileSize.Name = "colFileSize";
        colFileSize.HeaderText = "Dung lượng";
        colFileSize.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileSize.FillWeight = 20F;

        flpFileActions.Dock = DockStyle.Top;
        flpFileActions.AutoSize = true;
        flpFileActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFileActions.Padding = new Padding(0, 6, 0, 0);
        flpFileActions.Controls.Add(btnOpenFile);
        flpFileActions.Controls.Add(btnDownloadFile);

        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Text = "Mở file";
        btnOpenFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFile.BackColor = Color.White;
        btnOpenFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpenFile.Padding = new Padding(10, 3, 10, 3);
        btnOpenFile.Margin = new Padding(0, 0, 8, 0);
        btnOpenFile.Height = 30;
        btnOpenFile.AutoSize = true;
        btnOpenFile.Cursor = Cursors.Hand;
        btnOpenFile.Enabled = false;

        btnDownloadFile.Name = "btnDownloadFile";
        btnDownloadFile.Text = "Tải file";
        btnDownloadFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFile.BackColor = Color.White;
        btnDownloadFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadFile.Padding = new Padding(10, 3, 10, 3);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Height = 30;
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Cursor = Cursors.Hand;
        btnDownloadFile.Enabled = false;

        // pnlReviewsSection
        pnlReviewsSection.Dock = DockStyle.Top;
        pnlReviewsSection.AutoSize = true;
        pnlReviewsSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewsSection.BackColor = Color.White;
        pnlReviewsSection.Padding = new Padding(14);
        pnlReviewsSection.Margin = new Padding(0, 10, 0, 12);
        pnlReviewsSection.Controls.Add(pnlReviewDetails);
        pnlReviewsSection.Controls.Add(dgvReviews);
        pnlReviewsSection.Controls.Add(lblReviewsHeader);

        lblReviewsHeader.Dock = DockStyle.Top;
        lblReviewsHeader.AutoSize = true;
        lblReviewsHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblReviewsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblReviewsHeader.Padding = new Padding(0, 0, 0, 8);
        lblReviewsHeader.Text = "Phiếu nhận xét của chuyên gia:";

        dgvReviews.Dock = DockStyle.Top;
        dgvReviews.Height = 110;
        dgvReviews.AllowUserToAddRows = false;
        dgvReviews.AllowUserToDeleteRows = false;
        dgvReviews.ReadOnly = true;
        dgvReviews.MultiSelect = false;
        dgvReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReviews.BackgroundColor = Color.White;
        dgvReviews.BorderStyle = BorderStyle.FixedSingle;
        dgvReviews.Columns.AddRange(new DataGridViewColumn[] { colRevReviewer, colRevDate, colRevRec, colRevScores });

        colRevReviewer.Name = "colRevReviewer";
        colRevReviewer.HeaderText = "Chuyên gia";
        colRevReviewer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevReviewer.FillWeight = 30F;

        colRevDate.Name = "colRevDate";
        colRevDate.HeaderText = "Ngày nộp";
        colRevDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevDate.FillWeight = 20F;

        colRevRec.Name = "colRevRec";
        colRevRec.HeaderText = "Kiến nghị";
        colRevRec.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevRec.FillWeight = 25F;

        colRevScores.Name = "colRevScores";
        colRevScores.HeaderText = "Điểm đánh giá";
        colRevScores.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevScores.FillWeight = 25F;

        // pnlReviewDetails
        pnlReviewDetails.Dock = DockStyle.Top;
        pnlReviewDetails.AutoSize = true;
        pnlReviewDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewDetails.Padding = new Padding(0, 10, 0, 0);
        pnlReviewDetails.Controls.Add(tblScores);
        pnlReviewDetails.Controls.Add(txtConfidentialComments);
        pnlReviewDetails.Controls.Add(lblConfidentialComments);
        pnlReviewDetails.Controls.Add(txtAuthorComments);
        pnlReviewDetails.Controls.Add(lblAuthorComments);

        lblAuthorComments.Dock = DockStyle.Top;
        lblAuthorComments.AutoSize = true;
        lblAuthorComments.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAuthorComments.ForeColor = Color.FromArgb(51, 65, 85);
        lblAuthorComments.Padding = new Padding(0, 4, 0, 2);
        lblAuthorComments.Text = "Nhận xét gửi tác giả:";

        txtAuthorComments.Dock = DockStyle.Top;
        txtAuthorComments.Height = 70;
        txtAuthorComments.Multiline = true;
        txtAuthorComments.ReadOnly = true;
        txtAuthorComments.ScrollBars = ScrollBars.Vertical;
        txtAuthorComments.BackColor = Color.FromArgb(248, 250, 252);
        txtAuthorComments.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtAuthorComments.ForeColor = Color.FromArgb(15, 23, 42);
        txtAuthorComments.Margin = new Padding(0, 0, 0, 8);

        lblConfidentialComments.Dock = DockStyle.Top;
        lblConfidentialComments.AutoSize = true;
        lblConfidentialComments.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblConfidentialComments.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblConfidentialComments.Padding = new Padding(0, 6, 0, 2);
        lblConfidentialComments.Text = "Nhận xét riêng gửi Ban biên tập:";

        txtConfidentialComments.Dock = DockStyle.Top;
        txtConfidentialComments.Height = 65;
        txtConfidentialComments.Multiline = true;
        txtConfidentialComments.ReadOnly = true;
        txtConfidentialComments.ScrollBars = ScrollBars.Vertical;
        txtConfidentialComments.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        txtConfidentialComments.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtConfidentialComments.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        txtConfidentialComments.Margin = new Padding(0, 0, 0, 8);

        // tblScores
        tblScores.Dock = DockStyle.Top;
        tblScores.AutoSize = true;
        tblScores.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblScores.ColumnCount = 5;
        tblScores.RowCount = 1;
        tblScores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblScores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblScores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblScores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblScores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblScores.Padding = new Padding(0, 4, 0, 0);
        tblScores.Controls.Add(lblScoreNovelty, 0, 0);
        tblScores.Controls.Add(lblScoreMethods, 1, 0);
        tblScores.Controls.Add(lblScoreResults, 2, 0);
        tblScores.Controls.Add(lblScorePresentation, 3, 0);
        tblScores.Controls.Add(lblScoreTotal, 4, 0);

        lblScoreNovelty.Text = "Tính mới: —";
        lblScoreNovelty.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblScoreNovelty.ForeColor = Color.FromArgb(71, 85, 105);
        lblScoreNovelty.Dock = DockStyle.Fill;
        lblScoreNovelty.UseMnemonic = false;

        lblScoreMethods.Text = "Phương pháp: —";
        lblScoreMethods.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblScoreMethods.ForeColor = Color.FromArgb(71, 85, 105);
        lblScoreMethods.Dock = DockStyle.Fill;
        lblScoreMethods.UseMnemonic = false;

        lblScoreResults.Text = "Kết quả: —";
        lblScoreResults.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblScoreResults.ForeColor = Color.FromArgb(71, 85, 105);
        lblScoreResults.Dock = DockStyle.Fill;
        lblScoreResults.UseMnemonic = false;

        lblScorePresentation.Text = "Trình bày: —";
        lblScorePresentation.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblScorePresentation.ForeColor = Color.FromArgb(71, 85, 105);
        lblScorePresentation.Dock = DockStyle.Fill;
        lblScorePresentation.UseMnemonic = false;

        lblScoreTotal.Text = "Tổng điểm: —";
        lblScoreTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblScoreTotal.ForeColor = Color.FromArgb(3, 105, 161);
        lblScoreTotal.Dock = DockStyle.Fill;
        lblScoreTotal.UseMnemonic = false;

        // tabProposal
        tabProposal.Name = "tabProposal";
        tabProposal.Text = "Tờ trình";
        tabProposal.BackColor = Color.FromArgb(243, 248, 253);
        tabProposal.Padding = new Padding(12);
        tabProposal.Controls.Add(splitProposalReviews);
        splitProposalReviews.Name = "splitProposalReviews";
        splitProposalReviews.Size = new Size(1100, 560);
        splitProposalReviews.Dock = DockStyle.Fill;
        splitProposalReviews.Panel1MinSize = 0;
        splitProposalReviews.Panel2MinSize = 0;
        splitProposalReviews.SplitterWidth = 8;
        splitProposalReviews.SplitterDistance = 650;
        splitProposalReviews.Panel1.Controls.Add(pnlProposalScroll);
        splitProposalReviews.Panel2.BackColor = Color.White;
        splitProposalReviews.Panel2.Padding = new Padding(12);
        splitProposalReviews.Panel2.Controls.Add(txtParallelReviews);
        splitProposalReviews.Panel2.Controls.Add(lblParallelReviews);
        lblParallelReviews.Name = "lblParallelReviews";
        lblParallelReviews.Text = "Phiếu phản biện để đối chiếu";
        lblParallelReviews.Dock = DockStyle.Top;
        lblParallelReviews.AutoSize = true;
        lblParallelReviews.Padding = new Padding(0, 0, 0, 10);
        lblParallelReviews.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        txtParallelReviews.Name = "txtParallelReviews";
        txtParallelReviews.Dock = DockStyle.Fill;
        txtParallelReviews.ReadOnly = true;
        txtParallelReviews.BorderStyle = BorderStyle.None;
        txtParallelReviews.BackColor = Color.White;
        txtParallelReviews.Font = new Font("Segoe UI", 11F);
        txtParallelReviews.DetectUrls = false;
        txtParallelReviews.ScrollBars = RichTextBoxScrollBars.Vertical;

        // pnlProposalScroll
        pnlProposalScroll.Dock = DockStyle.Fill;
        pnlProposalScroll.AutoScroll = true;
        pnlProposalScroll.Controls.Add(pnlEicDecisionCard);
        pnlProposalScroll.Controls.Add(pnlEditorProposalCard);

        // pnlEditorProposalCard
        pnlEditorProposalCard.Dock = DockStyle.Top;
        pnlEditorProposalCard.AutoSize = true;
        pnlEditorProposalCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEditorProposalCard.BackColor = Color.White;
        pnlEditorProposalCard.Padding = new Padding(14);
        pnlEditorProposalCard.Margin = new Padding(0, 0, 0, 12);
        pnlEditorProposalCard.Controls.Add(txtProposalReadOnly);
        pnlEditorProposalCard.Controls.Add(pnlProposalInput);
        pnlEditorProposalCard.Controls.Add(pnlProposalHeader);

        pnlProposalHeader.Dock = DockStyle.Top;
        pnlProposalHeader.AutoSize = true;
        pnlProposalHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProposalHeader.Margin = new Padding(0, 0, 0, 8);
        pnlProposalHeader.Controls.Add(lblProposalMeta);
        pnlProposalHeader.Controls.Add(lblProposalCardTitle);

        lblProposalCardTitle.Dock = DockStyle.Left;
        lblProposalCardTitle.AutoSize = true;
        lblProposalCardTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblProposalCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblProposalCardTitle.Text = "Tờ trình của Biên tập viên";

        lblProposalMeta.Dock = DockStyle.Right;
        lblProposalMeta.AutoSize = true;
        lblProposalMeta.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblProposalMeta.ForeColor = Color.FromArgb(100, 116, 139);
        lblProposalMeta.Text = "";
        lblProposalMeta.UseMnemonic = false;

        txtProposalReadOnly.Dock = DockStyle.Top;
        txtProposalReadOnly.Height = 110;
        txtProposalReadOnly.Multiline = true;
        txtProposalReadOnly.ReadOnly = true;
        txtProposalReadOnly.ScrollBars = ScrollBars.Vertical;
        txtProposalReadOnly.BackColor = Color.FromArgb(248, 250, 252);
        txtProposalReadOnly.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtProposalReadOnly.ForeColor = Color.FromArgb(15, 23, 42);
        txtProposalReadOnly.Visible = false;

        // pnlProposalInput
        pnlProposalInput.Dock = DockStyle.Top;
        pnlProposalInput.AutoSize = true;
        pnlProposalInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProposalInput.Controls.Add(pnlDisagreement);
        pnlProposalInput.Controls.Add(pnlVerificationChecks);
        pnlProposalInput.Controls.Add(pnlProposalSummary);
        pnlProposalInput.Controls.Add(tblRecommendation);

        tblRecommendation.Dock = DockStyle.Top;
        tblRecommendation.AutoSize = true;
        tblRecommendation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblRecommendation.ColumnCount = 2;
        tblRecommendation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblRecommendation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblRecommendation.Controls.Add(lblRecommendation, 0, 0);
        tblRecommendation.Controls.Add(cboRecommendation, 1, 0);
        tblRecommendation.Margin = new Padding(0, 0, 0, 8);

        lblRecommendation.Text = "Đề xuất của Biên tập viên:";
        lblRecommendation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRecommendation.ForeColor = Color.FromArgb(51, 65, 85);
        lblRecommendation.Dock = DockStyle.Fill;
        lblRecommendation.Margin = new Padding(0, 4, 6, 4);

        cboRecommendation.Dock = DockStyle.Fill;
        cboRecommendation.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboRecommendation.Height = 28;

        pnlProposalSummary.Dock = DockStyle.Top;
        pnlProposalSummary.AutoSize = true;
        pnlProposalSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProposalSummary.Margin = new Padding(0, 0, 0, 8);
        pnlProposalSummary.Controls.Add(txtProposalSummary);
        pnlProposalSummary.Controls.Add(pnlProposalSummaryHeader);

        pnlProposalSummaryHeader.Dock = DockStyle.Top;
        pnlProposalSummaryHeader.AutoSize = true;
        pnlProposalSummaryHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProposalSummaryHeader.Controls.Add(lblSummaryCounter);
        pnlProposalSummaryHeader.Controls.Add(lblProposalSummary);

        lblProposalSummary.Dock = DockStyle.Left;
        lblProposalSummary.AutoSize = true;
        lblProposalSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblProposalSummary.ForeColor = Color.FromArgb(51, 65, 85);
        lblProposalSummary.Text = "Nội dung tổng hợp tờ trình:";

        lblSummaryCounter.Dock = DockStyle.Right;
        lblSummaryCounter.AutoSize = true;
        lblSummaryCounter.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblSummaryCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblSummaryCounter.Text = "0 / 4000";
        lblSummaryCounter.Visible = false;

        txtProposalSummary.Dock = DockStyle.Top;
        txtProposalSummary.Height = 80;
        txtProposalSummary.Multiline = true;
        txtProposalSummary.ScrollBars = ScrollBars.Vertical;
        txtProposalSummary.BackColor = Color.White;
        txtProposalSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtProposalSummary.ForeColor = Color.FromArgb(15, 23, 42);

        pnlVerificationChecks.Dock = DockStyle.Top;
        pnlVerificationChecks.AutoSize = true;
        pnlVerificationChecks.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlVerificationChecks.Padding = new Padding(0, 4, 0, 6);
        pnlVerificationChecks.Controls.Add(chkReviewsCompared);
        pnlVerificationChecks.Controls.Add(chkManuscriptChecked);

        chkManuscriptChecked.Dock = DockStyle.Top;
        chkManuscriptChecked.AutoSize = true;
        chkManuscriptChecked.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkManuscriptChecked.ForeColor = Color.FromArgb(30, 41, 59);
        chkManuscriptChecked.Padding = new Padding(0, 2, 0, 2);
        chkManuscriptChecked.Text = "Tôi đã đọc và kiểm tra toàn bộ bài.";
        chkManuscriptChecked.Cursor = Cursors.Hand;

        chkReviewsCompared.Dock = DockStyle.Top;
        chkReviewsCompared.AutoSize = true;
        chkReviewsCompared.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkReviewsCompared.ForeColor = Color.FromArgb(30, 41, 59);
        chkReviewsCompared.Padding = new Padding(0, 2, 0, 2);
        chkReviewsCompared.Text = "Tôi đã đối chiếu nội dung các phiếu phản biện.";
        chkReviewsCompared.Cursor = Cursors.Hand;

        pnlDisagreement.Dock = DockStyle.Top;
        pnlDisagreement.AutoSize = true;
        pnlDisagreement.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDisagreement.Padding = new Padding(0, 6, 0, 0);
        pnlDisagreement.Visible = false;
        pnlDisagreement.Controls.Add(txtDisagreementSummary);
        pnlDisagreement.Controls.Add(lblDisagreementTitle);

        lblDisagreementTitle.Dock = DockStyle.Top;
        lblDisagreementTitle.AutoSize = true;
        lblDisagreementTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblDisagreementTitle.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblDisagreementTitle.Padding = new Padding(0, 0, 0, 4);
        lblDisagreementTitle.Text = "Giải trình kiến nghị khác nhau của các chuyên gia:";

        txtDisagreementSummary.Dock = DockStyle.Top;
        txtDisagreementSummary.Height = 65;
        txtDisagreementSummary.Multiline = true;
        txtDisagreementSummary.ScrollBars = ScrollBars.Vertical;
        txtDisagreementSummary.BackColor = Color.White;
        txtDisagreementSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtDisagreementSummary.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlEicDecisionCard
        pnlEicDecisionCard.Dock = DockStyle.Top;
        pnlEicDecisionCard.AutoSize = true;
        pnlEicDecisionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEicDecisionCard.BackColor = Color.White;
        pnlEicDecisionCard.Padding = new Padding(14);
        pnlEicDecisionCard.Margin = new Padding(0, 10, 0, 12);
        pnlEicDecisionCard.Controls.Add(txtDecisionReadOnly);
        pnlEicDecisionCard.Controls.Add(pnlDecisionInput);
        pnlEicDecisionCard.Controls.Add(lblDecisionCardTitle);

        lblDecisionCardTitle.Dock = DockStyle.Top;
        lblDecisionCardTitle.AutoSize = true;
        lblDecisionCardTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblDecisionCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblDecisionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblDecisionCardTitle.Text = "Quyết định của Tổng biên tập";

        txtDecisionReadOnly.Dock = DockStyle.Top;
        txtDecisionReadOnly.Height = 90;
        txtDecisionReadOnly.Multiline = true;
        txtDecisionReadOnly.ReadOnly = true;
        txtDecisionReadOnly.ScrollBars = ScrollBars.Vertical;
        txtDecisionReadOnly.BackColor = Color.FromArgb(248, 250, 252);
        txtDecisionReadOnly.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtDecisionReadOnly.ForeColor = Color.FromArgb(15, 23, 42);
        txtDecisionReadOnly.Visible = false;

        // pnlDecisionInput
        pnlDecisionInput.Dock = DockStyle.Top;
        pnlDecisionInput.AutoSize = true;
        pnlDecisionInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDecisionInput.Controls.Add(pnlRereviewInstructions);
        pnlDecisionInput.Controls.Add(pnlRevisionOptions);
        pnlDecisionInput.Controls.Add(pnlDisagreementResolution);
        pnlDecisionInput.Controls.Add(pnlAuthorNotice);
        pnlDecisionInput.Controls.Add(pnlInternalReason);
        pnlDecisionInput.Controls.Add(tblDecisionPicker);

        tblDecisionPicker.Dock = DockStyle.Top;
        tblDecisionPicker.AutoSize = true;
        tblDecisionPicker.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDecisionPicker.ColumnCount = 2;
        tblDecisionPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblDecisionPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblDecisionPicker.Controls.Add(lblDecision, 0, 0);
        tblDecisionPicker.Controls.Add(cboDecision, 1, 0);
        tblDecisionPicker.Margin = new Padding(0, 0, 0, 8);

        lblDecision.Text = "Quyết định của Tổng biên tập:";
        lblDecision.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblDecision.ForeColor = Color.FromArgb(51, 65, 85);
        lblDecision.Dock = DockStyle.Fill;
        lblDecision.Margin = new Padding(0, 4, 6, 4);

        cboDecision.Dock = DockStyle.Fill;
        cboDecision.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboDecision.Height = 28;

        pnlInternalReason.Dock = DockStyle.Top;
        pnlInternalReason.AutoSize = true;
        pnlInternalReason.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlInternalReason.Margin = new Padding(0, 0, 0, 8);
        pnlInternalReason.Controls.Add(txtInternalReason);
        pnlInternalReason.Controls.Add(pnlInternalReasonHeader);

        pnlInternalReasonHeader.Dock = DockStyle.Top;
        pnlInternalReasonHeader.AutoSize = true;
        pnlInternalReasonHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlInternalReasonHeader.Controls.Add(lblInternalReasonCounter);
        pnlInternalReasonHeader.Controls.Add(lblInternalReason);

        lblInternalReason.Dock = DockStyle.Left;
        lblInternalReason.AutoSize = true;
        lblInternalReason.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblInternalReason.ForeColor = Color.FromArgb(51, 65, 85);
        lblInternalReason.Text = "Ý kiến nội bộ và Chỉ đạo:";

        lblInternalReasonCounter.Dock = DockStyle.Right;
        lblInternalReasonCounter.AutoSize = true;
        lblInternalReasonCounter.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblInternalReasonCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblInternalReasonCounter.Text = "0 / 4000";
        lblInternalReasonCounter.Visible = false;

        txtInternalReason.Dock = DockStyle.Top;
        txtInternalReason.Height = 70;
        txtInternalReason.Multiline = true;
        txtInternalReason.ScrollBars = ScrollBars.Vertical;
        txtInternalReason.BackColor = Color.White;
        txtInternalReason.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtInternalReason.ForeColor = Color.FromArgb(15, 23, 42);

        pnlAuthorNotice.Dock = DockStyle.Top;
        pnlAuthorNotice.AutoSize = true;
        pnlAuthorNotice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorNotice.Margin = new Padding(0, 0, 0, 8);
        pnlAuthorNotice.Visible = false;
        pnlAuthorNotice.Controls.Add(txtAuthorNotice);
        pnlAuthorNotice.Controls.Add(pnlAuthorNoticeHeader);

        pnlAuthorNoticeHeader.Dock = DockStyle.Top;
        pnlAuthorNoticeHeader.AutoSize = true;
        pnlAuthorNoticeHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorNoticeHeader.Controls.Add(lblAuthorNoticeCounter);
        pnlAuthorNoticeHeader.Controls.Add(lblAuthorNotice);

        lblAuthorNotice.Dock = DockStyle.Left;
        lblAuthorNotice.AutoSize = true;
        lblAuthorNotice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAuthorNotice.ForeColor = Color.FromArgb(51, 65, 85);
        lblAuthorNotice.Text = "Thông báo gửi tác giả:";

        lblAuthorNoticeCounter.Dock = DockStyle.Right;
        lblAuthorNoticeCounter.AutoSize = true;
        lblAuthorNoticeCounter.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblAuthorNoticeCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblAuthorNoticeCounter.Text = "0 / 2000";
        lblAuthorNoticeCounter.Visible = false;

        txtAuthorNotice.Dock = DockStyle.Top;
        txtAuthorNotice.Height = 70;
        txtAuthorNotice.Multiline = true;
        txtAuthorNotice.ScrollBars = ScrollBars.Vertical;
        txtAuthorNotice.BackColor = Color.White;
        txtAuthorNotice.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtAuthorNotice.ForeColor = Color.FromArgb(15, 23, 42);

        pnlDisagreementResolution.Dock = DockStyle.Top;
        pnlDisagreementResolution.AutoSize = true;
        pnlDisagreementResolution.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDisagreementResolution.Margin = new Padding(0, 0, 0, 8);
        pnlDisagreementResolution.Visible = false;
        pnlDisagreementResolution.Controls.Add(txtDisagreementResolution);
        pnlDisagreementResolution.Controls.Add(lblDisagreementResolution);

        lblDisagreementResolution.Dock = DockStyle.Top;
        lblDisagreementResolution.AutoSize = true;
        lblDisagreementResolution.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblDisagreementResolution.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblDisagreementResolution.Padding = new Padding(0, 0, 0, 4);
        lblDisagreementResolution.Text = "Giải trình xử lý kiến nghị khác biệt:";

        txtDisagreementResolution.Dock = DockStyle.Top;
        txtDisagreementResolution.Height = 65;
        txtDisagreementResolution.Multiline = true;
        txtDisagreementResolution.ScrollBars = ScrollBars.Vertical;
        txtDisagreementResolution.BackColor = Color.White;
        txtDisagreementResolution.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtDisagreementResolution.ForeColor = Color.FromArgb(15, 23, 42);

        pnlRevisionOptions.Dock = DockStyle.Top;
        pnlRevisionOptions.AutoSize = true;
        pnlRevisionOptions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRevisionOptions.Margin = new Padding(0, 0, 0, 8);
        pnlRevisionOptions.Visible = false;
        pnlRevisionOptions.Controls.Add(tblRevisionMeta);

        tblRevisionMeta.Dock = DockStyle.Top;
        tblRevisionMeta.AutoSize = true;
        tblRevisionMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblRevisionMeta.ColumnCount = 4;
        tblRevisionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblRevisionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblRevisionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        tblRevisionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblRevisionMeta.RowCount = 2;

        tblRevisionMeta.Controls.Add(lblRevisionScope, 0, 0);
        tblRevisionMeta.Controls.Add(cboRevisionScope, 1, 0);
        tblRevisionMeta.Controls.Add(lblRevisionDue, 2, 0);
        tblRevisionMeta.Controls.Add(dtpRevisionDue, 3, 0);
        tblRevisionMeta.Controls.Add(lblRereviewRequired, 0, 1);
        tblRevisionMeta.Controls.Add(cboRereviewRequired, 1, 1);

        lblRevisionScope.Text = "Phạm vi sửa:";
        lblRevisionScope.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRevisionScope.ForeColor = Color.FromArgb(51, 65, 85);
        lblRevisionScope.Dock = DockStyle.Fill;
        lblRevisionScope.Margin = new Padding(0, 4, 6, 4);

        cboRevisionScope.Dock = DockStyle.Fill;
        cboRevisionScope.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblRevisionDue.Text = "Hạn nộp bản sửa:";
        lblRevisionDue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRevisionDue.ForeColor = Color.FromArgb(51, 65, 85);
        lblRevisionDue.Dock = DockStyle.Fill;
        lblRevisionDue.Margin = new Padding(12, 4, 6, 4);

        dtpRevisionDue.Dock = DockStyle.Fill;
        dtpRevisionDue.Format = DateTimePickerFormat.Custom;
        dtpRevisionDue.CustomFormat = "dd/MM/yyyy";
        dtpRevisionDue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        lblRereviewRequired.Text = "Tái phản biện:";
        lblRereviewRequired.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRereviewRequired.ForeColor = Color.FromArgb(51, 65, 85);
        lblRereviewRequired.Dock = DockStyle.Fill;
        lblRereviewRequired.Margin = new Padding(0, 4, 6, 4);

        cboRereviewRequired.Dock = DockStyle.Fill;
        cboRereviewRequired.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        pnlRereviewInstructions.Dock = DockStyle.Top;
        pnlRereviewInstructions.AutoSize = true;
        pnlRereviewInstructions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRereviewInstructions.Margin = new Padding(0, 4, 0, 0);
        pnlRereviewInstructions.Visible = false;
        pnlRereviewInstructions.Controls.Add(txtRereviewInstructions);
        pnlRereviewInstructions.Controls.Add(lblRereviewInstructions);

        lblRereviewInstructions.Dock = DockStyle.Top;
        lblRereviewInstructions.AutoSize = true;
        lblRereviewInstructions.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRereviewInstructions.ForeColor = Color.FromArgb(51, 65, 85);
        lblRereviewInstructions.Padding = new Padding(0, 2, 0, 4);
        lblRereviewInstructions.Text = "Chỉ đạo tái phản biện nội bộ:";

        txtRereviewInstructions.Dock = DockStyle.Top;
        txtRereviewInstructions.Height = 65;
        txtRereviewInstructions.Multiline = true;
        txtRereviewInstructions.ScrollBars = ScrollBars.Vertical;
        txtRereviewInstructions.BackColor = Color.White;
        txtRereviewInstructions.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtRereviewInstructions.ForeColor = Color.FromArgb(15, 23, 42);

        // tabHistory
        tabHistory.Text = "Lịch sử";
        tabHistory.BackColor = Color.FromArgb(243, 248, 253);
        tabHistory.Padding = new Padding(12);
        tabHistory.Controls.Add(pnlHistoryScroll);

        // pnlHistoryScroll
        pnlHistoryScroll.Dock = DockStyle.Fill;
        pnlHistoryScroll.AutoScroll = true;
        pnlHistoryScroll.Controls.Add(pnlHistoryDetailsCard);
        pnlHistoryScroll.Controls.Add(dgvHistory);
        pnlHistoryScroll.Controls.Add(lblHistoryHeader);

        lblHistoryHeader.Dock = DockStyle.Top;
        lblHistoryHeader.AutoSize = true;
        lblHistoryHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblHistoryHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistoryHeader.Padding = new Padding(0, 0, 0, 8);
        lblHistoryHeader.Text = "Lịch sử tờ trình:";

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
            colHistVersion, colHistEditor, colHistDate, colHistRec, colHistStatus
        });

        colHistVersion.Name = "colHistVersion";
        colHistVersion.HeaderText = "Bản tờ trình";
        colHistVersion.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistVersion.FillWeight = 20F;

        colHistEditor.Name = "colHistEditor";
        colHistEditor.HeaderText = "Người trình";
        colHistEditor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistEditor.FillWeight = 25F;

        colHistDate.Name = "colHistDate";
        colHistDate.HeaderText = "Ngày trình";
        colHistDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistDate.FillWeight = 20F;

        colHistRec.Name = "colHistRec";
        colHistRec.HeaderText = "Kiến nghị";
        colHistRec.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistRec.FillWeight = 20F;

        colHistStatus.Name = "colHistStatus";
        colHistStatus.HeaderText = "Trạng thái";
        colHistStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistStatus.FillWeight = 15F;

        // pnlHistoryDetailsCard
        pnlHistoryDetailsCard.Dock = DockStyle.Top;
        pnlHistoryDetailsCard.AutoSize = true;
        pnlHistoryDetailsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHistoryDetailsCard.BackColor = Color.White;
        pnlHistoryDetailsCard.Padding = new Padding(14);
        pnlHistoryDetailsCard.Margin = new Padding(0, 10, 0, 12);
        pnlHistoryDetailsCard.Controls.Add(txtHistoryDetails);
        pnlHistoryDetailsCard.Controls.Add(lblHistoryDetailsTitle);

        lblHistoryDetailsTitle.Dock = DockStyle.Top;
        lblHistoryDetailsTitle.AutoSize = true;
        lblHistoryDetailsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHistoryDetailsTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistoryDetailsTitle.Padding = new Padding(0, 0, 0, 6);
        lblHistoryDetailsTitle.Text = "Chi tiết tờ trình đã chọn:";

        txtHistoryDetails.Dock = DockStyle.Top;
        txtHistoryDetails.Height = 120;
        txtHistoryDetails.Multiline = true;
        txtHistoryDetails.ReadOnly = true;
        txtHistoryDetails.ScrollBars = ScrollBars.Vertical;
        txtHistoryDetails.BackColor = Color.FromArgb(248, 250, 252);
        txtHistoryDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtHistoryDetails.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 58;
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
        pnlFooter.Padding = new Padding(20, 10, 20, 10);
        pnlFooter.Controls.Add(lblFooterHint);
        pnlFooter.Controls.Add(flpFooterActions);

        // lblFooterHint
        lblFooterHint.Dock = DockStyle.Left;
        lblFooterHint.AutoSize = true;
        lblFooterHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterHint.Padding = new Padding(0, 8, 0, 0);
        lblFooterHint.Text = "—";
        lblFooterHint.UseMnemonic = false;

        // flpFooterActions
        flpFooterActions.Dock = DockStyle.Right;
        flpFooterActions.AutoSize = true;
        flpFooterActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterActions.WrapContents = false;
        flpFooterActions.FlowDirection = FlowDirection.LeftToRight;
        flpFooterActions.Controls.Add(btnSaveProposal);
        flpFooterActions.Controls.Add(btnSubmitProposal);
        flpFooterActions.Controls.Add(btnDecide);
        flpFooterActions.Controls.Add(btnCloseFooter);

        // btnDecide
        btnDecide.Name = "btnDecide";
        btnDecide.Text = "Ban hành quyết định";
        btnDecide.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDecide.FlatStyle = FlatStyle.Flat;
        btnDecide.FlatAppearance.BorderSize = 0;
        btnDecide.BackColor = Color.FromArgb(29, 161, 242);
        btnDecide.ForeColor = Color.White;
        btnDecide.Padding = new Padding(16, 4, 16, 4);
        btnDecide.Margin = new Padding(8, 0, 0, 0);
        btnDecide.Height = 40;
        btnDecide.AutoSize = true;
        btnDecide.Cursor = Cursors.Hand;
        btnDecide.Visible = false;

        // btnSubmitProposal
        btnSubmitProposal.Name = "btnSubmitProposal";
        btnSubmitProposal.Text = "Trình Tổng biên tập";
        btnSubmitProposal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSubmitProposal.FlatStyle = FlatStyle.Flat;
        btnSubmitProposal.FlatAppearance.BorderSize = 0;
        btnSubmitProposal.BackColor = Color.FromArgb(29, 161, 242);
        btnSubmitProposal.ForeColor = Color.White;
        btnSubmitProposal.Padding = new Padding(16, 4, 16, 4);
        btnSubmitProposal.Margin = new Padding(8, 0, 0, 0);
        btnSubmitProposal.Height = 40;
        btnSubmitProposal.AutoSize = true;
        btnSubmitProposal.Cursor = Cursors.Hand;
        btnSubmitProposal.Visible = false;

        // btnSaveProposal
        btnSaveProposal.Name = "btnSaveProposal";
        btnSaveProposal.Text = "Lưu nháp tờ trình";
        btnSaveProposal.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnSaveProposal.FlatStyle = FlatStyle.Flat;
        btnSaveProposal.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSaveProposal.BackColor = Color.White;
        btnSaveProposal.ForeColor = Color.FromArgb(30, 41, 59);
        btnSaveProposal.Padding = new Padding(14, 4, 14, 4);
        btnSaveProposal.Margin = new Padding(0, 0, 8, 0);
        btnSaveProposal.Height = 40;
        btnSaveProposal.AutoSize = true;
        btnSaveProposal.Cursor = Cursors.Hand;
        btnSaveProposal.Visible = false;

        // btnCloseFooter
        btnCloseFooter.Name = "btnCloseFooter";
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCloseFooter.BackColor = Color.White;
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.Padding = new Padding(14, 4, 14, 4);
        btnCloseFooter.Margin = new Padding(0);
        btnCloseFooter.Height = 40;
        btnCloseFooter.AutoSize = true;
        btnCloseFooter.Cursor = Cursors.Hand;

        // Form setup
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1060, 760);
        MinimumSize = new Size(920, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Tờ trình sau phản biện vòng đầu · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(tabControlMain);
        Controls.Add(pnlNoticeBanner);
        Controls.Add(pnlErrorBanner);
        Controls.Add(pnlOutcomeBanner);
        Controls.Add(pnlRecoveryBanner);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);

        ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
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
        tabDossier.ResumeLayout(false);
        pnlDossierScroll.ResumeLayout(false);
        pnlDossierScroll.PerformLayout();
        pnlReviewsSection.ResumeLayout(false);
        pnlReviewsSection.PerformLayout();
        pnlReviewDetails.ResumeLayout(false);
        pnlReviewDetails.PerformLayout();
        tblScores.ResumeLayout(false);
        tblScores.PerformLayout();
        pnlFilesSection.ResumeLayout(false);
        pnlFilesSection.PerformLayout();
        flpFileActions.ResumeLayout(false);
        flpFileActions.PerformLayout();
        tabProposal.ResumeLayout(false);
        pnlProposalScroll.ResumeLayout(false);
        pnlProposalScroll.PerformLayout();
        pnlEicDecisionCard.ResumeLayout(false);
        pnlEicDecisionCard.PerformLayout();
        pnlDecisionInput.ResumeLayout(false);
        pnlDecisionInput.PerformLayout();
        pnlRereviewInstructions.ResumeLayout(false);
        pnlRereviewInstructions.PerformLayout();
        pnlRevisionOptions.ResumeLayout(false);
        pnlRevisionOptions.PerformLayout();
        tblRevisionMeta.ResumeLayout(false);
        tblRevisionMeta.PerformLayout();
        pnlDisagreementResolution.ResumeLayout(false);
        pnlDisagreementResolution.PerformLayout();
        pnlAuthorNotice.ResumeLayout(false);
        pnlAuthorNotice.PerformLayout();
        pnlAuthorNoticeHeader.ResumeLayout(false);
        pnlAuthorNoticeHeader.PerformLayout();
        pnlInternalReason.ResumeLayout(false);
        pnlInternalReason.PerformLayout();
        pnlInternalReasonHeader.ResumeLayout(false);
        pnlInternalReasonHeader.PerformLayout();
        tblDecisionPicker.ResumeLayout(false);
        tblDecisionPicker.PerformLayout();
        pnlEditorProposalCard.ResumeLayout(false);
        pnlEditorProposalCard.PerformLayout();
        pnlProposalInput.ResumeLayout(false);
        pnlProposalInput.PerformLayout();
        pnlDisagreement.ResumeLayout(false);
        pnlDisagreement.PerformLayout();
        pnlVerificationChecks.ResumeLayout(false);
        pnlVerificationChecks.PerformLayout();
        pnlProposalSummary.ResumeLayout(false);
        pnlProposalSummary.PerformLayout();
        pnlProposalSummaryHeader.ResumeLayout(false);
        pnlProposalSummaryHeader.PerformLayout();
        tblRecommendation.ResumeLayout(false);
        tblRecommendation.PerformLayout();
        pnlProposalHeader.ResumeLayout(false);
        pnlProposalHeader.PerformLayout();
        tabHistory.ResumeLayout(false);
        pnlHistoryScroll.ResumeLayout(false);
        pnlHistoryScroll.PerformLayout();
        pnlHistoryDetailsCard.ResumeLayout(false);
        pnlHistoryDetailsCard.PerformLayout();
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
    private Panel pnlHeaderTop;
    private FlowLayoutPanel flpBadges;
    private Label lblArticleCode;
    private Label lblArticleStatus;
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
    private TabPage tabDossier;
    private Panel pnlDossierScroll;
    private Panel pnlFilesSection;
    private Label lblFilesHeader;
    private DataGridView dgvFiles;
    private DataGridViewTextBoxColumn colFileName;
    private DataGridViewTextBoxColumn colFileKind;
    private DataGridViewTextBoxColumn colFileSize;
    private FlowLayoutPanel flpFileActions;
    private Button btnOpenFile;
    private Button btnDownloadFile;

    private Panel pnlReviewsSection;
    private Label lblReviewsHeader;
    private DataGridView dgvReviews;
    private DataGridViewTextBoxColumn colRevReviewer;
    private DataGridViewTextBoxColumn colRevDate;
    private DataGridViewTextBoxColumn colRevRec;
    private DataGridViewTextBoxColumn colRevScores;

    private Panel pnlReviewDetails;
    private Label lblAuthorComments;
    private TextBox txtAuthorComments;
    private Label lblConfidentialComments;
    private TextBox txtConfidentialComments;
    private TableLayoutPanel tblScores;
    private Label lblScoreNovelty;
    private Label lblScoreMethods;
    private Label lblScoreResults;
    private Label lblScorePresentation;
    private Label lblScoreTotal;

    private TabPage tabProposal;
    private SplitContainer splitProposalReviews;
    private Label lblParallelReviews;
    private RichTextBox txtParallelReviews;
    private Panel pnlProposalScroll;
    private Panel pnlEditorProposalCard;
    private Panel pnlProposalHeader;
    private Label lblProposalCardTitle;
    private Label lblProposalMeta;
    private TextBox txtProposalReadOnly;
    private Panel pnlProposalInput;
    private TableLayoutPanel tblRecommendation;
    private Label lblRecommendation;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboRecommendation;
    private Panel pnlProposalSummary;
    private Panel pnlProposalSummaryHeader;
    private Label lblProposalSummary;
    private Label lblSummaryCounter;
    private TextBox txtProposalSummary;
    private Panel pnlVerificationChecks;
    private CheckBox chkManuscriptChecked;
    private CheckBox chkReviewsCompared;
    private Panel pnlDisagreement;
    private Label lblDisagreementTitle;
    private TextBox txtDisagreementSummary;

    private Panel pnlEicDecisionCard;
    private Label lblDecisionCardTitle;
    private TextBox txtDecisionReadOnly;
    private Panel pnlDecisionInput;
    private TableLayoutPanel tblDecisionPicker;
    private Label lblDecision;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboDecision;
    private Panel pnlInternalReason;
    private Panel pnlInternalReasonHeader;
    private Label lblInternalReason;
    private Label lblInternalReasonCounter;
    private TextBox txtInternalReason;
    private Panel pnlAuthorNotice;
    private Panel pnlAuthorNoticeHeader;
    private Label lblAuthorNotice;
    private Label lblAuthorNoticeCounter;
    private TextBox txtAuthorNotice;
    private Panel pnlDisagreementResolution;
    private Label lblDisagreementResolution;
    private TextBox txtDisagreementResolution;
    private Panel pnlRevisionOptions;
    private TableLayoutPanel tblRevisionMeta;
    private Label lblRevisionScope;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboRevisionScope;
    private Label lblRevisionDue;
    private DateTimePicker dtpRevisionDue;
    private Label lblRereviewRequired;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboRereviewRequired;
    private Panel pnlRereviewInstructions;
    private Label lblRereviewInstructions;
    private TextBox txtRereviewInstructions;

    private TabPage tabHistory;
    private Panel pnlHistoryScroll;
    private Label lblHistoryHeader;
    private DataGridView dgvHistory;
    private DataGridViewTextBoxColumn colHistVersion;
    private DataGridViewTextBoxColumn colHistEditor;
    private DataGridViewTextBoxColumn colHistDate;
    private DataGridViewTextBoxColumn colHistRec;
    private DataGridViewTextBoxColumn colHistStatus;
    private Panel pnlHistoryDetailsCard;
    private Label lblHistoryDetailsTitle;
    private TextBox txtHistoryDetails;

    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterActions;
    private Button btnDecide;
    private Button btnSubmitProposal;
    private Button btnSaveProposal;
    private Button btnCloseFooter;
}
