using System.Security.Claims;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

[ApiController]
[Route("api/editorial-articles")]
[Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
public class EditorialArticleController : ControllerBase
{
    public sealed class ExtendAssignmentRequest
    {
        public DateTime HanHoanThanh { get; set; }
    }
    public sealed class PageMetadataRequest
    {
        public int? TrangBatDau { get; set; }
        public int? TrangKetThuc { get; set; }
        public string? MaDOI { get; set; }
    }

    private readonly QLTapChiKhoaHocContext _context;
    public EditorialArticleController(QLTapChiKhoaHocContext context) => _context = context;

    [HttpPost("{id}/pages")]
    public async Task<IActionResult> UpdatePages(int id, [FromBody] PageMetadataRequest dto)
    {
        await using var composition = await _context.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(_context, "Journal:IssueComposition");
        var article = await _context.BaiBaos.Include(b => b.SoTapChi).FirstOrDefaultAsync(b => b.MaBaiBao == id);
        if (article == null) return NotFound(new { message = "Không tìm thấy bài báo." });
        if(await JournalWorkflowService.HasConcernHold(_context,id))return Conflict(new{message="Bài tạm dừng để thẩm tra độc lập."});
        if (article.MaSoTapChi == null) return BadRequest(new { message = "Bài báo chưa được xếp vào số tạp chí." });
        if (await JournalWorkflowService.HasIssuePreparation(_context, article.MaSoTapChi))
            return Conflict(new { message = "Mở hồ sơ xếp số để cập nhật trang theo phiên bản." });
        if (article.TrangThai == "Đã xuất bản" || article.SoTapChi?.TrangThai == "Đã xuất bản" || article.SoTapChi?.TrangThai == "Đã phát hành")
            return BadRequest(new { message = "Không thể sửa trang hoặc DOI của bài đã phát hành." });
        if (dto.TrangBatDau.HasValue != dto.TrangKetThuc.HasValue ||
            (dto.TrangBatDau.HasValue && (dto.TrangBatDau < 1 || dto.TrangKetThuc < dto.TrangBatDau)))
            return BadRequest(new { message = "Khoảng trang không hợp lệ." });
        string? doi;
        try { doi = DoiTools.Normalize(dto.MaDOI); }
        catch (ArgumentException e) { return BadRequest(new { message = e.Message }); }
        if (doi != null && await _context.BaiBaos.AnyAsync(b => b.MaBaiBao != id && b.MaDOI == doi))
            return Conflict(new { message = "DOI đã được gán cho bài khác." });
        if (doi != article.MaDOI && await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == id && r.Kind == "DOI" && r.State == "Verified"))
            return Conflict(new { message = "Không thể thay DOI đã xác thực." });
        article.TrangBatDau = dto.TrangBatDau;
        article.TrangKetThuc = dto.TrangKetThuc;
        article.MaDOI = doi;
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        await _context.SaveChangesAsync();
        await composition.CommitAsync();
        return Ok(new { success = true });
    }

    [HttpPost("{id}/unassign")]
    public async Task<IActionResult> Unassign(int id)
    {
        await using var composition = await _context.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(_context, "Journal:IssueComposition");
        var article = await _context.BaiBaos.Include(b => b.SoTapChi).FirstOrDefaultAsync(b => b.MaBaiBao == id);
        if (article == null) return NotFound(new { message = "Không tìm thấy bài báo." });
        if(await JournalWorkflowService.HasConcernHold(_context,id))return Conflict(new{message="Bài tạm dừng để thẩm tra độc lập."});
        if (article.MaSoTapChi == null) return BadRequest(new { message = "Bài báo chưa thuộc số tạp chí nào." });
        if (await JournalWorkflowService.HasIssuePreparation(_context, article.MaSoTapChi))
            return Conflict(new { message = "Mở hồ sơ xếp số để gỡ bài và giữ lịch sử." });
        if (article.TrangThai == "Đã xuất bản" || article.SoTapChi?.TrangThai == "Đã xuất bản" || article.SoTapChi?.TrangThai == "Đã phát hành")
            return BadRequest(new { message = "Không thể gỡ bài khỏi số đã phát hành." });
        var oldStatus = article.TrangThai;
        article.MaSoTapChi = null;
        article.TrangBatDau = null;
        article.TrangKetThuc = null;
        // DOI remains attached to the article when it is removed from an unpublished issue.
        article.TrangThai = "Đang chế bản";
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
        {
            MaBaiBao = id,
            TrangThaiCu = oldStatus,
            TrangThaiMoi = article.TrangThai,
            NgayChuyen = WorkflowTools.VietnamNow,
            MaNguoiThucHien = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            GhiChu = "Ban biên tập gỡ bài khỏi số tạp chí trước phát hành."
        });
        await _context.SaveChangesAsync();
        await composition.CommitAsync();
        return Ok(new { success = true });
    }

    [HttpPost("assignments/{id}/extend")]
    public async Task<IActionResult> ExtendAssignment(int id, [FromBody] ExtendAssignmentRequest dto)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        var articleId = await _context.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaPhanCong == id)
            .Select(p => (int?)p.MaBaiBao).SingleOrDefaultAsync();
        if (articleId == null) return NotFound(new { message = "Không tìm thấy phân công phản biện." });
        await WorkflowTools.LockAsync(_context, "Journal:Article:" + articleId.Value);
        if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == "ReviewPreparation"))
            return Conflict(new { message = "Mở Theo dõi phản biện để gia hạn và ghi rõ lý do." });
        var assignment = await _context.PhanCongPhanBiens.Include(p => p.BaiBao).FirstOrDefaultAsync(p => p.MaPhanCong == id);
        if (assignment == null) return NotFound(new { message = "Không tìm thấy phân công phản biện." });
        if (assignment.BaiBao.TrangThai is "Đã xuất bản" or "Từ chối" or "Đã rút" ||
            assignment.TrangThai is not ("Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá") ||
            dto.HanHoanThanh.Date <= WorkflowTools.VietnamNow.Date ||
            (assignment.HanPhanHoi.HasValue && dto.HanHoanThanh.Date < assignment.HanPhanHoi.Value.Date.AddDays(3)) ||
            (assignment.HanHoanThanh.HasValue && dto.HanHoanThanh.Date <= assignment.HanHoanThanh.Value.Date))
            return BadRequest(new { message = "Chỉ được gia hạn phân công đang xử lý với hạn mới muộn hơn hạn cũ và sau hạn phản hồi ít nhất 3 ngày." });
        assignment.HanHoanThanh = dto.HanHoanThanh.Date;
        var actorId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var val) ? val : (int?)null;
        _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
        {
            MaBaiBao = assignment.MaBaiBao,
            TrangThaiCu = assignment.BaiBao.TrangThai,
            TrangThaiMoi = assignment.BaiBao.TrangThai,
            NgayChuyen = WorkflowTools.VietnamNow,
            MaNguoiThucHien = actorId,
            GhiChu = $"Gia hạn hoàn thành phản biện (Phân công #{assignment.MaPhanCong}) đến {dto.HanHoanThanh:dd/MM/yyyy}."
        });
        await _context.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { success = true });
    }

    [HttpPost("assignments/{id}/remove")]
    [Authorize(Roles = "Quản trị hệ thống,Tổng biên tập")]
    public async Task<IActionResult> RemoveAssignment(int id)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        var articleId = await _context.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaPhanCong == id)
            .Select(p => (int?)p.MaBaiBao).SingleOrDefaultAsync();
        if (articleId == null) return NotFound(new { message = "Không tìm thấy phân công phản biện." });
        await WorkflowTools.LockAsync(_context, "Journal:Article:" + articleId.Value);
        if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == "ReviewPreparation"))
            return Conflict(new { message = "Không xóa phân công của hồ sơ này. Dùng Theo dõi phản biện để giữ lịch sử." });
        var assignment = await _context.PhanCongPhanBiens.Include(p => p.BaiBao).Include(p => p.PhieuDanhGia)
            .FirstOrDefaultAsync(p => p.MaPhanCong == id);
        if (assignment == null) return NotFound(new { message = "Không tìm thấy phân công phản biện." });

        if (assignment.PhieuDanhGia != null || assignment.BaiBao.TrangThai == "Đã xuất bản")
            return BadRequest(new { message = "Không thể hủy phân công đã có phiếu BM-02 hoặc bài đã xuất bản." });
        if (assignment.BaiBao.TrangThai == "Đang phản biện" && assignment.TrangThai is ("Đồng ý phản biện" or "Đang đánh giá") &&
            await _context.PhanCongPhanBiens.CountAsync(p => p.MaBaiBao == assignment.MaBaiBao &&
                p.SoVong == assignment.SoVong && (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá") && p.MaPhanCong != id) < 2)
            return BadRequest(new { message = "Không thể giảm số chuyên gia xuống dưới hai khi vòng phản biện đang mở." });

        assignment.TrangThai = "Đã hủy";
        var actorId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var aid) ? aid : (int?)null;
        _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
        {
            MaBaiBao = assignment.MaBaiBao,
            TrangThaiCu = assignment.BaiBao.TrangThai,
            TrangThaiMoi = assignment.BaiBao.TrangThai,
            NgayChuyen = WorkflowTools.VietnamNow,
            MaNguoiThucHien = actorId,
            GhiChu = $"Hủy phân công phản biện #{assignment.MaPhanCong} (Chuyên gia #{assignment.MaNguoiDung})."
        });
        await _context.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { success = true });
    }
}
