using System.Security.Cryptography;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string RereviewPackageKind = "RereviewPackage";
    private const string RereviewManuscriptKind = "RereviewManuscript";
    private const string RereviewResponseKind = "RereviewResponse";
    private async Task<string?> RereviewSourceHash(int articleId, int? fileId)
    {
        var file = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == fileId);
        string? path = file == null ? null : UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.DuongDan);
        if (path == null) return null;
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream));
    }
    private async Task<bool> RereviewStoredFileValid(Guid id, Guid record, string kind, string hash)
    {
        var file = await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f => f.Id == id && f.RecordId == record && f.Kind == kind);
        string? path = file == null ? null : UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.Path);
        if (path == null) return false;
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream)) == hash;
    }

    public async Task<RereviewPackageSnapshot> ReadRereviewPackage(int articleId, int actor, string role)
    {
        var intake = await ReadRevisionIntake(articleId, actor, role);
        var submissionRecord = intake.SubmissionId == null ? null : await db.WorkflowRecords.AsNoTracking().SingleAsync(r => r.Id == intake.SubmissionId);
        var submission = submissionRecord == null ? null : JsonSerializer.Deserialize<RevisionSubmission>(submissionRecord.Payload);
        var decisions = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && (r.Kind == RevisionProposalKind || r.Kind == InitialReviewProposalKind))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var proposals = decisions.Select(ReadAcademicProposal).ToArray();
        var currentProposal = proposals.FirstOrDefault();
        // A fresh author submission follows its explicitly pinned request-to-revise decision;
        // a direct rereview decision applies only to the exact submission it approved.
        var decision = proposals.FirstOrDefault(p => p.Evidence.SubmissionId == intake.SubmissionId && p.State == "RereviewRequired"
            && p.Decision?.Draft.Decision == "RequireRereview")
            ?? proposals.FirstOrDefault(p => p.Id == submission?.DecisionId && p.State == "RevisionRequested"
                && p.Decision?.Draft.Decision == "RequestRevision" && p.Decision.Draft.RereviewRequired == true);
        var check = CurrentRevisionCheck(intake);
        int target = decision?.Decision?.TargetReviewRound ?? 0;
        bool sourceMatches = decision != null && decision.Evidence.SourceReviewRound == intake.SourceReviewRound
            && RevisionHash(decision.Evidence.SourceReviews) == RevisionHash(intake.SourceReviews)
            && (decision.State != "RereviewRequired" || decision.BasisHash == RevisionBasis(intake));
        string? cleanHash = await RereviewSourceHash(articleId, intake.CleanFileId);
        string? responseHash = await RereviewSourceHash(articleId, intake.ResponseFileId);
        bool withdrawal = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        bool assigned = target > 0 && await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId && p.SoVong >= target);
        bool sourcePending = await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId && p.SoVong == intake.SourceReviewRound
            && (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá"));
        string basis = RevisionHash(new { intake.ArticleId, intake.Title, intake.ArticleStatus, intake.SubmissionId, intake.SourceReviewRound,
            intake.RevisionNumber, intake.CleanFileId, intake.ResponseFileId, check, intake.SourceReviews, Decision = decision,
            cleanHash, responseHash, withdrawal, assigned, sourcePending });
        var packageRows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == RereviewPackageKind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var packages = packageRows.Select(r => JsonSerializer.Deserialize<RereviewPackageReceipt>(r.Payload)!).ToArray();
        var package = packages.FirstOrDefault(p => p.DecisionId == decision?.Id && p.SubmissionId == intake.SubmissionId);
        bool packageCurrent = package != null && package.BasisHash == basis
            && await RereviewStoredFileValid(package.ManuscriptFileId, package.Id, RereviewManuscriptKind, package.ManuscriptHash)
            && await RereviewStoredFileValid(package.AnonymousResponseFileId, package.Id, RereviewResponseKind, package.ResponseHash);
        string? block = decision == null ? "Chưa có quyết định Tổng biên tập yêu cầu tái phản biện cho lần nộp này."
            : currentProposal?.Id != decision.Id ? "Đã có tờ trình mới hơn. Cần xử lý quyết định hiện hành trước."
            : !sourceMatches || target != intake.SourceReviewRound + 1 ? "Quyết định và bằng chứng vòng nguồn không còn khớp. Cần Tổng biên tập xem xét lại."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra."
            : intake.ArticleStatus is not ("Chờ quyết định" or "Đã gửi bản sửa") ? "Bài không ở bước chuẩn bị tái phản biện."
            : intake.SubmissionId == null || intake.MissingItems.Count > 0 || cleanHash == null || responseHash == null ? "Chưa xác minh đủ bản sửa và BM-03 đúng lần nộp."
            : !RevisionCheckComplete(check) ? "Biên tập viên cần hoàn tất đối chiếu bản sửa hiện tại trước khi chuẩn bị gói."
            : sourcePending ? "Vòng nhận xét nguồn còn nhiệm vụ chưa hoàn tất."
            : assigned ? "Vòng mục tiêu đã có phân công. Không được thay gói đang dùng."
            : null;
        var files = new List<RereviewPackageFile>();
        foreach (var f in intake.Files.Where(f => f.FileId == intake.CleanFileId || f.FileId == intake.ResponseFileId))
            files.Add(new("source-" + f.FileId, f.Name, f.FileId == intake.CleanFileId ? "SourceManuscript" : "SourceResponse", f.Size));
        if (package != null)
        {
            var saved = await db.WorkflowFiles.AsNoTracking().Where(f => f.RecordId == package.Id).OrderBy(f => f.Kind).ToListAsync();
            files.AddRange(saved.Where(f => f.Id == package.ManuscriptFileId || f.Id == package.AnonymousResponseFileId)
                .Select(f => new RereviewPackageFile("package-" + f.Id.ToString("N"), f.Name, f.Kind, f.Size)));
        }
        string stage = block != null ? "Blocked" : package == null ? "Preparing" : packageCurrent ? "Ready" : "Stale";
        string revision = RevisionHash(new { basis, role, block, packageCurrent, Packages = packageRows.Select(r => new { r.Id, Version = Convert.ToBase64String(r.RowVersion) }) });
        return new(articleId, intake.ArticleCode, intake.Title, intake.ArticleStatus, stage, revision, decision?.Id, intake.SubmissionId,
            intake.SourceReviewRound, target, intake.CleanFileId, intake.ResponseFileId, decision?.Decision?.Draft.RereviewInstructions ?? "",
            decision?.Decision?.AtUtc, package, packageCurrent, files, new(true, role == "Editor" && block == null, true,
                block ?? (role == "EIC" ? "Tổng biên tập chỉ xem gói chuẩn bị." : null)));
    }

    public async Task<RereviewPackageSnapshot> WriteRereviewPackage(int articleId, int actor, RereviewPackageCommand command)
    {
        Validate(command);
        if (command.WorkRole != "Editor") throw new UnauthorizedAccessException();
        if (command.RequestId == Guid.Empty || command.DecisionId == Guid.Empty || command.SubmissionId == Guid.Empty
            || !command.AuthorsRemoved || !command.MetadataRemoved || !command.ResponseAnonymized || !command.ContentMatched)
            throw new ArgumentException("Chọn đủ hai file và xác nhận ẩn danh, thuộc tính và nội dung khớp bản nguồn.");
        if (!Path.GetExtension(command.AnonymousResponse.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("BM-03 cấp cho chuyên gia phải là PDF đã kiểm tra ẩn danh.");
        await WorkflowFileStorage.ValidateAsync(command.AnonymousManuscript);
        await WorkflowFileStorage.ValidateAsync(command.AnonymousResponse);
        async Task<string> Hash(IFormFile f) { await using var stream = f.OpenReadStream(); return Convert.ToHexString(await SHA256.HashDataAsync(stream)); }
        string manuscriptHash = await Hash(command.AnonymousManuscript), responseHash = await Hash(command.AnonymousResponse);
        string fingerprint = RevisionHash(new { articleId, actor, command.ExpectedRevision, command.DecisionId, command.SubmissionId,
            command.CleanFileId, command.ResponseFileId, command.WorkRole, command.AuthorsRemoved, command.MetadataRemoved,
            command.ResponseAnonymized, command.ContentMatched, manuscriptHash, responseHash,
            ManuscriptExtension = Path.GetExtension(command.AnonymousManuscript.FileName).ToLowerInvariant() });
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        await ScreeningActor(articleId, actor, command.WorkRole);
        var prior = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (prior != null)
        {
            using var json = JsonDocument.Parse(prior.Payload);
            if (prior.ArticleId != articleId || prior.UserId != actor || prior.Kind != "RereviewPackageCommand"
                || json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<RereviewPackageSnapshot>()!;
        }
        var before = await ReadRereviewPackage(articleId, actor, command.WorkRole);
        if (before.Revision != command.ExpectedRevision || before.DecisionId != command.DecisionId || before.SubmissionId != command.SubmissionId
            || before.CleanFileId != command.CleanFileId || before.ResponseFileId != command.ResponseFileId) throw new DbUpdateConcurrencyException();
        if (!before.Access.CanUpload) throw new InvalidOperationException(before.Access.BlockReason);
        // Basis is reconstructed from the same guarded read, stored internally, never accepted from the client.
        var intake = await ReadRevisionIntake(articleId, actor, "Editor");
        var decisionRow = await db.WorkflowRecords.AsNoTracking().SingleAsync(r => r.Id == command.DecisionId);
        var decision = ReadAcademicProposal(decisionRow);
        string basis = RevisionHash(new { intake.ArticleId, intake.Title, intake.ArticleStatus, intake.SubmissionId, intake.SourceReviewRound,
            intake.RevisionNumber, intake.CleanFileId, intake.ResponseFileId, check = CurrentRevisionCheck(intake), intake.SourceReviews, Decision = decision,
            cleanHash = await RereviewSourceHash(articleId, intake.CleanFileId), responseHash = await RereviewSourceHash(articleId, intake.ResponseFileId),
            withdrawal = false, assigned = false, sourcePending = false });
        var row = new WorkflowRecord { ArticleId = articleId, UserId = actor, Kind = RereviewPackageKind, State = "Ready" };
        var saved = new List<WorkflowFile>();
        try
        {
            db.WorkflowRecords.Add(row);
            var manuscript = await WorkflowFileStorage.SaveAsync(env.ContentRootPath, row, actor, RereviewManuscriptKind, command.AnonymousManuscript); saved.Add(manuscript);
            var response = await WorkflowFileStorage.SaveAsync(env.ContentRootPath, row, actor, RereviewResponseKind, command.AnonymousResponse); saved.Add(response);
            manuscript.Name = "BanSuaAnDanh_Vong" + before.TargetReviewRound + Path.GetExtension(command.AnonymousManuscript.FileName).ToLowerInvariant();
            response.Name = "GiaiTrinhAnDanh_BM03_Vong" + before.TargetReviewRound + ".pdf";
            db.WorkflowFiles.AddRange(saved);
            var user = (await db.NguoiDungs.FindAsync(actor))!;
            row.Payload = JsonSerializer.Serialize(new RereviewPackageReceipt(row.Id, command.DecisionId, command.SubmissionId,
                before.SourceReviewRound, before.TargetReviewRound, command.CleanFileId, command.ResponseFileId, CurrentRevisionCheck(intake)!.Id,
                basis, actor, user.HoTen, DateTime.UtcNow, manuscript.Id, response.Id, manuscriptHash, responseHash));
            await db.SaveChangesAsync();
            var after = await ReadRereviewPackage(articleId, actor, "Editor");
            if (!after.PackageCurrent) throw new DbUpdateConcurrencyException();
            db.WorkflowRecords.Add(new() { Id = command.RequestId, ArticleId = articleId, UserId = actor, Kind = "RereviewPackageCommand", State = "Succeeded",
                Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) });
            await db.SaveChangesAsync(); await tx.CommitAsync(); return after;
        }
        catch { foreach (var file in saved) WorkflowFileStorage.Delete(env.ContentRootPath, file); throw; }
    }

    public async Task<(string Path, string Name)> DownloadRereviewPackageFile(int articleId, int actor, string role, string key)
    {
        var snapshot = await ReadRereviewPackage(articleId, actor, role);
        var item = snapshot.Files.SingleOrDefault(f => f.Key == key);
        if (!snapshot.Access.CanDownload || item == null) throw new UnauthorizedAccessException();
        string? path = null;
        if (key.StartsWith("source-") && int.TryParse(key[7..], out int id))
        {
            var file = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == id);
            if (file != null) path = UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.DuongDan);
        }
        else if (key.StartsWith("package-") && Guid.TryParseExact(key[8..], "N", out var guid))
        {
            var file = await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f => f.Id == guid && f.ArticleId == articleId && f.RecordId == snapshot.Package!.Id);
            if (file != null) path = UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.Path);
        }
        return path == null ? throw new KeyNotFoundException("Không đọc được file trong gói.") : (path, item.Name);
    }
}
