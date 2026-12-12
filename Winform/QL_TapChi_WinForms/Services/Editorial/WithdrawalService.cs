using System.Security.Cryptography;
using System.Text.Json;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;

public static class WithdrawalService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static WithdrawalService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/article/{id}/withdrawal-dossier";
    public static bool IsCurrent(WithdrawalSnapshot s) => AuthService.IsLoggedIn && CanOpen && s.WorkRole == WorkRole && s.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static WithdrawalAccess GetPermissions(WithdrawalSnapshot? s) => s != null && IsCurrent(s)
        ? s.Access with { CanSubmit=s.Access.CanSubmit && WorkRole=="Editor", CanReturn=s.Access.CanReturn && WorkRole=="EIC",CanApprove=s.Access.CanApprove && WorkRole=="EIC",CanReject=s.Access.CanReject && WorkRole=="EIC",CanSave=s.Access.CanSave && WorkRole=="Editor" }
        : new(false,false,false,false,false,false,false,"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
    public static (bool Supported, string? Error) GetAvailability()
    {
        if (!CanOpen) return (false, "Vai trò không được mở hồ sơ yêu cầu rút bài.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung; string? role = WorkRole;
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (actor != AuthService.CurrentUser?.MaNguoiDung || role != WorkRole || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng yêu cầu rút bài.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("withdrawalDossierVersion", out var v) && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng hồ sơ yêu cầu rút bài.");
    }
    public static (bool Success,string? Error,IReadOnlyList<WithdrawalQueueItem> Items) GetQueue()
    {
        if(WorkRole!="EIC")return(false,"Chỉ Tổng biên tập đọc hàng đợi yêu cầu rút bài.",[]);
        int? actor=AuthService.CurrentUser?.MaNguoiDung;long session=JournalApiClient.CurrentSessionGeneration,roleGeneration=Interlocked.Read(ref _roles);
        var availability=GetAvailability();if(!availability.Supported)return(false,availability.Error,[]);
        var items=JournalApiClient.Read<List<WithdrawalQueueItem>>("/api/workflows/withdrawal-dossier-queue");
        if(WorkRole!="EIC"||actor!=AuthService.CurrentUser?.MaNguoiDung||session!=JournalApiClient.CurrentSessionGeneration||roleGeneration!=Interlocked.Read(ref _roles))return(false,"Thông tin đăng nhập đã thay đổi.",[]);
        return items==null?(false,JournalApiClient.LastError,[]):(true,null,items);
    }
    public static (bool Success,string? Error,IReadOnlyList<WithdrawalInboxItem> Items) GetInbox()
    {
      if(WorkRole!="Editor")return(false,"Chỉ Biên tập viên đọc danh sách yêu cầu rút bài.",[]);
      var actor=AuthService.CurrentUser?.MaNguoiDung;long session=JournalApiClient.CurrentSessionGeneration,roles=Interlocked.Read(ref _roles);
      var a=GetAvailability();if(!a.Supported)return(false,a.Error,[]);
      var rows=JournalApiClient.Read<List<WithdrawalInboxItem>>("/api/workflows/withdrawal-dossier-inbox");
      if(WorkRole!="Editor"||actor!=AuthService.CurrentUser?.MaNguoiDung||session!=JournalApiClient.CurrentSessionGeneration||roles!=Interlocked.Read(ref _roles))return(false,"Thông tin đăng nhập đã thay đổi.",[]);
      return rows==null?(false,JournalApiClient.LastError,[]):(true,null,rows);
    }
    private static bool Valid(WithdrawalSnapshot s,int id)=>s.ArticleId==id&&!string.IsNullOrWhiteSpace(s.Revision)&&s.Access!=null&&s.Requests!=null&&s.History!=null&&s.Actions!=null&&s.History.All(v=>v.Evidence!=null&&v.Basis!=null)&&
        (s.Version==null||s.History.Any(v=>v.Id==s.Version.Id&&v.State==s.Version.State));
    public static WithdrawalResult Read(int id)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở hồ sơ.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, null);
        var value = JournalApiClient.Read<WithdrawalSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hồ sơ yêu cầu rút bài.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    internal sealed record Pending(WithdrawalSnapshot Snapshot,Guid RequestId,WithdrawalDraft Draft,IReadOnlyDictionary<string,string> Fields,IReadOnlyDictionary<string,(string Name,byte[] Bytes)> Files);
    internal static bool Permitted(WithdrawalSnapshot s,string action)
    {
        var p=GetPermissions(s);return action switch {"Save"=>p.CanSave,"Submit"=>p.CanSubmit,"Return"=>p.CanReturn,"Approve"=>p.CanApprove,"Reject"=>p.CanReject,_=>false};
    }
    internal static async Task<Pending> PrepareAsync(WithdrawalSnapshot s,WithdrawalDraft draft)
    {
        if(!Permitted(s,draft.Action)||s.Basis==null)throw new InvalidOperationException("Bạn chưa thể thực hiện thao tác này trên hồ sơ hiện tại.");
        if(!draft.RequestReviewed||draft.Note.Trim().Length is <10 or >2000||draft.ConsentNote.Length>2000||draft.AuthorMessage.Length>2000)throw new ArgumentException("Đối chiếu yêu cầu và nhập lý do 10–2000 ký tự.");
        if(draft.Action=="Save"&&(draft.ConsentNote.Trim().Length<20||draft.ConsentStatus is not ("AllAgreed" or "Incomplete" or "Disputed")||draft.Recommendation is not ("ApproveWithdrawal" or "RejectWithdrawal")))throw new ArgumentException("Nhập tình trạng, bằng chứng đồng thuận và đề xuất.");
        if(draft.Action is "Approve" or "Reject" && draft.AuthorMessage.Trim().Length<10)throw new ArgumentException("Nhập thông báo tác giả riêng từ 10 ký tự.");
        var files=new Dictionary<string,(string,byte[])>();
        if(draft.Action=="Save"&&!string.IsNullOrWhiteSpace(draft.EvidencePath)){
            if(Path.GetExtension(draft.EvidencePath).ToLowerInvariant()!=".pdf")throw new ArgumentException("Chọn PDF bằng chứng.");
            await using var stream=new FileStream(draft.EvidencePath,FileMode.Open,FileAccess.Read,FileShare.Read);if(stream.Length<5||stream.Length>30*1024*1024)throw new ArgumentException("PDF không quá 30 MB.");
            using var buffer=new MemoryStream();await stream.CopyToAsync(buffer);byte[] bytes=buffer.ToArray();if(System.Text.Encoding.ASCII.GetString(bytes,0,5)!="%PDF-")throw new ArgumentException("Nội dung không phải PDF.");files["Evidence"]=(Path.GetFileName(draft.EvidencePath),bytes);
        }
        if(draft.Action=="Save"&&files.Count==0&&s.Version==null)throw new ArgumentException("Chọn tài liệu xác minh (PDF).");
        if(!IsCurrent(s))throw new InvalidOperationException("Thông tin đăng nhập đã thay đổi khi đọc file.");Guid request=Guid.NewGuid();var d=draft with{ConsentNote=draft.ConsentNote.Trim(),Note=draft.Note.Trim(),AuthorMessage=draft.AuthorMessage.Trim()};
        var fields=new Dictionary<string,string>{["RequestId"]=request.ToString(),["ExpectedRevision"]=s.Revision,["WorkRole"]=s.WorkRole,["Action"]=d.Action,["WithdrawalRequestId"]=s.Basis.RequestId.ToString(),["RequestReviewed"]="true",["ConsentStatus"]=d.ConsentStatus,["ConsentNote"]=d.ConsentNote,["Recommendation"]=d.Recommendation,["Note"]=d.Note,["AuthorMessage"]=d.AuthorMessage};if(s.Version!=null)fields["VersionId"]=s.Version.Id.ToString();
        return new(s,request,d,fields,files);
    }
    internal static async Task<WithdrawalResult> SendAsync(Pending p,bool retry)
    {
        var s=p.Snapshot;if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi.",null);if(!retry&&!Permitted(s,p.Draft.Action))return new(false,"Không có quyền thao tác.",null);
        var result=await JournalApiClient.PostMultipartCommandAsync(Root(s.ArticleId),p.Fields,p.Files);if(result.Value==null)return new(false,result.Error,null,result.OutcomeUncertain,result.ReloadRequired);if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi sau khi gửi.",null,true,true);
        try{
            var value=result.Value.Value.Deserialize<WithdrawalSnapshot>(Json);var v=value?.Version;string expected=p.Draft.Action switch{"Save"=>"Editing","Submit"=>"PendingEic","Return"=>"Returned","Approve"=>"Approved",_=>"Rejected"};
            bool ok=value!=null&&Valid(value,s.ArticleId)&&v!=null&&value.Stage==expected&&v.State==expected&&value.Revision!=s.Revision&&v.Basis.RequestId==s.Basis!.RequestId
                &&JsonSerializer.Serialize(v.Basis,Json)==JsonSerializer.Serialize(p.Draft.Action=="Save"?s.Basis:s.Version?.Basis,Json)
                &&value.Actions.Any(a=>a.Action==p.Draft.Action&&a.ActorId==s.ActorId&&a.Note==p.Draft.Note&&JsonSerializer.Serialize(a.Version,Json)==JsonSerializer.Serialize(v,Json));
            if(ok)ok=p.Draft.Action switch{
                "Save"=>v!.Id!=s.Version?.Id&&v.Number==s.History.Count+1&&v.EditorId==s.ActorId&&v.ConsentNote==p.Draft.ConsentNote&&v.ConsentStatus==p.Draft.ConsentStatus&&v.Recommendation==p.Draft.Recommendation&&v.Note==p.Draft.Note&&v.Evidence.Hash==(p.Files.TryGetValue("Evidence",out var f)?Convert.ToHexString(SHA256.HashData(f.Bytes)):s.Version!.Evidence.Hash),
                "Submit"=>v!.Id==s.Version?.Id&&v.SubmittedUtc!=null&&v.SubmissionNote==p.Draft.Note,
                "Return"=>v!.Id==s.Version?.Id&&v.DecisionActorId==s.ActorId&&v.DecisionNote==p.Draft.Note,
                _=>v!.Id==s.Version?.Id&&v.DecisionActorId==s.ActorId&&v.DecisionNote==p.Draft.Note&&v.AuthorMessage==p.Draft.AuthorMessage&&(p.Draft.Action!="Approve"||value!.ArticleStatus=="Đã rút")};
            return ok?new(true,null,value! with{ActorId=s.ActorId,SessionGeneration=s.SessionGeneration,RoleGeneration=s.RoleGeneration,WorkRole=s.WorkRole}):new(false,"Chưa xác nhận đúng hồ sơ và kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.",null,true);
        }catch(JsonException){return new(false,"Chưa đọc được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.",null,true);}
    }
    internal static IEnumerable<WithdrawalEvidence> Files(WithdrawalSnapshot s)=>s.History.Select(v=>v.Evidence).DistinctBy(e=>e.Id);
    public static async Task<ScreeningDownloadResult> DownloadAsync(WithdrawalSnapshot s,string key,string target,bool overwrite=false)
    {
        var file=Files(s).FirstOrDefault(c=>c.Key==key);
        if(!GetPermissions(s).CanDownloadFile||file?.Hash==null)return new(false,"File không thuộc hồ sơ hoặc thông tin đăng nhập đã thay đổi.");
        string? temp=null;
        try{string path=Path.GetFullPath(target);if(!Directory.Exists(Path.GetDirectoryName(path))||!overwrite&&File.Exists(path))return new(false,"Kiểm tra thư mục hoặc tên file.");
            temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            if(!await JournalApiClient.DownloadFileAsync(Root(s.ArticleId)+"/files/"+Uri.EscapeDataString(key)+"?workRole="+s.WorkRole,temp))return new(false,JournalApiClient.LastError??"Chưa tải được PDF.");
            await using(var stream=File.OpenRead(temp))if(Convert.ToHexString(await SHA256.HashDataAsync(stream))!=file.Hash)return new(false,"PDF đã đổi. Tải lại hồ sơ.");
            if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi trong khi tải.");File.Move(temp,path,overwrite);temp=null;return new(true,null);
        }catch(Exception ex){return new(false,ex.Message);}finally{if(temp!=null){try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}}}
    }
}
