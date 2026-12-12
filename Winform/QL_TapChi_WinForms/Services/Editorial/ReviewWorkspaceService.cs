using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>Read-only overview. Counts describe returned records, never workflow permissions or verified evaluations.</summary>
public static class ReviewWorkspaceService
{
    private static long _roleGeneration;
    static ReviewWorkspaceService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    public static bool CanOpen => WorkspaceService.CanOpen(WorkspaceSection.PeerReview);
    public static bool IsCurrent(ReviewWorkspaceSnapshot snapshot) => CanOpen
        && snapshot.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && snapshot.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && snapshot.RoleGeneration == Interlocked.Read(ref _roleGeneration);

    public static ReviewWorkspaceResult Read()
    {
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        if (!CanOpen) return new(false, "Vai trò hiện tại không được mở quản lý phản biện.", null);
        try
        {
            var pin = new NguoiDungService.SelfProfilePin();
            long revision = JournalApiClient.CurrentDataRevision;
            using var batch = new JournalApiClient.ReadBatch(() => pin.IsCurrent && role == Interlocked.Read(ref _roleGeneration)
                && revision == JournalApiClient.CurrentDataRevision);
            var paths = new List<string> { "/api/desktop-editorial/articles", "/api/desktop-editorial/assignments" };
            if (ReviewPreparationService.CanOpen) paths.Add("/api/workflows/review-preparation-queue");
            batch.Prefetch(paths);
            var articles = WorkspaceService.GetArticles(WorkspaceSection.EditorOverview);
            if (!articles.Success) return new(false, articles.Error, null);
            // The legacy service removes cancelled rows and infers queue exhaustion; retain the actual read source here.
            var assignments = JournalApiClient.Read<List<PhanCongPhanBien>>("/api/desktop-editorial/assignments");
            if (assignments == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được phân công phản biện.", null);
            WorkflowListService.EnrichArticles(articles.Items.Where(a => !Closed(a.TrangThai)));
            var queue = ReviewPreparationService.GetQueue();
            var value = Project(articles.Items, assignments, TimeZoneHelper.VietnamToday, queue.Success ? queue.Items : []) with
            { ActorId = actor, SessionGeneration = session, RoleGeneration = role, InvitationQueueError = queue.Error };
            return IsCurrent(value) ? new(true, null, value) : new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy tải lại.", null);
        }
        catch (Exception) { return new(false, "Chưa đối chiếu được dữ liệu phản biện. Hãy tải lại.", null); }
    }

    internal static ReviewWorkspaceSnapshot Project(IEnumerable<BaiBao> articles,
        IEnumerable<PhanCongPhanBien> assignments, DateTime today, IReadOnlyList<ReviewPreparationQueueItem>? invitationQueue = null)
    {
        today = today.Date;
        var articleMap = Unique(articles, a => a.MaBaiBao).ToDictionary(a => a.MaBaiBao);
        invitationQueue ??= [];
        var waitingIds = invitationQueue.Select(q=>q.ArticleId).ToHashSet();
        foreach(var queued in invitationQueue.Where(q=>!articleMap.ContainsKey(q.ArticleId)))
            articleMap.Add(queued.ArticleId,new BaiBao{MaBaiBao=queued.ArticleId,TieuDe=queued.Title,TrangThai="Đang phản biện"});
        var source = Unique(assignments, p => p.MaPhanCong).ToArray();
        if (source.Any(p => p.MaBaiBao <= 0 || p.MaNguoiDung <= 0 || p.SoVong <= 0 || !articleMap.ContainsKey(p.MaBaiBao)))
            throw new InvalidOperationException("Assignment identity or article source is incomplete.");
        var rows = source.Select(p =>
        {
            var kind = Classify(p.TrangThai);
            var due = kind == ReviewWorkKind.WaitingResponse ? p.HanPhanHoi
                : kind == ReviewWorkKind.Reviewing ? p.HanHoanThanh : null;
            bool activeArticle = !Closed(articleMap[p.MaBaiBao].TrangThai);
            return new ReviewWorkspaceAssignment(p.MaPhanCong, p.MaBaiBao, p.MaNguoiDung, p.SoVong,
                p.TenPhanBien ?? "", p.DonViPhanBien ?? "", p.TrangThai, kind,
                p.HanPhanHoi, p.HanHoanThanh, due,
                activeArticle && due.HasValue && due.Value.Date < today,
                activeArticle && due.HasValue && due.Value.Date >= today && due.Value.Date <= today.AddDays(3),
                p.CanXuLyHangDoi, p);
        }).ToArray();
        var byArticle = rows.ToLookup(p => p.ArticleId);
        var articleRows = articleMap.Values.Where(a => byArticle.Contains(a.MaBaiBao) || waitingIds.Contains(a.MaBaiBao)
                || WorkspacePolicy.GetArticleStatuses(WorkspaceSection.PeerReview).Contains(a.TrangThai))
            .Select(a =>
            {
                var all = byArticle[a.MaBaiBao].OrderBy(p => p.Round).ThenBy(p => p.AssignmentId).ToArray();
                int? observed = all.Length == 0 ? null : all.Max(p => p.Round);
                var round = all.Where(p => p.Round == observed).ToArray();
                return new ReviewWorkspaceArticle(a.MaBaiBao, $"JST-{a.MaBaiBao:D4}", a.TieuDe ?? "", a.TrangThai,
                    Closed(a.TrangThai), observed, round.Count(p => p.Kind == ReviewWorkKind.WaitingResponse),
                    round.Count(p => p.Kind == ReviewWorkKind.Reviewing), round.Count(p => p.Kind == ReviewWorkKind.Reserve),
                    round.Count(p => p.Kind == ReviewWorkKind.CompletedState), round.Count(p => p.IsOverdue), round.Count(p => p.Kind == ReviewWorkKind.Unknown),
                    round.Any(p => p.QueueAttention), Array.AsReadOnly(all)) { AwaitingInvitation = waitingIds.Contains(a.MaBaiBao) && all.Length == 0 && !Closed(a.TrangThai), UpdatedAt = ArticleRecency.Stamp(a), Work = a.WorkflowState };
            }).OrderBy(a => a.ArticleId).ToArray();
        var reviewers = rows.GroupBy(p => p.ReviewerId).Select(g =>
        {
            var all = g.OrderBy(p => p.ArticleId).ThenBy(p => p.Round).ThenBy(p => p.AssignmentId).ToArray();
            var active = all.Where(p => !Closed(articleMap[p.ArticleId].TrangThai)).ToArray();
            var working = active.Where(p => p.Kind == ReviewWorkKind.Reviewing).ToArray();
            return new ReviewWorkspaceReviewer(g.Key, all.Select(p => p.ReviewerName).FirstOrDefault(n => n.Length > 0) ?? "",
                all.Select(p => p.Affiliation).FirstOrDefault(n => n.Length > 0) ?? "",
                working.Select(p => p.ArticleId).Distinct().Count(), working.Length,
                active.Count(p => p.Kind == ReviewWorkKind.WaitingResponse), active.Count(p => p.Kind == ReviewWorkKind.Reserve),
                active.Count(p => p.IsOverdue), active.Count(p => p.Kind == ReviewWorkKind.Unknown), Array.AsReadOnly(all));
        }).OrderBy(p => p.ReviewerId).ToArray();
        return new(Array.AsReadOnly(articleRows), Array.AsReadOnly(reviewers), today);
    }

    private static IEnumerable<T> Unique<T>(IEnumerable<T> rows, Func<T, int> id)
    {
        foreach (var group in rows.GroupBy(id))
        {
            if (group.Key <= 0 || group.Select(row => JsonSerializer.Serialize(row)).Distinct().Skip(1).Any())
                throw new InvalidOperationException("Conflicting or invalid source identity.");
            yield return group.First();
        }
    }

    private static bool Closed(string status) => status is "Đã xuất bản" or "Published" or "Từ chối" or "Đã từ chối"
        or "Rejected" or "Đã rút" or "Rút bài" or "Withdrawn";

    internal static ReviewWorkKind Classify(string status) => status.Trim() switch
    {
        "Chờ phản hồi" or "Pending" => ReviewWorkKind.WaitingResponse,
        "Đồng ý phản biện" or "Đang đánh giá" or "Đang phản biện" or "Accepted" or "InProgress" => ReviewWorkKind.Reviewing,
        "Trong hàng đợi" or "Queued" => ReviewWorkKind.Reserve,
        "Đã đánh giá" or "Hoàn thành" or "Completed" => ReviewWorkKind.CompletedState,
        "Từ chối phản biện" or "Declined" => ReviewWorkKind.Declined,
        "Đã hủy" or "Cancelled" => ReviewWorkKind.Cancelled,
        _ => ReviewWorkKind.Unknown
    };
}
