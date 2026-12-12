using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmCheBanBanInThu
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
        btnViewDossier = new QL_TapChi_WinForms.UI.Components.ActionButton();
        flpHeaderBadges = new FlowLayoutPanel();
        lblStageBadge = new Label();
        lblStatusBadge = new Label();
        lblRoleBadge = new Label();
        lblArticleTitle = new Label();
        lblArticleCode = new Label();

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
        tabProduction = new TabPage();
        tabHistory = new TabPage();

        // Dossier tab controls
        pnlDossierScroll = new Panel();
        pnlBasisCard = new Panel();
        lblBasisHeader = new Label();
        tblBasis = new TableLayoutPanel();
        lblBasisKindTitle = new Label();
        lblBasisKindValue = new Label();
        lblBasisDecisionTitle = new Label();
        lblBasisDecisionValue = new Label();
        lblBasisAcceptedTitle = new Label();
        lblBasisAcceptedValue = new Label();
        lblBasisSourceFileTitle = new Label();
        lblBasisSourceFileValue = new Label();
        lblBasisWarning = new Label();
        pnlFilesCard = new Panel();
        lblFilesHeader = new Label();
        dgvFiles = new DataGridView();
        colFileKey = new DataGridViewTextBoxColumn();
        colFileName = new DataGridViewTextBoxColumn();
        colFileKind = new DataGridViewTextBoxColumn();
        colFileSize = new DataGridViewTextBoxColumn();
        colFileHash = new DataGridViewTextBoxColumn();
        flpFileButtons = new FlowLayoutPanel();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();

        // Production tab controls
        pnlProductionScroll = new Panel();
        pnlSavedPdfCard = new Panel();
        lblSavedPdfHeader = new Label();
        tblSavedPdf = new TableLayoutPanel();
        lblSavedVersionTitle = new Label();
        lblSavedVersionValue = new Label();
        lblSavedFileNameTitle = new Label();
        lblSavedFileNameValue = new Label();
        lblSavedEditorTitle = new Label();
        lblSavedEditorValue = new Label();
        lblSavedAtTitle = new Label();
        lblSavedAtValue = new Label();
        lblSavedNoteTitle = new Label();
        txtSavedInternalNote = new TextBox();
        pnlSavedPdfActions = new Panel();
        btnNewVersion = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlUploadCard = new Panel();
        lblUploadHeader = new Label();
        pnlSelectPdfRow = new Panel();
        btnSelectPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblSelectedPdfName = new Label();
        lblSelectedPdfSize = new Label();
        pnlCheckboxes = new Panel();
        chkSourceCompared = new CheckBox();
        chkFormattingOnly = new CheckBox();
        lblUploadNoteTitle = new Label();
        txtUploadInternalNote = new TextBox();
        pnlUploadNoteFooter = new Panel();
        lblUploadNoteCounter = new Label();
        pnlUploadActions = new Panel();
        btnSavePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlProofCard = new Panel();
        lblProofHeader = new Label();
        tblProof = new TableLayoutPanel();
        lblProofStateTitle = new Label();
        lblProofStateValue = new Label();
        lblProofSentTitle = new Label();
        lblProofSentValue = new Label();
        lblProofDeadlineTitle = new Label();
        lblProofDeadlineValue = new Label();
        lblProofRespondedTitle = new Label();
        lblProofRespondedValue = new Label();
        lblProofInstructionsTitle = new Label();
        txtProofInstructions = new TextBox();
        lblProofResponseTitle = new Label();
        txtProofResponseNote = new TextBox();

        pnlSendCard = new Panel();
        lblSendHeader = new Label();
        tblSendMeta = new TableLayoutPanel();
        lblDeadlineTitle = new Label();
        dtpDeadline = new DateTimePicker();
        lblSendInstructionsTitle = new Label();
        txtSendInstructions = new TextBox();
        pnlSendFooter = new Panel();
        lblSendInstructionsCounter = new Label();
        pnlSendActions = new Panel();
        btnSendProof = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnUploadAndSend = new QL_TapChi_WinForms.UI.Components.ActionButton();

        // History tab controls
        pnlHistorySplit = new SplitContainer();
        dgvHistory = new DataGridView();
        colHistVersion = new DataGridViewTextBoxColumn();
        colHistFileName = new DataGridViewTextBoxColumn();
        colHistEditor = new DataGridViewTextBoxColumn();
        colHistAt = new DataGridViewTextBoxColumn();
        colHistProofState = new DataGridViewTextBoxColumn();
        colHistCompleted = new DataGridViewTextBoxColumn();
        pnlHistoryDetailCard = new Panel();
        lblHistDetailHeader = new Label();
        txtHistDetailText = new TextBox();
        pnlHistDetailActions = new Panel();
        btnDownloadHistoryFile = new QL_TapChi_WinForms.UI.Components.ActionButton();

        // Footer
        pnlFooter = new Panel();
        lblFooterHint = new Label();
        flpFooterButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnComplete = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnSendFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnUploadFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();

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
        tabDossier.SuspendLayout();
        pnlDossierScroll.SuspendLayout();
        pnlBasisCard.SuspendLayout();
        tblBasis.SuspendLayout();
        pnlFilesCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
        flpFileButtons.SuspendLayout();
        tabProduction.SuspendLayout();
        pnlProductionScroll.SuspendLayout();
        pnlSavedPdfCard.SuspendLayout();
        tblSavedPdf.SuspendLayout();
        pnlSavedPdfActions.SuspendLayout();
        pnlUploadCard.SuspendLayout();
        pnlSelectPdfRow.SuspendLayout();
        pnlCheckboxes.SuspendLayout();
        pnlUploadNoteFooter.SuspendLayout();
        pnlUploadActions.SuspendLayout();
        pnlProofCard.SuspendLayout();
        tblProof.SuspendLayout();
        pnlSendCard.SuspendLayout();
        tblSendMeta.SuspendLayout();
        pnlSendFooter.SuspendLayout();
        pnlSendActions.SuspendLayout();
        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        pnlHistDetailActions.SuspendLayout();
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
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(lblArticleCode);
        pnlHeader.Controls.Add(flpHeaderBadges);

        // flpHeaderButtons
        flpHeaderButtons.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.FlowDirection = FlowDirection.RightToLeft;
        flpHeaderButtons.Location = new Point(810, 12);
        flpHeaderButtons.Controls.Add(btnClose);
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnViewDossier);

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

        // btnViewDossier
        btnViewDossier.Name = "btnViewDossier";
        btnViewDossier.Text = "Xem hồ sơ bài";
        btnViewDossier.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnViewDossier.FlatStyle = FlatStyle.Flat;
        btnViewDossier.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnViewDossier.BackColor = Color.White;
        btnViewDossier.ForeColor = Color.FromArgb(71, 85, 105);
        btnViewDossier.Padding = new Padding(10, 2, 10, 2);
        btnViewDossier.Margin = new Padding(0, 0, 6, 0);
        btnViewDossier.Height = 32;
        btnViewDossier.AutoSize = true;
        btnViewDossier.Cursor = Cursors.Hand;
        btnViewDossier.UseVisualStyleBackColor = false;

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
        lblStageBadge.Text = "CHẾ BẢN: ĐANG XỬ LÝ";
        lblStageBadge.UseMnemonic = false;

        // lblStatusBadge
        lblStatusBadge.AutoSize = true;
        lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStatusBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStatusBadge.BackColor = System.Drawing.Color.Transparent;
        lblStatusBadge.Padding = new Padding(8, 3, 8, 3);
        lblStatusBadge.Margin = new Padding(0, 0, 6, 0);
        lblStatusBadge.Text = "Trạng thái: —";
        lblStatusBadge.UseMnemonic = false;

        // lblRoleBadge
        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.Padding = new Padding(8, 3, 8, 3);
        lblRoleBadge.Margin = new Padding(0);
        lblRoleBadge.Text = "Vai trò: Biên tập viên";
        lblRoleBadge.UseMnemonic = false;

        // lblArticleCode
        lblArticleCode.Dock = DockStyle.Top;
        lblArticleCode.AutoSize = true;
        lblArticleCode.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblArticleCode.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleCode.Padding = new Padding(0, 0, 0, 4);
        lblArticleCode.Text = "Mã bài: —";
        lblArticleCode.UseMnemonic = false;

        // lblArticleTitle
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblArticleTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblArticleTitle.Text = "Tiêu đề: —";
        lblArticleTitle.UseMnemonic = false;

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

        lblRecoveryMessage.Dock = DockStyle.None;
        lblRecoveryMessage.AutoSize = false;
        lblRecoveryMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRecoveryMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryMessage.Text = "Kết quả cần kiểm tra lại:";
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

        lblOutcomeMessage.Dock = DockStyle.None;
        lblOutcomeMessage.AutoSize = false;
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

        lblErrorMessage.Dock = DockStyle.None;
        lblErrorMessage.AutoSize = false;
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

        lblNoticeMessage.Dock = DockStyle.None;
        lblNoticeMessage.AutoSize = false;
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
        tabControl.Controls.Add(tabProduction);

        // ==========================================
        // Tab 1: tabDossier
        // ==========================================
        tabDossier.Text = "Hồ sơ và bản thảo gốc chấp nhận";
        tabDossier.BackColor = Color.FromArgb(243, 248, 253);
        tabDossier.Padding = new Padding(12);
        tabDossier.Controls.Add(pnlDossierScroll);

        pnlDossierScroll.Dock = DockStyle.Fill;
        pnlDossierScroll.AutoScroll = true;
        pnlDossierScroll.Controls.Add(pnlFilesCard);
        pnlDossierScroll.Controls.Add(pnlBasisCard);

        // pnlBasisCard
        pnlBasisCard.Dock = DockStyle.Top;
        pnlBasisCard.AutoSize = true;
        pnlBasisCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBasisCard.BackColor = Color.White;
        pnlBasisCard.Padding = new Padding(16);
        pnlBasisCard.Margin = new Padding(0, 0, 0, 12);
        pnlBasisCard.Controls.Add(lblBasisWarning);
        pnlBasisCard.Controls.Add(tblBasis);
        pnlBasisCard.Controls.Add(lblBasisHeader);

        lblBasisHeader.Dock = DockStyle.Top;
        lblBasisHeader.AutoSize = true;
        lblBasisHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblBasisHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblBasisHeader.Padding = new Padding(0, 0, 0, 10);
        lblBasisHeader.Text = "Căn cứ quyết định chấp nhận của Tổng biên tập";
        lblBasisHeader.UseMnemonic = false;

        tblBasis.Dock = DockStyle.Top;
        tblBasis.AutoSize = true;
        tblBasis.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblBasis.ColumnCount = 2;
        tblBasis.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        tblBasis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblBasis.RowCount = 4;
        tblBasis.RowStyles.Add(new RowStyle());
        tblBasis.RowStyles.Add(new RowStyle());
        tblBasis.RowStyles.Add(new RowStyle());
        tblBasis.RowStyles.Add(new RowStyle());
        tblBasis.Controls.Add(lblBasisKindTitle, 0, 0);
        tblBasis.Controls.Add(lblBasisKindValue, 1, 0);
        tblBasis.Controls.Add(lblBasisDecisionTitle, 0, 1);
        tblBasis.Controls.Add(lblBasisDecisionValue, 1, 1);
        tblBasis.Controls.Add(lblBasisAcceptedTitle, 0, 2);
        tblBasis.Controls.Add(lblBasisAcceptedValue, 1, 2);
        tblBasis.Controls.Add(lblBasisSourceFileTitle, 0, 3);
        tblBasis.Controls.Add(lblBasisSourceFileValue, 1, 3);
        tblBasis.Margin = new Padding(0, 0, 0, 8);

        lblBasisKindTitle.Dock = DockStyle.Top;
        lblBasisKindTitle.AutoSize = true;
        lblBasisKindTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBasisKindTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblBasisKindTitle.Padding = new Padding(0, 3, 4, 3);
        lblBasisKindTitle.Text = "Loại quyết định chấp nhận:";
        lblBasisKindTitle.UseMnemonic = false;

        lblBasisKindValue.Dock = DockStyle.Top;
        lblBasisKindValue.AutoSize = true;
        lblBasisKindValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblBasisKindValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblBasisKindValue.Padding = new Padding(0, 3, 0, 3);
        lblBasisKindValue.Text = "—";
        lblBasisKindValue.UseMnemonic = false;

        lblBasisDecisionTitle.Dock = DockStyle.Top;
        lblBasisDecisionTitle.AutoSize = true;
        lblBasisDecisionTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBasisDecisionTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblBasisDecisionTitle.Padding = new Padding(0, 3, 4, 3);
        lblBasisDecisionTitle.Text = "Phiên bản quyết định:";
        lblBasisDecisionTitle.UseMnemonic = false;

        lblBasisDecisionValue.Dock = DockStyle.Top;
        lblBasisDecisionValue.AutoSize = true;
        lblBasisDecisionValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblBasisDecisionValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblBasisDecisionValue.Padding = new Padding(0, 3, 0, 3);
        lblBasisDecisionValue.Text = "—";
        lblBasisDecisionValue.UseMnemonic = false;

        lblBasisAcceptedTitle.Dock = DockStyle.Top;
        lblBasisAcceptedTitle.AutoSize = true;
        lblBasisAcceptedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBasisAcceptedTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblBasisAcceptedTitle.Padding = new Padding(0, 3, 4, 3);
        lblBasisAcceptedTitle.Text = "Thời điểm Tổng biên tập chấp nhận:";
        lblBasisAcceptedTitle.UseMnemonic = false;

        lblBasisAcceptedValue.Dock = DockStyle.Top;
        lblBasisAcceptedValue.AutoSize = true;
        lblBasisAcceptedValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblBasisAcceptedValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblBasisAcceptedValue.Padding = new Padding(0, 3, 0, 3);
        lblBasisAcceptedValue.Text = "—";
        lblBasisAcceptedValue.UseMnemonic = false;

        lblBasisSourceFileTitle.Dock = DockStyle.Top;
        lblBasisSourceFileTitle.AutoSize = true;
        lblBasisSourceFileTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBasisSourceFileTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblBasisSourceFileTitle.Padding = new Padding(0, 3, 4, 3);
        lblBasisSourceFileTitle.Text = "File được chấp nhận và mã kiểm tra file:";
        lblBasisSourceFileTitle.UseMnemonic = false;

        lblBasisSourceFileValue.Dock = DockStyle.Top;
        lblBasisSourceFileValue.AutoSize = true;
        lblBasisSourceFileValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblBasisSourceFileValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblBasisSourceFileValue.Padding = new Padding(0, 3, 0, 3);
        lblBasisSourceFileValue.Text = "—";
        lblBasisSourceFileValue.UseMnemonic = false;

        lblBasisWarning.Dock = DockStyle.Top;
        lblBasisWarning.AutoSize = true;
        lblBasisWarning.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBasisWarning.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblBasisWarning.Padding = new Padding(0, 6, 0, 0);
        lblBasisWarning.Text = "";
        lblBasisWarning.Visible = false;
        lblBasisWarning.UseMnemonic = false;

        // pnlFilesCard
        pnlFilesCard.Dock = DockStyle.Top;
        pnlFilesCard.AutoSize = true;
        pnlFilesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFilesCard.BackColor = Color.White;
        pnlFilesCard.Padding = new Padding(16);
        pnlFilesCard.Margin = new Padding(0, 12, 0, 12);
        pnlFilesCard.Controls.Add(flpFileButtons);
        pnlFilesCard.Controls.Add(dgvFiles);
        pnlFilesCard.Controls.Add(lblFilesHeader);

        lblFilesHeader.Dock = DockStyle.Top;
        lblFilesHeader.AutoSize = true;
        lblFilesHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblFilesHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblFilesHeader.Padding = new Padding(0, 0, 0, 10);
        lblFilesHeader.Text = "Danh sách file hồ sơ & chế bản";
        lblFilesHeader.UseMnemonic = false;

        // dgvFiles
        dgvFiles.Dock = DockStyle.Top;
        dgvFiles.Height = 180;
        dgvFiles.BackgroundColor = Color.White;
        dgvFiles.BorderStyle = BorderStyle.FixedSingle;
        dgvFiles.AllowUserToAddRows = false;
        dgvFiles.AllowUserToDeleteRows = false;
        dgvFiles.ReadOnly = true;
        dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFiles.MultiSelect = false;
        dgvFiles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvFiles.Columns.AddRange(new DataGridViewColumn[] {
            colFileKey, colFileName, colFileKind, colFileSize, colFileHash
        });

        colFileKey.Name = "colFileKey";
        colFileKey.Visible = false;

        colFileName.Name = "colFileName";
        colFileName.HeaderText = "Tên file";
        colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colFileKind.Name = "colFileKind";
        colFileKind.HeaderText = "Phân loại";
        colFileKind.Width = 190;

        colFileSize.Name = "colFileSize";
        colFileSize.HeaderText = "Dung lượng";
        colFileSize.Width = 120;

        colFileHash.Name = "colFileHash";
        colFileHash.HeaderText = "Mã kiểm tra file (SHA-256)";
        colFileHash.Width = 160;

        // flpFileButtons
        flpFileButtons.Dock = DockStyle.Top;
        flpFileButtons.AutoSize = true;
        flpFileButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFileButtons.FlowDirection = FlowDirection.LeftToRight;
        flpFileButtons.Padding = new Padding(0, 10, 0, 0);
        flpFileButtons.Controls.Add(btnOpenFile);
        flpFileButtons.Controls.Add(btnDownloadFile);

        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Text = "Mở file";
        btnOpenFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFile.BackColor = Color.White;
        btnOpenFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFile.Padding = new Padding(12, 3, 12, 3);
        btnOpenFile.Margin = new Padding(0, 0, 8, 0);
        btnOpenFile.Height = 32;
        btnOpenFile.AutoSize = true;
        btnOpenFile.Cursor = Cursors.Hand;
        btnOpenFile.UseVisualStyleBackColor = false;

        btnDownloadFile.Name = "btnDownloadFile";
        btnDownloadFile.Text = "Tải file về máy";
        btnDownloadFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFile.BackColor = Color.White;
        btnDownloadFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFile.Padding = new Padding(12, 3, 12, 3);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Height = 32;
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Cursor = Cursors.Hand;
        btnDownloadFile.UseVisualStyleBackColor = false;

        // ==========================================
        // Tab 2: tabProduction
        // ==========================================
        tabProduction.Text = "Chế bản và Bản in thử";
        tabProduction.BackColor = Color.FromArgb(243, 248, 253);
        tabProduction.Padding = new Padding(12);
        tabProduction.Controls.Add(pnlProductionScroll);

        pnlProductionScroll.Dock = DockStyle.Fill;
        pnlProductionScroll.AutoScroll = true;
        pnlProductionScroll.Controls.Add(pnlSendCard);
        pnlProductionScroll.Controls.Add(pnlProofCard);
        pnlProductionScroll.Controls.Add(pnlUploadCard);
        pnlProductionScroll.Controls.Add(pnlSavedPdfCard);

        // pnlSavedPdfCard
        pnlSavedPdfCard.Dock = DockStyle.Top;
        pnlSavedPdfCard.AutoSize = true;
        pnlSavedPdfCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSavedPdfCard.BackColor = Color.White;
        pnlSavedPdfCard.Padding = new Padding(16);
        pnlSavedPdfCard.Margin = new Padding(0, 0, 0, 12);
        pnlSavedPdfCard.Controls.Add(pnlSavedPdfActions);
        pnlSavedPdfCard.Controls.Add(txtSavedInternalNote);
        pnlSavedPdfCard.Controls.Add(lblSavedNoteTitle);
        pnlSavedPdfCard.Controls.Add(tblSavedPdf);
        pnlSavedPdfCard.Controls.Add(lblSavedPdfHeader);

        lblSavedPdfHeader.Dock = DockStyle.Top;
        lblSavedPdfHeader.AutoSize = true;
        lblSavedPdfHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblSavedPdfHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblSavedPdfHeader.Padding = new Padding(0, 0, 0, 10);
        lblSavedPdfHeader.Text = "Bản in thử mới nhất";
        lblSavedPdfHeader.UseMnemonic = false;

        tblSavedPdf.Dock = DockStyle.Top;
        tblSavedPdf.AutoSize = true;
        tblSavedPdf.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblSavedPdf.ColumnCount = 2;
        tblSavedPdf.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblSavedPdf.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSavedPdf.RowCount = 4;
        tblSavedPdf.RowStyles.Add(new RowStyle());
        tblSavedPdf.RowStyles.Add(new RowStyle());
        tblSavedPdf.RowStyles.Add(new RowStyle());
        tblSavedPdf.RowStyles.Add(new RowStyle());
        tblSavedPdf.Controls.Add(lblSavedVersionTitle, 0, 0);
        tblSavedPdf.Controls.Add(lblSavedVersionValue, 1, 0);
        tblSavedPdf.Controls.Add(lblSavedFileNameTitle, 0, 1);
        tblSavedPdf.Controls.Add(lblSavedFileNameValue, 1, 1);
        tblSavedPdf.Controls.Add(lblSavedEditorTitle, 0, 2);
        tblSavedPdf.Controls.Add(lblSavedEditorValue, 1, 2);
        tblSavedPdf.Controls.Add(lblSavedAtTitle, 0, 3);
        tblSavedPdf.Controls.Add(lblSavedAtValue, 1, 3);
        tblSavedPdf.Margin = new Padding(0, 0, 0, 8);

        lblSavedVersionTitle.Dock = DockStyle.Top;
        lblSavedVersionTitle.AutoSize = true;
        lblSavedVersionTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSavedVersionTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSavedVersionTitle.Padding = new Padding(0, 2, 4, 2);
        lblSavedVersionTitle.Text = "Số thứ tự phiên bản:";
        lblSavedVersionTitle.UseMnemonic = false;

        lblSavedVersionValue.Dock = DockStyle.Top;
        lblSavedVersionValue.AutoSize = true;
        lblSavedVersionValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSavedVersionValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSavedVersionValue.Padding = new Padding(0, 2, 0, 2);
        lblSavedVersionValue.Text = "Chưa có bản in thử PDF được lưu";
        lblSavedVersionValue.UseMnemonic = false;

        lblSavedFileNameTitle.Dock = DockStyle.Top;
        lblSavedFileNameTitle.AutoSize = true;
        lblSavedFileNameTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSavedFileNameTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSavedFileNameTitle.Padding = new Padding(0, 2, 4, 2);
        lblSavedFileNameTitle.Text = "Tên file & Dung lượng:";
        lblSavedFileNameTitle.UseMnemonic = false;

        lblSavedFileNameValue.Dock = DockStyle.Top;
        lblSavedFileNameValue.AutoSize = true;
        lblSavedFileNameValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSavedFileNameValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSavedFileNameValue.Padding = new Padding(0, 2, 0, 2);
        lblSavedFileNameValue.Text = "—";
        lblSavedFileNameValue.UseMnemonic = false;

        lblSavedEditorTitle.Dock = DockStyle.Top;
        lblSavedEditorTitle.AutoSize = true;
        lblSavedEditorTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSavedEditorTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSavedEditorTitle.Padding = new Padding(0, 2, 4, 2);
        lblSavedEditorTitle.Text = "Biên tập viên chế bản:";
        lblSavedEditorTitle.UseMnemonic = false;

        lblSavedEditorValue.Dock = DockStyle.Top;
        lblSavedEditorValue.AutoSize = true;
        lblSavedEditorValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSavedEditorValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSavedEditorValue.Padding = new Padding(0, 2, 0, 2);
        lblSavedEditorValue.Text = "—";
        lblSavedEditorValue.UseMnemonic = false;

        lblSavedAtTitle.Dock = DockStyle.Top;
        lblSavedAtTitle.AutoSize = true;
        lblSavedAtTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSavedAtTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSavedAtTitle.Padding = new Padding(0, 2, 4, 2);
        lblSavedAtTitle.Text = "Thời điểm lưu:";
        lblSavedAtTitle.UseMnemonic = false;

        lblSavedAtValue.Dock = DockStyle.Top;
        lblSavedAtValue.AutoSize = true;
        lblSavedAtValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSavedAtValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSavedAtValue.Padding = new Padding(0, 2, 0, 2);
        lblSavedAtValue.Text = "—";
        lblSavedAtValue.UseMnemonic = false;

        lblSavedNoteTitle.Dock = DockStyle.Top;
        lblSavedNoteTitle.AutoSize = true;
        lblSavedNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSavedNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSavedNoteTitle.Padding = new Padding(0, 6, 0, 4);
        lblSavedNoteTitle.Text = "Ghi chú nội bộ đã lưu của Biên tập viên:";
        lblSavedNoteTitle.UseMnemonic = false;

        txtSavedInternalNote.Dock = DockStyle.Top;
        txtSavedInternalNote.Height = 56;
        txtSavedInternalNote.Multiline = true;
        txtSavedInternalNote.ReadOnly = true;
        txtSavedInternalNote.ScrollBars = ScrollBars.Vertical;
        txtSavedInternalNote.BackColor = Color.FromArgb(248, 250, 252);
        txtSavedInternalNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtSavedInternalNote.ForeColor = Color.FromArgb(15, 23, 42);

        pnlSavedPdfActions.Dock = DockStyle.Top;
        pnlSavedPdfActions.AutoSize = true;
        pnlSavedPdfActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSavedPdfActions.Padding = new Padding(0, 8, 0, 0);
        pnlSavedPdfActions.Controls.Add(btnNewVersion);

        btnNewVersion.Dock = DockStyle.Left;
        btnNewVersion.Text = "Tạo bản in thử mới";
        btnNewVersion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnNewVersion.FlatStyle = FlatStyle.Flat;
        btnNewVersion.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNewVersion.BackColor = Color.White;
        btnNewVersion.ForeColor = Color.FromArgb(71, 85, 105);
        btnNewVersion.Padding = new Padding(12, 3, 12, 3);
        btnNewVersion.Height = 32;
        btnNewVersion.AutoSize = true;
        btnNewVersion.Cursor = Cursors.Hand;
        btnNewVersion.UseVisualStyleBackColor = false;

        // pnlUploadCard
        pnlUploadCard.Dock = DockStyle.Top;
        pnlUploadCard.AutoSize = true;
        pnlUploadCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlUploadCard.BackColor = Color.White;
        pnlUploadCard.Padding = new Padding(16);
        pnlUploadCard.Margin = new Padding(0, 12, 0, 12);
        pnlUploadCard.Controls.Add(pnlUploadActions);
        pnlUploadCard.Controls.Add(pnlUploadNoteFooter);
        pnlUploadCard.Controls.Add(txtUploadInternalNote);
        pnlUploadCard.Controls.Add(lblUploadNoteTitle);
        pnlUploadCard.Controls.Add(pnlCheckboxes);
        pnlUploadCard.Controls.Add(pnlSelectPdfRow);
        pnlUploadCard.Controls.Add(lblUploadHeader);

        lblUploadHeader.Dock = DockStyle.Top;
        lblUploadHeader.AutoSize = true;
        lblUploadHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblUploadHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblUploadHeader.Padding = new Padding(0, 0, 0, 10);
        lblUploadHeader.Text = "Chuẩn bị bản in thử";
        lblUploadHeader.UseMnemonic = false;

        // pnlSelectPdfRow
        pnlSelectPdfRow.Dock = DockStyle.Top;
        pnlSelectPdfRow.AutoSize = true;
        pnlSelectPdfRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSelectPdfRow.Padding = new Padding(0, 0, 0, 8);
        pnlSelectPdfRow.Controls.Add(lblSelectedPdfSize);
        pnlSelectPdfRow.Controls.Add(lblSelectedPdfName);
        pnlSelectPdfRow.Controls.Add(btnSelectPdf);

        btnSelectPdf.Dock = DockStyle.Left;
        btnSelectPdf.Text = "Chọn file PDF...";
        btnSelectPdf.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSelectPdf.FlatStyle = FlatStyle.Flat;
        btnSelectPdf.FlatAppearance.BorderColor = Color.FromArgb(29, 161, 242);
        btnSelectPdf.BackColor = Color.White;
        btnSelectPdf.ForeColor = Color.FromArgb(29, 161, 242);
        btnSelectPdf.Padding = new Padding(12, 3, 12, 3);
        btnSelectPdf.Height = 32;
        btnSelectPdf.AutoSize = true;
        btnSelectPdf.Cursor = Cursors.Hand;
        btnSelectPdf.UseVisualStyleBackColor = false;

        lblSelectedPdfName.Dock = DockStyle.Left;
        lblSelectedPdfName.AutoSize = true;
        lblSelectedPdfName.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSelectedPdfName.ForeColor = Color.FromArgb(71, 85, 105);
        lblSelectedPdfName.Padding = new Padding(10, 6, 4, 4);
        lblSelectedPdfName.Text = "Chưa chọn file PDF (tối đa 30 MB)";
        lblSelectedPdfName.UseMnemonic = false;

        lblSelectedPdfSize.Dock = DockStyle.Left;
        lblSelectedPdfSize.AutoSize = true;
        lblSelectedPdfSize.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblSelectedPdfSize.ForeColor = Color.FromArgb(148, 163, 184);
        lblSelectedPdfSize.Padding = new Padding(0, 7, 0, 4);
        lblSelectedPdfSize.Text = "";
        lblSelectedPdfSize.UseMnemonic = false;

        // pnlCheckboxes
        pnlCheckboxes.Dock = DockStyle.Top;
        pnlCheckboxes.AutoSize = true;
        pnlCheckboxes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCheckboxes.Padding = new Padding(0, 4, 0, 8);
        pnlCheckboxes.Controls.Add(chkFormattingOnly);
        pnlCheckboxes.Controls.Add(chkSourceCompared);

        chkSourceCompared.Dock = DockStyle.Top;
        chkSourceCompared.AutoSize = true;
        chkSourceCompared.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        chkSourceCompared.ForeColor = Color.FromArgb(15, 23, 42);
        chkSourceCompared.Padding = new Padding(0, 2, 0, 4);
        chkSourceCompared.Text = "Đã đối chiếu đúng với bản được Tổng biên tập chấp nhận";
        chkSourceCompared.UseVisualStyleBackColor = true;

        chkFormattingOnly.Dock = DockStyle.Top;
        chkFormattingOnly.AutoSize = true;
        chkFormattingOnly.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        chkFormattingOnly.ForeColor = Color.FromArgb(15, 23, 42);
        chkFormattingOnly.Padding = new Padding(0, 2, 0, 4);
        chkFormattingOnly.Text = "Chỉ chỉnh sửa hình thức trình bày, không thay đổi nội dung khoa học";
        chkFormattingOnly.UseVisualStyleBackColor = true;

        // Note
        lblUploadNoteTitle.Dock = DockStyle.Top;
        lblUploadNoteTitle.AutoSize = true;
        lblUploadNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUploadNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblUploadNoteTitle.Padding = new Padding(0, 6, 0, 4);
        lblUploadNoteTitle.Text = "Ghi chú nội bộ Biên tập viên:";
        lblUploadNoteTitle.UseMnemonic = false;

        txtUploadInternalNote.Dock = DockStyle.Top;
        txtUploadInternalNote.Height = 70;
        txtUploadInternalNote.Multiline = true;
        txtUploadInternalNote.ScrollBars = ScrollBars.Vertical;
        txtUploadInternalNote.MaxLength = 2000;
        txtUploadInternalNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtUploadInternalNote.ForeColor = Color.FromArgb(15, 23, 42);

        pnlUploadNoteFooter.Dock = DockStyle.Top;
        pnlUploadNoteFooter.Height = 22;
        pnlUploadNoteFooter.Controls.Add(lblUploadNoteCounter);

        lblUploadNoteCounter.Dock = DockStyle.Right;
        lblUploadNoteCounter.AutoSize = true;
        lblUploadNoteCounter.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        lblUploadNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblUploadNoteCounter.Text = "0 / 2000 ký tự";
        lblUploadNoteCounter.Visible = false;
        lblUploadNoteCounter.UseMnemonic = false;

        pnlUploadActions.Dock = DockStyle.Top;
        pnlUploadActions.AutoSize = true;
        pnlUploadActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlUploadActions.Padding = new Padding(0, 6, 0, 0);
        pnlUploadActions.Controls.Add(btnSavePdf);

        btnSavePdf.Dock = DockStyle.Left;
        btnSavePdf.Text = "Lưu bản in thử";
        btnSavePdf.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSavePdf.FlatStyle = FlatStyle.Flat;
        btnSavePdf.FlatAppearance.BorderSize = 0;
        btnSavePdf.BackColor = Color.FromArgb(29, 161, 242);
        btnSavePdf.ForeColor = Color.White;
        btnSavePdf.Padding = new Padding(16, 4, 16, 4);
        btnSavePdf.Height = 36;
        btnSavePdf.AutoSize = true;
        btnSavePdf.Cursor = Cursors.Hand;
        btnSavePdf.UseVisualStyleBackColor = false;

        // pnlProofCard
        pnlProofCard.Dock = DockStyle.Top;
        pnlProofCard.AutoSize = true;
        pnlProofCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProofCard.BackColor = Color.White;
        pnlProofCard.Padding = new Padding(16);
        pnlProofCard.Margin = new Padding(0, 12, 0, 12);
        pnlProofCard.Controls.Add(txtProofResponseNote);
        pnlProofCard.Controls.Add(lblProofResponseTitle);
        pnlProofCard.Controls.Add(txtProofInstructions);
        pnlProofCard.Controls.Add(lblProofInstructionsTitle);
        pnlProofCard.Controls.Add(tblProof);
        pnlProofCard.Controls.Add(lblProofHeader);

        lblProofHeader.Dock = DockStyle.Top;
        lblProofHeader.AutoSize = true;
        lblProofHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblProofHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblProofHeader.Padding = new Padding(0, 0, 0, 10);
        lblProofHeader.Text = "Tình trạng gửi bản in thử & Phản hồi của tác giả";
        lblProofHeader.UseMnemonic = false;

        tblProof.Dock = DockStyle.Top;
        tblProof.AutoSize = true;
        tblProof.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblProof.ColumnCount = 2;
        tblProof.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblProof.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblProof.RowCount = 4;
        tblProof.RowStyles.Add(new RowStyle());
        tblProof.RowStyles.Add(new RowStyle());
        tblProof.RowStyles.Add(new RowStyle());
        tblProof.RowStyles.Add(new RowStyle());
        tblProof.Controls.Add(lblProofStateTitle, 0, 0);
        tblProof.Controls.Add(lblProofStateValue, 1, 0);
        tblProof.Controls.Add(lblProofSentTitle, 0, 1);
        tblProof.Controls.Add(lblProofSentValue, 1, 1);
        tblProof.Controls.Add(lblProofDeadlineTitle, 0, 2);
        tblProof.Controls.Add(lblProofDeadlineValue, 1, 2);
        tblProof.Controls.Add(lblProofRespondedTitle, 0, 3);
        tblProof.Controls.Add(lblProofRespondedValue, 1, 3);
        tblProof.Margin = new Padding(0, 0, 0, 8);

        lblProofStateTitle.Dock = DockStyle.Top;
        lblProofStateTitle.AutoSize = true;
        lblProofStateTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofStateTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProofStateTitle.Padding = new Padding(0, 2, 4, 2);
        lblProofStateTitle.Text = "Trạng thái phản hồi:";
        lblProofStateTitle.UseMnemonic = false;

        lblProofStateValue.Dock = DockStyle.Top;
        lblProofStateValue.AutoSize = true;
        lblProofStateValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofStateValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblProofStateValue.Padding = new Padding(0, 2, 0, 2);
        lblProofStateValue.Text = "Chưa gửi bản in thử cho tác giả";
        lblProofStateValue.UseMnemonic = false;

        lblProofSentTitle.Dock = DockStyle.Top;
        lblProofSentTitle.AutoSize = true;
        lblProofSentTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofSentTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProofSentTitle.Padding = new Padding(0, 2, 4, 2);
        lblProofSentTitle.Text = "Thời điểm gửi:";
        lblProofSentTitle.UseMnemonic = false;

        lblProofSentValue.Dock = DockStyle.Top;
        lblProofSentValue.AutoSize = true;
        lblProofSentValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblProofSentValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblProofSentValue.Padding = new Padding(0, 2, 0, 2);
        lblProofSentValue.Text = "—";
        lblProofSentValue.UseMnemonic = false;

        lblProofDeadlineTitle.Dock = DockStyle.Top;
        lblProofDeadlineTitle.AutoSize = true;
        lblProofDeadlineTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofDeadlineTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProofDeadlineTitle.Padding = new Padding(0, 2, 4, 2);
        lblProofDeadlineTitle.Text = "Hạn phản hồi:";
        lblProofDeadlineTitle.UseMnemonic = false;

        lblProofDeadlineValue.Dock = DockStyle.Top;
        lblProofDeadlineValue.AutoSize = true;
        lblProofDeadlineValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblProofDeadlineValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblProofDeadlineValue.Padding = new Padding(0, 2, 0, 2);
        lblProofDeadlineValue.Text = "—";
        lblProofDeadlineValue.UseMnemonic = false;

        lblProofRespondedTitle.Dock = DockStyle.Top;
        lblProofRespondedTitle.AutoSize = true;
        lblProofRespondedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofRespondedTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProofRespondedTitle.Padding = new Padding(0, 2, 4, 2);
        lblProofRespondedTitle.Text = "Thời điểm phản hồi:";
        lblProofRespondedTitle.UseMnemonic = false;

        lblProofRespondedValue.Dock = DockStyle.Top;
        lblProofRespondedValue.AutoSize = true;
        lblProofRespondedValue.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblProofRespondedValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblProofRespondedValue.Padding = new Padding(0, 2, 0, 2);
        lblProofRespondedValue.Text = "—";
        lblProofRespondedValue.UseMnemonic = false;

        lblProofInstructionsTitle.Dock = DockStyle.Top;
        lblProofInstructionsTitle.AutoSize = true;
        lblProofInstructionsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofInstructionsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProofInstructionsTitle.Padding = new Padding(0, 6, 0, 4);
        lblProofInstructionsTitle.Text = "Hướng dẫn đã gửi tác giả:";
        lblProofInstructionsTitle.UseMnemonic = false;

        txtProofInstructions.Dock = DockStyle.Top;
        txtProofInstructions.Height = 56;
        txtProofInstructions.Multiline = true;
        txtProofInstructions.ReadOnly = true;
        txtProofInstructions.ScrollBars = ScrollBars.Vertical;
        txtProofInstructions.BackColor = Color.FromArgb(248, 250, 252);
        txtProofInstructions.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtProofInstructions.ForeColor = Color.FromArgb(15, 23, 42);

        lblProofResponseTitle.Dock = DockStyle.Top;
        lblProofResponseTitle.AutoSize = true;
        lblProofResponseTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProofResponseTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProofResponseTitle.Padding = new Padding(0, 6, 0, 4);
        lblProofResponseTitle.Text = "Phản hồi / Ghi chú của tác giả:";
        lblProofResponseTitle.UseMnemonic = false;

        txtProofResponseNote.Dock = DockStyle.Top;
        txtProofResponseNote.Height = 56;
        txtProofResponseNote.Multiline = true;
        txtProofResponseNote.ReadOnly = true;
        txtProofResponseNote.ScrollBars = ScrollBars.Vertical;
        txtProofResponseNote.BackColor = Color.FromArgb(248, 250, 252);
        txtProofResponseNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtProofResponseNote.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlSendCard
        pnlSendCard.Dock = DockStyle.Top;
        pnlSendCard.AutoSize = true;
        pnlSendCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSendCard.BackColor = Color.White;
        pnlSendCard.Padding = new Padding(16);
        pnlSendCard.Margin = new Padding(0, 12, 0, 12);
        pnlSendCard.Controls.Add(pnlSendActions);
        pnlSendCard.Controls.Add(pnlSendFooter);
        pnlSendCard.Controls.Add(txtSendInstructions);
        pnlSendCard.Controls.Add(lblSendInstructionsTitle);
        pnlSendCard.Controls.Add(tblSendMeta);
        pnlSendCard.Controls.Add(lblSendHeader);

        lblSendHeader.Dock = DockStyle.Top;
        lblSendHeader.AutoSize = true;
        lblSendHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblSendHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblSendHeader.Padding = new Padding(0, 0, 0, 10);
        lblSendHeader.Text = "Gửi bản in thử cho tác giả xác nhận";
        lblSendHeader.UseMnemonic = false;

        tblSendMeta.Dock = DockStyle.Top;
        tblSendMeta.AutoSize = true;
        tblSendMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblSendMeta.ColumnCount = 1;
        tblSendMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSendMeta.RowCount = 2;
        tblSendMeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblSendMeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblSendMeta.Controls.Add(lblDeadlineTitle, 0, 0);
        tblSendMeta.Controls.Add(dtpDeadline, 0, 1);
        tblSendMeta.Margin = new Padding(0, 0, 0, 8);

        lblDeadlineTitle.Dock = DockStyle.Top;
        lblDeadlineTitle.AutoSize = true;
        lblDeadlineTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDeadlineTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblDeadlineTitle.Padding = new Padding(0, 6, 4, 4);
        lblDeadlineTitle.Text = "Hạn phản hồi:";
        lblDeadlineTitle.UseMnemonic = false;

        dtpDeadline.Dock = DockStyle.None;
        dtpDeadline.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        dtpDeadline.Width = 280;
        dtpDeadline.Format = DateTimePickerFormat.Custom;
        dtpDeadline.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpDeadline.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

        lblSendInstructionsTitle.Dock = DockStyle.Top;
        lblSendInstructionsTitle.AutoSize = true;
        lblSendInstructionsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSendInstructionsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSendInstructionsTitle.Padding = new Padding(0, 6, 0, 4);
        lblSendInstructionsTitle.Text = "Hướng dẫn gửi tác giả kiểm tra bản in thử:";
        lblSendInstructionsTitle.UseMnemonic = false;

        txtSendInstructions.Dock = DockStyle.Top;
        txtSendInstructions.Height = 70;
        txtSendInstructions.Multiline = true;
        txtSendInstructions.ScrollBars = ScrollBars.Vertical;
        txtSendInstructions.MaxLength = 2000;
        txtSendInstructions.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtSendInstructions.ForeColor = Color.FromArgb(15, 23, 42);

        pnlSendFooter.Dock = DockStyle.Top;
        pnlSendFooter.Height = 22;
        pnlSendFooter.Controls.Add(lblSendInstructionsCounter);

        lblSendInstructionsCounter.Dock = DockStyle.Right;
        lblSendInstructionsCounter.AutoSize = true;
        lblSendInstructionsCounter.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        lblSendInstructionsCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblSendInstructionsCounter.Text = "0 / 2000 ký tự";
        lblSendInstructionsCounter.Visible = false;
        lblSendInstructionsCounter.UseMnemonic = false;

        pnlSendActions.Dock = DockStyle.Top;
        pnlSendActions.AutoSize = true;
        pnlSendActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSendActions.Padding = new Padding(0, 6, 0, 0);
        pnlSendActions.Controls.Add(btnSendProof);

        btnSendProof.Dock = DockStyle.Left;
        btnSendProof.Text = "Gửi bản in thử cho tác giả";
        btnSendProof.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSendProof.FlatStyle = FlatStyle.Flat;
        btnSendProof.FlatAppearance.BorderSize = 0;
        btnSendProof.BackColor = Color.FromArgb(29, 161, 242);
        btnSendProof.ForeColor = Color.White;
        btnSendProof.Padding = new Padding(16, 4, 16, 4);
        btnSendProof.Height = 36;
        btnSendProof.AutoSize = true;
        btnSendProof.Cursor = Cursors.Hand;
        btnSendProof.UseVisualStyleBackColor = false;

        // ==========================================
        // Tab 3: tabHistory
        // ==========================================
        tabHistory.Text = "Lịch sử các phiên bản";
        tabHistory.BackColor = Color.FromArgb(243, 248, 253);
        tabHistory.Padding = new Padding(12);
        tabHistory.Controls.Add(pnlHistorySplit);

        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 240;
        pnlHistorySplit.Panel1.Controls.Add(dgvHistory);
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);

        // dgvHistory
        dgvHistory.Dock = DockStyle.Fill;
        dgvHistory.BackgroundColor = Color.White;
        dgvHistory.BorderStyle = BorderStyle.FixedSingle;
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.ReadOnly = true;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.MultiSelect = false;
        dgvHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvHistory.Columns.AddRange(new DataGridViewColumn[] {
            colHistVersion, colHistFileName, colHistEditor, colHistAt, colHistProofState, colHistCompleted
        });

        colHistVersion.Name = "colHistVersion";
        colHistVersion.HeaderText = "Phiên bản";
        colHistVersion.Width = 100;

        colHistFileName.Name = "colHistFileName";
        colHistFileName.HeaderText = "Tên file PDF";
        colHistFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colHistEditor.Name = "colHistEditor";
        colHistEditor.HeaderText = "Biên tập viên";
        colHistEditor.Width = 140;

        colHistAt.Name = "colHistAt";
        colHistAt.HeaderText = "Thời điểm lưu";
        colHistAt.Width = 150;

        colHistProofState.Name = "colHistProofState";
        colHistProofState.HeaderText = "Tình trạng tác giả";
        colHistProofState.Width = 170;

        colHistCompleted.Name = "colHistCompleted";
        colHistCompleted.HeaderText = "Hoàn tất";
        colHistCompleted.Width = 110;

        // pnlHistoryDetailCard
        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Padding = new Padding(14);
        pnlHistoryDetailCard.Controls.Add(txtHistDetailText);
        pnlHistoryDetailCard.Controls.Add(pnlHistDetailActions);
        pnlHistoryDetailCard.Controls.Add(lblHistDetailHeader);

        lblHistDetailHeader.Dock = DockStyle.Top;
        lblHistDetailHeader.AutoSize = true;
        lblHistDetailHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHistDetailHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistDetailHeader.Padding = new Padding(0, 0, 0, 8);
        lblHistDetailHeader.Text = "Chi tiết phiên bản được chọn:";
        lblHistDetailHeader.UseMnemonic = false;

        txtHistDetailText.Dock = DockStyle.Fill;
        txtHistDetailText.Multiline = true;
        txtHistDetailText.ReadOnly = true;
        txtHistDetailText.ScrollBars = ScrollBars.Vertical;
        txtHistDetailText.BackColor = Color.FromArgb(248, 250, 252);
        txtHistDetailText.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtHistDetailText.ForeColor = Color.FromArgb(15, 23, 42);

        pnlHistDetailActions.Dock = DockStyle.Bottom;
        pnlHistDetailActions.Height = 44;
        pnlHistDetailActions.Padding = new Padding(0, 8, 0, 0);
        pnlHistDetailActions.Controls.Add(btnDownloadHistoryFile);

        btnDownloadHistoryFile.Dock = DockStyle.Left;
        btnDownloadHistoryFile.Text = "Tải file PDF của phiên bản này";
        btnDownloadHistoryFile.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnDownloadHistoryFile.FlatStyle = FlatStyle.Flat;
        btnDownloadHistoryFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadHistoryFile.BackColor = Color.White;
        btnDownloadHistoryFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadHistoryFile.Padding = new Padding(12, 3, 12, 3);
        btnDownloadHistoryFile.Height = 32;
        btnDownloadHistoryFile.AutoSize = true;
        btnDownloadHistoryFile.Cursor = Cursors.Hand;
        btnDownloadHistoryFile.UseVisualStyleBackColor = false;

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
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        btnUploadAndSend.Name = "btnUploadAndSend";
        btnUploadAndSend.Text = "Lưu PDF và gửi tác giả";
        btnUploadAndSend.AutoSize = true;
        btnUploadAndSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnUploadAndSend.Padding = new Padding(14, 6, 14, 6);
        btnUploadAndSend.Margin = new Padding(8, 0, 0, 0);
        flpFooterButtons.Controls.Add(btnUploadAndSend);

        flpFooterButtons.Controls.Add(btnComplete);
        flpFooterButtons.Controls.Add(btnSendFooter);
        flpFooterButtons.Controls.Add(btnUploadFooter);
        flpFooterButtons.Controls.Add(btnCloseFooter);


        btnCloseFooter.Name = "btnCloseFooter";
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCloseFooter.BackColor = Color.White;
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.Padding = new Padding(14, 4, 14, 4);
        btnCloseFooter.Margin = new Padding(8, 0, 0, 0);
        btnCloseFooter.Height = 36;
        btnCloseFooter.AutoSize = true;
        btnCloseFooter.Cursor = Cursors.Hand;
        btnCloseFooter.UseVisualStyleBackColor = false;

        btnComplete.Name = "btnComplete";
        btnComplete.Text = "Hoàn tất chế bản";
        btnComplete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnComplete.FlatStyle = FlatStyle.Flat;
        btnComplete.FlatAppearance.BorderSize = 0;
        btnComplete.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnComplete.ForeColor = Color.White;
        btnComplete.Padding = new Padding(16, 4, 16, 4);
        btnComplete.Margin = new Padding(8, 0, 0, 0);
        btnComplete.Height = 36;
        btnComplete.AutoSize = true;
        btnComplete.Cursor = Cursors.Hand;
        btnComplete.UseVisualStyleBackColor = false;

        btnSendFooter.Name = "btnSendFooter";
        btnSendFooter.Text = "Gửi tác giả";
        btnSendFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSendFooter.FlatStyle = FlatStyle.Flat;
        btnSendFooter.FlatAppearance.BorderColor = Color.FromArgb(29, 161, 242);
        btnSendFooter.BackColor = Color.White;
        btnSendFooter.ForeColor = Color.FromArgb(29, 161, 242);
        btnSendFooter.Padding = new Padding(14, 4, 14, 4);
        btnSendFooter.Margin = new Padding(8, 0, 0, 0);
        btnSendFooter.Height = 36;
        btnSendFooter.AutoSize = true;
        btnSendFooter.Cursor = Cursors.Hand;
        btnSendFooter.UseVisualStyleBackColor = false;

        btnUploadFooter.Name = "btnUploadFooter";
        btnUploadFooter.Text = "Lưu bản in thử";
        btnUploadFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnUploadFooter.FlatStyle = FlatStyle.Flat;
        btnUploadFooter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnUploadFooter.BackColor = Color.White;
        btnUploadFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnUploadFooter.Padding = new Padding(14, 4, 14, 4);
        btnUploadFooter.Margin = new Padding(0);
        btnUploadFooter.Height = 36;
        btnUploadFooter.AutoSize = true;
        btnUploadFooter.Cursor = Cursors.Hand;
        btnUploadFooter.UseVisualStyleBackColor = false;

        // Form setup
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1020, 740);
        Controls.AddRange(new Control[] { pnlContent, pnlFooter, pnlBanners, pnlHeader });
        MinimumSize = new Size(960, 680);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hồ sơ Chế bản & Bản in thử";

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
        pnlBasisCard.ResumeLayout(false);
        pnlBasisCard.PerformLayout();
        tblBasis.ResumeLayout(false);
        tblBasis.PerformLayout();
        pnlFilesCard.ResumeLayout(false);
        pnlFilesCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
        flpFileButtons.ResumeLayout(false);
        flpFileButtons.PerformLayout();
        tabProduction.ResumeLayout(false);
        pnlProductionScroll.ResumeLayout(false);
        pnlProductionScroll.PerformLayout();
        pnlSavedPdfCard.ResumeLayout(false);
        pnlSavedPdfCard.PerformLayout();
        tblSavedPdf.ResumeLayout(false);
        tblSavedPdf.PerformLayout();
        pnlSavedPdfActions.ResumeLayout(false);
        pnlSavedPdfActions.PerformLayout();
        pnlUploadCard.ResumeLayout(false);
        pnlUploadCard.PerformLayout();
        pnlSelectPdfRow.ResumeLayout(false);
        pnlSelectPdfRow.PerformLayout();
        pnlCheckboxes.ResumeLayout(false);
        pnlCheckboxes.PerformLayout();
        pnlUploadNoteFooter.ResumeLayout(false);
        pnlUploadNoteFooter.PerformLayout();
        pnlUploadActions.ResumeLayout(false);
        pnlUploadActions.PerformLayout();
        pnlProofCard.ResumeLayout(false);
        pnlProofCard.PerformLayout();
        tblProof.ResumeLayout(false);
        tblProof.PerformLayout();
        pnlSendCard.ResumeLayout(false);
        pnlSendCard.PerformLayout();
        tblSendMeta.ResumeLayout(false);
        tblSendMeta.PerformLayout();
        pnlSendFooter.ResumeLayout(false);
        pnlSendFooter.PerformLayout();
        pnlSendActions.ResumeLayout(false);
        pnlSendActions.PerformLayout();
        tabHistory.ResumeLayout(false);
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel2.ResumeLayout(false);
        pnlHistorySplit.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistoryDetailCard.PerformLayout();
        pnlHistDetailActions.ResumeLayout(false);
        pnlHistDetailActions.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private FlowLayoutPanel flpHeaderButtons;
    private Button btnReload;
    private Button btnViewDossier;
    private Button btnClose;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblStageBadge;
    private Label lblStatusBadge;
    private Label lblRoleBadge;
    private Label lblArticleCode;
    private Label lblArticleTitle;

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
    private TabPage tabProduction;
    private TabPage tabHistory;

    // Dossier tab
    private Panel pnlDossierScroll;
    private Panel pnlBasisCard;
    private Label lblBasisHeader;
    private TableLayoutPanel tblBasis;
    private Label lblBasisKindTitle;
    private Label lblBasisKindValue;
    private Label lblBasisDecisionTitle;
    private Label lblBasisDecisionValue;
    private Label lblBasisAcceptedTitle;
    private Label lblBasisAcceptedValue;
    private Label lblBasisSourceFileTitle;
    private Label lblBasisSourceFileValue;
    private Label lblBasisWarning;

    private Panel pnlFilesCard;
    private Label lblFilesHeader;
    private DataGridView dgvFiles;
    private DataGridViewTextBoxColumn colFileKey;
    private DataGridViewTextBoxColumn colFileName;
    private DataGridViewTextBoxColumn colFileKind;
    private DataGridViewTextBoxColumn colFileSize;
    private DataGridViewTextBoxColumn colFileHash;
    private FlowLayoutPanel flpFileButtons;
    private Button btnOpenFile;
    private Button btnDownloadFile;

    // Production tab
    private Panel pnlProductionScroll;
    private Panel pnlSavedPdfCard;
    private Label lblSavedPdfHeader;
    private TableLayoutPanel tblSavedPdf;
    private Label lblSavedVersionTitle;
    private Label lblSavedVersionValue;
    private Label lblSavedFileNameTitle;
    private Label lblSavedFileNameValue;
    private Label lblSavedEditorTitle;
    private Label lblSavedEditorValue;
    private Label lblSavedAtTitle;
    private Label lblSavedAtValue;
    private Label lblSavedNoteTitle;
    private TextBox txtSavedInternalNote;
    private Panel pnlSavedPdfActions;
    private Button btnNewVersion;

    private Panel pnlUploadCard;
    private Label lblUploadHeader;
    private Panel pnlSelectPdfRow;
    private Button btnSelectPdf;
    private Label lblSelectedPdfName;
    private Label lblSelectedPdfSize;
    private Panel pnlCheckboxes;
    private CheckBox chkSourceCompared;
    private CheckBox chkFormattingOnly;
    private Label lblUploadNoteTitle;
    private TextBox txtUploadInternalNote;
    private Panel pnlUploadNoteFooter;
    private Label lblUploadNoteCounter;
    private Panel pnlUploadActions;
    private Button btnSavePdf;

    private Panel pnlProofCard;
    private Label lblProofHeader;
    private TableLayoutPanel tblProof;
    private Label lblProofStateTitle;
    private Label lblProofStateValue;
    private Label lblProofSentTitle;
    private Label lblProofSentValue;
    private Label lblProofDeadlineTitle;
    private Label lblProofDeadlineValue;
    private Label lblProofRespondedTitle;
    private Label lblProofRespondedValue;
    private Label lblProofInstructionsTitle;
    private TextBox txtProofInstructions;
    private Label lblProofResponseTitle;
    private TextBox txtProofResponseNote;

    private Panel pnlSendCard;
    private Label lblSendHeader;
    private TableLayoutPanel tblSendMeta;
    private Label lblDeadlineTitle;
    private DateTimePicker dtpDeadline;
    private Label lblSendInstructionsTitle;
    private TextBox txtSendInstructions;
    private Panel pnlSendFooter;
    private Label lblSendInstructionsCounter;
    private Panel pnlSendActions;
    private Button btnSendProof;

    // History tab
    private SplitContainer pnlHistorySplit;
    private DataGridView dgvHistory;
    private DataGridViewTextBoxColumn colHistVersion;
    private DataGridViewTextBoxColumn colHistFileName;
    private DataGridViewTextBoxColumn colHistEditor;
    private DataGridViewTextBoxColumn colHistAt;
    private DataGridViewTextBoxColumn colHistProofState;
    private DataGridViewTextBoxColumn colHistCompleted;
    private Panel pnlHistoryDetailCard;
    private Label lblHistDetailHeader;
    private TextBox txtHistDetailText;
    private Panel pnlHistDetailActions;
    private Button btnDownloadHistoryFile;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnComplete;
    private Button btnSendFooter;
    private Button btnUploadFooter;
    private Button btnCloseFooter;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnUploadAndSend = null!;

}
