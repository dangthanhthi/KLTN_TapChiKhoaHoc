using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmNguoiDungDialog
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
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnSave = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.clbRoles = new System.Windows.Forms.CheckedListBox();
            this.lblRoles = new System.Windows.Forms.Label();
            this.txtOrcid = new System.Windows.Forms.TextBox();
            this.lblOrcid = new System.Windows.Forms.Label();
            this.lblOrcidHint = new System.Windows.Forms.Label();
            this.txtXacNhanMatKhau = new System.Windows.Forms.TextBox();
            this.lblXacNhanMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.lblTenDangNhapHint = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblEmailHint = new System.Windows.Forms.Label();
            this.lblSectionRight = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.cboChuyenNganh = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblChuyenNganh = new System.Windows.Forms.Label();
            this.lblChuyenNganhHint = new System.Windows.Forms.Label();
            this.txtNganHang = new System.Windows.Forms.TextBox();
            this.txtChuTaiKhoan = new System.Windows.Forms.TextBox();
            this.txtSoTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblBanking = new System.Windows.Forms.Label();
            this.lblBankingHint = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDonVi = new System.Windows.Forms.TextBox();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.cboQuocGia = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblQuocGia = new System.Windows.Forms.Label();
            this.cboNgonNgu = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblNgonNgu = new System.Windows.Forms.Label();
            this.cboGioiTinh = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.lblHocHamWarning = new System.Windows.Forms.Label();
            this.cboHocHam = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblHocHam = new System.Windows.Forms.Label();
            this.cboHocVi = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblHocVi = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtHoDem = new System.Windows.Forms.TextBox();
            this.lblHoDem = new System.Windows.Forms.Label();
            this.lblSectionLeft = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlLeft.SuspendLayout();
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
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.pnlHeader.Size = new System.Drawing.Size(984, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(325, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THÔNG TIN TÀI KHOẢN NGƯỜI DÙNG";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSub.Location = new System.Drawing.Point(24, 38);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(610, 15);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "";
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnSave);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 668);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1030, 60);
            this.pnlBottom.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnCancel.BorderRadius = 4;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCancel.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnCancel.Location = new System.Drawing.Point(686, 12);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.NormalColor = System.Drawing.Color.White;
            this.btnCancel.PressedColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy bỏ";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(29, 161, 242);
            this.btnSave.BorderRadius = 4;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverColor = System.Drawing.Color.FromArgb(10, 116, 183);
            this.btnSave.Location = new System.Drawing.Point(818, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.NormalColor = System.Drawing.Color.FromArgb(29, 161, 242);
            this.btnSave.PressedColor = System.Drawing.Color.FromArgb(10, 45, 90);
            this.btnSave.Size = new System.Drawing.Size(188, 40);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu tài khoản";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.pnlRight);
            this.pnlMain.Controls.Add(this.pnlLeft);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 68);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlMain.Size = new System.Drawing.Size(1030, 600);
            this.pnlMain.TabIndex = 1;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRight.Controls.Add(this.chkTrangThai);
            this.pnlRight.Controls.Add(this.clbRoles);
            this.pnlRight.Controls.Add(this.lblRoles);
            this.pnlRight.Controls.Add(this.txtOrcid);
            this.pnlRight.Controls.Add(this.lblOrcid);
            this.pnlRight.Controls.Add(this.lblOrcidHint);
            this.pnlRight.Controls.Add(this.txtXacNhanMatKhau);
            this.pnlRight.Controls.Add(this.lblXacNhanMatKhau);
            this.pnlRight.Controls.Add(this.txtMatKhau);
            this.pnlRight.Controls.Add(this.lblPass);
            this.pnlRight.Controls.Add(this.txtTenDangNhap);
            this.pnlRight.Controls.Add(this.lblTenDangNhap);
            this.pnlRight.Controls.Add(this.lblTenDangNhapHint);
            this.pnlRight.Controls.Add(this.txtEmail);
            this.pnlRight.Controls.Add(this.lblEmail);
            this.pnlRight.Controls.Add(this.lblEmailHint);
            this.pnlRight.Controls.Add(this.lblSectionRight);
            this.pnlRight.Location = new System.Drawing.Point(524, 12);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.pnlRight.Size = new System.Drawing.Size(488, 574);
            this.pnlRight.TabIndex = 1;
            // 
            // chkTrangThai
            // 
            this.chkTrangThai.AutoSize = true;
            this.chkTrangThai.Checked = true;
            this.chkTrangThai.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTrangThai.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.chkTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkTrangThai.Location = new System.Drawing.Point(18, 526);
            this.chkTrangThai.Name = "chkTrangThai";
            this.chkTrangThai.Size = new System.Drawing.Size(342, 21);
            this.chkTrangThai.TabIndex = 16;
            this.chkTrangThai.Text = "Cho phép tài khoản đăng nhập";
            this.chkTrangThai.UseVisualStyleBackColor = true;
            // 
            // clbRoles
            // 
            this.clbRoles.CheckOnClick = true;
            this.clbRoles.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.clbRoles.FormattingEnabled = true;
            this.clbRoles.IntegralHeight = false;
            this.clbRoles.Location = new System.Drawing.Point(18, 400);
            this.clbRoles.Name = "clbRoles";
            this.clbRoles.Size = new System.Drawing.Size(425, 115);
            this.clbRoles.TabIndex = 15;
            // 
            // lblRoles
            // 
            this.lblRoles.AutoSize = true;
            this.lblRoles.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRoles.Location = new System.Drawing.Point(18, 380);
            this.lblRoles.Name = "lblRoles";
            this.lblRoles.Size = new System.Drawing.Size(217, 15);
            this.lblRoles.TabIndex = 14;
            this.lblRoles.Text = "Vai trò *:";
            // 
            // txtOrcid
            // 
            this.txtOrcid.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtOrcid.Location = new System.Drawing.Point(18, 318);
            this.txtOrcid.Name = "txtOrcid";
            this.txtOrcid.Size = new System.Drawing.Size(425, 24);
            this.txtOrcid.TabIndex = 12;
            // 
            // lblOrcid
            // 
            this.lblOrcid.AutoSize = true;
            this.lblOrcid.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOrcid.Location = new System.Drawing.Point(18, 298);
            this.lblOrcid.Name = "lblOrcid";
            this.lblOrcid.Size = new System.Drawing.Size(199, 15);
            this.lblOrcid.TabIndex = 11;
            this.lblOrcid.Text = "ORCID:";
            // 
            // lblOrcidHint
            // 
            this.lblOrcidHint.AutoSize = true;
            this.lblOrcidHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOrcidHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblOrcidHint.Location = new System.Drawing.Point(18, 345);
            this.lblOrcidHint.MaximumSize = new System.Drawing.Size(425, 0);
            this.lblOrcidHint.Name = "lblOrcidHint";
            this.lblOrcidHint.Size = new System.Drawing.Size(415, 13);
            this.lblOrcidHint.TabIndex = 13;
            this.lblOrcidHint.Text = "";
            // 
            // txtXacNhanMatKhau
            // 
            this.txtXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtXacNhanMatKhau.Location = new System.Drawing.Point(235, 252);
            this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            this.txtXacNhanMatKhau.Size = new System.Drawing.Size(208, 24);
            this.txtXacNhanMatKhau.TabIndex = 10;
            this.txtXacNhanMatKhau.UseSystemPasswordChar = true;
            // 
            // lblXacNhanMatKhau
            // 
            this.lblXacNhanMatKhau.AutoSize = true;
            this.lblXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblXacNhanMatKhau.Location = new System.Drawing.Point(235, 232);
            this.lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            this.lblXacNhanMatKhau.Size = new System.Drawing.Size(133, 15);
            this.lblXacNhanMatKhau.TabIndex = 9;
            this.lblXacNhanMatKhau.Text = "Nhập lại mật khẩu *:";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMatKhau.Location = new System.Drawing.Point(18, 252);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(205, 24);
            this.txtMatKhau.TabIndex = 8;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPass.Location = new System.Drawing.Point(18, 232);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(78, 15);
            this.lblPass.TabIndex = 7;
            this.lblPass.Text = "Mật khẩu *:";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTenDangNhap.Location = new System.Drawing.Point(18, 160);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(425, 24);
            this.txtTenDangNhap.TabIndex = 5;
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTenDangNhap.Location = new System.Drawing.Point(18, 140);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(107, 15);
            this.lblTenDangNhap.TabIndex = 4;
            this.lblTenDangNhap.Text = "Tên đăng nhập *:";
            // 
            // lblTenDangNhapHint
            // 
            this.lblTenDangNhapHint.AutoSize = true;
            this.lblTenDangNhapHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTenDangNhapHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTenDangNhapHint.Location = new System.Drawing.Point(18, 187);
            this.lblTenDangNhapHint.MaximumSize = new System.Drawing.Size(425, 0);
            this.lblTenDangNhapHint.Name = "lblTenDangNhapHint";
            this.lblTenDangNhapHint.Size = new System.Drawing.Size(415, 13);
            this.lblTenDangNhapHint.TabIndex = 6;
            this.lblTenDangNhapHint.Text = "";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtEmail.Location = new System.Drawing.Point(18, 68);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(425, 24);
            this.txtEmail.TabIndex = 2;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblEmail.Location = new System.Drawing.Point(18, 48);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(155, 15);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email *:";
            // 
            // lblEmailHint
            // 
            this.lblEmailHint.AutoSize = true;
            this.lblEmailHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEmailHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblEmailHint.Location = new System.Drawing.Point(18, 95);
            this.lblEmailHint.Name = "lblEmailHint";
            this.lblEmailHint.Size = new System.Drawing.Size(319, 13);
            this.lblEmailHint.TabIndex = 3;
            this.lblEmailHint.Text = "";
            // 
            // lblSectionRight
            // 
            this.lblSectionRight.AutoSize = true;
            this.lblSectionRight.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSectionRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(129)))));
            this.lblSectionRight.Location = new System.Drawing.Point(18, 14);
            this.lblSectionRight.Name = "lblSectionRight";
            this.lblSectionRight.Size = new System.Drawing.Size(280, 19);
            this.lblSectionRight.TabIndex = 0;
            this.lblSectionRight.Text = "2. THÔNG TIN ĐĂNG NHẬP & PHÂN QUYỀN";
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeft.Controls.Add(this.cboChuyenNganh);
            this.pnlLeft.Controls.Add(this.lblChuyenNganh);
            this.pnlLeft.Controls.Add(this.lblChuyenNganhHint);
            this.pnlLeft.Controls.Add(this.txtNganHang);
            this.pnlLeft.Controls.Add(this.txtChuTaiKhoan);
            this.pnlLeft.Controls.Add(this.txtSoTaiKhoan);
            this.pnlLeft.Controls.Add(this.lblBanking);
            this.pnlLeft.Controls.Add(this.lblBankingHint);
            this.pnlLeft.Controls.Add(this.txtDiaChi);
            this.pnlLeft.Controls.Add(this.lblDiaChi);
            this.pnlLeft.Controls.Add(this.txtDonVi);
            this.pnlLeft.Controls.Add(this.lblDonVi);
            this.pnlLeft.Controls.Add(this.txtPhone);
            this.pnlLeft.Controls.Add(this.lblPhone);
            this.pnlLeft.Controls.Add(this.cboQuocGia);
            this.pnlLeft.Controls.Add(this.lblQuocGia);
            this.pnlLeft.Controls.Add(this.cboNgonNgu);
            this.pnlLeft.Controls.Add(this.lblNgonNgu);
            this.pnlLeft.Controls.Add(this.cboGioiTinh);
            this.pnlLeft.Controls.Add(this.lblGioiTinh);
            this.pnlLeft.Controls.Add(this.lblHocHamWarning);
            this.pnlLeft.Controls.Add(this.cboHocHam);
            this.pnlLeft.Controls.Add(this.lblHocHam);
            this.pnlLeft.Controls.Add(this.cboHocVi);
            this.pnlLeft.Controls.Add(this.lblHocVi);
            this.pnlLeft.Controls.Add(this.txtTen);
            this.pnlLeft.Controls.Add(this.lblTen);
            this.pnlLeft.Controls.Add(this.txtHoDem);
            this.pnlLeft.Controls.Add(this.lblHoDem);
            this.pnlLeft.Controls.Add(this.lblSectionLeft);
            this.pnlLeft.Location = new System.Drawing.Point(16, 12);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.pnlLeft.Size = new System.Drawing.Size(488, 574);
            this.pnlLeft.TabIndex = 0;
            // 
            // cboChuyenNganh
            // 
            this.cboChuyenNganh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChuyenNganh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboChuyenNganh.FormattingEnabled = true;
            this.cboChuyenNganh.Location = new System.Drawing.Point(18, 495);
            this.cboChuyenNganh.Name = "cboChuyenNganh";
            this.cboChuyenNganh.Size = new System.Drawing.Size(450, 24);
            this.cboChuyenNganh.TabIndex = 28;
            // 
            // lblChuyenNganh
            // 
            this.lblChuyenNganh.AutoSize = true;
            this.lblChuyenNganh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChuyenNganh.Location = new System.Drawing.Point(18, 477);
            this.lblChuyenNganh.Name = "lblChuyenNganh";
            this.lblChuyenNganh.Size = new System.Drawing.Size(262, 15);
            this.lblChuyenNganh.TabIndex = 27;
            this.lblChuyenNganh.Text = "Chuyên ngành chính:";
            // 
            // lblChuyenNganhHint
            // 
            this.lblChuyenNganhHint.AutoSize = true;
            this.lblChuyenNganhHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblChuyenNganhHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(129)))));
            this.lblChuyenNganhHint.Location = new System.Drawing.Point(18, 524);
            this.lblChuyenNganhHint.MaximumSize = new System.Drawing.Size(450, 0);
            this.lblChuyenNganhHint.Name = "lblChuyenNganhHint";
            this.lblChuyenNganhHint.Size = new System.Drawing.Size(419, 13);
            this.lblChuyenNganhHint.TabIndex = 29;
            this.lblChuyenNganhHint.Text = "";
            // 
            // txtNganHang
            // 
            this.txtNganHang.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNganHang.Location = new System.Drawing.Point(304, 420);
            this.txtNganHang.Name = "txtNganHang";
            this.txtNganHang.PlaceholderText = "Tên ngân hàng";
            this.txtNganHang.Size = new System.Drawing.Size(164, 23);
            this.txtNganHang.TabIndex = 25;
            // 
            // txtChuTaiKhoan
            // 
            this.txtChuTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtChuTaiKhoan.Location = new System.Drawing.Point(154, 420);
            this.txtChuTaiKhoan.Name = "txtChuTaiKhoan";
            this.txtChuTaiKhoan.PlaceholderText = "Chủ tài khoản";
            this.txtChuTaiKhoan.Size = new System.Drawing.Size(144, 23);
            this.txtChuTaiKhoan.TabIndex = 24;
            // 
            // txtSoTaiKhoan
            // 
            this.txtSoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSoTaiKhoan.Location = new System.Drawing.Point(18, 420);
            this.txtSoTaiKhoan.Name = "txtSoTaiKhoan";
            this.txtSoTaiKhoan.PlaceholderText = "Số tài khoản";
            this.txtSoTaiKhoan.Size = new System.Drawing.Size(130, 23);
            this.txtSoTaiKhoan.TabIndex = 23;
            // 
            // lblBanking
            // 
            this.lblBanking.AutoSize = true;
            this.lblBanking.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBanking.Location = new System.Drawing.Point(18, 400);
            this.lblBanking.Name = "lblBanking";
            this.lblBanking.Size = new System.Drawing.Size(262, 15);
            this.lblBanking.TabIndex = 22;
            this.lblBanking.Text = "Thông tin ngân hàng:";
            // 
            // lblBankingHint
            // 
            this.lblBankingHint.AutoSize = true;
            this.lblBankingHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBankingHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblBankingHint.Location = new System.Drawing.Point(18, 447);
            this.lblBankingHint.MaximumSize = new System.Drawing.Size(450, 0);
            this.lblBankingHint.Name = "lblBankingHint";
            this.lblBankingHint.Size = new System.Drawing.Size(401, 13);
            this.lblBankingHint.TabIndex = 26;
            this.lblBankingHint.Text = "";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDiaChi.Location = new System.Drawing.Point(18, 360);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(450, 24);
            this.txtDiaChi.TabIndex = 21;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiaChi.Location = new System.Drawing.Point(18, 342);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(89, 15);
            this.lblDiaChi.TabIndex = 20;
            this.lblDiaChi.Text = "Địa chỉ liên hệ:";
            // 
            // txtDonVi
            // 
            this.txtDonVi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDonVi.Location = new System.Drawing.Point(18, 305);
            this.txtDonVi.Name = "txtDonVi";
            this.txtDonVi.Size = new System.Drawing.Size(450, 24);
            this.txtDonVi.TabIndex = 19;
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDonVi.Location = new System.Drawing.Point(18, 287);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.Size = new System.Drawing.Size(182, 15);
            this.lblDonVi.TabIndex = 18;
            this.lblDonVi.Text = "Đơn vị công tác:";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPhone.Location = new System.Drawing.Point(235, 248);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(208, 24);
            this.txtPhone.TabIndex = 17;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPhone.Location = new System.Drawing.Point(235, 230);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(142, 15);
            this.lblPhone.TabIndex = 16;
            this.lblPhone.Text = "Điện thoại:";
            // 
            // cboQuocGia
            // 
            this.cboQuocGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuocGia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboQuocGia.FormattingEnabled = true;
            this.cboQuocGia.Items.AddRange(new object[] {
            "Vietnam",
            "United States",
            "United Kingdom",
            "Japan",
            "South Korea",
            "France",
            "Germany",
            "Australia",
            "Singapore",
            "Khác"});
            this.cboQuocGia.Location = new System.Drawing.Point(18, 248);
            this.cboQuocGia.Name = "cboQuocGia";
            this.cboQuocGia.Size = new System.Drawing.Size(205, 24);
            this.cboQuocGia.TabIndex = 15;
            // 
            // lblQuocGia
            // 
            this.lblQuocGia.AutoSize = true;
            this.lblQuocGia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQuocGia.Location = new System.Drawing.Point(18, 230);
            this.lblQuocGia.Name = "lblQuocGia";
            this.lblQuocGia.Size = new System.Drawing.Size(76, 15);
            this.lblQuocGia.TabIndex = 14;
            this.lblQuocGia.Text = "Quốc gia:";
            // 
            // cboNgonNgu
            // 
            this.cboNgonNgu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNgonNgu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboNgonNgu.FormattingEnabled = true;
            this.cboNgonNgu.Items.AddRange(new object[] {
            "Tiếng Việt",
            "English"});
            this.cboNgonNgu.Location = new System.Drawing.Point(235, 192);
            this.cboNgonNgu.Name = "cboNgonNgu";
            this.cboNgonNgu.Size = new System.Drawing.Size(208, 24);
            this.cboNgonNgu.TabIndex = 13;
            // 
            // lblNgonNgu
            // 
            this.lblNgonNgu.AutoSize = true;
            this.lblNgonNgu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNgonNgu.Location = new System.Drawing.Point(235, 174);
            this.lblNgonNgu.Name = "lblNgonNgu";
            this.lblNgonNgu.Size = new System.Drawing.Size(83, 15);
            this.lblNgonNgu.TabIndex = 12;
            this.lblNgonNgu.Text = "Ngôn ngữ:";
            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ",
            "Khác"});
            this.cboGioiTinh.Location = new System.Drawing.Point(18, 192);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(205, 24);
            this.cboGioiTinh.TabIndex = 11;
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblGioiTinh.Location = new System.Drawing.Point(18, 174);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(76, 15);
            this.lblGioiTinh.TabIndex = 10;
            this.lblGioiTinh.Text = "Giới tính:";
            // 
            // lblHocHamWarning
            // 
            this.lblHocHamWarning.AutoSize = true;
            this.lblHocHamWarning.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHocHamWarning.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            this.lblHocHamWarning.Location = new System.Drawing.Point(18, 150);
            this.lblHocHamWarning.MaximumSize = new System.Drawing.Size(425, 0);
            this.lblHocHamWarning.Name = "lblHocHamWarning";
            this.lblHocHamWarning.Size = new System.Drawing.Size(414, 13);
            this.lblHocHamWarning.TabIndex = 9;
            this.lblHocHamWarning.Text = "Lưu ý: Học hàm Phó giáo sư / Giáo sư yêu cầu Học vị tối thiểu là Tiến sĩ (theo quyết định của Hội đồng Giáo sư Nhà nước).";
            // 
            // cboHocHam
            // 
            this.cboHocHam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocHam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboHocHam.FormattingEnabled = true;
            this.cboHocHam.Items.AddRange(new object[] {
            "Không",
            "Phó giáo sư",
            "Giáo sư"});
            this.cboHocHam.Location = new System.Drawing.Point(235, 122);
            this.cboHocHam.Name = "cboHocHam";
            this.cboHocHam.Size = new System.Drawing.Size(208, 24);
            this.cboHocHam.TabIndex = 8;
            // 
            // lblHocHam
            // 
            this.lblHocHam.AutoSize = true;
            this.lblHocHam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHocHam.Location = new System.Drawing.Point(235, 104);
            this.lblHocHam.Name = "lblHocHam";
            this.lblHocHam.Size = new System.Drawing.Size(78, 15);
            this.lblHocHam.TabIndex = 7;
            this.lblHocHam.Text = "Học hàm:";
            // 
            // cboHocVi
            // 
            this.cboHocVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocVi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboHocVi.FormattingEnabled = true;
            this.cboHocVi.Items.AddRange(new object[] {
            "Không",
            "Cử nhân",
            "Kỹ sư",
            "Thạc sĩ",
            "Tiến sĩ",
            "TSKH"});
            this.cboHocVi.Location = new System.Drawing.Point(18, 122);
            this.cboHocVi.Name = "cboHocVi";
            this.cboHocVi.Size = new System.Drawing.Size(205, 24);
            this.cboHocVi.TabIndex = 6;
            // 
            // lblHocVi
            // 
            this.lblHocVi.AutoSize = true;
            this.lblHocVi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHocVi.Location = new System.Drawing.Point(18, 104);
            this.lblHocVi.Name = "lblHocVi";
            this.lblHocVi.Size = new System.Drawing.Size(63, 15);
            this.lblHocVi.TabIndex = 5;
            this.lblHocVi.Text = "Học vị:";
            // 
            // txtTen
            // 
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTen.Location = new System.Drawing.Point(280, 68);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(163, 24);
            this.txtTen.TabIndex = 4;
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTen.Location = new System.Drawing.Point(280, 48);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(49, 15);
            this.lblTen.TabIndex = 3;
            this.lblTen.Text = "Tên *:";
            // 
            // txtHoDem
            // 
            this.txtHoDem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtHoDem.Location = new System.Drawing.Point(18, 68);
            this.txtHoDem.Name = "txtHoDem";
            this.txtHoDem.Size = new System.Drawing.Size(250, 24);
            this.txtHoDem.TabIndex = 2;
            // 
            // lblHoDem
            // 
            this.lblHoDem.AutoSize = true;
            this.lblHoDem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHoDem.Location = new System.Drawing.Point(18, 48);
            this.lblHoDem.Name = "lblHoDem";
            this.lblHoDem.Size = new System.Drawing.Size(91, 15);
            this.lblHoDem.TabIndex = 1;
            this.lblHoDem.Text = "Họ và tên đệm:";
            // 
            // lblSectionLeft
            // 
            this.lblSectionLeft.AutoSize = true;
            this.lblSectionLeft.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSectionLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(129)))));
            this.lblSectionLeft.Location = new System.Drawing.Point(18, 14);
            this.lblSectionLeft.Name = "lblSectionLeft";
            this.lblSectionLeft.Size = new System.Drawing.Size(248, 19);
            this.lblSectionLeft.TabIndex = 0;
            this.lblSectionLeft.Text = "1. THÔNG TIN CÁ NHÂN";
            // 
            // FrmNguoiDungDialog
            // 
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1030, 728);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmNguoiDungDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý & Đăng ký tài khoản người dùng";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlBottom;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSave;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblSectionLeft;
        private System.Windows.Forms.Label lblSectionRight;
        private System.Windows.Forms.Label lblHoDem;
        private System.Windows.Forms.TextBox txtHoDem;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblHocVi;
        private System.Windows.Forms.ComboBox cboHocVi;
        private System.Windows.Forms.Label lblHocHam;
        private System.Windows.Forms.ComboBox cboHocHam;
        private System.Windows.Forms.Label lblHocHamWarning;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblNgonNgu;
        private System.Windows.Forms.ComboBox cboNgonNgu;
        private System.Windows.Forms.Label lblQuocGia;
        private System.Windows.Forms.ComboBox cboQuocGia;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblDonVi;
        private System.Windows.Forms.TextBox txtDonVi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblBanking;
        private System.Windows.Forms.Label lblBankingHint;
        private System.Windows.Forms.TextBox txtSoTaiKhoan;
        private System.Windows.Forms.TextBox txtChuTaiKhoan;
        private System.Windows.Forms.TextBox txtNganHang;
        private System.Windows.Forms.Label lblChuyenNganh;
        private System.Windows.Forms.ComboBox cboChuyenNganh;
        private System.Windows.Forms.Label lblChuyenNganhHint;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmailHint;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblTenDangNhapHint;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.Label lblOrcid;
        private System.Windows.Forms.TextBox txtOrcid;
        private System.Windows.Forms.Label lblOrcidHint;
        private System.Windows.Forms.Label lblRoles;
        private System.Windows.Forms.CheckedListBox clbRoles;
        private System.Windows.Forms.CheckBox chkTrangThai;
    }
}
