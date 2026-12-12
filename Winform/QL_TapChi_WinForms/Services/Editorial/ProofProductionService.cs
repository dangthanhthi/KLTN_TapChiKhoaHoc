using System.Security.Cryptography;
using System.Text.Json;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;

public static class ProofProductionService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static ProofProductionService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/proof-production";
    public static bool IsCurrent(ProofProductionSnapshot s) => AuthService.IsLoggedIn && CanOpen && s.WorkRole == WorkRole && s.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static ProofProductionAccess GetPermissions(ProofProductionSnapshot? s) => s != null && IsCurrent(s)
        ? s.Access with { CanUpload = s.Access.CanUpload && WorkRole == "Editor", CanSend = s.Access.CanSend && WorkRole == "Editor", CanComplete = s.Access.CanComplete && WorkRole == "Editor" }
        : new(false, false, false, false, false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
    public static (bool Supported, string? Error) GetAvailability()
    {
        if (!CanOpen) return (false, "Vai trò không được mở hồ sơ chế bản.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung; string? role = WorkRole;
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (actor != AuthService.CurrentUser?.MaNguoiDung || role != WorkRole || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng chế bản.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("proofProductionVersion", out var v) && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng chế bản và bản in thử.");
    }
    private static bool Valid(ProofProductionSnapshot s, int id) => s.ArticleId == id && !string.IsNullOrWhiteSpace(s.Revision)
        && s.Access != null && s.Files != null && s.History != null && s.Responses != null
        && s.Files.Select(f => f.Key).Distinct().Count() == s.Files.Count && s.History.Select(v => v.Id).Distinct().Count() == s.History.Count
        && s.Files.All(f => !string.IsNullOrWhiteSpace(f.Key) && !string.IsNullOrWhiteSpace(f.Hash) && f.Size > 0)
        && (!s.Access.CanSend || s.Version != null && s.Version.ProofId == null && s.BasisCurrent)
        && (!s.Access.CanComplete || s.Version != null && s.Proof is { Current: true, State: "Approved" } && s.BasisCurrent)
        && (s.Version == null || s.History.Any(v => v.Id == s.Version.Id && v.FileId == s.Version.FileId && v.Hash == s.Version.Hash));
    public static ProofProductionResult Read(int id)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở hồ sơ.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, null);
        var value = JournalApiClient.Read<ProofProductionSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hồ sơ chế bản.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    internal sealed record Pending(ProofProductionSnapshot Snapshot, Guid RequestId, string Action, object? Command,
        IReadOnlyDictionary<string,string>? Fields, IReadOnlyDictionary<string,(string Name,byte[] Bytes)>? Files,
        ProofProductionUploadDraft? UploadDraft, ProofProductionSendDraft? SendDraft);
    internal static async Task<Pending> PrepareUploadAsync(ProofProductionSnapshot s, ProofProductionUploadDraft draft)
    {
        if (!GetPermissions(s).CanUpload || s.Basis == null) throw new InvalidOperationException(s.Access.BlockReason ?? "Không được lưu bản in thử.");
        if (!draft.SourceCompared || !draft.FormattingOnly || draft.InternalNote.Trim().Length is < 10 or > 2000
            || Path.GetExtension(draft.PdfPath).ToLowerInvariant() != ".pdf") throw new ArgumentException("Chọn PDF, nhập ghi chú và xác nhận đã đối chiếu, chỉ sửa hình thức.");
        byte[] bytes;
        await using (var stream = new FileStream(draft.PdfPath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
            if (stream.Length < 5 || stream.Length > 30 * 1024 * 1024) throw new ArgumentException("PDF lớn hơn 0 và không quá 30 MB.");
            using var buffer = new MemoryStream(); await stream.CopyToAsync(buffer); bytes = buffer.ToArray();
        }
        if (System.Text.Encoding.ASCII.GetString(bytes,0,5) != "%PDF-") throw new ArgumentException("Nội dung file không phải PDF.");
        if (!IsCurrent(s)) throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi trong khi đọc file.");
        var request = Guid.NewGuid();
        return new(s, request, "Upload", null, new Dictionary<string,string> { ["RequestId"] = request.ToString(), ["ExpectedRevision"] = s.Revision,
            ["WorkRole"] = "Editor", ["DecisionId"] = s.Basis.DecisionId.ToString(), ["SourceFileId"] = s.Basis.SourceFileId.ToString(),
            ["SourceCompared"] = "true", ["FormattingOnly"] = "true", ["InternalNote"] = draft.InternalNote.Trim() },
            new Dictionary<string,(string,byte[])> { ["Pdf"] = ("BanInThu.pdf", bytes) }, draft, null);
    }
    internal static Pending PrepareCommand(ProofProductionSnapshot s, string action, ProofProductionSendDraft? draft)
    {
        var a = GetPermissions(s);
        if (s.Version == null || !(action == "Send" ? a.CanSend : action == "Complete" && a.CanComplete)) throw new InvalidOperationException(a.BlockReason ?? "Chưa đủ điều kiện xử lý.");
        if (action == "Send" && (draft == null || draft.Instructions.Trim().Length is < 10 or > 2000
            || draft.Deadline < TimeZoneHelper.VietnamNow.AddHours(2) || draft.Deadline > TimeZoneHelper.VietnamNow.AddDays(30))) throw new ArgumentException("Nhập hướng dẫn và hạn từ 2 giờ đến 30 ngày.");
        Guid request = Guid.NewGuid();
        return new(s, request, action, new { RequestId = request, ExpectedRevision = s.Revision, WorkRole = "Editor", Action = action,
            VersionId = s.Version.Id, Deadline = draft == null ? (DateTime?)null : DateTime.SpecifyKind(draft.Deadline, DateTimeKind.Unspecified), Instructions = draft?.Instructions.Trim() ?? "" }, null, null, null, draft);
    }
    internal static async Task<ProofProductionResult> SendAsync(Pending p, bool replay)
    {
        var s = p.Snapshot; if (!IsCurrent(s)) return new(false, "Thông tin đăng nhập đã thay đổi.", null);
        var a = GetPermissions(s);
        if (!replay && !(p.Action == "Upload" ? a.CanUpload : p.Action == "Send" ? a.CanSend : a.CanComplete)) return new(false,a.BlockReason,null);
        var result = p.Action == "Upload" ? await JournalApiClient.PostMultipartCommandAsync(Root(s.ArticleId)+"/upload",p.Fields!,p.Files!).ConfigureAwait(false)
            : await JournalApiClient.PostCommandAsync(Root(s.ArticleId),p.Command!).ConfigureAwait(false);
        if (result.Value == null) return new(false,result.Error,null,result.OutcomeUncertain,result.ReloadRequired);
        if (!IsCurrent(s)) return new(false,"Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ.",null,true,true);
        try {
            var value = result.Value.Value.Deserialize<ProofProductionSnapshot>(Json); var v = value?.Version;
            bool confirmed = value != null && Valid(value,s.ArticleId) && v != null && value.Basis?.DecisionId == s.Basis?.DecisionId && v.Basis == s.Basis;
            if (confirmed) confirmed = p.Action switch {
                "Upload" => v!.Id != s.Version?.Id && v.Number == s.History.Count + 1 && v.EditorId == s.ActorId && v.ProofId == null
                    && v.Hash == Convert.ToHexString(SHA256.HashData(p.Files!["Pdf"].Bytes)) && v.InternalNote == p.UploadDraft!.InternalNote.Trim(),
                "Send" => v!.Id == s.Version?.Id && value!.Proof is { State:"Pending",Current:true } proof && v.ProofId == proof.Id
                    && proof.FileId == v.FileId && proof.Instructions == p.SendDraft!.Instructions.Trim() && proof.Deadline == p.SendDraft.Deadline,
                "Complete" => v!.Id == s.Version?.Id && v.CompletedAtUtc != null && value!.Stage == "Ready" && value.ArticleStatus == "Sẵn sàng xuất bản"
                    && value.Proof is { State:"Approved",Current:true }, _ => false };
            return confirmed ? new(true,null,value! with {ActorId=s.ActorId,SessionGeneration=s.SessionGeneration,RoleGeneration=s.RoleGeneration,WorkRole=s.WorkRole})
                : new(false,"Chưa xác nhận được đúng phiên bản đã gửi. Thử lại yêu cầu này.",null,true);
        } catch(JsonException) { return new(false,"Chưa đọc được kết quả. Thử lại yêu cầu này.",null,true); }
    }
    public static async Task<ScreeningDownloadResult> DownloadAsync(ProofProductionSnapshot s,string key,string target,bool overwrite=false)
    {
        if (!GetPermissions(s).CanDownloadFile || !s.Files.Any(f=>f.Key==key)) return new(false,"File không thuộc hồ sơ hoặc thông tin đăng nhập đã thay đổi.");
        string? temp=null;
        try { string path=Path.GetFullPath(target); if(!Directory.Exists(Path.GetDirectoryName(path)) || !overwrite && File.Exists(path)) return new(false,"Kiểm tra thư mục hoặc tên file.");
            temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            if(!await JournalApiClient.DownloadFileAsync(Root(s.ArticleId)+"/files/"+Uri.EscapeDataString(key)+"?workRole="+s.WorkRole,temp))
                return new(false,JournalApiClient.LastError ?? "Chưa tải được file.");
            if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi trong khi tải.");
            await using(var stream=File.OpenRead(temp)) if(Convert.ToHexString(await SHA256.HashDataAsync(stream))!=s.Files.Single(f=>f.Key==key).Hash)return new(false,"Nội dung file đã đổi. Hãy tải lại hồ sơ.");
            if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi trong khi kiểm tra file.");
            File.Move(temp,path,overwrite);temp=null;return new(true,null);
        }catch(Exception ex){return new(false,ex.Message);}finally{if(temp!=null){try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}}}
    }
}
