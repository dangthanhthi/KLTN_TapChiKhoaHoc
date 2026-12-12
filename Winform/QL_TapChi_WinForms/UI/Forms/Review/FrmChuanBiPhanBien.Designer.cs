using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmChuanBiPhanBien
    {
    private QL_TapChi_WinForms.UI.Components.ArticleProgressControl articleProgress = null!;
        private System.ComponentModel.IContainer components = null;

        // Footer
        protected Panel pnlFooter;
        private FlowLayoutPanel flpPreparationLeading;
        private FlowLayoutPanel flpPreparationActions;
        protected ModernButton btnBack;
        protected ModernButton btnClose;
        protected ModernButton btnNext;
        protected ModernButton btnPrimaryAction;

        // Header
        protected Panel pnlHeader;
        protected Panel pnlHeaderTop;
        protected FlowLayoutPanel flpHeaderBadges;
        protected Label lblArticleCode;
        protected Label lblRound;
        protected Label lblStage;
        protected ModernButton btnReload;
        protected Label lblArticleTitle;
        protected Label lblMetaSummary;
        protected Panel pnlError;
        protected Label lblErrorMessage;

        // Step Tabs
        protected FlowLayoutPanel pnlStepTabBar;
        protected ModernButton btnStep1;
        protected ModernButton btnStep2;

        // Scroll Container
        protected Panel pnlScrollContainer;

        // Step 1: Anonymous Manuscript
        protected Panel pnlStep1;
        protected Label lblStep1Title;
        protected Label lblAnonymousStatus;
        protected FlowLayoutPanel pnlFileActions;
        protected ModernButton btnOpenFile;
        protected ModernButton btnDownloadFile;
        protected DataGridView dgvFiles;
        protected DataGridViewTextBoxColumn colFileId;
        protected DataGridViewTextBoxColumn colFileName;
        protected DataGridViewTextBoxColumn colFileType;
        protected DataGridViewTextBoxColumn colFileRound;
        protected DataGridViewTextBoxColumn colFileSize;

        protected Panel pnlUploadSection;
        protected Label lblUploadHeader;
        protected TableLayoutPanel pnlUploadRow;
        protected TextBox txtAnonymousFilePath;
        protected ModernButton btnBrowseFile;

        protected Panel pnlChecklist;
        protected Label lblChecklistHeader;
        protected CheckBox chkAuthorsRemoved;
        protected CheckBox chkMetadataRemoved;
        protected CheckBox chkManuscriptChecked;

        // Step 2: Reviewers & Invitations
        protected Panel pnlStep2;
        protected Label lblStep2Title;
        protected Label lblInviteSummary;

        // Step 2 Input Group (Collapsible / hidden when assignments exist)
        protected Panel pnlStep2InputGroup;
        protected Panel pnlSearchRow;
        protected TextBox txtSearchReviewer;

        protected TableLayoutPanel tblReviewers;
        protected Label lblReviewer1;
        protected Panel pnlReviewer1;
        protected ComboBox cboReviewer1;
        protected Label lblReviewerInfo1;

        protected Label lblReviewer2;
        protected Panel pnlReviewer2;
        protected ComboBox cboReviewer2;
        protected Label lblReviewerInfo2;

        protected Label lblReviewer3;
        protected Panel pnlReviewer3;
        protected ComboBox cboReviewer3;
        protected Label lblReviewerInfo3;

        protected Label lblReviewer4;
        protected Panel pnlReviewer4;
        protected ComboBox cboReviewer4;
        protected Label lblReviewerInfo4;

        protected TableLayoutPanel tblDates;
        protected Label lblResponseDue;
        protected DateTimePicker dtpResponseDue;
        protected Label lblCompletionDue;
        protected DateTimePicker dtpCompletionDue;

        // Step 2 Assignments Result (Shown prominently)
        protected Panel pnlAssignmentsContainer;
        protected Label lblAssignmentsNotice;
        protected Label lblAssignmentsHeader;
        protected DataGridView dgvAssignments;
        protected DataGridViewTextBoxColumn colAssigneeName;
        protected DataGridViewTextBoxColumn colAssigneeRole;
        protected DataGridViewTextBoxColumn colAssigneeStatus;
        protected DataGridViewTextBoxColumn colAssigneeResponseDue;
        protected DataGridViewTextBoxColumn colAssigneeCompletionDue;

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
            // Footer
            pnlFooter = new Panel();
            btnBack = new ModernButton();
            btnClose = new ModernButton();
            btnNext = new ModernButton();
            btnPrimaryAction = new ModernButton();

            // Header
            pnlHeader = new Panel();
            pnlHeaderTop = new Panel();
            flpHeaderBadges = new FlowLayoutPanel();
            lblArticleCode = new Label();
            lblRound = new Label();
            lblStage = new Label();
            btnReload = new ModernButton();
            lblArticleTitle = new Label();
            lblMetaSummary = new Label();
            pnlError = new Panel();
            lblErrorMessage = new Label();

            // Step Tab Bar
            pnlStepTabBar = new FlowLayoutPanel();
            btnStep1 = new ModernButton();
            btnStep2 = new ModernButton();

            // Scroll container
            pnlScrollContainer = new Panel();

            // Step 1 Controls
            pnlStep1 = new Panel();
            lblStep1Title = new Label();
            lblAnonymousStatus = new Label();
            pnlFileActions = new FlowLayoutPanel();
            btnOpenFile = new ModernButton();
            btnDownloadFile = new ModernButton();
            dgvFiles = new DataGridView();
            colFileId = new DataGridViewTextBoxColumn();
            colFileName = new DataGridViewTextBoxColumn();
            colFileType = new DataGridViewTextBoxColumn();
            colFileRound = new DataGridViewTextBoxColumn();
            colFileSize = new DataGridViewTextBoxColumn();

            pnlUploadSection = new Panel();
            lblUploadHeader = new Label();
            pnlUploadRow = new TableLayoutPanel();
            txtAnonymousFilePath = new TextBox();
            btnBrowseFile = new ModernButton();

            pnlChecklist = new Panel();
            lblChecklistHeader = new Label();
            chkAuthorsRemoved = new CheckBox();
            chkMetadataRemoved = new CheckBox();
            chkManuscriptChecked = new CheckBox();

            // Step 2 Controls
            pnlStep2 = new Panel();
            lblStep2Title = new Label();
            lblInviteSummary = new Label();

            // Step 2 Input Group
            pnlStep2InputGroup = new Panel();
            pnlSearchRow = new Panel();
            txtSearchReviewer = new TextBox();

            tblReviewers = new TableLayoutPanel();
            lblReviewer1 = new Label();
            pnlReviewer1 = new Panel();
            cboReviewer1 = new ComboBox();
            lblReviewerInfo1 = new Label();

            lblReviewer2 = new Label();
            pnlReviewer2 = new Panel();
            cboReviewer2 = new ComboBox();
            lblReviewerInfo2 = new Label();

            lblReviewer3 = new Label();
            pnlReviewer3 = new Panel();
            cboReviewer3 = new ComboBox();
            lblReviewerInfo3 = new Label();

            lblReviewer4 = new Label();
            pnlReviewer4 = new Panel();
            cboReviewer4 = new ComboBox();
            lblReviewerInfo4 = new Label();

            tblDates = new TableLayoutPanel();
            lblResponseDue = new Label();
            dtpResponseDue = new DateTimePicker();
            lblCompletionDue = new Label();
            dtpCompletionDue = new DateTimePicker();

            // Step 2 Assignments Container
            pnlAssignmentsContainer = new Panel();
            lblAssignmentsNotice = new Label();
            lblAssignmentsHeader = new Label();
            dgvAssignments = new DataGridView();
            colAssigneeName = new DataGridViewTextBoxColumn();
            colAssigneeRole = new DataGridViewTextBoxColumn();
            colAssigneeStatus = new DataGridViewTextBoxColumn();
            colAssigneeResponseDue = new DataGridViewTextBoxColumn();
            colAssigneeCompletionDue = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
            pnlFooter.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlHeaderTop.SuspendLayout();
            flpHeaderBadges.SuspendLayout();
            pnlError.SuspendLayout();
            pnlStepTabBar.SuspendLayout();
            pnlScrollContainer.SuspendLayout();
            pnlStep1.SuspendLayout();
            pnlFileActions.SuspendLayout();
            pnlUploadSection.SuspendLayout();
            pnlUploadRow.SuspendLayout();
            pnlChecklist.SuspendLayout();
            pnlStep2.SuspendLayout();
            pnlStep2InputGroup.SuspendLayout();
            pnlSearchRow.SuspendLayout();
            tblReviewers.SuspendLayout();
            pnlReviewer1.SuspendLayout();
            pnlReviewer2.SuspendLayout();
            pnlReviewer3.SuspendLayout();
            pnlReviewer4.SuspendLayout();
            tblDates.SuspendLayout();
            pnlAssignmentsContainer.SuspendLayout();
            SuspendLayout();

            // -------------------------------------------------------------
            // pnlFooter (Dock Bottom)
            // -------------------------------------------------------------
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 66;
            pnlFooter.BackColor = Color.White;
            pnlFooter.Padding = new Padding(20, 10, 20, 10);
            flpPreparationLeading = new FlowLayoutPanel();
            flpPreparationLeading.Name = "flpPreparationLeading";
            flpPreparationLeading.AutoSize = false;
            flpPreparationActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            flpPreparationActions.Name = "flpPreparationActions";
            flpPreparationActions.AutoSize = false;
            pnlFooter.Controls.Add(flpPreparationLeading);
            pnlFooter.Controls.Add(flpPreparationActions);
            flpPreparationLeading.Controls.Add(btnBack);
            flpPreparationLeading.Controls.Add(btnNext);
            flpPreparationActions.Controls.Add(btnPrimaryAction);
            flpPreparationActions.Controls.Add(btnClose);

            // btnBack
            btnBack.Dock = DockStyle.Left;
            btnBack.Size = new Size(160, 40);
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.Text = "← Quay lại";
            btnBack.Visible = false;
            btnBack.UseVisualStyleBackColor = false;

            // btnClose
            btnClose.Dock = DockStyle.Right;
            btnClose.Size = new Size(120, 40);
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;

            // btnPrimaryAction
            btnPrimaryAction.Dock = DockStyle.Right;
            btnPrimaryAction.Size = new Size(240, 40);
            btnPrimaryAction.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPrimaryAction.Text = "Lưu bản ẩn danh";
            btnPrimaryAction.UseVisualStyleBackColor = false;

            // btnNext
            btnNext.Dock = DockStyle.Right;
            btnNext.Size = new Size(150, 40);
            btnNext.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNext.Text = "Tiếp tục →";
            btnNext.UseVisualStyleBackColor = false;

            // -------------------------------------------------------------
            // pnlHeader (Dock Top)
            // -------------------------------------------------------------
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.AutoSize = true;
            pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Padding = new Padding(24, 14, 24, 12);
            pnlHeader.Controls.Add(pnlError);
            pnlHeader.Controls.Add(lblMetaSummary);
            pnlHeader.Controls.Add(lblArticleTitle);
            pnlHeader.Controls.Add(pnlHeaderTop);

            // pnlHeaderTop
            pnlHeaderTop.Dock = DockStyle.Top;
            pnlHeaderTop.AutoSize = true;
            pnlHeaderTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeaderTop.MinimumSize = new Size(0, 38);
            pnlHeaderTop.Controls.Add(flpHeaderBadges);
            pnlHeaderTop.Controls.Add(btnReload);

            // flpHeaderBadges
            flpHeaderBadges.Dock = DockStyle.Fill;
            flpHeaderBadges.AutoSize = true;
            flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpHeaderBadges.FlowDirection = FlowDirection.LeftToRight;
            flpHeaderBadges.WrapContents = true;
            flpHeaderBadges.Controls.Add(lblArticleCode);
            flpHeaderBadges.Controls.Add(lblRound);
            flpHeaderBadges.Controls.Add(lblStage);

            // lblArticleCode
            lblArticleCode.AutoSize = true;
            lblArticleCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblArticleCode.ForeColor = Color.FromArgb(29, 161, 242);
            lblArticleCode.Margin = new Padding(0, 3, 10, 3);
            lblArticleCode.Text = "JST-0000";

            // lblRound
            lblRound.AutoSize = true;
            lblRound.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblRound.BackColor = Color.FromArgb(228, 239, 250);
            lblRound.ForeColor = Color.FromArgb(29, 78, 216);
            lblRound.Padding = new Padding(8, 3, 8, 3);
            lblRound.Margin = new Padding(0, 4, 10, 4);
            lblRound.Text = "Vòng 1";

            // lblStage
            lblStage.AutoSize = true;
            lblStage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblStage.BackColor = System.Drawing.Color.Transparent;
            lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblStage.Padding = new Padding(8, 3, 8, 3);
            lblStage.Margin = new Padding(0, 4, 10, 4);
            lblStage.Text = "Chuẩn bị phản biện";

            // btnReload
            btnReload.Dock = DockStyle.Right;
            btnReload.Size = new Size(110, 36);
            btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReload.Text = "Tải lại";
            btnReload.UseVisualStyleBackColor = false;

            // lblArticleTitle
            lblArticleTitle.Dock = DockStyle.Top;
            lblArticleTitle.AutoSize = true;
            lblArticleTitle.UseMnemonic = false;
            lblArticleTitle.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
            lblArticleTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblArticleTitle.Margin = new Padding(0, 6, 0, 4);
            lblArticleTitle.MaximumSize = Size.Empty;
            lblArticleTitle.Text = "Tiêu đề bản thảo đang tải...";

            // lblMetaSummary
            lblMetaSummary.Dock = DockStyle.Top;
            lblMetaSummary.AutoSize = true;
            lblMetaSummary.UseMnemonic = false;
            lblMetaSummary.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblMetaSummary.ForeColor = Color.FromArgb(61, 74, 87);
            lblMetaSummary.Margin = new Padding(0, 4, 0, 4);
            lblMetaSummary.Text = "Chuyên ngành: —";

            // pnlError
            pnlError.Dock = DockStyle.Top;
            pnlError.AutoSize = true;
            pnlError.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlError.BackColor = Color.FromArgb(254, 226, 226);
            pnlError.Padding = new Padding(12, 8, 12, 8);
            pnlError.Margin = new Padding(0, 8, 0, 0);
            pnlError.Visible = false;
            pnlError.Controls.Add(lblErrorMessage);

            // lblErrorMessage
            lblErrorMessage.Dock = DockStyle.Top;
            lblErrorMessage.AutoSize = true;
            lblErrorMessage.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            lblErrorMessage.ForeColor = Color.FromArgb(220, 38, 38);
            lblErrorMessage.MaximumSize = new Size(1100, 0);
            lblErrorMessage.Text = "";

            // -------------------------------------------------------------
            // pnlStepTabBar (Dock Top)
            // -------------------------------------------------------------
            pnlStepTabBar.Dock = DockStyle.Top;
            pnlStepTabBar.AutoSize = true;
            pnlStepTabBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStepTabBar.MinimumSize = new Size(0, 52);
            pnlStepTabBar.FlowDirection = FlowDirection.LeftToRight;
            pnlStepTabBar.WrapContents = false;
            pnlStepTabBar.BackColor = Color.FromArgb(243, 248, 253);
            pnlStepTabBar.Padding = new Padding(24, 6, 24, 6);
            pnlStepTabBar.Controls.Add(btnStep1);
            pnlStepTabBar.Controls.Add(btnStep2);

            // btnStep1
            btnStep1.AutoSize = true;
            btnStep1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnStep1.MinimumSize = new Size(180, 38);
            btnStep1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStep1.Margin = new Padding(0, 1, 12, 1);
            btnStep1.Text = "1. Bản ẩn danh";
            btnStep1.UseVisualStyleBackColor = false;

            // btnStep2
            btnStep2.AutoSize = true;
            btnStep2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnStep2.MinimumSize = new Size(220, 38);
            btnStep2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStep2.Margin = new Padding(0, 1, 12, 1);
            btnStep2.Text = "2. Chuyên gia & lời mời";
            btnStep2.UseVisualStyleBackColor = false;

            // -------------------------------------------------------------
            // pnlScrollContainer (Dock Fill)
            // -------------------------------------------------------------
            pnlScrollContainer.Dock = DockStyle.Fill;
            pnlScrollContainer.AutoScroll = true;
            pnlScrollContainer.BackColor = Color.FromArgb(243, 248, 253);
            pnlScrollContainer.Padding = new Padding(22, 12, 22, 14);
            pnlScrollContainer.Controls.Add(pnlStep2);
            pnlScrollContainer.Controls.Add(pnlStep1);

            // -------------------------------------------------------------
            // STEP 1: Bản thảo gửi phản biện
            // -------------------------------------------------------------
            pnlStep1.Dock = DockStyle.Top;
            pnlStep1.AutoSize = true;
            pnlStep1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStep1.BackColor = Color.White;
            pnlStep1.Padding = new Padding(18);
            pnlStep1.Margin = new Padding(0, 0, 0, 14);
            pnlStep1.Controls.Add(pnlChecklist);
            pnlStep1.Controls.Add(pnlUploadSection);
            pnlStep1.Controls.Add(dgvFiles);
            pnlStep1.Controls.Add(pnlFileActions);
            pnlStep1.Controls.Add(lblAnonymousStatus);
            pnlStep1.Controls.Add(lblStep1Title);

            // lblStep1Title
            lblStep1Title.Dock = DockStyle.Top;
            lblStep1Title.AutoSize = true;
            lblStep1Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStep1Title.ForeColor = Color.FromArgb(22, 32, 43);
            lblStep1Title.Margin = new Padding(0, 0, 0, 6);
            lblStep1Title.Text = "Bản thảo gửi phản biện";

            // lblAnonymousStatus
            lblAnonymousStatus.Dock = DockStyle.Top;
            lblAnonymousStatus.AutoSize = true;
            lblAnonymousStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAnonymousStatus.BackColor = System.Drawing.Color.Transparent;
            lblAnonymousStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblAnonymousStatus.Padding = new Padding(10, 4, 10, 4);
            lblAnonymousStatus.Margin = new Padding(0, 4, 0, 10);
            lblAnonymousStatus.Text = "Chưa có bản ẩn danh";

            // pnlFileActions
            pnlFileActions.Dock = DockStyle.Top;
            pnlFileActions.AutoSize = true;
            pnlFileActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFileActions.MinimumSize = new Size(0, 46);
            pnlFileActions.FlowDirection = FlowDirection.LeftToRight;
            pnlFileActions.WrapContents = false;
            pnlFileActions.Padding = new Padding(0, 4, 0, 4);
            pnlFileActions.Controls.Add(btnOpenFile);
            pnlFileActions.Controls.Add(btnDownloadFile);

            // btnOpenFile
            btnOpenFile.Size = new Size(130, 38);
            btnOpenFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOpenFile.Margin = new Padding(0, 0, 10, 0);
            btnOpenFile.Text = "Mở file";
            btnOpenFile.UseVisualStyleBackColor = false;

            // btnDownloadFile
            btnDownloadFile.Size = new Size(130, 38);
            btnDownloadFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDownloadFile.Margin = new Padding(0, 0, 10, 0);
            btnDownloadFile.Text = "Tải xuống";
            btnDownloadFile.UseVisualStyleBackColor = false;

            // dgvFiles
            dgvFiles.Dock = DockStyle.Top;
            dgvFiles.Height = 220;
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.AllowUserToResizeRows = false;
            dgvFiles.MultiSelect = false;
            dgvFiles.ReadOnly = true;
            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.BackgroundColor = Color.White;
            dgvFiles.BorderStyle = BorderStyle.FixedSingle;
            dgvFiles.Columns.AddRange(new DataGridViewColumn[] { colFileId, colFileName, colFileType, colFileSize, colFileRound });
            dgvFiles.Margin = new Padding(0, 0, 0, 14);

            // colFileId (hidden)
            colFileId.DataPropertyName = "FileId";
            colFileId.HeaderText = "ID";
            colFileId.Name = "colFileId";
            colFileId.ReadOnly = true;
            colFileId.Visible = false;

            // colFileName
            colFileName.DataPropertyName = "Name";
            colFileName.HeaderText = "Tên file";
            colFileName.Name = "colFileName";
            colFileName.ReadOnly = true;
            colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFileName.MinimumWidth = 200;

            // colFileType
            colFileType.DataPropertyName = "Kind";
            colFileType.HeaderText = "Loại file";
            colFileType.Name = "colFileType";
            colFileType.ReadOnly = true;
            colFileType.Width = 150;

            // colFileSize
            colFileSize.DataPropertyName = "Size";
            colFileSize.HeaderText = "Dung lượng";
            colFileSize.Name = "colFileSize";
            colFileSize.ReadOnly = true;
            colFileSize.Width = 110;

            // colFileRound
            colFileRound.DataPropertyName = "Round";
            colFileRound.HeaderText = "Vòng";
            colFileRound.Name = "colFileRound";
            colFileRound.ReadOnly = true;
            colFileRound.Width = 80;

            // pnlUploadSection
            pnlUploadSection.Dock = DockStyle.Top;
            pnlUploadSection.AutoSize = true;
            pnlUploadSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlUploadSection.Padding = new Padding(0, 10, 0, 8);
            pnlUploadSection.Controls.Add(pnlUploadRow);
            pnlUploadSection.Controls.Add(lblUploadHeader);

            // lblUploadHeader
            lblUploadHeader.Dock = DockStyle.Top;
            lblUploadHeader.AutoSize = true;
            lblUploadHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUploadHeader.ForeColor = Color.FromArgb(61, 74, 87);
            lblUploadHeader.Margin = new Padding(0, 0, 0, 6);
            lblUploadHeader.Text = "Bản ẩn danh mới (PDF / DOC / DOCX, tối đa 30MB):";

            // pnlUploadRow
            pnlUploadRow.Dock = DockStyle.Top;
            pnlUploadRow.Height = 44;
            pnlUploadRow.ColumnCount = 2;
            pnlUploadRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlUploadRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlUploadRow.RowCount = 1;
            pnlUploadRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlUploadRow.Controls.Add(txtAnonymousFilePath, 0, 0);
            pnlUploadRow.Controls.Add(btnBrowseFile, 1, 0);

            // txtAnonymousFilePath
            txtAnonymousFilePath.Dock = DockStyle.Fill;
            txtAnonymousFilePath.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtAnonymousFilePath.ReadOnly = true;
            txtAnonymousFilePath.BackColor = Color.FromArgb(248, 250, 252);
            txtAnonymousFilePath.Margin = new Padding(0, 4, 10, 4);

            // btnBrowseFile
            btnBrowseFile.Dock = DockStyle.Right;
            btnBrowseFile.AutoSize = true;
            btnBrowseFile.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnBrowseFile.MinimumSize = new Size(140, 36);
            btnBrowseFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBrowseFile.Margin = new Padding(0, 2, 0, 2);
            btnBrowseFile.Text = "Chọn file...";
            btnBrowseFile.UseVisualStyleBackColor = false;

            // pnlChecklist
            pnlChecklist.Dock = DockStyle.Top;
            pnlChecklist.AutoSize = true;
            pnlChecklist.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlChecklist.Padding = new Padding(0, 10, 0, 8);
            pnlChecklist.Controls.Add(chkManuscriptChecked);
            pnlChecklist.Controls.Add(chkMetadataRemoved);
            pnlChecklist.Controls.Add(chkAuthorsRemoved);
            pnlChecklist.Controls.Add(lblChecklistHeader);

            // lblChecklistHeader
            lblChecklistHeader.Dock = DockStyle.Top;
            lblChecklistHeader.AutoSize = true;
            lblChecklistHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChecklistHeader.ForeColor = Color.FromArgb(61, 74, 87);
            lblChecklistHeader.Margin = new Padding(0, 0, 0, 6);
            lblChecklistHeader.Text = "Xác nhận tiêu chí ẩn danh bản thảo:";

            // chkAuthorsRemoved
            chkAuthorsRemoved.Dock = DockStyle.Top;
            chkAuthorsRemoved.AutoSize = true;
            chkAuthorsRemoved.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chkAuthorsRemoved.Margin = new Padding(0, 3, 0, 4);
            chkAuthorsRemoved.Text = "Đã bỏ tên và đơn vị của tác giả";

            // chkMetadataRemoved
            chkMetadataRemoved.Dock = DockStyle.Top;
            chkMetadataRemoved.AutoSize = true;
            chkMetadataRemoved.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chkMetadataRemoved.Margin = new Padding(0, 3, 0, 4);
            chkMetadataRemoved.Text = "Đã kiểm tra thông tin tác giả trong thuộc tính file và chú thích";

            // chkManuscriptChecked
            chkManuscriptChecked.Dock = DockStyle.Top;
            chkManuscriptChecked.AutoSize = true;
            chkManuscriptChecked.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chkManuscriptChecked.Margin = new Padding(0, 3, 0, 4);
            chkManuscriptChecked.Text = "Đã đối chiếu nội dung bản thảo";

            // -------------------------------------------------------------
            // STEP 2: Chuyên gia & lời mời
            // -------------------------------------------------------------
            pnlStep2.Dock = DockStyle.Top;
            pnlStep2.AutoSize = true;
            pnlStep2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStep2.BackColor = Color.White;
            pnlStep2.Padding = new Padding(18);
            pnlStep2.Margin = new Padding(0, 0, 0, 14);
            pnlStep2.Visible = false;
            pnlStep2.Controls.Add(pnlStep2InputGroup);
            pnlStep2.Controls.Add(pnlAssignmentsContainer);
            pnlStep2.Controls.Add(lblInviteSummary);
            pnlStep2.Controls.Add(lblStep2Title);

            // lblStep2Title
            lblStep2Title.Dock = DockStyle.Top;
            lblStep2Title.AutoSize = true;
            lblStep2Title.UseMnemonic = false;
            lblStep2Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStep2Title.ForeColor = Color.FromArgb(22, 32, 43);
            lblStep2Title.Margin = new Padding(0, 0, 0, 6);
            lblStep2Title.Text = "Chuyên gia & Lời mời phản biện (Vòng 1)";

            // lblInviteSummary
            lblInviteSummary.Dock = DockStyle.Top;
            lblInviteSummary.AutoSize = true;
            lblInviteSummary.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInviteSummary.BackColor = Color.FromArgb(228, 239, 250);
            lblInviteSummary.ForeColor = Color.FromArgb(29, 78, 216);
            lblInviteSummary.Padding = new Padding(10, 4, 10, 4);
            lblInviteSummary.Margin = new Padding(0, 4, 0, 12);
            lblInviteSummary.Text = "Mời 2 chuyên gia trước · 2 người dự phòng";

            // -------------------------------------------------------------
            // pnlAssignmentsContainer (Prominent post-receipt table)
            // -------------------------------------------------------------
            pnlAssignmentsContainer.Dock = DockStyle.Top;
            pnlAssignmentsContainer.AutoSize = true;
            pnlAssignmentsContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAssignmentsContainer.Padding = new Padding(0, 4, 0, 10);
            pnlAssignmentsContainer.Visible = false;
            pnlAssignmentsContainer.Controls.Add(dgvAssignments);
            pnlAssignmentsContainer.Controls.Add(lblAssignmentsNotice);
            pnlAssignmentsContainer.Controls.Add(lblAssignmentsHeader);

            // lblAssignmentsNotice
            lblAssignmentsNotice.Dock = DockStyle.Top;
            lblAssignmentsNotice.AutoSize = true;
            lblAssignmentsNotice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAssignmentsNotice.BackColor = System.Drawing.Color.Transparent;
            lblAssignmentsNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblAssignmentsNotice.Padding = new Padding(12, 8, 12, 8);
            lblAssignmentsNotice.Margin = new Padding(0, 0, 0, 10);
            lblAssignmentsNotice.Text = "Lời mời phản biện đã được ghi nhận. Chuyên gia sẽ phản hồi trên hệ thống.";

            // lblAssignmentsHeader
            lblAssignmentsHeader.Dock = DockStyle.Top;
            lblAssignmentsHeader.AutoSize = true;
            lblAssignmentsHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAssignmentsHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblAssignmentsHeader.Margin = new Padding(0, 0, 0, 8);
            lblAssignmentsHeader.Text = "Lời mời phản biện:";

            // dgvAssignments
            dgvAssignments.Name = "dgvAssignments";
            dgvAssignments.Dock = DockStyle.Top;
            dgvAssignments.Height = 185;
            dgvAssignments.MinimumSize = new Size(0, 185);
            dgvAssignments.AllowUserToAddRows = false;
            dgvAssignments.AllowUserToDeleteRows = false;
            dgvAssignments.AllowUserToResizeRows = false;
            dgvAssignments.MultiSelect = false;
            dgvAssignments.ReadOnly = true;
            dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssignments.BackgroundColor = Color.White;
            dgvAssignments.BorderStyle = BorderStyle.FixedSingle;
            dgvAssignments.Columns.AddRange(new DataGridViewColumn[] {
                colAssigneeName, colAssigneeRole, colAssigneeStatus, colAssigneeResponseDue, colAssigneeCompletionDue
            });

            // colAssigneeName
            colAssigneeName.DataPropertyName = "Name";
            colAssigneeName.HeaderText = "Chuyên gia";
            colAssigneeName.Name = "colAssigneeName";
            colAssigneeName.ReadOnly = true;
            colAssigneeName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAssigneeName.MinimumWidth = 160;

            // colAssigneeRole
            colAssigneeRole.HeaderText = "Vai trò";
            colAssigneeRole.Name = "colAssigneeRole";
            colAssigneeRole.ReadOnly = true;
            colAssigneeRole.Width = 150;

            // colAssigneeStatus
            colAssigneeStatus.DataPropertyName = "Status";
            colAssigneeStatus.HeaderText = "Trạng thái";
            colAssigneeStatus.Name = "colAssigneeStatus";
            colAssigneeStatus.ReadOnly = true;
            colAssigneeStatus.Width = 150;

            // colAssigneeResponseDue
            colAssigneeResponseDue.HeaderText = "Hạn trả lời";
            colAssigneeResponseDue.Name = "colAssigneeResponseDue";
            colAssigneeResponseDue.ReadOnly = true;
            colAssigneeResponseDue.Width = 120;

            // colAssigneeCompletionDue
            colAssigneeCompletionDue.HeaderText = "Hạn nộp";
            colAssigneeCompletionDue.Name = "colAssigneeCompletionDue";
            colAssigneeCompletionDue.ReadOnly = true;
            colAssigneeCompletionDue.Width = 120;

            // -------------------------------------------------------------
            // pnlStep2InputGroup (Inputs for selecting 4 reviewers & dates)
            // -------------------------------------------------------------
            pnlStep2InputGroup.Dock = DockStyle.Top;
            pnlStep2InputGroup.AutoSize = true;
            pnlStep2InputGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStep2InputGroup.Controls.Add(tblDates);
            pnlStep2InputGroup.Controls.Add(tblReviewers);
            pnlStep2InputGroup.Controls.Add(pnlSearchRow);

            // pnlSearchRow
            pnlSearchRow.Dock = DockStyle.Top;
            pnlSearchRow.Height = 44;
            pnlSearchRow.Padding = new Padding(0, 0, 0, 8);
            pnlSearchRow.Controls.Add(txtSearchReviewer);

            // txtSearchReviewer
            txtSearchReviewer.Dock = DockStyle.Fill;
            txtSearchReviewer.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            txtSearchReviewer.PlaceholderText = "Tìm nhanh chuyên gia theo tên, đơn vị, chuyên ngành...";

            // tblReviewers
            tblReviewers.Dock = DockStyle.Top;
            tblReviewers.AutoSize = true;
            tblReviewers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblReviewers.ColumnCount = 4;
            tblReviewers.RowCount = 2;
            tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblReviewers.Padding = new Padding(0, 4, 0, 4);

            // Row 0: Mời trước 1 (Col 0,1) | Dự phòng 1 (Col 2,3)
            lblReviewer1.Dock = DockStyle.Fill;
            lblReviewer1.AutoSize = true;
            lblReviewer1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReviewer1.ForeColor = Color.FromArgb(61, 74, 87);
            lblReviewer1.Text = "Mời trước 1:";
            lblReviewer1.TextAlign = ContentAlignment.MiddleLeft;
            tblReviewers.Controls.Add(lblReviewer1, 0, 0);

            pnlReviewer1.Dock = DockStyle.Fill;
            pnlReviewer1.AutoSize = true;
            pnlReviewer1.Padding = new Padding(0, 0, 16, 0);
            pnlReviewer1.Controls.Add(lblReviewerInfo1);
            pnlReviewer1.Controls.Add(cboReviewer1);
            cboReviewer1.Dock = DockStyle.Top;
            cboReviewer1.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReviewer1.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblReviewerInfo1.Dock = DockStyle.Top;
            lblReviewerInfo1.AutoSize = true;
            lblReviewerInfo1.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblReviewerInfo1.ForeColor = Color.FromArgb(91, 112, 131);
            lblReviewerInfo1.Padding = new Padding(0, 2, 0, 6);
            lblReviewerInfo1.Text = "—";
            tblReviewers.Controls.Add(pnlReviewer1, 1, 0);

            lblReviewer3.Dock = DockStyle.Fill;
            lblReviewer3.AutoSize = true;
            lblReviewer3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReviewer3.ForeColor = Color.FromArgb(61, 74, 87);
            lblReviewer3.Text = "Dự phòng 1:";
            lblReviewer3.TextAlign = ContentAlignment.MiddleLeft;
            tblReviewers.Controls.Add(lblReviewer3, 2, 0);

            pnlReviewer3.Dock = DockStyle.Fill;
            pnlReviewer3.AutoSize = true;
            pnlReviewer3.Controls.Add(lblReviewerInfo3);
            pnlReviewer3.Controls.Add(cboReviewer3);
            cboReviewer3.Dock = DockStyle.Top;
            cboReviewer3.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReviewer3.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblReviewerInfo3.Dock = DockStyle.Top;
            lblReviewerInfo3.AutoSize = true;
            lblReviewerInfo3.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblReviewerInfo3.ForeColor = Color.FromArgb(91, 112, 131);
            lblReviewerInfo3.Padding = new Padding(0, 2, 0, 6);
            lblReviewerInfo3.Text = "—";
            tblReviewers.Controls.Add(pnlReviewer3, 3, 0);

            // Row 1: Mời trước 2 (Col 0,1) | Dự phòng 2 (Col 2,3)
            lblReviewer2.Dock = DockStyle.Fill;
            lblReviewer2.AutoSize = true;
            lblReviewer2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReviewer2.ForeColor = Color.FromArgb(61, 74, 87);
            lblReviewer2.Text = "Mời trước 2:";
            lblReviewer2.TextAlign = ContentAlignment.MiddleLeft;
            tblReviewers.Controls.Add(lblReviewer2, 0, 1);

            pnlReviewer2.Dock = DockStyle.Fill;
            pnlReviewer2.AutoSize = true;
            pnlReviewer2.Padding = new Padding(0, 0, 16, 0);
            pnlReviewer2.Controls.Add(lblReviewerInfo2);
            pnlReviewer2.Controls.Add(cboReviewer2);
            cboReviewer2.Dock = DockStyle.Top;
            cboReviewer2.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReviewer2.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblReviewerInfo2.Dock = DockStyle.Top;
            lblReviewerInfo2.AutoSize = true;
            lblReviewerInfo2.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblReviewerInfo2.ForeColor = Color.FromArgb(91, 112, 131);
            lblReviewerInfo2.Padding = new Padding(0, 2, 0, 6);
            lblReviewerInfo2.Text = "—";
            tblReviewers.Controls.Add(pnlReviewer2, 1, 1);

            lblReviewer4.Dock = DockStyle.Fill;
            lblReviewer4.AutoSize = true;
            lblReviewer4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReviewer4.ForeColor = Color.FromArgb(61, 74, 87);
            lblReviewer4.Text = "Dự phòng 2:";
            lblReviewer4.TextAlign = ContentAlignment.MiddleLeft;
            tblReviewers.Controls.Add(lblReviewer4, 2, 1);

            pnlReviewer4.Dock = DockStyle.Fill;
            pnlReviewer4.AutoSize = true;
            pnlReviewer4.Controls.Add(lblReviewerInfo4);
            pnlReviewer4.Controls.Add(cboReviewer4);
            cboReviewer4.Dock = DockStyle.Top;
            cboReviewer4.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReviewer4.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblReviewerInfo4.Dock = DockStyle.Top;
            lblReviewerInfo4.AutoSize = true;
            lblReviewerInfo4.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblReviewerInfo4.ForeColor = Color.FromArgb(91, 112, 131);
            lblReviewerInfo4.Padding = new Padding(0, 2, 0, 6);
            lblReviewerInfo4.Text = "—";
            tblReviewers.Controls.Add(pnlReviewer4, 3, 1);

            // tblDates
            tblDates.Dock = DockStyle.Top;
            tblDates.AutoSize = true;
            tblDates.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblDates.ColumnCount = 4;
            tblDates.RowCount = 1;
            tblDates.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblDates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblDates.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblDates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblDates.Padding = new Padding(0, 6, 0, 8);

            lblResponseDue.Dock = DockStyle.Fill;
            lblResponseDue.AutoSize = true;
            lblResponseDue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblResponseDue.ForeColor = Color.FromArgb(61, 74, 87);
            lblResponseDue.Text = "Hạn trả lời:";
            lblResponseDue.TextAlign = ContentAlignment.MiddleLeft;
            tblDates.Controls.Add(lblResponseDue, 0, 0);

            dtpResponseDue.Dock = DockStyle.Fill;
            dtpResponseDue.Format = DateTimePickerFormat.Custom;
            dtpResponseDue.CustomFormat = "dd/MM/yyyy";
            dtpResponseDue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            dtpResponseDue.Margin = new Padding(0, 4, 16, 6);
            tblDates.Controls.Add(dtpResponseDue, 1, 0);

            lblCompletionDue.Dock = DockStyle.Fill;
            lblCompletionDue.AutoSize = true;
            lblCompletionDue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCompletionDue.ForeColor = Color.FromArgb(61, 74, 87);
            lblCompletionDue.Text = "Hạn nộp phiếu:";
            lblCompletionDue.TextAlign = ContentAlignment.MiddleLeft;
            tblDates.Controls.Add(lblCompletionDue, 2, 0);

            dtpCompletionDue.Dock = DockStyle.Fill;
            dtpCompletionDue.Format = DateTimePickerFormat.Custom;
            dtpCompletionDue.CustomFormat = "dd/MM/yyyy";
            dtpCompletionDue.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            dtpCompletionDue.Margin = new Padding(0, 4, 0, 6);
            tblDates.Controls.Add(dtpCompletionDue, 3, 0);

            // -------------------------------------------------------------
            // Form Setup
            // -------------------------------------------------------------
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 760);
            MinimumSize = new Size(980, 580);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chuẩn bị phản biện và Lời mời";

            Controls.Add(pnlScrollContainer);
            Controls.Add(pnlStepTabBar);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);

            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flpHeaderBadges.ResumeLayout(false);
            flpHeaderBadges.PerformLayout();
            pnlHeaderTop.ResumeLayout(false);
            pnlHeaderTop.PerformLayout();
            pnlError.ResumeLayout(false);
            pnlError.PerformLayout();
            pnlStepTabBar.ResumeLayout(false);
            pnlScrollContainer.ResumeLayout(false);
            pnlScrollContainer.PerformLayout();
            pnlStep1.ResumeLayout(false);
            pnlStep1.PerformLayout();
            pnlFileActions.ResumeLayout(false);
            pnlUploadSection.ResumeLayout(false);
            pnlUploadSection.PerformLayout();
            pnlUploadRow.ResumeLayout(false);
            pnlUploadRow.PerformLayout();
            pnlChecklist.ResumeLayout(false);
            pnlChecklist.PerformLayout();
            pnlStep2.ResumeLayout(false);
            pnlStep2.PerformLayout();
            pnlStep2InputGroup.ResumeLayout(false);
            pnlStep2InputGroup.PerformLayout();
            pnlSearchRow.ResumeLayout(false);
            pnlSearchRow.PerformLayout();
            tblReviewers.ResumeLayout(false);
            tblReviewers.PerformLayout();
            pnlReviewer1.ResumeLayout(false);
            pnlReviewer1.PerformLayout();
            pnlReviewer2.ResumeLayout(false);
            pnlReviewer2.PerformLayout();
            pnlReviewer3.ResumeLayout(false);
            pnlReviewer3.PerformLayout();
            pnlReviewer4.ResumeLayout(false);
            pnlReviewer4.PerformLayout();
            tblDates.ResumeLayout(false);
            tblDates.PerformLayout();
            pnlAssignmentsContainer.ResumeLayout(false);
            pnlAssignmentsContainer.PerformLayout();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
