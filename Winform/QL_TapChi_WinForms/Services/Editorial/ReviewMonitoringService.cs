using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static partial class ReviewMonitoringService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roleGeneration;
    static ReviewMonitoringService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    private static string? WorkRole => AuthService.CurrentWorkRole switch {
        JournalWorkRole.Editor when WorkspaceService.CanOpen(WorkspaceSection.PeerReview) => "Editor",
        JournalWorkRole.EditorInChief when WorkspaceService.CanOpen(WorkspaceSection.Decisions) => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int articleId) => $"/api/workflows/article/{articleId}/review-monitoring";
    public static bool IsCurrent(ReviewMonitoringSnapshot snapshot) => WorkRole != null && snapshot.WorkRole == WorkRole
        && snapshot.ActorId == AuthService.CurrentUser?.MaNguoiDung && snapshot.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && snapshot.RoleGeneration == Interlocked.Read(ref _roleGeneration);
    public static ReviewMonitoringAccess GetPermissions(ReviewMonitoringSnapshot? snapshot) => snapshot != null && IsCurrent(snapshot)
        ? snapshot.Access with { CanManage = snapshot.Access.CanManage && WorkRole == "Editor" }
        : new(false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại hồ sơ.");
    public static ReviewAssignmentAccess GetAssignmentPermissions(ReviewMonitoringSnapshot? snapshot, int assignmentId)
    {
        if (!GetPermissions(snapshot).CanManage) return new(false, false, false, false, GetPermissions(snapshot).BlockReason);
        return snapshot!.Assignments.SingleOrDefault(p => p.AssignmentId == assignmentId)?.Access
            ?? new(false, false, false, false, "Phân công không thuộc hồ sơ hiện tại.");
    }

    public static ReviewMonitoringResult Read(int articleId)
    {
        string? workRole = WorkRole;
        if (articleId <= 0 || workRole == null) return new(false, "Vai trò hiện tại không được theo dõi phản biện.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        var value = JournalApiClient.Read<ReviewMonitoringSnapshot>(Root(articleId) + "?workRole=" + workRole);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Không tải được tiến độ phản biện.", null);
        var scoped = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = role, WorkRole = workRole };
        return Valid(scoped, articleId) && IsCurrent(scoped) ? new(true, null, scoped)
            : new(false, "Dữ liệu hoặc thông tin đăng nhập đã thay đổi. Hãy tải lại.", null);
    }

    private static bool Valid(ReviewMonitoringSnapshot value, int articleId) => value.ArticleId == articleId && value.Round > 0
        && !string.IsNullOrWhiteSpace(value.Revision) && value.Access != null && value.Assignments != null && value.Events != null
        && value.Stage is "ReadOnly" or "Paused" or "IncompleteEvaluation" or "ReviewsReady" or "NeedsReviewer" or "Reviewing" or "WaitingResponses" or "SupplementalReview"
        && value.Assignments.All(p => p != null && p.AssignmentId > 0 && p.ReviewerId > 0 && p.Access != null
            && p.HasEvaluation == p.EvaluationId.HasValue && (!p.EvaluationId.HasValue || p.EvaluationId > 0))
        && value.Assignments.Select(p => p.AssignmentId).Distinct().Count() == value.Assignments.Count
        && value.WaitingCount == value.Assignments.Count(p => p.Status == "Chờ phản hồi")
        && value.AcceptedCount == value.Assignments.Count(p => p.Status is "Đồng ý phản biện" or "Đang đánh giá" || p.Status == "Đã đánh giá" && p.HasEvaluation)
        && value.CompletedCount == value.Assignments.Count(p => p.Status == "Đã đánh giá" && p.HasEvaluation)
        && value.ReserveCount >= 0 && value.ReserveCount <= value.Assignments.Count(p => p.Status == "Trong hàng đợi")
        && value.Events.All(e => e != null && e.Id != Guid.Empty && value.Assignments.Any(p => p.AssignmentId == e.AssignmentId));

    public static Task<ReviewMonitoringResult> ExecuteAsync(ReviewMonitoringSnapshot snapshot, int assignmentId,
        string action, ReviewMonitoringDraft draft, Guid requestId) => ExecuteCoreAsync(snapshot, assignmentId, action, draft, requestId, replay: false);

    internal static Task<ReviewMonitoringResult> RetryAsync(ReviewMonitoringSnapshot snapshot, int assignmentId,
        string action, ReviewMonitoringDraft draft, Guid requestId) => ExecuteCoreAsync(snapshot, assignmentId, action, draft, requestId, replay: true);

    private static async Task<ReviewMonitoringResult> ExecuteCoreAsync(ReviewMonitoringSnapshot snapshot, int assignmentId,
        string action, ReviewMonitoringDraft draft, Guid requestId, bool replay)
    {
        if (!GetPermissions(snapshot).CanManage || requestId == Guid.Empty) return new(false, "Không có quyền thao tác hoặc thông tin đăng nhập đã thay đổi.", null);
        var access = GetAssignmentPermissions(snapshot, assignmentId);
        bool allowed = action switch { "Remind" => access.CanRemind, "ExtendResponse" => access.CanExtendResponse,
            "ExtendReview" => access.CanExtendReview, "ReplaceWithReserve" => access.CanReplaceWithReserve, _ => false };
        if (!allowed) return new(false, access.BlockReason ?? "Phân công không cho phép thao tác này. Hãy tải lại tiến độ.", null);
        string reason = draft.Reason?.Trim() ?? "";
        if (reason.Length > 2000 || action != "Remind" && reason.Length < 10) return new(false, "Nêu lý do từ 10 đến 2000 ký tự.", null);
        var item = snapshot.Assignments.Single(p => p.AssignmentId == assignmentId);
        var today = TimeZoneHelper.VietnamToday;
        // An exact replay may cross midnight. Let the endpoint recover its recorded receipt
        // before validating dates against the new day; do not edit or replace this command.
        if (!replay && action is ("ExtendResponse" or "ExtendReview"))
        {
            if (!draft.CompletionDue.HasValue || draft.CompletionDue.Value.Date <= today || draft.CompletionDue.Value.Date > today.AddDays(365))
                return new(false, "Hạn nộp phải sau hôm nay và trong 365 ngày.", null);
            DateTime? response = action == "ExtendResponse" ? draft.ResponseDue : item.ResponseDue;
            if (action == "ExtendResponse" && (!response.HasValue || response.Value.Date <= today || response.Value.Date > today.AddDays(180)
                || item.ResponseDue.HasValue && response.Value.Date <= item.ResponseDue.Value.Date
                || item.CompletionDue.HasValue && draft.CompletionDue.Value.Date < item.CompletionDue.Value.Date))
                return new(false, "Hạn trả lời phải muộn hơn hạn cũ, sau hôm nay; không rút ngắn hạn nộp.", null);
            if (action == "ExtendReview" && item.CompletionDue.HasValue && draft.CompletionDue.Value.Date <= item.CompletionDue.Value.Date)
                return new(false, "Hạn nộp mới phải muộn hơn hạn cũ.", null);
            if (response.HasValue && draft.CompletionDue.Value.Date < response.Value.Date.AddDays(3))
                return new(false, "Hạn nộp phải sau hạn trả lời ít nhất 3 ngày.", null);
        }
        var commandResponse = await JournalApiClient.PostCommandAsync(Root(snapshot.ArticleId), new {
            RequestId = requestId, ExpectedRevision = snapshot.Revision, WorkRole = "Editor", Action = action,
            AssignmentId = assignmentId,
            ResponseDue = draft.ResponseDue?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            CompletionDue = draft.CompletionDue?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Reason = reason }).ConfigureAwait(false);
        if (commandResponse.Value == null) return new(false, commandResponse.Error, null, commandResponse.OutcomeUncertain, commandResponse.ReloadRequired);
        if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Hãy tải lại để kiểm tra kết quả.", null, true, true);
        try
        {
            var value = commandResponse.Value.Value.Deserialize<ReviewMonitoringSnapshot>(Json);
            if (value == null || !Valid(value, snapshot.ArticleId)) return new(false, "Chưa đọc được kết quả thao tác. Vui lòng thử lại.", null, true);
            return new(true, null, value with { ActorId = snapshot.ActorId, SessionGeneration = snapshot.SessionGeneration,
                RoleGeneration = snapshot.RoleGeneration, WorkRole = snapshot.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả thao tác. Vui lòng thử lại.", null, true); }
    }
}
