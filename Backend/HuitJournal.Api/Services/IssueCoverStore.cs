using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

// Covers use the existing workflow store; no journal-table migration is required.
public static class IssueCoverStore
{
    public const string UploadKind = "IssueCoverUpload";
    public const string BindingKind = "IssueCover";
    public sealed record Upload(string FileName, string ContentType, string Url);
    public sealed record Binding(Guid? UploadId, string? Url);
    public static Guid BindingId(int issueId) => Guid.Parse("130c0000-0000-4000-8000-" + issueId.ToString("x12"));

    public static async Task<Dictionary<int, string?>> Read(QLTapChiKhoaHocContext db, IEnumerable<int> issueIds)
    {
        var ids = issueIds.Distinct().ToDictionary(BindingId, id => id);
        var keys = ids.Keys.ToArray();
        if (keys.Length == 0) return [];
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => keys.Contains(r.Id) && r.Kind == BindingKind).ToListAsync();
        return rows.ToDictionary(r => ids[r.Id], r => JsonSerializer.Deserialize<Binding>(r.Payload)!.Url);
    }

    public static async Task<Upload?> ValidateSelection(QLTapChiKhoaHocContext db, string? selected, int actor, int issueId)
    {
        if (string.IsNullOrWhiteSpace(selected)) return null;
        var path = Uri.TryCreate(selected, UriKind.Absolute, out var uri) ? uri.AbsolutePath : selected;
        const string prefix = "/api/sotapchi/covers/";
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !Guid.TryParseExact(path[prefix.Length..], "N", out var uploadId))
            throw new ArgumentException("Ảnh bìa chưa được tải lên hệ thống. Hãy chọn và tải lại ảnh.");
        var row = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == uploadId && r.Kind == UploadKind);
        if (row == null) throw new ArgumentException("Không tìm thấy ảnh bìa đã tải lên.");
        var current = issueId > 0 ? await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == BindingId(issueId) && r.Kind == BindingKind) : null;
        bool alreadyLinked = current != null && JsonSerializer.Deserialize<Binding>(current.Payload)!.UploadId == uploadId;
        if (row.UserId != actor && !alreadyLinked) throw new UnauthorizedAccessException();
        return JsonSerializer.Deserialize<Upload>(row.Payload)!;
    }

    public static async Task Set(QLTapChiKhoaHocContext db, int issueId, int actor, Upload? upload)
    {
        var id = BindingId(issueId);
        var row = await db.WorkflowRecords.SingleOrDefaultAsync(r => r.Id == id);
        if (row != null && row.Kind != BindingKind) throw new InvalidOperationException("Không thể lưu ảnh bìa vào hồ sơ số.");
        if (row == null) { row = new WorkflowRecord { Id = id, Kind = BindingKind }; db.WorkflowRecords.Add(row); }
        Guid? uploadId = upload == null ? null : Guid.ParseExact(Path.GetFileNameWithoutExtension(upload.FileName), "N");
        row.UserId = actor;
        row.State = upload == null ? "Removed" : "Linked";
        row.Payload = JsonSerializer.Serialize(new Binding(uploadId, upload?.Url));
        row.UpdatedUtc = DateTime.UtcNow;
    }
}
