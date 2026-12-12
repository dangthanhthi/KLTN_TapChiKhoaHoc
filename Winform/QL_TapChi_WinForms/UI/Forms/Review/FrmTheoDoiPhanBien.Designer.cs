namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTheoDoiPhanBien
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
        lblRound = new Label();
        lblStage = new Label();
        lblRoleNotice = new Label();
        flpHeaderButtons = new FlowLayoutPanel();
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

        pnlKpiBar = new Panel();
        tblKpi = new TableLayoutPanel();
        pnlKpiWaiting = new Panel();
        lblKpiWaitingTitle = new Label();
        lblWaitingCount = new Label();
        pnlKpiAccepted = new Panel();
        lblKpiAcceptedTitle = new Label();
        lblAcceptedCount = new Label();
        pnlKpiCompleted = new Panel();
        lblKpiCompletedTitle = new Label();
        lblCompletedCount = new Label();
        pnlKpiReserve = new Panel();
        lblKpiReserveTitle = new Label();
        lblReserveCount = new Label();

        pnlScrollContainer = new Panel();
        tblContent = new TableLayoutPanel();
        pnlLeftCard = new Panel();
        lblGridTitle = new Label();
        pnlSearchRow = new Panel();
        txtSearch = new TextBox();
        flpFilters = new FlowLayoutPanel();
        btnFilterAll = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnFilterWaiting = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnFilterReviewing = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnFilterCompleted = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnFilterReserve = new QL_TapChi_WinForms.UI.Components.ActionButton();
        dgvAssignments = new DataGridView();
        colReviewerName = new DataGridViewTextBoxColumn();
        colAffiliation = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colResponseDue = new DataGridViewTextBoxColumn();
        colCompletionDue = new DataGridViewTextBoxColumn();
        colEvaluation = new DataGridViewTextBoxColumn();

        pnlRightCard = new Panel();
        lblDetailHeader = new Label();
        pnlReviewerInfo = new Panel();
        lblDetailName = new Label();
        lblDetailAffiliation = new Label();
        tblDetailMeta = new TableLayoutPanel();
        lblMetaRoleTitle = new Label();
        lblDetailRole = new Label();
        lblMetaStatusTitle = new Label();
        lblDetailStatus = new Label();
        lblMetaResponseTitle = new Label();
        lblDetailResponseDue = new Label();
        lblMetaCompletionTitle = new Label();
        lblDetailCompletionDue = new Label();
        lblMetaEvaluationTitle = new Label();
        lblDetailEvaluation = new Label();
        lblMetaRecTitle = new Label();
        lblDetailRecommendation = new Label();
        lblMetaReminderTitle = new Label();
        lblDetailLastReminder = new Label();

        lblActionsHeader = new Label();
        flpActionButtons = new FlowLayoutPanel();
        btnActionRemind = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnActionExtendResponse = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnActionExtendReview = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnActionReplace = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlActionForm = new Panel();
        lblActionFormTitle = new Label();
        lblActionFormDesc = new Label();
        tblActionDates = new TableLayoutPanel();
        lblNewResponseDue = new Label();
        dtpNewResponseDue = new DateTimePicker();
        lblNewCompletionDue = new Label();
        dtpNewCompletionDue = new DateTimePicker();
        lblActionReasonTitle = new Label();
        txtActionReason = new TextBox();
        lblReasonCounter = new Label();
        flpActionFormFooter = new FlowLayoutPanel();
        btnConfirmAction = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCancelAction = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHistoryContainer = new Panel();
        btnToggleHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        dgvHistory = new DataGridView();
        colHistTime = new DataGridViewTextBoxColumn();
        colHistAction = new DataGridViewTextBoxColumn();
        colHistReason = new DataGridViewTextBoxColumn();

        ((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        pnlHeader.SuspendLayout();
        pnlHeaderTop.SuspendLayout();
        flpBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlKpiBar.SuspendLayout();
        tblKpi.SuspendLayout();
        pnlKpiWaiting.SuspendLayout();
        pnlKpiAccepted.SuspendLayout();
        pnlKpiCompleted.SuspendLayout();
        pnlKpiReserve.SuspendLayout();
        pnlScrollContainer.SuspendLayout();
        tblContent.SuspendLayout();
        pnlLeftCard.SuspendLayout();
        pnlSearchRow.SuspendLayout();
        flpFilters.SuspendLayout();
        pnlRightCard.SuspendLayout();
        pnlReviewerInfo.SuspendLayout();
        tblDetailMeta.SuspendLayout();
        flpActionButtons.SuspendLayout();
        pnlActionForm.SuspendLayout();
        tblActionDates.SuspendLayout();
        flpActionFormFooter.SuspendLayout();
        pnlHistoryContainer.SuspendLayout();
        SuspendLayout();

        // -------------------------------------------------------------
        // pnlHeader
        // -------------------------------------------------------------
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(22, 14, 22, 14);
        pnlHeader.Controls.Add(pnlErrorBanner);
        pnlHeader.Controls.Add(pnlOutcomeBanner);
        pnlHeader.Controls.Add(pnlRecoveryBanner);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(pnlHeaderTop);

        // pnlHeaderTop
        pnlHeaderTop.Dock = DockStyle.Top;
        pnlHeaderTop.Height = 40;
        pnlHeaderTop.Controls.Add(flpHeaderButtons);
        pnlHeaderTop.Controls.Add(flpBadges);

        // flpBadges
        flpBadges.Dock = DockStyle.Fill;
        flpBadges.FlowDirection = FlowDirection.LeftToRight;
        flpBadges.WrapContents = false;
        flpBadges.Controls.Add(lblArticleCode);
        flpBadges.Controls.Add(lblRound);
        flpBadges.Controls.Add(lblStage);
        flpBadges.Controls.Add(lblRoleNotice);

        // lblArticleCode
        lblArticleCode.AutoSize = true;
        lblArticleCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblArticleCode.ForeColor = Color.FromArgb(29, 161, 242);
        lblArticleCode.BackColor = Color.FromArgb(224, 242, 254);
        lblArticleCode.Padding = new Padding(8, 4, 8, 4);
        lblArticleCode.Margin = new Padding(0, 2, 8, 2);
        lblArticleCode.Text = "JST-0000";
        lblArticleCode.UseMnemonic = false;

        // lblRound
        lblRound.AutoSize = true;
        lblRound.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRound.ForeColor = Color.FromArgb(71, 85, 105);
        lblRound.BackColor = Color.FromArgb(241, 245, 249);
        lblRound.Padding = new Padding(8, 4, 8, 4);
        lblRound.Margin = new Padding(0, 2, 8, 2);
        lblRound.Text = "Vòng 1";
        lblRound.UseMnemonic = false;

        // lblStage
        lblStage.AutoSize = true;
        lblStage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStage.BackColor = System.Drawing.Color.Transparent;
        lblStage.Padding = new Padding(8, 4, 8, 4);
        lblStage.Margin = new Padding(0, 2, 8, 2);
        lblStage.Text = "Đang phản biện";
        lblStage.UseMnemonic = false;

        // lblRoleNotice
        lblRoleNotice.AutoSize = true;
        lblRoleNotice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleNotice.ForeColor = Color.FromArgb(100, 116, 139);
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
        btnReload.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.BackColor = Color.White;
        btnReload.ForeColor = Color.FromArgb(30, 41, 59);
        btnReload.Padding = new Padding(12, 4, 12, 4);
        btnReload.Margin = new Padding(4, 0, 4, 0);
        btnReload.Height = 36;
        btnReload.AutoSize = true;
        btnReload.Cursor = Cursors.Hand;

        // btnClose
        btnClose.Name = "btnClose";
        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Padding = new Padding(14, 4, 14, 4);
        btnClose.Margin = new Padding(4, 0, 0, 0);
        btnClose.Height = 36;
        btnClose.AutoSize = true;
        btnClose.Cursor = Cursors.Hand;

        // lblArticleTitle
        lblArticleTitle.Name = "lblArticleTitle";
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(22, 32, 43);
        lblArticleTitle.Padding = new Padding(0, 6, 0, 6);
        lblArticleTitle.Text = "Tiêu đề bản thảo đang tải...";
        lblArticleTitle.UseMnemonic = false;

        // pnlRecoveryBanner
        pnlRecoveryBanner.Name = "pnlRecoveryBanner";
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
        pnlRecoveryBanner.Padding = new Padding(14, 10, 14, 10);
        pnlRecoveryBanner.Margin = new Padding(0, 6, 0, 4);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryNotice);

        // lblRecoveryNotice
        lblRecoveryNotice.Dock = DockStyle.Fill;
        lblRecoveryNotice.AutoSize = true;
        lblRecoveryNotice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblRecoveryNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryNotice.Text = "Chưa xác nhận kết quả thao tác. Bấm \"Thử lại\" để kiểm tra yêu cầu này.";

        // btnRetry
        btnRetry.Name = "btnRetry";
        btnRetry.Dock = DockStyle.Right;
        btnRetry.Text = "Thử lại";
        btnRetry.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.Padding = new Padding(16, 4, 16, 4);
        btnRetry.Height = 34;
        btnRetry.AutoSize = true;
        btnRetry.Cursor = Cursors.Hand;

        // pnlOutcomeBanner
        pnlOutcomeBanner.Name = "pnlOutcomeBanner";
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = System.Drawing.Color.White;
        pnlOutcomeBanner.Padding = new Padding(14, 8, 14, 8);
        pnlOutcomeBanner.Margin = new Padding(0, 6, 0, 4);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        // lblOutcomeMessage
        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Text = "Đã ghi nhận thao tác.";

        // pnlErrorBanner
        pnlErrorBanner.Name = "pnlErrorBanner";
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 226, 226);
        pnlErrorBanner.Padding = new Padding(14, 8, 14, 8);
        pnlErrorBanner.Margin = new Padding(0, 6, 0, 4);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        // lblErrorMessage
        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblErrorMessage.ForeColor = Color.FromArgb(185, 28, 28);
        lblErrorMessage.Text = "";

        // -------------------------------------------------------------
        // pnlKpiBar (Summary Metrics)
        // -------------------------------------------------------------
        pnlKpiBar.Dock = DockStyle.Top;
        pnlKpiBar.Height = 84;
        pnlKpiBar.BackColor = Color.FromArgb(243, 248, 253);
        pnlKpiBar.Padding = new Padding(22, 10, 22, 6);
        pnlKpiBar.Controls.Add(tblKpi);

        // tblKpi
        tblKpi.Dock = DockStyle.Fill;
        tblKpi.ColumnCount = 4;
        tblKpi.RowCount = 1;
        tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpi.Controls.Add(pnlKpiWaiting, 0, 0);
        tblKpi.Controls.Add(pnlKpiAccepted, 1, 0);
        tblKpi.Controls.Add(pnlKpiCompleted, 2, 0);
        tblKpi.Controls.Add(pnlKpiReserve, 3, 0);

        // pnlKpiWaiting
        pnlKpiWaiting.Dock = DockStyle.Fill;
        pnlKpiWaiting.BackColor = Color.White;
        pnlKpiWaiting.Margin = new Padding(0, 0, 8, 0);
        pnlKpiWaiting.Padding = new Padding(12, 8, 12, 8);
        pnlKpiWaiting.Controls.Add(lblWaitingCount);
        pnlKpiWaiting.Controls.Add(lblKpiWaitingTitle);

        lblKpiWaitingTitle.Dock = DockStyle.Top;
        lblKpiWaitingTitle.AutoSize = true;
        lblKpiWaitingTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblKpiWaitingTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpiWaitingTitle.Text = "Chờ phản hồi";

        lblWaitingCount.Name = "lblWaitingCount";
        lblWaitingCount.Dock = DockStyle.Fill;
        lblWaitingCount.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        lblWaitingCount.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblWaitingCount.Text = "—";
        lblWaitingCount.TextAlign = ContentAlignment.MiddleLeft;

        // pnlKpiAccepted
        pnlKpiAccepted.Dock = DockStyle.Fill;
        pnlKpiAccepted.BackColor = Color.White;
        pnlKpiAccepted.Margin = new Padding(4, 0, 4, 0);
        pnlKpiAccepted.Padding = new Padding(12, 8, 12, 8);
        pnlKpiAccepted.Controls.Add(lblAcceptedCount);
        pnlKpiAccepted.Controls.Add(lblKpiAcceptedTitle);

        lblKpiAcceptedTitle.Dock = DockStyle.Top;
        lblKpiAcceptedTitle.AutoSize = true;
        lblKpiAcceptedTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblKpiAcceptedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpiAcceptedTitle.Text = "Đã nhận lời";

        lblAcceptedCount.Name = "lblAcceptedCount";
        lblAcceptedCount.Dock = DockStyle.Fill;
        lblAcceptedCount.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        lblAcceptedCount.ForeColor = Color.FromArgb(2, 132, 199);
        lblAcceptedCount.Text = "—";
        lblAcceptedCount.TextAlign = ContentAlignment.MiddleLeft;

        // pnlKpiCompleted
        pnlKpiCompleted.Dock = DockStyle.Fill;
        pnlKpiCompleted.BackColor = Color.White;
        pnlKpiCompleted.Margin = new Padding(4, 0, 4, 0);
        pnlKpiCompleted.Padding = new Padding(12, 8, 12, 8);
        pnlKpiCompleted.Controls.Add(lblCompletedCount);
        pnlKpiCompleted.Controls.Add(lblKpiCompletedTitle);

        lblKpiCompletedTitle.Dock = DockStyle.Top;
        lblKpiCompletedTitle.AutoSize = true;
        lblKpiCompletedTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblKpiCompletedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpiCompletedTitle.Text = "Đã có phiếu";

        lblCompletedCount.Name = "lblCompletedCount";
        lblCompletedCount.Dock = DockStyle.Fill;
        lblCompletedCount.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        lblCompletedCount.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblCompletedCount.Text = "—";
        lblCompletedCount.TextAlign = ContentAlignment.MiddleLeft;

        // pnlKpiReserve
        pnlKpiReserve.Dock = DockStyle.Fill;
        pnlKpiReserve.BackColor = Color.White;
        pnlKpiReserve.Margin = new Padding(8, 0, 0, 0);
        pnlKpiReserve.Padding = new Padding(12, 8, 12, 8);
        pnlKpiReserve.Controls.Add(lblReserveCount);
        pnlKpiReserve.Controls.Add(lblKpiReserveTitle);

        lblKpiReserveTitle.Dock = DockStyle.Top;
        lblKpiReserveTitle.AutoSize = true;
        lblKpiReserveTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblKpiReserveTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpiReserveTitle.Text = "Dự phòng";

        lblReserveCount.Name = "lblReserveCount";
        lblReserveCount.Dock = DockStyle.Fill;
        lblReserveCount.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        lblReserveCount.ForeColor = Color.FromArgb(71, 85, 105);
        lblReserveCount.Text = "—";
        lblReserveCount.TextAlign = ContentAlignment.MiddleLeft;

        // -------------------------------------------------------------
        // pnlScrollContainer (Dock Fill, AutoScroll)
        // -------------------------------------------------------------
        pnlScrollContainer.Dock = DockStyle.Fill;
        pnlScrollContainer.AutoScroll = true;
        pnlScrollContainer.BackColor = Color.FromArgb(243, 248, 253);
        pnlScrollContainer.Padding = new Padding(22, 4, 22, 14);
        pnlScrollContainer.Controls.Add(tblContent);

        // tblContent
        tblContent.Dock = DockStyle.Top;
        tblContent.AutoSize = true;
        tblContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblContent.ColumnCount = 2;
        tblContent.RowCount = 1;
        tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        tblContent.Controls.Add(pnlLeftCard, 0, 0);
        tblContent.Controls.Add(pnlRightCard, 1, 0);

        // -------------------------------------------------------------
        // LEFT CARD (Grid & Search & Filters)
        // -------------------------------------------------------------
        pnlLeftCard.Dock = DockStyle.Top;
        pnlLeftCard.AutoSize = true;
        pnlLeftCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLeftCard.BackColor = Color.White;
        pnlLeftCard.Padding = new Padding(16);
        pnlLeftCard.Margin = new Padding(0, 0, 8, 0);
        pnlLeftCard.Controls.Add(dgvAssignments);
        pnlLeftCard.Controls.Add(flpFilters);
        pnlLeftCard.Controls.Add(pnlSearchRow);
        pnlLeftCard.Controls.Add(lblGridTitle);

        // lblGridTitle
        lblGridTitle.Dock = DockStyle.Top;
        lblGridTitle.AutoSize = true;
        lblGridTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblGridTitle.ForeColor = Color.FromArgb(22, 32, 43);
        lblGridTitle.Margin = new Padding(0, 0, 0, 8);
        lblGridTitle.Text = "Danh sách chuyên gia phản biện:";

        // pnlSearchRow
        pnlSearchRow.Dock = DockStyle.Top;
        pnlSearchRow.Height = 44;
        pnlSearchRow.Padding = new Padding(0, 4, 0, 6);
        pnlSearchRow.Controls.Add(txtSearch);

        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        txtSearch.PlaceholderText = "Tìm chuyên gia theo tên, đơn vị...";

        // flpFilters
        flpFilters.Dock = DockStyle.Top;
        flpFilters.AutoSize = true;
        flpFilters.Padding = new Padding(0, 0, 0, 8);
        flpFilters.Controls.Add(btnFilterAll);
        flpFilters.Controls.Add(btnFilterWaiting);
        flpFilters.Controls.Add(btnFilterReviewing);
        flpFilters.Controls.Add(btnFilterCompleted);
        flpFilters.Controls.Add(btnFilterReserve);

        btnFilterAll.Text = "Tất cả";
        btnFilterWaiting.Text = "Chờ phản hồi";
        btnFilterReviewing.Text = "Đang đánh giá";
        btnFilterCompleted.Text = "Đã có phiếu";
        btnFilterReserve.Text = "Dự phòng";

        btnFilterAll.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnFilterAll.FlatStyle = FlatStyle.Flat;
        btnFilterAll.FlatAppearance.BorderSize = 1;
        btnFilterAll.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFilterAll.BackColor = Color.FromArgb(248, 250, 252);
        btnFilterAll.ForeColor = Color.FromArgb(51, 65, 85);
        btnFilterAll.Padding = new Padding(8, 2, 8, 2);
        btnFilterAll.Margin = new Padding(0, 0, 6, 0);
        btnFilterAll.Height = 32;
        btnFilterAll.AutoSize = true;
        btnFilterAll.Cursor = Cursors.Hand;

        btnFilterWaiting.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnFilterWaiting.FlatStyle = FlatStyle.Flat;
        btnFilterWaiting.FlatAppearance.BorderSize = 1;
        btnFilterWaiting.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFilterWaiting.BackColor = Color.FromArgb(248, 250, 252);
        btnFilterWaiting.ForeColor = Color.FromArgb(51, 65, 85);
        btnFilterWaiting.Padding = new Padding(8, 2, 8, 2);
        btnFilterWaiting.Margin = new Padding(0, 0, 6, 0);
        btnFilterWaiting.Height = 32;
        btnFilterWaiting.AutoSize = true;
        btnFilterWaiting.Cursor = Cursors.Hand;

        btnFilterReviewing.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnFilterReviewing.FlatStyle = FlatStyle.Flat;
        btnFilterReviewing.FlatAppearance.BorderSize = 1;
        btnFilterReviewing.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFilterReviewing.BackColor = Color.FromArgb(248, 250, 252);
        btnFilterReviewing.ForeColor = Color.FromArgb(51, 65, 85);
        btnFilterReviewing.Padding = new Padding(8, 2, 8, 2);
        btnFilterReviewing.Margin = new Padding(0, 0, 6, 0);
        btnFilterReviewing.Height = 32;
        btnFilterReviewing.AutoSize = true;
        btnFilterReviewing.Cursor = Cursors.Hand;

        btnFilterCompleted.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnFilterCompleted.FlatStyle = FlatStyle.Flat;
        btnFilterCompleted.FlatAppearance.BorderSize = 1;
        btnFilterCompleted.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFilterCompleted.BackColor = Color.FromArgb(248, 250, 252);
        btnFilterCompleted.ForeColor = Color.FromArgb(51, 65, 85);
        btnFilterCompleted.Padding = new Padding(8, 2, 8, 2);
        btnFilterCompleted.Margin = new Padding(0, 0, 6, 0);
        btnFilterCompleted.Height = 32;
        btnFilterCompleted.AutoSize = true;
        btnFilterCompleted.Cursor = Cursors.Hand;

        btnFilterReserve.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        btnFilterReserve.FlatStyle = FlatStyle.Flat;
        btnFilterReserve.FlatAppearance.BorderSize = 1;
        btnFilterReserve.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnFilterReserve.BackColor = Color.FromArgb(248, 250, 252);
        btnFilterReserve.ForeColor = Color.FromArgb(51, 65, 85);
        btnFilterReserve.Padding = new Padding(8, 2, 8, 2);
        btnFilterReserve.Margin = new Padding(0, 0, 6, 0);
        btnFilterReserve.Height = 32;
        btnFilterReserve.AutoSize = true;
        btnFilterReserve.Cursor = Cursors.Hand;


        // dgvAssignments
        dgvAssignments.Name = "dgvAssignments";
        dgvAssignments.Dock = DockStyle.Top;
        dgvAssignments.Height = 340;
        dgvAssignments.MinimumSize = new Size(0, 260);
        dgvAssignments.BackgroundColor = Color.White;
        dgvAssignments.BorderStyle = BorderStyle.FixedSingle;
        dgvAssignments.AllowUserToAddRows = false;
        dgvAssignments.AllowUserToDeleteRows = false;
        dgvAssignments.AllowUserToResizeRows = false;
        dgvAssignments.MultiSelect = false;
        dgvAssignments.ReadOnly = true;
        dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAssignments.Columns.AddRange(new DataGridViewColumn[] {
            colReviewerName, colAffiliation, colRole, colStatus, colResponseDue, colCompletionDue, colEvaluation
        });

        colReviewerName.DataPropertyName = "Name";
        colReviewerName.HeaderText = "Chuyên gia";
        colReviewerName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colReviewerName.MinimumWidth = 140;

        colAffiliation.DataPropertyName = "Affiliation";
        colAffiliation.HeaderText = "Đơn vị";
        colAffiliation.Width = 130;

        colRole.HeaderText = "Vai trò";
        colRole.Width = 110;

        colStatus.HeaderText = "Trạng thái";
        colStatus.Width = 135;

        colResponseDue.HeaderText = "Hạn trả lời";
        colResponseDue.Width = 105;

        colCompletionDue.HeaderText = "Hạn nộp phiếu";
        colCompletionDue.Width = 105;

        colEvaluation.HeaderText = "Phiếu";
        colEvaluation.Width = 85;

        // -------------------------------------------------------------
        // RIGHT CARD (Selected Reviewer Detail & Actions)
        // -------------------------------------------------------------
        pnlRightCard.Dock = DockStyle.Top;
        pnlRightCard.AutoSize = true;
        pnlRightCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRightCard.BackColor = Color.White;
        pnlRightCard.Padding = new Padding(16);
        pnlRightCard.Margin = new Padding(8, 0, 0, 0);
        pnlRightCard.Controls.Add(pnlHistoryContainer);
        pnlRightCard.Controls.Add(pnlActionForm);
        pnlRightCard.Controls.Add(flpActionButtons);
        pnlRightCard.Controls.Add(lblActionsHeader);
        pnlRightCard.Controls.Add(pnlReviewerInfo);
        pnlRightCard.Controls.Add(lblDetailHeader);

        // lblDetailHeader
        lblDetailHeader.Dock = DockStyle.Top;
        lblDetailHeader.AutoSize = true;
        lblDetailHeader.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblDetailHeader.ForeColor = Color.FromArgb(22, 32, 43);
        lblDetailHeader.Margin = new Padding(0, 0, 0, 8);
        lblDetailHeader.Text = "Chi tiết chuyên gia được chọn:";

        // pnlReviewerInfo
        pnlReviewerInfo.Dock = DockStyle.Top;
        pnlReviewerInfo.AutoSize = true;
        pnlReviewerInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewerInfo.BackColor = Color.FromArgb(248, 250, 252);
        pnlReviewerInfo.Padding = new Padding(12, 10, 12, 10);
        pnlReviewerInfo.Margin = new Padding(0, 0, 0, 10);
        pnlReviewerInfo.Controls.Add(tblDetailMeta);
        pnlReviewerInfo.Controls.Add(lblDetailAffiliation);
        pnlReviewerInfo.Controls.Add(lblDetailName);

        lblDetailName.Name = "lblDetailName";
        lblDetailName.Dock = DockStyle.Top;
        lblDetailName.AutoSize = true;
        lblDetailName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblDetailName.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailName.Text = "—";
        lblDetailName.UseMnemonic = false;

        lblDetailAffiliation.Name = "lblDetailAffiliation";
        lblDetailAffiliation.Dock = DockStyle.Top;
        lblDetailAffiliation.AutoSize = true;
        lblDetailAffiliation.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailAffiliation.ForeColor = Color.FromArgb(71, 85, 105);
        lblDetailAffiliation.Padding = new Padding(0, 2, 0, 8);
        lblDetailAffiliation.Text = "—";
        lblDetailAffiliation.UseMnemonic = false;

        // tblDetailMeta
        tblDetailMeta.Dock = DockStyle.Top;
        tblDetailMeta.AutoSize = true;
        tblDetailMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDetailMeta.ColumnCount = 2;
        tblDetailMeta.RowCount = 7;
        tblDetailMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tblDetailMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblDetailMeta.Controls.Add(lblMetaRoleTitle, 0, 0);
        tblDetailMeta.Controls.Add(lblDetailRole, 1, 0);
        tblDetailMeta.Controls.Add(lblMetaStatusTitle, 0, 1);
        tblDetailMeta.Controls.Add(lblDetailStatus, 1, 1);
        tblDetailMeta.Controls.Add(lblMetaResponseTitle, 0, 2);
        tblDetailMeta.Controls.Add(lblDetailResponseDue, 1, 2);
        tblDetailMeta.Controls.Add(lblMetaCompletionTitle, 0, 3);
        tblDetailMeta.Controls.Add(lblDetailCompletionDue, 1, 3);
        tblDetailMeta.Controls.Add(lblMetaEvaluationTitle, 0, 4);
        tblDetailMeta.Controls.Add(lblDetailEvaluation, 1, 4);
        tblDetailMeta.Controls.Add(lblMetaRecTitle, 0, 5);
        tblDetailMeta.Controls.Add(lblDetailRecommendation, 1, 5);
        tblDetailMeta.Controls.Add(lblMetaReminderTitle, 0, 6);
        tblDetailMeta.Controls.Add(lblDetailLastReminder, 1, 6);

        lblMetaRoleTitle.Text = "Vai trò:";
        lblMetaStatusTitle.Text = "Trạng thái:";
        lblMetaResponseTitle.Text = "Hạn trả lời:";
        lblMetaCompletionTitle.Text = "Hạn nộp phiếu:";
        lblMetaEvaluationTitle.Text = "Phiếu đánh giá:";
        lblMetaRecTitle.Text = "Kiến nghị:";
        lblMetaReminderTitle.Text = "Nhắc gần nhất:";

        lblMetaRoleTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaRoleTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaRoleTitle.Dock = DockStyle.Fill;
        lblMetaRoleTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaRoleTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblMetaStatusTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaStatusTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaStatusTitle.Dock = DockStyle.Fill;
        lblMetaStatusTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaStatusTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblMetaResponseTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaResponseTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaResponseTitle.Dock = DockStyle.Fill;
        lblMetaResponseTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaResponseTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblMetaCompletionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaCompletionTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaCompletionTitle.Dock = DockStyle.Fill;
        lblMetaCompletionTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaCompletionTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblMetaEvaluationTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaEvaluationTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaEvaluationTitle.Dock = DockStyle.Fill;
        lblMetaEvaluationTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaEvaluationTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblMetaRecTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaRecTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaRecTitle.Dock = DockStyle.Fill;
        lblMetaRecTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaRecTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblMetaReminderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMetaReminderTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaReminderTitle.Dock = DockStyle.Fill;
        lblMetaReminderTitle.Margin = new Padding(0, 2, 4, 2);
        lblMetaReminderTitle.TextAlign = ContentAlignment.MiddleLeft;


        lblDetailRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailRole.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailRole.Dock = DockStyle.Fill;
        lblDetailRole.Margin = new Padding(0, 2, 0, 2);
        lblDetailRole.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailRole.Text = "—";
        lblDetailRole.UseMnemonic = false;

        lblDetailStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailStatus.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailStatus.Dock = DockStyle.Fill;
        lblDetailStatus.Margin = new Padding(0, 2, 0, 2);
        lblDetailStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailStatus.Text = "—";
        lblDetailStatus.UseMnemonic = false;

        lblDetailResponseDue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailResponseDue.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailResponseDue.Dock = DockStyle.Fill;
        lblDetailResponseDue.Margin = new Padding(0, 2, 0, 2);
        lblDetailResponseDue.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailResponseDue.Text = "—";
        lblDetailResponseDue.UseMnemonic = false;

        lblDetailCompletionDue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailCompletionDue.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailCompletionDue.Dock = DockStyle.Fill;
        lblDetailCompletionDue.Margin = new Padding(0, 2, 0, 2);
        lblDetailCompletionDue.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailCompletionDue.Text = "—";
        lblDetailCompletionDue.UseMnemonic = false;

        lblDetailEvaluation.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailEvaluation.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailEvaluation.Dock = DockStyle.Fill;
        lblDetailEvaluation.Margin = new Padding(0, 2, 0, 2);
        lblDetailEvaluation.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailEvaluation.Text = "—";
        lblDetailEvaluation.UseMnemonic = false;

        lblDetailRecommendation.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailRecommendation.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailRecommendation.Dock = DockStyle.Fill;
        lblDetailRecommendation.Margin = new Padding(0, 2, 0, 2);
        lblDetailRecommendation.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailRecommendation.Text = "—";
        lblDetailRecommendation.UseMnemonic = false;

        lblDetailLastReminder.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        lblDetailLastReminder.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailLastReminder.Dock = DockStyle.Fill;
        lblDetailLastReminder.Margin = new Padding(0, 2, 0, 2);
        lblDetailLastReminder.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailLastReminder.Text = "—";
        lblDetailLastReminder.UseMnemonic = false;


        // lblActionsHeader
        lblActionsHeader.Dock = DockStyle.Top;
        lblActionsHeader.AutoSize = true;
        lblActionsHeader.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblActionsHeader.ForeColor = Color.FromArgb(22, 32, 43);
        lblActionsHeader.Margin = new Padding(0, 8, 0, 6);
        lblActionsHeader.Text = "Thao tác xử lý phân công:";

        // flpActionButtons
        flpActionButtons.Dock = DockStyle.Top;
        flpActionButtons.AutoSize = true;
        flpActionButtons.Padding = new Padding(0, 0, 0, 8);
        flpActionButtons.Controls.Add(btnActionRemind);
        flpActionButtons.Controls.Add(btnActionExtendResponse);
        flpActionButtons.Controls.Add(btnActionExtendReview);
        flpActionButtons.Controls.Add(btnActionReplace);

        btnActionRemind.Name = "btnActionRemind";
        btnActionRemind.Text = "Nhắc hạn";

        btnActionExtendResponse.Name = "btnActionExtendResponse";
        btnActionExtendResponse.Text = "Gia hạn trả lời";

        btnActionExtendReview.Name = "btnActionExtendReview";
        btnActionExtendReview.Text = "Gia hạn nộp phiếu";

        btnActionReplace.Name = "btnActionReplace";
        btnActionReplace.Text = "Thay bằng dự phòng";

        btnActionRemind.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnActionRemind.FlatStyle = FlatStyle.Flat;
        btnActionRemind.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnActionRemind.BackColor = Color.White;
        btnActionRemind.ForeColor = Color.FromArgb(30, 41, 59);
        btnActionRemind.Padding = new Padding(10, 4, 10, 4);
        btnActionRemind.Margin = new Padding(0, 0, 8, 8);
        btnActionRemind.Height = 38;
        btnActionRemind.AutoSize = true;
        btnActionRemind.Cursor = Cursors.Hand;

        btnActionExtendResponse.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnActionExtendResponse.FlatStyle = FlatStyle.Flat;
        btnActionExtendResponse.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnActionExtendResponse.BackColor = Color.White;
        btnActionExtendResponse.ForeColor = Color.FromArgb(30, 41, 59);
        btnActionExtendResponse.Padding = new Padding(10, 4, 10, 4);
        btnActionExtendResponse.Margin = new Padding(0, 0, 8, 8);
        btnActionExtendResponse.Height = 38;
        btnActionExtendResponse.AutoSize = true;
        btnActionExtendResponse.Cursor = Cursors.Hand;

        btnActionExtendReview.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnActionExtendReview.FlatStyle = FlatStyle.Flat;
        btnActionExtendReview.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnActionExtendReview.BackColor = Color.White;
        btnActionExtendReview.ForeColor = Color.FromArgb(30, 41, 59);
        btnActionExtendReview.Padding = new Padding(10, 4, 10, 4);
        btnActionExtendReview.Margin = new Padding(0, 0, 8, 8);
        btnActionExtendReview.Height = 38;
        btnActionExtendReview.AutoSize = true;
        btnActionExtendReview.Cursor = Cursors.Hand;

        btnActionReplace.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnActionReplace.FlatStyle = FlatStyle.Flat;
        btnActionReplace.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnActionReplace.BackColor = Color.White;
        btnActionReplace.ForeColor = Color.FromArgb(30, 41, 59);
        btnActionReplace.Padding = new Padding(10, 4, 10, 4);
        btnActionReplace.Margin = new Padding(0, 0, 8, 8);
        btnActionReplace.Height = 38;
        btnActionReplace.AutoSize = true;
        btnActionReplace.Cursor = Cursors.Hand;


        // -------------------------------------------------------------
        // pnlActionForm (Dynamic action input area)
        // -------------------------------------------------------------
        pnlActionForm.Name = "pnlActionForm";
        pnlActionForm.Dock = DockStyle.Top;
        pnlActionForm.AutoSize = true;
        pnlActionForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionForm.BackColor = Color.FromArgb(240, 249, 255);
        pnlActionForm.Padding = new Padding(14);
        pnlActionForm.Margin = new Padding(0, 0, 0, 10);
        pnlActionForm.Visible = false;
        pnlActionForm.Controls.Add(flpActionFormFooter);
        pnlActionForm.Controls.Add(lblReasonCounter);
        pnlActionForm.Controls.Add(txtActionReason);
        pnlActionForm.Controls.Add(lblActionReasonTitle);
        pnlActionForm.Controls.Add(tblActionDates);
        pnlActionForm.Controls.Add(lblActionFormDesc);
        pnlActionForm.Controls.Add(lblActionFormTitle);

        // lblActionFormTitle
        lblActionFormTitle.Dock = DockStyle.Top;
        lblActionFormTitle.AutoSize = true;
        lblActionFormTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblActionFormTitle.ForeColor = Color.FromArgb(3, 105, 161);
        lblActionFormTitle.Text = "Xác nhận thao tác:";

        // lblActionFormDesc
        lblActionFormDesc.Dock = DockStyle.Top;
        lblActionFormDesc.AutoSize = true;
        lblActionFormDesc.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblActionFormDesc.ForeColor = Color.FromArgb(71, 85, 105);
        lblActionFormDesc.Padding = new Padding(0, 2, 0, 8);
        lblActionFormDesc.Text = "Vui lòng nhập thông tin yêu cầu.";

        // tblActionDates
        tblActionDates.Name = "tblActionDates";
        tblActionDates.Dock = DockStyle.Top;
        tblActionDates.AutoSize = true;
        tblActionDates.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblActionDates.ColumnCount = 2;
        tblActionDates.RowCount = 2;
        tblActionDates.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        tblActionDates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblActionDates.Controls.Add(lblNewResponseDue, 0, 0);
        tblActionDates.Controls.Add(dtpNewResponseDue, 1, 0);
        tblActionDates.Controls.Add(lblNewCompletionDue, 0, 1);
        tblActionDates.Controls.Add(dtpNewCompletionDue, 1, 1);
        tblActionDates.Padding = new Padding(0, 0, 0, 6);

        lblNewResponseDue.Text = "Hạn trả lời mới:";
        lblNewResponseDue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblNewResponseDue.ForeColor = Color.FromArgb(71, 85, 105);
        lblNewResponseDue.Dock = DockStyle.Fill;
        lblNewResponseDue.TextAlign = ContentAlignment.MiddleLeft;

        dtpNewResponseDue.Name = "dtpNewResponseDue";
        dtpNewResponseDue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        dtpNewResponseDue.Format = DateTimePickerFormat.Custom;
        dtpNewCompletionDue.CustomFormat = "dd/MM/yyyy";
        dtpNewResponseDue.CustomFormat = "dd/MM/yyyy";
        dtpNewResponseDue.Dock = DockStyle.Fill;
        dtpNewResponseDue.Margin = new Padding(0, 2, 0, 6);

        lblNewCompletionDue.Text = "Hạn nộp phiếu mới:";
        lblNewCompletionDue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblNewCompletionDue.ForeColor = Color.FromArgb(71, 85, 105);
        lblNewCompletionDue.Dock = DockStyle.Fill;
        lblNewCompletionDue.TextAlign = ContentAlignment.MiddleLeft;

        dtpNewCompletionDue.Name = "dtpNewCompletionDue";
        dtpNewCompletionDue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        dtpNewCompletionDue.Format = DateTimePickerFormat.Custom;
        dtpNewCompletionDue.CustomFormat = "dd/MM/yyyy";
        dtpNewCompletionDue.Dock = DockStyle.Fill;
        dtpNewCompletionDue.Margin = new Padding(0, 2, 0, 6);

        // lblActionReasonTitle
        lblActionReasonTitle.Dock = DockStyle.Top;
        lblActionReasonTitle.AutoSize = true;
        lblActionReasonTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblActionReasonTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblActionReasonTitle.Margin = new Padding(0, 4, 0, 4);
        lblActionReasonTitle.Text = "Lý do:";

        // txtActionReason
        txtActionReason.Name = "txtActionReason";
        txtActionReason.Dock = DockStyle.Top;
        txtActionReason.Height = 72;
        txtActionReason.Multiline = true;
        txtActionReason.WordWrap = true;
        txtActionReason.ScrollBars = ScrollBars.Vertical;
        txtActionReason.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        txtActionReason.PlaceholderText = "Nhập lý do thực hiện thao tác này...";

        // lblReasonCounter
        lblReasonCounter.Dock = DockStyle.Top;
        lblReasonCounter.AutoSize = true;
        lblReasonCounter.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblReasonCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblReasonCounter.Text = "0 / 2000 ký tự (tối thiểu 10 ký tự)";
        lblReasonCounter.Visible = false;
        lblReasonCounter.Padding = new Padding(0, 2, 0, 6);

        // flpActionFormFooter
        flpActionFormFooter.Dock = DockStyle.Top;
        flpActionFormFooter.AutoSize = true;
        flpActionFormFooter.FlowDirection = FlowDirection.LeftToRight;
        flpActionFormFooter.Controls.Add(btnConfirmAction);
        flpActionFormFooter.Controls.Add(btnCancelAction);

        btnConfirmAction.Name = "btnConfirmAction";
        btnConfirmAction.Text = "Xác nhận";
        btnConfirmAction.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnConfirmAction.FlatStyle = FlatStyle.Flat;
        btnConfirmAction.FlatAppearance.BorderSize = 0;
        btnConfirmAction.BackColor = Color.FromArgb(29, 161, 242);
        btnConfirmAction.ForeColor = Color.White;
        btnConfirmAction.Padding = new Padding(16, 6, 16, 6);
        btnConfirmAction.Margin = new Padding(0, 4, 8, 0);
        btnConfirmAction.Height = 40;
        btnConfirmAction.AutoSize = true;
        btnConfirmAction.Cursor = Cursors.Hand;

        btnCancelAction.Name = "btnCancelAction";
        btnCancelAction.Text = "Hủy";
        btnCancelAction.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        btnCancelAction.FlatStyle = FlatStyle.Flat;
        btnCancelAction.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancelAction.BackColor = Color.White;
        btnCancelAction.ForeColor = Color.FromArgb(71, 85, 105);
        btnCancelAction.Padding = new Padding(14, 6, 14, 6);
        btnCancelAction.Margin = new Padding(0, 4, 0, 0);
        btnCancelAction.Height = 40;
        btnCancelAction.AutoSize = true;
        btnCancelAction.Cursor = Cursors.Hand;

        // -------------------------------------------------------------
        // pnlHistoryContainer (Collapsible history of events)
        // -------------------------------------------------------------
        pnlHistoryContainer.Dock = DockStyle.Top;
        pnlHistoryContainer.AutoSize = true;
        pnlHistoryContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHistoryContainer.Margin = new Padding(0, 8, 0, 0);
        pnlHistoryContainer.Controls.Add(dgvHistory);
        pnlHistoryContainer.Controls.Add(btnToggleHistory);

        btnToggleHistory.Dock = DockStyle.Top;
        btnToggleHistory.Text = "▼ Lịch sử thao tác chuyên gia này (0)";
        btnToggleHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnToggleHistory.FlatStyle = FlatStyle.Flat;
        btnToggleHistory.FlatAppearance.BorderSize = 1;
        btnToggleHistory.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnToggleHistory.BackColor = Color.FromArgb(248, 250, 252);
        btnToggleHistory.ForeColor = Color.FromArgb(51, 65, 85);
        btnToggleHistory.TextAlign = ContentAlignment.MiddleLeft;
        btnToggleHistory.Padding = new Padding(10, 4, 10, 4);
        btnToggleHistory.Height = 38;
        btnToggleHistory.Cursor = Cursors.Hand;

        dgvHistory.Name = "dgvHistory";
        dgvHistory.Dock = DockStyle.Top;
        dgvHistory.Height = 150;
        dgvHistory.BackgroundColor = Color.White;
        dgvHistory.BorderStyle = BorderStyle.FixedSingle;
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.AllowUserToResizeRows = false;
        dgvHistory.ReadOnly = true;
        dgvHistory.RowHeadersVisible = false;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.Visible = false;
        dgvHistory.Columns.AddRange(new DataGridViewColumn[] {
            colHistTime, colHistAction, colHistReason
        });

        colHistTime.HeaderText = "Thời gian";
        colHistTime.Width = 135;

        colHistAction.HeaderText = "Thao tác";
        colHistAction.Width = 140;

        colHistReason.HeaderText = "Nội dung / Lý do";
        colHistReason.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // -------------------------------------------------------------
        // Form Setup
        // -------------------------------------------------------------
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1240, 780);
        MinimumSize = new Size(1080, 680);
        Text = "Theo dõi tiến trình phản biện bài báo";
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(pnlScrollContainer);
        Controls.Add(pnlKpiBar);
        Controls.Add(pnlHeader);

        Controls.SetChildIndex(pnlScrollContainer, 0);
        Controls.SetChildIndex(pnlKpiBar, 1);
        Controls.SetChildIndex(pnlHeader, 2);
        pnlHeaderTop.Controls.SetChildIndex(flpBadges, 0);
        pnlHeaderTop.Controls.SetChildIndex(flpHeaderButtons, 1);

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
        pnlKpiBar.ResumeLayout(false);
        tblKpi.ResumeLayout(false);
        pnlKpiWaiting.ResumeLayout(false);
        pnlKpiWaiting.PerformLayout();
        pnlKpiAccepted.ResumeLayout(false);
        pnlKpiAccepted.PerformLayout();
        pnlKpiCompleted.ResumeLayout(false);
        pnlKpiCompleted.PerformLayout();
        pnlKpiReserve.ResumeLayout(false);
        pnlKpiReserve.PerformLayout();
        pnlScrollContainer.ResumeLayout(false);
        pnlScrollContainer.PerformLayout();
        tblContent.ResumeLayout(false);
        tblContent.PerformLayout();
        pnlLeftCard.ResumeLayout(false);
        pnlLeftCard.PerformLayout();
        pnlSearchRow.ResumeLayout(false);
        pnlSearchRow.PerformLayout();
        flpFilters.ResumeLayout(false);
        flpFilters.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
        pnlRightCard.ResumeLayout(false);
        pnlRightCard.PerformLayout();
        pnlReviewerInfo.ResumeLayout(false);
        pnlReviewerInfo.PerformLayout();
        tblDetailMeta.ResumeLayout(false);
        tblDetailMeta.PerformLayout();
        flpActionButtons.ResumeLayout(false);
        flpActionButtons.PerformLayout();
        pnlActionForm.ResumeLayout(false);
        pnlActionForm.PerformLayout();
        tblActionDates.ResumeLayout(false);
        tblActionDates.PerformLayout();
        flpActionFormFooter.ResumeLayout(false);
        flpActionFormFooter.PerformLayout();
        pnlHistoryContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    protected Panel pnlHeader;
    protected Panel pnlHeaderTop;
    protected FlowLayoutPanel flpBadges;
    protected Label lblArticleCode;
    protected Label lblRound;
    protected Label lblStage;
    protected Label lblRoleNotice;
    protected FlowLayoutPanel flpHeaderButtons;
    protected Button btnReload;
    protected Button btnClose;
    protected Label lblArticleTitle;
    protected Panel pnlRecoveryBanner;
    protected Label lblRecoveryNotice;
    protected Button btnRetry;
    protected Panel pnlOutcomeBanner;
    protected Label lblOutcomeMessage;
    protected Panel pnlErrorBanner;
    protected Label lblErrorMessage;

    protected Panel pnlKpiBar;
    protected TableLayoutPanel tblKpi;
    protected Panel pnlKpiWaiting;
    protected Label lblKpiWaitingTitle;
    protected Label lblWaitingCount;
    protected Panel pnlKpiAccepted;
    protected Label lblKpiAcceptedTitle;
    protected Label lblAcceptedCount;
    protected Panel pnlKpiCompleted;
    protected Label lblKpiCompletedTitle;
    protected Label lblCompletedCount;
    protected Panel pnlKpiReserve;
    protected Label lblKpiReserveTitle;
    protected Label lblReserveCount;

    protected Panel pnlScrollContainer;
    protected TableLayoutPanel tblContent;
    protected Panel pnlLeftCard;
    protected Label lblGridTitle;
    protected Panel pnlSearchRow;
    protected TextBox txtSearch;
    protected FlowLayoutPanel flpFilters;
    protected Button btnFilterAll;
    protected Button btnFilterWaiting;
    protected Button btnFilterReviewing;
    protected Button btnFilterCompleted;
    protected Button btnFilterReserve;
    protected DataGridView dgvAssignments;
    protected DataGridViewTextBoxColumn colReviewerName;
    protected DataGridViewTextBoxColumn colAffiliation;
    protected DataGridViewTextBoxColumn colRole;
    protected DataGridViewTextBoxColumn colStatus;
    protected DataGridViewTextBoxColumn colResponseDue;
    protected DataGridViewTextBoxColumn colCompletionDue;
    protected DataGridViewTextBoxColumn colEvaluation;

    protected Panel pnlRightCard;
    protected Label lblDetailHeader;
    protected Panel pnlReviewerInfo;
    protected Label lblDetailName;
    protected Label lblDetailAffiliation;
    protected TableLayoutPanel tblDetailMeta;
    protected Label lblMetaRoleTitle;
    protected Label lblDetailRole;
    protected Label lblMetaStatusTitle;
    protected Label lblDetailStatus;
    protected Label lblMetaResponseTitle;
    protected Label lblDetailResponseDue;
    protected Label lblMetaCompletionTitle;
    protected Label lblDetailCompletionDue;
    protected Label lblMetaEvaluationTitle;
    protected Label lblDetailEvaluation;
    protected Label lblMetaRecTitle;
    protected Label lblDetailRecommendation;
    protected Label lblMetaReminderTitle;
    protected Label lblDetailLastReminder;

    protected Label lblActionsHeader;
    protected FlowLayoutPanel flpActionButtons;
    protected Button btnActionRemind;
    protected Button btnActionExtendResponse;
    protected Button btnActionExtendReview;
    protected Button btnActionReplace;

    protected Panel pnlActionForm;
    protected Label lblActionFormTitle;
    protected Label lblActionFormDesc;
    protected TableLayoutPanel tblActionDates;
    protected Label lblNewResponseDue;
    protected DateTimePicker dtpNewResponseDue;
    protected Label lblNewCompletionDue;
    protected DateTimePicker dtpNewCompletionDue;
    protected Label lblActionReasonTitle;
    protected TextBox txtActionReason;
    protected Label lblReasonCounter;
    protected FlowLayoutPanel flpActionFormFooter;
    protected Button btnConfirmAction;
    protected Button btnCancelAction;

    protected Panel pnlHistoryContainer;
    protected Button btnToggleHistory;
    protected DataGridView dgvHistory;
    protected DataGridViewTextBoxColumn colHistTime;
    protected DataGridViewTextBoxColumn colHistAction;
    protected DataGridViewTextBoxColumn colHistReason;
}
