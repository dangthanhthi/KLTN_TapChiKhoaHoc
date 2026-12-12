using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmNguoiDungDialog
{
    private readonly Button _accountRetry = new QL_TapChi_WinForms.UI.Components.ActionButton() { Text = "Tải lại" };
    private readonly Button _accountMore = new QL_TapChi_WinForms.UI.Components.ActionButton() { Text = "Thông tin bổ sung · chỉ xem", AutoSize = true };
    private readonly Label _accountBankNumber = new(), _accountBankOwner = new(), _accountBankName = new();
    private TableLayoutPanel _accountColumns = null!, _accountDetails = null!;
    private bool _accountBusy, _accountSourceReady, _accountUnknown, _accountInvalid, _accountExtended;
    private string? _accountError;
    private int? _accountActor;
    private long _accountSession;
    private int _accountTargetId;

    private bool AccountSessionCurrent() => !_accountInvalid && AuthService.IsLoggedIn
        && AuthService.IsActingAsAdmin() && AuthService.CurrentUser?.MaNguoiDung == _accountActor
        && JournalApiClient.CurrentSessionGeneration == _accountSession;

    private void ConfigureAccountDialog()
    {
        _accountActor = AuthService.CurrentUser?.MaNguoiDung;
        _accountSession = JournalApiClient.CurrentSessionGeneration;
        _accountTargetId = _user.MaNguoiDung;
        FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true;
        MinimumSize = new Size(820, 560);
        pnlLeft.Visible = pnlRight.Visible = false;
        var left = AccountDialogLayout.Stack(this);
        var right = AccountDialogLayout.Stack(this);
        _accountColumns = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Top,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8), BackColor = Color.FromArgb(244, 248, 252) };
        _accountColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _accountColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _accountColumns.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _accountColumns.Controls.Add(left, 0, 0); _accountColumns.Controls.Add(right, 1, 0);
        pnlMain.Padding = Padding.Empty; pnlMain.AutoScroll = true; pnlMain.Controls.Add(_accountColumns);
        _accountColumns.BringToFront();
        txtOrcid.ReadOnly = true;
        AccountDialogLayout.Heading(lblSectionLeft); AccountDialogLayout.Heading(lblSectionRight);
        AccountDialogLayout.Add(left, lblSectionLeft); AccountDialogLayout.Add(right, lblSectionRight);
        foreach (var pair in new (Label Label, Control Editor)[] {
            (lblHoDem, txtHoDem), (lblTen, txtTen), (lblHocVi, cboHocVi), (lblPhone, txtPhone), (lblDonVi, txtDonVi), (lblOrcid, txtOrcid) })
            AccountDialogLayout.Add(left, AccountDialogLayout.Field(pair.Label, pair.Editor));
        foreach (var pair in new (Label Label, Control Editor)[] {
            (lblEmail, txtEmail), (lblTenDangNhap, txtTenDangNhap) })
            AccountDialogLayout.Add(right, AccountDialogLayout.Field(pair.Label, pair.Editor));
        lblTenDangNhapHint.AutoSize = true; lblTenDangNhapHint.Font = new Font("Segoe UI", 11F);
        lblTenDangNhapHint.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(right, lblTenDangNhapHint);
        if (_accountTargetId == 0)
        {
            AccountDialogLayout.Add(right, AccountDialogLayout.Field(lblPass, txtMatKhau));
            AccountDialogLayout.Add(right, AccountDialogLayout.Field(lblXacNhanMatKhau, txtXacNhanMatKhau));
        }
        else { lblPass.Visible = txtMatKhau.Visible = lblXacNhanMatKhau.Visible = txtXacNhanMatKhau.Visible = false; }
        clbRoles.Font = new Font("Segoe UI", 11F); clbRoles.CheckOnClick = true; clbRoles.IntegralHeight = false;
        clbRoles.Height = 150;
        AccountDialogLayout.Add(right, AccountDialogLayout.Field(lblRoles, clbRoles));
        chkTrangThai.Font = new Font("Segoe UI", 11F); chkTrangThai.AutoSize = true;
        chkTrangThai.CheckAlign = chkTrangThai.TextAlign = ContentAlignment.TopLeft;
        chkTrangThai.Margin = new Padding(0, 2, 0, 12); AccountDialogLayout.Add(right, chkTrangThai);

        _accountDetails = AccountDialogLayout.Stack(this); _accountDetails.Visible = false;
        lblChuyenNganhHint.AutoSize = true; lblChuyenNganhHint.Font = new Font("Segoe UI", 11F);
        AccountDialogLayout.Add(_accountDetails, lblChuyenNganhHint);
        foreach (var pair in new (Label Label, Control Editor)[] {
            (lblChuyenNganh, cboChuyenNganh), (lblHocHam, cboHocHam), (lblGioiTinh, cboGioiTinh),
            (lblNgonNgu, cboNgonNgu), (lblQuocGia, cboQuocGia), (lblDiaChi, txtDiaChi),
            (_accountBankNumber, txtSoTaiKhoan), (_accountBankOwner, txtChuTaiKhoan), (_accountBankName, txtNganHang) })
        {
            if (pair.Editor is TextBox text) text.ReadOnly = true; else pair.Editor.Enabled = false;
            AccountDialogLayout.Add(_accountDetails, AccountDialogLayout.Field(pair.Label, pair.Editor));
        }
        _accountMore.Font = new Font("Segoe UI", 11F); _accountMore.FlatStyle = FlatStyle.Flat;
        _accountMore.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _accountMore.MinimumSize = new Size(0, 40); _accountMore.Click += (_, _) => _accountDetails.Visible = !_accountDetails.Visible;
        AccountDialogLayout.Add(left, _accountMore); AccountDialogLayout.Add(left, _accountDetails);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.RemoveReload(_accountRetry);
        pnlBottom.Controls.Add(_accountRetry);
        _accountRetry.Click += async (_, _) => await LoadAccountSourceAsync();
        AccountDialogLayout.Shell(this, pnlHeader, lblTitle, lblSub, pnlBottom, btnSave, btnCancel, _accountRetry);
        FormClosing += (_, e) => { if (_accountBusy && DialogResult != DialogResult.OK) e.Cancel = true; };
        Shown += async (_, _) => await LoadAccountSourceAsync();
        AuthService.OnRoleModeChanged += InvalidateAccount;
        JournalApiClient.OnSessionExpired += InvalidateAccount;
        Disposed += (_, _) =>
        {
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            AuthService.OnRoleModeChanged -= InvalidateAccount;
            JournalApiClient.OnSessionExpired -= InvalidateAccount;
            _user.MatKhau = "";
        };
        UpdateAccountState();
    }

    private void InvalidateAccount()
    {
        _accountInvalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            _accountSourceReady = false;
            foreach (var text in new[] { txtHoDem, txtTen, txtTenDangNhap, txtEmail, txtPhone, txtDonVi, txtOrcid,
                txtDiaChi, txtSoTaiKhoan, txtChuTaiKhoan, txtNganHang, txtMatKhau, txtXacNhanMatKhau }) text.Clear();
            clbRoles.Items.Clear();
            foreach (var combo in new[] { cboHocVi, cboHocHam, cboGioiTinh, cboNgonNgu, cboQuocGia, cboChuyenNganh }) combo.SelectedIndex = -1;
            _accountError = LanguageService.CurrentLanguage == "en" ? "The session or role changed. Close this dialog and open it again."
                : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Đóng hộp này và mở lại.";
            UpdateAccountState();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }

    private async Task LoadAccountSourceAsync()
    {
        if (_accountBusy || _accountUnknown || IsDisposed) return;
        if (!AccountSessionCurrent()) { InvalidateAccount(); return; }
        _accountBusy = true; _accountSourceReady = false; _accountError = null; UpdateAccountState();
        try
        {
            var source = await Task.Run(() =>
            {
                var roles = NguoiDungService.GetAllRoles(requireSuccess: true);
                var contract = NguoiDungService.GetProfileContract();
                if (roles.Count == 0 || roles.Any(r => r.MaVaiTro <= 0 || string.IsNullOrWhiteSpace(r.TenVaiTro))
                    || roles.Select(r => r.MaVaiTro).Distinct().Count() != roles.Count)
                    throw new InvalidOperationException("Chưa tải được danh sách vai trò hợp lệ.");
                var users = _accountTargetId == 0 ? null : NguoiDungService.GetAllUsers(requireSuccess: true);
                var matches = users?.Where(u => u.MaNguoiDung == _accountTargetId).ToList();
                if (_accountTargetId > 0 && matches?.Count != 1) throw new InvalidOperationException("Không tìm thấy đúng tài khoản cần sửa.");
                if (matches?.Single().DanhSachVaiTro.Any(name => !roles.Any(r => r.TenVaiTro == name)) == true)
                    throw new InvalidOperationException("Vai trò của tài khoản không khớp danh mục hiện tại. Đóng và mở lại hồ sơ.");
                var user = matches?.Single();
                if (contract.Version == 2 && user != null && (user.ProfileContractVersion != 2
                    || user.DanhSachChuyenNganh.Distinct().Count() != user.DanhSachChuyenNganh.Count
                    || user.DanhSachChuyenNganh.Any(id => !contract.ChuyenNganhs.Any(c => c.MaChuyenNganh == id))
                    || (user.MaChuyenNganhChinh.HasValue && !user.DanhSachChuyenNganh.Contains(user.MaChuyenNganhChinh.Value))))
                    throw new InvalidOperationException("Thông tin hồ sơ hoặc chuyên ngành đã thay đổi. Đóng và mở lại hồ sơ.");
                return (roles, user, contract);
            });
            if (IsDisposed || Disposing || !AccountSessionCurrent()) return;
            if (source.user != null) _user = UserEditingCopy.Create(source.user);
            _accountExtended = source.contract.Version == 2;
            cboChuyenNganh.Items.Clear(); cboChuyenNganh.SelectedIndex = -1;
            foreach (var category in source.contract.ChuyenNganhs) cboChuyenNganh.Items.Add(new CategoryItem(category));
            clbRoles.Items.Clear();
            foreach (var role in source.roles) clbRoles.Items.Add(new RoleItem(role));
            clbRoles.Height = Math.Min(8, source.roles.Count) * clbRoles.ItemHeight + 8;
            BindUser();
            if (!_accountExtended)
                foreach (var combo in new[] { cboHocHam, cboGioiTinh, cboNgonNgu, cboQuocGia }) combo.SelectedIndex = -1;
            _accountDetails.Visible = _accountExtended;
            _accountSourceReady = true;
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing) { _accountError = ex.Message; _accountSourceReady = false; clbRoles.Items.Clear(); }
        }
        finally { _accountBusy = false; if (!IsDisposed && !Disposing) UpdateAccountState(); }
    }

    private void UpdateAccountState()
    {
        bool en = LanguageService.CurrentLanguage == "en";
        bool ready = _accountSourceReady && !_accountBusy && !_accountUnknown && AccountSessionCurrent();
        _accountColumns.Enabled = ready;
        btnSave.Enabled = ready;
        btnCancel.Enabled = !_accountBusy;
        _accountRetry.Enabled = !_accountBusy && !_accountUnknown && AccountSessionCurrent();
        _accountRetry.Visible = false;
        chkTrangThai.Enabled = ready && _accountTargetId != _accountActor;
        _accountMore.Text = _accountExtended ? (en ? "Additional information" : "Thông tin bổ sung")
            : (en ? "Extended information · read-only" : "Thông tin bổ sung · chỉ xem");
        foreach (var text in new[] { txtDiaChi, txtSoTaiKhoan, txtChuTaiKhoan, txtNganHang }) text.ReadOnly = !_accountExtended;
        foreach (var combo in new[] { cboHocHam, cboGioiTinh, cboNgonNgu, cboQuocGia, cboChuyenNganh }) combo.Enabled = _accountExtended;
        lblChuyenNganhHint.Text = _accountExtended
            ? (en ? "Changing the primary specialty keeps all other specialties. ORCID is linked on the website."
                : "Đổi chuyên ngành chính vẫn giữ các chuyên ngành khác. ORCID được liên kết trên web.")
            : (en ? "Extended information is currently read-only."
                : "Hiện chỉ có thể xem thông tin bổ sung tại đây.");
        _accountBankNumber.Text = en ? "Account number:" : "Số tài khoản:";
        _accountBankOwner.Text = en ? "Account holder:" : "Chủ tài khoản:";
        _accountBankName.Text = en ? "Bank name:" : "Ngân hàng:";
        lblSub.Text = _accountBusy ? (en ? "Please wait…" : "Đang xử lý…") : _accountError ?? "";
        lblSub.Visible = lblSub.Text.Length > 0;
        lblSub.ForeColor = _accountError == null ? Color.FromArgb(100, 116, 139) : Color.FromArgb(185, 28, 28);
        AccountDialogLayout.Button(btnSave, true);
    }
}
