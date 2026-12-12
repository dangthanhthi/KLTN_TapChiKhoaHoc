namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmKiemTraBanSua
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
        lblReceivedAt = new Label();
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
        pnlMissingBanner = new Panel();
        lblMissingNotice = new Label();
        pnlNextStepBanner = new Panel();
        lblNextStep = new Label();

        pnlScrollContainer = new Panel();
        tblContent = new TableLayoutPanel();

        // Left Card
        pnlLeftCard = new Panel();
        lblFilesHeader = new Label();
        flpFileFilters = new FlowLayoutPanel();
        btnFileFilterCurrent = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnFileFilterAll = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnFileFilterHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        dgvFiles = new DataGridView();
        colFileName = new DataGridViewTextBoxColumn();
        colFileGroup = new DataGridViewTextBoxColumn();
        colFileKind = new DataGridViewTextBoxColumn();
        colFileRound = new DataGridViewTextBoxColumn();
        colFileSize = new DataGridViewTextBoxColumn();
        flpFileActions = new FlowLayoutPanel();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        pnlPinnedSummary = new Panel();
        lblPinnedTitle = new Label();
        flpPinnedBadges = new FlowLayoutPanel();
        lblPinnedClean = new Label();
        lblPinnedResponse = new Label();
        lblPinnedTracked = new Label();
        lblPinnedPrevious = new Label();

        // Right Card
        pnlRightCard = new Panel();
        lblSummaryHeader = new Label();
        txtAuthorSummary = new TextBox();

        lblSourceReviewsHeader = new Label();
        dgvSourceReviews = new DataGridView();
        colRevName = new DataGridViewTextBoxColumn();
        colRevDate = new DataGridViewTextBoxColumn();
        colRevRecommendation = new DataGridViewTextBoxColumn();
        flpReviewActions = new FlowLayoutPanel();
        btnViewReview = new QL_TapChi_WinForms.UI.Components.ActionButton();

        lblDecisionsHeader = new Label();
        txtDecisions = new TextBox();

        pnlCheckSection = new Panel();
        lblCheckSectionTitle = new Label();
        chkFilesChecked = new CheckBox();
        chkResponseChecked = new CheckBox();
        chkCommentsCompared = new CheckBox();
        lblOutcomeTitle = new Label();
        cboOutcome = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboOutcome.Name = "cboOutcome";
        cboOutcome.AccessibleName = "Kết luận đối chiếu";
        cboOutcome.FirstItemIsPlaceholder = true;
        lblFindingsTitle = new Label();
        txtFindings = new TextBox();
        lblFindingsCounter = new Label();

        // Footer
        pnlFooter = new Panel();
        btnViewHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        flpFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnSaveCheck = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnSaveAndOpenProposal = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenProposal = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSourceReviews).BeginInit();
        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlMissingBanner.SuspendLayout();
        pnlNextStepBanner.SuspendLayout();
        pnlScrollContainer.SuspendLayout();
        tblContent.SuspendLayout();
        pnlLeftCard.SuspendLayout();
        flpFileFilters.SuspendLayout();
        flpFileActions.SuspendLayout();
        pnlPinnedSummary.SuspendLayout();
        flpPinnedBadges.SuspendLayout();
        pnlRightCard.SuspendLayout();
        flpReviewActions.SuspendLayout();
        pnlCheckSection.SuspendLayout();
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
        pnlHeaderTop.AutoSize = false;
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
        flpBadges.Controls.Add(lblReceivedAt);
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
        lblRevisionRound.Text = "Bản sửa: — · Vòng nhận xét: —";
        lblRevisionRound.UseMnemonic = false;

        // lblReceivedAt
        lblReceivedAt.AutoSize = true;
        lblReceivedAt.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblReceivedAt.ForeColor = Color.FromArgb(71, 85, 105);
        lblReceivedAt.Padding = new Padding(4, 6, 4, 4);
        lblReceivedAt.Margin = new Padding(0, 2, 8, 2);
        lblReceivedAt.Text = "Ngày nhận: —";
        lblReceivedAt.UseMnemonic = false;

        // lblRoleNotice
        lblRoleNotice.AutoSize = true;
        lblRoleNotice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleNotice.Padding = new Padding(4, 6, 4, 4);
        lblRoleNotice.Margin = new Padding(0, 2, 8, 2);
        lblRoleNotice.Text = "";
        lblRoleNotice.Visible = false;
        lblRoleNotice.UseMnemonic = false;

        // flpHeaderButtons
        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnClose);

        // btnReload
        btnReload.Name = "btnReload";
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

        // btnClose
        btnClose.Name = "btnClose";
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
        lblArticleTitle.Name = "lblArticleTitle";
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 8, 0, 4);
        lblArticleTitle.Text = "Đang tải tiêu đề bản thảo...";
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
        lblRecoveryNotice.Text = "Chưa xác nhận kết quả lưu. Bấm 'Thử lại' để gửi lại yêu cầu này.";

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
        lblOutcomeMessage.Text = "Đã ghi nhận.";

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

        // pnlMissingBanner
        pnlMissingBanner.Dock = DockStyle.Top;
        pnlMissingBanner.AutoSize = true;
        pnlMissingBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlMissingBanner.BackColor = Color.FromArgb(254, 242, 242);
        pnlMissingBanner.Padding = new Padding(14, 6, 14, 6);
        pnlMissingBanner.Visible = false;
        pnlMissingBanner.Controls.Add(lblMissingNotice);

        lblMissingNotice.Dock = DockStyle.Top;
        lblMissingNotice.AutoSize = true;
        lblMissingNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMissingNotice.ForeColor = Color.FromArgb(153, 27, 27);
        lblMissingNotice.Text = "Bản sửa còn thiếu một số mục cần xác minh.";

        // pnlNextStepBanner
        pnlNextStepBanner.Dock = DockStyle.Top;
        pnlNextStepBanner.AutoSize = true;
        pnlNextStepBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNextStepBanner.BackColor = Color.FromArgb(240, 249, 255);
        pnlNextStepBanner.Padding = new Padding(14, 6, 14, 6);
        pnlNextStepBanner.Controls.Add(lblNextStep);

        lblNextStep.Dock = DockStyle.Top;
        lblNextStep.AutoSize = true;
        lblNextStep.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNextStep.ForeColor = Color.FromArgb(3, 105, 161);
        lblNextStep.Text = "Bước tiếp theo: Đối chiếu file bản sửa, bản giải trình và phiếu phản biện để lưu kết quả.";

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
        tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51F));
        tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49F));
        tblContent.Controls.Add(pnlLeftCard, 0, 0);
        tblContent.Controls.Add(pnlRightCard, 1, 0);

        // =============================================================
        // LEFT CARD (Files)
        // =============================================================
        pnlLeftCard.Dock = DockStyle.Top;
        pnlLeftCard.AutoSize = true;
        pnlLeftCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLeftCard.BackColor = Color.White;
        pnlLeftCard.Padding = new Padding(16);
        pnlLeftCard.Margin = new Padding(0, 0, 8, 0);
        pnlLeftCard.Controls.Add(pnlPinnedSummary);
        pnlLeftCard.Controls.Add(flpFileActions);
        pnlLeftCard.Controls.Add(dgvFiles);
        pnlLeftCard.Controls.Add(flpFileFilters);
        pnlLeftCard.Controls.Add(lblFilesHeader);

        // lblFilesHeader
        lblFilesHeader.Dock = DockStyle.Top;
        lblFilesHeader.AutoSize = true;
        lblFilesHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblFilesHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblFilesHeader.Padding = new Padding(0, 0, 0, 8);
        lblFilesHeader.Text = "Bản đã sửa và file đính kèm:";

        // flpFileFilters
        flpFileFilters.Dock = DockStyle.Top;
        flpFileFilters.AutoSize = true;
        flpFileFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFileFilters.WrapContents = false;
        flpFileFilters.Padding = new Padding(0, 0, 0, 8);
        flpFileFilters.Controls.Add(btnFileFilterCurrent);
        flpFileFilters.Controls.Add(btnFileFilterAll);
        flpFileFilters.Controls.Add(btnFileFilterHistory);

        btnFileFilterCurrent.Text = "Bản sửa hiện tại";
        btnFileFilterAll.Text = "Tất cả file";
        btnFileFilterHistory.Text = "Lịch sử file";

        btnFileFilterCurrent.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnFileFilterCurrent.FlatStyle = FlatStyle.Flat;
        btnFileFilterCurrent.FlatAppearance.BorderSize = 1;
        btnFileFilterCurrent.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFileFilterCurrent.BackColor = Color.FromArgb(248, 250, 252);
        btnFileFilterCurrent.ForeColor = Color.FromArgb(51, 65, 85);
        btnFileFilterCurrent.Padding = new Padding(8, 2, 8, 2);
        btnFileFilterCurrent.Margin = new Padding(0, 0, 6, 0);
        btnFileFilterCurrent.Height = 32;
        btnFileFilterCurrent.AutoSize = true;
        btnFileFilterCurrent.Cursor = Cursors.Hand;
        btnFileFilterAll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnFileFilterAll.FlatStyle = FlatStyle.Flat;
        btnFileFilterAll.FlatAppearance.BorderSize = 1;
        btnFileFilterAll.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFileFilterAll.BackColor = Color.FromArgb(248, 250, 252);
        btnFileFilterAll.ForeColor = Color.FromArgb(51, 65, 85);
        btnFileFilterAll.Padding = new Padding(8, 2, 8, 2);
        btnFileFilterAll.Margin = new Padding(0, 0, 6, 0);
        btnFileFilterAll.Height = 32;
        btnFileFilterAll.AutoSize = true;
        btnFileFilterAll.Cursor = Cursors.Hand;
        btnFileFilterHistory.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnFileFilterHistory.FlatStyle = FlatStyle.Flat;
        btnFileFilterHistory.FlatAppearance.BorderSize = 1;
        btnFileFilterHistory.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFileFilterHistory.BackColor = Color.FromArgb(248, 250, 252);
        btnFileFilterHistory.ForeColor = Color.FromArgb(51, 65, 85);
        btnFileFilterHistory.Padding = new Padding(8, 2, 8, 2);
        btnFileFilterHistory.Margin = new Padding(0, 0, 6, 0);
        btnFileFilterHistory.Height = 32;
        btnFileFilterHistory.AutoSize = true;
        btnFileFilterHistory.Cursor = Cursors.Hand;

        // dgvFiles
        dgvFiles.Dock = DockStyle.Top;
        dgvFiles.Height = 300;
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
            colFileName, colFileGroup, colFileKind, colFileRound, colFileSize
        });

        colFileName.HeaderText = "Tên file";
        colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFileName.MinimumWidth = 140;

        colFileGroup.HeaderText = "Loại tài liệu";
        colFileGroup.Width = 120;

        colFileKind.HeaderText = "Loại file";
        colFileKind.Width = 90;

        colFileRound.HeaderText = "Vòng";
        colFileRound.Width = 55;

        colFileSize.HeaderText = "Dung lượng";
        colFileSize.Width = 90;

        // flpFileActions
        flpFileActions.Dock = DockStyle.Top;
        flpFileActions.AutoSize = true;
        flpFileActions.Padding = new Padding(0, 8, 0, 8);
        flpFileActions.Controls.Add(btnOpenFile);
        flpFileActions.Controls.Add(btnDownloadFile);

        // btnOpenFile
        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Text = "Mở file";
        btnOpenFile.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFile.BackColor = Color.White;
        btnOpenFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpenFile.Padding = new Padding(12, 3, 12, 3);
        btnOpenFile.Margin = new Padding(0, 0, 8, 0);
        btnOpenFile.Height = 36;
        btnOpenFile.AutoSize = true;
        btnOpenFile.Cursor = Cursors.Hand;

        // btnDownloadFile
        btnDownloadFile.Name = "btnDownloadFile";
        btnDownloadFile.Text = "Tải về máy";
        btnDownloadFile.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFile.BackColor = Color.White;
        btnDownloadFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadFile.Padding = new Padding(12, 3, 12, 3);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Height = 36;
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Cursor = Cursors.Hand;

        // pnlPinnedSummary
        pnlPinnedSummary.Dock = DockStyle.Top;
        pnlPinnedSummary.AutoSize = true;
        pnlPinnedSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPinnedSummary.BackColor = Color.FromArgb(248, 250, 252);
        pnlPinnedSummary.Padding = new Padding(12, 10, 12, 10);
        pnlPinnedSummary.Margin = new Padding(0, 4, 0, 0);
        pnlPinnedSummary.Controls.Add(flpPinnedBadges);
        pnlPinnedSummary.Controls.Add(lblPinnedTitle);

        lblPinnedTitle.Dock = DockStyle.Top;
        lblPinnedTitle.AutoSize = true;
        lblPinnedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPinnedTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblPinnedTitle.Padding = new Padding(0, 0, 0, 6);
        lblPinnedTitle.Text = "Các file của lần nộp này:";

        flpPinnedBadges.Dock = DockStyle.Top;
        flpPinnedBadges.AutoSize = true;
        flpPinnedBadges.FlowDirection = FlowDirection.LeftToRight;
        lblPinnedClean.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        flpPinnedBadges.Controls.Add(lblPinnedClean);
        lblPinnedResponse.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        flpPinnedBadges.Controls.Add(lblPinnedResponse);
        lblPinnedTracked.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        flpPinnedBadges.Controls.Add(lblPinnedTracked);
        lblPinnedPrevious.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        flpPinnedBadges.Controls.Add(lblPinnedPrevious);

        lblPinnedClean.AutoSize = true;
        lblPinnedClean.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblPinnedClean.BackColor = Color.White;
        lblPinnedClean.ForeColor = Color.FromArgb(71, 85, 105);
        lblPinnedClean.Padding = new Padding(6, 3, 6, 3);
        lblPinnedClean.Margin = new Padding(0, 0, 6, 4);
        lblPinnedClean.UseMnemonic = false;
        lblPinnedResponse.AutoSize = true;
        lblPinnedResponse.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblPinnedResponse.BackColor = Color.White;
        lblPinnedResponse.ForeColor = Color.FromArgb(71, 85, 105);
        lblPinnedResponse.Padding = new Padding(6, 3, 6, 3);
        lblPinnedResponse.Margin = new Padding(0, 0, 6, 4);
        lblPinnedResponse.UseMnemonic = false;
        lblPinnedTracked.AutoSize = true;
        lblPinnedTracked.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblPinnedTracked.BackColor = Color.White;
        lblPinnedTracked.ForeColor = Color.FromArgb(71, 85, 105);
        lblPinnedTracked.Padding = new Padding(6, 3, 6, 3);
        lblPinnedTracked.Margin = new Padding(0, 0, 6, 4);
        lblPinnedTracked.UseMnemonic = false;
        lblPinnedPrevious.AutoSize = true;
        lblPinnedPrevious.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblPinnedPrevious.BackColor = Color.White;
        lblPinnedPrevious.ForeColor = Color.FromArgb(71, 85, 105);
        lblPinnedPrevious.Padding = new Padding(6, 3, 6, 3);
        lblPinnedPrevious.Margin = new Padding(0, 0, 6, 4);
        lblPinnedPrevious.UseMnemonic = false;

        lblPinnedClean.Text = "Bản đã sửa: —";
        lblPinnedResponse.Text = "Giải trình: —";
        lblPinnedTracked.Text = "Bản đánh dấu chỗ sửa: —";
        lblPinnedPrevious.Text = "Bản cũ: —";

        // =============================================================
        // RIGHT CARD (Author Summary, Reviews, Checks)
        // =============================================================
        pnlRightCard.Dock = DockStyle.Top;
        pnlRightCard.AutoSize = true;
        pnlRightCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRightCard.BackColor = Color.White;
        pnlRightCard.Padding = new Padding(16);
        pnlRightCard.Margin = new Padding(8, 0, 0, 0);
        pnlRightCard.Controls.Add(pnlCheckSection);
        pnlRightCard.Controls.Add(txtDecisions);
        pnlRightCard.Controls.Add(lblDecisionsHeader);
        pnlRightCard.Controls.Add(flpReviewActions);
        pnlRightCard.Controls.Add(dgvSourceReviews);
        pnlRightCard.Controls.Add(lblSourceReviewsHeader);
        pnlRightCard.Controls.Add(txtAuthorSummary);
        pnlRightCard.Controls.Add(lblSummaryHeader);

        // lblSummaryHeader
        lblSummaryHeader.Dock = DockStyle.Top;
        lblSummaryHeader.AutoSize = true;
        lblSummaryHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblSummaryHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblSummaryHeader.Padding = new Padding(0, 0, 0, 4);
        lblSummaryHeader.Text = "Tóm tắt giải trình của tác giả:";

        // txtAuthorSummary
        txtAuthorSummary.Dock = DockStyle.Top;
        txtAuthorSummary.Height = 72;
        txtAuthorSummary.Multiline = true;
        txtAuthorSummary.ReadOnly = true;
        txtAuthorSummary.ScrollBars = ScrollBars.Vertical;
        txtAuthorSummary.BackColor = Color.FromArgb(248, 250, 252);
        txtAuthorSummary.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAuthorSummary.ForeColor = Color.FromArgb(30, 41, 59);
        txtAuthorSummary.Margin = new Padding(0, 0, 0, 10);

        // lblSourceReviewsHeader
        lblSourceReviewsHeader.Dock = DockStyle.Top;
        lblSourceReviewsHeader.AutoSize = true;
        lblSourceReviewsHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblSourceReviewsHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblSourceReviewsHeader.Padding = new Padding(0, 8, 0, 4);
        lblSourceReviewsHeader.Text = "Phiếu nhận xét của vòng trước:";

        // dgvSourceReviews
        dgvSourceReviews.Dock = DockStyle.Top;
        dgvSourceReviews.Height = 130;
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
            colRevName, colRevDate, colRevRecommendation
        });

        colRevName.HeaderText = "Chuyên gia";
        colRevName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRevName.MinimumWidth = 130;

        colRevDate.HeaderText = "Ngày nộp";
        colRevDate.Width = 110;

        colRevRecommendation.HeaderText = "Kiến nghị";
        colRevRecommendation.Width = 130;

        // flpReviewActions
        flpReviewActions.Dock = DockStyle.Top;
        flpReviewActions.AutoSize = true;
        flpReviewActions.Padding = new Padding(0, 4, 0, 8);
        flpReviewActions.Controls.Add(btnViewReview);

        // btnViewReview
        btnViewReview.Name = "btnViewReview";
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

        // lblDecisionsHeader
        lblDecisionsHeader.Dock = DockStyle.Top;
        lblDecisionsHeader.AutoSize = true;
        lblDecisionsHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblDecisionsHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblDecisionsHeader.Padding = new Padding(0, 8, 0, 4);
        lblDecisionsHeader.Text = "Yêu cầu sửa đổi đã ghi nhận:";

        // txtDecisions
        txtDecisions.Dock = DockStyle.Top;
        txtDecisions.Height = 56;
        txtDecisions.Multiline = true;
        txtDecisions.ReadOnly = true;
        txtDecisions.ScrollBars = ScrollBars.Vertical;
        txtDecisions.BackColor = Color.FromArgb(248, 250, 252);
        txtDecisions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtDecisions.ForeColor = Color.FromArgb(30, 41, 59);
        txtDecisions.Margin = new Padding(0, 0, 0, 10);

        // -------------------------------------------------------------
        // pnlCheckSection (Checklist & Input card)
        // -------------------------------------------------------------
        pnlCheckSection.Dock = DockStyle.Top;
        pnlCheckSection.AutoSize = true;
        pnlCheckSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCheckSection.BackColor = Color.FromArgb(240, 249, 255);
        pnlCheckSection.Padding = new Padding(14);
        pnlCheckSection.Margin = new Padding(0, 10, 0, 0);
        pnlCheckSection.Controls.Add(lblFindingsCounter);
        pnlCheckSection.Controls.Add(txtFindings);
        pnlCheckSection.Controls.Add(lblFindingsTitle);
        pnlCheckSection.Controls.Add(cboOutcome);
        pnlCheckSection.Controls.Add(lblOutcomeTitle);
        pnlCheckSection.Controls.Add(chkCommentsCompared);
        pnlCheckSection.Controls.Add(chkResponseChecked);
        pnlCheckSection.Controls.Add(chkFilesChecked);
        pnlCheckSection.Controls.Add(lblCheckSectionTitle);

        // lblCheckSectionTitle
        lblCheckSectionTitle.Dock = DockStyle.Top;
        lblCheckSectionTitle.AutoSize = true;
        lblCheckSectionTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblCheckSectionTitle.ForeColor = Color.FromArgb(3, 105, 161);
        lblCheckSectionTitle.Padding = new Padding(0, 0, 0, 8);
        lblCheckSectionTitle.Text = "Đối chiếu nội dung & Lưu kết quả:";

        // chkFilesChecked
        chkFilesChecked.Dock = DockStyle.Top;
        chkFilesChecked.AutoSize = true;
        chkFilesChecked.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        chkFilesChecked.ForeColor = Color.FromArgb(15, 23, 42);
        chkFilesChecked.Padding = new Padding(0, 2, 0, 4);
        chkFilesChecked.Text = "Đã kiểm tra bản đã sửa và file đính kèm";

        // chkResponseChecked
        chkResponseChecked.Dock = DockStyle.Top;
        chkResponseChecked.AutoSize = true;
        chkResponseChecked.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        chkResponseChecked.ForeColor = Color.FromArgb(15, 23, 42);
        chkResponseChecked.Padding = new Padding(0, 2, 0, 4);
        chkResponseChecked.Text = "Đã kiểm tra bản giải trình / tiếp thu ý kiến tác giả";

        // chkCommentsCompared
        chkCommentsCompared.Dock = DockStyle.Top;
        chkCommentsCompared.AutoSize = true;
        chkCommentsCompared.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        chkCommentsCompared.ForeColor = Color.FromArgb(15, 23, 42);
        chkCommentsCompared.Padding = new Padding(0, 2, 0, 8);
        chkCommentsCompared.Text = "Đã đối chiếu nhận xét chuyên gia với nội dung đã sửa";

        // lblOutcomeTitle
        lblOutcomeTitle.Dock = DockStyle.Top;
        lblOutcomeTitle.AutoSize = true;
        lblOutcomeTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblOutcomeTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblOutcomeTitle.Padding = new Padding(0, 4, 0, 4);
        lblOutcomeTitle.Text = "Kết quả kiểm tra:";

        // cboOutcome
        cboOutcome.Dock = DockStyle.Top;
        cboOutcome.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboOutcome.Height = 36;
        cboOutcome.Margin = new Padding(0, 0, 0, 8);

        // lblFindingsTitle
        lblFindingsTitle.Dock = DockStyle.Top;
        lblFindingsTitle.AutoSize = true;
        lblFindingsTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblFindingsTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblFindingsTitle.Padding = new Padding(0, 8, 0, 4);
        lblFindingsTitle.Text = "Nhận xét & ghi chú đối chiếu:";

        // txtFindings
        txtFindings.Dock = DockStyle.Top;
        txtFindings.Height = 72;
        txtFindings.Multiline = true;
        txtFindings.ScrollBars = ScrollBars.Vertical;
        txtFindings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtFindings.PlaceholderText = "Nhập nhận xét cụ thể về kết quả đối chiếu bản sửa...";

        // lblFindingsCounter
        lblFindingsCounter.Dock = DockStyle.Top;
        lblFindingsCounter.AutoSize = true;
        lblFindingsCounter.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblFindingsCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblFindingsCounter.Padding = new Padding(0, 2, 0, 0);
        lblFindingsCounter.Text = "0 / 4000 ký tự (tối thiểu 10 ký tự)";
        lblFindingsCounter.Visible = false;

        // -------------------------------------------------------------
        // FOOTER
        // -------------------------------------------------------------
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
        pnlFooter.Padding = new Padding(20, 9, 20, 9);
        pnlFooter.Controls.Add(flpFooterActions);
        pnlFooter.Controls.Add(btnViewHistory);

        // btnViewHistory
        btnViewHistory.Dock = DockStyle.Left;
        btnViewHistory.Text = "Xem lịch sử kiểm tra (0)";
        btnViewHistory.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnViewHistory.FlatStyle = FlatStyle.Flat;
        btnViewHistory.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnViewHistory.BackColor = Color.White;
        btnViewHistory.ForeColor = Color.FromArgb(51, 65, 85);
        btnViewHistory.Padding = new Padding(12, 3, 12, 3);
        btnViewHistory.Height = 40;
        btnViewHistory.AutoSize = true;
        btnViewHistory.Cursor = Cursors.Hand;

        // flpFooterActions
        flpFooterActions.Dock = DockStyle.Right;
        flpFooterActions.AutoSize = true;
        flpFooterActions.FlowDirection = FlowDirection.LeftToRight;
        flpFooterActions.Controls.Add(btnSaveCheck);
        flpFooterActions.Controls.Add(btnSaveAndOpenProposal);
        flpFooterActions.Controls.Add(btnOpenProposal);
        btnSaveAndOpenProposal.Name = "btnSaveAndOpenProposal";
        btnSaveAndOpenProposal.Text = "Lưu và lập tờ trình";
        btnSaveAndOpenProposal.AutoSize = true;
        btnSaveAndOpenProposal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSaveAndOpenProposal.Padding = new Padding(14, 4, 14, 4);
        btnSaveAndOpenProposal.Enabled = false;
        btnOpenProposal.Name = "btnOpenProposal";
        btnOpenProposal.Text = "Lập tờ trình bản sửa";
        btnOpenProposal.AutoSize = true;
        btnOpenProposal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenProposal.Padding = new Padding(14, 4, 14, 4);
        btnOpenProposal.Enabled = false;

        // btnSaveCheck
        btnSaveCheck.Name = "btnSaveCheck";
        btnSaveCheck.Text = "Lưu kết quả đối chiếu";
        btnSaveCheck.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnSaveCheck.FlatStyle = FlatStyle.Flat;
        btnSaveCheck.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSaveCheck.BackColor = Color.White;
        btnSaveCheck.ForeColor = Color.FromArgb(30, 41, 59);
        btnSaveCheck.Padding = new Padding(16, 4, 16, 4);
        btnSaveCheck.Margin = new Padding(0);
        btnSaveCheck.Height = 40;
        btnSaveCheck.AutoSize = true;
        btnSaveCheck.Cursor = Cursors.Hand;

        // -------------------------------------------------------------
        // FORM SETUP
        // -------------------------------------------------------------
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1240, 800);
        MinimumSize = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kiểm tra bản sửa của tác giả · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlScrollContainer);
        Controls.Add(pnlFooter);
        Controls.Add(pnlNextStepBanner);
        Controls.Add(pnlMissingBanner);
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
        pnlMissingBanner.ResumeLayout(false);
        pnlMissingBanner.PerformLayout();
        pnlNextStepBanner.ResumeLayout(false);
        pnlNextStepBanner.PerformLayout();
        pnlScrollContainer.ResumeLayout(false);
        pnlScrollContainer.PerformLayout();
        tblContent.ResumeLayout(false);
        tblContent.PerformLayout();
        pnlLeftCard.ResumeLayout(false);
        pnlLeftCard.PerformLayout();
        flpFileFilters.ResumeLayout(false);
        flpFileFilters.PerformLayout();
        flpFileActions.ResumeLayout(false);
        flpFileActions.PerformLayout();
        pnlPinnedSummary.ResumeLayout(false);
        pnlPinnedSummary.PerformLayout();
        flpPinnedBadges.ResumeLayout(false);
        flpPinnedBadges.PerformLayout();
        pnlRightCard.ResumeLayout(false);
        pnlRightCard.PerformLayout();
        flpReviewActions.ResumeLayout(false);
        flpReviewActions.PerformLayout();
        pnlCheckSection.ResumeLayout(false);
        pnlCheckSection.PerformLayout();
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
    private Label lblReceivedAt;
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
    private Panel pnlMissingBanner;
    private Label lblMissingNotice;
    private Panel pnlNextStepBanner;
    private Label lblNextStep;

    private Panel pnlScrollContainer;
    private TableLayoutPanel tblContent;

    private Panel pnlLeftCard;
    private Label lblFilesHeader;
    private FlowLayoutPanel flpFileFilters;
    private Button btnFileFilterCurrent;
    private Button btnFileFilterAll;
    private Button btnFileFilterHistory;
    private DataGridView dgvFiles;
    private DataGridViewTextBoxColumn colFileName;
    private DataGridViewTextBoxColumn colFileGroup;
    private DataGridViewTextBoxColumn colFileKind;
    private DataGridViewTextBoxColumn colFileRound;
    private DataGridViewTextBoxColumn colFileSize;
    private FlowLayoutPanel flpFileActions;
    private Button btnOpenFile;
    private Button btnDownloadFile;
    private Panel pnlPinnedSummary;
    private Label lblPinnedTitle;
    private FlowLayoutPanel flpPinnedBadges;
    private Label lblPinnedClean;
    private Label lblPinnedResponse;
    private Label lblPinnedTracked;
    private Label lblPinnedPrevious;

    private Panel pnlRightCard;
    private Label lblSummaryHeader;
    private TextBox txtAuthorSummary;
    private Label lblSourceReviewsHeader;
    private DataGridView dgvSourceReviews;
    private DataGridViewTextBoxColumn colRevName;
    private DataGridViewTextBoxColumn colRevDate;
    private DataGridViewTextBoxColumn colRevRecommendation;
    private FlowLayoutPanel flpReviewActions;
    private Button btnViewReview;
    private Label lblDecisionsHeader;
    private TextBox txtDecisions;

    private Panel pnlCheckSection;
    private Label lblCheckSectionTitle;
    private CheckBox chkFilesChecked;
    private CheckBox chkResponseChecked;
    private CheckBox chkCommentsCompared;
    private Label lblOutcomeTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboOutcome;
    private Label lblFindingsTitle;
    private TextBox txtFindings;
    private Label lblFindingsCounter;

    private Panel pnlFooter;
    private Button btnViewHistory;
    private FlowLayoutPanel flpFooterActions;
    private Button btnSaveCheck;
    private Button btnSaveAndOpenProposal;
    private Button btnOpenProposal;
}
