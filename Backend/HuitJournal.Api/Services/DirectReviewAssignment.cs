using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

internal static class DirectReviewAssignment
{
    internal const string DeclineMessage = "Đây là nhiệm vụ được tòa soạn chỉ định, không thể từ chối. Vui lòng liên hệ Biên tập viên nếu cần đổi người phản biện.";

    internal static EmailOutbox Mail(PhanCongPhanBien assignment, NguoiDung reviewer, BaiBao article,
        string webUrl, string? scope)
    {
        string link = webUrl.TrimEnd('/') + "/reviewer.html?assignmentId=" + assignment.MaPhanCong;
        return WorkflowTools.Mail("PhanCongPhanBien", reviewer.Email,
            $"[HUIT Journal] Phân công phản biện bài JST-{article.MaBaiBao:D4}",
            $"Kính gửi {reviewer.HoTen},\n\nTòa soạn phân công chuyên gia phản biện bài JST-{article.MaBaiBao:D4}: {article.TieuDe}."
            + $"\nVòng phản biện: {assignment.SoVong}.\nHạn nộp phiếu đánh giá: {assignment.HanHoanThanh:dd/MM/yyyy}."
            + (string.IsNullOrWhiteSpace(scope) ? "" : "\nPhạm vi đánh giá: " + scope)
            + "\nĐây là nhiệm vụ được chỉ định, không cần nhận lời và không có thao tác từ chối."
            + " Nếu không thể thực hiện hoặc có xung đột lợi ích, vui lòng liên hệ Biên tập viên để xem xét đổi người."
            + "\n\nMở nhiệm vụ phản biện: " + link);
    }

    internal static async Task StartArticleIfReady(QLTapChiKhoaHocContext db, BaiBao article, int round)
    {
        if (article.TrangThai is not ("Chờ sơ duyệt" or "Chờ quyết định" or "Đã gửi bản sửa")) return;
        int count = await db.PhanCongPhanBiens.CountAsync(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round
            && (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"));
        if (count < 2) return;
        string previous = article.TrangThai;
        article.TrangThai = "Đang phản biện";
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        db.LichSuTrangThais.Add(new() { MaBaiBao = article.MaBaiBao, TrangThaiCu = previous,
            TrangThaiMoi = article.TrangThai, NgayChuyen = WorkflowTools.VietnamNow,
            GhiChu = $"Đã đủ {count} chuyên gia nhận nhiệm vụ phản biện vòng {round}." });
    }
}
