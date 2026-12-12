using System.ComponentModel.DataAnnotations;
using HuitJournal.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

public sealed class DesktopExtendedProfileRequest
{
    public int Version { get; set; }
    [MaxLength(100)] public string? HoDem { get; set; }
    [Required, MaxLength(50)] public string Ten { get; set; } = "";
    [Required, MaxLength(50)] public string HocHam { get; set; } = "Không";
    [Required, MaxLength(10)] public string GioiTinh { get; set; } = "Nam";
    [Required, MaxLength(50)] public string NgonNgu { get; set; } = "Tiếng Việt";
    [Required, MaxLength(100)] public string QuocGia { get; set; } = "Vietnam";
    [MaxLength(255)] public string? DiaChi { get; set; }
    [MaxLength(50)] public string? SoTaiKhoan { get; set; }
    [MaxLength(150)] public string? ChuTaiKhoan { get; set; }
    [MaxLength(150)] public string? NganHang { get; set; }
    public int? MaChuyenNganhChinh { get; set; }
}

public partial class DesktopAdminController
{
    [HttpGet("users/{id:int}/profile")]
    public async Task<IActionResult> UserProfile(int id)
    {
        var profiles = await ReadProfiles(_context.NguoiDungs.Where(u => u.MaNguoiDung == id));
        return profiles.Length == 1 ? Ok(profiles[0]) : NotFound(new { message = "Không tìm thấy tài khoản." });
    }

    [HttpGet("user-profile-contract")]
    public async Task<IActionResult> UserProfileContract() => Ok(new {
        version = 2,
        chuyenNganhs = await _context.ChuyenNganhs.AsNoTracking().OrderBy(c => c.MaChuyenNganh)
            .Select(c => new { c.MaChuyenNganh, c.TenChuyenNganh }).ToListAsync()
    });

    private async Task<object[]> ReadProfiles(IQueryable<NguoiDung> query)
    {
        var users = await query.AsNoTracking().Include(u => u.NguoiDungVaiTros).ThenInclude(r => r.VaiTro)
            .Include(u => u.NguoiDungChuyenMons).ThenInclude(c => c.ChuyenNganh).AsSplitQuery().ToListAsync();
        return users.Select(u => (object)new {
            ProfileContractVersion = 2, u.MaNguoiDung, u.TenDangNhap, u.HoDem, u.Ten, u.HoTen, u.Email,
            u.SoDienThoai, u.DonVi, u.HocVi, u.HocHam, u.GioiTinh, u.NgonNgu, u.QuocGia, u.DiaChi,
            u.SoTaiKhoan, u.ChuTaiKhoan, u.NganHang, u.MaORCID, u.AnhDaiDien, u.TrangThai, u.NgayTao,
            MaChuyenNganhChinh = u.NguoiDungChuyenMons.Count(c => c.LaChuyenMonChinh) == 1
                ? u.NguoiDungChuyenMons.Where(c => c.LaChuyenMonChinh).Select(c => (int?)c.MaChuyenNganh).Single() : null,
            TenChuyenNganhChinh = u.NguoiDungChuyenMons.Count(c => c.LaChuyenMonChinh) == 1
                ? u.NguoiDungChuyenMons.Single(c => c.LaChuyenMonChinh).ChuyenNganh.TenChuyenNganh : null,
            DanhSachChuyenNganh = u.NguoiDungChuyenMons.OrderBy(c => c.MaChuyenNganh).Select(c => c.MaChuyenNganh).ToArray(),
            DanhSachVaiTro = u.NguoiDungVaiTros.OrderBy(r => r.MaVaiTro).Select(r => r.VaiTro.TenVaiTro).ToArray()
        }).ToArray();
    }

    private static string? ValidateExtendedProfile(DesktopUserRequest dto)
    {
        if (dto.SoDienThoai?.Length > 20 || dto.DonVi?.Length > 255 || dto.HocVi?.Length > 50 || dto.MaORCID?.Length > 50)
            return "Điện thoại, đơn vị hoặc học vị vượt quá độ dài cho phép.";
        var p = dto.ExtendedProfile;
        if (p == null) return null;
        if (p.Version != 2) return "Phiên bản thông tin hồ sơ không được hỗ trợ.";
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(p, new ValidationContext(p), errors, true)) return "Thông tin hồ sơ thiếu hoặc vượt quá độ dài cho phép.";
        if ($"{p.HoDem?.Trim()} {p.Ten.Trim()}".Trim() != dto.HoTen.Trim()) return "Họ đệm và tên không khớp họ tên đầy đủ.";
        if (p.MaChuyenNganhChinh <= 0) return "Chuyên ngành không hợp lệ.";
        if (p.HocHam is not ("Không" or "Phó giáo sư" or "Giáo sư") || p.GioiTinh is not ("Nam" or "Nữ" or "Khác")) return "Học hàm hoặc giới tính không hợp lệ.";
        if (p.HocHam != "Không" && dto.HocVi is not ("Tiến sĩ" or "TSKH")) return "Học hàm Giáo sư/Phó giáo sư cần học vị Tiến sĩ trở lên.";
        bool anyBank = new[] { p.SoTaiKhoan, p.ChuTaiKhoan, p.NganHang }.Any(s => !string.IsNullOrWhiteSpace(s));
        if (anyBank && new[] { p.SoTaiKhoan, p.ChuTaiKhoan, p.NganHang }.Any(string.IsNullOrWhiteSpace)) return "Nhập đủ số tài khoản, chủ tài khoản và ngân hàng, hoặc để trống cả ba.";
        return null;
    }

    private static void ApplyExtendedProfile(NguoiDung user, DesktopExtendedProfileRequest p)
    {
        static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        user.HoDem = Clean(p.HoDem); user.Ten = p.Ten.Trim();
        user.HocHam = p.HocHam.Trim(); user.GioiTinh = p.GioiTinh.Trim();
        user.NgonNgu = p.NgonNgu.Trim(); user.QuocGia = p.QuocGia.Trim(); user.DiaChi = Clean(p.DiaChi);
        user.SoTaiKhoan = Clean(p.SoTaiKhoan); user.ChuTaiKhoan = Clean(p.ChuTaiKhoan)?.ToUpperInvariant(); user.NganHang = Clean(p.NganHang);
    }
}
