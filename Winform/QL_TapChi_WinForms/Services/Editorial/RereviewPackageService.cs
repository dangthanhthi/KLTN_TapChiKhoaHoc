using System.Security.Cryptography;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class RereviewPackageService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roleGeneration;
    static RereviewPackageService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roleGeneration);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/rereview-package";
    public static (bool Supported, string? Error) GetAvailability()
    {
        string? role = WorkRole;
        if (role == null) return (false, "Vai trò hiện tại không được mở bộ file gửi phản biện lại.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, generation = Interlocked.Read(ref _roleGeneration);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng chuẩn bị tái phản biện.");
        if (role != WorkRole || actor != AuthService.CurrentUser?.MaNguoiDung || session != JournalApiClient.CurrentSessionGeneration
            || generation != Interlocked.Read(ref _roleGeneration)) return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ.");
        if (status.Value.ValueKind != JsonValueKind.Object) return (false, "Chưa đọc được thông tin hỗ trợ chức năng. Hãy thử lại.");
        bool supported = status.Value.TryGetProperty("rereviewPackageVersion", out var version) && version.TryGetInt32(out int value) && value >= 1;
        return (supported, supported ? null : LanguageService.CurrentLanguage == "en"
            ? "Re-review package preparation is not available on this system yet. Please update the service before using it."
            : "Chưa hỗ trợ chuẩn bị file để đánh giá lại bản sửa. Liên hệ quản trị viên để cập nhật.");
    }
    public static bool IsCurrent(RereviewPackageSnapshot value) => AuthService.IsLoggedIn && CanOpen && value.WorkRole == WorkRole
        && value.ActorId == AuthService.CurrentUser?.MaNguoiDung && value.SessionGeneration == JournalApiClient.CurrentSessionGeneration
        && value.RoleGeneration == Interlocked.Read(ref _roleGeneration);
    public static RereviewPackageAccess GetPermissions(RereviewPackageSnapshot? value) => value != null && IsCurrent(value)
        ? value.Access with { CanUpload = value.Access.CanUpload && WorkRole == "Editor" }
        : new(false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ.");
    private static bool HashValid(string hash)=>!string.IsNullOrWhiteSpace(hash)&&hash.Length==64&&hash.All(Uri.IsHexDigit);
    private static bool ReceiptValid(RereviewPackageReceipt p)=>p.Id!=Guid.Empty&&p.DecisionId!=Guid.Empty&&p.SubmissionId!=Guid.Empty&&p.SourceReviewRound>0&&p.TargetReviewRound==p.SourceReviewRound+1&&p.CleanFileId>0&&p.ResponseFileId>0&&p.CleanFileId!=p.ResponseFileId&&p.CheckId!=Guid.Empty&&!string.IsNullOrWhiteSpace(p.BasisHash)&&p.EditorId>0&&p.ManuscriptFileId!=Guid.Empty&&p.AnonymousResponseFileId!=Guid.Empty&&p.ManuscriptFileId!=p.AnonymousResponseFileId&&HashValid(p.ManuscriptHash)&&HashValid(p.ResponseHash);
    private static bool FileValid(RereviewPackageFile f,RereviewPackageSnapshot s)=>f!=null&&!string.IsNullOrWhiteSpace(f.Name)&&f.Size>=0&&(f.Kind switch{
        "SourceManuscript"=>s.CleanFileId>0&&f.Key=="source-"+s.CleanFileId,
        "SourceResponse"=>s.ResponseFileId>0&&f.Key=="source-"+s.ResponseFileId,
        "RereviewManuscript"=>s.Package!=null&&f.Key=="package-"+s.Package.ManuscriptFileId.ToString("N"),
        "RereviewResponse"=>s.Package!=null&&f.Key=="package-"+s.Package.AnonymousResponseFileId.ToString("N"),_=>false});
    private static bool Valid(RereviewPackageSnapshot value, int id) => value.ArticleId == id && !string.IsNullOrWhiteSpace(value.Revision)
        &&value.DecisionId!=Guid.Empty&&value.SubmissionId!=Guid.Empty
        && value.Access != null && value.Files != null && value.Files.All(f => FileValid(f,value))
        && value.Files.Select(f => f.Key).Distinct().Count() == value.Files.Count
        && (!value.Access.CanUpload || value.DecisionId.HasValue && value.SubmissionId.HasValue && value.CleanFileId > 0 && value.ResponseFileId > 0
            && value.TargetReviewRound == value.SourceReviewRound + 1 && value.SourceReviewRound > 0
            &&value.Files.Count(f=>f.Kind=="SourceManuscript"&&f.Size>0)==1&&value.Files.Count(f=>f.Kind=="SourceResponse"&&f.Size>0)==1)
        &&(value.Stage!="Ready"||value.PackageCurrent)
        &&(value.Package==null||ReceiptValid(value.Package)&&value.Package.DecisionId==value.DecisionId&&value.Package.SubmissionId==value.SubmissionId)
        && (!value.PackageCurrent || value.Package != null &&value.Package.SourceReviewRound==value.SourceReviewRound&&value.Package.TargetReviewRound==value.TargetReviewRound&&value.Package.CleanFileId==value.CleanFileId&&value.Package.ResponseFileId==value.ResponseFileId
            &&value.Files.Count(f=>f.Kind=="RereviewManuscript"&&f.Size>0)==1&&value.Files.Count(f=>f.Kind=="RereviewResponse"&&f.Size>0)==1);
    public static RereviewPackageResult Read(int id)
    {
        string? role = WorkRole;
        if (id <= 0 || role == null) return new(false, "Vai trò hiện tại không được mở bộ file gửi phản biện lại.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        long session = JournalApiClient.CurrentSessionGeneration, generation = Interlocked.Read(ref _roleGeneration);
        var value = JournalApiClient.Read<RereviewPackageSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được bộ file gửi phản biện lại.", null);
        var scoped = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = generation, WorkRole = role };
        return Valid(scoped, id) && IsCurrent(scoped) ? new(true, null, scoped) : new(false, "Dữ liệu hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }

    internal sealed record Upload(RereviewPackageSnapshot Snapshot, Guid RequestId, IReadOnlyDictionary<string, string> Fields,
        IReadOnlyDictionary<string, (string Name, byte[] Bytes)> Files);
    internal static async Task<Upload> PrepareAsync(RereviewPackageSnapshot value, RereviewPackageDraft draft)
    {
        if (!GetPermissions(value).CanUpload) throw new InvalidOperationException(value.Access.BlockReason ?? "Không được lưu bộ file.");
        if (!draft.AuthorsRemoved || !draft.MetadataRemoved || !draft.ResponseAnonymized || !draft.ContentMatched)
            throw new ArgumentException("Chọn hai file và xác nhận đã ẩn danh, rà thuộc tính và đối chiếu nội dung.");
        FileStream Open(string path, bool response)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if ((response ? ext != ".pdf" : !new[] { ".pdf", ".doc", ".docx" }.Contains(ext))) throw new ArgumentException("Bản sửa dùng PDF/DOC/DOCX; Bản giải trình ẩn danh phải là PDF.");
            var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (file.Length < 1 || file.Length > 30L * 1024 * 1024) { file.Dispose(); throw new ArgumentException("Mỗi file phải lớn hơn 0 và không quá 30 MB."); }
            return file;
        }
        // Open both files before yielding so the pair approved in the modal stays locked until frozen.
        await using var manuscriptFile = Open(draft.ManuscriptPath, false);
        await using var responseFile = Open(draft.ResponsePath, true);
        async Task<byte[]> Freeze(FileStream file) { using var buffer = new MemoryStream(); await file.CopyToAsync(buffer).ConfigureAwait(false); return buffer.ToArray(); }
        var manuscript = (Name: "BanSuaAnDanh" + Path.GetExtension(draft.ManuscriptPath).ToLowerInvariant(), Bytes: await Freeze(manuscriptFile).ConfigureAwait(false));
        var response = (Name: "GiaiTrinhAnDanh_BM03.pdf", Bytes: await Freeze(responseFile).ConfigureAwait(false));
        if (!IsCurrent(value)) throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi trong khi đọc file.");
        var request = Guid.NewGuid();
        return new(value, request, new Dictionary<string, string> {
            ["RequestId"] = request.ToString(), ["ExpectedRevision"] = value.Revision, ["WorkRole"] = "Editor",
            ["DecisionId"] = value.DecisionId!.Value.ToString(), ["SubmissionId"] = value.SubmissionId!.Value.ToString(),
            ["CleanFileId"] = value.CleanFileId!.Value.ToString(), ["ResponseFileId"] = value.ResponseFileId!.Value.ToString(),
            ["AuthorsRemoved"] = "true", ["MetadataRemoved"] = "true", ["ResponseAnonymized"] = "true", ["ContentMatched"] = "true" },
            new Dictionary<string, (string, byte[])> { ["AnonymousManuscript"] = manuscript, ["AnonymousResponse"] = response });
    }
    internal static async Task<RereviewPackageResult> SendAsync(Upload upload, bool replay)
    {
        var s = upload.Snapshot;
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.", null);
        if (!replay && !GetPermissions(s).CanUpload) return new(false, "Không được lưu bộ file.", null);
        var result = await JournalApiClient.PostMultipartCommandAsync(Root(s.ArticleId), upload.Fields, upload.Files).ConfigureAwait(false);
        if (result.Value == null) return new(false, result.Error, null, result.OutcomeUncertain, result.ReloadRequired);
        if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Tải lại để kiểm tra.", null, true, true);
        try
        {
            var value = result.Value.Value.Deserialize<RereviewPackageSnapshot>(Json);
            if (value == null || !Valid(value, s.ArticleId) || value.SubmissionId != s.SubmissionId || value.DecisionId != s.DecisionId
                || !value.PackageCurrent || value.Package == null
                ||value.Package.Id==s.Package?.Id||value.Package.EditorId!=s.ActorId||value.Package.AtUtc==default
                ||value.Package.SourceReviewRound!=s.SourceReviewRound||value.Package.TargetReviewRound!=s.TargetReviewRound||value.Package.CleanFileId!=s.CleanFileId||value.Package.ResponseFileId!=s.ResponseFileId
                || value.Package.ManuscriptHash != Convert.ToHexString(SHA256.HashData(upload.Files["AnonymousManuscript"].Bytes))
                || value.Package.ResponseHash != Convert.ToHexString(SHA256.HashData(upload.Files["AnonymousResponse"].Bytes))
                ||value.Files.Single(f=>f.Kind=="RereviewManuscript").Size!=upload.Files["AnonymousManuscript"].Bytes.LongLength||value.Files.Single(f=>f.Kind=="RereviewResponse").Size!=upload.Files["AnonymousResponse"].Bytes.LongLength)
                return new(false, "Chưa xác nhận được bộ file đã lưu. Thử lại yêu cầu này.", null, true);
            return new(true, null, value with { ActorId = s.ActorId, SessionGeneration = s.SessionGeneration, RoleGeneration = s.RoleGeneration, WorkRole = s.WorkRole });
        }
        catch (JsonException) { return new(false, "Chưa đọc được kết quả lưu bộ file. Thử lại yêu cầu này.", null, true); }
    }
    public static async Task<ScreeningDownloadResult> DownloadAsync(RereviewPackageSnapshot snapshot, string key, string target, bool overwrite = false)
    {
        var file=snapshot.Files.SingleOrDefault(f=>f.Key==key);
        if (!GetPermissions(snapshot).CanDownload ||file==null||file.Size<1) return new(false, "File không thuộc hồ sơ, chưa xác nhận dung lượng hoặc thông tin đăng nhập đã thay đổi.");
        string? temporary = null;
        try
        {
            string path = Path.GetFullPath(target), directory = Path.GetDirectoryName(path)!;
            if (!Directory.Exists(directory) || !overwrite && File.Exists(path)) return new(false, "Kiểm tra thư mục hoặc chọn tên file khác.");
            temporary = Path.Combine(directory, ".jst-rereview-" + Guid.NewGuid().ToString("N") + ".partial");
            if (!await JournalApiClient.DownloadFileAsync(Root(snapshot.ArticleId) + "/files/" + Uri.EscapeDataString(key) + "?workRole=" + snapshot.WorkRole, temporary).ConfigureAwait(false))
                return new(false, JournalApiClient.LastError ?? "Chưa tải được file.");
            if (!IsCurrent(snapshot)) return new(false, "Thông tin đăng nhập đã thay đổi trong khi tải file.");
            if(new FileInfo(temporary).Length!=file.Size)return new(false,"Dung lượng file tải về không khớp hồ sơ. Hãy tải lại dữ liệu trước khi thử lại.");
            string? expectedHash=file.Kind=="RereviewManuscript"?snapshot.Package?.ManuscriptHash:file.Kind=="RereviewResponse"?snapshot.Package?.ResponseHash:null;
            if(expectedHash!=null){await using var stream=File.OpenRead(temporary);if(Convert.ToHexString(await SHA256.HashDataAsync(stream).ConfigureAwait(false))!=expectedHash)return new(false,"Nội dung file tải về không khớp bộ file đã lưu.");}
            File.Move(temporary, path, overwrite); temporary = null; return new(true, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { return new(false, "Không lưu được file: " + ex.Message); }
        finally { if (temporary != null) { try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
