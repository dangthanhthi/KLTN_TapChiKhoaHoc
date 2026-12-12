using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string DossierKind = "ScreeningDossier";
    private async Task<BaiBao> ScreeningActor(int articleId, int actor, string role)
    {
        string required = role == "Editor" ? "Ban biên tập" : role == "EIC" ? "Tổng biên tập" : "";
        var user = await db.NguoiDungs.FindAsync(actor) ?? throw new UnauthorizedAccessException();
        if (!user.TrangThai || required == "" || !await db.NguoiDungVaiTros.AnyAsync(r => r.MaNguoiDung == actor && r.VaiTro.TenVaiTro == required))
            throw new UnauthorizedAccessException();
        var article = await db.BaiBaos.FindAsync(articleId) ?? throw new KeyNotFoundException();
        if (article.MaNguoiDung == actor || await db.DongTacGias.AnyAsync(d => d.MaBaiBao == articleId && (d.MaNguoiDung == actor || d.Email == user.Email)))
            throw new UnauthorizedAccessException();
        return article;
    }

    private Task<ThuMucBaiBao?> ScreeningSource(int articleId) => db.ThuMucBaiBaos
        .Where(f => f.MaBaiBao == articleId && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
        .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).FirstOrDefaultAsync();

    private static ScreeningFlowDraft FlowDraft(WorkflowRecord? record, int source) => record == null
        ? new() { SourceFileId = source } : JsonSerializer.Deserialize<ScreeningFlowDraft>(record.Payload)!;

    private static ScreeningFlowDocument FlowDocument(BaiBao article, WorkflowRecord? record, int source, string role)
    {
        var draft = FlowDraft(record, source);
        string state = record?.State ?? "Editing";
        if (state == "Editing" && draft.SourceFileId != source)
            draft = new ScreeningFlowDraft { SourceFileId = source, SubmissionVersion = draft.SubmissionVersion + 1, EditorId = draft.EditorId };
        bool active = article.TrangThai is "Chờ sơ duyệt" or "Đang sơ duyệt";
        bool edit = role == "Editor" && active && state == "Editing" && draft.SourceFileId == source;
        bool decide = role == "EIC" && active && draft.SourceFileId == source && state is "PendingEic" or "HeldForVerification";
        return new(article.MaBaiBao, state, record == null ? "new" : Convert.ToBase64String(record.RowVersion), source,
            draft, new(true, edit, edit && source > 0, edit, decide));
    }

    public async Task<ScreeningFlowDocument> ReadScreeningDossier(int articleId, int actor, string role)
    {
        var article = await ScreeningActor(articleId, actor, role);
        var record = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
        var doc=FlowDocument(article, record, (await ScreeningSource(articleId))?.MaThuMuc ?? 0, role);
        if(await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==articleId&&(((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="Withdrawal"&&r.State=="Pending"))||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="ConcernHold"&&r.State=="Active")))))doc=doc with{Permissions=new(true,false,false,false,false)};
        return doc;
    }

    public async Task<object> ScreeningQueue(int actor)
    {
        if (!await db.NguoiDungVaiTros.AnyAsync(r => r.MaNguoiDung == actor && r.VaiTro.TenVaiTro == "Tổng biên tập"))
            throw new UnauthorizedAccessException();
        string? email = await db.NguoiDungs.Where(u => u.MaNguoiDung == actor && u.TrangThai).Select(u => u.Email).SingleOrDefaultAsync();
        if (email == null) throw new UnauthorizedAccessException();
        return await (from flow in db.WorkflowRecords.AsNoTracking()
                      join article in db.BaiBaos.AsNoTracking() on flow.ArticleId equals article.MaBaiBao
                      where flow.Kind == DossierKind && (flow.State == "PendingEic" || flow.State == "HeldForVerification")
                      && (article.TrangThai == "Chờ sơ duyệt" || article.TrangThai == "Đang sơ duyệt")
                      && article.MaNguoiDung != actor && !article.DongTacGias.Any(d => d.MaNguoiDung == actor || d.Email == email)
                      orderby flow.UpdatedUtc, article.MaBaiBao
                      select new { article.MaBaiBao, article.TieuDe, flow.State, flow.UpdatedUtc }).ToListAsync();
    }

    public async Task<ScreeningFlowDocument> WriteScreeningDossier(int articleId, int actor, ScreeningFlowCommand dto)
    {
        Validate(dto);
        if (dto.RequestId == Guid.Empty) throw new ArgumentException("Thiếu mã thao tác.");
        if (dto.Report != null) await WorkflowFileStorage.ValidateAsync(dto.Report);
        if (dto.Evidence != null) await WorkflowFileStorage.ValidateAsync(dto.Evidence);
        // Hash file bytes as well as fields so request replay cannot replace evidence silently.
        async Task<string?> FileHash(IFormFile? file)
        { if (file == null) return null; await using var stream = file.OpenReadStream(); return Convert.ToHexString(await SHA256.HashDataAsync(stream)); }
        string fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            articleId, actor, dto.WorkRole, dto.Action, dto.ExpectedRevision, dto.SourceFileId, dto.MetadataReviewed,
            dto.OriginalFileReviewed, dto.AttachmentsReviewed, dto.SimilarityPercent, dto.CheckerName, dto.Reason,
            dto.Recommendation, dto.SupplementDueDate, dto.Decision, Report = await FileHash(dto.Report), Evidence = await FileHash(dto.Evidence) }))));
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, dto.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == dto.RequestId);
        if (receipt != null)
        {
            var previous = JsonDocument.Parse(receipt.Payload).RootElement;
            if (receipt.Kind != "ScreeningCommand" || receipt.ArticleId != articleId || receipt.UserId != actor
                || previous.GetProperty("Fingerprint").GetString() != fingerprint)
                throw new InvalidOperationException("Mã thao tác đã được sử dụng cho nội dung khác.");
            return previous.GetProperty("Document").Deserialize<ScreeningFlowDocument>()!;
        }
        if(await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==articleId&&(((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="Withdrawal"&&r.State=="Pending"))||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="ConcernHold"&&r.State=="Active")))))throw new InvalidOperationException("Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra; chưa sơ duyệt.");
        var record = await db.WorkflowRecords.SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
        int source = (await ScreeningSource(articleId))?.MaThuMuc ?? 0;
        var before = FlowDocument(article, record, source, dto.WorkRole);
        if (dto.ExpectedRevision != before.Revision || dto.SourceFileId != source || before.Draft.SourceFileId != source)
            throw new DbUpdateConcurrencyException();
        if (dto.Action == "Decide" ? !before.Permissions.CanDecide : !before.Permissions.CanEdit)
            throw new InvalidOperationException("Hồ sơ không còn ở bước được phép thao tác.");
        if (dto.Action is not ("Save" or "SaveSimilarity" or "Submit" or "Decide")) throw new ArgumentException("Thao tác không hợp lệ.");
        if (dto.Action == "Decide" && (dto.Report != null || dto.Evidence != null))
            throw new ArgumentException("Quyết định Tổng biên tập dựa trên bằng chứng đã trình; trả Biên tập viên để thay hồ sơ.");
        if (dto.Action == "SaveSimilarity" && source <= 0) throw new ArgumentException("Chưa có bản thảo để gắn báo cáo tương đồng.");
        var draft = before.Draft;
        if (dto.Action != "Decide")
        {
            if (dto.Recommendation is not ("TransferToReview" or "RecommendRejection" or "RequestSupplement" or "HoldForVerification"))
                throw new ArgumentException("Hướng xử lý không hợp lệ.");
            draft.MetadataReviewed = dto.MetadataReviewed; draft.OriginalFileReviewed = dto.OriginalFileReviewed;
            draft.AttachmentsReviewed = dto.AttachmentsReviewed; draft.Reason = (dto.Reason ?? "").Trim();
            draft.Recommendation = dto.Recommendation; draft.SupplementDueDate = dto.SupplementDueDate?.Date;
            draft.EditorId = actor;
            if (dto.Report == null && dto.SimilarityPercent != draft.SimilarityPercent)
                throw new ArgumentException("Cần tải báo cáo tương ứng khi thay đổi tỷ lệ tương đồng.");
            if (dto.Report != null && !dto.SimilarityPercent.HasValue) throw new ArgumentException("Chưa nhập tỷ lệ tương đồng.");
            if (dto.Action == "SaveSimilarity" && dto.Report == null && draft.ReportFileId == null)
                throw new ArgumentException("Chưa có báo cáo tương đồng.");
        }
        record ??= new WorkflowRecord { ArticleId = articleId, UserId = actor, Kind = DossierKind, State = "Editing" };
        if (db.Entry(record).State == EntityState.Detached) db.WorkflowRecords.Add(record);
        var newFiles = new List<WorkflowFile>();
        try
        {
            if (dto.Report != null)
            {
                var file = await WorkflowFileStorage.SaveAsync(env.ContentRootPath, record, actor, "SimilarityReport", dto.Report);
                newFiles.Add(file); draft.ReportFileId = file.Id; draft.SimilarityPercent = dto.SimilarityPercent;
                draft.CheckerName = dto.CheckerName?.Trim() ?? "";
            }
            if (dto.Evidence != null)
            {
                var file = await WorkflowFileStorage.SaveAsync(env.ContentRootPath, record, actor, "ScreeningEvidence", dto.Evidence);
                newFiles.Add(file); draft.EvidenceFileId = file.Id;
            }
            if (dto.Action == "SaveSimilarity")
                AddScreeningHistory(article, actor, article.TrangThai, "Đã lưu báo cáo tương đồng theo bản thảo hiện tại", null);
            if (dto.Action == "Submit")
            {
                RequireReason(draft.Reason);
                if (draft.Recommendation == "TransferToReview")
                { EnsureReviewReady(draft, source); await RequireStoredFile(draft.ReportFileId, "SimilarityReport", articleId, newFiles); }
                if (draft.Recommendation == "HoldForVerification" && draft.EvidenceFileId == null)
                    throw new ArgumentException("Cần đính kèm bằng chứng để trình xác minh.");
                if (draft.Recommendation == "HoldForVerification") await RequireStoredFile(draft.EvidenceFileId, "ScreeningEvidence", articleId, newFiles);
                if (draft.Recommendation == "RequestSupplement")
                {
                    if (draft.Reason.Length > 1900) throw new ArgumentException("Hướng dẫn gửi tác giả tối đa 1900 ký tự; đính kèm nội dung chi tiết nếu cần.");
                    if (draft.SupplementDueDate == null || draft.SupplementDueDate <= WorkflowTools.VietnamNow.Date
                        || draft.SupplementDueDate > WorkflowTools.VietnamNow.Date.AddDays(180)) throw new ArgumentException("Hạn bổ sung phải sau hôm nay, không quá 180 ngày.");
                    record.State = "PendingAuthor";
                    string old = article.TrangThai; article.TrangThai = "Chờ sửa hình thức";
                    string notice = $"{draft.Reason}\nHạn bổ sung: {draft.SupplementDueDate:dd/MM/yyyy}";
                    AddScreeningHistory(article, actor, old, "Yêu cầu tác giả bổ sung hồ sơ", notice);
                    NotifyAuthor(article, "YeuCauChinhSua", "Yêu cầu bổ sung bài #" + articleId,
                        $"Tòa soạn yêu cầu bổ sung trước {draft.SupplementDueDate:dd/MM/yyyy}. Mở hồ sơ để xem hướng dẫn.", $"author.html?articleId={articleId}");
                    var author = await db.NguoiDungs.FindAsync(article.MaNguoiDung);
                    db.EmailOutboxes.Add(WorkflowTools.Mail("YeuCauBoSung", author!.Email, "[HUIT Journal] Bổ sung bài #" + articleId, notice));
                }
                else
                {
                    record.State = draft.Recommendation == "HoldForVerification" ? "HeldForVerification" : "PendingEic";
                    AddScreeningHistory(article, actor, article.TrangThai, "Biên tập viên trình hồ sơ sơ duyệt tới Tổng biên tập", null);
                    var recipients = await db.NguoiDungVaiTros.Where(r => r.VaiTro.TenVaiTro == "Tổng biên tập")
                        .Select(r => r.MaNguoiDung).Distinct().ToListAsync();
                    foreach (int recipient in recipients.Where(id => id != article.MaNguoiDung))
                    {
                        var receiver = await db.NguoiDungs.FindAsync(recipient);
                        if (receiver?.TrangThai != true || await db.DongTacGias.AnyAsync(d => d.MaBaiBao == articleId
                            && (d.MaNguoiDung == recipient || d.Email == receiver.Email))) continue;
                        db.ThongBaos.Add(new() { MaNguoiDung = recipient, MaBaiBao = articleId, VaiTroScope = "Chung",
                            LoaiSuKien = "TrinhSoDuyet", TieuDe = "Hồ sơ sơ duyệt chờ Tổng biên tập", NoiDung = article.TieuDe,
                            LienKetDieuHuong = "screening:" + articleId, NgayTaoUtc = DateTime.UtcNow });
                    }
                }
            }
            if (dto.Action == "Decide")
            {
                RequireReason((dto.Reason ?? "").Trim());
                string previousStatus = article.TrangThai;
                draft.Decision = dto.Decision; draft.DecisionReason = (dto.Reason ?? "").Trim();
                switch (dto.Decision)
                {
                    case "ApproveReview":
                        if (record.State != "PendingEic" || draft.Recommendation != "TransferToReview")
                            throw new ArgumentException("Chỉ duyệt chuyển phản biện cho hồ sơ được đề xuất chuyển phản biện.");
                        EnsureReviewReady(draft, source); await RequireStoredFile(draft.ReportFileId, "SimilarityReport", articleId, newFiles);
                        record.State = "ApprovedForReview"; article.TrangThai = "Đang phản biện";
                        db.WorkflowRecords.Add(new() { ArticleId = articleId, UserId = actor, Kind = "Screening", State = "Approved",
                            Payload = JsonSerializer.Serialize(new { draft.SimilarityPercent, FileId = source, EditorId = actor, draft.ReportFileId }) });
                        var reviewAuthor = await db.NguoiDungs.FindAsync(article.MaNguoiDung);
                        db.EmailOutboxes.Add(AuthorWorkflowNotifications.Status(reviewAuthor!.Email, reviewAuthor.HoTen, article,
                            "Bản thảo đã qua sơ duyệt và được chuyển sang bước tổ chức phản biện. Kết quả phản biện sẽ được thông báo sau khi tòa soạn xem xét.", settings.Value.PublicWebBaseUrl));
                        break;
                    case "ReturnToEditor": record.State = "Editing"; break;
                    case "Reject": record.State = "Rejected"; article.TrangThai = "Từ chối";
                        NotifyAuthor(article, "QuyetDinh", "Quyết định sơ duyệt bài #" + articleId,
                            "Mở hồ sơ để xem quyết định và lý do của Tổng biên tập.", $"author.html?articleId={articleId}");
                        var author = await db.NguoiDungs.FindAsync(article.MaNguoiDung);
                        db.EmailOutboxes.Add(WorkflowTools.Mail("TuChoiSoDuyet", author!.Email, "[HUIT Journal] Quyết định bài #" + articleId, draft.DecisionReason)); break;
                    case "ContinueVerification": record.State = "HeldForVerification"; break;
                    default: throw new ArgumentException("Quyết định không hợp lệ.");
                }
                if (dto.Decision == "Reject" && draft.DecisionReason.Length > 2000) throw new ArgumentException("Nội dung quyết định gửi tác giả tối đa 2000 ký tự.");
                AddScreeningHistory(article, actor, previousStatus, "Tổng biên tập: " + dto.Decision, dto.Decision == "Reject" ? draft.DecisionReason : null);
                if (draft.EditorId.HasValue) db.ThongBaos.Add(new() { MaNguoiDung = draft.EditorId.Value, MaBaiBao = articleId,
                    VaiTroScope = "BienTap", LoaiSuKien = "KetQuaSoDuyet",
                    TieuDe = dto.Decision == "ReturnToEditor" ? "Tổng biên tập yêu cầu kiểm tra lại hồ sơ sơ duyệt" : "Tổng biên tập đã xử lý hồ sơ sơ duyệt",
                    NoiDung = ReviewNotificationFactory.Summary("Bài #" + articleId + ": " + (dto.Decision switch {
                        "ReturnToEditor" => "Yêu cầu kiểm tra lại", "ApproveReview" => "Đã duyệt chuyển phản biện",
                        "Reject" => "Đã từ chối", "ContinueVerification" => "Tiếp tục xác minh", _ => "Đã xử lý" })
                        + ". " + draft.DecisionReason),
                    LienKetDieuHuong = "screening:" + articleId, NgayTaoUtc = DateTime.UtcNow });
            }
            record.Payload = JsonSerializer.Serialize(draft); record.UpdatedUtc = DateTime.UtcNow;
            article.NgayCapNhat = WorkflowTools.VietnamNow;
            db.WorkflowFiles.AddRange(newFiles);
            await db.SaveChangesAsync();
            var document = FlowDocument(article, record, source, dto.WorkRole);
            db.WorkflowRecords.Add(new() { Id = dto.RequestId, ArticleId = articleId, UserId = actor, Kind = "ScreeningCommand", State = "Applied",
                Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = document }) });
            await db.SaveChangesAsync(); await tx.CommitAsync(); return document;
        }
        catch { foreach (var file in newFiles) WorkflowFileStorage.Delete(env.ContentRootPath, file); throw; }
    }

    private static void RequireReason(string reason)
    { if (reason.Length is < 10 or > 4000) throw new ArgumentException("Nhập lý do/hướng dẫn từ 10 đến 4000 ký tự."); }

    private async Task RequireStoredFile(Guid? id, string kind, int articleId, List<WorkflowFile> fresh)
    {
        var file = fresh.SingleOrDefault(f => f.Id == id)
            ?? await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f => f.Id == id && f.ArticleId == articleId && f.Kind == kind);
        if (file == null || file.Kind != kind || file.ArticleId != articleId
            || HuitJournal.Api.Infrastructure.UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.Path) == null)
            throw new ArgumentException("File bằng chứng không còn khả dụng. Vui lòng lưu lại báo cáo/bằng chứng trước khi trình.");
    }

    private static void EnsureReviewReady(ScreeningFlowDraft draft, int source)
    {
        if (!draft.MetadataReviewed || !draft.OriginalFileReviewed || !draft.AttachmentsReviewed || source <= 0
            || draft.SourceFileId != source || draft.ReportFileId == null || draft.SimilarityPercent == null || draft.SimilarityPercent < 0 || draft.SimilarityPercent >= 20)
            throw new ArgumentException("Hồ sơ chuyển phản biện cần kiểm tra đủ và báo cáo đúng bản thảo với tỷ lệ dưới 20%.");
    }

    private void AddScreeningHistory(BaiBao article, int actor, string old, string note, string? notice) =>
        db.LichSuTrangThais.Add(new() { MaBaiBao = article.MaBaiBao, MaNguoiThucHien = actor, TrangThaiCu = old,
            TrangThaiMoi = article.TrangThai, NgayChuyen = WorkflowTools.VietnamNow, GhiChu = note, ThongBaoChoTacGia = notice });

    public static async Task ResetScreeningAfterSupplement(QLTapChiKhoaHocContext context, int articleId, int source, int author)
    {
        var record = await context.WorkflowRecords.SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
        if (record?.State != "PendingAuthor") return;
        var old = FlowDraft(record, source);
        record.State = "Editing"; record.UpdatedUtc = DateTime.UtcNow;
        record.Payload = JsonSerializer.Serialize(new ScreeningFlowDraft { SourceFileId = source, SubmissionVersion = old.SubmissionVersion + 1, EditorId = old.EditorId });
        context.WorkflowRecords.Add(new() { ArticleId = articleId, UserId = author, Kind = "ScreeningSupplement", State = "Submitted",
            Payload = JsonSerializer.Serialize(new { OldSourceFileId = old.SourceFileId, SourceFileId = source, SubmissionVersion = old.SubmissionVersion + 1 }) });
        if (old.EditorId.HasValue) context.ThongBaos.Add(new() { MaNguoiDung = old.EditorId.Value, MaBaiBao = articleId,
            VaiTroScope = "Chung", LoaiSuKien = "DaBoSungHoSo", TieuDe = "Tác giả đã bổ sung hồ sơ", NoiDung = "Kiểm tra lại bản mới của bài #" + articleId,
            LienKetDieuHuong = "screening:" + articleId, NgayTaoUtc = DateTime.UtcNow });
        await context.SaveChangesAsync();
    }
}
