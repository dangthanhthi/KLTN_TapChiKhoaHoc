namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmXemTruocEmailDialog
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
            lblSubtitle = new Label();
            pnlFooter = new Panel();
            btnSend = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnCopy = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnOutbox = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlBody = new Panel();
            txtBody = new TextBox();
            chkSendCopy = new CheckBox();
            pnlMeta = new Panel();
            lblBodyHeader = new Label();
            txtSubject = new TextBox();
            lblSubjHeader = new Label();
            lblRecipient = new Label();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlMeta.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Font = new Font("Segoe UI", 11F);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 14, 20, 12);
            pnlHeader.Size = new Size(904, 68);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(864, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Xem trước mẫu thư";
            lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.FromArgb(61, 74, 87);
            lblSubtitle.Location = new Point(20, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(864, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.UseMnemonic = false;
            lblSubtitle.Visible = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnSend);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnCopy);
            pnlFooter.Controls.Add(btnOutbox);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Font = new Font("Segoe UI", 11F);
            pnlFooter.Location = new Point(0, 636);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(20, 12, 20, 12);
            pnlFooter.Size = new Size(904, 64);
            pnlFooter.TabIndex = 2;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.AutoSize = true;
            btnSend.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSend.BackColor = Color.FromArgb(29, 161, 242);
            btnSend.BorderColor = Color.Transparent;
            btnSend.BorderRadius = 4;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.HoverColor = Color.FromArgb(13, 141, 220);
            btnSend.Location = new Point(769, 2);
            btnSend.Name = "btnSend";
            btnSend.NormalColor = Color.FromArgb(29, 161, 242);
            btnSend.Padding = new Padding(16, 0, 16, 0);
            btnSend.PressedColor = Color.FromArgb(10, 116, 183);
            btnSend.Size = new Size(115, 50);
            btnSend.TabIndex = 0;
            btnSend.Text = "Tiếp tục";
            btnSend.UseConfiguredColors = false;
            btnSend.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.White;
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 4;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249);
            btnCancel.Location = new Point(641, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = Color.White;
            btnCancel.Padding = new Padding(16, 0, 16, 0);
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240);
            btnCancel.Size = new Size(115, 50);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Quay lại";
            btnCancel.UseConfiguredColors = false;
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnCopy
            // 
            btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCopy.AutoSize = true;
            btnCopy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCopy.BackColor = Color.White;
            btnCopy.BorderColor = Color.FromArgb(203, 213, 225);
            btnCopy.BorderRadius = 4;
            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCopy.ForeColor = Color.FromArgb(51, 65, 85);
            btnCopy.HoverColor = Color.FromArgb(241, 245, 249);
            btnCopy.Location = new Point(417, 2);
            btnCopy.Name = "btnCopy";
            btnCopy.NormalColor = Color.White;
            btnCopy.Padding = new Padding(16, 0, 16, 0);
            btnCopy.PressedColor = Color.FromArgb(226, 232, 240);
            btnCopy.Size = new Size(211, 50);
            btnCopy.TabIndex = 4;
            btnCopy.Text = "Sao chép nội dung";
            btnCopy.UseConfiguredColors = false;
            btnCopy.UseVisualStyleBackColor = false;
            // 
            // btnOutbox
            // 
            btnOutbox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOutbox.AutoSize = true;
            btnOutbox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOutbox.BackColor = Color.White;
            btnOutbox.BorderColor = Color.FromArgb(203, 213, 225);
            btnOutbox.BorderRadius = 4;
            btnOutbox.FlatAppearance.BorderSize = 0;
            btnOutbox.FlatStyle = FlatStyle.Flat;
            btnOutbox.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOutbox.ForeColor = Color.FromArgb(51, 65, 85);
            btnOutbox.HoverColor = Color.FromArgb(241, 245, 249);
            btnOutbox.Location = new Point(20, 2);
            btnOutbox.Name = "btnOutbox";
            btnOutbox.NormalColor = Color.White;
            btnOutbox.Padding = new Padding(16, 0, 16, 0);
            btnOutbox.PressedColor = Color.FromArgb(226, 232, 240);
            btnOutbox.Size = new Size(164, 50);
            btnOutbox.TabIndex = 5;
            btnOutbox.Text = "Nhật ký thư...";
            btnOutbox.UseConfiguredColors = false;
            btnOutbox.UseVisualStyleBackColor = false;
            btnOutbox.Visible = false;
            // 
            // pnlBody
            // 
            pnlBody.AutoScroll = true;
            pnlBody.Controls.Add(txtBody);
            pnlBody.Controls.Add(chkSendCopy);
            pnlBody.Controls.Add(pnlMeta);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Font = new Font("Segoe UI", 11F);
            pnlBody.Location = new Point(0, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(20, 12, 20, 12);
            pnlBody.Size = new Size(904, 568);
            pnlBody.TabIndex = 1;
            // 
            // txtBody
            // 
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.BackColor = Color.White;
            txtBody.Font = new Font("Segoe UI", 11F);
            txtBody.ForeColor = Color.FromArgb(15, 23, 42);
            txtBody.Location = new Point(20, 184);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ReadOnly = true;
            txtBody.Size = new Size(846, 334);
            txtBody.TabIndex = 2;
            // 
            // chkSendCopy
            // 
            chkSendCopy.Dock = DockStyle.Bottom;
            chkSendCopy.Font = new Font("Segoe UI", 11F);
            chkSendCopy.ForeColor = Color.FromArgb(100, 116, 139);
            chkSendCopy.Location = new Point(20, 524);
            chkSendCopy.Name = "chkSendCopy";
            chkSendCopy.Size = new Size(864, 32);
            chkSendCopy.TabIndex = 1;
            chkSendCopy.Text = "Gửi kèm bản sao lưu trữ về hòm thư Tòa soạn (tapchikhoahoc@huit.edu.vn)";
            chkSendCopy.UseVisualStyleBackColor = true;
            chkSendCopy.Visible = false;
            // 
            // pnlMeta
            // 
            pnlMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMeta.Controls.Add(lblBodyHeader);
            pnlMeta.Controls.Add(txtSubject);
            pnlMeta.Controls.Add(lblSubjHeader);
            pnlMeta.Controls.Add(lblRecipient);
            pnlMeta.Font = new Font("Segoe UI", 11F);
            pnlMeta.Location = new Point(20, 12);
            pnlMeta.Name = "pnlMeta";
            pnlMeta.Size = new Size(846, 172);
            pnlMeta.TabIndex = 0;
            // 
            // lblBodyHeader
            // 
            lblBodyHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBodyHeader.Font = new Font("Segoe UI", 11F);
            lblBodyHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblBodyHeader.Location = new Point(0, 140);
            lblBodyHeader.Name = "lblBodyHeader";
            lblBodyHeader.Size = new Size(846, 26);
            lblBodyHeader.TabIndex = 3;
            lblBodyHeader.Text = "Nội dung thư";
            lblBodyHeader.TextAlign = ContentAlignment.BottomLeft;
            lblBodyHeader.UseMnemonic = false;
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.BackColor = Color.White;
            txtSubject.Font = new Font("Segoe UI", 11F);
            txtSubject.ForeColor = Color.FromArgb(15, 23, 42);
            txtSubject.Location = new Point(0, 68);
            txtSubject.Multiline = true;
            txtSubject.Name = "txtSubject";
            txtSubject.ReadOnly = true;
            txtSubject.Size = new Size(846, 62);
            txtSubject.TabIndex = 2;
            // 
            // lblSubjHeader
            // 
            lblSubjHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubjHeader.Font = new Font("Segoe UI", 11F);
            lblSubjHeader.ForeColor = Color.FromArgb(22, 32, 43);
            lblSubjHeader.Location = new Point(0, 38);
            lblSubjHeader.Name = "lblSubjHeader";
            lblSubjHeader.Size = new Size(846, 26);
            lblSubjHeader.TabIndex = 1;
            lblSubjHeader.Text = "Tiêu đề thư";
            lblSubjHeader.TextAlign = ContentAlignment.BottomLeft;
            lblSubjHeader.UseMnemonic = false;
            // 
            // lblRecipient
            // 
            lblRecipient.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRecipient.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecipient.ForeColor = Color.FromArgb(22, 32, 43);
            lblRecipient.Location = new Point(0, 0);
            lblRecipient.Name = "lblRecipient";
            lblRecipient.Size = new Size(846, 28);
            lblRecipient.TabIndex = 0;
            lblRecipient.Text = "Người nhận: ...";
            lblRecipient.TextAlign = ContentAlignment.MiddleLeft;
            lblRecipient.UseMnemonic = false;
            // 
            // FrmXemTruocEmailDialog
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnCancel;
            ClientSize = new Size(904, 700);
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 11F);
            ForeColor = Color.FromArgb(15, 23, 42);
            MinimumSize = new Size(650, 560);
            Name = "FrmXemTruocEmailDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xem trước mẫu thư";
            pnlHeader.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlMeta.ResumeLayout(false);
            pnlMeta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        protected Panel pnlHeader;
        protected Label lblTitle;
        protected Label lblSubtitle;
        protected Panel pnlFooter;
        protected Components.ModernButton btnSend;
        protected Panel pnlSpacer1;
        protected Components.ModernButton btnCancel;
        protected Panel pnlSpacer2;
        protected Components.ModernButton btnCopy;
        protected Components.ModernButton btnOutbox;
        protected Panel pnlBody;
        protected TextBox txtBody;
        protected CheckBox chkSendCopy;
        protected Panel pnlMeta;
        protected Label lblBodyHeader;
        protected TextBox txtSubject;
        protected Label lblSubjHeader;
        protected Label lblRecipient;
    }
}
