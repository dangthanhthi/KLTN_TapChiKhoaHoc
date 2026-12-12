using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXuLyYeuCauRutBai
{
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
        pnlHeader = new Panel();
        flpHeaderButtons = new FlowLayoutPanel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        flpHeaderBadges = new FlowLayoutPanel();
        lblStageBadge = new Label();
        lblStatusBadge = new Label();
        lblRoleBadge = new Label();
        lblArticleCodeAndStatus = new Label();
        lblArticleTitle = new Label();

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
        tabBasisAndEvidence = new TabPage();
        tabProcessing = new TabPage();
        tabHistory = new TabPage();

        // Tab 1: Basis & Evidence
        pnlBasisScroll = new Panel();

        // Card 1: Request Basis
        pnlBasisCard = new Panel();
        lblBasisCardTitle = new Label();
        tblBasisMeta = new TableLayoutPanel();
        lblMetaRequestStateTitle = new Label();
        lblMetaRequestStateValue = new Label();
        lblMetaRequestedByTitle = new Label();
        lblMetaRequestedByValue = new Label();
        lblMetaRequestedTimeTitle = new Label();
        lblMetaRequestedTimeValue = new Label();
        lblMetaArticleStatusTitle = new Label();
        lblMetaArticleStatusValue = new Label();
        lblMetaSourceStatusTitle = new Label();
        lblMetaSourceStatusValue = new Label();
        lblMetaReasonTitle = new Label();
        txtBasisReason = new TextBox();

        // Card 2: Authors List
        pnlAuthorsCard = new Panel();
        lblAuthorsCardTitle = new Label();
        dgvAuthors = new DataGridView();
        colAuthorName = new DataGridViewTextBoxColumn();
        colAuthorEmail = new DataGridViewTextBoxColumn();
        colAuthorRole = new DataGridViewTextBoxColumn();

        // Card 3: Evidence File
        pnlEvidenceCard = new Panel();
        lblEvidenceCardTitle = new Label();
        pnlServerEvidenceRow = new Panel();
        lblServerEvidenceInfo = new Label();
        flpEvidenceButtons = new FlowLayoutPanel();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        pnlLocalEvidenceSection = new Panel();
        lblLocalEvidenceTitle = new Label();
        flpLocalEvidenceButtons = new FlowLayoutPanel();
        btnBrowseLocalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearLocalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblLocalPdfStatus = new Label();

        // Tab 2: Processing
        pnlProcessingScroll = new Panel();

        // Card 1: Version Metadata
        pnlVersionInfoCard = new Panel();
        lblVersionInfoHeader = new Label();
        tblVersionMeta = new TableLayoutPanel();
        lblMetaVersionNumTitle = new Label();
        lblMetaVersionNumValue = new Label();
        lblMetaSavedInfoTitle = new Label();
        lblMetaSavedInfoValue = new Label();
        lblMetaSubmissionInfoTitle = new Label();
        lblMetaSubmissionInfoValue = new Label();
        lblMetaDecisionInfoTitle = new Label();
        lblMetaDecisionInfoValue = new Label();

        // Card 2: Action & Input Card
        pnlActionCard = new Panel();
        lblActionCardTitle = new Label();
        flpActionRadios = new FlowLayoutPanel();
        radSave = new RadioButton();
        radSubmit = new RadioButton();
        radReturn = new RadioButton();
        radApprove = new RadioButton();
        radReject = new RadioButton();

        // BTV Evaluation Panel
        pnlBtvEvaluation = new Panel();
        lblConsentStatusTitle = new Label();
        cboConsentStatus = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboConsentStatus.Name = "cboConsentStatus";
        cboConsentStatus.AccessibleName = "Ý kiến của các tác giả";
        lblConsentNoteTitle = new Label();
        txtConsentNote = new TextBox();
        pnlConsentNoteFooter = new Panel();
        lblConsentNoteCounter = new Label();
        lblRecommendationTitle = new Label();
        cboRecommendation = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboRecommendation.Name = "cboRecommendation";
        cboRecommendation.AccessibleName = "Đề xuất của Biên tập viên";

        // Notes Section
        pnlNotesSection = new Panel();
        lblActionNoteTitle = new Label();
        txtActionNote = new TextBox();
        pnlActionNoteFooter = new Panel();
        lblActionNoteCounter = new Label();

        pnlAuthorMessageSection = new Panel();
        lblAuthorMessageTitle = new Label();
        txtAuthorMessage = new TextBox();
        pnlAuthorMessageFooter = new Panel();
        lblAuthorMessageCounter = new Label();

        chkRequestReviewed = new CheckBox();

        // Tab 3: History & Audits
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
        lblHistDecisionNote = new Label();
        lblHistAuthorMessage = new Label();
        pnlHistEvidenceRow = new Panel();
        lblHistEvidenceInfo = new Label();
        flpHistEvidenceButtons = new FlowLayoutPanel();
        btnDownloadHistoryFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFileHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblHistAuthorsTitle = new Label();
        dgvHistoryAuthors = new DataGridView();
        colHistAuthorName = new DataGridViewTextBoxColumn();
        colHistAuthorEmail = new DataGridViewTextBoxColumn();
        colHistAuthorRole = new DataGridViewTextBoxColumn();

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

        tabBasisAndEvidence.SuspendLayout();
        pnlBasisScroll.SuspendLayout();
        pnlBasisCard.SuspendLayout();
        tblBasisMeta.SuspendLayout();
        pnlAuthorsCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
        pnlEvidenceCard.SuspendLayout();
        pnlServerEvidenceRow.SuspendLayout();
        flpEvidenceButtons.SuspendLayout();
        pnlLocalEvidenceSection.SuspendLayout();
        flpLocalEvidenceButtons.SuspendLayout();

        tabProcessing.SuspendLayout();
        pnlProcessingScroll.SuspendLayout();
        pnlVersionInfoCard.SuspendLayout();
        tblVersionMeta.SuspendLayout();
        pnlActionCard.SuspendLayout();
        flpActionRadios.SuspendLayout();
        pnlBtvEvaluation.SuspendLayout();
        pnlConsentNoteFooter.SuspendLayout();
        pnlNotesSection.SuspendLayout();
        pnlActionNoteFooter.SuspendLayout();
        pnlAuthorMessageSection.SuspendLayout();
        pnlAuthorMessageFooter.SuspendLayout();

        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        pnlActionsListCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        pnlHistEvidenceRow.SuspendLayout();
        flpHistEvidenceButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryAuthors).BeginInit();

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
        pnlHeader.Padding = new Padding(24, 16, 24, 12);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(lblArticleCodeAndStatus);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Controls.Add(flpHeaderButtons);

        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnClose);

        btnReload.AutoSize = true;
        btnReload.Font = new Font("Segoe UI", 9F);
        btnReload.BackColor = Color.FromArgb(241, 245, 249);
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderSize = 0;
        btnReload.Padding = new Padding(12, 6, 12, 6);
        btnReload.Margin = new Padding(0, 0, 8, 0);
        btnReload.Text = "Tải lại";
        btnReload.UseMnemonic = false;

        btnClose.AutoSize = true;
        btnClose.Font = new Font("Segoe UI", 9F);
        btnClose.BackColor = Color.FromArgb(241, 245, 249);
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Padding = new Padding(12, 6, 12, 6);
        btnClose.Margin = new Padding(0);
        btnClose.Text = "Đóng";
        btnClose.UseMnemonic = false;

        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderBadges.Padding = new Padding(0, 0, 0, 6);
        flpHeaderBadges.Controls.Add(lblStageBadge);
        flpHeaderBadges.Controls.Add(lblStatusBadge);
        flpHeaderBadges.Controls.Add(lblRoleBadge);

        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Margin = new Padding(0, 0, 8, 0);
        lblStageBadge.Text = "STAGE: —";
        lblStageBadge.UseMnemonic = false;

        lblStatusBadge.AutoSize = true;
        lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStatusBadge.Padding = new Padding(8, 4, 8, 4);
        lblStatusBadge.Margin = new Padding(0, 0, 8, 0);
        lblStatusBadge.Text = "STATUS: —";
        lblStatusBadge.UseMnemonic = false;

        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleBadge.Padding = new Padding(8, 4, 8, 4);
        lblRoleBadge.Margin = new Padding(0);
        lblRoleBadge.Text = "ROLE";
        lblRoleBadge.UseMnemonic = false;

        lblArticleCodeAndStatus.Dock = DockStyle.Top;
        lblArticleCodeAndStatus.AutoSize = true;
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblArticleCodeAndStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblArticleCodeAndStatus.Padding = new Padding(0, 0, 0, 4);
        lblArticleCodeAndStatus.Text = "Mã bài: — · Trạng thái bài: —";
        lblArticleCodeAndStatus.UseMnemonic = false;

        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Text = "Hồ sơ xử lý yêu cầu rút bài trước xuất bản";
        lblArticleTitle.UseMnemonic = false;

        // ==========================================
        // pnlBanners
        // ==========================================
        pnlBanners.Dock = DockStyle.Top;
        pnlBanners.AutoSize = true;
        pnlBanners.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBanners.Controls.Add(pnlNoticeBanner);
        pnlBanners.Controls.Add(pnlErrorBanner);
        pnlBanners.Controls.Add(pnlOutcomeBanner);
        pnlBanners.Controls.Add(pnlRecoveryBanner);

        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
        pnlRecoveryBanner.Padding = new Padding(24, 8, 24, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryMessage);

        btnRetry.Dock = DockStyle.Right;
        btnRetry.AutoSize = true;
        btnRetry.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.Padding = new Padding(12, 4, 12, 4);
        btnRetry.Text = "Thử lại";
        btnRetry.UseMnemonic = false;

        lblRecoveryMessage.Dock = DockStyle.Fill;
        lblRecoveryMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblRecoveryMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryMessage.Text = "Đang kiểm tra lại kết quả thao tác...";
        lblRecoveryMessage.UseMnemonic = false;

        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = System.Drawing.Color.White;
        pnlOutcomeBanner.Padding = new Padding(24, 8, 24, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Text = "Kết quả thao tác...";
        lblOutcomeMessage.UseMnemonic = false;

        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 242, 242);
        pnlErrorBanner.Padding = new Padding(24, 8, 24, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblErrorMessage.ForeColor = Color.FromArgb(185, 28, 28);
        lblErrorMessage.Text = "Lỗi xử lý...";
        lblErrorMessage.UseMnemonic = false;

        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.FromArgb(239, 246, 255);
        pnlNoticeBanner.Padding = new Padding(24, 8, 24, 8);
        pnlNoticeBanner.Visible = false;
        pnlNoticeBanner.Controls.Add(lblNoticeMessage);

        lblNoticeMessage.Dock = DockStyle.Top;
        lblNoticeMessage.AutoSize = true;
        lblNoticeMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblNoticeMessage.ForeColor = Color.FromArgb(29, 78, 216);
        lblNoticeMessage.Text = "Thông tin cần lưu ý...";
        lblNoticeMessage.UseMnemonic = false;

        // ==========================================
        // pnlContent & tabControl
        // ==========================================
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.BackColor = Color.FromArgb(248, 250, 252);
        pnlContent.Padding = new Padding(24, 12, 24, 12);
        pnlContent.Controls.Add(tabControl);

        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabControl.Controls.Add(tabBasisAndEvidence);
        tabControl.Controls.Add(tabProcessing);

        // ==========================================
        // TAB 1: Basis & Evidence
        // ==========================================
        tabBasisAndEvidence.Controls.Add(pnlBasisScroll);
        pnlBasisScroll.Dock = DockStyle.Fill;
        pnlBasisScroll.AutoScroll = true;
        pnlBasisScroll.Padding = new Padding(12);
        pnlBasisScroll.Controls.Add(pnlEvidenceCard);
        pnlBasisScroll.Controls.Add(pnlAuthorsCard);
        pnlBasisScroll.Controls.Add(pnlBasisCard);

        // Card 1: Basis Card
        pnlBasisCard.Dock = DockStyle.Top;
        pnlBasisCard.AutoSize = true;
        pnlBasisCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBasisCard.BackColor = Color.White;
        pnlBasisCard.Padding = new Padding(16, 12, 16, 12);
        pnlBasisCard.Margin = new Padding(0, 0, 0, 12);
        pnlBasisCard.Controls.Add(tblBasisMeta);
        pnlBasisCard.Controls.Add(lblBasisCardTitle);

        lblBasisCardTitle.Dock = DockStyle.Top;
        lblBasisCardTitle.AutoSize = true;
        lblBasisCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblBasisCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblBasisCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblBasisCardTitle.Text = "Yêu cầu rút bài chính thức từ tác giả:";
        lblBasisCardTitle.UseMnemonic = false;

        tblBasisMeta.Dock = DockStyle.Top;
        tblBasisMeta.AutoSize = true;
        tblBasisMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblBasisMeta.ColumnCount = 2;
        tblBasisMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblBasisMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblBasisMeta.Controls.Add(lblMetaRequestStateTitle, 0, 0);
        tblBasisMeta.Controls.Add(lblMetaRequestStateValue, 1, 0);
        tblBasisMeta.Controls.Add(lblMetaRequestedByTitle, 0, 1);
        tblBasisMeta.Controls.Add(lblMetaRequestedByValue, 1, 1);
        tblBasisMeta.Controls.Add(lblMetaRequestedTimeTitle, 0, 2);
        tblBasisMeta.Controls.Add(lblMetaRequestedTimeValue, 1, 2);
        tblBasisMeta.Controls.Add(lblMetaArticleStatusTitle, 0, 3);
        tblBasisMeta.Controls.Add(lblMetaArticleStatusValue, 1, 3);
        tblBasisMeta.Controls.Add(lblMetaSourceStatusTitle, 0, 4);
        tblBasisMeta.Controls.Add(lblMetaSourceStatusValue, 1, 4);
        tblBasisMeta.Controls.Add(lblMetaReasonTitle, 0, 5);
        tblBasisMeta.Controls.Add(txtBasisReason, 1, 5);

        lblMetaRequestStateTitle.Dock = DockStyle.Top;
        lblMetaRequestStateTitle.AutoSize = true;
        lblMetaRequestStateTitle.Font = new Font("Segoe UI", 9F);
        lblMetaRequestStateTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaRequestStateTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestStateTitle.Text = "Tình trạng yêu cầu:";
        lblMetaRequestStateTitle.UseMnemonic = false;

        lblMetaRequestStateValue.Dock = DockStyle.Top;
        lblMetaRequestStateValue.AutoSize = true;
        lblMetaRequestStateValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaRequestStateValue.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblMetaRequestStateValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestStateValue.Text = "—";
        lblMetaRequestStateValue.UseMnemonic = false;

        lblMetaRequestedByTitle.Dock = DockStyle.Top;
        lblMetaRequestedByTitle.AutoSize = true;
        lblMetaRequestedByTitle.Font = new Font("Segoe UI", 9F);
        lblMetaRequestedByTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaRequestedByTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedByTitle.Text = "Người gửi yêu cầu:";
        lblMetaRequestedByTitle.UseMnemonic = false;

        lblMetaRequestedByValue.Dock = DockStyle.Top;
        lblMetaRequestedByValue.AutoSize = true;
        lblMetaRequestedByValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaRequestedByValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaRequestedByValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedByValue.Text = "—";
        lblMetaRequestedByValue.UseMnemonic = false;

        lblMetaRequestedTimeTitle.Dock = DockStyle.Top;
        lblMetaRequestedTimeTitle.AutoSize = true;
        lblMetaRequestedTimeTitle.Font = new Font("Segoe UI", 9F);
        lblMetaRequestedTimeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaRequestedTimeTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedTimeTitle.Text = "Thời điểm gửi:";
        lblMetaRequestedTimeTitle.UseMnemonic = false;

        lblMetaRequestedTimeValue.Dock = DockStyle.Top;
        lblMetaRequestedTimeValue.AutoSize = true;
        lblMetaRequestedTimeValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaRequestedTimeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaRequestedTimeValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedTimeValue.Text = "—";
        lblMetaRequestedTimeValue.UseMnemonic = false;

        lblMetaArticleStatusTitle.Dock = DockStyle.Top;
        lblMetaArticleStatusTitle.AutoSize = true;
        lblMetaArticleStatusTitle.Font = new Font("Segoe UI", 9F);
        lblMetaArticleStatusTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaArticleStatusTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaArticleStatusTitle.Text = "Tiến trình bài lúc gửi:";
        lblMetaArticleStatusTitle.UseMnemonic = false;

        lblMetaArticleStatusValue.Dock = DockStyle.Top;
        lblMetaArticleStatusValue.AutoSize = true;
        lblMetaArticleStatusValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaArticleStatusValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaArticleStatusValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaArticleStatusValue.Text = "—";
        lblMetaArticleStatusValue.UseMnemonic = false;

        lblMetaSourceStatusTitle.Dock = DockStyle.Top;
        lblMetaSourceStatusTitle.AutoSize = true;
        lblMetaSourceStatusTitle.Font = new Font("Segoe UI", 9F);
        lblMetaSourceStatusTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaSourceStatusTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaSourceStatusTitle.Text = "Đối chiếu bài gốc:";
        lblMetaSourceStatusTitle.UseMnemonic = false;

        lblMetaSourceStatusValue.Dock = DockStyle.Top;
        lblMetaSourceStatusValue.AutoSize = true;
        lblMetaSourceStatusValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaSourceStatusValue.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblMetaSourceStatusValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaSourceStatusValue.Text = "Bài hiện tại";
        lblMetaSourceStatusValue.UseMnemonic = false;

        lblMetaReasonTitle.Dock = DockStyle.Top;
        lblMetaReasonTitle.AutoSize = true;
        lblMetaReasonTitle.Font = new Font("Segoe UI", 9F);
        lblMetaReasonTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaReasonTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaReasonTitle.Text = "Lý do tác giả nêu:";
        lblMetaReasonTitle.UseMnemonic = false;

        txtBasisReason.Dock = DockStyle.Top;
        txtBasisReason.Multiline = true;
        txtBasisReason.ReadOnly = true;
        txtBasisReason.BackColor = Color.FromArgb(248, 250, 252);
        txtBasisReason.ForeColor = Color.FromArgb(30, 41, 59);
        txtBasisReason.Font = new Font("Segoe UI", 9F);
        txtBasisReason.Height = 104;
        txtBasisReason.ScrollBars = ScrollBars.None;

        // Card 2: Authors List Card
        pnlAuthorsCard.Dock = DockStyle.Top;
        pnlAuthorsCard.AutoSize = true;
        pnlAuthorsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorsCard.BackColor = Color.White;
        pnlAuthorsCard.Padding = new Padding(16, 12, 16, 12);
        pnlAuthorsCard.Margin = new Padding(0, 0, 0, 12);
        pnlAuthorsCard.Controls.Add(dgvAuthors);
        pnlAuthorsCard.Controls.Add(lblAuthorsCardTitle);

        lblAuthorsCardTitle.Dock = DockStyle.Top;
        lblAuthorsCardTitle.AutoSize = true;
        lblAuthorsCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAuthorsCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorsCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblAuthorsCardTitle.Text = "Danh sách nhóm tác giả & vai trò:";
        lblAuthorsCardTitle.UseMnemonic = false;

        dgvAuthors.Dock = DockStyle.Top;
        dgvAuthors.Height = 260;
        dgvAuthors.BackgroundColor = Color.White;
        dgvAuthors.BorderStyle = BorderStyle.FixedSingle;
        dgvAuthors.AllowUserToAddRows = false;
        dgvAuthors.AllowUserToDeleteRows = false;
        dgvAuthors.ReadOnly = true;
        dgvAuthors.RowHeadersVisible = false;
        dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuthors.Columns.AddRange(colAuthorName, colAuthorEmail, colAuthorRole);

        colAuthorName.HeaderText = "Họ và tên";
        colAuthorName.Name = "colAuthorName";
        colAuthorName.FillWeight = 30F;
        colAuthorName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colAuthorEmail.HeaderText = "Email";
        colAuthorEmail.Name = "colAuthorEmail";
        colAuthorEmail.FillWeight = 50F;
        colAuthorEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colAuthorRole.HeaderText = "Vai trò";
        colAuthorRole.Name = "colAuthorRole";
        colAuthorRole.FillWeight = 20F;
        colAuthorRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // Card 3: Evidence File Card
        pnlEvidenceCard.Dock = DockStyle.Top;
        pnlEvidenceCard.AutoSize = true;
        pnlEvidenceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEvidenceCard.BackColor = Color.White;
        pnlEvidenceCard.Padding = new Padding(16, 12, 16, 12);
        pnlEvidenceCard.Margin = new Padding(0, 0, 0, 12);
        pnlEvidenceCard.Controls.Add(pnlLocalEvidenceSection);
        pnlEvidenceCard.Controls.Add(pnlServerEvidenceRow);
        pnlEvidenceCard.Controls.Add(lblEvidenceCardTitle);

        lblEvidenceCardTitle.Dock = DockStyle.Top;
        lblEvidenceCardTitle.AutoSize = true;
        lblEvidenceCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEvidenceCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblEvidenceCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblEvidenceCardTitle.Text = "File bằng chứng đồng thuận & thẩm tra (PDF):";
        lblEvidenceCardTitle.UseMnemonic = false;

        pnlServerEvidenceRow.Dock = DockStyle.Top;
        pnlServerEvidenceRow.AutoSize = true;
        pnlServerEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlServerEvidenceRow.MinimumSize = new Size(0, 42);
        pnlServerEvidenceRow.Padding = new Padding(0, 4, 0, 8);
        pnlServerEvidenceRow.Controls.Add(flpEvidenceButtons);
        pnlServerEvidenceRow.Controls.Add(lblServerEvidenceInfo);

        flpEvidenceButtons.Dock = DockStyle.Right;
        flpEvidenceButtons.AutoSize = true;
        flpEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpEvidenceButtons.FlowDirection = FlowDirection.LeftToRight;
        flpEvidenceButtons.WrapContents = false;
        flpEvidenceButtons.Controls.Add(btnOpenFile);
        flpEvidenceButtons.Controls.Add(btnDownloadFile);

        btnOpenFile.AutoSize = true;
        btnOpenFile.Font = new Font("Segoe UI", 8.5F);
        btnOpenFile.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderSize = 0;
        btnOpenFile.Padding = new Padding(10, 4, 10, 4);
        btnOpenFile.Margin = new Padding(0, 0, 6, 0);
        btnOpenFile.Text = "Mở PDF";
        btnOpenFile.UseMnemonic = false;

        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Font = new Font("Segoe UI", 8.5F);
        btnDownloadFile.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderSize = 0;
        btnDownloadFile.Padding = new Padding(10, 4, 10, 4);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Text = "Tải PDF";
        btnDownloadFile.UseMnemonic = false;

        lblServerEvidenceInfo.Dock = DockStyle.Fill;
        lblServerEvidenceInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblServerEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblServerEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblServerEvidenceInfo.Text = "Chưa có file bằng chứng lưu trên hệ thống.";
        lblServerEvidenceInfo.UseMnemonic = false;

        pnlLocalEvidenceSection.Dock = DockStyle.Top;
        pnlLocalEvidenceSection.AutoSize = true;
        pnlLocalEvidenceSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLocalEvidenceSection.Padding = new Padding(0, 8, 0, 0);
        pnlLocalEvidenceSection.Controls.Add(lblLocalPdfStatus);
        pnlLocalEvidenceSection.Controls.Add(flpLocalEvidenceButtons);
        pnlLocalEvidenceSection.Controls.Add(lblLocalEvidenceTitle);

        lblLocalEvidenceTitle.Dock = DockStyle.Top;
        lblLocalEvidenceTitle.AutoSize = true;
        lblLocalEvidenceTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblLocalEvidenceTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblLocalEvidenceTitle.Padding = new Padding(0, 0, 0, 4);
        lblLocalEvidenceTitle.Text = "Chọn file PDF bằng chứng mới (tối đa 30 MB):";
        lblLocalEvidenceTitle.UseMnemonic = false;

        flpLocalEvidenceButtons.Dock = DockStyle.Top;
        flpLocalEvidenceButtons.AutoSize = true;
        flpLocalEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpLocalEvidenceButtons.FlowDirection = FlowDirection.LeftToRight;
        flpLocalEvidenceButtons.WrapContents = false;
        flpLocalEvidenceButtons.Controls.Add(btnBrowseLocalPdf);
        flpLocalEvidenceButtons.Controls.Add(btnClearLocalPdf);

        btnBrowseLocalPdf.AutoSize = true;
        btnBrowseLocalPdf.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnBrowseLocalPdf.BackColor = Color.FromArgb(224, 242, 254);
        btnBrowseLocalPdf.ForeColor = Color.FromArgb(3, 105, 161);
        btnBrowseLocalPdf.FlatStyle = FlatStyle.Flat;
        btnBrowseLocalPdf.FlatAppearance.BorderSize = 0;
        btnBrowseLocalPdf.Padding = new Padding(12, 4, 12, 4);
        btnBrowseLocalPdf.Margin = new Padding(0, 0, 8, 0);
        btnBrowseLocalPdf.Text = "Chọn file PDF...";
        btnBrowseLocalPdf.UseMnemonic = false;

        btnClearLocalPdf.AutoSize = true;
        btnClearLocalPdf.Font = new Font("Segoe UI", 8.5F);
        btnClearLocalPdf.BackColor = Color.FromArgb(241, 245, 249);
        btnClearLocalPdf.ForeColor = Color.FromArgb(71, 85, 105);
        btnClearLocalPdf.FlatStyle = FlatStyle.Flat;
        btnClearLocalPdf.FlatAppearance.BorderSize = 0;
        btnClearLocalPdf.Padding = new Padding(10, 4, 10, 4);
        btnClearLocalPdf.Margin = new Padding(0);
        btnClearLocalPdf.Text = "Bỏ chọn";
        btnClearLocalPdf.UseMnemonic = false;

        lblLocalPdfStatus.Dock = DockStyle.Top;
        lblLocalPdfStatus.AutoSize = true;
        lblLocalPdfStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblLocalPdfStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblLocalPdfStatus.Padding = new Padding(0, 4, 0, 0);
        lblLocalPdfStatus.Text = "Chưa chọn file trên máy.";
        lblLocalPdfStatus.UseMnemonic = false;

        // ==========================================
        // TAB 2: Processing
        // ==========================================
        tabProcessing.Controls.Add(pnlProcessingScroll);
        pnlProcessingScroll.Dock = DockStyle.Fill;
        pnlProcessingScroll.AutoScroll = true;
        pnlProcessingScroll.Padding = new Padding(12);
        pnlProcessingScroll.Controls.Add(pnlActionCard);
        pnlProcessingScroll.Controls.Add(pnlVersionInfoCard);

        // Card 1: Version Info Card
        pnlVersionInfoCard.Dock = DockStyle.Top;
        pnlVersionInfoCard.AutoSize = true;
        pnlVersionInfoCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlVersionInfoCard.BackColor = Color.White;
        pnlVersionInfoCard.Padding = new Padding(16, 12, 16, 12);
        pnlVersionInfoCard.Margin = new Padding(0, 0, 0, 12);
        pnlVersionInfoCard.Controls.Add(tblVersionMeta);
        pnlVersionInfoCard.Controls.Add(lblVersionInfoHeader);

        lblVersionInfoHeader.Dock = DockStyle.Top;
        lblVersionInfoHeader.AutoSize = true;
        lblVersionInfoHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblVersionInfoHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblVersionInfoHeader.Padding = new Padding(0, 0, 0, 8);
        lblVersionInfoHeader.Text = "Thông tin phiên bản đối chiếu:";
        lblVersionInfoHeader.UseMnemonic = false;

        tblVersionMeta.Dock = DockStyle.Top;
        tblVersionMeta.AutoSize = true;
        tblVersionMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblVersionMeta.ColumnCount = 2;
        tblVersionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblVersionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblVersionMeta.Controls.Add(lblMetaVersionNumTitle, 0, 0);
        tblVersionMeta.Controls.Add(lblMetaVersionNumValue, 1, 0);
        tblVersionMeta.Controls.Add(lblMetaSavedInfoTitle, 0, 1);
        tblVersionMeta.Controls.Add(lblMetaSavedInfoValue, 1, 1);
        tblVersionMeta.Controls.Add(lblMetaSubmissionInfoTitle, 0, 2);
        tblVersionMeta.Controls.Add(lblMetaSubmissionInfoValue, 1, 2);
        tblVersionMeta.Controls.Add(lblMetaDecisionInfoTitle, 0, 3);
        tblVersionMeta.Controls.Add(lblMetaDecisionInfoValue, 1, 3);

        lblMetaVersionNumTitle.Dock = DockStyle.Top;
        lblMetaVersionNumTitle.AutoSize = true;
        lblMetaVersionNumTitle.Font = new Font("Segoe UI", 9F);
        lblMetaVersionNumTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaVersionNumTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaVersionNumTitle.Text = "Phiên bản hồ sơ:";
        lblMetaVersionNumTitle.UseMnemonic = false;

        lblMetaVersionNumValue.Dock = DockStyle.Top;
        lblMetaVersionNumValue.AutoSize = true;
        lblMetaVersionNumValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaVersionNumValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaVersionNumValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaVersionNumValue.Text = "Chưa lưu phiên bản nào";
        lblMetaVersionNumValue.UseMnemonic = false;

        lblMetaSavedInfoTitle.Dock = DockStyle.Top;
        lblMetaSavedInfoTitle.AutoSize = true;
        lblMetaSavedInfoTitle.Font = new Font("Segoe UI", 9F);
        lblMetaSavedInfoTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaSavedInfoTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaSavedInfoTitle.Text = "Lưu kết quả kiểm tra bởi:";
        lblMetaSavedInfoTitle.UseMnemonic = false;

        lblMetaSavedInfoValue.Dock = DockStyle.Top;
        lblMetaSavedInfoValue.AutoSize = true;
        lblMetaSavedInfoValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaSavedInfoValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaSavedInfoValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaSavedInfoValue.Text = "—";
        lblMetaSavedInfoValue.UseMnemonic = false;

        lblMetaSubmissionInfoTitle.Dock = DockStyle.Top;
        lblMetaSubmissionInfoTitle.AutoSize = true;
        lblMetaSubmissionInfoTitle.Font = new Font("Segoe UI", 9F);
        lblMetaSubmissionInfoTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaSubmissionInfoTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaSubmissionInfoTitle.Text = "Thông tin trình Tổng biên tập:";
        lblMetaSubmissionInfoTitle.UseMnemonic = false;

        lblMetaSubmissionInfoValue.Dock = DockStyle.Top;
        lblMetaSubmissionInfoValue.AutoSize = true;
        lblMetaSubmissionInfoValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaSubmissionInfoValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaSubmissionInfoValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaSubmissionInfoValue.Text = "Chưa trình duyệt";
        lblMetaSubmissionInfoValue.UseMnemonic = false;

        lblMetaDecisionInfoTitle.Dock = DockStyle.Top;
        lblMetaDecisionInfoTitle.AutoSize = true;
        lblMetaDecisionInfoTitle.Font = new Font("Segoe UI", 9F);
        lblMetaDecisionInfoTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaDecisionInfoTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaDecisionInfoTitle.Text = "Quyết định của Tổng biên tập:";
        lblMetaDecisionInfoTitle.UseMnemonic = false;

        lblMetaDecisionInfoValue.Dock = DockStyle.Top;
        lblMetaDecisionInfoValue.AutoSize = true;
        lblMetaDecisionInfoValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaDecisionInfoValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaDecisionInfoValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaDecisionInfoValue.Text = "Chưa có quyết định";
        lblMetaDecisionInfoValue.UseMnemonic = false;

        // Card 2: Action & Input Card
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(16, 12, 16, 12);
        pnlActionCard.Margin = new Padding(0, 0, 0, 12);
        pnlActionCard.Controls.Add(chkRequestReviewed);
        pnlActionCard.Controls.Add(pnlAuthorMessageSection);
        pnlActionCard.Controls.Add(pnlNotesSection);
        pnlActionCard.Controls.Add(pnlBtvEvaluation);
        pnlActionCard.Controls.Add(flpActionRadios);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionCardTitle.Text = "Thao tác xử lý hồ sơ yêu cầu rút bài:";
        lblActionCardTitle.UseMnemonic = false;

        flpActionRadios.Dock = DockStyle.Top;
        flpActionRadios.AutoSize = true;
        flpActionRadios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionRadios.FlowDirection = FlowDirection.LeftToRight;
        flpActionRadios.Padding = new Padding(0, 0, 0, 12);
        flpActionRadios.Controls.Add(radSave);
        flpActionRadios.Controls.Add(radSubmit);
        flpActionRadios.Controls.Add(radReturn);
        flpActionRadios.Controls.Add(radApprove);
        flpActionRadios.Controls.Add(radReject);

        radSave.AutoSize = true;
        radSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radSave.ForeColor = Color.FromArgb(3, 105, 161);
        radSave.Margin = new Padding(0, 0, 16, 0);
        radSave.Text = "Lưu bằng chứng";
        radSave.UseMnemonic = false;

        radSubmit.AutoSize = true;
        radSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radSubmit.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radSubmit.Margin = new Padding(0, 0, 16, 0);
        radSubmit.Text = "Trình Tổng biên tập duyệt";
        radSubmit.UseMnemonic = false;

        radReturn.AutoSize = true;
        radReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radReturn.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radReturn.Margin = new Padding(0, 0, 16, 0);
        radReturn.Text = "Trả Biên tập viên bổ sung";
        radReturn.UseMnemonic = false;

        radApprove.AutoSize = true;
        radApprove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radApprove.ForeColor = Color.FromArgb(185, 28, 28);
        radApprove.Margin = new Padding(0, 0, 16, 0);
        radApprove.Text = "Chấp thuận rút bài";
        radApprove.UseMnemonic = false;

        radReject.AutoSize = true;
        radReject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radReject.ForeColor = Color.FromArgb(71, 85, 105);
        radReject.Margin = new Padding(0);
        radReject.Text = "Không chấp thuận rút bài";
        radReject.UseMnemonic = false;

        // BTV Evaluation Panel
        pnlBtvEvaluation.Dock = DockStyle.Top;
        pnlBtvEvaluation.AutoSize = true;
        pnlBtvEvaluation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBtvEvaluation.Padding = new Padding(0, 0, 0, 8);
        pnlBtvEvaluation.Controls.Add(cboRecommendation);
        pnlBtvEvaluation.Controls.Add(lblRecommendationTitle);
        pnlBtvEvaluation.Controls.Add(pnlConsentNoteFooter);
        pnlBtvEvaluation.Controls.Add(txtConsentNote);
        pnlBtvEvaluation.Controls.Add(lblConsentNoteTitle);
        pnlBtvEvaluation.Controls.Add(cboConsentStatus);
        pnlBtvEvaluation.Controls.Add(lblConsentStatusTitle);

        lblConsentStatusTitle.Dock = DockStyle.Top;
        lblConsentStatusTitle.AutoSize = true;
        lblConsentStatusTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConsentStatusTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblConsentStatusTitle.Padding = new Padding(0, 4, 0, 4);
        lblConsentStatusTitle.Text = "Ý kiến đồng ý của các tác giả:";
        lblConsentStatusTitle.UseMnemonic = false;

        cboConsentStatus.Dock = DockStyle.Top;
        cboConsentStatus.Font = new Font("Segoe UI", 9F);
        cboConsentStatus.Height = 28;

        lblConsentNoteTitle.Dock = DockStyle.Top;
        lblConsentNoteTitle.AutoSize = true;
        lblConsentNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConsentNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblConsentNoteTitle.Padding = new Padding(0, 8, 0, 4);
        lblConsentNoteTitle.Text = "Kết quả kiểm tra ý kiến của các tác giả:";
        lblConsentNoteTitle.UseMnemonic = false;

        txtConsentNote.Dock = DockStyle.Top;
        txtConsentNote.Multiline = true;
        txtConsentNote.Font = new Font("Segoe UI", 9F);
        txtConsentNote.Height = 128;
        txtConsentNote.ScrollBars = ScrollBars.Vertical;

        pnlConsentNoteFooter.Dock = DockStyle.Top;
        pnlConsentNoteFooter.AutoSize = true;
        pnlConsentNoteFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlConsentNoteFooter.Controls.Add(lblConsentNoteCounter);

        lblConsentNoteCounter.Dock = DockStyle.Right;
        lblConsentNoteCounter.AutoSize = true;
        lblConsentNoteCounter.Font = new Font("Segoe UI", 8F);
        lblConsentNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblConsentNoteCounter.Padding = new Padding(0, 2, 0, 6);
        lblConsentNoteCounter.Text = "0 / 2000 ký tự";
        lblConsentNoteCounter.Visible = false;
        lblConsentNoteCounter.UseMnemonic = false;

        lblRecommendationTitle.Dock = DockStyle.Top;
        lblRecommendationTitle.AutoSize = true;
        lblRecommendationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRecommendationTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblRecommendationTitle.Padding = new Padding(0, 4, 0, 4);
        lblRecommendationTitle.Text = "Đề xuất của Biên tập viên gửi Tổng biên tập:";
        lblRecommendationTitle.UseMnemonic = false;

        cboRecommendation.Dock = DockStyle.Top;
        cboRecommendation.Font = new Font("Segoe UI", 9F);
        cboRecommendation.Height = 28;

        // Notes Section
        pnlNotesSection.Dock = DockStyle.Top;
        pnlNotesSection.AutoSize = true;
        pnlNotesSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNotesSection.Padding = new Padding(0, 4, 0, 4);
        pnlNotesSection.Controls.Add(pnlActionNoteFooter);
        pnlNotesSection.Controls.Add(txtActionNote);
        pnlNotesSection.Controls.Add(lblActionNoteTitle);

        lblActionNoteTitle.Dock = DockStyle.Top;
        lblActionNoteTitle.AutoSize = true;
        lblActionNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblActionNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblActionNoteTitle.Padding = new Padding(0, 4, 0, 4);
        lblActionNoteTitle.Text = "Ghi chú / Căn cứ nội bộ:";
        lblActionNoteTitle.UseMnemonic = false;

        txtActionNote.Dock = DockStyle.Top;
        txtActionNote.Multiline = true;
        txtActionNote.Font = new Font("Segoe UI", 9F);
        txtActionNote.Height = 128;
        txtActionNote.ScrollBars = ScrollBars.Vertical;

        pnlActionNoteFooter.Dock = DockStyle.Top;
        pnlActionNoteFooter.AutoSize = true;
        pnlActionNoteFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionNoteFooter.Controls.Add(lblActionNoteCounter);

        lblActionNoteCounter.Dock = DockStyle.Right;
        lblActionNoteCounter.AutoSize = true;
        lblActionNoteCounter.Font = new Font("Segoe UI", 8F);
        lblActionNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblActionNoteCounter.Padding = new Padding(0, 2, 0, 4);
        lblActionNoteCounter.Text = "0 / 2000 ký tự";
        lblActionNoteCounter.Visible = false;
        lblActionNoteCounter.UseMnemonic = false;

        pnlAuthorMessageSection.Dock = DockStyle.Top;
        pnlAuthorMessageSection.AutoSize = true;
        pnlAuthorMessageSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorMessageSection.Padding = new Padding(0, 4, 0, 4);
        pnlAuthorMessageSection.Controls.Add(pnlAuthorMessageFooter);
        pnlAuthorMessageSection.Controls.Add(txtAuthorMessage);
        pnlAuthorMessageSection.Controls.Add(lblAuthorMessageTitle);

        lblAuthorMessageTitle.Dock = DockStyle.Top;
        lblAuthorMessageTitle.AutoSize = true;
        lblAuthorMessageTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAuthorMessageTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAuthorMessageTitle.Padding = new Padding(0, 4, 0, 4);
        lblAuthorMessageTitle.Text = "Thông báo chính thức gửi tác giả:";
        lblAuthorMessageTitle.UseMnemonic = false;

        txtAuthorMessage.Dock = DockStyle.Top;
        txtAuthorMessage.Multiline = true;
        txtAuthorMessage.Font = new Font("Segoe UI", 9F);
        txtAuthorMessage.Height = 128;
        txtAuthorMessage.ScrollBars = ScrollBars.Vertical;

        pnlAuthorMessageFooter.Dock = DockStyle.Top;
        pnlAuthorMessageFooter.AutoSize = true;
        pnlAuthorMessageFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorMessageFooter.Controls.Add(lblAuthorMessageCounter);

        lblAuthorMessageCounter.Dock = DockStyle.Right;
        lblAuthorMessageCounter.AutoSize = true;
        lblAuthorMessageCounter.Font = new Font("Segoe UI", 8F);
        lblAuthorMessageCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblAuthorMessageCounter.Padding = new Padding(0, 2, 0, 4);
        lblAuthorMessageCounter.Text = "0 / 2000 ký tự";
        lblAuthorMessageCounter.Visible = false;
        lblAuthorMessageCounter.UseMnemonic = false;

        chkRequestReviewed.Dock = DockStyle.Top;
        chkRequestReviewed.AutoSize = true;
        chkRequestReviewed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        chkRequestReviewed.ForeColor = Color.FromArgb(30, 41, 59);
        chkRequestReviewed.Padding = new Padding(0, 8, 0, 4);
        chkRequestReviewed.Text = "Đã đối chiếu đúng yêu cầu, danh sách tác giả và bằng chứng";
        chkRequestReviewed.UseMnemonic = false;

        // ==========================================
        // TAB 3: History & Audits
        // ==========================================
        tabHistory.Controls.Add(pnlHistorySplit);
        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Orientation = Orientation.Vertical;
        pnlHistorySplit.SplitterDistance = 460;

        // Panel1: Actions Grid Card
        pnlActionsListCard.Dock = DockStyle.Fill;
        pnlActionsListCard.BackColor = Color.White;
        pnlActionsListCard.Padding = new Padding(12);
        pnlActionsListCard.Controls.Add(dgvActions);
        pnlActionsListCard.Controls.Add(lblActionsHeader);
        pnlHistorySplit.Panel1.Controls.Add(pnlActionsListCard);

        lblActionsHeader.Dock = DockStyle.Top;
        lblActionsHeader.AutoSize = true;
        lblActionsHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblActionsHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionsHeader.Padding = new Padding(0, 0, 0, 8);
        lblActionsHeader.Text = "Lịch sử quyết định và thao tác:";
        lblActionsHeader.UseMnemonic = false;

        dgvActions.Dock = DockStyle.Fill;
        dgvActions.BackgroundColor = Color.White;
        dgvActions.BorderStyle = BorderStyle.FixedSingle;
        dgvActions.AllowUserToAddRows = false;
        dgvActions.AllowUserToDeleteRows = false;
        dgvActions.ReadOnly = true;
        dgvActions.RowHeadersVisible = false;
        dgvActions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvActions.Columns.AddRange(colActAt, colActName, colActActor, colActRole, colActNote);

        colActAt.HeaderText = "Thời điểm";
        colActAt.Name = "colActAt";
        colActAt.FillWeight = 26F;

        colActName.HeaderText = "Thao tác";
        colActName.Name = "colActName";
        colActName.FillWeight = 22F;

        colActActor.HeaderText = "Người thực hiện";
        colActActor.Name = "colActActor";
        colActActor.FillWeight = 22F;

        colActRole.HeaderText = "Vai trò";
        colActRole.Name = "colActRole";
        colActRole.FillWeight = 12F;

        colActNote.HeaderText = "Ghi chú";
        colActNote.Name = "colActNote";
        colActNote.FillWeight = 30F;

        // Panel2: History Detail Card
        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Padding = new Padding(12);
        pnlHistoryDetailCard.Controls.Add(dgvHistoryAuthors);
        pnlHistoryDetailCard.Controls.Add(lblHistAuthorsTitle);
        pnlHistoryDetailCard.Controls.Add(pnlHistEvidenceRow);
        pnlHistoryDetailCard.Controls.Add(lblHistAuthorMessage);
        pnlHistoryDetailCard.Controls.Add(lblHistDecisionNote);
        pnlHistoryDetailCard.Controls.Add(lblHistDetailTitle);
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);

        lblHistDetailTitle.Dock = DockStyle.Top;
        lblHistDetailTitle.AutoSize = true;
        lblHistDetailTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHistDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblHistDetailTitle.Padding = new Padding(0, 0, 0, 6);
        lblHistDetailTitle.Text = "Chi tiết hồ sơ tại thời điểm thao tác:";
        lblHistDetailTitle.UseMnemonic = false;

        lblHistDecisionNote.Dock = DockStyle.Top;
        lblHistDecisionNote.AutoSize = true;
        lblHistDecisionNote.Font = new Font("Segoe UI", 9F);
        lblHistDecisionNote.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistDecisionNote.Padding = new Padding(0, 2, 0, 4);
        lblHistDecisionNote.Text = "Ghi chú: —";
        lblHistDecisionNote.UseMnemonic = false;

        lblHistAuthorMessage.Dock = DockStyle.Top;
        lblHistAuthorMessage.AutoSize = true;
        lblHistAuthorMessage.Font = new Font("Segoe UI", 9F);
        lblHistAuthorMessage.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistAuthorMessage.Padding = new Padding(0, 2, 0, 6);
        lblHistAuthorMessage.Text = "Thông báo tác giả: —";
        lblHistAuthorMessage.UseMnemonic = false;

        pnlHistEvidenceRow.Dock = DockStyle.Top;
        pnlHistEvidenceRow.AutoSize = true;
        pnlHistEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHistEvidenceRow.MinimumSize = new Size(0, 42);
        pnlHistEvidenceRow.Padding = new Padding(0, 4, 0, 8);
        pnlHistEvidenceRow.Controls.Add(flpHistEvidenceButtons);
        pnlHistEvidenceRow.Controls.Add(lblHistEvidenceInfo);

        flpHistEvidenceButtons.Dock = DockStyle.Right;
        flpHistEvidenceButtons.AutoSize = true;
        flpHistEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHistEvidenceButtons.FlowDirection = FlowDirection.LeftToRight;
        flpHistEvidenceButtons.WrapContents = false;
        flpHistEvidenceButtons.Controls.Add(btnOpenFileHistory);
        flpHistEvidenceButtons.Controls.Add(btnDownloadHistoryFile);

        btnOpenFileHistory.AutoSize = true;
        btnOpenFileHistory.Font = new Font("Segoe UI", 8.5F);
        btnOpenFileHistory.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenFileHistory.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileHistory.FlatStyle = FlatStyle.Flat;
        btnOpenFileHistory.FlatAppearance.BorderSize = 0;
        btnOpenFileHistory.Padding = new Padding(8, 4, 8, 4);
        btnOpenFileHistory.Margin = new Padding(0, 0, 6, 0);
        btnOpenFileHistory.Text = "Mở PDF";
        btnOpenFileHistory.UseMnemonic = false;

        btnDownloadHistoryFile.AutoSize = true;
        btnDownloadHistoryFile.Font = new Font("Segoe UI", 8.5F);
        btnDownloadHistoryFile.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadHistoryFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadHistoryFile.FlatStyle = FlatStyle.Flat;
        btnDownloadHistoryFile.FlatAppearance.BorderSize = 0;
        btnDownloadHistoryFile.Padding = new Padding(8, 4, 8, 4);
        btnDownloadHistoryFile.Margin = new Padding(0);
        btnDownloadHistoryFile.Text = "Tải PDF";
        btnDownloadHistoryFile.UseMnemonic = false;

        lblHistEvidenceInfo.Dock = DockStyle.Fill;
        lblHistEvidenceInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblHistEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblHistEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblHistEvidenceInfo.Text = "Bằng chứng: —";
        lblHistEvidenceInfo.UseMnemonic = false;

        lblHistAuthorsTitle.Dock = DockStyle.Top;
        lblHistAuthorsTitle.AutoSize = true;
        lblHistAuthorsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHistAuthorsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistAuthorsTitle.Padding = new Padding(0, 6, 0, 4);
        lblHistAuthorsTitle.Text = "Danh sách tác giả tại thời điểm đó:";
        lblHistAuthorsTitle.UseMnemonic = false;

        dgvHistoryAuthors.Dock = DockStyle.Top;
        dgvHistoryAuthors.Height = 260;
        dgvHistoryAuthors.BackgroundColor = Color.White;
        dgvHistoryAuthors.BorderStyle = BorderStyle.FixedSingle;
        dgvHistoryAuthors.AllowUserToAddRows = false;
        dgvHistoryAuthors.AllowUserToDeleteRows = false;
        dgvHistoryAuthors.ReadOnly = true;
        dgvHistoryAuthors.RowHeadersVisible = false;
        dgvHistoryAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistoryAuthors.Columns.AddRange(colHistAuthorName, colHistAuthorEmail, colHistAuthorRole);

        colHistAuthorName.HeaderText = "Họ và tên";
        colHistAuthorName.Name = "colHistAuthorName";
        colHistAuthorName.FillWeight = 30F;
        colHistAuthorName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colHistAuthorEmail.HeaderText = "Email";
        colHistAuthorEmail.Name = "colHistAuthorEmail";
        colHistAuthorEmail.FillWeight = 50F;
        colHistAuthorEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colHistAuthorRole.HeaderText = "Vai trò";
        colHistAuthorRole.Name = "colHistAuthorRole";
        colHistAuthorRole.FillWeight = 20F;
        colHistAuthorRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // ==========================================
        // pnlFooter
        // ==========================================
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(24, 12, 24, 14);
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Controls.Add(lblFooterHint);

        flpFooterButtons.Dock = DockStyle.Right;
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        flpFooterButtons.Controls.Add(btnCloseFooter);
        flpFooterButtons.Controls.Add(btnExecute);

        btnCloseFooter.AutoSize = true;
        btnCloseFooter.Font = new Font("Segoe UI", 9F);
        btnCloseFooter.BackColor = Color.FromArgb(241, 245, 249);
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.FlatAppearance.BorderSize = 0;
        btnCloseFooter.Padding = new Padding(16, 6, 16, 6);
        btnCloseFooter.Margin = new Padding(0, 0, 8, 0);
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.UseMnemonic = false;

        btnExecute.AutoSize = true;
        btnExecute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExecute.BackColor = Color.FromArgb(29, 161, 242);
        btnExecute.ForeColor = Color.White;
        btnExecute.FlatStyle = FlatStyle.Flat;
        btnExecute.FlatAppearance.BorderSize = 0;
        btnExecute.Padding = new Padding(20, 6, 20, 6);
        btnExecute.Margin = new Padding(0);
        btnExecute.Text = "Lưu hồ sơ bằng chứng";
        btnExecute.UseMnemonic = false;

        lblFooterHint.Dock = DockStyle.Left;
        lblFooterHint.AutoSize = true;
        lblFooterHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterHint.Padding = new Padding(0, 8, 0, 0);
        lblFooterHint.Text = "";
        lblFooterHint.UseMnemonic = false;

        // Form setup
        ClientSize = new Size(1360, 840);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 23, 42);
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlContent);
        Controls.Add(pnlBanners);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hồ sơ Xử lý Yêu cầu Rút bài";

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

        tabBasisAndEvidence.ResumeLayout(false);
        pnlBasisScroll.ResumeLayout(false);
        pnlBasisScroll.PerformLayout();
        pnlBasisCard.ResumeLayout(false);
        pnlBasisCard.PerformLayout();
        tblBasisMeta.ResumeLayout(false);
        tblBasisMeta.PerformLayout();
        pnlAuthorsCard.ResumeLayout(false);
        pnlAuthorsCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
        pnlEvidenceCard.ResumeLayout(false);
        pnlEvidenceCard.PerformLayout();
        pnlServerEvidenceRow.ResumeLayout(false);
        pnlServerEvidenceRow.PerformLayout();
        flpEvidenceButtons.ResumeLayout(false);
        flpEvidenceButtons.PerformLayout();
        pnlLocalEvidenceSection.ResumeLayout(false);
        pnlLocalEvidenceSection.PerformLayout();
        flpLocalEvidenceButtons.ResumeLayout(false);
        flpLocalEvidenceButtons.PerformLayout();

        tabProcessing.ResumeLayout(false);
        pnlProcessingScroll.ResumeLayout(false);
        pnlProcessingScroll.PerformLayout();
        pnlVersionInfoCard.ResumeLayout(false);
        pnlVersionInfoCard.PerformLayout();
        tblVersionMeta.ResumeLayout(false);
        tblVersionMeta.PerformLayout();
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        flpActionRadios.ResumeLayout(false);
        flpActionRadios.PerformLayout();
        pnlBtvEvaluation.ResumeLayout(false);
        pnlBtvEvaluation.PerformLayout();
        pnlConsentNoteFooter.ResumeLayout(false);
        pnlConsentNoteFooter.PerformLayout();
        pnlNotesSection.ResumeLayout(false);
        pnlNotesSection.PerformLayout();
        pnlActionNoteFooter.ResumeLayout(false);
        pnlActionNoteFooter.PerformLayout();
        pnlAuthorMessageSection.ResumeLayout(false);
        pnlAuthorMessageSection.PerformLayout();
        pnlAuthorMessageFooter.ResumeLayout(false);
        pnlAuthorMessageFooter.PerformLayout();

        tabHistory.ResumeLayout(false);
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.ResumeLayout(false);
        pnlActionsListCard.ResumeLayout(false);
        pnlActionsListCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistoryDetailCard.PerformLayout();
        pnlHistEvidenceRow.ResumeLayout(false);
        pnlHistEvidenceRow.PerformLayout();
        flpHistEvidenceButtons.ResumeLayout(false);
        flpHistEvidenceButtons.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryAuthors).EndInit();

        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    // Header
    private Panel pnlHeader;
    private FlowLayoutPanel flpHeaderButtons;
    private Button btnClose;
    private Button btnReload;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblStageBadge;
    private Label lblStatusBadge;
    private Label lblRoleBadge;
    private Label lblArticleCodeAndStatus;
    private Label lblArticleTitle;

    // Banners
    private Panel pnlBanners;
    private Panel pnlRecoveryBanner;
    private Button btnRetry;
    private Label lblRecoveryMessage;
    private Panel pnlOutcomeBanner;
    private Label lblOutcomeMessage;
    private Panel pnlErrorBanner;
    private Label lblErrorMessage;
    private Panel pnlNoticeBanner;
    private Label lblNoticeMessage;

    // Content & Tabs
    private Panel pnlContent;
    private TabControl tabControl;
    private TabPage tabBasisAndEvidence;
    private TabPage tabProcessing;
    private TabPage tabHistory;

    // Tab 1 controls
    private Panel pnlBasisScroll;
    private Panel pnlBasisCard;
    private Label lblBasisCardTitle;
    private TableLayoutPanel tblBasisMeta;
    private Label lblMetaRequestStateTitle;
    private Label lblMetaRequestStateValue;
    private Label lblMetaRequestedByTitle;
    private Label lblMetaRequestedByValue;
    private Label lblMetaRequestedTimeTitle;
    private Label lblMetaRequestedTimeValue;
    private Label lblMetaArticleStatusTitle;
    private Label lblMetaArticleStatusValue;
    private Label lblMetaSourceStatusTitle;
    private Label lblMetaSourceStatusValue;
    private Label lblMetaReasonTitle;
    private TextBox txtBasisReason;

    private Panel pnlAuthorsCard;
    private Label lblAuthorsCardTitle;
    private DataGridView dgvAuthors;
    private DataGridViewTextBoxColumn colAuthorName;
    private DataGridViewTextBoxColumn colAuthorEmail;
    private DataGridViewTextBoxColumn colAuthorRole;

    private Panel pnlEvidenceCard;
    private Label lblEvidenceCardTitle;
    private Panel pnlServerEvidenceRow;
    private Label lblServerEvidenceInfo;
    private FlowLayoutPanel flpEvidenceButtons;
    private Button btnDownloadFile;
    private Button btnOpenFile;
    private Panel pnlLocalEvidenceSection;
    private Label lblLocalEvidenceTitle;
    private FlowLayoutPanel flpLocalEvidenceButtons;
    private Button btnBrowseLocalPdf;
    private Button btnClearLocalPdf;
    private Label lblLocalPdfStatus;

    // Tab 2 controls
    private Panel pnlProcessingScroll;
    private Panel pnlVersionInfoCard;
    private Label lblVersionInfoHeader;
    private TableLayoutPanel tblVersionMeta;
    private Label lblMetaVersionNumTitle;
    private Label lblMetaVersionNumValue;
    private Label lblMetaSavedInfoTitle;
    private Label lblMetaSavedInfoValue;
    private Label lblMetaSubmissionInfoTitle;
    private Label lblMetaSubmissionInfoValue;
    private Label lblMetaDecisionInfoTitle;
    private Label lblMetaDecisionInfoValue;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private FlowLayoutPanel flpActionRadios;
    private RadioButton radSave;
    private RadioButton radSubmit;
    private RadioButton radReturn;
    private RadioButton radApprove;
    private RadioButton radReject;

    private Panel pnlBtvEvaluation;
    private Label lblConsentStatusTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboConsentStatus;
    private Label lblConsentNoteTitle;
    private TextBox txtConsentNote;
    private Panel pnlConsentNoteFooter;
    private Label lblConsentNoteCounter;
    private Label lblRecommendationTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboRecommendation;

    private Panel pnlNotesSection;
    private Label lblActionNoteTitle;
    private TextBox txtActionNote;
    private Panel pnlActionNoteFooter;
    private Label lblActionNoteCounter;

    private Panel pnlAuthorMessageSection;
    private Label lblAuthorMessageTitle;
    private TextBox txtAuthorMessage;
    private Panel pnlAuthorMessageFooter;
    private Label lblAuthorMessageCounter;

    private CheckBox chkRequestReviewed;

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
    private Label lblHistDecisionNote;
    private Label lblHistAuthorMessage;
    private Panel pnlHistEvidenceRow;
    private Label lblHistEvidenceInfo;
    private FlowLayoutPanel flpHistEvidenceButtons;
    private Button btnDownloadHistoryFile;
    private Button btnOpenFileHistory;
    private Label lblHistAuthorsTitle;
    private DataGridView dgvHistoryAuthors;
    private DataGridViewTextBoxColumn colHistAuthorName;
    private DataGridViewTextBoxColumn colHistAuthorEmail;
    private DataGridViewTextBoxColumn colHistAuthorRole;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnCloseFooter;
    private Button btnExecute;
}
