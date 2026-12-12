using HuitJournal.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public sealed record MonthlyReportMetric(string Key, string Name, int Count, string Unit, string Definition);
public sealed record MonthlyReviewerReport(int ReviewerId, string Name, string Institution, int TotalInvitations, int DeclinedCount, double DeclineRate);
public sealed record MonthlyEditorialReportData(int Year, int Month, DateTimeOffset LoadedAt,
    IReadOnlyList<MonthlyReportMetric> Metrics, IReadOnlyList<MonthlyReviewerReport> TopDeclinedReviewers);

/// <summary>Read-only event counts. Local SQL dates are Vietnam wall time; workflow dates are UTC.</summary>
public sealed class MonthlyEditorialReport(QLTapChiKhoaHocContext db)
{
    public async Task<MonthlyEditorialReportData> ReadAsync(int year, int month, CancellationToken ct)
    {
        if (year is < 1900 or > 9998 || month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        var from = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var until = from.AddMonths(1);
        var utcFrom = TimeZoneInfo.ConvertTimeToUtc(from, WorkflowTools.VietnamZone);
        var utcUntil = TimeZoneInfo.ConvertTimeToUtc(until, WorkflowTools.VietnamZone);
        var articles = db.BaiBaos.AsNoTracking().Where(a => a.TrangThai != "Đã rút");
        var ids = articles.Select(a => a.MaBaiBao);
        var history = db.LichSuTrangThais.AsNoTracking().Where(h => ids.Contains(h.MaBaiBao) && h.NgayChuyen >= from && h.NgayChuyen < until);
        var records = db.WorkflowRecords.AsNoTracking().Where(r => r.CreatedUtc >= utcFrom && r.CreatedUtc < utcUntil);
        var articleRecords = records.Where(r => r.ArticleId != null && ids.Contains(r.ArticleId.Value));
        int received = await articles.CountAsync(a => a.NgayGui >= from && a.NgayGui < until, ct);
        int screening = await history.CountAsync(h => (h.TrangThaiCu == "Chờ sơ duyệt" || h.TrangThaiCu == "Đang sơ duyệt" || h.TrangThaiCu == "Chờ sửa hình thức")
            && h.TrangThaiMoi != h.TrangThaiCu && (h.TrangThaiMoi == "Chờ phản biện" || h.TrangThaiMoi == "Đang phản biện" || h.TrangThaiMoi == "Chờ sửa hình thức" || h.TrangThaiMoi == "Từ chối"), ct);
        int decisions = await history.CountAsync(h => h.TrangThaiCu == "Chờ quyết định" && h.TrangThaiMoi != h.TrangThaiCu, ct);
        var invitations = db.PhanCongPhanBiens.AsNoTracking().Where(p => ids.Contains(p.MaBaiBao) && p.NgayPhanCong >= from && p.NgayPhanCong < until
            && p.TrangThai != "Trong hàng đợi" && p.TrangThai != "Dự phòng"
            && (p.HanPhanHoi != null || p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá"
                || p.TrangThai == "Đã đánh giá" || p.TrangThai == "Từ chối phản biện" || p.TrangThai == "Từ chối" || p.TrangThai == "Declined"));
        int invited = await invitations.CountAsync(ct);
        int evaluations = await db.PhieuDanhGias.AsNoTracking().CountAsync(p => ids.Contains(p.PhanCongPhanBien.MaBaiBao)
            && p.NgayDanhGia >= from && p.NgayDanhGia < until, ct);
        int revisions = await articleRecords.CountAsync(r => r.Kind == "AuthorRevision", ct);
        int proofs = await articleRecords.CountAsync(r => r.Kind == "Proof", ct);
        int issues = await records.CountAsync(r => r.Kind == "IssueReleaseAction" && r.State == "Publish", ct);
        var reviewers = await invitations.GroupBy(p => new { p.MaNguoiDung, p.ChuyenGia.HoTen, p.ChuyenGia.DonVi })
            .Select(g => new { Id = g.Key.MaNguoiDung, Name = g.Key.HoTen, Institution = g.Key.DonVi, Total = g.Count(),
                Declined = g.Count(p => p.TrangThai == "Từ chối phản biện" || p.TrangThai == "Từ chối" || p.TrangThai == "Declined") })
            .Where(r => r.Declined > 0).ToListAsync(ct);
        var top = reviewers.Select(r => new MonthlyReviewerReport(r.Id, r.Name, r.Institution ?? "", r.Total, r.Declined,
                Math.Round(100d * r.Declined / r.Total, 1))).OrderByDescending(r => r.DeclinedCount).ThenByDescending(r => r.DeclineRate)
            .ThenBy(r => r.Name, StringComparer.Ordinal).ThenBy(r => r.ReviewerId).Take(30).ToArray();
        return new(year, month, DateTimeOffset.UtcNow,
        [
            new("received", "Bản thảo mới nhận", received, "bài", "Đếm bài theo ngày gửi trong tháng; không gồm bài đã rút."),
            new("screening", "Chuyển bước sơ duyệt", screening, "lượt", "Lịch sử chuyển từ sơ duyệt sang phản biện, yêu cầu sửa hình thức hoặc từ chối trong tháng; không đếm thao tác lưu nháp."),
            new("decisions", "Quyết định sau phản biện", decisions, "lượt", "Lịch sử chuyển khỏi Chờ quyết định trong tháng; một bài có thể có nhiều lượt qua các vòng."),
            new("invitations", "Lời mời phản biện đã gửi", invited, "lời mời", "Theo ngày phân công của lời mời đã kích hoạt trong tháng; không tính dự phòng chưa mời."),
            new("evaluations", "Phiếu phản biện đã nhận", evaluations, "phiếu", "Phiếu chính thức theo ngày đánh giá trong tháng, không tính phiếu nháp."),
            new("revisions", "Bản sửa tác giả đã gửi", revisions, "lượt", "Theo thời điểm tạo hồ sơ AuthorRevision, không lấy trạng thái hiện tại hoặc ngày nộp bài gốc."),
            new("proofs", "Bản in thử đã gửi tác giả", proofs, "lượt", "Theo thời điểm tạo lời duyệt bản in thử; các lần gửi lại được ghi thành các lượt riêng."),
            new("issues", "Lượt công bố số tạp chí", issues, "lượt", "Theo nhật ký phát hành IssueReleaseAction/Publish trong tháng; không dùng ngày phát hành dự kiến.")
        ], top);
    }
}
