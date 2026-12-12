using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public partial class NguoiDungService
{
    internal sealed class SelfProfilePin
    {
        private readonly NguoiDung? _actor = AuthService.CurrentUser;
        private readonly long _generation = JournalApiClient.CurrentSessionGeneration;
        private readonly long _role = Interlocked.Read(ref _saveRoleVersion);
        private readonly string _mode = AuthService.ActiveRoleMode;
        internal int Id => _actor?.MaNguoiDung ?? 0;
        internal long Generation => _generation;
        internal bool IsCurrent => Id > 0 && AuthService.IsLoggedIn && ReferenceEquals(_actor, AuthService.CurrentUser)
            && _generation == JournalApiClient.CurrentSessionGeneration && _role == Interlocked.Read(ref _saveRoleVersion) && _mode == AuthService.ActiveRoleMode;
    }
    internal sealed record SelfProfileData(NguoiDung User, string[] SpecialtyNames);
    internal sealed record SelfProfileResult(bool Success, NguoiDung? User, string? Error, bool Uncertain = false);

    private static SelfProfileData ParseSelfProfile(JsonElement json, SelfProfilePin pin)
    {
        string[] required = ["maNguoiDung", "tenDangNhap", "hoDem", "ten", "hoTen", "email", "hocVi", "hocHam", "gioiTinh", "ngonNgu", "quocGia", "soDienThoai", "donVi", "diaChi", "soTaiKhoan", "chuTaiKhoan", "nganHang", "maORCID", "anhDaiDien", "vaiTros", "chuyenMonIds", "chuyenMonNames"];
        if (json.ValueKind != JsonValueKind.Object || required.Any(key => !json.TryGetProperty(key, out _))) throw new InvalidOperationException("Hệ thống chưa phản hồi đủ thông tin hồ sơ.");
        var user = json.Deserialize<NguoiDung>(ProfileJsonOptions) ?? throw new InvalidOperationException("Hồ sơ không hợp lệ.");
        user.MatKhau = "";
        user.DanhSachVaiTro = json.GetProperty("vaiTros").EnumerateArray().Select(r => r.GetString() ?? "").ToList();
        user.DanhSachChuyenNganh = json.GetProperty("chuyenMonIds").EnumerateArray().Select(r => r.GetInt32()).ToList();
        var names = json.GetProperty("chuyenMonNames").EnumerateArray().Select(r => r.GetString() ?? "").ToArray();
        if (!pin.IsCurrent || user.MaNguoiDung != pin.Id || string.IsNullOrWhiteSpace(user.HoTen) || string.IsNullOrWhiteSpace(user.Email)
            || user.DanhSachVaiTro.Any(string.IsNullOrWhiteSpace) || !user.DanhSachVaiTro.Order().SequenceEqual(AuthService.CurrentUser!.DanhSachVaiTro.Order())
            || user.DanhSachChuyenNganh.Any(id => id <= 0) || user.DanhSachChuyenNganh.Distinct().Count() != user.DanhSachChuyenNganh.Count
            || names.Length != user.DanhSachChuyenNganh.Count || names.Any(string.IsNullOrWhiteSpace)) throw new InvalidOperationException("Hồ sơ không khớp tài khoản hoặc phiên đang đăng nhập.");
        return new(user, names);
    }
    internal static async Task<SelfProfileData> ReadSelfProfileAsync(SelfProfilePin pin)
    {
        if (!pin.IsCurrent) throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi. Đóng hộp này và mở lại.");
        var response = await JournalApiClient.GetReadAsync("/api/auth/profile").ConfigureAwait(false);
        if (response.StatusCode != 200 || response.Value == null) throw new InvalidOperationException(response.Error ?? "Chưa tải được hồ sơ cá nhân.");
        try { return ParseSelfProfile(response.Value.Value, pin); }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException) { throw new InvalidOperationException("Chưa đọc được đúng và đủ hồ sơ cá nhân.", ex); }
    }
    private static bool SameSelfProfile(NguoiDung wanted, NguoiDung actual)
    {
        static string C(string? s) => s?.Trim() ?? "";
        return wanted.MaNguoiDung == actual.MaNguoiDung && C(wanted.HoTen) == C(actual.HoTen) && C(wanted.HoDem) == C(actual.HoDem) && C(wanted.Ten) == C(actual.Ten)
            && C(wanted.TenDangNhap) == C(actual.TenDangNhap) && C(wanted.Email) == C(actual.Email) && C(wanted.HocVi) == C(actual.HocVi) && C(wanted.HocHam) == C(actual.HocHam)
            && C(wanted.GioiTinh) == C(actual.GioiTinh) && C(wanted.NgonNgu) == C(actual.NgonNgu) && C(wanted.QuocGia) == C(actual.QuocGia)
            && C(wanted.DonVi) == C(actual.DonVi) && C(wanted.DiaChi) == C(actual.DiaChi) && C(wanted.SoDienThoai) == C(actual.SoDienThoai)
            && C(wanted.SoTaiKhoan) == C(actual.SoTaiKhoan) && C(wanted.ChuTaiKhoan) == C(actual.ChuTaiKhoan) && C(wanted.NganHang) == C(actual.NganHang)
            && C(wanted.MaORCID) == C(actual.MaORCID) && C(wanted.AnhDaiDien) == C(actual.AnhDaiDien)
            && wanted.DanhSachVaiTro.Order().SequenceEqual(actual.DanhSachVaiTro.Order()) && wanted.DanhSachChuyenNganh.Order().SequenceEqual(actual.DanhSachChuyenNganh.Order());
    }
    internal static async Task<SelfProfileResult> SaveSelfProfileAsync(SelfProfilePin pin, NguoiDung wanted)
    {
        if (!pin.IsCurrent || wanted.MaNguoiDung != pin.Id) return new(false, null, "Chỉ được sửa hồ sơ của tài khoản đang đăng nhập.");
        var result = await JournalApiClient.PutCommandAsync("/api/auth/profile", new {
            hoTen = wanted.HoTen, hoDem = wanted.HoDem, ten = wanted.Ten, donVi = wanted.DonVi, diaChi = wanted.DiaChi, soDienThoai = wanted.SoDienThoai,
            hocVi = wanted.HocVi, hocHam = wanted.HocHam, gioiTinh = wanted.GioiTinh, soTaiKhoan = wanted.SoTaiKhoan, chuTaiKhoan = wanted.ChuTaiKhoan, nganHang = wanted.NganHang,
            ngonNgu = wanted.ProfileContractVersion >= 2 ? wanted.NgonNgu : null, quocGia = wanted.ProfileContractVersion >= 2 ? wanted.QuocGia : null
        }).ConfigureAwait(false);
        if (!pin.IsCurrent) return new(false, null, "Thông tin đăng nhập đã thay đổi sau khi gửi. Kiểm tra lại hồ sơ.", true);
        if (result.Value == null) return new(false, null, result.Error ?? "Chưa lưu được hồ sơ.", result.OutcomeUncertain);
        try
        {
            var json = result.Value.Value;
            if (!json.TryGetProperty("success", out var success) || success.ValueKind != JsonValueKind.True || !json.TryGetProperty("profile", out var profile)) throw new InvalidOperationException();
            var receipt = ParseSelfProfile(profile, pin).User;
            var readBack = (await ReadSelfProfileAsync(pin).ConfigureAwait(false)).User;
            if (!SameSelfProfile(wanted, receipt) || !SameSelfProfile(wanted, readBack) || !pin.IsCurrent) throw new InvalidOperationException();
            return new(true, readBack, null);
        }
        catch { return new(false, null, "Chưa đọc lại được đầy đủ thông tin đã lưu. Đóng hộp này và kiểm tra hồ sơ trước khi thử lại.", true); }
    }
    internal static async Task<SelfProfileResult> ChangeSelfAvatarAsync(SelfProfilePin pin, string? localPath, bool remove)
    {
        if (!pin.IsCurrent) return new(false, null, "Thông tin đăng nhập đã thay đổi. Đóng hộp này và mở lại.");
        JournalApiClient.CommandResponse result;
        if (remove) result = await JournalApiClient.DeleteCommandAsync("/api/auth/avatar").ConfigureAwait(false);
        else
        {
            byte[] bytes;
            try {
                var file = new FileInfo(localPath ?? "");
                if (!file.Exists || file.Length <= 0 || file.Length > 5 * 1024 * 1024 || !new[] { ".jpg", ".jpeg", ".png" }.Contains(file.Extension.ToLowerInvariant())) return new(false, null, "Chọn ảnh JPG/PNG hợp lệ, tối đa 5MB.");
                bytes = await File.ReadAllBytesAsync(file.FullName).ConfigureAwait(false);
                if (bytes.Length <= 0 || bytes.Length > 5 * 1024 * 1024) return new(false, null, "Ảnh không hợp lệ.");
            } catch { return new(false, null, "Chưa đọc được file ảnh đã chọn."); }
            if (!pin.IsCurrent) return new(false, null, "Thông tin đăng nhập đã thay đổi.");
            result = await JournalApiClient.PostMultipartCommandAsync("/api/auth/upload-avatar", new Dictionary<string, string>(), new Dictionary<string, (string, byte[])> { ["file"] = ("avatar" + Path.GetExtension(localPath), bytes) }).ConfigureAwait(false);
        }
        if (!pin.IsCurrent) return new(false, null, "Thông tin đăng nhập đã thay đổi sau khi gửi ảnh. Kiểm tra lại hồ sơ.", true);
        if (result.Value == null) return new(false, null, result.Error ?? "Chưa cập nhật được ảnh.", result.OutcomeUncertain);
        try
        {
            var json = result.Value.Value;
            if (!json.TryGetProperty("success", out var success) || success.ValueKind != JsonValueKind.True || !json.TryGetProperty("profile", out var profile)) throw new InvalidOperationException();
            var receipt = ParseSelfProfile(profile, pin).User;
            if (remove ? !string.IsNullOrEmpty(receipt.AnhDaiDien) : !SafeAvatarUrl(receipt.AnhDaiDien)) throw new InvalidOperationException();
            if (!remove && (!json.TryGetProperty("avatarUrl", out var url) || url.GetString() != receipt.AnhDaiDien)) throw new InvalidOperationException();
            var readBack = (await ReadSelfProfileAsync(pin).ConfigureAwait(false)).User;
            if (readBack.AnhDaiDien != receipt.AnhDaiDien || !pin.IsCurrent) throw new InvalidOperationException();
            return new(true, readBack, null);
        }
        catch { return new(false, null, "Chưa xác nhận được kết quả cập nhật ảnh. Đóng hộp này và kiểm tra hồ sơ trước khi thử lại.", true); }
    }
    internal static bool SafeAvatarUrl(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;
        if (!Uri.TryCreate(new Uri(AppConfig.ApiBaseUrl), path, out var url)) return false;
        var origin = new Uri(AppConfig.ApiBaseUrl);
        return url.Scheme == origin.Scheme && url.Authority == origin.Authority && url.AbsolutePath.StartsWith("/uploads/avatars/", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrEmpty(url.Query) && string.IsNullOrEmpty(url.Fragment) && !Uri.UnescapeDataString(url.AbsolutePath).Contains("..");
    }
    internal static async Task<byte[]?> ReadAvatarPreviewAsync(string? path)
    {
        if (!SafeAvatarUrl(path)) return null;
        try {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            using var response = await JournalApiClient.ActiveClient.GetAsync(new Uri(new Uri(AppConfig.ApiBaseUrl), path!), HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength > 5 * 1024 * 1024) return null;
            await using var input = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
            using var output = new MemoryStream(); var buffer = new byte[8192]; int read;
            while ((read = await input.ReadAsync(buffer, timeout.Token).ConfigureAwait(false)) > 0) { if (output.Length + read > 5 * 1024 * 1024) return null; output.Write(buffer, 0, read); }
            return output.ToArray();
        } catch { return null; }
    }
}
