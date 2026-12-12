using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmLogin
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblJournalTitle = new System.Windows.Forms.Label();
            this.lblJournalSub = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.pnlBadge = new QL_TapChi_WinForms.UI.Components.JournalBadgePanel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblLoginHeading = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAccountValidation = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordValidation = new System.Windows.Forms.Label();
            this.chkRememberAccount = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnCloseLogin = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnRecovery = new System.Windows.Forms.LinkLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.pnlHeader.Controls.Add(this.lblJournalTitle);
            this.pnlHeader.Controls.Add(this.lblJournalSub);
            this.pnlHeader.Controls.Add(this.pnlBadge);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(600, 92);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlBadge
            // 
            this.pnlBadge.BackColor = System.Drawing.Color.Transparent;
            this.pnlBadge.Location = new System.Drawing.Point(20, 17);
            this.pnlBadge.Name = "pnlBadge";
            this.pnlBadge.Size = new System.Drawing.Size(58, 58);
            this.pnlBadge.TabIndex = 0;
            // 
            // lblJournalTitle
            // 
            this.lblJournalTitle.AutoSize = false;
            this.lblJournalTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblJournalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblJournalTitle.Location = new System.Drawing.Point(90, 20);
            this.lblJournalTitle.Name = "lblJournalTitle";
            this.lblJournalTitle.Size = new System.Drawing.Size(490, 26);
            this.lblJournalTitle.TabIndex = 1;
            this.lblJournalTitle.Text = "TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ";
            this.lblJournalTitle.UseMnemonic = false;
            // 
            // lblJournalSub
            // 
            this.lblJournalSub.AutoSize = false;
            this.lblJournalSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblJournalSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblJournalSub.Location = new System.Drawing.Point(90, 48);
            this.lblJournalSub.Name = "lblJournalSub";
            this.lblJournalSub.Size = new System.Drawing.Size(490, 24);
            this.lblJournalSub.TabIndex = 2;
            this.lblJournalSub.Text = "JOURNAL OF SCIENCE AND TECHNOLOGY";
            this.lblJournalSub.UseMnemonic = false;
            // 
            // lblTagline
            // 
            this.lblTagline.AutoSize = false;
            this.lblTagline.Location = new System.Drawing.Point(90, 74);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(332, 16);
            this.lblTagline.TabIndex = 3;
            this.lblTagline.Visible = false;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblLoginHeading);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.txtEmail);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.chkRememberAccount);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.btnCloseLogin);
            this.pnlCard.Controls.Add(this.btnRecovery);
            this.pnlCard.Location = new System.Drawing.Point(60, 114);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(480, 370);
            this.pnlCard.TabIndex = 1;
            // 
            // lblLoginHeading
            // 
            this.lblLoginHeading.AutoSize = false;
            this.lblLoginHeading.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLoginHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblLoginHeading.Location = new System.Drawing.Point(24, 16);
            this.lblLoginHeading.Name = "lblLoginHeading";
            this.lblLoginHeading.Size = new System.Drawing.Size(432, 42);
            this.lblLoginHeading.TabIndex = 0;
            this.lblLoginHeading.Text = "Đăng nhập";
            this.lblLoginHeading.UseMnemonic = false;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = false;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEmail.Location = new System.Drawing.Point(24, 74);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(432, 24);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Tên đăng nhập hoặc email";
            this.lblEmail.UseMnemonic = false;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtEmail.Location = new System.Drawing.Point(24, 104);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "Nhập tên đăng nhập hoặc email";
            this.txtEmail.Size = new System.Drawing.Size(432, 31);
            this.txtEmail.TabIndex = 0;
            // 
            // lblAccountValidation
            // 
            this.lblAccountValidation.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAccountValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.lblAccountValidation.Location = new System.Drawing.Point(24, 138);
            this.lblAccountValidation.Name = "lblAccountValidation";
            this.lblAccountValidation.Size = new System.Drawing.Size(432, 20);
            this.lblAccountValidation.TabIndex = 3;
            this.lblAccountValidation.Visible = false;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = false;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPassword.Location = new System.Drawing.Point(24, 152);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(432, 24);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Mật khẩu";
            this.lblPassword.UseMnemonic = false;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPassword.Location = new System.Drawing.Point(24, 182);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Nhập mật khẩu";
            this.txtPassword.Size = new System.Drawing.Size(432, 31);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPasswordValidation
            // 
            this.lblPasswordValidation.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblPasswordValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.lblPasswordValidation.Location = new System.Drawing.Point(24, 216);
            this.lblPasswordValidation.Name = "lblPasswordValidation";
            this.lblPasswordValidation.Size = new System.Drawing.Size(432, 20);
            this.lblPasswordValidation.TabIndex = 6;
            this.lblPasswordValidation.Visible = false;
            // 
            // chkRememberAccount
            // 
            this.chkRememberAccount.AutoSize = false;
            this.chkRememberAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkRememberAccount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkRememberAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.chkRememberAccount.Location = new System.Drawing.Point(24, 218);
            this.chkRememberAccount.Name = "chkRememberAccount";
            this.chkRememberAccount.Size = new System.Drawing.Size(432, 26);
            this.chkRememberAccount.TabIndex = 2;
            this.chkRememberAccount.Text = "Ghi nhớ tài khoản";
            this.chkRememberAccount.UseVisualStyleBackColor = true;
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblError.Location = new System.Drawing.Point(24, 220);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(432, 20);
            this.lblError.TabIndex = 7;
            this.lblError.Visible = false;
            // 
            // btnLogin
            // 
            this.btnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(161)))), ((int)(((byte)(242)))));
            this.btnLogin.BorderRadius = 6;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(141)))), ((int)(((byte)(220)))));
            this.btnLogin.Location = new System.Drawing.Point(24, 246);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(161)))), ((int)(((byte)(242)))));
            this.btnLogin.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(116)))), ((int)(((byte)(183)))));
            this.btnLogin.Size = new System.Drawing.Size(210, 44);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnCloseLogin
            // 
            this.btnCloseLogin.BackColor = System.Drawing.Color.White;
            this.btnCloseLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseLogin.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnCloseLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCloseLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCloseLogin.Location = new System.Drawing.Point(246, 246);
            this.btnCloseLogin.Name = "btnCloseLogin";
            this.btnCloseLogin.Size = new System.Drawing.Size(210, 44);
            this.btnCloseLogin.TabIndex = 4;
            this.btnCloseLogin.Text = "Đóng";
            this.btnCloseLogin.UseVisualStyleBackColor = false;
            // 
            // FrmLogin
            // 
            this.btnRecovery.Name = "btnRecovery";
            this.btnRecovery.Text = "Phục hồi hệ thống";
            this.btnRecovery.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRecovery.BackColor = System.Drawing.Color.White;
            this.btnRecovery.ForeColor = System.Drawing.Color.FromArgb(58, 100, 151);
            this.btnRecovery.LinkColor = System.Drawing.Color.FromArgb(58, 100, 151);
            this.btnRecovery.ActiveLinkColor = System.Drawing.Color.FromArgb(3, 105, 161);
            this.btnRecovery.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.btnRecovery.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRecovery.Location = new System.Drawing.Point(24, 306);
            this.btnRecovery.Size = new System.Drawing.Size(432, 28);
            this.btnRecovery.TabIndex = 5;
            this.btnRecovery.TabStop = true;
            this.AcceptButton = this.btnLogin;
            this.CancelButton = this.btnCloseLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 550);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(480, 500);
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập";
            this.pnlHeader.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlBadge;
        private System.Windows.Forms.Label lblJournalTitle;
        private System.Windows.Forms.Label lblJournalSub;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblLoginHeading;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAccountValidation;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordValidation;
        private System.Windows.Forms.CheckBox chkRememberAccount;
        private System.Windows.Forms.Label lblError;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnLogin;
        private QL_TapChi_WinForms.UI.Components.ActionButton btnCloseLogin;
        private System.Windows.Forms.LinkLabel btnRecovery;
    }
}
