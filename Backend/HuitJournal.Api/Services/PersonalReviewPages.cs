using HuitJournal.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class PhanBienService
{
    public async Task<PhanCongListItemDto?> GetMyReviewAssignmentAsync(int userId, int assignmentId) =>
        (await LoadReviewAssignmentsAsync(userId, [assignmentId])).SingleOrDefault();

    public async Task<ReviewerPageDto> GetMyReviewAssignmentsPageAsync(int userId, string view, string status, string sort, string? search, int page, int pageSize, int? articleId = null)
    {
        if (view is not ("active" or "history" or "all") || status is not ("all" or "pending" or "draft" or "overdue" or "due") ||
            sort is not ("newest" or "deadline" or "title") || page < 1 || page > 100000 || pageSize < 1 || pageSize > 50 || search?.Length > 200)
            throw new ArgumentException("Bộ lọc hoặc thông tin phân trang không hợp lệ.");
        string[] closed = ["Đã đánh giá", "Từ chối phản biện", "Đã hủy", "Đã huỷ"];
        var now = WorkflowTools.VietnamNow;
        var soon = now.AddDays(3);
        var all = _context.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaNguoiDung == userId && p.TrangThai != "Trong hàng đợi");
        if (articleId.HasValue) all = all.Where(p => p.MaBaiBao == articleId);
        var active = all.Where(p => !closed.Contains(p.TrangThai) && p.PhieuDanhGia == null);
        var due = active.Where(p => (p.TrangThai == "Chờ phản hồi" ? (p.HanPhanHoi ?? p.HanHoanThanh) : p.HanHoanThanh) >= now &&
            (p.TrangThai == "Chờ phản hồi" ? (p.HanPhanHoi ?? p.HanHoanThanh) : p.HanHoanThanh) <= soon);
        var overdue = active.Where(p => (p.TrangThai == "Chờ phản hồi" ? (p.HanPhanHoi ?? p.HanHoanThanh) : p.HanHoanThanh) < now);
        var summary = new ReviewerSummaryDto(await active.CountAsync(), await due.CountAsync(), await overdue.CountAsync(),
            await all.CountAsync(p => p.PhieuDanhGia != null || p.TrangThai == "Đã đánh giá"));
        var query = view == "active" ? active : view == "history" ? all.Where(p => p.PhieuDanhGia != null || p.TrangThai == "Đã đánh giá") : all;
        if (!string.IsNullOrWhiteSpace(search)) {
            var q = search.Trim();
            query = query.Where(p => p.BaiBao.TieuDe.Contains(q) || p.BaiBao.ChuyenNganh.TenChuyenNganh.Contains(q) ||
                p.MaBaiBao.ToString().Contains(q) || p.MaPhanCong.ToString().Contains(q));
        }
        if (status == "pending") query = query.Where(p => p.TrangThai == "Chờ phản hồi");
        if (status == "due") query = query.Where(p => due.Select(d => d.MaPhanCong).Contains(p.MaPhanCong));
        if (status == "overdue") query = query.Where(p => overdue.Select(d => d.MaPhanCong).Contains(p.MaPhanCong));
        if (status == "draft") query = query.Where(p => p.PhieuDanhGia == null &&
            (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá") && p.PhieuDanhGiaBanNhap != null &&
            ((p.PhieuDanhGiaBanNhap.NhanXetChoTacGia ?? "").Trim() != "" || (p.PhieuDanhGiaBanNhap.NhanXetBaoMat ?? "").Trim() != "" || (p.PhieuDanhGiaBanNhap.KienNghi ?? "").Trim() != ""));
        var total = await query.CountAsync();
        page = Math.Min(page, Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)));
        var ordered = sort == "title" ? query.OrderBy(p => p.BaiBao.TieuDe).ThenBy(p => p.MaPhanCong) :
            sort == "newest" ? query.OrderByDescending(p => p.NgayPhanCong).ThenByDescending(p => p.MaPhanCong) :
            query.OrderBy(p => (p.TrangThai == "Chờ phản hồi" ? (p.HanPhanHoi ?? p.HanHoanThanh) : p.HanHoanThanh) == null)
                .ThenBy(p => p.TrangThai == "Chờ phản hồi" ? (p.HanPhanHoi ?? p.HanHoanThanh) : p.HanHoanThanh).ThenBy(p => p.MaPhanCong);
        var ids = await ordered.Skip((page - 1) * pageSize).Take(pageSize).Select(p => p.MaPhanCong).ToArrayAsync();
        var items = await LoadReviewAssignmentsAsync(userId, ids);
        return new ReviewerPageDto(items.OrderBy(p => Array.IndexOf(ids, p.MaPhanCong)).ToList(), total, page, pageSize, summary);
    }
}
