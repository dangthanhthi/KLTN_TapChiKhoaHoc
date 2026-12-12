using System.Security.Claims;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

[ApiController, Route("api/workflows"), Authorize]
public partial class JournalWorkflowController(JournalWorkflowService service, QLTapChiKhoaHocContext db, IWebHostEnvironment env) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool Staff => User.IsInRole("Quản trị hệ thống") || User.IsInRole("Tổng biên tập") || User.IsInRole("Ban biên tập");
    private async Task<IActionResult> Run(Func<Task<object?>> action)
    {
        try { return Ok(await action()); }
        catch (UnauthorizedAccessException) { return StatusCode(403, new { message = "Bạn không có quyền thực hiện thao tác này." }); }
        catch (KeyNotFoundException) { return NotFound(new { message = "Không tìm thấy hồ sơ." }); }
        catch (DbUpdateConcurrencyException) { return Conflict(new { message = "Hồ sơ đã được cập nhật. Vui lòng tải lại." }); }
        catch (DbUpdateException e) when(e.InnerException is Microsoft.Data.SqlClient.SqlException sql && sql.Number is 547 or 515 or 2628 or 8152)
        {
            var match=System.Text.RegularExpressions.Regex.Match(sql.Message,@"\b(?:CHK|CK)_[A-Za-z0-9_]+\b");
            return Conflict(new{message="Server chưa lưu được hồ sơ do ràng buộc dữ liệu. Mã đối soát: "+HttpContext.TraceIdentifier,code="StorageConstraint",constraint=match.Success?match.Value:null,storageError=sql.Number});
        }
        catch (InvalidOperationException e) { return Conflict(new { message = e.Message }); }
        catch (ArgumentException e) { return BadRequest(new { message = e.Message }); }
        catch (JsonException) { return BadRequest(new { message = "Dữ liệu hồ sơ không hợp lệ." }); }
    }
    [HttpGet("status"), AllowAnonymous]
    public object Status() => new { readBatchVersion = 1, editorialScopeVersion = 1, extendedEditorialWorkflows = HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows, reviewerMailResponseVersion = 1, issueReleaseScheduleVersion = 1, selectiveOutboxVersion = 1, invitationTemplateVersion = 1, desktopDeltaVersion = 1, version = "2026.10.22.mail-operations.1", legacyReviewRecoveryVersion = 1, legacyAnonymityRepairVersion = 1, legacySampleRepairVersion = 1, reviewReservesVersion = 2, screeningFlowVersion = 1, reviewPreparationVersion = 1, reviewMonitoringVersion = 1, revisionIntakeVersion = 1, revisionDecisionVersion = 1, rereviewPackageVersion = 1, rereviewAssignmentVersion = 1, initialReviewDecisionVersion = 1, supplementalReviewVersion = 1, reviewerSupplementalScopeVersion = 1, proofProductionVersion = 1, proofProductionSummaryVersion = 1, proofProductionNoticeSummaryVersion = 1, notificationPulseVersion = 1, issueDraftDeletionVersion = 1, issuePaginationPreviewVersion = 1, issuePreparationVersion = 1, issueReleaseVersion = 1, withdrawalDossierVersion = HuitJournal.Shared.EditorialFeatureScope.ExtendedWorkflowVersion, concernIntakeVersion = HuitJournal.Shared.EditorialFeatureScope.ExtendedWorkflowVersion, concernResolutionVersion = HuitJournal.Shared.EditorialFeatureScope.ExtendedWorkflowVersion, publicationAmendmentVersion = HuitJournal.Shared.EditorialFeatureScope.ExtendedWorkflowVersion, mailOperationsVersion = 2, issueCoverVersion = 1 };
    [HttpGet("article/{id:int}")]
    public Task<IActionResult> Article(int id) => Run(() => service.Article(id, UserId, Staff)!);
    [HttpGet("submission-draft")]
    public Task<IActionResult> Draft() => Run(() => service.Draft(UserId));
    [HttpPost("submission-draft"), RequestSizeLimit(125*1024*1024), RequestFormLimits(MultipartBodyLengthLimit = 125*1024*1024)]
    public Task<IActionResult> SaveDraft([FromForm] SubmissionDraftRequest dto) => Run(async () => await service.SaveDraft(UserId, dto));
    [HttpDelete("submission-draft/{id:guid}")]
    public Task<IActionResult> DeleteDraft(Guid id) => Run(async () => { await service.DeleteDraft(id, UserId); return new { success = true }; });
    [HttpPost("contact"), AllowAnonymous]
    public Task<IActionResult> Contact(ContactRequest dto) => Run(async () => new { success = true, id = await service.Contact(dto), message = "Tòa soạn đã nhận yêu cầu." });
    [HttpPost("password-reset/request"), AllowAnonymous]
    public Task<IActionResult> Reset(ResetRequest dto) => Run(async () => new { id = await service.RequestReset(dto), message = "Nếu email thuộc tài khoản đang hoạt động, hệ thống sẽ gửi mã khôi phục." });
    [HttpPost("password-reset/confirm"), AllowAnonymous]
    public Task<IActionResult> ConfirmReset(ResetConfirm dto) => Run(async () => new { success = await service.ConfirmReset(dto) });
    [RetiredEditorialWorkflow]
    [HttpPost("article/{id:int}/withdrawal")]
    public Task<IActionResult> Withdrawal(int id, ReasonRequest dto) => Run(async () => new { success = true, id = await service.RequestWithdrawal(id, UserId, dto) });
    [RetiredEditorialWorkflow]
    [HttpPost("withdrawal/{id:guid}/review"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> ReviewWithdrawal(Guid id, ActionReviewRequest dto) => Run(async () => { await service.ReviewWithdrawal(id, UserId, dto); return new { success = true }; });
    [HttpPost("article/{id:int}/proof"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> SendProof(int id) => Run(async () => new { success = true, id = await service.SendProof(id, UserId) });
    [HttpPost("proof/{id:guid}/review")]
    public Task<IActionResult> ReviewProof(Guid id, ActionReviewRequest dto) => Run(async () => { await service.ReviewProof(id, UserId, dto); return new { success = true }; });
    [HttpPost("article/{id:int}/screening"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> Screening(int id, [FromForm] ScreeningRequest dto) => Task.FromResult<IActionResult>(Conflict(new {
        message = "Sơ duyệt đã chuyển sang hồ sơ trình Tổng biên tập. Dùng /api/workflows/article/{id}/screening-dossier để lưu và trình đúng bước." }));
    [HttpGet("inbox"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> Inbox() => Run(async () => await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == "Contact" || (HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal") || r.Kind == "Proof" || r.Kind == "ReviewerDecline" || r.Kind == "ReviewQueueExhausted")
        .OrderByDescending(r => r.UpdatedUtc).Take(200).Select(r => new { r.Id, r.ArticleId, r.Kind, r.State, r.Payload, r.UpdatedUtc }).ToListAsync());
    [HttpGet("inbox/page"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> InboxPage([FromQuery] string? kind, [FromQuery] string? state,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20) => Run(async () =>
    {
        string[] kinds = ["Contact", "Withdrawal", "Proof", "ReviewerDecline", "ReviewQueueExhausted", "InvitationExpiry"];
        if (!string.IsNullOrWhiteSpace(kind) && !kinds.Contains(kind))
            throw new ArgumentException("Loại hồ sơ không hợp lệ.");
        if (page < 1 || page > 100000 || pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Trang hoặc số hồ sơ mỗi trang không hợp lệ.");
        var query = db.WorkflowRecords.AsNoTracking().Where(r => kinds.Contains(r.Kind)
            && (HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows || r.Kind != "Withdrawal"));
        if (!string.IsNullOrWhiteSpace(kind)) query = query.Where(r => r.Kind == kind);
        if (!string.IsNullOrWhiteSpace(state)) query = query.Where(r => r.State == state);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(r => r.Kind == "ReviewQueueExhausted" && r.State == "Exhausted")
            .ThenByDescending(r => r.State == "Pending").ThenByDescending(r => r.UpdatedUtc).ThenByDescending(r => r.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(r => new { r.Id, r.ArticleId, r.Kind, r.State, r.Payload, r.UpdatedUtc }).ToListAsync();
        return new { items, total, page, pageSize };
    });
    [HttpGet("files/{id:guid}")]
    public async Task<IActionResult> File(Guid id)
    {
        var file = await db.WorkflowFiles.Include(f => f.Record).SingleOrDefaultAsync(f => f.Id == id);
        if (file == null) return NotFound();
        if (file.Kind.StartsWith("PublicationAmendment")) return Forbid();
        if (file.Kind is "ConcernResolutionEvidence" or "ConcernEvidence" or "WithdrawalEvidence" or "ProductionPdf" or "RereviewManuscript" or "RereviewResponse") return Forbid();
        bool allowed = file.ArticleId.HasValue
            ? await service.CanRead(file.ArticleId.Value, UserId, Staff) &&
                (file.Kind != "SimilarityReport" && file.Kind != "ApprovedAuthorResponse" && file.Kind != "ScreeningEvidence" || await service.CanReadEditorialData(file.ArticleId.Value, UserId, Staff))
            : file.UserId == UserId;
        if (!allowed) return Forbid();
        var path = UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.Path);
        if (path == null) return NotFound();
        return PhysicalFile(path, file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? "application/pdf" : "application/octet-stream", file.Name, true);
    }
    [HttpGet("proof/{id:guid}/pdf")]
    public async Task<IActionResult> ProofPdf(Guid id)
    {
        var record = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id && r.Kind == "Proof");
        if (record?.ArticleId == null) return NotFound();
        if (!await service.CanRead(record.ArticleId.Value, UserId, Staff)) return Forbid();
        var fileId = JsonDocument.Parse(record.Payload).RootElement.GetProperty("FileId").GetInt32();
        var file = await db.ThuMucBaiBaos.SingleOrDefaultAsync(f => f.MaThuMuc == fileId && f.MaBaiBao == record.ArticleId);
        using var payload = JsonDocument.Parse(record.Payload);
        if (file != null && payload.RootElement.TryGetProperty("FileHash", out var hash)
            && await service.ProofFileHash(record.ArticleId.Value, file.MaThuMuc) != hash.GetString()) return Conflict(new { message = "Nội dung PDF đã đổi; cần phiên bản mới." });
        var path = file == null ? null : UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.DuongDan);
        return path == null ? NotFound() : PhysicalFile(path, "application/pdf", enableRangeProcessing: true);
    }
}
