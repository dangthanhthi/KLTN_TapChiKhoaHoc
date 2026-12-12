using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class RevisionIntakeService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roleGeneration;
    static RevisionIntakeService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    private static string? WorkRole => AuthService.CurrentWorkRole switch {
        JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/revision-intake";
    public static bool IsCurrent(RevisionIntakeSnapshot snapshot) => CanOpen && snapshot.WorkRole == WorkRole
        && snapshot.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && snapshot.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && snapshot.RoleGeneration == Interlocked.Read(ref _roleGeneration);
    public static RevisionIntakeAccess GetPermissions(RevisionIntakeSnapshot? snapshot) => snapshot != null && IsCurrent(snapshot)
        ? snapshot.Access with { CanSaveCheck = snapshot.Access.CanSaveCheck && WorkRole == "Editor" }
        : new(false, false, false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại hồ sơ.", "");
    private static bool Valid(RevisionIntakeSnapshot s, int id) => s.ArticleId == id && !string.IsNullOrWhiteSpace(s.Revision)
        && s.Access != null && s.Files != null && s.SourceReviews != null && s.Decisions != null && s.Checks != null && s.MissingItems != null
        && s.Files.All(f => f != null && f.FileId > 0 && f.Size >= 0) && s.Files.Select(f => f.FileId).Distinct().Count() == s.Files.Count
        && s.SourceReviews.All(r => r != null && r.AssignmentId > 0 && r.EvaluationId > 0&&r.ReviewerId>0)
        && s.SourceReviews.Select(r=>r.AssignmentId).Distinct().Count()==s.SourceReviews.Count
        && s.SourceReviews.Select(r=>r.EvaluationId).Distinct().Count()==s.SourceReviews.Count
        && s.SourceReviews.Select(r=>r.ReviewerId).Distinct().Count()==s.SourceReviews.Count
        && s.Checks.All(c=>c!=null&&c.Id!=Guid.Empty&&c.SubmissionId!=Guid.Empty&&c.EditorId>0&&c.Draft!=null)
        && s.Checks.Select(c=>c.Id).Distinct().Count()==s.Checks.Count
        && (s.MissingItems.Count > 0 || new[] { s.PreviousFileId, s.CleanFileId, s.ResponseFileId, s.TrackedFileId }.All(f => !f.HasValue || s.Files.Any(x => x.FileId == f)))
        // Revision number and review round are separate counters after re-reviewing the same submission.
        && (!s.Access.CanSaveCheck || s.SubmissionId.HasValue && s.MissingItems.Count == 0 && s.RevisionNumber > 0 && s.SourceReviewRound > 0);

    public static RevisionIntakeResult Read(int id)
    {
        string? role = WorkRole;
        if (role == null || id <= 0) return new(false, "Vai trò hiện tại không được kiểm tra bản sửa.", null);
        var actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, generation = Interlocked.Read(ref _roleGeneration);
        var value = JournalApiClient.Read<RevisionIntakeSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hồ sơ bản sửa.", null);
        var scoped = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = generation, WorkRole = role };
        return Valid(scoped, id) && IsCurrent(scoped) ? new(true, null, scoped) : new(false, "Dữ liệu hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }

    public static Task<RevisionIntakeResult> SaveAsync(RevisionIntakeSnapshot snapshot, RevisionIntakeDraft draft, Guid requestId)
        => SendAsync(snapshot, draft, requestId, false);
    internal static Task<RevisionIntakeResult> RetryAsync(RevisionIntakeSnapshot snapshot, RevisionIntakeDraft draft, Guid requestId)
        => SendAsync(snapshot, draft, requestId, true);
    private static async Task<RevisionIntakeResult> SendAsync(RevisionIntakeSnapshot snapshot, RevisionIntakeDraft draft, Guid requestId, bool replay)
    {
        if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập đã thay đổi. Hãy mở lại hồ sơ.", null);
        if (requestId == Guid.Empty || snapshot.SubmissionId == null || !replay && !GetPermissions(snapshot).CanSaveCheck)
            return new(false, snapshot.Access.BlockReason ?? "Không được lưu kiểm tra bản sửa.", null);
        string findings = draft.Findings?.Trim() ?? "";
        if (draft.Outcome is not ("Complete" or "NeedsSupplement" or "NeedsEicClarification") || findings.Length is < 10 or > 4000
            || draft.Outcome == "Complete" && (!draft.FilesChecked || !draft.ResponseChecked || !draft.CommentsCompared))
            return new(false, "Chọn kết luận, nhập nhận xét 10–4000 ký tự và hoàn tất đối chiếu khi ghi nhận đủ nội dung.", null);
        var response = await JournalApiClient.PostCommandAsync(Root(snapshot.ArticleId), new {
            RequestId = requestId, ExpectedRevision = snapshot.Revision, WorkRole = "Editor", Action = "SaveCheck",
            SubmissionId = snapshot.SubmissionId, draft.FilesChecked, draft.ResponseChecked, draft.CommentsCompared, draft.Outcome, Findings = findings }).ConfigureAwait(false);
        if (response.Value == null) return new(false, response.Error, null, response.OutcomeUncertain, response.ReloadRequired);
        if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Hãy tải lại để kiểm tra.", null, true, true);
        try
        {
            var value = response.Value.Value.Deserialize<RevisionIntakeSnapshot>(Json);
            var expected=draft with{Findings=findings};
            if (value == null || !Valid(value, snapshot.ArticleId) || value.SubmissionId != snapshot.SubmissionId
                ||!value.Checks.Any(c=>c.SubmissionId==snapshot.SubmissionId&&c.EditorId==snapshot.ActorId&&c.Draft==expected&&c.AtUtc!=default&&!snapshot.Checks.Any(old=>old.Id==c.Id)))
                return new(false, "Chưa xác nhận được kết quả lưu. Hãy thử lại yêu cầu này.", null, true);
            return new(true, null, value with { ActorId = snapshot.ActorId, SessionGeneration = snapshot.SessionGeneration,
                RoleGeneration = snapshot.RoleGeneration, WorkRole = snapshot.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả lưu. Hãy thử lại yêu cầu này.", null, true); }
    }

    public static async Task<ScreeningDownloadResult> DownloadAsync(RevisionIntakeSnapshot snapshot, int fileId, string target, bool overwrite = false)
    {
        if (!GetPermissions(snapshot).CanDownloadFile || !snapshot.Files.Any(f => f.FileId == fileId))
            return new(false, "File không thuộc hồ sơ hoặc thông tin đăng nhập không còn hợp lệ.");
        string? temporary = null;
        try
        {
            string path = Path.GetFullPath(target);
            string? directory = Path.GetDirectoryName(path);
            if (directory == null || !Directory.Exists(directory) || !overwrite && File.Exists(path))
                return new(false, "Kiểm tra thư mục hoặc chọn tên file khác.");
            temporary = Path.Combine(directory, ".jst-revision-" + Guid.NewGuid().ToString("N") + ".partial");
            bool ok = await JournalApiClient.DownloadFileAsync($"/api/desktop-editorial/files/{fileId}/download", temporary).ConfigureAwait(false);
            if (!ok) return new(false, JournalApiClient.LastError ?? "Chưa tải được file.");
            if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập đã thay đổi trong khi tải file.");
            File.Move(temporary, path, overwrite); temporary = null;
            return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return new(false, "Không lưu được file: " + ex.Message); }
        finally { if (temporary != null) { try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
