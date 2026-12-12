using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>Reads submitted metadata and protected workflow attachments; never infers write permissions.</summary>
internal static class ScreeningWorkflowReader
{
    internal static ScreeningWorkflowData Load(int articleId, string status)
    {
        var wire = JournalApiClient.Read<WorkflowWire>($"/api/workflows/article/{articleId}");
        if (wire == null) return Failed(JournalApiClient.LastError ?? "Không tải được hồ sơ xử lý bài.");
        try
        {
            if (wire.MaBaiBao != articleId || wire.TrangThai != status || wire.Records == null || wire.Files == null)
                return Failed("Hồ sơ không khớp bài hoặc trạng thái hiện tại. Hãy mở lại hồ sơ.");
            if (wire.Records.Any(r => r == null || r.Id == Guid.Empty)
                || wire.Records.Select(r => r.Id).Distinct().Count() != wire.Records.Count
                || wire.Files.Any(f => f == null || f.Id == Guid.Empty || f.Size < 0 || string.IsNullOrWhiteSpace(f.Name))
                || wire.Files.Select(f => f.Id).Distinct().Count() != wire.Files.Count)
                return Failed("Tiến trình xử lý hoặc danh sách file có dữ liệu không hợp lệ.");

            var submission = wire.Records.Where(r => r.Kind == "Submission" && r.State == "Submitted")
                .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefault();
            // A saved/unsubmitted draft must not replace the submitted manuscript's metadata.
            var draft = submission == null ? null : wire.Records
                .Where(r => r.Kind == "SubmissionDraft" && r.State == "Submitted"
                    && Guid.TryParse(Text(r.Data, "submissionId"), out var parent) && parent == submission.Id)
                .OrderByDescending(r => r.UpdatedUtc).FirstOrDefault();
            JsonElement metadata = default;
            if (submission?.Data.ValueKind == JsonValueKind.Object)
                submission.Data.TryGetProperty("Metadata", out metadata);
            var data = new ScreeningSubmissionMetadata(
                Text(metadata, "TuKhoaTiengAnh") ?? Text(draft?.Data ?? default, "keywordsEn"),
                Text(metadata, "LoaiBai") ?? Text(draft?.Data ?? default, "paperType"),
                Text(metadata, "NgonNgu") ?? Text(draft?.Data ?? default, "paperLang"),
                Text(draft?.Data ?? default, "referencesText"));
            var files = wire.Files.OrderBy(f => f.CreatedUtc).ThenBy(f => f.Id).Select(f =>
                new ScreeningFileInfo(0, articleId, f.Name!, FileType(f.Kind), f.Size, null,
                    f.CreatedUtc.HasValue ? DateTime.SpecifyKind(f.CreatedUtc.Value, DateTimeKind.Utc).AddHours(7) : null,
                    f.Id)).ToArray();
            return new(ScreeningReadState.Loaded, data, Array.AsReadOnly(files), ScreeningFlowVersion: wire.ScreeningFlowVersion);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or NullReferenceException)
        { return Failed("Dữ liệu tiến trình xử lý không hợp lệ: " + ex.Message); }
    }

    private static string? Text(JsonElement data, string name) => data.ValueKind == JsonValueKind.Object
        && data.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
        && !string.IsNullOrWhiteSpace(value.GetString()) ? value.GetString() : null;
    private static string FileType(string? kind) => kind switch
    {
        "Supplement" => "Phụ lục", "SimilarityReport" => "Báo cáo tương đồng", "ScreeningEvidence" => "Bằng chứng xác minh",
        "ApprovedAuthorResponse" => "Giải trình tác giả", _ => kind ?? "File đính kèm"
    };
    private static ScreeningWorkflowData Failed(string error) =>
        new(ScreeningReadState.Failed, null, Array.Empty<ScreeningFileInfo>(), error);
    private sealed class WorkflowWire
    {
        public int MaBaiBao { get; set; }
        public int ScreeningFlowVersion { get; set; }
        public string? TrangThai { get; set; }
        public List<RecordWire> ? Records { get; set; }
        public List<FileWire>? Files { get; set; }
    }
    private sealed class RecordWire
    {
        public Guid Id { get; set; }
        public string? Kind { get; set; }
        public string? State { get; set; }
        public DateTime? CreatedUtc { get; set; }
        public DateTime? UpdatedUtc { get; set; }
        public JsonElement Data { get; set; }
    }
    private sealed class FileWire
    {
        public Guid Id { get; set; }
        public string? Kind { get; set; }
        public string? Name { get; set; }
        public long Size { get; set; }
        public DateTime? CreatedUtc { get; set; }
    }
}
