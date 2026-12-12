namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhBanSua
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
        pnlReturnBanner = new Panel();
        lblReturnNotice = new Label();
        pnlPendingBanner = new Panel();
        lblPendingNotice = new Label();

        pnlScrollContainer = new Panel();
        tblContent = new TableLayoutPanel();

        // Left Card (Dossier Evidence)
        pnlLeftCard = new Panel();
        lblEvidenceTitle = new Label();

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

        // Right Card (Proposal Input)
        pnlRightCard = new Panel();
        lblProposalCardTitle = new Label();
        lblProposalStateBadge = new Label();

        lblRecommendationTitle = new Label();
        cboRecommendation = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboRecommendation.Name = "cboRecommendation";
        cboRecommendation.AccessibleName = "Đề xuất của Biên tập viên";
        cboRecommendation.FirstItemIsPlaceholder = true;

        lblProposalSummaryTitle = new Label();
        txtProposalSummary = new TextBox();
        lblSummaryCounter = new Label();

        // Footer
        pnlFooter = new Panel();
        btnHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        flpFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnSaveProposal = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnSubmit = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSourceReviews).BeginInit();
        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlReturnBanner.SuspendLayout();
        pnlPendingBanner.SuspendLayout();
        pnlScrollContainer.SuspendLayout();
        tblContent.SuspendLayout();
        pnlLeftCard.SuspendLayout();
        flpFileActions.SuspendLayout();
        flpReviewActions.SuspendLayout();
        pnlCheckSummary.SuspendLayout();
        pnlRightCard.SuspendLayout();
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
        lblRoleNotice.ForeColor = Color.FromArgb(71, 85, 105);
        lblRoleNotice.Padding = new Padding(4, 6, 4, 4);
        lblRoleNotice.Margin = new Padding(0, 2, 8, 2);
        lblRoleNotice.Text = "Vai trò: Biên tập viên";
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

        // pnlReturnBanner
        pnlReturnBanner.Dock = DockStyle.Top;
        pnlReturnBanner.AutoSize = true;
        pnlReturnBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReturnBanner.BackColor = Color.FromArgb(255, 241, 242);
        pnlReturnBanner.Padding = new Padding(14, 8, 14, 8);
        pnlReturnBanner.Visible = false;
        pnlReturnBanner.Controls.Add(lblReturnNotice);

        lblReturnNotice.Dock = DockStyle.Top;
        lblReturnNotice.AutoSize = true;
        lblReturnNotice.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblReturnNotice.ForeColor = Color.FromArgb(190, 18, 60);
        lblReturnNotice.Text = "Tờ trình đã bị Tổng biên tập trả lại để bổ sung/chỉnh sửa.";
        lblReturnNotice.UseMnemonic = false;

        // pnlPendingBanner
        pnlPendingBanner.Dock = DockStyle.Top;
        pnlPendingBanner.AutoSize = true;
        pnlPendingBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPendingBanner.BackColor = Color.FromArgb(240, 249, 255);
        pnlPendingBanner.Padding = new Padding(14, 8, 14, 8);
        pnlPendingBanner.Visible = false;
        pnlPendingBanner.Controls.Add(lblPendingNotice);

        lblPendingNotice.Dock = DockStyle.Top;
        lblPendingNotice.AutoSize = true;
        lblPendingNotice.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblPendingNotice.ForeColor = Color.FromArgb(3, 105, 161);
        lblPendingNotice.Text = "Tờ trình đang chờ Tổng biên tập duyệt nên chưa thể sửa.";
        lblPendingNotice.UseMnemonic = false;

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
        // LEFT CARD (Dossier Evidence)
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
        pnlLeftCard.Controls.Add(lblEvidenceTitle);

        // lblEvidenceTitle
        lblEvidenceTitle.Dock = DockStyle.Top;
        lblEvidenceTitle.AutoSize = true;
        lblEvidenceTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblEvidenceTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblEvidenceTitle.Padding = new Padding(0, 0, 0, 8);
        lblEvidenceTitle.Text = "Tài liệu bản sửa:";

        // lblSummaryTitle
        lblSummaryTitle.Dock = DockStyle.Top;
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblSummaryTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblSummaryTitle.Padding = new Padding(0, 4, 0, 4);
        lblSummaryTitle.Text = "Tóm tắt giải trình của tác giả:";

        // txtAuthorSummary
        txtAuthorSummary.Dock = DockStyle.Top;
        txtAuthorSummary.Height = 65;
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
        lblFilesTitle.Text = "File bản đã sửa & tài liệu đính kèm:";

        // dgvFiles
        dgvFiles.Dock = DockStyle.Top;
        dgvFiles.Height = 160;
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
        lblCheckTitle.Text = "Kết quả kiểm tra bản sửa gần nhất:";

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
        txtCheckFindings.Height = 60;
        txtCheckFindings.Multiline = true;
        txtCheckFindings.ReadOnly = true;
        txtCheckFindings.ScrollBars = ScrollBars.Vertical;
        txtCheckFindings.BackColor = Color.White;
        txtCheckFindings.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtCheckFindings.ForeColor = Color.FromArgb(15, 23, 42);

        // =============================================================
        // RIGHT CARD (Proposal Input)
        // =============================================================
        pnlRightCard.Dock = DockStyle.Top;
        pnlRightCard.AutoSize = true;
        pnlRightCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRightCard.BackColor = Color.White;
        pnlRightCard.Padding = new Padding(16);
        pnlRightCard.Margin = new Padding(8, 0, 0, 0);
        pnlRightCard.Controls.Add(lblSummaryCounter);
        pnlRightCard.Controls.Add(txtProposalSummary);
        pnlRightCard.Controls.Add(lblProposalSummaryTitle);
        pnlRightCard.Controls.Add(cboRecommendation);
        pnlRightCard.Controls.Add(lblRecommendationTitle);
        pnlRightCard.Controls.Add(lblProposalStateBadge);
        pnlRightCard.Controls.Add(lblProposalCardTitle);

        // lblProposalCardTitle
        lblProposalCardTitle.Dock = DockStyle.Top;
        lblProposalCardTitle.AutoSize = true;
        lblProposalCardTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblProposalCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblProposalCardTitle.Padding = new Padding(0, 0, 0, 6);
        lblProposalCardTitle.Text = "Nội dung tờ trình gửi Tổng biên tập:";

        // lblProposalStateBadge
        lblProposalStateBadge.Dock = DockStyle.Top;
        lblProposalStateBadge.AutoSize = true;
        lblProposalStateBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblProposalStateBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblProposalStateBadge.Padding = new Padding(0, 0, 0, 8);
        lblProposalStateBadge.Text = "Trạng thái tờ trình: Chưa lập tờ trình";
        lblProposalStateBadge.UseMnemonic = false;

        // lblRecommendationTitle
        lblRecommendationTitle.Dock = DockStyle.Top;
        lblRecommendationTitle.AutoSize = true;
        lblRecommendationTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblRecommendationTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblRecommendationTitle.Padding = new Padding(0, 6, 0, 4);
        lblRecommendationTitle.Text = "Đề xuất của Biên tập viên:";

        // cboRecommendation
        cboRecommendation.Dock = DockStyle.Top;
        cboRecommendation.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboRecommendation.Height = 36;
        cboRecommendation.Margin = new Padding(0, 0, 0, 10);

        // lblProposalSummaryTitle
        lblProposalSummaryTitle.Dock = DockStyle.Top;
        lblProposalSummaryTitle.AutoSize = true;
        lblProposalSummaryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblProposalSummaryTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblProposalSummaryTitle.Padding = new Padding(0, 8, 0, 4);
        lblProposalSummaryTitle.Text = "Nội dung tổng hợp tờ trình:";

        // txtProposalSummary
        txtProposalSummary.Dock = DockStyle.Top;
        txtProposalSummary.Height = 180;
        txtProposalSummary.Multiline = true;
        txtProposalSummary.ScrollBars = ScrollBars.Vertical;
        txtProposalSummary.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtProposalSummary.PlaceholderText = "Tóm tắt bản sửa, kết quả đối chiếu và lý do đề xuất...";

        // lblSummaryCounter
        lblSummaryCounter.Dock = DockStyle.Top;
        lblSummaryCounter.AutoSize = true;
        lblSummaryCounter.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblSummaryCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblSummaryCounter.Padding = new Padding(0, 4, 0, 0);
        lblSummaryCounter.Text = "0 / 4000 ký tự (tối thiểu 10 ký tự)";
        lblSummaryCounter.Visible = false;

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
        btnHistory.Text = "Xem lịch sử tờ trình (0)";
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
        flpFooterActions.Controls.Add(btnSaveProposal);
        flpFooterActions.Controls.Add(btnSubmit);

        // btnSaveProposal
        btnSaveProposal.Text = "Lưu nháp tờ trình";
        btnSaveProposal.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnSaveProposal.FlatStyle = FlatStyle.Flat;
        btnSaveProposal.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSaveProposal.BackColor = Color.White;
        btnSaveProposal.ForeColor = Color.FromArgb(30, 41, 59);
        btnSaveProposal.Padding = new Padding(14, 4, 14, 4);
        btnSaveProposal.Margin = new Padding(0, 0, 8, 0);
        btnSaveProposal.Height = 38;
        btnSaveProposal.AutoSize = true;
        btnSaveProposal.Cursor = Cursors.Hand;

        // btnSubmit
        btnSubmit.Text = "Trình Tổng biên tập";
        btnSubmit.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.BackColor = Color.FromArgb(29, 161, 242);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Padding = new Padding(16, 4, 16, 4);
        btnSubmit.Margin = new Padding(0);
        btnSubmit.Height = 38;
        btnSubmit.AutoSize = true;
        btnSubmit.Cursor = Cursors.Hand;

        // Form
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1240, 800);
        MinimumSize = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lập tờ trình bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlScrollContainer);
        Controls.Add(pnlFooter);
        Controls.Add(pnlPendingBanner);
        Controls.Add(pnlReturnBanner);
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
        pnlReturnBanner.ResumeLayout(false);
        pnlReturnBanner.PerformLayout();
        pnlPendingBanner.ResumeLayout(false);
        pnlPendingBanner.PerformLayout();
        pnlScrollContainer.ResumeLayout(false);
        pnlScrollContainer.PerformLayout();
        tblContent.ResumeLayout(false);
        tblContent.PerformLayout();
        pnlLeftCard.ResumeLayout(false);
        pnlLeftCard.PerformLayout();
        flpFileActions.ResumeLayout(false);
        flpFileActions.PerformLayout();
        flpReviewActions.ResumeLayout(false);
        flpReviewActions.PerformLayout();
        pnlCheckSummary.ResumeLayout(false);
        pnlCheckSummary.PerformLayout();
        pnlRightCard.ResumeLayout(false);
        pnlRightCard.PerformLayout();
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
    private Panel pnlReturnBanner;
    private Label lblReturnNotice;
    private Panel pnlPendingBanner;
    private Label lblPendingNotice;

    private Panel pnlScrollContainer;
    private TableLayoutPanel tblContent;

    private Panel pnlLeftCard;
    private Label lblEvidenceTitle;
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
    private Label lblProposalCardTitle;
    private Label lblProposalStateBadge;
    private Label lblRecommendationTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboRecommendation;
    private Label lblProposalSummaryTitle;
    private TextBox txtProposalSummary;
    private Label lblSummaryCounter;

    private Panel pnlFooter;
    private Button btnHistory;
    private FlowLayoutPanel flpFooterActions;
    private Button btnSaveProposal;
    private Button btnSubmit;
}
