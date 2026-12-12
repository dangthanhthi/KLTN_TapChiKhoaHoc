using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

public static partial class NotificationService
{
    private sealed record EditorialNotice(int MaThongBao, string VaiTroScope, string LoaiSuKien,
        string TieuDe, string NoiDung, string LienKetDieuHuong, int? MaBaiBao, int? MaPhanCong,
        bool DaDoc, DateTime NgayTaoUtc);

    private static void AddServerEditorialNotifications(List<NotificationItem> items)
    {
        var rows = JournalApiClient.Read<List<EditorialNotice>>("/api/Notification?scope=BienTap&limit=50")
            ?? throw new InvalidOperationException(JournalApiClient.LastError ?? "Chưa tải được thông báo gửi đến Biên tập viên.");
        foreach (var row in rows.Where(r => r.MaThongBao > 0 && r.VaiTroScope is "Chung" or "BienTap")
            .OrderByDescending(r => r.NgayTaoUtc).DistinctBy(r => (r.LoaiSuKien, r.MaBaiBao, r.LienKetDieuHuong)))
        {
            var type = row.LoaiSuKien switch {
                "KetQuaSoDuyet" => "BaiBaoMoi", "InitialReviewDecision" => "InitialReviewDecision",
                "RevisionDecision" => "RevisionDecision", "SupplementalReview" => "SupplementalReview",
                "IssueRelease" => "IssueRelease", "ConcernIntake" => "ConcernIntake",
                "RereviewRoster" => "RereviewRoster",
                "ConcernResolution" => "ConcernResolution", "WithdrawalDossier" => "WithdrawalDossier",
                "PublicationAmendment" => "PublicationAmendment", _ => null };
            if (type == null) continue;
            int? issue = null;
            if (type == "IssueRelease")
            {
                const string prefix = "issue-release:";
                if (!row.LienKetDieuHuong.StartsWith(prefix, StringComparison.Ordinal)
                    || !int.TryParse(row.LienKetDieuHuong[prefix.Length..], out var id) || id <= 0) continue;
                issue = id;
            }
            else if (row.MaBaiBao is not > 0) continue;
            if (items.Any(i => i.LoaiThongBao == type && i.MaBaiBao == (row.MaBaiBao ?? 0) && i.MaSoTapChi == issue)) continue;
            string key = "SERVER_EDITORIAL_" + row.MaThongBao;
            string body = row.NoiDung;
            if (row.LoaiSuKien == "KetQuaSoDuyet")
                body = body.Replace("ReturnToEditor", "Yêu cầu Biên tập viên kiểm tra lại hồ sơ", StringComparison.Ordinal)
                    .Replace("ApproveReview", "Đã duyệt chuyển phản biện", StringComparison.Ordinal)
                    .Replace("ContinueVerification", "Tiếp tục xác minh", StringComparison.Ordinal);
            items.Add(new NotificationItem { Id = key, MaBaiBao = row.MaBaiBao ?? 0, MaSoTapChi = issue,
                MaPhanCong = row.MaPhanCong, LoaiThongBao = type, TieuDeVi = row.TieuDe,
                TieuDeEn = row.TieuDe, NoiDungVi = body, NoiDungEn = body,
                ThoiGian = row.NgayTaoUtc.UtcToVietnamTime(), DaDoc = row.DaDoc || IsNotificationRead(key) });
        }
    }
}
