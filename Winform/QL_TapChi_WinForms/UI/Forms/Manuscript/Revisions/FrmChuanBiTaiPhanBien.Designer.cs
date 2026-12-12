namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiTaiPhanBien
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
        lblRoundTransition = new Label();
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

        pnlScrollContainer = new Panel();
        pnlCardsContainer = new Panel();

        // Card 1: EIC Instructions
        pnlInstructionsCard = new Panel();
        pnlInstructionsHeader = new Panel();
        lblInstructionsTitle = new Label();
        lblInstructionsTime = new Label();
        txtInstructions = new TextBox();

        // Card 2: Source Files
        pnlSourceFilesCard = new Panel();
        lblSourceFilesTitle = new Label();
        lblSourceFilesSubtitle = new Label();
        dgvSourceFiles = new DataGridView();
        colSrcKey = new DataGridViewTextBoxColumn();
        colSrcName = new DataGridViewTextBoxColumn();
        colSrcKind = new DataGridViewTextBoxColumn();
        colSrcSize = new DataGridViewTextBoxColumn();
        flpSourceActions = new FlowLayoutPanel();
        btnOpenSourceFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadSourceFile = new QL_TapChi_WinForms.UI.Components.ActionButton();

        // Card 3: Saved Package Files
        pnlPackageFilesCard = new Panel();
        lblPackageFilesTitle = new Label();
        lblPackageFilesMeta = new Label();
        dgvPackageFiles = new DataGridView();
        colPkgKey = new DataGridViewTextBoxColumn();
        colPkgName = new DataGridViewTextBoxColumn();
        colPkgKind = new DataGridViewTextBoxColumn();
        colPkgSize = new DataGridViewTextBoxColumn();
        flpPackageActions = new FlowLayoutPanel();
        btnOpenPackageFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadPackageFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnRepreparePackage = new QL_TapChi_WinForms.UI.Components.ActionButton();

        // Card 4: Prepare Anonymous Package Input
        pnlPrepareCard = new Panel();
        lblPrepareTitle = new Label();
        lblPrepareSubtitle = new Label();

        tblFilePickers = new TableLayoutPanel();
        lblManuscriptLabel = new Label();
        pnlManuscriptPicker = new Panel();
        txtManuscriptPath = new TextBox();
        btnBrowseManuscript = new QL_TapChi_WinForms.UI.Components.ActionButton();

        lblResponseLabel = new Label();
        pnlResponsePicker = new Panel();
        txtResponsePath = new TextBox();
        btnBrowseResponse = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlCheckboxes = new Panel();
        lblChecklistTitle = new Label();
        chkAuthorsRemoved = new CheckBox();
        chkMetadataRemoved = new CheckBox();
        chkResponseAnonymized = new CheckBox();
        chkContentMatched = new CheckBox();

        // Footer
        pnlFooter = new Panel();
        lblFooterHint = new Label();
        flpFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnSavePackage = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvSourceFiles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPackageFiles).BeginInit();
        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlNoticeBanner.SuspendLayout();
        pnlScrollContainer.SuspendLayout();
        pnlCardsContainer.SuspendLayout();
        pnlInstructionsCard.SuspendLayout();
        pnlInstructionsHeader.SuspendLayout();
        pnlSourceFilesCard.SuspendLayout();
        flpSourceActions.SuspendLayout();
        pnlPackageFilesCard.SuspendLayout();
        flpPackageActions.SuspendLayout();
        pnlPrepareCard.SuspendLayout();
        tblFilePickers.SuspendLayout();
        pnlManuscriptPicker.SuspendLayout();
        pnlResponsePicker.SuspendLayout();
        pnlCheckboxes.SuspendLayout();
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
        flpBadges.Controls.Add(lblRoundTransition);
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

        // lblRoundTransition
        lblRoundTransition.AutoSize = true;
        lblRoundTransition.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoundTransition.ForeColor = Color.FromArgb(3, 105, 161);
        lblRoundTransition.BackColor = Color.FromArgb(224, 242, 254);
        lblRoundTransition.Padding = new Padding(8, 4, 8, 4);
        lblRoundTransition.Margin = new Padding(0, 0, 8, 4);
        lblRoundTransition.Text = "Nhận xét vòng — → Tái phản biện vòng —";
        lblRoundTransition.UseMnemonic = false;

        // lblStageBadge
        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Margin = new Padding(0, 0, 8, 4);
        lblStageBadge.Text = "Đang chuẩn bị";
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
        lblRecoveryNotice.Text = "Chưa xác nhận kết quả lưu bộ file. Bấm 'Thử lại' để kiểm tra lại yêu cầu này.";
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
        lblOutcomeMessage.Text = "Đã lưu bộ file ẩn danh thành công.";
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
        lblNoticeBannerText.Text = "Thông báo trạng thái bộ file.";
        lblNoticeBannerText.UseMnemonic = false;

        // pnlScrollContainer
        pnlScrollContainer.Dock = DockStyle.Fill;
        pnlScrollContainer.AutoScroll = true;
        pnlScrollContainer.Padding = new Padding(16, 12, 16, 12);
        pnlScrollContainer.Controls.Add(pnlCardsContainer);

        // pnlCardsContainer (vertical flow of cards)
        pnlCardsContainer.Dock = DockStyle.Top;
        pnlCardsContainer.AutoSize = true;
        pnlCardsContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCardsContainer.Controls.Add(pnlPrepareCard);
        pnlCardsContainer.Controls.Add(pnlPackageFilesCard);
        pnlCardsContainer.Controls.Add(pnlSourceFilesCard);
        pnlCardsContainer.Controls.Add(pnlInstructionsCard);

        // Card 1: EIC Instructions Card
        pnlInstructionsCard.Dock = DockStyle.Top;
        pnlInstructionsCard.AutoSize = true;
        pnlInstructionsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlInstructionsCard.BackColor = Color.White;
        pnlInstructionsCard.Padding = new Padding(14);
        pnlInstructionsCard.Margin = new Padding(0, 0, 0, 12);
        pnlInstructionsCard.Controls.Add(txtInstructions);
        pnlInstructionsCard.Controls.Add(pnlInstructionsHeader);

        pnlInstructionsHeader.Dock = DockStyle.Top;
        pnlInstructionsHeader.AutoSize = true;
        pnlInstructionsHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlInstructionsHeader.Margin = new Padding(0, 0, 0, 6);
        pnlInstructionsHeader.Controls.Add(lblInstructionsTime);
        pnlInstructionsHeader.Controls.Add(lblInstructionsTitle);

        lblInstructionsTitle.Dock = DockStyle.Left;
        lblInstructionsTitle.AutoSize = true;
        lblInstructionsTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblInstructionsTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblInstructionsTitle.Text = "Yêu cầu của Tổng biên tập:";

        lblInstructionsTime.Dock = DockStyle.Right;
        lblInstructionsTime.AutoSize = true;
        lblInstructionsTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblInstructionsTime.ForeColor = Color.FromArgb(100, 116, 139);
        lblInstructionsTime.Text = "";
        lblInstructionsTime.UseMnemonic = false;

        txtInstructions.Dock = DockStyle.Top;
        txtInstructions.Height = 65;
        txtInstructions.Multiline = true;
        txtInstructions.ReadOnly = true;
        txtInstructions.ScrollBars = ScrollBars.Vertical;
        txtInstructions.BackColor = Color.FromArgb(248, 250, 252);
        txtInstructions.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtInstructions.ForeColor = Color.FromArgb(15, 23, 42);
        txtInstructions.Margin = new Padding(0, 4, 0, 0);

        // Card 2: Source Files Card
        pnlSourceFilesCard.Dock = DockStyle.Top;
        pnlSourceFilesCard.AutoSize = true;
        pnlSourceFilesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSourceFilesCard.BackColor = Color.White;
        pnlSourceFilesCard.Padding = new Padding(14);
        pnlSourceFilesCard.Margin = new Padding(0, 10, 0, 12);
        pnlSourceFilesCard.Controls.Add(flpSourceActions);
        pnlSourceFilesCard.Controls.Add(dgvSourceFiles);
        pnlSourceFilesCard.Controls.Add(lblSourceFilesSubtitle);
        pnlSourceFilesCard.Controls.Add(lblSourceFilesTitle);

        lblSourceFilesTitle.Dock = DockStyle.Top;
        lblSourceFilesTitle.AutoSize = true;
        lblSourceFilesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblSourceFilesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblSourceFilesTitle.Text = "File đối chiếu:";

        lblSourceFilesSubtitle.Dock = DockStyle.Top;
        lblSourceFilesSubtitle.AutoSize = true;
        lblSourceFilesSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSourceFilesSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSourceFilesSubtitle.Padding = new Padding(0, 2, 0, 6);
        lblSourceFilesSubtitle.Text = "Bản đã sửa và bản giải trình gốc từ tác giả";

        dgvSourceFiles.Dock = DockStyle.Top;
        dgvSourceFiles.Height = 90;
        dgvSourceFiles.AllowUserToAddRows = false;
        dgvSourceFiles.AllowUserToDeleteRows = false;
        dgvSourceFiles.ReadOnly = true;
        dgvSourceFiles.MultiSelect = false;
        dgvSourceFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSourceFiles.BackgroundColor = Color.White;
        dgvSourceFiles.BorderStyle = BorderStyle.FixedSingle;
        dgvSourceFiles.Columns.AddRange(new DataGridViewColumn[] { colSrcKey, colSrcName, colSrcKind, colSrcSize });

        colSrcKey.Visible = false;
        colSrcKey.Name = "colSrcKey";
        colSrcKey.HeaderText = "Key";

        colSrcName.Name = "colSrcName";
        colSrcName.HeaderText = "Tên file";
        colSrcName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colSrcName.FillWeight = 55F;

        colSrcKind.Name = "colSrcKind";
        colSrcKind.HeaderText = "Phân loại";
        colSrcKind.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colSrcKind.FillWeight = 25F;

        colSrcSize.Name = "colSrcSize";
        colSrcSize.HeaderText = "Dung lượng";
        colSrcSize.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colSrcSize.FillWeight = 20F;

        flpSourceActions.Dock = DockStyle.Top;
        flpSourceActions.AutoSize = true;
        flpSourceActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpSourceActions.Padding = new Padding(0, 6, 0, 0);
        flpSourceActions.Controls.Add(btnOpenSourceFile);
        flpSourceActions.Controls.Add(btnDownloadSourceFile);

        btnOpenSourceFile.Name = "btnOpenSourceFile";
        btnOpenSourceFile.Text = "Mở file nguồn";
        btnOpenSourceFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnOpenSourceFile.FlatStyle = FlatStyle.Flat;
        btnOpenSourceFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenSourceFile.BackColor = Color.White;
        btnOpenSourceFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpenSourceFile.Padding = new Padding(10, 3, 10, 3);
        btnOpenSourceFile.Margin = new Padding(0, 0, 8, 0);
        btnOpenSourceFile.Height = 30;
        btnOpenSourceFile.AutoSize = true;
        btnOpenSourceFile.Cursor = Cursors.Hand;
        btnOpenSourceFile.Enabled = false;

        btnDownloadSourceFile.Name = "btnDownloadSourceFile";
        btnDownloadSourceFile.Text = "Tải file nguồn";
        btnDownloadSourceFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnDownloadSourceFile.FlatStyle = FlatStyle.Flat;
        btnDownloadSourceFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadSourceFile.BackColor = Color.White;
        btnDownloadSourceFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadSourceFile.Padding = new Padding(10, 3, 10, 3);
        btnDownloadSourceFile.Margin = new Padding(0);
        btnDownloadSourceFile.Height = 30;
        btnDownloadSourceFile.AutoSize = true;
        btnDownloadSourceFile.Cursor = Cursors.Hand;
        btnDownloadSourceFile.Enabled = false;

        // Card 3: Saved Package Files Card
        pnlPackageFilesCard.Dock = DockStyle.Top;
        pnlPackageFilesCard.AutoSize = true;
        pnlPackageFilesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPackageFilesCard.BackColor = Color.White;
        pnlPackageFilesCard.Padding = new Padding(14);
        pnlPackageFilesCard.Margin = new Padding(0, 10, 0, 12);
        pnlPackageFilesCard.Visible = false;
        pnlPackageFilesCard.Controls.Add(flpPackageActions);
        pnlPackageFilesCard.Controls.Add(dgvPackageFiles);
        pnlPackageFilesCard.Controls.Add(lblPackageFilesMeta);
        pnlPackageFilesCard.Controls.Add(lblPackageFilesTitle);

        lblPackageFilesTitle.Dock = DockStyle.Top;
        lblPackageFilesTitle.AutoSize = true;
        lblPackageFilesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblPackageFilesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblPackageFilesTitle.Text = "Bộ file ẩn danh đã lưu cho tái phản biện";

        lblPackageFilesMeta.Dock = DockStyle.Top;
        lblPackageFilesMeta.AutoSize = true;
        lblPackageFilesMeta.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblPackageFilesMeta.ForeColor = Color.FromArgb(100, 116, 139);
        lblPackageFilesMeta.Padding = new Padding(0, 2, 0, 6);
        lblPackageFilesMeta.Text = "—";
        lblPackageFilesMeta.UseMnemonic = false;

        dgvPackageFiles.Dock = DockStyle.Top;
        dgvPackageFiles.Height = 90;
        dgvPackageFiles.AllowUserToAddRows = false;
        dgvPackageFiles.AllowUserToDeleteRows = false;
        dgvPackageFiles.ReadOnly = true;
        dgvPackageFiles.MultiSelect = false;
        dgvPackageFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPackageFiles.BackgroundColor = Color.White;
        dgvPackageFiles.BorderStyle = BorderStyle.FixedSingle;
        dgvPackageFiles.Columns.AddRange(new DataGridViewColumn[] { colPkgKey, colPkgName, colPkgKind, colPkgSize });

        colPkgKey.Visible = false;
        colPkgKey.Name = "colPkgKey";
        colPkgKey.HeaderText = "Key";

        colPkgName.Name = "colPkgName";
        colPkgName.HeaderText = "Tên file";
        colPkgName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPkgName.FillWeight = 55F;

        colPkgKind.Name = "colPkgKind";
        colPkgKind.HeaderText = "Phân loại";
        colPkgKind.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPkgKind.FillWeight = 25F;

        colPkgSize.Name = "colPkgSize";
        colPkgSize.HeaderText = "Dung lượng";
        colPkgSize.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPkgSize.FillWeight = 20F;

        flpPackageActions.Dock = DockStyle.Top;
        flpPackageActions.AutoSize = true;
        flpPackageActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpPackageActions.Padding = new Padding(0, 6, 0, 0);
        flpPackageActions.Controls.Add(btnOpenPackageFile);
        flpPackageActions.Controls.Add(btnDownloadPackageFile);
        flpPackageActions.Controls.Add(btnRepreparePackage);

        btnOpenPackageFile.Name = "btnOpenPackageFile";
        btnOpenPackageFile.Text = "Mở file đã lưu";
        btnOpenPackageFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnOpenPackageFile.FlatStyle = FlatStyle.Flat;
        btnOpenPackageFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenPackageFile.BackColor = Color.White;
        btnOpenPackageFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpenPackageFile.Padding = new Padding(10, 3, 10, 3);
        btnOpenPackageFile.Margin = new Padding(0, 0, 8, 0);
        btnOpenPackageFile.Height = 30;
        btnOpenPackageFile.AutoSize = true;
        btnOpenPackageFile.Cursor = Cursors.Hand;
        btnOpenPackageFile.Enabled = false;

        btnDownloadPackageFile.Name = "btnDownloadPackageFile";
        btnDownloadPackageFile.Text = "Tải file đã lưu";
        btnDownloadPackageFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnDownloadPackageFile.FlatStyle = FlatStyle.Flat;
        btnDownloadPackageFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadPackageFile.BackColor = Color.White;
        btnDownloadPackageFile.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadPackageFile.Padding = new Padding(10, 3, 10, 3);
        btnDownloadPackageFile.Margin = new Padding(0, 0, 8, 0);
        btnDownloadPackageFile.Height = 30;
        btnDownloadPackageFile.AutoSize = true;
        btnDownloadPackageFile.Cursor = Cursors.Hand;
        btnDownloadPackageFile.Enabled = false;

        btnRepreparePackage.Name = "btnRepreparePackage";
        btnRepreparePackage.Text = "Chuẩn bị lại bộ file";
        btnRepreparePackage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnRepreparePackage.FlatStyle = FlatStyle.Flat;
        btnRepreparePackage.FlatAppearance.BorderColor = Color.FromArgb(29, 161, 242);
        btnRepreparePackage.BackColor = Color.FromArgb(240, 249, 255);
        btnRepreparePackage.ForeColor = Color.FromArgb(3, 105, 161);
        btnRepreparePackage.Padding = new Padding(10, 3, 10, 3);
        btnRepreparePackage.Margin = new Padding(0);
        btnRepreparePackage.Height = 30;
        btnRepreparePackage.AutoSize = true;
        btnRepreparePackage.Cursor = Cursors.Hand;
        btnRepreparePackage.Visible = false;

        // Card 4: Prepare Anonymous Package Input Card
        pnlPrepareCard.Dock = DockStyle.Top;
        pnlPrepareCard.AutoSize = true;
        pnlPrepareCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPrepareCard.BackColor = Color.White;
        pnlPrepareCard.Padding = new Padding(14);
        pnlPrepareCard.Margin = new Padding(0, 10, 0, 12);
        pnlPrepareCard.Controls.Add(pnlCheckboxes);
        pnlPrepareCard.Controls.Add(tblFilePickers);
        pnlPrepareCard.Controls.Add(lblPrepareSubtitle);
        pnlPrepareCard.Controls.Add(lblPrepareTitle);

        lblPrepareTitle.Dock = DockStyle.Top;
        lblPrepareTitle.AutoSize = true;
        lblPrepareTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblPrepareTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblPrepareTitle.Text = "Bộ file ẩn danh cho chuyên gia";

        lblPrepareSubtitle.Dock = DockStyle.Top;
        lblPrepareSubtitle.AutoSize = true;
        lblPrepareSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblPrepareSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblPrepareSubtitle.Padding = new Padding(0, 2, 0, 8);
        lblPrepareSubtitle.Text = "";

        // tblFilePickers
        tblFilePickers.Dock = DockStyle.Top;
        tblFilePickers.AutoSize = true;
        tblFilePickers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblFilePickers.ColumnCount = 2;
        tblFilePickers.RowCount = 2;
        tblFilePickers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        tblFilePickers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblFilePickers.Controls.Add(lblManuscriptLabel, 0, 0);
        tblFilePickers.Controls.Add(pnlManuscriptPicker, 1, 0);
        tblFilePickers.Controls.Add(lblResponseLabel, 0, 1);
        tblFilePickers.Controls.Add(pnlResponsePicker, 1, 1);

        lblManuscriptLabel.Text = "Bản sửa ẩn danh (PDF/DOC/DOCX):";
        lblManuscriptLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblManuscriptLabel.ForeColor = Color.FromArgb(51, 65, 85);
        lblManuscriptLabel.Dock = DockStyle.Fill;
        lblManuscriptLabel.Margin = new Padding(0, 6, 6, 8);

        pnlManuscriptPicker.Dock = DockStyle.Fill;
        pnlManuscriptPicker.AutoSize = true;
        pnlManuscriptPicker.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlManuscriptPicker.Margin = new Padding(0, 2, 0, 8);
        pnlManuscriptPicker.Controls.Add(btnBrowseManuscript);
        pnlManuscriptPicker.Controls.Add(txtManuscriptPath);

        txtManuscriptPath.Dock = DockStyle.Fill;
        txtManuscriptPath.ReadOnly = true;
        txtManuscriptPath.BackColor = Color.FromArgb(248, 250, 252);
        txtManuscriptPath.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtManuscriptPath.ForeColor = Color.FromArgb(15, 23, 42);
        txtManuscriptPath.Height = 28;

        btnBrowseManuscript.Dock = DockStyle.Right;
        btnBrowseManuscript.Text = "Chọn file...";
        btnBrowseManuscript.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnBrowseManuscript.FlatStyle = FlatStyle.Flat;
        btnBrowseManuscript.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnBrowseManuscript.BackColor = Color.White;
        btnBrowseManuscript.ForeColor = Color.FromArgb(30, 41, 59);
        btnBrowseManuscript.Padding = new Padding(10, 2, 10, 2);
        btnBrowseManuscript.Margin = new Padding(6, 0, 0, 0);
        btnBrowseManuscript.Height = 28;
        btnBrowseManuscript.AutoSize = true;
        btnBrowseManuscript.Cursor = Cursors.Hand;

        lblResponseLabel.Text = "Bản giải trình ẩn danh (PDF):";
        lblResponseLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblResponseLabel.ForeColor = Color.FromArgb(51, 65, 85);
        lblResponseLabel.Dock = DockStyle.Fill;
        lblResponseLabel.Margin = new Padding(0, 6, 6, 4);

        pnlResponsePicker.Dock = DockStyle.Fill;
        pnlResponsePicker.AutoSize = true;
        pnlResponsePicker.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlResponsePicker.Margin = new Padding(0, 2, 0, 4);
        pnlResponsePicker.Controls.Add(btnBrowseResponse);
        pnlResponsePicker.Controls.Add(txtResponsePath);

        txtResponsePath.Dock = DockStyle.Fill;
        txtResponsePath.ReadOnly = true;
        txtResponsePath.BackColor = Color.FromArgb(248, 250, 252);
        txtResponsePath.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtResponsePath.ForeColor = Color.FromArgb(15, 23, 42);
        txtResponsePath.Height = 28;

        btnBrowseResponse.Dock = DockStyle.Right;
        btnBrowseResponse.Text = "Chọn file...";
        btnBrowseResponse.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnBrowseResponse.FlatStyle = FlatStyle.Flat;
        btnBrowseResponse.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnBrowseResponse.BackColor = Color.White;
        btnBrowseResponse.ForeColor = Color.FromArgb(30, 41, 59);
        btnBrowseResponse.Padding = new Padding(10, 2, 10, 2);
        btnBrowseResponse.Margin = new Padding(6, 0, 0, 0);
        btnBrowseResponse.Height = 28;
        btnBrowseResponse.AutoSize = true;
        btnBrowseResponse.Cursor = Cursors.Hand;

        // pnlCheckboxes
        pnlCheckboxes.Dock = DockStyle.Top;
        pnlCheckboxes.AutoSize = true;
        pnlCheckboxes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCheckboxes.Padding = new Padding(0, 8, 0, 0);
        pnlCheckboxes.Controls.Add(chkContentMatched);
        pnlCheckboxes.Controls.Add(chkResponseAnonymized);
        pnlCheckboxes.Controls.Add(chkMetadataRemoved);
        pnlCheckboxes.Controls.Add(chkAuthorsRemoved);
        pnlCheckboxes.Controls.Add(lblChecklistTitle);

        lblChecklistTitle.Dock = DockStyle.Top;
        lblChecklistTitle.AutoSize = true;
        lblChecklistTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblChecklistTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblChecklistTitle.Padding = new Padding(0, 4, 0, 4);
        lblChecklistTitle.Text = "Bốn xác nhận bắt buộc trước khi lưu bộ file:";

        chkAuthorsRemoved.Dock = DockStyle.Top;
        chkAuthorsRemoved.AutoSize = true;
        chkAuthorsRemoved.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkAuthorsRemoved.ForeColor = Color.FromArgb(30, 41, 59);
        chkAuthorsRemoved.Padding = new Padding(0, 2, 0, 2);
        chkAuthorsRemoved.Text = "Đã bỏ tên, đơn vị và thông tin nhận diện trong bản sửa.";
        chkAuthorsRemoved.Cursor = Cursors.Hand;

        chkMetadataRemoved.Dock = DockStyle.Top;
        chkMetadataRemoved.AutoSize = true;
        chkMetadataRemoved.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkMetadataRemoved.ForeColor = Color.FromArgb(30, 41, 59);
        chkMetadataRemoved.Padding = new Padding(0, 2, 0, 2);
        chkMetadataRemoved.Text = "Đã xóa thông tin nhận diện tác giả trong thuộc tính file, chú thích và dấu sửa.";
        chkMetadataRemoved.Cursor = Cursors.Hand;

        chkResponseAnonymized.Dock = DockStyle.Top;
        chkResponseAnonymized.AutoSize = true;
        chkResponseAnonymized.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkResponseAnonymized.ForeColor = Color.FromArgb(30, 41, 59);
        chkResponseAnonymized.Padding = new Padding(0, 2, 0, 2);
        chkResponseAnonymized.Text = "Bản giải trình dạng PDF đã bỏ tên, chữ ký, email và thông tin nhận diện.";
        chkResponseAnonymized.Cursor = Cursors.Hand;

        chkContentMatched.Dock = DockStyle.Top;
        chkContentMatched.AutoSize = true;
        chkContentMatched.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        chkContentMatched.ForeColor = Color.FromArgb(30, 41, 59);
        chkContentMatched.Padding = new Padding(0, 2, 0, 2);
        chkContentMatched.Text = "Nội dung hai file khớp bản nguồn và yêu cầu Tổng biên tập.";
        chkContentMatched.Cursor = Cursors.Hand;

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
        lblFooterHint.Text = "";
        lblFooterHint.UseMnemonic = false;

        // flpFooterActions
        flpFooterActions.Dock = DockStyle.Right;
        flpFooterActions.AutoSize = true;
        flpFooterActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterActions.WrapContents = false;
        flpFooterActions.FlowDirection = FlowDirection.RightToLeft;
        flpFooterActions.Controls.Add(btnSavePackage);
        flpFooterActions.Controls.Add(btnCloseFooter);

        // btnSavePackage
        btnSavePackage.Name = "btnSavePackage";
        btnSavePackage.Text = "Lưu bộ file ẩn danh";
        btnSavePackage.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnSavePackage.FlatStyle = FlatStyle.Flat;
        btnSavePackage.FlatAppearance.BorderSize = 0;
        btnSavePackage.BackColor = Color.FromArgb(29, 161, 242);
        btnSavePackage.ForeColor = Color.White;
        btnSavePackage.Padding = new Padding(16, 4, 16, 4);
        btnSavePackage.Margin = new Padding(8, 0, 0, 0);
        btnSavePackage.Height = 38;
        btnSavePackage.AutoSize = true;
        btnSavePackage.Cursor = Cursors.Hand;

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
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1000, 720);
        MinimumSize = new Size(880, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Chuẩn bị tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlScrollContainer);
        Controls.Add(pnlNoticeBanner);
        Controls.Add(pnlErrorBanner);
        Controls.Add(pnlOutcomeBanner);
        Controls.Add(pnlRecoveryBanner);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);

        ((System.ComponentModel.ISupportInitialize)dgvSourceFiles).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvPackageFiles).EndInit();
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
        pnlScrollContainer.ResumeLayout(false);
        pnlScrollContainer.PerformLayout();
        pnlCardsContainer.ResumeLayout(false);
        pnlCardsContainer.PerformLayout();
        pnlInstructionsCard.ResumeLayout(false);
        pnlInstructionsCard.PerformLayout();
        pnlInstructionsHeader.ResumeLayout(false);
        pnlInstructionsHeader.PerformLayout();
        pnlSourceFilesCard.ResumeLayout(false);
        pnlSourceFilesCard.PerformLayout();
        flpSourceActions.ResumeLayout(false);
        flpSourceActions.PerformLayout();
        pnlPackageFilesCard.ResumeLayout(false);
        pnlPackageFilesCard.PerformLayout();
        flpPackageActions.ResumeLayout(false);
        flpPackageActions.PerformLayout();
        pnlPrepareCard.ResumeLayout(false);
        pnlPrepareCard.PerformLayout();
        tblFilePickers.ResumeLayout(false);
        tblFilePickers.PerformLayout();
        pnlManuscriptPicker.ResumeLayout(false);
        pnlManuscriptPicker.PerformLayout();
        pnlResponsePicker.ResumeLayout(false);
        pnlResponsePicker.PerformLayout();
        pnlCheckboxes.ResumeLayout(false);
        pnlCheckboxes.PerformLayout();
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
    private Label lblRoundTransition;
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

    private Panel pnlScrollContainer;
    private Panel pnlCardsContainer;

    private Panel pnlInstructionsCard;
    private Panel pnlInstructionsHeader;
    private Label lblInstructionsTitle;
    private Label lblInstructionsTime;
    private TextBox txtInstructions;

    private Panel pnlSourceFilesCard;
    private Label lblSourceFilesTitle;
    private Label lblSourceFilesSubtitle;
    private DataGridView dgvSourceFiles;
    private DataGridViewTextBoxColumn colSrcKey;
    private DataGridViewTextBoxColumn colSrcName;
    private DataGridViewTextBoxColumn colSrcKind;
    private DataGridViewTextBoxColumn colSrcSize;
    private FlowLayoutPanel flpSourceActions;
    private Button btnOpenSourceFile;
    private Button btnDownloadSourceFile;

    private Panel pnlPackageFilesCard;
    private Label lblPackageFilesTitle;
    private Label lblPackageFilesMeta;
    private DataGridView dgvPackageFiles;
    private DataGridViewTextBoxColumn colPkgKey;
    private DataGridViewTextBoxColumn colPkgName;
    private DataGridViewTextBoxColumn colPkgKind;
    private DataGridViewTextBoxColumn colPkgSize;
    private FlowLayoutPanel flpPackageActions;
    private Button btnOpenPackageFile;
    private Button btnDownloadPackageFile;
    private Button btnRepreparePackage;

    private Panel pnlPrepareCard;
    private Label lblPrepareTitle;
    private Label lblPrepareSubtitle;
    private TableLayoutPanel tblFilePickers;
    private Label lblManuscriptLabel;
    private Panel pnlManuscriptPicker;
    private TextBox txtManuscriptPath;
    private Button btnBrowseManuscript;
    private Label lblResponseLabel;
    private Panel pnlResponsePicker;
    private TextBox txtResponsePath;
    private Button btnBrowseResponse;

    private Panel pnlCheckboxes;
    private Label lblChecklistTitle;
    private CheckBox chkAuthorsRemoved;
    private CheckBox chkMetadataRemoved;
    private CheckBox chkResponseAnonymized;
    private CheckBox chkContentMatched;

    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterActions;
    private Button btnSavePackage;
    private Button btnCloseFooter;
}