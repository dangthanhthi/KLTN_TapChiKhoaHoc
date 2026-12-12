using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmSoDuyetBaiBao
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

        private void InitializeComponent()
        {
        articleProgress = new QL_TapChi_WinForms.UI.Components.ArticleProgressControl();
        articleProgress.Dock = DockStyle.Top;
            // Root & Main Structure
            pnlHeader = new Panel();
            tlpHeaderTop = new TableLayoutPanel();
            flpBadges = new FlowLayoutPanel();
            lblArticleCode = new Label();
            lblArticleStatus = new Label();
            lblReceivedAt = new Label();
            flpHeaderRight = new FlowLayoutPanel();
            stepperControl = new WorkflowStepperControl();
            btnReload = new ModernButton();
            lblLoadError = new Label();
            lblTitleVi = new Label();
            lblTitleEn = new Label();
            tlpHeaderMeta = new TableLayoutPanel();
            lblSubmitter = new Label();
            lblField = new Label();
            lblWorkflowStageTitle = new Label();
            components = new System.ComponentModel.Container();
            tipDetails = new ToolTip(components);
            tipDetails.AutoPopDelay = 8000;
            tipDetails.InitialDelay = 400;
            tipDetails.ReshowDelay = 200;
            tipDetails.ShowAlways = true;

            // Main Body Split
            pnlBody = new Panel();
            tlpMainSplit = new TableLayoutPanel();

            // Left Dossier (60%)
            pnlLeftDossier = new Panel();
            
            // Files Card
            pnlFilesCard = new Panel();
            tlpFilesHeader = new TableLayoutPanel();
            lblFilesCardTitle = new Label();
            flpFilesActions = new FlowLayoutPanel();
            btnOpenFile = new ModernButton();
            btnDownloadFile = new ModernButton();
            dgvDossierFiles = new DataGridView();
            colFileName = new DataGridViewTextBoxColumn();
            colFileType = new DataGridViewTextBoxColumn();
            colFileRound = new DataGridViewTextBoxColumn();
            colFileSize = new DataGridViewTextBoxColumn();

            // Abstract Card
            pnlAbstractCard = new Panel();
            tlpAbstractHeader = new TableLayoutPanel();
            lblAbstractCardTitle = new Label();
            flpAbstractToggles = new FlowLayoutPanel();
            btnAbstractVi = new ModernButton();
            btnAbstractEn = new ModernButton();
            txtAbstract = new TextBox();
            lblKeywords = new Label();

            // Coauthors Card
            pnlCoauthorsCard = new Panel();
            lblCoauthorsHeader = new Label();
            pnlCoauthorsContent = new Panel();
            lblCoauthorsList = new Label();

            // History Card
            pnlHistory = new Panel();
            lblHistoryHeader = new Label();
            pnlHistoryContent = new Panel();
            lblHistoryList = new Label();

            // Right Screening Steps (40%)
            pnlRightScreening = new Panel();
            pnlStepsTabBar = new TableLayoutPanel();
            btnStepProfile = new ModernButton();
            btnStepSimilarity = new ModernButton();
            btnStepProposal = new ModernButton();
            btnStepSubmit = new ModernButton();

            pnlStepContentContainer = new Panel();

            // Step 0: Profile Checklist
            pnlStep0Profile = new Panel();
            lblStep0Title = new Label();
            lblStep0Desc = new Label();
            chkMetadataReviewed = new CheckBox();
            chkOriginalFileReviewed = new CheckBox();
            chkAttachmentsReviewed = new CheckBox();
            pnlStep0Notice = new Panel();
            lblStep0Notice = new Label();

            // Step 1: Similarity
            pnlStep1Similarity = new Panel();
            lblStep1Title = new Label();
            lblStep1Desc = new Label();
            pnlSimilarityWebCard = new Panel();
            btnOpenSimilarityWebsite = new ModernButton();
            lblOpenSimilarityDesc = new Label();
            pnlManualSimilarityCard = new Panel();
            lblSimilarityCheckerTitle = new Label();
            txtSimilarityCheckerName = new TextBox();
            lblSimilarityPercentTitle = new Label();
            pnlPercentRow = new FlowLayoutPanel();
            txtSimilarityPercent = new TextBox();
            lblPercentHint = new Label();
            lblSimilarityReportTitle = new Label();
            tlpReportRow = new TableLayoutPanel();
            txtSimilarityReportPath = new TextBox();
            btnSelectSimilarityReport = new ModernButton();
            pnlManualSimilarityResult = new Panel();
            lblManualSimilarityResult = new Label();
            pnlSimilarityActions = new Panel();
            btnSaveSimilarity = new ModernButton();
            lblSaveSimilarityHint = new Label();
            pnlSimilarityCard = new Panel();
            lblSimilarityStatus = new Label();
            lblSimilarityNote = new Label();

            // Step 2: Proposal
            pnlStep2Proposal = new Panel();
            lblStep2Title = new Label();
            lblStep2Desc = new Label();
            flpRecommendations = new FlowLayoutPanel();
            rdoTransferToReview = new RadioButton();
            rdoRecommendRejection = new RadioButton();
            rdoRequestException = new RadioButton();
            lblProposalNotesTitle = new Label();
            txtProposalNotes = new TextBox();

            // Step 3: Review & Submit
            pnlStep3Submit = new Panel();
            lblStep3Title = new Label();
            lblStep3Desc = new Label();
            pnlStep3Notice = new Panel();
            lblStep3Notice = new Label();

            // Footer
            pnlFooter = new Panel();
            tlpFooter = new TableLayoutPanel();
            lblActionAvailability = new Label();
            flpFooterActions = new FlowLayoutPanel();
            btnClose = new ModernButton();
            btnSubmit = new ModernButton();
            btnNext = new ModernButton();
            btnBack = new ModernButton();
            btnRequestSupplement = new ModernButton();

            // Suspend layout
            pnlHeader.SuspendLayout();
            tlpHeaderTop.SuspendLayout();
            flpBadges.SuspendLayout();
            flpHeaderRight.SuspendLayout();
            tlpHeaderMeta.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMainSplit.SuspendLayout();
            pnlLeftDossier.SuspendLayout();
            pnlFilesCard.SuspendLayout();
            tlpFilesHeader.SuspendLayout();
            flpFilesActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDossierFiles).BeginInit();
            pnlAbstractCard.SuspendLayout();
            tlpAbstractHeader.SuspendLayout();
            flpAbstractToggles.SuspendLayout();
            pnlCoauthorsCard.SuspendLayout();
            pnlHistory.SuspendLayout();
            pnlRightScreening.SuspendLayout();
            pnlStepsTabBar.SuspendLayout();
            pnlStepContentContainer.SuspendLayout();
            pnlStep0Profile.SuspendLayout();
            pnlStep0Notice.SuspendLayout();
            pnlStep1Similarity.SuspendLayout();
            pnlSimilarityWebCard.SuspendLayout();
            pnlManualSimilarityCard.SuspendLayout();
            pnlPercentRow.SuspendLayout();
            tlpReportRow.SuspendLayout();
            pnlManualSimilarityResult.SuspendLayout();
            pnlSimilarityActions.SuspendLayout();
            pnlSimilarityCard.SuspendLayout();
            pnlStep2Proposal.SuspendLayout();
            flpRecommendations.SuspendLayout();
            pnlStep3Submit.SuspendLayout();
            pnlStep3Notice.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFooter.SuspendLayout();
            flpFooterActions.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.AutoSize = true;
            pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(tlpHeaderMeta);
            pnlHeader.Controls.Add(lblTitleEn);
            pnlHeader.Controls.Add(lblTitleVi);
            pnlHeader.Controls.Add(lblLoadError);
            pnlHeader.Controls.Add(tlpHeaderTop);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(16, 12, 16, 12);
            pnlHeader.Size = new Size(1184, 150);
            pnlHeader.TabIndex = 0;

            // 
            // tlpHeaderTop
            // 
            tlpHeaderTop.AutoSize = true;
            tlpHeaderTop.ColumnCount = 2;
            tlpHeaderTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpHeaderTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpHeaderTop.Controls.Add(flpBadges, 0, 0);
            tlpHeaderTop.Controls.Add(flpHeaderRight, 1, 0);
            tlpHeaderTop.Dock = DockStyle.Top;
            tlpHeaderTop.Location = new Point(16, 12);
            tlpHeaderTop.Margin = new Padding(0);
            tlpHeaderTop.Name = "tlpHeaderTop";
            tlpHeaderTop.RowCount = 1;
            tlpHeaderTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeaderTop.Size = new Size(1152, 34);
            tlpHeaderTop.TabIndex = 0;

            // 
            // flpBadges
            // 
            flpBadges.AutoSize = true;
            flpBadges.Controls.Add(lblArticleCode);
            flpBadges.Controls.Add(lblArticleStatus);
            flpBadges.Controls.Add(lblReceivedAt);
            flpBadges.Dock = DockStyle.Fill;
            flpBadges.Location = new Point(0, 0);
            flpBadges.Margin = new Padding(0);
            flpBadges.Name = "flpBadges";
            flpBadges.Size = new Size(633, 34);
            flpBadges.TabIndex = 0;
            flpBadges.WrapContents = false;

            // 
            // lblArticleCode
            // 
            lblArticleCode.AutoSize = true;
            lblArticleCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblArticleCode.ForeColor = Color.FromArgb(29, 161, 242);
            lblArticleCode.Location = new Point(0, 4);
            lblArticleCode.Margin = new Padding(0, 4, 10, 4);
            lblArticleCode.Name = "lblArticleCode";
            lblArticleCode.Size = new Size(88, 22);
            lblArticleCode.TabIndex = 0;
            lblArticleCode.Text = "JST-0000";

            // 
            // lblArticleStatus
            // 
            lblArticleStatus.AutoSize = true;
            lblArticleStatus.BackColor = Color.FromArgb(224, 242, 254);
            lblArticleStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblArticleStatus.ForeColor = Color.FromArgb(2, 132, 199);
            lblArticleStatus.Location = new Point(98, 3);
            lblArticleStatus.Margin = new Padding(0, 3, 10, 3);
            lblArticleStatus.Name = "lblArticleStatus";
            lblArticleStatus.Padding = new Padding(10, 4, 10, 4);
            lblArticleStatus.Size = new Size(125, 29);
            lblArticleStatus.TabIndex = 1;
            lblArticleStatus.Text = "Chờ sơ duyệt";

            // 
            // lblReceivedAt
            // 
            lblReceivedAt.AutoSize = true;
            lblReceivedAt.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblReceivedAt.ForeColor = Color.FromArgb(107, 118, 132);
            lblReceivedAt.Location = new Point(233, 5);
            lblReceivedAt.Margin = new Padding(0, 5, 0, 4);
            lblReceivedAt.Name = "lblReceivedAt";
            lblReceivedAt.Size = new Size(150, 21);
            lblReceivedAt.TabIndex = 2;
            lblReceivedAt.Text = "Nhận ngày: --/--/----";

            // 
            // flpHeaderRight
            // 
            flpHeaderRight.AutoSize = true;
            flpHeaderRight.Controls.Add(btnReload);
            flpHeaderRight.Controls.Add(stepperControl);
            flpHeaderRight.Dock = DockStyle.Fill;
            flpHeaderRight.FlowDirection = FlowDirection.RightToLeft;
            flpHeaderRight.Location = new Point(633, 0);
            flpHeaderRight.Margin = new Padding(0);
            flpHeaderRight.Name = "flpHeaderRight";
            flpHeaderRight.Size = new Size(519, 34);
            flpHeaderRight.TabIndex = 1;
            flpHeaderRight.WrapContents = false;

            // 
            // btnReload
            // 
            btnReload.AutoSize = true;
            btnReload.BackColor = Color.White;
            btnReload.BorderColor = Color.FromArgb(225, 233, 241);
            btnReload.BorderRadius = 4;
            btnReload.Cursor = Cursors.Hand;
            btnReload.FlatStyle = FlatStyle.Flat;
            btnReload.Font = new Font("Segoe UI", 12F);
            btnReload.ForeColor = Color.FromArgb(61, 74, 87);
            btnReload.Location = new Point(449, 1);
            btnReload.Margin = new Padding(8, 1, 0, 1);
            btnReload.Name = "btnReload";
            btnReload.NormalColor = Color.White;
            btnReload.Padding = new Padding(12, 4, 12, 4);
            btnReload.Size = new Size(80, 36);
            btnReload.TabIndex = 1;
            btnReload.Text = "Tải lại";
            btnReload.UseVisualStyleBackColor = false;

            // 
            // lblWorkflowStageTitle
            // 
            lblWorkflowStageTitle.AutoSize = true;
            lblWorkflowStageTitle.Dock = DockStyle.Top;
            lblWorkflowStageTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWorkflowStageTitle.ForeColor = Color.FromArgb(107, 118, 132);
            lblWorkflowStageTitle.Location = new Point(0, 0);
            lblWorkflowStageTitle.Margin = new Padding(0, 4, 0, 2);
            lblWorkflowStageTitle.Name = "lblWorkflowStageTitle";
            lblWorkflowStageTitle.Size = new Size(160, 21);
            lblWorkflowStageTitle.TabIndex = 5;
            lblWorkflowStageTitle.Text = "Tiến độ xử lý bài báo:";

            // 
            // stepperControl
            // 
            stepperControl.CurrentStatus = "Chờ sơ duyệt";
            stepperControl.Location = new Point(41, 1);
            stepperControl.Margin = new Padding(0, 1, 0, 1);
            stepperControl.Name = "stepperControl";
            stepperControl.Size = new Size(400, 29);
            stepperControl.TabIndex = 0;

            // 
            // lblLoadError
            // 
            lblLoadError.AutoSize = true;
            lblLoadError.BackColor = Color.FromArgb(254, 226, 226);
            lblLoadError.Dock = DockStyle.Top;
            lblLoadError.Font = new Font("Segoe UI", 12F);
            lblLoadError.ForeColor = Color.FromArgb(220, 38, 38);
            lblLoadError.Location = new Point(16, 46);
            lblLoadError.Margin = new Padding(0);
            lblLoadError.Name = "lblLoadError";
            lblLoadError.Padding = new Padding(8, 6, 8, 6);
            lblLoadError.Size = new Size(95, 27);
            lblLoadError.TabIndex = 1;
            lblLoadError.Text = "Thông báo lỗi";
            lblLoadError.Visible = false;

            // 
            // lblTitleVi
            // 
            lblTitleVi.AutoEllipsis = true;
            lblTitleVi.UseMnemonic = false;
            lblTitleVi.Dock = DockStyle.Top;
            lblTitleVi.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
            lblTitleVi.ForeColor = Color.FromArgb(22, 32, 43);
            lblTitleVi.Location = new Point(16, 73);
            lblTitleVi.Margin = new Padding(0);
            lblTitleVi.Name = "lblTitleVi";
            lblTitleVi.Padding = new Padding(0, 6, 0, 2);
            lblTitleVi.Size = new Size(1152, 40);
            lblTitleVi.TabIndex = 2;
            lblTitleVi.Text = "Tiêu đề bản thảo tiếng Việt";

            // 
            // lblTitleEn
            // 
            lblTitleEn.AutoEllipsis = true;
            lblTitleEn.UseMnemonic = false;
            lblTitleEn.Dock = DockStyle.Top;
            lblTitleEn.Font = new Font("Segoe UI", 13F, FontStyle.Italic);
            lblTitleEn.ForeColor = Color.FromArgb(107, 118, 132);
            lblTitleEn.Location = new Point(16, 113);
            lblTitleEn.Margin = new Padding(0);
            lblTitleEn.Name = "lblTitleEn";
            lblTitleEn.Padding = new Padding(0, 0, 0, 4);
            lblTitleEn.Size = new Size(1152, 28);
            lblTitleEn.TabIndex = 3;
            lblTitleEn.Text = "English Manuscript Title";

            // 
            // tlpHeaderMeta
            // 
            tlpHeaderMeta.AutoSize = true;
            tlpHeaderMeta.ColumnCount = 2;
            tlpHeaderMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpHeaderMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpHeaderMeta.Controls.Add(lblSubmitter, 0, 0);
            tlpHeaderMeta.Controls.Add(lblField, 1, 0);
            tlpHeaderMeta.Dock = DockStyle.Top;
            tlpHeaderMeta.Location = new Point(16, 141);
            tlpHeaderMeta.Margin = new Padding(0);
            tlpHeaderMeta.Name = "tlpHeaderMeta";
            tlpHeaderMeta.RowCount = 1;
            tlpHeaderMeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeaderMeta.Size = new Size(1152, 26);
            tlpHeaderMeta.TabIndex = 4;

            // 
            // lblSubmitter
            // 
            lblSubmitter.AutoEllipsis = true;
            lblSubmitter.UseMnemonic = false;
            lblSubmitter.Dock = DockStyle.Fill;
            lblSubmitter.Font = new Font("Segoe UI", 12F);
            lblSubmitter.ForeColor = Color.FromArgb(61, 74, 87);
            lblSubmitter.Location = new Point(0, 0);
            lblSubmitter.Margin = new Padding(0);
            lblSubmitter.Name = "lblSubmitter";
            lblSubmitter.Size = new Size(633, 26);
            lblSubmitter.TabIndex = 0;
            lblSubmitter.Text = "Người gửi: —";

            // 
            // lblField
            // 
            lblField.AutoEllipsis = true;
            lblField.UseMnemonic = false;
            lblField.Dock = DockStyle.Fill;
            lblField.Font = new Font("Segoe UI", 12F);
            lblField.ForeColor = Color.FromArgb(61, 74, 87);
            lblField.Location = new Point(633, 0);
            lblField.Margin = new Padding(0);
            lblField.Name = "lblField";
            lblField.Size = new Size(519, 26);
            lblField.TabIndex = 1;
            lblField.Text = "Chuyên ngành: —";

            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(243, 248, 253);
            pnlBody.Controls.Add(tlpMainSplit);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 150);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16, 12, 16, 12);
            pnlBody.Size = new Size(1184, 550);
            pnlBody.TabIndex = 1;

            // 
            // tlpMainSplit
            // 
            tlpMainSplit.ColumnCount = 2;
            tlpMainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpMainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpMainSplit.Controls.Add(pnlLeftDossier, 0, 0);
            tlpMainSplit.Controls.Add(pnlRightScreening, 1, 0);
            tlpMainSplit.Dock = DockStyle.Fill;
            tlpMainSplit.Location = new Point(16, 12);
            tlpMainSplit.Margin = new Padding(0);
            tlpMainSplit.Name = "tlpMainSplit";
            tlpMainSplit.RowCount = 1;
            tlpMainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMainSplit.Size = new Size(1152, 526);
            tlpMainSplit.TabIndex = 0;

            // 
            // pnlLeftDossier
            // 
            pnlLeftDossier.AutoScroll = true;
            pnlLeftDossier.Controls.Add(pnlHistory);
            pnlLeftDossier.Controls.Add(pnlCoauthorsCard);
            pnlLeftDossier.Controls.Add(pnlAbstractCard);
            pnlLeftDossier.Controls.Add(pnlFilesCard);
            pnlLeftDossier.Dock = DockStyle.Fill;
            pnlLeftDossier.Location = new Point(0, 0);
            pnlLeftDossier.Margin = new Padding(0, 0, 8, 0);
            pnlLeftDossier.Name = "pnlLeftDossier";
            pnlLeftDossier.Padding = new Padding(0, 0, 6, 0);
            pnlLeftDossier.Size = new Size(660, 526);
            pnlLeftDossier.TabIndex = 0;

            // 
            // pnlFilesCard
            // 
            pnlFilesCard.AutoSize = true;
            pnlFilesCard.BackColor = Color.White;
            pnlFilesCard.Controls.Add(dgvDossierFiles);
            pnlFilesCard.Controls.Add(tlpFilesHeader);
            pnlFilesCard.Dock = DockStyle.Top;
            pnlFilesCard.Location = new Point(0, 0);
            pnlFilesCard.Margin = new Padding(0, 0, 0, 10);
            pnlFilesCard.Name = "pnlFilesCard";
            pnlFilesCard.Padding = new Padding(12);
            pnlFilesCard.Size = new Size(654, 180);
            pnlFilesCard.TabIndex = 0;

            // 
            // tlpFilesHeader
            // 
            tlpFilesHeader.ColumnCount = 2;
            tlpFilesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilesHeader.Controls.Add(lblFilesCardTitle, 0, 0);
            tlpFilesHeader.Controls.Add(flpFilesActions, 1, 0);
            tlpFilesHeader.Dock = DockStyle.Top;
            tlpFilesHeader.Location = new Point(12, 12);
            tlpFilesHeader.Margin = new Padding(0);
            tlpFilesHeader.Name = "tlpFilesHeader";
            tlpFilesHeader.RowCount = 1;
            tlpFilesHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFilesHeader.Size = new Size(630, 34);
            tlpFilesHeader.TabIndex = 0;

            // 
            // lblFilesCardTitle
            // 
            lblFilesCardTitle.AutoSize = true;
            lblFilesCardTitle.Dock = DockStyle.Fill;
            lblFilesCardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFilesCardTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblFilesCardTitle.Location = new Point(0, 0);
            lblFilesCardTitle.Margin = new Padding(0);
            lblFilesCardTitle.Name = "lblFilesCardTitle";
            lblFilesCardTitle.Size = new Size(315, 34);
            lblFilesCardTitle.TabIndex = 0;
            lblFilesCardTitle.Text = "File bản thảo && Phụ lục";
            lblFilesCardTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // flpFilesActions
            // 
            flpFilesActions.AutoSize = true;
            flpFilesActions.Controls.Add(btnDownloadFile);
            flpFilesActions.Controls.Add(btnOpenFile);
            flpFilesActions.Dock = DockStyle.Fill;
            flpFilesActions.FlowDirection = FlowDirection.RightToLeft;
            flpFilesActions.Location = new Point(315, 0);
            flpFilesActions.Margin = new Padding(0);
            flpFilesActions.Name = "flpFilesActions";
            flpFilesActions.Size = new Size(315, 34);
            flpFilesActions.TabIndex = 1;
            flpFilesActions.WrapContents = false;

            // 
            // btnDownloadFile
            // 
            btnDownloadFile.AutoSize = true;
            btnDownloadFile.BackColor = Color.White;
            btnDownloadFile.BorderColor = Color.FromArgb(225, 233, 241);
            btnDownloadFile.BorderRadius = 4;
            btnDownloadFile.Cursor = Cursors.Hand;
            btnDownloadFile.Enabled = false;
            btnDownloadFile.FlatStyle = FlatStyle.Flat;
            btnDownloadFile.Font = new Font("Segoe UI", 12F);
            btnDownloadFile.ForeColor = Color.FromArgb(61, 74, 87);
            btnDownloadFile.Location = new Point(231, 2);
            btnDownloadFile.Margin = new Padding(6, 2, 0, 2);
            btnDownloadFile.Name = "btnDownloadFile";
            btnDownloadFile.NormalColor = Color.White;
            btnDownloadFile.Padding = new Padding(12, 4, 12, 4);
            btnDownloadFile.Size = new Size(100, 36);
            btnDownloadFile.TabIndex = 1;
            btnDownloadFile.Text = "Tải xuống";
            btnDownloadFile.UseVisualStyleBackColor = false;

            // 
            // btnOpenFile
            // 
            btnOpenFile.AutoSize = true;
            btnOpenFile.BackColor = Color.White;
            btnOpenFile.BorderColor = Color.FromArgb(29, 161, 242);
            btnOpenFile.BorderRadius = 4;
            btnOpenFile.Cursor = Cursors.Hand;
            btnOpenFile.Enabled = false;
            btnOpenFile.FlatStyle = FlatStyle.Flat;
            btnOpenFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOpenFile.ForeColor = Color.FromArgb(29, 161, 242);
            btnOpenFile.Location = new Point(119, 2);
            btnOpenFile.Margin = new Padding(6, 2, 0, 2);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.NormalColor = Color.White;
            btnOpenFile.Padding = new Padding(12, 4, 12, 4);
            btnOpenFile.Size = new Size(130, 36);
            btnOpenFile.TabIndex = 0;
            btnOpenFile.Text = "Xem bản thảo";
            btnOpenFile.UseVisualStyleBackColor = false;

            // 
            // dgvDossierFiles
            // 
            dgvDossierFiles.AllowUserToAddRows = false;
            dgvDossierFiles.AllowUserToDeleteRows = false;
            dgvDossierFiles.AllowUserToResizeRows = false;
            dgvDossierFiles.BackgroundColor = Color.White;
            dgvDossierFiles.BorderStyle = BorderStyle.None;
            dgvDossierFiles.ColumnHeadersHeight = 42;
            dgvDossierFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDossierFiles.Columns.AddRange(new DataGridViewColumn[] {
            colFileName,
            colFileType,
            colFileRound,
            colFileSize});
            dgvDossierFiles.Dock = DockStyle.Top;
            dgvDossierFiles.Font = new Font("Segoe UI", 12F);
            dgvDossierFiles.Location = new Point(12, 46);
            dgvDossierFiles.Margin = new Padding(0, 8, 0, 0);
            dgvDossierFiles.MultiSelect = false;
            dgvDossierFiles.Name = "dgvDossierFiles";
            dgvDossierFiles.ReadOnly = true;
            dgvDossierFiles.RowHeadersVisible = false;
            dgvDossierFiles.RowTemplate.Height = 44;
            dgvDossierFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDossierFiles.Size = new Size(630, 140);
            dgvDossierFiles.TabIndex = 1;

            // 
            // colFileName
            // 
            colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFileName.DataPropertyName = "FileName";
            colFileName.HeaderText = "Tên file";
            colFileName.MinimumWidth = 200;
            colFileName.Name = "colFileName";
            colFileName.ReadOnly = true;

            // 
            // colFileType
            // 
            colFileType.DataPropertyName = "FileType";
            colFileType.HeaderText = "Loại file";
            colFileType.MinimumWidth = 90;
            colFileType.Name = "colFileType";
            colFileType.ReadOnly = true;
            colFileType.Width = 110;

            // 
            // colFileRound
            // 
            colFileRound.DataPropertyName = "Round";
            colFileRound.HeaderText = "Vòng";
            colFileRound.MinimumWidth = 55;
            colFileRound.Name = "colFileRound";
            colFileRound.ReadOnly = true;
            colFileRound.Width = 65;

            // 
            // colFileSize
            // 
            colFileSize.DataPropertyName = "SizeBytes";
            colFileSize.HeaderText = "Dung lượng";
            colFileSize.MinimumWidth = 80;
            colFileSize.Name = "colFileSize";
            colFileSize.ReadOnly = true;
            colFileSize.Width = 95;

            // 
            // pnlAbstractCard
            // 
            pnlAbstractCard.AutoSize = true;
            pnlAbstractCard.BackColor = Color.White;
            pnlAbstractCard.Controls.Add(lblKeywords);
            pnlAbstractCard.Controls.Add(txtAbstract);
            pnlAbstractCard.Controls.Add(tlpAbstractHeader);
            pnlAbstractCard.Dock = DockStyle.Top;
            pnlAbstractCard.Location = new Point(0, 180);
            pnlAbstractCard.Margin = new Padding(0, 10, 0, 10);
            pnlAbstractCard.Name = "pnlAbstractCard";
            pnlAbstractCard.Padding = new Padding(12);
            pnlAbstractCard.Size = new Size(654, 180);
            pnlAbstractCard.TabIndex = 1;

            // 
            // tlpAbstractHeader
            // 
            tlpAbstractHeader.ColumnCount = 2;
            tlpAbstractHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpAbstractHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpAbstractHeader.Controls.Add(lblAbstractCardTitle, 0, 0);
            tlpAbstractHeader.Controls.Add(flpAbstractToggles, 1, 0);
            tlpAbstractHeader.Dock = DockStyle.Top;
            tlpAbstractHeader.Location = new Point(12, 12);
            tlpAbstractHeader.Margin = new Padding(0);
            tlpAbstractHeader.Name = "tlpAbstractHeader";
            tlpAbstractHeader.RowCount = 1;
            tlpAbstractHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAbstractHeader.Size = new Size(630, 32);
            tlpAbstractHeader.TabIndex = 0;

            // 
            // lblAbstractCardTitle
            // 
            lblAbstractCardTitle.AutoSize = true;
            lblAbstractCardTitle.Dock = DockStyle.Fill;
            lblAbstractCardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAbstractCardTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblAbstractCardTitle.Location = new Point(0, 0);
            lblAbstractCardTitle.Margin = new Padding(0);
            lblAbstractCardTitle.Name = "lblAbstractCardTitle";
            lblAbstractCardTitle.Size = new Size(378, 36);
            lblAbstractCardTitle.TabIndex = 0;
            lblAbstractCardTitle.Text = "Tóm tắt && Từ khóa";
            lblAbstractCardTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // flpAbstractToggles
            // 
            flpAbstractToggles.AutoSize = true;
            flpAbstractToggles.Controls.Add(btnAbstractEn);
            flpAbstractToggles.Controls.Add(btnAbstractVi);
            flpAbstractToggles.Dock = DockStyle.Fill;
            flpAbstractToggles.FlowDirection = FlowDirection.RightToLeft;
            flpAbstractToggles.Location = new Point(378, 0);
            flpAbstractToggles.Margin = new Padding(0);
            flpAbstractToggles.Name = "flpAbstractToggles";
            flpAbstractToggles.Size = new Size(252, 36);
            flpAbstractToggles.TabIndex = 1;
            flpAbstractToggles.WrapContents = false;

            // 
            // btnAbstractEn
            // 
            btnAbstractEn.AutoSize = true;
            btnAbstractEn.BackColor = Color.White;
            btnAbstractEn.BorderColor = Color.FromArgb(225, 233, 241);
            btnAbstractEn.BorderRadius = 4;
            btnAbstractEn.Cursor = Cursors.Hand;
            btnAbstractEn.FlatStyle = FlatStyle.Flat;
            btnAbstractEn.Font = new Font("Segoe UI", 12F);
            btnAbstractEn.ForeColor = Color.FromArgb(61, 74, 87);
            btnAbstractEn.Location = new Point(186, 2);
            btnAbstractEn.Margin = new Padding(4, 2, 0, 2);
            btnAbstractEn.Name = "btnAbstractEn";
            btnAbstractEn.NormalColor = Color.White;
            btnAbstractEn.Padding = new Padding(10, 3, 10, 3);
            btnAbstractEn.Size = new Size(80, 34);
            btnAbstractEn.TabIndex = 1;
            btnAbstractEn.Text = "English";
            btnAbstractEn.UseVisualStyleBackColor = false;

            // 
            // btnAbstractVi
            // 
            btnAbstractVi.AutoSize = true;
            btnAbstractVi.BackColor = Color.FromArgb(29, 161, 242);
            btnAbstractVi.BorderColor = Color.FromArgb(29, 161, 242);
            btnAbstractVi.BorderRadius = 4;
            btnAbstractVi.Cursor = Cursors.Hand;
            btnAbstractVi.FlatStyle = FlatStyle.Flat;
            btnAbstractVi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAbstractVi.ForeColor = Color.White;
            btnAbstractVi.Location = new Point(102, 2);
            btnAbstractVi.Margin = new Padding(4, 2, 0, 2);
            btnAbstractVi.Name = "btnAbstractVi";
            btnAbstractVi.NormalColor = Color.FromArgb(29, 161, 242);
            btnAbstractVi.Padding = new Padding(10, 3, 10, 3);
            btnAbstractVi.Size = new Size(95, 34);
            btnAbstractVi.TabIndex = 0;
            btnAbstractVi.Text = "Tiếng Việt";
            btnAbstractVi.UseVisualStyleBackColor = false;

            // 
            // txtAbstract
            // 
            txtAbstract.BackColor = Color.White;
            txtAbstract.BorderStyle = BorderStyle.None;
            txtAbstract.Dock = DockStyle.Top;
            txtAbstract.Font = new Font("Segoe UI", 12F);
            txtAbstract.ForeColor = Color.FromArgb(22, 32, 43);
            txtAbstract.Location = new Point(12, 44);
            txtAbstract.Margin = new Padding(0, 6, 0, 6);
            txtAbstract.Multiline = true;
            txtAbstract.Name = "txtAbstract";
            txtAbstract.ReadOnly = true;
            txtAbstract.ScrollBars = ScrollBars.Vertical;
            txtAbstract.Size = new Size(630, 110);
            txtAbstract.TabIndex = 1;
            txtAbstract.Text = "Nội dung tóm tắt bản thảo...";

            // 
            // lblKeywords
            // 
            lblKeywords.AutoEllipsis = true;
            lblKeywords.Dock = DockStyle.Top;
            lblKeywords.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblKeywords.ForeColor = Color.FromArgb(107, 118, 132);
            lblKeywords.Location = new Point(12, 139);
            lblKeywords.Margin = new Padding(0);
            lblKeywords.Name = "lblKeywords";
            lblKeywords.Padding = new Padding(0, 6, 0, 0);
            lblKeywords.Size = new Size(630, 28);
            lblKeywords.TabIndex = 2;
            lblKeywords.Text = "Từ khóa: —";

            // 
            // pnlCoauthorsCard
            // 
            pnlCoauthorsCard.AutoSize = true;
            pnlCoauthorsCard.BackColor = Color.White;
            pnlCoauthorsCard.Controls.Add(pnlCoauthorsContent);
            pnlCoauthorsCard.Controls.Add(lblCoauthorsHeader);
            pnlCoauthorsCard.Dock = DockStyle.Top;
            pnlCoauthorsCard.Location = new Point(0, 360);
            pnlCoauthorsCard.Margin = new Padding(0, 10, 0, 10);
            pnlCoauthorsCard.Name = "pnlCoauthorsCard";
            pnlCoauthorsCard.Padding = new Padding(12);
            pnlCoauthorsCard.Size = new Size(654, 75);
            pnlCoauthorsCard.TabIndex = 2;

            // 
            // lblCoauthorsHeader
            // 
            lblCoauthorsHeader.AutoSize = true;
            lblCoauthorsHeader.Dock = DockStyle.Top;
            lblCoauthorsHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCoauthorsHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblCoauthorsHeader.Location = new Point(12, 12);
            lblCoauthorsHeader.Margin = new Padding(0);
            lblCoauthorsHeader.Name = "lblCoauthorsHeader";
            lblCoauthorsHeader.Size = new Size(110, 24);
            lblCoauthorsHeader.TabIndex = 0;
            lblCoauthorsHeader.Text = "Đồng tác giả";

            // 
            // pnlCoauthorsContent
            // 
            pnlCoauthorsContent.AutoSize = true;
            pnlCoauthorsContent.Controls.Add(lblCoauthorsList);
            pnlCoauthorsContent.Dock = DockStyle.Top;
            pnlCoauthorsContent.Location = new Point(12, 36);
            pnlCoauthorsContent.Margin = new Padding(0);
            pnlCoauthorsContent.Name = "pnlCoauthorsContent";
            pnlCoauthorsContent.Padding = new Padding(0, 4, 0, 0);
            pnlCoauthorsContent.Size = new Size(630, 24);
            pnlCoauthorsContent.TabIndex = 1;

            // 
            // lblCoauthorsList
            // 
            lblCoauthorsList.AutoEllipsis = true;
            lblCoauthorsList.Dock = DockStyle.Top;
            lblCoauthorsList.Font = new Font("Segoe UI", 12F);
            lblCoauthorsList.ForeColor = Color.FromArgb(61, 74, 87);
            lblCoauthorsList.Location = new Point(0, 4);
            lblCoauthorsList.Margin = new Padding(0);
            lblCoauthorsList.Name = "lblCoauthorsList";
            lblCoauthorsList.Size = new Size(630, 24);
            lblCoauthorsList.TabIndex = 0;
            lblCoauthorsList.Text = "Không có đồng tác giả ghi nhận.";

            // 
            // pnlHistory
            // 
            pnlHistory.AutoSize = true;
            pnlHistory.BackColor = Color.White;
            pnlHistory.Controls.Add(pnlHistoryContent);
            pnlHistory.Controls.Add(lblHistoryHeader);
            pnlHistory.Dock = DockStyle.Top;
            pnlHistory.Location = new Point(0, 435);
            pnlHistory.Margin = new Padding(0, 10, 0, 10);
            pnlHistory.Name = "pnlHistory";
            pnlHistory.Padding = new Padding(12);
            pnlHistory.Size = new Size(654, 75);
            pnlHistory.TabIndex = 3;

            // 
            // lblHistoryHeader
            // 
            lblHistoryHeader.AutoSize = true;
            lblHistoryHeader.Dock = DockStyle.Top;
            lblHistoryHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHistoryHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblHistoryHeader.Location = new Point(12, 12);
            lblHistoryHeader.Margin = new Padding(0);
            lblHistoryHeader.Name = "lblHistoryHeader";
            lblHistoryHeader.Size = new Size(120, 24);
            lblHistoryHeader.TabIndex = 0;
            lblHistoryHeader.Text = "Lịch sử hồ sơ";

            // 
            // pnlHistoryContent
            // 
            pnlHistoryContent.AutoSize = true;
            pnlHistoryContent.Controls.Add(lblHistoryList);
            pnlHistoryContent.Dock = DockStyle.Top;
            pnlHistoryContent.Location = new Point(12, 36);
            pnlHistoryContent.Margin = new Padding(0);
            pnlHistoryContent.Name = "pnlHistoryContent";
            pnlHistoryContent.Padding = new Padding(0, 4, 0, 0);
            pnlHistoryContent.Size = new Size(630, 24);
            pnlHistoryContent.TabIndex = 1;

            // 
            // lblHistoryList
            // 
            lblHistoryList.AutoEllipsis = true;
            lblHistoryList.Dock = DockStyle.Top;
            lblHistoryList.Font = new Font("Segoe UI", 12F);
            lblHistoryList.ForeColor = Color.FromArgb(61, 74, 87);
            lblHistoryList.Location = new Point(0, 4);
            lblHistoryList.Margin = new Padding(0);
            lblHistoryList.Name = "lblHistoryList";
            lblHistoryList.Size = new Size(630, 20);
            lblHistoryList.TabIndex = 0;
            lblHistoryList.Text = "Chưa có lịch sử trạng thái.";

            // 
            // pnlRightScreening
            // 
            pnlRightScreening.BackColor = Color.White;
            pnlRightScreening.Controls.Add(pnlStepContentContainer);
            pnlRightScreening.Controls.Add(pnlStepsTabBar);
            pnlRightScreening.Dock = DockStyle.Fill;
            pnlRightScreening.Location = new Point(668, 0);
            pnlRightScreening.Margin = new Padding(8, 0, 0, 0);
            pnlRightScreening.Name = "pnlRightScreening";
            pnlRightScreening.Padding = new Padding(12);
            pnlRightScreening.Size = new Size(484, 526);
            pnlRightScreening.TabIndex = 1;

            // 
            // pnlStepsTabBar
            // 
            pnlStepsTabBar.ColumnCount = 4;
            pnlStepsTabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStepsTabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStepsTabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStepsTabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStepsTabBar.Controls.Add(btnStepProfile, 0, 0);
            pnlStepsTabBar.Controls.Add(btnStepSimilarity, 1, 0);
            pnlStepsTabBar.Controls.Add(btnStepProposal, 2, 0);
            pnlStepsTabBar.Controls.Add(btnStepSubmit, 3, 0);
            pnlStepsTabBar.Dock = DockStyle.Top;
            pnlStepsTabBar.Location = new Point(12, 12);
            pnlStepsTabBar.Margin = new Padding(0);
            pnlStepsTabBar.Name = "pnlStepsTabBar";
            pnlStepsTabBar.RowCount = 1;
            pnlStepsTabBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlStepsTabBar.Size = new Size(460, 44);
            pnlStepsTabBar.TabIndex = 0;

            // 
            // btnStepProfile
            // 
            btnStepProfile.BackColor = Color.FromArgb(29, 161, 242);
            btnStepProfile.BorderColor = Color.FromArgb(29, 161, 242);
            btnStepProfile.BorderRadius = 4;
            btnStepProfile.Cursor = Cursors.Hand;
            btnStepProfile.Dock = DockStyle.Fill;
            btnStepProfile.FlatStyle = FlatStyle.Flat;
            btnStepProfile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStepProfile.ForeColor = Color.White;
            btnStepProfile.Location = new Point(0, 0);
            btnStepProfile.Margin = new Padding(0, 0, 2, 0);
            btnStepProfile.Name = "btnStepProfile";
            btnStepProfile.NormalColor = Color.FromArgb(29, 161, 242);
            btnStepProfile.Size = new Size(113, 44);
            btnStepProfile.TabIndex = 0;
            btnStepProfile.Text = "1. Hồ sơ";
            btnStepProfile.UseVisualStyleBackColor = false;

            // 
            // btnStepSimilarity
            // 
            btnStepSimilarity.BackColor = Color.White;
            btnStepSimilarity.BorderColor = Color.FromArgb(225, 233, 241);
            btnStepSimilarity.BorderRadius = 4;
            btnStepSimilarity.Cursor = Cursors.Hand;
            btnStepSimilarity.Dock = DockStyle.Fill;
            btnStepSimilarity.FlatStyle = FlatStyle.Flat;
            btnStepSimilarity.Font = new Font("Segoe UI", 12F);
            btnStepSimilarity.ForeColor = Color.FromArgb(61, 74, 87);
            btnStepSimilarity.Location = new Point(115, 0);
            btnStepSimilarity.Margin = new Padding(2, 0, 2, 0);
            btnStepSimilarity.Name = "btnStepSimilarity";
            btnStepSimilarity.NormalColor = Color.White;
            btnStepSimilarity.Size = new Size(111, 44);
            btnStepSimilarity.TabIndex = 1;
            btnStepSimilarity.Text = "2. Tương đồng";
            btnStepSimilarity.UseVisualStyleBackColor = false;

            // 
            // btnStepProposal
            // 
            btnStepProposal.BackColor = Color.White;
            btnStepProposal.BorderColor = Color.FromArgb(225, 233, 241);
            btnStepProposal.BorderRadius = 4;
            btnStepProposal.Cursor = Cursors.Hand;
            btnStepProposal.Dock = DockStyle.Fill;
            btnStepProposal.FlatStyle = FlatStyle.Flat;
            btnStepProposal.Font = new Font("Segoe UI", 12F);
            btnStepProposal.ForeColor = Color.FromArgb(61, 74, 87);
            btnStepProposal.Location = new Point(230, 0);
            btnStepProposal.Margin = new Padding(2, 0, 2, 0);
            btnStepProposal.Name = "btnStepProposal";
            btnStepProposal.NormalColor = Color.White;
            btnStepProposal.Size = new Size(111, 44);
            btnStepProposal.TabIndex = 2;
            btnStepProposal.Text = "3. Đề xuất";
            btnStepProposal.UseVisualStyleBackColor = false;

            // 
            // btnStepSubmit
            // 
            btnStepSubmit.BackColor = Color.White;
            btnStepSubmit.BorderColor = Color.FromArgb(225, 233, 241);
            btnStepSubmit.BorderRadius = 4;
            btnStepSubmit.Cursor = Cursors.Hand;
            btnStepSubmit.Dock = DockStyle.Fill;
            btnStepSubmit.FlatStyle = FlatStyle.Flat;
            btnStepSubmit.Font = new Font("Segoe UI", 12F);
            btnStepSubmit.ForeColor = Color.FromArgb(61, 74, 87);
            btnStepSubmit.Location = new Point(345, 0);
            btnStepSubmit.Margin = new Padding(2, 0, 0, 0);
            btnStepSubmit.Name = "btnStepSubmit";
            btnStepSubmit.NormalColor = Color.White;
            btnStepSubmit.Size = new Size(115, 44);
            btnStepSubmit.TabIndex = 3;
            btnStepSubmit.Text = "4. Rà soát";
            btnStepSubmit.Visible = false;
            btnStepSubmit.UseVisualStyleBackColor = false;

            // 
            // pnlStepContentContainer
            // 
            pnlStepContentContainer.Controls.Add(pnlStep0Profile);
            pnlStepContentContainer.Controls.Add(pnlStep1Similarity);
            pnlStepContentContainer.Controls.Add(pnlStep2Proposal);
            pnlStepContentContainer.Controls.Add(pnlStep3Submit);
            pnlStepContentContainer.Dock = DockStyle.Fill;
            pnlStepContentContainer.Location = new Point(12, 50);
            pnlStepContentContainer.Margin = new Padding(0);
            pnlStepContentContainer.Name = "pnlStepContentContainer";
            pnlStepContentContainer.Padding = new Padding(6, 12, 6, 6);
            pnlStepContentContainer.Size = new Size(460, 464);
            pnlStepContentContainer.TabIndex = 1;

            // 
            // pnlStep0Profile
            // 
            pnlStep0Profile.AutoScroll = true;
            pnlStep0Profile.Controls.Add(pnlStep0Notice);
            pnlStep0Profile.Controls.Add(chkAttachmentsReviewed);
            pnlStep0Profile.Controls.Add(chkOriginalFileReviewed);
            pnlStep0Profile.Controls.Add(chkMetadataReviewed);
            pnlStep0Profile.Controls.Add(lblStep0Desc);
            pnlStep0Profile.Controls.Add(lblStep0Title);
            pnlStep0Profile.Dock = DockStyle.Fill;
            pnlStep0Profile.Location = new Point(6, 12);
            pnlStep0Profile.Margin = new Padding(0);
            pnlStep0Profile.Name = "pnlStep0Profile";
            pnlStep0Profile.Size = new Size(448, 446);
            pnlStep0Profile.TabIndex = 0;

            // 
            // lblStep0Title
            // 
            lblStep0Title.AutoSize = true;
            lblStep0Title.Dock = DockStyle.Top;
            lblStep0Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStep0Title.ForeColor = Color.FromArgb(22, 32, 43);
            lblStep0Title.Location = new Point(0, 0);
            lblStep0Title.Margin = new Padding(0);
            lblStep0Title.Name = "lblStep0Title";
            lblStep0Title.Size = new Size(244, 25);
            lblStep0Title.TabIndex = 0;
            lblStep0Title.Text = "Kiểm tra tính hợp lệ của hồ sơ";

            // 
            // lblStep0Desc
            // 
            lblStep0Desc.Dock = DockStyle.Top;
            lblStep0Desc.Font = new Font("Segoe UI", 12F);
            lblStep0Desc.ForeColor = Color.FromArgb(61, 74, 87);
            lblStep0Desc.Location = new Point(0, 25);
            lblStep0Desc.Margin = new Padding(0);
            lblStep0Desc.Name = "lblStep0Desc";
            lblStep0Desc.Padding = new Padding(0, 4, 0, 10);
            lblStep0Desc.Size = new Size(448, 48);
            lblStep0Desc.TabIndex = 1;
            lblStep0Desc.Text = "Đối chiếu thông tin tác giả nộp với file đính kèm. Kiểm tra xong mục nào thì đánh dấu mục đó.";

            // 
            // chkMetadataReviewed
            // 
            chkMetadataReviewed.AutoSize = true;
            chkMetadataReviewed.Dock = DockStyle.Top;
            chkMetadataReviewed.Font = new Font("Segoe UI", 12F);
            chkMetadataReviewed.ForeColor = Color.FromArgb(22, 32, 43);
            chkMetadataReviewed.Location = new Point(0, 73);
            chkMetadataReviewed.Margin = new Padding(0, 0, 0, 8);
            chkMetadataReviewed.Name = "chkMetadataReviewed";
            chkMetadataReviewed.Padding = new Padding(0, 4, 0, 4);
            chkMetadataReviewed.Size = new Size(448, 33);
            chkMetadataReviewed.TabIndex = 2;
            chkMetadataReviewed.Text = "Đã kiểm tra thông tin bài";
            chkMetadataReviewed.UseVisualStyleBackColor = true;

            // 
            // chkOriginalFileReviewed
            // 
            chkOriginalFileReviewed.AutoSize = true;
            chkOriginalFileReviewed.Dock = DockStyle.Top;
            chkOriginalFileReviewed.Font = new Font("Segoe UI", 12F);
            chkOriginalFileReviewed.ForeColor = Color.FromArgb(22, 32, 43);
            chkOriginalFileReviewed.Location = new Point(0, 106);
            chkOriginalFileReviewed.Margin = new Padding(0, 0, 0, 8);
            chkOriginalFileReviewed.Name = "chkOriginalFileReviewed";
            chkOriginalFileReviewed.Padding = new Padding(0, 4, 0, 4);
            chkOriginalFileReviewed.Size = new Size(448, 33);
            chkOriginalFileReviewed.TabIndex = 3;
            chkOriginalFileReviewed.Text = "Đã kiểm tra bản thảo gốc";
            chkOriginalFileReviewed.UseVisualStyleBackColor = true;

            // 
            // chkAttachmentsReviewed
            // 
            chkAttachmentsReviewed.AutoSize = true;
            chkAttachmentsReviewed.Dock = DockStyle.Top;
            chkAttachmentsReviewed.Font = new Font("Segoe UI", 12F);
            chkAttachmentsReviewed.ForeColor = Color.FromArgb(22, 32, 43);
            chkAttachmentsReviewed.Location = new Point(0, 139);
            chkAttachmentsReviewed.Margin = new Padding(0, 0, 0, 8);
            chkAttachmentsReviewed.Name = "chkAttachmentsReviewed";
            chkAttachmentsReviewed.Padding = new Padding(0, 4, 0, 4);
            chkAttachmentsReviewed.Size = new Size(448, 33);
            chkAttachmentsReviewed.TabIndex = 4;
            chkAttachmentsReviewed.Text = "Đã kiểm tra file kèm theo";
            chkAttachmentsReviewed.UseVisualStyleBackColor = true;

            // 
            // pnlStep0Notice
            // 
            pnlStep0Notice.AutoSize = true;
            pnlStep0Notice.BackColor = Color.FromArgb(243, 248, 253);
            pnlStep0Notice.Controls.Add(lblStep0Notice);
            pnlStep0Notice.Dock = DockStyle.Top;
            pnlStep0Notice.Location = new Point(0, 172);
            pnlStep0Notice.Margin = new Padding(0, 10, 0, 0);
            pnlStep0Notice.Name = "pnlStep0Notice";
            pnlStep0Notice.Padding = new Padding(10);
            pnlStep0Notice.Size = new Size(448, 54);
            pnlStep0Notice.TabIndex = 5;
            pnlStep0Notice.Visible = false;

            // 
            // lblStep0Notice
            // 
            lblStep0Notice.Dock = DockStyle.Top;
            lblStep0Notice.Font = new Font("Segoe UI", 12F);
            lblStep0Notice.ForeColor = Color.FromArgb(58, 100, 151);
            lblStep0Notice.Location = new Point(10, 10);
            lblStep0Notice.Margin = new Padding(0);
            lblStep0Notice.Name = "lblStep0Notice";
            lblStep0Notice.Size = new Size(428, 34);
            lblStep0Notice.TabIndex = 0;
            lblStep0Notice.Text = "Các dấu kiểm và nhận xét chưa được lưu. Nội dung này sẽ mất khi đóng cửa sổ hoặc tải lại.";

            // 
            // pnlStep1Similarity
            // 
            pnlStep1Similarity.AutoScroll = true;
            pnlStep1Similarity.Controls.Add(pnlSimilarityCard);
            pnlStep1Similarity.Controls.Add(pnlSimilarityActions);
            pnlStep1Similarity.Controls.Add(pnlManualSimilarityResult);
            pnlStep1Similarity.Controls.Add(pnlManualSimilarityCard);
            pnlStep1Similarity.Controls.Add(pnlSimilarityWebCard);
            pnlStep1Similarity.Controls.Add(lblStep1Desc);
            pnlStep1Similarity.Controls.Add(lblStep1Title);
            pnlStep1Similarity.Dock = DockStyle.Fill;
            pnlStep1Similarity.Location = new Point(6, 12);
            pnlStep1Similarity.Margin = new Padding(0);
            pnlStep1Similarity.Name = "pnlStep1Similarity";
            pnlStep1Similarity.Size = new Size(448, 446);
            pnlStep1Similarity.TabIndex = 1;
            pnlStep1Similarity.Visible = false;

            // 
            // lblStep1Title
            // 
            lblStep1Title.AutoSize = true;
            lblStep1Title.Dock = DockStyle.Top;
            lblStep1Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStep1Title.ForeColor = Color.FromArgb(22, 32, 43);
            lblStep1Title.Location = new Point(0, 0);
            lblStep1Title.Margin = new Padding(0);
            lblStep1Title.Name = "lblStep1Title";
            lblStep1Title.Size = new Size(234, 25);
            lblStep1Title.TabIndex = 0;
            lblStep1Title.Text = "Kiểm tra tỷ lệ tương đồng";

            // 
            // lblStep1Desc
            // 
            lblStep1Desc.Dock = DockStyle.Top;
            lblStep1Desc.Font = new Font("Segoe UI", 12F);
            lblStep1Desc.ForeColor = Color.FromArgb(61, 74, 87);
            lblStep1Desc.Location = new Point(0, 25);
            lblStep1Desc.Margin = new Padding(0);
            lblStep1Desc.Name = "lblStep1Desc";
            lblStep1Desc.Padding = new Padding(0, 4, 0, 8);
            lblStep1Desc.Size = new Size(448, 40);
            lblStep1Desc.TabIndex = 1;
            lblStep1Desc.Text = "Kiểm tra bài bằng công cụ bên ngoài, rồi nhập tỷ lệ (%) và đính kèm báo cáo.";

            // 
            // pnlSimilarityWebCard
            // 
            pnlSimilarityWebCard.AutoSize = true;
            pnlSimilarityWebCard.BackColor = Color.White;
            pnlSimilarityWebCard.Controls.Add(lblOpenSimilarityDesc);
            pnlSimilarityWebCard.Controls.Add(btnOpenSimilarityWebsite);
            pnlSimilarityWebCard.Dock = DockStyle.Top;
            pnlSimilarityWebCard.Location = new Point(0, 65);
            pnlSimilarityWebCard.Margin = new Padding(0, 0, 0, 8);
            pnlSimilarityWebCard.Name = "pnlSimilarityWebCard";
            pnlSimilarityWebCard.Padding = new Padding(8);
            pnlSimilarityWebCard.Size = new Size(448, 56);
            pnlSimilarityWebCard.TabIndex = 2;

            // 
            // btnOpenSimilarityWebsite
            // 
            btnOpenSimilarityWebsite.AutoSize = true;
            btnOpenSimilarityWebsite.BackColor = Color.White;
            btnOpenSimilarityWebsite.BorderColor = Color.FromArgb(29, 161, 242);
            btnOpenSimilarityWebsite.BorderRadius = 4;
            btnOpenSimilarityWebsite.Cursor = Cursors.Hand;
            btnOpenSimilarityWebsite.Dock = DockStyle.Top;
            btnOpenSimilarityWebsite.Enabled = false;
            btnOpenSimilarityWebsite.FlatStyle = FlatStyle.Flat;
            btnOpenSimilarityWebsite.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOpenSimilarityWebsite.ForeColor = Color.FromArgb(29, 161, 242);
            btnOpenSimilarityWebsite.Location = new Point(8, 8);
            btnOpenSimilarityWebsite.Margin = new Padding(0, 0, 0, 4);
            btnOpenSimilarityWebsite.Name = "btnOpenSimilarityWebsite";
            btnOpenSimilarityWebsite.NormalColor = Color.White;
            btnOpenSimilarityWebsite.Padding = new Padding(12, 4, 12, 4);
            btnOpenSimilarityWebsite.Size = new Size(432, 38);
            btnOpenSimilarityWebsite.TabIndex = 0;
            btnOpenSimilarityWebsite.Text = "Mở trang web kiểm tra";
            btnOpenSimilarityWebsite.UseVisualStyleBackColor = false;

            // 
            // lblOpenSimilarityDesc
            // 
            lblOpenSimilarityDesc.Dock = DockStyle.Top;
            lblOpenSimilarityDesc.Font = new Font("Segoe UI", 12F);
            lblOpenSimilarityDesc.ForeColor = Color.FromArgb(107, 118, 132);
            lblOpenSimilarityDesc.Location = new Point(8, 38);
            lblOpenSimilarityDesc.Margin = new Padding(0);
            lblOpenSimilarityDesc.Name = "lblOpenSimilarityDesc";
            lblOpenSimilarityDesc.Padding = new Padding(0, 3, 0, 0);
            lblOpenSimilarityDesc.Size = new Size(432, 20);
            lblOpenSimilarityDesc.TabIndex = 1;
            lblOpenSimilarityDesc.Text = "Mở công cụ trực tuyến trên trình duyệt để kiểm tra trùng lặp bản thảo.";
            lblOpenSimilarityDesc.Visible = false;

            // 
            // pnlManualSimilarityCard
            // 
            pnlManualSimilarityCard.AutoSize = true;
            pnlManualSimilarityCard.BackColor = Color.White;
            pnlManualSimilarityCard.Controls.Add(tlpReportRow);
            pnlManualSimilarityCard.Controls.Add(lblSimilarityReportTitle);
            pnlManualSimilarityCard.Controls.Add(pnlPercentRow);
            pnlManualSimilarityCard.Controls.Add(lblSimilarityPercentTitle);
            pnlManualSimilarityCard.Controls.Add(txtSimilarityCheckerName);
            pnlManualSimilarityCard.Controls.Add(lblSimilarityCheckerTitle);
            pnlManualSimilarityCard.Dock = DockStyle.Top;
            pnlManualSimilarityCard.Location = new Point(0, 129);
            pnlManualSimilarityCard.Margin = new Padding(0, 0, 0, 8);
            pnlManualSimilarityCard.Name = "pnlManualSimilarityCard";
            pnlManualSimilarityCard.Padding = new Padding(8);
            pnlManualSimilarityCard.Size = new Size(448, 195);
            pnlManualSimilarityCard.TabIndex = 3;

            // 
            // lblSimilarityCheckerTitle
            // 
            lblSimilarityCheckerTitle.AutoSize = true;
            lblSimilarityCheckerTitle.Dock = DockStyle.Top;
            lblSimilarityCheckerTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSimilarityCheckerTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblSimilarityCheckerTitle.Location = new Point(8, 8);
            lblSimilarityCheckerTitle.Margin = new Padding(0);
            lblSimilarityCheckerTitle.Name = "lblSimilarityCheckerTitle";
            lblSimilarityCheckerTitle.Size = new Size(150, 21);
            lblSimilarityCheckerTitle.TabIndex = 0;
            lblSimilarityCheckerTitle.Text = "Công cụ / Nguồn kiểm tra:";

            // 
            // txtSimilarityCheckerName
            // 
            txtSimilarityCheckerName.BackColor = Color.White;
            txtSimilarityCheckerName.BorderStyle = BorderStyle.FixedSingle;
            txtSimilarityCheckerName.Dock = DockStyle.Top;
            txtSimilarityCheckerName.Font = new Font("Segoe UI", 12F);
            txtSimilarityCheckerName.ForeColor = Color.FromArgb(22, 32, 43);
            txtSimilarityCheckerName.Location = new Point(8, 29);
            txtSimilarityCheckerName.Margin = new Padding(0, 2, 0, 6);
            txtSimilarityCheckerName.Name = "txtSimilarityCheckerName";
            txtSimilarityCheckerName.PlaceholderText = "Ví dụ: Turnitin, iThenticate, KiemTraTaiLieu...";
            txtSimilarityCheckerName.Size = new Size(432, 29);
            txtSimilarityCheckerName.TabIndex = 1;

            // 
            // lblSimilarityPercentTitle
            // 
            lblSimilarityPercentTitle.AutoSize = true;
            lblSimilarityPercentTitle.Dock = DockStyle.Top;
            lblSimilarityPercentTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSimilarityPercentTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblSimilarityPercentTitle.Location = new Point(8, 64);
            lblSimilarityPercentTitle.Margin = new Padding(0, 6, 0, 0);
            lblSimilarityPercentTitle.Name = "lblSimilarityPercentTitle";
            lblSimilarityPercentTitle.Size = new Size(130, 21);
            lblSimilarityPercentTitle.TabIndex = 2;
            lblSimilarityPercentTitle.Text = "Tỷ lệ tương đồng (%):";

            // 
            // pnlPercentRow
            // 
            pnlPercentRow.AutoSize = true;
            pnlPercentRow.Controls.Add(txtSimilarityPercent);
            pnlPercentRow.Controls.Add(lblPercentHint);
            pnlPercentRow.Dock = DockStyle.Top;
            pnlPercentRow.Location = new Point(8, 85);
            pnlPercentRow.Margin = new Padding(0, 2, 0, 6);
            pnlPercentRow.Name = "pnlPercentRow";
            pnlPercentRow.Size = new Size(432, 33);
            pnlPercentRow.TabIndex = 3;
            pnlPercentRow.WrapContents = false;

            // 
            // txtSimilarityPercent
            // 
            txtSimilarityPercent.BackColor = Color.White;
            txtSimilarityPercent.BorderStyle = BorderStyle.FixedSingle;
            txtSimilarityPercent.Font = new Font("Segoe UI", 12F);
            txtSimilarityPercent.ForeColor = Color.FromArgb(22, 32, 43);
            txtSimilarityPercent.Location = new Point(0, 2);
            txtSimilarityPercent.Margin = new Padding(0, 2, 6, 2);
            txtSimilarityPercent.Name = "txtSimilarityPercent";
            txtSimilarityPercent.PlaceholderText = "Ví dụ: 12.5";
            txtSimilarityPercent.Size = new Size(110, 29);
            txtSimilarityPercent.TabIndex = 0;

            // 
            // lblPercentHint
            // 
            lblPercentHint.AutoSize = true;
            lblPercentHint.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblPercentHint.ForeColor = Color.FromArgb(107, 118, 132);
            lblPercentHint.Location = new Point(116, 5);
            lblPercentHint.Margin = new Padding(0, 5, 0, 0);
            lblPercentHint.Name = "lblPercentHint";
            lblPercentHint.Size = new Size(185, 21);
            lblPercentHint.TabIndex = 1;
            lblPercentHint.Text = "% (Đạt yêu cầu khi dưới 20%)";

            // 
            // lblSimilarityReportTitle
            // 
            lblSimilarityReportTitle.AutoSize = true;
            lblSimilarityReportTitle.Dock = DockStyle.Top;
            lblSimilarityReportTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSimilarityReportTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblSimilarityReportTitle.Location = new Point(8, 124);
            lblSimilarityReportTitle.Margin = new Padding(0, 6, 0, 0);
            lblSimilarityReportTitle.Name = "lblSimilarityReportTitle";
            lblSimilarityReportTitle.Size = new Size(185, 21);
            lblSimilarityReportTitle.TabIndex = 4;
            lblSimilarityReportTitle.Text = "File báo cáo kết quả (PDF/Word):";

            // 
            // tlpReportRow
            // 
            tlpReportRow.AutoSize = true;
            tlpReportRow.ColumnCount = 2;
            tlpReportRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReportRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpReportRow.Controls.Add(txtSimilarityReportPath, 0, 0);
            tlpReportRow.Controls.Add(btnSelectSimilarityReport, 1, 0);
            tlpReportRow.Dock = DockStyle.Top;
            tlpReportRow.Location = new Point(8, 145);
            tlpReportRow.Margin = new Padding(0, 2, 0, 0);
            tlpReportRow.Name = "tlpReportRow";
            tlpReportRow.RowCount = 1;
            tlpReportRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpReportRow.Size = new Size(432, 35);
            tlpReportRow.TabIndex = 5;

            // 
            // txtSimilarityReportPath
            // 
            txtSimilarityReportPath.BackColor = Color.FromArgb(248, 250, 252);
            txtSimilarityReportPath.BorderStyle = BorderStyle.FixedSingle;
            txtSimilarityReportPath.Dock = DockStyle.Fill;
            txtSimilarityReportPath.Font = new Font("Segoe UI", 12F);
            txtSimilarityReportPath.ForeColor = Color.FromArgb(61, 74, 87);
            txtSimilarityReportPath.Location = new Point(0, 2);
            txtSimilarityReportPath.Margin = new Padding(0, 2, 6, 2);
            txtSimilarityReportPath.Name = "txtSimilarityReportPath";
            txtSimilarityReportPath.PlaceholderText = "Chưa chọn file báo cáo";
            txtSimilarityReportPath.ReadOnly = true;
            txtSimilarityReportPath.Size = new Size(316, 29);
            txtSimilarityReportPath.TabIndex = 0;

            // 
            // btnSelectSimilarityReport
            // 
            btnSelectSimilarityReport.AutoSize = true;
            btnSelectSimilarityReport.BackColor = Color.White;
            btnSelectSimilarityReport.BorderColor = Color.FromArgb(225, 233, 241);
            btnSelectSimilarityReport.BorderRadius = 4;
            btnSelectSimilarityReport.Cursor = Cursors.Hand;
            btnSelectSimilarityReport.Dock = DockStyle.Fill;
            btnSelectSimilarityReport.FlatStyle = FlatStyle.Flat;
            btnSelectSimilarityReport.Font = new Font("Segoe UI", 12F);
            btnSelectSimilarityReport.ForeColor = Color.FromArgb(61, 74, 87);
            btnSelectSimilarityReport.Location = new Point(322, 1);
            btnSelectSimilarityReport.Margin = new Padding(0, 1, 0, 1);
            btnSelectSimilarityReport.Name = "btnSelectSimilarityReport";
            btnSelectSimilarityReport.NormalColor = Color.White;
            btnSelectSimilarityReport.Padding = new Padding(8, 2, 8, 2);
            btnSelectSimilarityReport.Size = new Size(110, 33);
            btnSelectSimilarityReport.TabIndex = 1;
            btnSelectSimilarityReport.Text = "Chọn file...";
            btnSelectSimilarityReport.UseVisualStyleBackColor = false;

            // 
            // pnlManualSimilarityResult
            // 
            pnlManualSimilarityResult.AutoSize = true;
            pnlManualSimilarityResult.BackColor = Color.FromArgb(243, 248, 253);
            pnlManualSimilarityResult.Controls.Add(lblManualSimilarityResult);
            pnlManualSimilarityResult.Dock = DockStyle.Top;
            pnlManualSimilarityResult.Location = new Point(0, 332);
            pnlManualSimilarityResult.Margin = new Padding(0, 4, 0, 6);
            pnlManualSimilarityResult.Name = "pnlManualSimilarityResult";
            pnlManualSimilarityResult.Padding = new Padding(8);
            pnlManualSimilarityResult.Size = new Size(448, 40);
            pnlManualSimilarityResult.TabIndex = 4;

            // 
            // lblManualSimilarityResult
            // 
            lblManualSimilarityResult.Dock = DockStyle.Top;
            lblManualSimilarityResult.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblManualSimilarityResult.ForeColor = Color.FromArgb(107, 118, 132);
            lblManualSimilarityResult.Location = new Point(8, 8);
            lblManualSimilarityResult.Margin = new Padding(0);
            lblManualSimilarityResult.Name = "lblManualSimilarityResult";
            lblManualSimilarityResult.Size = new Size(432, 24);
            lblManualSimilarityResult.TabIndex = 0;
            lblManualSimilarityResult.Text = "Chưa nhập tỷ lệ tương đồng.";

            // 
            // pnlSimilarityActions
            // 
            pnlSimilarityActions.AutoSize = true;
            pnlSimilarityActions.BackColor = Color.White;
            pnlSimilarityActions.Controls.Add(lblSaveSimilarityHint);
            pnlSimilarityActions.Controls.Add(btnSaveSimilarity);
            pnlSimilarityActions.Dock = DockStyle.Top;
            pnlSimilarityActions.Location = new Point(0, 378);
            pnlSimilarityActions.Margin = new Padding(0, 4, 0, 8);
            pnlSimilarityActions.Name = "pnlSimilarityActions";
            pnlSimilarityActions.Padding = new Padding(8);
            pnlSimilarityActions.Size = new Size(448, 56);
            pnlSimilarityActions.TabIndex = 5;

            // 
            // btnSaveSimilarity
            // 
            btnSaveSimilarity.AutoSize = true;
            btnSaveSimilarity.BackColor = Color.White;
            btnSaveSimilarity.BorderColor = Color.FromArgb(225, 233, 241);
            btnSaveSimilarity.BorderRadius = 4;
            btnSaveSimilarity.Cursor = Cursors.Hand;
            btnSaveSimilarity.Dock = DockStyle.Top;
            btnSaveSimilarity.Enabled = false;
            btnSaveSimilarity.FlatStyle = FlatStyle.Flat;
            btnSaveSimilarity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSaveSimilarity.ForeColor = Color.FromArgb(61, 74, 87);
            btnSaveSimilarity.Location = new Point(8, 8);
            btnSaveSimilarity.Margin = new Padding(0, 0, 0, 4);
            btnSaveSimilarity.Name = "btnSaveSimilarity";
            btnSaveSimilarity.NormalColor = Color.White;
            btnSaveSimilarity.Padding = new Padding(12, 4, 12, 4);
            btnSaveSimilarity.Size = new Size(432, 38);
            btnSaveSimilarity.TabIndex = 0;
            btnSaveSimilarity.Text = "Lưu kết quả kiểm tra";
            btnSaveSimilarity.UseVisualStyleBackColor = false;

            // 
            // lblSaveSimilarityHint
            // 
            lblSaveSimilarityHint.Dock = DockStyle.Top;
            lblSaveSimilarityHint.Font = new Font("Segoe UI", 12F);
            lblSaveSimilarityHint.ForeColor = Color.FromArgb(107, 118, 132);
            lblSaveSimilarityHint.Location = new Point(8, 38);
            lblSaveSimilarityHint.Margin = new Padding(0);
            lblSaveSimilarityHint.Name = "lblSaveSimilarityHint";
            lblSaveSimilarityHint.Padding = new Padding(0, 3, 0, 0);
            lblSaveSimilarityHint.Size = new Size(432, 18);
            lblSaveSimilarityHint.TabIndex = 1;
            lblSaveSimilarityHint.Text = "";
            lblSaveSimilarityHint.Visible = false;

            // 
            // pnlSimilarityCard
            // 
            pnlSimilarityCard.AutoSize = true;
            pnlSimilarityCard.BackColor = Color.FromArgb(243, 248, 253);
            pnlSimilarityCard.Controls.Add(lblSimilarityNote);
            pnlSimilarityCard.Controls.Add(lblSimilarityStatus);
            pnlSimilarityCard.Dock = DockStyle.Top;
            pnlSimilarityCard.Location = new Point(0, 56);
            pnlSimilarityCard.Margin = new Padding(0);
            pnlSimilarityCard.Name = "pnlSimilarityCard";
            pnlSimilarityCard.Padding = new Padding(12);
            pnlSimilarityCard.Size = new Size(448, 92);
            pnlSimilarityCard.TabIndex = 2;
            pnlSimilarityCard.Visible = false;

            // 
            // lblSimilarityStatus
            // 
            lblSimilarityStatus.AutoSize = true;
            lblSimilarityStatus.Dock = DockStyle.Top;
            lblSimilarityStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSimilarityStatus.ForeColor = Color.FromArgb(58, 100, 151);
            lblSimilarityStatus.Location = new Point(12, 12);
            lblSimilarityStatus.Margin = new Padding(0);
            lblSimilarityStatus.Name = "lblSimilarityStatus";
            lblSimilarityStatus.Size = new Size(276, 21);
            lblSimilarityStatus.TabIndex = 0;
            lblSimilarityStatus.Text = "Chưa ghi nhận kết quả tương đồng";

            // 
            // lblSimilarityNote
            // 
            lblSimilarityNote.Dock = DockStyle.Top;
            lblSimilarityNote.Font = new Font("Segoe UI", 12F);
            lblSimilarityNote.ForeColor = Color.FromArgb(61, 74, 87);
            lblSimilarityNote.Location = new Point(12, 31);
            lblSimilarityNote.Margin = new Padding(0);
            lblSimilarityNote.Name = "lblSimilarityNote";
            lblSimilarityNote.Padding = new Padding(0, 6, 0, 0);
            lblSimilarityNote.Size = new Size(424, 49);
            lblSimilarityNote.TabIndex = 1;
            lblSimilarityNote.Text = "Mở trang kiểm tra, tải file lên, rồi nhập tỷ lệ (%) và đính kèm báo cáo.";

            // 
            // pnlStep2Proposal
            // 
            pnlStep2Proposal.AutoScroll = true;
            pnlStep2Proposal.Controls.Add(pnlStep3Notice);
            pnlStep2Proposal.Controls.Add(txtProposalNotes);
            pnlStep2Proposal.Controls.Add(lblProposalNotesTitle);
            pnlStep2Proposal.Controls.Add(flpRecommendations);
            pnlStep2Proposal.Controls.Add(lblStep2Desc);
            pnlStep2Proposal.Controls.Add(lblStep2Title);
            pnlStep2Proposal.Dock = DockStyle.Fill;
            pnlStep2Proposal.Location = new Point(6, 12);
            pnlStep2Proposal.Margin = new Padding(0);
            pnlStep2Proposal.Name = "pnlStep2Proposal";
            pnlStep2Proposal.Size = new Size(448, 446);
            pnlStep2Proposal.TabIndex = 2;
            pnlStep2Proposal.Visible = false;

            // 
            // lblStep2Title
            // 
            lblStep2Title.AutoSize = true;
            lblStep2Title.Dock = DockStyle.Top;
            lblStep2Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStep2Title.ForeColor = Color.FromArgb(22, 32, 43);
            lblStep2Title.Location = new Point(0, 0);
            lblStep2Title.Margin = new Padding(0);
            lblStep2Title.Name = "lblStep2Title";
            lblStep2Title.Size = new Size(207, 25);
            lblStep2Title.TabIndex = 0;
            lblStep2Title.Text = "Đề xuất của Biên tập viên";

            // 
            // lblStep2Desc
            // 
            lblStep2Desc.Dock = DockStyle.Top;
            lblStep2Desc.Font = new Font("Segoe UI", 12F);
            lblStep2Desc.ForeColor = Color.FromArgb(61, 74, 87);
            lblStep2Desc.Location = new Point(0, 25);
            lblStep2Desc.Margin = new Padding(0);
            lblStep2Desc.Name = "lblStep2Desc";
            lblStep2Desc.Padding = new Padding(0, 4, 0, 8);
            lblStep2Desc.Size = new Size(448, 40);
            lblStep2Desc.TabIndex = 1;
            lblStep2Desc.Text = "Chọn đề xuất gửi Tổng biên tập:";

            // 
            // flpRecommendations
            // 
            flpRecommendations.AutoSize = true;
            flpRecommendations.Controls.Add(rdoTransferToReview);
            flpRecommendations.Controls.Add(rdoRecommendRejection);
            flpRecommendations.Controls.Add(rdoRequestException);
            flpRecommendations.Dock = DockStyle.Top;
            flpRecommendations.FlowDirection = FlowDirection.TopDown;
            flpRecommendations.Location = new Point(0, 65);
            flpRecommendations.Margin = new Padding(0);
            flpRecommendations.Name = "flpRecommendations";
            flpRecommendations.Size = new Size(448, 120);
            flpRecommendations.TabIndex = 2;
            flpRecommendations.WrapContents = false;

            // 
            // rdoTransferToReview
            // 
            rdoTransferToReview.AutoSize = true;
            rdoTransferToReview.Font = new Font("Segoe UI", 12F);
            rdoTransferToReview.ForeColor = Color.FromArgb(22, 32, 43);
            rdoTransferToReview.Location = new Point(0, 4);
            rdoTransferToReview.Margin = new Padding(0, 4, 0, 4);
            rdoTransferToReview.Name = "rdoTransferToReview";
            rdoTransferToReview.Size = new Size(280, 25);
            rdoTransferToReview.TabIndex = 0;
            rdoTransferToReview.TabStop = true;
            rdoTransferToReview.Text = "Đề nghị đưa bài đi phản biện";
            rdoTransferToReview.UseVisualStyleBackColor = true;

            // 
            // rdoRecommendRejection
            // 
            rdoRecommendRejection.AutoSize = true;
            rdoRecommendRejection.Font = new Font("Segoe UI", 12F);
            rdoRecommendRejection.ForeColor = Color.FromArgb(22, 32, 43);
            rdoRecommendRejection.Location = new Point(0, 37);
            rdoRecommendRejection.Margin = new Padding(0, 4, 0, 4);
            rdoRecommendRejection.Name = "rdoRecommendRejection";
            rdoRecommendRejection.Size = new Size(250, 25);
            rdoRecommendRejection.TabIndex = 1;
            rdoRecommendRejection.Text = "Đề xuất từ chối tại bước sơ duyệt";
            rdoRecommendRejection.UseVisualStyleBackColor = true;

            // 
            // rdoRequestException
            // 
            rdoRequestException.AutoSize = true;
            rdoRequestException.Font = new Font("Segoe UI", 12F);
            rdoRequestException.ForeColor = Color.FromArgb(22, 32, 43);
            rdoRequestException.Location = new Point(0, 70);
            rdoRequestException.Margin = new Padding(0, 4, 0, 4);
            rdoRequestException.Name = "rdoRequestException";
            rdoRequestException.Size = new Size(265, 25);
            rdoRequestException.TabIndex = 2;
            rdoRequestException.Text = "Đề xuất xem xét trường hợp ngoại lệ";
            rdoRequestException.UseVisualStyleBackColor = true;

            // 
            // lblProposalNotesTitle
            // 
            lblProposalNotesTitle.AutoSize = true;
            lblProposalNotesTitle.Cursor = Cursors.Hand;
            lblProposalNotesTitle.Dock = DockStyle.Top;
            lblProposalNotesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProposalNotesTitle.ForeColor = Color.FromArgb(29, 161, 242);
            lblProposalNotesTitle.Location = new Point(0, 185);
            lblProposalNotesTitle.Margin = new Padding(0);
            lblProposalNotesTitle.Name = "lblProposalNotesTitle";
            lblProposalNotesTitle.Padding = new Padding(0, 10, 0, 6);
            lblProposalNotesTitle.Size = new Size(220, 37);
            lblProposalNotesTitle.TabIndex = 3;
            lblProposalNotesTitle.Text = "+ Thêm nhận xét / lý do";

            // 
            // txtProposalNotes
            // 
            txtProposalNotes.BackColor = Color.White;
            txtProposalNotes.BorderStyle = BorderStyle.FixedSingle;
            txtProposalNotes.Dock = DockStyle.Top;
            txtProposalNotes.Font = new Font("Segoe UI", 12F);
            txtProposalNotes.ForeColor = Color.FromArgb(22, 32, 43);
            txtProposalNotes.Location = new Point(0, 222);
            txtProposalNotes.Margin = new Padding(0, 4, 0, 0);
            txtProposalNotes.Multiline = true;
            txtProposalNotes.Name = "txtProposalNotes";
            txtProposalNotes.PlaceholderText = "Nhập ý kiến đề xuất, lưu ý về định dạng, chuyên môn hoặc yêu cầu cần Tổng biên tập chỉ đạo...";
            txtProposalNotes.ScrollBars = ScrollBars.Vertical;
            txtProposalNotes.Size = new Size(448, 120);
            txtProposalNotes.TabIndex = 4;
            txtProposalNotes.Visible = true;

            // 
            // pnlStep3Submit
            // 
            pnlStep3Submit.AutoScroll = true;

            pnlStep3Submit.Controls.Add(lblStep3Desc);
            pnlStep3Submit.Controls.Add(lblStep3Title);
            pnlStep3Submit.Dock = DockStyle.Fill;
            pnlStep3Submit.Location = new Point(6, 12);
            pnlStep3Submit.Margin = new Padding(0);
            pnlStep3Submit.Name = "pnlStep3Submit";
            pnlStep3Submit.Size = new Size(448, 446);
            pnlStep3Submit.TabIndex = 3;
            pnlStep3Submit.Visible = false;

            // 
            // lblStep3Title
            // 
            lblStep3Title.AutoSize = true;
            lblStep3Title.Dock = DockStyle.Top;
            lblStep3Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStep3Title.ForeColor = Color.FromArgb(22, 32, 43);
            lblStep3Title.Location = new Point(0, 0);
            lblStep3Title.Margin = new Padding(0);
            lblStep3Title.Name = "lblStep3Title";
            lblStep3Title.Size = new Size(265, 25);
            lblStep3Title.TabIndex = 0;
            lblStep3Title.Text = "Kiểm tra và gửi duyệt";

            // 
            // lblStep3Desc
            // 
            lblStep3Desc.Dock = DockStyle.Top;
            lblStep3Desc.Font = new Font("Segoe UI", 12F);
            lblStep3Desc.ForeColor = Color.FromArgb(61, 74, 87);
            lblStep3Desc.Location = new Point(0, 25);
            lblStep3Desc.Margin = new Padding(0);
            lblStep3Desc.Name = "lblStep3Desc";
            lblStep3Desc.Padding = new Padding(0, 4, 0, 8);
            lblStep3Desc.Size = new Size(448, 34);
            lblStep3Desc.TabIndex = 1;
            lblStep3Desc.Text = "Kiểm tra kết quả trước khi gửi Tổng biên tập duyệt.";

            // 
            // pnlStep3Notice
            // 
            pnlStep3Notice.AutoSize = true;
            pnlStep3Notice.BackColor = System.Drawing.Color.White;
            pnlStep3Notice.Controls.Add(lblStep3Notice);
            pnlStep3Notice.Dock = DockStyle.Top;
            pnlStep3Notice.Location = new Point(0, 219);
            pnlStep3Notice.Margin = new Padding(0, 12, 0, 0);
            pnlStep3Notice.Name = "pnlStep3Notice";
            pnlStep3Notice.Padding = new Padding(10);
            pnlStep3Notice.Size = new Size(448, 54);
            pnlStep3Notice.TabIndex = 3;
            pnlStep3Notice.Visible = false;

            // 
            // lblStep3Notice
            // 
            lblStep3Notice.Dock = DockStyle.Top;
            lblStep3Notice.Font = new Font("Segoe UI", 12F);
            lblStep3Notice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblStep3Notice.Location = new Point(10, 10);
            lblStep3Notice.Margin = new Padding(0);
            lblStep3Notice.Name = "lblStep3Notice";
            lblStep3Notice.Size = new Size(428, 34);
            lblStep3Notice.TabIndex = 0;
            lblStep3Notice.Text = "Kiểm tra kỹ các thông tin tổng hợp trên trước khi hoàn tất sơ duyệt.";

            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(tlpFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 696);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(16, 8, 16, 8);
            pnlFooter.Size = new Size(1184, 88);
            pnlFooter.TabIndex = 2;

            // 
            // tlpFooter
            // 
            tlpFooter.ColumnCount = 1;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFooter.Controls.Add(lblActionAvailability, 0, 0);
            tlpFooter.Controls.Add(flpFooterActions, 0, 1);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(16, 8);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.RowCount = 2;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpFooter.Size = new Size(1152, 72);
            tlpFooter.TabIndex = 0;

            // 
            // lblActionAvailability
            // 
            lblActionAvailability.AutoEllipsis = true;
            lblActionAvailability.Dock = DockStyle.Fill;
            lblActionAvailability.Font = new Font("Segoe UI", 12F);
            lblActionAvailability.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblActionAvailability.Location = new Point(0, 0);
            lblActionAvailability.Margin = new Padding(0);
            lblActionAvailability.Name = "lblActionAvailability";
            lblActionAvailability.Size = new Size(576, 44);
            lblActionAvailability.TabIndex = 0;
            lblActionAvailability.Text = "Vui lòng hoàn thành các bước kiểm tra hồ sơ trước khi gửi.";
            lblActionAvailability.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // flpFooterActions
            // 
            flpFooterActions.AutoSize = false;
            flpFooterActions.Controls.Add(btnClose);
            flpFooterActions.Controls.Add(btnSubmit);
            flpFooterActions.Controls.Add(btnNext);
            flpFooterActions.Controls.Add(btnBack);
            flpFooterActions.Controls.Add(btnRequestSupplement);
            flpFooterActions.Dock = DockStyle.Fill;
            flpFooterActions.FlowDirection = FlowDirection.RightToLeft;
            flpFooterActions.Location = new Point(0, 24);
            flpFooterActions.Margin = new Padding(0);
            flpFooterActions.Name = "flpFooterActions";
            flpFooterActions.Size = new Size(1152, 48);
            flpFooterActions.TabIndex = 1;
            flpFooterActions.WrapContents = false;

            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.BackColor = Color.White;
            btnClose.BorderColor = Color.FromArgb(225, 233, 241);
            btnClose.BorderRadius = 4;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F);
            btnClose.ForeColor = Color.FromArgb(61, 74, 87);
            btnClose.Location = new Point(494, 2);
            btnClose.Margin = new Padding(6, 2, 0, 2);
            btnClose.Name = "btnClose";
            btnClose.NormalColor = Color.White;
            btnClose.Padding = new Padding(14, 6, 14, 6);
            btnClose.Size = new Size(82, 38);
            btnClose.TabIndex = 4;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;

            // 
            // btnSubmit
            // 
            btnSubmit.AutoSize = true;
            btnSubmit.BackColor = Color.FromArgb(29, 161, 242);
            btnSubmit.BorderColor = Color.FromArgb(29, 161, 242);
            btnSubmit.BorderRadius = 4;
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Enabled = false;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(357, 2);
            btnSubmit.Margin = new Padding(6, 2, 0, 2);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.NormalColor = Color.FromArgb(29, 161, 242);
            btnSubmit.Padding = new Padding(16, 6, 16, 6);
            btnSubmit.Size = new Size(131, 38);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Trình Tổng biên tập";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Visible = false;

            // 
            // btnNext
            // 
            btnNext.AutoSize = true;
            btnNext.BackColor = Color.FromArgb(29, 161, 242);
            btnNext.BorderColor = Color.FromArgb(29, 161, 242);
            btnNext.BorderRadius = 4;
            btnNext.Cursor = Cursors.Hand;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(255, 2);
            btnNext.Margin = new Padding(6, 2, 0, 2);
            btnNext.Name = "btnNext";
            btnNext.NormalColor = Color.FromArgb(29, 161, 242);
            btnNext.Padding = new Padding(16, 6, 16, 6);
            btnNext.Size = new Size(96, 38);
            btnNext.TabIndex = 2;
            btnNext.Text = "Tiếp tục";
            btnNext.UseVisualStyleBackColor = false;

            // 
            // btnBack
            // 
            btnBack.AutoSize = true;
            btnBack.BackColor = Color.White;
            btnBack.BorderColor = Color.FromArgb(225, 233, 241);
            btnBack.BorderRadius = 4;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Enabled = false;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 12F);
            btnBack.ForeColor = Color.FromArgb(61, 74, 87);
            btnBack.Location = new Point(153, 2);
            btnBack.Margin = new Padding(6, 2, 0, 2);
            btnBack.Name = "btnBack";
            btnBack.NormalColor = Color.White;
            btnBack.Padding = new Padding(14, 6, 14, 6);
            btnBack.Size = new Size(96, 38);
            btnBack.TabIndex = 1;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = false;

            // 
            // btnRequestSupplement
            // 
            btnRequestSupplement.AutoSize = true;
            btnRequestSupplement.BackColor = Color.White;
            btnRequestSupplement.BorderColor = Color.FromArgb(201, 223, 244);
            btnRequestSupplement.BorderRadius = 4;
            btnRequestSupplement.Cursor = Cursors.Hand;
            btnRequestSupplement.Enabled = false;
            btnRequestSupplement.FlatStyle = FlatStyle.Flat;
            btnRequestSupplement.Font = new Font("Segoe UI", 12F);
            btnRequestSupplement.ForeColor = Color.FromArgb(58, 100, 151);
            btnRequestSupplement.Location = new Point(0, 2);
            btnRequestSupplement.Margin = new Padding(6, 2, 0, 2);
            btnRequestSupplement.Name = "btnRequestSupplement";
            btnRequestSupplement.NormalColor = Color.White;
            btnRequestSupplement.Padding = new Padding(14, 6, 14, 6);
            btnRequestSupplement.Size = new Size(147, 38);
            btnRequestSupplement.TabIndex = 0;
            btnRequestSupplement.Text = "Yêu cầu bổ sung";
            btnRequestSupplement.UseVisualStyleBackColor = false;
            btnRequestSupplement.Visible = false;
            btnNext.Text = "Tiếp tục";
            btnNext.UseVisualStyleBackColor = false;

            // 
            // btnBack
            // 
            btnBack.AutoSize = true;
            btnBack.BackColor = Color.White;
            btnBack.BorderColor = Color.FromArgb(225, 233, 241);
            btnBack.BorderRadius = 4;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Enabled = false;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 12F);
            btnBack.ForeColor = Color.FromArgb(61, 74, 87);
            btnBack.Location = new Point(193, 2);
            btnBack.Margin = new Padding(6, 2, 0, 2);
            btnBack.Name = "btnBack";
            btnBack.NormalColor = Color.White;
            btnBack.Padding = new Padding(12, 4, 12, 4);
            btnBack.Size = new Size(86, 32);
            btnBack.TabIndex = 1;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = false;

            // 
            // btnRequestSupplement
            // 
            btnRequestSupplement.AutoSize = true;
            btnRequestSupplement.BackColor = Color.White;
            btnRequestSupplement.BorderColor = Color.FromArgb(201, 223, 244);
            btnRequestSupplement.BorderRadius = 4;
            btnRequestSupplement.Cursor = Cursors.Hand;
            btnRequestSupplement.Enabled = false;
            btnRequestSupplement.FlatStyle = FlatStyle.Flat;
            btnRequestSupplement.Font = new Font("Segoe UI", 12F);
            btnRequestSupplement.ForeColor = Color.FromArgb(58, 100, 151);
            btnRequestSupplement.Location = new Point(34, 2);
            btnRequestSupplement.Margin = new Padding(6, 2, 0, 2);
            btnRequestSupplement.Name = "btnRequestSupplement";
            btnRequestSupplement.NormalColor = Color.White;
            btnRequestSupplement.Padding = new Padding(12, 4, 12, 4);
            btnRequestSupplement.Size = new Size(153, 32);
            btnRequestSupplement.TabIndex = 0;
            btnRequestSupplement.Text = "Yêu cầu bổ sung";
            btnRequestSupplement.UseVisualStyleBackColor = false;

            // 
            // FrmSoDuyetBaiBao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 248, 253);
            CancelButton = btnClose;
            ClientSize = new Size(1184, 756);
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1000, 640);
            Name = "FrmSoDuyetBaiBao";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sơ duyệt bản thảo";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpHeaderTop.ResumeLayout(false);
            tlpHeaderTop.PerformLayout();
            flpBadges.ResumeLayout(false);
            flpBadges.PerformLayout();
            flpHeaderRight.ResumeLayout(false);
            flpHeaderRight.PerformLayout();
            tlpHeaderMeta.ResumeLayout(false);
            tlpHeaderMeta.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMainSplit.ResumeLayout(false);
            pnlLeftDossier.ResumeLayout(false);
            pnlLeftDossier.PerformLayout();
            pnlFilesCard.ResumeLayout(false);
            tlpFilesHeader.ResumeLayout(false);
            tlpFilesHeader.PerformLayout();
            flpFilesActions.ResumeLayout(false);
            flpFilesActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDossierFiles).EndInit();
            pnlAbstractCard.ResumeLayout(false);
            pnlAbstractCard.PerformLayout();
            tlpAbstractHeader.ResumeLayout(false);
            tlpAbstractHeader.PerformLayout();
            flpAbstractToggles.ResumeLayout(false);
            flpAbstractToggles.PerformLayout();
            pnlCoauthorsCard.ResumeLayout(false);
            pnlCoauthorsCard.PerformLayout();
            pnlHistory.ResumeLayout(false);
            pnlHistory.PerformLayout();
            pnlRightScreening.ResumeLayout(false);
            pnlStepsTabBar.ResumeLayout(false);
            pnlStepContentContainer.ResumeLayout(false);
            pnlStep0Profile.ResumeLayout(false);
            pnlStep0Profile.PerformLayout();
            pnlStep0Notice.ResumeLayout(false);
            pnlStep1Similarity.ResumeLayout(false);
            pnlStep1Similarity.PerformLayout();
            pnlSimilarityWebCard.ResumeLayout(false);
            pnlSimilarityWebCard.PerformLayout();
            pnlManualSimilarityCard.ResumeLayout(false);
            pnlManualSimilarityCard.PerformLayout();
            pnlPercentRow.ResumeLayout(false);
            pnlPercentRow.PerformLayout();
            tlpReportRow.ResumeLayout(false);
            tlpReportRow.PerformLayout();
            pnlManualSimilarityResult.ResumeLayout(false);
            pnlManualSimilarityResult.PerformLayout();
            pnlSimilarityActions.ResumeLayout(false);
            pnlSimilarityActions.PerformLayout();
            pnlSimilarityCard.ResumeLayout(false);
            pnlSimilarityCard.PerformLayout();
            pnlStep2Proposal.ResumeLayout(false);
            pnlStep2Proposal.PerformLayout();
            flpRecommendations.ResumeLayout(false);
            flpRecommendations.PerformLayout();
            pnlStep3Submit.ResumeLayout(false);
            pnlStep3Submit.PerformLayout();
            pnlStep3Notice.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            tlpFooter.ResumeLayout(false);
            tlpFooter.PerformLayout();
            flpFooterActions.ResumeLayout(false);
            flpFooterActions.PerformLayout();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Header controls
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeaderTop;
        private FlowLayoutPanel flpBadges;
        private Label lblArticleCode;
        private Label lblArticleStatus;
        private Label lblReceivedAt;
        private FlowLayoutPanel flpHeaderRight;
        private WorkflowStepperControl stepperControl;
        private ModernButton btnReload;
        private Label lblLoadError;
        private Label lblTitleVi;
        private Label lblTitleEn;
        private TableLayoutPanel tlpHeaderMeta;
        private Label lblSubmitter;
        private Label lblField;
        private Label lblWorkflowStageTitle;
        private ToolTip tipDetails;

        // Body & Main Split
        private Panel pnlBody;
        private TableLayoutPanel tlpMainSplit;

        // Left panel (Dossier viewing)
        private Panel pnlLeftDossier;
        
        // Files card
        private Panel pnlFilesCard;
        private TableLayoutPanel tlpFilesHeader;
        private Label lblFilesCardTitle;
        private FlowLayoutPanel flpFilesActions;
        private ModernButton btnOpenFile;
        private ModernButton btnDownloadFile;
        private DataGridView dgvDossierFiles;
        private DataGridViewTextBoxColumn colFileName;
        private DataGridViewTextBoxColumn colFileType;
        private DataGridViewTextBoxColumn colFileRound;
        private DataGridViewTextBoxColumn colFileSize;

        // Abstract card
        private Panel pnlAbstractCard;
        private TableLayoutPanel tlpAbstractHeader;
        private Label lblAbstractCardTitle;
        private FlowLayoutPanel flpAbstractToggles;
        private ModernButton btnAbstractVi;
        private ModernButton btnAbstractEn;
        private TextBox txtAbstract;
        private Label lblKeywords;

        // Coauthors card
        private Panel pnlCoauthorsCard;
        private Label lblCoauthorsHeader;
        private Panel pnlCoauthorsContent;
        private Label lblCoauthorsList;

        // History card
        private Panel pnlHistory;
        private Label lblHistoryHeader;
        private Panel pnlHistoryContent;
        private Label lblHistoryList;

        // Right panel (Screening Steps)
        private Panel pnlRightScreening;
        private TableLayoutPanel pnlStepsTabBar;
        private ModernButton btnStepProfile;
        private ModernButton btnStepSimilarity;
        private ModernButton btnStepProposal;
        private ModernButton btnStepSubmit;
        private Panel pnlStepContentContainer;

        // Step 0: Profile
        private Panel pnlStep0Profile;
        private Label lblStep0Title;
        private Label lblStep0Desc;
        private CheckBox chkMetadataReviewed;
        private CheckBox chkOriginalFileReviewed;
        private CheckBox chkAttachmentsReviewed;
        private Panel pnlStep0Notice;
        private Label lblStep0Notice;

        // Step 1: Similarity
        private Panel pnlStep1Similarity;
        private Label lblStep1Title;
        private Label lblStep1Desc;
        private Panel pnlSimilarityWebCard;
        private ModernButton btnOpenSimilarityWebsite;
        private Label lblOpenSimilarityDesc;
        private Panel pnlManualSimilarityCard;
        private Label lblSimilarityCheckerTitle;
        private TextBox txtSimilarityCheckerName;
        private Label lblSimilarityPercentTitle;
        private FlowLayoutPanel pnlPercentRow;
        private TextBox txtSimilarityPercent;
        private Label lblPercentHint;
        private Label lblSimilarityReportTitle;
        private TableLayoutPanel tlpReportRow;
        private TextBox txtSimilarityReportPath;
        private ModernButton btnSelectSimilarityReport;
        private Panel pnlManualSimilarityResult;
        private Label lblManualSimilarityResult;
        private Panel pnlSimilarityActions;
        private ModernButton btnSaveSimilarity;
        private Label lblSaveSimilarityHint;
        private Panel pnlSimilarityCard;
        private Label lblSimilarityStatus;
        private Label lblSimilarityNote;

        // Step 2: Proposal
        private Panel pnlStep2Proposal;
        private Label lblStep2Title;
        private Label lblStep2Desc;
        private FlowLayoutPanel flpRecommendations;
        private RadioButton rdoTransferToReview;
        private RadioButton rdoRecommendRejection;
        private RadioButton rdoRequestException;
        private Label lblProposalNotesTitle;
        private TextBox txtProposalNotes;

        // Step 3: Submit
        private Panel pnlStep3Submit;
        private Label lblStep3Title;
        private Label lblStep3Desc;
        private Panel pnlStep3Notice;
        private Label lblStep3Notice;

        // Footer
        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Label lblActionAvailability;
        private FlowLayoutPanel flpFooterActions;
        private ModernButton btnClose;
        private ModernButton btnSubmit;
        private ModernButton btnNext;
        private ModernButton btnBack;
        private ModernButton btnRequestSupplement;
    }
}
