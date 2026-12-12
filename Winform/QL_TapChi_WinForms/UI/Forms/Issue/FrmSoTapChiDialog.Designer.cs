using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmSoTapChiDialog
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this._metadataScroll = new System.Windows.Forms.Panel();
            this._metadataBody = new System.Windows.Forms.TableLayoutPanel();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenSo = new System.Windows.Forms.TextBox();
            this.lblTap = new System.Windows.Forms.Label();
            this.lblSo = new System.Windows.Forms.Label();
            this.lblNam = new System.Windows.Forms.Label();
            this.numTap = new System.Windows.Forms.NumericUpDown();
            this.numSo = new System.Windows.Forms.NumericUpDown();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            this.chkCoPhatHanh = new System.Windows.Forms.CheckBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.dtpPhatHanh = new System.Windows.Forms.DateTimePicker();
            this.cboTrangThai = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblBia = new System.Windows.Forms.Label();
            this.lblTenAnhBia = new System.Windows.Forms.Label();
            this.pnlBiaButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            this.btnChonBia = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnXoaBia = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.picBiaPreview = new System.Windows.Forms.PictureBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.pnlFooterActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnSave = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.pnlHeader.SuspendLayout();
            this._metadataScroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBiaPreview)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(680, 64);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(640, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Chuẩn bị số báo mới";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = false;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblSub.Location = new System.Drawing.Point(20, 52);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(640, 24);
            this.lblSub.TabIndex = 1;
            this.lblSub.Visible = false;
            // 
            // _metadataScroll
            // 
            this._metadataScroll.AutoScroll = true;
            this._metadataScroll.BackColor = System.Drawing.Color.White;
            this._metadataScroll.Controls.Add(this.lblTen);
            this._metadataScroll.Controls.Add(this.txtTenSo);
            this._metadataScroll.Controls.Add(this.lblTap);
            this._metadataScroll.Controls.Add(this.lblSo);
            this._metadataScroll.Controls.Add(this.lblNam);
            this._metadataScroll.Controls.Add(this.numTap);
            this._metadataScroll.Controls.Add(this.numSo);
            this._metadataScroll.Controls.Add(this.numNam);
            this._metadataScroll.Controls.Add(this.chkCoPhatHanh);
            this._metadataScroll.Controls.Add(this.lblTrangThai);
            this._metadataScroll.Controls.Add(this.dtpPhatHanh);
            this._metadataScroll.Controls.Add(this.cboTrangThai);
            this._metadataScroll.Controls.Add(this.lblBia);
            this._metadataScroll.Controls.Add(this.btnChonBia);
            this._metadataScroll.Controls.Add(this.btnXoaBia);
            this._metadataScroll.Controls.Add(this.picBiaPreview);
            this._metadataScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this._metadataScroll.Location = new System.Drawing.Point(0, 64);
            this._metadataScroll.Name = "_metadataScroll";
            this._metadataScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            this._metadataScroll.Size = new System.Drawing.Size(680, 520);
            this._metadataScroll.TabIndex = 1;
            // 
            // _metadataBody
            // 
            this._metadataBody.Location = new System.Drawing.Point(20, 12);
            this._metadataBody.Name = "_metadataBody";
            this._metadataBody.Size = new System.Drawing.Size(640, 480);
            this._metadataBody.TabIndex = 0;
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = false;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTen.Location = new System.Drawing.Point(20, 12);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(640, 24);
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "Tên số tạp chí *:";
            // 
            // txtTenSo
            // 
            this.txtTenSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenSo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTenSo.Location = new System.Drawing.Point(20, 40);
            this.txtTenSo.MaxLength = 300;
            this.txtTenSo.Name = "txtTenSo";
            this.txtTenSo.Size = new System.Drawing.Size(640, 32);
            this.txtTenSo.TabIndex = 1;
            this.txtTenSo.Text = "Tạp chí Khoa học và Công nghệ - Số 1";
            // 
            // lblTap
            // 
            this.lblTap.AutoSize = false;
            this.lblTap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTap.Location = new System.Drawing.Point(20, 84);
            this.lblTap.Name = "lblTap";
            this.lblTap.Size = new System.Drawing.Size(204, 24);
            this.lblTap.TabIndex = 2;
            this.lblTap.Text = "Tập *:";
            // 
            // lblSo
            // 
            this.lblSo.AutoSize = false;
            this.lblSo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSo.Location = new System.Drawing.Point(238, 84);
            this.lblSo.Name = "lblSo";
            this.lblSo.Size = new System.Drawing.Size(204, 24);
            this.lblSo.TabIndex = 3;
            this.lblSo.Text = "Số tạp chí:";
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = false;
            this.lblNam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNam.Location = new System.Drawing.Point(456, 84);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(204, 24);
            this.lblNam.TabIndex = 4;
            this.lblNam.Text = "Năm xuất bản *:";
            // 
            // numTap
            // 
            this.numTap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numTap.Location = new System.Drawing.Point(20, 112);
            this.numTap.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numTap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTap.Name = "numTap";
            this.numTap.Size = new System.Drawing.Size(204, 32);
            this.numTap.TabIndex = 5;
            this.numTap.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numSo
            // 
            this.numSo.Enabled = false;
            this.numSo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numSo.Location = new System.Drawing.Point(238, 112);
            this.numSo.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numSo.Name = "numSo";
            this.numSo.Size = new System.Drawing.Size(204, 32);
            this.numSo.TabIndex = 6;
            this.numSo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numNam
            // 
            this.numNam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numNam.Location = new System.Drawing.Point(456, 112);
            this.numNam.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numNam.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numNam.Size = new System.Drawing.Size(204, 32);
            this.numNam.TabIndex = 7;
            this.numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // chkCoPhatHanh
            // 
            this.chkCoPhatHanh.AutoSize = false;
            this.chkCoPhatHanh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkCoPhatHanh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkCoPhatHanh.Location = new System.Drawing.Point(20, 156);
            this.chkCoPhatHanh.Name = "chkCoPhatHanh";
            this.chkCoPhatHanh.Size = new System.Drawing.Size(422, 26);
            this.chkCoPhatHanh.TabIndex = 8;
            this.chkCoPhatHanh.Text = "Có ngày dự kiến phát hành";
            this.chkCoPhatHanh.UseVisualStyleBackColor = true;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = false;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTrangThai.Location = new System.Drawing.Point(456, 156);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(204, 26);
            this.lblTrangThai.TabIndex = 9;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // dtpPhatHanh
            // 
            this.dtpPhatHanh.CustomFormat = "dd/MM/yyyy";
            this.dtpPhatHanh.Enabled = false;
            this.dtpPhatHanh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dtpPhatHanh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPhatHanh.Location = new System.Drawing.Point(20, 186);
            this.dtpPhatHanh.Name = "dtpPhatHanh";
            this.dtpPhatHanh.Size = new System.Drawing.Size(422, 32);
            this.dtpPhatHanh.TabIndex = 10;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Enabled = false;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] { "Đang biên tập", "Đã đóng" });
            this.cboTrangThai.Location = new System.Drawing.Point(456, 186);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(204, 33);
            this.cboTrangThai.TabIndex = 11;
            // 
            // lblBia
            // 
            this.lblBia.AutoSize = false;
            this.lblBia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBia.Location = new System.Drawing.Point(20, 232);
            this.lblBia.Name = "lblBia";
            this.lblBia.Size = new System.Drawing.Size(340, 24);
            this.lblBia.TabIndex = 12;
            this.lblBia.Text = "Ảnh bìa số tạp chí *:";
            // 
            // lblTenAnhBia
            // 
            this.lblTenAnhBia.AutoEllipsis = true;
            this.lblTenAnhBia.BackColor = System.Drawing.Color.White;
            this.lblTenAnhBia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenAnhBia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(74)))), ((int)(((byte)(87)))));
            this.lblTenAnhBia.Location = new System.Drawing.Point(20, 258);
            this.lblTenAnhBia.Name = "lblTenAnhBia";
            this.lblTenAnhBia.Size = new System.Drawing.Size(640, 24);
            this.lblTenAnhBia.TabIndex = 13;
            this.lblTenAnhBia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTenAnhBia.UseMnemonic = false;
            this.lblTenAnhBia.Visible = false;
            // 
            // pnlBiaButtons
            // 
            this.pnlBiaButtons.Location = new System.Drawing.Point(20, 260);
            this.pnlBiaButtons.Name = "pnlBiaButtons";
            this.pnlBiaButtons.Size = new System.Drawing.Size(640, 44);
            this.pnlBiaButtons.TabIndex = 14;
            // 
            // btnChonBia
            // 
            this.btnChonBia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChonBia.AutoSize = false;
            this.btnChonBia.BackColor = System.Drawing.Color.White;
            this.btnChonBia.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnChonBia.BorderRadius = 6;
            this.btnChonBia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonBia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnChonBia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnChonBia.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnChonBia.Location = new System.Drawing.Point(398, 224);
            this.btnChonBia.Name = "btnChonBia";
            this.btnChonBia.NormalColor = System.Drawing.Color.White;
            this.btnChonBia.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(232)))), ((int)(((byte)(249)))));
            this.btnChonBia.Size = new System.Drawing.Size(152, 40);
            this.btnChonBia.TabIndex = 13;
            this.btnChonBia.Text = "Chọn ảnh bìa...";
            this.btnChonBia.UseConfiguredColors = true;
            this.btnChonBia.UseVisualStyleBackColor = false;
            // 
            // btnXoaBia
            // 
            this.btnXoaBia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoaBia.AutoSize = false;
            this.btnXoaBia.BackColor = System.Drawing.Color.White;
            this.btnXoaBia.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnXoaBia.BorderRadius = 6;
            this.btnXoaBia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaBia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXoaBia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnXoaBia.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnXoaBia.Location = new System.Drawing.Point(560, 224);
            this.btnXoaBia.Name = "btnXoaBia";
            this.btnXoaBia.NormalColor = System.Drawing.Color.White;
            this.btnXoaBia.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(232)))), ((int)(((byte)(249)))));
            this.btnXoaBia.Size = new System.Drawing.Size(100, 40);
            this.btnXoaBia.TabIndex = 14;
            this.btnXoaBia.Text = "Gỡ bỏ";
            this.btnXoaBia.UseConfiguredColors = true;
            this.btnXoaBia.UseVisualStyleBackColor = false;
            // 
            // picBiaPreview
            // 
            this.picBiaPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picBiaPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.picBiaPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBiaPreview.Location = new System.Drawing.Point(20, 272);
            this.picBiaPreview.Name = "picBiaPreview";
            this.picBiaPreview.Size = new System.Drawing.Size(640, 236);
            this.picBiaPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBiaPreview.TabIndex = 15;
            this.picBiaPreview.TabStop = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 584);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            this.pnlFooter.Size = new System.Drawing.Size(680, 66);
            this.pnlFooter.TabIndex = 2;
            // 
            // pnlFooterActions
            // 
            this.pnlFooterActions.Location = new System.Drawing.Point(300, 12);
            this.pnlFooterActions.Name = "pnlFooterActions";
            this.pnlFooterActions.Size = new System.Drawing.Size(360, 42);
            this.pnlFooterActions.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.AutoSize = false;
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancel.BorderRadius = 6;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancel.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(243)))), ((int)(((byte)(252)))));
            this.btnCancel.Location = new System.Drawing.Point(314, 13);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.NormalColor = System.Drawing.Color.White;
            this.btnCancel.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(232)))), ((int)(((byte)(249)))));
            this.btnCancel.Size = new System.Drawing.Size(96, 40);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Đóng";
            this.btnCancel.UseConfiguredColors = true;
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoSize = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(161)))), ((int)(((byte)(242)))));
            this.btnSave.BorderColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderRadius = 6;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(141)))), ((int)(((byte)(220)))));
            this.btnSave.Location = new System.Drawing.Point(420, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(161)))), ((int)(((byte)(242)))));
            this.btnSave.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(116)))), ((int)(((byte)(183)))));
            this.btnSave.Size = new System.Drawing.Size(240, 40);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Tạo số và chuẩn bị nội dung";
            this.btnSave.UseConfiguredColors = true;
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // FrmSoTapChiDialog
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(680, 650);
            this.Controls.Add(this._metadataScroll);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(580, 520);
            this.Name = "FrmSoTapChiDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chuẩn bị số báo mới";
            this.pnlHeader.ResumeLayout(false);
            this._metadataScroll.ResumeLayout(false);
            this._metadataScroll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBiaPreview)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel _metadataScroll;
        private System.Windows.Forms.TableLayoutPanel _metadataBody;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenSo;
        private System.Windows.Forms.Label lblTap;
        private System.Windows.Forms.NumericUpDown numTap;
        private System.Windows.Forms.Label lblSo;
        private System.Windows.Forms.NumericUpDown numSo;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.NumericUpDown numNam;
        private System.Windows.Forms.CheckBox chkCoPhatHanh;
        private System.Windows.Forms.DateTimePicker dtpPhatHanh;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblBia;
        private System.Windows.Forms.Label lblTenAnhBia;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnChonBia;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnXoaBia;
        private System.Windows.Forms.PictureBox picBiaPreview;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.FlowLayoutPanel pnlFooterActions;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSave;
        private Components.ContentComboBox cboTrangThai;
        private Components.RightAlignedFlowLayoutPanel pnlBiaButtons;
    }
}
