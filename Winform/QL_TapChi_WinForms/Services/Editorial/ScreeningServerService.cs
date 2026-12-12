using System.Globalization;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class ScreeningServerService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roleGeneration;
    static ScreeningServerService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    private static string? WorkRole => AuthService.CurrentWorkRole switch
    { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    private static string Root(int id) => $"/api/workflows/article/{id}/screening-dossier";

    public static int? GetSupportedFlowVersion(out string? error)
    {
        error = null;
        if (WorkRole == null) { error = "Bạn không có quyền xem tiến trình xử lý."; return null; }
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        var status = JournalApiClient.Read<ScreeningStatus>("/api/workflows/status");
        if (status == null) { error = JournalApiClient.LastError ?? "Không tải được tiến trình xử lý."; return null; }
        if (WorkRole == null || session != JournalApiClient.CurrentSessionGeneration || role != Interlocked.Read(ref _roleGeneration)
            || actor != AuthService.CurrentUser?.MaNguoiDung || status.ScreeningFlowVersion < 0)
        { error = "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại."; return null; }
        return status.ScreeningFlowVersion;
    }

    private sealed class ScreeningStatus
    {
        public ScreeningStatus() { }
        public int ScreeningFlowVersion { get; set; }
    }
    public static bool IsCurrent(ScreeningServerDocument document) => WorkRole != null
        && document.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && document.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && document.RoleGeneration == Interlocked.Read(ref _roleGeneration);

    public static ScreeningServerResult Read(int articleId)
    {
        if (articleId <= 0 || WorkRole == null) return new(false, "Vai trò hiện tại không có quyền đọc hồ sơ sơ duyệt.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        var document = JournalApiClient.Read<ScreeningServerDocument>(Root(articleId) + "?workRole=" + WorkRole);
        if (document == null) return new(false, JournalApiClient.LastError ?? "Không tải được hồ sơ sơ duyệt.", null);
        var scoped = document with { ActorId = actor, SessionGeneration = session, RoleGeneration = role };
        if (document.ArticleId != articleId || document.Draft == null || document.Permissions == null
            || string.IsNullOrWhiteSpace(document.Revision) || document.Draft.SourceFileId != document.SourceFileId || !IsCurrent(scoped))
            return new(false, "Hồ sơ/phiên bản không còn khớp. Vui lòng tải lại.", null);
        return new(true, null, scoped);
    }

    public static ScreeningWorkflowAccess GetPermissions(ScreeningServerDocument? document)
    {
        bool view = document != null && IsCurrent(document) && document.Permissions.CanView;
        bool editor = view && WorkRole == "Editor";
        bool edit = editor && document!.Permissions.CanEdit;
        return new(view, view, view, edit, edit && document!.Permissions.CanSubmit,
            edit && document!.Permissions.CanSaveSimilarity, edit, edit && document!.Permissions.CanSubmit,
            view ? "" : "Thông tin đăng nhập hoặc quyền xử lý không còn hợp lệ.", view ? "" : "Session or access is no longer valid.");
    }

    public static IReadOnlyList<ScreeningQueueEntry>? GetEicQueue(out string? error)
    {
        error = null;
        if (WorkRole != "EIC") { error = "Chỉ Tổng biên tập được mở hàng đợi sơ duyệt."; return null; }
        long session = JournalApiClient.CurrentSessionGeneration, role = Interlocked.Read(ref _roleGeneration);
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        var rows = JournalApiClient.Read<List<ScreeningQueueEntry>>("/api/workflows/screening-queue");
        if (rows == null) { error = JournalApiClient.LastError ?? "Không tải được hàng đợi sơ duyệt."; return null; }
        if (WorkRole != "EIC" || session != JournalApiClient.CurrentSessionGeneration || role != Interlocked.Read(ref _roleGeneration)
            || actor != AuthService.CurrentUser?.MaNguoiDung || rows.Any(r => r == null || r.MaBaiBao <= 0
                || r.State is not ("PendingEic" or "HeldForVerification")) || rows.Select(r => r.MaBaiBao).Distinct().Count() != rows.Count)
        { error = "Danh sách hoặc thông tin đăng nhập không còn hợp lệ. Vui lòng tải lại."; return null; }
        return rows.AsReadOnly();
    }

    public static ScreeningDecisionAccess GetDecisionPermissions(ScreeningServerDocument? document)
    {
        bool view = document != null && WorkRole == "EIC" && IsCurrent(document) && document.Permissions.CanView;
        bool decide = view && document!.Permissions.CanDecide
            && document.Stage is "PendingEic" or "HeldForVerification";
        bool approve = decide && document!.Stage == "PendingEic" && document.Draft.Recommendation == "TransferToReview"
            && document.SourceFileId > 0 && document.SourceFileId == document.Draft.SourceFileId
            && document.Draft.MetadataReviewed && document.Draft.OriginalFileReviewed && document.Draft.AttachmentsReviewed
            && document.Draft.ReportFileId.HasValue && document.Draft.SimilarityPercent is >= 0m and < ManualSimilarityService.ThresholdPercent;
        return new(view, approve, decide, decide, decide);
    }

    public static Task<ScreeningServerResult> DecideAsync(ScreeningServerDocument document, string decision,
        string reason, Guid requestId)
    {
        var access = GetDecisionPermissions(document);
        bool allowed = decision switch
        {
            "ApproveReview" => access.CanApproveReview,
            "ReturnToEditor" => access.CanReturnToEditor,
            "Reject" => access.CanReject,
            "ContinueVerification" => access.CanContinueVerification,
            _ => false
        };
        if (!allowed) return Task.FromResult(new ScreeningServerResult(false, "Hồ sơ không cho phép quyết định này. Hãy tải lại.", null));
        reason = reason?.Trim() ?? "";
        if (reason.Length < 10 || reason.Length > (decision == "Reject" ? 2000 : 4000))
            return Task.FromResult(new ScreeningServerResult(false, decision == "Reject"
                ? "Nhập lý do từ 10 đến 2000 ký tự." : "Nhập lý do từ 10 đến 4000 ký tự.", null));
        return WriteAsync(document, document.Draft.ToLocalDraft() with { Notes = reason }, "Decide", requestId, decision);
    }

    public static async Task<ScreeningServerResult> WriteAsync(ScreeningServerDocument document, ScreeningDossierDraft draft,
        string action, Guid requestId, string? decision = null)
    {
        if (!IsCurrent(document)) return new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.", null);
        bool allowed = action == "Decide" ? WorkRole == "EIC" && document.Permissions.CanDecide
            : WorkRole == "Editor" && document.Permissions.CanEdit;
        if (!allowed || action is not ("Save" or "SaveSimilarity" or "Submit" or "Decide") || requestId == Guid.Empty)
            return new(false, "Không có quyền thực hiện thao tác trên hồ sơ này.", null);
        var fields = new Dictionary<string, string>
        {
            ["RequestId"] = requestId.ToString("D"), ["ExpectedRevision"] = document.Revision,
            ["SourceFileId"] = document.SourceFileId.ToString(CultureInfo.InvariantCulture), ["WorkRole"] = WorkRole!,
            ["Action"] = action, ["MetadataReviewed"] = draft.MetadataReviewed.ToString(),
            ["OriginalFileReviewed"] = draft.OriginalFileReviewed.ToString(), ["AttachmentsReviewed"] = draft.AttachmentsReviewed.ToString(),
            ["Reason"] = draft.Notes, ["Recommendation"] = draft.Recommendation.ToString(),
            ["CheckerName"] = draft.Similarity?.CheckerName ?? document.Draft.CheckerName
        };
        decimal? percent = draft.Similarity?.Percent ?? document.Draft.SimilarityPercent;
        if (percent.HasValue) fields["SimilarityPercent"] = percent.Value.ToString(CultureInfo.InvariantCulture);
        if (draft.SupplementDueDate.HasValue) fields["SupplementDueDate"] = draft.SupplementDueDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (decision != null) fields["Decision"] = decision;
        var files = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(draft.Similarity?.ReportFilePath)) files["Report"] = draft.Similarity.ReportFilePath;
        if (!string.IsNullOrWhiteSpace(draft.EvidenceFilePath)) files["Evidence"] = draft.EvidenceFilePath;
        foreach (var path in files.Values)
            if (ManualSimilarityService.ValidateUpload(path) is {} error)
                return new(false, LanguageService.CurrentLanguage == "en" ? error.En : error.Vi, null);
        var response = await JournalApiClient.PostFormAsync(Root(document.ArticleId), fields, files).ConfigureAwait(false);
        if (response == null)
        {
            string? error = JournalApiClient.LastError;
            if (error?.Contains("Request body too large", StringComparison.OrdinalIgnoreCase) == true
                || error?.StartsWith("HTTP 413", StringComparison.OrdinalIgnoreCase) == true)
                error = LanguageService.CurrentLanguage == "en"
                    ? "The upload size exceeds the 30 MB limit. Select a smaller report and save again."
                    : "Dung lượng file vượt quá giới hạn 30 MB. Hãy chọn báo cáo nhỏ hơn rồi lưu lại.";
            return new(false, error ?? "Không xác nhận được kết quả lưu.", null);
        }
        if (!IsCurrent(document)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Hãy mở lại hồ sơ để kiểm tra kết quả.", null);
        try
        {
            var updated = response.Value.Deserialize<ScreeningServerDocument>(Json);
            if (updated == null || updated.ArticleId != document.ArticleId || updated.Draft == null || updated.Permissions == null
                || updated.Draft.SourceFileId != updated.SourceFileId || string.IsNullOrWhiteSpace(updated.Revision))
                return new(false, "Dữ liệu cập nhật nhận về không hợp lệ.", null);
            return new(true, null, updated with { ActorId = document.ActorId, SessionGeneration = document.SessionGeneration, RoleGeneration = document.RoleGeneration });
        }
        catch (JsonException) { return new(false, "Không đọc được dữ liệu phản hồi từ hệ thống.", null); }
    }
}
