using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using HuitJournal.Api.Services;
using HuitJournal.Api.Infrastructure;

namespace HuitJournal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public partial class SoTapChiController : ControllerBase
{
    public sealed class SaveDraftIssueRequest
    {
        public int MaSoTapChi { get; set; }
        public string TenSo { get; set; } = "";
        public int Tap { get; set; }
        public int So { get; set; }
        public int Nam { get; set; }
        public DateTime? NgayPhatHanh { get; set; }
        public string TrangThai { get; set; } = "Đang biên tập";
        public string? HinhAnhBia { get; set; }
        public string? AnhBiaUrl { get; set; }
        public bool? RemoveCover { get; set; }
        public bool? XoaAnhBia { get; set; }
    }
    private readonly ISoTapChiService _soTapChiService;
    private readonly QLTapChiKhoaHocContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _publicWebBaseUrl;

    public SoTapChiController(ISoTapChiService soTapChiService, QLTapChiKhoaHocContext context, IWebHostEnvironment env, IConfiguration? configuration = null)
    {
        _soTapChiService = soTapChiService;
        _context = context;
        _env = env;
        _publicWebBaseUrl = configuration?["EmailVerification:PublicWebBaseUrl"] ?? "https://kltn-tap-chi-khoa-hoc.vercel.app";
    }

    /// <summary>
    /// Lấy danh sách toàn bộ các số tạp chí đã xuất bản (Phục vụ trang archives.html)
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [OutputCache(PolicyName = "public")]
    public async Task<IActionResult> GetPublishedIssues()
    {
        var issues = await _soTapChiService.GetPublishedIssuesAsync();
        return Ok(issues);
    }

    /// <summary>
    /// Lấy thông tin chi tiết một số tạp chí và danh sách bài báo trong số đó (Phục vụ trang issue-detail.html)
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [OutputCache(PolicyName = "public")]
    public async Task<IActionResult> GetIssueDetail(int id)
    {
        var issue = await _soTapChiService.GetIssueDetailAsync(id);
        if (issue == null)
        {
            return NotFound(new { message = "Không tìm thấy số tạp chí yêu cầu." });
        }

        return Ok(issue);
    }

