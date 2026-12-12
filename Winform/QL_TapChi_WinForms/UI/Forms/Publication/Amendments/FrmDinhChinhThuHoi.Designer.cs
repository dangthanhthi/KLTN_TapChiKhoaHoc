using System;
using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmDinhChinhThuHoi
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
        // Root Panel
        pnlRoot = new Panel();

        // Header
        pnlHeader = new Panel();
        flpHeaderButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        flpHeaderBadges = new FlowLayoutPanel();
        lblStageBadge = new Label();
        lblKindBadge = new Label();
        lblRoleBadge = new Label();
        lblRetractedBadge = new Label();
        lblArticleCodeAndStatus = new Label();
        lblArticleTitle = new Label();

        // Banners
        pnlBanners = new Panel();
        pnlRecoveryBanner = new Panel();
        btnRetry = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnRetry.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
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
        tabPublishedBasis = new TabPage();
        tabPublishedBasis.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        tabDossier = new TabPage();
        tabDossier.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        tabHistory = new TabPage();
        tabHistory.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        // Tab 1: Published Basis
        pnlPublishedScroll = new Panel();
        pnlPublishedScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlPublishedCard = new Panel();
        pnlPublishedCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublishedBasisTitle = new Label();
        tblPublishedMeta = new TableLayoutPanel();
        tblPublishedMeta.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIssueTitle = new Label();
        lblMetaIssueValue = new Label();
        lblMetaIssueValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaDoiTitle = new Label();
        lblMetaDoiValue = new Label();
        lblMetaDoiValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaPagesTitle = new Label();
        lblMetaPagesValue = new Label();
        lblMetaPagesValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaPublishedTitle = new Label();
        lblMetaPublishedValue = new Label();
        lblMetaPublishedValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaHoldTitle = new Label();
        lblMetaHoldValue = new Label();
        lblMetaHoldValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaRetractedTitle = new Label();
        lblMetaRetractedValue = new Label();
        lblMetaRetractedValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOriginalPdfSectionTitle = new Label();
        pnlOriginalPdfRow = new Panel();
        pnlOriginalPdfRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOriginalPdfInfo = new Label();
        flpOriginalPdfButtons = new FlowLayoutPanel();
        flpOriginalPdfButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnOpenOriginalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenOriginalPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadOriginalPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadOriginalPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        pnlAuthorsCard = new Panel();
        pnlAuthorsCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorsTitle = new Label();
        dgvAuthors = new DataGridView();
        dgvAuthors.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colAuthorId = new DataGridViewTextBoxColumn();
        colAuthorName = new DataGridViewTextBoxColumn();
        colAuthorEmail = new DataGridViewTextBoxColumn();

        // Tab 2: Dossier
        pnlDossierScroll = new Panel();
        pnlDossierScroll.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlKindCard = new Panel();
        pnlKindCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblKindTitle = new Label();
        cboKind = new QL_TapChi_WinForms.UI.Components.RadioChoiceGroup();
        cboKind.Name = "cboKind";
        cboKind.AccessibleName = "Loại xử lý sau xuất bản";
        lblKindNotice = new Label();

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
        lblFindingsTitle = new Label();
        txtFindings = new TextBox();
        pnlFindingsFooter = new Panel();
        pnlFindingsFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFindingsCounter = new Label();

        pnlEvidenceCard = new Panel();
        pnlEvidenceCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblEvidenceTitle = new Label();
        lblEvidenceSubTitle = new Label();
        pnlEvidenceRow = new Panel();
        pnlEvidenceRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblEvidenceInfo = new Label();
        flpEvidenceButtons = new FlowLayoutPanel();
        flpEvidenceButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnBrowseEvidence = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnBrowseEvidence.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnClearEvidence = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearEvidence.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenEvidence = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenEvidence.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadEvidence = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadEvidence.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        pnlPublicBlockCard = new Panel();
        pnlPublicBlockCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublicBlockHeader = new Label();
        lblPublicBlockSubtitle = new Label();
        lblPublicTitleLabel = new Label();
        txtPublicTitle = new TextBox();
        pnlPublicTitleFooter = new Panel();
        pnlPublicTitleFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublicTitleCounter = new Label();
        lblPublicTextLabel = new Label();
        txtPublicText = new TextBox();
        pnlPublicTextFooter = new Panel();
        pnlPublicTextFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublicTextCounter = new Label();
        lblNoticePdfTitle = new Label();
        pnlNoticePdfRow = new Panel();
        pnlNoticePdfRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticePdfInfo = new Label();
        flpNoticePdfButtons = new FlowLayoutPanel();
        flpNoticePdfButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnBrowseNoticePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnBrowseNoticePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnClearNoticePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearNoticePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenNoticePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenNoticePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadNoticePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadNoticePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCorrectedPdfTitle = new Label();
        pnlCorrectedPdfRow = new Panel();
        pnlCorrectedPdfRow.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblCorrectedPdfInfo = new Label();
        flpCorrectedPdfButtons = new FlowLayoutPanel();
        flpCorrectedPdfButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnBrowseCorrectedPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnBrowseCorrectedPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnClearCorrectedPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearCorrectedPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnOpenCorrectedPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenCorrectedPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDownloadCorrectedPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadCorrectedPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        pnlAuthorMessageCard = new Panel();
        pnlAuthorMessageCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorMessageCardTitle = new Label();
        lblAuthorMessageSubtitle = new Label();
        txtAuthorMessage = new TextBox();
        pnlAuthorMessageFooter = new Panel();
        pnlAuthorMessageFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorMessageCounter = new Label();

        pnlActionCard = new Panel();
        pnlActionCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblActionCardTitle = new Label();
        flpActionRadios = new FlowLayoutPanel();
        flpActionRadios.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radSave = new RadioButton();
        radSubmit = new RadioButton();
        radReturn = new RadioButton();
        radApprove = new RadioButton();
        radPublish = new RadioButton();
        pnlActionNotes = new Panel();
        pnlActionNotes.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        pnlSaveNote = new Panel();
        pnlSaveNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSaveNoteTitle = new Label();
        txtSaveNote = new TextBox();
        lblSaveNoteCounter = new Label();
        pnlSubmitNote = new Panel();
        pnlSubmitNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubmitNoteTitle = new Label();
        txtSubmitNote = new TextBox();
        lblSubmitNoteCounter = new Label();
        pnlReturnNote = new Panel();
        pnlReturnNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReturnNoteTitle = new Label();
        txtReturnNote = new TextBox();
        lblReturnNoteCounter = new Label();
        pnlApproveNote = new Panel();
        pnlApproveNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblApproveNoteTitle = new Label();
        txtApproveNote = new TextBox();
        lblApproveNoteCounter = new Label();
        pnlPublishNote = new Panel();
        pnlPublishNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublishNoteTitle = new Label();
        txtPublishNote = new TextBox();
        lblPublishNoteCounter = new Label();
        pnlCheckboxes = new Panel();
        pnlCheckboxes.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        chkPublicFilesReviewed = new CheckBox();
        chkAcknowledged = new CheckBox();
        lblActionDirtyHint = new Label();

        // Tab 3: History
        pnlHistorySplit = new SplitContainer();
        pnlHistorySplit.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        dgvActions = new DataGridView();
        dgvActions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colActionName = new DataGridViewTextBoxColumn();
        colActorName = new DataGridViewTextBoxColumn();
        colAtUtc = new DataGridViewTextBoxColumn();
        colActionNote = new DataGridViewTextBoxColumn();
        pnlHistoryDetailCard = new Panel();
        pnlHistoryDetailCard.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistoryDetailTitle = new Label();
        tblHistoryMeta = new TableLayoutPanel();
        tblHistoryMeta.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaVersionTitle = new Label();
        lblHistMetaVersionValue = new Label();
        lblHistMetaVersionValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaKindTitle = new Label();
        lblHistMetaKindValue = new Label();
        lblHistMetaKindValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaEditorTitle = new Label();
        lblHistMetaEditorValue = new Label();
        lblHistMetaEditorValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaAuthorityTitle = new Label();
        lblHistMetaAuthorityValue = new Label();
        lblHistMetaAuthorityValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaSavedTitle = new Label();
        lblHistMetaSavedValue = new Label();
        lblHistMetaSavedValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistMetaStateTitle = new Label();
        lblHistMetaStateValue = new Label();
        lblHistMetaStateValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblHistProcessBasisTitle = new Label();
        txtHistProcessBasis = new TextBox();
        lblHistResponseTitle = new Label();
        txtHistResponseNote = new TextBox();
        lblHistFindingsTitle = new Label();
        txtHistFindings = new TextBox();
        lblHistPublicTitleLabel = new Label();
        txtHistPublicTitle = new TextBox();
        lblHistPublicTextLabel = new Label();
        txtHistPublicText = new TextBox();
        lblHistAuthorMessageTitle = new Label();
        txtHistAuthorMessage = new TextBox();
        lblHistActionNoteTitle = new Label();
        txtHistActionNote = new TextBox();
        lblHistFilesTitle = new Label();
        flpHistFiles = new FlowLayoutPanel();
        flpHistFiles.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnHistEvidence = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnHistEvidence.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnHistNoticePdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnHistNoticePdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnHistCorrectedPdf = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnHistCorrectedPdf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        // Footer
        pnlFooter = new Panel();
        pnlFooterBorder = new Panel();
        flpFooterButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnNewDossier = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnExecute = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblFooterHint = new Label();

        pnlRoot.SuspendLayout();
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
        tabPublishedBasis.SuspendLayout();
        pnlPublishedScroll.SuspendLayout();
        pnlPublishedCard.SuspendLayout();
        tblPublishedMeta.SuspendLayout();
        pnlOriginalPdfRow.SuspendLayout();
        flpOriginalPdfButtons.SuspendLayout();
        pnlAuthorsCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
        tabDossier.SuspendLayout();
        pnlDossierScroll.SuspendLayout();
        pnlKindCard.SuspendLayout();
        pnlAuthorityCard.SuspendLayout();
        pnlProcessBasisCard.SuspendLayout();
        pnlProcessBasisFooter.SuspendLayout();
        pnlResponseNoteFooter.SuspendLayout();
        pnlFindingsCard.SuspendLayout();
        pnlFindingsFooter.SuspendLayout();
        pnlEvidenceCard.SuspendLayout();
        pnlEvidenceRow.SuspendLayout();
        flpEvidenceButtons.SuspendLayout();
        pnlPublicBlockCard.SuspendLayout();
        pnlPublicTitleFooter.SuspendLayout();
        pnlPublicTextFooter.SuspendLayout();
        pnlNoticePdfRow.SuspendLayout();
        flpNoticePdfButtons.SuspendLayout();
        pnlCorrectedPdfRow.SuspendLayout();
        flpCorrectedPdfButtons.SuspendLayout();
        pnlAuthorMessageCard.SuspendLayout();
        pnlAuthorMessageFooter.SuspendLayout();
        pnlActionCard.SuspendLayout();
        flpActionRadios.SuspendLayout();
        pnlActionNotes.SuspendLayout();
        pnlSaveNote.SuspendLayout();
        pnlSubmitNote.SuspendLayout();
        pnlReturnNote.SuspendLayout();
        pnlApproveNote.SuspendLayout();
        pnlPublishNote.SuspendLayout();
        pnlCheckboxes.SuspendLayout();
        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActions).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        tblHistoryMeta.SuspendLayout();
        flpHistFiles.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();

        //
        // pnlRoot
        //
        pnlRoot.Dock = DockStyle.Fill;
        pnlRoot.Controls.Add(pnlContent);
        pnlRoot.Controls.Add(pnlFooter);
        pnlRoot.Controls.Add(pnlBanners);
        pnlRoot.Controls.Add(pnlHeader);

        //
        // pnlHeader
        //
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 98;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 10, 20, 10);
        pnlHeader.Controls.Add(flpHeaderButtons);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(lblArticleCodeAndStatus);
        pnlHeader.Controls.Add(flpHeaderBadges);

        //
        // flpHeaderButtons
        //
        flpHeaderButtons.Dock = DockStyle.Right;
        flpHeaderButtons.Width = 190;
        flpHeaderButtons.FlowDirection = FlowDirection.RightToLeft;
        flpHeaderButtons.Controls.Add(btnClose);
        flpHeaderButtons.Controls.Add(btnReload);

        btnClose.Text = "Đóng";
        btnClose.Size = new Size(80, 32);
        btnClose.BackColor = Color.FromArgb(240, 240, 240);
        btnClose.FlatStyle = FlatStyle.Flat;

        btnReload.Text = "Tải lại";
        btnReload.Size = new Size(80, 32);
        btnReload.BackColor = Color.FromArgb(240, 240, 240);
        btnReload.FlatStyle = FlatStyle.Flat;

        //
        // flpHeaderBadges
        //
        flpHeaderBadges.Location = new Point(20, 10);
        flpHeaderBadges.Size = new Size(620, 26);
        flpHeaderBadges.Controls.Add(lblStageBadge);
        flpHeaderBadges.Controls.Add(lblKindBadge);
        flpHeaderBadges.Controls.Add(lblRoleBadge);
        flpHeaderBadges.Controls.Add(lblRetractedBadge);

        lblStageBadge.Text = "Đang soạn";
        lblStageBadge.AutoSize = true;
        lblStageBadge.Padding = new Padding(6, 2, 6, 2);
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

        lblKindBadge.Text = "Đính chính";
        lblKindBadge.AutoSize = true;
        lblKindBadge.Padding = new Padding(6, 2, 6, 2);
        lblKindBadge.BackColor = System.Drawing.Color.Transparent;
        lblKindBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblKindBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

        lblRoleBadge.Text = "Biên tập viên";
        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Padding = new Padding(6, 2, 6, 2);
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

        lblRetractedBadge.Text = "ĐÃ THU HỒI";
        lblRetractedBadge.AutoSize = true;
        lblRetractedBadge.Padding = new Padding(6, 2, 6, 2);
        lblRetractedBadge.BackColor = System.Drawing.Color.Transparent;
        lblRetractedBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRetractedBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblRetractedBadge.Visible = false;

        //
        // lblArticleCodeAndStatus
        //
        lblArticleCodeAndStatus.Location = new Point(20, 38);
        lblArticleCodeAndStatus.Size = new Size(620, 20);
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblArticleCodeAndStatus.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticleCodeAndStatus.UseMnemonic = false;
        lblArticleCodeAndStatus.Text = "Mã bài: ...";

        //
        // lblArticleTitle
        //
        lblArticleTitle.Location = new Point(20, 60);
        lblArticleTitle.Size = new Size(620, 26);
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblArticleTitle.UseMnemonic = false;
        lblArticleTitle.AutoEllipsis = true;
        lblArticleTitle.Text = "Tiêu đề: ...";

        //
        // pnlBanners
        //
        pnlBanners.Dock = DockStyle.Top;
        pnlBanners.AutoSize = true;
        pnlBanners.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBanners.Controls.Add(pnlNoticeBanner);
        pnlBanners.Controls.Add(pnlErrorBanner);
        pnlBanners.Controls.Add(pnlOutcomeBanner);
        pnlBanners.Controls.Add(pnlRecoveryBanner);

        // Recovery Banner
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.Height = 44;
        pnlRecoveryBanner.BackColor = Color.White;
        pnlRecoveryBanner.Padding = new Padding(20, 8, 20, 8);
        pnlRecoveryBanner.Visible = false;
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Controls.Add(lblRecoveryMessage);

        btnRetry.Dock = DockStyle.Right;
        btnRetry.Width = 100;
        btnRetry.Text = "Thử lại";
        btnRetry.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        btnRetry.ForeColor = Color.White;
        btnRetry.FlatStyle = FlatStyle.Flat;

        lblRecoveryMessage.Dock = DockStyle.Fill;
        lblRecoveryMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblRecoveryMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecoveryMessage.TextAlign = ContentAlignment.MiddleLeft;
        lblRecoveryMessage.UseMnemonic = false;

        // Outcome Banner
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.Height = 40;
        pnlOutcomeBanner.BackColor = Color.White;
        pnlOutcomeBanner.Padding = new Padding(20, 8, 20, 8);
        pnlOutcomeBanner.Visible = false;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);

        lblOutcomeMessage.Dock = DockStyle.Fill;
        lblOutcomeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOutcomeMessage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblOutcomeMessage.TextAlign = ContentAlignment.MiddleLeft;
        lblOutcomeMessage.UseMnemonic = false;

        // Error Banner
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.Height = 40;
        pnlErrorBanner.BackColor = Color.White;
        pnlErrorBanner.Padding = new Padding(20, 8, 20, 8);
        pnlErrorBanner.Visible = false;
        pnlErrorBanner.Controls.Add(lblErrorMessage);

        lblErrorMessage.Dock = DockStyle.Fill;
        lblErrorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblErrorMessage.ForeColor = Color.FromArgb(153, 27, 27);
        lblErrorMessage.TextAlign = ContentAlignment.MiddleLeft;
        lblErrorMessage.UseMnemonic = false;

        // Notice Banner
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.Height = 36;
        pnlNoticeBanner.BackColor = Color.White;
        pnlNoticeBanner.Padding = new Padding(20, 6, 20, 6);
        pnlNoticeBanner.Controls.Add(lblNoticeMessage);

        lblNoticeMessage.Dock = DockStyle.Fill;
        lblNoticeMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticeMessage.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoticeMessage.TextAlign = ContentAlignment.MiddleLeft;
        lblNoticeMessage.UseMnemonic = false;
        lblNoticeMessage.Text = "Kết quả trên website, DOI và việc gửi thư được kiểm tra riêng.";

        //
        // pnlContent
        //
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(tabControl);

        //
        // tabControl
        //
        tabControl.Dock = DockStyle.Fill;
        tabControl.Controls.Add(tabDossier);
        tabControl.Controls.Add(tabPublishedBasis);
        tabControl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        // ==========================================
        // Tab 1: Nguồn đã xuất bản (tabPublishedBasis)
        // ==========================================
        tabPublishedBasis.Text = "Nguồn đã xuất bản";
        tabPublishedBasis.BackColor = Color.FromArgb(248, 250, 252);
        tabPublishedBasis.Controls.Add(pnlPublishedScroll);

        pnlPublishedScroll.Dock = DockStyle.Fill;
        pnlPublishedScroll.AutoScroll = true;
        pnlPublishedScroll.Padding = new Padding(20);
        pnlPublishedScroll.Controls.Add(pnlAuthorsCard);
        pnlPublishedScroll.Controls.Add(pnlPublishedCard);

        // Card Published Basis
        pnlPublishedCard.Dock = DockStyle.Top;
        pnlPublishedCard.AutoSize = true;
        pnlPublishedCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPublishedCard.BackColor = Color.White;
        pnlPublishedCard.Padding = new Padding(20);
        pnlPublishedCard.Margin = new Padding(0, 0, 0, 16);
        pnlPublishedCard.Controls.Add(pnlOriginalPdfRow);
        pnlPublishedCard.Controls.Add(lblOriginalPdfSectionTitle);
        pnlPublishedCard.Controls.Add(tblPublishedMeta);
        pnlPublishedCard.Controls.Add(lblPublishedBasisTitle);

        lblPublishedBasisTitle.Dock = DockStyle.Top;
        lblPublishedBasisTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblPublishedBasisTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblPublishedBasisTitle.Text = "Thông tin xuất bản và bài gốc";
        lblPublishedBasisTitle.Height = 30;

        tblPublishedMeta.Dock = DockStyle.Top;
        tblPublishedMeta.AutoSize = true;
        tblPublishedMeta.ColumnCount = 2;
        tblPublishedMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        tblPublishedMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblPublishedMeta.Padding = new Padding(0, 8, 0, 12);

        lblMetaIssueTitle.Text = "Số tạp chí đã phát hành:";
        lblMetaIssueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIssueValue.Text = "—";
        lblMetaDoiTitle.Text = "Mã DOI:";
        lblMetaDoiTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaDoiValue.Text = "—";
        lblMetaPagesTitle.Text = "Phân trang trong số:";
        lblMetaPagesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaPagesValue.Text = "—";
        lblMetaPublishedTitle.Text = "Trạng thái xuất bản:";
        lblMetaPublishedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaPublishedValue.Text = "—";
        lblMetaHoldTitle.Text = "Tạm dừng xử lý:";
        lblMetaHoldTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaHoldValue.Text = "—";
        lblMetaRetractedTitle.Text = "Thu hồi bài báo:";
        lblMetaRetractedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaRetractedValue.Text = "—";

        tblPublishedMeta.Controls.Add(lblMetaIssueTitle, 0, 0);
        tblPublishedMeta.Controls.Add(lblMetaIssueValue, 1, 0);
        tblPublishedMeta.Controls.Add(lblMetaDoiTitle, 0, 1);
        tblPublishedMeta.Controls.Add(lblMetaDoiValue, 1, 1);
        tblPublishedMeta.Controls.Add(lblMetaPagesTitle, 0, 2);
        tblPublishedMeta.Controls.Add(lblMetaPagesValue, 1, 2);
        tblPublishedMeta.Controls.Add(lblMetaPublishedTitle, 0, 3);
        tblPublishedMeta.Controls.Add(lblMetaPublishedValue, 1, 3);
        tblPublishedMeta.Controls.Add(lblMetaHoldTitle, 0, 4);
        tblPublishedMeta.Controls.Add(lblMetaHoldValue, 1, 4);
        tblPublishedMeta.Controls.Add(lblMetaRetractedTitle, 0, 5);
        tblPublishedMeta.Controls.Add(lblMetaRetractedValue, 1, 5);

        lblOriginalPdfSectionTitle.Dock = DockStyle.Top;
        lblOriginalPdfSectionTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblOriginalPdfSectionTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblOriginalPdfSectionTitle.Text = "Bài đã xuất bản (PDF):";
        lblOriginalPdfSectionTitle.Height = 26;

        pnlOriginalPdfRow.Dock = DockStyle.Top;
        pnlOriginalPdfRow.AutoSize = true;
        pnlOriginalPdfRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOriginalPdfRow.MinimumSize = new Size(0, 44);
        pnlOriginalPdfRow.BackColor = Color.FromArgb(241, 245, 249);
        pnlOriginalPdfRow.Padding = new Padding(12, 6, 12, 6);
        pnlOriginalPdfRow.Controls.Add(flpOriginalPdfButtons);
        pnlOriginalPdfRow.Controls.Add(lblOriginalPdfInfo);

        lblOriginalPdfInfo.Dock = DockStyle.Fill;
        lblOriginalPdfInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblOriginalPdfInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblOriginalPdfInfo.AutoEllipsis = true;
        lblOriginalPdfInfo.Text = "Chưa có thông tin PDF gốc.";

        flpOriginalPdfButtons.Dock = DockStyle.Right;
        flpOriginalPdfButtons.AutoSize = true;
        flpOriginalPdfButtons.FlowDirection = FlowDirection.LeftToRight;
        flpOriginalPdfButtons.WrapContents = false;
        flpOriginalPdfButtons.Controls.Add(btnOpenOriginalPdf);
        flpOriginalPdfButtons.Controls.Add(btnDownloadOriginalPdf);

        btnOpenOriginalPdf.Text = "Mở PDF";
        btnOpenOriginalPdf.Size = new Size(84, 30);
        btnOpenOriginalPdf.BackColor = Color.FromArgb(29, 161, 242);
        btnOpenOriginalPdf.ForeColor = Color.White;
        btnOpenOriginalPdf.FlatStyle = FlatStyle.Flat;

        btnDownloadOriginalPdf.Text = "Tải về";
        btnDownloadOriginalPdf.Size = new Size(84, 30);
        btnDownloadOriginalPdf.BackColor = Color.FromArgb(240, 240, 240);
        btnDownloadOriginalPdf.FlatStyle = FlatStyle.Flat;

        // Card Authors
        pnlAuthorsCard.Dock = DockStyle.Top;
        pnlAuthorsCard.Height = 220;
        pnlAuthorsCard.BackColor = Color.White;
        pnlAuthorsCard.Padding = new Padding(20);
        pnlAuthorsCard.Margin = new Padding(0, 16, 0, 16);
        pnlAuthorsCard.Controls.Add(dgvAuthors);
        pnlAuthorsCard.Controls.Add(lblAuthorsTitle);

        lblAuthorsTitle.Dock = DockStyle.Top;
        lblAuthorsTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAuthorsTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorsTitle.Text = "Danh sách tác giả bài báo";
        lblAuthorsTitle.Height = 30;

        dgvAuthors.Dock = DockStyle.Fill;
        dgvAuthors.AllowUserToAddRows = false;
        dgvAuthors.AllowUserToDeleteRows = false;
        dgvAuthors.ReadOnly = true;
        dgvAuthors.RowHeadersVisible = false;
        dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuthors.MultiSelect = false;
        dgvAuthors.BackgroundColor = Color.White;
        dgvAuthors.BorderStyle = BorderStyle.None;

        colAuthorId.HeaderText = "ID";
        colAuthorId.Name = "colAuthorId";
        colAuthorId.Width = 60;
        colAuthorId.Visible = false;

        colAuthorName.HeaderText = "Họ và tên";
        colAuthorName.Name = "colAuthorName";
        colAuthorName.Width = 260;

        colAuthorEmail.HeaderText = "Email";
        colAuthorEmail.Name = "colAuthorEmail";
        colAuthorEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        dgvAuthors.Columns.AddRange(colAuthorId, colAuthorName, colAuthorEmail);

        // ==========================================
        // Tab 2: Hồ sơ & thông báo (tabDossier)
        // ==========================================
        tabDossier.Text = "Hồ sơ và thông báo";
        tabDossier.BackColor = Color.FromArgb(248, 250, 252);
        tabDossier.Controls.Add(pnlDossierScroll);

        pnlDossierScroll.Dock = DockStyle.Fill;
        pnlDossierScroll.AutoScroll = true;
        pnlDossierScroll.Padding = new Padding(20);

        // Add cards in reverse order to dock top properly
        pnlDossierScroll.Controls.Add(pnlActionCard);
        pnlDossierScroll.Controls.Add(pnlAuthorMessageCard);
        pnlDossierScroll.Controls.Add(pnlPublicBlockCard);
        pnlDossierScroll.Controls.Add(pnlEvidenceCard);
        pnlDossierScroll.Controls.Add(pnlFindingsCard);
        pnlDossierScroll.Controls.Add(pnlProcessBasisCard);
        pnlDossierScroll.Controls.Add(pnlAuthorityCard);
        pnlDossierScroll.Controls.Add(pnlKindCard);

        // Card 1: Kind
        pnlKindCard.Dock = DockStyle.Top;
        pnlKindCard.AutoSize = true;
        pnlKindCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlKindCard.BackColor = Color.White;
        pnlKindCard.Padding = new Padding(20);
        pnlKindCard.Margin = new Padding(0, 0, 0, 16);
        pnlKindCard.Controls.Add(lblKindNotice);
        pnlKindCard.Controls.Add(cboKind);
        pnlKindCard.Controls.Add(lblKindTitle);

        lblKindTitle.Dock = DockStyle.Top;
        lblKindTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblKindTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblKindTitle.Text = "1. Phân loại hình thức xử lý sau xuất bản:";
        lblKindTitle.Height = 28;

        cboKind.Dock = DockStyle.Top;
        cboKind.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboKind.Height = 32;

        lblKindNotice.Dock = DockStyle.Top;
        lblKindNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblKindNotice.ForeColor = Color.FromArgb(100, 116, 139);
        lblKindNotice.Padding = new Padding(0, 6, 0, 0);
        lblKindNotice.AutoSize = true;
        lblKindNotice.Text = "Chọn hình thức xử lý. Đính chính kèm bản sửa; thu hồi giữ bài gốc và đánh dấu công khai là đã thu hồi.";

        // Card 2: Authority
        pnlAuthorityCard.Dock = DockStyle.Top;
        pnlAuthorityCard.AutoSize = true;
        pnlAuthorityCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorityCard.BackColor = Color.White;
        pnlAuthorityCard.Padding = new Padding(20);
        pnlAuthorityCard.Margin = new Padding(0, 0, 0, 16);
        pnlAuthorityCard.Controls.Add(lblAuthorityStatus);
        pnlAuthorityCard.Controls.Add(cboAuthorities);
        pnlAuthorityCard.Controls.Add(lblAuthorityTitle);

        lblAuthorityTitle.Dock = DockStyle.Top;
        lblAuthorityTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAuthorityTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorityTitle.Text = "2. Tổng biên tập được giao duyệt và công bố:";
        lblAuthorityTitle.Height = 28;

        cboAuthorities.Dock = DockStyle.Top;
        cboAuthorities.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAuthorities.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboAuthorities.Height = 32;

        lblAuthorityStatus.Dock = DockStyle.Top;
        lblAuthorityStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorityStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblAuthorityStatus.Padding = new Padding(0, 6, 0, 0);
        lblAuthorityStatus.AutoSize = true;
        lblAuthorityStatus.Text = "Chọn người được giao phê duyệt.";

        // Card 3: Process Basis & Response
        pnlProcessBasisCard.Dock = DockStyle.Top;
        pnlProcessBasisCard.AutoSize = true;
        pnlProcessBasisCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlProcessBasisCard.BackColor = Color.White;
        pnlProcessBasisCard.Padding = new Padding(20);
        pnlProcessBasisCard.Margin = new Padding(0, 0, 0, 16);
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
        lblProcessBasisCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblProcessBasisCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblProcessBasisCardTitle.Text = "3. Căn cứ xử lý và giải trình:";
        lblProcessBasisCardTitle.Height = 28;

        lblProcessBasisTitle.Dock = DockStyle.Top;
        lblProcessBasisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblProcessBasisTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblProcessBasisTitle.Text = "Căn cứ xử lý:";
        lblProcessBasisTitle.Height = 24;

        txtProcessBasis.Dock = DockStyle.Top;
        txtProcessBasis.Multiline = true;
        txtProcessBasis.Height = 72;
        txtProcessBasis.ScrollBars = ScrollBars.Vertical;
        txtProcessBasis.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        pnlProcessBasisFooter.Dock = DockStyle.Top;
        pnlProcessBasisFooter.Height = 22;
        pnlProcessBasisFooter.Controls.Add(lblProcessBasisCounter);

        lblProcessBasisCounter.Dock = DockStyle.Right;
        lblProcessBasisCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblProcessBasisCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblProcessBasisCounter.Text = "0 / 4000";
        lblProcessBasisCounter.Visible = false;

        lblResponseStateTitle.Dock = DockStyle.Top;
        lblResponseStateTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseStateTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblResponseStateTitle.Text = "Tình trạng giải trình với tác giả:";
        lblResponseStateTitle.Height = 24;

        cboResponseState.Dock = DockStyle.Top;
        cboResponseState.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        cboResponseState.Height = 32;

        lblResponseNoteTitle.Dock = DockStyle.Top;
        lblResponseNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblResponseNoteTitle.Padding = new Padding(0, 8, 0, 0);
        lblResponseNoteTitle.Text = "Giải trình hoặc lý do không áp dụng:";
        lblResponseNoteTitle.Height = 30;

        txtResponseNote.Dock = DockStyle.Top;
        txtResponseNote.Multiline = true;
        txtResponseNote.Height = 72;
        txtResponseNote.ScrollBars = ScrollBars.Vertical;
        txtResponseNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        pnlResponseNoteFooter.Dock = DockStyle.Top;
        pnlResponseNoteFooter.Height = 22;
        pnlResponseNoteFooter.Controls.Add(lblResponseNoteCounter);

        lblResponseNoteCounter.Dock = DockStyle.Right;
        lblResponseNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblResponseNoteCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblResponseNoteCounter.Text = "0 / 4000";
        lblResponseNoteCounter.Visible = false;

        // Card 4: Findings
        pnlFindingsCard.Dock = DockStyle.Top;
        pnlFindingsCard.AutoSize = true;
        pnlFindingsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFindingsCard.BackColor = Color.White;
        pnlFindingsCard.Padding = new Padding(20);
        pnlFindingsCard.Margin = new Padding(0, 0, 0, 16);
        pnlFindingsCard.Controls.Add(pnlFindingsFooter);
        pnlFindingsCard.Controls.Add(txtFindings);
        pnlFindingsCard.Controls.Add(lblFindingsTitle);
        pnlFindingsCard.Controls.Add(lblFindingsCardTitle);

        lblFindingsCardTitle.Dock = DockStyle.Top;
        lblFindingsCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblFindingsCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFindingsCardTitle.Text = "4. Kết luận xác minh thực tế / chuyên môn:";
        lblFindingsCardTitle.Height = 28;

        lblFindingsTitle.Dock = DockStyle.Top;
        lblFindingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFindingsTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblFindingsTitle.Text = "Nội dung xác minh:";
        lblFindingsTitle.Height = 24;

        txtFindings.Dock = DockStyle.Top;
        txtFindings.Multiline = true;
        txtFindings.Height = 84;
        txtFindings.ScrollBars = ScrollBars.Vertical;
        txtFindings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        pnlFindingsFooter.Dock = DockStyle.Top;
        pnlFindingsFooter.Height = 22;
        pnlFindingsFooter.Controls.Add(lblFindingsCounter);

        lblFindingsCounter.Dock = DockStyle.Right;
        lblFindingsCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFindingsCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblFindingsCounter.Text = "0 / 4000";
        lblFindingsCounter.Visible = false;

        // Card 5: Evidence PDF (Internal)
        pnlEvidenceCard.Dock = DockStyle.Top;
        pnlEvidenceCard.AutoSize = true;
        pnlEvidenceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEvidenceCard.BackColor = Color.White;
        pnlEvidenceCard.Padding = new Padding(20);
        pnlEvidenceCard.Margin = new Padding(0, 0, 0, 16);
        pnlEvidenceCard.Controls.Add(pnlEvidenceRow);
        pnlEvidenceCard.Controls.Add(lblEvidenceSubTitle);
        pnlEvidenceCard.Controls.Add(lblEvidenceTitle);

        lblEvidenceTitle.Dock = DockStyle.Top;
        lblEvidenceTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblEvidenceTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblEvidenceTitle.Text = "5. Tài liệu xác minh nội bộ (PDF):";
        lblEvidenceTitle.Height = 28;

        lblEvidenceSubTitle.Dock = DockStyle.Top;
        lblEvidenceSubTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblEvidenceSubTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblEvidenceSubTitle.Text = "File PDF bằng chứng xác minh, biên bản làm việc (tối đa 30MB). Chỉ lưu hành nội bộ.";
        lblEvidenceSubTitle.Height = 22;

        pnlEvidenceRow.Dock = DockStyle.Top;
        pnlEvidenceRow.AutoSize = true;
        pnlEvidenceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEvidenceRow.MinimumSize = new Size(0, 44);
        pnlEvidenceRow.BackColor = Color.FromArgb(241, 245, 249);
        pnlEvidenceRow.Padding = new Padding(12, 6, 12, 6);
        pnlEvidenceRow.Controls.Add(flpEvidenceButtons);
        pnlEvidenceRow.Controls.Add(lblEvidenceInfo);

        lblEvidenceInfo.Dock = DockStyle.Fill;
        lblEvidenceInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblEvidenceInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblEvidenceInfo.AutoEllipsis = true;
        lblEvidenceInfo.Text = "Chưa chọn file PDF bằng chứng.";

        flpEvidenceButtons.Dock = DockStyle.Right;
        flpEvidenceButtons.AutoSize = true;
        flpEvidenceButtons.FlowDirection = FlowDirection.LeftToRight;
        flpEvidenceButtons.WrapContents = false;
        flpEvidenceButtons.Controls.Add(btnBrowseEvidence);
        flpEvidenceButtons.Controls.Add(btnClearEvidence);
        flpEvidenceButtons.Controls.Add(btnOpenEvidence);
        flpEvidenceButtons.Controls.Add(btnDownloadEvidence);

        btnBrowseEvidence.Text = "Chọn file...";
        btnBrowseEvidence.Size = new Size(88, 30);
        btnBrowseEvidence.BackColor = Color.FromArgb(240, 240, 240);
        btnBrowseEvidence.FlatStyle = FlatStyle.Flat;

        btnClearEvidence.Text = "Bỏ chọn";
        btnClearEvidence.Size = new Size(76, 30);
        btnClearEvidence.BackColor = Color.FromArgb(240, 240, 240);
        btnClearEvidence.FlatStyle = FlatStyle.Flat;

        btnOpenEvidence.Text = "Mở";
        btnOpenEvidence.Size = new Size(64, 30);
        btnOpenEvidence.BackColor = Color.FromArgb(29, 161, 242);
        btnOpenEvidence.ForeColor = Color.White;
        btnOpenEvidence.FlatStyle = FlatStyle.Flat;

        btnDownloadEvidence.Text = "Tải về";
        btnDownloadEvidence.Size = new Size(68, 30);
        btnDownloadEvidence.BackColor = Color.FromArgb(240, 240, 240);
        btnDownloadEvidence.FlatStyle = FlatStyle.Flat;

        // Card 6: Distinct Public Block Card
        pnlPublicBlockCard.Dock = DockStyle.Top;
        pnlPublicBlockCard.AutoSize = true;
        pnlPublicBlockCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPublicBlockCard.BackColor = Color.FromArgb(240, 249, 255); // Distinct sky tint
        pnlPublicBlockCard.Padding = new Padding(20);
        pnlPublicBlockCard.Margin = new Padding(0, 0, 0, 16);
        pnlPublicBlockCard.Controls.Add(pnlCorrectedPdfRow);
        pnlPublicBlockCard.Controls.Add(lblCorrectedPdfTitle);
        pnlPublicBlockCard.Controls.Add(pnlNoticePdfRow);
        pnlPublicBlockCard.Controls.Add(lblNoticePdfTitle);
        pnlPublicBlockCard.Controls.Add(pnlPublicTextFooter);
        pnlPublicBlockCard.Controls.Add(txtPublicText);
        pnlPublicBlockCard.Controls.Add(lblPublicTextLabel);
        pnlPublicBlockCard.Controls.Add(pnlPublicTitleFooter);
        pnlPublicBlockCard.Controls.Add(txtPublicTitle);
        pnlPublicBlockCard.Controls.Add(lblPublicTitleLabel);
        pnlPublicBlockCard.Controls.Add(lblPublicBlockSubtitle);
        pnlPublicBlockCard.Controls.Add(lblPublicBlockHeader);

        lblPublicBlockHeader.Dock = DockStyle.Top;
        lblPublicBlockHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPublicBlockHeader.ForeColor = Color.FromArgb(2, 132, 199); // Sky blue primary
        lblPublicBlockHeader.Text = "6. Thông báo công khai";
        lblPublicBlockHeader.Height = 28;

        lblPublicBlockSubtitle.Dock = DockStyle.Top;
        lblPublicBlockSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublicBlockSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblPublicBlockSubtitle.Text = "Lưu ý quan trọng: Khối nội dung này sẽ được công bố công khai. Độc giả và tác giả đều có thể đọc.";
        lblPublicBlockSubtitle.Height = 22;

        lblPublicTitleLabel.Dock = DockStyle.Top;
        lblPublicTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPublicTitleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        lblPublicTitleLabel.Text = "Tiêu đề công khai:";
        lblPublicTitleLabel.Height = 24;

        txtPublicTitle.Dock = DockStyle.Top;
        txtPublicTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtPublicTitle.Height = 30;

        pnlPublicTitleFooter.Dock = DockStyle.Top;
        pnlPublicTitleFooter.Height = 20;
        pnlPublicTitleFooter.Controls.Add(lblPublicTitleCounter);

        lblPublicTitleCounter.Dock = DockStyle.Right;
        lblPublicTitleCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublicTitleCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblPublicTitleCounter.Text = "0 / 250";
        lblPublicTitleCounter.Visible = false;

        lblPublicTextLabel.Dock = DockStyle.Top;
        lblPublicTextLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPublicTextLabel.ForeColor = Color.FromArgb(15, 23, 42);
        lblPublicTextLabel.Text = "Nội dung công khai:";
        lblPublicTextLabel.Height = 24;

        txtPublicText.Dock = DockStyle.Top;
        txtPublicText.Multiline = true;
        txtPublicText.Height = 100;
        txtPublicText.ScrollBars = ScrollBars.Vertical;
        txtPublicText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        pnlPublicTextFooter.Dock = DockStyle.Top;
        pnlPublicTextFooter.Height = 22;
        pnlPublicTextFooter.Controls.Add(lblPublicTextCounter);

        lblPublicTextCounter.Dock = DockStyle.Right;
        lblPublicTextCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublicTextCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblPublicTextCounter.Text = "0 / 10000";
        lblPublicTextCounter.Visible = false;

        lblNoticePdfTitle.Dock = DockStyle.Top;
        lblNoticePdfTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblNoticePdfTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblNoticePdfTitle.Text = "PDF thông báo công khai:";
        lblNoticePdfTitle.Height = 24;

        pnlNoticePdfRow.Dock = DockStyle.Top;
        pnlNoticePdfRow.AutoSize = true;
        pnlNoticePdfRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticePdfRow.MinimumSize = new Size(0, 44);
        pnlNoticePdfRow.BackColor = Color.White;
        pnlNoticePdfRow.Padding = new Padding(12, 6, 12, 6);
        pnlNoticePdfRow.Controls.Add(flpNoticePdfButtons);
        pnlNoticePdfRow.Controls.Add(lblNoticePdfInfo);

        lblNoticePdfInfo.Dock = DockStyle.Fill;
        lblNoticePdfInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticePdfInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblNoticePdfInfo.AutoEllipsis = true;
        lblNoticePdfInfo.Text = "Chưa chọn file PDF thông báo.";

        flpNoticePdfButtons.Dock = DockStyle.Right;
        flpNoticePdfButtons.AutoSize = true;
        flpNoticePdfButtons.FlowDirection = FlowDirection.LeftToRight;
        flpNoticePdfButtons.WrapContents = false;
        flpNoticePdfButtons.Controls.Add(btnBrowseNoticePdf);
        flpNoticePdfButtons.Controls.Add(btnClearNoticePdf);
        flpNoticePdfButtons.Controls.Add(btnOpenNoticePdf);
        flpNoticePdfButtons.Controls.Add(btnDownloadNoticePdf);

        btnBrowseNoticePdf.Text = "Chọn file...";
        btnBrowseNoticePdf.Size = new Size(88, 30);
        btnBrowseNoticePdf.BackColor = Color.FromArgb(240, 240, 240);
        btnBrowseNoticePdf.FlatStyle = FlatStyle.Flat;

        btnClearNoticePdf.Text = "Bỏ chọn";
        btnClearNoticePdf.Size = new Size(76, 30);
        btnClearNoticePdf.BackColor = Color.FromArgb(240, 240, 240);
        btnClearNoticePdf.FlatStyle = FlatStyle.Flat;

        btnOpenNoticePdf.Text = "Mở";
        btnOpenNoticePdf.Size = new Size(64, 30);
        btnOpenNoticePdf.BackColor = Color.FromArgb(29, 161, 242);
        btnOpenNoticePdf.ForeColor = Color.White;
        btnOpenNoticePdf.FlatStyle = FlatStyle.Flat;

        btnDownloadNoticePdf.Text = "Tải về";
        btnDownloadNoticePdf.Size = new Size(68, 30);
        btnDownloadNoticePdf.BackColor = Color.FromArgb(240, 240, 240);
        btnDownloadNoticePdf.FlatStyle = FlatStyle.Flat;

        lblCorrectedPdfTitle.Dock = DockStyle.Top;
        lblCorrectedPdfTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCorrectedPdfTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblCorrectedPdfTitle.Padding = new Padding(0, 8, 0, 0);
        lblCorrectedPdfTitle.Text = "PDF bài đã sửa:";
        lblCorrectedPdfTitle.Height = 32;

        pnlCorrectedPdfRow.Dock = DockStyle.Top;
        pnlCorrectedPdfRow.AutoSize = true;
        pnlCorrectedPdfRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCorrectedPdfRow.MinimumSize = new Size(0, 44);
        pnlCorrectedPdfRow.BackColor = Color.White;
        pnlCorrectedPdfRow.Padding = new Padding(12, 6, 12, 6);
        pnlCorrectedPdfRow.Controls.Add(flpCorrectedPdfButtons);
        pnlCorrectedPdfRow.Controls.Add(lblCorrectedPdfInfo);

        lblCorrectedPdfInfo.Dock = DockStyle.Fill;
        lblCorrectedPdfInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblCorrectedPdfInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblCorrectedPdfInfo.AutoEllipsis = true;
        lblCorrectedPdfInfo.Text = "Chưa chọn file PDF bản sửa.";

        flpCorrectedPdfButtons.Dock = DockStyle.Right;
        flpCorrectedPdfButtons.AutoSize = true;
        flpCorrectedPdfButtons.FlowDirection = FlowDirection.LeftToRight;
        flpCorrectedPdfButtons.WrapContents = false;
        flpCorrectedPdfButtons.Controls.Add(btnBrowseCorrectedPdf);
        flpCorrectedPdfButtons.Controls.Add(btnClearCorrectedPdf);
        flpCorrectedPdfButtons.Controls.Add(btnOpenCorrectedPdf);
        flpCorrectedPdfButtons.Controls.Add(btnDownloadCorrectedPdf);

        btnBrowseCorrectedPdf.Text = "Chọn file...";
        btnBrowseCorrectedPdf.Size = new Size(88, 30);
        btnBrowseCorrectedPdf.BackColor = Color.FromArgb(240, 240, 240);
        btnBrowseCorrectedPdf.FlatStyle = FlatStyle.Flat;

        btnClearCorrectedPdf.Text = "Bỏ chọn";
        btnClearCorrectedPdf.Size = new Size(76, 30);
        btnClearCorrectedPdf.BackColor = Color.FromArgb(240, 240, 240);
        btnClearCorrectedPdf.FlatStyle = FlatStyle.Flat;

        btnOpenCorrectedPdf.Text = "Mở";
        btnOpenCorrectedPdf.Size = new Size(64, 30);
        btnOpenCorrectedPdf.BackColor = Color.FromArgb(29, 161, 242);
        btnOpenCorrectedPdf.ForeColor = Color.White;
        btnOpenCorrectedPdf.FlatStyle = FlatStyle.Flat;

        btnDownloadCorrectedPdf.Text = "Tải về";
        btnDownloadCorrectedPdf.Size = new Size(68, 30);
        btnDownloadCorrectedPdf.BackColor = Color.FromArgb(240, 240, 240);
        btnDownloadCorrectedPdf.FlatStyle = FlatStyle.Flat;

        // Card 7: Dedicated Author Message
        pnlAuthorMessageCard.Dock = DockStyle.Top;
        pnlAuthorMessageCard.AutoSize = true;
        pnlAuthorMessageCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorMessageCard.BackColor = Color.White;
        pnlAuthorMessageCard.Padding = new Padding(20);
        pnlAuthorMessageCard.Margin = new Padding(0, 0, 0, 16);
        pnlAuthorMessageCard.Controls.Add(pnlAuthorMessageFooter);
        pnlAuthorMessageCard.Controls.Add(txtAuthorMessage);
        pnlAuthorMessageCard.Controls.Add(lblAuthorMessageSubtitle);
        pnlAuthorMessageCard.Controls.Add(lblAuthorMessageCardTitle);

        lblAuthorMessageCardTitle.Dock = DockStyle.Top;
        lblAuthorMessageCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAuthorMessageCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorMessageCardTitle.Text = "7. Thông báo gửi tác giả:";
        lblAuthorMessageCardTitle.Height = 28;

        lblAuthorMessageSubtitle.Dock = DockStyle.Top;
        lblAuthorMessageSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorMessageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblAuthorMessageSubtitle.Text = "Thư gửi tác giả riêng biệt. Không sao chép kết luận nội bộ hoặc căn cứ xử lý vào đây.";
        lblAuthorMessageSubtitle.Height = 22;

        txtAuthorMessage.Dock = DockStyle.Top;
        txtAuthorMessage.Multiline = true;
        txtAuthorMessage.Height = 84;
        txtAuthorMessage.ScrollBars = ScrollBars.Vertical;
        txtAuthorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        pnlAuthorMessageFooter.Dock = DockStyle.Top;
        pnlAuthorMessageFooter.Height = 22;
        pnlAuthorMessageFooter.Controls.Add(lblAuthorMessageCounter);

        lblAuthorMessageCounter.Dock = DockStyle.Right;
        lblAuthorMessageCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAuthorMessageCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblAuthorMessageCounter.Text = "0 / 4000";
        lblAuthorMessageCounter.Visible = false;

        // Card 8: Action Card
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(20);
        pnlActionCard.Margin = new Padding(0, 0, 0, 16);
        pnlActionCard.Controls.Add(lblActionDirtyHint);
        pnlActionCard.Controls.Add(pnlCheckboxes);
        pnlActionCard.Controls.Add(pnlActionNotes);
        pnlActionCard.Controls.Add(flpActionRadios);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionCardTitle.Text = "8. Cách xử lý và ý kiến:";
        lblActionCardTitle.Height = 28;

        flpActionRadios.Dock = DockStyle.Top;
        flpActionRadios.AutoSize = true;
        flpActionRadios.FlowDirection = FlowDirection.LeftToRight;
        flpActionRadios.Padding = new Padding(0, 4, 0, 8);
        flpActionRadios.Controls.Add(radSave);
        flpActionRadios.Controls.Add(radSubmit);
        flpActionRadios.Controls.Add(radReturn);
        flpActionRadios.Controls.Add(radApprove);
        flpActionRadios.Controls.Add(radPublish);

        radSave.Text = "Lưu hồ sơ";
        radSave.AutoSize = true;
        radSave.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radSave.Margin = new Padding(0, 0, 16, 0);

        radSubmit.Text = "Trình Tổng biên tập phê duyệt";
        radSubmit.AutoSize = true;
        radSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radSubmit.Margin = new Padding(0, 0, 16, 0);

        radReturn.Text = "Trả hồ sơ yêu cầu bổ sung";
        radReturn.AutoSize = true;
        radReturn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radReturn.Margin = new Padding(0, 0, 16, 0);

        radApprove.Text = "Phê duyệt hồ sơ";
        radApprove.AutoSize = true;
        radApprove.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radApprove.Margin = new Padding(0, 0, 16, 0);

        radPublish.Text = "Công bố thông báo";
        radPublish.AutoSize = true;
        radPublish.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        radPublish.Margin = new Padding(0, 0, 16, 0);

        pnlActionNotes.Dock = DockStyle.Top;
        pnlActionNotes.AutoSize = true;
        pnlActionNotes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionNotes.Controls.Add(pnlSaveNote);
        pnlActionNotes.Controls.Add(pnlSubmitNote);
        pnlActionNotes.Controls.Add(pnlReturnNote);
        pnlActionNotes.Controls.Add(pnlApproveNote);
        pnlActionNotes.Controls.Add(pnlPublishNote);

        // Note panels
        // Save note
        pnlSaveNote.Dock = DockStyle.Top;
        pnlSaveNote.Height = 110;
        pnlSaveNote.Padding = new Padding(0, 4, 0, 4);
        pnlSaveNote.Visible = false;
        lblSaveNoteTitle.Dock = DockStyle.Top;
        lblSaveNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSaveNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblSaveNoteTitle.Text = "Ghi chú lưu hồ sơ:";
        lblSaveNoteTitle.Height = 24;
        txtSaveNote.Dock = DockStyle.Top;
        txtSaveNote.Multiline = true;
        txtSaveNote.Height = 60;
        txtSaveNote.ScrollBars = ScrollBars.Vertical;
        txtSaveNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSaveNoteCounter.Dock = DockStyle.Right;
        lblSaveNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSaveNoteCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblSaveNoteCounter.Text = "0 / 4000";
        lblSaveNoteCounter.Visible = false;
        pnlSaveCounter = new Panel();
        pnlSaveCounter.Dock = DockStyle.Top;
        pnlSaveCounter.Height = 20;
        pnlSaveCounter.Controls.Add(lblSaveNoteCounter);
        pnlSaveNote.Controls.Add(pnlSaveCounter);
        pnlSaveNote.Controls.Add(txtSaveNote);
        pnlSaveNote.Controls.Add(lblSaveNoteTitle);

        // Submit note
        pnlSubmitNote.Dock = DockStyle.Top;
        pnlSubmitNote.Height = 110;
        pnlSubmitNote.Padding = new Padding(0, 4, 0, 4);
        pnlSubmitNote.Visible = false;
        lblSubmitNoteTitle.Dock = DockStyle.Top;
        lblSubmitNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSubmitNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblSubmitNoteTitle.Text = "Ý kiến gửi Tổng biên tập:";
        lblSubmitNoteTitle.Height = 24;
        txtSubmitNote.Dock = DockStyle.Top;
        txtSubmitNote.Multiline = true;
        txtSubmitNote.Height = 60;
        txtSubmitNote.ScrollBars = ScrollBars.Vertical;
        txtSubmitNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubmitNoteCounter.Dock = DockStyle.Right;
        lblSubmitNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubmitNoteCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblSubmitNoteCounter.Text = "0 / 4000";
        lblSubmitNoteCounter.Visible = false;
        pnlSubmitCounter = new Panel();
        pnlSubmitCounter.Dock = DockStyle.Top;
        pnlSubmitCounter.Height = 20;
        pnlSubmitCounter.Controls.Add(lblSubmitNoteCounter);
        pnlSubmitNote.Controls.Add(pnlSubmitCounter);
        pnlSubmitNote.Controls.Add(txtSubmitNote);
        pnlSubmitNote.Controls.Add(lblSubmitNoteTitle);

        // Return note
        pnlReturnNote.Dock = DockStyle.Top;
        pnlReturnNote.Height = 110;
        pnlReturnNote.Padding = new Padding(0, 4, 0, 4);
        pnlReturnNote.Visible = false;
        lblReturnNoteTitle.Dock = DockStyle.Top;
        lblReturnNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReturnNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblReturnNoteTitle.Text = "Lý do trả hồ sơ yêu cầu chỉnh sửa:";
        lblReturnNoteTitle.Height = 24;
        txtReturnNote.Dock = DockStyle.Top;
        txtReturnNote.Multiline = true;
        txtReturnNote.Height = 60;
        txtReturnNote.ScrollBars = ScrollBars.Vertical;
        txtReturnNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReturnNoteCounter.Dock = DockStyle.Right;
        lblReturnNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReturnNoteCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblReturnNoteCounter.Text = "0 / 4000";
        lblReturnNoteCounter.Visible = false;
        pnlReturnCounter = new Panel();
        pnlReturnCounter.Dock = DockStyle.Top;
        pnlReturnCounter.Height = 20;
        pnlReturnCounter.Controls.Add(lblReturnNoteCounter);
        pnlReturnNote.Controls.Add(pnlReturnCounter);
        pnlReturnNote.Controls.Add(txtReturnNote);
        pnlReturnNote.Controls.Add(lblReturnNoteTitle);

        // Approve note
        pnlApproveNote.Dock = DockStyle.Top;
        pnlApproveNote.Height = 110;
        pnlApproveNote.Padding = new Padding(0, 4, 0, 4);
        pnlApproveNote.Visible = false;
        lblApproveNoteTitle.Dock = DockStyle.Top;
        lblApproveNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblApproveNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblApproveNoteTitle.Text = "Ý kiến duyệt:";
        lblApproveNoteTitle.Height = 24;
        txtApproveNote.Dock = DockStyle.Top;
        txtApproveNote.Multiline = true;
        txtApproveNote.Height = 60;
        txtApproveNote.ScrollBars = ScrollBars.Vertical;
        txtApproveNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblApproveNoteCounter.Dock = DockStyle.Right;
        lblApproveNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblApproveNoteCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblApproveNoteCounter.Text = "0 / 4000";
        lblApproveNoteCounter.Visible = false;
        pnlApproveCounter = new Panel();
        pnlApproveCounter.Dock = DockStyle.Top;
        pnlApproveCounter.Height = 20;
        pnlApproveCounter.Controls.Add(lblApproveNoteCounter);
        pnlApproveNote.Controls.Add(pnlApproveCounter);
        pnlApproveNote.Controls.Add(txtApproveNote);
        pnlApproveNote.Controls.Add(lblApproveNoteTitle);

        // Publish note
        pnlPublishNote.Dock = DockStyle.Top;
        pnlPublishNote.Height = 110;
        pnlPublishNote.Padding = new Padding(0, 4, 0, 4);
        pnlPublishNote.Visible = false;
        lblPublishNoteTitle.Dock = DockStyle.Top;
        lblPublishNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPublishNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblPublishNoteTitle.Text = "Ghi chú công bố:";
        lblPublishNoteTitle.Height = 24;
        txtPublishNote.Dock = DockStyle.Top;
        txtPublishNote.Multiline = true;
        txtPublishNote.Height = 60;
        txtPublishNote.ScrollBars = ScrollBars.Vertical;
        txtPublishNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublishNoteCounter.Dock = DockStyle.Right;
        lblPublishNoteCounter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblPublishNoteCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblPublishNoteCounter.Text = "0 / 4000";
        lblPublishNoteCounter.Visible = false;
        pnlPublishCounter = new Panel();
        pnlPublishCounter.Dock = DockStyle.Top;
        pnlPublishCounter.Height = 20;
        pnlPublishCounter.Controls.Add(lblPublishNoteCounter);
        pnlPublishNote.Controls.Add(pnlPublishCounter);
        pnlPublishNote.Controls.Add(txtPublishNote);
        pnlPublishNote.Controls.Add(lblPublishNoteTitle);

        pnlCheckboxes.Dock = DockStyle.Top;
        pnlCheckboxes.AutoSize = true;
        pnlCheckboxes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCheckboxes.Padding = new Padding(0, 8, 0, 4);
        pnlCheckboxes.Controls.Add(chkAcknowledged);
        pnlCheckboxes.Controls.Add(chkPublicFilesReviewed);

        chkPublicFilesReviewed.Dock = DockStyle.Top;
        chkPublicFilesReviewed.AutoSize = true;
        chkPublicFilesReviewed.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        chkPublicFilesReviewed.ForeColor = Color.FromArgb(2, 132, 199);
        chkPublicFilesReviewed.Text = "Tôi đã kiểm tra nội dung, PDF sẽ công khai và không đưa tài liệu nội bộ vào đó.";
        chkPublicFilesReviewed.Padding = new Padding(0, 0, 0, 6);

        chkAcknowledged.Dock = DockStyle.Top;
        chkAcknowledged.AutoSize = true;
        chkAcknowledged.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        chkAcknowledged.ForeColor = Color.FromArgb(30, 41, 59);
        chkAcknowledged.Text = "Tôi đã kiểm tra hồ sơ, người phê duyệt và hiểu kết quả của thao tác này.";
        chkAcknowledged.Padding = new Padding(0, 0, 0, 6);

        lblActionDirtyHint.Dock = DockStyle.Top;
        lblActionDirtyHint.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblActionDirtyHint.ForeColor = Color.FromArgb(220, 38, 38);
        lblActionDirtyHint.AutoSize = true;
        lblActionDirtyHint.Visible = false;
        lblActionDirtyHint.Text = "Thông tin hồ sơ đã thay đổi chưa lưu. Vui lòng bấm 'Lưu hồ sơ' trước khi trình.";

        // ==========================================
        // Tab 3: Lịch sử & kiểm toán (tabHistory)
        // ==========================================
        tabHistory.Text = "Lịch sử xử lý";
        tabHistory.BackColor = Color.FromArgb(248, 250, 252);
        tabHistory.Controls.Add(pnlHistorySplit);

        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 240;

        // Top Panel: dgvActions
        pnlHistorySplit.Panel1.Controls.Add(dgvActions);
        pnlHistorySplit.Panel1.Padding = new Padding(16, 16, 16, 8);

        dgvActions.Dock = DockStyle.Fill;
        dgvActions.AllowUserToAddRows = false;
        dgvActions.AllowUserToDeleteRows = false;
        dgvActions.ReadOnly = true;
        dgvActions.RowHeadersVisible = false;
        dgvActions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvActions.MultiSelect = false;
        dgvActions.BackgroundColor = Color.White;
        dgvActions.BorderStyle = BorderStyle.None;

        colActionName.HeaderText = "Thao tác";
        colActionName.Name = "colActionName";
        colActionName.Width = 140;

        colActorName.HeaderText = "Người thực hiện";
        colActorName.Name = "colActorName";
        colActorName.Width = 180;

        colAtUtc.HeaderText = "Thời gian";
        colAtUtc.Name = "colAtUtc";
        colAtUtc.Width = 140;

        colActionNote.HeaderText = "Ghi chú thao tác";
        colActionNote.Name = "colActionNote";
        colActionNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        dgvActions.Columns.AddRange(colActionName, colActorName, colAtUtc, colActionNote);

        // Bottom Panel: pnlHistoryDetailCard
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);
        pnlHistorySplit.Panel2.Padding = new Padding(16, 8, 16, 16);

        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.AutoScroll = true;
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Padding = new Padding(20);

        // Controls inside pnlHistoryDetailCard
        pnlHistoryDetailCard.Controls.Add(flpHistFiles);
        pnlHistoryDetailCard.Controls.Add(lblHistFilesTitle);
        pnlHistoryDetailCard.Controls.Add(txtHistActionNote);
        pnlHistoryDetailCard.Controls.Add(lblHistActionNoteTitle);
        pnlHistoryDetailCard.Controls.Add(txtHistAuthorMessage);
        pnlHistoryDetailCard.Controls.Add(lblHistAuthorMessageTitle);
        pnlHistoryDetailCard.Controls.Add(txtHistPublicText);
        pnlHistoryDetailCard.Controls.Add(lblHistPublicTextLabel);
        pnlHistoryDetailCard.Controls.Add(txtHistPublicTitle);
        pnlHistoryDetailCard.Controls.Add(lblHistPublicTitleLabel);
        pnlHistoryDetailCard.Controls.Add(txtHistFindings);
        pnlHistoryDetailCard.Controls.Add(lblHistFindingsTitle);
        pnlHistoryDetailCard.Controls.Add(txtHistResponseNote);
        pnlHistoryDetailCard.Controls.Add(lblHistResponseTitle);
        pnlHistoryDetailCard.Controls.Add(txtHistProcessBasis);
        pnlHistoryDetailCard.Controls.Add(lblHistProcessBasisTitle);
        pnlHistoryDetailCard.Controls.Add(tblHistoryMeta);
        pnlHistoryDetailCard.Controls.Add(lblHistoryDetailTitle);

        lblHistoryDetailTitle.Dock = DockStyle.Top;
        lblHistoryDetailTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblHistoryDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblHistoryDetailTitle.Text = "Chi tiết phiên bản ghi nhận tại thao tác:";
        lblHistoryDetailTitle.Height = 30;

        tblHistoryMeta.Dock = DockStyle.Top;
        tblHistoryMeta.AutoSize = true;
        tblHistoryMeta.ColumnCount = 2;
        tblHistoryMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblHistoryMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblHistoryMeta.Padding = new Padding(0, 4, 0, 8);

        lblHistMetaVersionTitle.Text = "Phiên bản và trạng thái:";
        lblHistMetaVersionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistMetaVersionValue.Text = "—";
        lblHistMetaKindTitle.Text = "Phân loại:";
        lblHistMetaKindTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistMetaKindValue.Text = "—";
        lblHistMetaEditorTitle.Text = "Biên tập viên:";
        lblHistMetaEditorTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistMetaEditorValue.Text = "—";
        lblHistMetaAuthorityTitle.Text = "Tổng biên tập phê duyệt:";
        lblHistMetaAuthorityTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistMetaAuthorityValue.Text = "—";
        lblHistMetaSavedTitle.Text = "Thời điểm lưu:";
        lblHistMetaSavedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistMetaSavedValue.Text = "—";
        lblHistMetaStateTitle.Text = "Trạng thái phiên bản:";
        lblHistMetaStateTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistMetaStateValue.Text = "—";

        tblHistoryMeta.Controls.Add(lblHistMetaVersionTitle, 0, 0);
        tblHistoryMeta.Controls.Add(lblHistMetaVersionValue, 1, 0);
        tblHistoryMeta.Controls.Add(lblHistMetaKindTitle, 0, 1);
        tblHistoryMeta.Controls.Add(lblHistMetaKindValue, 1, 1);
        tblHistoryMeta.Controls.Add(lblHistMetaEditorTitle, 0, 2);
        tblHistoryMeta.Controls.Add(lblHistMetaEditorValue, 1, 2);
        tblHistoryMeta.Controls.Add(lblHistMetaAuthorityTitle, 0, 3);
        tblHistoryMeta.Controls.Add(lblHistMetaAuthorityValue, 1, 3);
        tblHistoryMeta.Controls.Add(lblHistMetaSavedTitle, 0, 4);
        tblHistoryMeta.Controls.Add(lblHistMetaSavedValue, 1, 4);
        tblHistoryMeta.Controls.Add(lblHistMetaStateTitle, 0, 5);
        tblHistoryMeta.Controls.Add(lblHistMetaStateValue, 1, 5);

        lblHistProcessBasisTitle.Dock = DockStyle.Top;
        lblHistProcessBasisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistProcessBasisTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistProcessBasisTitle.Padding = new Padding(0, 6, 0, 0);
        lblHistProcessBasisTitle.Text = "Căn cứ xử lý:";
        lblHistProcessBasisTitle.Height = 26;
        txtHistProcessBasis.Dock = DockStyle.Top;
        txtHistProcessBasis.Multiline = true;
        txtHistProcessBasis.Height = 60;
        txtHistProcessBasis.ScrollBars = ScrollBars.Vertical;
        txtHistProcessBasis.ReadOnly = true;
        txtHistProcessBasis.BackColor = Color.FromArgb(248, 250, 252);
        txtHistProcessBasis.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistResponseTitle.Dock = DockStyle.Top;
        lblHistResponseTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistResponseTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistResponseTitle.Padding = new Padding(0, 6, 0, 0);
        lblHistResponseTitle.Text = "Chi tiết giải trình:";
        lblHistResponseTitle.Height = 26;
        txtHistResponseNote.Dock = DockStyle.Top;
        txtHistResponseNote.Multiline = true;
        txtHistResponseNote.Height = 60;
        txtHistResponseNote.ScrollBars = ScrollBars.Vertical;
        txtHistResponseNote.ReadOnly = true;
        txtHistResponseNote.BackColor = Color.FromArgb(248, 250, 252);
        txtHistResponseNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistFindingsTitle.Dock = DockStyle.Top;
        lblHistFindingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistFindingsTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistFindingsTitle.Padding = new Padding(0, 6, 0, 0);
        lblHistFindingsTitle.Text = "Kết luận xác minh:";
        lblHistFindingsTitle.Height = 26;
        txtHistFindings.Dock = DockStyle.Top;
        txtHistFindings.Multiline = true;
        txtHistFindings.Height = 60;
        txtHistFindings.ScrollBars = ScrollBars.Vertical;
        txtHistFindings.ReadOnly = true;
        txtHistFindings.BackColor = Color.FromArgb(248, 250, 252);
        txtHistFindings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistPublicTitleLabel.Dock = DockStyle.Top;
        lblHistPublicTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistPublicTitleLabel.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistPublicTitleLabel.Padding = new Padding(0, 6, 0, 0);
        lblHistPublicTitleLabel.Text = "Tiêu đề công khai:";
        lblHistPublicTitleLabel.Height = 26;
        txtHistPublicTitle.Dock = DockStyle.Top;
        txtHistPublicTitle.Multiline = true;
        txtHistPublicTitle.Height = 60;
        txtHistPublicTitle.ScrollBars = ScrollBars.Vertical;
        txtHistPublicTitle.ReadOnly = true;
        txtHistPublicTitle.BackColor = Color.FromArgb(248, 250, 252);
        txtHistPublicTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistPublicTextLabel.Dock = DockStyle.Top;
        lblHistPublicTextLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistPublicTextLabel.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistPublicTextLabel.Padding = new Padding(0, 6, 0, 0);
        lblHistPublicTextLabel.Text = "Nội dung công khai:";
        lblHistPublicTextLabel.Height = 26;
        txtHistPublicText.Dock = DockStyle.Top;
        txtHistPublicText.Multiline = true;
        txtHistPublicText.Height = 60;
        txtHistPublicText.ScrollBars = ScrollBars.Vertical;
        txtHistPublicText.ReadOnly = true;
        txtHistPublicText.BackColor = Color.FromArgb(248, 250, 252);
        txtHistPublicText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistAuthorMessageTitle.Dock = DockStyle.Top;
        lblHistAuthorMessageTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistAuthorMessageTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistAuthorMessageTitle.Padding = new Padding(0, 6, 0, 0);
        lblHistAuthorMessageTitle.Text = "Thông báo gửi tác giả:";
        lblHistAuthorMessageTitle.Height = 26;
        txtHistAuthorMessage.Dock = DockStyle.Top;
        txtHistAuthorMessage.Multiline = true;
        txtHistAuthorMessage.Height = 60;
        txtHistAuthorMessage.ScrollBars = ScrollBars.Vertical;
        txtHistAuthorMessage.ReadOnly = true;
        txtHistAuthorMessage.BackColor = Color.FromArgb(248, 250, 252);
        txtHistAuthorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistActionNoteTitle.Dock = DockStyle.Top;
        lblHistActionNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistActionNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistActionNoteTitle.Padding = new Padding(0, 6, 0, 0);
        lblHistActionNoteTitle.Text = "Ghi chú xử lý:";
        lblHistActionNoteTitle.Height = 26;
        txtHistActionNote.Dock = DockStyle.Top;
        txtHistActionNote.Multiline = true;
        txtHistActionNote.Height = 60;
        txtHistActionNote.ScrollBars = ScrollBars.Vertical;
        txtHistActionNote.ReadOnly = true;
        txtHistActionNote.BackColor = Color.FromArgb(248, 250, 252);
        txtHistActionNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        lblHistFilesTitle.Dock = DockStyle.Top;
        lblHistFilesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHistFilesTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblHistFilesTitle.Padding = new Padding(0, 8, 0, 0);
        lblHistFilesTitle.Text = "Các file PDF đính kèm tại phiên này:";
        lblHistFilesTitle.Height = 28;

        flpHistFiles.Dock = DockStyle.Top;
        flpHistFiles.AutoSize = true;
        flpHistFiles.FlowDirection = FlowDirection.LeftToRight;
        flpHistFiles.WrapContents = false;
        flpHistFiles.Controls.Add(btnHistEvidence);
        flpHistFiles.Controls.Add(btnHistNoticePdf);
        flpHistFiles.Controls.Add(btnHistCorrectedPdf);

        btnHistEvidence.Text = "Mở PDF Bằng chứng";
        btnHistEvidence.Size = new Size(160, 32);
        btnHistEvidence.BackColor = Color.FromArgb(240, 240, 240);
        btnHistEvidence.FlatStyle = FlatStyle.Flat;

        btnHistNoticePdf.Text = "Mở PDF Thông báo";
        btnHistNoticePdf.Size = new Size(160, 32);
        btnHistNoticePdf.BackColor = Color.FromArgb(240, 240, 240);
        btnHistNoticePdf.FlatStyle = FlatStyle.Flat;

        btnHistCorrectedPdf.Text = "Mở PDF Bản sửa";
        btnHistCorrectedPdf.Size = new Size(160, 32);
        btnHistCorrectedPdf.BackColor = Color.FromArgb(240, 240, 240);
        btnHistCorrectedPdf.FlatStyle = FlatStyle.Flat;

        // ==========================================
        // Footer (pnlFooter)
        // ==========================================
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(20, 10, 20, 12);
        pnlFooter.Controls.Add(lblFooterHint);
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Controls.Add(pnlFooterBorder);

        pnlFooterBorder.Dock = DockStyle.Top;
        pnlFooterBorder.Height = 1;
        pnlFooterBorder.BackColor = Color.FromArgb(226, 232, 240);

        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Padding = new Padding(0, 8, 0, 4);
        flpFooterButtons.Controls.Add(btnExecute);
        flpFooterButtons.Controls.Add(btnNewDossier);
        flpFooterButtons.Controls.Add(btnCloseFooter);

        btnExecute.Text = "Lưu hồ sơ";
        btnExecute.Size = new Size(180, 38);
        btnExecute.BackColor = Color.FromArgb(29, 161, 242);
        btnExecute.ForeColor = Color.White;
        btnExecute.FlatStyle = FlatStyle.Flat;
        btnExecute.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        btnNewDossier.Text = "Lập hồ sơ tiếp theo";
        btnNewDossier.Size = new Size(160, 38);
        btnNewDossier.BackColor = Color.FromArgb(240, 240, 240);
        btnNewDossier.FlatStyle = FlatStyle.Flat;
        btnNewDossier.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNewDossier.Visible = false;

        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.Size = new Size(90, 38);
        btnCloseFooter.BackColor = Color.FromArgb(240, 240, 240);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        lblFooterHint.Dock = DockStyle.Top;
        lblFooterHint.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterHint.AutoSize = true;
        lblFooterHint.Padding = new Padding(0, 0, 0, 4);
        lblFooterHint.Text = "";

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1060, 800);
        Controls.Add(pnlRoot);
        Font = new Font("Segoe UI", 9F);
        Text = "Hồ sơ đính chính / thu hồi sau xuất bản";

        pnlRoot.ResumeLayout(false);
        pnlRoot.PerformLayout();
        pnlHeader.ResumeLayout(false);
        flpHeaderButtons.ResumeLayout(false);
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        pnlBanners.ResumeLayout(false);
        pnlRecoveryBanner.ResumeLayout(false);
        pnlOutcomeBanner.ResumeLayout(false);
        pnlErrorBanner.ResumeLayout(false);
        pnlNoticeBanner.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        tabPublishedBasis.ResumeLayout(false);
        pnlPublishedScroll.ResumeLayout(false);
        pnlPublishedScroll.PerformLayout();
        pnlPublishedCard.ResumeLayout(false);
        pnlPublishedCard.PerformLayout();
        tblPublishedMeta.ResumeLayout(false);
        tblPublishedMeta.PerformLayout();
        pnlOriginalPdfRow.ResumeLayout(false);
        pnlOriginalPdfRow.PerformLayout();
        flpOriginalPdfButtons.ResumeLayout(false);
        pnlAuthorsCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
        tabDossier.ResumeLayout(false);
        pnlDossierScroll.ResumeLayout(false);
        pnlDossierScroll.PerformLayout();
        pnlKindCard.ResumeLayout(false);
        pnlKindCard.PerformLayout();
        pnlAuthorityCard.ResumeLayout(false);
        pnlAuthorityCard.PerformLayout();
        pnlProcessBasisCard.ResumeLayout(false);
        pnlProcessBasisCard.PerformLayout();
        pnlProcessBasisFooter.ResumeLayout(false);
        pnlResponseNoteFooter.ResumeLayout(false);
        pnlFindingsCard.ResumeLayout(false);
        pnlFindingsCard.PerformLayout();
        pnlFindingsFooter.ResumeLayout(false);
        pnlEvidenceCard.ResumeLayout(false);
        pnlEvidenceRow.ResumeLayout(false);
        pnlEvidenceRow.PerformLayout();
        flpEvidenceButtons.ResumeLayout(false);
        pnlPublicBlockCard.ResumeLayout(false);
        pnlPublicBlockCard.PerformLayout();
        pnlPublicTitleFooter.ResumeLayout(false);
        pnlPublicTextFooter.ResumeLayout(false);
        pnlNoticePdfRow.ResumeLayout(false);
        pnlNoticePdfRow.PerformLayout();
        flpNoticePdfButtons.ResumeLayout(false);
        pnlCorrectedPdfRow.ResumeLayout(false);
        pnlCorrectedPdfRow.PerformLayout();
        flpCorrectedPdfButtons.ResumeLayout(false);
        pnlAuthorMessageCard.ResumeLayout(false);
        pnlAuthorMessageCard.PerformLayout();
        pnlAuthorMessageFooter.ResumeLayout(false);
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        flpActionRadios.ResumeLayout(false);
        flpActionRadios.PerformLayout();
        pnlActionNotes.ResumeLayout(false);
        pnlSaveNote.ResumeLayout(false);
        pnlSaveNote.PerformLayout();
        pnlSubmitNote.ResumeLayout(false);
        pnlSubmitNote.PerformLayout();
        pnlReturnNote.ResumeLayout(false);
        pnlReturnNote.PerformLayout();
        pnlApproveNote.ResumeLayout(false);
        pnlApproveNote.PerformLayout();
        pnlPublishNote.ResumeLayout(false);
        pnlPublishNote.PerformLayout();
        pnlCheckboxes.ResumeLayout(false);
        pnlCheckboxes.PerformLayout();
        tabHistory.ResumeLayout(false);
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvActions).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistoryDetailCard.PerformLayout();
        tblHistoryMeta.ResumeLayout(false);
        tblHistoryMeta.PerformLayout();
        flpHistFiles.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    // Controls declarations
    private Panel pnlRoot;
    private Panel pnlHeader;
    private FlowLayoutPanel flpHeaderButtons;
    private Button btnClose;
    private Button btnReload;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblStageBadge;
    private Label lblKindBadge;
    private Label lblRoleBadge;
    private Label lblRetractedBadge;
    private Label lblArticleCodeAndStatus;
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
    private TabPage tabPublishedBasis;
    private TabPage tabDossier;
    private TabPage tabHistory;

    // Tab 1: Published Basis
    private Panel pnlPublishedScroll;
    private Panel pnlPublishedCard;
    private Label lblPublishedBasisTitle;
    private TableLayoutPanel tblPublishedMeta;
    private Label lblMetaIssueTitle;
    private Label lblMetaIssueValue;
    private Label lblMetaDoiTitle;
    private Label lblMetaDoiValue;
    private Label lblMetaPagesTitle;
    private Label lblMetaPagesValue;
    private Label lblMetaPublishedTitle;
    private Label lblMetaPublishedValue;
    private Label lblMetaHoldTitle;
    private Label lblMetaHoldValue;
    private Label lblMetaRetractedTitle;
    private Label lblMetaRetractedValue;
    private Label lblOriginalPdfSectionTitle;
    private Panel pnlOriginalPdfRow;
    private Label lblOriginalPdfInfo;
    private FlowLayoutPanel flpOriginalPdfButtons;
    private Button btnOpenOriginalPdf;
    private Button btnDownloadOriginalPdf;
    private Panel pnlAuthorsCard;
    private Label lblAuthorsTitle;
    private DataGridView dgvAuthors;
    private DataGridViewTextBoxColumn colAuthorId;
    private DataGridViewTextBoxColumn colAuthorName;
    private DataGridViewTextBoxColumn colAuthorEmail;

    // Tab 2: Dossier
    private Panel pnlDossierScroll;
    private Panel pnlKindCard;
    private Label lblKindTitle;
    private QL_TapChi_WinForms.UI.Components.RadioChoiceGroup cboKind;
    private Label lblKindNotice;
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
    private Label lblFindingsTitle;
    private TextBox txtFindings;
    private Panel pnlFindingsFooter;
    private Label lblFindingsCounter;
    private Panel pnlEvidenceCard;
    private Label lblEvidenceTitle;
    private Label lblEvidenceSubTitle;
    private Panel pnlEvidenceRow;
    private Label lblEvidenceInfo;
    private FlowLayoutPanel flpEvidenceButtons;
    private Button btnBrowseEvidence;
    private Button btnClearEvidence;
    private Button btnOpenEvidence;
    private Button btnDownloadEvidence;

    // Public block card
    private Panel pnlPublicBlockCard;
    private Label lblPublicBlockHeader;
    private Label lblPublicBlockSubtitle;
    private Label lblPublicTitleLabel;
    private TextBox txtPublicTitle;
    private Panel pnlPublicTitleFooter;
    private Label lblPublicTitleCounter;
    private Label lblPublicTextLabel;
    private TextBox txtPublicText;
    private Panel pnlPublicTextFooter;
    private Label lblPublicTextCounter;
    private Label lblNoticePdfTitle;
    private Panel pnlNoticePdfRow;
    private Label lblNoticePdfInfo;
    private FlowLayoutPanel flpNoticePdfButtons;
    private Button btnBrowseNoticePdf;
    private Button btnClearNoticePdf;
    private Button btnOpenNoticePdf;
    private Button btnDownloadNoticePdf;
    private Label lblCorrectedPdfTitle;
    private Panel pnlCorrectedPdfRow;
    private Label lblCorrectedPdfInfo;
    private FlowLayoutPanel flpCorrectedPdfButtons;
    private Button btnBrowseCorrectedPdf;
    private Button btnClearCorrectedPdf;
    private Button btnOpenCorrectedPdf;
    private Button btnDownloadCorrectedPdf;

    private Panel pnlAuthorMessageCard;
    private Label lblAuthorMessageCardTitle;
    private Label lblAuthorMessageSubtitle;
    private TextBox txtAuthorMessage;
    private Panel pnlAuthorMessageFooter;
    private Label lblAuthorMessageCounter;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private FlowLayoutPanel flpActionRadios;
    private RadioButton radSave;
    private RadioButton radSubmit;
    private RadioButton radReturn;
    private RadioButton radApprove;
    private RadioButton radPublish;
    private Panel pnlActionNotes;
    private Panel pnlSaveNote;
    private Label lblSaveNoteTitle;
    private TextBox txtSaveNote;
    private Label lblSaveNoteCounter;
    private Panel pnlSubmitNote;
    private Label lblSubmitNoteTitle;
    private TextBox txtSubmitNote;
    private Label lblSubmitNoteCounter;
    private Panel pnlReturnNote;
    private Label lblReturnNoteTitle;
    private TextBox txtReturnNote;
    private Label lblReturnNoteCounter;
    private Panel pnlApproveNote;
    private Label lblApproveNoteTitle;
    private TextBox txtApproveNote;
    private Label lblApproveNoteCounter;
    private Panel pnlPublishNote;
    private Label lblPublishNoteTitle;
    private TextBox txtPublishNote;
    private Label lblPublishNoteCounter;
    private Panel pnlCheckboxes;
    private CheckBox chkPublicFilesReviewed;
    private CheckBox chkAcknowledged;
    private Label lblActionDirtyHint;

    // Tab 3: History
    private SplitContainer pnlHistorySplit;
    private DataGridView dgvActions;
    private DataGridViewTextBoxColumn colActionName;
    private DataGridViewTextBoxColumn colActorName;
    private DataGridViewTextBoxColumn colAtUtc;
    private DataGridViewTextBoxColumn colActionNote;
    private Panel pnlHistoryDetailCard;
    private Label lblHistoryDetailTitle;
    private TableLayoutPanel tblHistoryMeta;
    private Label lblHistMetaVersionTitle;
    private Label lblHistMetaVersionValue;
    private Label lblHistMetaKindTitle;
    private Label lblHistMetaKindValue;
    private Label lblHistMetaEditorTitle;
    private Label lblHistMetaEditorValue;
    private Label lblHistMetaAuthorityTitle;
    private Label lblHistMetaAuthorityValue;
    private Label lblHistMetaSavedTitle;
    private Label lblHistMetaSavedValue;
    private Label lblHistMetaStateTitle;
    private Label lblHistMetaStateValue;
    private Label lblHistProcessBasisTitle;
    private TextBox txtHistProcessBasis;
    private Label lblHistResponseTitle;
    private TextBox txtHistResponseNote;
    private Label lblHistFindingsTitle;
    private TextBox txtHistFindings;
    private Label lblHistPublicTitleLabel;
    private TextBox txtHistPublicTitle;
    private Label lblHistPublicTextLabel;
    private TextBox txtHistPublicText;
    private Label lblHistAuthorMessageTitle;
    private TextBox txtHistAuthorMessage;
    private Label lblHistActionNoteTitle;
    private TextBox txtHistActionNote;
    private Label lblHistFilesTitle;
    private FlowLayoutPanel flpHistFiles;
    private Button btnHistEvidence;
    private Button btnHistNoticePdf;
    private Button btnHistCorrectedPdf;

    // Footer
    private Panel pnlFooter;
    private Panel pnlFooterBorder;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnCloseFooter;
    private Button btnNewDossier;
    private Button btnExecute;
    private Label lblFooterHint;
    private Panel pnlSaveCounter;
    private Panel pnlSubmitCounter;
    private Panel pnlReturnCounter;
    private Panel pnlApproveCounter;
    private Panel pnlPublishCounter;
}
