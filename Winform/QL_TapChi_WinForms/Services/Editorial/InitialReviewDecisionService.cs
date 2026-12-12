using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class InitialReviewDecisionService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static InitialReviewDecisionService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch {
        JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/initial-review-decision";
    public static bool IsCurrent(InitialReviewDecisionSnapshot s) => CanOpen && s.WorkRole == WorkRole
        && s.ActorId == AuthService.CurrentUser?.MaNguoiDung && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static InitialReviewDecisionAccess GetPermissions(InitialReviewDecisionSnapshot? s)
    {
        if (s == null || !IsCurrent(s)) return new(false, false, false, false, false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        return s.Access with { CanSaveProposal = s.Access.CanSaveProposal && WorkRole == "Editor", CanSubmit = s.Access.CanSubmit && WorkRole == "Editor",
            CanReturnToEditor = s.Access.CanReturnToEditor && WorkRole == "EIC", CanAccept = s.Access.CanAccept && WorkRole == "EIC",
            CanReject = s.Access.CanReject && WorkRole == "EIC", CanRequestRevision = s.Access.CanRequestRevision && WorkRole == "EIC" };
    }
    public static (bool Supported, string? Error) GetAvailability()
    {
        string? role = WorkRole; int? actor = AuthService.CurrentUser?.MaNguoiDung;
        if (role == null) return (false, "Vai trò không được mở tờ trình sau phản biện.");
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (role != WorkRole || actor != AuthService.CurrentUser?.MaNguoiDung || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng tờ trình.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("initialReviewDecisionVersion", out var v)
            && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng tờ trình sau phản biện vòng đầu.");
    }
    private static bool ValidEvidence(InitialReviewEvidence? e, int id) => e != null && e.ArticleId == id
        && e.Files != null && e.SourceReviews != null && e.Scores != null && e.MissingItems != null
        && e.Files.All(f => f!=null&&f.FileId > 0) && e.Files.Select(f => f.FileId).Distinct().Count() == e.Files.Count
        && e.SourceReviews.All(r => r!=null&&r.AssignmentId > 0 && r.EvaluationId > 0 && r.ReviewerId > 0)
        && e.SourceReviews.Select(r => r.AssignmentId).Distinct().Count() == e.SourceReviews.Count
        && e.SourceReviews.Select(r => r.EvaluationId).Distinct().Count()==e.SourceReviews.Count
        && e.SourceReviews.Select(r => r.ReviewerId).Distinct().Count()==e.SourceReviews.Count;
    private static bool Valid(InitialReviewDecisionSnapshot s, int id) => s.ArticleId == id && !string.IsNullOrWhiteSpace(s.Revision)
        && s.Access != null && s.History != null && ValidEvidence(s.Evidence, id)
        && (s.Proposal == null || s.Proposal.Id != Guid.Empty && s.Proposal.Draft != null && ValidEvidence(s.Proposal.Evidence, id))
        && s.History.All(p => p != null && p.Id != Guid.Empty && p.Draft != null && ValidEvidence(p.Evidence, id));
    public static InitialReviewDecisionResult Read(int id)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở tờ trình.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, null);
        var value = JournalApiClient.Read<InitialReviewDecisionSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được tờ trình sau phản biện.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    public static InitialReviewDecisionQueueResult GetQueue()
    {
        if (WorkRole != "EIC") return new(false, "Chỉ Tổng biên tập xem hàng đợi quyết định.", []);
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles); int? actor = AuthService.CurrentUser?.MaNguoiDung;
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, []);
        var value = JournalApiClient.Read<List<InitialReviewDecisionQueueItem>>("/api/workflows/initial-review-decision-queue");
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hàng đợi.", []);
        if (WorkRole != "EIC" || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles)
            || actor != AuthService.CurrentUser?.MaNguoiDung || value.Any(v => v.ArticleId <= 0 || v.ProposalId == Guid.Empty)
            || value.Select(v => v.ArticleId).Distinct().Count() != value.Count) return new(false, "Danh sách hoặc thông tin đăng nhập không còn khớp.", []);
        return new(true, null, value);
    }
    public static Task<InitialReviewDecisionResult> ExecuteAsync(InitialReviewDecisionSnapshot s, string action,
        InitialReviewProposalDraft? proposal, InitialReviewDecisionDraft? decision, Guid requestId) => SendAsync(s, action, proposal, decision, requestId, false);
    internal static Task<InitialReviewDecisionResult> RetryAsync(InitialReviewDecisionSnapshot s, string action,
        InitialReviewProposalDraft? proposal, InitialReviewDecisionDraft? decision, Guid requestId) => SendAsync(s, action, proposal, decision, requestId, true);
    private static async Task<InitialReviewDecisionResult> SendAsync(InitialReviewDecisionSnapshot s, string action,
        InitialReviewProposalDraft? proposal, InitialReviewDecisionDraft? wrapper, Guid requestId, bool replay)
    {
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.", null);
        var access = GetPermissions(s);
        var decision = wrapper?.Decision;
        bool allowed = action switch { "SaveProposal" => access.CanSaveProposal, "Submit" => access.CanSubmit,
            "Decide" => decision?.Decision switch { "ReturnToEditor" => access.CanReturnToEditor, "Accept" => access.CanAccept,
                "Reject" => access.CanReject, "RequestRevision" => access.CanRequestRevision, _ => false }, _ => false };
        if (requestId == Guid.Empty || action is not ("SaveProposal" or "Submit" or "Decide") || !replay && !allowed)
            return new(false, access.BlockReason ?? "Không được thực hiện thao tác này.", null);
        var response = await JournalApiClient.PostCommandAsync(Root(s.ArticleId), new {
            RequestId = requestId, ExpectedRevision = s.Revision, WorkRole = s.WorkRole, Action = action,
            ProposalId = s.Proposal?.Id, Proposal = proposal, Decision = wrapper }).ConfigureAwait(false);
        if (response.Value == null) return new(false, response.Error, null, response.OutcomeUncertain, response.ReloadRequired);
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ để kiểm tra.", null, true, true);
        try
        {
            var value = response.Value.Value.Deserialize<InitialReviewDecisionSnapshot>(Json);
            bool confirmed = value != null && Valid(value, s.ArticleId) && value.Proposal != null;
            if (confirmed)
            {
                var p = value!.Proposal!;
                confirmed = action switch {
                    "SaveProposal" or "Submit" => proposal != null && p.EditorId == s.ActorId
                        && p.State == (action == "Submit" ? "PendingEic" : "Editing")
                        && p.Draft == proposal with { Summary = proposal.Summary.Trim(), DisagreementSummary = proposal.DisagreementSummary.Trim() },
                    "Decide" => decision != null && p.Id == s.Proposal?.Id && p.Decision?.ActorId == s.ActorId
                        && p.State == (decision.Decision switch { "ReturnToEditor" => "Returned", "Accept" => "Accepted", "Reject" => "Rejected", "RequestRevision" => "RevisionRequested", _ => "" })
                        && p.Decision!.Draft == decision with { InternalReason = decision.InternalReason.Trim(), AuthorNotice = decision.AuthorNotice.Trim(), RereviewInstructions = decision.RereviewInstructions?.Trim() }
                        && p.DisagreementResolution == wrapper!.DisagreementResolution.Trim(),
                    _ => false };
            }
            if (!confirmed) return new(false, "Chưa xác nhận được kết quả đúng thao tác. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true);
            return new(true, null, value! with { ActorId = s.ActorId, SessionGeneration = s.SessionGeneration, RoleGeneration = s.RoleGeneration, WorkRole = s.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.", null, true); }
    }
    public static Task<ScreeningDownloadResult> DownloadAsync(InitialReviewDecisionSnapshot s, int fileId, string target, bool overwrite = false)
    {
        var files = s.WorkRole == "EIC" && s.Proposal != null ? s.Proposal.Evidence.Files : s.Evidence.Files;
        if (!GetPermissions(s).CanDownloadFile || !files.Any(f => f.FileId == fileId)) return Task.FromResult(new ScreeningDownloadResult(false, "File không thuộc hồ sơ đang xem."));
        return DownloadGuardedAsync(s, fileId, target, overwrite);
    }
    private static async Task<ScreeningDownloadResult> DownloadGuardedAsync(InitialReviewDecisionSnapshot s, int fileId, string target, bool overwrite)
    {
        string? temp = null;
        try
        {
            string path = Path.GetFullPath(target); string directory = Path.GetDirectoryName(path)!;
            if (!Directory.Exists(directory) || !overwrite && File.Exists(path)) return new(false, "Kiểm tra thư mục hoặc chọn tên file khác.");
            temp = Path.Combine(directory, ".jst-initial-review-" + Guid.NewGuid().ToString("N") + ".partial");
            if (!await JournalApiClient.DownloadFileAsync($"/api/desktop-editorial/files/{fileId}/download", temp).ConfigureAwait(false))
                return new(false, JournalApiClient.LastError ?? "Chưa tải được file.");
            if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi trong khi tải.");
            File.Move(temp, path, overwrite); temp = null; return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return new(false, "Chưa lưu được file: " + ex.Message); }
        finally { if (temp != null) { try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
