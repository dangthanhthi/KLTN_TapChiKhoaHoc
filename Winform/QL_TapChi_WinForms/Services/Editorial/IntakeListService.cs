using QL_TapChi_WinForms.Models;
using System.Globalization;

namespace QL_TapChi_WinForms.Services;

/// <summary>Read-only intake projection. All filters and counters use one role-scoped snapshot.</summary>
public static class IntakeListService
{
    public static bool CanOpen => WorkspaceService.CanOpen(WorkspaceSection.Intake);

    public static IntakeGroup? GetGroupForStatus(string? status) =>
        status != null && WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Intake).Contains(status)
            ? status == "Chờ sửa hình thức" ? IntakeGroup.WaitingAuthor : IntakeGroup.NeedsAction
            : null;

    public static IntakeGroup GetGroup(string? status, string? screeningStage)
    {
        if (status == "Chờ sửa hình thức" || screeningStage is "PendingEic" or "HeldForVerification")
            return IntakeGroup.WaitingAuthor;
        return IntakeGroup.NeedsAction;
    }

    public static bool IsCurrent(IntakeListSnapshot snapshot) => CanOpen
        && snapshot.UserId == AuthService.CurrentUser?.MaNguoiDung
        && snapshot.SessionGeneration == JournalApiClient.CurrentSessionGeneration;

    public static IntakeListSnapshot Load()
    {
        int? userId = AuthService.CurrentUser?.MaNguoiDung;
        long generation = JournalApiClient.CurrentSessionGeneration;
        IntakeListSnapshot Failed(string error) => new(Array.Empty<IntakeArticle>(),
            Array.Empty<IntakeCategory>(), userId, generation, error);

        if (!CanOpen) return Failed("Vai trò hiện tại không được mở Bản thảo và Sơ duyệt.");
        var articles = WorkspaceService.GetArticles(WorkspaceSection.Intake);
        if (!articles.Success) return Failed(articles.Error!);
        if (!CanOpen || userId != AuthService.CurrentUser?.MaNguoiDung
            || generation != JournalApiClient.CurrentSessionGeneration)
            return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại dữ liệu.");

        var categories = WorkspaceService.GetCategories();
        if (!categories.Success) return Failed(categories.Error!);
        if (!CanOpen || userId != AuthService.CurrentUser?.MaNguoiDung
            || generation != JournalApiClient.CurrentSessionGeneration)
            return Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại dữ liệu.");

        WorkflowListService.EnrichArticles(articles.Items);
        var categoryNames = categories.Items.Where(c => c.MaChuyenNganh > 0)
            .GroupBy(c => c.MaChuyenNganh).ToDictionary(g => g.Key, g => g.First().TenChuyenNganh);
        var records = articles.Items.Where(a => a.MaBaiBao > 0)
            .Select(a => new IntakeArticle(a.MaBaiBao, a.TieuDe ?? "", a.TenTacGia ?? "",
                a.MaChuyenNganh, !string.IsNullOrWhiteSpace(a.TenChuyenNganh) ? a.TenChuyenNganh
                    : categoryNames.GetValueOrDefault(a.MaChuyenNganh, ""),
                a.HasReceivedDate && a.NgayGui != default ? a.NgayGui : null, a.TrangThai,
                GetGroup(a.TrangThai, a.ScreeningStage), a.ScreeningStage, a.WorkflowState));
        return new(records, categoryNames.Select(c => new IntakeCategory(c.Key, c.Value)), userId, generation);
    }

    public static IntakeListResult Select(IntakeListSnapshot snapshot, IntakeListFilter filter, string? language = null)
    {
        bool en = language == "en";
        IntakeListResult Failed(string error) => new(Array.Empty<IntakeListItem>(), null, null, error);
        if (!IsCurrent(snapshot)) return Failed(en ? "Session or role changed. Reload the list."
            : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại danh sách.");
        if (!snapshot.Success) return Failed(snapshot.Error!);
        if (!Enum.IsDefined(filter.Group) || !Enum.IsDefined(filter.SortBy) || filter.CategoryId is <= 0)
            return Failed(en ? "Invalid intake filter." : "Bộ lọc sơ duyệt không hợp lệ.");
        if (filter.ReceivedFrom?.Date > filter.ReceivedTo?.Date)
            return Failed(en ? "The start date must not be after the end date."
                : "Ngày bắt đầu không được sau ngày kết thúc.");

        string search = filter.Search?.Trim() ?? "";
        var filtered = snapshot.Articles.Where(a =>
            (search.Length == 0 || a.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                || a.Author.Contains(search, StringComparison.OrdinalIgnoreCase)
                || $"JST-{a.Id:D4}".Contains(search, StringComparison.OrdinalIgnoreCase)
                || a.Id.ToString() == search)
            && (!filter.CategoryId.HasValue || a.FieldId == filter.CategoryId)
            && (!filter.ReceivedFrom.HasValue || a.ReceivedAt >= filter.ReceivedFrom.Value.Date)
            && (!filter.ReceivedTo.HasValue || a.ReceivedAt?.Date <= filter.ReceivedTo.Value.Date)).ToArray();

        var rows = filtered.Where(a => a.Group == filter.Group)
            .Select(a => new IntakeListItem(a.Id, $"JST-{a.Id:D4}", a.Title, a.Author,
                a.FieldId, a.Field, a.ReceivedAt, a.ScreeningStage switch
                {
                    "PendingEic" => en ? "Awaiting Editor-in-Chief" : "Chờ Tổng biên tập",
                    "HeldForVerification" => en ? "Held for verification" : "Chờ xác minh",
                    _ => TranslateStatus(a.Status, en)
                },
                a.Work is { Cases.Count: > 0 } ? WorkflowListText.Describe(a.Work, en) :
                a.ScreeningStage is "PendingEic" or "HeldForVerification"
                    ? en ? "Await Editor-in-Chief decision" : "Theo dõi Tổng biên tập xử lý"
                    : a.Group == IntakeGroup.WaitingAuthor
                    ? en ? "Follow up author supplement" : "Theo dõi tác giả bổ sung"
                    : a.Status == "Đang sơ duyệt"
                        ? en ? "Continue screening" : "Tiếp tục kiểm tra hồ sơ"
                        : en ? "Check manuscript" : "Kiểm tra hồ sơ",
                a.Group, a.Work, a.ScreeningStage));
        var text = StringComparer.Create(CultureInfo.GetCultureInfo(en ? "en-US" : "vi-VN"), ignoreCase: true);
        IOrderedEnumerable<IntakeListItem> ordered;
        if (filter.SortBy == IntakeSortField.ReceivedAt)
        {
            // Preserve time when ordering submissions made on the same day.
            // Unknown dates stay last in both directions, without inventing a received date.
            var dated = rows.OrderBy(a => !a.ReceivedAt.HasValue);
            ordered = filter.SortDescending ? dated.ThenByDescending(a => a.ReceivedAt) : dated.ThenBy(a => a.ReceivedAt);
        }
        else if (filter.SortBy == IntakeSortField.ArticleCode)
            ordered = filter.SortDescending ? rows.OrderByDescending(a => a.ArticleId) : rows.OrderBy(a => a.ArticleId);
        else
        {
            string Key(IntakeListItem item) => filter.SortBy switch
            {
                IntakeSortField.Title => item.Title, IntakeSortField.Author => item.Author,
                IntakeSortField.Field => item.Field, IntakeSortField.StatusText => item.StatusText,
                IntakeSortField.NextActionText => item.NextActionText, _ => ""
            };
            ordered = filter.SortDescending ? rows.OrderByDescending(Key, text) : rows.OrderBy(Key, text);
        }
        return new(filter.SortDescending ? ordered.ThenByDescending(a => a.ArticleId) : ordered.ThenBy(a => a.ArticleId), filtered.Count(a => a.Group == IntakeGroup.NeedsAction),
            filtered.Count(a => a.Group == IntakeGroup.WaitingAuthor));
    }

    private static string TranslateStatus(string status, bool en) => !en ? status : status switch
    {
        "Chờ sơ duyệt" => "Awaiting screening",
        "Đang sơ duyệt" => "Screening in progress",
        "Chờ sửa hình thức" => "Awaiting format revision",
        _ => status
    };
}
