using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.Models;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

public sealed class AdminPasswordResetRequest
{
    [Required, MaxLength(64)] public string Revision { get; set; } = "";
    [MaxLength(100)] public string? CurrentPassword { get; set; }
    [Required, MaxLength(100)] public string NewPassword { get; set; } = "";
}

public partial class DesktopAdminController
{
    private Task<NguoiDung?> PasswordResetActor() => _context.NguoiDungs.AsNoTracking()
        .FirstOrDefaultAsync(u => u.MaNguoiDung.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier)
            && u.TrangThai && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Quản trị hệ thống"));

    private static string PasswordRevision(NguoiDung user) => Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(user.MaNguoiDung + ":" + user.MatKhau)));

    [HttpGet("users/{id:int}/password-reset")]
    public async Task<IActionResult> PasswordResetContext(int id)
    {
        Response.Headers.CacheControl = "no-store";
        var actor = await PasswordResetActor();
        if (actor == null) return Forbid();
        if (id == actor.MaNguoiDung) return BadRequest(new { message = "Dùng Đổi mật khẩu cho tài khoản đang đăng nhập." });
        var target = await _context.NguoiDungs.AsNoTracking().SingleOrDefaultAsync(u => u.MaNguoiDung == id);
        if (target == null) return NotFound(new { message = "Không tìm thấy tài khoản." });
        return Ok(new { target.MaNguoiDung, target.HoTen, target.Email, target.TenDangNhap, revision = PasswordRevision(target), requiresAdministratorPassword = false });
    }

    [HttpPost("users/{id:int}/password-reset")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetUserPassword(int id, [FromBody] AdminPasswordResetRequest dto)
    {
        Response.Headers.CacheControl = "no-store";
        var actor = await PasswordResetActor();
        if (actor == null) return Forbid();
        if (id == actor.MaNguoiDung) return BadRequest(new { message = "Dùng Đổi mật khẩu cho tài khoản đang đăng nhập." });
        if (string.IsNullOrWhiteSpace(dto.Revision) || dto.Revision.Length != 64)
            return BadRequest(new { message = "Cần tải lại tài khoản trước khi đặt lại mật khẩu." });

        await using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        await WorkflowTools.LockAsync(_context, "Journal:PasswordReset:" + id);
        // Recheck the actor inside the transaction as well as in JWT authorization.
        var currentActor = await PasswordResetActor();
        if (currentActor == null || currentActor.MatKhau != actor.MatKhau) return Forbid();
        var target = await _context.NguoiDungs.SingleOrDefaultAsync(u => u.MaNguoiDung == id);
        if (target == null) return NotFound(new { message = "Không tìm thấy tài khoản." });
        if (!string.Equals(dto.Revision, PasswordRevision(target), StringComparison.Ordinal))
            return Conflict(new { message = "Mật khẩu đã thay đổi. Tải lại tài khoản; không gửi lại yêu cầu cũ." });
        var validation = AuthService.ValidatePasswordStrength(dto.NewPassword, target.TenDangNhap, target.Email);
        if (!validation.IsValid) return BadRequest(new { message = validation.Message });
        bool samePassword;
        try { samePassword = BCrypt.Net.BCrypt.Verify(dto.NewPassword, target.MatKhau); }
        catch { samePassword = false; }
        if (samePassword) return BadRequest(new { message = "Mật khẩu mới không được trùng mật khẩu hiện tại." });

        target.MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword, 11);
        var pending = await _context.WorkflowRecords.Where(r => r.UserId == id && r.Kind == "PasswordReset" && r.State == "Pending").ToListAsync();
        foreach (var record in pending) { record.State = "Superseded"; record.Payload = "{}"; record.UpdatedUtc = DateTime.UtcNow; }
        _context.WorkflowRecords.Add(new WorkflowRecord { UserId = id, Kind = "AdminPasswordReset", State = "Applied",
            Payload = JsonSerializer.Serialize(new { ActorId = actor.MaNguoiDung, TargetId = id }) });
        await _authService.InvalidateUserSessionsAsync(id);
        await tx.CommitAsync();
        return Ok(new { success = true, maNguoiDung = id, sessionsRevoked = true,
            message = "Đã đặt lại mật khẩu và kết thúc các phiên đăng nhập cũ." });
    }
}
