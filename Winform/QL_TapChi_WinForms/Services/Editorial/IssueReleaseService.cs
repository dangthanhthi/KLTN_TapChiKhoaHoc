using System.Security.Cryptography;
using System.Text.Json;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;

public static class IssueReleaseService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static IssueReleaseService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/issue/{id}/release";
    public static bool IsCurrent(IssueReleaseSnapshot s) => AuthService.IsLoggedIn && CanOpen && s.WorkRole == WorkRole && s.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static IssueReleaseAccess GetPermissions(IssueReleaseSnapshot? s) => s != null && IsCurrent(s)
        ? s.Access with { CanSubmit=s.Access.CanSubmit && WorkRole=="Editor", CanReturn=s.Access.CanReturn && WorkRole=="EIC",CanApprove=s.Access.CanApprove && WorkRole=="EIC",CanPublish=s.Access.CanPublish && WorkRole=="EIC",CanSchedule=s.Access.CanSchedule && WorkRole=="EIC" }
        : new(false,false,false,false,false,false,"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
    public static (bool Supported, string? Error) GetAvailability()
    {
        if (!CanOpen) return (false, "Vai trò không được mở hồ sơ trình/duyệt phát hành.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung; string? role = WorkRole;
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (actor != AuthService.CurrentUser?.MaNguoiDung || role != WorkRole || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng trình/duyệt phát hành.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("issueReleaseVersion", out var v) && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng hồ sơ trình/duyệt phát hành.");
    }
    public static (bool Success,string? Error,IReadOnlyList<IssueReleaseQueueItem> Items) GetQueue()
    {
        if(WorkRole!="EIC")return(false,"Chỉ Tổng biên tập đọc hàng đợi phát hành.",[]);
        int? actor=AuthService.CurrentUser?.MaNguoiDung;long session=JournalApiClient.CurrentSessionGeneration,roleGeneration=Interlocked.Read(ref _roles);
        var availability=GetAvailability();if(!availability.Supported)return(false,availability.Error,[]);
        var items=JournalApiClient.Read<List<IssueReleaseQueueItem>>("/api/workflows/issue/release-queue");
        if(WorkRole!="EIC"||actor!=AuthService.CurrentUser?.MaNguoiDung||session!=JournalApiClient.CurrentSessionGeneration||roleGeneration!=Interlocked.Read(ref _roles))return(false,"Thông tin đăng nhập đã thay đổi.",[]);
        return items==null?(false,JournalApiClient.LastError,[]):(true,null,items);
    }
    private static bool Valid(IssueReleaseSnapshot s,int id)=>s.IssueId==id&&!string.IsNullOrWhiteSpace(s.Revision)
        &&s.Access!=null&&s.History!=null&&s.Actions!=null&&s.Findings!=null
        &&s.History.All(h=>h.IssueId==id&&h.Contents.IssueId==id&&h.Contents.Articles!=null)
        &&(s.Submission==null||s.History.Any(h=>h.Id==s.Submission.Id&&h.State==s.Submission.State));
    public static IssueReleaseResult Read(int id)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở hồ sơ.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, null);
        var value = JournalApiClient.Read<IssueReleaseSnapshot>(Root(id) + "?workRole=" + role);
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hồ sơ trình/duyệt phát hành.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    internal sealed record Pending(IssueReleaseSnapshot Snapshot,Guid RequestId,IssueReleaseDraft Draft,object Command);
    internal static bool Permitted(IssueReleaseSnapshot s,string action)
    {
        var p=GetPermissions(s);return action switch {"Submit"=>p.CanSubmit,"Return"=>p.CanReturn,"Approve"=>p.CanApprove,"Publish"=>p.CanPublish,"Schedule"=>p.CanSchedule,_=>false};
    }
    internal static Pending Prepare(IssueReleaseSnapshot s,IssueReleaseDraft draft)
    {
        if(!Permitted(s,draft.Action))throw new InvalidOperationException("Bạn chưa thể thực hiện thao tác này trên hồ sơ hiện tại.");
        if(!draft.ContentsChecked||draft.Note.Trim().Length is <10 or >2000)throw new ArgumentException("Xác nhận đối chiếu và nhập nội dung 10–2000 ký tự.");
        var frozen=draft with {Note=draft.Note.Trim()};Guid request=Guid.NewGuid();
        return new(s,request,frozen,new{requestId=request,expectedRevision=s.Revision,workRole=s.WorkRole,action=frozen.Action,
            preparationVersionId=(frozen.Action=="Submit"?s.CurrentContents:s.Submission?.Contents)?.Id,
            submissionId=frozen.Action=="Submit"?(Guid?)null:s.Submission?.Id,contentsChecked=true,note=frozen.Note});
    }
    internal static async Task<IssueReleaseResult> SendAsync(Pending p,bool retry)
    {
        var s=p.Snapshot;if(!IsCurrent(s))return new(false,"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.",null);
        if(!retry&&!Permitted(s,p.Draft.Action))return new(false,"Không được thực hiện thao tác này.",null);
        var result=await JournalApiClient.PostCommandAsync(Root(s.IssueId),p.Command);
        if(!IsCurrent(s))return new(false,"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.",null);
        if(result.Value==null)return new(false,result.Error,null,result.OutcomeUncertain,result.ReloadRequired);
        try{
            var value=result.Value?.Deserialize<IssueReleaseSnapshot>(Json);
            var expected=p.Draft.Action=="Submit"?s.CurrentContents:s.Submission?.Contents;
            string state=p.Draft.Action switch{"Submit"=>"Pending","Return"=>"Returned","Approve" or "Schedule"=>"Approved",_=>"Published"};
            string status=p.Draft.Action switch{"Submit"=>"Chờ duyệt phát hành","Return"=>"Yêu cầu chỉnh sửa","Approve" or "Schedule"=>"Đã duyệt phát hành",_=>"Đã xuất bản"};
            bool confirmed=value!=null&&Valid(value,s.IssueId)&&value.Submission!=null&&value.Submission.State==state&&value.Status==status
                &&value.Stage==state&&value.Revision!=s.Revision
                &&value.Submission.Contents.Id==expected?.Id&&JsonSerializer.Serialize(value.Submission.Contents,Json)==JsonSerializer.Serialize(expected,Json)
                &&(p.Draft.Action=="Submit"
                    ? value.Submission.EditorId==s.ActorId&&value.Submission.Note==p.Draft.Note&&value.Submission.Number==s.History.Count+1&&!s.History.Any(h=>h.Id==value.Submission.Id)
                    : value.Submission.Id==s.Submission?.Id)
                &&(p.Draft.Action is not ("Return" or "Approve") || value.Submission.DecisionActorId==s.ActorId&&value.Submission.DecisionNote==p.Draft.Note&&value.Submission.DecisionUtc!=null)
                &&(p.Draft.Action!="Publish" || value.Submission.PublishedUtc!=null&&value.Submission.DecisionActorId==s.Submission?.DecisionActorId&&value.Submission.DecisionNote==s.Submission?.DecisionNote)
                &&(p.Draft.Action!="Schedule" || value.ScheduledAtUtc!=null)
                &&value.Actions.Any(a=>a.Action==p.Draft.Action&&a.ActorId==s.ActorId&&a.WorkRole==s.WorkRole&&a.Note==p.Draft.Note&&JsonSerializer.Serialize(a.Submission,Json)==JsonSerializer.Serialize(value.Submission,Json));
            return confirmed?new(true,null,value! with{ActorId=s.ActorId,SessionGeneration=s.SessionGeneration,RoleGeneration=s.RoleGeneration,WorkRole=s.WorkRole})
                :new(false,"Chưa xác nhận đúng kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.",null,true);
        }catch(JsonException){return new(false,"Chưa đọc được kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.",null,true);}
    }
    internal static IEnumerable<IssuePreparationArticle> Files(IssueReleaseSnapshot s)=>(s.CurrentContents?.Articles??[]).Concat(s.History.SelectMany(h=>h.Contents.Articles));
    public static async Task<ScreeningDownloadResult> DownloadAsync(IssueReleaseSnapshot s,string key,string target,bool overwrite=false)
    {
        var file=Files(s).FirstOrDefault(c=>c.FileKey==key);
        if(!GetPermissions(s).CanDownloadFile||file?.PdfHash==null)return new(false,"File không thuộc hồ sơ hoặc thông tin đăng nhập đã thay đổi.");
        string? temp=null;
        try{string path=Path.GetFullPath(target);if(!Directory.Exists(Path.GetDirectoryName(path))||!overwrite&&File.Exists(path))return new(false,"Kiểm tra thư mục hoặc tên file.");
            temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            if(!await JournalApiClient.DownloadFileAsync(Root(s.IssueId)+"/files/"+Uri.EscapeDataString(key)+"?workRole="+s.WorkRole,temp))return new(false,JournalApiClient.LastError??"Chưa tải được PDF.");
            await using(var stream=File.OpenRead(temp))if(Convert.ToHexString(await SHA256.HashDataAsync(stream))!=file.PdfHash)return new(false,"PDF đã đổi. Tải lại hồ sơ.");
            if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi trong khi tải.");File.Move(temp,path,overwrite);temp=null;return new(true,null);
        }catch(Exception ex){return new(false,ex.Message);}finally{if(temp!=null){try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}}}
    }
}
