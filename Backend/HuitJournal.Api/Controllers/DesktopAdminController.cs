using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using HuitJournal.Api.Services;

namespace HuitJournal.Api.Controllers;

public sealed class DesktopUserRequest
{
    public int MaNguoiDung { get; set; }
    [MaxLength(30)] public string? TenDangNhap { get; set; }
    [Required, MaxLength(150)] public string HoTen { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = "";
    public string? MatKhauMoi { get; set; }
    public string? SoDienThoai { get; set; }
    public string? DonVi { get; set; }
    public string? HocVi { get; set; }
    public string? MaORCID { get; set; }
    public bool TrangThai { get; set; } = true;
    public List<int> VaiTroIds { get; set; } = new();
    public DesktopExtendedProfileRequest? ExtendedProfile { get; set; }
}

[ApiController]
[Route("api/desktop-admin")]
[Authorize(Roles = "Quản trị hệ thống")]
public partial class DesktopAdminController : ControllerBase
{
    private readonly QLTapChiKhoaHocContext _context;
    private readonly IAuthService _authService;
    public DesktopAdminController(QLTapChiKhoaHocContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users([FromQuery] string? keyword, [FromQuery] string? role)
    {
        var query = _context.NguoiDungs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(u => u.HoTen.Contains(term) || u.Email.Contains(term) ||
                (u.TenDangNhap != null && u.TenDangNhap.Contains(term)) ||
                (u.DonVi != null && u.DonVi.Contains(term)) || (u.MaORCID != null && u.MaORCID.Contains(term)));
        }
        if (!string.IsNullOrWhiteSpace(role) && role != "Tất cả")
            query = query.Where(u => u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == role));
        return Ok(await ReadProfiles(query.OrderByDescending(u => u.MaNguoiDung)));
    }

    [HttpGet("roles")]
    public async Task<IActionResult> Roles() => Ok(await _context.VaiTros.AsNoTracking()
        .OrderBy(r => r.MaVaiTro).Select(r => new { r.MaVaiTro, r.TenVaiTro, r.MoTa }).ToListAsync());

    [HttpGet("dashboard/role-distribution")]
    public async Task<IActionResult> RoleDistribution() => Ok(await _context.VaiTros.AsNoTracking()
        .OrderBy(r => r.MaVaiTro)
        .Select(r => new { r.TenVaiTro, SoLuong = r.NguoiDungVaiTros.Count })
        .ToListAsync());

    [HttpGet("dashboard/recent-history")]
    public async Task<IActionResult> RecentHistory() => Ok(await _context.LichSuTrangThais.AsNoTracking()
        .OrderByDescending(h => h.NgayChuyen).ThenByDescending(h => h.MaLichSu).Take(15)
        .Select(h => new { h.NgayChuyen, HoTen = h.NguoiThucHien == null ? "Hệ thống" : h.NguoiThucHien.HoTen,
            h.TrangThaiMoi, h.GhiChu }).ToListAsync());

