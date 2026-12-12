namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmCatAnhDaiDienDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _workingImage?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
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
            btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnSave = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlToolbar = new Panel();
            btnZoomOut = new QL_TapChi_WinForms.UI.Components.ModernButton();
            tbZoom = new TrackBar();
            btnZoomIn = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnRotate = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnCenter = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pbCanvas = new PictureBox();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbZoom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbCanvas).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 10, 20, 10);
            pnlHeader.Size = new Size(592, 65);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(319, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHỈNH SỬA ẢNH ĐẠI DIỆN";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(20, 35);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(561, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "";
            lblSubtitle.Visible = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 466);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(15, 8, 15, 8);
            pnlFooter.Size = new Size(592, 55);
            pnlFooter.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.Transparent;
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 4;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249);
            btnCancel.Location = new Point(331, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = Color.White;
            btnCancel.Padding = new Padding(14, 0, 14, 0);
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240);
            btnCancel.Size = new Size(93, 32);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.AutoSize = true;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.BackColor = Color.Transparent;
            btnSave.BorderColor = Color.FromArgb(29, 161, 242);
            btnSave.BorderRadius = 4;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.HoverColor = Color.FromArgb(10, 116, 183);
            btnSave.Location = new Point(430, 14);
            btnSave.Name = "btnSave";
            btnSave.NormalColor = Color.FromArgb(29, 161, 242);
            btnSave.Padding = new Padding(14, 0, 14, 0);
            btnSave.PressedColor = Color.FromArgb(10, 45, 90);
            btnSave.Size = new Size(147, 32);
            btnSave.TabIndex = 1;
            btnSave.Text = "Cắt & Lưu ảnh";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(241, 245, 249);
            pnlToolbar.Controls.Add(btnZoomOut);
            pnlToolbar.Controls.Add(tbZoom);
            pnlToolbar.Controls.Add(btnZoomIn);
            pnlToolbar.Controls.Add(btnRotate);
            pnlToolbar.Controls.Add(btnCenter);
            pnlToolbar.Dock = DockStyle.Bottom;
            pnlToolbar.Location = new Point(0, 421);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(10, 5, 10, 5);
            pnlToolbar.Size = new Size(592, 45);
            pnlToolbar.TabIndex = 1;
            // 
            // btnZoomOut
            // 
            btnZoomOut.AutoSize = true;
            btnZoomOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnZoomOut.BackColor = Color.Transparent;
            btnZoomOut.BorderColor = Color.FromArgb(203, 213, 225);
            btnZoomOut.BorderRadius = 4;
            btnZoomOut.Cursor = Cursors.Hand;
            btnZoomOut.FlatStyle = FlatStyle.Flat;
            btnZoomOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnZoomOut.ForeColor = Color.FromArgb(51, 65, 85);
            btnZoomOut.HoverColor = Color.FromArgb(241, 245, 249);
            btnZoomOut.Location = new Point(15, 7);
            btnZoomOut.Name = "btnZoomOut";
            btnZoomOut.NormalColor = Color.White;
            btnZoomOut.Padding = new Padding(14, 0, 14, 0);
            btnZoomOut.PressedColor = Color.FromArgb(226, 232, 240);
            btnZoomOut.Size = new Size(75, 32);
            btnZoomOut.TabIndex = 0;
            btnZoomOut.Text = "-";
            btnZoomOut.UseVisualStyleBackColor = false;
            // 
            // tbZoom
            // 
            tbZoom.Location = new Point(53, 7);
            tbZoom.Maximum = 400;
            tbZoom.Minimum = 20;
            tbZoom.Name = "tbZoom";
            tbZoom.Size = new Size(160, 56);
            tbZoom.TabIndex = 1;
            tbZoom.TickStyle = TickStyle.None;
            tbZoom.Value = 100;
            // 
            // btnZoomIn
            // 
            btnZoomIn.AutoSize = true;
            btnZoomIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnZoomIn.BackColor = Color.Transparent;
            btnZoomIn.BorderColor = Color.FromArgb(203, 213, 225);
            btnZoomIn.BorderRadius = 4;
            btnZoomIn.Cursor = Cursors.Hand;
            btnZoomIn.FlatStyle = FlatStyle.Flat;
            btnZoomIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnZoomIn.ForeColor = Color.FromArgb(51, 65, 85);
            btnZoomIn.HoverColor = Color.FromArgb(241, 245, 249);
            btnZoomIn.Location = new Point(219, 7);
            btnZoomIn.Name = "btnZoomIn";
            btnZoomIn.NormalColor = Color.White;
            btnZoomIn.Padding = new Padding(14, 0, 14, 0);
            btnZoomIn.PressedColor = Color.FromArgb(226, 232, 240);
            btnZoomIn.Size = new Size(75, 32);
            btnZoomIn.TabIndex = 2;
            btnZoomIn.Text = "+";
            btnZoomIn.UseVisualStyleBackColor = false;
            // 
            // btnRotate
            // 
            btnRotate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRotate.AutoSize = true;
            btnRotate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRotate.BackColor = Color.Transparent;
            btnRotate.BorderColor = Color.FromArgb(203, 213, 225);
            btnRotate.BorderRadius = 4;
            btnRotate.Cursor = Cursors.Hand;
            btnRotate.FlatStyle = FlatStyle.Flat;
            btnRotate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRotate.ForeColor = Color.FromArgb(51, 65, 85);
            btnRotate.HoverColor = Color.FromArgb(241, 245, 249);
            btnRotate.Location = new Point(348, 7);
            btnRotate.Name = "btnRotate";
            btnRotate.NormalColor = Color.White;
            btnRotate.Padding = new Padding(14, 0, 14, 0);
            btnRotate.PressedColor = Color.FromArgb(226, 232, 240);
            btnRotate.Size = new Size(100, 32);
            btnRotate.TabIndex = 3;
            btnRotate.Text = "Xoay 90°";
            btnRotate.UseVisualStyleBackColor = false;
            // 
            // btnCenter
            // 
            btnCenter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCenter.AutoSize = true;
            btnCenter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCenter.BackColor = Color.Transparent;
            btnCenter.BorderColor = Color.FromArgb(203, 213, 225);
            btnCenter.BorderRadius = 4;
            btnCenter.Cursor = Cursors.Hand;
            btnCenter.FlatStyle = FlatStyle.Flat;
            btnCenter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCenter.ForeColor = Color.FromArgb(51, 65, 85);
            btnCenter.HoverColor = Color.FromArgb(241, 245, 249);
            btnCenter.Location = new Point(475, 7);
            btnCenter.Name = "btnCenter";
            btnCenter.NormalColor = Color.White;
            btnCenter.Padding = new Padding(14, 0, 14, 0);
            btnCenter.PressedColor = Color.FromArgb(226, 232, 240);
            btnCenter.Size = new Size(98, 32);
            btnCenter.TabIndex = 4;
            btnCenter.Text = "Căn giữa";
            btnCenter.UseVisualStyleBackColor = false;
            // 
            // pbCanvas
            // 
            pbCanvas.BackColor = Color.FromArgb(15, 23, 42);
            pbCanvas.Cursor = Cursors.SizeAll;
            pbCanvas.Dock = DockStyle.Fill;
            pbCanvas.Location = new Point(0, 65);
            pbCanvas.Name = "pbCanvas";
            pbCanvas.Size = new Size(592, 356);
            pbCanvas.TabIndex = 3;
            pbCanvas.TabStop = false;
            // 
            // FrmCatAnhDaiDienDialog
            // 
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(592, 521);
            Controls.Add(pbCanvas);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(520, 520);
            Name = "FrmCatAnhDaiDienDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cắt ảnh đại diện · JST";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbZoom).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbCanvas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlFooter;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSave;
        private System.Windows.Forms.Panel pnlToolbar;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnZoomOut;
        private System.Windows.Forms.TrackBar tbZoom;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnZoomIn;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRotate;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCenter;
        private System.Windows.Forms.PictureBox pbCanvas;
    }
}
