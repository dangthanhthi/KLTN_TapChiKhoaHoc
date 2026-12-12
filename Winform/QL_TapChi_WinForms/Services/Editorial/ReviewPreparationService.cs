using System.Globalization;
using System.Text;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class ReviewPreparationService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roleGeneration;
    static ReviewPreparationService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    public static bool CanOpen => AuthService.CurrentWorkRole == JournalWorkRole.Editor && WorkspaceService.CanOpen(WorkspaceSection.PeerReview);
    private static string Root(int id) => $"/api/workflows/article/{id}/review-preparation";
    public static bool IsCurrent(ReviewPreparationSnapshot snapshot) => CanOpen
        && snapshot.ActorId == AuthService.CurrentUser?.MaNguoiDung && snapshot.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && snapshot.RoleGeneration == Interlocked.Read(ref _roleGeneration);
    public static ReviewPreparationAccess GetPermissions(ReviewPreparationSnapshot? snapshot) => snapshot != null && IsCurrent(snapshot)
        ? snapshot.Access : new(false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại hồ sơ.");

    public static WorkspaceDataResult<ReviewPreparationQueueItem> GetQueue()
    {
        if (!CanOpen) return WorkspaceDataResult<ReviewPreparationQueueItem>.Failed("Chỉ Biên tập viên được mở danh sách chuẩn bị phản biện.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        var rows = JournalApiClient.Read<List<ReviewPreparationQueueItem>>("/api/workflows/review-preparation-queue");
        if (rows == null) return WorkspaceDataResult<ReviewPreparationQueueItem>.Failed(JournalApiClient.LastError ?? "Không tải được bài chờ chuẩn bị phản biện.");
        if (!CanOpen || actor != AuthService.CurrentUser?.MaNguoiDung || session != JournalApiClient.CurrentSessionGeneration
            || role != Interlocked.Read(ref _roleGeneration) || rows.Any(r => r == null || r.ArticleId <= 0)
            || rows.Select(r => r.ArticleId).Distinct().Count() != rows.Count)
            return WorkspaceDataResult<ReviewPreparationQueueItem>.Failed("Dữ liệu hoặc thông tin đăng nhập đã thay đổi. Hãy tải lại.");
        return WorkspaceDataResult<ReviewPreparationQueueItem>.Loaded(rows.Select(r => r with { ArticleCode = $"JST-{r.ArticleId:D4}" }));
    }

    public static ReviewPreparationResult Read(int articleId)
    {
        if (!CanOpen || articleId <= 0) return new(false, "Chỉ Biên tập viên đang hoạt động được chuẩn bị phản biện.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        var value = JournalApiClient.Read<ReviewPreparationSnapshot>(Root(articleId) + "?workRole=Editor");
        if (value == null) return new(false, JournalApiClient.LastError ?? "Không tải được hồ sơ chuẩn bị phản biện.", null);
        var scoped = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = role };
        return Valid(scoped, articleId) && IsCurrent(scoped) ? new(true, null, scoped)
            : new(false, "Dữ liệu hoặc thông tin đăng nhập đã thay đổi. Vui lòng tải lại.", null);
    }

    private static bool Valid(ReviewPreparationSnapshot value, int articleId) => value.ArticleId == articleId && value.Round == 1
        && !string.IsNullOrWhiteSpace(value.Revision) && value.Access != null && value.Files != null && value.Candidates != null && value.Assignments != null
        && value.Files.All(f => f != null && f.FileId > 0 && f.Size >= 0)
        && value.Files.Select(f => f.FileId).Distinct().Count() == value.Files.Count
        && value.Candidates.All(c => c != null && c.ReviewerId > 0 && c.ActiveWorkload >= 0)
        && value.Candidates.Select(c => c.ReviewerId).Distinct().Count() == value.Candidates.Count
        && value.Assignments.All(a => a != null && a.AssignmentId > 0 && a.ReviewerId > 0)
        && value.Assignments.Select(a => a.AssignmentId).Distinct().Count() == value.Assignments.Count
        && (!value.AnonymousFileId.HasValue || value.Files.Any(f => f.FileId == value.AnonymousFileId && f.Round == 1));

    public static Task<ReviewPreparationResult> UploadAnonymousAsync(ReviewPreparationSnapshot snapshot, ReviewPreparationDraft draft, Guid requestId)
        => WriteAsync(snapshot, draft, requestId, "UploadAnonymous");
    public static Task<ReviewPreparationResult> InviteAsync(ReviewPreparationSnapshot snapshot, ReviewPreparationDraft draft, Guid requestId)
        => WriteAsync(snapshot, draft, requestId, "Invite");

    private static async Task<ReviewPreparationResult> WriteAsync(ReviewPreparationSnapshot snapshot, ReviewPreparationDraft draft, Guid requestId, string action)
    {
        if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.", null);
        var access = GetPermissions(snapshot);
        if (requestId == Guid.Empty || (action == "UploadAnonymous" ? !access.CanUploadAnonymous : !access.CanInvite))
            return new(false, access.BlockReason ?? "Hồ sơ không cho phép thao tác này.", null);
        var files = new Dictionary<string, string>();
        if (action == "UploadAnonymous")
        {
            if (!draft.AuthorsRemoved || !draft.MetadataRemoved || !draft.ManuscriptChecked)
                return new(false, "Xác nhận đã rà tác giả, thuộc tính/chú thích và nội dung bản thảo.", null);
            if (string.IsNullOrWhiteSpace(draft.AnonymousFilePath) || !File.Exists(draft.AnonymousFilePath))
                return new(false, "Chọn file bản thảo ẩn danh còn tồn tại.", null);
            try
            {
                var file = new FileInfo(draft.AnonymousFilePath);
                if (file.Length is <= 0 or > 30 * 1024 * 1024 || !new[] { ".pdf", ".doc", ".docx" }.Contains(file.Extension.ToLowerInvariant()))
                    return new(false, "Bản ẩn danh phải là PDF/DOC/DOCX, tối đa 30 MB.", null);
            }
            catch (IOException ex) { return new(false, "Không đọc được file: " + ex.Message, null); }
            files["AnonymousFile"] = draft.AnonymousFilePath;
        }
        else
        {
            if (draft.ReviewerIds == null || draft.ReviewerIds.Count != 4 || draft.ReviewerIds.Distinct().Count() != 4
                || draft.ReviewerIds.Any(id => !snapshot.Candidates.Any(c => c.ReviewerId == id && c.CanSelect)))
                return new(false, "Chọn đúng 4 chuyên gia đủ điều kiện và không trùng nhau.", null);
            var today = TimeZoneHelper.VietnamToday;
            if (!draft.ResponseDue.HasValue || !draft.CompletionDue.HasValue || draft.ResponseDue.Value.Date < today
                || draft.ResponseDue.Value.Date > today.AddDays(180) || draft.CompletionDue.Value.Date < draft.ResponseDue.Value.Date.AddDays(3)
                || draft.CompletionDue.Value.Date > today.AddDays(365))
                return new(false, "Kiểm tra hạn trả lời và hạn nộp đánh giá (cách nhau ít nhất 3 ngày).", null);
        }
        var fields = new Dictionary<string, string> {
            ["RequestId"] = requestId.ToString("D"), ["ExpectedRevision"] = snapshot.Revision,
            ["SourceFileId"] = snapshot.SourceFileId.ToString(CultureInfo.InvariantCulture), ["WorkRole"] = "Editor", ["Action"] = action,
            ["AuthorsRemoved"] = draft.AuthorsRemoved.ToString(), ["MetadataRemoved"] = draft.MetadataRemoved.ToString(),
            ["ManuscriptChecked"] = draft.ManuscriptChecked.ToString(), ["ReviewersJson"] = JsonSerializer.Serialize(draft.ReviewerIds)
        };
        if (draft.ResponseDue.HasValue) fields["ResponseDue"] = draft.ResponseDue.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (draft.CompletionDue.HasValue) fields["CompletionDue"] = draft.CompletionDue.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var response = await JournalApiClient.PostFormAsync(Root(snapshot.ArticleId), fields, files).ConfigureAwait(false);
        if (response == null) return new(false, JournalApiClient.LastError ?? "Không xác nhận được kết quả lưu.", null);
        if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Hãy mở lại hồ sơ để kiểm tra kết quả.", null);
        try
        {
            var value = response.Value.Deserialize<ReviewPreparationSnapshot>(Json);
            if (value == null || !Valid(value, snapshot.ArticleId)) return new(false, "Dữ liệu trả về không hợp lệ.", null);
            return new(true, null, value with { ActorId = snapshot.ActorId, SessionGeneration = snapshot.SessionGeneration, RoleGeneration = snapshot.RoleGeneration });
        }
        catch (JsonException) { return new(false, "Không đọc được hồ sơ đã lưu.", null); }
    }

    public static async Task<ScreeningDownloadResult> DownloadFileAsync(ReviewPreparationSnapshot snapshot, int fileId, string targetPath, bool overwrite = false)
    {
        var file = snapshot.Files.SingleOrDefault(f => f.FileId == fileId);
        if (!GetPermissions(snapshot).CanDownloadFile || file == null) return new(false, "File hoặc quyền không thuộc hồ sơ hiện tại.");
        string? temporary = null;
        try
        {
            string target = Path.GetFullPath(targetPath);
            string? directory = Path.GetDirectoryName(target);
            if (directory == null || !Directory.Exists(directory) || (!overwrite && File.Exists(target)))
                return new(false, "Kiểm tra thư mục lưu và xác nhận ghi đè file nếu cần.");
            temporary = Path.Combine(directory, ".jst-review-" + Guid.NewGuid().ToString("N") + ".partial");
            bool downloaded = await JournalApiClient.DownloadFileAsync($"/api/desktop-editorial/files/{fileId}/download", temporary).ConfigureAwait(false);
            if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
            if (!downloaded) return new(false, JournalApiClient.LastError ?? "Không tải được file.");
            if (new FileInfo(temporary).Length <= 0) return new(false, "File tải về không có nội dung.");
            if (file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                using var stream = File.OpenRead(temporary); byte[] header = new byte[5];
                if (stream.Read(header, 0, header.Length) != 5 || Encoding.ASCII.GetString(header) != "%PDF-")
                    return new(false, "File trả về không phải PDF hợp lệ.");
            }
            if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
            File.Move(temporary, target, overwrite); temporary = null;
            return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return new(false, "Không lưu được file: " + ex.Message); }
        finally
        { if (temporary != null) { try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
