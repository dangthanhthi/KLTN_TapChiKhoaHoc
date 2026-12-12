using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

internal sealed record ReportArticle(int Id, string Title, string Author, string Category, string Status,
    string Issue, string Doi, DateTime? Received);
internal sealed record ReportCount(string Name, int Count);
internal sealed record ReportReviewerRejection(int ReviewerId, string Name, string Institution, int TotalInvitations, int DeclinedCount, double DeclineRate);
internal sealed class EditorialReportSnapshot
{
    internal ReadOnlyCollection<ReportArticle> Articles { get; }
    internal ReadOnlyCollection<ReportCount> Statuses { get; }
    internal ReadOnlyCollection<ReportCount> Categories { get; }
    internal ReadOnlyCollection<ReportReviewerRejection> TopDeclinedReviewers { get; }
    internal DateTimeOffset LoadedAt { get; }
    internal bool ReviewerStatisticsAvailable { get; private set; } = true;
    internal EditorialReportSnapshot WithReviewerAvailability(bool available) { ReviewerStatisticsAvailable = available; return this; }
    internal EditorialReportSnapshot(IEnumerable<ReportArticle> articles, DateTimeOffset loadedAt)
        : this(articles, Array.Empty<ReportReviewerRejection>(), loadedAt)
    {
    }
    internal EditorialReportSnapshot(IEnumerable<ReportArticle> articles, IEnumerable<ReportReviewerRejection> topReviewers, DateTimeOffset loadedAt)
    {
        Articles = Array.AsReadOnly(articles.OrderBy(a => a.Id).ToArray());
        LoadedAt = loadedAt;
        Statuses = Group(a => a.Status);
        Categories = Group(a => a.Category);
        TopDeclinedReviewers = Array.AsReadOnly(topReviewers.ToArray());
    }
    private ReadOnlyCollection<ReportCount> Group(Func<ReportArticle, string> key) =>
        Array.AsReadOnly(Articles.GroupBy(key).Select(g => new ReportCount(g.Key, g.Count()))
            .OrderByDescending(g => g.Count).ThenBy(g => g.Name, StringComparer.Ordinal).ToArray());
}

