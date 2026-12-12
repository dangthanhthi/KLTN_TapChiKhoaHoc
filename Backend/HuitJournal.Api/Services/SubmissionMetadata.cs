using System.Text.Json;
using HuitJournal.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

internal static class SubmissionMetadata
{
    public const string FormVersion = "2026-10-16";
    public static async Task<(string? EnglishKeywords, string? References)> ReadAsync(QLTapChiKhoaHocContext db, int articleId)
    {
        var payload = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "Submission")
            .OrderByDescending(r => r.CreatedUtc).Select(r => r.Payload).FirstOrDefaultAsync();
        if (payload == null) return (null, null);
        using var doc = JsonDocument.Parse(payload);
        if (!doc.RootElement.TryGetProperty("Metadata", out var metadata)) return (null, null);
        string? Read(string name) => metadata.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        return (Read("TuKhoaTiengAnh"), Read("ReferencesText"));
    }
}
