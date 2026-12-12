namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmDoiMatKhauDialog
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this._passwordScroll = new System.Windows.Forms.Panel();
            this._passwordBody = new System.Windows.Forms.Panel();
            this.lblOld = new System.Windows.Forms.Label();
            this.txtOldPassword = new System.Windows.Forms.TextBox();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this._passwordStatus = new System.Windows.Forms.Label();
            this._passwordFooter = new System.Windows.Forms.Panel();
            this.btnSave = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.pnlHeader.SuspendLayout();
            this._passwordScroll.SuspendLayout();
            this._passwordBody.SuspendLayout();
            this._passwordFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.pnlHeader.Size = new System.Drawing.Size(604, 82);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(564, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đổi mật khẩu";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = false;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSub.Location = new System.Drawing.Point(20, 50);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(564, 24);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Đang đổi mật khẩu cho tài khoản hiện tại";
            // 
            // _passwordScroll
            // 
            this._passwordScroll.AutoScroll = true;
            this._passwordScroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this._passwordScroll.Controls.Add(this._passwordBody);
            this._passwordScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this._passwordScroll.Location = new System.Drawing.Point(0, 82);
            this._passwordScroll.Name = "_passwordScroll";
            this._passwordScroll.Padding = new System.Windows.Forms.Padding(16);
            this._passwordScroll.Size = new System.Drawing.Size(604, 466);
            this._passwordScroll.TabIndex = 1;
            // 
            // _passwordBody
            // 
            this._passwordBody.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._passwordBody.BackColor = System.Drawing.Color.White;
            this._passwordBody.Controls.Add(this.lblOld);
            this._passwordBody.Controls.Add(this.txtOldPassword);
            this._passwordBody.Controls.Add(this.lblNew);
            this._passwordBody.Controls.Add(this.txtNewPassword);
            this._passwordBody.Controls.Add(this.lblConfirm);
            this._passwordBody.Controls.Add(this.txtConfirmPassword);
            this._passwordBody.Controls.Add(this.chkShowPassword);
            this._passwordBody.Controls.Add(this._passwordStatus);
            this._passwordBody.Location = new System.Drawing.Point(16, 16);
            this._passwordBody.Name = "_passwordBody";
            this._passwordBody.Padding = new System.Windows.Forms.Padding(16);
            this._passwordBody.Size = new System.Drawing.Size(572, 344);
            this._passwordBody.TabIndex = 0;
            // 
            // lblOld
            // 
            this.lblOld.AutoSize = false;
            this.lblOld.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOld.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblOld.Location = new System.Drawing.Point(16, 16);
            this.lblOld.Name = "lblOld";
            this.lblOld.Size = new System.Drawing.Size(540, 24);
            this.lblOld.TabIndex = 0;
            this.lblOld.Text = "Mật khẩu hiện tại *:";
            this.lblOld.UseMnemonic = false;
            // 
            // txtOldPassword
            // 
            this.txtOldPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOldPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtOldPassword.Location = new System.Drawing.Point(16, 44);
            this.txtOldPassword.Name = "txtOldPassword";
            this.txtOldPassword.Size = new System.Drawing.Size(540, 29);
            this.txtOldPassword.TabIndex = 1;
            this.txtOldPassword.UseSystemPasswordChar = true;
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = false;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNew.Location = new System.Drawing.Point(16, 92);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(540, 24);
            this.lblNew.TabIndex = 2;
            this.lblNew.Text = "Mật khẩu mới *:";
            this.lblNew.UseMnemonic = false;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNewPassword.Location = new System.Drawing.Point(16, 120);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(540, 29);
            this.txtNewPassword.TabIndex = 3;
            this.txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = false;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblConfirm.Location = new System.Drawing.Point(16, 168);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(540, 24);
            this.lblConfirm.TabIndex = 4;
            this.lblConfirm.Text = "Nhập lại mật khẩu mới *:";
            this.lblConfirm.UseMnemonic = false;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtConfirmPassword.Location = new System.Drawing.Point(16, 196);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(540, 29);
            this.txtConfirmPassword.TabIndex = 5;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = false;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkShowPassword.Location = new System.Drawing.Point(16, 244);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(540, 26);
            this.chkShowPassword.TabIndex = 6;
            this.chkShowPassword.Text = "Hiện mật khẩu";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // _passwordStatus
            // 
            this._passwordStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._passwordStatus.AutoSize = false;
            this._passwordStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._passwordStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._passwordStatus.Location = new System.Drawing.Point(16, 282);
            this._passwordStatus.Name = "_passwordStatus";
            this._passwordStatus.Size = new System.Drawing.Size(540, 44);
            this._passwordStatus.TabIndex = 7;
            this._passwordStatus.Text = "Sau khi đổi mật khẩu, bạn cần đăng nhập lại.";
            // 
            // _passwordFooter
            // 
            this._passwordFooter.BackColor = System.Drawing.Color.White;
            this._passwordFooter.Controls.Add(this.btnCancel);
            this._passwordFooter.Controls.Add(this.btnSave);
            this._passwordFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._passwordFooter.Location = new System.Drawing.Point(0, 548);
            this._passwordFooter.Name = "_passwordFooter";
            this._passwordFooter.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this._passwordFooter.Size = new System.Drawing.Size(604, 72);
            this._passwordFooter.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(141)))), ((int)(((byte)(220)))));
            this.btnSave.Location = new System.Drawing.Point(434, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(161)))), ((int)(((byte)(242)))));
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Đổi mật khẩu";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancel.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnCancel.Location = new System.Drawing.Point(332, 16);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.NormalColor = System.Drawing.Color.White;
            this.btnCancel.Size = new System.Drawing.Size(92, 40);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // FrmDoiMatKhauDialog
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(604, 620);
            this.Controls.Add(this._passwordScroll);
            this.Controls.Add(this._passwordFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(520, 570);
            this.Name = "FrmDoiMatKhauDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";
            this.pnlHeader.ResumeLayout(false);
            this._passwordScroll.ResumeLayout(false);
            this._passwordBody.ResumeLayout(false);
            this._passwordBody.PerformLayout();
            this._passwordFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader = null!;
        private System.Windows.Forms.Label lblTitle = null!;
        private System.Windows.Forms.Label lblSub = null!;
        private System.Windows.Forms.Panel _passwordScroll = null!;
        private System.Windows.Forms.Panel _passwordBody = null!;
        private System.Windows.Forms.Label lblOld = null!;
        private System.Windows.Forms.TextBox txtOldPassword = null!;
        private System.Windows.Forms.Label lblNew = null!;
        private System.Windows.Forms.TextBox txtNewPassword = null!;
        private System.Windows.Forms.Label lblConfirm = null!;
        private System.Windows.Forms.TextBox txtConfirmPassword = null!;
        private System.Windows.Forms.CheckBox chkShowPassword = null!;
        private System.Windows.Forms.Label _passwordStatus = null!;
        private System.Windows.Forms.Panel _passwordFooter = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSave = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel = null!;
    }
}
