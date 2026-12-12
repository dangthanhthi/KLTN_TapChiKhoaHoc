using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmDuyetPhatHanhSo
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
        flpHeaderButtons = new FlowLayoutPanel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        flpHeaderBadges = new FlowLayoutPanel();
        lblStageBadge = new Label();
        lblStatusBadge = new Label();
        lblRoleBadge = new Label();
        lblIssueMeta = new Label();
        lblIssueTitle = new Label();

        pnlBanners = new Panel();
        pnlRecoveryBanner = new Panel();
        btnRetry = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblRecoveryMessage = new Label();
        pnlOutcomeBanner = new Panel();
        lblOutcomeMessage = new Label();
        pnlErrorBanner = new Panel();
        lblErrorMessage = new Label();
        pnlNoticeBanner = new Panel();
        lblNoticeMessage = new Label();

        pnlContent = new Panel();
        tabControl = new TabControl();
        tabDossier = new TabPage();
        tabVerification = new TabPage();
        tabHistory = new TabPage();

        // Tab 1: Dossier controls
        pnlDossierScroll = new Panel();

        // Card 1: Dossier selector & meta
        pnlDossierSelectorCard = new Panel();
        pnlDossierToggleRow = new Panel();
        lblDossierHeader = new Label();
        flpDossierToggle = new FlowLayoutPanel();
        radSubmissionDossier = new RadioButton();
        radCurrentDossier = new RadioButton();
        tblDossierMeta = new TableLayoutPanel();
        lblMetaDossierVersionTitle = new Label();
        lblMetaDossierVersionValue = new Label();
        lblMetaSubmissionInfoTitle = new Label();
        lblMetaSubmissionInfoValue = new Label();
        lblMetaDecisionInfoTitle = new Label();
        lblMetaDecisionInfoValue = new Label();
        lblMetaPublicationInfoTitle = new Label();
        lblMetaPublicationInfoValue = new Label();
        lblDossierNoteTitle = new Label();
        txtSubmissionNote = new TextBox();

        // Card 2: Articles in dossier
        pnlArticlesCard = new Panel();
        pnlArticlesHeader = new Panel();
        lblArticlesTitle = new Label();
        flpArtButtons = new FlowLayoutPanel();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        dgvArticles = new DataGridView();
        colArtCode = new DataGridViewTextBoxColumn();
        colArtTitle = new DataGridViewTextBoxColumn();
        colArtPages = new DataGridViewTextBoxColumn();
        colArtDoi = new DataGridViewTextBoxColumn();
        colArtDoiState = new DataGridViewTextBoxColumn();
        colArtPdf = new DataGridViewTextBoxColumn();
        colArtFileKey = new DataGridViewTextBoxColumn();

        // Card 3: Action card
        pnlActionCard = new Panel();
        lblActionCardTitle = new Label();
        flpActionRadios = new FlowLayoutPanel();
        radSubmit = new RadioButton();
        radApprove = new RadioButton();
        radPublish = new RadioButton();
        radReturn = new RadioButton();
        chkContentsChecked = new CheckBox();
        lblNoteTitle = new Label();
        txtActionNote = new TextBox();
        pnlNoteFooter = new Panel();
        lblNoteCounter = new Label();

        // Tab 2: Verification controls
        pnlVerificationScroll = new Panel();
        pnlFindingsCard = new Panel();
        lblFindingsHeader = new Label();
        pnlStageNotice = new Panel();
        lblStageNotice = new Label();
        dgvFindings = new DataGridView();
        colFindCode = new DataGridViewTextBoxColumn();
        colFindArticle = new DataGridViewTextBoxColumn();
        colFindMessage = new DataGridViewTextBoxColumn();

        // Tab 3: History controls
        pnlHistorySplit = new SplitContainer();
        pnlActionsListCard = new Panel();
        lblActionsHeader = new Label();
        dgvActions = new DataGridView();
        colActAt = new DataGridViewTextBoxColumn();
        colActName = new DataGridViewTextBoxColumn();
        colActActor = new DataGridViewTextBoxColumn();
        colActRole = new DataGridViewTextBoxColumn();
        colActNote = new DataGridViewTextBoxColumn();

        pnlHistoryDetailCard = new Panel();
        lblHistDetailTitle = new Label();
        lblHistActionNote = new Label();
        dgvHistoryArticles = new DataGridView();
        colHistArtCode = new DataGridViewTextBoxColumn();
        colHistArtTitle = new DataGridViewTextBoxColumn();
        colHistArtPages = new DataGridViewTextBoxColumn();
        colHistArtDoi = new DataGridViewTextBoxColumn();
        colHistArtFileKey = new DataGridViewTextBoxColumn();
        flpHistoryActions = new FlowLayoutPanel();
        btnDownloadHistoryFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFileHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();

        // Footer
        pnlFooter = new Panel();
        lblFooterHint = new Label();
        flpFooterButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnExecute = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        flpHeaderBadges.SuspendLayout();
        pnlBanners.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlNoticeBanner.SuspendLayout();
        pnlContent.SuspendLayout();
        tabControl.SuspendLayout();

        // Tab 1 layout
        tabDossier.SuspendLayout();
        pnlDossierScroll.SuspendLayout();
        pnlDossierSelectorCard.SuspendLayout();
        pnlDossierToggleRow.SuspendLayout();
        flpDossierToggle.SuspendLayout();
        tblDossierMeta.SuspendLayout();
        pnlArticlesCard.SuspendLayout();
        pnlArticlesHeader.SuspendLayout();
        flpArtButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvArticles).BeginInit();
        pnlActionCard.SuspendLayout();
        flpActionRadios.SuspendLayout();
        pnlNoteFooter.SuspendLayout();

        // Tab 2 layout
        tabVerification.SuspendLayout();
        pnlVerificationScroll.SuspendLayout();
        pnlFindingsCard.SuspendLayout();
        pnlStageNotice.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFindings).BeginInit();

        // Tab 3 layout
        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        pnlActionsListCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryArticles).BeginInit();
        flpHistoryActions.SuspendLayout();

        // Footer layout
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();

        // ==========================================
        // pnlHeader
        // ==========================================
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 14, 20, 12);
        pnlHeader.Controls.Add(flpHeaderButtons);
        pnlHeader.Controls.Add(lblIssueMeta);
        pnlHeader.Controls.Add(lblIssueTitle);
        pnlHeader.Controls.Add(flpHeaderBadges);

        // flpHeaderButtons
        flpHeaderButtons.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.FlowDirection = FlowDirection.RightToLeft;
        flpHeaderButtons.Location = new Point(850, 12);
        flpHeaderButtons.Controls.Add(btnClose);
        flpHeaderButtons.Controls.Add(btnReload);

        // btnClose
        btnClose.Name = "btnClose";
        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Padding = new Padding(10, 2, 10, 2);
        btnClose.Height = 32;
        btnClose.AutoSize = true;
        btnClose.Cursor = Cursors.Hand;
        btnClose.UseVisualStyleBackColor = false;

        // btnReload
        btnReload.Name = "btnReload";
        btnReload.Text = "Tải lại";
        btnReload.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.BackColor = Color.White;
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.Padding = new Padding(10, 2, 10, 2);
        btnReload.Margin = new Padding(0, 0, 6, 0);
        btnReload.Height = 32;
        btnReload.AutoSize = true;
        btnReload.Cursor = Cursors.Hand;
        btnReload.UseVisualStyleBackColor = false;

        // flpHeaderBadges
        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.Controls.Add(lblStageBadge);
        flpHeaderBadges.Controls.Add(lblStatusBadge);
        flpHeaderBadges.Controls.Add(lblRoleBadge);
        flpHeaderBadges.Margin = new Padding(0);
        flpHeaderBadges.Padding = new Padding(0, 0, 0, 6);

        // lblStageBadge
        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.Padding = new Padding(8, 3, 8, 3);
        lblStageBadge.Margin = new Padding(0, 0, 6, 0);
        lblStageBadge.Text = "PHÁT HÀNH: CHUẨN BỊ";
        lblStageBadge.UseMnemonic = false;

        // lblStatusBadge
        lblStatusBadge.AutoSize = true;
        lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStatusBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStatusBadge.BackColor = System.Drawing.Color.Transparent;
        lblStatusBadge.Padding = new Padding(8, 3, 8, 3);
        lblStatusBadge.Margin = new Padding(0, 0, 6, 0);
        lblStatusBadge.Text = "Trạng thái số: —";
        lblStatusBadge.UseMnemonic = false;

        // lblRoleBadge
        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.Padding = new Padding(8, 3, 8, 3);
        lblRoleBadge.Margin = new Padding(0);
        lblRoleBadge.Text = "Vai trò: —";
        lblRoleBadge.UseMnemonic = false;

        // lblIssueTitle
        lblIssueTitle.Dock = DockStyle.Top;
        lblIssueTitle.AutoSize = true;
        lblIssueTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblIssueTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblIssueTitle.Padding = new Padding(0, 0, 0, 4);
        lblIssueTitle.Text = "Số tạp chí: —";
        lblIssueTitle.UseMnemonic = false;

        // lblIssueMeta
        lblIssueMeta.Dock = DockStyle.Top;
        lblIssueMeta.AutoSize = true;
        lblIssueMeta.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblIssueMeta.ForeColor = Color.FromArgb(71, 85, 105);
        lblIssueMeta.Text = "Tập / Số / Năm: —";
        lblIssueMeta.UseMnemonic = false;

        // ==========================================
        // pnlBanners
        // ==========================================
        pnlBanners.Dock = DockStyle.Top;
        pnlBanners.AutoSize = true;
        pnlBanners.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBanners.Controls.Add(pnlRecoveryBanner);
        pnlBanners.Controls.Add(pnlOutcomeBanner);
        pnlBanners.Controls.Add(pnlErrorBanner);
        pnlBanners.Controls.Add(pnlNoticeBanner);

        // pnlRecoveryBanner
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
        pnlRecoveryBanner.Padding = new Padding(20, 8, 20, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryMessage);

        lblRecoveryMessage.Dock = DockStyle.Left;
        lblRecoveryMessage.AutoSize = true;
        lblRecoveryMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRecoveryMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryMessage.Text = "Kiểm tra lại kết quả:";
        lblRecoveryMessage.UseMnemonic = false;

        btnRetry.Dock = DockStyle.Right;
        btnRetry.Text = "Thử lại";
        btnRetry.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.Padding = new Padding(12, 2, 12, 2);
        btnRetry.Height = 30;
        btnRetry.AutoSize = true;
        btnRetry.Cursor = Cursors.Hand;
        btnRetry.UseVisualStyleBackColor = false;

        // pnlOutcomeBanner
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = System.Drawing.Color.White;
        pnlOutcomeBanner.Padding = new Padding(20, 8, 20, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Text = "Kết quả:";
        lblOutcomeMessage.UseMnemonic = false;

        // pnlErrorBanner
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 226, 226);
        pnlErrorBanner.Padding = new Padding(20, 8, 20, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblErrorMessage.ForeColor = Color.FromArgb(153, 27, 27);
        lblErrorMessage.Text = "Lỗi:";
        lblErrorMessage.UseMnemonic = false;

        // pnlNoticeBanner
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.FromArgb(241, 245, 249);
        pnlNoticeBanner.Padding = new Padding(20, 8, 20, 8);
        pnlNoticeBanner.Visible = false;
        pnlNoticeBanner.Controls.Add(lblNoticeMessage);

        lblNoticeMessage.Dock = DockStyle.Top;
        lblNoticeMessage.AutoSize = true;
        lblNoticeMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblNoticeMessage.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoticeMessage.Text = "Lưu ý:";
        lblNoticeMessage.UseMnemonic = false;

        // ==========================================
        // pnlContent & TabControl
        // ==========================================
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.BackColor = Color.FromArgb(243, 248, 253);
        pnlContent.Padding = new Padding(16, 10, 16, 10);
        pnlContent.Controls.Add(tabControl);

        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        tabControl.Controls.Add(tabDossier);
        tabControl.Controls.Add(tabVerification);

        // ==========================================
        // Tab 1: tabDossier
        // ==========================================
        tabDossier.Text = "Hồ sơ phát hành";
        tabDossier.BackColor = Color.FromArgb(243, 248, 253);
        tabDossier.Padding = new Padding(12);
        tabDossier.Controls.Add(pnlDossierScroll);

        pnlDossierScroll.Dock = DockStyle.Fill;
        pnlDossierScroll.AutoScroll = true;
        pnlDossierScroll.Controls.Add(pnlActionCard);
        pnlDossierScroll.Controls.Add(pnlArticlesCard);
        pnlDossierScroll.Controls.Add(pnlDossierSelectorCard);

        // ------------------------------------------
        // Card 1: pnlDossierSelectorCard
        // ------------------------------------------
        pnlDossierSelectorCard.Dock = DockStyle.Top;
        pnlDossierSelectorCard.AutoSize = true;
        pnlDossierSelectorCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDossierSelectorCard.BackColor = Color.White;
        pnlDossierSelectorCard.Padding = new Padding(16);
        pnlDossierSelectorCard.Margin = new Padding(0, 0, 0, 12);
        pnlDossierSelectorCard.Controls.Add(txtSubmissionNote);
        pnlDossierSelectorCard.Controls.Add(lblDossierNoteTitle);
        pnlDossierSelectorCard.Controls.Add(tblDossierMeta);
        pnlDossierSelectorCard.Controls.Add(pnlDossierToggleRow);

        pnlDossierToggleRow.Dock = DockStyle.Top;
        pnlDossierToggleRow.Height = 36;
        pnlDossierToggleRow.Controls.Add(flpDossierToggle);
        pnlDossierToggleRow.Controls.Add(lblDossierHeader);

        lblDossierHeader.Dock = DockStyle.Left;
        lblDossierHeader.AutoSize = true;
        lblDossierHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblDossierHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblDossierHeader.Padding = new Padding(0, 4, 0, 0);
        lblDossierHeader.Text = "Bộ hồ sơ đang xem:";
        lblDossierHeader.UseMnemonic = false;

        flpDossierToggle.Dock = DockStyle.Right;
        flpDossierToggle.AutoSize = true;
        flpDossierToggle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpDossierToggle.FlowDirection = FlowDirection.LeftToRight;
        flpDossierToggle.Controls.Add(radSubmissionDossier);
        flpDossierToggle.Controls.Add(radCurrentDossier);

        radSubmissionDossier.AutoSize = true;
        radSubmissionDossier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radSubmissionDossier.ForeColor = Color.FromArgb(3, 105, 161);
        radSubmissionDossier.Margin = new Padding(0, 4, 10, 0);
        radSubmissionDossier.Text = "Bộ hồ sơ đã trình Tổng biên tập";
        radSubmissionDossier.UseVisualStyleBackColor = true;

        radCurrentDossier.AutoSize = true;
        radCurrentDossier.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        radCurrentDossier.ForeColor = Color.FromArgb(71, 85, 105);
        radCurrentDossier.Margin = new Padding(0, 4, 0, 0);
        radCurrentDossier.Text = "Hồ sơ hiện tại";
        radCurrentDossier.UseVisualStyleBackColor = true;

        tblDossierMeta.Dock = DockStyle.Top;
        tblDossierMeta.AutoSize = true;
        tblDossierMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDossierMeta.ColumnCount = 2;
        tblDossierMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tblDossierMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblDossierMeta.RowCount = 4;
        tblDossierMeta.RowStyles.Add(new RowStyle());
        tblDossierMeta.RowStyles.Add(new RowStyle());
        tblDossierMeta.RowStyles.Add(new RowStyle());
        tblDossierMeta.RowStyles.Add(new RowStyle());
        tblDossierMeta.Controls.Add(lblMetaDossierVersionTitle, 0, 0);
        tblDossierMeta.Controls.Add(lblMetaDossierVersionValue, 1, 0);
        tblDossierMeta.Controls.Add(lblMetaSubmissionInfoTitle, 0, 1);
        tblDossierMeta.Controls.Add(lblMetaSubmissionInfoValue, 1, 1);
        tblDossierMeta.Controls.Add(lblMetaDecisionInfoTitle, 0, 2);
        tblDossierMeta.Controls.Add(lblMetaDecisionInfoValue, 1, 2);
        tblDossierMeta.Controls.Add(lblMetaPublicationInfoTitle, 0, 3);
        tblDossierMeta.Controls.Add(lblMetaPublicationInfoValue, 1, 3);
        tblDossierMeta.Margin = new Padding(0, 6, 0, 8);

        lblMetaDossierVersionTitle.Dock = DockStyle.Top;
        lblMetaDossierVersionTitle.AutoSize = true;
        lblMetaDossierVersionTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaDossierVersionTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaDossierVersionTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaDossierVersionTitle.Text = "Phiên bản xếp số:";
        lblMetaDossierVersionTitle.UseMnemonic = false;

        lblMetaDossierVersionValue.Dock = DockStyle.Top;
        lblMetaDossierVersionValue.AutoSize = true;
        lblMetaDossierVersionValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblMetaDossierVersionValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaDossierVersionValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaDossierVersionValue.Text = "—";
        lblMetaDossierVersionValue.UseMnemonic = false;

        lblMetaSubmissionInfoTitle.Dock = DockStyle.Top;
        lblMetaSubmissionInfoTitle.AutoSize = true;
        lblMetaSubmissionInfoTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaSubmissionInfoTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaSubmissionInfoTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaSubmissionInfoTitle.Text = "Thông tin gửi duyệt:";
        lblMetaSubmissionInfoTitle.UseMnemonic = false;

        lblMetaSubmissionInfoValue.Dock = DockStyle.Top;
        lblMetaSubmissionInfoValue.AutoSize = true;
        lblMetaSubmissionInfoValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblMetaSubmissionInfoValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaSubmissionInfoValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaSubmissionInfoValue.Text = "—";
        lblMetaSubmissionInfoValue.UseMnemonic = false;

        lblMetaDecisionInfoTitle.Dock = DockStyle.Top;
        lblMetaDecisionInfoTitle.AutoSize = true;
        lblMetaDecisionInfoTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaDecisionInfoTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaDecisionInfoTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaDecisionInfoTitle.Text = "Quyết định của Tổng biên tập:";
        lblMetaDecisionInfoTitle.UseMnemonic = false;

        lblMetaDecisionInfoValue.Dock = DockStyle.Top;
        lblMetaDecisionInfoValue.AutoSize = true;
        lblMetaDecisionInfoValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblMetaDecisionInfoValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaDecisionInfoValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaDecisionInfoValue.Text = "—";
        lblMetaDecisionInfoValue.UseMnemonic = false;

        lblMetaPublicationInfoTitle.Dock = DockStyle.Top;
        lblMetaPublicationInfoTitle.AutoSize = true;
        lblMetaPublicationInfoTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaPublicationInfoTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMetaPublicationInfoTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaPublicationInfoTitle.Text = "Thời điểm phát hành:";
        lblMetaPublicationInfoTitle.UseMnemonic = false;

        lblMetaPublicationInfoValue.Dock = DockStyle.Top;
        lblMetaPublicationInfoValue.AutoSize = true;
        lblMetaPublicationInfoValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblMetaPublicationInfoValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaPublicationInfoValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaPublicationInfoValue.Text = "—";
        lblMetaPublicationInfoValue.UseMnemonic = false;

        lblDossierNoteTitle.Dock = DockStyle.Top;
        lblDossierNoteTitle.AutoSize = true;
        lblDossierNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDossierNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblDossierNoteTitle.Padding = new Padding(0, 6, 0, 4);
        lblDossierNoteTitle.Text = "Ghi chú trình duyệt / Căn cứ quyết định:";
        lblDossierNoteTitle.UseMnemonic = false;

        txtSubmissionNote.Dock = DockStyle.Top;
        txtSubmissionNote.Height = 56;
        txtSubmissionNote.Multiline = true;
        txtSubmissionNote.ReadOnly = true;
        txtSubmissionNote.ScrollBars = ScrollBars.Vertical;
        txtSubmissionNote.BackColor = Color.FromArgb(248, 250, 252);
        txtSubmissionNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtSubmissionNote.ForeColor = Color.FromArgb(15, 23, 42);

        // ------------------------------------------
        // Card 2: pnlArticlesCard
        // ------------------------------------------
        pnlArticlesCard.Dock = DockStyle.Top;
        pnlArticlesCard.AutoSize = true;
        pnlArticlesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlArticlesCard.BackColor = Color.White;
        pnlArticlesCard.Padding = new Padding(16);
        pnlArticlesCard.Margin = new Padding(0, 12, 0, 12);
        pnlArticlesCard.Controls.Add(dgvArticles);
        pnlArticlesCard.Controls.Add(pnlArticlesHeader);

        pnlArticlesHeader.Dock = DockStyle.Top;
        pnlArticlesHeader.Height = 36;
        pnlArticlesHeader.Controls.Add(flpArtButtons);
        pnlArticlesHeader.Controls.Add(lblArticlesTitle);

        lblArticlesTitle.Dock = DockStyle.Left;
        lblArticlesTitle.AutoSize = true;
        lblArticlesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblArticlesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticlesTitle.Padding = new Padding(0, 4, 0, 0);
        lblArticlesTitle.Text = "Danh sách bài báo trong bộ hồ sơ:";
        lblArticlesTitle.UseMnemonic = false;

        flpArtButtons.Dock = DockStyle.Right;
        flpArtButtons.AutoSize = true;
        flpArtButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpArtButtons.FlowDirection = FlowDirection.RightToLeft;
        flpArtButtons.Controls.Add(btnDownloadFile);
        flpArtButtons.Controls.Add(btnOpenFile);

        btnDownloadFile.Name = "btnDownloadFile";
        btnDownloadFile.Text = "Tải PDF";
        btnDownloadFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFile.BackColor = Color.White;
        btnDownloadFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFile.Padding = new Padding(8, 2, 8, 2);
        btnDownloadFile.Margin = new Padding(4, 0, 0, 0);
        btnDownloadFile.Height = 28;
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Cursor = Cursors.Hand;
        btnDownloadFile.UseVisualStyleBackColor = false;

        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Text = "Mở PDF";
        btnOpenFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFile.BackColor = Color.White;
        btnOpenFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFile.Padding = new Padding(8, 2, 8, 2);
        btnOpenFile.Margin = new Padding(0);
        btnOpenFile.Height = 28;
        btnOpenFile.AutoSize = true;
        btnOpenFile.Cursor = Cursors.Hand;
        btnOpenFile.UseVisualStyleBackColor = false;

        // dgvArticles
        dgvArticles.Dock = DockStyle.Top;
        dgvArticles.Height = 200;
        dgvArticles.BackgroundColor = Color.White;
        dgvArticles.BorderStyle = BorderStyle.FixedSingle;
        dgvArticles.AllowUserToAddRows = false;
        dgvArticles.AllowUserToDeleteRows = false;
        dgvArticles.ReadOnly = true;
        dgvArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvArticles.MultiSelect = false;
        dgvArticles.Columns.AddRange(new DataGridViewColumn[] {
            colArtCode, colArtTitle, colArtPages, colArtDoi, colArtDoiState, colArtPdf, colArtFileKey
        });

        colArtCode.Name = "colArtCode";
        colArtCode.HeaderText = "Mã bài";
        colArtCode.Width = 95;

        colArtTitle.Name = "colArtTitle";
        colArtTitle.HeaderText = "Tiêu đề bài báo";
        colArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colArtPages.Name = "colArtPages";
        colArtPages.HeaderText = "Khoảng trang";
        colArtPages.Width = 100;

        colArtDoi.Name = "colArtDoi";
        colArtDoi.HeaderText = "Mã DOI";
        colArtDoi.Width = 140;

        colArtDoiState.Name = "colArtDoiState";
        colArtDoiState.HeaderText = "Trạng thái DOI";
        colArtDoiState.Width = 115;

        colArtPdf.Name = "colArtPdf";
        colArtPdf.HeaderText = "Bản in thử (PDF)";
        colArtPdf.Width = 130;

        colArtFileKey.Name = "colArtFileKey";
        colArtFileKey.Visible = false;

        // ------------------------------------------
        // Card 3: pnlActionCard
        // ------------------------------------------
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(16);
        pnlActionCard.Margin = new Padding(0, 12, 0, 12);
        pnlActionCard.Controls.Add(pnlNoteFooter);
        pnlActionCard.Controls.Add(txtActionNote);
        pnlActionCard.Controls.Add(lblNoteTitle);
        pnlActionCard.Controls.Add(chkContentsChecked);
        pnlActionCard.Controls.Add(flpActionRadios);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionCardTitle.Text = "Thao tác phê duyệt & phát hành:";
        lblActionCardTitle.UseMnemonic = false;

        flpActionRadios.Dock = DockStyle.Top;
        flpActionRadios.AutoSize = true;
        flpActionRadios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionRadios.FlowDirection = FlowDirection.LeftToRight;
        flpActionRadios.Padding = new Padding(0, 0, 0, 8);
        flpActionRadios.Controls.Add(radSubmit);
        flpActionRadios.Controls.Add(radApprove);
        flpActionRadios.Controls.Add(radPublish);
        flpActionRadios.Controls.Add(radReturn);

        radSubmit.AutoSize = true;
        radSubmit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        radSubmit.ForeColor = Color.FromArgb(3, 105, 161);
        radSubmit.Margin = new Padding(0, 0, 14, 0);
        radSubmit.Text = "Trình Tổng biên tập duyệt phát hành";
        radSubmit.UseVisualStyleBackColor = true;

        radApprove.AutoSize = true;
        radApprove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        radApprove.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radApprove.Margin = new Padding(0, 0, 14, 0);
        radApprove.Text = "Duyệt phát hành";
        radApprove.UseVisualStyleBackColor = true;

        radPublish.AutoSize = true;
        radPublish.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        radPublish.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radPublish.Margin = new Padding(0, 0, 14, 0);
        radPublish.Text = "Phát hành số";
        radPublish.UseVisualStyleBackColor = true;

        radReturn.AutoSize = true;
        radReturn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        radReturn.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radReturn.Margin = new Padding(0);
        radReturn.Text = "Trả hồ sơ yêu cầu điều chỉnh";
        radReturn.UseVisualStyleBackColor = true;

        chkContentsChecked.Dock = DockStyle.Top;
        chkContentsChecked.AutoSize = true;
        chkContentsChecked.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        chkContentsChecked.ForeColor = Color.FromArgb(15, 23, 42);
        chkContentsChecked.Padding = new Padding(0, 4, 0, 8);
        chkContentsChecked.Text = "Tôi đã kiểm tra danh sách bài, số trang và hồ sơ gốc";
        chkContentsChecked.UseVisualStyleBackColor = true;

        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoteTitle.Padding = new Padding(0, 6, 0, 4);
        lblNoteTitle.Text = "Ghi chú nội bộ / Ý kiến quyết định:";
        lblNoteTitle.UseMnemonic = false;

        txtActionNote.Dock = DockStyle.Top;
        txtActionNote.Height = 64;
        txtActionNote.Multiline = true;
        txtActionNote.ScrollBars = ScrollBars.Vertical;
        txtActionNote.MaxLength = 2000;
        txtActionNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtActionNote.ForeColor = Color.FromArgb(15, 23, 42);

        pnlNoteFooter.Dock = DockStyle.Top;
        pnlNoteFooter.Height = 22;
        pnlNoteFooter.Controls.Add(lblNoteCounter);

        lblNoteCounter.Dock = DockStyle.Right;
        lblNoteCounter.AutoSize = true;
        lblNoteCounter.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        lblNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblNoteCounter.Text = "0 / 2000 ký tự";
        lblNoteCounter.Visible = false;
        lblNoteCounter.UseMnemonic = false;

        // ==========================================
        // Tab 2: tabVerification
        // ==========================================
        tabVerification.Text = "Kiểm tra và căn cứ";
        tabVerification.BackColor = Color.FromArgb(243, 248, 253);
        tabVerification.Padding = new Padding(12);
        tabVerification.Controls.Add(pnlVerificationScroll);

        pnlVerificationScroll.Dock = DockStyle.Fill;
        pnlVerificationScroll.AutoScroll = true;
        pnlVerificationScroll.Controls.Add(pnlFindingsCard);

        pnlFindingsCard.Dock = DockStyle.Top;
        pnlFindingsCard.AutoSize = true;
        pnlFindingsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFindingsCard.BackColor = Color.White;
        pnlFindingsCard.Padding = new Padding(16);
        pnlFindingsCard.Controls.Add(dgvFindings);
        pnlFindingsCard.Controls.Add(pnlStageNotice);
        pnlFindingsCard.Controls.Add(lblFindingsHeader);

        lblFindingsHeader.Dock = DockStyle.Top;
        lblFindingsHeader.AutoSize = true;
        lblFindingsHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblFindingsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblFindingsHeader.Padding = new Padding(0, 0, 0, 10);
        lblFindingsHeader.Text = "Kết quả kiểm tra hồ sơ phát hành:";
        lblFindingsHeader.UseMnemonic = false;

        pnlStageNotice.Dock = DockStyle.Top;
        pnlStageNotice.AutoSize = true;
        pnlStageNotice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlStageNotice.BackColor = Color.FromArgb(240, 249, 255);
        pnlStageNotice.Padding = new Padding(12);
        pnlStageNotice.Margin = new Padding(0, 0, 0, 12);
        pnlStageNotice.Controls.Add(lblStageNotice);

        lblStageNotice.Dock = DockStyle.Top;
        lblStageNotice.AutoSize = true;
        lblStageNotice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblStageNotice.ForeColor = Color.FromArgb(3, 105, 161);
        lblStageNotice.Text = "Thông tin tiến trình:";
        lblStageNotice.UseMnemonic = false;

        dgvFindings.Dock = DockStyle.Top;
        dgvFindings.Height = 320;
        dgvFindings.BackgroundColor = Color.White;
        dgvFindings.BorderStyle = BorderStyle.FixedSingle;
        dgvFindings.AllowUserToAddRows = false;
        dgvFindings.AllowUserToDeleteRows = false;
        dgvFindings.ReadOnly = true;
        dgvFindings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFindings.MultiSelect = false;
        dgvFindings.Columns.AddRange(new DataGridViewColumn[] {
            colFindCode, colFindArticle, colFindMessage
        });

        colFindCode.Name = "colFindCode";
        colFindCode.HeaderText = "Phân loại";
        colFindCode.Width = 140;

        colFindArticle.Name = "colFindArticle";
        colFindArticle.HeaderText = "Bài liên quan";
        colFindArticle.Width = 120;

        colFindMessage.Name = "colFindMessage";
        colFindMessage.HeaderText = "Nội dung kiểm tra";
        colFindMessage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // ==========================================
        // Tab 3: tabHistory
        // ==========================================
        tabHistory.Text = "Lịch sử gửi duyệt";
        tabHistory.BackColor = Color.FromArgb(243, 248, 253);
        tabHistory.Padding = new Padding(12);
        tabHistory.Controls.Add(pnlHistorySplit);

        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 220;
        pnlHistorySplit.Panel1.Controls.Add(pnlActionsListCard);
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);

        pnlActionsListCard.Dock = DockStyle.Fill;
        pnlActionsListCard.BackColor = Color.White;
        pnlActionsListCard.Padding = new Padding(12);
        pnlActionsListCard.Controls.Add(dgvActions);
        pnlActionsListCard.Controls.Add(lblActionsHeader);

        lblActionsHeader.Dock = DockStyle.Top;
        lblActionsHeader.AutoSize = true;
        lblActionsHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActionsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblActionsHeader.Padding = new Padding(0, 0, 0, 8);
        lblActionsHeader.Text = "Lịch sử quyết định và phát hành:";
        lblActionsHeader.UseMnemonic = false;

        dgvActions.Dock = DockStyle.Fill;
        dgvActions.BackgroundColor = Color.White;
        dgvActions.BorderStyle = BorderStyle.FixedSingle;
        dgvActions.AllowUserToAddRows = false;
        dgvActions.AllowUserToDeleteRows = false;
        dgvActions.ReadOnly = true;
        dgvActions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvActions.MultiSelect = false;
        dgvActions.Columns.AddRange(new DataGridViewColumn[] {
            colActAt, colActName, colActActor, colActRole, colActNote
        });

        colActAt.Name = "colActAt";
        colActAt.HeaderText = "Thời điểm";
        colActAt.Width = 140;

        colActName.Name = "colActName";
        colActName.HeaderText = "Thao tác";
        colActName.Width = 140;

        colActActor.Name = "colActActor";
        colActActor.HeaderText = "Người thực hiện";
        colActActor.Width = 140;

        colActRole.Name = "colActRole";
        colActRole.HeaderText = "Vai trò";
        colActRole.Width = 100;

        colActNote.Name = "colActNote";
        colActNote.HeaderText = "Ghi chú / Căn cứ";
        colActNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // pnlHistoryDetailCard
        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Padding = new Padding(14);
        pnlHistoryDetailCard.Controls.Add(dgvHistoryArticles);
        pnlHistoryDetailCard.Controls.Add(flpHistoryActions);
        pnlHistoryDetailCard.Controls.Add(lblHistActionNote);
        pnlHistoryDetailCard.Controls.Add(lblHistDetailTitle);

        lblHistDetailTitle.Dock = DockStyle.Top;
        lblHistDetailTitle.AutoSize = true;
        lblHistDetailTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHistDetailTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistDetailTitle.Padding = new Padding(0, 0, 0, 4);
        lblHistDetailTitle.Text = "Thành phần bộ hồ sơ tại thời điểm thao tác:";
        lblHistDetailTitle.UseMnemonic = false;

        lblHistActionNote.Dock = DockStyle.Top;
        lblHistActionNote.AutoSize = true;
        lblHistActionNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblHistActionNote.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistActionNote.Padding = new Padding(0, 0, 0, 8);
        lblHistActionNote.Text = "Ghi chú: —";
        lblHistActionNote.UseMnemonic = false;

        flpHistoryActions.Dock = DockStyle.Bottom;
        flpHistoryActions.Height = 36;
        flpHistoryActions.FlowDirection = FlowDirection.LeftToRight;
        flpHistoryActions.Controls.Add(btnOpenFileHistory);
        flpHistoryActions.Controls.Add(btnDownloadHistoryFile);

        btnOpenFileHistory.Name = "btnOpenFileHistory";
        btnOpenFileHistory.Text = "Mở PDF bài được chọn";
        btnOpenFileHistory.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        btnOpenFileHistory.FlatStyle = FlatStyle.Flat;
        btnOpenFileHistory.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFileHistory.BackColor = Color.White;
        btnOpenFileHistory.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileHistory.Padding = new Padding(8, 2, 8, 2);
        btnOpenFileHistory.Margin = new Padding(0, 4, 8, 0);
        btnOpenFileHistory.Height = 28;
        btnOpenFileHistory.AutoSize = true;
        btnOpenFileHistory.Cursor = Cursors.Hand;
        btnOpenFileHistory.UseVisualStyleBackColor = false;

        btnDownloadHistoryFile.Name = "btnDownloadHistoryFile";
        btnDownloadHistoryFile.Text = "Tải PDF bài được chọn";
        btnDownloadHistoryFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        btnDownloadHistoryFile.FlatStyle = FlatStyle.Flat;
        btnDownloadHistoryFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadHistoryFile.BackColor = Color.White;
        btnDownloadHistoryFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadHistoryFile.Padding = new Padding(8, 2, 8, 2);
        btnDownloadHistoryFile.Margin = new Padding(0, 4, 0, 0);
        btnDownloadHistoryFile.Height = 28;
        btnDownloadHistoryFile.AutoSize = true;
        btnDownloadHistoryFile.Cursor = Cursors.Hand;
        btnDownloadHistoryFile.UseVisualStyleBackColor = false;

        dgvHistoryArticles.Dock = DockStyle.Fill;
        dgvHistoryArticles.BackgroundColor = Color.White;
        dgvHistoryArticles.BorderStyle = BorderStyle.FixedSingle;
        dgvHistoryArticles.AllowUserToAddRows = false;
        dgvHistoryArticles.AllowUserToDeleteRows = false;
        dgvHistoryArticles.ReadOnly = true;
        dgvHistoryArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistoryArticles.MultiSelect = false;
        dgvHistoryArticles.Columns.AddRange(new DataGridViewColumn[] {
            colHistArtCode, colHistArtTitle, colHistArtPages, colHistArtDoi, colHistArtFileKey
        });

        colHistArtCode.Name = "colHistArtCode";
        colHistArtCode.HeaderText = "Mã bài";
        colHistArtCode.Width = 95;

        colHistArtTitle.Name = "colHistArtTitle";
        colHistArtTitle.HeaderText = "Tiêu đề";
        colHistArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colHistArtPages.Name = "colHistArtPages";
        colHistArtPages.HeaderText = "Khoảng trang";
        colHistArtPages.Width = 110;

        colHistArtDoi.Name = "colHistArtDoi";
        colHistArtDoi.HeaderText = "Mã DOI";
        colHistArtDoi.Width = 140;

        colHistArtFileKey.Name = "colHistArtFileKey";
        colHistArtFileKey.Visible = false;

        // ==========================================
        // pnlFooter
        // ==========================================
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 60;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(20, 10, 20, 10);
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Controls.Add(lblFooterHint);

        lblFooterHint.Dock = DockStyle.Fill;
        lblFooterHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblFooterHint.ForeColor = Color.FromArgb(71, 85, 105);
        lblFooterHint.TextAlign = ContentAlignment.MiddleLeft;
        lblFooterHint.Text = "";
        lblFooterHint.UseMnemonic = false;

        flpFooterButtons.Dock = DockStyle.Right;
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        flpFooterButtons.Controls.Add(btnExecute);
        flpFooterButtons.Controls.Add(btnCloseFooter);

        btnExecute.Name = "btnExecute";
        btnExecute.Text = "Thực hiện thao tác";
        btnExecute.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExecute.FlatStyle = FlatStyle.Flat;
        btnExecute.FlatAppearance.BorderSize = 0;
        btnExecute.BackColor = Color.FromArgb(29, 161, 242);
        btnExecute.ForeColor = Color.White;
        btnExecute.Padding = new Padding(16, 4, 16, 4);
        btnExecute.Margin = new Padding(0, 0, 8, 0);
        btnExecute.Height = 36;
        btnExecute.AutoSize = true;
        btnExecute.Cursor = Cursors.Hand;
        btnExecute.UseVisualStyleBackColor = false;

        btnCloseFooter.Name = "btnCloseFooter";
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCloseFooter.BackColor = Color.White;
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.Padding = new Padding(14, 4, 14, 4);
        btnCloseFooter.Margin = new Padding(0);
        btnCloseFooter.Height = 36;
        btnCloseFooter.AutoSize = true;
        btnCloseFooter.Cursor = Cursors.Hand;
        btnCloseFooter.UseVisualStyleBackColor = false;
        btnExecute.Height = 36;
        btnExecute.AutoSize = true;
        btnExecute.Cursor = Cursors.Hand;
        btnExecute.UseVisualStyleBackColor = false;

        // Form setup
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1060, 760);
        MinimumSize = new Size(980, 680);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hồ sơ Trình duyệt & Phát hành số";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderButtons.ResumeLayout(false);
        flpHeaderButtons.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        pnlBanners.ResumeLayout(false);
        pnlBanners.PerformLayout();
        pnlRecoveryBanner.ResumeLayout(false);
        pnlRecoveryBanner.PerformLayout();
        pnlOutcomeBanner.ResumeLayout(false);
        pnlOutcomeBanner.PerformLayout();
        pnlErrorBanner.ResumeLayout(false);
        pnlErrorBanner.PerformLayout();
        pnlNoticeBanner.ResumeLayout(false);
        pnlNoticeBanner.PerformLayout();
        pnlContent.ResumeLayout(false);
        tabControl.ResumeLayout(false);

        tabDossier.ResumeLayout(false);
        pnlDossierScroll.ResumeLayout(false);
        pnlDossierScroll.PerformLayout();
        pnlDossierSelectorCard.ResumeLayout(false);
        pnlDossierSelectorCard.PerformLayout();
        pnlDossierToggleRow.ResumeLayout(false);
        pnlDossierToggleRow.PerformLayout();
        flpDossierToggle.ResumeLayout(false);
        flpDossierToggle.PerformLayout();
        tblDossierMeta.ResumeLayout(false);
        tblDossierMeta.PerformLayout();
        pnlArticlesCard.ResumeLayout(false);
        pnlArticlesCard.PerformLayout();
        pnlArticlesHeader.ResumeLayout(false);
        pnlArticlesHeader.PerformLayout();
        flpArtButtons.ResumeLayout(false);
        flpArtButtons.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvArticles).EndInit();
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        flpActionRadios.ResumeLayout(false);
        flpActionRadios.PerformLayout();
        pnlNoteFooter.ResumeLayout(false);
        pnlNoteFooter.PerformLayout();

        tabVerification.ResumeLayout(false);
        pnlVerificationScroll.ResumeLayout(false);
        pnlVerificationScroll.PerformLayout();
        pnlFindingsCard.ResumeLayout(false);
        pnlFindingsCard.PerformLayout();
        pnlStageNotice.ResumeLayout(false);
        pnlStageNotice.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFindings).EndInit();

        tabHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel2.ResumeLayout(false);
        pnlHistorySplit.Panel2.PerformLayout();
        pnlHistorySplit.ResumeLayout(false);
        pnlActionsListCard.ResumeLayout(false);
        pnlActionsListCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistoryDetailCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryArticles).EndInit();
        flpHistoryActions.ResumeLayout(false);
        flpHistoryActions.PerformLayout();

        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        Controls.Add(pnlContent);
        Controls.Add(pnlBanners);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private FlowLayoutPanel flpHeaderButtons;
    private Button btnReload;
    private Button btnClose;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblStageBadge;
    private Label lblStatusBadge;
    private Label lblRoleBadge;
    private Label lblIssueTitle;
    private Label lblIssueMeta;

    private Panel pnlBanners;
    private Panel pnlRecoveryBanner;
    private Label lblRecoveryMessage;
    private Button btnRetry;
    private Panel pnlOutcomeBanner;
    private Label lblOutcomeMessage;
    private Panel pnlErrorBanner;
    private Label lblErrorMessage;
    private Panel pnlNoticeBanner;
    private Label lblNoticeMessage;

    private Panel pnlContent;
    private TabControl tabControl;
    private TabPage tabDossier;
    private TabPage tabVerification;
    private TabPage tabHistory;

    // Tab 1 controls
    private Panel pnlDossierScroll;

    private Panel pnlDossierSelectorCard;
    private Panel pnlDossierToggleRow;
    private Label lblDossierHeader;
    private FlowLayoutPanel flpDossierToggle;
    private RadioButton radSubmissionDossier;
    private RadioButton radCurrentDossier;
    private TableLayoutPanel tblDossierMeta;
    private Label lblMetaDossierVersionTitle;
    private Label lblMetaDossierVersionValue;
    private Label lblMetaSubmissionInfoTitle;
    private Label lblMetaSubmissionInfoValue;
    private Label lblMetaDecisionInfoTitle;
    private Label lblMetaDecisionInfoValue;
    private Label lblMetaPublicationInfoTitle;
    private Label lblMetaPublicationInfoValue;
    private Label lblDossierNoteTitle;
    private TextBox txtSubmissionNote;

    private Panel pnlArticlesCard;
    private Panel pnlArticlesHeader;
    private Label lblArticlesTitle;
    private FlowLayoutPanel flpArtButtons;
    private Button btnDownloadFile;
    private Button btnOpenFile;
    private DataGridView dgvArticles;
    private DataGridViewTextBoxColumn colArtCode;
    private DataGridViewTextBoxColumn colArtTitle;
    private DataGridViewTextBoxColumn colArtPages;
    private DataGridViewTextBoxColumn colArtDoi;
    private DataGridViewTextBoxColumn colArtDoiState;
    private DataGridViewTextBoxColumn colArtPdf;
    private DataGridViewTextBoxColumn colArtFileKey;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private FlowLayoutPanel flpActionRadios;
    private RadioButton radSubmit;
    private RadioButton radApprove;
    private RadioButton radPublish;
    private RadioButton radReturn;
    private CheckBox chkContentsChecked;
    private Label lblNoteTitle;
    private TextBox txtActionNote;
    private Panel pnlNoteFooter;
    private Label lblNoteCounter;

    // Tab 2 controls
    private Panel pnlVerificationScroll;
    private Panel pnlFindingsCard;
    private Label lblFindingsHeader;
    private Panel pnlStageNotice;
    private Label lblStageNotice;
    private DataGridView dgvFindings;
    private DataGridViewTextBoxColumn colFindCode;
    private DataGridViewTextBoxColumn colFindArticle;
    private DataGridViewTextBoxColumn colFindMessage;

    // Tab 3 controls
    private SplitContainer pnlHistorySplit;
    private Panel pnlActionsListCard;
    private Label lblActionsHeader;
    private DataGridView dgvActions;
    private DataGridViewTextBoxColumn colActAt;
    private DataGridViewTextBoxColumn colActName;
    private DataGridViewTextBoxColumn colActActor;
    private DataGridViewTextBoxColumn colActRole;
    private DataGridViewTextBoxColumn colActNote;

    private Panel pnlHistoryDetailCard;
    private Label lblHistDetailTitle;
    private Label lblHistActionNote;
    private DataGridView dgvHistoryArticles;
    private DataGridViewTextBoxColumn colHistArtCode;
    private DataGridViewTextBoxColumn colHistArtTitle;
    private DataGridViewTextBoxColumn colHistArtPages;
    private DataGridViewTextBoxColumn colHistArtDoi;
    private DataGridViewTextBoxColumn colHistArtFileKey;
    private FlowLayoutPanel flpHistoryActions;
    private Button btnDownloadHistoryFile;
    private Button btnOpenFileHistory;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnCloseFooter;
    private Button btnExecute;
}
