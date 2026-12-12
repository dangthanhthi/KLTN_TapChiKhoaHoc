namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmChiTietBaiBao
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
            pnlTop = new Panel();
            flpMeta = new FlowLayoutPanel();
            lblAuthor = new Label();
            lblCategory = new Label();
            lblDoi = new Label();
            lblTitleEn = new Label();
            lblTitleVn = new Label();
            lblCode = new Label();
            lblStatusBadge = new Label();
            stepper = new QL_TapChi_WinForms.UI.Components.WorkflowStepperControl();
            pnlActions = new Panel();
            flpActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnCheckPlagiarism = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnPreRevision = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnApproveInitial = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnAssignNewReviewer = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnReviewer3 = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnRequestRevision = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnAccept = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnSendToGalley = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnSendProof = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnReject = new QL_TapChi_WinForms.UI.Components.ModernButton();
            _reloadDossier = new QL_TapChi_WinForms.UI.Components.ModernButton();
            _closeDossier = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlDossierFooter = new Panel();
            _btnCompareReviews = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlHintBanner = new Panel();
            lblActionHint = new Label();
            tabDetails = new TabControl();
            tabContent = new TabPage();
            dgvFiles = new DataGridView();
            btnUploadNewRevision = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnPreviewFile = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnDownloadFile = new QL_TapChi_WinForms.UI.Components.ModernButton();
            lblFilesHead = new Label();
            txtKeywords = new TextBox();
            lblKwHead = new Label();
            txtAbstract = new TextBox();
            lblAbstractHead = new Label();
            tabReview = new TabPage();
            dgvReviewers = new DataGridView();
            pnlReviewTop = new Panel();
            btnAssignPbTab = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnViewScore = new QL_TapChi_WinForms.UI.Components.ModernButton();
            lblReviewList = new Label();
            tabHistory = new TabPage();
            dgvHistory = new DataGridView();
            tabPublish = new TabPage();
            btnPublish = new QL_TapChi_WinForms.UI.Components.ModernButton();
            txtDoi = new TextBox();
            lblDoiInput = new Label();
            numPageEnd = new NumericUpDown();
            lblPageEnd = new Label();
            numPageStart = new NumericUpDown();
            lblPageStart = new Label();
            cboIssues = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            lblIssueSelect = new Label();
            lblPubTitle = new Label();
            pnlTop.SuspendLayout();
            flpMeta.SuspendLayout();
            pnlActions.SuspendLayout();
            flpActions.SuspendLayout();
            pnlHintBanner.SuspendLayout();
            tabDetails.SuspendLayout();
            tabContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            tabReview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReviewers).BeginInit();
            pnlReviewTop.SuspendLayout();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            tabPublish.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPageEnd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPageStart).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(flpMeta);
            pnlTop.Controls.Add(lblTitleEn);
            pnlTop.Controls.Add(lblTitleVn);
            pnlTop.Controls.Add(lblCode);
            pnlTop.Controls.Add(lblStatusBadge);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(24, 8, 24, 8);
            pnlTop.Size = new Size(1497, 116);
            pnlTop.TabIndex = 0;
            // 
            // flpMeta
            // 
            flpMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpMeta.BackColor = Color.Transparent;
            flpMeta.Controls.Add(lblAuthor);
            flpMeta.Controls.Add(lblCategory);
            flpMeta.Controls.Add(lblDoi);
            flpMeta.Location = new Point(390, 8);
            flpMeta.Margin = new Padding(3, 4, 3, 4);
            flpMeta.Name = "flpMeta";
            flpMeta.Size = new Size(1083, 28);
            flpMeta.TabIndex = 4;
            flpMeta.WrapContents = false;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAuthor.ForeColor = Color.FromArgb(15, 23, 42);
            lblAuthor.Location = new Point(0, 4);
            lblAuthor.Margin = new Padding(0, 4, 18, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(61, 20);
            lblAuthor.TabIndex = 0;
            lblAuthor.Text = "Tác giả:";
            lblAuthor.UseMnemonic = false;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F);
            lblCategory.ForeColor = Color.FromArgb(100, 116, 139);
            lblCategory.Location = new Point(79, 4);
            lblCategory.Margin = new Padding(0, 4, 18, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(56, 20);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Ngành:";
            lblCategory.UseMnemonic = false;
            // 
            // lblDoi
            // 
            lblDoi.AutoSize = true;
            lblDoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoi.ForeColor = Color.FromArgb(2, 132, 199);
            lblDoi.Location = new Point(153, 4);
            lblDoi.Margin = new Padding(0, 4, 0, 0);
            lblDoi.Name = "lblDoi";
            lblDoi.Size = new Size(40, 20);
            lblDoi.TabIndex = 2;
            lblDoi.Text = "DOI:";
            lblDoi.UseMnemonic = false;
            // 
            // lblTitleEn
            // 
            lblTitleEn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitleEn.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblTitleEn.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleEn.Location = new Point(24, 86);
            lblTitleEn.Name = "lblTitleEn";
            lblTitleEn.Size = new Size(1449, 24);
            lblTitleEn.TabIndex = 3;
            lblTitleEn.Text = "English Title";
            lblTitleEn.UseMnemonic = false;
            // 
            // lblTitleVn
            // 
            lblTitleVn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitleVn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTitleVn.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitleVn.Location = new Point(24, 46);
            lblTitleVn.Name = "lblTitleVn";
            lblTitleVn.Size = new Size(1449, 38);
            lblTitleVn.TabIndex = 2;
            lblTitleVn.Text = "Tiêu đề tiếng Việt";
            lblTitleVn.UseMnemonic = false;
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCode.ForeColor = Color.FromArgb(2, 132, 199);
            lblCode.Location = new Point(185, 12);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(181, 21);
            lblCode.TabIndex = 1;
            lblCode.Text = "Mã bản thảo: JST-0000";
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusBadge.Location = new Point(24, 8);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(150, 30);
            lblStatusBadge.TabIndex = 0;
            lblStatusBadge.Text = "TRẠNG THÁI";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // stepper
            // 
            stepper.BackColor = Color.FromArgb(248, 250, 252);
            stepper.CurrentStatus = "Chờ sơ duyệt";
            stepper.Dock = DockStyle.Top;
            stepper.Location = new Point(0, 116);
            stepper.Margin = new Padding(3, 4, 3, 4);
            stepper.Name = "stepper";
            stepper.Padding = new Padding(16, 6, 16, 6);
            stepper.Size = new Size(1497, 100);
            stepper.TabIndex = 1;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.Controls.Add(flpActions);
            pnlActions.Controls.Add(pnlHintBanner);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 192);
            pnlActions.Margin = new Padding(3, 4, 3, 4);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(24, 6, 24, 6);
            pnlActions.Size = new Size(1497, 98);
            pnlActions.TabIndex = 2;
            // 
            // flpActions
            // 
            flpActions.BackColor = Color.Transparent;
            flpActions.Controls.Add(btnCheckPlagiarism);
            flpActions.Controls.Add(btnPreRevision);
            flpActions.Controls.Add(btnApproveInitial);
            flpActions.Controls.Add(btnAssignNewReviewer);
            flpActions.Controls.Add(btnReviewer3);
            flpActions.Controls.Add(btnRequestRevision);
            flpActions.Controls.Add(btnAccept);
            flpActions.Controls.Add(btnSendToGalley);
            flpActions.Controls.Add(btnSendProof);
            flpActions.Controls.Add(btnReject);

            flpActions.Controls.Add(_reloadDossier);
            flpActions.Dock = DockStyle.Bottom;
            flpActions.Location = new Point(24, 46);
            flpActions.Margin = new Padding(3, 4, 3, 4);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(0, 4, 0, 4);
            flpActions.Size = new Size(1449, 46);
            flpActions.TabIndex = 1;
            flpActions.WrapContents = true;
            // 
            // btnCheckPlagiarism
            // 
            btnCheckPlagiarism.AutoSize = true;
            btnCheckPlagiarism.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCheckPlagiarism.BackColor = Color.Transparent;
            btnCheckPlagiarism.BorderColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnCheckPlagiarism.BorderRadius = 5;
            btnCheckPlagiarism.FlatStyle = FlatStyle.Flat;
            btnCheckPlagiarism.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckPlagiarism.ForeColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnCheckPlagiarism.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btnCheckPlagiarism.Location = new Point(0, 2);
            btnCheckPlagiarism.Margin = new Padding(0, 0, 8, 0);
            btnCheckPlagiarism.Name = "btnCheckPlagiarism";
            btnCheckPlagiarism.NormalColor = System.Drawing.Color.White;
            btnCheckPlagiarism.Padding = new Padding(12, 0, 12, 0);
            btnCheckPlagiarism.PressedColor = Color.FromArgb(10, 45, 90);
            btnCheckPlagiarism.Size = new Size(168, 36);
            btnCheckPlagiarism.TabIndex = 0;
            btnCheckPlagiarism.Text = "Kiểm tra độ tương đồng";
            btnCheckPlagiarism.UseVisualStyleBackColor = true;
            // 
            // btnPreRevision
            // 
            btnPreRevision.AutoSize = true;
            btnPreRevision.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPreRevision.BackColor = Color.Transparent;
            btnPreRevision.BorderColor = Color.FromArgb(186, 230, 253);
            btnPreRevision.BorderRadius = 5;
            btnPreRevision.FlatStyle = FlatStyle.Flat;
            btnPreRevision.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPreRevision.ForeColor = Color.FromArgb(15, 23, 42);
            btnPreRevision.HoverColor = Color.FromArgb(224, 242, 254);
            btnPreRevision.Location = new Point(166, 2);
            btnPreRevision.Margin = new Padding(0, 0, 8, 0);
            btnPreRevision.Name = "btnPreRevision";
            btnPreRevision.NormalColor = Color.FromArgb(240, 249, 255);
            btnPreRevision.Padding = new Padding(12, 0, 12, 0);
            btnPreRevision.PressedColor = Color.FromArgb(10, 45, 90);
            btnPreRevision.Size = new Size(138, 36);
            btnPreRevision.TabIndex = 1;
            btnPreRevision.Text = "Sửa hình thức";
            btnPreRevision.UseVisualStyleBackColor = true;
            // 
            // btnApproveInitial
            // 
            btnApproveInitial.AutoSize = true;
            btnApproveInitial.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnApproveInitial.BackColor = Color.Transparent;
            btnApproveInitial.BorderColor = Color.Transparent;
            btnApproveInitial.BorderRadius = 5;
            btnApproveInitial.FlatStyle = FlatStyle.Flat;
            btnApproveInitial.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnApproveInitial.ForeColor = Color.White;
            btnApproveInitial.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btnApproveInitial.Location = new Point(302, 2);
            btnApproveInitial.Margin = new Padding(0, 0, 18, 0);
            btnApproveInitial.Name = "btnApproveInitial";
            btnApproveInitial.NormalColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnApproveInitial.Padding = new Padding(12, 0, 12, 0);
            btnApproveInitial.PressedColor = Color.FromArgb(10, 45, 90);
            btnApproveInitial.Size = new Size(135, 36);
            btnApproveInitial.TabIndex = 2;
            btnApproveInitial.Text = "Duyệt sơ bộ";
            btnApproveInitial.UseVisualStyleBackColor = true;
            // 
            // btnAssignNewReviewer
            // 
            btnAssignNewReviewer.AutoSize = true;
            btnAssignNewReviewer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAssignNewReviewer.BackColor = Color.Transparent;
            btnAssignNewReviewer.BorderColor = Color.Transparent;
            btnAssignNewReviewer.BorderRadius = 5;
            btnAssignNewReviewer.FlatStyle = FlatStyle.Flat;
            btnAssignNewReviewer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAssignNewReviewer.ForeColor = Color.White;
            btnAssignNewReviewer.HoverColor = Color.FromArgb(10, 116, 183);
            btnAssignNewReviewer.Location = new Point(445, 2);
            btnAssignNewReviewer.Margin = new Padding(0, 0, 8, 0);
            btnAssignNewReviewer.Name = "btnAssignNewReviewer";
            btnAssignNewReviewer.NormalColor = Color.FromArgb(29, 161, 242);
            btnAssignNewReviewer.Padding = new Padding(12, 0, 12, 0);
            btnAssignNewReviewer.PressedColor = Color.FromArgb(10, 45, 90);
            btnAssignNewReviewer.Size = new Size(156, 36);
            btnAssignNewReviewer.TabIndex = 3;
            btnAssignNewReviewer.Text = "Giao phản biện";
            btnAssignNewReviewer.UseVisualStyleBackColor = true;
            // 
            // btnReviewer3
            // 
            btnReviewer3.AutoSize = true;
            btnReviewer3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReviewer3.BackColor = Color.Transparent;
            btnReviewer3.BorderColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnReviewer3.BorderRadius = 5;
            btnReviewer3.FlatStyle = FlatStyle.Flat;
            btnReviewer3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReviewer3.ForeColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnReviewer3.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btnReviewer3.Location = new Point(599, 2);
            btnReviewer3.Margin = new Padding(0, 0, 18, 0);
            btnReviewer3.Name = "btnReviewer3";
            btnReviewer3.NormalColor = System.Drawing.Color.White;
            btnReviewer3.Padding = new Padding(12, 0, 12, 0);
            btnReviewer3.PressedColor = Color.FromArgb(10, 45, 90);
            btnReviewer3.Size = new Size(165, 36);
            btnReviewer3.TabIndex = 4;
            btnReviewer3.Text = "Mời phản biện 3";
            btnReviewer3.UseVisualStyleBackColor = true;
            // 
            // btnRequestRevision
            // 
            btnRequestRevision.AutoSize = true;
            btnRequestRevision.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRequestRevision.BackColor = Color.Transparent;
            btnRequestRevision.BorderColor = Color.FromArgb(186, 230, 253);
            btnRequestRevision.BorderRadius = 5;
            btnRequestRevision.FlatStyle = FlatStyle.Flat;
            btnRequestRevision.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRequestRevision.ForeColor = Color.FromArgb(15, 23, 42);
            btnRequestRevision.HoverColor = Color.FromArgb(224, 242, 254);
            btnRequestRevision.Location = new Point(770, 2);
            btnRequestRevision.Margin = new Padding(0, 0, 8, 0);
            btnRequestRevision.Name = "btnRequestRevision";
            btnRequestRevision.NormalColor = Color.FromArgb(240, 249, 255);
            btnRequestRevision.Padding = new Padding(12, 0, 12, 0);
            btnRequestRevision.PressedColor = Color.FromArgb(10, 45, 90);
            btnRequestRevision.Size = new Size(135, 36);
            btnRequestRevision.TabIndex = 5;
            btnRequestRevision.Text = "Yêu cầu sửa";
            btnRequestRevision.UseVisualStyleBackColor = true;
            // 
            // btnAccept
            // 
            btnAccept.AutoSize = true;
            btnAccept.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAccept.BackColor = Color.Transparent;
            btnAccept.BorderColor = Color.Transparent;
            btnAccept.BorderRadius = 5;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAccept.ForeColor = Color.White;
            btnAccept.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btnAccept.Location = new Point(900, 2);
            btnAccept.Margin = new Padding(0, 0, 18, 0);
            btnAccept.Name = "btnAccept";
            btnAccept.NormalColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnAccept.Padding = new Padding(12, 0, 12, 0);
            btnAccept.PressedColor = Color.FromArgb(10, 45, 90);
            btnAccept.Size = new Size(165, 36);
            btnAccept.TabIndex = 6;
            btnAccept.Text = "Chấp nhận đăng";
            btnAccept.UseVisualStyleBackColor = true;
            // 
            // btnSendToGalley
            // 
            btnSendToGalley.AutoSize = true;
            btnSendToGalley.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSendToGalley.BackColor = Color.Transparent;
            btnSendToGalley.BorderColor = Color.FromArgb(186, 230, 253);
            btnSendToGalley.BorderRadius = 5;
            btnSendToGalley.FlatStyle = FlatStyle.Flat;
            btnSendToGalley.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSendToGalley.ForeColor = Color.FromArgb(15, 23, 42);
            btnSendToGalley.HoverColor = Color.FromArgb(224, 242, 254);
            btnSendToGalley.Location = new Point(1071, 2);
            btnSendToGalley.Margin = new Padding(0, 0, 8, 0);
            btnSendToGalley.Name = "btnSendToGalley";
            btnSendToGalley.NormalColor = Color.FromArgb(240, 249, 255);
            btnSendToGalley.Padding = new Padding(12, 0, 12, 0);
            btnSendToGalley.PressedColor = Color.FromArgb(10, 45, 90);
            btnSendToGalley.Size = new Size(110, 36);
            btnSendToGalley.TabIndex = 7;
            btnSendToGalley.Text = "Chế bản";
            btnSendToGalley.UseVisualStyleBackColor = true;
            // 
            // btnSendProof
            // 
            btnSendProof.AutoSize = true;
            btnSendProof.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSendProof.BackColor = Color.Transparent;
            btnSendProof.BorderColor = Color.FromArgb(186, 230, 253);
            btnSendProof.BorderRadius = 5;
            btnSendProof.FlatStyle = FlatStyle.Flat;
            btnSendProof.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSendProof.ForeColor = Color.FromArgb(15, 23, 42);
            btnSendProof.HoverColor = Color.FromArgb(224, 242, 254);
            btnSendProof.Location = new Point(1178, 2);
            btnSendProof.Margin = new Padding(0, 0, 18, 0);
            btnSendProof.Name = "btnSendProof";
            btnSendProof.NormalColor = Color.FromArgb(240, 249, 255);
            btnSendProof.Padding = new Padding(12, 0, 12, 0);
            btnSendProof.PressedColor = Color.FromArgb(10, 45, 90);
            btnSendProof.Size = new Size(120, 36);
            btnSendProof.TabIndex = 8;
            btnSendProof.Text = "Gửi in thử";
            btnSendProof.UseVisualStyleBackColor = true;
            // 
            // btnReject
            // 
            btnReject.AutoSize = true;
            btnReject.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReject.BackColor = Color.Transparent;
            btnReject.BorderColor = Color.FromArgb(254, 202, 202);
            btnReject.BorderRadius = 5;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReject.ForeColor = Color.FromArgb(239, 68, 68);
            btnReject.HoverColor = Color.FromArgb(254, 202, 202);
            btnReject.Location = new Point(1306, 2);
            btnReject.Margin = new Padding(0);
            btnReject.Name = "btnReject";
            btnReject.NormalColor = Color.FromArgb(254, 242, 242);
            btnReject.Padding = new Padding(12, 0, 12, 0);
            btnReject.PressedColor = Color.FromArgb(254, 202, 202);
            btnReject.Size = new Size(130, 36);
            btnReject.TabIndex = 9;
            btnReject.Text = "Từ chối bài";
            btnReject.UseVisualStyleBackColor = true;
            // 
            // pnlHintBanner
            // 
            pnlHintBanner.BackColor = Color.FromArgb(240, 249, 255);
            pnlHintBanner.Controls.Add(lblActionHint);
            pnlHintBanner.Dock = DockStyle.Top;
            pnlHintBanner.Location = new Point(24, 6);
            pnlHintBanner.Margin = new Padding(3, 4, 3, 4);
            pnlHintBanner.Name = "pnlHintBanner";
            pnlHintBanner.Padding = new Padding(14, 6, 14, 6);
            pnlHintBanner.Size = new Size(1449, 36);
            pnlHintBanner.TabIndex = 0;
            // 
            // lblActionHint
            // 
            lblActionHint.Dock = DockStyle.Fill;
            lblActionHint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblActionHint.ForeColor = Color.FromArgb(3, 105, 161);
            lblActionHint.Location = new Point(14, 6);
            lblActionHint.Name = "lblActionHint";
            lblActionHint.Size = new Size(1421, 24);
            lblActionHint.TabIndex = 0;
            lblActionHint.Text = "Đang tải tiến độ xử lý bài báo...";
            lblActionHint.TextAlign = ContentAlignment.MiddleLeft;
            lblActionHint.UseMnemonic = false;
            // 
            // tabDetails
            // 
            tabDetails.Controls.Add(tabContent);
            tabDetails.Controls.Add(tabReview);
            tabDetails.Controls.Add(tabPublish);
            tabDetails.Dock = DockStyle.Fill;
            tabDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabDetails.Location = new Point(0, 286);
            tabDetails.Margin = new Padding(3, 4, 3, 4);
            tabDetails.Name = "tabDetails";
            tabDetails.Padding = new Point(16, 8);
            tabDetails.SelectedIndex = 0;
            tabDetails.Size = new Size(1497, 674);
            tabDetails.TabIndex = 3;
            // 
            // tabContent
            // 
            tabContent.AutoScroll = true;
            tabContent.BackColor = Color.White;
            tabContent.Controls.Add(dgvFiles);
            tabContent.Controls.Add(btnUploadNewRevision);
            tabContent.Controls.Add(btnPreviewFile);
            tabContent.Controls.Add(btnDownloadFile);
            tabContent.Controls.Add(lblFilesHead);
            tabContent.Controls.Add(txtKeywords);
            tabContent.Controls.Add(lblKwHead);
            tabContent.Controls.Add(txtAbstract);
            tabContent.Controls.Add(lblAbstractHead);
            tabContent.Font = new Font("Segoe UI", 9F);
            tabContent.Location = new Point(4, 39);
            tabContent.Margin = new Padding(3, 4, 3, 4);
            tabContent.Name = "tabContent";
            tabContent.Padding = new Padding(20, 10, 20, 10);
            tabContent.Size = new Size(1489, 631);
            tabContent.TabIndex = 0;
            tabContent.Text = "Nội dung và file";
            // 
            // dgvFiles
            // 
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFiles.BackgroundColor = Color.White;
            dgvFiles.BorderStyle = BorderStyle.None;
            dgvFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFiles.Location = new Point(20, 146);
            dgvFiles.Margin = new Padding(3, 4, 3, 4);
            dgvFiles.Name = "dgvFiles";
            dgvFiles.ReadOnly = true;
            dgvFiles.RowHeadersVisible = false;
            dgvFiles.RowHeadersWidth = 51;
            dgvFiles.Size = new Size(1449, 480);
            dgvFiles.TabIndex = 6;
            // 
            // btnUploadNewRevision
            // 
            btnUploadNewRevision.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUploadNewRevision.AutoSize = true;
            btnUploadNewRevision.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUploadNewRevision.BackColor = Color.Transparent;
            btnUploadNewRevision.BorderColor = Color.FromArgb(186, 230, 253);
            btnUploadNewRevision.BorderRadius = 5;
            btnUploadNewRevision.FlatStyle = FlatStyle.Flat;
            btnUploadNewRevision.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUploadNewRevision.ForeColor = Color.FromArgb(3, 105, 161);
            btnUploadNewRevision.HoverColor = Color.FromArgb(224, 242, 254);
            btnUploadNewRevision.Location = new Point(743, 104);
            btnUploadNewRevision.Margin = new Padding(3, 4, 3, 4);
            btnUploadNewRevision.Name = "btnUploadNewRevision";
            btnUploadNewRevision.NormalColor = Color.FromArgb(240, 249, 255);
            btnUploadNewRevision.Padding = new Padding(14, 0, 14, 0);
            btnUploadNewRevision.PressedColor = Color.FromArgb(10, 45, 90);
            btnUploadNewRevision.Size = new Size(270, 36);
            btnUploadNewRevision.TabIndex = 6;
            btnUploadNewRevision.Text = "Tiếp nhận bản sửa đổi";
            btnUploadNewRevision.UseVisualStyleBackColor = true;
            // 
            // btnPreviewFile
            // 
            btnPreviewFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPreviewFile.AutoSize = true;
            btnPreviewFile.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPreviewFile.BackColor = Color.Transparent;
            btnPreviewFile.BorderColor = Color.FromArgb(186, 230, 253);
            btnPreviewFile.BorderRadius = 5;
            btnPreviewFile.FlatStyle = FlatStyle.Flat;
            btnPreviewFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPreviewFile.ForeColor = Color.FromArgb(3, 105, 161);
            btnPreviewFile.HoverColor = Color.FromArgb(224, 242, 254);
            btnPreviewFile.Location = new Point(1212, 104);
            btnPreviewFile.Margin = new Padding(3, 4, 3, 4);
            btnPreviewFile.Name = "btnPreviewFile";
            btnPreviewFile.NormalColor = Color.FromArgb(240, 249, 255);
            btnPreviewFile.Padding = new Padding(14, 0, 14, 0);
            btnPreviewFile.PressedColor = Color.FromArgb(10, 45, 90);
            btnPreviewFile.Size = new Size(200, 36);
            btnPreviewFile.TabIndex = 5;
            btnPreviewFile.Text = "Mở file đã chọn";
            btnPreviewFile.UseVisualStyleBackColor = true;
            // 
            // btnDownloadFile
            // 
            btnDownloadFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDownloadFile.AutoSize = true;
            btnDownloadFile.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDownloadFile.BackColor = Color.Transparent;
            btnDownloadFile.BorderColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnDownloadFile.BorderRadius = 5;
            btnDownloadFile.FlatStyle = FlatStyle.Flat;
            btnDownloadFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDownloadFile.ForeColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnDownloadFile.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btnDownloadFile.Location = new Point(1059, 104);
            btnDownloadFile.Margin = new Padding(3, 4, 3, 4);
            btnDownloadFile.Name = "btnDownloadFile";
            btnDownloadFile.NormalColor = System.Drawing.Color.White;
            btnDownloadFile.Padding = new Padding(14, 0, 14, 0);
            btnDownloadFile.PressedColor = Color.FromArgb(10, 45, 90);
            btnDownloadFile.Size = new Size(155, 36);
            btnDownloadFile.TabIndex = 7;
            btnDownloadFile.Text = "Tải file về máy";
            btnDownloadFile.UseVisualStyleBackColor = true;
            // 
            // lblFilesHead
            // 
            lblFilesHead.AutoSize = true;
            lblFilesHead.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFilesHead.ForeColor = Color.FromArgb(100, 116, 139);
            lblFilesHead.Location = new Point(20, 108);
            lblFilesHead.Name = "lblFilesHead";
            lblFilesHead.Size = new Size(193, 19);
            lblFilesHead.TabIndex = 4;
            lblFilesHead.Text = "Danh sách file đính kèm:";
            lblFilesHead.UseMnemonic = false;
            // 
            // txtKeywords
            // 
            txtKeywords.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeywords.BackColor = Color.FromArgb(248, 250, 252);
            txtKeywords.Font = new Font("Segoe UI", 9F);
            txtKeywords.Location = new Point(88, 72);
            txtKeywords.Margin = new Padding(3, 4, 3, 4);
            txtKeywords.Name = "txtKeywords";
            txtKeywords.ReadOnly = true;
            txtKeywords.Size = new Size(1381, 27);
            txtKeywords.TabIndex = 3;
            // 
            // lblKwHead
            // 
            lblKwHead.AutoSize = true;
            lblKwHead.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKwHead.ForeColor = Color.FromArgb(100, 116, 139);
            lblKwHead.Location = new Point(20, 76);
            lblKwHead.Name = "lblKwHead";
            lblKwHead.Size = new Size(67, 19);
            lblKwHead.TabIndex = 2;
            lblKwHead.Text = "Từ khóa:";
            lblKwHead.UseMnemonic = false;
            // 
            // txtAbstract
            // 
            txtAbstract.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAbstract.BackColor = Color.FromArgb(248, 250, 252);
            txtAbstract.Font = new Font("Segoe UI", 9F);
            txtAbstract.Location = new Point(20, 26);
            txtAbstract.Margin = new Padding(3, 4, 3, 4);
            txtAbstract.Multiline = true;
            txtAbstract.Name = "txtAbstract";
            txtAbstract.ReadOnly = true;
            txtAbstract.ScrollBars = ScrollBars.Vertical;
            txtAbstract.Size = new Size(1449, 44);
            txtAbstract.TabIndex = 1;
            // 
            // lblAbstractHead
            // 
            lblAbstractHead.AutoSize = true;
            lblAbstractHead.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAbstractHead.ForeColor = Color.FromArgb(100, 116, 139);
            lblAbstractHead.Location = new Point(20, 7);
            lblAbstractHead.Name = "lblAbstractHead";
            lblAbstractHead.Size = new Size(127, 19);
            lblAbstractHead.TabIndex = 0;
            lblAbstractHead.Text = "Tóm tắt bản thảo:";
            lblAbstractHead.UseMnemonic = false;
            // 
            // tabReview
            // 
            tabReview.BackColor = Color.White;
            tabReview.Controls.Add(dgvReviewers);
            tabReview.Controls.Add(pnlReviewTop);
            tabReview.Font = new Font("Segoe UI", 9F);
            tabReview.Location = new Point(4, 39);
            tabReview.Margin = new Padding(3, 5, 3, 5);
            tabReview.Name = "tabReview";
            tabReview.Padding = new Padding(20, 16, 20, 16);
            tabReview.Size = new Size(1444, 631);
            tabReview.TabIndex = 1;
            tabReview.Text = "Phản biện";
            // 
            // dgvReviewers
            // 
            dgvReviewers.AllowUserToAddRows = false;
            dgvReviewers.AllowUserToDeleteRows = false;
            dgvReviewers.BackgroundColor = Color.White;
            dgvReviewers.BorderStyle = BorderStyle.None;
            dgvReviewers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviewers.Dock = DockStyle.Fill;
            dgvReviewers.Location = new Point(26, 115);
            dgvReviewers.Margin = new Padding(3, 5, 3, 5);
            dgvReviewers.Name = "dgvReviewers";
            dgvReviewers.ReadOnly = true;
            dgvReviewers.RowHeadersVisible = false;
            dgvReviewers.RowHeadersWidth = 51;
            dgvReviewers.Size = new Size(1392, 480);
            dgvReviewers.TabIndex = 1;
            // 
            // pnlReviewTop
            // 
            pnlReviewTop.Controls.Add(btnAssignPbTab);

            pnlReviewTop.Controls.Add(_btnCompareReviews);
            pnlReviewTop.Controls.Add(btnViewScore);
            pnlReviewTop.Controls.Add(lblReviewList);
            pnlReviewTop.Dock = DockStyle.Top;
            pnlReviewTop.Location = new Point(26, 36);
            pnlReviewTop.Margin = new Padding(3, 5, 3, 5);
            pnlReviewTop.Name = "pnlReviewTop";
            pnlReviewTop.Size = new Size(1392, 79);
            pnlReviewTop.TabIndex = 0;
            // 
            // btnAssignPbTab
            // 
            btnAssignPbTab.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAssignPbTab.AutoSize = true;
            btnAssignPbTab.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAssignPbTab.BackColor = Color.Transparent;
            btnAssignPbTab.BorderColor = Color.Transparent;
            btnAssignPbTab.BorderRadius = 5;
            btnAssignPbTab.FlatStyle = FlatStyle.Flat;
            btnAssignPbTab.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAssignPbTab.ForeColor = Color.White;
            btnAssignPbTab.HoverColor = Color.FromArgb(10, 116, 183);
            btnAssignPbTab.Location = new Point(902, 11);
            btnAssignPbTab.Margin = new Padding(3, 5, 3, 5);
            btnAssignPbTab.Name = "btnAssignPbTab";
            btnAssignPbTab.NormalColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnAssignPbTab.Padding = new Padding(18, 0, 18, 0);
            btnAssignPbTab.PressedColor = Color.FromArgb(10, 45, 90);
            btnAssignPbTab.Size = new Size(175, 36);
            btnAssignPbTab.TabIndex = 2;
            btnAssignPbTab.Text = "Theo dõi phản biện";
            btnAssignPbTab.UseVisualStyleBackColor = true;
            // 
            // btnViewScore
            // 
            btnViewScore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewScore.AutoSize = true;
            btnViewScore.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnViewScore.BackColor = Color.Transparent;
            btnViewScore.BorderColor = Color.Transparent;
            btnViewScore.BorderRadius = 5;
            btnViewScore.FlatStyle = FlatStyle.Flat;
            btnViewScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnViewScore.ForeColor = Color.White;
            btnViewScore.HoverColor = Color.FromArgb(10, 116, 183);
            btnViewScore.Location = new Point(1139, 11);
            btnViewScore.Margin = new Padding(3, 5, 3, 5);
            btnViewScore.Name = "btnViewScore";
            btnViewScore.NormalColor = Color.FromArgb(29, 161, 242);
            btnViewScore.Padding = new Padding(18, 0, 18, 0);
            btnViewScore.PressedColor = Color.FromArgb(10, 45, 90);
            btnViewScore.Size = new Size(265, 36);
            btnViewScore.TabIndex = 1;
            btnViewScore.Text = "Xem phiếu phản biện";
            btnViewScore.UseVisualStyleBackColor = true;
            // 
            // lblReviewList
            // 
            lblReviewList.Dock = DockStyle.Left;
            lblReviewList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReviewList.ForeColor = Color.FromArgb(100, 116, 139);
            lblReviewList.Location = new Point(0, 0);
            lblReviewList.Name = "lblReviewList";
            lblReviewList.Size = new Size(601, 79);
            lblReviewList.TabIndex = 0;
            lblReviewList.Text = "Danh sách chuyên gia phản biện đã được giao bài:";
            lblReviewList.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabHistory
            // 
            tabHistory.BackColor = Color.White;
            tabHistory.Controls.Add(dgvHistory);
            tabHistory.Font = new Font("Segoe UI", 9F);
            tabHistory.Location = new Point(4, 39);
            tabHistory.Margin = new Padding(3, 5, 3, 5);
            tabHistory.Name = "tabHistory";
            tabHistory.Padding = new Padding(26, 36, 26, 36);
            tabHistory.Size = new Size(1444, 631);
            tabHistory.TabIndex = 2;
            tabHistory.Text = "Lịch sử";
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Location = new Point(26, 36);
            dgvHistory.Margin = new Padding(3, 5, 3, 5);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.Size = new Size(1392, 559);
            dgvHistory.TabIndex = 0;
            // 
            // tabPublish
            // 
            tabPublish.AutoScroll = true;
            tabPublish.BackColor = Color.White;
            tabPublish.Controls.Add(btnPublish);
            tabPublish.Controls.Add(txtDoi);
            tabPublish.Controls.Add(lblDoiInput);
            tabPublish.Controls.Add(numPageEnd);
            tabPublish.Controls.Add(lblPageEnd);
            tabPublish.Controls.Add(numPageStart);
            tabPublish.Controls.Add(lblPageStart);
            tabPublish.Controls.Add(cboIssues);
            tabPublish.Controls.Add(lblIssueSelect);
            tabPublish.Controls.Add(lblPubTitle);
            tabPublish.Font = new Font("Segoe UI", 9F);
            tabPublish.Location = new Point(4, 39);
            tabPublish.Margin = new Padding(3, 5, 3, 5);
            tabPublish.Name = "tabPublish";
            tabPublish.Padding = new Padding(37, 49, 37, 49);
            tabPublish.Size = new Size(1444, 631);
            tabPublish.TabIndex = 3;
            tabPublish.Text = "Thông tin xuất bản";
            // 
            // btnPublish
            // 
            btnPublish.AutoSize = true;
            btnPublish.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPublish.BackColor = Color.Transparent;
            btnPublish.BorderColor = Color.Transparent;
            btnPublish.BorderRadius = 5;
            btnPublish.FlatStyle = FlatStyle.Flat;
            btnPublish.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPublish.ForeColor = Color.White;
            btnPublish.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btnPublish.Location = new Point(37, 533);
            btnPublish.Margin = new Padding(3, 5, 3, 5);
            btnPublish.Name = "btnPublish";
            btnPublish.NormalColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnPublish.Padding = new Padding(18, 0, 18, 0);
            btnPublish.PressedColor = Color.FromArgb(10, 45, 90);
            btnPublish.Size = new Size(320, 38);
            btnPublish.TabIndex = 9;
            btnPublish.Text = "XÁC NHẬN XUẤT BẢN CHÍNH THỨC";
            btnPublish.UseVisualStyleBackColor = true;
            // 
            // txtDoi
            // 
            txtDoi.Font = new Font("Segoe UI", 10F);
            txtDoi.Location = new Point(37, 427);
            txtDoi.Margin = new Padding(3, 5, 3, 5);
            txtDoi.Name = "txtDoi";
            txtDoi.Size = new Size(678, 30);
            txtDoi.TabIndex = 8;
            txtDoi.Text = "10.59876/jst.2026.01";
            // 
            // lblDoiInput
            // 
            lblDoiInput.AutoSize = true;
            lblDoiInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoiInput.Location = new Point(37, 383);
            lblDoiInput.Name = "lblDoiInput";
            lblDoiInput.Size = new Size(140, 20);
            lblDoiInput.TabIndex = 7;
            lblDoiInput.Text = "DOI:";
            // 
            // numPageEnd
            // 
            numPageEnd.Font = new Font("Segoe UI", 10F);
            numPageEnd.Location = new Point(248, 293);
            numPageEnd.Margin = new Padding(3, 5, 3, 5);
            numPageEnd.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numPageEnd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPageEnd.Name = "numPageEnd";
            numPageEnd.Size = new Size(170, 30);
            numPageEnd.TabIndex = 6;
            numPageEnd.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // lblPageEnd
            // 
            lblPageEnd.AutoSize = true;
            lblPageEnd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageEnd.Location = new Point(248, 249);
            lblPageEnd.Name = "lblPageEnd";
            lblPageEnd.Size = new Size(114, 20);
            lblPageEnd.TabIndex = 5;
            lblPageEnd.Text = "Trang kết thúc:";
            // 
            // numPageStart
            // 
            numPageStart.Font = new Font("Segoe UI", 10F);
            numPageStart.Location = new Point(37, 293);
            numPageStart.Margin = new Padding(3, 5, 3, 5);
            numPageStart.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numPageStart.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPageStart.Name = "numPageStart";
            numPageStart.Size = new Size(170, 30);
            numPageStart.TabIndex = 4;
            numPageStart.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPageStart
            // 
            lblPageStart.AutoSize = true;
            lblPageStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageStart.Location = new Point(37, 249);
            lblPageStart.Name = "lblPageStart";
            lblPageStart.Size = new Size(110, 20);
            lblPageStart.TabIndex = 3;
            lblPageStart.Text = "Trang bắt đầu:";
            // 
            // cboIssues
            // 
            cboIssues.AccessibleDescription = "";
            cboIssues.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIssues.Font = new Font("Segoe UI", 10F);
            cboIssues.FormattingEnabled = true;
            cboIssues.Location = new Point(37, 160);
            cboIssues.Margin = new Padding(3, 5, 3, 5);
            cboIssues.Name = "cboIssues";
            cboIssues.Size = new Size(678, 31);
            cboIssues.TabIndex = 2;
            // 
            // lblIssueSelect
            // 
            lblIssueSelect.AutoSize = true;
            lblIssueSelect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIssueSelect.Location = new Point(37, 116);
            lblIssueSelect.Name = "lblIssueSelect";
            lblIssueSelect.Size = new Size(196, 20);
            lblIssueSelect.TabIndex = 1;
            lblIssueSelect.Text = "Chọn Số tạp chí phát hành:";
            // 
            // lblPubTitle
            // 
            lblPubTitle.AutoSize = true;
            lblPubTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPubTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPubTitle.Location = new Point(37, 36);
            lblPubTitle.Name = "lblPubTitle";
            lblPubTitle.Size = new Size(406, 28);
            lblPubTitle.TabIndex = 0;
            lblPubTitle.Text = "Phân bổ vào số tạp chí và công bố toàn văn";
            // 
            // FrmChiTietBaiBao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1497, 960);
            Controls.Add(tabDetails);

            Controls.Add(pnlDossierFooter);
            Controls.Add(pnlActions);
            Controls.Add(stepper);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(980, 580);
            Name = "FrmChiTietBaiBao";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết bài báo · JST";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            flpMeta.ResumeLayout(false);
            flpMeta.PerformLayout();
                        // _reloadDossier
            _reloadDossier.Name = "btnReloadDossier";
            _reloadDossier.Text = "Làm mới";
            _reloadDossier.Size = new Size(110, 40);
            _reloadDossier.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // pnlDossierFooter
            pnlDossierFooter.Name = "pnlDossierFooter";
            pnlDossierFooter.Dock = DockStyle.Bottom;
            pnlDossierFooter.Height = 64;
            pnlDossierFooter.BackColor = Color.White;
            pnlDossierFooter.Controls.Add(_closeDossier);

            // _closeDossier
            _closeDossier.Name = "btnCloseDossier";
            _closeDossier.Text = "Đóng";
            _closeDossier.Size = new Size(110, 40);
            _closeDossier.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // _btnCompareReviews
            _btnCompareReviews.Name = "btnCompareReviews";
            _btnCompareReviews.Text = "Đối chiếu phiếu phản biện";
            _btnCompareReviews.Size = new Size(160, 40);
            _btnCompareReviews.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            pnlActions.ResumeLayout(false);
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlHintBanner.ResumeLayout(false);
            tabDetails.ResumeLayout(false);
            tabContent.ResumeLayout(false);
            tabContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            tabReview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReviewers).EndInit();
            pnlReviewTop.ResumeLayout(false);
            pnlReviewTop.PerformLayout();
            tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            tabPublish.ResumeLayout(false);
            tabPublish.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPageEnd).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPageStart).EndInit();
        Controls.Add(articleProgress);
        Controls.SetChildIndex(articleProgress, Controls.Count - 1);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblTitleVn;
        private System.Windows.Forms.Label lblTitleEn;
        private System.Windows.Forms.FlowLayoutPanel flpMeta;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDoi;
        private QL_TapChi_WinForms.UI.Components.WorkflowStepperControl stepper;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Panel pnlHintBanner;
        private System.Windows.Forms.Label lblActionHint;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCheckPlagiarism;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnPreRevision;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnApproveInitial;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAssignNewReviewer;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnReviewer3;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRequestRevision;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAccept;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSendToGalley;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSendProof;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnReject;
        private System.Windows.Forms.TabControl tabDetails;
        private System.Windows.Forms.TabPage tabContent;
        private System.Windows.Forms.Label lblAbstractHead;
        private System.Windows.Forms.TextBox txtAbstract;
        private System.Windows.Forms.Label lblKwHead;
        private System.Windows.Forms.TextBox txtKeywords;
        private System.Windows.Forms.Label lblFilesHead;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnUploadNewRevision;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnPreviewFile;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnDownloadFile;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.TabPage tabReview;
        private System.Windows.Forms.Panel pnlReviewTop;
        private System.Windows.Forms.Label lblReviewList;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewScore;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAssignPbTab;
        private System.Windows.Forms.DataGridView dgvReviewers;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.TabPage tabPublish;
        private System.Windows.Forms.Label lblPubTitle;
        private System.Windows.Forms.Label lblIssueSelect;
        private System.Windows.Forms.Label lblPageStart;
        private System.Windows.Forms.NumericUpDown numPageStart;
        private System.Windows.Forms.Label lblPageEnd;
        private System.Windows.Forms.NumericUpDown numPageEnd;
        private System.Windows.Forms.Label lblDoiInput;
        private System.Windows.Forms.TextBox txtDoi;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnPublish;
        private Components.ContentComboBox cboIssues;
        private QL_TapChi_WinForms.UI.Components.ModernButton _reloadDossier;
        private QL_TapChi_WinForms.UI.Components.ModernButton _closeDossier;
        private Panel pnlDossierFooter;
        private QL_TapChi_WinForms.UI.Components.ModernButton _btnCompareReviews;
    }
}