internal static partial class EditorialReportService
{
    internal static bool Allowed => AuthService.IsLoggedIn && WorkspaceService.CanOpen(WorkspaceSection.Reports);
    internal static async Task<EditorialReportSnapshot> ReadAsync(NguoiDungService.SelfProfilePin pin, CancellationToken cancellationToken)
    {
        if (!Allowed || !pin.IsCurrent) throw new InvalidOperationException("Bạn không có quyền xem báo cáo trong phiên này.");
        var response = await JournalApiClient.GetReadAsync("/api/desktop-editorial/articles", cancellationToken).ConfigureAwait(false);
        if (!Allowed || !pin.IsCurrent) throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi. Vui lòng mở lại báo cáo.");
        if (response.StatusCode != 200 || response.Value == null)
            throw new InvalidOperationException(response.Error ?? "Chưa tải được báo cáo. Mở lại báo cáo để thử lại.");

        List<ReportReviewerRejection> topReviewers = new();
        bool reviewersAvailable = false;
        try
        {
            var assignResponse = await JournalApiClient.GetReadAsync("/api/desktop-editorial/assignments", cancellationToken).ConfigureAwait(false);
            if (assignResponse.StatusCode == 200 && assignResponse.Value != null)
            {
                topReviewers = ParseReviewers(assignResponse.Value.Value);
                reviewersAvailable = true;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch
        {
            // Dự phòng an toàn nếu endpoint phân công chưa sẵn sàng hoặc môi trường kiểm thử không mock
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (!Allowed || !pin.IsCurrent) throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi. Vui lòng mở lại báo cáo.");
        return Parse(response.Value.Value, topReviewers, DateTimeOffset.Now).WithReviewerAvailability(reviewersAvailable);
    }

    internal static EditorialReportSnapshot Parse(JsonElement json, DateTimeOffset loadedAt) =>
        Parse(json, Array.Empty<ReportReviewerRejection>(), loadedAt);

    internal static EditorialReportSnapshot Parse(JsonElement json, IEnumerable<ReportReviewerRejection> topReviewers, DateTimeOffset loadedAt)
    {
        if (json.ValueKind != JsonValueKind.Array) throw BadSource();
        var rows = new List<ReportArticle>();
        var ids = new HashSet<int>();
        foreach (var item in json.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("maBaiBao", out var id)
                || !id.TryGetInt32(out int number) || number <= 0 || !ids.Add(number)) throw BadSource();
            string title = Text(item, "tieuDe", true), status = Text(item, "trangThai", true);
            string category = Text(item, "tenChuyenNganh");
            DateTime? received = null;
            if (item.TryGetProperty("ngayGui", out var date) && date.ValueKind != JsonValueKind.Null)
            {
                if (date.ValueKind != JsonValueKind.String || !DateTime.TryParse(date.GetString(), CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var parsed) || parsed.Year < 1900) throw BadSource();
                received = parsed;
            }
            rows.Add(new(number, title, Text(item, "tenTacGia"), category.Length == 0 ? "Chưa ghi nhận chuyên ngành" : category,
                status, Text(item, "tenSoTapChi"), Text(item, "maDOI"), received));
        }
        return new(rows, topReviewers, loadedAt);
    }

    internal static List<ReportReviewerRejection> ParseReviewers(JsonElement json)
    {
        if (json.ValueKind != JsonValueKind.Array) throw BadSource();
        var list = new List<(int Id, string Name, string Institution, string Status, string? KienNghi)>();
        foreach (var item in json.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            int id = 0;
            if (item.TryGetProperty("maNguoiDung", out var idProp) && idProp.TryGetInt32(out var parsedId))
                id = parsedId;
            string name = Text(item, "tenPhanBien");
            string inst = Text(item, "donViPhanBien");
            string status = Text(item, "trangThai");
            string kienNghi = Text(item, "kienNghi");
            if (status is "Trong hàng đợi" or "Dự phòng") continue;
            bool hasResponseDeadline = item.TryGetProperty("hanPhanHoi", out var deadline) && deadline.ValueKind == JsonValueKind.String;
            if (!hasResponseDeadline && status is not ("Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá" or "Đã đánh giá" or "Từ chối phản biện" or "Từ chối" or "Declined")) continue;
            if (string.IsNullOrWhiteSpace(name)) continue;
            list.Add((id, name, inst, status, kienNghi));
        }

        return list.GroupBy(x => x.Id > 0 ? "id:" + x.Id.ToString(CultureInfo.InvariantCulture) : "name:" + x.Name + "|" + x.Institution)
            .Select(g =>
            {
                int total = g.Count();
                int declined = g.Count(x => IsDeclined(x.Status, x.KienNghi));
                string inst = g.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.Institution)).Institution ?? "";
                double rate = total > 0 ? Math.Round((double)declined / total * 100.0, 1) : 0;
                return new ReportReviewerRejection(g.First().Id, g.First().Name, inst, total, declined, rate);
            })
            .Where(r => r.DeclinedCount > 0)
            .OrderByDescending(r => r.DeclinedCount)
            .ThenByDescending(r => r.DeclineRate)
            .ThenBy(r => r.Name, StringComparer.Ordinal)
            .Take(30)
            .ToList();
    }

    private static bool IsDeclined(string status, string? kienNghi)
    {
        if (string.Equals(status, "Từ chối phản biện", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "Từ chối", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "Declined", StringComparison.OrdinalIgnoreCase))
            return true;

        // A recommendation to reject a paper is not declining the reviewer invitation.
        return false;
    }
    private static string Text(JsonElement item, string key, bool required = false)
    {
        if (!item.TryGetProperty(key, out var value) || value.ValueKind == JsonValueKind.Null)
        { if (required) throw BadSource(); return ""; }
        if (value.ValueKind != JsonValueKind.String) throw BadSource();
        string text = value.GetString() ?? "";
        if (required && string.IsNullOrWhiteSpace(text)) throw BadSource();
        return text;
    }
    private static InvalidOperationException BadSource() => new("Dữ liệu báo cáo chưa đầy đủ hoặc bị trùng. Hãy tải lại; nếu vẫn lỗi, liên hệ quản trị viên.");
}
