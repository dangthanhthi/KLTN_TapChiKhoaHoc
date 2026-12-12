using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

internal sealed record ReportMonthlyMetric(string Key, string Name, int Count, string Unit, string Definition);
internal sealed class EditorialMonthlyReportSnapshot
{
    internal int Year { get; }
    internal int Month { get; }
    internal DateTimeOffset LoadedAt { get; }
    internal IReadOnlyList<ReportMonthlyMetric> Metrics { get; }
    internal IReadOnlyList<ReportReviewerRejection> TopDeclinedReviewers { get; }
    internal EditorialMonthlyReportSnapshot(int year, int month, DateTimeOffset loadedAt,
        IEnumerable<ReportMonthlyMetric> metrics, IEnumerable<ReportReviewerRejection> reviewers)
    {
        if (year is < 1900 or > 9998 || month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        Year = year; Month = month; LoadedAt = loadedAt;
        Metrics = Array.AsReadOnly(metrics.ToArray()); TopDeclinedReviewers = Array.AsReadOnly(reviewers.Take(30).ToArray());
    }
    internal string PeriodLabel(bool en) => en ? $"Month {Month:00}/{Year}" : $"Tháng {Month:00}/{Year}";
}

internal static partial class EditorialReportService
{
    internal static async Task<EditorialMonthlyReportSnapshot> ReadMonthAsync(NguoiDungService.SelfProfilePin pin, int year, int month, CancellationToken ct)
    {
        if (!Allowed || !pin.IsCurrent) throw new InvalidOperationException("Bạn không có quyền xem báo cáo trong phiên này.");
        if (year is < 1900 or > 9998 || month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));
        var response = await JournalApiClient.GetReadAsync($"/api/desktop-reports/monthly?year={year}&month={month}", ct).ConfigureAwait(false);
        ct.ThrowIfCancellationRequested();
        if (!Allowed || !pin.IsCurrent) throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi. Vui lòng mở lại báo cáo.");
        if (response.StatusCode != 200 || response.Value == null)
            throw new InvalidOperationException(response.Error ?? "Chưa tải được thống kê tháng. Vui lòng làm mới.");
        return ParseMonth(response.Value.Value, year, month);
    }

    internal static EditorialMonthlyReportSnapshot ParseMonth(JsonElement json, int year, int month)
    {
        if (json.ValueKind != JsonValueKind.Object || !json.TryGetProperty("year", out var y) || !y.TryGetInt32(out int actualYear) || actualYear != year
            || !json.TryGetProperty("month", out var m) || !m.TryGetInt32(out int actualMonth) || actualMonth != month
            || !json.TryGetProperty("loadedAt", out var at) || !at.TryGetDateTimeOffset(out var loadedAt)
            || !json.TryGetProperty("metrics", out var metrics) || metrics.ValueKind != JsonValueKind.Array
            || !json.TryGetProperty("topDeclinedReviewers", out var top) || top.ValueKind != JsonValueKind.Array) throw BadSource();
        var list = new List<ReportMonthlyMetric>(); var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in metrics.EnumerateArray())
        {
            string key = Text(item, "key", true), name = Text(item, "name", true), unit = Text(item, "unit", true), definition = Text(item, "definition", true);
            if (!keys.Add(key) || !item.TryGetProperty("count", out var count) || !count.TryGetInt32(out var n) || n < 0) throw BadSource();
            list.Add(new(key, name, n, unit, definition));
        }
        string[] required = ["received", "screening", "decisions", "invitations", "evaluations", "revisions", "proofs", "issues"];
        if (list.Count != required.Length || required.Any(k => !keys.Contains(k))) throw BadSource();
        var rows = new List<ReportReviewerRejection>(); var reviewerIds = new HashSet<int>();
        foreach (var item in top.EnumerateArray())
        {
            if (!item.TryGetProperty("reviewerId", out var id) || !id.TryGetInt32(out int reviewerId) || reviewerId <= 0 || !reviewerIds.Add(reviewerId)
                || !item.TryGetProperty("totalInvitations", out var total) || !total.TryGetInt32(out int t) || t <= 0
                || !item.TryGetProperty("declinedCount", out var declined) || !declined.TryGetInt32(out int n) || n <= 0 || n > t) throw BadSource();
            rows.Add(new(reviewerId, Text(item, "name", true), Text(item, "institution"), t, n, Math.Round(100d * n / t, 1)));
        }
        if (rows.Count > 30) throw BadSource();
        return new(year, month, loadedAt, list, rows);
    }
}
