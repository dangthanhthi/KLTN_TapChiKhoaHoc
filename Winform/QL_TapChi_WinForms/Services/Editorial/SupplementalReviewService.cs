using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class SupplementalReviewService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static SupplementalReviewService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/supplemental-review";
    public static bool IsCurrent(SupplementalReviewSnapshot s) => CanOpen && s.WorkRole == WorkRole && s.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static SupplementalReviewAccess GetPermissions(SupplementalReviewSnapshot? s) => s != null && IsCurrent(s)
        ? s.Access with { CanPropose = s.Access.CanPropose && WorkRole == "Editor", CanInvite = s.Access.CanInvite && WorkRole == "Editor",
            CanApprove = s.Access.CanApprove && WorkRole == "EIC", CanReturn = s.Access.CanReturn && WorkRole == "EIC", CanCancel = s.Access.CanCancel && WorkRole == "EIC" }
        : new(false, false, false, false, false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
    public static (bool Supported, string? Error) GetAvailability()
    {
        if (!CanOpen) return (false, "Vai trò không được xử lý phản biện bổ sung.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung; string? role = WorkRole;
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (actor != AuthService.CurrentUser?.MaNguoiDung || role != WorkRole || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng phản biện bổ sung.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("supplementalReviewVersion", out var v) && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng phản biện bổ sung.");
    }
    private static bool ValidBasis(SupplementalReviewBasis? b, int id) => b != null && b.ArticleId == id && b.ProposalId != Guid.Empty && b.Round > 0
        && b.SourceFileId > 0 && !string.IsNullOrWhiteSpace(b.SourceHash) && b.SourceReviews != null && b.Files != null
        && b.Files.Count is >= 1 and <= 2 && b.Files.All(f => f!=null&&!string.IsNullOrWhiteSpace(f.Key) && !string.IsNullOrWhiteSpace(f.Hash))
        && b.Files.Count(f => f.Kind == "Manuscript") == 1
        && b.Files.Select(f => f.Key).Distinct().Count() == b.Files.Count
        && b.SourceReviews.All(r=>r!=null&&r.AssignmentId>0&&r.EvaluationId>0&&r.ReviewerId>0)
        && b.SourceReviews.Select(r=>r.AssignmentId).Distinct().Count()==b.SourceReviews.Count
        && b.SourceReviews.Select(r=>r.EvaluationId).Distinct().Count()==b.SourceReviews.Count
        && b.SourceReviews.Select(r=>r.ReviewerId).Distinct().Count()==b.SourceReviews.Count;
    private static bool Valid(SupplementalReviewSnapshot s, int id) => s.ArticleId == id && !string.IsNullOrWhiteSpace(s.Revision)
        && s.Access != null && s.Candidates != null && s.History != null && s.Candidates.All(c=>c!=null&&c.ReviewerId>0&&c.ActiveWorkload>=0)&&s.Candidates.Select(c => c.ReviewerId).Distinct().Count() == s.Candidates.Count
        && (s.Basis == null || ValidBasis(s.Basis, id))
        && (s.Plan == null || s.Plan.Id != Guid.Empty && s.Plan.Draft != null && ValidBasis(s.Plan.Basis, id) && s.Basis?.ProposalId == s.Plan.Basis.ProposalId)
        && s.History.All(p => p != null && p.Id != Guid.Empty && p.Draft != null && ValidBasis(p.Basis, id))
        && (s.Assignment==null||s.Plan!=null&&s.Assignment.AssignmentId>0&&s.Plan.AssignmentId==s.Assignment.AssignmentId&&s.Plan.Draft.ReviewerId==s.Assignment.ReviewerId);
    public static SupplementalReviewResult Read(int id)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở hồ sơ.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, null);
        var value = JournalApiClient.Read<SupplementalReviewSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hồ sơ phản biện bổ sung.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    public static SupplementalReviewQueueResult GetQueue()
    {
        if (WorkRole != "EIC") return new(false, "Chỉ Tổng biên tập xem hàng đợi duyệt.", []);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, []);
        var items = JournalApiClient.Read<List<SupplementalReviewQueueItem>>("/api/workflows/supplemental-review-queue");
        return items != null && WorkRole == "EIC" && actor == AuthService.CurrentUser?.MaNguoiDung && session == JournalApiClient.CurrentSessionGeneration
            && roles == Interlocked.Read(ref _roles) && items.All(i => i.ArticleId > 0 && i.PlanId != Guid.Empty && i.Round > 0)
            && items.Select(i => i.ArticleId).Distinct().Count() == items.Count
            ? new(true, null, items) : new(false, JournalApiClient.LastError ?? "Chưa tải được hàng đợi.", []);
    }
    public static Task<SupplementalReviewResult> ExecuteAsync(SupplementalReviewSnapshot s, string action, SupplementalReviewDraft? draft, string reason, Guid requestId)
        => SendAsync(s, action, draft, reason, requestId, false);
    internal static Task<SupplementalReviewResult> RetryAsync(SupplementalReviewSnapshot s, string action, SupplementalReviewDraft? draft, string reason, Guid requestId)
        => SendAsync(s, action, draft, reason, requestId, true);
    private static async Task<SupplementalReviewResult> SendAsync(SupplementalReviewSnapshot s, string action, SupplementalReviewDraft? draft, string reason, Guid requestId, bool replay)
    {
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.", null);
        var a = GetPermissions(s);
        bool allowed = action switch { "Propose" => a.CanPropose, "Approve" => a.CanApprove, "Return" => a.CanReturn, "Invite" => a.CanInvite, "Cancel" => a.CanCancel, _ => false };
        if (requestId == Guid.Empty || s.Basis == null || !replay && !allowed) return new(false, a.BlockReason ?? "Không được thực hiện thao tác này.", null);
        if (action != "Propose" && draft != null || action is "Propose" or "Invite" && !string.IsNullOrWhiteSpace(reason))
            return new(false, "Nội dung gửi không đúng thao tác. Hãy tải lại hồ sơ.", null);
        var response = await JournalApiClient.PostCommandAsync(Root(s.ArticleId), new { RequestId = requestId, ExpectedRevision = s.Revision,
            WorkRole = s.WorkRole, Action = action, ProposalId = s.Basis.ProposalId, PlanId = s.Plan?.Id, Draft = draft, Reason = reason }).ConfigureAwait(false);
        if (response.Value == null) return new(false, response.Error, null, response.OutcomeUncertain, response.ReloadRequired);
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ để đối chiếu.", null, true, true);
        try
        {
            var value = response.Value.Value.Deserialize<SupplementalReviewSnapshot>(Json);
            var p = value?.Plan;
            bool confirmed = value != null && Valid(value, s.ArticleId) && p != null && p.Basis.ProposalId == s.Basis.ProposalId
                && p.Basis.Round == s.Basis.Round && p.Basis.SourceFileId == s.Basis.SourceFileId;
            if (confirmed) confirmed = action switch {
                "Propose" => draft != null && p!.State == "PendingEic" && p.EditorId == s.ActorId
                    && p.Draft == draft with { Reason = draft.Reason.Trim(), Scope = draft.Scope.Trim(), ResponseDue = draft.ResponseDue.Date, CompletionDue = draft.CompletionDue.Date },
                "Approve" => p!.Id == s.Plan?.Id && p.State == "Approved" && p.ApprovedBy == s.ActorId && p.ApprovalReason == reason.Trim(),
                "Return" => p!.Id == s.Plan?.Id && p.State == "Returned" && p.ReturnReason == reason.Trim(),
                "Cancel" => p!.Id == s.Plan?.Id && p.State == "Cancelled" && p.CancellationReason == reason.Trim(),
                "Invite" => p!.Id == s.Plan?.Id && p.State == "Invited" && p.AssignmentId > 0 && value!.Assignment?.AssignmentId == p.AssignmentId
                    && value.Assignment.ReviewerId == s.Plan?.Draft.ReviewerId && value.Assignment.Status == "Chờ phản hồi", _ => false };
            if (!confirmed) return new(false, "Kết quả chưa khớp thao tác đã gửi. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true);
            return new(true, null, value! with { ActorId = s.ActorId, SessionGeneration = s.SessionGeneration, RoleGeneration = s.RoleGeneration, WorkRole = s.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true); }
    }
    public static async Task<ScreeningDownloadResult> DownloadAsync(SupplementalReviewSnapshot s, string key, string target, bool overwrite = false)
    {
        if (!GetPermissions(s).CanDownloadFile || s.Basis?.Files.Any(f => f.Key == key) != true) return new(false, "File không thuộc hồ sơ đang xem.");
        string? temp = null;
        try
        {
            string path = Path.GetFullPath(target); string directory = Path.GetDirectoryName(path)!;
            if (!Directory.Exists(directory) || !overwrite && File.Exists(path)) return new(false, "Kiểm tra thư mục hoặc chọn tên file khác.");
            temp = Path.Combine(directory, ".jst-supplemental-" + Guid.NewGuid().ToString("N") + ".partial");
            if (!await JournalApiClient.DownloadFileAsync(Root(s.ArticleId) + "/files/" + Uri.EscapeDataString(key) + "?workRole=" + s.WorkRole, temp).ConfigureAwait(false))
                return new(false, JournalApiClient.LastError ?? "Chưa tải được file.");
            if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi trong khi tải.");
            File.Move(temp, path, overwrite); temp = null; return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return new(false, "Chưa lưu được file: " + ex.Message); }
        finally { if (temp != null) { try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
