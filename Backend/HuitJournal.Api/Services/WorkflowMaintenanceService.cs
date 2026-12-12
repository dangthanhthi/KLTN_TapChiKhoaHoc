using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public class WorkflowMaintenanceService(QLTapChiKhoaHocContext db, IConfiguration config, IWebHostEnvironment? env = null)
{
    public async Task RunAsync(int? articleId = null)
    {
        var from = config.GetValue<DateTimeOffset?>("EmailVerification:WorkflowMaintenanceCreatedFromUtc");
        var fromVietnam = from.HasValue ? TimeZoneInfo.ConvertTime(from.Value, WorkflowTools.VietnamZone).DateTime : (DateTime?)null;
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:ReviewMaintenance");
        var today = WorkflowTools.VietnamNow.Date;
        // Explicitly imported presentation fixtures keep their recorded states and
        // in-app notices; unattended reminders must not email fixture recipients.
        var demoArticleIds = new HashSet<int>();
        var demoImports = await db.WorkflowRecords.AsNoTracking()
            .Where(r => r.Kind == "NotificationDemoImport" && r.State == "Complete")
            .Select(r => r.Payload).ToListAsync();
        foreach (var payload in demoImports)
        {
            try
            {
                using var data = JsonDocument.Parse(payload);
                if (!data.RootElement.TryGetProperty("SuppressAutomaticMaintenance", out var suppress) ||
                    suppress.ValueKind != JsonValueKind.True ||
                    !data.RootElement.TryGetProperty("ArticleMap", out var map) || map.ValueKind != JsonValueKind.Array) continue;
                foreach (var item in map.EnumerateArray())
                    if (item.TryGetProperty("TargetId", out var id) && id.TryGetInt32(out var value) && value > 0)
                        demoArticleIds.Add(value);
            }
            catch (JsonException) { /* A malformed audit payload must not stop maintenance. */ }
        }
        var ids = await db.PhanCongPhanBiens.AsNoTracking().Where(p => (!articleId.HasValue || p.MaBaiBao == articleId) &&
            (!fromVietnam.HasValue || p.NgayPhanCong >= fromVietnam.Value) &&
            !demoArticleIds.Contains(p.MaBaiBao) &&
            (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá"))
            .Select(p => p.MaBaiBao).Distinct().OrderBy(id => id).ToListAsync();
        foreach (var id in ids) await WorkflowTools.LockAsync(db, "Journal:Article:" + id);
        var expiredRounds = new Dictionary<(int ArticleId, int Round), BaiBao>();
        var pending = await db.PhanCongPhanBiens.Include(p => p.ChuyenGia).Include(p => p.BaiBao)
            .Where(p => (!articleId.HasValue || p.MaBaiBao == articleId.Value) &&
                (!fromVietnam.HasValue || p.NgayPhanCong >= fromVietnam.Value) &&
                !demoArticleIds.Contains(p.MaBaiBao) &&
                (p.BaiBao.TrangThai == "Đang phản biện" || p.BaiBao.TrangThai == "Chờ sơ duyệt" || p.BaiBao.TrangThai == "Chờ quyết định") &&
                (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá") &&
                !db.WorkflowRecords.Any(r => r.ArticleId == p.MaBaiBao && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))) &&
                p.SoVong == db.PhanCongPhanBiens.Where(x => x.MaBaiBao == p.MaBaiBao).Max(x => x.SoVong) &&
                (!db.ThuMucBaiBaos.Any(f => f.MaBaiBao == p.MaBaiBao && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa") && f.SoVong > p.SoVong)
                    || db.WorkflowRecords.Any(r => r.ArticleId == p.MaBaiBao && r.Kind == RereviewAssignmentBinding.Kind && r.State == "Invited"))).ToListAsync();
        foreach (var p in pending)
        {
            var rereview = await RereviewAssignmentBinding.Find(db, p);
            if (rereview != null && (env == null || !await RereviewAssignmentBinding.Valid(db, env.ContentRootPath, p.MaBaiBao, rereview))) continue;
            if (p.TrangThai == "Chờ phản hồi" && p.HanPhanHoi?.Date < today)
            {
                p.TrangThai = "Từ chối phản biện";
                db.WorkflowRecords.Add(new WorkflowRecord { ArticleId = p.MaBaiBao, UserId = p.MaNguoiDung, Kind = "InvitationExpiry", State = "Expired",
                    Payload = JsonSerializer.Serialize(new { AssignmentId = p.MaPhanCong, Round = p.SoVong, Reason = "Quá hạn phản hồi lời mời." }) });
                expiredRounds[(p.MaBaiBao, p.SoVong)] = p.BaiBao;
                continue;
            }
            var due = p.TrangThai == "Chờ phản hồi" ? p.HanPhanHoi : p.HanHoanThanh;
            if (due == null || due.Value.Date > today.AddDays(3) || !p.ChuyenGia.TrangThai) continue;
            // One reminder per assignment each Vietnam calendar day, even with multiple API instances.
            var key = ReviewQueueCoordinator.ReminderKey(p.MaPhanCong, today);
            var legacyKey = ReviewQueueCoordinator.LegacyManualReminderKey(p.MaPhanCong, today);
            if (await db.WorkflowRecords.AnyAsync(r => r.Kind == "ReviewReminder" && (r.Payload == key || r.Payload == legacyKey))) continue;
            db.WorkflowRecords.Add(new WorkflowRecord { ArticleId = p.MaBaiBao, UserId = p.MaNguoiDung, Kind = "ReviewReminder", State = "Queued", Payload = key });
            db.EmailOutboxes.Add(WorkflowTools.Mail("NhacHanPhanBien", p.ChuyenGia.Email, "[HUIT Journal] Nhắc hạn phản biện bài #" + p.MaBaiBao,
                $"Hạn: {due:dd/MM/yyyy}. Trạng thái: {p.TrangThai}. Vui lòng mở {config["EmailVerification:PublicWebBaseUrl"]}/reviewer.html để xử lý."));

            // Nhắc nhở chuông thông báo (In-app Notification) cho Chuyên gia phản biện
            var todayUtc = DateTime.UtcNow.Date;
            if (p.TrangThai == "Chờ phản hồi")
            {
                var alreadyNotified = await db.ThongBaos.AnyAsync(t => t.MaNguoiDung == p.MaNguoiDung && t.MaPhanCong == p.MaPhanCong && t.LoaiSuKien == "NhacHanLoiMoi" && t.NgayTaoUtc.Date == todayUtc);
                if (!alreadyNotified)
                {
                    db.ThongBaos.Add(new ThongBao
                    {
                        MaNguoiDung = p.MaNguoiDung,
                        VaiTroScope = "PhanBien",
                        LoaiSuKien = "NhacHanLoiMoi",
                        TieuDe = $"[Nhắc hạn] Lời mời phản biện bài #{p.MaBaiBao} sắp hết hạn",
                        NoiDung = $"Lời mời phản biện bài báo \"{p.BaiBao.TieuDe}\" (Vòng {p.SoVong}) sẽ hết hạn vào ngày {p.HanPhanHoi:dd/MM/yyyy}. Quý Thầy/Cô vui lòng phản hồi trước hạn này.",
                        LienKetDieuHuong = $"reviewer.html?assignmentId={p.MaPhanCong}",
                        MaBaiBao = p.MaBaiBao,
                        MaPhanCong = p.MaPhanCong,
                        DaDoc = false,
                        NgayTaoUtc = DateTime.UtcNow
                    });
                }
            }
            else if (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá")
            {
                var alreadyNotified = await db.ThongBaos.AnyAsync(t => t.MaNguoiDung == p.MaNguoiDung && t.MaPhanCong == p.MaPhanCong && t.LoaiSuKien == "NhacHanDanhGia" && t.NgayTaoUtc.Date == todayUtc);
                if (!alreadyNotified)
                {
                    db.ThongBaos.Add(new ThongBao
                    {
                        MaNguoiDung = p.MaNguoiDung,
                        VaiTroScope = "PhanBien",
                        LoaiSuKien = "NhacHanDanhGia",
                        TieuDe = $"[Nhắc hạn] Hạn nộp phiếu đánh giá bài #{p.MaBaiBao}",
                        NoiDung = $"Hạn nộp phiếu đánh giá BM-02 bài báo \"{p.BaiBao.TieuDe}\" là ngày {due:dd/MM/yyyy}. Quý Thầy/Cô vui lòng hoàn tất đánh giá.",
                        LienKetDieuHuong = $"reviewer.html?assignmentId={p.MaPhanCong}",
                        MaBaiBao = p.MaBaiBao,
                        MaPhanCong = p.MaPhanCong,
                        DaDoc = false,
                        NgayTaoUtc = DateTime.UtcNow
                    });
                }
            }
        }
        await db.SaveChangesAsync();
        foreach (var (key, article) in expiredRounds)
            await ReviewQueueCoordinator.Advance(db, article, key.Round,
                config["EmailVerification:PublicWebBaseUrl"] ?? "http://localhost:8088",
                config["Workflow:EditorialInbox"] ?? config["EmailVerification:SenderEmail"] ?? "journal@huit.edu.vn", env?.ContentRootPath, config["EmailVerification:PublicApiBaseUrl"]);
        await tx.CommitAsync();
    }
    public async Task PublishScheduledAsync(IssuePublicationService publisher)
    {
        var from = config.GetValue<DateTimeOffset?>("EmailVerification:WorkflowMaintenanceCreatedFromUtc")?.UtcDateTime;
        var schedules = await db.WorkflowRecords.Where(r => r.Kind == "IssueSchedule" && r.State == "Pending" && r.UpdatedUtc <= DateTime.UtcNow
            && (!from.HasValue || r.CreatedUtc >= from.Value)).OrderBy(r => r.UpdatedUtc).Take(10).ToListAsync();
        foreach (var schedule in schedules)
        {
            var issueId = JsonDocument.Parse(schedule.Payload).RootElement.GetProperty("IssueId").GetInt32();
            var authorized = await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == schedule.UserId && u.TrangThai &&
                u.NguoiDungVaiTros.Any(v => v.VaiTro.TenVaiTro == "Quản trị hệ thống" || v.VaiTro.TenVaiTro == "Tổng biên tập"));
            var result = authorized ? await publisher.Publish(issueId, schedule.UserId!.Value) : (403, (object)new { message = "Tài khoản lập lịch không còn quyền phát hành." });
            schedule.State = result.Item1 == 200 ? "Published" : "Failed";
            schedule.UpdatedUtc = DateTime.UtcNow;
            schedule.Payload = JsonSerializer.Serialize(new { IssueId = issueId, Result = result.Item2 });
            try { await db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { db.Entry(schedule).State = EntityState.Detached; }
        }
    }
}
