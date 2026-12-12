using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

// The caller holds Journal:Article:{id} inside a transaction and has saved the response/expiry.
public static class ReviewQueueCoordinator
{
    public static string ReminderKey(int assignmentId, DateTime date) =>
        JsonSerializer.Serialize(new { Key = $"{assignmentId}:{date:yyyyMMdd}" });
    public static string LegacyManualReminderKey(int assignmentId, DateTime date) =>
        JsonSerializer.Serialize(new { Key = $"manual:{assignmentId}:{date:yyyyMMdd}" });

    public static async Task Advance(QLTapChiKhoaHocContext db, BaiBao article, int round, string webUrl, string editorialInbox, string? contentRoot = null, string? responseBaseUrl = null)
    {
        var supplemental = await SupplementalReviewBinding.Latest(db, article.MaBaiBao);
        if (supplemental?.State == "Invited" && supplemental.Basis.Round == round) return;
        var assignment = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round).OrderBy(p => p.MaPhanCong).FirstOrDefaultAsync();
        var rereview = assignment == null ? null : await RereviewAssignmentBinding.Find(db, assignment);
        if (rereview != null && (contentRoot == null || !await RereviewAssignmentBinding.Valid(db, contentRoot, article.MaBaiBao, rereview))) return;
        if (article.TrangThai is not ("Đang phản biện" or "Chờ sơ duyệt" or "Chờ quyết định" or "Đã gửi bản sửa")
            || await db.WorkflowRecords.AnyAsync(r => r.ArticleId == article.MaBaiBao && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))))
            || await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == article.MaBaiBao && p.SoVong > round)
            || rereview == null && await db.ThuMucBaiBaos.AnyAsync(f => f.MaBaiBao == article.MaBaiBao && f.SoVong > round)) return;
        if (!await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round && p.ThuTuUuTien != null)) return;
        var preparation = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == article.MaBaiBao && r.Kind == "ReviewPreparation");
        if(preparation?.State == LegacyReviewRecoveryBinding.PreparationState && (contentRoot == null || await LegacyReviewRecoveryBinding.Current(db,contentRoot,article.MaBaiBao) == null))return;
        var window = round == 1 ? WorkflowTools.Read<HuitJournal.Api.DTOs.ReviewPreparationState>(preparation) : null;
        int responseDays = Math.Clamp(window?.ResponseWindowDays ?? 7, 1, 180);
        int completionDays = Math.Clamp(window?.CompletionWindowDays ?? 21, responseDays + 3, 365);
        if (rereview != null)
        {
            responseDays = Math.Clamp((rereview.ResponseDue - rereview.ProposedAtUtc.AddHours(7).Date).Days, 1, 180);
            completionDays = Math.Clamp((rereview.CompletionDue - rereview.ProposedAtUtc.AddHours(7).Date).Days, responseDays + 3, 365);
        }
        var active = await db.PhanCongPhanBiens.CountAsync(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round &&
            (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"));
        var queued = await db.PhanCongPhanBiens.Include(p => p.ChuyenGia)
            .Where(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round && p.TrangThai == "Trong hàng đợi" && p.ChuyenGia.TrangThai &&
                p.ChuyenGia.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Chuyên gia phản biện") &&
                p.ChuyenGia.NguoiDungChuyenMons.Any(c => c.MaChuyenNganh == article.MaChuyenNganh) &&
                p.MaNguoiDung != article.MaNguoiDung &&
                !db.NguoiDungs.Any(u => u.MaNguoiDung == article.MaNguoiDung && (u.Email == p.ChuyenGia.Email || u.HoTen == p.ChuyenGia.HoTen)) &&
                !db.DongTacGias.Any(c => c.MaBaiBao == article.MaBaiBao && (c.MaNguoiDung == p.MaNguoiDung || c.Email == p.ChuyenGia.Email || c.HoTen == p.ChuyenGia.HoTen)))
            .OrderBy(p => p.ThuTuUuTien).ThenBy(p => p.MaPhanCong).Take(Math.Max(0, 2 - active)).ToListAsync();
        var invitationTemplate = queued.Count == 0 ? null : await InvitationTemplateStore.Load(db, round > 1 ? "Rereview" : "Initial");
        foreach (var next in queued)
        {
            next.TrangThai = "Chờ phản hồi"; next.NgayPhanCong = WorkflowTools.VietnamNow;
            next.HanPhanHoi = WorkflowTools.VietnamNow.Date.AddDays(responseDays); next.HanHoanThanh = WorkflowTools.VietnamNow.Date.AddDays(completionDays);
            db.EmailOutboxes.Add(await ReviewerMailResponse.Mail(db, next, invitationTemplate!, "MoiPhanBien", next.ChuyenGia, article, webUrl, responseBaseUrl));
            await NotifyInvitation(db, next, article);
            db.WorkflowRecords.Add(new WorkflowRecord { ArticleId = article.MaBaiBao, UserId = next.MaNguoiDung, Kind = "ReviewQueuePromoted", State = "Promoted",
                Payload = JsonSerializer.Serialize(new { AssignmentId = next.MaPhanCong, ReviewerId = next.MaNguoiDung, Round = round, Priority = next.ThuTuUuTien, PromotedAtUtc = DateTime.UtcNow }) });
            db.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao { MaBaiBao = article.MaBaiBao, TrangThaiCu = article.TrangThai, TrangThaiMoi = article.TrangThai,
                NgayChuyen = WorkflowTools.VietnamNow, GhiChu = $"Tự động mời chuyên gia dự phòng #{next.MaNguoiDung}, ưu tiên {next.ThuTuUuTien}, Vòng {round}." });
            active++;
        }
        var records = await db.WorkflowRecords.Where(r => r.ArticleId == article.MaBaiBao && r.Kind == "ReviewQueueExhausted" && r.State == "Exhausted").ToListAsync();
        var alerts = records.Where(r => RoundOf(r.Payload) == round).ToList();
        var acceptedNow = await db.PhanCongPhanBiens.CountAsync(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round &&
            (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"));
        foreach (var alert in alerts)
        {
            var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(alert.Payload)!;
            data["AcceptedReviewersCount"] = JsonSerializer.SerializeToElement(acceptedNow);
            data["ActiveInvitationsCount"] = JsonSerializer.SerializeToElement(active);
            alert.Payload = JsonSerializer.Serialize(data); alert.UpdatedUtc = DateTime.UtcNow;
        }
        if (active >= 2)
        {
            foreach (var alert in alerts) { alert.State = "Resolved"; alert.UpdatedUtc = DateTime.UtcNow; }
        }
        else if (alerts.Count == 0)
        {
            var accepted = await db.PhanCongPhanBiens.CountAsync(p => p.MaBaiBao == article.MaBaiBao && p.SoVong == round &&
                (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"));
            db.WorkflowRecords.Add(new WorkflowRecord { ArticleId = article.MaBaiBao, Kind = "ReviewQueueExhausted", State = "Exhausted",
                Payload = JsonSerializer.Serialize(new { ArticleId = article.MaBaiBao, Round = round, AcceptedReviewersCount = accepted,
                    Message = "Không còn chuyên gia dự phòng đang hoạt động. Tòa soạn cần chỉ định bổ sung.", ExhaustedAtUtc = DateTime.UtcNow }) });
            var staffIds = await db.NguoiDungVaiTros.Where(r => r.NguoiDung.TrangThai &&
                (r.VaiTro.TenVaiTro == "Ban biên tập" || r.VaiTro.TenVaiTro == "Tổng biên tập" || r.VaiTro.TenVaiTro == "Quản trị hệ thống"))
                .Select(r => r.MaNguoiDung).Distinct().ToListAsync();
            foreach (var staffId in staffIds)
                db.ThongBaos.Add(new ThongBao { MaNguoiDung = staffId, VaiTroScope = "BienTap",
                    LoaiSuKien = "HangDoiCanKiet", MaBaiBao = article.MaBaiBao,
                    TieuDe = $"Cần chỉ định phản biện: bài #{article.MaBaiBao}, vòng {round}",
                    NoiDung = $"{article.TieuDe}. Đã nhận lời {accepted}/2; không còn chuyên gia dự phòng. Mở quản lý phản biện để chỉ định bổ sung.",
                    LienKetDieuHuong = $"editorial-workflow.html?articleId={article.MaBaiBao}", NgayTaoUtc = DateTime.UtcNow });
            db.EmailOutboxes.Add(WorkflowTools.Mail("HangDoiCanKiet", editorialInbox,
                "[HUIT Journal] Cảnh báo: Hàng đợi phản biện bài #" + article.MaBaiBao + " đã cạn kiệt",
                $"Bài: {article.TieuDe}\nVòng: {round}. Đã nhận lời: {accepted}/2.\nMở Quản lý phản biện trên ứng dụng tòa soạn WinForms để chỉ định bổ sung. Ban biên tập có thể mở {webUrl.TrimEnd('/')}/editorial-workflow.html?articleId={article.MaBaiBao}."));
        }
        await db.SaveChangesAsync();
    }
    // Save the assignment first so the bell links to its actual database ID.
    public static async Task NotifyInvitation(QLTapChiKhoaHocContext db, PhanCongPhanBien assignment, BaiBao article)
    {
        if (db.ThongBaos.Local.Any(n => n.MaPhanCong == assignment.MaPhanCong && n.LoaiSuKien == "LoiMoiPhanBien") ||
            await db.ThongBaos.AnyAsync(n => n.MaPhanCong == assignment.MaPhanCong && n.LoaiSuKien == "LoiMoiPhanBien")) return;
        db.ThongBaos.Add(new ThongBao { MaNguoiDung = assignment.MaNguoiDung, VaiTroScope = "PhanBien",
            LoaiSuKien = "LoiMoiPhanBien", MaBaiBao = article.MaBaiBao, MaPhanCong = assignment.MaPhanCong,
            TieuDe = assignment.LaChiDinhTrucTiep ? $"Phân công phản biện bài #{article.MaBaiBao}" : $"Lời mời phản biện bài #{article.MaBaiBao}",
            NoiDung = assignment.LaChiDinhTrucTiep
                ? $"{article.TieuDe}. Vòng {assignment.SoVong}; hạn nộp phiếu {assignment.HanHoanThanh:dd/MM/yyyy}. Nhiệm vụ đã được chỉ định, không cần nhận lời."
                : $"{article.TieuDe}. Vòng {assignment.SoVong}; hạn phản hồi {assignment.HanPhanHoi:dd/MM/yyyy}.",
            LienKetDieuHuong = $"reviewer.html?assignmentId={assignment.MaPhanCong}", NgayTaoUtc = DateTime.UtcNow });
    }
    private static int? RoundOf(string payload)
    {
        try { using var data = JsonDocument.Parse(payload); return data.RootElement.TryGetProperty("Round", out var round) && round.TryGetInt32(out var value) ? value : null; }
        catch (JsonException) { return null; }
    }
}
