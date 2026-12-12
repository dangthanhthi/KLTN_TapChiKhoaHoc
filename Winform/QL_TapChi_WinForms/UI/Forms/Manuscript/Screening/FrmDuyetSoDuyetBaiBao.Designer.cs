using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmDuyetSoDuyetBaiBao
    {
    private QL_TapChi_WinForms.UI.Components.ArticleProgressControl articleProgress = null!;
        private System.ComponentModel.IContainer components = null;

        // Footer
        protected Panel pnlFooter;
        private FlowLayoutPanel flpDecisionLeading;
        private FlowLayoutPanel flpDecisionActions;
        protected ModernButton btnReload;
        protected ModernButton btnClose;
        protected ModernButton btnConfirm;

        // Header
        protected Panel pnlHeader;
        protected FlowLayoutPanel pnlHeaderTop;
        protected Label lblArticleCode;
        protected Label lblStage;
        protected Label lblReceivedAt;
        protected Label lblArticleTitle;
        protected Label lblMetaSummary;
        protected Panel pnlError;
        protected Label lblErrorMessage;

        // Content
        protected Panel pnlScrollContainer;
        protected TableLayoutPanel tblContent;
        protected Panel pnlLeftColumn;
        protected Panel pnlLeftCard;
        protected Label lblLeftTitle;
        protected FlowLayoutPanel pnlFileActions;
        protected ModernButton btnOpenFile;
        protected ModernButton btnDownloadFile;
        protected DataGridView dgvFiles;
        protected DataGridViewTextBoxColumn colFileName;
        protected DataGridViewTextBoxColumn colFileType;
        protected DataGridViewTextBoxColumn colFileRound;

        // Left Collapsibles
        protected Panel pnlAbstractBox;
        protected Panel pnlAbstractHeader;
        protected ModernButton btnToggleAbstract;
        protected ModernButton btnAbstractVi;
        protected ModernButton btnAbstractEn;
        protected TextBox txtAbstract;
        protected Label lblKeywords;

        protected Panel pnlCoauthorsBox;
        protected ModernButton btnToggleCoauthors;
        protected Panel pnlCoauthorsContent;
        protected Label lblCoauthorsList;

        protected Panel pnlHistoryBox;
        protected ModernButton btnToggleHistory;
        protected Panel pnlHistoryContent;
        protected Label lblHistoryList;

        // Right Column
        protected Panel pnlRightColumn;
        protected Panel pnlRightCard;
        protected Label lblRightTitle;
        protected FlowLayoutPanel pnlEditorRec;
        protected Label lblEditorRecHeader;
        protected Label lblEditorRecommendation;
        protected Label lblEditorNotesHeader;
        protected TextBox txtEditorNotes;

        protected Panel pnlChecklist;
        protected Label lblChecklistHeader;
        protected CheckBox chkMetadataReviewed;
        protected CheckBox chkOriginalFileReviewed;
        protected CheckBox chkAttachmentsReviewed;

        protected Panel pnlSimilarityCard;
        protected Label lblSimilarityHeader;
        protected Label lblSimilarityPercent;
        protected Label lblSimilarityChecker;
        protected Label lblSimilarityReport;

        protected Panel pnlDivider;
        protected Label lblDecisionHeader;
        protected TableLayoutPanel tlpScreeningDecisionInputs;
        protected TableLayoutPanel pnlDecisionChoices;
        protected RadioButton radApproveReview;
        protected RadioButton radReturnToEditor;
        protected RadioButton radReject;
        protected RadioButton radContinueVerification;
        protected ModernButton btnToggleReason;
        protected Panel pnlReasonBox;
        protected Label lblReasonHeader;
        protected TextBox txtDecisionReason;

        protected Panel pnlDecisionResult;
        protected Label lblDecisionOutcome;
        protected Label lblDecisionResultReasonHeader;
        protected TextBox txtDecisionResultReason;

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
            // Grid columns
            colFileName = new DataGridViewTextBoxColumn();
            colFileType = new DataGridViewTextBoxColumn();
            colFileRound = new DataGridViewTextBoxColumn();

            // Footer
            pnlFooter = new Panel();
            btnReload = new ModernButton();
            btnClose = new ModernButton();
            btnConfirm = new ModernButton();

            // Header
            pnlHeader = new Panel();
            pnlHeaderTop = new FlowLayoutPanel();
            lblArticleCode = new Label();
            lblStage = new Label();
            lblReceivedAt = new Label();
            lblArticleTitle = new Label();
            lblMetaSummary = new Label();
            pnlError = new Panel();
            lblErrorMessage = new Label();

            // Scroll container & Content table
            pnlScrollContainer = new Panel();
            tblContent = new TableLayoutPanel();
            pnlLeftColumn = new Panel();
            pnlLeftCard = new Panel();
            lblLeftTitle = new Label();
            pnlFileActions = new FlowLayoutPanel();
            btnOpenFile = new ModernButton();
            btnDownloadFile = new ModernButton();
            dgvFiles = new DataGridView();

            pnlAbstractBox = new Panel();
            pnlAbstractHeader = new Panel();
            btnToggleAbstract = new ModernButton();
            btnAbstractVi = new ModernButton();
            btnAbstractEn = new ModernButton();
            txtAbstract = new TextBox();
            lblKeywords = new Label();

            pnlCoauthorsBox = new Panel();
            btnToggleCoauthors = new ModernButton();
            pnlCoauthorsContent = new Panel();
            lblCoauthorsList = new Label();

            pnlHistoryBox = new Panel();
            btnToggleHistory = new ModernButton();
            pnlHistoryContent = new Panel();
            lblHistoryList = new Label();

            pnlRightColumn = new Panel();
            pnlRightCard = new Panel();
            lblRightTitle = new Label();
            pnlEditorRec = new FlowLayoutPanel();
            lblEditorRecHeader = new Label();
            lblEditorRecommendation = new Label();
            lblEditorNotesHeader = new Label();
            txtEditorNotes = new TextBox();

            pnlChecklist = new Panel();
            lblChecklistHeader = new Label();
            chkMetadataReviewed = new CheckBox();
            chkOriginalFileReviewed = new CheckBox();
            chkAttachmentsReviewed = new CheckBox();

            pnlSimilarityCard = new Panel();
            lblSimilarityHeader = new Label();
            lblSimilarityPercent = new Label();
            lblSimilarityChecker = new Label();
            lblSimilarityReport = new Label();

            pnlDivider = new Panel();
            lblDecisionHeader = new Label();
            tlpScreeningDecisionInputs = new TableLayoutPanel();
            pnlDecisionChoices = new TableLayoutPanel();
            radApproveReview = new RadioButton();
            radReturnToEditor = new RadioButton();
            radReject = new RadioButton();
            radContinueVerification = new RadioButton();
            btnToggleReason = new ModernButton();
            pnlReasonBox = new Panel();
            lblReasonHeader = new Label();
            txtDecisionReason = new TextBox();

            pnlDecisionResult = new Panel();
            lblDecisionOutcome = new Label();
            lblDecisionResultReasonHeader = new Label();
            txtDecisionResultReason = new TextBox();

            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            pnlFooter.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlHeaderTop.SuspendLayout();
            pnlError.SuspendLayout();
            pnlScrollContainer.SuspendLayout();
            tblContent.SuspendLayout();
            pnlLeftColumn.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlFileActions.SuspendLayout();
            pnlAbstractBox.SuspendLayout();
            pnlAbstractHeader.SuspendLayout();
            pnlCoauthorsBox.SuspendLayout();
            pnlCoauthorsContent.SuspendLayout();
            pnlHistoryBox.SuspendLayout();
            pnlHistoryContent.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlRightCard.SuspendLayout();
            pnlEditorRec.SuspendLayout();
            pnlChecklist.SuspendLayout();
            pnlSimilarityCard.SuspendLayout();
            tlpScreeningDecisionInputs.SuspendLayout();
            pnlDecisionChoices.SuspendLayout();
            pnlReasonBox.SuspendLayout();
            pnlDecisionResult.SuspendLayout();
            SuspendLayout();

            // -------------------------------------------------------------
            // pnlFooter (Dock Bottom)
            // -------------------------------------------------------------
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 66;
            pnlFooter.BackColor = Color.White;
            pnlFooter.Padding = new Padding(20, 10, 20, 10);
            flpDecisionLeading = new FlowLayoutPanel();
            flpDecisionLeading.Name = "flpDecisionLeading";
            flpDecisionLeading.AutoSize = false;
            flpDecisionActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            flpDecisionActions.Name = "flpDecisionActions";
            flpDecisionActions.AutoSize = false;
            pnlFooter.Controls.Add(flpDecisionLeading);
            pnlFooter.Controls.Add(flpDecisionActions);
            flpDecisionLeading.Controls.Add(btnReload);
            flpDecisionActions.Controls.Add(btnConfirm);
            flpDecisionActions.Controls.Add(btnClose);

            // btnReload
            btnReload.Dock = DockStyle.Left;
            btnReload.Size = new Size(130, 40);
            btnReload.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReload.Text = "Tải lại";
            btnReload.UseVisualStyleBackColor = false;

            // btnClose
            btnClose.Dock = DockStyle.Right;
            btnClose.Size = new Size(120, 40);
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;

            // btnConfirm
            btnConfirm.Dock = DockStyle.Right;
            btnConfirm.Size = new Size(220, 40);
            btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnConfirm.Text = "Xác nhận";
            btnConfirm.UseVisualStyleBackColor = false;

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
            pnlHeaderTop.FlowDirection = FlowDirection.LeftToRight;
            pnlHeaderTop.WrapContents = false;
            pnlHeaderTop.Margin = new Padding(0, 0, 0, 4);
            pnlHeaderTop.Controls.Add(lblArticleCode);
            pnlHeaderTop.Controls.Add(lblStage);
            pnlHeaderTop.Controls.Add(lblReceivedAt);

            // lblArticleCode
            lblArticleCode.AutoSize = true;
            lblArticleCode.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblArticleCode.ForeColor = Color.FromArgb(29, 161, 242);
            lblArticleCode.Margin = new Padding(0, 0, 14, 0);
            lblArticleCode.Text = "JST-0000";

            // lblStage
            lblStage.AutoSize = true;
            lblStage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStage.BackColor = System.Drawing.Color.Transparent;
            lblStage.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblStage.Padding = new Padding(8, 3, 8, 3);
            lblStage.Margin = new Padding(0, 0, 16, 0);
            lblStage.Text = "Chờ Tổng biên tập duyệt";

            // lblReceivedAt
            lblReceivedAt.AutoSize = true;
            lblReceivedAt.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblReceivedAt.ForeColor = Color.FromArgb(91, 112, 131);
            lblReceivedAt.Margin = new Padding(0, 3, 0, 0);
            lblReceivedAt.Text = "Ngày nhận: —";

            // lblArticleTitle
            lblArticleTitle.Dock = DockStyle.Top;
            lblArticleTitle.AutoSize = true;
            lblArticleTitle.UseMnemonic = false;
            lblArticleTitle.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
            lblArticleTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblArticleTitle.Margin = new Padding(0, 6, 0, 6);
            lblArticleTitle.MaximumSize = Size.Empty;
            lblArticleTitle.Text = "Tiêu đề bản thảo đang tải...";

            // lblMetaSummary
            lblMetaSummary.Dock = DockStyle.Top;
            lblMetaSummary.AutoSize = true;
            lblMetaSummary.UseMnemonic = false;
            lblMetaSummary.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblMetaSummary.ForeColor = Color.FromArgb(61, 74, 87);
            lblMetaSummary.Margin = new Padding(0, 4, 0, 4);
            lblMetaSummary.Text = "Tác giả: — • Chuyên ngành: —";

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
            lblErrorMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblErrorMessage.ForeColor = Color.FromArgb(220, 38, 38);
            lblErrorMessage.MaximumSize = new Size(1100, 0);
            lblErrorMessage.Text = "";

            // -------------------------------------------------------------
            // pnlScrollContainer (Dock Fill)
            // -------------------------------------------------------------
            pnlScrollContainer.Dock = DockStyle.Fill;
            pnlScrollContainer.AutoScroll = true;
            pnlScrollContainer.BackColor = Color.FromArgb(243, 248, 253);
            pnlScrollContainer.Padding = new Padding(18, 14, 18, 14);
            pnlScrollContainer.Controls.Add(tblContent);

            // tblContent
            tblContent.Dock = DockStyle.Top;
            tblContent.AutoSize = true;
            tblContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblContent.ColumnCount = 2;
            tblContent.RowCount = 1;
            tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblContent.Controls.Add(pnlLeftColumn, 0, 0);
            tblContent.Controls.Add(pnlRightColumn, 1, 0);

            // -------------------------------------------------------------
            // LEFT COLUMN
            // -------------------------------------------------------------
            pnlLeftColumn.Dock = DockStyle.Fill;
            pnlLeftColumn.AutoSize = true;
            pnlLeftColumn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlLeftColumn.Margin = new Padding(0, 0, 10, 0);
            pnlLeftColumn.Controls.Add(pnlLeftCard);

            // pnlLeftCard
            pnlLeftCard.Dock = DockStyle.Top;
            pnlLeftCard.AutoSize = true;
            pnlLeftCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Padding = new Padding(16);
            pnlLeftCard.Controls.Add(pnlHistoryBox);
            pnlLeftCard.Controls.Add(pnlCoauthorsBox);
            pnlLeftCard.Controls.Add(pnlAbstractBox);
            pnlLeftCard.Controls.Add(dgvFiles);
            pnlLeftCard.Controls.Add(pnlFileActions);
            pnlLeftCard.Controls.Add(lblLeftTitle);

            // lblLeftTitle
            lblLeftTitle.Dock = DockStyle.Top;
            lblLeftTitle.AutoSize = true;
            lblLeftTitle.UseMnemonic = false;
            lblLeftTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLeftTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblLeftTitle.Margin = new Padding(0, 0, 0, 10);
            lblLeftTitle.Text = "File đính kèm & Hồ sơ bản thảo";

            // pnlFileActions
            pnlFileActions.Dock = DockStyle.Top;
            pnlFileActions.AutoSize = true;
            pnlFileActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFileActions.FlowDirection = FlowDirection.LeftToRight;
            pnlFileActions.Padding = new Padding(0, 4, 0, 8);
            pnlFileActions.Controls.Add(btnOpenFile);
            pnlFileActions.Controls.Add(btnDownloadFile);

            // btnOpenFile
            btnOpenFile.Size = new Size(130, 40);
            btnOpenFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOpenFile.Margin = new Padding(0, 0, 8, 0);
            btnOpenFile.Text = "Mở file";
            btnOpenFile.UseVisualStyleBackColor = false;

            // btnDownloadFile
            btnDownloadFile.Size = new Size(130, 40);
            btnDownloadFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDownloadFile.Margin = new Padding(0, 0, 8, 0);
            btnDownloadFile.Text = "Tải xuống";
            btnDownloadFile.UseVisualStyleBackColor = false;

            // dgvFiles
            dgvFiles.Dock = DockStyle.Top;
            dgvFiles.Height = 170;
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.AllowUserToResizeRows = false;
            dgvFiles.MultiSelect = false;
            dgvFiles.ReadOnly = true;
            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.BackgroundColor = Color.White;
            dgvFiles.BorderStyle = BorderStyle.FixedSingle;
            dgvFiles.Columns.AddRange(new DataGridViewColumn[] { colFileName, colFileType, colFileRound });
            dgvFiles.Margin = new Padding(0, 0, 0, 12);

            // colFileName
            colFileName.DataPropertyName = "FileName";
            colFileName.HeaderText = "Tên file";
            colFileName.Name = "colFileName";
            colFileName.ReadOnly = true;
            colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFileName.MinimumWidth = 180;

            // colFileType
            colFileType.DataPropertyName = "FileType";
            colFileType.HeaderText = "Loại file";
            colFileType.Name = "colFileType";
            colFileType.ReadOnly = true;
            colFileType.Width = 130;

            // colFileRound
            colFileRound.DataPropertyName = "Round";
            colFileRound.HeaderText = "Vòng";
            colFileRound.Name = "colFileRound";
            colFileRound.ReadOnly = true;
            colFileRound.Width = 80;

            // pnlAbstractBox
            pnlAbstractBox.Dock = DockStyle.Top;
            pnlAbstractBox.AutoSize = true;
            pnlAbstractBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAbstractBox.Padding = new Padding(0, 10, 0, 6);
            pnlAbstractBox.Controls.Add(lblKeywords);
            pnlAbstractBox.Controls.Add(txtAbstract);
            pnlAbstractBox.Controls.Add(pnlAbstractHeader);

            // pnlAbstractHeader
            pnlAbstractHeader.Dock = DockStyle.Top;
            pnlAbstractHeader.Height = 36;
            pnlAbstractHeader.Controls.Add(btnAbstractEn);
            pnlAbstractHeader.Controls.Add(btnAbstractVi);
            pnlAbstractHeader.Controls.Add(btnToggleAbstract);

            // btnToggleAbstract
            btnToggleAbstract.Dock = DockStyle.Left;
            btnToggleAbstract.Size = new Size(180, 32);
            btnToggleAbstract.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnToggleAbstract.TextAlign = ContentAlignment.MiddleLeft;
            btnToggleAbstract.Text = "▾ Tóm tắt bản thảo";
            btnToggleAbstract.UseVisualStyleBackColor = false;

            // btnAbstractVi
            btnAbstractVi.Dock = DockStyle.Right;
            btnAbstractVi.Size = new Size(88, 30);
            btnAbstractVi.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnAbstractVi.Text = "Tiếng Việt";
            btnAbstractVi.UseVisualStyleBackColor = false;

            // btnAbstractEn
            btnAbstractEn.Dock = DockStyle.Right;
            btnAbstractEn.Size = new Size(84, 30);
            btnAbstractEn.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            btnAbstractEn.Text = "English";
            btnAbstractEn.UseVisualStyleBackColor = false;

            // txtAbstract
            txtAbstract.Dock = DockStyle.Top;
            txtAbstract.Height = 88;
            txtAbstract.Multiline = true;
            txtAbstract.ReadOnly = true;
            txtAbstract.ScrollBars = ScrollBars.Vertical;
            txtAbstract.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtAbstract.BackColor = Color.FromArgb(248, 250, 252);
            txtAbstract.Margin = new Padding(0, 4, 0, 4);

            // lblKeywords
            lblKeywords.Dock = DockStyle.Top;
            lblKeywords.AutoSize = true;
            lblKeywords.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblKeywords.ForeColor = Color.FromArgb(75, 85, 99);
            lblKeywords.Padding = new Padding(0, 4, 0, 6);
            lblKeywords.Text = "Từ khóa: —";

            // pnlCoauthorsBox
            pnlCoauthorsBox.Dock = DockStyle.Top;
            pnlCoauthorsBox.AutoSize = true;
            pnlCoauthorsBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlCoauthorsBox.Padding = new Padding(0, 6, 0, 6);
            pnlCoauthorsBox.Controls.Add(pnlCoauthorsContent);
            pnlCoauthorsBox.Controls.Add(btnToggleCoauthors);

            // btnToggleCoauthors
            btnToggleCoauthors.Dock = DockStyle.Top;
            btnToggleCoauthors.Height = 36;
            btnToggleCoauthors.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnToggleCoauthors.TextAlign = ContentAlignment.MiddleLeft;
            btnToggleCoauthors.Text = "▸ Đồng tác giả (0)";
            btnToggleCoauthors.UseVisualStyleBackColor = false;

            // pnlCoauthorsContent
            pnlCoauthorsContent.Dock = DockStyle.Top;
            pnlCoauthorsContent.AutoSize = true;
            pnlCoauthorsContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlCoauthorsContent.Padding = new Padding(12, 6, 12, 6);
            pnlCoauthorsContent.Visible = false;
            pnlCoauthorsContent.Controls.Add(lblCoauthorsList);

            // lblCoauthorsList
            lblCoauthorsList.Dock = DockStyle.Top;
            lblCoauthorsList.AutoSize = true;
            lblCoauthorsList.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblCoauthorsList.ForeColor = Color.FromArgb(61, 74, 87);
            lblCoauthorsList.Text = "";

            // pnlHistoryBox
            pnlHistoryBox.Dock = DockStyle.Top;
            pnlHistoryBox.AutoSize = true;
            pnlHistoryBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHistoryBox.Padding = new Padding(0, 6, 0, 6);
            pnlHistoryBox.Controls.Add(pnlHistoryContent);
            pnlHistoryBox.Controls.Add(btnToggleHistory);

            // btnToggleHistory
            btnToggleHistory.Dock = DockStyle.Top;
            btnToggleHistory.Height = 36;
            btnToggleHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnToggleHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnToggleHistory.Text = "▸ Lịch sử hồ sơ (0)";
            btnToggleHistory.UseVisualStyleBackColor = false;

            // pnlHistoryContent
            pnlHistoryContent.Dock = DockStyle.Top;
            pnlHistoryContent.AutoSize = true;
            pnlHistoryContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHistoryContent.Padding = new Padding(12, 6, 12, 6);
            pnlHistoryContent.Visible = false;
            pnlHistoryContent.Controls.Add(lblHistoryList);

            // lblHistoryList
            lblHistoryList.Dock = DockStyle.Top;
            lblHistoryList.AutoSize = true;
            lblHistoryList.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblHistoryList.ForeColor = Color.FromArgb(61, 74, 87);
            lblHistoryList.Text = "";

            // -------------------------------------------------------------
            // RIGHT COLUMN
            // -------------------------------------------------------------
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.AutoSize = true;
            pnlRightColumn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRightColumn.Margin = new Padding(10, 0, 0, 0);
            pnlRightColumn.Controls.Add(pnlRightCard);

            // pnlRightCard
            pnlRightCard.Dock = DockStyle.Top;
            pnlRightCard.AutoSize = true;
            pnlRightCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRightCard.BackColor = Color.White;
            pnlRightCard.Padding = new Padding(18, 16, 18, 16);
            pnlRightCard.Controls.Add(tlpScreeningDecisionInputs);
            pnlRightCard.Controls.Add(pnlDivider);
            pnlRightCard.Controls.Add(pnlSimilarityCard);
            pnlRightCard.Controls.Add(pnlChecklist);
            pnlRightCard.Controls.Add(txtEditorNotes);
            pnlRightCard.Controls.Add(lblEditorNotesHeader);
            pnlRightCard.Controls.Add(pnlEditorRec);
            pnlRightCard.Controls.Add(pnlDecisionResult);
            pnlRightCard.Controls.Add(lblRightTitle);

            // lblRightTitle
            lblRightTitle.Dock = DockStyle.Top;
            lblRightTitle.AutoSize = true;
            lblRightTitle.UseMnemonic = false;
            lblRightTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRightTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblRightTitle.Margin = new Padding(0, 0, 0, 10);
            lblRightTitle.Text = "Kết quả sơ duyệt của Biên tập viên";

            // pnlEditorRec
            pnlEditorRec.Dock = DockStyle.Top;
            pnlEditorRec.AutoSize = true;
            pnlEditorRec.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlEditorRec.FlowDirection = FlowDirection.LeftToRight;
            pnlEditorRec.Margin = new Padding(0, 0, 0, 8);
            pnlEditorRec.Controls.Add(lblEditorRecHeader);
            pnlEditorRec.Controls.Add(lblEditorRecommendation);

            // lblEditorRecHeader
            lblEditorRecHeader.AutoSize = true;
            lblEditorRecHeader.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblEditorRecHeader.ForeColor = Color.FromArgb(61, 74, 87);
            lblEditorRecHeader.Margin = new Padding(0, 4, 10, 0);
            lblEditorRecHeader.Text = "Đề xuất:";

            // lblEditorRecommendation
            lblEditorRecommendation.AutoSize = true;
            lblEditorRecommendation.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblEditorRecommendation.BackColor = System.Drawing.Color.Transparent;
            lblEditorRecommendation.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblEditorRecommendation.Padding = new Padding(8, 3, 8, 3);
            lblEditorRecommendation.Text = "Đưa bài đi phản biện";

            // lblEditorNotesHeader
            lblEditorNotesHeader.Dock = DockStyle.Top;
            lblEditorNotesHeader.AutoSize = true;
            lblEditorNotesHeader.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblEditorNotesHeader.ForeColor = Color.FromArgb(61, 74, 87);
            lblEditorNotesHeader.Margin = new Padding(0, 8, 0, 4);
            lblEditorNotesHeader.Text = "Nhận xét:";

            // txtEditorNotes
            txtEditorNotes.Dock = DockStyle.Top;
            txtEditorNotes.Height = 72;
            txtEditorNotes.Multiline = true;
            txtEditorNotes.ReadOnly = true;
            txtEditorNotes.ScrollBars = ScrollBars.Vertical;
            txtEditorNotes.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtEditorNotes.BackColor = Color.FromArgb(248, 250, 252);
            txtEditorNotes.Margin = new Padding(0, 0, 0, 10);

            // pnlChecklist
            pnlChecklist.Dock = DockStyle.Top;
            pnlChecklist.AutoSize = true;
            pnlChecklist.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlChecklist.Padding = new Padding(0, 8, 0, 8);
            pnlChecklist.Controls.Add(chkAttachmentsReviewed);
            pnlChecklist.Controls.Add(chkOriginalFileReviewed);
            pnlChecklist.Controls.Add(chkMetadataReviewed);
            pnlChecklist.Controls.Add(lblChecklistHeader);

            // lblChecklistHeader
            lblChecklistHeader.Dock = DockStyle.Top;
            lblChecklistHeader.AutoSize = true;
            lblChecklistHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChecklistHeader.ForeColor = Color.FromArgb(61, 74, 87);
            lblChecklistHeader.Margin = new Padding(0, 0, 0, 6);
            lblChecklistHeader.Text = "Tiêu chí rà soát hồ sơ:";

            // chkMetadataReviewed
            chkMetadataReviewed.Dock = DockStyle.Top;
            chkMetadataReviewed.AutoSize = false;
            chkMetadataReviewed.Height = 38;
            chkMetadataReviewed.Appearance = Appearance.Button;
            chkMetadataReviewed.FlatStyle = FlatStyle.Flat;
            chkMetadataReviewed.FlatAppearance.BorderSize = 1;
            chkMetadataReviewed.FlatAppearance.BorderColor = QL_TapChi_WinForms.UI.Styles.UITheme.BorderColor;
            chkMetadataReviewed.BackColor = System.Drawing.Color.Transparent;
            chkMetadataReviewed.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            chkMetadataReviewed.TextAlign = ContentAlignment.MiddleLeft;
            chkMetadataReviewed.Padding = new Padding(10, 2, 10, 2);
            chkMetadataReviewed.Margin = new Padding(0, 2, 0, 4);
            chkMetadataReviewed.AutoCheck = false;
            chkMetadataReviewed.Cursor = Cursors.Default;
            chkMetadataReviewed.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chkMetadataReviewed.Text = "Đã kiểm tra thông tin bài báo";

            // chkOriginalFileReviewed
            chkOriginalFileReviewed.Dock = DockStyle.Top;
            chkOriginalFileReviewed.AutoSize = false;
            chkOriginalFileReviewed.Height = 38;
            chkOriginalFileReviewed.Appearance = Appearance.Button;
            chkOriginalFileReviewed.FlatStyle = FlatStyle.Flat;
            chkOriginalFileReviewed.FlatAppearance.BorderSize = 1;
            chkOriginalFileReviewed.FlatAppearance.BorderColor = QL_TapChi_WinForms.UI.Styles.UITheme.BorderColor;
            chkOriginalFileReviewed.BackColor = System.Drawing.Color.Transparent;
            chkOriginalFileReviewed.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            chkOriginalFileReviewed.TextAlign = ContentAlignment.MiddleLeft;
            chkOriginalFileReviewed.Padding = new Padding(10, 2, 10, 2);
            chkOriginalFileReviewed.Margin = new Padding(0, 2, 0, 4);
            chkOriginalFileReviewed.AutoCheck = false;
            chkOriginalFileReviewed.Cursor = Cursors.Default;
            chkOriginalFileReviewed.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chkOriginalFileReviewed.Text = "Đã kiểm tra bản thảo gốc";

            // chkAttachmentsReviewed
            chkAttachmentsReviewed.Dock = DockStyle.Top;
            chkAttachmentsReviewed.AutoSize = false;
            chkAttachmentsReviewed.Height = 38;
            chkAttachmentsReviewed.Appearance = Appearance.Button;
            chkAttachmentsReviewed.FlatStyle = FlatStyle.Flat;
            chkAttachmentsReviewed.FlatAppearance.BorderSize = 1;
            chkAttachmentsReviewed.FlatAppearance.BorderColor = QL_TapChi_WinForms.UI.Styles.UITheme.BorderColor;
            chkAttachmentsReviewed.BackColor = System.Drawing.Color.Transparent;
            chkAttachmentsReviewed.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            chkAttachmentsReviewed.TextAlign = ContentAlignment.MiddleLeft;
            chkAttachmentsReviewed.Padding = new Padding(10, 2, 10, 2);
            chkAttachmentsReviewed.Margin = new Padding(0, 2, 0, 4);
            chkAttachmentsReviewed.AutoCheck = false;
            chkAttachmentsReviewed.Cursor = Cursors.Default;
            chkAttachmentsReviewed.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            chkAttachmentsReviewed.Text = "Đã kiểm tra file kèm theo";

            // pnlSimilarityCard
            pnlSimilarityCard.Dock = DockStyle.Top;
            pnlSimilarityCard.AutoSize = true;
            pnlSimilarityCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSimilarityCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlSimilarityCard.Padding = new Padding(12);
            pnlSimilarityCard.Margin = new Padding(0, 8, 0, 10);
            pnlSimilarityCard.Controls.Add(lblSimilarityReport);
            pnlSimilarityCard.Controls.Add(lblSimilarityChecker);
            pnlSimilarityCard.Controls.Add(lblSimilarityPercent);
            pnlSimilarityCard.Controls.Add(lblSimilarityHeader);

            // lblSimilarityHeader
            lblSimilarityHeader.Dock = DockStyle.Top;
            lblSimilarityHeader.AutoSize = true;
            lblSimilarityHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSimilarityHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblSimilarityHeader.Margin = new Padding(0, 0, 0, 6);
            lblSimilarityHeader.Text = "Kết quả kiểm tra tương đồng:";

            // lblSimilarityPercent
            lblSimilarityPercent.Dock = DockStyle.Top;
            lblSimilarityPercent.AutoSize = true;
            lblSimilarityPercent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSimilarityPercent.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblSimilarityPercent.Margin = new Padding(0, 2, 0, 4);
            lblSimilarityPercent.Text = "• Tỷ lệ tương đồng: —";

            // lblSimilarityChecker
            lblSimilarityChecker.Dock = DockStyle.Top;
            lblSimilarityChecker.AutoSize = true;
            lblSimilarityChecker.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblSimilarityChecker.ForeColor = Color.FromArgb(61, 74, 87);
            lblSimilarityChecker.Margin = new Padding(0, 2, 0, 4);
            lblSimilarityChecker.Text = "• Công cụ: —";

            // lblSimilarityReport
            lblSimilarityReport.Dock = DockStyle.Top;
            lblSimilarityReport.AutoSize = true;
            lblSimilarityReport.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblSimilarityReport.ForeColor = Color.FromArgb(61, 74, 87);
            lblSimilarityReport.Margin = new Padding(0, 2, 0, 2);
            lblSimilarityReport.Text = "• File báo cáo: —";

            // pnlDivider
            pnlDivider.Dock = DockStyle.Top;
            pnlDivider.Height = 1;
            pnlDivider.BackColor = Color.FromArgb(225, 233, 241);
            pnlDivider.Margin = new Padding(0, 12, 0, 12);

            // lblDecisionHeader
            lblDecisionHeader.Dock = DockStyle.Top;
            lblDecisionHeader.AutoSize = true;
            lblDecisionHeader.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblDecisionHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblDecisionHeader.Margin = new Padding(0, 10, 0, 6);
            lblDecisionHeader.Text = "Quyết định của Tổng biên tập:";

            // Static decision section, editable in the Windows Forms Designer.
            tlpScreeningDecisionInputs.Name = "tlpScreeningDecisionInputs";
            tlpScreeningDecisionInputs.Dock = DockStyle.Top;
            tlpScreeningDecisionInputs.AutoSize = true;
            tlpScreeningDecisionInputs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpScreeningDecisionInputs.ColumnCount = 1;
            tlpScreeningDecisionInputs.RowCount = 4;
            tlpScreeningDecisionInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpScreeningDecisionInputs.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpScreeningDecisionInputs.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpScreeningDecisionInputs.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpScreeningDecisionInputs.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpScreeningDecisionInputs.Margin = Padding.Empty;
            tlpScreeningDecisionInputs.Controls.Add(lblDecisionHeader, 0, 0);
            tlpScreeningDecisionInputs.Controls.Add(pnlDecisionChoices, 0, 1);
            tlpScreeningDecisionInputs.Controls.Add(btnToggleReason, 0, 2);
            tlpScreeningDecisionInputs.Controls.Add(pnlReasonBox, 0, 3);

            pnlDecisionChoices.Name = "pnlDecisionChoices";
            pnlDecisionChoices.AccessibleName = "Quyết định của Tổng biên tập";
            pnlDecisionChoices.Dock = DockStyle.Fill;
            pnlDecisionChoices.AutoSize = true;
            pnlDecisionChoices.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlDecisionChoices.ColumnCount = 1;
            pnlDecisionChoices.RowCount = 4;
            pnlDecisionChoices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlDecisionChoices.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlDecisionChoices.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlDecisionChoices.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlDecisionChoices.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlDecisionChoices.Margin = new Padding(0, 4, 0, 8);
            pnlDecisionChoices.Controls.Add(radApproveReview, 0, 0);
            pnlDecisionChoices.Controls.Add(radReturnToEditor, 0, 1);
            pnlDecisionChoices.Controls.Add(radReject, 0, 2);
            pnlDecisionChoices.Controls.Add(radContinueVerification, 0, 3);

            radApproveReview.Name = "radApproveReview";
            radApproveReview.Tag = "ApproveReview";
            radApproveReview.Text = "Duyệt chuyển phản biện";
            radApproveReview.Dock = DockStyle.Top;
            radApproveReview.Font = new Font("Segoe UI", 11F);
            radApproveReview.Height = 40;
            radApproveReview.Padding = new Padding(8, 6, 8, 6);
            radApproveReview.Margin = new Padding(0, 0, 0, 4);
            radApproveReview.TabIndex = 0;
            radApproveReview.TabStop = true;
            radApproveReview.UseVisualStyleBackColor = true;

            radReturnToEditor.Name = "radReturnToEditor";
            radReturnToEditor.Tag = "ReturnToEditor";
            radReturnToEditor.Text = "Trả Biên tập viên kiểm tra lại";
            radReturnToEditor.Dock = DockStyle.Top;
            radReturnToEditor.Font = new Font("Segoe UI", 11F);
            radReturnToEditor.Height = 40;
            radReturnToEditor.Padding = new Padding(8, 6, 8, 6);
            radReturnToEditor.Margin = new Padding(0, 0, 0, 4);
            radReturnToEditor.TabIndex = 1;
            radReturnToEditor.TabStop = false;
            radReturnToEditor.UseVisualStyleBackColor = true;

            radReject.Name = "radReject";
            radReject.Tag = "Reject";
            radReject.Text = "Từ chối bản thảo";
            radReject.Dock = DockStyle.Top;
            radReject.Font = new Font("Segoe UI", 11F);
            radReject.Height = 40;
            radReject.Padding = new Padding(8, 6, 8, 6);
            radReject.Margin = new Padding(0, 0, 0, 4);
            radReject.TabIndex = 2;
            radReject.TabStop = false;
            radReject.UseVisualStyleBackColor = true;

            radContinueVerification.Name = "radContinueVerification";
            radContinueVerification.Tag = "ContinueVerification";
            radContinueVerification.Text = "Tạm dừng để kiểm tra thêm";
            radContinueVerification.Dock = DockStyle.Top;
            radContinueVerification.Font = new Font("Segoe UI", 11F);
            radContinueVerification.Height = 40;
            radContinueVerification.Padding = new Padding(8, 6, 8, 6);
            radContinueVerification.Margin = new Padding(0, 0, 0, 4);
            radContinueVerification.TabIndex = 3;
            radContinueVerification.TabStop = false;
            radContinueVerification.UseVisualStyleBackColor = true;

            // btnToggleReason
            btnToggleReason.Dock = DockStyle.Top;
            btnToggleReason.Size = new Size(220, 34);
            btnToggleReason.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            btnToggleReason.TextAlign = ContentAlignment.MiddleLeft;
            btnToggleReason.ForeColor = Color.FromArgb(29, 161, 242);
            btnToggleReason.Text = "+ Nhập lý do quyết định";
            btnToggleReason.UseVisualStyleBackColor = false;

            // pnlReasonBox
            pnlReasonBox.Dock = DockStyle.Top;
            pnlReasonBox.AutoSize = true;
            pnlReasonBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlReasonBox.Padding = new Padding(0, 6, 0, 8);
            pnlReasonBox.Visible = false;
            pnlReasonBox.Controls.Add(txtDecisionReason);
            pnlReasonBox.Controls.Add(lblReasonHeader);

            // lblReasonHeader
            lblReasonHeader.Dock = DockStyle.Top;
            lblReasonHeader.AutoSize = true;
            lblReasonHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReasonHeader.ForeColor = Color.FromArgb(61, 74, 87);
            lblReasonHeader.Margin = new Padding(0, 0, 0, 4);
            lblReasonHeader.Text = "Lý do của Tổng biên tập:";

            // txtDecisionReason
            txtDecisionReason.Dock = DockStyle.Top;
            txtDecisionReason.Height = 84;
            txtDecisionReason.Multiline = true;
            txtDecisionReason.ScrollBars = ScrollBars.Vertical;
            txtDecisionReason.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtDecisionReason.BackColor = Color.White;
            txtDecisionReason.Margin = new Padding(0, 4, 0, 6);

            // pnlDecisionResult
            pnlDecisionResult.Dock = DockStyle.Top;
            pnlDecisionResult.AutoSize = true;
            pnlDecisionResult.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlDecisionResult.BackColor = System.Drawing.Color.White;
            pnlDecisionResult.Padding = new Padding(14, 12, 14, 12);
            pnlDecisionResult.Margin = new Padding(0, 0, 0, 10);
            pnlDecisionResult.Visible = false;
            pnlDecisionResult.Controls.Add(txtDecisionResultReason);
            pnlDecisionResult.Controls.Add(lblDecisionResultReasonHeader);
            pnlDecisionResult.Controls.Add(lblDecisionOutcome);

            // lblDecisionOutcome
            lblDecisionOutcome.Dock = DockStyle.Top;
            lblDecisionOutcome.AutoSize = true;
            lblDecisionOutcome.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDecisionOutcome.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblDecisionOutcome.Margin = new Padding(0, 0, 0, 4);
            lblDecisionOutcome.Text = "";

            // lblDecisionResultReasonHeader
            lblDecisionResultReasonHeader.Dock = DockStyle.Top;
            lblDecisionResultReasonHeader.AutoSize = true;
            lblDecisionResultReasonHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDecisionResultReasonHeader.ForeColor = Color.FromArgb(55, 65, 81);
            lblDecisionResultReasonHeader.Margin = new Padding(0, 6, 0, 4);
            lblDecisionResultReasonHeader.Text = "Lý do của Tổng biên tập:";

            // txtDecisionResultReason
            txtDecisionResultReason.Dock = DockStyle.Top;
            txtDecisionResultReason.Height = 88;
            txtDecisionResultReason.Multiline = true;
            txtDecisionResultReason.ReadOnly = true;
            txtDecisionResultReason.WordWrap = true;
            txtDecisionResultReason.ScrollBars = ScrollBars.Vertical;
            txtDecisionResultReason.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtDecisionResultReason.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtDecisionResultReason.ForeColor = Color.FromArgb(22, 32, 43);
            txtDecisionResultReason.BorderStyle = BorderStyle.None;
            txtDecisionResultReason.Margin = new Padding(0, 2, 0, 0);

            // -------------------------------------------------------------
            // Form Setup
            // -------------------------------------------------------------
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 760);
            MinimumSize = new Size(980, 580);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tổng biên tập duyệt hồ sơ sơ duyệt";

            Controls.Add(pnlScrollContainer);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);

            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlHeaderTop.ResumeLayout(false);
            pnlHeaderTop.PerformLayout();
            pnlError.ResumeLayout(false);
            pnlError.PerformLayout();
            pnlScrollContainer.ResumeLayout(false);
            pnlScrollContainer.PerformLayout();
            tblContent.ResumeLayout(false);
            tblContent.PerformLayout();
            pnlLeftColumn.ResumeLayout(false);
            pnlLeftColumn.PerformLayout();
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            pnlFileActions.ResumeLayout(false);
            pnlAbstractBox.ResumeLayout(false);
            pnlAbstractBox.PerformLayout();
            pnlAbstractHeader.ResumeLayout(false);
            pnlCoauthorsBox.ResumeLayout(false);
            pnlCoauthorsBox.PerformLayout();
            pnlCoauthorsContent.ResumeLayout(false);
            pnlCoauthorsContent.PerformLayout();
            pnlHistoryBox.ResumeLayout(false);
            pnlHistoryBox.PerformLayout();
            pnlHistoryContent.ResumeLayout(false);
            pnlHistoryContent.PerformLayout();
            pnlRightColumn.ResumeLayout(false);
            pnlRightColumn.PerformLayout();
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            tlpScreeningDecisionInputs.ResumeLayout(false);
            tlpScreeningDecisionInputs.PerformLayout();
            pnlDecisionChoices.ResumeLayout(false);
            pnlDecisionChoices.PerformLayout();
            pnlEditorRec.ResumeLayout(false);
            pnlEditorRec.PerformLayout();
            pnlChecklist.ResumeLayout(false);
            pnlChecklist.PerformLayout();
            pnlSimilarityCard.ResumeLayout(false);
            pnlSimilarityCard.PerformLayout();
            pnlReasonBox.ResumeLayout(false);
            pnlReasonBox.PerformLayout();
            pnlDecisionResult.ResumeLayout(false);
            pnlDecisionResult.PerformLayout();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
