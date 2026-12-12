using System;
using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmGiaiQuyetVuViec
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
        // Header
        pnlHeader = new Panel();
        flpHeaderButtons = new FlowLayoutPanel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        flpHeaderBadges = new FlowLayoutPanel();
        lblStageBadge = new Label();
        lblRoleBadge = new Label();
        lblWithdrawalBadge = new Label();
        lblArticleCodeAndStatus = new Label();
        lblArticleTitle = new Label();

        // Banners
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

        // Content
        pnlContent = new Panel();
        tabControl = new TabControl();
        tabControl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        tabIntakeBasis = new TabPage();
        tabIntakeBasis.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        tabResolution = new TabPage();
        tabResolution.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        tabHistory = new TabPage();
        tabHistory.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        // Tab 1: Intake & Source Basis
        pnlIntakeScroll = new Panel();
        pnlIntakeScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlIntakeDetailsCard = new Panel();
        pnlIntakeDetailsCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblIntakeDetailsTitle = new Label();
        tblIntakeInfo = new TableLayoutPanel();
        tblIntakeInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeTypeTitle = new Label();
        lblMetaIntakeTypeValue = new Label();
        lblMetaIntakeReporterTitle = new Label();
        lblMetaIntakeReporterValue = new Label();
        lblMetaIntakeContactTitle = new Label();
        lblMetaIntakeContactValue = new Label();
        lblMetaIntakeAppealedTitle = new Label();
        lblMetaIntakeAppealedValue = new Label();
        lblMetaIntakeImplicatedTitle = new Label();
        lblMetaIntakeImplicatedValue = new Label();
        lblMetaIntakeAssessmentTitle = new Label();
        lblMetaIntakeAssessmentValue = new Label();
        lblIntakeReportTitle = new Label();
        txtIntakeReport = new TextBox();
        lblIntakeVerificationTitle = new Label();
        txtIntakeVerification = new TextBox();
        pnlIntakeEvidenceRow = new Panel();
        pnlIntakeEvidenceRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblIntakeEvidenceInfo = new Label();
        flpIntakeEvidenceButtons = new FlowLayoutPanel();
        flpIntakeEvidenceButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnOpenIntakePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadIntakePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlSourceDetailsCard = new Panel();
        pnlSourceDetailsCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSourceDetailsTitle = new Label();
        tblSourceMeta = new TableLayoutPanel();
        tblSourceMeta.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaSourceStatusTitle = new Label();
        lblMetaSourceStatusValue = new Label();
        lblMetaSourceRevisionTitle = new Label();
        lblMetaSourceRevisionValue = new Label();
        lblAuthorsTitle = new Label();
        dgvAuthors = new DataGridView();
        dgvAuthors.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colAuthorName = new DataGridViewTextBoxColumn();
        colAuthorEmail = new DataGridViewTextBoxColumn();
        lblTasksTitle = new Label();
        dgvTasks = new DataGridView();
        dgvTasks.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colTaskId = new DataGridViewTextBoxColumn();
        colTaskReviewer = new DataGridViewTextBoxColumn();
        colTaskState = new DataGridViewTextBoxColumn();
        colTaskHasReview = new DataGridViewTextBoxColumn();
        lblDecisionsTitle = new Label();
        cboSourceDecisions = new ComboBox();

        // Tab 2: Verification & Resolution
        pnlResolutionScroll = new Panel();
        pnlResolutionScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlAuthorityCard = new Panel();
        pnlAuthorityCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorityTitle = new Label();
        cboAuthorities = new ComboBox();
        lblAuthorityStatus = new Label();

        pnlProcessBasisCard = new Panel();
        pnlProcessBasisCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblProcessBasisCardTitle = new Label();
        lblProcessBasisTitle = new Label();
        txtProcessBasis = new TextBox();
        pnlProcessBasisFooter = new Panel();
        pnlProcessBasisFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblProcessBasisCounter = new Label();
        lblResponseStateTitle = new Label();
        cboResponseState = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboResponseState.Name = "cboResponseState";
        cboResponseState.AccessibleName = "Tình trạng giải trình";
        lblResponseNoteTitle = new Label();
        txtResponseNote = new TextBox();
        pnlResponseNoteFooter = new Panel();
        pnlResponseNoteFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblResponseNoteCounter = new Label();

        pnlFindingsCard = new Panel();
        pnlFindingsCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFindingsCardTitle = new Label();
        lblFindingTitle = new Label();
        cboFinding = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboFinding.Name = "cboFinding";
        cboFinding.AccessibleName = "Kết luận xác minh";
        lblFindingsTitle = new Label();
        txtFindings = new TextBox();
        pnlFindingsFooter = new Panel();
        pnlFindingsFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFindingsCounter = new Label();
        lblProposedOutcomeTitle = new Label();
        cboProposedOutcome = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboProposedOutcome.Name = "cboProposedOutcome";
        cboProposedOutcome.AccessibleName = "Đề xuất xử lý";
        lblReconsiderDecisionTitle = new Label();
        cboReconsiderDecision = new ComboBox();

        pnlEvidenceCard = new Panel();
        pnlEvidenceCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblEvidenceCardTitle = new Label();
        pnlServerEvidenceRow = new Panel();
        pnlServerEvidenceRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblServerEvidenceInfo = new Label();
        flpEvidenceButtons = new FlowLayoutPanel();
        flpEvidenceButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        pnlLocalEvidenceSection = new Panel();
        pnlLocalEvidenceSection.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblLocalEvidenceTitle = new Label();
        flpLocalEvidenceButtons = new FlowLayoutPanel();
        flpLocalEvidenceButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnBrowseLocalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearLocalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblLocalPdfStatus = new Label();

        pnlActionCard = new Panel();
        pnlActionCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblActionCardTitle = new Label();
        flpActionRadios = new FlowLayoutPanel();
        flpActionRadios.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radSave = new RadioButton();
        radSubmit = new RadioButton();
        radReturn = new RadioButton();
        radDecide = new RadioButton();

        pnlDecisionSection = new Panel();
        pnlDecisionSection.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblDecisionOutcomeTitle = new Label();
        cboDecisionOutcome = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboDecisionOutcome.Name = "cboDecisionOutcome";
        cboDecisionOutcome.AccessibleName = "Quyết định giải quyết";
        lblOutcomeConsequenceText = new Label();
        lblAuthorMessageTitle = new Label();
        txtAuthorMessage = new TextBox();
        pnlAuthorMessageFooter = new Panel();
        pnlAuthorMessageFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorMessageCounter = new Label();

        pnlNotesSection = new Panel();
        pnlNotesSection.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoteTitle = new Label();
        txtSaveNote = new TextBox();
        txtSubmitNote = new TextBox();
        txtReturnNote = new TextBox();
        txtDecideNote = new TextBox();
        pnlNoteFooter = new Panel();
        pnlNoteFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoteCounter = new Label();

        chkAcknowledged = new CheckBox();

        // Tab 3: History & Audits
        pnlHistorySplit = new SplitContainer();
        pnlHistorySplit.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlActionsListCard = new Panel();
        pnlActionsListCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblActionsHeader = new Label();
        dgvActions = new DataGridView();
        dgvActions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colActAt = new DataGridViewTextBoxColumn();
        colActName = new DataGridViewTextBoxColumn();
        colActActor = new DataGridViewTextBoxColumn();
        colActRole = new DataGridViewTextBoxColumn();
        colActOutcome = new DataGridViewTextBoxColumn();
        colActNote = new DataGridViewTextBoxColumn();

        pnlHistoryDetailCard = new Panel();
        pnlHistoryDetailCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlHistDetailScroll = new Panel();
        pnlHistDetailScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistDetailTitle = new Label();
        lblHistMetaInfo = new Label();
        lblHistProcessBasisTitle = new Label();
        txtHistProcessBasis = new TextBox();
        lblHistResponseTitle = new Label();
        txtHistResponseNote = new TextBox();
        lblHistFindingsTitle = new Label();
        txtHistFindings = new TextBox();
        lblHistOutcomeInfo = new Label();
        lblHistAuthorMsgTitle = new Label();
        txtHistAuthorMessage = new TextBox();
        pnlHistEvidenceRow = new Panel();
        pnlHistEvidenceRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistEvidenceInfo = new Label();
        flpHistEvidenceButtons = new FlowLayoutPanel();
        flpHistEvidenceButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnOpenFileHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadHistoryFile = new QL_TapChi_WinForms.UI.Components.ActionButton();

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

        tabIntakeBasis.SuspendLayout();
        pnlIntakeScroll.SuspendLayout();
        pnlIntakeDetailsCard.SuspendLayout();
        tblIntakeInfo.SuspendLayout();
        pnlIntakeEvidenceRow.SuspendLayout();
        flpIntakeEvidenceButtons.SuspendLayout();
        pnlSourceDetailsCard.SuspendLayout();
        tblSourceMeta.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();

        tabResolution.SuspendLayout();
        pnlResolutionScroll.SuspendLayout();
        pnlAuthorityCard.SuspendLayout();
        pnlProcessBasisCard.SuspendLayout();
        pnlProcessBasisFooter.SuspendLayout();
        pnlResponseNoteFooter.SuspendLayout();
        pnlFindingsCard.SuspendLayout();
        pnlFindingsFooter.SuspendLayout();
        pnlEvidenceCard.SuspendLayout();
        pnlServerEvidenceRow.SuspendLayout();
        flpEvidenceButtons.SuspendLayout();
        pnlLocalEvidenceSection.SuspendLayout();
        flpLocalEvidenceButtons.SuspendLayout();
        pnlActionCard.SuspendLayout();
        flpActionRadios.SuspendLayout();
        pnlDecisionSection.SuspendLayout();
        pnlAuthorMessageFooter.SuspendLayout();
        pnlNotesSection.SuspendLayout();
        pnlNoteFooter.SuspendLayout();

        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        pnlActionsListCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        pnlHistDetailScroll.SuspendLayout();
        pnlHistEvidenceRow.SuspendLayout();
        flpHistEvidenceButtons.SuspendLayout();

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
        pnlHeader.Controls.Add(flpHeaderButtons);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(lblArticleCodeAndStatus);

        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnClose);

        btnReload.AutoSize = true;
        btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnReload.BackColor = Color.FromArgb(241, 245, 249);
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.FlatAppearance.BorderSize = 0;
        btnReload.Padding = new Padding(12, 6, 12, 6);
        btnReload.Margin = new Padding(0, 0, 8, 0);
        btnReload.Text = "Tải lại";
        btnReload.UseMnemonic = false;

        btnClose.AutoSize = true;
        btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnClose.BackColor = Color.FromArgb(241, 245, 249);
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Padding = new Padding(12, 6, 12, 6);
        btnClose.Margin = new Padding(0);
        btnClose.Text = "Đóng";
        btnClose.UseMnemonic = false;

        lblArticleCodeAndStatus.Dock = DockStyle.Top;
        lblArticleCodeAndStatus.AutoSize = true;
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblArticleCodeAndStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblArticleCodeAndStatus.Padding = new Padding(0, 0, 0, 2);
        lblArticleCodeAndStatus.Text = "Mã bài: —";
        lblArticleCodeAndStatus.UseMnemonic = false;

        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 0, 0, 6);
        lblArticleTitle.Text = "Hồ sơ Xác minh & Quyết định Giải quyết Độc lập";
        lblArticleTitle.UseMnemonic = false;

        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderBadges.Controls.Add(lblStageBadge);
        flpHeaderBadges.Controls.Add(lblRoleBadge);
        flpHeaderBadges.Controls.Add(lblWithdrawalBadge);

        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Margin = new Padding(0, 0, 8, 0);
        lblStageBadge.Text = "—";
        lblStageBadge.UseMnemonic = false;

        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleBadge.Padding = new Padding(8, 4, 8, 4);
        lblRoleBadge.Margin = new Padding(0, 0, 8, 0);
        lblRoleBadge.Text = "—";
        lblRoleBadge.UseMnemonic = false;

        lblWithdrawalBadge.AutoSize = true;
        lblWithdrawalBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblWithdrawalBadge.BackColor = System.Drawing.Color.Transparent;
        lblWithdrawalBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblWithdrawalBadge.Padding = new Padding(8, 4, 8, 4);
        lblWithdrawalBadge.Margin = new Padding(0);
        lblWithdrawalBadge.Text = "CÓ YÊU CẦU RÚT BÀI ĐANG CHỜ";
        lblWithdrawalBadge.Visible = false;
        lblWithdrawalBadge.UseMnemonic = false;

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

        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.BackColor = Color.White;
        pnlRecoveryBanner.Padding = new Padding(24, 8, 24, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryMessage);

        lblRecoveryMessage.Dock = DockStyle.Left;
        lblRecoveryMessage.AutoSize = true;
        lblRecoveryMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblRecoveryMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryMessage.Padding = new Padding(0, 4, 0, 0);
        lblRecoveryMessage.Text = "Cần kiểm tra lại kết quả thao tác...";
        lblRecoveryMessage.UseMnemonic = false;

        btnRetry.Dock = DockStyle.Right;
        btnRetry.AutoSize = true;
        btnRetry.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.Padding = new Padding(12, 4, 12, 4);
        btnRetry.Text = "Thử lại";
        btnRetry.UseMnemonic = false;

        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.BackColor = Color.White;
        pnlOutcomeBanner.Padding = new Padding(24, 8, 24, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Text = "Thông báo kết quả...";
        lblOutcomeMessage.UseMnemonic = false;

        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.BackColor = Color.White;
        pnlErrorBanner.Padding = new Padding(24, 8, 24, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblErrorMessage.ForeColor = Color.FromArgb(185, 28, 28);
        lblErrorMessage.Text = "Thông báo lỗi...";
        lblErrorMessage.UseMnemonic = false;

        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.BackColor = Color.White;
        pnlNoticeBanner.Padding = new Padding(24, 8, 24, 8);
        pnlNoticeBanner.Visible = false;
        pnlNoticeBanner.Controls.Add(lblNoticeMessage);

        lblNoticeMessage.Dock = DockStyle.Top;
        lblNoticeMessage.AutoSize = true;
        lblNoticeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblNoticeMessage.Text = "Ghi chú quy trình...";
        lblNoticeMessage.UseMnemonic = false;

        // ==========================================
        // pnlContent & tabControl
        // ==========================================
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(tabControl);

        tabControl.Dock = DockStyle.Fill;
        tabControl.Controls.Add(tabIntakeBasis);
        tabControl.Controls.Add(tabResolution);

        // ==========================================
        // TAB 1: Intake & Source Basis
        // ==========================================
        tabIntakeBasis.Controls.Add(pnlIntakeScroll);
        pnlIntakeScroll.Dock = DockStyle.Fill;
        pnlIntakeScroll.AutoScroll = true;
        pnlIntakeScroll.Padding = new Padding(12);
        pnlIntakeScroll.Controls.Add(pnlSourceDetailsCard);
        pnlIntakeScroll.Controls.Add(pnlIntakeDetailsCard);

        // Card 1: Intake Details Card
        pnlIntakeDetailsCard.Dock = DockStyle.Top;
        pnlIntakeDetailsCard.AutoSize = true;
        pnlIntakeDetailsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlIntakeDetailsCard.BackColor = Color.White;
        pnlIntakeDetailsCard.Padding = new Padding(16, 12, 16, 12);
        pnlIntakeDetailsCard.Margin = new Padding(0, 0, 0, 12);
        pnlIntakeDetailsCard.Controls.Add(pnlIntakeEvidenceRow);
        pnlIntakeDetailsCard.Controls.Add(txtIntakeVerification);
        pnlIntakeDetailsCard.Controls.Add(lblIntakeVerificationTitle);
        pnlIntakeDetailsCard.Controls.Add(txtIntakeReport);
        pnlIntakeDetailsCard.Controls.Add(lblIntakeReportTitle);
        pnlIntakeDetailsCard.Controls.Add(tblIntakeInfo);
        pnlIntakeDetailsCard.Controls.Add(lblIntakeDetailsTitle);

        lblIntakeDetailsTitle.Dock = DockStyle.Top;
        lblIntakeDetailsTitle.AutoSize = true;
        lblIntakeDetailsTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblIntakeDetailsTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblIntakeDetailsTitle.Padding = new Padding(0, 0, 0, 8);
        lblIntakeDetailsTitle.Text = "1. Hồ sơ tiếp nhận phản ánh:";
        lblIntakeDetailsTitle.UseMnemonic = false;

        tblIntakeInfo.Dock = DockStyle.Top;
        tblIntakeInfo.AutoSize = true;
        tblIntakeInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblIntakeInfo.ColumnCount = 2;
        tblIntakeInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblIntakeInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblIntakeInfo.Controls.Add(lblMetaIntakeTypeTitle, 0, 0);
        tblIntakeInfo.Controls.Add(lblMetaIntakeTypeValue, 1, 0);
        tblIntakeInfo.Controls.Add(lblMetaIntakeReporterTitle, 0, 1);
        tblIntakeInfo.Controls.Add(lblMetaIntakeReporterValue, 1, 1);
        tblIntakeInfo.Controls.Add(lblMetaIntakeContactTitle, 0, 2);
        tblIntakeInfo.Controls.Add(lblMetaIntakeContactValue, 1, 2);
        tblIntakeInfo.Controls.Add(lblMetaIntakeAppealedTitle, 0, 3);
        tblIntakeInfo.Controls.Add(lblMetaIntakeAppealedValue, 1, 3);
        tblIntakeInfo.Controls.Add(lblMetaIntakeImplicatedTitle, 0, 4);
        tblIntakeInfo.Controls.Add(lblMetaIntakeImplicatedValue, 1, 4);
        tblIntakeInfo.Controls.Add(lblMetaIntakeAssessmentTitle, 0, 5);
        tblIntakeInfo.Controls.Add(lblMetaIntakeAssessmentValue, 1, 5);

        lblMetaIntakeTypeTitle.Dock = DockStyle.Top;
        lblMetaIntakeTypeTitle.AutoSize = true;
        lblMetaIntakeTypeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIntakeTypeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIntakeTypeTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIntakeTypeTitle.Text = "Loại phản ánh:";
        lblMetaIntakeTypeTitle.UseMnemonic = false;
        lblMetaIntakeTypeValue.Dock = DockStyle.Top;
        lblMetaIntakeTypeValue.AutoSize = true;
        lblMetaIntakeTypeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeTypeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIntakeTypeValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIntakeTypeValue.Text = "—";
        lblMetaIntakeTypeValue.UseMnemonic = false;

        lblMetaIntakeReporterTitle.Dock = DockStyle.Top;
        lblMetaIntakeReporterTitle.AutoSize = true;
        lblMetaIntakeReporterTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIntakeReporterTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIntakeReporterTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIntakeReporterTitle.Text = "Nguồn / Người báo:";
        lblMetaIntakeReporterTitle.UseMnemonic = false;
        lblMetaIntakeReporterValue.Dock = DockStyle.Top;
        lblMetaIntakeReporterValue.AutoSize = true;
        lblMetaIntakeReporterValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeReporterValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIntakeReporterValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIntakeReporterValue.Text = "—";
        lblMetaIntakeReporterValue.UseMnemonic = false;

        lblMetaIntakeContactTitle.Dock = DockStyle.Top;
        lblMetaIntakeContactTitle.AutoSize = true;
        lblMetaIntakeContactTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIntakeContactTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIntakeContactTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIntakeContactTitle.Text = "Thông tin liên hệ:";
        lblMetaIntakeContactTitle.UseMnemonic = false;
        lblMetaIntakeContactValue.Dock = DockStyle.Top;
        lblMetaIntakeContactValue.AutoSize = true;
        lblMetaIntakeContactValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeContactValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIntakeContactValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIntakeContactValue.Text = "—";
        lblMetaIntakeContactValue.UseMnemonic = false;

        lblMetaIntakeAppealedTitle.Dock = DockStyle.Top;
        lblMetaIntakeAppealedTitle.AutoSize = true;
        lblMetaIntakeAppealedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIntakeAppealedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIntakeAppealedTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIntakeAppealedTitle.Text = "Quyết định bị khiếu nại:";
        lblMetaIntakeAppealedTitle.UseMnemonic = false;
        lblMetaIntakeAppealedValue.Dock = DockStyle.Top;
        lblMetaIntakeAppealedValue.AutoSize = true;
        lblMetaIntakeAppealedValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeAppealedValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIntakeAppealedValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIntakeAppealedValue.Text = "—";
        lblMetaIntakeAppealedValue.UseMnemonic = false;

        lblMetaIntakeImplicatedTitle.Dock = DockStyle.Top;
        lblMetaIntakeImplicatedTitle.AutoSize = true;
        lblMetaIntakeImplicatedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIntakeImplicatedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIntakeImplicatedTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIntakeImplicatedTitle.Text = "Cá nhân liên quan:";
        lblMetaIntakeImplicatedTitle.UseMnemonic = false;
        lblMetaIntakeImplicatedValue.Dock = DockStyle.Top;
        lblMetaIntakeImplicatedValue.AutoSize = true;
        lblMetaIntakeImplicatedValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeImplicatedValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIntakeImplicatedValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIntakeImplicatedValue.Text = "—";
        lblMetaIntakeImplicatedValue.UseMnemonic = false;

        lblMetaIntakeAssessmentTitle.Dock = DockStyle.Top;
        lblMetaIntakeAssessmentTitle.AutoSize = true;
        lblMetaIntakeAssessmentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIntakeAssessmentTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIntakeAssessmentTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIntakeAssessmentTitle.Text = "Kết quả thẩm tra ban đầu:";
        lblMetaIntakeAssessmentTitle.UseMnemonic = false;
        lblMetaIntakeAssessmentValue.Dock = DockStyle.Top;
        lblMetaIntakeAssessmentValue.AutoSize = true;
        lblMetaIntakeAssessmentValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIntakeAssessmentValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIntakeAssessmentValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIntakeAssessmentValue.Text = "—";
        lblMetaIntakeAssessmentValue.UseMnemonic = false;

        lblIntakeReportTitle.Dock = DockStyle.Top;
        lblIntakeReportTitle.AutoSize = true;
        lblIntakeReportTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblIntakeReportTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblIntakeReportTitle.Padding = new Padding(0, 6, 0, 2);
        lblIntakeReportTitle.Text = "Nội dung phản ánh tiếp nhận:";
        lblIntakeReportTitle.UseMnemonic = false;

        txtIntakeReport.Dock = DockStyle.Top;
        txtIntakeReport.Multiline = true;
        txtIntakeReport.ReadOnly = true;
        txtIntakeReport.BackColor = Color.FromArgb(248, 250, 252);
        txtIntakeReport.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtIntakeReport.Height = 52;
        txtIntakeReport.ScrollBars = ScrollBars.Vertical;

        lblIntakeVerificationTitle.Dock = DockStyle.Top;
        lblIntakeVerificationTitle.AutoSize = true;
        lblIntakeVerificationTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblIntakeVerificationTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblIntakeVerificationTitle.Padding = new Padding(0, 6, 0, 2);
        lblIntakeVerificationTitle.Text = "Ghi nhận thẩm tra ban đầu Biên tập viên:";
        lblIntakeVerificationTitle.UseMnemonic = false;

        txtIntakeVerification.Dock = DockStyle.Top;
        txtIntakeVerification.Multiline = true;
        txtIntakeVerification.ReadOnly = true;
        txtIntakeVerification.BackColor = Color.FromArgb(248, 250, 252);
        txtIntakeVerification.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtIntakeVerification.Height = 52;
        txtIntakeVerification.ScrollBars = ScrollBars.Vertical;

        pnlIntakeEvidenceRow.Dock = DockStyle.Top;
        pnlIntakeEvidenceRow.MinimumSize = new Size(0, 42);
        pnlIntakeEvidenceRow.AutoSize = true;
        pnlIntakeEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlIntakeEvidenceRow.Padding = new Padding(0, 8, 0, 4);
        pnlIntakeEvidenceRow.Controls.Add(flpIntakeEvidenceButtons);
        pnlIntakeEvidenceRow.Controls.Add(lblIntakeEvidenceInfo);

        flpIntakeEvidenceButtons.Dock = DockStyle.Right;
        flpIntakeEvidenceButtons.AutoSize = true;
        flpIntakeEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpIntakeEvidenceButtons.FlowDirection = FlowDirection.LeftToRight;
        flpIntakeEvidenceButtons.WrapContents = false;
        flpIntakeEvidenceButtons.Controls.Add(btnOpenIntakePdf);
        flpIntakeEvidenceButtons.Controls.Add(btnDownloadIntakePdf);

        btnOpenIntakePdf.AutoSize = true;
        btnOpenIntakePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenIntakePdf.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenIntakePdf.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenIntakePdf.FlatStyle = FlatStyle.Flat;
        btnOpenIntakePdf.FlatAppearance.BorderSize = 0;
        btnOpenIntakePdf.Padding = new Padding(10, 4, 10, 4);
        btnOpenIntakePdf.Margin = new Padding(0, 0, 6, 0);
        btnOpenIntakePdf.Text = "Mở tài liệu tiếp nhận";
        btnOpenIntakePdf.UseMnemonic = false;

        btnDownloadIntakePdf.AutoSize = true;
        btnDownloadIntakePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadIntakePdf.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadIntakePdf.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadIntakePdf.FlatStyle = FlatStyle.Flat;
        btnDownloadIntakePdf.FlatAppearance.BorderSize = 0;
        btnDownloadIntakePdf.Padding = new Padding(10, 4, 10, 4);
        btnDownloadIntakePdf.Margin = new Padding(0);
        btnDownloadIntakePdf.Text = "Tải tài liệu tiếp nhận";
        btnDownloadIntakePdf.UseMnemonic = false;

        lblIntakeEvidenceInfo.Dock = DockStyle.Fill;
        lblIntakeEvidenceInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblIntakeEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblIntakeEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblIntakeEvidenceInfo.Text = "Tài liệu tiếp nhận: —";
        lblIntakeEvidenceInfo.UseMnemonic = false;

        // Card 2: Source Details Card
        pnlSourceDetailsCard.Dock = DockStyle.Top;
        pnlSourceDetailsCard.AutoSize = true;
        pnlSourceDetailsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSourceDetailsCard.BackColor = Color.White;
        pnlSourceDetailsCard.Padding = new Padding(16, 12, 16, 12);
        pnlSourceDetailsCard.Margin = new Padding(0, 0, 0, 12);
        pnlSourceDetailsCard.Controls.Add(cboSourceDecisions);
        pnlSourceDetailsCard.Controls.Add(lblDecisionsTitle);
        pnlSourceDetailsCard.Controls.Add(dgvTasks);
        pnlSourceDetailsCard.Controls.Add(lblTasksTitle);
        pnlSourceDetailsCard.Controls.Add(dgvAuthors);
        pnlSourceDetailsCard.Controls.Add(lblAuthorsTitle);
        pnlSourceDetailsCard.Controls.Add(tblSourceMeta);
        pnlSourceDetailsCard.Controls.Add(lblSourceDetailsTitle);

        lblSourceDetailsTitle.Dock = DockStyle.Top;
        lblSourceDetailsTitle.AutoSize = true;
        lblSourceDetailsTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblSourceDetailsTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblSourceDetailsTitle.Padding = new Padding(0, 0, 0, 8);
        lblSourceDetailsTitle.Text = "2. Thông tin bài và các quyết định hiện tại:";
        lblSourceDetailsTitle.UseMnemonic = false;

        tblSourceMeta.Dock = DockStyle.Top;
        tblSourceMeta.AutoSize = true;
        tblSourceMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblSourceMeta.ColumnCount = 2;
        tblSourceMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblSourceMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSourceMeta.Controls.Add(lblMetaSourceStatusTitle, 0, 0);
        tblSourceMeta.Controls.Add(lblMetaSourceStatusValue, 1, 0);
        tblSourceMeta.Controls.Add(lblMetaSourceRevisionTitle, 0, 1);
        tblSourceMeta.Controls.Add(lblMetaSourceRevisionValue, 1, 1);

        lblMetaSourceStatusTitle.Dock = DockStyle.Top;
        lblMetaSourceStatusTitle.AutoSize = true;
        lblMetaSourceStatusTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaSourceStatusTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaSourceStatusTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaSourceStatusTitle.Text = "Trạng thái bài hiện tại:";
        lblMetaSourceStatusTitle.UseMnemonic = false;
        lblMetaSourceStatusValue.Dock = DockStyle.Top;
        lblMetaSourceStatusValue.AutoSize = true;
        lblMetaSourceStatusValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaSourceStatusValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaSourceStatusValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaSourceStatusValue.Text = "—";
        lblMetaSourceStatusValue.UseMnemonic = false;

        lblMetaSourceRevisionTitle.Dock = DockStyle.Top;
        lblMetaSourceRevisionTitle.AutoSize = true;
        lblMetaSourceRevisionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaSourceRevisionTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaSourceRevisionTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaSourceRevisionTitle.Text = "Phiên bản bài được đối chiếu:";
        lblMetaSourceRevisionTitle.UseMnemonic = false;
        lblMetaSourceRevisionValue.Dock = DockStyle.Top;
        lblMetaSourceRevisionValue.AutoSize = true;
        lblMetaSourceRevisionValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaSourceRevisionValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaSourceRevisionValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaSourceRevisionValue.Text = "—";
        lblMetaSourceRevisionValue.UseMnemonic = false;

        lblAuthorsTitle.Dock = DockStyle.Top;
        lblAuthorsTitle.AutoSize = true;
        lblAuthorsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuthorsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAuthorsTitle.Padding = new Padding(0, 8, 0, 4);
        lblAuthorsTitle.Text = "Danh sách tác giả bài báo:";
        lblAuthorsTitle.UseMnemonic = false;

        dgvAuthors.Dock = DockStyle.Top;
        dgvAuthors.Height = 86;
        dgvAuthors.BackgroundColor = Color.White;
        dgvAuthors.BorderStyle = BorderStyle.FixedSingle;
        dgvAuthors.AllowUserToAddRows = false;
        dgvAuthors.AllowUserToDeleteRows = false;
        dgvAuthors.ReadOnly = true;
        dgvAuthors.RowHeadersVisible = false;
        dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuthors.Columns.AddRange(colAuthorName, colAuthorEmail);

        colAuthorName.HeaderText = "Họ và tên";
        colAuthorName.Name = "colAuthorName";
        colAuthorName.FillWeight = 50F;
        colAuthorName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colAuthorEmail.HeaderText = "Email";
        colAuthorEmail.Name = "colAuthorEmail";
        colAuthorEmail.FillWeight = 50F;
        colAuthorEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        lblTasksTitle.Dock = DockStyle.Top;
        lblTasksTitle.AutoSize = true;
        lblTasksTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTasksTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblTasksTitle.Padding = new Padding(0, 8, 0, 4);
        lblTasksTitle.Text = "Danh sách phân công phản biện & tiến trình:";
        lblTasksTitle.UseMnemonic = false;

        dgvTasks.Dock = DockStyle.Top;
        dgvTasks.Height = 86;
        dgvTasks.BackgroundColor = Color.White;
        dgvTasks.BorderStyle = BorderStyle.FixedSingle;
        dgvTasks.AllowUserToAddRows = false;
        dgvTasks.AllowUserToDeleteRows = false;
        dgvTasks.ReadOnly = true;
        dgvTasks.RowHeadersVisible = false;
        dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTasks.Columns.AddRange(colTaskId, colTaskReviewer, colTaskState, colTaskHasReview);

        colTaskId.HeaderText = "Mã";
        colTaskId.Name = "colTaskId";
        colTaskId.FillWeight = 15F;

        colTaskReviewer.HeaderText = "Chuyên gia phản biện";
        colTaskReviewer.Name = "colTaskReviewer";
        colTaskReviewer.FillWeight = 45F;
        colTaskReviewer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colTaskState.HeaderText = "Trạng thái";
        colTaskState.Name = "colTaskState";
        colTaskState.FillWeight = 25F;

        colTaskHasReview.HeaderText = "Đã có phiếu";
        colTaskHasReview.Name = "colTaskHasReview";
        colTaskHasReview.FillWeight = 15F;

        lblDecisionsTitle.Dock = DockStyle.Top;
        lblDecisionsTitle.AutoSize = true;
        lblDecisionsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDecisionsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblDecisionsTitle.Padding = new Padding(0, 8, 0, 4);
        lblDecisionsTitle.Text = "Các quyết định đã ban hành:";
        lblDecisionsTitle.UseMnemonic = false;

        cboSourceDecisions.Dock = DockStyle.Top;
        cboSourceDecisions.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSourceDecisions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboSourceDecisions.Height = 28;

        // ==========================================
        // TAB 2: Verification & Resolution
        // ==========================================
        tabResolution.Controls.Add(pnlResolutionScroll);
        pnlResolutionScroll.Dock = DockStyle.Fill;
        pnlResolutionScroll.AutoScroll = true;
        pnlResolutionScroll.Padding = new Padding(12);
        pnlResolutionScroll.Controls.Add(pnlActionCard);
        pnlResolutionScroll.Controls.Add(pnlEvidenceCard);
        pnlResolutionScroll.Controls.Add(pnlFindingsCard);
        pnlResolutionScroll.Controls.Add(pnlProcessBasisCard);
        pnlResolutionScroll.Controls.Add(pnlAuthorityCard);

        // Card 1: Authority Assignment
        pnlAuthorityCard.Dock = DockStyle.Top;
        pnlAuthorityCard.AutoSize = true;
        pnlAuthorityCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorityCard.BackColor = Color.White;
        pnlAuthorityCard.Padding = new Padding(16, 12, 16, 12);
        pnlAuthorityCard.Margin = new Padding(0, 0, 0, 12);
        pnlAuthorityCard.Controls.Add(lblAuthorityStatus);
        pnlAuthorityCard.Controls.Add(cboAuthorities);
        pnlAuthorityCard.Controls.Add(lblAuthorityTitle);

        lblAuthorityTitle.Dock = DockStyle.Top;
        lblAuthorityTitle.AutoSize = true;
        lblAuthorityTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAuthorityTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorityTitle.Padding = new Padding(0, 0, 0, 6);
        lblAuthorityTitle.Text = "Chỉ định Tổng biên tập độc lập thẩm định giải quyết:";
        lblAuthorityTitle.UseMnemonic = false;

        cboAuthorities.Dock = DockStyle.Top;
        cboAuthorities.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAuthorities.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboAuthorities.Height = 28;

        lblAuthorityStatus.Dock = DockStyle.Top;
        lblAuthorityStatus.AutoSize = true;
        lblAuthorityStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuthorityStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblAuthorityStatus.Padding = new Padding(0, 4, 0, 0);
        lblAuthorityStatus.Text = "—";
        lblAuthorityStatus.UseMnemonic = false;

        // Card 2: Process Basis & Response
        pnlProcessBasisCard.Dock = DockStyle.Top;
        pnlProcessBasisCard.AutoSize = true;
        pnlProcessBasisCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProcessBasisCard.BackColor = Color.White;
        pnlProcessBasisCard.Padding = new Padding(16, 12, 16, 12);
        pnlProcessBasisCard.Margin = new Padding(0, 0, 0, 12);
        pnlProcessBasisCard.Controls.Add(pnlResponseNoteFooter);
        pnlProcessBasisCard.Controls.Add(txtResponseNote);
        pnlProcessBasisCard.Controls.Add(lblResponseNoteTitle);
        pnlProcessBasisCard.Controls.Add(cboResponseState);
        pnlProcessBasisCard.Controls.Add(lblResponseStateTitle);
        pnlProcessBasisCard.Controls.Add(pnlProcessBasisFooter);
        pnlProcessBasisCard.Controls.Add(txtProcessBasis);
        pnlProcessBasisCard.Controls.Add(lblProcessBasisTitle);
        pnlProcessBasisCard.Controls.Add(lblProcessBasisCardTitle);

        lblProcessBasisCardTitle.Dock = DockStyle.Top;
        lblProcessBasisCardTitle.AutoSize = true;
        lblProcessBasisCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblProcessBasisCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblProcessBasisCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblProcessBasisCardTitle.Text = "Căn cứ xử lý và tình trạng giải trình:";
        lblProcessBasisCardTitle.UseMnemonic = false;

        lblProcessBasisTitle.Dock = DockStyle.Top;
        lblProcessBasisTitle.AutoSize = true;
        lblProcessBasisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblProcessBasisTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProcessBasisTitle.Padding = new Padding(0, 4, 0, 4);
        lblProcessBasisTitle.Text = "Căn cứ xử lý và phân công người duyệt:";
        lblProcessBasisTitle.UseMnemonic = false;

        txtProcessBasis.Dock = DockStyle.Top;
        txtProcessBasis.Multiline = true;
        txtProcessBasis.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtProcessBasis.Height = 56;
        txtProcessBasis.ScrollBars = ScrollBars.Vertical;

        pnlProcessBasisFooter.Dock = DockStyle.Top;
        pnlProcessBasisFooter.AutoSize = true;
        pnlProcessBasisFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProcessBasisFooter.Controls.Add(lblProcessBasisCounter);

        lblProcessBasisCounter.Dock = DockStyle.Right;
        lblProcessBasisCounter.AutoSize = true;
        lblProcessBasisCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblProcessBasisCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblProcessBasisCounter.Padding = new Padding(0, 2, 0, 4);
        lblProcessBasisCounter.Text = "0 / 4000 ký tự";
        lblProcessBasisCounter.Visible = false;
        lblProcessBasisCounter.UseMnemonic = false;

        lblResponseStateTitle.Dock = DockStyle.Top;
        lblResponseStateTitle.AutoSize = true;
        lblResponseStateTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseStateTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblResponseStateTitle.Padding = new Padding(0, 6, 0, 4);
        lblResponseStateTitle.Text = "Tình trạng giải trình của tác giả / người liên quan:";
        lblResponseStateTitle.UseMnemonic = false;

        cboResponseState.Dock = DockStyle.Top;
        cboResponseState.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboResponseState.Height = 28;

        lblResponseNoteTitle.Dock = DockStyle.Top;
        lblResponseNoteTitle.AutoSize = true;
        lblResponseNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblResponseNoteTitle.Padding = new Padding(0, 6, 0, 4);
        lblResponseNoteTitle.Text = "Ý kiến giải trình và đối chiếu quy định:";
        lblResponseNoteTitle.UseMnemonic = false;

        txtResponseNote.Dock = DockStyle.Top;
        txtResponseNote.Multiline = true;
        txtResponseNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtResponseNote.Height = 56;
        txtResponseNote.ScrollBars = ScrollBars.Vertical;

        pnlResponseNoteFooter.Dock = DockStyle.Top;
        pnlResponseNoteFooter.AutoSize = true;
        pnlResponseNoteFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlResponseNoteFooter.Controls.Add(lblResponseNoteCounter);

        lblResponseNoteCounter.Dock = DockStyle.Right;
        lblResponseNoteCounter.AutoSize = true;
        lblResponseNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblResponseNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblResponseNoteCounter.Padding = new Padding(0, 2, 0, 4);
        lblResponseNoteCounter.Text = "0 / 4000 ký tự";
        lblResponseNoteCounter.Visible = false;
        lblResponseNoteCounter.UseMnemonic = false;

        // Card 3: Findings & Proposed Outcome
        pnlFindingsCard.Dock = DockStyle.Top;
        pnlFindingsCard.AutoSize = true;
        pnlFindingsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFindingsCard.BackColor = Color.White;
        pnlFindingsCard.Padding = new Padding(16, 12, 16, 12);
        pnlFindingsCard.Margin = new Padding(0, 0, 0, 12);
        pnlFindingsCard.Controls.Add(cboReconsiderDecision);
        pnlFindingsCard.Controls.Add(lblReconsiderDecisionTitle);
        pnlFindingsCard.Controls.Add(cboProposedOutcome);
        pnlFindingsCard.Controls.Add(lblProposedOutcomeTitle);
        pnlFindingsCard.Controls.Add(pnlFindingsFooter);
        pnlFindingsCard.Controls.Add(txtFindings);
        pnlFindingsCard.Controls.Add(lblFindingsTitle);
        pnlFindingsCard.Controls.Add(cboFinding);
        pnlFindingsCard.Controls.Add(lblFindingTitle);
        pnlFindingsCard.Controls.Add(lblFindingsCardTitle);

        lblFindingsCardTitle.Dock = DockStyle.Top;
        lblFindingsCardTitle.AutoSize = true;
        lblFindingsCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblFindingsCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFindingsCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblFindingsCardTitle.Text = "Kết quả xác minh & Đề xuất giải quyết:";
        lblFindingsCardTitle.UseMnemonic = false;

        lblFindingTitle.Dock = DockStyle.Top;
        lblFindingTitle.AutoSize = true;
        lblFindingTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFindingTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblFindingTitle.Padding = new Padding(0, 4, 0, 4);
        lblFindingTitle.Text = "Kết luận xác minh:";
        lblFindingTitle.UseMnemonic = false;

        cboFinding.Dock = DockStyle.Top;
        cboFinding.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboFinding.Height = 28;

        lblFindingsTitle.Dock = DockStyle.Top;
        lblFindingsTitle.AutoSize = true;
        lblFindingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFindingsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblFindingsTitle.Padding = new Padding(0, 6, 0, 4);
        lblFindingsTitle.Text = "Chi tiết căn cứ & kết quả xác minh:";
        lblFindingsTitle.UseMnemonic = false;

        txtFindings.Dock = DockStyle.Top;
        txtFindings.Multiline = true;
        txtFindings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtFindings.Height = 56;
        txtFindings.ScrollBars = ScrollBars.Vertical;

        pnlFindingsFooter.Dock = DockStyle.Top;
        pnlFindingsFooter.AutoSize = true;
        pnlFindingsFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFindingsFooter.Controls.Add(lblFindingsCounter);

        lblFindingsCounter.Dock = DockStyle.Right;
        lblFindingsCounter.AutoSize = true;
        lblFindingsCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFindingsCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblFindingsCounter.Padding = new Padding(0, 2, 0, 4);
        lblFindingsCounter.Text = "0 / 4000 ký tự";
        lblFindingsCounter.Visible = false;
        lblFindingsCounter.UseMnemonic = false;

        lblProposedOutcomeTitle.Dock = DockStyle.Top;
        lblProposedOutcomeTitle.AutoSize = true;
        lblProposedOutcomeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblProposedOutcomeTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblProposedOutcomeTitle.Padding = new Padding(0, 6, 0, 4);
        lblProposedOutcomeTitle.Text = "Đề xuất hướng xử lý của Biên tập viên:";
        lblProposedOutcomeTitle.UseMnemonic = false;

        cboProposedOutcome.Dock = DockStyle.Top;
        cboProposedOutcome.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboProposedOutcome.Height = 28;

        lblReconsiderDecisionTitle.Dock = DockStyle.Top;
        lblReconsiderDecisionTitle.AutoSize = true;
        lblReconsiderDecisionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReconsiderDecisionTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblReconsiderDecisionTitle.Padding = new Padding(0, 6, 0, 4);
        lblReconsiderDecisionTitle.Text = "Quyết định cần xem xét lại:";
        lblReconsiderDecisionTitle.UseMnemonic = false;

        cboReconsiderDecision.Dock = DockStyle.Top;
        cboReconsiderDecision.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReconsiderDecision.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboReconsiderDecision.Height = 28;

        // Card 4: Evidence Card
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
        lblEvidenceCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblEvidenceCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblEvidenceCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblEvidenceCardTitle.Text = "File PDF tổng hợp xác minh, giải trình & văn bản phân công (tối đa 30 MB):";
        lblEvidenceCardTitle.UseMnemonic = false;

        pnlServerEvidenceRow.Dock = DockStyle.Top;
        pnlServerEvidenceRow.MinimumSize = new Size(0, 42);
        pnlServerEvidenceRow.AutoSize = true;
        pnlServerEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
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
        btnOpenFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenFile.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.FlatAppearance.BorderSize = 0;
        btnOpenFile.Padding = new Padding(10, 4, 10, 4);
        btnOpenFile.Margin = new Padding(0, 0, 6, 0);
        btnOpenFile.Text = "Mở PDF";
        btnOpenFile.UseMnemonic = false;

        btnDownloadFile.AutoSize = true;
        btnDownloadFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadFile.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.FlatAppearance.BorderSize = 0;
        btnDownloadFile.Padding = new Padding(10, 4, 10, 4);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Text = "Tải PDF";
        btnDownloadFile.UseMnemonic = false;

        lblServerEvidenceInfo.Dock = DockStyle.Fill;
        lblServerEvidenceInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblServerEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblServerEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblServerEvidenceInfo.Text = "Chưa lưu tài liệu xác minh.";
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
        lblLocalEvidenceTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblLocalEvidenceTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblLocalEvidenceTitle.Padding = new Padding(0, 0, 0, 4);
        lblLocalEvidenceTitle.Text = "Chọn file PDF xác minh mới (tối đa 30 MB):";
        lblLocalEvidenceTitle.UseMnemonic = false;

        flpLocalEvidenceButtons.Dock = DockStyle.Top;
        flpLocalEvidenceButtons.AutoSize = true;
        flpLocalEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpLocalEvidenceButtons.FlowDirection = FlowDirection.LeftToRight;
        flpLocalEvidenceButtons.WrapContents = false;
        flpLocalEvidenceButtons.Controls.Add(btnBrowseLocalPdf);
        flpLocalEvidenceButtons.Controls.Add(btnClearLocalPdf);

        btnBrowseLocalPdf.AutoSize = true;
        btnBrowseLocalPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnBrowseLocalPdf.BackColor = Color.FromArgb(224, 242, 254);
        btnBrowseLocalPdf.ForeColor = Color.FromArgb(3, 105, 161);
        btnBrowseLocalPdf.FlatStyle = FlatStyle.Flat;
        btnBrowseLocalPdf.FlatAppearance.BorderSize = 0;
        btnBrowseLocalPdf.Padding = new Padding(12, 4, 12, 4);
        btnBrowseLocalPdf.Margin = new Padding(0, 0, 8, 0);
        btnBrowseLocalPdf.Text = "Chọn file PDF...";
        btnBrowseLocalPdf.UseMnemonic = false;

        btnClearLocalPdf.AutoSize = true;
        btnClearLocalPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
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
        lblLocalPdfStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblLocalPdfStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblLocalPdfStatus.Padding = new Padding(0, 4, 0, 0);
        lblLocalPdfStatus.Text = "Chưa chọn file trên máy.";
        lblLocalPdfStatus.UseMnemonic = false;

        // Card 5: Action Card
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(16, 12, 16, 12);
        pnlActionCard.Margin = new Padding(0, 0, 0, 12);
        pnlActionCard.Controls.Add(chkAcknowledged);
        pnlActionCard.Controls.Add(pnlNotesSection);
        pnlActionCard.Controls.Add(pnlDecisionSection);
        pnlActionCard.Controls.Add(flpActionRadios);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionCardTitle.Text = "Thao tác xử lý & Quyết định giải quyết độc lập:";
        lblActionCardTitle.UseMnemonic = false;

        flpActionRadios.Dock = DockStyle.Top;
        flpActionRadios.AutoSize = true;
        flpActionRadios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionRadios.FlowDirection = FlowDirection.LeftToRight;
        flpActionRadios.Padding = new Padding(0, 0, 0, 12);
        flpActionRadios.Controls.Add(radSave);
        flpActionRadios.Controls.Add(radSubmit);
        flpActionRadios.Controls.Add(radReturn);
        flpActionRadios.Controls.Add(radDecide);

        radSave.AutoSize = true;
        radSave.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radSave.ForeColor = Color.FromArgb(3, 105, 161);
        radSave.Margin = new Padding(0, 0, 16, 0);
        radSave.Text = "Lưu hồ sơ xác minh";
        radSave.UseMnemonic = false;

        radSubmit.AutoSize = true;
        radSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radSubmit.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radSubmit.Margin = new Padding(0, 0, 16, 0);
        radSubmit.Text = "Trình Tổng biên tập độc lập";
        radSubmit.UseMnemonic = false;

        radReturn.AutoSize = true;
        radReturn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radReturn.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radReturn.Margin = new Padding(0, 0, 16, 0);
        radReturn.Text = "Trả Biên tập viên bổ sung";
        radReturn.UseMnemonic = false;

        radDecide.AutoSize = true;
        radDecide.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radDecide.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radDecide.Margin = new Padding(0);
        radDecide.Text = "Ban hành quyết định giải quyết";
        radDecide.UseMnemonic = false;

        pnlDecisionSection.Dock = DockStyle.Top;
        pnlDecisionSection.AutoSize = true;
        pnlDecisionSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDecisionSection.Padding = new Padding(0, 0, 0, 8);
        pnlDecisionSection.Visible = false;
        pnlDecisionSection.Controls.Add(pnlAuthorMessageFooter);
        pnlDecisionSection.Controls.Add(txtAuthorMessage);
        pnlDecisionSection.Controls.Add(lblAuthorMessageTitle);
        pnlDecisionSection.Controls.Add(lblOutcomeConsequenceText);
        pnlDecisionSection.Controls.Add(cboDecisionOutcome);
        pnlDecisionSection.Controls.Add(lblDecisionOutcomeTitle);

        lblDecisionOutcomeTitle.Dock = DockStyle.Top;
        lblDecisionOutcomeTitle.AutoSize = true;
        lblDecisionOutcomeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDecisionOutcomeTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblDecisionOutcomeTitle.Padding = new Padding(0, 4, 0, 4);
        lblDecisionOutcomeTitle.Text = "Kết quả giải quyết của Tổng biên tập độc lập:";
        lblDecisionOutcomeTitle.UseMnemonic = false;

        cboDecisionOutcome.Dock = DockStyle.Top;
        cboDecisionOutcome.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboDecisionOutcome.Height = 28;

        lblOutcomeConsequenceText.Dock = DockStyle.Top;
        lblOutcomeConsequenceText.AutoSize = true;
        lblOutcomeConsequenceText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOutcomeConsequenceText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeConsequenceText.Padding = new Padding(0, 4, 0, 8);
        lblOutcomeConsequenceText.Text = "Kết quả xử lý...";
        lblOutcomeConsequenceText.UseMnemonic = false;

        lblAuthorMessageTitle.Dock = DockStyle.Top;
        lblAuthorMessageTitle.AutoSize = true;
        lblAuthorMessageTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuthorMessageTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAuthorMessageTitle.Padding = new Padding(0, 4, 0, 4);
        lblAuthorMessageTitle.Text = "Thông báo chính thức gửi tác giả:";
        lblAuthorMessageTitle.UseMnemonic = false;

        txtAuthorMessage.Dock = DockStyle.Top;
        txtAuthorMessage.Multiline = true;
        txtAuthorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAuthorMessage.Height = 56;
        txtAuthorMessage.ScrollBars = ScrollBars.Vertical;

        pnlAuthorMessageFooter.Dock = DockStyle.Top;
        pnlAuthorMessageFooter.AutoSize = true;
        pnlAuthorMessageFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorMessageFooter.Controls.Add(lblAuthorMessageCounter);

        lblAuthorMessageCounter.Dock = DockStyle.Right;
        lblAuthorMessageCounter.AutoSize = true;
        lblAuthorMessageCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorMessageCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblAuthorMessageCounter.Padding = new Padding(0, 2, 0, 4);
        lblAuthorMessageCounter.Text = "0 / 4000 ký tự";
        lblAuthorMessageCounter.Visible = false;
        lblAuthorMessageCounter.UseMnemonic = false;

        pnlNotesSection.Dock = DockStyle.Top;
        pnlNotesSection.AutoSize = true;
        pnlNotesSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNotesSection.Padding = new Padding(0, 4, 0, 4);
        pnlNotesSection.Controls.Add(pnlNoteFooter);
        pnlNotesSection.Controls.Add(txtDecideNote);
        pnlNotesSection.Controls.Add(txtReturnNote);
        pnlNotesSection.Controls.Add(txtSubmitNote);
        pnlNotesSection.Controls.Add(txtSaveNote);
        pnlNotesSection.Controls.Add(lblNoteTitle);

        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoteTitle.Padding = new Padding(0, 4, 0, 4);
        lblNoteTitle.Text = "Căn cứ / Ghi chú:";
        lblNoteTitle.UseMnemonic = false;

        txtSaveNote.Dock = DockStyle.Top;
        txtSaveNote.Multiline = true;
        txtSaveNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtSaveNote.Height = 56;
        txtSaveNote.ScrollBars = ScrollBars.Vertical;

        txtSubmitNote.Dock = DockStyle.Top;
        txtSubmitNote.Multiline = true;
        txtSubmitNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtSubmitNote.Height = 56;
        txtSubmitNote.ScrollBars = ScrollBars.Vertical;

        txtReturnNote.Dock = DockStyle.Top;
        txtReturnNote.Multiline = true;
        txtReturnNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReturnNote.Height = 56;
        txtReturnNote.ScrollBars = ScrollBars.Vertical;

        txtDecideNote.Dock = DockStyle.Top;
        txtDecideNote.Multiline = true;
        txtDecideNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtDecideNote.Height = 56;
        txtDecideNote.ScrollBars = ScrollBars.Vertical;

        pnlNoteFooter.Dock = DockStyle.Top;
        pnlNoteFooter.AutoSize = true;
        pnlNoteFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoteFooter.Controls.Add(lblNoteCounter);

        lblNoteCounter.Dock = DockStyle.Right;
        lblNoteCounter.AutoSize = true;
        lblNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblNoteCounter.Padding = new Padding(0, 2, 0, 4);
        lblNoteCounter.Text = "0 / 4000 ký tự";
        lblNoteCounter.Visible = false;
        lblNoteCounter.UseMnemonic = false;

        chkAcknowledged.Dock = DockStyle.Top;
        chkAcknowledged.AutoSize = true;
        chkAcknowledged.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        chkAcknowledged.ForeColor = Color.FromArgb(30, 41, 59);
        chkAcknowledged.Padding = new Padding(0, 8, 0, 4);
        chkAcknowledged.Text = "Tôi đã kiểm tra căn cứ, tài liệu giải trình và tính độc lập của người duyệt";
        chkAcknowledged.UseMnemonic = false;

        // ==========================================
        // TAB 3: History & Audits
        // ==========================================
        tabHistory.Controls.Add(pnlHistorySplit);
        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 240;

        // Panel1: Actions Grid Card
        pnlActionsListCard.Dock = DockStyle.Fill;
        pnlActionsListCard.BackColor = Color.White;
        pnlActionsListCard.Padding = new Padding(12);
        pnlActionsListCard.Controls.Add(dgvActions);
        pnlActionsListCard.Controls.Add(lblActionsHeader);
        pnlHistorySplit.Panel1.Controls.Add(pnlActionsListCard);

        lblActionsHeader.Dock = DockStyle.Top;
        lblActionsHeader.AutoSize = true;
        lblActionsHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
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
        dgvActions.Columns.AddRange(colActAt, colActName, colActActor, colActRole, colActOutcome, colActNote);

        colActAt.HeaderText = "Thời điểm";
        colActAt.Name = "colActAt";
        colActAt.FillWeight = 20F;

        colActName.HeaderText = "Thao tác";
        colActName.Name = "colActName";
        colActName.FillWeight = 18F;

        colActActor.HeaderText = "Người thực hiện";
        colActActor.Name = "colActActor";
        colActActor.FillWeight = 18F;

        colActRole.HeaderText = "Vai trò";
        colActRole.Name = "colActRole";
        colActRole.FillWeight = 12F;

        colActOutcome.HeaderText = "Kết quả";
        colActOutcome.Name = "colActOutcome";
        colActOutcome.FillWeight = 16F;

        colActNote.HeaderText = "Ghi chú";
        colActNote.Name = "colActNote";
        colActNote.FillWeight = 26F;

        // Panel2: History Detail Card
        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Padding = new Padding(12);
        pnlHistoryDetailCard.Controls.Add(pnlHistDetailScroll);
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);

        pnlHistDetailScroll.Dock = DockStyle.Fill;
        pnlHistDetailScroll.AutoScroll = true;
        pnlHistDetailScroll.Controls.Add(pnlHistEvidenceRow);
        pnlHistDetailScroll.Controls.Add(txtHistAuthorMessage);
        pnlHistDetailScroll.Controls.Add(lblHistAuthorMsgTitle);
        pnlHistDetailScroll.Controls.Add(lblHistOutcomeInfo);
        pnlHistDetailScroll.Controls.Add(txtHistFindings);
        pnlHistDetailScroll.Controls.Add(lblHistFindingsTitle);
        pnlHistDetailScroll.Controls.Add(txtHistResponseNote);
        pnlHistDetailScroll.Controls.Add(lblHistResponseTitle);
        pnlHistDetailScroll.Controls.Add(txtHistProcessBasis);
        pnlHistDetailScroll.Controls.Add(lblHistProcessBasisTitle);
        pnlHistDetailScroll.Controls.Add(lblHistMetaInfo);
        pnlHistDetailScroll.Controls.Add(lblHistDetailTitle);

        lblHistDetailTitle.Dock = DockStyle.Top;
        lblHistDetailTitle.AutoSize = true;
        lblHistDetailTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblHistDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblHistDetailTitle.Padding = new Padding(0, 0, 0, 6);
        lblHistDetailTitle.Text = "Hồ sơ phản ánh khi thực hiện:";
        lblHistDetailTitle.UseMnemonic = false;

        lblHistMetaInfo.Dock = DockStyle.Top;
        lblHistMetaInfo.AutoSize = true;
        lblHistMetaInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaInfo.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistMetaInfo.Padding = new Padding(0, 2, 0, 6);
        lblHistMetaInfo.Text = "—";
        lblHistMetaInfo.UseMnemonic = false;

        lblHistProcessBasisTitle.Dock = DockStyle.Top;
        lblHistProcessBasisTitle.AutoSize = true;
        lblHistProcessBasisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistProcessBasisTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistProcessBasisTitle.Padding = new Padding(0, 4, 0, 2);
        lblHistProcessBasisTitle.Text = "Căn cứ xử lý và phân công:";
        lblHistProcessBasisTitle.UseMnemonic = false;

        txtHistProcessBasis.Dock = DockStyle.Top;
        txtHistProcessBasis.Multiline = true;
        txtHistProcessBasis.ReadOnly = true;
        txtHistProcessBasis.BackColor = Color.FromArgb(248, 250, 252);
        txtHistProcessBasis.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtHistProcessBasis.Height = 46;
        txtHistProcessBasis.ScrollBars = ScrollBars.Vertical;

        lblHistResponseTitle.Dock = DockStyle.Top;
        lblHistResponseTitle.AutoSize = true;
        lblHistResponseTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistResponseTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistResponseTitle.Padding = new Padding(0, 6, 0, 2);
        lblHistResponseTitle.Text = "Ghi nhận giải trình lúc đó:";
        lblHistResponseTitle.UseMnemonic = false;

        txtHistResponseNote.Dock = DockStyle.Top;
        txtHistResponseNote.Multiline = true;
        txtHistResponseNote.ReadOnly = true;
        txtHistResponseNote.BackColor = Color.FromArgb(248, 250, 252);
        txtHistResponseNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtHistResponseNote.Height = 46;
        txtHistResponseNote.ScrollBars = ScrollBars.Vertical;

        lblHistFindingsTitle.Dock = DockStyle.Top;
        lblHistFindingsTitle.AutoSize = true;
        lblHistFindingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistFindingsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistFindingsTitle.Padding = new Padding(0, 6, 0, 2);
        lblHistFindingsTitle.Text = "Kết quả xác minh lúc đó:";
        lblHistFindingsTitle.UseMnemonic = false;

        txtHistFindings.Dock = DockStyle.Top;
        txtHistFindings.Multiline = true;
        txtHistFindings.ReadOnly = true;
        txtHistFindings.BackColor = Color.FromArgb(248, 250, 252);
        txtHistFindings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtHistFindings.Height = 46;
        txtHistFindings.ScrollBars = ScrollBars.Vertical;

        lblHistOutcomeInfo.Dock = DockStyle.Top;
        lblHistOutcomeInfo.AutoSize = true;
        lblHistOutcomeInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistOutcomeInfo.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblHistOutcomeInfo.Padding = new Padding(0, 6, 0, 4);
        lblHistOutcomeInfo.Text = "Kết quả giải quyết: —";
        lblHistOutcomeInfo.UseMnemonic = false;

        lblHistAuthorMsgTitle.Dock = DockStyle.Top;
        lblHistAuthorMsgTitle.AutoSize = true;
        lblHistAuthorMsgTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistAuthorMsgTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistAuthorMsgTitle.Padding = new Padding(0, 6, 0, 2);
        lblHistAuthorMsgTitle.Text = "Thông báo gửi tác giả:";
        lblHistAuthorMsgTitle.UseMnemonic = false;

        txtHistAuthorMessage.Dock = DockStyle.Top;
        txtHistAuthorMessage.Multiline = true;
        txtHistAuthorMessage.ReadOnly = true;
        txtHistAuthorMessage.BackColor = Color.FromArgb(248, 250, 252);
        txtHistAuthorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtHistAuthorMessage.Height = 46;
        txtHistAuthorMessage.ScrollBars = ScrollBars.Vertical;

        pnlHistEvidenceRow.Dock = DockStyle.Top;
        pnlHistEvidenceRow.MinimumSize = new Size(0, 42);
        pnlHistEvidenceRow.AutoSize = true;
        pnlHistEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHistEvidenceRow.Padding = new Padding(0, 4, 0, 6);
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
        btnOpenFileHistory.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenFileHistory.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenFileHistory.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileHistory.FlatStyle = FlatStyle.Flat;
        btnOpenFileHistory.FlatAppearance.BorderSize = 0;
        btnOpenFileHistory.Padding = new Padding(8, 4, 8, 4);
        btnOpenFileHistory.Margin = new Padding(0, 0, 6, 0);
        btnOpenFileHistory.Text = "Mở PDF";
        btnOpenFileHistory.UseMnemonic = false;

        btnDownloadHistoryFile.AutoSize = true;
        btnDownloadHistoryFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadHistoryFile.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadHistoryFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadHistoryFile.FlatStyle = FlatStyle.Flat;
        btnDownloadHistoryFile.FlatAppearance.BorderSize = 0;
        btnDownloadHistoryFile.Padding = new Padding(8, 4, 8, 4);
        btnDownloadHistoryFile.Margin = new Padding(0);
        btnDownloadHistoryFile.Text = "Tải PDF";
        btnDownloadHistoryFile.UseMnemonic = false;

        lblHistEvidenceInfo.Dock = DockStyle.Fill;
        lblHistEvidenceInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblHistEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblHistEvidenceInfo.Text = "Bằng chứng: —";
        lblHistEvidenceInfo.UseMnemonic = false;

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
        btnCloseFooter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCloseFooter.BackColor = Color.FromArgb(241, 245, 249);
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.FlatAppearance.BorderSize = 0;
        btnCloseFooter.Padding = new Padding(16, 6, 16, 6);
        btnCloseFooter.Margin = new Padding(0, 0, 8, 0);
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.UseMnemonic = false;

        btnExecute.AutoSize = true;
        btnExecute.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnExecute.BackColor = Color.FromArgb(29, 161, 242);
        btnExecute.ForeColor = Color.White;
        btnExecute.FlatStyle = FlatStyle.Flat;
        btnExecute.FlatAppearance.BorderSize = 0;
        btnExecute.Padding = new Padding(20, 6, 20, 6);
        btnExecute.Margin = new Padding(0);
        btnExecute.Text = "Lưu hồ sơ xác minh";
        btnExecute.UseMnemonic = false;

        lblFooterHint.Dock = DockStyle.Left;
        lblFooterHint.AutoSize = true;
        lblFooterHint.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterHint.Padding = new Padding(0, 8, 0, 0);
        lblFooterHint.Text = "";
        lblFooterHint.UseMnemonic = false;

        // Form setup
        ClientSize = new Size(1060, 740);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 23, 42);
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlContent);
        Controls.Add(pnlBanners);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hồ sơ Xác minh & Quyết định Giải quyết Độc lập";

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

        tabIntakeBasis.ResumeLayout(false);
        pnlIntakeScroll.ResumeLayout(false);
        pnlIntakeScroll.PerformLayout();
        pnlIntakeDetailsCard.ResumeLayout(false);
        pnlIntakeDetailsCard.PerformLayout();
        tblIntakeInfo.ResumeLayout(false);
        tblIntakeInfo.PerformLayout();
        pnlIntakeEvidenceRow.ResumeLayout(false);
        pnlIntakeEvidenceRow.PerformLayout();
        flpIntakeEvidenceButtons.ResumeLayout(false);
        flpIntakeEvidenceButtons.PerformLayout();
        pnlSourceDetailsCard.ResumeLayout(false);
        pnlSourceDetailsCard.PerformLayout();
        tblSourceMeta.ResumeLayout(false);
        tblSourceMeta.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();

        tabResolution.ResumeLayout(false);
        pnlResolutionScroll.ResumeLayout(false);
        pnlResolutionScroll.PerformLayout();
        pnlAuthorityCard.ResumeLayout(false);
        pnlAuthorityCard.PerformLayout();
        pnlProcessBasisCard.ResumeLayout(false);
        pnlProcessBasisCard.PerformLayout();
        pnlProcessBasisFooter.ResumeLayout(false);
        pnlProcessBasisFooter.PerformLayout();
        pnlResponseNoteFooter.ResumeLayout(false);
        pnlResponseNoteFooter.PerformLayout();
        pnlFindingsCard.ResumeLayout(false);
        pnlFindingsCard.PerformLayout();
        pnlFindingsFooter.ResumeLayout(false);
        pnlFindingsFooter.PerformLayout();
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
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        flpActionRadios.ResumeLayout(false);
        flpActionRadios.PerformLayout();
        pnlDecisionSection.ResumeLayout(false);
        pnlDecisionSection.PerformLayout();
        pnlAuthorMessageFooter.ResumeLayout(false);
        pnlAuthorMessageFooter.PerformLayout();
        pnlNotesSection.ResumeLayout(false);
        pnlNotesSection.PerformLayout();
        pnlNoteFooter.ResumeLayout(false);
        pnlNoteFooter.PerformLayout();

        tabHistory.ResumeLayout(false);
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel1.PerformLayout();
        pnlHistorySplit.Panel2.ResumeLayout(false);
        pnlHistorySplit.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.ResumeLayout(false);
        pnlActionsListCard.ResumeLayout(false);
        pnlActionsListCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistoryDetailCard.PerformLayout();
        pnlHistDetailScroll.ResumeLayout(false);
        pnlHistDetailScroll.PerformLayout();
        pnlHistEvidenceRow.ResumeLayout(false);
        pnlHistEvidenceRow.PerformLayout();
        flpHistEvidenceButtons.ResumeLayout(false);
        flpHistEvidenceButtons.PerformLayout();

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
    private Label lblRoleBadge;
    private Label lblWithdrawalBadge;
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

    // Content
    private Panel pnlContent;
    private TabControl tabControl;
    private TabPage tabIntakeBasis;
    private TabPage tabResolution;
    private TabPage tabHistory;

    // Tab 1 controls
    private Panel pnlIntakeScroll;
    private Panel pnlIntakeDetailsCard;
    private Label lblIntakeDetailsTitle;
    private TableLayoutPanel tblIntakeInfo;
    private Label lblMetaIntakeTypeTitle;
    private Label lblMetaIntakeTypeValue;
    private Label lblMetaIntakeReporterTitle;
    private Label lblMetaIntakeReporterValue;
    private Label lblMetaIntakeContactTitle;
    private Label lblMetaIntakeContactValue;
    private Label lblMetaIntakeAppealedTitle;
    private Label lblMetaIntakeAppealedValue;
    private Label lblMetaIntakeImplicatedTitle;
    private Label lblMetaIntakeImplicatedValue;
    private Label lblMetaIntakeAssessmentTitle;
    private Label lblMetaIntakeAssessmentValue;
    private Label lblIntakeReportTitle;
    private TextBox txtIntakeReport;
    private Label lblIntakeVerificationTitle;
    private TextBox txtIntakeVerification;
    private Panel pnlIntakeEvidenceRow;
    private Label lblIntakeEvidenceInfo;
    private FlowLayoutPanel flpIntakeEvidenceButtons;
    private Button btnOpenIntakePdf;
    private Button btnDownloadIntakePdf;

    private Panel pnlSourceDetailsCard;
    private Label lblSourceDetailsTitle;
    private TableLayoutPanel tblSourceMeta;
    private Label lblMetaSourceStatusTitle;
    private Label lblMetaSourceStatusValue;
    private Label lblMetaSourceRevisionTitle;
    private Label lblMetaSourceRevisionValue;
    private Label lblAuthorsTitle;
    private DataGridView dgvAuthors;
    private DataGridViewTextBoxColumn colAuthorName;
    private DataGridViewTextBoxColumn colAuthorEmail;
    private Label lblTasksTitle;
    private DataGridView dgvTasks;
    private DataGridViewTextBoxColumn colTaskId;
    private DataGridViewTextBoxColumn colTaskReviewer;
    private DataGridViewTextBoxColumn colTaskState;
    private DataGridViewTextBoxColumn colTaskHasReview;
    private Label lblDecisionsTitle;
    private ComboBox cboSourceDecisions;

    // Tab 2 controls
    private Panel pnlResolutionScroll;
    private Panel pnlAuthorityCard;
    private Label lblAuthorityTitle;
    private ComboBox cboAuthorities;
    private Label lblAuthorityStatus;

    private Panel pnlProcessBasisCard;
    private Label lblProcessBasisCardTitle;
    private Label lblProcessBasisTitle;
    private TextBox txtProcessBasis;
    private Panel pnlProcessBasisFooter;
    private Label lblProcessBasisCounter;
    private Label lblResponseStateTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboResponseState;
    private Label lblResponseNoteTitle;
    private TextBox txtResponseNote;
    private Panel pnlResponseNoteFooter;
    private Label lblResponseNoteCounter;

    private Panel pnlFindingsCard;
    private Label lblFindingsCardTitle;
    private Label lblFindingTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboFinding;
    private Label lblFindingsTitle;
    private TextBox txtFindings;
    private Panel pnlFindingsFooter;
    private Label lblFindingsCounter;
    private Label lblProposedOutcomeTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboProposedOutcome;
    private Label lblReconsiderDecisionTitle;
    private ComboBox cboReconsiderDecision;

    private Panel pnlEvidenceCard;
    private Label lblEvidenceCardTitle;
    private Panel pnlServerEvidenceRow;
    private Label lblServerEvidenceInfo;
    private FlowLayoutPanel flpEvidenceButtons;
    private Button btnOpenFile;
    private Button btnDownloadFile;
    private Panel pnlLocalEvidenceSection;
    private Label lblLocalEvidenceTitle;
    private FlowLayoutPanel flpLocalEvidenceButtons;
    private Button btnBrowseLocalPdf;
    private Button btnClearLocalPdf;
    private Label lblLocalPdfStatus;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private FlowLayoutPanel flpActionRadios;
    private RadioButton radSave;
    private RadioButton radSubmit;
    private RadioButton radReturn;
    private RadioButton radDecide;

    private Panel pnlDecisionSection;
    private Label lblDecisionOutcomeTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboDecisionOutcome;
    private Label lblOutcomeConsequenceText;
    private Label lblAuthorMessageTitle;
    private TextBox txtAuthorMessage;
    private Panel pnlAuthorMessageFooter;
    private Label lblAuthorMessageCounter;

    private Panel pnlNotesSection;
    private Label lblNoteTitle;
    private TextBox txtSaveNote;
    private TextBox txtSubmitNote;
    private TextBox txtReturnNote;
    private TextBox txtDecideNote;
    private Panel pnlNoteFooter;
    private Label lblNoteCounter;

    private CheckBox chkAcknowledged;

    // Tab 3 controls
    private SplitContainer pnlHistorySplit;
    private Panel pnlActionsListCard;
    private Label lblActionsHeader;
    private DataGridView dgvActions;
    private DataGridViewTextBoxColumn colActAt;
    private DataGridViewTextBoxColumn colActName;
    private DataGridViewTextBoxColumn colActActor;
    private DataGridViewTextBoxColumn colActRole;
    private DataGridViewTextBoxColumn colActOutcome;
    private DataGridViewTextBoxColumn colActNote;

    private Panel pnlHistoryDetailCard;
    private Panel pnlHistDetailScroll;
    private Label lblHistDetailTitle;
    private Label lblHistMetaInfo;
    private Label lblHistProcessBasisTitle;
    private TextBox txtHistProcessBasis;
    private Label lblHistResponseTitle;
    private TextBox txtHistResponseNote;
    private Label lblHistFindingsTitle;
    private TextBox txtHistFindings;
    private Label lblHistOutcomeInfo;
    private Label lblHistAuthorMsgTitle;
    private TextBox txtHistAuthorMessage;
    private Panel pnlHistEvidenceRow;
    private Label lblHistEvidenceInfo;
    private FlowLayoutPanel flpHistEvidenceButtons;
    private Button btnOpenFileHistory;
    private Button btnDownloadHistoryFile;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnCloseFooter;
    private Button btnExecute;
}
