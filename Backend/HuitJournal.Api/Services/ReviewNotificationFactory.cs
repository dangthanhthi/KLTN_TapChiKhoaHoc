using HuitJournal.Api.Models;

namespace HuitJournal.Api.Services;

public static class ReviewNotificationFactory
{
    public static ThongBao Reminder(PhanCongPhanBien assignment, BaiBao article) => new()
    {
        MaNguoiDung = assignment.MaNguoiDung,
        VaiTroScope = "PhanBien",
        LoaiSuKien = "NhacHanPhanBien",
        MaBaiBao = article.MaBaiBao,
        MaPhanCong = assignment.MaPhanCong,
        TieuDe = assignment.TrangThai == "Chờ phản hồi"
            ? $"Nhắc trả lời lời mời phản biện bài #{article.MaBaiBao}"
            : $"Nhắc nộp nhận xét phản biện bài #{article.MaBaiBao}",
        NoiDung = Summary($"{article.TieuDe}\nVòng {assignment.SoVong}. Hạn trả lời: {assignment.HanPhanHoi:dd/MM/yyyy}. Hạn nộp nhận xét: {assignment.HanHoanThanh:dd/MM/yyyy}."),
        LienKetDieuHuong = $"reviewer.html?assignmentId={assignment.MaPhanCong}",
        NgayTaoUtc = DateTime.UtcNow
    };

    public static ThongBao Replacement(PhanCongPhanBien assignment, BaiBao article, string reason) => new()
    {
        MaNguoiDung = assignment.MaNguoiDung,
        VaiTroScope = "PhanBien",
        LoaiSuKien = "ThayPhanBien",
        MaBaiBao = article.MaBaiBao,
        MaPhanCong = assignment.MaPhanCong,
        TieuDe = $"Phân công phản biện bài #{article.MaBaiBao} đã kết thúc",
        NoiDung = Summary($"{article.TieuDe}\nTòa soạn đã kết thúc phân công phản biện này. Lý do: {reason}"),
        LienKetDieuHuong = $"reviewer.html?assignmentId={assignment.MaPhanCong}",
        NgayTaoUtc = DateTime.UtcNow
    };

    internal static string Summary(string text)
    {
        if (text.Length <= 1000) return text;
        int length = char.IsHighSurrogate(text[998]) ? 998 : 999;
        return text[..length] + "…";
    }
}
