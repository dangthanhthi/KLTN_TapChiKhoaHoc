using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static partial class EicDashboardService
{
    internal static List<EicApprovalItem> NewestSubmissions(IEnumerable<EicApprovalItem> items) => items
        .OrderByDescending(x => x.ActualSubmitDate)
        .ThenByDescending(x => x.Id)
        .ThenBy(x => x.RequestTypeKey, StringComparer.Ordinal)
        .ToList();

    private static void FillSubmissionMetadata(IEnumerable<EicApprovalItem> items)
    {
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long generation = JournalApiClient.CurrentSessionGeneration;
        foreach (var item in items)
        {
            if (item.ActualSubmitDate?.Year <= 1900) item.ActualSubmitDate = null;
            if (AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief
                || AuthService.CurrentUser?.MaNguoiDung != actor || JournalApiClient.CurrentSessionGeneration != generation)
                throw new InvalidOperationException("Thông tin đăng nhập hoặc vai trò đã thay đổi. Vui lòng tải lại.");
            if (item.RequestTypeKey == "Screening" && item.Tag is ScreeningQueueEntry screening)
            {
                FillScreeningSubmission(item, screening);
                continue;
            }
            var source = item.Tag switch
            {
                RevisionDecisionQueueItem q => ("revision-decision", "proposal", q.ProposalId, "atUtc"),
                InitialReviewDecisionQueueItem q => ("initial-review-decision", "proposal", q.ProposalId, "atUtc"),
                RereviewAssignmentQueueItem q => ("rereview-assignment", "plan", q.PlanId, "proposedAtUtc"),
                SupplementalReviewQueueItem q => ("supplemental-review", "plan", q.PlanId, "proposedAtUtc"),
                WithdrawalQueueItem q => ("withdrawal-dossier", "version", q.VersionId, "submittedUtc"),
                ConcernQueueItem q => ("concern-intake", "version", q.VersionId, "submittedUtc"),
                ConcernResolutionQueueItem q => ("concern-resolution", "version", q.VersionId, "submittedUtc"),
                PublicationAmendmentQueueItem q => ("publication-amendment", "version", q.VersionId, "submittedUtc"),
                _ => default
            };
            if (source.Item1 == null) continue;
            var document = JournalApiClient.Get($"/api/workflows/article/{item.Id}/{source.Item1}?workRole=EIC");
            if (document is not {} root || !TryObject(root, "access", out var access)
                || !access.TryGetProperty("canView", out var canView) || canView.ValueKind != JsonValueKind.True
                || !root.TryGetProperty("articleId", out var article) || article.ValueKind != JsonValueKind.Number || !article.TryGetInt32(out int id) || id != item.Id
                || !TryObject(root, source.Item2, out var evidence)
                || !evidence.TryGetProperty("id", out var evidenceId) || evidenceId.ValueKind != JsonValueKind.String || !evidenceId.TryGetGuid(out var boundId) || boundId != source.Item3)
                continue;
            if (item.Tag is ConcernQueueItem concern && !MatchesCase(evidence, concern.CaseId)
                || item.Tag is ConcernResolutionQueueItem resolution && !MatchesCase(evidence, resolution.CaseId)) continue;
            var submitted = ReadUtc(evidence, source.Item4);
            if (submitted.HasValue && item.ActualSubmitDate.HasValue && submitted != item.ActualSubmitDate) continue;
            item.ActualSubmitDate ??= submitted;
            string? name = ReadText(evidence, "editorName");
            if (name == null && TryObject(evidence, "package", out var package)
                && evidence.TryGetProperty("editorId", out var editor) && package.TryGetProperty("editorId", out var packageEditor)
                && editor.ValueKind == JsonValueKind.Number && packageEditor.ValueKind == JsonValueKind.Number
                && editor.TryGetInt32(out int editorId) && packageEditor.TryGetInt32(out int packageEditorId) && editorId == packageEditorId)
                name = ReadText(package, "editorName");
            item.Submitter = name ?? (evidence.TryGetProperty("editorId", out var person) && person.ValueKind == JsonValueKind.Number && person.TryGetInt32(out int personId) && personId > 0
                ? (LanguageService.CurrentLanguage == "en" ? $"Editor #{personId}" : $"Biên tập viên #{personId}") : "");
        }
    }

    private static void FillScreeningSubmission(EicApprovalItem item, ScreeningQueueEntry queue)
    {
        var result = ScreeningServerService.Read(item.Id);
        if (!result.Success || result.Document is not {} dossier || !dossier.Permissions.CanView
            || dossier.Stage != queue.State || dossier.Draft.EditorId is not int editorId) return;
        var history = JournalApiClient.Read<List<SubmissionHistory>>($"/api/desktop-editorial/articles/{item.Id}/history");
        var submitted = history?.Where(h => h.MaBaiBao == item.Id && h.MaNguoiThucHien == editorId
                && h.GhiChu == "Biên tập viên trình hồ sơ sơ duyệt tới Tổng biên tập"
                && h.NgayChuyen?.Year > 1900 && h.NgayChuyen <= queue.UpdatedUtc.UtcToVietnamTime())
            .OrderByDescending(h => h.NgayChuyen).ThenByDescending(h => h.MaLichSu).FirstOrDefault();
        if (submitted == null) return;
        item.ActualSubmitDate = submitted.NgayChuyen;
        item.Submitter = submitted.TenNguoiThucHien ?? "";
    }

    private sealed class SubmissionHistory
    {
        public int MaBaiBao { get; set; }
        public int MaLichSu { get; set; }
        public int? MaNguoiThucHien { get; set; }
        public string? TenNguoiThucHien { get; set; }
        public string? GhiChu { get; set; }
        public DateTime? NgayChuyen { get; set; }
    }

    private static bool MatchesCase(JsonElement evidence, Guid id) => evidence.TryGetProperty("caseId", out var value)
        && value.ValueKind == JsonValueKind.String && value.TryGetGuid(out var actual) && actual == id;
    private static bool TryObject(JsonElement root, string name, out JsonElement value)
    {
        value = default;
        return root.ValueKind == JsonValueKind.Object && root.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.Object;
    }
    private static string? ReadText(JsonElement root, string name) => root.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()) ? value.GetString() : null;
    private static DateTime? ReadUtc(JsonElement root, string name) => root.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String && value.TryGetDateTime(out var date) && date.Year > 1900 ? date.UtcToVietnamTime() : null;
}
