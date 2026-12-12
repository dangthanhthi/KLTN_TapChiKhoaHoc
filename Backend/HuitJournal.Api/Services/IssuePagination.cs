using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
    public async Task<IssuePaginationPreview> PreviewIssuePagination(int id, int actor, string role,
        string expectedRevision, int startPage, IReadOnlyList<int> ids, CancellationToken cancellation = default)
    {
        if (role != "Editor") throw new UnauthorizedAccessException();
        if (string.IsNullOrWhiteSpace(expectedRevision) || expectedRevision.Length > 128
            || startPage is < 1 or > 1000000 || ids.Count is < 1 or > 200
            || ids.Any(a => a <= 0) || ids.Distinct().Count() != ids.Count)
            throw new ArgumentException("Chọn từ 1 đến 200 bài không trùng nhau và nhập trang bắt đầu hợp lệ.");
        var snapshot = await ReadIssuePreparation(id, actor, role);
        if (snapshot.Revision != expectedRevision) throw new DbUpdateConcurrencyException();
        if (!snapshot.Access.CanSave) throw new InvalidOperationException(snapshot.Access.BlockReason);
        var selected = ids.Select(a => snapshot.Candidates.SingleOrDefault(c => c.ArticleId == a)
            ?? throw new InvalidOperationException($"JST-{a:D4}: bài không thuộc danh sách có thể xếp số.")).ToArray();
        foreach (var candidate in selected)
            if (!candidate.CanSelect || candidate.ProofVersionId == null || string.IsNullOrWhiteSpace(candidate.PdfHash))
                throw new InvalidOperationException(candidate.ArticleCode + ": " + (candidate.UnavailableReason ?? "Chưa có PDF hiện hành đã được duyệt."));
        var versionIds = selected.Select(c => c.ProofVersionId!.Value).ToArray();
        var versionRows = await db.WorkflowRecords.AsNoTracking().Where(r => versionIds.Contains(r.Id) && r.Kind == ProductionKind).ToListAsync(cancellation);
        var versions = versionRows.ToDictionary(r => r.Id, r => JsonSerializer.Deserialize<ProofProductionVersion>(r.Payload)!);
        var fileIds = versions.Values.Select(v => v.FileId).ToArray();
        var files = await db.ThuMucBaiBaos.AsNoTracking().Where(f => fileIds.Contains(f.MaThuMuc)).ToListAsync(cancellation);
        var rows = new List<IssuePaginationRow>(); int next = startPage;
        foreach (var candidate in selected)
        {
            cancellation.ThrowIfCancellationRequested();
            if (!versions.TryGetValue(candidate.ProofVersionId!.Value, out var version) || version.Hash != candidate.PdfHash)
                throw new DbUpdateConcurrencyException();
            var file = files.SingleOrDefault(f => f.MaThuMuc == version.FileId && f.MaBaiBao == candidate.ArticleId);
            string? path = file == null ? null : UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.DuongDan);
            if (path == null) throw new InvalidOperationException(candidate.ArticleCode + ": không tìm thấy PDF hiện hành.");
            int count;
            try { count = await VerifiedPdfPageCount.ReadAsync(path, candidate.PdfHash!, cancellation); }
            catch (IOException e) { throw new InvalidOperationException(candidate.ArticleCode + ": chưa đọc được PDF. Thử lại sau khi file đã sẵn sàng.", e); }
            catch (InvalidOperationException e) { throw new InvalidOperationException(candidate.ArticleCode + ": " + e.Message, e); }
            int end = checked(next + count - 1);
            if (end > 1000000) throw new ArgumentException("Tổng số trang vượt giới hạn 1.000.000.");
            rows.Add(new(candidate.ArticleId, candidate.ArticleCode, candidate.Title, count, next, end,
                candidate.StartPage, candidate.EndPage, candidate.EvidenceRevision, candidate.PdfHash!));
            next = end + 1;
        }
        // Preview never saves assignments or page ranges. The existing save revalidates all evidence.
        return new(id, snapshot.Revision, startPage, next - startPage, rows);
    }
}