    [HttpPost("upload-cover")]
    [Authorize(Roles = "Ban biên tập")]
    [RequestSizeLimit(IssueCoverImage.MaxBytes + 65536)]
    public async Task<IActionResult> UploadCover([FromForm] IFormFile? file)
    {
        int? actor = await CoverEditor();
        if (actor == null) return Forbid();
        if (file == null || file.Length is < 16 or > IssueCoverImage.MaxBytes)
            return BadRequest(new { message = "Chọn ảnh bìa PNG hoặc JPG, tối đa 10MB." });
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer);
        (string Extension, string ContentType) image;
        try { image = IssueCoverImage.Inspect(buffer.ToArray(), file.FileName); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        Guid id = Guid.NewGuid();
        string name = id.ToString("N") + image.Extension;
        string directory = Path.Combine(UploadStoragePaths.GetRoot(_env.ContentRootPath), "issue-covers");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, name);
        // The website uses this URL directly, so return the API origin, not a relative web asset.
        string url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/api/sotapchi/covers/{id:N}";
        try
        {
            await System.IO.File.WriteAllBytesAsync(path, buffer.ToArray());
            _context.WorkflowRecords.Add(new WorkflowRecord { Id = id, UserId = actor, Kind = IssueCoverStore.UploadKind,
                State = "Available", Payload = JsonSerializer.Serialize(new IssueCoverStore.Upload(name, image.ContentType, url)) });
            await _context.SaveChangesAsync();
        }
        catch
        {
            System.IO.File.Delete(path);
            throw;
        }
        return Ok(new { success = true, url });
    }

    [HttpGet("covers/{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> CoverImage(Guid id, [FromQuery] bool original = false)
    {
        string directory = Path.Combine(UploadStoragePaths.GetRoot(_env.ContentRootPath), "issue-covers");
        IActionResult Image(string file, string contentType)
        {
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Content-Security-Policy"] = "default-src 'none'; style-src 'unsafe-inline'; sandbox";
            // Every upload has its own id and is never overwritten, so the image can be kept for a year.
            Response.Headers.CacheControl = "public, max-age=31536000, immutable";
            return PhysicalFile(file, contentType);
        }
        // Display copy (JPEG, 700 px wide) unless ?original=true; made once, then served without a database query.
        string display = CoverImageOptimizer.DisplayPath(directory, id);
        if (!original && System.IO.File.Exists(display)) return Image(display, "image/jpeg");

        var row = await _context.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id && r.Kind == IssueCoverStore.UploadKind);
        if (row == null) return NotFound();
        var upload = JsonSerializer.Deserialize<IssueCoverStore.Upload>(row.Payload)!;
        string extension = Path.GetExtension(upload.FileName);
        if (upload.FileName != id.ToString("N") + extension || extension is not (".png" or ".jpg" or ".svg")) return NotFound();
        string path = Path.Combine(directory, upload.FileName);
        if (!System.IO.File.Exists(path)) return NotFound();
        if (!original && extension != ".svg" && await CoverImageOptimizer.EnsureAsync(path, display) is { } made)
            return Image(made, "image/jpeg");
        return Image(path, upload.ContentType);
    }

    private async Task<int?> CoverEditor()
    {
        if (!User.IsInRole("Ban biên tập") || !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id)) return null;
        return await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == id && u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Ban biên tập")) ? id : null;
    }

    [HttpPost("draft/save")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> SaveDraft([FromBody] SaveDraftIssueRequest dto)
    {
        int? actor = await CoverEditor();
        if (actor == null) return Forbid();
        if (string.IsNullOrWhiteSpace(dto.TenSo) || dto.TenSo.Length > 255 ||
            dto.Tap < 1 || dto.So < 1 || dto.Nam < 1900 ||
            (dto.TrangThai is not ("Đang biên tập" or "Đã đóng" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa")))
            return BadRequest(new { message = "Thông tin số tạp chí hoặc trạng thái bản nháp không hợp lệ." });

        await using var composition = await _context.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(_context, "Journal:IssueComposition");
        var issue = dto.MaSoTapChi == 0 ? new SoTapChi() :
            await _context.SoTapChis.FindAsync(dto.MaSoTapChi);
        if (issue == null) return NotFound(new { message = "Không tìm thấy số tạp chí." });
        if (issue.TrangThai == "Đã xuất bản" || issue.TrangThai == "Đã phát hành")
            return BadRequest(new { message = "Không thể sửa số tạp chí đã phát hành." });
        if (dto.MaSoTapChi > 0 && issue.TrangThai is not ("Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa"))
            return Conflict(new { message = "Số đang chờ duyệt nên chưa thể sửa thông tin hoặc ảnh bìa." });
        if ((dto.MaSoTapChi == 0 && dto.TrangThai != "Đang biên tập") || (dto.MaSoTapChi > 0 && dto.TrangThai != issue.TrangThai))
            return Conflict(new { message = "Chỉ đổi trạng thái bằng chức năng gửi duyệt hoặc phát hành số." });
        if (await _context.SoTapChis.AnyAsync(s => s.Tap == dto.Tap && s.So == dto.So && s.Nam == dto.Nam && s.MaSoTapChi != dto.MaSoTapChi))
            return BadRequest(new { message = "Tập, số và năm đã tồn tại." });

        if (await JournalWorkflowService.HasIssuePreparation(_context, dto.MaSoTapChi)
            && (dto.TrangThai != issue.TrangThai || issue.TrangThai is not ("Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa")))
            return Conflict(new { message = "Số đã dùng hồ sơ xếp số có phiên bản; không đổi trạng thái qua lưu metadata." });
        bool updateCover = dto.MaSoTapChi == 0 || dto.HinhAnhBia != null || dto.AnhBiaUrl != null || dto.RemoveCover.HasValue || dto.XoaAnhBia.HasValue;
        IssueCoverStore.Upload? cover = null;
        if (updateCover && dto.RemoveCover != true && dto.XoaAnhBia != true)
        {
            try { cover = await IssueCoverStore.ValidateSelection(_context, dto.HinhAnhBia ?? dto.AnhBiaUrl, actor.Value, dto.MaSoTapChi); }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
            catch (UnauthorizedAccessException) { return Forbid(); }
        }
        issue.TenSo = dto.TenSo.Trim();
        issue.Tap = dto.Tap;
        issue.So = dto.So;
        issue.Nam = dto.Nam;
        issue.NgayPhatHanh = dto.NgayPhatHanh;
        issue.TrangThai = dto.TrangThai;
        if (dto.MaSoTapChi == 0) _context.SoTapChis.Add(issue);
        await _context.SaveChangesAsync();
        if (updateCover)
        {
            await IssueCoverStore.Set(_context, issue.MaSoTapChi, actor.Value, cover);
            await _context.SaveChangesAsync();
        }
        await composition.CommitAsync();
        var covers = await IssueCoverStore.Read(_context, [issue.MaSoTapChi]);
        return Ok(new { success = true, maSoTapChi = issue.MaSoTapChi, anhBiaUrl = covers.GetValueOrDefault(issue.MaSoTapChi) });
    }

    [HttpPost("{id}/draft/delete")]
    [Authorize(Roles = "Tổng biên tập")]
    public async Task<IActionResult> DeleteDraft(int id)
    {
        await using var composition = await _context.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(_context, "Journal:IssueComposition");
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int actor) ||
            !await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai &&
                u.NguoiDungVaiTros.Any(v => v.VaiTro.TenVaiTro == "Tổng biên tập"))) return Forbid();
        var issue = await _context.SoTapChis.FindAsync(id);
        if (issue == null) return NotFound(new { message = "Không tìm thấy số tạp chí." });
        if (issue.TrangThai == "Đã xuất bản" || issue.TrangThai == "Đã phát hành")
            return BadRequest(new { message = "Không thể xóa số tạp chí đã phát hành." });
        var releaseRows = await _context.WorkflowRecords.AsNoTracking().Where(r => r.Kind == "IssueReleaseSubmission").ToListAsync();
        if (releaseRows.Any(r => {
            var release = JsonSerializer.Deserialize<HuitJournal.Api.DTOs.IssueReleaseSubmission>(r.Payload);
            return release?.IssueId == id && (release.PublishedUtc != null || release.State is "Published" or "Pending" or "Approved");
        })) return Conflict(new { message = "Số có hồ sơ duyệt/phát hành; cần mở hồ sơ hiện hành để xử lý." });
        if (issue.TrangThai is not ("Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa"))
            return Conflict(new { message = "Chỉ được xóa số nháp hoặc số được trả về để chỉnh sửa." });
        if (await JournalWorkflowService.HasIssuePreparation(_context, id))
            return Conflict(new { message = "Số đã có lịch sử xếp số theo phiên bản; không xóa qua đường cũ." });
        if (await _context.BaiBaos.AnyAsync(b => b.MaSoTapChi == id))
            return BadRequest(new { message = "Hãy gỡ các bài báo khỏi số trước khi xóa bản nháp." });
        _context.SoTapChis.Remove(issue);
        await _context.SaveChangesAsync();
        await composition.CommitAsync();
        return Ok(new { success = true });
    }

    [HttpPost("{id}/publish")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập")]
    public async Task<IActionResult> PublishIssue(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var editorId))
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var result = await new IssuePublicationService(_context, _env,
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["EmailVerification:PublicWebBaseUrl"] = _publicWebBaseUrl }).Build()).Publish(id, editorId);
        return StatusCode(result.Status, result.Result);
    }

}
