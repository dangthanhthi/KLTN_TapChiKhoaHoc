using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

[ApiController]
[Route("api/desktop-admin/backup")]
[Authorize(Roles = "Quản trị hệ thống")]
public sealed class DesktopAdminBackupController(DatabaseBackupService backups, ILogger<DesktopAdminBackupController> logger) : ControllerBase
{
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        try
        {
            var buffer = new MemoryStream();
            await backups.ExportAsync(buffer, ct);
            buffer.Position = 0;
            logger.LogWarning("Quản trị viên {User} tải bản sao lưu cơ sở dữ liệu.", User.Identity?.Name);
            return File(buffer, "application/zip", $"HUIT_Journal_Backup_{DateTime.UtcNow:yyyyMMdd_HHmmss}.zip");
        }
        catch (InvalidOperationException ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }

    [HttpPost("restore/preview")]
    [RequestSizeLimit(125L * 1024 * 1024)]
    public Task<IActionResult> Preview(IFormFile file, CancellationToken ct) => Restore(file, false, ct);

    [HttpPost("restore")]
    [RequestSizeLimit(125L * 1024 * 1024)]
    public Task<IActionResult> Apply(IFormFile file, CancellationToken ct) => Restore(file, true, ct);

    [HttpPost("full-restore/preview")]
    [RequestSizeLimit(125L * 1024 * 1024)]
    public Task<IActionResult> PreviewFull(IFormFile file, CancellationToken ct) => FullRestore(file, false, ct);

    [HttpPost("full-restore")]
    [RequestSizeLimit(125L * 1024 * 1024)]
    public Task<IActionResult> ApplyFull(IFormFile file, CancellationToken ct) => FullRestore(file, true, ct);

    private async Task<IActionResult> Restore(IFormFile? file, bool apply, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest(new { success = false, message = "Chưa chọn tệp sao lưu." });
        try
        {
            using var buffer = new MemoryStream();
            await file.CopyToAsync(buffer, ct);
            buffer.Position = 0;
            if (apply) logger.LogWarning("Quản trị viên {User} bắt đầu phục hồi bổ sung dữ liệu từ tệp sao lưu.", User.Identity?.Name);
            var report = await backups.RestoreAsync(buffer, apply, ct);
            return Ok(new { success = true, report });
        }
        catch (InvalidDataException) { return BadRequest(new { success = false, message = "Tệp không phải là tệp ZIP sao lưu hợp lệ." }); }
        catch (InvalidOperationException ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }

    private async Task<IActionResult> FullRestore(IFormFile? file, bool apply, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest(new { success = false, message = "Chưa chọn tệp sao lưu." });
        try
        {
            using var buffer = new MemoryStream();
            await file.CopyToAsync(buffer, ct);
            buffer.Position = 0;
            if (apply) logger.LogWarning("Quản trị viên {User} bắt đầu KHÔI PHỤC TOÀN BỘ dữ liệu từ tệp sao lưu.", User.Identity?.Name);
            var report = await backups.FullRestoreAsync(buffer, apply, ct);
            return Ok(new { success = true, report });
        }
        catch (InvalidDataException) { return BadRequest(new { success = false, message = "Tệp không phải là tệp ZIP sao lưu hợp lệ." }); }
        catch (InvalidOperationException ex) { return BadRequest(new { success = false, message = ex.Message }); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Lỗi khi thực hiện khôi phục toàn bộ: {Message}", ex.Message);
            return StatusCode(500, new { success = false, message = $"Lỗi máy chủ khi khôi phục: {ex.Message}" });
        }
    }
}
