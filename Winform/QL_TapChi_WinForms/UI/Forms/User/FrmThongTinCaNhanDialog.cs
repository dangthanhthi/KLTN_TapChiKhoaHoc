using System.Drawing.Drawing2D;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmThongTinCaNhanDialog : Form
{
    private NguoiDung _user = new();
    private readonly NguoiDungService.SelfProfilePin _profilePin = new();
    private Image? _avatarImage;
    private string? _pendingAvatarLocalPath;
    private bool _isAvatarRemoved, _profileBusy, _profileReady, _profileUnknown, _profileInvalid;
    private string? _profileError;
    private readonly Button _profileRetry = new QL_TapChi_WinForms.UI.Components.ActionButton() { Text = "Tải lại" };
    private readonly Label _profileSpecialty = new() { AutoSize = true };
    private TableLayoutPanel _profileBody = null!;
    private readonly QL_TapChi_WinForms.UI.Workflow.WorkflowInputDraft _profileDraft = new();

    public FrmThongTinCaNhanDialog() : this(null) { }
    public FrmThongTinCaNhanDialog(NguoiDung? user)
    {
        _profileInvalid = !_profilePin.IsCurrent || (user != null && user.MaNguoiDung != _profilePin.Id);
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.RemoveReload(_profileRetry);
        ConfigureProfileLayout();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ApplyLanguage();
        btnSave.Click += async (_, _) => await SaveProfileAsync();
        btnCancel.Click += (_, _) => Close();
        btnUploadAvatar.Click += BtnUploadAvatar_Click;
        btnRemoveAvatar.Click += (_, _) => RemovePendingAvatar();
        btnChangePassword.Click += (_, _) =>
        {
            if (!CanEditProfile()) return;
            using var dialog = new FrmDoiMatKhauDialog(); dialog.ShowDialog(this);
            if (!_profilePin.IsCurrent) InvalidateProfile();
        };
        _profileRetry.Click += async (_, _) => await LoadProfileAsync();
        Shown += async (_, _) => await LoadProfileAsync();
        FormClosing += (_, e) => { if (_profileBusy && DialogResult != DialogResult.OK) e.Cancel = true; };
        LanguageService.OnLanguageChanged += ApplyLanguage;
        AuthService.OnRoleModeChanged += InvalidateProfile;
        JournalApiClient.OnSessionExpired += InvalidateProfile;
        Disposed += (_, _) =>
        {
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            AuthService.OnRoleModeChanged -= InvalidateProfile;
            JournalApiClient.OnSessionExpired -= InvalidateProfile;
            ClearPendingAvatar();
        };
        UpdateProfileState();
    }
    private bool CanEditProfile() => _profileReady && !_profileBusy && !_profileUnknown && !_profileInvalid && _profilePin.IsCurrent;
    private async Task LoadProfileAsync()
    {
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive || _profileBusy || _profileUnknown || IsDisposed) return;
        if (_profileInvalid || !_profilePin.IsCurrent) { InvalidateProfile(); return; }
        var restoreDraft = _profileDraft.CaptureChanges();
        _profileBusy = true; _profileReady = false; _profileError = null; UpdateProfileState();
        try
        {
            var data = await NguoiDungService.ReadSelfProfileAsync(_profilePin);
            if (IsDisposed || !_profilePin.IsCurrent || _profileInvalid) return;
            _user = UserEditingCopy.Create(data.User); BindUserData();
            _profileDraft.Accept(txtHoTen, txtDonVi, txtPhone, txtDiaChi, txtQuocGia, txtSoTaiKhoan,
                txtChuTaiKhoan, txtNganHang, cboHocVi, cboHocHam, cboGioiTinh, cboNgonNgu);
            restoreDraft();
            _profileSpecialty.Tag = data.SpecialtyNames;
            _profileReady = true; ApplyLanguage();
            if (_pendingAvatarLocalPath != null || _isAvatarRemoved) return;
            var bytes = await NguoiDungService.ReadAvatarPreviewAsync(_user.AnhDaiDien);
            if (!IsDisposed && _profilePin.IsCurrent && !_profileInvalid && bytes != null) SetPreview(bytes);
        }
        catch (Exception ex) { if (!IsDisposed) _profileError = ex.Message; }
        finally { _profileBusy = false; if (!IsDisposed) UpdateProfileState(); }
    }
    private void InvalidateProfile()
    {
        _profileInvalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            _profileReady = false; _user = new(); ClearPendingAvatar();
            foreach (var text in new[] { txtHoTen, txtTenDangNhap, txtEmail, txtDonVi, txtPhone, txtOrcid, txtDiaChi, txtQuocGia, txtSoTaiKhoan, txtChuTaiKhoan, txtNganHang }) text.Clear();
            foreach (var combo in new[] { cboHocVi, cboHocHam, cboGioiTinh, cboNgonNgu }) combo.SelectedIndex = -1;
            _avatarImage?.Dispose(); _avatarImage = null; pnlAvatarPreview.Invalidate();
            lblUserFullName.Text = lblRoleBadgeText.Text = _profileSpecialty.Text = ""; _profileSpecialty.Tag = null;
            _profileError = LanguageService.CurrentLanguage == "en" ? "The session or role changed. Close this dialog and reopen it." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Đóng hộp này và mở lại.";
            UpdateProfileState();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void BindUserData()
    {
        txtHoTen.Text = _user.HoTen; txtTenDangNhap.Text = _user.TenDangNhap; txtEmail.Text = _user.Email;
        txtDonVi.Text = _user.DonVi; txtPhone.Text = _user.SoDienThoai; txtOrcid.Text = _user.MaORCID;
        txtDiaChi.Text = _user.DiaChi; txtQuocGia.Text = _user.QuocGia; txtSoTaiKhoan.Text = _user.SoTaiKhoan;
        txtChuTaiKhoan.Text = _user.ChuTaiKhoan; txtNganHang.Text = _user.NganHang;
        SelectValue(cboHocVi, _user.HocVi ?? "Không"); SelectValue(cboHocHam, _user.HocHam ?? "Không");
        SelectValue(cboGioiTinh, _user.GioiTinh ?? "Nam"); SelectValue(cboNgonNgu, _user.NgonNgu ?? "Tiếng Việt");
        lblUserFullName.Text = _user.HoTen;
    }
    private static void SelectValue(ComboBox combo, string value)
    {
        if (!combo.Items.Contains(value)) combo.Items.Add(value);
        combo.SelectedItem = value;
    }
    private void ApplyLanguage()
    {
        if (IsDisposed) return;
        bool en = LanguageService.CurrentLanguage == "en";
        Text = lblTitle.Text = en ? "My profile" : "Hồ sơ cá nhân";
        lblSecPersonal.Text = en ? "Personal information" : "Thông tin cá nhân";
        lblSecBanking.Text = en ? "Contact and bank details" : "Liên hệ và ngân hàng";
        lblHoTen.Text = en ? "Full name *:" : "Họ và tên *:"; lblHocVi.Text = en ? "Academic degree:" : "Học vị:";
        lblHocHam.Text = en ? "Academic title:" : "Học hàm:"; lblGioiTinh.Text = en ? "Gender:" : "Giới tính:";
        lblDonVi.Text = en ? "Institution:" : "Đơn vị công tác:"; lblPhone.Text = en ? "Phone number:" : "Điện thoại:";
        lblTenDangNhap.Text = en ? "Username:" : "Tên đăng nhập:"; lblEmail.Text = "Email:";
        lblOrcid.Text = en ? "ORCID · linked on the website:" : "ORCID · liên kết trên web:";
        lblDiaChi.Text = en ? "Contact address:" : "Địa chỉ liên hệ:"; lblQuocGia.Text = en ? "Country:" : "Quốc gia:";
        lblNgonNgu.Text = en ? "Language:" : "Ngôn ngữ:"; lblSoTaiKhoan.Text = en ? "Account number:" : "Số tài khoản:";
        lblChuTaiKhoan.Text = en ? "Account holder:" : "Chủ tài khoản:"; lblNganHang.Text = en ? "Bank name:" : "Ngân hàng:";
        btnChangePassword.Text = en ? "Change password" : "Đổi mật khẩu"; btnSave.Text = en ? "Save changes" : "Lưu";
        btnCancel.Text = en ? "Close" : "Đóng"; btnUploadAvatar.Text = en ? "Change photo" : "Đổi ảnh";
        btnRemoveAvatar.Text = en ? "Remove photo" : "Xóa ảnh"; _profileRetry.Text = en ? "Reload" : "Tải lại";
        lblAvatarHint.Text = string.Empty;
        lblAvatarHint.Visible = false;
        if (_profileReady && !_profileInvalid)
        {
            lblRoleBadgeText.Text = string.Join(", ", _user.DanhSachVaiTro.Select(LanguageService.TranslateRole));
            var names = _profileSpecialty.Tag as string[] ?? [];
            _profileSpecialty.Text = (en ? "Specialties: " : "Chuyên ngành: ") + (names.Length > 0 ? string.Join(", ", names) : en ? "Not specified" : "Chưa có thông tin");
        }
        foreach (var combo in new[] { cboHocVi, cboHocHam, cboGioiTinh, cboNgonNgu }) combo.Refresh();
        UpdateProfileState();
    }
    private void UpdateProfileState()
    {
        if (IsDisposed) return;
        bool en = LanguageService.CurrentLanguage == "en", ready = CanEditProfile();
        _profileBody.Enabled = ready; btnSave.Enabled = btnChangePassword.Enabled = ready;
        btnCancel.Enabled = !_profileBusy;
        _profileRetry.Visible = false;
        _profileRetry.Enabled = !_profileBusy && _profilePin.IsCurrent;
        txtQuocGia.ReadOnly = _user.ProfileContractVersion < 2;
        cboNgonNgu.Enabled = _user.ProfileContractVersion >= 2;
        lblSubtitle.Text = _profileBusy ? (en ? "Please wait…" : "Đang xử lý…") : _profileError ?? (_profileReady && _user.ProfileContractVersion < 2 ? (en ? "Country and language are currently read-only." : "Hiện chỉ có thể xem thông tin quốc gia và ngôn ngữ tại đây.") : "");
        lblSubtitle.Visible = lblSubtitle.Text.Length > 0;
        lblSubtitle.ForeColor = _profileError == null ? Color.FromArgb(100, 116, 139) : Color.FromArgb(185, 28, 28);
        AccountDialogLayout.Button(btnSave, true); AccountDialogLayout.Button(btnChangePassword);
        AccountDialogLayout.Button(btnUploadAvatar, true); AccountDialogLayout.Button(btnRemoveAvatar, danger: true);
    }
    private async Task<bool> SaveProfileAsync()
    {
        if (!CanEditProfile()) return false;
        bool Fail(string message) { _profileError = message; UpdateProfileState(); return false; }
        var draft = UserEditingCopy.Create(_user); draft.HoTen = txtHoTen.Text.Trim();
        if (draft.HoTen.Length is 0 or > 150) return Fail("Họ và tên cần từ 1 đến 150 ký tự.");
        int lastSpace = draft.HoTen.LastIndexOf(' '); draft.HoDem = lastSpace < 0 ? "" : draft.HoTen[..lastSpace]; draft.Ten = lastSpace < 0 ? draft.HoTen : draft.HoTen[(lastSpace + 1)..];
        if (draft.HoDem.Length > 100 || draft.Ten.Length > 50) return Fail("Họ đệm tối đa 100 ký tự, tên tối đa 50 ký tự.");
        draft.DonVi = txtDonVi.Text.Trim(); draft.SoDienThoai = txtPhone.Text.Trim(); draft.DiaChi = txtDiaChi.Text.Trim();
        draft.HocVi = cboHocVi.SelectedItem?.ToString(); draft.HocHam = cboHocHam.SelectedItem?.ToString(); draft.GioiTinh = cboGioiTinh.SelectedItem?.ToString();
        if (_user.ProfileContractVersion >= 2) { draft.NgonNgu = cboNgonNgu.SelectedItem?.ToString(); draft.QuocGia = txtQuocGia.Text.Trim(); }
        if (string.IsNullOrWhiteSpace(draft.NgonNgu) || string.IsNullOrWhiteSpace(draft.QuocGia)) return Fail("Ngôn ngữ và quốc gia không được để trống.");
        draft.SoTaiKhoan = txtSoTaiKhoan.Text.Trim(); draft.ChuTaiKhoan = txtChuTaiKhoan.Text.Trim().ToUpperInvariant(); draft.NganHang = txtNganHang.Text.Trim();
        if (draft.HocHam is "Phó giáo sư" or "Giáo sư" && draft.HocVi is not ("Tiến sĩ" or "TSKH")) return Fail("Học hàm Giáo sư/Phó giáo sư cần học vị Tiến sĩ trở lên.");
        if (draft.DonVi.Length > 255 || draft.SoDienThoai.Length > 20 || draft.DiaChi.Length > 255 || draft.SoTaiKhoan.Length > 50 || draft.ChuTaiKhoan.Length > 150 || draft.NganHang.Length > 150 || draft.QuocGia?.Length > 100) return Fail("Một số thông tin vượt quá độ dài cho phép.");
        var bank = new[] { draft.SoTaiKhoan, draft.ChuTaiKhoan, draft.NganHang };
        if (bank.Any(s => s.Length > 0) && bank.Any(s => s.Length == 0)) return Fail("Nhập đủ ba thông tin ngân hàng hoặc để trống cả ba.");
        _profileBusy = true; _profileError = null; UpdateProfileState(); bool avatarChanged = false;
        try
        {
            if (_isAvatarRemoved || _pendingAvatarLocalPath != null)
            {
                var avatar = await NguoiDungService.ChangeSelfAvatarAsync(_profilePin, _pendingAvatarLocalPath, _isAvatarRemoved);
                if (IsDisposed || !_profilePin.IsCurrent || _profileInvalid) return false;
                if (!avatar.Success) { _profileUnknown = avatar.Uncertain; _profileError = avatar.Error; QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _profileError, true); return false; }
                _user = UserEditingCopy.Create(avatar.User); draft.AnhDaiDien = _user.AnhDaiDien;
                ClearPendingAvatar(); _isAvatarRemoved = false; avatarChanged = true; AuthService.RefreshCurrentUser(_user);
            }
            var result = await NguoiDungService.SaveSelfProfileAsync(_profilePin, draft);
            if (IsDisposed || !_profilePin.IsCurrent || _profileInvalid) return false;
            if (!result.Success) { _profileUnknown = result.Uncertain; _profileError = (avatarChanged ? "Ảnh đã cập nhật; thông tin khác chưa lưu. " : "") + result.Error; QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _profileError, true); return false; }
            _user = UserEditingCopy.Create(result.User); AuthService.RefreshCurrentUser(_user);
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, LanguageService.CurrentLanguage == "en" ? "Your profile has been saved." : "Đã lưu thông tin cá nhân.");
                _profileBusy = false; DialogResult = DialogResult.OK; Close(); return true;
        }
        catch { if (!IsDisposed) { _profileUnknown = true; _profileError = "Chưa rõ kết quả lưu. Đóng hộp này và kiểm tra hồ sơ trước khi thử lại."; if (_profilePin.IsCurrent && !_profileInvalid) QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _profileError, true); } return false; }
        finally { _profileBusy = false; if (!IsDisposed) UpdateProfileState(); }
    }
    private void BtnUploadAvatar_Click(object? sender, EventArgs e)
    {
        if (!CanEditProfile()) return;
        using var picker = new OpenFileDialog { Filter = "JPG/PNG|*.jpg;*.jpeg;*.png", Multiselect = false };
        if (picker.ShowDialog(this) != DialogResult.OK || !CanEditProfile()) return;
        try
        {
            var file = new FileInfo(picker.FileName);
            if (file.Length <= 0 || file.Length > 5 * 1024 * 1024) throw new InvalidOperationException("Ảnh cần có dữ liệu và không vượt quá 5MB.");
            using var stream = new MemoryStream(File.ReadAllBytes(file.FullName)); using var original = Image.FromStream(stream);
            if ((long)original.Width * original.Height > 20_000_000) throw new InvalidOperationException("Ảnh quá lớn. Chọn ảnh có kích thước nhỏ hơn.");
            using var crop = new FrmCatAnhDaiDienDialog(original);
            if (crop.ShowDialog(this) != DialogResult.OK || crop.CroppedImage == null || !CanEditProfile()) return;
            using var cropped = crop.CroppedImage;
            using var bytes = new MemoryStream(); cropped.Save(bytes, System.Drawing.Imaging.ImageFormat.Png); SetPendingAvatar(bytes.ToArray());
        }
        catch (Exception ex) { if (CanEditProfile()) { _profileError = ex.Message; UpdateProfileState(); } }
    }
    private bool SetPendingAvatar(byte[] bytes)
    {
        if (!CanEditProfile() || bytes.Length is 0 or > 5 * 1024 * 1024) return false;
        using var input = new MemoryStream(bytes); using var decoded = Image.FromStream(input);
        if ((long)decoded.Width * decoded.Height > 20_000_000) return false;
        string directory = Path.Combine(Path.GetTempPath(), "KLCN_WF_ProfileAvatar"); Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".png"); decoded.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        ClearPendingAvatar(); _pendingAvatarLocalPath = path; _isAvatarRemoved = false; SetPreview(File.ReadAllBytes(path)); return true;
    }
    private void RemovePendingAvatar()
    {
        if (!CanEditProfile()) return; ClearPendingAvatar(); _isAvatarRemoved = true;
        _avatarImage?.Dispose(); _avatarImage = null; pnlAvatarPreview.Invalidate();
    }
    private void ClearPendingAvatar()
    {
        var path = _pendingAvatarLocalPath; _pendingAvatarLocalPath = null;
        if (path != null) try { File.Delete(path); } catch { }
    }
    private void SetPreview(byte[] bytes)
    {
        try { using var stream = new MemoryStream(bytes); using var image = Image.FromStream(stream); var copy = new Bitmap(image); _avatarImage?.Dispose(); _avatarImage = copy; pnlAvatarPreview.Invalidate(); } catch { }
    }
    private void PaintAvatar(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = Rectangle.Inflate(pnlAvatarPreview.ClientRectangle, -2, -2);
        using var shape = new GraphicsPath(); shape.AddEllipse(bounds);
        var state = e.Graphics.Save(); e.Graphics.SetClip(shape); e.Graphics.Clear(ButtonPalette.Primary);
        if (_avatarImage != null) e.Graphics.DrawImage(_avatarImage, bounds);
        else { var parts = _user.HoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries); string initials = parts.Length == 0 ? "" : string.Concat(parts.First()[0], parts.Last()[0]); using var font = new Font("Segoe UI", 20F, FontStyle.Bold); TextRenderer.DrawText(e.Graphics, initials, font, bounds, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter); }
        e.Graphics.Restore(state);
    }
}
