using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string ProductionKind = "ProofProduction";
    internal static async Task<HashSet<int>> UnreleasedProductionFileIds(HuitJournal.Api.Data.QLTapChiKhoaHocContext db, int articleId)
    {
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == ProductionKind).ToListAsync();
        return rows.Select(r => JsonSerializer.Deserialize<ProofProductionVersion>(r.Payload)!).Where(v => v.ProofId == null).Select(v => v.FileId).ToHashSet();
    }
    internal static async Task<bool> ProductionFileHashValid(HuitJournal.Api.Data.QLTapChiKhoaHocContext db, string root, int articleId, int fileId)
    {
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == ProductionKind).ToListAsync();
        var version = rows.Select(r => JsonSerializer.Deserialize<ProofProductionVersion>(r.Payload)!).SingleOrDefault(v => v.FileId == fileId);
        if (version == null) return true;
        var file = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == fileId);
        return file != null && await RereviewAssignmentBinding.Hash(root, file.DuongDan) == version.Hash;
    }
    public Task<string?> ProofFileHash(int articleId, int fileId) => RereviewSourceHash(articleId, fileId);
    private static async Task<bool> ProductionApprovalBinding(HuitJournal.Api.Data.QLTapChiKhoaHocContext db, string root, int articleId, WorkflowRecord proof, bool ready, ProductionReadSet? readSet = null)
    {
        using var json = JsonDocument.Parse(proof.Payload);
        if (!json.RootElement.TryGetProperty("ProofProductionId", out var id)) return false;
        var latest = readSet != null ? readSet.Latest(articleId, ProductionKind) : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == ProductionKind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        if (latest?.Id != id.GetGuid()) return false;
        var v = JsonSerializer.Deserialize<ProofProductionVersion>(latest.Payload)!;
        if (v.ProofId != proof.Id || v.FileId != json.RootElement.GetProperty("FileId").GetInt32() || v.Hash != json.RootElement.GetProperty("FileHash").GetString()
            || ready && (v.CompletedAtUtc == null || latest.State != "Ready")) return false;
        var decision = (readSet != null ? readSet.Latest(articleId, "InitialReviewProposal", "RevisionProposal") : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && (r.Kind == "InitialReviewProposal" || r.Kind == "RevisionProposal"))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync());
        if (decision?.Id != v.Basis.DecisionId || decision.State != "Accepted" || Convert.ToBase64String(decision.RowVersion) != v.Basis.DecisionVersion) return false;
        var source = (readSet != null ? readSet.Source(articleId) : await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == articleId && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
            .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).FirstOrDefaultAsync());
        var submission = (readSet != null ? readSet.Latest(articleId, "AuthorRevision")?.Id : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorRevision")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).Select(r => (Guid?)r.Id).FirstOrDefaultAsync());
        return source?.MaThuMuc == v.Basis.SourceFileId && submission == v.Basis.SubmissionId
            && await (readSet != null ? readSet.Hash(articleId, source.MaThuMuc) : RereviewAssignmentBinding.Hash(root, source.DuongDan)) == v.Basis.SourceHash
            && (readSet != null ? readSet.Articles.TryGetValue(articleId, out var a) && a.TieuDe == v.Basis.Title
                && a.TrangThai is "Đã chấp nhận" or "Đang chế bản" or "Sẵn sàng xuất bản"
                : await db.BaiBaos.AnyAsync(a => a.MaBaiBao == articleId && a.TieuDe == v.Basis.Title
                    && (a.TrangThai == "Đã chấp nhận" || a.TrangThai == "Đang chế bản" || a.TrangThai == "Sẵn sàng xuất bản")))
            && !(readSet != null ? readSet.Held(articleId) : await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))))
            && !(readSet != null ? readSet.Active(articleId) : await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId && (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá")));
    }
    public static Task<bool> ProductionReady(HuitJournal.Api.Data.QLTapChiKhoaHocContext db, string root, int articleId)
        => ProductionReadyCore(db, root, articleId);
    private static async Task<bool> ProductionReadyCore(HuitJournal.Api.Data.QLTapChiKhoaHocContext db, string root, int articleId, ProductionReadSet? readSet = null)
    {
        if (!(readSet != null ? readSet.Rows(articleId, ProductionKind).Length > 0 : await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == ProductionKind))) return true;
        var proof = (readSet != null ? readSet.Latest(articleId, "Proof") : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "Proof")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync());
        return proof != null && await ProofApprovedCore(db, articleId, root, readSet) && await ProductionApprovalBinding(db, root, articleId, proof, true, readSet);
    }
    private async Task SealAcademicAcceptance(int articleId, Guid decisionId, int actor, int fileId, Guid? submission)
    {
        string hash = await RereviewSourceHash(articleId, fileId) ?? throw new ArgumentException("Không đọc được bản thảo được chấp nhận.");
        db.WorkflowRecords.Add(new() { ArticleId = articleId, UserId = actor, Kind = "AcademicAcceptanceSource", State = "Sealed",
            Payload = JsonSerializer.Serialize(new AcademicSourceSeal(decisionId, fileId, hash, submission, actor, DateTime.UtcNow)) });
    }
    private async Task<ProofProductionBasis?> ProductionBasis(int articleId, ProductionReadSet? readSet = null)
    {
        var row = (readSet != null ? readSet.Latest(articleId, "InitialReviewProposal", "RevisionProposal") : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && (r.Kind == "InitialReviewProposal" || r.Kind == "RevisionProposal"))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync());
        if (row?.State != "Accepted") return null;
        int fileId; string? expected; Guid? submission; string title; RevisionDecisionReceipt? decision;
        if (row.Kind == "InitialReviewProposal") {
            var p = JsonSerializer.Deserialize<InitialReviewProposal>(row.Payload)!; fileId = p.Evidence.SourceFileId;
            expected = p.Evidence.SourceHash; submission = null; title = p.Evidence.Title; decision = p.Decision;
        } else {
            var p = JsonSerializer.Deserialize<RevisionProposal>(row.Payload)!; fileId = p.Evidence.CleanFileId ?? 0;
            expected = null; submission = p.Evidence.SubmissionId; title = p.Evidence.Title; decision = p.Decision;
        }
        if (decision?.Draft.Decision != "Accept" || fileId <= 0) return null;
        var seals = readSet != null ? readSet.Rows(articleId, "AcademicAcceptanceSource").ToList() : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AcademicAcceptanceSource").ToListAsync();
        var seal = seals.Select(r => JsonSerializer.Deserialize<AcademicSourceSeal>(r.Payload)!).SingleOrDefault(s => s.DecisionId == row.Id);
        if (seal != null) { if (seal.FileId != fileId || seal.SubmissionId != submission || seal.ActorId != decision.ActorId) return null; expected = seal.Hash; }
        if (expected == null || await (readSet != null ? readSet.Hash(articleId, fileId) : RereviewSourceHash(articleId, fileId)) != expected) return null;
        var latest = (readSet != null ? readSet.Source(articleId)?.MaThuMuc ?? 0 : await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == articleId && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
            .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).Select(f => f.MaThuMuc).FirstOrDefaultAsync());
        var submitted = (readSet != null ? readSet.Latest(articleId, "AuthorRevision")?.Id : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorRevision")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).Select(r => (Guid?)r.Id).FirstOrDefaultAsync());
        if (latest != fileId || submitted != submission) return null;
        return new(row.Id, row.Kind, Convert.ToBase64String(row.RowVersion), decision.AtUtc, fileId, expected, submission, title);
    }
    private async Task<bool> ProductionPdfCurrent(int articleId, ProofProductionVersion v, ProductionReadSet? readSet = null)
    {
        var latest = readSet != null ? readSet.Pdf(articleId) : await LatestPdf(db, articleId);
        return latest?.MaThuMuc == v.FileId && latest.DuongDan != null && await (readSet != null ? readSet.Hash(articleId, v.FileId) : RereviewSourceHash(articleId, v.FileId)) == v.Hash;
    }
    private static ProofProductionReceipt ProductionReceipt(WorkflowRecord r, bool current)
    {
        using var json = JsonDocument.Parse(r.Payload); var j = json.RootElement;
        return new(r.Id, r.State, j.GetProperty("FileId").GetInt32(), r.CreatedUtc,
            j.TryGetProperty("Deadline", out var due) && due.ValueKind == JsonValueKind.String ? due.GetDateTime() : null,
            j.TryGetProperty("Instructions", out var ins) ? ins.GetString() ?? "" : "",
            j.TryGetProperty("ApprovedBy", out var by) ? by.GetInt32() : null,
            r.State is "Approved" or "ChangesRequested" ? r.UpdatedUtc : null,
            j.TryGetProperty("Note", out var note) ? note.GetString() ?? "" : "", current);
    }
    public Task<ProofProductionSnapshot> ReadProofProduction(int articleId, int actor, string role)
        => ReadProofProductionCore(articleId, actor, role);
    private async Task<ProofProductionSnapshot> ReadProofProductionCore(int articleId, int actor, string role, ProductionReadSet? readSet = null)
    {
        var article = readSet != null ? readSet.Articles[articleId] : await ScreeningActor(articleId, actor, role);
        if (readSet?.Conflict(articleId) == true) throw new UnauthorizedAccessException();
        var basis = await ProductionBasis(articleId, readSet);
        var versions = (readSet != null ? readSet.Rows(articleId, ProductionKind).ToList() : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == ProductionKind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync());
        var history = versions.Select(r => JsonSerializer.Deserialize<ProofProductionVersion>(r.Payload)!).ToArray(); var version = history.FirstOrDefault();
        var proofs = (readSet != null ? readSet.Rows(articleId, "Proof").ToList() : await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "Proof")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync());
        bool stateAllowed = article.TrangThai is "Đã chấp nhận" or "Đang chế bản" or "Sẵn sàng xuất bản";
        bool withdrawal = readSet != null ? readSet.Held(articleId) : await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        bool active = readSet != null ? readSet.Active(articleId) : await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId && (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá"));
        bool current = basis != null && basis.Title == article.TieuDe && stateAllowed && !withdrawal && !active
            && !SupplementalReviewBinding.BlocksDecision((readSet != null ? readSet.Supplemental(articleId) : await SupplementalReviewBinding.Latest(db, articleId)));
        bool pdfCurrent = version != null && version.Basis == basis && await ProductionPdfCurrent(articleId, version, readSet);
        var responses = proofs.Select(r => ProductionReceipt(r, current && pdfCurrent && r.Id == version?.ProofId && r.Id == proofs.FirstOrDefault()?.Id)).ToArray();
        var proof = responses.SingleOrDefault(r => r.Id == version?.ProofId);
        bool approved = proof?.Current == true && proof.State == "Approved" && proof.RespondedBy == article.MaNguoiDung
            && await ProofApprovedCore(db, articleId, env.ContentRootPath, readSet);
        string? block = !stateAllowed ? "Bài chưa được chấp nhận hoặc đã kết thúc chế bản."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra." : active ? "Còn nhiệm vụ phản biện đang hoạt động."
            : basis == null ? "Chưa xác minh được quyết định chấp nhận và file nguồn tại thời điểm duyệt."
            : !current ? "Bản thảo hoặc quyết định đã đổi; cần rà lại với Tổng biên tập."
            : version != null && !pdfCurrent ? "Bản PDF hoặc căn cứ đã đổi; cần đối chiếu và lưu phiên bản mới."
            : null;
        var files = new List<ProofProductionFile>();
        if (basis != null) { var f = readSet != null ? readSet.File(articleId, basis.SourceFileId)! : await db.ThuMucBaiBaos.AsNoTracking().SingleAsync(f => f.MaThuMuc == basis.SourceFileId); files.Add(new("source-" + f.MaThuMuc, f.TenThuMuc, "AcceptedSource", f.KichThuoc, basis.SourceHash)); }
        foreach (var v in history) files.Add(new("proof-" + v.Id.ToString("N"), v.FileName, "ProofPdf", v.Size, v.Hash));
        bool editor = role == "Editor";
        string stage = !current ? "Blocked" : version == null ? "Preparing" : !pdfCurrent ? "Stale" : article.TrangThai == "Sẵn sàng xuất bản" && approved ? "Ready"
            : approved ? "AuthorApproved" : proof?.State == "ChangesRequested" ? "ChangesRequested"
            : proof?.State == "Pending" ? proof.Deadline < WorkflowTools.VietnamNow ? "Overdue" : "AwaitingAuthor" : "PdfSaved";
        string revision = RevisionHash(new { articleId, article.TieuDe, article.TrangThai, role, basis, current, pdfCurrent, active, withdrawal,
            Versions = versions.Select(r => new { r.Id, r.State, Version = Convert.ToBase64String(r.RowVersion) }),
            Proofs = proofs.Select(r => new { r.Id, r.State, Version = Convert.ToBase64String(r.RowVersion) }) });
        return new(articleId, $"JST-{articleId:D4}", article.TieuDe, article.TrangThai, stage, revision, current, basis, version, proof, history, responses, files,
            new(true, editor && current, editor && current && pdfCurrent && version!.ProofId == null,
                editor && current && pdfCurrent && approved && article.TrangThai != "Sẵn sàng xuất bản", files.Count > 0, block));
    }
    private async Task<ProofProductionSnapshot?> ProductionReplay(Guid requestId, int articleId, int actor, string fingerprint)
    {
        var replay = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == requestId);
        if (replay == null) return null;
        using var json = JsonDocument.Parse(replay.Payload);
        if (replay.Kind != "ProofProductionCommand" || replay.ArticleId != articleId || replay.UserId != actor || json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
            throw new InvalidOperationException("Mã thao tác đã được dùng cho nội dung khác.");
        return json.RootElement.GetProperty("Document").Deserialize<ProofProductionSnapshot>()!;
    }
    private async Task<ProofProductionSnapshot> ProductionCommit(int articleId, int actor, Guid requestId, string fingerprint)
    {
        await db.SaveChangesAsync(); var after = await ReadProofProduction(articleId, actor, "Editor");
        db.WorkflowRecords.Add(new() { Id = requestId, ArticleId = articleId, UserId = actor, Kind = "ProofProductionCommand", State = "Succeeded",
            Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) }); await db.SaveChangesAsync(); return after;
    }
    public async Task<ProofProductionSnapshot> UploadProofProduction(int articleId, int actor, ProofProductionUploadCommand command)
    {
        Validate(command); if (command.WorkRole != "Editor") throw new UnauthorizedAccessException();
        await ScreeningActor(articleId, actor, "Editor");
        if (command.RequestId == Guid.Empty || command.Pdf == null || !command.SourceCompared || !command.FormattingOnly || command.InternalNote.Trim().Length < 10
            || Path.GetExtension(command.Pdf.FileName).ToLowerInvariant() != ".pdf") throw new ArgumentException("Chọn PDF, đối chiếu bản được chấp nhận và xác nhận chỉ sửa hình thức; ghi chú từ 10 đến 2000 ký tự.");
        await WorkflowFileStorage.ValidateAsync(command.Pdf);
        string hash;
        await using (var stream = command.Pdf.OpenReadStream()) hash = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(stream));
        string fingerprint = RevisionHash(new { articleId, actor, command.ExpectedRevision, command.DecisionId, command.SourceFileId, command.SourceCompared, command.FormattingOnly, command.InternalNote, hash });
        await using var tx = await db.Database.BeginTransactionAsync(); await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var replay = await ProductionReplay(command.RequestId, articleId, actor, fingerprint); if (replay != null) return replay;
        var before = await ReadProofProduction(articleId, actor, "Editor");
        if (before.Revision != command.ExpectedRevision || before.Basis?.DecisionId != command.DecisionId || before.Basis.SourceFileId != command.SourceFileId) throw new DbUpdateConcurrencyException();
        if (!before.Access.CanUpload) throw new InvalidOperationException(before.Access.BlockReason);
        var row = new WorkflowRecord { ArticleId = articleId, UserId = actor, Kind = ProductionKind, State = "PdfSaved" };
        var file = await WorkflowFileStorage.SaveAsync(env.ContentRootPath, row, actor, "ProductionPdf", command.Pdf);
        try {
            if (await RereviewAssignmentBinding.Hash(env.ContentRootPath, file.Path) != hash) throw new ArgumentException("File đã thay đổi trong khi tải.");
            var author = (await db.NguoiDungs.FindAsync(actor))!; int number = before.History.Count + 1;
            file.Name = $"BanInThu_{articleId}_v{number}.pdf";
            var pdf = new ThuMucBaiBao { MaBaiBao = articleId, TenThuMuc = file.Name, DuongDan = file.Path, LoaiThuMuc = "PDF thành phẩm", KichThuoc = file.Size,
                SoVong = await db.PhanCongPhanBiens.Where(p => p.MaBaiBao == articleId).Select(p => (int?)p.SoVong).MaxAsync() ?? 1, NgayTaiLen = WorkflowTools.VietnamNow };
            db.WorkflowRecords.Add(row); db.WorkflowFiles.Add(file); db.ThuMucBaiBaos.Add(pdf); await db.SaveChangesAsync();
            row.Payload = JsonSerializer.Serialize(new ProofProductionVersion(row.Id, number, before.Basis!, pdf.MaThuMuc, file.Name, file.Size, hash, actor, author.HoTen, DateTime.UtcNow, command.InternalNote.Trim(), null, null));
            var pending = await db.WorkflowRecords.Where(r => r.ArticleId == articleId && r.Kind == "Proof" && r.State == "Pending").ToListAsync();
            foreach (var p in pending) { p.State = "Superseded"; p.UpdatedUtc = DateTime.UtcNow; }
            var article = (await db.BaiBaos.FindAsync(articleId))!; string old = article.TrangThai; article.TrangThai = "Đang chế bản"; article.NgayCapNhat = WorkflowTools.VietnamNow;
            if (old != article.TrangThai)
            {
                var recipient = (await db.NguoiDungs.FindAsync(article.MaNguoiDung))!;
                db.EmailOutboxes.Add(AuthorWorkflowNotifications.Status(recipient.Email, recipient.HoTen, article,
                    "Bài báo đang được chế bản. Tòa soạn sẽ gửi bản in thử để tác giả kiểm tra trước khi hoàn tất.", settings.Value.PublicWebBaseUrl));
            }
            db.LichSuTrangThais.Add(new() { MaBaiBao = articleId, MaNguoiThucHien = actor, TrangThaiCu = old, TrangThaiMoi = article.TrangThai,
                NgayChuyen = article.NgayCapNhat, GhiChu = $"Lưu bản in thử số {number}. Chưa gửi tác giả." });
            var after = await ProductionCommit(articleId, actor, command.RequestId, fingerprint); await tx.CommitAsync(); return after;
        } catch { WorkflowFileStorage.Delete(env.ContentRootPath, file); throw; }
    }
    public async Task<ProofProductionSnapshot> WriteProofProduction(int articleId, int actor, ProofProductionCommand command)
    {
        Validate(command); if (command.WorkRole != "Editor") throw new UnauthorizedAccessException(); await ScreeningActor(articleId, actor, "Editor");
        if (command.RequestId == Guid.Empty || command.Action is not ("Send" or "Complete")) throw new ArgumentException("Thao tác không hợp lệ.");
        string fingerprint = RevisionHash(new { articleId, actor, command });
        await using var tx = await db.Database.BeginTransactionAsync(); await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var replay = await ProductionReplay(command.RequestId, articleId, actor, fingerprint); if (replay != null) return replay;
        var before = await ReadProofProduction(articleId, actor, "Editor");
        if (before.Revision != command.ExpectedRevision || before.Version?.Id != command.VersionId) throw new DbUpdateConcurrencyException();
        if (!(command.Action == "Send" ? before.Access.CanSend : before.Access.CanComplete)) throw new InvalidOperationException(before.Access.BlockReason ?? "Chưa đủ căn cứ để xử lý bản in thử.");
        var article = (await db.BaiBaos.Include(a => a.TacGia).SingleAsync(a => a.MaBaiBao == articleId));
        var row = await db.WorkflowRecords.SingleAsync(r => r.Id == command.VersionId); var version = before.Version!; string oldStatus = article.TrangThai;
        if (command.Action == "Send") {
            if (command.Deadline == null || command.Deadline < WorkflowTools.VietnamNow.AddHours(2) || command.Deadline > WorkflowTools.VietnamNow.AddDays(30) || command.Instructions.Trim().Length < 10)
                throw new ArgumentException("Nhập hướng dẫn 10–2000 ký tự và hạn phản hồi từ 2 giờ đến 30 ngày.");
            var proof = new WorkflowRecord { ArticleId = articleId, UserId = article.MaNguoiDung, Kind = "Proof", State = "Pending",
                Payload = JsonSerializer.Serialize(new { FileId = version.FileId, FileHash = version.Hash, ProofProductionId = version.Id, EditorId = actor,
                    Deadline = DateTime.SpecifyKind(command.Deadline.Value, DateTimeKind.Unspecified), Instructions = command.Instructions.Trim(), Note = "" }) };
            db.WorkflowRecords.Add(proof); version = version with { ProofId = proof.Id }; row.State = "Sent";
            string link = settings.Value.PublicWebBaseUrl.TrimEnd('/') + "/article-workflow.html?id=" + articleId;
            db.EmailOutboxes.Add(WorkflowTools.Mail("DuyetBanBong", article.TacGia.Email, "[HUIT Journal] Duyệt bản in thử " + before.ArticleCode,
                $"Bản in thử số {version.Number}. Hạn: {command.Deadline:dd/MM/yyyy HH:mm} (giờ Việt Nam).\n{command.Instructions.Trim()}\n{link}"));
            NotifyAuthor(article, "DuyetBanBong", "Bản in thử đang chờ xác nhận", "Tòa soạn đã gửi bản in thử. Mở hồ sơ để đọc PDF và phản hồi.", "article-workflow.html?id=" + articleId);
        } else {
            if (command.Deadline != null || !string.IsNullOrWhiteSpace(command.Instructions)) throw new ArgumentException("Hoàn tất không gửi lại nội dung hướng dẫn.");
            version = version with { CompletedAtUtc = DateTime.UtcNow }; row.State = "Ready"; article.TrangThai = "Sẵn sàng xuất bản";
            db.EmailOutboxes.Add(AuthorWorkflowNotifications.Status(article.TacGia.Email, article.TacGia.HoTen, article,
                "Tòa soạn đã hoàn tất chế bản theo bản in thử được xác nhận. Bài báo sẵn sàng xếp số; đây chưa phải thông báo đã phát hành.", settings.Value.PublicWebBaseUrl));
        }
        row.Payload = JsonSerializer.Serialize(version); row.UpdatedUtc = DateTime.UtcNow; article.NgayCapNhat = WorkflowTools.VietnamNow;
        db.LichSuTrangThais.Add(new() { MaBaiBao = articleId, MaNguoiThucHien = actor, TrangThaiCu = oldStatus, TrangThaiMoi = article.TrangThai,
            NgayChuyen = article.NgayCapNhat, GhiChu = command.Action == "Send" ? $"Tạo yêu cầu duyệt bản in thử số {version.Number}; email chờ gửi." : $"Hoàn tất chế bản số {version.Number} theo phản hồi tác giả. Chưa phát hành." });
        var after = await ProductionCommit(articleId, actor, command.RequestId, fingerprint); await tx.CommitAsync(); return after;
    }
    public async Task<(string Path, string Name)> DownloadProofProductionFile(int articleId, int actor, string role, string key)
    {
        var s = await ReadProofProduction(articleId, actor, role); var item = s.Files.SingleOrDefault(f => f.Key == key);
        if (!s.Access.CanDownloadFile || item == null) throw new UnauthorizedAccessException();
        int fileId = key.StartsWith("source-") && int.TryParse(key[7..], out int source) ? source
            : s.History.SingleOrDefault(v => "proof-" + v.Id.ToString("N") == key)?.FileId ?? 0;
        var file = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == fileId);
        if (file == null || await RereviewSourceHash(articleId, fileId) != item.Hash) throw new KeyNotFoundException();
        return (UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.DuongDan) ?? throw new KeyNotFoundException(), item.Name);
    }
}
