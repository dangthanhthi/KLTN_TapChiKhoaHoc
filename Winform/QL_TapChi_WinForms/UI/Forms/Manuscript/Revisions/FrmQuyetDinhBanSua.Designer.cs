namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmQuyetDinhBanSua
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
        lblRevisionRound = new Label();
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
        pnlStaleBanner = new Panel();
        lblStaleNotice = new Label();
        pnlRereviewNoticeBanner = new Panel();
        lblRereviewNotice = new Label();

        pnlScrollContainer = new Panel();
        tblContent = new TableLayoutPanel();

        // Left Card (Frozen Evidence & BTV Proposal)
        pnlLeftCard = new Panel();
        lblEvidenceHeader = new Label();
        pnlBtvProposalBox = new Panel();
        lblBtvProposalHeader = new Label();
        lblBtvMeta = new Label();
        txtBtvSummary = new TextBox();

        lblSummaryTitle = new Label();
        txtAuthorSummary = new TextBox();

        lblFilesTitle = new Label();
        dgvFiles = new DataGridView();
        colFileName = new DataGridViewTextBoxColumn();
        colFileGroup = new DataGridViewTextBoxColumn();
        colFileKind = new DataGridViewTextBoxColumn();
        colFileSize = new DataGridViewTextBoxColumn();
        flpFileActions = new FlowLayoutPanel();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();

        lblReviewsTitle = new Label();
        dgvSourceReviews = new DataGridView();
        colRevName = new DataGridViewTextBoxColumn();
        colRevDate = new DataGridViewTextBoxColumn();
        colRevRec = new DataGridViewTextBoxColumn();
        flpReviewActions = new FlowLayoutPanel();
        btnViewReview = new QL_TapChi_WinForms.UI.Components.ActionButton();

        lblCheckTitle = new Label();
        pnlCheckSummary = new Panel();
        lblCheckMeta = new Label();
        txtCheckFindings = new TextBox();

        // Right Card (EIC Decision Form)
        pnlRightCard = new Panel();
        lblDecisionCardTitle = new Label();

        lblDecisionSelectTitle = new Label();
        cboDecision = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboDecision.Name = "cboDecision";
        cboDecision.AccessibleName = "Quyết định của Tổng biên tập";
        cboDecision.FirstItemIsPlaceholder = true;

        lblInternalReasonTitle = new Label();
        txtInternalReason = new TextBox();
        lblInternalCounter = new Label();

        pnlAuthorNotice = new Panel();
        lblAuthorNoticeTitle = new Label();
        txtAuthorNotice = new TextBox();
        lblAuthorNoticeCounter = new Label();

        pnlRevisionScope = new Panel();
        lblScopeTitle = new Label();
        flpScope = new FlowLayoutPanel();
        rdoScopeMinor = new RadioButton();
        rdoScopeMajor = new RadioButton();
        lblDueTitle = new Label();
        dtpRevisionDue = new DateTimePicker();
        lblRereviewRequiredTitle = new Label();
        flpRereview = new FlowLayoutPanel();
        rdoRereviewYes = new RadioButton();
        rdoRereviewNo = new RadioButton();

        pnlRereviewInstructions = new Panel();
        lblRereviewInstTitle = new Label();
        txtRereviewInstructions = new TextBox();
        lblRereviewInstCounter = new Label();

        // Footer
        pnlFooter = new Panel();
        btnHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnHistory.Name = "btnHistory";
        flpFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnDecide = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSourceReviews).BeginInit();
        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlStaleBanner.SuspendLayout();
        pnlRereviewNoticeBanner.SuspendLayout();
        pnlScrollContainer.SuspendLayout();
        tblContent.SuspendLayout();
        pnlLeftCard.SuspendLayout();
        pnlBtvProposalBox.SuspendLayout();
        flpFileActions.SuspendLayout();
        flpReviewActions.SuspendLayout();
        pnlCheckSummary.SuspendLayout();
        pnlRightCard.SuspendLayout();
        pnlAuthorNotice.SuspendLayout();
        pnlRevisionScope.SuspendLayout();
        flpScope.SuspendLayout();
        flpRereview.SuspendLayout();
        pnlRereviewInstructions.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterActions.SuspendLayout();
        SuspendLayout();

        // -------------------------------------------------------------
        // HEADER
        // -------------------------------------------------------------
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 14, 20, 10);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(pnlHeaderTop);

        // pnlHeaderTop
        pnlHeaderTop.Dock = DockStyle.Top;
        pnlHeaderTop.AutoSize = true;
        pnlHeaderTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeaderTop.Controls.Add(flpBadges);
        pnlHeaderTop.Controls.Add(flpHeaderButtons);

        // flpBadges
        flpBadges.Dock = DockStyle.Fill;
        flpBadges.AutoSize = true;
        flpBadges.FlowDirection = FlowDirection.LeftToRight;
        flpBadges.Controls.Add(lblArticleCode);
        flpBadges.Controls.Add(lblArticleStatus);
        flpBadges.Controls.Add(lblRevisionRound);
        flpBadges.Controls.Add(lblRoleNotice);

        // lblArticleCode
        lblArticleCode.AutoSize = true;
        lblArticleCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblArticleCode.ForeColor = Color.FromArgb(29, 161, 242);
        lblArticleCode.BackColor = Color.FromArgb(240, 249, 255);
        lblArticleCode.Padding = new Padding(8, 4, 8, 4);
        lblArticleCode.Margin = new Padding(0, 2, 8, 2);
        lblArticleCode.Text = "—";
        lblArticleCode.UseMnemonic = false;

        // lblArticleStatus
        lblArticleStatus.AutoSize = true;
        lblArticleStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblArticleStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblArticleStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblArticleStatus.Padding = new Padding(8, 4, 8, 4);
        lblArticleStatus.Margin = new Padding(0, 2, 8, 2);
        lblArticleStatus.Text = "—";
        lblArticleStatus.UseMnemonic = false;

        // lblRevisionRound
        lblRevisionRound.AutoSize = true;
        lblRevisionRound.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRevisionRound.ForeColor = Color.FromArgb(3, 105, 161);
        lblRevisionRound.BackColor = Color.FromArgb(224, 242, 254);
        lblRevisionRound.Padding = new Padding(8, 4, 8, 4);
        lblRevisionRound.Margin = new Padding(0, 2, 8, 2);
        lblRevisionRound.Text = "Bản sửa số — · Nhận xét vòng —";
        lblRevisionRound.UseMnemonic = false;

        // lblRoleNotice
        lblRoleNotice.AutoSize = true;
        lblRoleNotice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleNotice.ForeColor = Color.FromArgb(14, 116, 144);
        lblRoleNotice.BackColor = Color.FromArgb(207, 250, 254);
        lblRoleNotice.Padding = new Padding(8, 4, 8, 4);
        lblRoleNotice.Margin = new Padding(0, 2, 8, 2);
        lblRoleNotice.Text = "Tổng biên tập";
        lblRoleNotice.UseMnemonic = false;

        // flpHeaderButtons
        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnClose);

        btnReload.Text = "Tải lại";
        btnReload.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.BackColor = Color.White;
        btnReload.ForeColor = Color.FromArgb(30, 41, 59);
        btnReload.Padding = new Padding(10, 3, 10, 3);
        btnReload.Margin = new Padding(4, 0, 4, 0);
        btnReload.Height = 36;
        btnReload.AutoSize = true;
        btnReload.Cursor = Cursors.Hand;

        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Padding = new Padding(12, 3, 12, 3);
        btnClose.Margin = new Padding(4, 0, 0, 0);
        btnClose.Height = 36;
        btnClose.AutoSize = true;
        btnClose.Cursor = Cursors.Hand;

        // lblArticleTitle
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 8, 0, 4);
        lblArticleTitle.Text = "Đang tải tiêu đề bài báo...";
        lblArticleTitle.UseMnemonic = false;

        // -------------------------------------------------------------
        // BANNERS
        // -------------------------------------------------------------
        // pnlRecoveryBanner
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
        pnlRecoveryBanner.Padding = new Padding(14, 8, 14, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryNotice);

        lblRecoveryNotice.Dock = DockStyle.Fill;
        lblRecoveryNotice.AutoSize = true;
        lblRecoveryNotice.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblRecoveryNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryNotice.Text = "Chưa xác nhận kết quả. Bấm 'Thử lại' để gửi lại yêu cầu này.";

        btnRetry.Dock = DockStyle.Right;
        btnRetry.Text = "Thử lại";
        btnRetry.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.Padding = new Padding(14, 4, 14, 4);
        btnRetry.Height = 32;
        btnRetry.AutoSize = true;
        btnRetry.Cursor = Cursors.Hand;

        // pnlOutcomeBanner
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = System.Drawing.Color.White;
        pnlOutcomeBanner.Padding = new Padding(14, 8, 14, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Text = "Đã ghi nhận quyết định.";

        // pnlErrorBanner
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 226, 226);
        pnlErrorBanner.Padding = new Padding(14, 8, 14, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblErrorMessage.ForeColor = Color.FromArgb(185, 28, 28);
        lblErrorMessage.Text = "Lỗi xử lý.";

        // pnlStaleBanner
        pnlStaleBanner.Dock = DockStyle.Top;
        pnlStaleBanner.AutoSize = true;
        pnlStaleBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlStaleBanner.BackColor = Color.FromArgb(254, 242, 242);
        pnlStaleBanner.Padding = new Padding(14, 8, 14, 8);
        pnlStaleBanner.Visible = false;
        pnlStaleBanner.Controls.Add(lblStaleNotice);

        lblStaleNotice.Dock = DockStyle.Top;
        lblStaleNotice.AutoSize = true;
        lblStaleNotice.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblStaleNotice.ForeColor = Color.FromArgb(185, 28, 28);
        lblStaleNotice.Text = "Hồ sơ đã đổi so với lúc trình. Chỉ có thể trả lại Biên tập viên để bổ sung, chưa thể ra quyết định.";
        lblStaleNotice.UseMnemonic = false;

        // pnlRereviewNoticeBanner
        pnlRereviewNoticeBanner.Dock = DockStyle.Top;
        pnlRereviewNoticeBanner.AutoSize = true;
        pnlRereviewNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRereviewNoticeBanner.BackColor = Color.FromArgb(240, 249, 255);
        pnlRereviewNoticeBanner.Padding = new Padding(14, 8, 14, 8);
        pnlRereviewNoticeBanner.Visible = false;
        pnlRereviewNoticeBanner.Controls.Add(lblRereviewNotice);

        lblRereviewNotice.Dock = DockStyle.Top;
        lblRereviewNotice.AutoSize = true;
        lblRereviewNotice.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblRereviewNotice.ForeColor = Color.FromArgb(3, 105, 161);
        lblRereviewNotice.Text = "Quyết định của vòng trước yêu cầu tái phản biện đối với bài báo này.";
        lblRereviewNotice.UseMnemonic = false;

        // -------------------------------------------------------------
        // SCROLL CONTAINER & MAIN CONTENT
        // -------------------------------------------------------------
        pnlScrollContainer.Dock = DockStyle.Fill;
        pnlScrollContainer.AutoScroll = true;
        pnlScrollContainer.Padding = new Padding(16, 12, 16, 12);
        pnlScrollContainer.Controls.Add(tblContent);

        // tblContent
        tblContent.Dock = DockStyle.Top;
        tblContent.AutoSize = true;
        tblContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblContent.ColumnCount = 2;
        tblContent.RowCount = 1;
        tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblContent.Controls.Add(pnlLeftCard, 0, 0);
        tblContent.Controls.Add(pnlRightCard, 1, 0);

        // =============================================================
        // LEFT CARD (Frozen Evidence & BTV Proposal)
        // =============================================================
        pnlLeftCard.Dock = DockStyle.Top;
        pnlLeftCard.AutoSize = true;
        pnlLeftCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLeftCard.BackColor = Color.White;
        pnlLeftCard.Padding = new Padding(16);
        pnlLeftCard.Margin = new Padding(0, 0, 8, 0);
        pnlLeftCard.Controls.Add(pnlCheckSummary);
        pnlLeftCard.Controls.Add(lblCheckTitle);
        pnlLeftCard.Controls.Add(flpReviewActions);
        pnlLeftCard.Controls.Add(dgvSourceReviews);
        pnlLeftCard.Controls.Add(lblReviewsTitle);
        pnlLeftCard.Controls.Add(flpFileActions);
        pnlLeftCard.Controls.Add(dgvFiles);
        pnlLeftCard.Controls.Add(lblFilesTitle);
        pnlLeftCard.Controls.Add(txtAuthorSummary);
        pnlLeftCard.Controls.Add(lblSummaryTitle);
        pnlLeftCard.Controls.Add(pnlBtvProposalBox);
        pnlLeftCard.Controls.Add(lblEvidenceHeader);

        // lblEvidenceHeader
        lblEvidenceHeader.Dock = DockStyle.Top;
        lblEvidenceHeader.AutoSize = true;
        lblEvidenceHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblEvidenceHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblEvidenceHeader.Padding = new Padding(0, 0, 0, 8);
        lblEvidenceHeader.Text = "Tài liệu Biên tập viên đã trình:";

        // pnlBtvProposalBox
        pnlBtvProposalBox.Dock = DockStyle.Top;
        pnlBtvProposalBox.AutoSize = true;
        pnlBtvProposalBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBtvProposalBox.BackColor = Color.FromArgb(240, 249, 255);
        pnlBtvProposalBox.Padding = new Padding(12);
        pnlBtvProposalBox.Margin = new Padding(0, 0, 0, 8);
        pnlBtvProposalBox.Controls.Add(txtBtvSummary);
        pnlBtvProposalBox.Controls.Add(lblBtvMeta);
        pnlBtvProposalBox.Controls.Add(lblBtvProposalHeader);

        lblBtvProposalHeader.Dock = DockStyle.Top;
        lblBtvProposalHeader.AutoSize = true;
        lblBtvProposalHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblBtvProposalHeader.ForeColor = Color.FromArgb(3, 105, 161);
        lblBtvProposalHeader.Padding = new Padding(0, 0, 0, 2);
        lblBtvProposalHeader.Text = "Tờ trình của Biên tập viên:";

        lblBtvMeta.Dock = DockStyle.Top;
        lblBtvMeta.AutoSize = true;
        lblBtvMeta.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblBtvMeta.ForeColor = Color.FromArgb(71, 85, 105);
        lblBtvMeta.Padding = new Padding(0, 0, 0, 6);
        lblBtvMeta.Text = "Biên tập viên: — · Thời điểm: — · Đề xuất: —";
        lblBtvMeta.UseMnemonic = false;

        txtBtvSummary.Dock = DockStyle.Top;
        txtBtvSummary.Height = 75;
        txtBtvSummary.Multiline = true;
        txtBtvSummary.ReadOnly = true;
        txtBtvSummary.ScrollBars = ScrollBars.Vertical;
        txtBtvSummary.BackColor = Color.White;
        txtBtvSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtBtvSummary.ForeColor = Color.FromArgb(15, 23, 42);

        // lblSummaryTitle
        lblSummaryTitle.Dock = DockStyle.Top;
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblSummaryTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblSummaryTitle.Padding = new Padding(0, 6, 0, 4);
        lblSummaryTitle.Text = "Tóm tắt giải trình của tác giả:";

        // txtAuthorSummary
        txtAuthorSummary.Dock = DockStyle.Top;
        txtAuthorSummary.Height = 60;
        txtAuthorSummary.Multiline = true;
        txtAuthorSummary.ReadOnly = true;
        txtAuthorSummary.ScrollBars = ScrollBars.Vertical;
        txtAuthorSummary.BackColor = Color.FromArgb(248, 250, 252);
        txtAuthorSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtAuthorSummary.ForeColor = Color.FromArgb(30, 41, 59);
        txtAuthorSummary.Margin = new Padding(0, 0, 0, 8);

        // lblFilesTitle
        lblFilesTitle.Dock = DockStyle.Top;
        lblFilesTitle.AutoSize = true;
        lblFilesTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblFilesTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblFilesTitle.Padding = new Padding(0, 6, 0, 4);
        lblFilesTitle.Text = "File bản sửa đã lưu trong tờ trình:";

        // dgvFiles
        dgvFiles.Dock = DockStyle.Top;
        dgvFiles.Height = 150;
        dgvFiles.BackgroundColor = Color.White;
        dgvFiles.BorderStyle = BorderStyle.FixedSingle;
        dgvFiles.AllowUserToAddRows = false;
        dgvFiles.AllowUserToDeleteRows = false;
        dgvFiles.AllowUserToResizeRows = false;
        dgvFiles.ReadOnly = true;
        dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFiles.MultiSelect = false;
        dgvFiles.RowHeadersVisible = false;
        dgvFiles.Columns.AddRange(new DataGridViewColumn[] {
            colFileName, colFileGroup, colFileKind, colFileSize
        });

        colFileName.HeaderText = "Tên file";
        colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileName.MinimumWidth = 120;

        colFileGroup.HeaderText = "Nhóm vai trò";
        colFileGroup.Width = 110;

        colFileKind.HeaderText = "Loại file";
        colFileKind.Width = 80;

        colFileSize.HeaderText = "Dung lượng";
        colFileSize.Width = 85;

        // flpFileActions
        flpFileActions.Dock = DockStyle.Top;
        flpFileActions.AutoSize = true;
        flpFileActions.Padding = new Padding(0, 4, 0, 8);
        flpFileActions.Controls.Add(btnOpenFile);
        flpFileActions.Controls.Add(btnDownloadFile);

        btnOpenFile.Text = "Mở file";
        btnOpenFile.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFile.BackColor = Color.White;
        btnOpenFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpenFile.Padding = new Padding(10, 2, 10, 2);
        btnOpenFile.Margin = new Padding(0, 0, 6, 0);
        btnOpenFile.Height = 32;
        btnOpenFile.AutoSize = true;
        btnOpenFile.Cursor = Cursors.Hand;

        btnDownloadFile.Text = "Tải về";
        btnDownloadFile.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFile.BackColor = Color.White;
        btnDownloadFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadFile.Padding = new Padding(10, 2, 10, 2);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Height = 32;
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Cursor = Cursors.Hand;

        // lblReviewsTitle
        lblReviewsTitle.Dock = DockStyle.Top;
        lblReviewsTitle.AutoSize = true;
        lblReviewsTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblReviewsTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblReviewsTitle.Padding = new Padding(0, 6, 0, 4);
        lblReviewsTitle.Text = "Phiếu nhận xét của vòng trước:";

        // dgvSourceReviews
        dgvSourceReviews.Dock = DockStyle.Top;
        dgvSourceReviews.Height = 110;
        dgvSourceReviews.BackgroundColor = Color.White;
        dgvSourceReviews.BorderStyle = BorderStyle.FixedSingle;
        dgvSourceReviews.AllowUserToAddRows = false;
        dgvSourceReviews.AllowUserToDeleteRows = false;
        dgvSourceReviews.AllowUserToResizeRows = false;
        dgvSourceReviews.ReadOnly = true;
        dgvSourceReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSourceReviews.MultiSelect = false;
        dgvSourceReviews.RowHeadersVisible = false;
        dgvSourceReviews.Columns.AddRange(new DataGridViewColumn[] {
            colRevName, colRevDate, colRevRec
        });

        colRevName.HeaderText = "Chuyên gia";
        colRevName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevName.MinimumWidth = 120;

        colRevDate.HeaderText = "Ngày nộp";
        colRevDate.Width = 100;

        colRevRec.HeaderText = "Kiến nghị";
        colRevRec.Width = 120;

        // flpReviewActions
        flpReviewActions.Dock = DockStyle.Top;
        flpReviewActions.AutoSize = true;
        flpReviewActions.Padding = new Padding(0, 4, 0, 8);
        flpReviewActions.Controls.Add(btnViewReview);

        btnViewReview.Text = "Xem nhận xét chi tiết";
        btnViewReview.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnViewReview.FlatStyle = FlatStyle.Flat;
        btnViewReview.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnViewReview.BackColor = Color.White;
        btnViewReview.ForeColor = Color.FromArgb(30, 41, 59);
        btnViewReview.Padding = new Padding(10, 2, 10, 2);
        btnViewReview.Margin = new Padding(0);
        btnViewReview.Height = 32;
        btnViewReview.AutoSize = true;
        btnViewReview.Cursor = Cursors.Hand;

        // lblCheckTitle
        lblCheckTitle.Dock = DockStyle.Top;
        lblCheckTitle.AutoSize = true;
        lblCheckTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblCheckTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblCheckTitle.Padding = new Padding(0, 6, 0, 4);
        lblCheckTitle.Text = "Biên bản kiểm tra bản sửa đính kèm tờ trình:";

        // pnlCheckSummary
        pnlCheckSummary.Dock = DockStyle.Top;
        pnlCheckSummary.AutoSize = true;
        pnlCheckSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCheckSummary.BackColor = Color.FromArgb(248, 250, 252);
        pnlCheckSummary.Padding = new Padding(10);
        pnlCheckSummary.Controls.Add(txtCheckFindings);
        pnlCheckSummary.Controls.Add(lblCheckMeta);

        lblCheckMeta.Dock = DockStyle.Top;
        lblCheckMeta.AutoSize = true;
        lblCheckMeta.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblCheckMeta.ForeColor = Color.FromArgb(3, 105, 161);
        lblCheckMeta.Padding = new Padding(0, 0, 0, 4);
        lblCheckMeta.Text = "Người đối chiếu: — · Kết luận: —";
        lblCheckMeta.UseMnemonic = false;

        txtCheckFindings.Dock = DockStyle.Top;
        txtCheckFindings.Height = 55;
        txtCheckFindings.Multiline = true;
        txtCheckFindings.ReadOnly = true;
        txtCheckFindings.ScrollBars = ScrollBars.Vertical;
        txtCheckFindings.BackColor = Color.White;
        txtCheckFindings.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtCheckFindings.ForeColor = Color.FromArgb(15, 23, 42);

        // =============================================================
        // RIGHT CARD (EIC Decision Form)
        // =============================================================
        pnlRightCard.Dock = DockStyle.Top;
        pnlRightCard.AutoSize = true;
        pnlRightCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRightCard.BackColor = Color.White;
        pnlRightCard.Padding = new Padding(16);
        pnlRightCard.Margin = new Padding(8, 0, 0, 0);
        pnlRightCard.Controls.Add(pnlRereviewInstructions);
        pnlRightCard.Controls.Add(pnlRevisionScope);
        pnlRightCard.Controls.Add(pnlAuthorNotice);
        pnlRightCard.Controls.Add(lblInternalCounter);
        pnlRightCard.Controls.Add(txtInternalReason);
        pnlRightCard.Controls.Add(lblInternalReasonTitle);
        pnlRightCard.Controls.Add(cboDecision);
        pnlRightCard.Controls.Add(lblDecisionSelectTitle);
        pnlRightCard.Controls.Add(lblDecisionCardTitle);

        // lblDecisionCardTitle
        lblDecisionCardTitle.Dock = DockStyle.Top;
        lblDecisionCardTitle.AutoSize = true;
        lblDecisionCardTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblDecisionCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDecisionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblDecisionCardTitle.Text = "Quyết định của Tổng biên tập:";

        // lblDecisionSelectTitle
        lblDecisionSelectTitle.Dock = DockStyle.Top;
        lblDecisionSelectTitle.AutoSize = true;
        lblDecisionSelectTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblDecisionSelectTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblDecisionSelectTitle.Padding = new Padding(0, 4, 0, 4);
        lblDecisionSelectTitle.Text = "Lựa chọn quyết định:";

        // cboDecision
        cboDecision.Dock = DockStyle.Top;
        cboDecision.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboDecision.Height = 36;
        cboDecision.Margin = new Padding(0, 0, 0, 10);

        // lblInternalReasonTitle
        lblInternalReasonTitle.Dock = DockStyle.Top;
        lblInternalReasonTitle.AutoSize = true;
        lblInternalReasonTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblInternalReasonTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblInternalReasonTitle.Padding = new Padding(0, 8, 0, 4);
        lblInternalReasonTitle.Text = "Căn cứ nội bộ & Chỉ đạo:";

        // txtInternalReason
        txtInternalReason.Dock = DockStyle.Top;
        txtInternalReason.Height = 85;
        txtInternalReason.Multiline = true;
        txtInternalReason.ScrollBars = ScrollBars.Vertical;
        txtInternalReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtInternalReason.PlaceholderText = "Nhập căn cứ, lý do hoặc chỉ đạo nội bộ...";

        // lblInternalCounter
        lblInternalCounter.Dock = DockStyle.Top;
        lblInternalCounter.AutoSize = true;
        lblInternalCounter.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblInternalCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblInternalCounter.Padding = new Padding(0, 2, 0, 8);
        lblInternalCounter.Text = "0 / 4000 ký tự (tối thiểu 10 ký tự)";
        lblInternalCounter.Visible = false;

        // pnlAuthorNotice
        pnlAuthorNotice.Dock = DockStyle.Top;
        pnlAuthorNotice.AutoSize = true;
        pnlAuthorNotice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorNotice.Visible = false;
        pnlAuthorNotice.Controls.Add(lblAuthorNoticeCounter);
        pnlAuthorNotice.Controls.Add(txtAuthorNotice);
        pnlAuthorNotice.Controls.Add(lblAuthorNoticeTitle);

        lblAuthorNoticeTitle.Dock = DockStyle.Top;
        lblAuthorNoticeTitle.AutoSize = true;
        lblAuthorNoticeTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblAuthorNoticeTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblAuthorNoticeTitle.Padding = new Padding(0, 4, 0, 4);
        lblAuthorNoticeTitle.Text = "Nội dung quyết định gửi tác giả:";

        txtAuthorNotice.Dock = DockStyle.Top;
        txtAuthorNotice.Height = 75;
        txtAuthorNotice.Multiline = true;
        txtAuthorNotice.ScrollBars = ScrollBars.Vertical;
        txtAuthorNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAuthorNotice.PlaceholderText = "Nhập nội dung thông báo gửi tác giả...";

        lblAuthorNoticeCounter.Dock = DockStyle.Top;
        lblAuthorNoticeCounter.AutoSize = true;
        lblAuthorNoticeCounter.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblAuthorNoticeCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblAuthorNoticeCounter.Padding = new Padding(0, 2, 0, 8);
        lblAuthorNoticeCounter.Text = "0 / 2000 ký tự (tối thiểu 10 ký tự)";
        lblAuthorNoticeCounter.Visible = false;

        // pnlRevisionScope
        pnlRevisionScope.Dock = DockStyle.Top;
        pnlRevisionScope.AutoSize = true;
        pnlRevisionScope.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRevisionScope.BackColor = Color.FromArgb(248, 250, 252);
        pnlRevisionScope.Padding = new Padding(12);
        pnlRevisionScope.Margin = new Padding(0, 4, 0, 8);
        pnlRevisionScope.Visible = false;
        pnlRevisionScope.Controls.Add(flpRereview);
        pnlRevisionScope.Controls.Add(lblRereviewRequiredTitle);
        pnlRevisionScope.Controls.Add(dtpRevisionDue);
        pnlRevisionScope.Controls.Add(lblDueTitle);
        pnlRevisionScope.Controls.Add(flpScope);
        pnlRevisionScope.Controls.Add(lblScopeTitle);

        lblScopeTitle.Dock = DockStyle.Top;
        lblScopeTitle.AutoSize = true;
        lblScopeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblScopeTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblScopeTitle.Padding = new Padding(0, 0, 0, 4);
        lblScopeTitle.Text = "Phạm vi chỉnh sửa yêu cầu:";

        flpScope.Dock = DockStyle.Top;
        flpScope.AutoSize = true;
        flpScope.FlowDirection = FlowDirection.LeftToRight;
        flpScope.Controls.Add(rdoScopeMinor);
        flpScope.Controls.Add(rdoScopeMajor);
        flpScope.Padding = new Padding(0, 0, 0, 6);

        rdoScopeMinor.Text = "Chỉnh sửa nhỏ";
        rdoScopeMinor.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        rdoScopeMinor.AutoSize = true;
        rdoScopeMinor.Margin = new Padding(0, 0, 16, 0);

        rdoScopeMajor.Text = "Chỉnh sửa lớn";
        rdoScopeMajor.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        rdoScopeMajor.AutoSize = true;

        lblDueTitle.Dock = DockStyle.Top;
        lblDueTitle.AutoSize = true;
        lblDueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDueTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblDueTitle.Padding = new Padding(0, 4, 0, 4);
        lblDueTitle.Text = "Hạn nộp bản sửa:";

        dtpRevisionDue.Dock = DockStyle.Top;
        dtpRevisionDue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        dtpRevisionDue.Format = DateTimePickerFormat.Custom;
        dtpRevisionDue.CustomFormat = "dd/MM/yyyy";
        dtpRevisionDue.Margin = new Padding(0, 0, 0, 6);

        lblRereviewRequiredTitle.Dock = DockStyle.Top;
        lblRereviewRequiredTitle.AutoSize = true;
        lblRereviewRequiredTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRereviewRequiredTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblRereviewRequiredTitle.Padding = new Padding(0, 6, 0, 4);
        lblRereviewRequiredTitle.Text = "Yêu cầu tái phản biện sau khi nhận bản sửa:";

        flpRereview.Dock = DockStyle.Top;
        flpRereview.AutoSize = true;
        flpRereview.FlowDirection = FlowDirection.LeftToRight;
        flpRereview.Controls.Add(rdoRereviewYes);
        flpRereview.Controls.Add(rdoRereviewNo);

        rdoRereviewYes.Text = "Có";
        rdoRereviewYes.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        rdoRereviewYes.AutoSize = true;
        rdoRereviewYes.Margin = new Padding(0, 0, 16, 0);

        rdoRereviewNo.Text = "Không";
        rdoRereviewNo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        rdoRereviewNo.AutoSize = true;

        // pnlRereviewInstructions
        pnlRereviewInstructions.Dock = DockStyle.Top;
        pnlRereviewInstructions.AutoSize = true;
        pnlRereviewInstructions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRereviewInstructions.Visible = false;
        pnlRereviewInstructions.Controls.Add(lblRereviewInstCounter);
        pnlRereviewInstructions.Controls.Add(txtRereviewInstructions);
        pnlRereviewInstructions.Controls.Add(lblRereviewInstTitle);

        lblRereviewInstTitle.Dock = DockStyle.Top;
        lblRereviewInstTitle.AutoSize = true;
        lblRereviewInstTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblRereviewInstTitle.ForeColor = Color.FromArgb(3, 105, 161);
        lblRereviewInstTitle.Padding = new Padding(0, 4, 0, 4);
        lblRereviewInstTitle.Text = "Phạm vi & Chỉ đạo tái phản biện:";

        txtRereviewInstructions.Dock = DockStyle.Top;
        txtRereviewInstructions.Height = 75;
        txtRereviewInstructions.Multiline = true;
        txtRereviewInstructions.ScrollBars = ScrollBars.Vertical;
        txtRereviewInstructions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtRereviewInstructions.PlaceholderText = "Nhập phạm vi, yêu cầu hoặc chỉ đạo cụ thể cho vòng tái phản biện...";

        lblRereviewInstCounter.Dock = DockStyle.Top;
        lblRereviewInstCounter.AutoSize = true;
        lblRereviewInstCounter.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblRereviewInstCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblRereviewInstCounter.Padding = new Padding(0, 2, 0, 8);
        lblRereviewInstCounter.Text = "0 / 4000 ký tự (tối thiểu 10 ký tự)";
        lblRereviewInstCounter.Visible = false;

        // -------------------------------------------------------------
        // FOOTER
        // -------------------------------------------------------------
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
        pnlFooter.Padding = new Padding(20, 9, 20, 9);
        pnlFooter.Controls.Add(flpFooterActions);
        pnlFooter.Controls.Add(btnHistory);

        // btnHistory
        btnHistory.Dock = DockStyle.Left;
        btnHistory.Text = "Xem lịch sử tờ trình & quyết định (0)";
        btnHistory.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnHistory.BackColor = Color.White;
        btnHistory.ForeColor = Color.FromArgb(51, 65, 85);
        btnHistory.Padding = new Padding(12, 3, 12, 3);
        btnHistory.Height = 38;
        btnHistory.AutoSize = true;
        btnHistory.Cursor = Cursors.Hand;

        // flpFooterActions
        flpFooterActions.Dock = DockStyle.Right;
        flpFooterActions.AutoSize = true;
        flpFooterActions.FlowDirection = FlowDirection.LeftToRight;
        flpFooterActions.Controls.Add(btnDecide);

        // btnDecide
        btnDecide.Text = "Lưu quyết định của Tổng biên tập";
        btnDecide.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        btnDecide.FlatStyle = FlatStyle.Flat;
        btnDecide.FlatAppearance.BorderSize = 0;
        btnDecide.BackColor = Color.FromArgb(29, 161, 242);
        btnDecide.ForeColor = Color.White;
        btnDecide.Padding = new Padding(16, 4, 16, 4);
        btnDecide.Margin = new Padding(0);
        btnDecide.Height = 38;
        btnDecide.AutoSize = true;
        btnDecide.Cursor = Cursors.Hand;

        // Form
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1240, 800);
        MinimumSize = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ra quyết định bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlScrollContainer);
        Controls.Add(pnlFooter);
        Controls.Add(pnlRereviewNoticeBanner);
        Controls.Add(pnlStaleBanner);
        Controls.Add(pnlErrorBanner);
        Controls.Add(pnlOutcomeBanner);
        Controls.Add(pnlRecoveryBanner);
        Controls.Add(pnlHeader);

        ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvSourceReviews).EndInit();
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
        pnlStaleBanner.ResumeLayout(false);
        pnlStaleBanner.PerformLayout();
        pnlRereviewNoticeBanner.ResumeLayout(false);
        pnlRereviewNoticeBanner.PerformLayout();
        pnlScrollContainer.ResumeLayout(false);
        pnlScrollContainer.PerformLayout();
        tblContent.ResumeLayout(false);
        tblContent.PerformLayout();
        pnlLeftCard.ResumeLayout(false);
        pnlLeftCard.PerformLayout();
        pnlBtvProposalBox.ResumeLayout(false);
        pnlBtvProposalBox.PerformLayout();
        flpFileActions.ResumeLayout(false);
        flpFileActions.PerformLayout();
        flpReviewActions.ResumeLayout(false);
        flpReviewActions.PerformLayout();
        pnlCheckSummary.ResumeLayout(false);
        pnlCheckSummary.PerformLayout();
        pnlRightCard.ResumeLayout(false);
        pnlRightCard.PerformLayout();
        pnlAuthorNotice.ResumeLayout(false);
        pnlAuthorNotice.PerformLayout();
        pnlRevisionScope.ResumeLayout(false);
        pnlRevisionScope.PerformLayout();
        flpScope.ResumeLayout(false);
        flpScope.PerformLayout();
        flpRereview.ResumeLayout(false);
        flpRereview.PerformLayout();
        pnlRereviewInstructions.ResumeLayout(false);
        pnlRereviewInstructions.PerformLayout();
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
    private Label lblRevisionRound;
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
    private Panel pnlStaleBanner;
    private Label lblStaleNotice;
    private Panel pnlRereviewNoticeBanner;
    private Label lblRereviewNotice;

    private Panel pnlScrollContainer;
    private TableLayoutPanel tblContent;

    private Panel pnlLeftCard;
    private Label lblEvidenceHeader;
    private Panel pnlBtvProposalBox;
    private Label lblBtvProposalHeader;
    private Label lblBtvMeta;
    private TextBox txtBtvSummary;

    private Label lblSummaryTitle;
    private TextBox txtAuthorSummary;
    private Label lblFilesTitle;
    private DataGridView dgvFiles;
    private DataGridViewTextBoxColumn colFileName;
    private DataGridViewTextBoxColumn colFileGroup;
    private DataGridViewTextBoxColumn colFileKind;
    private DataGridViewTextBoxColumn colFileSize;
    private FlowLayoutPanel flpFileActions;
    private Button btnOpenFile;
    private Button btnDownloadFile;
    private Label lblReviewsTitle;
    private DataGridView dgvSourceReviews;
    private DataGridViewTextBoxColumn colRevName;
    private DataGridViewTextBoxColumn colRevDate;
    private DataGridViewTextBoxColumn colRevRec;
    private FlowLayoutPanel flpReviewActions;
    private Button btnViewReview;
    private Label lblCheckTitle;
    private Panel pnlCheckSummary;
    private Label lblCheckMeta;
    private TextBox txtCheckFindings;

    private Panel pnlRightCard;
    private Label lblDecisionCardTitle;
    private Label lblDecisionSelectTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboDecision;
    private Label lblInternalReasonTitle;
    private TextBox txtInternalReason;
    private Label lblInternalCounter;

    private Panel pnlAuthorNotice;
    private Label lblAuthorNoticeTitle;
    private TextBox txtAuthorNotice;
    private Label lblAuthorNoticeCounter;

    private Panel pnlRevisionScope;
    private Label lblScopeTitle;
    private FlowLayoutPanel flpScope;
    private RadioButton rdoScopeMinor;
    private RadioButton rdoScopeMajor;
    private Label lblDueTitle;
    private DateTimePicker dtpRevisionDue;
    private Label lblRereviewRequiredTitle;
    private FlowLayoutPanel flpRereview;
    private RadioButton rdoRereviewYes;
    private RadioButton rdoRereviewNo;

    private Panel pnlRereviewInstructions;
    private Label lblRereviewInstTitle;
    private TextBox txtRereviewInstructions;
    private Label lblRereviewInstCounter;

    private Panel pnlFooter;
    private Button btnHistory;
    private FlowLayoutPanel flpFooterActions;
    private Button btnDecide;
}
