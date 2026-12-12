using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmThongTinCaNhanDialog
{
    private void ConfigureProfileLayout()
    {
        SuspendLayout();
        FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimumSize = new Size(860, 600); Size = new Size(1100, 820);
        pnlContent.Controls.Clear(); pnlContent.Padding = Padding.Empty; pnlContent.AutoScroll = true;
        _profileBody = new TableLayoutPanel { ColumnCount = 1, RowCount = 0, Dock = DockStyle.Top, AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(12), Margin = Padding.Empty, BackColor = Color.FromArgb(244, 248, 252) };
        _profileBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pnlContent.Controls.Add(_profileBody);
        pnlContent.Controls.Add(_profileRetry); _profileRetry.Dock = DockStyle.Top; _profileRetry.Height = 42;
        var avatar = new TableLayoutPanel { ColumnCount = 2, RowCount = 4, AutoSize = true, Dock = DockStyle.Top,
            BackColor = Color.White, Padding = new Padding(12), Margin = new Padding(0, 0, 0, 12) };
        avatar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138)); avatar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++) avatar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlAvatarPreview.Size = new Size(112, 112); pnlAvatarPreview.Margin = new Padding(0, 0, 16, 0); pnlAvatarPreview.Paint += PaintAvatar;
        avatar.Controls.Add(pnlAvatarPreview, 0, 0); avatar.SetRowSpan(pnlAvatarPreview, 4);
        foreach (var label in new[] { lblUserFullName, lblRoleBadgeText, lblAvatarHint }) { label.AutoSize = true; label.Dock = DockStyle.Top; label.MaximumSize = Size.Empty; label.Margin = new Padding(0, 0, 0, 8); }
        lblUserFullName.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold); lblRoleBadgeText.Font = lblAvatarHint.Font = new Font("Segoe UI", 11F);
        avatar.Controls.Add(lblUserFullName, 1, 0); avatar.Controls.Add(lblRoleBadgeText, 1, 1); avatar.Controls.Add(lblAvatarHint, 1, 2);
        flpAvatarActions.Controls.Clear(); flpAvatarActions.AutoSize = true; flpAvatarActions.Dock = DockStyle.Top; flpAvatarActions.Margin = Padding.Empty;
        flpAvatarActions.Controls.Add(btnUploadAvatar); flpAvatarActions.Controls.Add(btnRemoveAvatar);
        btnUploadAvatar.Margin = new Padding(0, 0, 8, 0); btnRemoveAvatar.Margin = Padding.Empty;
        avatar.Controls.Add(flpAvatarActions, 1, 3); AccountDialogLayout.Add(_profileBody, avatar);
        var columns = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Top, AutoSize = true, Margin = Padding.Empty };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        columns.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var personal = AccountDialogLayout.Stack(this); var contact = AccountDialogLayout.Stack(this);
        columns.Controls.Add(personal, 0, 0); columns.Controls.Add(contact, 1, 0); AccountDialogLayout.Add(_profileBody, columns);
        AccountDialogLayout.Heading(lblSecPersonal); AccountDialogLayout.Heading(lblSecBanking);
        AccountDialogLayout.Add(personal, lblSecPersonal); AccountDialogLayout.Add(contact, lblSecBanking);
        foreach (var pair in new (Label Label, Control Editor)[] { (lblHoTen, txtHoTen), (lblHocVi, cboHocVi), (lblHocHam, cboHocHam), (lblGioiTinh, cboGioiTinh), (lblDonVi, txtDonVi), (lblPhone, txtPhone), (lblOrcid, txtOrcid) })
            AccountDialogLayout.Add(personal, AccountDialogLayout.Field(pair.Label, pair.Editor));
        foreach (var pair in new (Label Label, Control Editor)[] { (lblTenDangNhap, txtTenDangNhap), (lblEmail, txtEmail), (lblQuocGia, txtQuocGia), (lblNgonNgu, cboNgonNgu), (lblDiaChi, txtDiaChi), (lblSoTaiKhoan, txtSoTaiKhoan), (lblChuTaiKhoan, txtChuTaiKhoan), (lblNganHang, txtNganHang) })
            AccountDialogLayout.Add(contact, AccountDialogLayout.Field(pair.Label, pair.Editor));
        _profileSpecialty.Font = new Font("Segoe UI", 11F); _profileSpecialty.Dock = DockStyle.Top; _profileSpecialty.Margin = new Padding(0, 8, 0, 8);
        AccountDialogLayout.Add(personal, _profileSpecialty);
        txtTenDangNhap.ReadOnly = txtEmail.ReadOnly = txtOrcid.ReadOnly = true; txtChuTaiKhoan.CharacterCasing = CharacterCasing.Upper;
        foreach (var combo in new[] { cboHocVi, cboHocHam, cboGioiTinh, cboNgonNgu })
            combo.Format += (_, e) =>
            {
                if (LanguageService.CurrentLanguage != "en") return;
                e.Value = e.Value?.ToString() switch { "Không" => "None", "Cử nhân" => "Bachelor", "Kỹ sư" => "Engineer", "Thạc sĩ" => "Master", "Tiến sĩ" => "Doctorate / Ph.D.", "Phó giáo sư" => "Associate Professor", "Giáo sư" => "Professor", "Nam" => "Male", "Nữ" => "Female", "Khác" => "Other", "Tiếng Việt" => "Vietnamese", _ => e.Value };
            };
        AccountDialogLayout.Shell(this, pnlHeader, lblTitle, lblSubtitle, pnlBottom, btnSave, btnCancel, btnChangePassword);
        void WrapAvatar()
        {
            if (IsDisposed) return;
            int width = Math.Max(200, avatar.ClientSize.Width - 175);
            foreach (var label in new[] { lblUserFullName, lblRoleBadgeText, lblAvatarHint }) label.MaximumSize = new Size(width, 0);
            _profileSpecialty.MaximumSize = new Size(Math.Max(180, personal.Width - 30), 0);
        }
        avatar.SizeChanged += (_, _) => WrapAvatar(); personal.SizeChanged += (_, _) => WrapAvatar();
        ResumeLayout(true);
    }
}
