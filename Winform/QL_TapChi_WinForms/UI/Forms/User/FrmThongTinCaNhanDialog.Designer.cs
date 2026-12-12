namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmThongTinCaNhanDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _avatarImage?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnChangePassword = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnSave = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlAvatarSection = new System.Windows.Forms.Panel();
            this.pnlAvatarPreview = new System.Windows.Forms.Panel();
            this.lblUserFullName = new System.Windows.Forms.Label();
            this.lblRoleBadgeText = new System.Windows.Forms.Label();
            this.btnUploadAvatar = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnRemoveAvatar = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.flpAvatarActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            this.lblAvatarHint = new System.Windows.Forms.Label();
            this.lblSecPersonal = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHocVi = new System.Windows.Forms.Label();
            this.cboHocVi = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblHocHam = new System.Windows.Forms.Label();
            this.cboHocHam = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.txtDonVi = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.cboGioiTinh = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblOrcid = new System.Windows.Forms.Label();
            this.txtOrcid = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblQuocGia = new System.Windows.Forms.Label();
            this.txtQuocGia = new System.Windows.Forms.TextBox();
            this.lblNgonNgu = new System.Windows.Forms.Label();
            this.cboNgonNgu = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            this.lblSecBanking = new System.Windows.Forms.Label();
            this.lblSoTaiKhoan = new System.Windows.Forms.Label();
            this.txtSoTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblChuTaiKhoan = new System.Windows.Forms.Label();
            this.txtChuTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblNganHang = new System.Windows.Forms.Label();
            this.txtNganHang = new System.Windows.Forms.TextBox();
            this.pnlHeader.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlAvatarSection.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(24, 12, 24, 10);
            this.pnlHeader.Size = new System.Drawing.Size(724, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(175, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HỒ SƠ CÁ NHÂN";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(24, 38);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(395, 13);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlBottom.Controls.Add(this.btnChangePassword);
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnSave);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 581);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlBottom.Size = new System.Drawing.Size(724, 54);
            this.pnlBottom.TabIndex = 1;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.AutoSize = false;
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.Location = new System.Drawing.Point(20, 11);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(140, 40);
            this.btnChangePassword.TabIndex = 0;
            this.btnChangePassword.Text = "Đổi mật khẩu";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.AutoSize = false;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Location = new System.Drawing.Point(440, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Đóng";
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnCancel.NormalColor = System.Drawing.Color.White;
            btnCancel.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnCancel.PressedColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnCancel.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoSize = false;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(560, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 40);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.pnlAvatarSection);
            this.pnlContent.Controls.Add(this.lblSecPersonal);
            this.pnlContent.Controls.Add(this.lblHoTen);
            this.pnlContent.Controls.Add(this.txtHoTen);
            this.pnlContent.Controls.Add(this.lblHocVi);
            this.pnlContent.Controls.Add(this.cboHocVi);
            this.pnlContent.Controls.Add(this.lblHocHam);
            this.pnlContent.Controls.Add(this.cboHocHam);
            this.pnlContent.Controls.Add(this.lblTenDangNhap);
            this.pnlContent.Controls.Add(this.txtTenDangNhap);
            this.pnlContent.Controls.Add(this.lblEmail);
            this.pnlContent.Controls.Add(this.txtEmail);
            this.pnlContent.Controls.Add(this.lblDonVi);
            this.pnlContent.Controls.Add(this.txtDonVi);
            this.pnlContent.Controls.Add(this.lblPhone);
            this.pnlContent.Controls.Add(this.txtPhone);
            this.pnlContent.Controls.Add(this.lblGioiTinh);
            this.pnlContent.Controls.Add(this.cboGioiTinh);
            this.pnlContent.Controls.Add(this.lblOrcid);
            this.pnlContent.Controls.Add(this.txtOrcid);
            this.pnlContent.Controls.Add(this.lblDiaChi);
            this.pnlContent.Controls.Add(this.txtDiaChi);
            this.pnlContent.Controls.Add(this.lblQuocGia);
            this.pnlContent.Controls.Add(this.txtQuocGia);
            this.pnlContent.Controls.Add(this.lblNgonNgu);
            this.pnlContent.Controls.Add(this.cboNgonNgu);
            this.pnlContent.Controls.Add(this.lblSecBanking);
            this.pnlContent.Controls.Add(this.lblSoTaiKhoan);
            this.pnlContent.Controls.Add(this.txtSoTaiKhoan);
            this.pnlContent.Controls.Add(this.lblChuTaiKhoan);
            this.pnlContent.Controls.Add(this.txtChuTaiKhoan);
            this.pnlContent.Controls.Add(this.lblNganHang);
            this.pnlContent.Controls.Add(this.txtNganHang);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 68);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.pnlContent.Size = new System.Drawing.Size(724, 513);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlAvatarSection
            // 
            this.pnlAvatarSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlAvatarSection.Controls.Add(this.pnlAvatarPreview);
            this.pnlAvatarSection.Controls.Add(this.lblUserFullName);
            this.pnlAvatarSection.Controls.Add(this.lblRoleBadgeText);
            this.pnlAvatarSection.Controls.Add(this.flpAvatarActions);
            this.pnlAvatarSection.Controls.Add(this.lblAvatarHint);
            this.pnlAvatarSection.Location = new System.Drawing.Point(24, 12);
            this.pnlAvatarSection.Name = "pnlAvatarSection";
            this.pnlAvatarSection.Size = new System.Drawing.Size(670, 114);
            this.pnlAvatarSection.TabIndex = 0;
            // 
            // flpAvatarActions
            // 
            this.flpAvatarActions.AutoSize = true;
            this.flpAvatarActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpAvatarActions.Controls.Add(this.btnUploadAvatar);
            this.flpAvatarActions.Controls.Add(this.btnRemoveAvatar);
            this.flpAvatarActions.Location = new System.Drawing.Point(114, 52);
            this.flpAvatarActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpAvatarActions.Name = "flpAvatarActions";
            this.flpAvatarActions.Size = new System.Drawing.Size(210, 32);
            this.flpAvatarActions.TabIndex = 3;
            this.flpAvatarActions.WrapContents = false;
            // 
            // pnlAvatarPreview
            // 
            this.pnlAvatarPreview.BackColor = System.Drawing.Color.Transparent;
            this.pnlAvatarPreview.Location = new System.Drawing.Point(14, 13);
            this.pnlAvatarPreview.Name = "pnlAvatarPreview";
            this.pnlAvatarPreview.Size = new System.Drawing.Size(84, 84);
            this.pnlAvatarPreview.TabIndex = 0;
            // 
            // lblUserFullName
            // 
            this.lblUserFullName.AutoSize = true;
            this.lblUserFullName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUserFullName.Location = new System.Drawing.Point(112, 12);
            this.lblUserFullName.Name = "lblUserFullName";
            this.lblUserFullName.Size = new System.Drawing.Size(100, 21);
            this.lblUserFullName.TabIndex = 1;
            this.lblUserFullName.Text = "Người dùng";
            // 
            // lblRoleBadgeText
            // 
            this.lblRoleBadgeText.AutoSize = true;
            this.lblRoleBadgeText.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadgeText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            this.lblRoleBadgeText.Location = new System.Drawing.Point(113, 34);
            this.lblRoleBadgeText.Name = "lblRoleBadgeText";
            this.lblRoleBadgeText.Size = new System.Drawing.Size(52, 13);
            this.lblRoleBadgeText.TabIndex = 2;
            this.lblRoleBadgeText.Text = "Vai trò: -";
            // 
            // btnUploadAvatar
            // 
            this.btnUploadAvatar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnUploadAvatar.Location = new System.Drawing.Point(0, 0);
            this.btnUploadAvatar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnUploadAvatar.Name = "btnUploadAvatar";
            this.btnUploadAvatar.Size = new System.Drawing.Size(110, 32);
            this.btnUploadAvatar.TabIndex = 0;
            this.btnUploadAvatar.Text = "Đổi ảnh";
            this.btnUploadAvatar.UseVisualStyleBackColor = true;
            // 
            // btnRemoveAvatar
            // 
            this.btnRemoveAvatar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.btnRemoveAvatar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRemoveAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRemoveAvatar.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnRemoveAvatar.Location = new System.Drawing.Point(118, 0);
            this.btnRemoveAvatar.Margin = new System.Windows.Forms.Padding(0);
            this.btnRemoveAvatar.Name = "btnRemoveAvatar";
            this.btnRemoveAvatar.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRemoveAvatar.Size = new System.Drawing.Size(88, 32);
            this.btnRemoveAvatar.TabIndex = 1;
            this.btnRemoveAvatar.Text = "Xóa ảnh";
            this.btnRemoveAvatar.UseVisualStyleBackColor = true;
            // 
            // lblAvatarHint
            // 
            this.lblAvatarHint.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAvatarHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAvatarHint.Location = new System.Drawing.Point(114, 88);
            this.lblAvatarHint.Name = "lblAvatarHint";
            this.lblAvatarHint.Size = new System.Drawing.Size(450, 18);
            this.lblAvatarHint.TabIndex = 4;
            this.lblAvatarHint.Text = "";
            this.lblAvatarHint.Visible = false;
            this.lblAvatarHint.UseMnemonic = false;
            // 
            // lblSecPersonal
            // 
            this.lblSecPersonal.AutoSize = true;
            this.lblSecPersonal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSecPersonal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblSecPersonal.Location = new System.Drawing.Point(24, 135);
            this.lblSecPersonal.Name = "lblSecPersonal";
            this.lblSecPersonal.Size = new System.Drawing.Size(217, 13);
            this.lblSecPersonal.TabIndex = 1;
            this.lblSecPersonal.Text = "THÔNG TIN CÁ NHÂN";
            this.lblSecPersonal.UseMnemonic = false;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.Location = new System.Drawing.Point(24, 159);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(86, 15);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ và tên *:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHoTen.Location = new System.Drawing.Point(24, 181);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(320, 24);
            this.txtHoTen.TabIndex = 3;
            // 
            // lblHocVi
            // 
            this.lblHocVi.AutoSize = true;
            this.lblHocVi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHocVi.Location = new System.Drawing.Point(370, 159);
            this.lblHocVi.Name = "lblHocVi";
            this.lblHocVi.Size = new System.Drawing.Size(100, 15);
            this.lblHocVi.TabIndex = 4;
            this.lblHocVi.Text = "Học vị:";
            // 
            // cboHocVi
            // 
            this.cboHocVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocVi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboHocVi.FormattingEnabled = true;
            this.cboHocVi.Items.AddRange(new object[] {
            "Không",
            "Cử nhân",
            "Kỹ sư",
            "Thạc sĩ",
            "Tiến sĩ",
            "TSKH"});
            this.cboHocVi.Location = new System.Drawing.Point(370, 181);
            this.cboHocVi.Name = "cboHocVi";
            this.cboHocVi.Size = new System.Drawing.Size(150, 24);
            this.cboHocVi.TabIndex = 5;
            // 
            // lblHocHam
            // 
            this.lblHocHam.AutoSize = true;
            this.lblHocHam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHocHam.Location = new System.Drawing.Point(530, 159);
            this.lblHocHam.Name = "lblHocHam";
            this.lblHocHam.Size = new System.Drawing.Size(61, 15);
            this.lblHocHam.TabIndex = 6;
            this.lblHocHam.Text = "Học hàm:";
            // 
            // cboHocHam
            // 
            this.cboHocHam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocHam.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboHocHam.FormattingEnabled = true;
            this.cboHocHam.Items.AddRange(new object[] {
            "Không",
            "Phó giáo sư",
            "Giáo sư"});
            this.cboHocHam.Location = new System.Drawing.Point(530, 181);
            this.cboHocHam.Name = "cboHocHam";
            this.cboHocHam.Size = new System.Drawing.Size(160, 24);
            this.cboHocHam.TabIndex = 7;
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTenDangNhap.Location = new System.Drawing.Point(24, 217);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(95, 15);
            this.lblTenDangNhap.TabIndex = 8;
            this.lblTenDangNhap.Text = "Tên đăng nhập:";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(24, 239);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.ReadOnly = true;
            this.txtTenDangNhap.Size = new System.Drawing.Size(150, 24);
            this.txtTenDangNhap.TabIndex = 9;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(184, 217);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(93, 15);
            this.lblEmail.TabIndex = 10;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.Location = new System.Drawing.Point(184, 239);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(160, 24);
            this.txtEmail.TabIndex = 11;
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDonVi.Location = new System.Drawing.Point(370, 217);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.Size = new System.Drawing.Size(184, 15);
            this.lblDonVi.TabIndex = 12;
            this.lblDonVi.Text = "Đơn vị công tác:";
            // 
            // txtDonVi
            // 
            this.txtDonVi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDonVi.Location = new System.Drawing.Point(370, 239);
            this.txtDonVi.Name = "txtDonVi";
            this.txtDonVi.Size = new System.Drawing.Size(320, 24);
            this.txtDonVi.TabIndex = 13;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(24, 275);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(83, 15);
            this.lblPhone.TabIndex = 14;
            this.lblPhone.Text = "Điện thoại:";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhone.Location = new System.Drawing.Point(24, 297);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(150, 24);
            this.txtPhone.TabIndex = 15;
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.Location = new System.Drawing.Point(184, 275);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(58, 15);
            this.lblGioiTinh.TabIndex = 16;
            this.lblGioiTinh.Text = "Giới tính:";
            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ",
            "Khác"});
            this.cboGioiTinh.Location = new System.Drawing.Point(184, 297);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(160, 24);
            this.cboGioiTinh.TabIndex = 17;
            // 
            // lblOrcid
            // 
            this.lblOrcid.AutoSize = true;
            this.lblOrcid.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrcid.Location = new System.Drawing.Point(370, 275);
            this.lblOrcid.Name = "lblOrcid";
            this.lblOrcid.Size = new System.Drawing.Size(129, 15);
            this.lblOrcid.TabIndex = 18;
            this.lblOrcid.Text = "ORCID:";
            // 
            // txtOrcid
            // 
            this.txtOrcid.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtOrcid.Location = new System.Drawing.Point(370, 297);
            this.txtOrcid.Name = "txtOrcid";
            this.txtOrcid.Size = new System.Drawing.Size(320, 24);
            this.txtOrcid.TabIndex = 19;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDiaChi.Location = new System.Drawing.Point(24, 333);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(89, 15);
            this.lblDiaChi.TabIndex = 20;
            this.lblDiaChi.Text = "Địa chỉ liên hệ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDiaChi.Location = new System.Drawing.Point(24, 355);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(320, 24);
            this.txtDiaChi.TabIndex = 21;
            // 
            // lblQuocGia
            // 
            this.lblQuocGia.AutoSize = true;
            this.lblQuocGia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblQuocGia.Location = new System.Drawing.Point(370, 333);
            this.lblQuocGia.Name = "lblQuocGia";
            this.lblQuocGia.Size = new System.Drawing.Size(59, 15);
            this.lblQuocGia.TabIndex = 22;
            this.lblQuocGia.Text = "Quốc gia:";
            // 
            // txtQuocGia
            // 
            this.txtQuocGia.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtQuocGia.Location = new System.Drawing.Point(370, 355);
            this.txtQuocGia.Name = "txtQuocGia";
            this.txtQuocGia.Size = new System.Drawing.Size(150, 24);
            this.txtQuocGia.TabIndex = 23;
            // 
            // lblNgonNgu
            // 
            this.lblNgonNgu.AutoSize = true;
            this.lblNgonNgu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNgonNgu.Location = new System.Drawing.Point(530, 333);
            this.lblNgonNgu.Name = "lblNgonNgu";
            this.lblNgonNgu.Size = new System.Drawing.Size(65, 15);
            this.lblNgonNgu.TabIndex = 24;
            this.lblNgonNgu.Text = "Ngôn ngữ:";
            // 
            // cboNgonNgu
            // 
            this.cboNgonNgu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNgonNgu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboNgonNgu.FormattingEnabled = true;
            this.cboNgonNgu.Items.AddRange(new object[] {
            "Tiếng Việt",
            "English"});
            this.cboNgonNgu.Location = new System.Drawing.Point(530, 355);
            this.cboNgonNgu.Name = "cboNgonNgu";
            this.cboNgonNgu.Size = new System.Drawing.Size(160, 24);
            this.cboNgonNgu.TabIndex = 25;
            // 
            // lblSecBanking
            // 
            this.lblSecBanking.AutoSize = true;
            this.lblSecBanking.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSecBanking.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblSecBanking.Location = new System.Drawing.Point(24, 397);
            this.lblSecBanking.Name = "lblSecBanking";
            this.lblSecBanking.Size = new System.Drawing.Size(395, 13);
            this.lblSecBanking.TabIndex = 26;
            this.lblSecBanking.Text = "LIÊN HỆ VÀ NGÂN HÀNG";
            this.lblSecBanking.UseMnemonic = false;
            // 
            // lblSoTaiKhoan
            // 
            this.lblSoTaiKhoan.AutoSize = true;
            this.lblSoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSoTaiKhoan.Location = new System.Drawing.Point(24, 421);
            this.lblSoTaiKhoan.Name = "lblSoTaiKhoan";
            this.lblSoTaiKhoan.Size = new System.Drawing.Size(81, 15);
            this.lblSoTaiKhoan.TabIndex = 27;
            this.lblSoTaiKhoan.Text = "Số tài khoản:";
            // 
            // txtSoTaiKhoan
            // 
            this.txtSoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSoTaiKhoan.Location = new System.Drawing.Point(24, 443);
            this.txtSoTaiKhoan.Name = "txtSoTaiKhoan";
            this.txtSoTaiKhoan.Size = new System.Drawing.Size(200, 24);
            this.txtSoTaiKhoan.TabIndex = 28;
            // 
            // lblChuTaiKhoan
            // 
            this.lblChuTaiKhoan.AutoSize = true;
            this.lblChuTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChuTaiKhoan.Location = new System.Drawing.Point(240, 421);
            this.lblChuTaiKhoan.Name = "lblChuTaiKhoan";
            this.lblChuTaiKhoan.Size = new System.Drawing.Size(88, 15);
            this.lblChuTaiKhoan.TabIndex = 29;
            this.lblChuTaiKhoan.Text = "Chủ tài khoản:";
            // 
            // txtChuTaiKhoan
            // 
            this.txtChuTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtChuTaiKhoan.Location = new System.Drawing.Point(240, 443);
            this.txtChuTaiKhoan.Name = "txtChuTaiKhoan";
            this.txtChuTaiKhoan.Size = new System.Drawing.Size(220, 24);
            this.txtChuTaiKhoan.TabIndex = 30;
            // 
            // lblNganHang
            // 
            this.lblNganHang.AutoSize = true;
            this.lblNganHang.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNganHang.Location = new System.Drawing.Point(476, 421);
            this.lblNganHang.Name = "lblNganHang";
            this.lblNganHang.Size = new System.Drawing.Size(133, 15);
            this.lblNganHang.TabIndex = 31;
            this.lblNganHang.Text = "Ngân hàng:";
            // 
            // txtNganHang
            // 
            this.txtNganHang.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNganHang.Location = new System.Drawing.Point(476, 443);
            this.txtNganHang.Name = "txtNganHang";
            this.txtNganHang.Size = new System.Drawing.Size(214, 24);
            this.txtNganHang.TabIndex = 32;
            // 
            // FrmThongTinCaNhanDialog
            // 
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1080, 780); this.MinimumSize = new System.Drawing.Size(860, 600);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.Name = "FrmThongTinCaNhanDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hồ sơ cá nhân";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlAvatarSection.ResumeLayout(false);
            this.pnlAvatarSection.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlBottom;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnChangePassword;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSave;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlAvatarSection;
        private System.Windows.Forms.Panel pnlAvatarPreview;
        private System.Windows.Forms.Label lblUserFullName;
        private System.Windows.Forms.Label lblRoleBadgeText;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnUploadAvatar;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRemoveAvatar;
        private System.Windows.Forms.FlowLayoutPanel flpAvatarActions;
        private System.Windows.Forms.Label lblAvatarHint;
        private System.Windows.Forms.Label lblSecPersonal;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblHocVi;
        private System.Windows.Forms.ComboBox cboHocVi;
        private System.Windows.Forms.Label lblHocHam;
        private System.Windows.Forms.ComboBox cboHocHam;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDonVi;
        private System.Windows.Forms.TextBox txtDonVi;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblOrcid;
        private System.Windows.Forms.TextBox txtOrcid;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblQuocGia;
        private System.Windows.Forms.TextBox txtQuocGia;
        private System.Windows.Forms.Label lblNgonNgu;
        private System.Windows.Forms.ComboBox cboNgonNgu;
        private System.Windows.Forms.Label lblSecBanking;
        private System.Windows.Forms.Label lblSoTaiKhoan;
        private System.Windows.Forms.TextBox txtSoTaiKhoan;
        private System.Windows.Forms.Label lblChuTaiKhoan;
        private System.Windows.Forms.TextBox txtChuTaiKhoan;
        private System.Windows.Forms.Label lblNganHang;
        private System.Windows.Forms.TextBox txtNganHang;
    }
}
