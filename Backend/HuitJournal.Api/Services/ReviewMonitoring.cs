using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    public async Task<ReviewMonitoringDocument> ReadReviewMonitoring(int articleId, int actor, string workRole)
    {
        var article = await ScreeningActor(articleId, actor, workRole);
        var today = WorkflowTools.VietnamNow.Date;
        var source = await ScreeningSource(articleId);
        var approval = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
        var preparation = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == PreparationKind);
        var state = WorkflowTools.Read<ReviewPreparationState>(preparation);
        var rows = await db.PhanCongPhanBiens.AsNoTracking().Include(p => p.ChuyenGia).Include(p => p.PhieuDanhGia)
            .Where(p => p.MaBaiBao == articleId).OrderBy(p => p.ThuTuUuTien ?? int.MaxValue).ThenBy(p => p.MaPhanCong).ToListAsync();
        int round = rows.Select(p => p.SoVong).DefaultIfEmpty(1).Max();
        var current = rows.Where(p => p.SoVong == round).ToArray();
        var boundPlan = current.Length == 0 ? null : await RereviewAssignmentBinding.Find(db, current[0]);
        bool boundRereview = boundPlan != null && await RereviewAssignmentBinding.Valid(db, env.ContentRootPath, articleId, boundPlan);
        var supplemental = await SupplementalReviewBinding.Latest(db, articleId);
        bool boundSupplement = supplemental?.State == "Invited" && supplemental.Basis.Round == round
            && await SupplementalReviewBinding.Valid(db, env.ContentRootPath, supplemental);
        bool withdrawal = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        bool bound = source != null && approval?.State == "ApprovedForReview" && state?.SourceFileId == source.MaThuMuc
            && state.ApprovalRevision == Convert.ToBase64String(approval.RowVersion)
            && FlowDraft(approval, source.MaThuMuc).SourceFileId == source.MaThuMuc;
        var recovered = await LegacyReviewRecoveryBinding.Current(db, env.ContentRootPath, articleId);
        bound = bound || recovered != null;
        bool firstRound = round == 1 && (source?.SoVong ?? 1) == 1
            && !await db.ThuMucBaiBaos.AnyAsync(f => f.MaBaiBao == articleId && f.SoVong > 1);
        string? block = workRole != "Editor" ? "Tổng biên tập xem tiến độ; Biên tập viên thực hiện theo dõi phản biện."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra."
            : article.TrangThai != "Đang phản biện" && !((boundRereview || boundSupplement) && article.TrangThai is "Chờ quyết định" or "Đã gửi bản sửa") ? "Bài không còn ở bước phản biện."
            : !firstRound && !boundRereview && !boundSupplement ? "Chưa xác minh gói file và phân công của vòng hiện tại."
            : !boundRereview && !boundSupplement && (!bound || preparation?.State != "InvitationsQueued" && recovered == null) ? "Cần hồ sơ chuẩn bị phản biện của bản thảo hiện tại."
            : current.Length == 0 ? "Chưa tạo lời mời phản biện." : null;
        bool manage = block == null;
        var candidates = await ReviewCandidates(article, actor);
        var eligible = candidates.Where(c => c.CanSelect).Select(c => c.ReviewerId).ToHashSet();
        int reserves = current.Count(p => p.TrangThai == "Trong hàng đợi" && eligible.Contains(p.MaNguoiDung));
        var reminderRows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "ReviewReminder").ToListAsync();
        var eventRows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "ReviewMonitoringAction")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var currentIds = current.Select(p => p.MaPhanCong).ToHashSet();
        var events = eventRows.Select(r => JsonSerializer.Deserialize<ReviewMonitoringEvent>(r.Payload)!)
            .Where(e => currentIds.Contains(e.AssignmentId)).ToArray();
        var items = current.Select(p =>
        {
            var report = p.PhieuDanhGia;
            bool waiting = p.TrangThai == "Chờ phản hồi";
            bool reviewing = p.TrangThai is "Đồng ý phản biện" or "Đang đánh giá";
            DateTime? due = waiting ? p.HanPhanHoi : reviewing ? p.HanHoanThanh : null;
            bool overdue = due.HasValue && due.Value.Date < today;
            var reminder = reminderRows.Where(r => ReminderMatches(r.Payload, p.MaPhanCong))
                .Select(r => ReminderDate(r.Payload)).Where(d => d.HasValue).OrderByDescending(d => d).FirstOrDefault();
            bool open = manage && report == null && eligible.Contains(p.MaNguoiDung);
            bool remind = open && (waiting && !overdue || reviewing) && reminder != today;
            bool extendResponse = open && waiting;
            bool extendReview = open && reviewing;
            // An overdue accepted reviewer is replaced explicitly, never by a timer.
            bool replace = manage && report == null && (waiting || reviewing) && overdue && reserves > 0 && !boundSupplement;
            string? why = !manage ? block : report != null ? "Đã có kết quả; không sửa phân công."
                : p.TrangThai == "Đã đánh giá" ? "Trạng thái và phiếu chưa khớp; cần kiểm tra lại hồ sơ."
                : p.TrangThai == "Trong hàng đợi" ? "Chuyên gia dự phòng, chưa có lời mời."
                : p.TrangThai == "Từ chối phản biện" ? "Lời mời đã kết thúc; giữ lại lịch sử."
                : !eligible.Contains(p.MaNguoiDung) ? "Cần kiểm tra lại điều kiện chuyên gia."
                : null;
            return new ReviewMonitoringAssignment(p.MaPhanCong, p.MaNguoiDung, p.ChuyenGia.HoTen, p.ChuyenGia.DonVi,
                p.ThuTuUuTien, p.TrangThai, p.HanPhanHoi, p.HanHoanThanh, overdue, report != null,
                report?.MaPhieu, report?.NgayDanhGia, report?.KienNghi, reminder,
                new(remind, extendResponse, extendReview, replace, why), p.LaChiDinhTrucTiep);
        }).ToArray();
        int completed = items.Count(p => p.HasEvaluation && p.Status == "Đã đánh giá");
        int accepted = items.Count(p => p.Status is "Đồng ý phản biện" or "Đang đánh giá" || p.HasEvaluation && p.Status == "Đã đánh giá");
        int waitingCount = items.Count(p => p.Status == "Chờ phản hồi");
        string stage = withdrawal ? "Paused" : !manage && workRole == "Editor" ? "ReadOnly"
            : items.Any(p => p.Status == "Đã đánh giá" && !p.HasEvaluation) ? "IncompleteEvaluation"
            : boundSupplement ? "SupplementalReview" : completed >= 2 ? "ReviewsReady" : accepted + waitingCount < 2 ? "NeedsReviewer"
            : accepted > 0 ? "Reviewing" : "WaitingResponses";
        string revision = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            article.TrangThai, Source = source?.MaThuMuc, Approval = approval == null ? null : Convert.ToBase64String(approval.RowVersion),
            Preparation = preparation == null ? null : Convert.ToBase64String(preparation.RowVersion), today, withdrawal, workRole,
            Items = items, Events = events, reserves }))));
        return new(articleId, $"JST-{articleId:D4}", article.TieuDe, round, stage, revision, waitingCount, accepted, completed,
            reserves, items, events, new(true, manage, block, manage));
    }

    private static bool ReminderMatches(string payload, int assignmentId)
    {
        try
        {
            using var json = JsonDocument.Parse(payload);
            string? key = json.RootElement.GetProperty("Key").GetString();
            return key?.StartsWith(assignmentId + ":", StringComparison.Ordinal) == true
                || key?.StartsWith("manual:" + assignmentId + ":", StringComparison.Ordinal) == true;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException) { return false; }
    }
    private static DateTime? ReminderDate(string payload)
    {
        using var json = JsonDocument.Parse(payload);
        string? key = json.RootElement.GetProperty("Key").GetString();
        return DateTime.TryParseExact(key?.Split(':').LastOrDefault(), "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var day) ? day : null;
    }

    public async Task<ReviewMonitoringDocument> WriteReviewMonitoring(int articleId, int actor, ReviewMonitoringCommand dto)
    {
        Validate(dto);
        if (dto.WorkRole != "Editor") throw new UnauthorizedAccessException();
        if (dto.RequestId == Guid.Empty || dto.Action is not ("Remind" or "ExtendResponse" or "ExtendReview" or "ExtendReviewBatch" or "ReplaceWithReserve"))
            throw new ArgumentException("Thao tác theo dõi phản biện không hợp lệ.");
        string fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { articleId, actor, Command = dto }))));
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, dto.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == dto.RequestId);
        if (receipt != null)
        {
            using var json = JsonDocument.Parse(receipt.Payload);
            if (receipt.Kind != "ReviewMonitoringCommand" || receipt.ArticleId != articleId || receipt.UserId != actor
                || json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<ReviewMonitoringDocument>()!;
        }
        var before = await ReadReviewMonitoring(articleId, actor, dto.WorkRole);
        if (dto.ExpectedRevision != before.Revision) throw new DbUpdateConcurrencyException();
        if(dto.Action == "ExtendReviewBatch")
        {
            var ids=dto.AssignmentIds?.ToArray();
            if(ids==null||ids.Length==0||ids.Length>before.Assignments.Count||ids.Any(id=>id<=0)||ids.Distinct().Count()!=ids.Length||!ids.Contains(dto.AssignmentId))
                throw new ArgumentException("Chọn danh sách phân công gia hạn hợp lệ, không trùng lặp.");
            if(!before.Access.CanManage)throw new InvalidOperationException(before.Access.BlockReason??"Không có quyền gia hạn.");
            string batchReason=dto.Reason?.Trim()??"";
            if(batchReason.Length is <10 or >2000)throw new ArgumentException("Nêu lý do từ 10 đến 2000 ký tự.");
            var batchToday=WorkflowTools.VietnamNow.Date;
            if(!dto.CompletionDue.HasValue||dto.CompletionDue.Value.Date<=batchToday||dto.CompletionDue.Value.Date>batchToday.AddDays(365))
                throw new ArgumentException("Hạn nộp phải sau hôm nay và trong 365 ngày.");
            foreach(int id in ids)
            {
                var selected=before.Assignments.SingleOrDefault(a=>a.AssignmentId==id)??throw new KeyNotFoundException("Phân công không thuộc vòng hiện tại của bài báo.");
                if(!selected.Access.CanExtendReview||selected.HasEvaluation||!selected.CompletionDue.HasValue||selected.CompletionDue.Value.Date>=batchToday
                    ||selected.Status is not ("Đồng ý phản biện" or "Đang đánh giá")
                    ||dto.CompletionDue.Value.Date<=selected.CompletionDue.Value.Date
                    ||selected.ResponseDue.HasValue&&dto.CompletionDue.Value.Date<selected.ResponseDue.Value.Date.AddDays(3))
                    throw new InvalidOperationException("Có phản biện không còn quá hạn hoặc không được gia hạn. Chưa lưu thay đổi; hãy tải lại danh sách.");
            }
            var assignments=await db.PhanCongPhanBiens.Include(a=>a.ChuyenGia).Where(a=>a.MaBaiBao==articleId&&a.SoVong==before.Round&&ids.Contains(a.MaPhanCong)).ToListAsync();
            if(assignments.Count!=ids.Length)throw new DbUpdateConcurrencyException();
            foreach(var batchAssignment in assignments)
            {
                batchAssignment.HanHoanThanh=dto.CompletionDue.Value.Date;
                db.EmailOutboxes.Add(WorkflowTools.Mail("GiaHanPhanBien",batchAssignment.ChuyenGia.Email,$"[HUIT Journal] Gia hạn phản biện bài #{articleId}",
                    $"{article.TieuDe}\nVòng {batchAssignment.SoVong}. Hạn nộp phiếu mới: {batchAssignment.HanHoanThanh:dd/MM/yyyy}.\nLý do: {batchReason}"));
                db.ThongBaos.Add(new(){MaNguoiDung=batchAssignment.MaNguoiDung,VaiTroScope="PhanBien",LoaiSuKien="GiaHanPhanBien",MaBaiBao=articleId,MaPhanCong=batchAssignment.MaPhanCong,
                    TieuDe=$"Gia hạn nộp phiếu phản biện: bài #{articleId}",NoiDung=ReviewDeadlineNotice(batchAssignment.SoVong,batchAssignment.HanPhanHoi,batchAssignment.HanHoanThanh,batchReason),
                    LienKetDieuHuong=$"reviewer.html?assignmentId={batchAssignment.MaPhanCong}",NgayTaoUtc=DateTime.UtcNow});
                var batchAudit=new ReviewMonitoringEvent(Guid.NewGuid(),batchAssignment.MaPhanCong,"ExtendReview",batchReason,DateTime.UtcNow);
                db.WorkflowRecords.Add(new(){Id=batchAudit.Id,ArticleId=articleId,UserId=actor,Kind="ReviewMonitoringAction",State="Applied",Payload=JsonSerializer.Serialize(batchAudit)});
            }
            AddScreeningHistory(article,actor,article.TrangThai,ReviewTextPreview($"Gia hạn nộp phiếu cho {ids.Length} phản biện (phân công {string.Join(", ",ids.OrderBy(id=>id))}). Lý do: {batchReason}",500),null);
            article.NgayCapNhat=WorkflowTools.VietnamNow;await db.SaveChangesAsync();
            var batchDocument=await ReadReviewMonitoring(articleId,actor,dto.WorkRole);
            db.WorkflowRecords.Add(new(){Id=dto.RequestId,ArticleId=articleId,UserId=actor,Kind="ReviewMonitoringCommand",State="Applied",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=batchDocument})});
            await db.SaveChangesAsync();await tx.CommitAsync();return batchDocument;
        }
        var item = before.Assignments.SingleOrDefault(p => p.AssignmentId == dto.AssignmentId) ?? throw new KeyNotFoundException();
        bool allowed = dto.Action switch {
            "Remind" => item.Access.CanRemind, "ExtendResponse" => item.Access.CanExtendResponse,
            "ExtendReview" => item.Access.CanExtendReview, _ => item.Access.CanReplaceWithReserve };
        if (!before.Access.CanManage || !allowed)
            throw new InvalidOperationException(item.Access.BlockReason ?? before.Access.BlockReason ?? "Phân công không cho phép thao tác này. Hãy tải lại tiến độ.");
        string reason = dto.Reason?.Trim() ?? "";
        if (dto.Action != "Remind" && reason.Length < 10) throw new ArgumentException("Nêu lý do từ 10 đến 2000 ký tự.");
        var assignment = await db.PhanCongPhanBiens.Include(p => p.ChuyenGia).SingleAsync(p => p.MaPhanCong == dto.AssignmentId && p.MaBaiBao == articleId);
        var today = WorkflowTools.VietnamNow.Date;
        string message;
        if (dto.Action == "Remind")
        {
            string key = ReviewQueueCoordinator.ReminderKey(dto.AssignmentId, today);
            // The read access already checks both historical and current reminder keys.
            db.WorkflowRecords.Add(new() { ArticleId = articleId, UserId = actor, Kind = "ReviewReminder", State = "Queued", Payload = key });
            db.EmailOutboxes.Add(WorkflowTools.Mail("NhacHanPhanBien", assignment.ChuyenGia.Email,
                $"[HUIT Journal] Nhắc phản biện bài #{articleId}",
                $"{article.TieuDe}\nVòng {assignment.SoVong}. Hạn trả lời: {assignment.HanPhanHoi:dd/MM/yyyy}. Hạn đánh giá: {assignment.HanHoanThanh:dd/MM/yyyy}.\nMở {ReviewWebUrl()}/reviewer.html?assignmentId={assignment.MaPhanCong} để xử lý."));
            message = "Đã tạo yêu cầu nhắc hạn phản biện";
            db.ThongBaos.Add(ReviewNotificationFactory.Reminder(assignment, article));
        }
        else if (dto.Action is "ExtendResponse" or "ExtendReview")
        {
            if (!dto.CompletionDue.HasValue || dto.CompletionDue.Value.Date <= today || dto.CompletionDue.Value.Date > today.AddDays(365))
                throw new ArgumentException("Hạn nộp phải sau hôm nay và trong 365 ngày.");
            if (dto.Action == "ExtendResponse")
            {
                if (!dto.ResponseDue.HasValue || dto.ResponseDue.Value.Date <= today || dto.ResponseDue.Value.Date > today.AddDays(180)
                    || assignment.HanPhanHoi.HasValue && dto.ResponseDue.Value.Date <= assignment.HanPhanHoi.Value.Date
                    || assignment.HanHoanThanh.HasValue && dto.CompletionDue.Value.Date < assignment.HanHoanThanh.Value.Date)
                    throw new ArgumentException("Hạn trả lời phải muộn hơn hạn cũ, sau hôm nay và trong 180 ngày; không rút ngắn hạn nộp.");
                assignment.HanPhanHoi = dto.ResponseDue.Value.Date;
            }
            else if (assignment.HanHoanThanh.HasValue && dto.CompletionDue.Value.Date <= assignment.HanHoanThanh.Value.Date)
                throw new ArgumentException("Hạn nộp mới phải muộn hơn hạn cũ.");
            if (assignment.HanPhanHoi.HasValue && dto.CompletionDue.Value.Date < assignment.HanPhanHoi.Value.Date.AddDays(3))
                throw new ArgumentException("Hạn nộp phải sau hạn trả lời ít nhất 3 ngày.");
            assignment.HanHoanThanh = dto.CompletionDue.Value.Date;
            message = dto.Action == "ExtendResponse" ? "Gia hạn trả lời lời mời phản biện" : "Gia hạn nộp phiếu phản biện";
            db.EmailOutboxes.Add(WorkflowTools.Mail("GiaHanPhanBien", assignment.ChuyenGia.Email,
                $"[HUIT Journal] Gia hạn phản biện bài #{articleId}",
                $"{article.TieuDe}\nHạn trả lời: {assignment.HanPhanHoi:dd/MM/yyyy}. Hạn đánh giá: {assignment.HanHoanThanh:dd/MM/yyyy}.\nLý do: {reason}"));
            db.ThongBaos.Add(new()
            {
                MaNguoiDung = assignment.MaNguoiDung, VaiTroScope = "PhanBien", LoaiSuKien = "GiaHanPhanBien",
                MaBaiBao = articleId, MaPhanCong = assignment.MaPhanCong,
                TieuDe = $"{message}: bài #{articleId}",
                NoiDung = ReviewDeadlineNotice(assignment.SoVong,assignment.HanPhanHoi,assignment.HanHoanThanh,reason),
                LienKetDieuHuong = $"reviewer.html?assignmentId={assignment.MaPhanCong}", NgayTaoUtc = DateTime.UtcNow
            });
        }
        else
        {
            assignment.TrangThai = "Từ chối phản biện";
            message = "Kết thúc phân công quá hạn và mời chuyên gia dự phòng";
            db.WorkflowRecords.Add(new() { ArticleId = articleId, UserId = actor, Kind = "ReviewerReplacement", State = "Completed",
                Payload = JsonSerializer.Serialize(new { OldAssignment = assignment.MaPhanCong, Round = assignment.SoVong, Reason = reason, Mode = "NextReserve" }) });
            db.EmailOutboxes.Add(WorkflowTools.Mail("ThayPhanBien", assignment.ChuyenGia.Email,
                $"[HUIT Journal] Kết thúc phân công phản biện #{assignment.MaPhanCong}",
                $"Tòa soạn kết thúc phân công quá hạn. Bài: {article.TieuDe}.\nLý do: {reason}"));
            db.ThongBaos.Add(ReviewNotificationFactory.Replacement(assignment, article, reason));
        }
        var audit = new ReviewMonitoringEvent(Guid.NewGuid(), assignment.MaPhanCong, dto.Action, reason, DateTime.UtcNow);
        db.WorkflowRecords.Add(new() { Id = audit.Id, ArticleId = articleId, UserId = actor, Kind = "ReviewMonitoringAction", State = "Applied",
            Payload = JsonSerializer.Serialize(audit) });
        AddScreeningHistory(article, actor, article.TrangThai, ReviewTextPreview(message + $" (phân công #{assignment.MaPhanCong})" + (reason.Length > 0 ? ": " + reason : ""),500), null);
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        await db.SaveChangesAsync();
        if (dto.Action == "ReplaceWithReserve")
            await ReviewQueueCoordinator.Advance(db, article, assignment.SoVong, ReviewWebUrl(),
                config["Workflow:EditorialInbox"] ?? config["EmailVerification:SenderEmail"] ?? "journal@huit.edu.vn", env.ContentRootPath, config["EmailVerification:PublicApiBaseUrl"]);
        var document = await ReadReviewMonitoring(articleId, actor, dto.WorkRole);
        db.WorkflowRecords.Add(new() { Id = dto.RequestId, ArticleId = articleId, UserId = actor,
            Kind = "ReviewMonitoringCommand", State = "Applied", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = document }) });
        await db.SaveChangesAsync(); await tx.CommitAsync();
        return document;
    }

    private string ReviewWebUrl() => (config["EmailVerification:PublicWebBaseUrl"] ?? "http://localhost:8088").TrimEnd('/');
    private static string ReviewDeadlineNotice(int round,DateTime? response,DateTime? completion,string reason)
    {
        string value=$"Vòng {round}. Hạn trả lời: {response?.ToString("dd/MM/yyyy")??"Chưa ghi nhận"}. Hạn nộp phiếu: {completion:dd/MM/yyyy}.\nLý do: {reason}";
        return ReviewTextPreview(value,1000);
    }
    private static string ReviewTextPreview(string value,int maximum)
    {
        if(value.Length<=maximum)return value;
        int length=maximum-1;if(char.IsHighSurrogate(value[length-1]))length--;
        return value[..length]+"…";
    }
}
