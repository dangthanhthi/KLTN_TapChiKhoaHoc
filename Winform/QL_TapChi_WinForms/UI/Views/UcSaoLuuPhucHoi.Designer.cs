namespace QL_TapChi_WinForms.UI.Views

{

    partial class UcSaoLuuPhucHoi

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

            pnlToolbar = new Panel();

            pnlTitleRow = new Panel();

            lblTitle = new Label();

            pnlSpacer = new Panel();

            pnlContent = new Panel();

            lblBackupSection = new Label();

            lblFolderDesc = new Label();

            lblFolder = new Label();

            flpBackupRow = new FlowLayoutPanel();

            txtBackupFolder = new TextBox();

            btnBrowseFolder = new QL_TapChi_WinForms.UI.Components.ModernButton();

            btnBackup = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnNativeBak = new System.Windows.Forms.Button();

            lblRestoreSection = new Label();

            lblRestoreDesc = new Label();

            lblFile = new Label();

            flpRestoreRow = new FlowLayoutPanel();

            txtRestoreFile = new TextBox();

            btnBrowseFile = new QL_TapChi_WinForms.UI.Components.ModernButton();

            btnRestore = new QL_TapChi_WinForms.UI.Components.ModernButton();

            lblFullRestoreSection = new Label();

            lblFullRestoreDesc = new Label();

            lblFullRestoreWarn = new Label();

            flpFullRestoreRow = new FlowLayoutPanel();

            btnFullRestore = new QL_TapChi_WinForms.UI.Components.ModernButton();

            lblLog = new Label();

            txtLog = new TextBox();

            pnlToolbar.SuspendLayout();

            pnlTitleRow.SuspendLayout();

            pnlContent.SuspendLayout();

            flpBackupRow.SuspendLayout();

            flpRestoreRow.SuspendLayout();

            flpFullRestoreRow.SuspendLayout();

            SuspendLayout();

            // 

            // pnlToolbar

            // 

            pnlToolbar.BackColor = Color.White;

            pnlToolbar.Controls.Add(pnlTitleRow);

            pnlToolbar.Dock = DockStyle.Top;

            pnlToolbar.Location = new Point(27, 32);

            pnlToolbar.Margin = new Padding(3, 4, 3, 4);

            pnlToolbar.Name = "pnlToolbar";

            pnlToolbar.Padding = new Padding(23, 19, 23, 13);

            pnlToolbar.Size = new Size(1304, 87);

            pnlToolbar.TabIndex = 0;

            // 

            // pnlTitleRow

            // 

            pnlTitleRow.BackColor = Color.Transparent;

            pnlTitleRow.Controls.Add(lblTitle);
            pnlTitleRow.Controls.Add(btnNativeBak);
            btnNativeBak.Name = "btnNativeBak";
            btnNativeBak.Text = "Quản lý bản BAK trên máy chủ";
            btnNativeBak.Font = new Font("Segoe UI", 13F);
            btnNativeBak.Dock = DockStyle.Right;
            btnNativeBak.Width = 310;
            btnNativeBak.BackColor = Color.FromArgb(243, 248, 253);
            btnNativeBak.ForeColor = Color.FromArgb(58, 100, 151);
            btnNativeBak.FlatStyle = FlatStyle.Flat;
            btnNativeBak.FlatAppearance.BorderColor = Color.FromArgb(201, 223, 244);

            pnlTitleRow.Dock = DockStyle.Top;

            pnlTitleRow.Location = new Point(23, 19);

            pnlTitleRow.Margin = new Padding(3, 4, 3, 4);

            pnlTitleRow.Name = "pnlTitleRow";

            pnlTitleRow.Size = new Size(1258, 48);

            pnlTitleRow.TabIndex = 0;

            // 

            // lblTitle

            // 

            lblTitle.Dock = DockStyle.Fill;

            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);

            lblTitle.Location = new Point(0, 0);

            lblTitle.Name = "lblTitle";

            lblTitle.Size = new Size(1258, 48);

            lblTitle.TabIndex = 0;

            lblTitle.Text = "Sao lưu và khôi phục dữ liệu";

            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblTitle.UseMnemonic = false;

            // 

            // pnlSpacer

            // 

            pnlSpacer.Dock = DockStyle.Top;

            pnlSpacer.Location = new Point(27, 119);

            pnlSpacer.Margin = new Padding(3, 4, 3, 4);

            pnlSpacer.Name = "pnlSpacer";

            pnlSpacer.Size = new Size(1304, 19);

            pnlSpacer.TabIndex = 1;

            // 

            // pnlContent

            // 

            pnlContent.AutoScroll = true;

            pnlContent.BackColor = Color.White;

            pnlContent.BorderStyle = BorderStyle.FixedSingle;

            pnlContent.Controls.Add(lblBackupSection);

            pnlContent.Controls.Add(lblFolderDesc);

            pnlContent.Controls.Add(lblFolder);

            pnlContent.Controls.Add(flpBackupRow);

            pnlContent.Controls.Add(lblRestoreSection);

            pnlContent.Controls.Add(lblRestoreDesc);

            pnlContent.Controls.Add(lblFile);

            pnlContent.Controls.Add(flpRestoreRow);

            pnlContent.Controls.Add(lblFullRestoreSection);

            pnlContent.Controls.Add(lblFullRestoreDesc);

            pnlContent.Controls.Add(lblFullRestoreWarn);

            pnlContent.Controls.Add(flpFullRestoreRow);

            pnlContent.Controls.Add(lblLog);

            pnlContent.Controls.Add(txtLog);

            pnlContent.Dock = DockStyle.Fill;

            pnlContent.Location = new Point(27, 138);

            pnlContent.Margin = new Padding(3, 4, 3, 4);

            pnlContent.Name = "pnlContent";

            pnlContent.Padding = new Padding(27, 32, 27, 32);

            pnlContent.Size = new Size(1304, 546);

            pnlContent.TabIndex = 2;

            // 

            // lblBackupSection

            // 

            lblBackupSection.AutoSize = true;

            lblBackupSection.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblBackupSection.ForeColor = Color.FromArgb(2, 132, 199);

            lblBackupSection.Location = new Point(27, 24);

            lblBackupSection.Name = "lblBackupSection";

            lblBackupSection.Size = new Size(236, 21);

            lblBackupSection.TabIndex = 0;

            lblBackupSection.Text = "1. Sao lưu cơ sở dữ liệu";

            lblBackupSection.UseMnemonic = false;

            // 

            // lblFolderDesc

            // 

            lblFolderDesc.AutoEllipsis = true;

            lblFolderDesc.Font = new Font("Segoe UI", 11F);

            lblFolderDesc.ForeColor = Color.FromArgb(100, 116, 139);

            lblFolderDesc.Location = new Point(27, 56);

            lblFolderDesc.Name = "lblFolderDesc";

            lblFolderDesc.Size = new Size(720, 27);

            lblFolderDesc.TabIndex = 1;

            lblFolderDesc.Text = "Xuất toàn bộ cơ sở dữ liệu hiện tại thành bản sao lưu an toàn.";

            lblFolderDesc.UseMnemonic = false;

            // 

            // lblFolder

            // 

            lblFolder.AutoSize = true;

            lblFolder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblFolder.ForeColor = Color.FromArgb(15, 23, 42);

            lblFolder.Location = new Point(27, 91);

            lblFolder.Name = "lblFolder";

            lblFolder.Size = new Size(131, 19);

            lblFolder.TabIndex = 2;

            lblFolder.Text = "Thư mục chứa file:";

            lblFolder.UseMnemonic = false;

            // 

            // flpBackupRow

            // 

            flpBackupRow.BackColor = Color.Transparent;

            flpBackupRow.Controls.Add(txtBackupFolder);

            flpBackupRow.Controls.Add(btnBrowseFolder);

            flpBackupRow.Controls.Add(btnBackup);

            flpBackupRow.Location = new Point(27, 120);

            flpBackupRow.Margin = new Padding(3, 4, 3, 4);

            flpBackupRow.Name = "flpBackupRow";

            flpBackupRow.Size = new Size(720, 56);

            flpBackupRow.TabIndex = 3;

            flpBackupRow.WrapContents = false;

            // 

            // txtBackupFolder

            // 

            txtBackupFolder.Font = new Font("Segoe UI", 11F);

            txtBackupFolder.Location = new Point(0, 4);

            txtBackupFolder.Margin = new Padding(0, 4, 11, 0);

            txtBackupFolder.Name = "txtBackupFolder";

            txtBackupFolder.Size = new Size(377, 29);

            txtBackupFolder.TabIndex = 0;

            // 

            // btnBrowseFolder

            // 

            btnBrowseFolder.AutoSize = true;

            btnBrowseFolder.BackColor = Color.Transparent;

            btnBrowseFolder.BorderRadius = 5;

            btnBrowseFolder.FlatStyle = FlatStyle.Flat;

            btnBrowseFolder.Location = new Point(388, 0);

            btnBrowseFolder.Margin = new Padding(0, 0, 11, 0);

            btnBrowseFolder.Name = "btnBrowseFolder";

            btnBrowseFolder.Padding = new Padding(16, 0, 16, 0);

            btnBrowseFolder.Size = new Size(134, 45);

            btnBrowseFolder.TabIndex = 1;

            btnBrowseFolder.Text = "Chọn thư mục...";

            btnBrowseFolder.NormalColor = Color.FromArgb(255, 255, 255);

            btnBrowseFolder.HoverColor = Color.FromArgb(243, 244, 246);

            btnBrowseFolder.PressedColor = Color.FromArgb(201, 223, 244);

            btnBrowseFolder.BorderColor = Color.FromArgb(209, 213, 219);

            btnBrowseFolder.ForeColor = Color.FromArgb(31, 41, 55);

            btnBrowseFolder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            btnBrowseFolder.UseVisualStyleBackColor = true;

            // 

            // btnBackup

            // 

            btnBackup.AutoSize = true;

            btnBackup.BackColor = Color.Transparent;

            btnBackup.BorderRadius = 5;

            btnBackup.FlatStyle = FlatStyle.Flat;

            btnBackup.Location = new Point(533, 0);

            btnBackup.Margin = new Padding(0);

            btnBackup.Name = "btnBackup";

            btnBackup.Padding = new Padding(16, 0, 16, 0);

            btnBackup.Size = new Size(151, 45);

            btnBackup.TabIndex = 2;

            btnBackup.Text = "Sao lưu dữ liệu";

            btnBackup.NormalColor = Color.FromArgb(29, 161, 242);

            btnBackup.HoverColor = Color.FromArgb(13, 141, 220);

            btnBackup.PressedColor = Color.FromArgb(201, 223, 244);

            btnBackup.BorderColor = Color.FromArgb(29, 161, 242);

            btnBackup.ForeColor = Color.FromArgb(255, 255, 255);

            btnBackup.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            btnBackup.UseVisualStyleBackColor = true;

            // 

            // lblRestoreSection

            // 

            lblRestoreSection.Location = new Point(0, 0);

            lblRestoreSection.Name = "lblRestoreSection";

            lblRestoreSection.Size = new Size(0, 0);

            lblRestoreSection.TabIndex = 12;

            lblRestoreSection.Visible = false;

            // 

            // lblRestoreDesc

            // 

            lblRestoreDesc.Location = new Point(0, 0);

            lblRestoreDesc.Name = "lblRestoreDesc";

            lblRestoreDesc.Size = new Size(0, 0);

            lblRestoreDesc.TabIndex = 13;

            lblRestoreDesc.Visible = false;

            // 

            // lblFile

            // 

            lblFile.AutoSize = true;

            lblFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblFile.ForeColor = Color.FromArgb(15, 23, 42);

            lblFile.Location = new Point(27, 286);

            lblFile.Name = "lblFile";

            lblFile.Size = new Size(220, 19);

            lblFile.TabIndex = 7;

            lblFile.Text = "File sao lưu cần khôi phục (.zip):";

            lblFile.UseMnemonic = false;

            // 

            // flpRestoreRow

            // 

            flpRestoreRow.BackColor = Color.Transparent;

            flpRestoreRow.Controls.Add(txtRestoreFile);

            flpRestoreRow.Controls.Add(btnBrowseFile);

            flpRestoreRow.Controls.Add(btnRestore);

            flpRestoreRow.Location = new Point(27, 312);

            flpRestoreRow.Margin = new Padding(3, 4, 3, 4);

            flpRestoreRow.Name = "flpRestoreRow";

            flpRestoreRow.Size = new Size(720, 56);

            flpRestoreRow.TabIndex = 8;

            flpRestoreRow.WrapContents = false;

            // 

            // txtRestoreFile

            // 

            txtRestoreFile.Font = new Font("Segoe UI", 11F);

            txtRestoreFile.Location = new Point(0, 4);

            txtRestoreFile.Margin = new Padding(0, 4, 11, 0);

            txtRestoreFile.Name = "txtRestoreFile";

            txtRestoreFile.Size = new Size(377, 29);

            txtRestoreFile.TabIndex = 0;

            // 

            // btnBrowseFile

            // 

            btnBrowseFile.AutoSize = true;

            btnBrowseFile.BackColor = Color.Transparent;

            btnBrowseFile.BorderRadius = 5;

            btnBrowseFile.FlatStyle = FlatStyle.Flat;

            btnBrowseFile.Location = new Point(388, 0);

            btnBrowseFile.Margin = new Padding(0, 0, 11, 0);

            btnBrowseFile.Name = "btnBrowseFile";

            btnBrowseFile.Padding = new Padding(16, 0, 16, 0);

            btnBrowseFile.Size = new Size(101, 45);

            btnBrowseFile.TabIndex = 1;

            btnBrowseFile.Text = "Chọn file...";

            btnBrowseFile.NormalColor = Color.FromArgb(255, 255, 255);

            btnBrowseFile.HoverColor = Color.FromArgb(243, 244, 246);

            btnBrowseFile.PressedColor = Color.FromArgb(201, 223, 244);

            btnBrowseFile.BorderColor = Color.FromArgb(209, 213, 219);

            btnBrowseFile.ForeColor = Color.FromArgb(31, 41, 55);

            btnBrowseFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            btnBrowseFile.UseVisualStyleBackColor = true;

            // 

            // btnRestore

            // 

            btnRestore.Location = new Point(0, 0);

            btnRestore.Name = "btnRestore";

            btnRestore.Size = new Size(0, 0);

            btnRestore.TabIndex = 14;

            btnRestore.Visible = false;

            // 

            // lblFullRestoreSection

            // 

            lblFullRestoreSection.AutoSize = true;

            lblFullRestoreSection.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblFullRestoreSection.ForeColor = Color.FromArgb(185, 28, 28);

            lblFullRestoreSection.Location = new Point(27, 194);

            lblFullRestoreSection.Name = "lblFullRestoreSection";

            lblFullRestoreSection.Size = new Size(270, 21);

            lblFullRestoreSection.TabIndex = 4;

            lblFullRestoreSection.Text = "2. Khôi phục toàn bộ về bản sao lưu";

            lblFullRestoreSection.UseMnemonic = false;

            // 

            // lblFullRestoreDesc

            // 

            lblFullRestoreDesc.AutoEllipsis = true;

            lblFullRestoreDesc.Font = new Font("Segoe UI", 11F);

            lblFullRestoreDesc.ForeColor = Color.FromArgb(100, 116, 139);

            lblFullRestoreDesc.Location = new Point(27, 224);

            lblFullRestoreDesc.Name = "lblFullRestoreDesc";

            lblFullRestoreDesc.Size = new Size(720, 27);

            lblFullRestoreDesc.TabIndex = 5;

            lblFullRestoreDesc.Text = "Đưa toàn bộ cơ sở dữ liệu về trạng thái tại thời điểm sao lưu (xóa dòng mới tạo, hoàn tác thay đổi, thêm dòng bị xóa).";

            lblFullRestoreDesc.UseMnemonic = false;

            // 

            // lblFullRestoreWarn

            // 

            lblFullRestoreWarn.AutoEllipsis = true;

            lblFullRestoreWarn.Font = new Font("Segoe UI", 10F, FontStyle.Italic);

            lblFullRestoreWarn.ForeColor = Color.FromArgb(220, 38, 38);

            lblFullRestoreWarn.Location = new Point(27, 255);

            lblFullRestoreWarn.Name = "lblFullRestoreWarn";

            lblFullRestoreWarn.Size = new Size(720, 25);

            lblFullRestoreWarn.TabIndex = 6;

            lblFullRestoreWarn.Text = "Lưu ý phạm vi: File đính kèm bài báo trên máy chủ được giữ nguyên. Bản sao lưu dữ liệu không chứa các file này.";

            lblFullRestoreWarn.UseMnemonic = false;

            // 

            // flpFullRestoreRow

            // 

            flpFullRestoreRow.BackColor = Color.Transparent;

            flpFullRestoreRow.Controls.Add(btnFullRestore);

            flpFullRestoreRow.Location = new Point(27, 374);

            flpFullRestoreRow.Margin = new Padding(3, 4, 3, 4);

            flpFullRestoreRow.Name = "flpFullRestoreRow";

            flpFullRestoreRow.AutoSize = true;

            flpFullRestoreRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            flpFullRestoreRow.Size = new Size(720, 56);

            flpFullRestoreRow.TabIndex = 9;

            flpFullRestoreRow.WrapContents = false;

            // 

            // btnFullRestore

            // 

            btnFullRestore.AutoSize = true;

            btnFullRestore.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            btnFullRestore.BackColor = Color.FromArgb(220, 38, 38);

            btnFullRestore.BorderColor = Color.Transparent;

            btnFullRestore.BorderRadius = 5;

            btnFullRestore.FlatStyle = FlatStyle.Flat;

            btnFullRestore.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            btnFullRestore.ForeColor = Color.White;

            btnFullRestore.HoverColor = Color.FromArgb(185, 28, 28);

            btnFullRestore.Location = new Point(0, 0);

            btnFullRestore.Margin = new Padding(0);

            btnFullRestore.MinimumSize = new Size(260, 45);

            btnFullRestore.Name = "btnFullRestore";

            btnFullRestore.NormalColor = Color.FromArgb(220, 38, 38);

            btnFullRestore.Padding = new Padding(16, 0, 16, 0);

            btnFullRestore.PressedColor = Color.FromArgb(153, 27, 27);

            btnFullRestore.Size = new Size(260, 45);

            btnFullRestore.TabIndex = 0;

            btnFullRestore.Text = "Khôi phục toàn bộ về bản sao lưu";

            btnFullRestore.UseConfiguredColors = true;

            btnFullRestore.UseVisualStyleBackColor = false;

            // 

            // lblLog

            // 

            lblLog.AutoSize = true;

            lblLog.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblLog.ForeColor = Color.FromArgb(100, 116, 139);

            lblLog.Location = new Point(27, 446);

            lblLog.Name = "lblLog";

            lblLog.Size = new Size(123, 19);

            lblLog.TabIndex = 10;

            lblLog.Text = "Nhật ký thao tác:";

            lblLog.UseMnemonic = false;

            // 

            // txtLog

            // 

            txtLog.BackColor = Color.FromArgb(248, 250, 252);

            txtLog.Font = new Font("Consolas", 11F);

            txtLog.Location = new Point(27, 473);

            txtLog.Margin = new Padding(3, 4, 3, 4);

            txtLog.Multiline = true;

            txtLog.Name = "txtLog";

            txtLog.ReadOnly = true;

            txtLog.ScrollBars = ScrollBars.Vertical;

            txtLog.Size = new Size(720, 208);

            txtLog.TabIndex = 11;

            // 

            // UcSaoLuuPhucHoi

            // 

            AutoScaleMode = AutoScaleMode.Inherit;

            BackColor = Color.FromArgb(248, 250, 252);

            Controls.Add(pnlContent);

            Controls.Add(pnlSpacer);

            Controls.Add(pnlToolbar);

            Margin = new Padding(3, 4, 3, 4);

            Name = "UcSaoLuuPhucHoi";

            Padding = new Padding(27, 32, 27, 32);

            Size = new Size(1358, 716);

            pnlToolbar.ResumeLayout(false);

            pnlTitleRow.ResumeLayout(false);

            pnlContent.ResumeLayout(false);

            pnlContent.PerformLayout();

            flpBackupRow.ResumeLayout(false);

            flpBackupRow.PerformLayout();

            flpRestoreRow.ResumeLayout(false);

            flpRestoreRow.PerformLayout();

            flpFullRestoreRow.ResumeLayout(false);

            flpFullRestoreRow.PerformLayout();

            ResumeLayout(false);



        }



        #endregion



        private System.Windows.Forms.Panel pnlToolbar;

        private System.Windows.Forms.Panel pnlTitleRow;

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Panel pnlSpacer;

        private System.Windows.Forms.Panel pnlContent;

        private System.Windows.Forms.Label lblBackupSection;

        private System.Windows.Forms.Label lblFolderDesc;

        private System.Windows.Forms.Label lblFolder;

        private System.Windows.Forms.FlowLayoutPanel flpBackupRow;

        private System.Windows.Forms.TextBox txtBackupFolder;

        private QL_TapChi_WinForms.UI.Components.ModernButton btnBrowseFolder;

        private QL_TapChi_WinForms.UI.Components.ModernButton btnBackup;
        private System.Windows.Forms.Button btnNativeBak;

        private System.Windows.Forms.Label lblRestoreSection;

        private System.Windows.Forms.Label lblRestoreDesc;

        private System.Windows.Forms.Label lblFile;

        private System.Windows.Forms.FlowLayoutPanel flpRestoreRow;

        private System.Windows.Forms.TextBox txtRestoreFile;

        private QL_TapChi_WinForms.UI.Components.ModernButton btnBrowseFile;

        private QL_TapChi_WinForms.UI.Components.ModernButton btnRestore;

        private System.Windows.Forms.Label lblFullRestoreSection;

        private System.Windows.Forms.Label lblFullRestoreDesc;

        private System.Windows.Forms.Label lblFullRestoreWarn;

        private System.Windows.Forms.FlowLayoutPanel flpFullRestoreRow;

        private QL_TapChi_WinForms.UI.Components.ModernButton btnFullRestore;

        private System.Windows.Forms.Label lblLog;

        private System.Windows.Forms.TextBox txtLog;

    }

}

