namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmXacNhanKhoiPhucDialog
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
            pnlHeader = new System.Windows.Forms.Panel();
            lblSub = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pnlFooter = new System.Windows.Forms.Panel();
            btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnConfirm = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlContent = new System.Windows.Forms.Panel();
            pnlChallenge = new System.Windows.Forms.Panel();
            lblSnapshotInfo = new System.Windows.Forms.Label();
            txtChallenge = new System.Windows.Forms.TextBox();
            lblKeyword = new System.Windows.Forms.Label();
            lblChallengePrompt = new System.Windows.Forms.Label();
            pnlSpacer1 = new System.Windows.Forms.Panel();
            pnlWarningBox = new System.Windows.Forms.Panel();
            lblWarningBody = new System.Windows.Forms.Label();
            lblWarningHeader = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlChallenge.SuspendLayout();
            pnlWarningBox.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(24, 16, 24, 12);
            pnlHeader.Size = new System.Drawing.Size(684, 75);
            pnlHeader.TabIndex = 0;
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSub.Location = new System.Drawing.Point(24, 45);
            lblSub.Name = "lblSub";
            lblSub.Size = new System.Drawing.Size(567, 17);
            lblSub.TabIndex = 1;
            lblSub.Text = "Thao tác này sẽ thay đổi CSDL và đưa dữ liệu về thời điểm sao lưu. Vui lòng xác nhận cẩn trọng.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblTitle.Location = new System.Drawing.Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(434, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Bước 2 / 2: Xác nhận khôi phục toàn bộ";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = System.Drawing.Color.White;
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnConfirm);
            pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlFooter.Location = new System.Drawing.Point(0, 447);
            pnlFooter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            pnlFooter.Size = new System.Drawing.Size(684, 64);
            pnlFooter.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnCancel.AutoSize = false;
            btnCancel.BackColor = System.Drawing.Color.White;
            btnCancel.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 5;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnCancel.HoverColor = System.Drawing.Color.FromArgb(243, 248, 253);
            btnCancel.Location = new System.Drawing.Point(244, 12);
            btnCancel.Margin = new System.Windows.Forms.Padding(0);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = System.Drawing.Color.White;
            btnCancel.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btnCancel.PressedColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnCancel.Size = new System.Drawing.Size(185, 40);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Hủy khôi phục";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnConfirm.AutoSize = false;
            btnConfirm.BackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnConfirm.BorderColor = System.Drawing.Color.Transparent;
            btnConfirm.BorderRadius = 5;
            btnConfirm.Enabled = false;
            btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnConfirm.ForeColor = System.Drawing.Color.White;
            btnConfirm.HoverColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnConfirm.Location = new System.Drawing.Point(439, 12);
            btnConfirm.Margin = new System.Windows.Forms.Padding(0);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.NormalColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnConfirm.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btnConfirm.PressedColor = System.Drawing.Color.FromArgb(153, 27, 27);
            btnConfirm.Size = new System.Drawing.Size(221, 40);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Xác nhận khôi phục toàn bộ";
            btnConfirm.UseConfiguredColors = true;
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += BtnConfirm_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(pnlChallenge);
            pnlContent.Controls.Add(pnlSpacer1);
            pnlContent.Controls.Add(pnlWarningBox);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 75);
            pnlContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            pnlContent.Size = new System.Drawing.Size(684, 372);
            pnlContent.TabIndex = 1;
            // 
            // pnlChallenge
            // 
            pnlChallenge.BackColor = System.Drawing.Color.White;
            pnlChallenge.Controls.Add(lblSnapshotInfo);
            pnlChallenge.Controls.Add(txtChallenge);
            pnlChallenge.Controls.Add(lblKeyword);
            pnlChallenge.Controls.Add(lblChallengePrompt);
            pnlChallenge.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlChallenge.Location = new System.Drawing.Point(24, 195);
            pnlChallenge.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlChallenge.Name = "pnlChallenge";
            pnlChallenge.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            pnlChallenge.Size = new System.Drawing.Size(636, 161);
            pnlChallenge.TabIndex = 2;
            // 
            // lblSnapshotInfo
            // 
            lblSnapshotInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblSnapshotInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSnapshotInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSnapshotInfo.Location = new System.Drawing.Point(16, 127);
            lblSnapshotInfo.Name = "lblSnapshotInfo";
            lblSnapshotInfo.Size = new System.Drawing.Size(604, 22);
            lblSnapshotInfo.TabIndex = 3;
            lblSnapshotInfo.Text = "Dữ liệu hiện tại được sao lưu trước khi khôi phục.";
            lblSnapshotInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtChallenge
            // 
            txtChallenge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtChallenge.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            txtChallenge.Location = new System.Drawing.Point(100, 78);
            txtChallenge.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtChallenge.Name = "txtChallenge";
            txtChallenge.Size = new System.Drawing.Size(436, 29);
            txtChallenge.TabIndex = 2;
            txtChallenge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtChallenge.TextChanged += TxtChallenge_TextChanged;
            // 
            // lblKeyword
            // 
            lblKeyword.Dock = System.Windows.Forms.DockStyle.Top;
            lblKeyword.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblKeyword.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblKeyword.Location = new System.Drawing.Point(16, 36);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new System.Drawing.Size(604, 34);
            lblKeyword.TabIndex = 1;
            lblKeyword.Text = "KHÔI PHỤC TOÀN BỘ";
            lblKeyword.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblChallengePrompt
            // 
            lblChallengePrompt.Dock = System.Windows.Forms.DockStyle.Top;
            lblChallengePrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblChallengePrompt.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblChallengePrompt.Location = new System.Drawing.Point(16, 12);
            lblChallengePrompt.Name = "lblChallengePrompt";
            lblChallengePrompt.Size = new System.Drawing.Size(604, 24);
            lblChallengePrompt.TabIndex = 0;
            lblChallengePrompt.Text = "Nhập chính xác cụm từ sau vào ô bên dưới để mở khóa nút thực hiện:";
            lblChallengePrompt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSpacer1
            // 
            pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSpacer1.Location = new System.Drawing.Point(24, 181);
            pnlSpacer1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlSpacer1.Name = "pnlSpacer1";
            pnlSpacer1.Size = new System.Drawing.Size(636, 14);
            pnlSpacer1.TabIndex = 1;
            // 
            // pnlWarningBox
            // 
            pnlWarningBox.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            pnlWarningBox.Controls.Add(lblWarningBody);
            pnlWarningBox.Controls.Add(lblWarningHeader);
            pnlWarningBox.Dock = System.Windows.Forms.DockStyle.Top;
            pnlWarningBox.Location = new System.Drawing.Point(24, 16);
            pnlWarningBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlWarningBox.Name = "pnlWarningBox";
            pnlWarningBox.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            pnlWarningBox.Size = new System.Drawing.Size(636, 165);
            pnlWarningBox.TabIndex = 0;
            // 
            // lblWarningBody
            // 
            lblWarningBody.Dock = System.Windows.Forms.DockStyle.Fill;
            lblWarningBody.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblWarningBody.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            lblWarningBody.Location = new System.Drawing.Point(16, 38);
            lblWarningBody.Name = "lblWarningBody";
            lblWarningBody.Size = new System.Drawing.Size(604, 115);
            lblWarningBody.TabIndex = 1;
            lblWarningBody.Text = "• Dữ liệu tạo sau thời điểm sao lưu sẽ bị XÓA BỎ hoàn toàn.\r\n• Dữ liệu đã chỉnh sửa sẽ được HOÀN TÁC về đúng giá trị tại bản sao lưu.\r\n• Dữ liệu đã bị xóa sẽ được KHÔI PHỤC lại đầy đủ.\r\n• Dữ liệu hiện tại được sao lưu trước khi khôi phục.\r\n• File đính kèm bài báo trên máy chủ được giữ nguyên.";
            // 
            // lblWarningHeader
            // 
            lblWarningHeader.Dock = System.Windows.Forms.DockStyle.Top;
            lblWarningHeader.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblWarningHeader.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            lblWarningHeader.Location = new System.Drawing.Point(16, 12);
            lblWarningHeader.Name = "lblWarningHeader";
            lblWarningHeader.Size = new System.Drawing.Size(604, 26);
            lblWarningHeader.TabIndex = 0;
            lblWarningHeader.Text = "CẢNH BÁO TÁC ĐỘNG TOÀN BỘ CƠ SỞ DỮ LIỆU:";
            // 
            // FrmXacNhanKhoiPhucDialog
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(684, 511);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmXacNhanKhoiPhucDialog";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Bước 2: Xác nhận khôi phục toàn bộ";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlChallenge.ResumeLayout(false);
            pnlChallenge.PerformLayout();
            pnlWarningBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlFooter;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnConfirm;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlWarningBox;
        private System.Windows.Forms.Label lblWarningHeader;
        private System.Windows.Forms.Label lblWarningBody;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.Panel pnlChallenge;
        private System.Windows.Forms.Label lblChallengePrompt;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtChallenge;
        private System.Windows.Forms.Label lblSnapshotInfo;
    }
}