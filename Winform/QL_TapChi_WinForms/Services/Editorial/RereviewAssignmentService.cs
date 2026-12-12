using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class RereviewAssignmentService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static RereviewAssignmentService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/rereview-assignment";
    public static bool IsCurrent(RereviewAssignmentSnapshot s) => AuthService.IsLoggedIn && CanOpen && s.WorkRole == WorkRole && s.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static RereviewAssignmentAccess GetPermissions(RereviewAssignmentSnapshot? s) => s != null && IsCurrent(s)
        ? s.Access with { CanPropose = s.Access.CanPropose && WorkRole == "Editor", CanInvite = s.Access.CanInvite && WorkRole == "Editor",
            CanApprove = s.Access.CanApprove && WorkRole == "EIC", CanReturn = s.Access.CanReturn && WorkRole == "EIC" }
        : new(false, false, false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
    public static (bool Supported, string? Error) GetAvailability()
    {
        if (!CanOpen) return (false, "Vai trò hiện tại không được phân công tái phản biện.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung; string? role = WorkRole;
        long session = JournalApiClient.CurrentSessionGeneration, generation = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (role != WorkRole || actor != AuthService.CurrentUser?.MaNguoiDung || session != JournalApiClient.CurrentSessionGeneration || generation != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng tái phản biện.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("rereviewAssignmentVersion", out var v) && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng phân công tái phản biện.");
    }
    private static bool Valid(RereviewAssignmentSnapshot s, int id) => s.ArticleId == id && !string.IsNullOrWhiteSpace(s.Revision)
        && s.Access != null && s.Candidates != null && s.Assignments != null && s.Candidates.All(c => c.ReviewerId > 0)
        && s.Candidates.Select(c => c.ReviewerId).Distinct().Count() == s.Candidates.Count
        && (!s.PackageCurrent || s.PackageId.HasValue && s.DecisionId.HasValue && s.SubmissionId.HasValue && s.SourceReviewRound > 0 && s.TargetReviewRound == s.SourceReviewRound + 1)
        && (s.Plan == null || s.Plan.Package != null && s.Plan.Package.Id == s.PackageId && s.Plan.Package.DecisionId == s.DecisionId && s.Plan.Package.SubmissionId == s.SubmissionId
            && s.Plan.ReviewerIds != null && s.Plan.Assignments != null && s.Plan.ReviewerIds.Count is >= 2 and <= 4 && s.Plan.ReviewerIds.Distinct().Count() == s.Plan.ReviewerIds.Count);
    public static RereviewAssignmentResult Read(int id)
    {
        string? role = WorkRole; if (id <= 0 || role == null) return new(false, "Vai trò không được mở phân công tái phản biện.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var value = JournalApiClient.Read<RereviewAssignmentSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được phân công tái phản biện.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Dữ liệu hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    public static RereviewAssignmentQueueResult GetQueue()
    {
        if (WorkRole != "EIC") return new(false, "Chỉ Tổng biên tập xem danh sách chờ duyệt.", []);
        long roles = Interlocked.Read(ref _roles), session = JournalApiClient.CurrentSessionGeneration; int? actor = AuthService.CurrentUser?.MaNguoiDung;
        var items = JournalApiClient.Read<List<RereviewAssignmentQueueItem>>("/api/workflows/rereview-assignment-queue");
        return items != null && WorkRole == "EIC" && roles == Interlocked.Read(ref _roles) && session == JournalApiClient.CurrentSessionGeneration
            && actor == AuthService.CurrentUser?.MaNguoiDung && items.All(i => i.ArticleId > 0 && i.PlanId != Guid.Empty) && items.Select(i => i.ArticleId).Distinct().Count() == items.Count
            ? new(true, null, items) : new(false, JournalApiClient.LastError ?? "Chưa tải được danh sách chờ duyệt.", []);
    }
    public static Task<RereviewAssignmentResult> ExecuteAsync(RereviewAssignmentSnapshot s, string action, RereviewAssignmentDraft draft, Guid requestId) => SendAsync(s, action, draft, requestId, false);
    internal static Task<RereviewAssignmentResult> RetryAsync(RereviewAssignmentSnapshot s, string action, RereviewAssignmentDraft draft, Guid requestId) => SendAsync(s, action, draft, requestId, true);
    private static async Task<RereviewAssignmentResult> SendAsync(RereviewAssignmentSnapshot s, string action, RereviewAssignmentDraft draft, Guid requestId, bool replay)
    {
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.", null);
        var access = GetPermissions(s);
        bool allowed = action switch { "Propose" => access.CanPropose, "Approve" => access.CanApprove, "Return" => access.CanReturn, "Invite" => access.CanInvite, _ => false };
        if (requestId == Guid.Empty || s.PackageId == null || !replay && !allowed) return new(false, access.BlockReason ?? "Không được thực hiện thao tác này.", null);
        // Only proposal carries editable roster fields. Other actions use the stored, versioned plan.
        var response = await JournalApiClient.PostCommandAsync(Root(s.ArticleId), new { RequestId = requestId, ExpectedRevision = s.Revision,
            WorkRole = s.WorkRole, Action = action, PackageId = s.PackageId, PlanId = s.Plan?.Id,
            ReviewerIds = action == "Propose" ? draft.ReviewerIds.ToArray() : [],
            ResponseDue = action == "Propose" ? draft.ResponseDue.Date : (DateTime?)null,
            CompletionDue = action == "Propose" ? draft.CompletionDue.Date : (DateTime?)null,
            Reason = action is "Propose" or "Return" ? draft.Reason : "" }).ConfigureAwait(false);
        if (response.Value == null) return new(false, response.Error, null, response.OutcomeUncertain, response.ReloadRequired);
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ.", null, true, true);
        try
        {
            var value = response.Value.Value.Deserialize<RereviewAssignmentSnapshot>(Json);
            if (value == null || !Valid(value, s.ArticleId) || value.PackageId != s.PackageId || value.SubmissionId != s.SubmissionId || value.DecisionId != s.DecisionId)
                return new(false, "Chưa xác nhận được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true);
            bool confirmed = action switch {
                "Propose" => value.Plan != null && value.Plan.State is "Approved" or "PendingEic" && value.Plan.ReviewerIds.SequenceEqual(draft.ReviewerIds)
                    && value.Plan.ResponseDue.Date == draft.ResponseDue.Date && value.Plan.CompletionDue.Date == draft.CompletionDue.Date,
                "Approve" => value.Plan?.Id == s.Plan?.Id && value.Plan?.State == "Approved" && value.Plan?.ApprovedBy == s.ActorId,
                "Return" => value.Plan?.Id == s.Plan?.Id && value.Plan?.State == "Returned" && value.Plan?.ReturnReason == draft.Reason.Trim(),
                "Invite" => value.Stage == "Invited" && value.Plan?.Id == s.Plan?.Id && value.Plan?.State == "Invited"
                    && value.Plan.Assignments.Count == value.Plan.ReviewerIds.Count && value.Plan.Assignments.All(a => value.Assignments.Any(p => p.AssignmentId == a.AssignmentId && p.ReviewerId == a.ReviewerId)),
                _ => false };
            if (!confirmed) return new(false, "Kết quả chưa khớp thao tác đã gửi. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true);
            return new(true, null, value with { ActorId = s.ActorId, SessionGeneration = s.SessionGeneration, RoleGeneration = s.RoleGeneration, WorkRole = s.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true); }
    }
}
