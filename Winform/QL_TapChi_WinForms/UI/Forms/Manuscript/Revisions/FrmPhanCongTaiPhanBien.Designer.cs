namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanCongTaiPhanBien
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
        lblRoundTransition = new Label();
        lblStageBadge = new Label();
        lblRoleNotice = new Label();
        flpHeaderButtons = new FlowLayoutPanel();
        flpHeaderButtons.BackColor = Color.White;
        flpHeaderButtons.Margin = new Padding(0);
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReload.Visible = false;
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();

        _editorReasonView = new TextBox();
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

        pnlReturnBanner = new Panel();
        lblReturnBannerText = new Label();

        pnlScrollContainer = new Panel();
        pnlScrollContainer.BackColor = Color.White;
        pnlCardsContainer = new Panel();
        pnlCardsContainer.BackColor = Color.White;

        // Card 1: EIC Instructions
        pnlInstructionsCard = new Panel();
        pnlInstructionsHeader = new Panel();
        pnlInstructionsHeader.BackColor = Color.White;
        lblInstructionsTitle = new Label();
        btnViewPackage = new QL_TapChi_WinForms.UI.Components.ActionButton();
        txtInstructions = new TextBox();

        // Card 2: Assignments Table (when Invited)
        pnlAssignmentsCard = new Panel();
        lblAssignmentsTitle = new Label();
        lblAssignmentsSubtitle = new Label();
        dgvAssignments = new DataGridView();
        colAsgReviewer = new DataGridViewTextBoxColumn();
        colAsgRole = new DataGridViewTextBoxColumn();
        colAsgStatus = new DataGridViewTextBoxColumn();
        colAsgResponseDue = new DataGridViewTextBoxColumn();
        colAsgCompletionDue = new DataGridViewTextBoxColumn();
        flpAssignmentActions = new FlowLayoutPanel();
        flpAssignmentActions.BackColor = Color.White;
        btnMonitoring = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnMonitoring.Dock = DockStyle.None;

        // Card 3: Roster Input
        pnlRosterCard = new Panel();
        lblRosterTitle = new Label();
        lblRosterSubtitle = new Label();

        pnlSearchReviewer = new Panel();
        pnlSearchReviewer.BackColor = Color.White;
        lblSearchLabel = new Label();
        txtSearchCandidate = new TextBox();

        tblReviewerPickers = new TableLayoutPanel();
        tblReviewerPickers.BackColor = Color.White;
        lblReviewer1 = new Label();
        pnlReviewer1Container = new Panel();
        pnlReviewer1Container.BackColor = Color.White;
        cboReviewer1 = new ComboBox();
        lblReviewerInfo1 = new Label();

        lblReviewer2 = new Label();
        pnlReviewer2Container = new Panel();
        pnlReviewer2Container.BackColor = Color.White;
        cboReviewer2 = new ComboBox();
        lblReviewerInfo2 = new Label();

        lblReviewer3 = new Label();
        pnlReviewer3Container = new Panel();
        pnlReviewer3Container.BackColor = Color.White;
        cboReviewer3 = new ComboBox();
        lblReviewerInfo3 = new Label();

        lblReviewer4 = new Label();
        pnlReviewer4Container = new Panel();
        pnlReviewer4Container.BackColor = Color.White;
        cboReviewer4 = new ComboBox();
        lblReviewerInfo4 = new Label();

        tblDeadlines = new TableLayoutPanel();
        tblDeadlines.BackColor = Color.White;
        lblResponseDue = new Label();
        dtpResponseDue = new DateTimePicker();
        lblCompletionDue = new Label();
        dtpCompletionDue = new DateTimePicker();

        pnlReasonGroup = new Panel();
        pnlReasonGroup.BackColor = Color.White;
        pnlReasonHeader = new Panel();
        pnlReasonHeader.BackColor = Color.White;
        lblReasonTitle = new Label();
        lblReasonCounter = new Label();
        lblReasonSubtitle = new Label();
        txtReason = new TextBox();

        // Footer
        pnlFooter = new Panel();
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.AutoSize = true;
        lblFooterHint = new Label();
        flpFooterActions = new FlowLayoutPanel();
        flpFooterActions.BackColor = Color.White;
        flpFooterActions.MinimumSize = new Size(0, 40);
        flpFooterActions.Padding = new Padding(0);
        btnPrimaryPropose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnInvite = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnApprove = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReturn = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlNoticeBanner.SuspendLayout();
        pnlReturnBanner.SuspendLayout();
        pnlScrollContainer.SuspendLayout();
        pnlCardsContainer.SuspendLayout();
        pnlInstructionsCard.SuspendLayout();
        pnlInstructionsHeader.SuspendLayout();
        pnlAssignmentsCard.SuspendLayout();
        flpAssignmentActions.SuspendLayout();
        pnlRosterCard.SuspendLayout();
        pnlSearchReviewer.SuspendLayout();
        tblReviewerPickers.SuspendLayout();
        pnlReviewer1Container.SuspendLayout();
        pnlReviewer2Container.SuspendLayout();
        pnlReviewer3Container.SuspendLayout();
        pnlReviewer4Container.SuspendLayout();
        tblDeadlines.SuspendLayout();
        pnlReasonGroup.SuspendLayout();
        pnlReasonHeader.SuspendLayout();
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
        pnlHeaderTop.Controls.Add(flpHeaderButtons, 1, 0);
        pnlHeaderTop.Controls.Add(flpBadges, 0, 0);

        // flpBadges
        flpBadges.Dock = DockStyle.Fill;
        flpBadges.AutoSize = true;
        flpBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBadges.WrapContents = true;
        flpBadges.Controls.Add(lblArticleCode);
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
        lblStageBadge.Text = "Đang chuẩn bị danh sách";
        lblStageBadge.UseMnemonic = false;

        // lblRoleNotice
        lblRoleNotice.AutoSize = true;
        lblRoleNotice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleNotice.ForeColor = Color.FromArgb(100, 116, 139);
        lblRoleNotice.Padding = new Padding(4, 4, 4, 4);
        lblRoleNotice.Margin = new Padding(0, 0, 8, 4);
        lblRoleNotice.Text = "";

        lblRoleNotice.Visible = false;

        lblRoleNotice.Visible = false;

        lblRoleNotice.Visible = false;

        lblRoleNotice.Visible = false;
        lblRoleNotice.UseMnemonic = false;

        // flpHeaderButtons
        flpHeaderButtons.Dock = DockStyle.Fill;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.WrapContents = true;
        flpHeaderButtons.FlowDirection = FlowDirection.RightToLeft;
        flpHeaderButtons.Controls.Add(btnClose);

        flpHeaderButtons.Controls.Add(btnViewPackage);
        flpHeaderButtons.Controls.Add(btnMonitoring);
        flpHeaderButtons.Controls.Add(btnReload);

        // btnClose
        btnClose.Name = "btnClose";
        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Padding = new Padding(12, 3, 12, 3);
        btnClose.Margin = new Padding(4, 0, 0, 0);
        btnClose.Height = 40;

        btnClose.Visible = false;
        btnClose.AutoSize = true;
        btnClose.Cursor = Cursors.Hand;

        // btnReload
        btnReload.Name = "btnReload";
        btnReload.Text = "Tải lại";
        btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.BackColor = Color.White;
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.Padding = new Padding(12, 3, 12, 3);
        btnReload.Margin = new Padding(4, 0, 0, 0);
        btnReload.Height = 40;
        btnReload.AutoSize = true;
        btnReload.Cursor = Cursors.Hand;

        // lblArticleTitle
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 6, 0, 0);
        lblArticleTitle.Text = "Chưa tải bản thảo.";
        lblArticleTitle.UseMnemonic = false;

        // pnlRecoveryBanner
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = Color.White;
        pnlRecoveryBanner.Padding = new Padding(16, 8, 16, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryNotice);

        // lblRecoveryNotice
        lblRecoveryNotice.Dock = DockStyle.Left;
        lblRecoveryNotice.AutoSize = true;
        lblRecoveryNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblRecoveryNotice.ForeColor = Color.Black;
        lblRecoveryNotice.Padding = new Padding(0, 4, 10, 4);
        lblRecoveryNotice.Text = "";
        lblRecoveryNotice.UseMnemonic = false;

        // btnRetry
        btnRetry.Name = "btnRetry";
        btnRetry.Text = "Thử lại";
        btnRetry.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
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
        pnlOutcomeBanner.BackColor = Color.White;
        pnlOutcomeBanner.Padding = new Padding(16, 8, 16, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        // lblOutcomeMessage
        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOutcomeMessage.ForeColor = Color.Black;
        lblOutcomeMessage.Text = "";
        lblOutcomeMessage.UseMnemonic = false;

        // pnlErrorBanner
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.White;
        pnlErrorBanner.Padding = new Padding(16, 8, 16, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        // lblErrorMessage
        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblErrorMessage.ForeColor = Color.Black;
        lblErrorMessage.Text = "";
        lblErrorMessage.UseMnemonic = false;

        // pnlNoticeBanner
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.White;
        pnlNoticeBanner.Padding = new Padding(16, 8, 16, 8);
        pnlNoticeBanner.Visible = false;
        pnlNoticeBanner.Controls.Add(lblNoticeBannerText);

        // lblNoticeBannerText
        lblNoticeBannerText.Dock = DockStyle.Top;
        lblNoticeBannerText.AutoSize = true;
        lblNoticeBannerText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticeBannerText.ForeColor = Color.Black;
        lblNoticeBannerText.Text = "";
        lblNoticeBannerText.UseMnemonic = false;

        // pnlReturnBanner
        pnlReturnBanner.Dock = DockStyle.Top;
        pnlReturnBanner.AutoSize = true;
        pnlReturnBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReturnBanner.BackColor = Color.White;
        pnlReturnBanner.Padding = new Padding(16, 8, 16, 8);
        pnlReturnBanner.Visible = false;
        pnlReturnBanner.Controls.Add(lblReturnBannerText);

        // lblReturnBannerText
        lblReturnBannerText.Dock = DockStyle.Top;
        lblReturnBannerText.AutoSize = true;
        lblReturnBannerText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReturnBannerText.ForeColor = Color.Black;
        lblReturnBannerText.Text = "";
        lblReturnBannerText.UseMnemonic = false;

        // pnlScrollContainer
        pnlScrollContainer.Dock = DockStyle.Fill;
        pnlScrollContainer.AutoScroll = true;
        pnlScrollContainer.Padding = new Padding(16, 12, 16, 12);
        pnlScrollContainer.Controls.Add(pnlCardsContainer);

        // pnlCardsContainer
        pnlCardsContainer.Dock = DockStyle.Top;
        pnlCardsContainer.AutoSize = true;
        pnlCardsContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCardsContainer.Controls.Add(pnlRosterCard);
        pnlCardsContainer.Controls.Add(pnlAssignmentsCard);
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
                pnlInstructionsHeader.Controls.Add(lblInstructionsTitle);

        lblInstructionsTitle.Dock = DockStyle.Left;
        lblInstructionsTitle.AutoSize = true;
        lblInstructionsTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblInstructionsTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblInstructionsTitle.Text = "Yêu cầu của Tổng biên tập:";

        btnViewPackage.Dock = DockStyle.None;
        btnViewPackage.Name = "btnViewPackage";
        btnViewPackage.Text = "Xem bản sửa và giải trình";
        btnViewPackage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnViewPackage.FlatStyle = FlatStyle.Flat;
        btnViewPackage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnViewPackage.BackColor = Color.White;
        btnViewPackage.ForeColor = Color.FromArgb(3, 105, 161);
        btnViewPackage.Padding = new Padding(10, 2, 10, 2);
        btnViewPackage.Height = 40;
        btnViewPackage.AutoSize = true;
        btnViewPackage.Cursor = Cursors.Hand;

        txtInstructions.Dock = DockStyle.Top;
        txtInstructions.Height = 65;
        txtInstructions.Multiline = true;
        txtInstructions.ReadOnly = true;
        txtInstructions.ScrollBars = ScrollBars.Vertical;
        txtInstructions.BackColor = Color.White;
        txtInstructions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtInstructions.ForeColor = Color.FromArgb(15, 23, 42);
        txtInstructions.Margin = new Padding(0, 4, 0, 0);

        // Card 2: Assignments Table Card
        pnlAssignmentsCard.Dock = DockStyle.Top;
        pnlAssignmentsCard.AutoSize = true;
        pnlAssignmentsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAssignmentsCard.BackColor = Color.White;
        pnlAssignmentsCard.Padding = new Padding(14);
        pnlAssignmentsCard.Margin = new Padding(0, 10, 0, 12);
        pnlAssignmentsCard.Visible = false;
        pnlAssignmentsCard.Controls.Add(flpAssignmentActions);
        pnlAssignmentsCard.Controls.Add(dgvAssignments);
        pnlAssignmentsCard.Controls.Add(lblAssignmentsSubtitle);
        pnlAssignmentsCard.Controls.Add(lblAssignmentsTitle);

        lblAssignmentsTitle.Dock = DockStyle.Top;
        lblAssignmentsTitle.AutoSize = true;
        lblAssignmentsTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAssignmentsTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblAssignmentsTitle.Text = "Danh sách phân công & trạng thái phản biện";

        lblAssignmentsSubtitle.Dock = DockStyle.Top;
        lblAssignmentsSubtitle.AutoSize = true;
        lblAssignmentsSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAssignmentsSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblAssignmentsSubtitle.Padding = new Padding(0, 2, 0, 6);
        lblAssignmentsSubtitle.Text = "Đã tạo phân công và gửi yêu cầu lời mời cho chuyên gia";

        dgvAssignments.Dock = DockStyle.Top;
        dgvAssignments.Height = 135;
        dgvAssignments.AllowUserToAddRows = false;
        dgvAssignments.AllowUserToDeleteRows = false;
        dgvAssignments.ReadOnly = true;
        dgvAssignments.MultiSelect = false;
        dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAssignments.BackgroundColor = Color.White;
        dgvAssignments.BorderStyle = BorderStyle.FixedSingle;
        dgvAssignments.Columns.AddRange(new DataGridViewColumn[] {
            colAsgReviewer, colAsgRole, colAsgStatus, colAsgResponseDue, colAsgCompletionDue
        });

        colAsgReviewer.Name = "colAsgReviewer";
        colAsgReviewer.HeaderText = "Chuyên gia";
        colAsgReviewer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAsgReviewer.FillWeight = 35F;

        colAsgRole.Name = "colAsgRole";
        colAsgRole.HeaderText = "Vai trò";
        colAsgRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAsgRole.FillWeight = 18F;

        colAsgStatus.Name = "colAsgStatus";
        colAsgStatus.HeaderText = "Trạng thái";
        colAsgStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAsgStatus.FillWeight = 19F;

        colAsgResponseDue.Name = "colAsgResponseDue";
        colAsgResponseDue.HeaderText = "Hạn trả lời";
        colAsgResponseDue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAsgResponseDue.FillWeight = 14F;

        colAsgCompletionDue.Name = "colAsgCompletionDue";
        colAsgCompletionDue.HeaderText = "Hạn nộp";
        colAsgCompletionDue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAsgCompletionDue.FillWeight = 14F;

        flpAssignmentActions.Dock = DockStyle.Top;
        flpAssignmentActions.AutoSize = true;
        flpAssignmentActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpAssignmentActions.Padding = new Padding(0, 6, 0, 0);
        
        btnMonitoring.Name = "btnMonitoring";
        btnMonitoring.Text = "Theo dõi phản biện";
        btnMonitoring.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnMonitoring.FlatStyle = FlatStyle.Flat;
        btnMonitoring.FlatAppearance.BorderColor = Color.FromArgb(29, 161, 242);
        btnMonitoring.BackColor = Color.FromArgb(240, 249, 255);
        btnMonitoring.ForeColor = Color.FromArgb(3, 105, 161);
        btnMonitoring.Padding = new Padding(12, 3, 12, 3);
        btnMonitoring.Height = 40;
        btnMonitoring.AutoSize = true;
        btnMonitoring.Cursor = Cursors.Hand;

        // Card 3: Roster Input Card
        pnlRosterCard.Dock = DockStyle.Top;
        pnlRosterCard.AutoSize = true;
        pnlRosterCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRosterCard.BackColor = Color.White;
        pnlRosterCard.Padding = new Padding(14);
        pnlRosterCard.Margin = new Padding(0, 10, 0, 12);
        pnlRosterCard.Controls.Add(pnlReasonGroup);
        pnlRosterCard.Controls.Add(tblDeadlines);
        pnlRosterCard.Controls.Add(tblReviewerPickers);
        pnlRosterCard.Controls.Add(pnlSearchReviewer);
        pnlRosterCard.Controls.Add(lblRosterSubtitle);
        pnlRosterCard.Controls.Add(lblRosterTitle);

        lblRosterTitle.Dock = DockStyle.Top;
        lblRosterTitle.AutoSize = true;
        lblRosterTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblRosterTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblRosterTitle.Text = "Lập danh sách chuyên gia tái phản biện";

        lblRosterSubtitle.Dock = DockStyle.Top;
        lblRosterSubtitle.AutoSize = true;
        lblRosterSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblRosterSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblRosterSubtitle.Padding = new Padding(0, 2, 0, 8);
        lblRosterSubtitle.Text = "";

        // pnlSearchReviewer
        pnlSearchReviewer.Dock = DockStyle.Top;
        pnlSearchReviewer.AutoSize = false;
        pnlSearchReviewer.Height = 44;
        pnlSearchReviewer.Margin = new Padding(0, 0, 0, 8);
        pnlSearchReviewer.Controls.Add(txtSearchCandidate);
        pnlSearchReviewer.Controls.Add(lblSearchLabel);

        lblSearchLabel.Dock = DockStyle.Left;
        lblSearchLabel.AutoSize = true;
        lblSearchLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSearchLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblSearchLabel.Padding = new Padding(0, 4, 8, 4);
        lblSearchLabel.Text = "Tìm chuyên gia:";

        txtSearchCandidate.Dock = DockStyle.Fill;
        txtSearchCandidate.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtSearchCandidate.ForeColor = Color.FromArgb(15, 23, 42);
        txtSearchCandidate.Height = 28;

        // tblReviewerPickers
        tblReviewerPickers.Dock = DockStyle.Top;
        tblReviewerPickers.AutoSize = true;
        tblReviewerPickers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblReviewerPickers.ColumnCount = 2;
        tblReviewerPickers.RowCount = 4;
        tblReviewerPickers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblReviewerPickers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        // Row 0: Reviewer 1
        tblReviewerPickers.Controls.Add(lblReviewer1, 0, 0);
        tblReviewerPickers.Controls.Add(pnlReviewer1Container, 1, 0);

        lblReviewer1.Text = "Chuyên gia phản biện 1 *:";
        lblReviewer1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewer1.ForeColor = Color.FromArgb(51, 65, 85);
        lblReviewer1.Dock = DockStyle.Fill;
        lblReviewer1.Margin = new Padding(0, 4, 6, 6);

        pnlReviewer1Container.Dock = DockStyle.Fill;
        pnlReviewer1Container.AutoSize = true;
        pnlReviewer1Container.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewer1Container.Margin = new Padding(0, 0, 0, 6);
        pnlReviewer1Container.Controls.Add(lblReviewerInfo1);
        pnlReviewer1Container.Controls.Add(cboReviewer1);

        cboReviewer1.Dock = DockStyle.Top;
        cboReviewer1.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReviewer1.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboReviewer1.Height = 28;

        lblReviewerInfo1.Dock = DockStyle.Top;
        lblReviewerInfo1.AutoSize = true;
        lblReviewerInfo1.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReviewerInfo1.ForeColor = Color.FromArgb(100, 116, 139);
        lblReviewerInfo1.Padding = new Padding(2, 2, 0, 0);
        lblReviewerInfo1.Text = "";

        // Row 1: Reviewer 2
        tblReviewerPickers.Controls.Add(lblReviewer2, 0, 1);
        tblReviewerPickers.Controls.Add(pnlReviewer2Container, 1, 1);

        lblReviewer2.Text = "Chuyên gia phản biện 2 *:";
        lblReviewer2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewer2.ForeColor = Color.FromArgb(51, 65, 85);
        lblReviewer2.Dock = DockStyle.Fill;
        lblReviewer2.Margin = new Padding(0, 4, 6, 6);

        pnlReviewer2Container.Dock = DockStyle.Fill;
        pnlReviewer2Container.AutoSize = true;
        pnlReviewer2Container.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewer2Container.Margin = new Padding(0, 0, 0, 6);
        pnlReviewer2Container.Controls.Add(lblReviewerInfo2);
        pnlReviewer2Container.Controls.Add(cboReviewer2);

        cboReviewer2.Dock = DockStyle.Top;
        cboReviewer2.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReviewer2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboReviewer2.Height = 28;

        lblReviewerInfo2.Dock = DockStyle.Top;
        lblReviewerInfo2.AutoSize = true;
        lblReviewerInfo2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReviewerInfo2.ForeColor = Color.FromArgb(100, 116, 139);
        lblReviewerInfo2.Padding = new Padding(2, 2, 0, 0);
        lblReviewerInfo2.Text = "";

        // Row 2: Reviewer 3
        tblReviewerPickers.Controls.Add(lblReviewer3, 0, 2);
        tblReviewerPickers.Controls.Add(pnlReviewer3Container, 1, 2);

        lblReviewer3.Text = "Chuyên gia dự phòng 1:";
        lblReviewer3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewer3.ForeColor = Color.FromArgb(51, 65, 85);
        lblReviewer3.Dock = DockStyle.Fill;
        lblReviewer3.Margin = new Padding(0, 4, 6, 6);

        pnlReviewer3Container.Dock = DockStyle.Fill;
        pnlReviewer3Container.AutoSize = true;
        pnlReviewer3Container.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewer3Container.Margin = new Padding(0, 0, 0, 6);
        pnlReviewer3Container.Controls.Add(lblReviewerInfo3);
        pnlReviewer3Container.Controls.Add(cboReviewer3);

        cboReviewer3.Dock = DockStyle.Top;
        cboReviewer3.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReviewer3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboReviewer3.Height = 28;

        lblReviewerInfo3.Dock = DockStyle.Top;
        lblReviewerInfo3.AutoSize = true;
        lblReviewerInfo3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReviewerInfo3.ForeColor = Color.FromArgb(100, 116, 139);
        lblReviewerInfo3.Padding = new Padding(2, 2, 0, 0);
        lblReviewerInfo3.Text = "";

        // Row 3: Reviewer 4
        tblReviewerPickers.Controls.Add(lblReviewer4, 0, 3);
        tblReviewerPickers.Controls.Add(pnlReviewer4Container, 1, 3);

        lblReviewer4.Text = "Chuyên gia dự phòng 2:";
        lblReviewer4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewer4.ForeColor = Color.FromArgb(51, 65, 85);
        lblReviewer4.Dock = DockStyle.Fill;
        lblReviewer4.Margin = new Padding(0, 4, 6, 6);

        pnlReviewer4Container.Dock = DockStyle.Fill;
        pnlReviewer4Container.AutoSize = true;
        pnlReviewer4Container.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewer4Container.Margin = new Padding(0, 0, 0, 6);
        pnlReviewer4Container.Controls.Add(lblReviewerInfo4);
        pnlReviewer4Container.Controls.Add(cboReviewer4);

        cboReviewer4.Dock = DockStyle.Top;
        cboReviewer4.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReviewer4.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboReviewer4.Height = 28;

        lblReviewerInfo4.Dock = DockStyle.Top;
        lblReviewerInfo4.AutoSize = true;
        lblReviewerInfo4.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReviewerInfo4.ForeColor = Color.FromArgb(100, 116, 139);
        lblReviewerInfo4.Padding = new Padding(2, 2, 0, 0);
        lblReviewerInfo4.Text = "";

        // tblDeadlines
        tblDeadlines.Dock = DockStyle.Top;
        tblDeadlines.AutoSize = true;
        tblDeadlines.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDeadlines.ColumnCount = 4;
        tblDeadlines.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblDeadlines.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblDeadlines.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        tblDeadlines.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblDeadlines.Margin = new Padding(0, 8, 0, 8);

        tblDeadlines.Controls.Add(lblResponseDue, 0, 0);
        tblDeadlines.Controls.Add(dtpResponseDue, 1, 0);
        tblDeadlines.Controls.Add(lblCompletionDue, 2, 0);
        tblDeadlines.Controls.Add(dtpCompletionDue, 3, 0);

        lblResponseDue.Text = "Hạn trả lời lời mời:";
        lblResponseDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseDue.ForeColor = Color.FromArgb(51, 65, 85);
        lblResponseDue.Dock = DockStyle.Fill;
        lblResponseDue.Margin = new Padding(0, 4, 6, 4);

        dtpResponseDue.Dock = DockStyle.Fill;
        dtpResponseDue.Format = DateTimePickerFormat.Custom;
        dtpResponseDue.CustomFormat = "dd/MM/yyyy";
        dtpResponseDue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblCompletionDue.Text = "Hạn nộp kết quả:";
        lblCompletionDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCompletionDue.ForeColor = Color.FromArgb(51, 65, 85);
        lblCompletionDue.Dock = DockStyle.Fill;
        lblCompletionDue.Margin = new Padding(12, 4, 6, 4);

        dtpCompletionDue.Dock = DockStyle.Fill;
        dtpCompletionDue.Format = DateTimePickerFormat.Custom;
        dtpCompletionDue.CustomFormat = "dd/MM/yyyy";
        dtpCompletionDue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        // pnlReasonGroup
        pnlReasonGroup.Dock = DockStyle.Top;
        pnlReasonGroup.AutoSize = true;
        pnlReasonGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReasonGroup.Margin = new Padding(0, 8, 0, 0);
        pnlReasonGroup.Controls.Add(txtReason);
        pnlReasonGroup.Controls.Add(_editorReasonView);
        pnlReasonGroup.Controls.Add(lblReasonSubtitle);
        pnlReasonGroup.Controls.Add(pnlReasonHeader);

        pnlReasonHeader.Dock = DockStyle.Top;
        pnlReasonHeader.AutoSize = true;
        pnlReasonHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReasonHeader.Controls.Add(lblReasonCounter);
        pnlReasonHeader.Controls.Add(lblReasonTitle);

        lblReasonTitle.Dock = DockStyle.Left;
        lblReasonTitle.AutoSize = true;
        lblReasonTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReasonTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblReasonTitle.Text = "Lý do đề xuất / Căn cứ:";

        lblReasonCounter.Dock = DockStyle.Right;
        lblReasonCounter.AutoSize = true;
        lblReasonCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReasonCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblReasonCounter.Text = "0 / 2000";
        lblReasonCounter.Visible = false;

        lblReasonSubtitle.Dock = DockStyle.Top;
        lblReasonSubtitle.AutoSize = true;
        lblReasonSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReasonSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblReasonSubtitle.Padding = new Padding(0, 2, 0, 4);
        lblReasonSubtitle.Text = "";

        _editorReasonView.Name = "txtEditorProposalReason";
        _editorReasonView.Dock = DockStyle.Top;
        _editorReasonView.Height = 90;
        _editorReasonView.Multiline = true;
        _editorReasonView.ReadOnly = true;
        _editorReasonView.ScrollBars = ScrollBars.Vertical;
        _editorReasonView.BackColor = Color.FromArgb(248, 250, 252);
        _editorReasonView.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        _editorReasonView.ForeColor = Color.FromArgb(15, 23, 42);
        _editorReasonView.Visible = false;

        txtReason.Dock = DockStyle.Top;
        txtReason.Height = 65;
        txtReason.Multiline = true;
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.BackColor = Color.White;
        txtReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReason.ForeColor = Color.FromArgb(15, 23, 42);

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
        lblFooterHint.Text = "";

        lblFooterHint.Visible = false;

        lblFooterHint.Visible = false;

        lblFooterHint.Visible = false;

        lblFooterHint.Visible = false;
        lblFooterHint.UseMnemonic = false;

        // flpFooterActions
        flpFooterActions.Dock = DockStyle.Top;
        flpFooterActions.AutoSize = true;
        flpFooterActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterActions.WrapContents = true;
        flpFooterActions.FlowDirection = FlowDirection.LeftToRight;
        flpFooterActions.Controls.Add(btnPrimaryPropose);
        flpFooterActions.Controls.Add(btnInvite);
        flpFooterActions.Controls.Add(btnApprove);
        flpFooterActions.Controls.Add(btnReturn);
        flpFooterActions.Controls.Add(btnCloseFooter);

        // btnInvite
        btnInvite.Name = "btnInvite";
        btnInvite.Text = "Tạo lời mời";
        btnInvite.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnInvite.FlatStyle = FlatStyle.Flat;
        btnInvite.FlatAppearance.BorderSize = 0;
        btnInvite.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnInvite.ForeColor = Color.White;
        btnInvite.Padding = new Padding(16, 4, 16, 4);
        btnInvite.Margin = new Padding(0, 0, 8, 0);
        btnInvite.Height = 38;
        btnInvite.AutoSize = true;
        btnInvite.Cursor = Cursors.Hand;
        btnInvite.Visible = false;

        // btnPrimaryPropose
        btnPrimaryPropose.Name = "btnPrimaryPropose";
        btnPrimaryPropose.Text = "Lưu danh sách";
        btnPrimaryPropose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPrimaryPropose.FlatStyle = FlatStyle.Flat;
        btnPrimaryPropose.FlatAppearance.BorderSize = 0;
        btnPrimaryPropose.BackColor = Color.FromArgb(29, 161, 242);
        btnPrimaryPropose.ForeColor = Color.White;
        btnPrimaryPropose.Padding = new Padding(16, 4, 16, 4);
        btnPrimaryPropose.Margin = new Padding(0, 0, 8, 0);
        btnPrimaryPropose.Height = 40;
        btnPrimaryPropose.AutoSize = true;
        btnPrimaryPropose.Cursor = Cursors.Hand;

        // btnApprove
        btnApprove.Name = "btnApprove";
        btnApprove.Text = "Duyệt danh sách";
        btnApprove.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.FlatAppearance.BorderSize = 0;
        btnApprove.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnApprove.ForeColor = Color.White;
        btnApprove.Padding = new Padding(16, 4, 16, 4);
        btnApprove.Margin = new Padding(0, 0, 8, 0);
        btnApprove.Height = 40;
        btnApprove.AutoSize = true;
        btnApprove.Cursor = Cursors.Hand;
        btnApprove.Visible = false;

        // btnReturn
        btnReturn.Name = "btnReturn";
        btnReturn.Text = "Trả Biên tập viên";
        btnReturn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnReturn.FlatStyle = FlatStyle.Flat;
        btnReturn.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
        btnReturn.BackColor = Color.FromArgb(254, 242, 242);
        btnReturn.ForeColor = Color.FromArgb(185, 28, 28);
        btnReturn.Padding = new Padding(14, 4, 14, 4);
        btnReturn.Margin = new Padding(0, 0, 8, 0);
        btnReturn.Height = 40;
        btnReturn.AutoSize = true;
        btnReturn.Cursor = Cursors.Hand;
        btnReturn.Visible = false;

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
        BackColor = Color.White;
        ClientSize = new Size(1240, 780);
        MinimumSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phân công tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlScrollContainer);
        Controls.Add(pnlReturnBanner);
        Controls.Add(pnlNoticeBanner);
        Controls.Add(pnlErrorBanner);
        Controls.Add(pnlOutcomeBanner);
        Controls.Add(pnlRecoveryBanner);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);

        ((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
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
        pnlReturnBanner.ResumeLayout(false);
        pnlReturnBanner.PerformLayout();
        pnlScrollContainer.ResumeLayout(false);
        pnlScrollContainer.PerformLayout();
        pnlCardsContainer.ResumeLayout(false);
        pnlCardsContainer.PerformLayout();
        pnlInstructionsCard.ResumeLayout(false);
        pnlInstructionsCard.PerformLayout();
        pnlInstructionsHeader.ResumeLayout(false);
        pnlInstructionsHeader.PerformLayout();
        pnlAssignmentsCard.ResumeLayout(false);
        pnlAssignmentsCard.PerformLayout();
        flpAssignmentActions.ResumeLayout(false);
        flpAssignmentActions.PerformLayout();
        pnlRosterCard.ResumeLayout(false);
        pnlRosterCard.PerformLayout();
        pnlSearchReviewer.ResumeLayout(false);
        pnlSearchReviewer.PerformLayout();
        tblReviewerPickers.ResumeLayout(false);
        tblReviewerPickers.PerformLayout();
        pnlReviewer1Container.ResumeLayout(false);
        pnlReviewer1Container.PerformLayout();
        pnlReviewer2Container.ResumeLayout(false);
        pnlReviewer2Container.PerformLayout();
        pnlReviewer3Container.ResumeLayout(false);
        pnlReviewer3Container.PerformLayout();
        pnlReviewer4Container.ResumeLayout(false);
        pnlReviewer4Container.PerformLayout();
        tblDeadlines.ResumeLayout(false);
        tblDeadlines.PerformLayout();
        pnlReasonGroup.ResumeLayout(false);
        pnlReasonGroup.PerformLayout();
        pnlReasonHeader.ResumeLayout(false);
        pnlReasonHeader.PerformLayout();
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

    private Panel pnlReturnBanner;
    private Label lblReturnBannerText;

    private Panel pnlScrollContainer;
    private Panel pnlCardsContainer;

    private Panel pnlInstructionsCard;
    private Panel pnlInstructionsHeader;
    private Label lblInstructionsTitle;
    private Button btnViewPackage;
    private TextBox txtInstructions;

    private Panel pnlAssignmentsCard;
    private Label lblAssignmentsTitle;
    private Label lblAssignmentsSubtitle;
    private DataGridView dgvAssignments;
    private DataGridViewTextBoxColumn colAsgReviewer;
    private DataGridViewTextBoxColumn colAsgRole;
    private DataGridViewTextBoxColumn colAsgStatus;
    private DataGridViewTextBoxColumn colAsgResponseDue;
    private DataGridViewTextBoxColumn colAsgCompletionDue;
    private FlowLayoutPanel flpAssignmentActions;
    private Button btnMonitoring;

    private Panel pnlRosterCard;
    private Label lblRosterTitle;
    private Label lblRosterSubtitle;

    private Panel pnlSearchReviewer;
    private Label lblSearchLabel;
    private TextBox txtSearchCandidate;

    private TableLayoutPanel tblReviewerPickers;
    private Label lblReviewer1;
    private Panel pnlReviewer1Container;
    private ComboBox cboReviewer1;
    private Label lblReviewerInfo1;

    private Label lblReviewer2;
    private Panel pnlReviewer2Container;
    private ComboBox cboReviewer2;
    private Label lblReviewerInfo2;

    private Label lblReviewer3;
    private Panel pnlReviewer3Container;
    private ComboBox cboReviewer3;
    private Label lblReviewerInfo3;

    private Label lblReviewer4;
    private Panel pnlReviewer4Container;
    private ComboBox cboReviewer4;
    private Label lblReviewerInfo4;

    private TableLayoutPanel tblDeadlines;
    private Label lblResponseDue;
    private DateTimePicker dtpResponseDue;
    private Label lblCompletionDue;
    private DateTimePicker dtpCompletionDue;

    private Panel pnlReasonGroup;
    private Panel pnlReasonHeader;
    private Label lblReasonTitle;
    private Label lblReasonCounter;
    private Label lblReasonSubtitle;
    private TextBox txtReason;

    private TextBox _editorReasonView;

    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterActions;
    private Button btnPrimaryPropose;
    private Button btnInvite;
    private Button btnApprove;
    private Button btnReturn;
    private Button btnCloseFooter;
}
