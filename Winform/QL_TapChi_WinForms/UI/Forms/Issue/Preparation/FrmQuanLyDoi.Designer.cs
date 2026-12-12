namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmQuanLyDoi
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

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblHint = new Label();
            pnlFooter = new Panel();
            btnSaveDoi = new Components.ActionButton();
            btnGenerateDoi = new Components.ActionButton();
        btnSaveDoi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCloseDoi = new Components.ActionButton();
        btnCloseDoi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReloadDoi = new Components.ActionButton();
        btnReloadDoi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            pnlBody = new Panel();
            pnlStack = new Panel();
            pnlDoiField = new Panel();
            lblDoiCaption = new Label();
            txtDoi = new TextBox();
            lblDoiStatus = new Label();
            lblDoiMessage = new Label();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlStack.SuspendLayout();
            pnlDoiField.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 100;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Padding = new Padding(24, 16, 24, 16);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblHint);
            // 
            // lblTitle
            // 
            lblTitle.Name = "lblTitle";
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Text = "Quản lý DOI bài báo";
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 16);
            // 
            // lblHint
            // 
            lblHint.Name = "lblHint";
            lblHint.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblHint.Text = "";
            lblHint.AutoSize = true;
            lblHint.Location = new Point(24, 48);
            // 
            // pnlFooter
            // 
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 70;
            pnlFooter.BackColor = Color.White;
            pnlFooter.Padding = new Padding(24, 14, 24, 14);
            pnlFooter.Controls.Add(btnSaveDoi);
            pnlFooter.Controls.Add(btnCloseDoi);
            pnlFooter.Controls.Add(btnReloadDoi);
            pnlFooter.Controls.Add(btnGenerateDoi);
            btnGenerateDoi.Name = "btnGenerateDoi";
            btnGenerateDoi.Text = "Tạo DOI tự động";
            btnGenerateDoi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGenerateDoi.Size = new Size(180, 40);
            btnGenerateDoi.Location = new Point(24, 16);
            btnGenerateDoi.Enabled = false;
            btnGenerateDoi.UseVisualStyleBackColor = true;
            // 
            // btnSaveDoi
            // 
            btnSaveDoi.Name = "btnSaveDoi";
            btnSaveDoi.Text = "Lưu DOI";
            btnSaveDoi.Size = new Size(110, 40);
            btnSaveDoi.Location = new Point(24, 16);
            btnSaveDoi.UseVisualStyleBackColor = true;
            // 
            // btnCloseDoi
            // 
            btnCloseDoi.Name = "btnCloseDoi";
            btnCloseDoi.Text = "Đóng";
            btnCloseDoi.Size = new Size(100, 40);
            btnCloseDoi.Location = new Point(142, 16);
            btnCloseDoi.UseVisualStyleBackColor = true;
            // 
            // btnReloadDoi
            // 
            btnReloadDoi.Name = "btnReloadDoi";
            btnReloadDoi.Text = "Tải lại";
            btnReloadDoi.Size = new Size(100, 40);
            btnReloadDoi.Location = new Point(250, 16);
            btnReloadDoi.UseVisualStyleBackColor = true;
            // 
            // pnlBody
            // 
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.AutoScroll = true;
            pnlBody.Padding = new Padding(24);
            pnlBody.Controls.Add(pnlStack);
            // 
            // pnlStack
            // 
            pnlStack.Dock = DockStyle.Top;
            pnlStack.AutoSize = true;
            pnlStack.Controls.Add(lblDoiMessage);
            pnlStack.Controls.Add(lblDoiStatus);
            pnlStack.Controls.Add(pnlDoiField);
            // 
            // pnlDoiField
            // 
            pnlDoiField.Dock = DockStyle.Top;
            pnlDoiField.Height = 70;
            pnlDoiField.Controls.Add(txtDoi);
            pnlDoiField.Controls.Add(lblDoiCaption);
            // 
            // lblDoiCaption
            // 
            lblDoiCaption.Name = "lblDoiCaption";
            lblDoiCaption.Text = "DOI";
            lblDoiCaption.Dock = DockStyle.Top;
            lblDoiCaption.Height = 26;
            // 
            // txtDoi
            // 
            txtDoi.Name = "txtDoi";
            txtDoi.Dock = DockStyle.Top;
            txtDoi.Height = 32;
            txtDoi.MaxLength = 150;
            // 
            // lblDoiStatus
            // 
            lblDoiStatus.Name = "lblDoiStatus";
            lblDoiStatus.Dock = DockStyle.Top;
            lblDoiStatus.AutoSize = true;
            lblDoiStatus.Text = "Đang tải trạng thái DOI…";
            lblDoiStatus.Padding = new Padding(0, 8, 0, 8);
            // 
            // lblDoiMessage
            // 
            lblDoiMessage.Name = "lblDoiMessage";
            lblDoiMessage.Dock = DockStyle.Top;
            lblDoiMessage.AutoSize = true;
            lblDoiMessage.ForeColor = Color.FromArgb(185, 28, 28);
            lblDoiMessage.Visible = false;
            lblDoiMessage.Padding = new Padding(0, 4, 0, 4);
            // 
            // FrmQuanLyDoi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 440);
            MinimumSize = new Size(660, 420);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 11F);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmQuanLyDoi";
            Text = "Quản lý DOI bài báo";
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlStack.ResumeLayout(false);
            pnlStack.PerformLayout();
            pnlDoiField.ResumeLayout(false);
            pnlDoiField.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblHint;
        private Panel pnlFooter;
        private Components.ActionButton btnSaveDoi;
        private Components.ActionButton btnGenerateDoi;
        private Components.ActionButton btnCloseDoi;
        private Components.ActionButton btnReloadDoi;
        private Panel pnlBody;
        private Panel pnlStack;
        private Panel pnlDoiField;
        private Label lblDoiCaption;
        private TextBox txtDoi;
        private Label lblDoiStatus;
        private Label lblDoiMessage;
    }
}
