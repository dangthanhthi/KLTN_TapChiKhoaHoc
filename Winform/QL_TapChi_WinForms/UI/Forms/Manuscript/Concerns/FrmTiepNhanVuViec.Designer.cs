using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTiepNhanVuViec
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
        lblArticleTitle = new Label();
        lblArticleCodeAndStatus = new Label();
        flpHeaderBadges = new FlowLayoutPanel();
        lblStageBadge = new Label();
        lblRoleBadge = new Label();
        flpHeaderButtons = new FlowLayoutPanel();
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        pnlBanners = new Panel();
        pnlNoticeBanner = new Panel();
        lblNoticeMessage = new Label();
        pnlErrorBanner = new Panel();
        lblErrorMessage = new Label();
        pnlOutcomeBanner = new Panel();
        lblOutcomeMessage = new Label();
        pnlRecoveryBanner = new Panel();
        btnRetry = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblRecoveryMessage = new Label();
        pnlContent = new Panel();
        tabControl = new TabControl();
        tabIntakeSource = new TabPage();
        pnlIntakeScroll = new Panel();
        pnlEvidenceCard = new Panel();
        pnlLocalEvidenceSection = new Panel();
        lblLocalPdfStatus = new Label();
        flpLocalEvidenceButtons = new FlowLayoutPanel();
        btnBrowseLocalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearLocalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblLocalEvidenceTitle = new Label();
        pnlServerEvidenceRow = new Panel();
        flpEvidenceButtons = new FlowLayoutPanel();
        btnOpenFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblServerEvidenceInfo = new Label();
        lblEvidenceCardTitle = new Label();
        pnlReporterCard = new Panel();
        pnlReportFooter = new Panel();
        lblReportCounter = new Label();
        txtReportContent = new TextBox();
        lblReportContentTitle = new Label();
        txtContactInfo = new TextBox();
        lblContactInfoTitle = new Label();
        txtReporterName = new TextBox();
        lblReporterNameTitle = new Label();
        lblReporterCardTitle = new Label();
        pnlSourceCard = new Panel();
        cboDecisions = new ComboBox();
        lblDecisionsTitle = new Label();
        dgvAuthors = new DataGridView();
        colAuthorName = new DataGridViewTextBoxColumn();
        colAuthorEmail = new DataGridViewTextBoxColumn();
        lblAuthorsTitle = new Label();
        tblSourceMeta = new TableLayoutPanel();
        lblMetaArticleStatusTitle = new Label();
        lblMetaArticleStatusValue = new Label();
        lblMetaSourceRevisionTitle = new Label();
        lblMetaSourceRevisionValue = new Label();
        lblSourceCardTitle = new Label();
        tabVerification = new TabPage();
        pnlVerificationScroll = new Panel();
        pnlActionCard = new Panel();
        chkAcknowledged = new CheckBox();
        pnlNotesSection = new Panel();
        pnlNoteFooter = new Panel();
        lblNoteCounter = new Label();
        txtAssessNote = new TextBox();
        txtSubmitNote = new TextBox();
        txtSaveNote = new TextBox();
        lblNoteTitle = new Label();
        pnlAssessmentSection = new Panel();
        cboAssessment = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboAssessment.Name = "cboAssessment";
        cboAssessment.AccessibleName = "Đánh giá hồ sơ";
        lblAssessmentTitle = new Label();
        flpActionRadios = new FlowLayoutPanel();
        radSave = new RadioButton();
        radSubmit = new RadioButton();
        radReturn = new RadioButton();
        radAssess = new RadioButton();
        lblActionCardTitle = new Label();
        pnlAuthorityCard = new Panel();
        lblAuthorityStatus = new Label();
        cboAuthorities = new ComboBox();
        lblAuthorityTitle = new Label();
        pnlImplicatedCard = new Panel();
        lblImplicatedHint = new Label();
        clbImplicated = new CheckedListBox();
        lblImplicatedTitle = new Label();
        pnlClassificationCard = new Panel();
        pnlVerificationNoteFooter = new Panel();
        lblVerificationNoteCounter = new Label();
        txtVerificationNote = new TextBox();
        lblVerificationNoteTitle = new Label();
        cboCaseType = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboCaseType.Name = "cboCaseType";
        cboCaseType.AccessibleName = "Loại phản ánh";
        lblCaseTypeTitle = new Label();
        lblClassificationCardTitle = new Label();
        tabHistory = new TabPage();
        pnlHistorySplit = new SplitContainer();
        pnlActionsListCard = new Panel();
        dgvActions = new DataGridView();
        colActAt = new DataGridViewTextBoxColumn();
        colActName = new DataGridViewTextBoxColumn();
        colActActor = new DataGridViewTextBoxColumn();
        colActRole = new DataGridViewTextBoxColumn();
        colActNote = new DataGridViewTextBoxColumn();
        lblActionsHeader = new Label();
        pnlHistoryDetailCard = new Panel();
        pnlHistDetailScroll = new Panel();
        dgvHistoryImplicated = new DataGridView();
        colHistImpName = new DataGridViewTextBoxColumn();
        colHistImpEmail = new DataGridViewTextBoxColumn();
        lblHistImplicatedTitle = new Label();
        pnlHistEvidenceRow = new Panel();
        flpHistEvidenceButtons = new FlowLayoutPanel();
        btnOpenFileHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadHistoryFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblHistEvidenceInfo = new Label();
        lblHistAssessment = new Label();
        txtHistVerificationNote = new TextBox();
        lblHistVerificationTitle = new Label();
        txtHistReport = new TextBox();
        lblHistReportTitle = new Label();
        lblHistMetaInfo = new Label();
        lblHistDetailTitle = new Label();
        pnlFooter = new Panel();
        flpFooterButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnExecute = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblFooterHint = new Label();
        pnlHeader.SuspendLayout();
        flpHeaderBadges.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        pnlBanners.SuspendLayout();
        pnlNoticeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlContent.SuspendLayout();
        tabControl.SuspendLayout();
        tabIntakeSource.SuspendLayout();
        pnlIntakeScroll.SuspendLayout();
        pnlEvidenceCard.SuspendLayout();
        pnlLocalEvidenceSection.SuspendLayout();
        flpLocalEvidenceButtons.SuspendLayout();
        pnlServerEvidenceRow.SuspendLayout();
        flpEvidenceButtons.SuspendLayout();
        pnlReporterCard.SuspendLayout();
        pnlReportFooter.SuspendLayout();
        pnlSourceCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
        tblSourceMeta.SuspendLayout();
        tabVerification.SuspendLayout();
        pnlVerificationScroll.SuspendLayout();
        pnlActionCard.SuspendLayout();
        pnlNotesSection.SuspendLayout();
        pnlNoteFooter.SuspendLayout();
        pnlAssessmentSection.SuspendLayout();
        flpActionRadios.SuspendLayout();
        pnlAuthorityCard.SuspendLayout();
        pnlImplicatedCard.SuspendLayout();
        pnlClassificationCard.SuspendLayout();
        pnlVerificationNoteFooter.SuspendLayout();
        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        pnlActionsListCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        pnlHistDetailScroll.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryImplicated).BeginInit();
        pnlHistEvidenceRow.SuspendLayout();
        flpHistEvidenceButtons.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(lblArticleCodeAndStatus);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Controls.Add(flpHeaderButtons);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(24, 16, 24, 12);
        pnlHeader.Size = new Size(1060, 113);
        pnlHeader.TabIndex = 2;
        // 
        // lblArticleTitle
        // 
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Location = new Point(24, 73);
        lblArticleTitle.Name = "lblArticleTitle";
        lblArticleTitle.Size = new Size(427, 28);
        lblArticleTitle.TabIndex = 0;
        lblArticleTitle.Text = "Tiếp nhận và thẩm tra phản ánh";
        lblArticleTitle.UseMnemonic = false;
        // 
        // lblArticleCodeAndStatus
        // 
        lblArticleCodeAndStatus.AutoSize = true;
        lblArticleCodeAndStatus.Dock = DockStyle.Top;
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblArticleCodeAndStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblArticleCodeAndStatus.Location = new Point(24, 49);
        lblArticleCodeAndStatus.Name = "lblArticleCodeAndStatus";
        lblArticleCodeAndStatus.Padding = new Padding(0, 0, 0, 4);
        lblArticleCodeAndStatus.Size = new Size(185, 24);
        lblArticleCodeAndStatus.TabIndex = 1;
        lblArticleCodeAndStatus.Text = "Mã bài: — · Trạng thái: —";
        lblArticleCodeAndStatus.UseMnemonic = false;
        // 
        // flpHeaderBadges
        // 
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.Controls.Add(lblStageBadge);
        flpHeaderBadges.Controls.Add(lblRoleBadge);
        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.Location = new Point(24, 16);
        flpHeaderBadges.Name = "flpHeaderBadges";
        flpHeaderBadges.Padding = new Padding(0, 0, 0, 6);
        flpHeaderBadges.Size = new Size(920, 33);
        flpHeaderBadges.TabIndex = 2;
        // 
        // lblStageBadge
        // 
        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.Location = new Point(0, 0);
        lblStageBadge.Margin = new Padding(0, 0, 8, 0);
        lblStageBadge.Name = "lblStageBadge";
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Size = new Size(89, 27);
        lblStageBadge.TabIndex = 0;
        lblStageBadge.Text = "STAGE: —";
        lblStageBadge.UseMnemonic = false;
        // 
        // lblRoleBadge
        // 
        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRoleBadge.Location = new Point(97, 0);
        lblRoleBadge.Margin = new Padding(0);
        lblRoleBadge.Name = "lblRoleBadge";
        lblRoleBadge.Padding = new Padding(8, 4, 8, 4);
        lblRoleBadge.Size = new Size(59, 27);
        lblRoleBadge.TabIndex = 1;
        lblRoleBadge.Text = "ROLE";
        lblRoleBadge.UseMnemonic = false;
        // 
        // flpHeaderButtons
        // 
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.Controls.Add(btnClose);
        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.Location = new Point(944, 16);
        flpHeaderButtons.Name = "flpHeaderButtons";
        flpHeaderButtons.Size = new Size(92, 85);
        flpHeaderButtons.TabIndex = 3;
        // 
        // btnReload
        // 
        btnReload.AutoSize = true;
        btnReload.BackColor = Color.FromArgb(241, 245, 249);
        btnReload.FlatAppearance.BorderSize = 0;
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.Location = new Point(0, 0);
        btnReload.Margin = new Padding(0, 0, 8, 0);
        btnReload.Name = "btnReload";
        btnReload.Padding = new Padding(12, 6, 12, 6);
        btnReload.Size = new Size(84, 42);
        btnReload.TabIndex = 0;
        btnReload.Text = "Tải lại";
        btnReload.UseConfiguredColors = false;
        btnReload.UseMnemonic = false;
        btnReload.UseVisualStyleBackColor = false;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.BackColor = Color.FromArgb(241, 245, 249);
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Location = new Point(0, 42);
        btnClose.Margin = new Padding(0);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 6, 12, 6);
        btnClose.Size = new Size(81, 42);
        btnClose.TabIndex = 1;
        btnClose.Text = "Đóng";
        btnClose.UseConfiguredColors = false;
        btnClose.UseMnemonic = false;
        btnClose.UseVisualStyleBackColor = false;
        // 
        // pnlBanners
        // 
        pnlBanners.AutoSize = true;
        pnlBanners.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBanners.Controls.Add(pnlNoticeBanner);
        pnlBanners.Controls.Add(pnlErrorBanner);
        pnlBanners.Controls.Add(pnlOutcomeBanner);
        pnlBanners.Controls.Add(pnlRecoveryBanner);
        pnlBanners.Dock = DockStyle.Top;
        pnlBanners.Location = new Point(0, 113);
        pnlBanners.Name = "pnlBanners";
        pnlBanners.Size = new Size(1060, 124);
        pnlBanners.TabIndex = 1;
        // 
        // pnlNoticeBanner
        // 
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.FromArgb(239, 246, 255);
        pnlNoticeBanner.Controls.Add(lblNoticeMessage);
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.Location = new Point(0, 88);
        pnlNoticeBanner.Name = "pnlNoticeBanner";
        pnlNoticeBanner.Padding = new Padding(24, 8, 24, 8);
        pnlNoticeBanner.Size = new Size(1060, 36);
        pnlNoticeBanner.TabIndex = 0;
        pnlNoticeBanner.Visible = false;
        // 
        // lblNoticeMessage
        // 
        lblNoticeMessage.AutoSize = true;
        lblNoticeMessage.Dock = DockStyle.Top;
        lblNoticeMessage.Font = new Font("Segoe UI", 9F);
        lblNoticeMessage.ForeColor = Color.FromArgb(29, 78, 216);
        lblNoticeMessage.Location = new Point(24, 8);
        lblNoticeMessage.Name = "lblNoticeMessage";
        lblNoticeMessage.Size = new Size(122, 20);
        lblNoticeMessage.TabIndex = 0;
        lblNoticeMessage.Text = "Thông tin cần lưu ý...";
        lblNoticeMessage.UseMnemonic = false;
        // 
        // pnlErrorBanner
        // 
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 242, 242);
        pnlErrorBanner.Controls.Add(lblErrorMessage);
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.Location = new Point(0, 52);
        pnlErrorBanner.Name = "pnlErrorBanner";
        pnlErrorBanner.Padding = new Padding(24, 8, 24, 8);
        pnlErrorBanner.Size = new Size(1060, 36);
        pnlErrorBanner.TabIndex = 1;
        pnlErrorBanner.Visible = false;
        // 
        // lblErrorMessage
        // 
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.Font = new Font("Segoe UI", 9F);
        lblErrorMessage.ForeColor = Color.FromArgb(185, 28, 28);
        lblErrorMessage.Location = new Point(24, 8);
        lblErrorMessage.Name = "lblErrorMessage";
        lblErrorMessage.Size = new Size(73, 20);
        lblErrorMessage.TabIndex = 0;
        lblErrorMessage.Text = "Lỗi xử lý...";
        lblErrorMessage.UseMnemonic = false;
        // 
        // pnlOutcomeBanner
        // 
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = System.Drawing.Color.White;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.Location = new Point(0, 16);
        pnlOutcomeBanner.Name = "pnlOutcomeBanner";
        pnlOutcomeBanner.Padding = new Padding(24, 8, 24, 8);
        pnlOutcomeBanner.Size = new Size(1060, 36);
        pnlOutcomeBanner.TabIndex = 2;
        pnlOutcomeBanner.Visible = false;
        // 
        // lblOutcomeMessage
        // 
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.Font = new Font("Segoe UI", 9F);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.Location = new Point(24, 8);
        lblOutcomeMessage.Name = "lblOutcomeMessage";
        lblOutcomeMessage.Size = new Size(127, 20);
        lblOutcomeMessage.TabIndex = 0;
        lblOutcomeMessage.Text = "Kết quả thao tác...";
        lblOutcomeMessage.UseMnemonic = false;
        // 
        // pnlRecoveryBanner
        // 
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = System.Drawing.Color.White;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryMessage);
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.Location = new Point(0, 0);
        pnlRecoveryBanner.Name = "pnlRecoveryBanner";
        pnlRecoveryBanner.Padding = new Padding(24, 8, 24, 8);
        pnlRecoveryBanner.Size = new Size(1060, 16);
        pnlRecoveryBanner.TabIndex = 3;
        pnlRecoveryBanner.Visible = false;
        // 
        // btnRetry
        // 
        btnRetry.AutoSize = true;
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.Dock = DockStyle.Right;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnRetry.ForeColor = Color.White;
        btnRetry.Location = new Point(945, 8);
        btnRetry.Name = "btnRetry";
        btnRetry.Padding = new Padding(12, 4, 12, 4);
        btnRetry.Size = new Size(91, 0);
        btnRetry.TabIndex = 0;
        btnRetry.Text = "Thử lại";
        btnRetry.UseConfiguredColors = false;
        btnRetry.UseMnemonic = false;
        btnRetry.UseVisualStyleBackColor = false;
        // 
        // lblRecoveryMessage
        // 
        lblRecoveryMessage.Dock = DockStyle.Fill;
        lblRecoveryMessage.Font = new Font("Segoe UI", 9F);
        lblRecoveryMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryMessage.Location = new Point(24, 8);
        lblRecoveryMessage.Name = "lblRecoveryMessage";
        lblRecoveryMessage.Size = new Size(1012, 0);
        lblRecoveryMessage.TabIndex = 1;
        lblRecoveryMessage.Text = "Đang kiểm tra lại kết quả thao tác...";
        lblRecoveryMessage.UseMnemonic = false;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(248, 250, 252);
        pnlContent.Controls.Add(tabControl);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 237);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24, 12, 24, 12);
        pnlContent.Size = new Size(1060, 477);
        pnlContent.TabIndex = 0;
        // 
        // tabControl
        // 
        tabControl.Controls.Add(tabIntakeSource);
        tabControl.Controls.Add(tabVerification);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabControl.Location = new Point(24, 12);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(1012, 453);
        tabControl.TabIndex = 0;
        // 
        // tabIntakeSource
        // 
        tabIntakeSource.Controls.Add(pnlIntakeScroll);
        tabIntakeSource.Location = new Point(4, 30);
        tabIntakeSource.Name = "tabIntakeSource";
        tabIntakeSource.Size = new Size(1004, 419);
        tabIntakeSource.TabIndex = 0;
        // 
        // pnlIntakeScroll
        // 
        pnlIntakeScroll.AutoScroll = true;
        pnlIntakeScroll.Controls.Add(pnlEvidenceCard);
        pnlIntakeScroll.Controls.Add(pnlReporterCard);
        pnlIntakeScroll.Controls.Add(pnlSourceCard);
        pnlIntakeScroll.Dock = DockStyle.Fill;
        pnlIntakeScroll.Location = new Point(0, 0);
        pnlIntakeScroll.Name = "pnlIntakeScroll";
        pnlIntakeScroll.Padding = new Padding(12);
        pnlIntakeScroll.Size = new Size(1004, 419);
        pnlIntakeScroll.TabIndex = 0;
        // 
        // pnlEvidenceCard
        // 
        pnlEvidenceCard.AutoSize = true;
        pnlEvidenceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEvidenceCard.BackColor = Color.White;
        pnlEvidenceCard.Controls.Add(pnlLocalEvidenceSection);
        pnlEvidenceCard.Controls.Add(pnlServerEvidenceRow);
        pnlEvidenceCard.Controls.Add(lblEvidenceCardTitle);
        pnlEvidenceCard.Dock = DockStyle.Top;
        pnlEvidenceCard.Location = new Point(12, 560);
        pnlEvidenceCard.Margin = new Padding(0, 0, 0, 12);
        pnlEvidenceCard.Name = "pnlEvidenceCard";
        pnlEvidenceCard.Padding = new Padding(16, 12, 16, 12);
        pnlEvidenceCard.Size = new Size(959, 191);
        pnlEvidenceCard.TabIndex = 0;
        // 
        // pnlLocalEvidenceSection
        // 
        pnlLocalEvidenceSection.AutoSize = true;
        pnlLocalEvidenceSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLocalEvidenceSection.Controls.Add(lblLocalPdfStatus);
        pnlLocalEvidenceSection.Controls.Add(flpLocalEvidenceButtons);
        pnlLocalEvidenceSection.Controls.Add(lblLocalEvidenceTitle);
        pnlLocalEvidenceSection.Dock = DockStyle.Top;
        pnlLocalEvidenceSection.Location = new Point(16, 85);
        pnlLocalEvidenceSection.Name = "pnlLocalEvidenceSection";
        pnlLocalEvidenceSection.Padding = new Padding(0, 8, 0, 0);
        pnlLocalEvidenceSection.Size = new Size(927, 94);
        pnlLocalEvidenceSection.TabIndex = 0;
        // 
        // lblLocalPdfStatus
        // 
        lblLocalPdfStatus.AutoSize = true;
        lblLocalPdfStatus.Dock = DockStyle.Top;
        lblLocalPdfStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblLocalPdfStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblLocalPdfStatus.Location = new Point(0, 70);
        lblLocalPdfStatus.Name = "lblLocalPdfStatus";
        lblLocalPdfStatus.Padding = new Padding(0, 4, 0, 0);
        lblLocalPdfStatus.Size = new Size(152, 24);
        lblLocalPdfStatus.TabIndex = 0;
        lblLocalPdfStatus.Text = "Chưa chọn file trên máy.";
        lblLocalPdfStatus.UseMnemonic = false;
        // 
        // flpLocalEvidenceButtons
        // 
        flpLocalEvidenceButtons.AutoSize = true;
        flpLocalEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpLocalEvidenceButtons.Controls.Add(btnBrowseLocalPdf);
        flpLocalEvidenceButtons.Controls.Add(btnClearLocalPdf);
        flpLocalEvidenceButtons.Dock = DockStyle.Top;
        flpLocalEvidenceButtons.Location = new Point(0, 32);
        flpLocalEvidenceButtons.Name = "flpLocalEvidenceButtons";
        flpLocalEvidenceButtons.Size = new Size(927, 38);
        flpLocalEvidenceButtons.TabIndex = 1;
        flpLocalEvidenceButtons.WrapContents = false;
        // 
        // btnBrowseLocalPdf
        // 
        btnBrowseLocalPdf.AutoSize = true;
        btnBrowseLocalPdf.BackColor = Color.FromArgb(224, 242, 254);
        btnBrowseLocalPdf.FlatAppearance.BorderSize = 0;
        btnBrowseLocalPdf.FlatStyle = FlatStyle.Flat;
        btnBrowseLocalPdf.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnBrowseLocalPdf.ForeColor = Color.FromArgb(3, 105, 161);
        btnBrowseLocalPdf.Location = new Point(0, 0);
        btnBrowseLocalPdf.Margin = new Padding(0, 0, 8, 0);
        btnBrowseLocalPdf.Name = "btnBrowseLocalPdf";
        btnBrowseLocalPdf.Padding = new Padding(12, 4, 12, 4);
        btnBrowseLocalPdf.Size = new Size(149, 38);
        btnBrowseLocalPdf.TabIndex = 0;
        btnBrowseLocalPdf.Text = "Chọn file PDF...";
        btnBrowseLocalPdf.UseConfiguredColors = false;
        btnBrowseLocalPdf.UseMnemonic = false;
        btnBrowseLocalPdf.UseVisualStyleBackColor = false;
        // 
        // btnClearLocalPdf
        // 
        btnClearLocalPdf.AutoSize = true;
        btnClearLocalPdf.BackColor = Color.FromArgb(241, 245, 249);
        btnClearLocalPdf.FlatAppearance.BorderSize = 0;
        btnClearLocalPdf.FlatStyle = FlatStyle.Flat;
        btnClearLocalPdf.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnClearLocalPdf.ForeColor = Color.FromArgb(71, 85, 105);
        btnClearLocalPdf.Location = new Point(157, 0);
        btnClearLocalPdf.Margin = new Padding(0);
        btnClearLocalPdf.Name = "btnClearLocalPdf";
        btnClearLocalPdf.Padding = new Padding(10, 4, 10, 4);
        btnClearLocalPdf.Size = new Size(96, 38);
        btnClearLocalPdf.TabIndex = 1;
        btnClearLocalPdf.Text = "Bỏ chọn";
        btnClearLocalPdf.UseConfiguredColors = false;
        btnClearLocalPdf.UseMnemonic = false;
        btnClearLocalPdf.UseVisualStyleBackColor = false;
        // 
        // lblLocalEvidenceTitle
        // 
        lblLocalEvidenceTitle.AutoSize = true;
        lblLocalEvidenceTitle.Dock = DockStyle.Top;
        lblLocalEvidenceTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblLocalEvidenceTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblLocalEvidenceTitle.Location = new Point(0, 8);
        lblLocalEvidenceTitle.Name = "lblLocalEvidenceTitle";
        lblLocalEvidenceTitle.Padding = new Padding(0, 0, 0, 4);
        lblLocalEvidenceTitle.Size = new Size(332, 24);
        lblLocalEvidenceTitle.TabIndex = 2;
        lblLocalEvidenceTitle.Text = "Chọn file PDF bằng chứng mới (tối đa 30 MB):";
        lblLocalEvidenceTitle.UseMnemonic = false;
        // 
        // pnlServerEvidenceRow
        // 
        pnlServerEvidenceRow.AutoSize = true;
        pnlServerEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlServerEvidenceRow.Controls.Add(flpEvidenceButtons);
        pnlServerEvidenceRow.Controls.Add(lblServerEvidenceInfo);
        pnlServerEvidenceRow.Dock = DockStyle.Top;
        pnlServerEvidenceRow.Location = new Point(16, 43);
        pnlServerEvidenceRow.MinimumSize = new Size(0, 42);
        pnlServerEvidenceRow.Name = "pnlServerEvidenceRow";
        pnlServerEvidenceRow.Padding = new Padding(0, 4, 0, 8);
        pnlServerEvidenceRow.Size = new Size(927, 42);
        pnlServerEvidenceRow.TabIndex = 1;
        // 
        // flpEvidenceButtons
        // 
        flpEvidenceButtons.AutoSize = true;
        flpEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpEvidenceButtons.Controls.Add(btnOpenFile);
        flpEvidenceButtons.Controls.Add(btnDownloadFile);
        flpEvidenceButtons.Dock = DockStyle.Right;
        flpEvidenceButtons.Location = new Point(735, 4);
        flpEvidenceButtons.Name = "flpEvidenceButtons";
        flpEvidenceButtons.Size = new Size(192, 30);
        flpEvidenceButtons.TabIndex = 0;
        flpEvidenceButtons.WrapContents = false;
        // 
        // btnOpenFile
        // 
        btnOpenFile.AutoSize = true;
        btnOpenFile.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenFile.FlatAppearance.BorderSize = 0;
        btnOpenFile.FlatStyle = FlatStyle.Flat;
        btnOpenFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnOpenFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFile.Location = new Point(0, 0);
        btnOpenFile.Margin = new Padding(0, 0, 6, 0);
        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Padding = new Padding(10, 4, 10, 4);
        btnOpenFile.Size = new Size(94, 38);
        btnOpenFile.TabIndex = 0;
        btnOpenFile.Text = "Mở PDF";
        btnOpenFile.UseConfiguredColors = false;
        btnOpenFile.UseMnemonic = false;
        btnOpenFile.UseVisualStyleBackColor = false;
        // 
        // btnDownloadFile
        // 
        btnDownloadFile.AutoSize = true;
        btnDownloadFile.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadFile.FlatAppearance.BorderSize = 0;
        btnDownloadFile.FlatStyle = FlatStyle.Flat;
        btnDownloadFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDownloadFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFile.Location = new Point(100, 0);
        btnDownloadFile.Margin = new Padding(0);
        btnDownloadFile.Name = "btnDownloadFile";
        btnDownloadFile.Padding = new Padding(10, 4, 10, 4);
        btnDownloadFile.Size = new Size(92, 38);
        btnDownloadFile.TabIndex = 1;
        btnDownloadFile.Text = "Tải PDF";
        btnDownloadFile.UseConfiguredColors = false;
        btnDownloadFile.UseMnemonic = false;
        btnDownloadFile.UseVisualStyleBackColor = false;
        // 
        // lblServerEvidenceInfo
        // 
        lblServerEvidenceInfo.Dock = DockStyle.Fill;
        lblServerEvidenceInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblServerEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblServerEvidenceInfo.Location = new Point(0, 4);
        lblServerEvidenceInfo.Name = "lblServerEvidenceInfo";
        lblServerEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblServerEvidenceInfo.Size = new Size(927, 30);
        lblServerEvidenceInfo.TabIndex = 1;
        lblServerEvidenceInfo.Text = "Chưa có file bằng chứng lưu trên hệ thống.";
        lblServerEvidenceInfo.UseMnemonic = false;
        // 
        // lblEvidenceCardTitle
        // 
        lblEvidenceCardTitle.AutoSize = true;
        lblEvidenceCardTitle.Dock = DockStyle.Top;
        lblEvidenceCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEvidenceCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblEvidenceCardTitle.Location = new Point(16, 12);
        lblEvidenceCardTitle.Name = "lblEvidenceCardTitle";
        lblEvidenceCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblEvidenceCardTitle.Size = new Size(441, 31);
        lblEvidenceCardTitle.TabIndex = 2;
        lblEvidenceCardTitle.Text = "File bằng chứng nguồn tiếp nhận (PDF tối đa 30 MB):";
        lblEvidenceCardTitle.UseMnemonic = false;
        // 
        // pnlReporterCard
        // 
        pnlReporterCard.AutoSize = true;
        pnlReporterCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReporterCard.BackColor = Color.White;
        pnlReporterCard.Controls.Add(pnlReportFooter);
        pnlReporterCard.Controls.Add(txtReportContent);
        pnlReporterCard.Controls.Add(lblReportContentTitle);
        pnlReporterCard.Controls.Add(txtContactInfo);
        pnlReporterCard.Controls.Add(lblContactInfoTitle);
        pnlReporterCard.Controls.Add(txtReporterName);
        pnlReporterCard.Controls.Add(lblReporterNameTitle);
        pnlReporterCard.Controls.Add(lblReporterCardTitle);
        pnlReporterCard.Dock = DockStyle.Top;
        pnlReporterCard.Location = new Point(12, 299);
        pnlReporterCard.Margin = new Padding(0, 0, 0, 12);
        pnlReporterCard.Name = "pnlReporterCard";
        pnlReporterCard.Padding = new Padding(16, 12, 16, 12);
        pnlReporterCard.Size = new Size(959, 261);
        pnlReporterCard.TabIndex = 1;
        // 
        // pnlReportFooter
        // 
        pnlReportFooter.AutoSize = true;
        pnlReportFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReportFooter.Controls.Add(lblReportCounter);
        pnlReportFooter.Dock = DockStyle.Top;
        pnlReportFooter.Location = new Point(16, 249);
        pnlReportFooter.Name = "pnlReportFooter";
        pnlReportFooter.Size = new Size(927, 0);
        pnlReportFooter.TabIndex = 0;
        // 
        // lblReportCounter
        // 
        lblReportCounter.AutoSize = true;
        lblReportCounter.Dock = DockStyle.Right;
        lblReportCounter.Font = new Font("Segoe UI", 8F);
        lblReportCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblReportCounter.Location = new Point(830, 0);
        lblReportCounter.Name = "lblReportCounter";
        lblReportCounter.Padding = new Padding(0, 2, 0, 4);
        lblReportCounter.Size = new Size(97, 25);
        lblReportCounter.TabIndex = 0;
        lblReportCounter.Text = "0 / 4000 ký tự";
        lblReportCounter.Visible = false;
        lblReportCounter.UseMnemonic = false;
        // 
        // txtReportContent
        // 
        txtReportContent.Dock = DockStyle.Top;
        txtReportContent.Font = new Font("Segoe UI", 9F);
        txtReportContent.Location = new Point(16, 189);
        txtReportContent.Multiline = true;
        txtReportContent.Name = "txtReportContent";
        txtReportContent.ScrollBars = ScrollBars.Vertical;
        txtReportContent.Size = new Size(927, 60);
        txtReportContent.TabIndex = 1;
        // 
        // lblReportContentTitle
        // 
        lblReportContentTitle.AutoSize = true;
        lblReportContentTitle.Dock = DockStyle.Top;
        lblReportContentTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblReportContentTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblReportContentTitle.Location = new Point(16, 157);
        lblReportContentTitle.Name = "lblReportContentTitle";
        lblReportContentTitle.Padding = new Padding(0, 8, 0, 4);
        lblReportContentTitle.Size = new Size(403, 32);
        lblReportContentTitle.TabIndex = 2;
        lblReportContentTitle.Text = "Nội dung phản ánh / khiếu nại chi tiết:";
        lblReportContentTitle.UseMnemonic = false;
        // 
        // txtContactInfo
        // 
        txtContactInfo.Dock = DockStyle.Top;
        txtContactInfo.Font = new Font("Segoe UI", 9F);
        txtContactInfo.Location = new Point(16, 130);
        txtContactInfo.Name = "txtContactInfo";
        txtContactInfo.Size = new Size(927, 27);
        txtContactInfo.TabIndex = 3;
        // 
        // lblContactInfoTitle
        // 
        lblContactInfoTitle.AutoSize = true;
        lblContactInfoTitle.Dock = DockStyle.Top;
        lblContactInfoTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblContactInfoTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblContactInfoTitle.Location = new Point(16, 98);
        lblContactInfoTitle.Name = "lblContactInfoTitle";
        lblContactInfoTitle.Padding = new Padding(0, 8, 0, 4);
        lblContactInfoTitle.Size = new Size(392, 32);
        lblContactInfoTitle.TabIndex = 4;
        lblContactInfoTitle.Text = "Thông tin liên hệ:";
        lblContactInfoTitle.UseMnemonic = false;
        // 
        // txtReporterName
        // 
        txtReporterName.Dock = DockStyle.Top;
        txtReporterName.Font = new Font("Segoe UI", 9F);
        txtReporterName.Location = new Point(16, 71);
        txtReporterName.Name = "txtReporterName";
        txtReporterName.Size = new Size(927, 27);
        txtReporterName.TabIndex = 5;
        // 
        // lblReporterNameTitle
        // 
        lblReporterNameTitle.AutoSize = true;
        lblReporterNameTitle.Dock = DockStyle.Top;
        lblReporterNameTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblReporterNameTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblReporterNameTitle.Location = new Point(16, 43);
        lblReporterNameTitle.Name = "lblReporterNameTitle";
        lblReporterNameTitle.Padding = new Padding(0, 4, 0, 4);
        lblReporterNameTitle.Size = new Size(361, 28);
        lblReporterNameTitle.TabIndex = 6;
        lblReporterNameTitle.Text = "Người hoặc đơn vị phản ánh:";
        lblReporterNameTitle.UseMnemonic = false;
        // 
        // lblReporterCardTitle
        // 
        lblReporterCardTitle.AutoSize = true;
        lblReporterCardTitle.Dock = DockStyle.Top;
        lblReporterCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblReporterCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblReporterCardTitle.Location = new Point(16, 12);
        lblReporterCardTitle.Name = "lblReporterCardTitle";
        lblReporterCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblReporterCardTitle.Size = new Size(372, 31);
        lblReporterCardTitle.TabIndex = 7;
        lblReporterCardTitle.Text = "Thông tin nguồn phản ánh / người khiếu nại:";
        lblReporterCardTitle.UseMnemonic = false;
        // 
        // pnlSourceCard
        // 
        pnlSourceCard.AutoSize = true;
        pnlSourceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSourceCard.BackColor = Color.White;
        pnlSourceCard.Controls.Add(cboDecisions);
        pnlSourceCard.Controls.Add(lblDecisionsTitle);
        pnlSourceCard.Controls.Add(dgvAuthors);
        pnlSourceCard.Controls.Add(lblAuthorsTitle);
        pnlSourceCard.Controls.Add(tblSourceMeta);
        pnlSourceCard.Controls.Add(lblSourceCardTitle);
        pnlSourceCard.Dock = DockStyle.Top;
        pnlSourceCard.Location = new Point(12, 12);
        pnlSourceCard.Margin = new Padding(0, 0, 0, 12);
        pnlSourceCard.Name = "pnlSourceCard";
        pnlSourceCard.Padding = new Padding(16, 12, 16, 12);
        pnlSourceCard.Size = new Size(959, 287);
        pnlSourceCard.TabIndex = 2;
        // 
        // cboDecisions
        // 
        cboDecisions.Dock = DockStyle.Top;
        cboDecisions.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDecisions.Font = new Font("Segoe UI", 9F);
        cboDecisions.Location = new Point(16, 247);
        cboDecisions.Name = "cboDecisions";
        cboDecisions.Size = new Size(927, 28);
        cboDecisions.TabIndex = 0;
        // 
        // lblDecisionsTitle
        // 
        lblDecisionsTitle.AutoSize = true;
        lblDecisionsTitle.Dock = DockStyle.Top;
        lblDecisionsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDecisionsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblDecisionsTitle.Location = new Point(16, 215);
        lblDecisionsTitle.Name = "lblDecisionsTitle";
        lblDecisionsTitle.Padding = new Padding(0, 8, 0, 4);
        lblDecisionsTitle.Size = new Size(509, 32);
        lblDecisionsTitle.TabIndex = 1;
        lblDecisionsTitle.Text = "Quyết định bị khiếu nại:";
        lblDecisionsTitle.UseMnemonic = false;
        // 
        // dgvAuthors
        // 
        dgvAuthors.AllowUserToAddRows = false;
        dgvAuthors.AllowUserToDeleteRows = false;
        dgvAuthors.BackgroundColor = Color.White;
        dgvAuthors.ColumnHeadersHeight = 29;
        dgvAuthors.Columns.AddRange(new DataGridViewColumn[] { colAuthorName, colAuthorEmail });
        dgvAuthors.Dock = DockStyle.Top;
        dgvAuthors.Location = new Point(16, 115);
        dgvAuthors.Name = "dgvAuthors";
        dgvAuthors.ReadOnly = true;
        dgvAuthors.RowHeadersVisible = false;
        dgvAuthors.RowHeadersWidth = 51;
        dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuthors.Size = new Size(927, 100);
        dgvAuthors.TabIndex = 2;
        // 
        // colAuthorName
        // 
        colAuthorName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAuthorName.FillWeight = 50F;
        colAuthorName.HeaderText = "Họ và tên";
        colAuthorName.MinimumWidth = 6;
        colAuthorName.Name = "colAuthorName";
        colAuthorName.ReadOnly = true;
        // 
        // colAuthorEmail
        // 
        colAuthorEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colAuthorEmail.FillWeight = 50F;
        colAuthorEmail.HeaderText = "Email";
        colAuthorEmail.MinimumWidth = 6;
        colAuthorEmail.Name = "colAuthorEmail";
        colAuthorEmail.ReadOnly = true;
        // 
        // lblAuthorsTitle
        // 
        lblAuthorsTitle.AutoSize = true;
        lblAuthorsTitle.Dock = DockStyle.Top;
        lblAuthorsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAuthorsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAuthorsTitle.Location = new Point(16, 83);
        lblAuthorsTitle.Name = "lblAuthorsTitle";
        lblAuthorsTitle.Padding = new Padding(0, 8, 0, 4);
        lblAuthorsTitle.Size = new Size(445, 32);
        lblAuthorsTitle.TabIndex = 3;
        lblAuthorsTitle.Text = "Tác giả bài báo:";
        lblAuthorsTitle.UseMnemonic = false;
        // 
        // tblSourceMeta
        // 
        tblSourceMeta.AutoSize = true;
        tblSourceMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblSourceMeta.ColumnCount = 2;
        tblSourceMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblSourceMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSourceMeta.Controls.Add(lblMetaArticleStatusTitle, 0, 0);
        tblSourceMeta.Controls.Add(lblMetaArticleStatusValue, 1, 0);
        tblSourceMeta.Controls.Add(lblMetaSourceRevisionTitle, 0, 1);
        tblSourceMeta.Controls.Add(lblMetaSourceRevisionValue, 1, 1);
        tblSourceMeta.Dock = DockStyle.Top;
        tblSourceMeta.Location = new Point(16, 43);
        tblSourceMeta.Name = "tblSourceMeta";
        tblSourceMeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tblSourceMeta.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tblSourceMeta.Size = new Size(927, 40);
        tblSourceMeta.TabIndex = 4;
        // 
        // lblMetaArticleStatusTitle
        // 
        lblMetaArticleStatusTitle.AutoSize = true;
        lblMetaArticleStatusTitle.Dock = DockStyle.Top;
        lblMetaArticleStatusTitle.Font = new Font("Segoe UI", 9F);
        lblMetaArticleStatusTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaArticleStatusTitle.Location = new Point(3, 0);
        lblMetaArticleStatusTitle.Name = "lblMetaArticleStatusTitle";
        lblMetaArticleStatusTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaArticleStatusTitle.Size = new Size(174, 20);
        lblMetaArticleStatusTitle.TabIndex = 0;
        lblMetaArticleStatusTitle.Text = "Tiến trình bài:";
        lblMetaArticleStatusTitle.UseMnemonic = false;
        // 
        // lblMetaArticleStatusValue
        // 
        lblMetaArticleStatusValue.AutoSize = true;
        lblMetaArticleStatusValue.Dock = DockStyle.Top;
        lblMetaArticleStatusValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaArticleStatusValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaArticleStatusValue.Location = new Point(183, 0);
        lblMetaArticleStatusValue.Name = "lblMetaArticleStatusValue";
        lblMetaArticleStatusValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaArticleStatusValue.Size = new Size(741, 20);
        lblMetaArticleStatusValue.TabIndex = 1;
        lblMetaArticleStatusValue.Text = "—";
        lblMetaArticleStatusValue.UseMnemonic = false;
        // 
        // lblMetaSourceRevisionTitle
        // 
        lblMetaSourceRevisionTitle.AutoSize = true;
        lblMetaSourceRevisionTitle.Dock = DockStyle.Top;
        lblMetaSourceRevisionTitle.Font = new Font("Segoe UI", 9F);
        lblMetaSourceRevisionTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaSourceRevisionTitle.Location = new Point(3, 20);
        lblMetaSourceRevisionTitle.Name = "lblMetaSourceRevisionTitle";
        lblMetaSourceRevisionTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaSourceRevisionTitle.Size = new Size(174, 20);
        lblMetaSourceRevisionTitle.TabIndex = 2;
        lblMetaSourceRevisionTitle.Text = "Đối chiếu bài gốc:";
        lblMetaSourceRevisionTitle.UseMnemonic = false;
        // 
        // lblMetaSourceRevisionValue
        // 
        lblMetaSourceRevisionValue.AutoSize = true;
        lblMetaSourceRevisionValue.Dock = DockStyle.Top;
        lblMetaSourceRevisionValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMetaSourceRevisionValue.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblMetaSourceRevisionValue.Location = new Point(183, 20);
        lblMetaSourceRevisionValue.Name = "lblMetaSourceRevisionValue";
        lblMetaSourceRevisionValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaSourceRevisionValue.Size = new Size(741, 20);
        lblMetaSourceRevisionValue.TabIndex = 3;
        lblMetaSourceRevisionValue.Text = "Khớp bài hiện tại";
        lblMetaSourceRevisionValue.UseMnemonic = false;
        // 
        // lblSourceCardTitle
        // 
        lblSourceCardTitle.AutoSize = true;
        lblSourceCardTitle.Dock = DockStyle.Top;
        lblSourceCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSourceCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblSourceCardTitle.Location = new Point(16, 12);
        lblSourceCardTitle.Name = "lblSourceCardTitle";
        lblSourceCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblSourceCardTitle.Size = new Size(382, 31);
        lblSourceCardTitle.TabIndex = 5;
        lblSourceCardTitle.Text = "Nguồn bài báo & Các quyết định đã ban hành:";
        lblSourceCardTitle.UseMnemonic = false;
        // 
        // tabVerification
        // 
        tabVerification.Controls.Add(pnlVerificationScroll);
        tabVerification.Location = new Point(4, 30);
        tabVerification.Name = "tabVerification";
        tabVerification.Size = new Size(1004, 419);
        tabVerification.TabIndex = 1;
        // 
        // pnlVerificationScroll
        // 
        pnlVerificationScroll.AutoScroll = true;
        pnlVerificationScroll.Controls.Add(pnlActionCard);
        pnlVerificationScroll.Controls.Add(pnlAuthorityCard);
        pnlVerificationScroll.Controls.Add(pnlImplicatedCard);
        pnlVerificationScroll.Controls.Add(pnlClassificationCard);
        pnlVerificationScroll.Dock = DockStyle.Fill;
        pnlVerificationScroll.Location = new Point(0, 0);
        pnlVerificationScroll.Name = "pnlVerificationScroll";
        pnlVerificationScroll.Padding = new Padding(12);
        pnlVerificationScroll.Size = new Size(1004, 419);
        pnlVerificationScroll.TabIndex = 0;
        // 
        // pnlActionCard
        // 
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Controls.Add(chkAcknowledged);
        pnlActionCard.Controls.Add(pnlNotesSection);
        pnlActionCard.Controls.Add(pnlAssessmentSection);
        pnlActionCard.Controls.Add(flpActionRadios);
        pnlActionCard.Controls.Add(lblActionCardTitle);
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.Location = new Point(12, 489);
        pnlActionCard.Margin = new Padding(0, 0, 0, 12);
        pnlActionCard.Name = "pnlActionCard";
        pnlActionCard.Padding = new Padding(16, 12, 16, 12);
        pnlActionCard.Size = new Size(959, 395);
        pnlActionCard.TabIndex = 0;
        // 
        // chkAcknowledged
        // 
        chkAcknowledged.AutoSize = true;
        chkAcknowledged.Dock = DockStyle.Top;
        chkAcknowledged.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        chkAcknowledged.ForeColor = Color.FromArgb(30, 41, 59);
        chkAcknowledged.Location = new Point(16, 347);
        chkAcknowledged.Name = "chkAcknowledged";
        chkAcknowledged.Padding = new Padding(0, 8, 0, 4);
        chkAcknowledged.Size = new Size(927, 36);
        chkAcknowledged.TabIndex = 0;
        chkAcknowledged.Text = "Tôi đã đối chiếu bài gốc, tài liệu và kiểm tra tính độc lập của người tiếp nhận";
        chkAcknowledged.UseMnemonic = false;
        // 
        // pnlNotesSection
        // 
        pnlNotesSection.AutoSize = true;
        pnlNotesSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNotesSection.Controls.Add(pnlNoteFooter);
        pnlNotesSection.Controls.Add(txtAssessNote);
        pnlNotesSection.Controls.Add(txtSubmitNote);
        pnlNotesSection.Controls.Add(txtSaveNote);
        pnlNotesSection.Controls.Add(lblNoteTitle);
        pnlNotesSection.Dock = DockStyle.Top;
        pnlNotesSection.Location = new Point(16, 143);
        pnlNotesSection.Name = "pnlNotesSection";
        pnlNotesSection.Padding = new Padding(0, 4, 0, 4);
        pnlNotesSection.Size = new Size(927, 204);
        pnlNotesSection.TabIndex = 1;
        // 
        // pnlNoteFooter
        // 
        pnlNoteFooter.AutoSize = true;
        pnlNoteFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoteFooter.Controls.Add(lblNoteCounter);
        pnlNoteFooter.Dock = DockStyle.Top;
        pnlNoteFooter.Location = new Point(0, 200);
        pnlNoteFooter.Name = "pnlNoteFooter";
        pnlNoteFooter.Size = new Size(927, 0);
        pnlNoteFooter.TabIndex = 0;
        // 
        // lblNoteCounter
        // 
        lblNoteCounter.AutoSize = true;
        lblNoteCounter.Dock = DockStyle.Right;
        lblNoteCounter.Font = new Font("Segoe UI", 8F);
        lblNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblNoteCounter.Location = new Point(830, 0);
        lblNoteCounter.Name = "lblNoteCounter";
        lblNoteCounter.Padding = new Padding(0, 2, 0, 4);
        lblNoteCounter.Size = new Size(97, 25);
        lblNoteCounter.TabIndex = 0;
        lblNoteCounter.Text = "0 / 4000 ký tự";
        lblNoteCounter.Visible = false;
        lblNoteCounter.UseMnemonic = false;
        // 
        // txtAssessNote
        // 
        txtAssessNote.Dock = DockStyle.Top;
        txtAssessNote.Font = new Font("Segoe UI", 9F);
        txtAssessNote.Location = new Point(0, 144);
        txtAssessNote.Multiline = true;
        txtAssessNote.Name = "txtAssessNote";
        txtAssessNote.ScrollBars = ScrollBars.Vertical;
        txtAssessNote.Size = new Size(927, 56);
        txtAssessNote.TabIndex = 1;
        // 
        // txtSubmitNote
        // 
        txtSubmitNote.Dock = DockStyle.Top;
        txtSubmitNote.Font = new Font("Segoe UI", 9F);
        txtSubmitNote.Location = new Point(0, 88);
        txtSubmitNote.Multiline = true;
        txtSubmitNote.Name = "txtSubmitNote";
        txtSubmitNote.ScrollBars = ScrollBars.Vertical;
        txtSubmitNote.Size = new Size(927, 56);
        txtSubmitNote.TabIndex = 2;
        // 
        // txtSaveNote
        // 
        txtSaveNote.Dock = DockStyle.Top;
        txtSaveNote.Font = new Font("Segoe UI", 9F);
        txtSaveNote.Location = new Point(0, 32);
        txtSaveNote.Multiline = true;
        txtSaveNote.Name = "txtSaveNote";
        txtSaveNote.ScrollBars = ScrollBars.Vertical;
        txtSaveNote.Size = new Size(927, 56);
        txtSaveNote.TabIndex = 3;
        // 
        // lblNoteTitle
        // 
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoteTitle.Location = new Point(0, 4);
        lblNoteTitle.Name = "lblNoteTitle";
        lblNoteTitle.Padding = new Padding(0, 4, 0, 4);
        lblNoteTitle.Size = new Size(254, 28);
        lblNoteTitle.TabIndex = 4;
        lblNoteTitle.Text = "Căn cứ / Ghi chú:";
        lblNoteTitle.UseMnemonic = false;
        // 
        // pnlAssessmentSection
        // 
        pnlAssessmentSection.AutoSize = true;
        pnlAssessmentSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAssessmentSection.Controls.Add(cboAssessment);
        pnlAssessmentSection.Controls.Add(lblAssessmentTitle);
        pnlAssessmentSection.Dock = DockStyle.Top;
        pnlAssessmentSection.Location = new Point(16, 79);
        pnlAssessmentSection.Name = "pnlAssessmentSection";
        pnlAssessmentSection.Padding = new Padding(0, 0, 0, 8);
        pnlAssessmentSection.Size = new Size(927, 64);
        pnlAssessmentSection.TabIndex = 2;
        // 
        // cboAssessment
        // 
        cboAssessment.Dock = DockStyle.Top;
        cboAssessment.Font = new Font("Segoe UI", 9F);
        cboAssessment.Location = new Point(0, 28);
        cboAssessment.Name = "cboAssessment";
        cboAssessment.Size = new Size(927, 28);
        cboAssessment.TabIndex = 0;
        // 
        // lblAssessmentTitle
        // 
        lblAssessmentTitle.AutoSize = true;
        lblAssessmentTitle.Dock = DockStyle.Top;
        lblAssessmentTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAssessmentTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAssessmentTitle.Location = new Point(0, 0);
        lblAssessmentTitle.Name = "lblAssessmentTitle";
        lblAssessmentTitle.Padding = new Padding(0, 4, 0, 4);
        lblAssessmentTitle.Size = new Size(295, 28);
        lblAssessmentTitle.TabIndex = 1;
        lblAssessmentTitle.Text = "Hướng thẩm tra & xử lý của Tổng biên tập độc lập:";
        lblAssessmentTitle.UseMnemonic = false;
        // 
        // flpActionRadios
        // 
        flpActionRadios.AutoSize = true;
        flpActionRadios.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActionRadios.Controls.Add(radSave);
        flpActionRadios.Controls.Add(radSubmit);
        flpActionRadios.Controls.Add(radReturn);
        flpActionRadios.Controls.Add(radAssess);
        flpActionRadios.Dock = DockStyle.Top;
        flpActionRadios.Location = new Point(16, 43);
        flpActionRadios.Name = "flpActionRadios";
        flpActionRadios.Padding = new Padding(0, 0, 0, 12);
        flpActionRadios.Size = new Size(927, 36);
        flpActionRadios.TabIndex = 3;
        // 
        // radSave
        // 
        radSave.AutoSize = true;
        radSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radSave.ForeColor = Color.FromArgb(3, 105, 161);
        radSave.Location = new Point(0, 0);
        radSave.Margin = new Padding(0, 0, 16, 0);
        radSave.Name = "radSave";
        radSave.Size = new Size(186, 24);
        radSave.TabIndex = 0;
        radSave.Text = "Lưu hồ sơ bằng chứng";
        radSave.UseMnemonic = false;
        // 
        // radSubmit
        // 
        radSubmit.AutoSize = true;
        radSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radSubmit.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radSubmit.Location = new Point(202, 0);
        radSubmit.Margin = new Padding(0, 0, 16, 0);
        radSubmit.Name = "radSubmit";
        radSubmit.Size = new Size(152, 24);
        radSubmit.TabIndex = 1;
        radSubmit.Text = "Trình Tổng biên tập độc lập";
        radSubmit.UseMnemonic = false;
        // 
        // radReturn
        // 
        radReturn.AutoSize = true;
        radReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radReturn.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radReturn.Location = new Point(370, 0);
        radReturn.Margin = new Padding(0, 0, 16, 0);
        radReturn.Name = "radReturn";
        radReturn.Size = new Size(145, 24);
        radReturn.TabIndex = 2;
        radReturn.Text = "Trả Biên tập viên bổ sung";
        radReturn.UseMnemonic = false;
        // 
        // radAssess
        // 
        radAssess.AutoSize = true;
        radAssess.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radAssess.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        radAssess.Location = new Point(531, 0);
        radAssess.Margin = new Padding(0);
        radAssess.Name = "radAssess";
        radAssess.Size = new Size(208, 24);
        radAssess.TabIndex = 3;
        radAssess.Text = "Ghi nhận hướng thẩm tra";
        radAssess.UseMnemonic = false;
        // 
        // lblActionCardTitle
        // 
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionCardTitle.Location = new Point(16, 12);
        lblActionCardTitle.Name = "lblActionCardTitle";
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionCardTitle.Size = new Size(235, 31);
        lblActionCardTitle.TabIndex = 4;
        lblActionCardTitle.Text = "Cách xử lý phản ánh:";
        lblActionCardTitle.UseMnemonic = false;
        // 
        // pnlAuthorityCard
        // 
        pnlAuthorityCard.AutoSize = true;
        pnlAuthorityCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorityCard.BackColor = Color.White;
        pnlAuthorityCard.Controls.Add(lblAuthorityStatus);
        pnlAuthorityCard.Controls.Add(cboAuthorities);
        pnlAuthorityCard.Controls.Add(lblAuthorityTitle);
        pnlAuthorityCard.Dock = DockStyle.Top;
        pnlAuthorityCard.Location = new Point(12, 384);
        pnlAuthorityCard.Margin = new Padding(0, 0, 0, 12);
        pnlAuthorityCard.Name = "pnlAuthorityCard";
        pnlAuthorityCard.Padding = new Padding(16, 12, 16, 12);
        pnlAuthorityCard.Size = new Size(959, 105);
        pnlAuthorityCard.TabIndex = 1;
        // 
        // lblAuthorityStatus
        // 
        lblAuthorityStatus.AutoSize = true;
        lblAuthorityStatus.Dock = DockStyle.Top;
        lblAuthorityStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblAuthorityStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblAuthorityStatus.Location = new Point(16, 69);
        lblAuthorityStatus.Name = "lblAuthorityStatus";
        lblAuthorityStatus.Padding = new Padding(0, 4, 0, 0);
        lblAuthorityStatus.Size = new Size(24, 24);
        lblAuthorityStatus.TabIndex = 0;
        lblAuthorityStatus.Text = "—";
        lblAuthorityStatus.UseMnemonic = false;
        // 
        // cboAuthorities
        // 
        cboAuthorities.Dock = DockStyle.Top;
        cboAuthorities.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAuthorities.Font = new Font("Segoe UI", 9F);
        cboAuthorities.Location = new Point(16, 41);
        cboAuthorities.Name = "cboAuthorities";
        cboAuthorities.Size = new Size(927, 28);
        cboAuthorities.TabIndex = 1;
        // 
        // lblAuthorityTitle
        // 
        lblAuthorityTitle.AutoSize = true;
        lblAuthorityTitle.Dock = DockStyle.Top;
        lblAuthorityTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAuthorityTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorityTitle.Location = new Point(16, 12);
        lblAuthorityTitle.Name = "lblAuthorityTitle";
        lblAuthorityTitle.Padding = new Padding(0, 0, 0, 6);
        lblAuthorityTitle.Size = new Size(352, 29);
        lblAuthorityTitle.TabIndex = 2;
        lblAuthorityTitle.Text = "Chỉ định Tổng biên tập độc lập thẩm định:";
        lblAuthorityTitle.UseMnemonic = false;
        // 
        // pnlImplicatedCard
        // 
        pnlImplicatedCard.AutoSize = true;
        pnlImplicatedCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlImplicatedCard.BackColor = Color.White;
        pnlImplicatedCard.Controls.Add(lblImplicatedHint);
        pnlImplicatedCard.Controls.Add(clbImplicated);
        pnlImplicatedCard.Controls.Add(lblImplicatedTitle);
        pnlImplicatedCard.Dock = DockStyle.Top;
        pnlImplicatedCard.Location = new Point(12, 215);
        pnlImplicatedCard.Margin = new Padding(0, 0, 0, 12);
        pnlImplicatedCard.Name = "pnlImplicatedCard";
        pnlImplicatedCard.Padding = new Padding(16, 12, 16, 12);
        pnlImplicatedCard.Size = new Size(959, 169);
        pnlImplicatedCard.TabIndex = 2;
        // 
        // lblImplicatedHint
        // 
        lblImplicatedHint.AutoSize = true;
        lblImplicatedHint.Dock = DockStyle.Top;
        lblImplicatedHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblImplicatedHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblImplicatedHint.Location = new Point(16, 133);
        lblImplicatedHint.Name = "lblImplicatedHint";
        lblImplicatedHint.Padding = new Padding(0, 4, 0, 0);
        lblImplicatedHint.Size = new Size(537, 24);
        lblImplicatedHint.TabIndex = 0;
        lblImplicatedHint.Text = "Lưu ý: Cá nhân được chọn sẽ tự động bị loại khỏi danh sách Tổng biên tập độc lập.";
        lblImplicatedHint.UseMnemonic = false;
        // 
        // clbImplicated
        // 
        clbImplicated.CheckOnClick = true;
        clbImplicated.Dock = DockStyle.Top;
        clbImplicated.Font = new Font("Segoe UI", 9F);
        clbImplicated.Location = new Point(16, 41);
        clbImplicated.Name = "clbImplicated";
        clbImplicated.Size = new Size(927, 92);
        clbImplicated.TabIndex = 1;
        // 
        // lblImplicatedTitle
        // 
        lblImplicatedTitle.AutoSize = true;
        lblImplicatedTitle.Dock = DockStyle.Top;
        lblImplicatedTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblImplicatedTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblImplicatedTitle.Location = new Point(16, 12);
        lblImplicatedTitle.Name = "lblImplicatedTitle";
        lblImplicatedTitle.Padding = new Padding(0, 0, 0, 6);
        lblImplicatedTitle.Size = new Size(446, 29);
        lblImplicatedTitle.TabIndex = 2;
        lblImplicatedTitle.Text = "Chọn người có liên quan đến phản ánh:";
        lblImplicatedTitle.UseMnemonic = false;
        // 
        // pnlClassificationCard
        // 
        pnlClassificationCard.AutoSize = true;
        pnlClassificationCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlClassificationCard.BackColor = Color.White;
        pnlClassificationCard.Controls.Add(pnlVerificationNoteFooter);
        pnlClassificationCard.Controls.Add(txtVerificationNote);
        pnlClassificationCard.Controls.Add(lblVerificationNoteTitle);
        pnlClassificationCard.Controls.Add(cboCaseType);
        pnlClassificationCard.Controls.Add(lblCaseTypeTitle);
        pnlClassificationCard.Controls.Add(lblClassificationCardTitle);
        pnlClassificationCard.Dock = DockStyle.Top;
        pnlClassificationCard.Location = new Point(12, 12);
        pnlClassificationCard.Margin = new Padding(0, 0, 0, 12);
        pnlClassificationCard.Name = "pnlClassificationCard";
        pnlClassificationCard.Padding = new Padding(16, 12, 16, 12);
        pnlClassificationCard.Size = new Size(959, 203);
        pnlClassificationCard.TabIndex = 3;
        // 
        // pnlVerificationNoteFooter
        // 
        pnlVerificationNoteFooter.AutoSize = true;
        pnlVerificationNoteFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlVerificationNoteFooter.Controls.Add(lblVerificationNoteCounter);
        pnlVerificationNoteFooter.Dock = DockStyle.Top;
        pnlVerificationNoteFooter.Location = new Point(16, 191);
        pnlVerificationNoteFooter.Name = "pnlVerificationNoteFooter";
        pnlVerificationNoteFooter.Size = new Size(927, 0);
        pnlVerificationNoteFooter.TabIndex = 0;
        // 
        // lblVerificationNoteCounter
        // 
        lblVerificationNoteCounter.AutoSize = true;
        lblVerificationNoteCounter.Dock = DockStyle.Right;
        lblVerificationNoteCounter.Font = new Font("Segoe UI", 8F);
        lblVerificationNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblVerificationNoteCounter.Location = new Point(830, 0);
        lblVerificationNoteCounter.Name = "lblVerificationNoteCounter";
        lblVerificationNoteCounter.Padding = new Padding(0, 2, 0, 4);
        lblVerificationNoteCounter.Size = new Size(97, 25);
        lblVerificationNoteCounter.TabIndex = 0;
        lblVerificationNoteCounter.Text = "0 / 4000 ký tự";
        lblVerificationNoteCounter.Visible = false;
        lblVerificationNoteCounter.UseMnemonic = false;
        // 
        // txtVerificationNote
        // 
        txtVerificationNote.Dock = DockStyle.Top;
        txtVerificationNote.Font = new Font("Segoe UI", 9F);
        txtVerificationNote.Location = new Point(16, 131);
        txtVerificationNote.Multiline = true;
        txtVerificationNote.Name = "txtVerificationNote";
        txtVerificationNote.ScrollBars = ScrollBars.Vertical;
        txtVerificationNote.Size = new Size(927, 60);
        txtVerificationNote.TabIndex = 1;
        // 
        // lblVerificationNoteTitle
        // 
        lblVerificationNoteTitle.AutoSize = true;
        lblVerificationNoteTitle.Dock = DockStyle.Top;
        lblVerificationNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblVerificationNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblVerificationNoteTitle.Location = new Point(16, 99);
        lblVerificationNoteTitle.Name = "lblVerificationNoteTitle";
        lblVerificationNoteTitle.Padding = new Padding(0, 8, 0, 4);
        lblVerificationNoteTitle.Size = new Size(388, 32);
        lblVerificationNoteTitle.TabIndex = 2;
        lblVerificationNoteTitle.Text = "Ghi nhận thẩm tra ban đầu của Biên tập viên:";
        lblVerificationNoteTitle.UseMnemonic = false;
        // 
        // cboCaseType
        // 
        cboCaseType.Dock = DockStyle.Top;
        cboCaseType.Font = new Font("Segoe UI", 9F);
        cboCaseType.Location = new Point(16, 71);
        cboCaseType.Name = "cboCaseType";
        cboCaseType.Size = new Size(927, 28);
        cboCaseType.TabIndex = 3;
        // 
        // lblCaseTypeTitle
        // 
        lblCaseTypeTitle.AutoSize = true;
        lblCaseTypeTitle.Dock = DockStyle.Top;
        lblCaseTypeTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCaseTypeTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblCaseTypeTitle.Location = new Point(16, 43);
        lblCaseTypeTitle.Name = "lblCaseTypeTitle";
        lblCaseTypeTitle.Padding = new Padding(0, 4, 0, 4);
        lblCaseTypeTitle.Size = new Size(129, 28);
        lblCaseTypeTitle.TabIndex = 4;
        lblCaseTypeTitle.Text = "Loại phản ánh:";
        lblCaseTypeTitle.UseMnemonic = false;
        // 
        // lblClassificationCardTitle
        // 
        lblClassificationCardTitle.AutoSize = true;
        lblClassificationCardTitle.Dock = DockStyle.Top;
        lblClassificationCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblClassificationCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblClassificationCardTitle.Location = new Point(16, 12);
        lblClassificationCardTitle.Name = "lblClassificationCardTitle";
        lblClassificationCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblClassificationCardTitle.Size = new Size(355, 31);
        lblClassificationCardTitle.TabIndex = 5;
        lblClassificationCardTitle.Text = "Loại phản ánh và kết quả kiểm tra của Biên tập viên:";
        lblClassificationCardTitle.UseMnemonic = false;
        // 
        // tabHistory
        // 
        tabHistory.Controls.Add(pnlHistorySplit);
        tabHistory.Location = new Point(4, 30);
        tabHistory.Name = "tabHistory";
        tabHistory.Size = new Size(1004, 419);
        tabHistory.TabIndex = 2;
        // 
        // pnlHistorySplit
        // 
        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Location = new Point(0, 0);
        pnlHistorySplit.Name = "pnlHistorySplit";
        pnlHistorySplit.Orientation = Orientation.Horizontal;
        // 
        // pnlHistorySplit.Panel1
        // 
        pnlHistorySplit.Panel1.Controls.Add(pnlActionsListCard);
        // 
        // pnlHistorySplit.Panel2
        // 
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);
        pnlHistorySplit.Size = new Size(1004, 419);
        pnlHistorySplit.SplitterDistance = 192;
        pnlHistorySplit.TabIndex = 0;
        // 
        // pnlActionsListCard
        // 
        pnlActionsListCard.BackColor = Color.White;
        pnlActionsListCard.Controls.Add(dgvActions);
        pnlActionsListCard.Controls.Add(lblActionsHeader);
        pnlActionsListCard.Dock = DockStyle.Fill;
        pnlActionsListCard.Location = new Point(0, 0);
        pnlActionsListCard.Name = "pnlActionsListCard";
        pnlActionsListCard.Padding = new Padding(12);
        pnlActionsListCard.Size = new Size(1004, 192);
        pnlActionsListCard.TabIndex = 0;
        // 
        // dgvActions
        // 
        dgvActions.AllowUserToAddRows = false;
        dgvActions.AllowUserToDeleteRows = false;
        dgvActions.BackgroundColor = Color.White;
        dgvActions.ColumnHeadersHeight = 29;
        dgvActions.Columns.AddRange(new DataGridViewColumn[] { colActAt, colActName, colActActor, colActRole, colActNote });
        dgvActions.Dock = DockStyle.Fill;
        dgvActions.Location = new Point(12, 41);
        dgvActions.Name = "dgvActions";
        dgvActions.ReadOnly = true;
        dgvActions.RowHeadersVisible = false;
        dgvActions.RowHeadersWidth = 51;
        dgvActions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvActions.Size = new Size(980, 139);
        dgvActions.TabIndex = 0;
        // 
        // colActAt
        // 
        colActAt.FillWeight = 24F;
        colActAt.HeaderText = "Thời điểm";
        colActAt.MinimumWidth = 6;
        colActAt.Name = "colActAt";
        colActAt.ReadOnly = true;
        colActAt.Width = 125;
        // 
        // colActName
        // 
        colActName.FillWeight = 22F;
        colActName.HeaderText = "Thao tác";
        colActName.MinimumWidth = 6;
        colActName.Name = "colActName";
        colActName.ReadOnly = true;
        colActName.Width = 125;
        // 
        // colActActor
        // 
        colActActor.FillWeight = 22F;
        colActActor.HeaderText = "Người thực hiện";
        colActActor.MinimumWidth = 6;
        colActActor.Name = "colActActor";
        colActActor.ReadOnly = true;
        colActActor.Width = 125;
        // 
        // colActRole
        // 
        colActRole.FillWeight = 12F;
        colActRole.HeaderText = "Vai trò";
        colActRole.MinimumWidth = 6;
        colActRole.Name = "colActRole";
        colActRole.ReadOnly = true;
        colActRole.Width = 125;
        // 
        // colActNote
        // 
        colActNote.FillWeight = 30F;
        colActNote.HeaderText = "Ghi chú";
        colActNote.MinimumWidth = 6;
        colActNote.Name = "colActNote";
        colActNote.ReadOnly = true;
        colActNote.Width = 125;
        // 
        // lblActionsHeader
        // 
        lblActionsHeader.AutoSize = true;
        lblActionsHeader.Dock = DockStyle.Top;
        lblActionsHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblActionsHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionsHeader.Location = new Point(12, 12);
        lblActionsHeader.Name = "lblActionsHeader";
        lblActionsHeader.Padding = new Padding(0, 0, 0, 8);
        lblActionsHeader.Size = new Size(312, 29);
        lblActionsHeader.TabIndex = 1;
        lblActionsHeader.Text = "Lịch sử quyết định và thao tác:";
        lblActionsHeader.UseMnemonic = false;
        // 
        // pnlHistoryDetailCard
        // 
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Controls.Add(pnlHistDetailScroll);
        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.Location = new Point(0, 0);
        pnlHistoryDetailCard.Name = "pnlHistoryDetailCard";
        pnlHistoryDetailCard.Padding = new Padding(12);
        pnlHistoryDetailCard.Size = new Size(1004, 223);
        pnlHistoryDetailCard.TabIndex = 0;
        // 
        // pnlHistDetailScroll
        // 
        pnlHistDetailScroll.AutoScroll = true;
        pnlHistDetailScroll.Controls.Add(dgvHistoryImplicated);
        pnlHistDetailScroll.Controls.Add(lblHistImplicatedTitle);
        pnlHistDetailScroll.Controls.Add(pnlHistEvidenceRow);
        pnlHistDetailScroll.Controls.Add(lblHistAssessment);
        pnlHistDetailScroll.Controls.Add(txtHistVerificationNote);
        pnlHistDetailScroll.Controls.Add(lblHistVerificationTitle);
        pnlHistDetailScroll.Controls.Add(txtHistReport);
        pnlHistDetailScroll.Controls.Add(lblHistReportTitle);
        pnlHistDetailScroll.Controls.Add(lblHistMetaInfo);
        pnlHistDetailScroll.Controls.Add(lblHistDetailTitle);
        pnlHistDetailScroll.Dock = DockStyle.Fill;
        pnlHistDetailScroll.Location = new Point(12, 12);
        pnlHistDetailScroll.Name = "pnlHistDetailScroll";
        pnlHistDetailScroll.Size = new Size(980, 199);
        pnlHistDetailScroll.TabIndex = 0;
        // 
        // dgvHistoryImplicated
        // 
        dgvHistoryImplicated.AllowUserToAddRows = false;
        dgvHistoryImplicated.AllowUserToDeleteRows = false;
        dgvHistoryImplicated.BackgroundColor = Color.White;
        dgvHistoryImplicated.ColumnHeadersHeight = 29;
        dgvHistoryImplicated.Columns.AddRange(new DataGridViewColumn[] { colHistImpName, colHistImpEmail });
        dgvHistoryImplicated.Dock = DockStyle.Top;
        dgvHistoryImplicated.Location = new Point(0, 317);
        dgvHistoryImplicated.Name = "dgvHistoryImplicated";
        dgvHistoryImplicated.ReadOnly = true;
        dgvHistoryImplicated.RowHeadersVisible = false;
        dgvHistoryImplicated.RowHeadersWidth = 51;
        dgvHistoryImplicated.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistoryImplicated.Size = new Size(959, 80);
        dgvHistoryImplicated.TabIndex = 0;
        // 
        // colHistImpName
        // 
        colHistImpName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistImpName.FillWeight = 50F;
        colHistImpName.HeaderText = "Họ và tên";
        colHistImpName.MinimumWidth = 6;
        colHistImpName.Name = "colHistImpName";
        colHistImpName.ReadOnly = true;
        // 
        // colHistImpEmail
        // 
        colHistImpEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistImpEmail.FillWeight = 50F;
        colHistImpEmail.HeaderText = "Email";
        colHistImpEmail.MinimumWidth = 6;
        colHistImpEmail.Name = "colHistImpEmail";
        colHistImpEmail.ReadOnly = true;
        // 
        // lblHistImplicatedTitle
        // 
        lblHistImplicatedTitle.AutoSize = true;
        lblHistImplicatedTitle.Dock = DockStyle.Top;
        lblHistImplicatedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHistImplicatedTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistImplicatedTitle.Location = new Point(0, 287);
        lblHistImplicatedTitle.Name = "lblHistImplicatedTitle";
        lblHistImplicatedTitle.Padding = new Padding(0, 6, 0, 4);
        lblHistImplicatedTitle.Size = new Size(244, 30);
        lblHistImplicatedTitle.TabIndex = 1;
        lblHistImplicatedTitle.Text = "Người liên quan đã được ghi nhận lúc đó:";
        lblHistImplicatedTitle.UseMnemonic = false;
        // 
        // pnlHistEvidenceRow
        // 
        pnlHistEvidenceRow.AutoSize = true;
        pnlHistEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHistEvidenceRow.Controls.Add(flpHistEvidenceButtons);
        pnlHistEvidenceRow.Controls.Add(lblHistEvidenceInfo);
        pnlHistEvidenceRow.Dock = DockStyle.Top;
        pnlHistEvidenceRow.Location = new Point(0, 239);
        pnlHistEvidenceRow.MinimumSize = new Size(0, 42);
        pnlHistEvidenceRow.Name = "pnlHistEvidenceRow";
        pnlHistEvidenceRow.Padding = new Padding(0, 4, 0, 6);
        pnlHistEvidenceRow.Size = new Size(959, 48);
        pnlHistEvidenceRow.TabIndex = 2;
        // 
        // flpHistEvidenceButtons
        // 
        flpHistEvidenceButtons.AutoSize = true;
        flpHistEvidenceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHistEvidenceButtons.Controls.Add(btnOpenFileHistory);
        flpHistEvidenceButtons.Controls.Add(btnDownloadHistoryFile);
        flpHistEvidenceButtons.Dock = DockStyle.Top;
        flpHistEvidenceButtons.Location = new Point(0, 4);
        flpHistEvidenceButtons.Name = "flpHistEvidenceButtons";
        flpHistEvidenceButtons.Size = new Size(959, 38);
        flpHistEvidenceButtons.TabIndex = 0;
        flpHistEvidenceButtons.WrapContents = false;
        // 
        // btnOpenFileHistory
        // 
        btnOpenFileHistory.AutoSize = true;
        btnOpenFileHistory.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenFileHistory.FlatAppearance.BorderSize = 0;
        btnOpenFileHistory.FlatStyle = FlatStyle.Flat;
        btnOpenFileHistory.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnOpenFileHistory.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileHistory.Location = new Point(0, 0);
        btnOpenFileHistory.Margin = new Padding(0, 0, 6, 0);
        btnOpenFileHistory.Name = "btnOpenFileHistory";
        btnOpenFileHistory.Padding = new Padding(8, 4, 8, 4);
        btnOpenFileHistory.Size = new Size(90, 38);
        btnOpenFileHistory.TabIndex = 0;
        btnOpenFileHistory.Text = "Mở PDF";
        btnOpenFileHistory.UseConfiguredColors = false;
        btnOpenFileHistory.UseMnemonic = false;
        btnOpenFileHistory.UseVisualStyleBackColor = false;
        // 
        // btnDownloadHistoryFile
        // 
        btnDownloadHistoryFile.AutoSize = true;
        btnDownloadHistoryFile.BackColor = Color.FromArgb(241, 245, 249);
        btnDownloadHistoryFile.FlatAppearance.BorderSize = 0;
        btnDownloadHistoryFile.FlatStyle = FlatStyle.Flat;
        btnDownloadHistoryFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDownloadHistoryFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadHistoryFile.Location = new Point(96, 0);
        btnDownloadHistoryFile.Margin = new Padding(0);
        btnDownloadHistoryFile.Name = "btnDownloadHistoryFile";
        btnDownloadHistoryFile.Padding = new Padding(8, 4, 8, 4);
        btnDownloadHistoryFile.Size = new Size(88, 38);
        btnDownloadHistoryFile.TabIndex = 1;
        btnDownloadHistoryFile.Text = "Tải PDF";
        btnDownloadHistoryFile.UseConfiguredColors = false;
        btnDownloadHistoryFile.UseMnemonic = false;
        btnDownloadHistoryFile.UseVisualStyleBackColor = false;
        // 
        // lblHistEvidenceInfo
        // 
        lblHistEvidenceInfo.Dock = DockStyle.Fill;
        lblHistEvidenceInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblHistEvidenceInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblHistEvidenceInfo.Location = new Point(0, 4);
        lblHistEvidenceInfo.Name = "lblHistEvidenceInfo";
        lblHistEvidenceInfo.Padding = new Padding(0, 4, 0, 4);
        lblHistEvidenceInfo.Size = new Size(959, 38);
        lblHistEvidenceInfo.TabIndex = 1;
        lblHistEvidenceInfo.Text = "Bằng chứng: —";
        lblHistEvidenceInfo.UseMnemonic = false;
        // 
        // lblHistAssessment
        // 
        lblHistAssessment.AutoSize = true;
        lblHistAssessment.Dock = DockStyle.Top;
        lblHistAssessment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHistAssessment.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblHistAssessment.Location = new Point(0, 209);
        lblHistAssessment.Name = "lblHistAssessment";
        lblHistAssessment.Padding = new Padding(0, 6, 0, 4);
        lblHistAssessment.Size = new Size(145, 30);
        lblHistAssessment.TabIndex = 3;
        lblHistAssessment.Text = "Hướng thẩm tra: —";
        lblHistAssessment.UseMnemonic = false;
        // 
        // txtHistVerificationNote
        // 
        txtHistVerificationNote.BackColor = Color.FromArgb(248, 250, 252);
        txtHistVerificationNote.Dock = DockStyle.Top;
        txtHistVerificationNote.Font = new Font("Segoe UI", 9F);
        txtHistVerificationNote.Location = new Point(0, 159);
        txtHistVerificationNote.Multiline = true;
        txtHistVerificationNote.Name = "txtHistVerificationNote";
        txtHistVerificationNote.ReadOnly = true;
        txtHistVerificationNote.ScrollBars = ScrollBars.Vertical;
        txtHistVerificationNote.Size = new Size(959, 50);
        txtHistVerificationNote.TabIndex = 4;
        // 
        // lblHistVerificationTitle
        // 
        lblHistVerificationTitle.AutoSize = true;
        lblHistVerificationTitle.Dock = DockStyle.Top;
        lblHistVerificationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHistVerificationTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistVerificationTitle.Location = new Point(0, 131);
        lblHistVerificationTitle.Name = "lblHistVerificationTitle";
        lblHistVerificationTitle.Padding = new Padding(0, 6, 0, 2);
        lblHistVerificationTitle.Size = new Size(187, 28);
        lblHistVerificationTitle.TabIndex = 5;
        lblHistVerificationTitle.Text = "Ghi nhận thẩm tra lúc đó:";
        lblHistVerificationTitle.UseMnemonic = false;
        // 
        // txtHistReport
        // 
        txtHistReport.BackColor = Color.FromArgb(248, 250, 252);
        txtHistReport.Dock = DockStyle.Top;
        txtHistReport.Font = new Font("Segoe UI", 9F);
        txtHistReport.Location = new Point(0, 81);
        txtHistReport.Multiline = true;
        txtHistReport.Name = "txtHistReport";
        txtHistReport.ReadOnly = true;
        txtHistReport.ScrollBars = ScrollBars.Vertical;
        txtHistReport.Size = new Size(959, 50);
        txtHistReport.TabIndex = 6;
        // 
        // lblHistReportTitle
        // 
        lblHistReportTitle.AutoSize = true;
        lblHistReportTitle.Dock = DockStyle.Top;
        lblHistReportTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHistReportTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistReportTitle.Location = new Point(0, 55);
        lblHistReportTitle.Name = "lblHistReportTitle";
        lblHistReportTitle.Padding = new Padding(0, 4, 0, 2);
        lblHistReportTitle.Size = new Size(193, 26);
        lblHistReportTitle.TabIndex = 7;
        lblHistReportTitle.Text = "Nội dung phản ánh lúc đó:";
        lblHistReportTitle.UseMnemonic = false;
        // 
        // lblHistMetaInfo
        // 
        lblHistMetaInfo.AutoSize = true;
        lblHistMetaInfo.Dock = DockStyle.Top;
        lblHistMetaInfo.Font = new Font("Segoe UI", 9F);
        lblHistMetaInfo.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistMetaInfo.Location = new Point(0, 27);
        lblHistMetaInfo.Name = "lblHistMetaInfo";
        lblHistMetaInfo.Padding = new Padding(0, 2, 0, 6);
        lblHistMetaInfo.Size = new Size(24, 28);
        lblHistMetaInfo.TabIndex = 8;
        lblHistMetaInfo.Text = "—";
        lblHistMetaInfo.UseMnemonic = false;
        // 
        // lblHistDetailTitle
        // 
        lblHistDetailTitle.AutoSize = true;
        lblHistDetailTitle.Dock = DockStyle.Top;
        lblHistDetailTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHistDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblHistDetailTitle.Location = new Point(0, 0);
        lblHistDetailTitle.Name = "lblHistDetailTitle";
        lblHistDetailTitle.Padding = new Padding(0, 0, 0, 6);
        lblHistDetailTitle.Size = new Size(340, 27);
        lblHistDetailTitle.TabIndex = 9;
        lblHistDetailTitle.Text = "Hồ sơ phản ánh khi thực hiện:";
        lblHistDetailTitle.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Controls.Add(lblFooterHint);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 714);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(24, 12, 24, 14);
        pnlFooter.Size = new Size(1060, 26);
        pnlFooter.TabIndex = 3;
        // 
        // flpFooterButtons
        // 
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Controls.Add(btnCloseFooter);
        flpFooterButtons.Controls.Add(btnExecute);
        flpFooterButtons.Dock = DockStyle.Right;
        flpFooterButtons.Location = new Point(821, 12);
        flpFooterButtons.Name = "flpFooterButtons";
        flpFooterButtons.Size = new Size(215, 0);
        flpFooterButtons.TabIndex = 0;
        // 
        // btnCloseFooter
        // 
        btnCloseFooter.AutoSize = true;
        btnCloseFooter.BackColor = Color.FromArgb(241, 245, 249);
        btnCloseFooter.FlatAppearance.BorderSize = 0;
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.Location = new Point(0, 0);
        btnCloseFooter.Margin = new Padding(0, 0, 8, 0);
        btnCloseFooter.Name = "btnCloseFooter";
        btnCloseFooter.Padding = new Padding(16, 6, 16, 6);
        btnCloseFooter.Size = new Size(89, 42);
        btnCloseFooter.TabIndex = 0;
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.UseConfiguredColors = false;
        btnCloseFooter.UseMnemonic = false;
        btnCloseFooter.UseVisualStyleBackColor = false;
        // 
        // btnExecute
        // 
        btnExecute.AutoSize = true;
        btnExecute.BackColor = Color.FromArgb(29, 161, 242);
        btnExecute.FlatAppearance.BorderSize = 0;
        btnExecute.FlatStyle = FlatStyle.Flat;
        btnExecute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExecute.ForeColor = Color.White;
        btnExecute.Location = new Point(0, 42);
        btnExecute.Margin = new Padding(0);
        btnExecute.Name = "btnExecute";
        btnExecute.Padding = new Padding(20, 6, 20, 6);
        btnExecute.Size = new Size(215, 42);
        btnExecute.TabIndex = 1;
        btnExecute.Text = "Lưu hồ sơ bằng chứng";
        btnExecute.UseConfiguredColors = false;
        btnExecute.UseMnemonic = false;
        btnExecute.UseVisualStyleBackColor = false;
        // 
        // lblFooterHint
        // 
        lblFooterHint.AutoSize = true;
        lblFooterHint.Dock = DockStyle.Left;
        lblFooterHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterHint.Location = new Point(24, 12);
        lblFooterHint.Name = "lblFooterHint";
        lblFooterHint.Padding = new Padding(0, 8, 0, 0);
        lblFooterHint.Size = new Size(447, 28);
        lblFooterHint.TabIndex = 1;
        lblFooterHint.Text = "";
        lblFooterHint.UseMnemonic = false;
        // 
        // FrmTiepNhanVuViec
        // 
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1060, 740);
        Controls.Add(pnlContent);
        Controls.Add(pnlBanners);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 23, 42);
        Name = "FrmTiepNhanVuViec";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Tiếp nhận và thẩm tra phản ánh";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        flpHeaderButtons.ResumeLayout(false);
        flpHeaderButtons.PerformLayout();
        pnlBanners.ResumeLayout(false);
        pnlBanners.PerformLayout();
        pnlNoticeBanner.ResumeLayout(false);
        pnlNoticeBanner.PerformLayout();
        pnlErrorBanner.ResumeLayout(false);
        pnlErrorBanner.PerformLayout();
        pnlOutcomeBanner.ResumeLayout(false);
        pnlOutcomeBanner.PerformLayout();
        pnlRecoveryBanner.ResumeLayout(false);
        pnlRecoveryBanner.PerformLayout();
        pnlContent.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        tabIntakeSource.ResumeLayout(false);
        pnlIntakeScroll.ResumeLayout(false);
        pnlIntakeScroll.PerformLayout();
        pnlEvidenceCard.ResumeLayout(false);
        pnlEvidenceCard.PerformLayout();
        pnlLocalEvidenceSection.ResumeLayout(false);
        pnlLocalEvidenceSection.PerformLayout();
        flpLocalEvidenceButtons.ResumeLayout(false);
        flpLocalEvidenceButtons.PerformLayout();
        pnlServerEvidenceRow.ResumeLayout(false);
        pnlServerEvidenceRow.PerformLayout();
        flpEvidenceButtons.ResumeLayout(false);
        flpEvidenceButtons.PerformLayout();
        pnlReporterCard.ResumeLayout(false);
        pnlReporterCard.PerformLayout();
        pnlReportFooter.ResumeLayout(false);
        pnlReportFooter.PerformLayout();
        pnlSourceCard.ResumeLayout(false);
        pnlSourceCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
        tblSourceMeta.ResumeLayout(false);
        tblSourceMeta.PerformLayout();
        tabVerification.ResumeLayout(false);
        pnlVerificationScroll.ResumeLayout(false);
        pnlVerificationScroll.PerformLayout();
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        pnlNotesSection.ResumeLayout(false);
        pnlNotesSection.PerformLayout();
        pnlNoteFooter.ResumeLayout(false);
        pnlNoteFooter.PerformLayout();
        pnlAssessmentSection.ResumeLayout(false);
        pnlAssessmentSection.PerformLayout();
        flpActionRadios.ResumeLayout(false);
        flpActionRadios.PerformLayout();
        pnlAuthorityCard.ResumeLayout(false);
        pnlAuthorityCard.PerformLayout();
        pnlImplicatedCard.ResumeLayout(false);
        pnlImplicatedCard.PerformLayout();
        pnlClassificationCard.ResumeLayout(false);
        pnlClassificationCard.PerformLayout();
        pnlVerificationNoteFooter.ResumeLayout(false);
        pnlVerificationNoteFooter.PerformLayout();
        tabHistory.ResumeLayout(false);
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.ResumeLayout(false);
        pnlActionsListCard.ResumeLayout(false);
        pnlActionsListCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistDetailScroll.ResumeLayout(false);
        pnlHistDetailScroll.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryImplicated).EndInit();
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
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblStageBadge;
    private Label lblRoleBadge;
    private Label lblArticleCodeAndStatus;
    private Label lblArticleTitle;

    // Banners
    private Panel pnlBanners;
    private Panel pnlRecoveryBanner;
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
    private TabPage tabIntakeSource;
    private TabPage tabVerification;
    private TabPage tabHistory;

    // Tab 1 controls
    private Panel pnlIntakeScroll;
    private Panel pnlSourceCard;
    private Label lblSourceCardTitle;
    private TableLayoutPanel tblSourceMeta;
    private Label lblMetaArticleStatusTitle;
    private Label lblMetaArticleStatusValue;
    private Label lblMetaSourceRevisionTitle;
    private Label lblMetaSourceRevisionValue;
    private Label lblAuthorsTitle;
    private DataGridView dgvAuthors;
    private DataGridViewTextBoxColumn colAuthorName;
    private DataGridViewTextBoxColumn colAuthorEmail;
    private Label lblDecisionsTitle;
    private ComboBox cboDecisions;

    private Panel pnlReporterCard;
    private Label lblReporterCardTitle;
    private Label lblReporterNameTitle;
    private TextBox txtReporterName;
    private Label lblContactInfoTitle;
    private TextBox txtContactInfo;
    private Label lblReportContentTitle;
    private TextBox txtReportContent;
    private Panel pnlReportFooter;
    private Label lblReportCounter;

    private Panel pnlEvidenceCard;
    private Label lblEvidenceCardTitle;
    private Panel pnlServerEvidenceRow;
    private Label lblServerEvidenceInfo;
    private FlowLayoutPanel flpEvidenceButtons;
    private Panel pnlLocalEvidenceSection;
    private Label lblLocalEvidenceTitle;
    private FlowLayoutPanel flpLocalEvidenceButtons;
    private Label lblLocalPdfStatus;

    // Tab 2 controls
    private Panel pnlVerificationScroll;
    private Panel pnlClassificationCard;
    private Label lblClassificationCardTitle;
    private Label lblCaseTypeTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboCaseType;
    private Label lblVerificationNoteTitle;
    private TextBox txtVerificationNote;
    private Panel pnlVerificationNoteFooter;
    private Label lblVerificationNoteCounter;

    private Panel pnlImplicatedCard;
    private Label lblImplicatedTitle;
    private CheckedListBox clbImplicated;
    private Label lblImplicatedHint;

    private Panel pnlAuthorityCard;
    private Label lblAuthorityTitle;
    private ComboBox cboAuthorities;
    private Label lblAuthorityStatus;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private FlowLayoutPanel flpActionRadios;
    private RadioButton radSave;
    private RadioButton radSubmit;
    private RadioButton radReturn;
    private RadioButton radAssess;

    private Panel pnlAssessmentSection;
    private Label lblAssessmentTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboAssessment;

    private Panel pnlNotesSection;
    private Label lblNoteTitle;
    private TextBox txtSaveNote;
    private TextBox txtSubmitNote;
    private TextBox txtAssessNote;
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
    private DataGridViewTextBoxColumn colActNote;

    private Panel pnlHistoryDetailCard;
    private Panel pnlHistDetailScroll;
    private Label lblHistDetailTitle;
    private Label lblHistMetaInfo;
    private Label lblHistReportTitle;
    private TextBox txtHistReport;
    private Label lblHistVerificationTitle;
    private TextBox txtHistVerificationNote;
    private Label lblHistAssessment;
    private Panel pnlHistEvidenceRow;
    private Label lblHistEvidenceInfo;
    private FlowLayoutPanel flpHistEvidenceButtons;
    private Label lblHistImplicatedTitle;
    private DataGridView dgvHistoryImplicated;
    private DataGridViewTextBoxColumn colHistImpName;
    private DataGridViewTextBoxColumn colHistImpEmail;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterButtons;
    private Components.ActionButton btnClose;
    private Components.ActionButton btnReload;
    private Components.ActionButton btnRetry;
    private Components.ActionButton btnDownloadFile;
    private Components.ActionButton btnOpenFile;
    private Components.ActionButton btnBrowseLocalPdf;
    private Components.ActionButton btnClearLocalPdf;
    private Components.ActionButton btnDownloadHistoryFile;
    private Components.ActionButton btnOpenFileHistory;
    private Components.ActionButton btnCloseFooter;
    private Components.ActionButton btnExecute;
}
