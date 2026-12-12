namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmSoSanhPhanBienDialog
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
        pnlHeader.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            pnlBanner = new Panel();
        pnlBanner.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblBannerText = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlFooter = new Panel();
        pnlFooter.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            btnClose = new Components.ModernButton();
            btnInviteReferee3 = new Components.ModernButton();
            _scrollBody = new Panel();
        _scrollBody.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            pnlHeader.SuspendLayout();
            pnlBanner.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pnlBanner);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 10, 20, 0);
            pnlHeader.Size = new Size(1282, 160);
            pnlHeader.TabIndex = 0;
            // 
            // pnlBanner
            // 
            pnlBanner.Controls.Add(lblBannerText);
            pnlBanner.Dock = DockStyle.Bottom;
            pnlBanner.Location = new Point(20, 120);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Padding = new Padding(14, 8, 14, 8);
            pnlBanner.Size = new Size(1242, 40);
            pnlBanner.TabIndex = 2;
            // 
            // lblBannerText
            // 
            lblBannerText.AutoEllipsis = true;
            lblBannerText.Dock = DockStyle.Fill;
            lblBannerText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblBannerText.Location = new Point(14, 8);
            lblBannerText.Name = "lblBannerText";
            lblBannerText.Size = new Size(1214, 24);
            lblBannerText.TabIndex = 0;
            lblBannerText.Text = "Đang đối chiếu kết quả đánh giá của các chuyên gia phản biện...";
            lblBannerText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(20, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1242, 56);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Đang tải dữ liệu hồ sơ bản thảo...";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 76, 129);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(612, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SO SÁNH ĐỐI CHIẾU PHIẾU ĐÁNH GIÁ PHẢN BIỆN";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Controls.Add(btnInviteReferee3);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 771);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(20, 12, 20, 12);
            pnlFooter.Size = new Size(1282, 62);
            pnlFooter.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.BorderRadius = 4;
            btnClose.DialogResult = DialogResult.OK;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(51, 65, 85);
            btnClose.HoverColor = Color.FromArgb(241, 245, 249);
            btnClose.Location = new Point(1162, 12);
            btnClose.Name = "btnClose";
            btnClose.NormalColor = Color.White;
            btnClose.PressedColor = Color.FromArgb(226, 232, 240);
            btnClose.Size = new Size(100, 36);
            btnClose.TabIndex = 0;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnInviteReferee3
            // 
            btnInviteReferee3.BackColor = Color.FromArgb(29, 161, 242);
            btnInviteReferee3.BorderColor = Color.Transparent;
            btnInviteReferee3.BorderRadius = 4;
            btnInviteReferee3.Dock = DockStyle.Left;
            btnInviteReferee3.FlatAppearance.BorderSize = 0;
            btnInviteReferee3.FlatStyle = FlatStyle.Flat;
            btnInviteReferee3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnInviteReferee3.ForeColor = Color.White;
            btnInviteReferee3.HoverColor = Color.FromArgb(13, 141, 220);
            btnInviteReferee3.Location = new Point(20, 12);
            btnInviteReferee3.Name = "btnInviteReferee3";
            btnInviteReferee3.NormalColor = Color.FromArgb(29, 161, 242);
            btnInviteReferee3.PressedColor = Color.FromArgb(8, 40, 68);
            btnInviteReferee3.Size = new Size(240, 36);
            btnInviteReferee3.TabIndex = 1;
            btnInviteReferee3.Text = "Mời chuyên gia phản biện thứ 3";
            btnInviteReferee3.UseVisualStyleBackColor = false;
            btnInviteReferee3.Visible = false;
            // 
            // _scrollBody
            // 
            _scrollBody.AutoScroll = true;
            _scrollBody.Dock = DockStyle.Fill;
            _scrollBody.Location = new Point(0, 160);
            _scrollBody.Name = "scrollBody";
            _scrollBody.Padding = new Padding(16);
            _scrollBody.Size = new Size(1282, 611);
            _scrollBody.TabIndex = 1;
            // 
            // FrmSoSanhPhanBienDialog
            // 
            CancelButton = btnClose;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1282, 833);
            Controls.Add(_scrollBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(15, 23, 42);
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(1000, 650);
            Name = "FrmSoSanhPhanBienDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "So sánh đối chiếu phiếu đánh giá phản biện · JST HUIT";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBanner.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        protected Panel pnlHeader;
        protected Panel pnlBanner;
        protected Label lblBannerText;
        protected Label lblSubtitle;
        protected Label lblTitle;
        protected Panel pnlFooter;
        protected Components.ModernButton btnClose;
        protected Components.ModernButton btnInviteReferee3;
        protected Panel _scrollBody;
    }
}
