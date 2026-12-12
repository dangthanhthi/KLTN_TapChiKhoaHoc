using System.Security.Claims;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

public sealed class EditorialArticleRequest
{
    public string TieuDe { get; set; } = "";
    public string? TieuDeTiengAnh { get; set; }
    public string? TomTat { get; set; }
    public string? TuKhoa { get; set; }
    public int MaChuyenNganh { get; set; }
    public int MaTacGia { get; set; }
}

public sealed class EditorialCategoryRequest
{
    public int MaChuyenNganh { get; set; }
    public string TenChuyenNganh { get; set; } = "";
    public string? MoTa { get; set; }
}

public sealed class ReviewerRoleRequest
{
    public int MaNguoiDung { get; set; }
}

[ApiController]
[Route("api/desktop-editorial")]
[Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
public sealed class DesktopEditorialDataController : ControllerBase
{
    private readonly QLTapChiKhoaHocContext _db;
    private readonly IWebHostEnvironment _env;
    public DesktopEditorialDataController(QLTapChiKhoaHocContext db, IWebHostEnvironment env)
    { _db = db; _env = env; }

    [HttpGet("articles")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Articles([FromQuery] string? keyword, [FromQuery] string? trangThai,
        [FromQuery] int? maChuyenNganh, [FromQuery] bool chuaGanSo = false, CancellationToken cancellationToken = default,
        [FromQuery] bool inIssueOnly = false)
    {
        var query = _db.BaiBaos.AsNoTracking().Where(b => b.TrangThai != "Đã rút");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(b => b.TieuDe.Contains(term) || (b.TuKhoa != null && b.TuKhoa.Contains(term)) ||
                b.TacGia.HoTen.Contains(term) || b.MaBaiBao.ToString().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả") query = query.Where(b => b.TrangThai == trangThai);
        if (maChuyenNganh > 0) query = query.Where(b => b.MaChuyenNganh == maChuyenNganh);
        if (inIssueOnly)
        {
            // The issue workspace only needs rows already assigned to an issue. Avoid
            // abstract text and unrelated workflow/assignment counts in this read.
            return Ok(await query.Where(b => b.MaSoTapChi != null)
                .OrderBy(b => b.TrangBatDau).ThenBy(b => b.MaBaiBao)
                .Select(b => new { b.MaBaiBao, b.TieuDe, b.TieuDeTiengAnh, b.TrangThai, b.MaDOI,
                    b.MaSoTapChi, b.TrangBatDau, b.TrangKetThuc, b.MaNguoiDung, b.MaChuyenNganh,
                    TenTacGia = b.TacGia.HoTen, EmailTacGia = b.TacGia.Email, DonViTacGia = b.TacGia.DonVi,
                    TenChuyenNganh = b.ChuyenNganh.TenChuyenNganh, b.NgayGui, b.NgayCapNhat })
                .ToListAsync(cancellationToken));
        }
        if (chuaGanSo) query = query.Where(b => b.MaSoTapChi == null &&
            (b.TrangThai == "Đang chế bản" || b.TrangThai == "Chấp nhận đăng" ||
             b.TrangThai == "Đã chấp nhận" || b.TrangThai == "Sẵn sàng xuất bản"));
        var articles = await query
            .Select(b => new {
                b.MaBaiBao, b.TieuDe, b.TieuDeTiengAnh, b.TomTat, b.TomTatTiengAnh, b.TuKhoa,
                b.TrangThai, b.MaDOI, b.NgayGui, b.NgayCapNhat, b.MaNguoiDung, b.MaChuyenNganh,
                b.MaSoTapChi, b.TrangBatDau, b.TrangKetThuc,
                TenTacGia = b.TacGia.HoTen, EmailTacGia = b.TacGia.Email, DonViTacGia = b.TacGia.DonVi,
                TenChuyenNganh = b.ChuyenNganh.TenChuyenNganh, TenSoTapChi = b.SoTapChi == null ? null : b.SoTapChi.TenSo
            }).ToListAsync(cancellationToken);
        if (articles.Count == 0) return Ok(Array.Empty<object>());
        int[] articleIds = articles.Select(b => b.MaBaiBao).ToArray();
        // Keep the wide article text out of joins/aggregates over workflow history.
        // Three bounded reads avoid per-row correlated counts and large SQL memory grants.
        var assignmentCounts = await _db.PhanCongPhanBiens.AsNoTracking().Where(p => articleIds.Contains(p.MaBaiBao))
            .GroupBy(p => p.MaBaiBao).Select(g => new { MaBaiBao = g.Key, Total = g.Count(),
                Completed = g.Count(p => p.TrangThai == "Đã đánh giá") }).ToDictionaryAsync(g => g.MaBaiBao, cancellationToken);
        var workflowRows = await _db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId != null && articleIds.Contains(r.ArticleId.Value)
            && (r.Kind == "AuthorRevision" || r.Kind == "ReviewPreparation" || r.Kind == "InitialReviewProposal" || r.Kind == "ScreeningDossier"))
            // Only screening fields below consume JSON. Revision and review records
            // need existence/state, so avoid transferring their full dossier payloads.
            .Select(r => new { ArticleId = r.ArticleId!.Value, r.Kind, r.State,
                Payload = r.Kind == "ScreeningDossier" ? r.Payload : null }).ToListAsync(cancellationToken);
        var workflow = workflowRows.GroupBy(r => r.ArticleId).ToDictionary(g => g.Key, g => g.ToArray());
        return Ok(articles.OrderByDescending(b => b.NgayCapNhat).ThenByDescending(b => b.MaBaiBao).Select(b => {
            assignmentCounts.TryGetValue(b.MaBaiBao, out var counts);
            workflow.TryGetValue(b.MaBaiBao, out var records);
            return new { b.MaBaiBao, b.TieuDe, b.TieuDeTiengAnh, b.TomTat, b.TomTatTiengAnh, b.TuKhoa,
                b.TrangThai, b.MaDOI, b.NgayGui, b.NgayCapNhat, b.MaNguoiDung, b.MaChuyenNganh,
                b.MaSoTapChi, b.TrangBatDau, b.TrangKetThuc, b.TenTacGia, b.EmailTacGia, b.DonViTacGia,
                b.TenChuyenNganh, b.TenSoTapChi, SoPhanBienDaGiao = counts?.Total ?? 0,
                HasRevisionSubmission = records?.Any(r => r.Kind == "AuthorRevision") ?? false,
                HasInitialReviewWorkflow = records?.Any(r => r.Kind is "ReviewPreparation" or "InitialReviewProposal") ?? false,
                ScreeningStage = records?.FirstOrDefault(r => r.Kind == "ScreeningDossier")?.State,
                ScreeningDecision = ReadScreeningField(records?.FirstOrDefault(r => r.Kind == "ScreeningDossier")?.Payload, "Decision"),
                ScreeningEditorId = ReadScreeningEditor(records?.FirstOrDefault(r => r.Kind == "ScreeningDossier")?.Payload),
                ScreeningDecisionReason = ReadScreeningField(records?.FirstOrDefault(r => r.Kind == "ScreeningDossier")?.Payload, "DecisionReason"),
                SoPhanBienDaDanhGia = counts?.Completed ?? 0 };
        }).ToList());
    }

    private static string? ReadScreeningField(string? payload, string key)
    {
        if (string.IsNullOrWhiteSpace(payload)) return null;
        try { using var doc = System.Text.Json.JsonDocument.Parse(payload); return doc.RootElement.TryGetProperty(key, out var value) && value.ValueKind == System.Text.Json.JsonValueKind.String ? value.GetString() : null; }
        catch (System.Text.Json.JsonException) { return null; }
    }
    private static int? ReadScreeningEditor(string? payload)
    {
        if (string.IsNullOrWhiteSpace(payload)) return null;
        try { using var doc = System.Text.Json.JsonDocument.Parse(payload); return doc.RootElement.TryGetProperty("EditorId", out var value) && value.ValueKind == System.Text.Json.JsonValueKind.Number && value.TryGetInt32(out var id) ? id : null; }
        catch (System.Text.Json.JsonException) { return null; }
    }

    [HttpGet("articles/{id:int}")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Article(int id)
    {
        var article = await _db.BaiBaos.AsNoTracking().Where(b => b.MaBaiBao == id && b.TrangThai != "Đã rút")
            .Select(b => new {
                b.MaBaiBao, b.TieuDe, b.TieuDeTiengAnh, b.TomTat, b.TomTatTiengAnh, b.TuKhoa,
                b.TrangThai, b.MaDOI, b.NgayGui, b.NgayCapNhat, b.MaNguoiDung, b.MaChuyenNganh,
                b.MaSoTapChi, b.TrangBatDau, b.TrangKetThuc,
                TenTacGia = b.TacGia.HoTen, EmailTacGia = b.TacGia.Email, DonViTacGia = b.TacGia.DonVi,
                TenChuyenNganh = b.ChuyenNganh.TenChuyenNganh, TenSoTapChi = b.SoTapChi == null ? null : b.SoTapChi.TenSo,
                SoPhanBienDaGiao = b.PhanCongPhanBiens.Count,
                HasRevisionSubmission = _db.WorkflowRecords.Any(r => r.ArticleId == b.MaBaiBao && r.Kind == "AuthorRevision"),
                HasInitialReviewWorkflow = _db.WorkflowRecords.Any(r => r.ArticleId == b.MaBaiBao && (r.Kind == "ReviewPreparation" || r.Kind == "InitialReviewProposal")),
                ScreeningStage = _db.WorkflowRecords.Where(r => r.ArticleId == b.MaBaiBao && r.Kind == "ScreeningDossier")
                    .Select(r => r.State).FirstOrDefault(),
                SoPhanBienDaDanhGia = b.PhanCongPhanBiens.Count(p => p.TrangThai == "Đã đánh giá")
            }).FirstOrDefaultAsync();
        return article == null ? NotFound(new { message = "Không tìm thấy bài báo." }) : Ok(article);
    }

    [HttpGet("articles/{id:int}/coauthors")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Coauthors(int id) => Ok(await _db.DongTacGias.AsNoTracking()
        .Where(c => c.MaBaiBao == id).OrderBy(c => c.ThuTu)
        .Select(c => new { c.MaDongTacGia, c.HoTen, c.Email, c.DonVi, c.ThuTu, c.MaBaiBao }).ToListAsync());

    [HttpGet("articles/{id:int}/files")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Files(int id) => Ok(await _db.ThuMucBaiBaos.AsNoTracking()
        .Where(f => f.MaBaiBao == id).OrderByDescending(f => f.SoVong).ThenByDescending(f => f.NgayTaiLen)
        .Select(f => new { MaTapTin = f.MaThuMuc, TenTapTin = f.TenThuMuc, f.DuongDan,
            LoaiTapTin = f.LoaiThuMuc, f.KichThuoc, f.SoVong, f.NgayTaiLen, f.MaBaiBao }).ToListAsync());

    [HttpGet("files/{id:int}/download")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> DownloadFile(int id)
    {
        var record = await _db.ThuMucBaiBaos.AsNoTracking().FirstOrDefaultAsync(f => f.MaThuMuc == id);
        if (record == null) return NotFound(new { message = "Không tìm thấy file." });
        var normalized = record.DuongDan.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        if (Path.IsPathRooted(normalized) || normalized.Split(Path.DirectorySeparatorChar).Any(part => part == ".."))
            return BadRequest(new { message = "Đường dẫn file không hợp lệ." });
        var path = UploadStoragePaths.ResolveExistingFile(_env.ContentRootPath, record.DuongDan);
        if (path == null) return NotFound(new { message = "File không tồn tại trên máy chủ." });
        var ext = Path.GetExtension(path).ToLowerInvariant();
        var contentType = ext switch { ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".doc" => "application/msword", _ => "application/octet-stream" };
        return PhysicalFile(path, contentType, Path.GetFileName(record.TenThuMuc));
    }

    [HttpGet("articles/{id:int}/history")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> History(int id) => Ok(await _db.LichSuTrangThais.AsNoTracking()
        .Where(h => h.MaBaiBao == id).OrderByDescending(h => h.NgayChuyen).ThenByDescending(h => h.MaLichSu)
        .Select(h => new { h.MaLichSu, h.MaBaiBao, h.TrangThaiCu, h.TrangThaiMoi, h.NgayChuyen,
            h.MaNguoiThucHien, TenNguoiThucHien = h.NguoiThucHien == null ? "Hệ thống" : h.NguoiThucHien.HoTen,
            h.GhiChu }).ToListAsync());

    [HttpPost("articles")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> CreateArticle([FromBody] EditorialArticleRequest dto)
    {
        var invalid = await ValidateArticle(dto, true);
        if (invalid != null) return BadRequest(new { message = invalid });
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actorId)) return Unauthorized();
        var now = WorkflowTools.VietnamNow;
        var article = new BaiBao { TieuDe = dto.TieuDe.Trim(), TieuDeTiengAnh = dto.TieuDeTiengAnh?.Trim(),
            TomTat = HuitJournal.Shared.RichTextPlain.ToPlainText(dto.TomTat?.Trim()), TuKhoa = dto.TuKhoa?.Trim(), MaChuyenNganh = dto.MaChuyenNganh,
            MaNguoiDung = dto.MaTacGia, TrangThai = "Chờ sơ duyệt", NgayGui = now, NgayCapNhat = now };
        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.BaiBaos.Add(article);
        await _db.SaveChangesAsync();
        _db.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao { MaBaiBao = article.MaBaiBao,
            TrangThaiMoi = article.TrangThai, NgayChuyen = now, MaNguoiThucHien = actorId,
            GhiChu = "Tòa soạn tiếp nhận hồ sơ bản thảo." });
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { success = true, maBaiBao = article.MaBaiBao });
    }

    [HttpPost("articles/{id:int}/edit")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> EditArticle(int id, [FromBody] EditorialArticleRequest dto)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(_db, "Journal:Article:" + id);
        var article = await _db.BaiBaos.FindAsync(id);
        if (article == null) return NotFound(new { message = "Không tìm thấy bài báo." });
        if (article.TrangThai == "Đã xuất bản" || article.TrangThai == "Đã rút")
            return BadRequest(new { message = "Không thể sửa bài đã phát hành hoặc đã rút." });
        if (dto.MaTacGia != article.MaNguoiDung)
            return BadRequest(new { message = "Không thể đổi tác giả chính qua thao tác sửa thông tin bài báo." });
        var invalid = await ValidateArticle(dto, false);
        if (invalid != null) return BadRequest(new { message = invalid });
        article.TieuDe = dto.TieuDe.Trim(); article.TieuDeTiengAnh = dto.TieuDeTiengAnh?.Trim();
        article.TomTat = HuitJournal.Shared.RichTextPlain.ToPlainText(dto.TomTat?.Trim()); article.TuKhoa = dto.TuKhoa?.Trim();
        article.MaChuyenNganh = dto.MaChuyenNganh; article.NgayCapNhat = WorkflowTools.VietnamNow;
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { success = true });
    }

    [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
    [HttpPost("articles/{id:int}/withdraw")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> WithdrawArticle(int id)=>Task.FromResult<IActionResult>(Conflict(new{message="Cần yêu cầu tác giả và hồ sơ rút bài trình Tổng biên tập. Không rút trực tiếp qua đường cũ."}));

    private async Task<string?> ValidateArticle(EditorialArticleRequest dto, bool validateAuthor)
    {
        if (string.IsNullOrWhiteSpace(dto.TieuDe) || dto.TieuDe.Length > 500 ||
            dto.TieuDeTiengAnh?.Length > 500 || dto.TuKhoa?.Length > 255)
            return "Tiêu đề hoặc từ khóa không hợp lệ.";
        if (!await _db.ChuyenNganhs.AnyAsync(c => c.MaChuyenNganh == dto.MaChuyenNganh))
            return "Chuyên ngành không tồn tại.";
        if (validateAuthor && !await _db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == dto.MaTacGia && u.TrangThai))
            return "Tác giả không tồn tại hoặc đã bị khóa.";
        return null;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> Categories() => Ok(await _db.ChuyenNganhs.AsNoTracking()
        .OrderBy(c => c.MaChuyenNganh).Select(c => new { c.MaChuyenNganh, c.TenChuyenNganh,
            c.MoTa, SoBaiBao = c.BaiBaos.Count }).ToListAsync());

    [HttpPost("categories/save")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> SaveCategory([FromBody] EditorialCategoryRequest dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TenChuyenNganh) || dto.TenChuyenNganh.Length > 255 || dto.MoTa?.Length > 500)
            return BadRequest(new { message = "Tên hoặc mô tả chuyên ngành không hợp lệ." });
        if (await _db.ChuyenNganhs.AnyAsync(c => c.TenChuyenNganh == dto.TenChuyenNganh.Trim() && c.MaChuyenNganh != dto.MaChuyenNganh))
            return BadRequest(new { message = "Tên chuyên ngành đã tồn tại." });
        var category = dto.MaChuyenNganh == 0 ? new ChuyenNganh() : await _db.ChuyenNganhs.FindAsync(dto.MaChuyenNganh);
        if (category == null) return NotFound(new { message = "Không tìm thấy chuyên ngành." });
        category.TenChuyenNganh = dto.TenChuyenNganh.Trim(); category.MoTa = dto.MoTa?.Trim();
        if (dto.MaChuyenNganh == 0) _db.ChuyenNganhs.Add(category);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, maChuyenNganh = category.MaChuyenNganh });
    }

    [HttpPost("categories/{id:int}/delete")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.ChuyenNganhs.FindAsync(id);
        if (category == null) return NotFound(new { message = "Không tìm thấy chuyên ngành." });
        if (await _db.BaiBaos.AnyAsync(b => b.MaChuyenNganh == id) ||
            await _db.NguoiDungChuyenMons.AnyAsync(c => c.MaChuyenNganh == id))
            return BadRequest(new { message = "Chuyên ngành đang được bài báo hoặc chuyên gia sử dụng." });
        _db.ChuyenNganhs.Remove(category); await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpGet("issues")]
    public async Task<IActionResult> Issues()
    {
        var markers=await _db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssuePreparation").Select(r=>r.Payload).ToListAsync();
        var prepared=markers.Select(p=>System.Text.Json.JsonDocument.Parse(p)).Select(j=>{using(j){return j.RootElement.GetProperty("IssueId").GetInt32();}}).ToHashSet();
        var items=await _db.SoTapChis.AsNoTracking().OrderByDescending(s=>s.Nam).ThenByDescending(s=>s.Tap).ThenByDescending(s=>s.So)
            .Select(s=>new{s.MaSoTapChi,s.TenSo,s.Tap,s.So,s.Nam,s.NgayPhatHanh,s.TrangThai,SoLuongBai=s.BaiBaos.Count}).ToListAsync();
        var covers = await IssueCoverStore.Read(_db, items.Select(s => s.MaSoTapChi));
        return Ok(items.Select(s=>new{s.MaSoTapChi,s.TenSo,s.Tap,s.So,s.Nam,s.NgayPhatHanh,s.TrangThai,s.SoLuongBai,AnhBiaUrl=covers.GetValueOrDefault(s.MaSoTapChi),HasIssuePreparationWorkflow=prepared.Contains(s.MaSoTapChi)}));
    }

    [HttpGet("issues/{id:int}")]
    public async Task<IActionResult> Issue(int id)
    {
        var issue = await _db.SoTapChis.AsNoTracking().Where(s => s.MaSoTapChi == id)
            .Select(s => new { s.MaSoTapChi, s.TenSo, s.Tap, s.So, s.Nam, s.NgayPhatHanh, s.TrangThai, SoLuongBai = s.BaiBaos.Count }).SingleOrDefaultAsync();
        if (issue == null) return NotFound(new { message = "Không tìm thấy số tạp chí." });
        var covers = await IssueCoverStore.Read(_db, [id]);
        return Ok(new { issue.MaSoTapChi, issue.TenSo, issue.Tap, issue.So, issue.Nam, issue.NgayPhatHanh, issue.TrangThai,
            issue.SoLuongBai, AnhBiaUrl = covers.GetValueOrDefault(id), HasIssuePreparationWorkflow = await JournalWorkflowService.HasIssuePreparation(_db, id) });
    }

    [HttpGet("metrics")]
    public async Task<IActionResult> Metrics()
    {
        var articleCounts = await _db.BaiBaos.AsNoTracking().Where(b => b.TrangThai != "Đã rút")
            .GroupBy(b => b.TrangThai).Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync();
        int Count(string status) => articleCounts.FirstOrDefault(c => c.Status == status)?.Count ?? 0;
        return Ok(new {
            TongBaiBao = articleCounts.Sum(c => c.Count), ChoSoDuyet = Count("Chờ sơ duyệt"),
            DangPhanBien = Count("Đang phản biện"),
            CanChinhSua = Count("Chờ sửa hình thức") + Count("Chờ chỉnh sửa"),
            ChoQuyetDinh = Count("Chờ quyết định"), DaXuatBan = Count("Đã xuất bản"),
            TongNguoiDung = await _db.NguoiDungs.CountAsync(),
            TongPhanBien = await _db.NguoiDungs.CountAsync(u => u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Chuyên gia phản biện")),
            TongSoTapChi = await _db.SoTapChis.CountAsync()
        });
    }

    [HttpGet("metrics/by-status")]
    public async Task<IActionResult> CountsByStatus() => Ok(await _db.BaiBaos.AsNoTracking()
        .Where(b => b.TrangThai != "Đã rút")
        .GroupBy(b => b.TrangThai).Select(g => new { g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.Key, x => x.Count));

    [HttpGet("metrics/by-category")]
    public async Task<IActionResult> CountsByCategory() => Ok(await _db.ChuyenNganhs.AsNoTracking()
        .Select(c => new { c.TenChuyenNganh, Count = c.BaiBaos.Count(b => b.TrangThai != "Đã rút") })
        .ToDictionaryAsync(x => x.TenChuyenNganh, x => x.Count));

    [HttpGet("reviewers")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Reviewers([FromQuery] int? maBaiBao)
    {
        var query = _db.NguoiDungs.AsNoTracking()
            .Where(u => u.TrangThai && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Chuyên gia phản biện"));
        if (maBaiBao.HasValue)
        {
            var article = await _db.BaiBaos.AsNoTracking().Where(b => b.MaBaiBao == maBaiBao)
                .Select(b => new { b.MaNguoiDung, b.MaChuyenNganh, AuthorName = b.TacGia.HoTen, AuthorEmail = b.TacGia.Email }).SingleOrDefaultAsync();
            if (article == null) return NotFound(new { message = "Không tìm thấy bài báo." });
            query = query.Where(u => u.MaNguoiDung != article.MaNguoiDung && u.HoTen != article.AuthorName && u.Email != article.AuthorEmail &&
                u.NguoiDungChuyenMons.Any(c => c.MaChuyenNganh == article.MaChuyenNganh) &&
                !_db.DongTacGias.Any(c => c.MaBaiBao == maBaiBao && (c.MaNguoiDung == u.MaNguoiDung || c.HoTen == u.HoTen || c.Email == u.Email)));
        }
        return Ok(await query.OrderBy(u => u.HoTen).ThenBy(u => u.MaNguoiDung)
            .Select(u => new { u.MaNguoiDung, u.HoTen, u.Email, u.HocVi, u.DonVi }).ToListAsync());
    }

    [HttpGet("reviewer-candidates")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập")]
    public async Task<IActionResult> ReviewerCandidates([FromQuery] string? keyword)
    {
        var query = _db.NguoiDungs.AsNoTracking().Where(u => u.TrangThai &&
            !u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Chuyên gia phản biện") &&
            (u.HocVi == "Thạc sĩ" || u.HocVi == "Tiến sĩ" || u.HocVi == "TSKH" ||
             u.HocHam == "Phó giáo sư" || u.HocHam == "Giáo sư"));
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(u => u.HoTen.Contains(term) || u.Email.Contains(term));
        }
        return Ok(await query.OrderBy(u => u.HoTen).Take(100)
            .Select(u => new { u.MaNguoiDung, u.HoTen, u.Email, u.HocVi, u.HocHam, u.DonVi })
            .ToListAsync());
    }

    [HttpPost("reviewers/grant")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập")]
    public async Task<IActionResult> GrantReviewer([FromBody] ReviewerRoleRequest dto)
    {
        if (dto.MaNguoiDung <= 0) return BadRequest(new { message = "Mã người dùng không hợp lệ." });
        var user = await _db.NguoiDungs.Include(u => u.NguoiDungVaiTros)
            .FirstOrDefaultAsync(u => u.MaNguoiDung == dto.MaNguoiDung && u.TrangThai);
        if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản đang hoạt động." });
        if (user.HocVi is not ("Thạc sĩ" or "Tiến sĩ" or "TSKH") &&
            user.HocHam is not ("Phó giáo sư" or "Giáo sư"))
            return BadRequest(new { message = "Ứng viên cần có học vị tối thiểu Thạc sĩ hoặc học hàm tương đương." });
        var role = await _db.VaiTros.FirstOrDefaultAsync(r => r.TenVaiTro == "Chuyên gia phản biện");
        if (role == null) return StatusCode(503, new { message = "CSDL chưa có vai trò Chuyên gia phản biện." });
        if (user.NguoiDungVaiTros.Any(r => r.MaVaiTro == role.MaVaiTro))
            return Ok(new { success = true, message = "Tài khoản đã có quyền phản biện." });
        _db.NguoiDungVaiTros.Add(new NguoiDungVaiTro { MaNguoiDung = user.MaNguoiDung, MaVaiTro = role.MaVaiTro });
        await _db.SaveChangesAsync();
        return Ok(new { success = true, message = $"Đã cấp quyền phản biện cho {user.HoTen}." });
    }

    [HttpGet("assignments")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Assignments([FromQuery] int? maBaiBao, [FromQuery] string? trangThai)
    {
        var query = _db.PhanCongPhanBiens.AsNoTracking().AsQueryable();
        if (maBaiBao > 0) query = query.Where(p => p.MaBaiBao == maBaiBao);
        else query = query.Where(p => p.BaiBao.TrangThai != "Đã rút");
        if (trangThai == "Quá hạn") query = query.Where(p => p.TrangThai != "Đã đánh giá" &&
            p.TrangThai != "Từ chối phản biện" && p.HanHoanThanh < WorkflowTools.VietnamNow);
        else if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả") query = query.Where(p => p.TrangThai == trangThai);
        var rows = await query.Select(p => new {
            CanXuLyHangDoi = (p.BaiBao.TrangThai == "Chờ sơ duyệt" || p.BaiBao.TrangThai == "Chờ quyết định" || p.BaiBao.TrangThai == "Đang phản biện") &&
                p.SoVong == _db.PhanCongPhanBiens.Where(a => a.MaBaiBao == p.MaBaiBao).Max(a => a.SoVong) &&
                _db.WorkflowRecords.Any(r => r.ArticleId == p.MaBaiBao && r.Kind == "ReviewQueueExhausted" && r.State == "Exhausted"),
            p.MaPhanCong, p.SoVong, p.NgayPhanCong, p.HanPhanHoi, p.HanHoanThanh, p.TrangThai,
            p.ThuTuUuTien, p.LaChiDinhTrucTiep,
            p.MaBaiBao, p.MaNguoiDung, TenPhanBien = p.ChuyenGia.HoTen, EmailPhanBien = p.ChuyenGia.Email,
            DonViPhanBien = p.ChuyenGia.DonVi, TieuDeBaiBao = p.BaiBao.TieuDe,
            DiemTongKet = p.PhieuDanhGia == null ? null : p.PhieuDanhGia.DiemTongKet,
            KienNghi = p.PhieuDanhGia == null ? null : p.PhieuDanhGia.KienNghi,
            MaPhieuDaNop = p.PhieuDanhGia == null ? (int?)null : p.PhieuDanhGia.MaPhieu,
            NgayDanhGiaDaNop = p.PhieuDanhGia == null ? (DateTime?)null : p.PhieuDanhGia.NgayDanhGia
        }).ToListAsync();
        return Ok(rows.OrderByDescending(p => p.CanXuLyHangDoi).ThenByDescending(p => p.NgayPhanCong));
    }

    [HttpGet("assignments/{id:int}/evaluation")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public async Task<IActionResult> Evaluation(int id)
    {
        var evaluation = await _db.PhieuDanhGias.AsNoTracking().Where(p => p.MaPhanCong == id)
            .Select(p => new { p.MaPhieu, p.DiemTinhMoi, p.DiemPhuongPhap, p.DiemKetQua,
                p.DiemTrinhBay, p.DiemTongKet, p.NhanXetChoTacGia, p.NhanXetBaoMat,
                p.KienNghi, p.NgayDanhGia, p.MaPhanCong }).FirstOrDefaultAsync();
        return evaluation == null ? NotFound(new { message = "Chưa có phiếu đánh giá." }) : Ok(evaluation);
    }
}
