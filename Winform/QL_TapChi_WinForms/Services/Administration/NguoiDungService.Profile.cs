using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public partial class NguoiDungService
{
    internal sealed class ProfileContract
    {
        public int Version { get; set; }
        public List<ChuyenNganh> ChuyenNganhs { get; set; } = new();
    }
    private static readonly JsonSerializerOptions ProfileJsonOptions = new() { PropertyNameCaseInsensitive = true };
    internal static ProfileContract GetProfileContract()
    {
        var response = JournalApiClient.GetReadAsync("/api/desktop-admin/user-profile-contract").GetAwaiter().GetResult();
        if (response.StatusCode == 404) return new();
        if (response.StatusCode != 200 || response.Value == null) throw new InvalidOperationException(response.Error ?? "Chưa tải được thông tin hỗ trợ hồ sơ.");
        ProfileContract? contract;
        try { contract = response.Value.Value.Deserialize<ProfileContract>(ProfileJsonOptions); }
        catch (JsonException) { throw new InvalidOperationException("Thông tin hỗ trợ hồ sơ không hợp lệ."); }
        if (contract?.Version != 2 || contract.ChuyenNganhs == null || contract.ChuyenNganhs.Any(c => c.MaChuyenNganh <= 0 || string.IsNullOrWhiteSpace(c.TenChuyenNganh))
            || contract.ChuyenNganhs.Select(c => c.MaChuyenNganh).Distinct().Count() != contract.ChuyenNganhs.Count)
            throw new InvalidOperationException("Danh mục hồ sơ hoặc chuyên ngành không hợp lệ.");
        return contract;
    }

    private static bool CompleteProfile(JsonElement json) => json.ValueKind == JsonValueKind.Object && new[] {
        "profileContractVersion", "maNguoiDung", "tenDangNhap", "hoDem", "ten", "hoTen", "email", "soDienThoai", "donVi", "hocVi", "hocHam",
        "gioiTinh", "ngonNgu", "quocGia", "diaChi", "soTaiKhoan", "chuTaiKhoan", "nganHang", "maORCID", "trangThai", "maChuyenNganhChinh", "danhSachChuyenNganh", "danhSachVaiTro"
    }.All(key => json.TryGetProperty(key, out _));

    private static NguoiDung ReadCompleteProfile(int id)
    {
        var response = JournalApiClient.GetReadAsync($"/api/desktop-admin/users/{id}/profile").GetAwaiter().GetResult();
        if (response.StatusCode != 200 || response.Value == null || !CompleteProfile(response.Value.Value)) throw new InvalidOperationException();
        var user = response.Value.Value.Deserialize<NguoiDung>(ProfileJsonOptions);
        if (user == null || user.MaNguoiDung != id) throw new InvalidOperationException();
        return user;
    }

    private static bool ProfileMatches(NguoiDung expected, NguoiDung actual, int? primary, string[] roles)
    {
        static string C(string? s) => s?.Trim() ?? "";
        bool same = actual.ProfileContractVersion == 2 && C(expected.TenDangNhap) == C(actual.TenDangNhap)
            && C(expected.HoDem) == C(actual.HoDem) && C(expected.Ten) == C(actual.Ten) && C(expected.HoTen) == C(actual.HoTen)
            && C(expected.Email) == C(actual.Email) && C(expected.SoDienThoai) == C(actual.SoDienThoai) && C(expected.DonVi) == C(actual.DonVi)
            && C(expected.HocVi) == C(actual.HocVi) && C(expected.HocHam) == C(actual.HocHam) && C(expected.GioiTinh) == C(actual.GioiTinh)
            && C(expected.NgonNgu) == C(actual.NgonNgu) && C(expected.QuocGia) == C(actual.QuocGia) && C(expected.DiaChi) == C(actual.DiaChi)
            && C(expected.SoTaiKhoan) == C(actual.SoTaiKhoan) && C(expected.ChuTaiKhoan).ToUpperInvariant() == C(actual.ChuTaiKhoan)
            && C(expected.NganHang) == C(actual.NganHang) && C(expected.MaORCID) == C(actual.MaORCID) && expected.TrangThai == actual.TrangThai
            && primary == actual.MaChuyenNganhChinh && roles.Order().SequenceEqual(actual.DanhSachVaiTro.Order());
        return same && actual.DanhSachChuyenNganh.All(id => id > 0)
            && actual.DanhSachChuyenNganh.Distinct().Count() == actual.DanhSachChuyenNganh.Count
            && (!primary.HasValue || actual.DanhSachChuyenNganh.Contains(primary.Value))
            && expected.DanhSachChuyenNganh.All(actual.DanhSachChuyenNganh.Contains);
    }
}