    [HttpPost("users/save")]
    public async Task<IActionResult> SaveUser([FromBody] DesktopUserRequest dto)
    {
        var actorId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var value) ? value : 0;
        if (actorId == 0) return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });
        if (!await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actorId && u.TrangThai && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Quản trị hệ thống"))) return Forbid();
        if (!ModelState.IsValid || dto.MaNguoiDung < 0 || string.IsNullOrWhiteSpace(dto.HoTen) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(new { message = "Thông tin tài khoản không hợp lệ." });
        var profileError = ValidateExtendedProfile(dto);
        if (profileError != null) return BadRequest(new { message = profileError });
        if (dto.VaiTroIds == null || dto.VaiTroIds.Count == 0 || dto.VaiTroIds.Distinct().Count() != dto.VaiTroIds.Count)
            return BadRequest(new { message = "Chọn ít nhất một vai trò hợp lệ." });
        var validRoleCount = await _context.VaiTros.CountAsync(r => dto.VaiTroIds.Contains(r.MaVaiTro));
        if (validRoleCount != dto.VaiTroIds.Count)
            return BadRequest(new { message = "Danh sách vai trò không hợp lệ." });
        dto.Email = dto.Email.Trim().ToLowerInvariant();
        var username = string.IsNullOrWhiteSpace(dto.TenDangNhap) ? null : dto.TenDangNhap.Trim().ToLowerInvariant();
        if (username != null && !System.Text.RegularExpressions.Regex.IsMatch(username, "^[a-z0-9_.-]{3,30}$"))
            return BadRequest(new { message = "Tên đăng nhập gồm 3–30 chữ cái không dấu, chữ số, dấu chấm, gạch dưới hoặc gạch nối." });
        if (await _context.NguoiDungs.AnyAsync(u => u.Email == dto.Email && u.MaNguoiDung != dto.MaNguoiDung))
            return BadRequest(new { message = "Email đã được sử dụng." });

        var isNew = dto.MaNguoiDung == 0;
        if (isNew)
        {
            if (string.IsNullOrWhiteSpace(dto.MatKhauMoi))
                return BadRequest(new { message = "Mật khẩu không được để trống." });
            var (passOk, passMsg) = AuthService.ValidatePasswordStrength(dto.MatKhauMoi, username, dto.Email);
            if (!passOk)
                return BadRequest(new { message = passMsg });
        }
        if (!isNew && !string.IsNullOrEmpty(dto.MatKhauMoi))
            return BadRequest(new { message = "Dùng quy trình đặt lại mật khẩu riêng; không sửa mật khẩu khi cập nhật hồ sơ." });

        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var adminRoleIds = await _context.VaiTros.Where(r => r.TenVaiTro == "Quản trị hệ thống").Select(r => r.MaVaiTro).ToListAsync();
        if (!await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actorId && u.TrangThai && u.NguoiDungVaiTros.Any(r => adminRoleIds.Contains(r.MaVaiTro)))) return Forbid();
        if (isNew && username == null)
        {
            var prefix = System.Text.RegularExpressions.Regex.Replace(dto.Email.Split('@')[0], "[^a-z0-9_.-]", "");
            if (prefix.Length < 3) prefix = "user_" + prefix;
            prefix = prefix[..Math.Min(prefix.Length, 20)];
            username = prefix;
            while (await _context.NguoiDungs.AnyAsync(u => u.TenDangNhap == username))
                username = prefix + "_" + Guid.NewGuid().ToString("N")[..8];
        }
        if (username != null && await _context.NguoiDungs.AnyAsync(u => u.TenDangNhap == username && u.MaNguoiDung != dto.MaNguoiDung))
            return BadRequest(new { message = "Tên đăng nhập đã được sử dụng." });
        var user = isNew ? new NguoiDung { MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.MatKhauMoi!, 11) }
            : await _context.NguoiDungs.Include(u => u.NguoiDungVaiTros).Include(u => u.NguoiDungChuyenMons).FirstOrDefaultAsync(u => u.MaNguoiDung == dto.MaNguoiDung);
        if (user == null) return NotFound(new { message = "Không tìm thấy người dùng." });
        var reviewerRoleIds = await _context.VaiTros.Where(r => r.TenVaiTro == "Chuyên gia phản biện" || r.TenVaiTro == "Phản biện viên").Select(r => r.MaVaiTro).ToListAsync();
        bool grantsReviewer = dto.VaiTroIds.Any(reviewerRoleIds.Contains) && !user.NguoiDungVaiTros.Any(r => reviewerRoleIds.Contains(r.MaVaiTro));
        int? primary = dto.ExtendedProfile?.MaChuyenNganhChinh;
        if (primary.HasValue && !await _context.ChuyenNganhs.AnyAsync(c => c.MaChuyenNganh == primary.Value))
            return BadRequest(new { message = "Chuyên ngành đã chọn không còn trong danh mục." });
        if (grantsReviewer && (!primary.HasValue || dto.ExtendedProfile == null))
            return BadRequest(new { message = "Chọn chuyên ngành chính trước khi cấp vai trò Phản biện." });
        if (dto.ExtendedProfile != null && dto.VaiTroIds.Any(reviewerRoleIds.Contains) && !primary.HasValue)
            return BadRequest(new { message = "Tài khoản Phản biện cần có chuyên ngành chính." });
        if (dto.ExtendedProfile != null && !string.Equals(dto.MaORCID ?? "", user.MaORCID ?? "", StringComparison.Ordinal))
            return BadRequest(new { message = "ORCID cần được liên kết và xác minh trên web; không thay bằng mã nhập tay." });
        if (dto.MaNguoiDung == actorId && (!dto.TrangThai || !dto.VaiTroIds.Any(adminRoleIds.Contains)))
            return BadRequest(new { message = "Không thể tự khóa hoặc tự bỏ quyền quản trị." });
        if (!isNew && user.NguoiDungVaiTros.Any(r => adminRoleIds.Contains(r.MaVaiTro)) && (!dto.TrangThai || !dto.VaiTroIds.Any(adminRoleIds.Contains)))
        {
            var activeAdmins = await _context.NguoiDungs.CountAsync(u => u.TrangThai && u.NguoiDungVaiTros.Any(r => adminRoleIds.Contains(r.MaVaiTro)));
            if (activeAdmins <= 1) return BadRequest(new { message = "Không thể khóa quản trị viên cuối cùng." });
        }

        if (username != null) user.TenDangNhap = username;
        user.HoTen = dto.HoTen.Trim();
        if (dto.ExtendedProfile != null) ApplyExtendedProfile(user, dto.ExtendedProfile);
        else
        {
            int split = user.HoTen.LastIndexOf(' ');
            user.HoDem = split < 0 ? null : user.HoTen[..split];
            user.Ten = split < 0 ? user.HoTen : user.HoTen[(split + 1)..];
        }
        user.Email = dto.Email.Trim();
        user.SoDienThoai = dto.SoDienThoai;
        user.DonVi = dto.DonVi;
        user.HocVi = dto.HocVi ?? "Không";
        user.MaORCID = dto.MaORCID;
        user.TrangThai = dto.TrangThai;
        if (isNew) _context.NguoiDungs.Add(user);
        await _context.SaveChangesAsync();

        if (dto.ExtendedProfile != null)
        {
            foreach (var specialty in user.NguoiDungChuyenMons) specialty.LaChuyenMonChinh = specialty.MaChuyenNganh == primary;
            if (primary.HasValue && !user.NguoiDungChuyenMons.Any(c => c.MaChuyenNganh == primary))
                _context.NguoiDungChuyenMons.Add(new NguoiDungChuyenMon { MaNguoiDung = user.MaNguoiDung, MaChuyenNganh = primary.Value, LaChuyenMonChinh = true });
        }

        var oldRoles = user.NguoiDungVaiTros.Select(v => v.MaVaiTro).ToHashSet();
        _context.NguoiDungVaiTros.RemoveRange(user.NguoiDungVaiTros.Where(v => !dto.VaiTroIds.Contains(v.MaVaiTro)));
        foreach (var roleId in dto.VaiTroIds.Where(id => !oldRoles.Contains(id)))
            _context.NguoiDungVaiTros.Add(new NguoiDungVaiTro { MaNguoiDung = user.MaNguoiDung, MaVaiTro = roleId });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        if (!isNew)
        {
            await _authService.InvalidateUserSessionsAsync(user.MaNguoiDung);
        }

        var savedProfile = (await ReadProfiles(_context.NguoiDungs.Where(u => u.MaNguoiDung == user.MaNguoiDung))).Single();
        return Ok(new { success = true, maNguoiDung = user.MaNguoiDung, profileContractVersion = 2, profile = savedProfile });
    }

    [HttpPost("users/{id}/status")]
    public async Task<IActionResult> SetStatus(int id, [FromBody] System.Text.Json.JsonElement body)
    {
        if (!body.TryGetProperty("trangThai", out var status) || status.ValueKind is not (System.Text.Json.JsonValueKind.True or System.Text.Json.JsonValueKind.False))
            return BadRequest(new { message = "Trạng thái không hợp lệ." });
        var user = await _context.NguoiDungs.FindAsync(id);
        if (user == null) return NotFound(new { message = "Không tìm thấy người dùng." });
        if (!status.GetBoolean())
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập." });
            if (await _context.NguoiDungVaiTros.AnyAsync(v => v.MaNguoiDung == id && v.MaVaiTro == 1) &&
                await _context.NguoiDungs.CountAsync(u => u.TrangThai && u.NguoiDungVaiTros.Any(v => v.MaVaiTro == 1)) <= 1)
                return BadRequest(new { message = "Không thể khóa quản trị viên cuối cùng." });
        }
        user.TrangThai = status.GetBoolean();
        await _context.SaveChangesAsync();
        await _authService.InvalidateUserSessionsAsync(id);
        return Ok(new { success = true });
    }

    [HttpPost("users/{id}/archive")]
    public async Task<IActionResult> ArchiveUser(int id)
    {
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
            return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập." });
        var user = await _context.NguoiDungs.FindAsync(id);
        if (user == null) return NotFound(new { message = "Không tìm thấy người dùng." });
        if (await _context.NguoiDungVaiTros.AnyAsync(v => v.MaNguoiDung == id && v.MaVaiTro == 1) &&
            await _context.NguoiDungs.CountAsync(u => u.TrangThai && u.NguoiDungVaiTros.Any(v => v.MaVaiTro == 1)) <= 1)
            return BadRequest(new { message = "Không thể khóa quản trị viên cuối cùng." });
        user.TrangThai = false;
        await _context.SaveChangesAsync();
        await _authService.InvalidateUserSessionsAsync(id);
        return Ok(new { success = true, message = "Đã khóa tài khoản; dữ liệu học thuật được bảo toàn." });
    }
}
