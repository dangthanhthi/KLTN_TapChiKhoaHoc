using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private sealed record ResponseRelease(int ResponseFileId, int SourceReviewRound, int RevisionRound, int TargetReviewRound, int EditorId, string FormVersion);

    public async Task<object> AuthorResponses(int articleId, int userId, bool staff)
    {
        if (!await CanReadEditorialData(articleId, userId, staff)) throw new UnauthorizedAccessException();
        if (!await db.BaiBaos.AnyAsync(b => b.MaBaiBao == articleId)) throw new KeyNotFoundException();
        var originals = await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == articleId && f.LoaiThuMuc == "Bản giải trình BM-03")
            .OrderByDescending(f => f.NgayTaiLen).ToListAsync();
        var receipts = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorRevision").ToListAsync();
        var assignments = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId).ToListAsync();
        var releases = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorResponseRelease" && r.State == "Approved").ToListAsync();
        return originals.Select(file => {
            var receipt = receipts.Select(r => JsonSerializer.Deserialize<JsonElement>(r.Payload))
                .FirstOrDefault(r => r.TryGetProperty("ResponseFileId", out var id) && id.GetInt32() == file.MaThuMuc);
            var source = receipt.ValueKind == JsonValueKind.Object ? receipt.GetProperty("SourceReviewRound").GetInt32()
                : assignments.Where(p => p.SoVong < file.SoVong && p.NgayPhanCong <= file.NgayTaiLen).Select(p => p.SoVong).DefaultIfEmpty(0).Max();
            return new { responseFileId = file.MaThuMuc, name = file.TenThuMuc, sourceReviewRound = source, revisionRound = file.SoVong,
                submittedAt = file.NgayTaiLen, legacy = receipt.ValueKind != JsonValueKind.Object,
                releasedToRounds = releases.Select(r => JsonSerializer.Deserialize<ResponseRelease>(r.Payload)!)
                    .Where(r => r.ResponseFileId == file.MaThuMuc).Select(r => r.TargetReviewRound).Distinct().ToArray() };
        }).ToArray();
    }

    public async Task ReleaseAuthorResponse(int articleId, int editorId, bool staff, ReleaseAuthorResponseRequest dto)
    {
        Validate(dto);
        if (!await CanReadEditorialData(articleId, editorId, staff)) throw new UnauthorizedAccessException();
        if (!dto.ConfirmAnonymized) throw new ArgumentException("Cần xác nhận đã xóa tên, chữ ký, email và thông tin nhận diện trong file phản hồi.");
        if (dto.TargetReviewRound <= dto.SourceReviewRound) throw new ArgumentException("Vòng nhận phản hồi phải sau vòng nhận xét nguồn.");
        // A PDF is an explicit editorial publication, never the author's raw, potentially signed DOCX.
        if (!Path.GetExtension(dto.AnonymousFile.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Phản hồi cấp cho chuyên gia phải là PDF đã được tòa soạn kiểm tra ẩn danh.");
        await WorkflowFileStorage.ValidateAsync(dto.AnonymousFile);
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        if (await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal")))
            throw new InvalidOperationException("Hồ sơ đã dùng tờ trình có phiên bản. Cấp giải trình tái phản biện cần gói file gắn quyết định Tổng biên tập.");
        var original = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaThuMuc == dto.ResponseFileId &&
            f.MaBaiBao == articleId && f.LoaiThuMuc == "Bản giải trình BM-03") ?? throw new KeyNotFoundException();
        var receipts = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorRevision").ToListAsync();
        var receipt = receipts.Select(r => JsonSerializer.Deserialize<JsonElement>(r.Payload)).FirstOrDefault(r =>
            r.TryGetProperty("ResponseFileId", out var id) && id.GetInt32() == original.MaThuMuc);
        var source = receipt.ValueKind == JsonValueKind.Object ? receipt.GetProperty("SourceReviewRound").GetInt32()
            : await db.PhanCongPhanBiens.Where(p => p.MaBaiBao == articleId && p.SoVong < original.SoVong && p.NgayPhanCong <= original.NgayTaiLen)
                .Select(p => (int?)p.SoVong).MaxAsync() ?? 0;
        if (source == 0 || source != dto.SourceReviewRound) throw new ArgumentException("Vòng nhận xét nguồn không khớp hồ sơ nộp bản sửa.");
        if (!await db.LichSuTrangThais.AnyAsync(h => h.MaBaiBao == articleId && h.TrangThaiCu == "Đang phản biện" &&
            h.TrangThaiMoi == "Chờ chỉnh sửa" && h.NgayChuyen <= original.NgayTaiLen))
            throw new ArgumentException("Chưa có quyết định phát hành nhận xét cho tác giả trước bản sửa này.");
        var maxRound = await db.PhanCongPhanBiens.Where(p => p.MaBaiBao == articleId).Select(p => (int?)p.SoVong).MaxAsync() ?? 0;
        if (dto.TargetReviewRound < original.SoVong || dto.TargetReviewRound > Math.Max(maxRound + 1, original.SoVong))
            throw new ArgumentException("Vòng nhận phải khớp bản sửa hiện có hoặc vòng phản biện tiếp theo; không cấp bản sửa mới cho nhiệm vụ vòng cũ.");
        if (await db.ThuMucBaiBaos.AnyAsync(f => f.MaBaiBao == articleId && f.LoaiThuMuc == "Bản giải trình BM-03" &&
            f.SoVong > original.SoVong && f.SoVong <= dto.TargetReviewRound))
            throw new ArgumentException("Đã có phiếu phản hồi mới hơn cho vòng được chọn. Vui lòng nạp lại hồ sơ.");
        var old = await db.WorkflowRecords.Where(r => r.ArticleId == articleId && r.Kind == "AuthorResponseRelease" && r.State == "Approved").ToListAsync();
        foreach (var r in old.Where(r => JsonSerializer.Deserialize<ResponseRelease>(r.Payload)!.TargetReviewRound == dto.TargetReviewRound))
        { r.State = "Superseded"; r.UpdatedUtc = DateTime.UtcNow; }
        var record = new WorkflowRecord { ArticleId = articleId, UserId = editorId, Kind = "AuthorResponseRelease", State = "Approved",
            Payload = JsonSerializer.Serialize(new ResponseRelease(original.MaThuMuc, source, original.SoVong, dto.TargetReviewRound, editorId, SubmissionMetadata.FormVersion)) };
        var file = await WorkflowFileStorage.SaveAsync(env.ContentRootPath, record, editorId, "ApprovedAuthorResponse", dto.AnonymousFile);
        // A server-assigned download name cannot disclose the author through a filename.
        file.Name = $"Phan-hoi-an-danh-bai-{articleId}-vong-{dto.TargetReviewRound}.pdf";
        try
        {
            db.WorkflowRecords.Add(record); db.WorkflowFiles.Add(file);
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        catch { WorkflowFileStorage.Delete(env.ContentRootPath, file); throw; }
    }

    private async Task<PhanCongPhanBien> ResponseAssignment(int assignmentId, int userId)
    {
        var assignment = await db.PhanCongPhanBiens.AsNoTracking().SingleOrDefaultAsync(p => p.MaPhanCong == assignmentId)
            ?? throw new KeyNotFoundException();
        if (assignment.MaNguoiDung != userId || assignment.TrangThai is not ("Đồng ý phản biện" or "Đang đánh giá" or "Đã đánh giá"))
            throw new UnauthorizedAccessException();
        if (await db.BaiBaos.AnyAsync(b => b.MaBaiBao == assignment.MaBaiBao &&
            (b.MaNguoiDung == userId || b.DongTacGias.Any(d => d.MaNguoiDung == userId)))) throw new UnauthorizedAccessException();
        return assignment;
    }

    public async Task<List<WorkflowFile>> ReviewerResponseFiles(int assignmentId, int userId)
    {
        var assignment = await ResponseAssignment(assignmentId, userId);
        var supplemental = await SupplementalReviewBinding.Find(db, assignment);
        if (supplemental != null)
        {
            if (supplemental.State is not ("Invited" or "Completed") || !await RereviewAssignmentBinding.ReviewerEligible(db, assignment)) return [];
            var response = supplemental.Basis.Files.SingleOrDefault(f => f.Kind == "Response");
            var resolved = response == null ? null : await SupplementalReviewBinding.Resolve(db, env.ContentRootPath, assignment.MaBaiBao, response);
            if (resolved?.WorkflowId is not Guid fileId) return [];
            return await db.WorkflowFiles.AsNoTracking().Where(f => f.Id == fileId && f.ArticleId == assignment.MaBaiBao).ToListAsync();
        }
        if (await RereviewAssignmentBinding.Find(db, assignment) != null)
        {
            var pinned = await RereviewAssignmentBinding.FileFor(db, env.ContentRootPath, assignment, true);
            return pinned == null ? [] : [pinned];
        }
        if (assignment.SoVong > 1 && await db.WorkflowRecords.AnyAsync(r => r.ArticleId == assignment.MaBaiBao
            && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal"))) return [];
        var releases = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == assignment.MaBaiBao &&
            r.Kind == "AuthorResponseRelease" && r.State == "Approved").ToListAsync();
        var ids = releases.Where(r => {
            var data = JsonSerializer.Deserialize<ResponseRelease>(r.Payload)!;
            return data.TargetReviewRound == assignment.SoVong && data.SourceReviewRound < assignment.SoVong;
        }).Select(r => r.Id).ToArray();
        return await db.WorkflowFiles.AsNoTracking().Where(f => ids.Contains(f.RecordId) && f.Kind == "ApprovedAuthorResponse").ToListAsync();
    }
}
