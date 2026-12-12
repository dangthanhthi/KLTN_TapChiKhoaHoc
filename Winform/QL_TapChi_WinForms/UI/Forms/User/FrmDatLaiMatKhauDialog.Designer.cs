using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmDatLaiMatKhauDialog
    {
        private System.ComponentModel.IContainer components = null!;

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
            lblSub = new Label();
            pnlCard = new Panel();
            lblUserInfo = new Label();
            lblAccountDetail = new Label();
            lblRoleDetail = new Label();
            lblNewPass = new Label();
            txtNewPassword = new TextBox();
            btnGenerateRandom = new ModernButton();
            btnCopyPassword = new ModernButton();
            chkRequireChange = new CheckBox();
            lblSecurityNote = new Label();
            pnlFooter = new Panel();
            btnCancel = new ModernButton();
            btnConfirm = new ModernButton();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(23, 19, 23, 19);
            pnlHeader.Size = new Size(640, 93);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblTitle.Location = new Point(23, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(298, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐẶT LẠI MẬT KHẨU";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 11F);
            lblSub.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblSub.Location = new Point(23, 51);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(563, 20);
            lblSub.TabIndex = 1;
            lblSub.Text = "";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblUserInfo);
            pnlCard.Controls.Add(lblAccountDetail);
            pnlCard.Controls.Add(lblRoleDetail);
            pnlCard.Location = new Point(27, 112);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(18, 16, 18, 16);
            pnlCard.Size = new Size(585, 114);
            pnlCard.TabIndex = 1;
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoEllipsis = true;
            lblUserInfo.Dock = DockStyle.Top;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.FromArgb(15, 23, 42);
            lblUserInfo.Location = new Point(18, 70);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(547, 27);
            lblUserInfo.TabIndex = 0;
            lblUserInfo.Text = "Họ tên: Nguyễn Văn A (#10)";
            // 
            // lblAccountDetail
            // 
            lblAccountDetail.AutoEllipsis = true;
            lblAccountDetail.Dock = DockStyle.Top;
            lblAccountDetail.Font = new Font("Segoe UI", 9F);
            lblAccountDetail.ForeColor = Color.FromArgb(51, 65, 85);
            lblAccountDetail.Location = new Point(18, 43);
            lblAccountDetail.Name = "lblAccountDetail";
            lblAccountDetail.Size = new Size(547, 27);
            lblAccountDetail.TabIndex = 1;
            lblAccountDetail.Text = "Email: user@example.com • Tên đăng nhập: user10";
            // 
            // lblRoleDetail
            // 
            lblRoleDetail.AutoEllipsis = true;
            lblRoleDetail.Dock = DockStyle.Top;
            lblRoleDetail.Font = new Font("Segoe UI", 9F);
            lblRoleDetail.ForeColor = Color.FromArgb(100, 116, 139);
            lblRoleDetail.Location = new Point(18, 16);
            lblRoleDetail.Name = "lblRoleDetail";
            lblRoleDetail.Size = new Size(547, 27);
            lblRoleDetail.TabIndex = 2;
            lblRoleDetail.Text = "Vai trò: Tác giả, Phản biện";
            // 
            // lblNewPass
            // 
            lblNewPass.AutoSize = true;
            lblNewPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNewPass.ForeColor = Color.FromArgb(30, 41, 59);
            lblNewPass.Location = new Point(27, 245);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.Size = new Size(171, 20);
            lblNewPass.TabIndex = 2;
            lblNewPass.Text = "Mật khẩu mới:";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            txtNewPassword.ForeColor = Color.FromArgb(30, 41, 59);
            txtNewPassword.Location = new Point(27, 276);
            txtNewPassword.Margin = new Padding(3, 4, 3, 4);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(251, 29);
            txtNewPassword.TabIndex = 3;
            txtNewPassword.Text = "12345678@Huit";
            // 
            // btnGenerateRandom
            // 
            btnGenerateRandom.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGenerateRandom.BackColor = Color.Transparent;
            btnGenerateRandom.BorderColor = Color.Transparent;
            btnGenerateRandom.BorderRadius = 5;
            btnGenerateRandom.FlatStyle = FlatStyle.Flat;
            btnGenerateRandom.Font = new Font("Segoe UI", 9F);
            btnGenerateRandom.ForeColor = Color.White;
            btnGenerateRandom.HoverColor = Color.FromArgb(10, 116, 183);
            btnGenerateRandom.Location = new Point(288, 272);
            btnGenerateRandom.Margin = new Padding(3, 4, 3, 4);
            btnGenerateRandom.Name = "btnGenerateRandom";
            btnGenerateRandom.NormalColor = Color.FromArgb(29, 161, 242);
            btnGenerateRandom.Padding = new Padding(16, 0, 16, 0);
            btnGenerateRandom.PressedColor = Color.FromArgb(10, 45, 90);
            btnGenerateRandom.Size = new Size(178, 37);
            btnGenerateRandom.TabIndex = 4;
            btnGenerateRandom.Text = "Tạo mật khẩu";
            btnGenerateRandom.UseVisualStyleBackColor = true;
            // 
            // btnCopyPassword
            // 
            btnCopyPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCopyPassword.BackColor = Color.Transparent;
            btnCopyPassword.BorderColor = Color.Transparent;
            btnCopyPassword.BorderRadius = 5;
            btnCopyPassword.FlatStyle = FlatStyle.Flat;
            btnCopyPassword.Font = new Font("Segoe UI", 9F);
            btnCopyPassword.ForeColor = Color.White;
            btnCopyPassword.HoverColor = Color.FromArgb(10, 116, 183);
            btnCopyPassword.Location = new Point(475, 272);
            btnCopyPassword.Margin = new Padding(3, 4, 3, 4);
            btnCopyPassword.Name = "btnCopyPassword";
            btnCopyPassword.NormalColor = Color.FromArgb(29, 161, 242);
            btnCopyPassword.Padding = new Padding(16, 0, 16, 0);
            btnCopyPassword.PressedColor = Color.FromArgb(10, 45, 90);
            btnCopyPassword.Size = new Size(137, 37);
            btnCopyPassword.TabIndex = 5;
            btnCopyPassword.Text = "Sao chép";
            btnCopyPassword.UseVisualStyleBackColor = true;
            // 
            // chkRequireChange
            // 
            chkRequireChange.AutoSize = true;
            chkRequireChange.Checked = true;
            chkRequireChange.CheckState = CheckState.Checked;
            chkRequireChange.Font = new Font("Segoe UI", 9F);
            chkRequireChange.ForeColor = Color.FromArgb(51, 65, 85);
            chkRequireChange.Location = new Point(27, 328);
            chkRequireChange.Margin = new Padding(3, 4, 3, 4);
            chkRequireChange.Name = "chkRequireChange";
            chkRequireChange.Size = new Size(516, 24);
            chkRequireChange.TabIndex = 6;
            chkRequireChange.Text = "Yêu cầu người dùng chủ động đổi mật khẩu trong lần đăng nhập đầu tiên";
            chkRequireChange.UseVisualStyleBackColor = true;
            // 
            // lblSecurityNote
            // 
            lblSecurityNote.BackColor = System.Drawing.Color.Transparent;
            lblSecurityNote.BorderStyle = BorderStyle.FixedSingle;
            lblSecurityNote.Font = new Font("Segoe UI", 9F);
            lblSecurityNote.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblSecurityNote.Location = new Point(27, 373);
            lblSecurityNote.Name = "lblSecurityNote";
            lblSecurityNote.Padding = new Padding(11, 11, 11, 11);
            lblSecurityNote.Size = new Size(585, 63);
            lblSecurityNote.TabIndex = 7;
            lblSecurityNote.Text = "Sao chép mật khẩu mới và gửi riêng cho đúng chủ tài khoản qua kênh nội bộ đã xác minh.";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnConfirm);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 462);
            pnlFooter.Margin = new Padding(3, 4, 3, 4);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(640, 71);
            pnlFooter.TabIndex = 8;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.Transparent;
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 5;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249);
            btnCancel.Location = new Point(309, 11);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = Color.White;
            btnCancel.Padding = new Padding(16, 0, 16, 0);
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240);
            btnCancel.Size = new Size(119, 48);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnConfirm.BackColor = Color.Transparent;
            btnConfirm.BorderColor = Color.Transparent;
            btnConfirm.BorderRadius = 5;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.HoverColor = Color.FromArgb(10, 116, 183);
            btnConfirm.Location = new Point(441, 11);
            btnConfirm.Margin = new Padding(3, 4, 3, 4);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.NormalColor = Color.FromArgb(29, 161, 242);
            btnConfirm.Padding = new Padding(16, 0, 16, 0);
            btnConfirm.PressedColor = Color.FromArgb(10, 45, 90);
            btnConfirm.Size = new Size(171, 48);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Đặt lại mật khẩu";
            btnConfirm.UseVisualStyleBackColor = true;
            // 
            // FrmDatLaiMatKhauDialog
            // 
            AcceptButton = btnConfirm;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(640, 533);
            Controls.Add(pnlFooter);
            Controls.Add(lblSecurityNote);
            Controls.Add(chkRequireChange);
            Controls.Add(btnCopyPassword);
            Controls.Add(btnGenerateRandom);
            Controls.Add(txtNewPassword);
            Controls.Add(lblNewPass);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDatLaiMatKhauDialog";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đặt lại mật khẩu tài khoản · JST HUIT";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSub;
        private Panel pnlCard;
        private Label lblUserInfo;
        private Label lblAccountDetail;
        private Label lblRoleDetail;
        private Label lblNewPass;
        private TextBox txtNewPassword;
        private ModernButton btnGenerateRandom;
        private ModernButton btnCopyPassword;
        private CheckBox chkRequireChange;
        private Label lblSecurityNote;
        private Panel pnlFooter;
        private ModernButton btnCancel;
        private ModernButton btnConfirm;
    }
}
