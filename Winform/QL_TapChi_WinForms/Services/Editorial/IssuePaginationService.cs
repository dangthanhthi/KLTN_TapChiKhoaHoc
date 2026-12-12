using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;
public static class IssuePaginationService
{
    public static async Task<IssuePaginationResult> PreviewAsync(IssuePreparationSnapshot snapshot,
        IReadOnlyList<IssuePreparationRow> rows, int startPage)
    {
        if (!IssuePreparationService.GetPermissions(snapshot).CanSave)
            return new(false, "Hồ sơ hoặc vai trò không cho phép phân trang. Tải lại hồ sơ.", null);
        var frozen = rows.ToArray();
        if (frozen.Length is < 1 or > 200 || frozen.Select(r => r.ArticleId).Distinct().Count() != frozen.Length
            || startPage is < 1 or > 1000000)
            return new(false, "Chọn từ 1 đến 200 bài không trùng nhau và nhập trang bắt đầu hợp lệ.", null);
        foreach (var row in frozen)
        {
            var candidate = snapshot.Candidates.SingleOrDefault(c => c.ArticleId == row.ArticleId);
            if (candidate?.CanSelect != true || candidate.EvidenceRevision != row.EvidenceRevision)
                return new(false, candidate?.UnavailableReason ?? "Nguồn bài đã thay đổi. Tải lại hồ sơ.", null);
        }
        string ids = string.Join(',', frozen.Select(r => r.ArticleId));
        var response = await JournalApiClient.GetReadAsync($"/api/workflows/issue/{snapshot.IssueId}/pagination-preview?workRole=Editor&expectedRevision={Uri.EscapeDataString(snapshot.Revision)}&startPage={startPage}&ids={ids}");
        if (!IssuePreparationService.IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập hoặc vai trò đã thay đổi.", null);
        if (response.Value == null) return new(false, response.Error ?? "Chưa xem trước được phân trang.", null);
        try
        {
            var preview = response.Value.Value.Deserialize<IssuePaginationPreview>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if (preview == null || preview.IssueId != snapshot.IssueId || preview.Revision != snapshot.Revision
                || preview.StartPage != startPage || preview.Rows == null || preview.Rows.Count != frozen.Length)
                return new(false, "Dữ liệu xem trước không khớp hồ sơ. Tải lại trước khi phân trang.", null);
            int next = startPage;
            for (int n = 0; n < frozen.Length; n++)
            {
                var line = preview.Rows[n]; var old = frozen[n]; var candidate = snapshot.Candidates.Single(c => c.ArticleId == old.ArticleId);
                if (line.ArticleId != old.ArticleId || line.EvidenceRevision != old.EvidenceRevision || line.PdfHash != candidate.PdfHash
                    || line.PdfPageCount is < 1 or > 10000 || line.StartPage != next || line.EndPage > 1000000
                    || (long)line.EndPage != (long)line.StartPage + line.PdfPageCount - 1)
                    return new(false, "Khoảng trang hoặc phiên bản PDF xem trước không hợp lệ.", null);
                next = line.EndPage + 1;
            }
            if (preview.TotalPages != next - startPage) return new(false, "Tổng số trang xem trước không khớp.", null);
            // Compare against the user's unsaved draft, not only the ranges already stored on the server.
            preview = preview with { Rows = preview.Rows.Select((line, n) => line with
                { PreviousStartPage = frozen[n].StartPage, PreviousEndPage = frozen[n].EndPage }).ToArray() };
            return new(true, null, preview);
        }
        catch (JsonException) { return new(false, "Chưa đọc được dữ liệu xem trước phân trang.", null); }
    }
}
