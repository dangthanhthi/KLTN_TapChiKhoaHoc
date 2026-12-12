using System.Security.Cryptography;
using System.Text.Json;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;

public static class IssuePreparationService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static long _roles;
    static IssuePreparationService() => AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
    private static string? WorkRole => AuthService.CurrentWorkRole switch { JournalWorkRole.Editor => "Editor", JournalWorkRole.EditorInChief => "EIC", _ => null };
    public static bool CanOpen => WorkRole != null;
    private static string Root(int id) => $"/api/workflows/issue/{id}/preparation";
    public static bool IsCurrent(IssuePreparationSnapshot s) => CanOpen && s.WorkRole == WorkRole && s.ActorId == AuthService.CurrentUser?.MaNguoiDung
        && s.SessionGeneration == JournalApiClient.CurrentSessionGeneration && s.RoleGeneration == Interlocked.Read(ref _roles);
    public static IssuePreparationAccess GetPermissions(IssuePreparationSnapshot? s) => s != null && IsCurrent(s)
        ? s.Access with { CanSave=s.Access.CanSave && WorkRole=="Editor" }
        : new(false,false,false,"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
    public static (bool Supported, string? Error) GetAvailability()
    {
        if (!CanOpen) return (false, "Vai trò không được mở hồ sơ xếp số.");
        int? actor = AuthService.CurrentUser?.MaNguoiDung; string? role = WorkRole;
        long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var status = JournalApiClient.Get("/api/workflows/status");
        if (actor != AuthService.CurrentUser?.MaNguoiDung || role != WorkRole || session != JournalApiClient.CurrentSessionGeneration || roles != Interlocked.Read(ref _roles))
            return (false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.");
        if (status == null) return (false, JournalApiClient.LastError ?? "Chưa kiểm tra được chức năng xếp số.");
        bool supported = status.Value.ValueKind == JsonValueKind.Object && status.Value.TryGetProperty("issuePreparationVersion", out var v) && v.TryGetInt32(out int version) && version >= 1;
        return (supported, supported ? null : "Hệ thống chưa được cập nhật chức năng hồ sơ xếp số.");
    }
    private static bool Valid(IssuePreparationSnapshot s,int id)=>s.IssueId==id&&!string.IsNullOrWhiteSpace(s.Revision)
        && s.Access!=null&&s.Rows!=null&&s.Candidates!=null&&s.History!=null&&s.Findings!=null
        && s.Candidates.Select(c=>c.ArticleId).Distinct().Count()==s.Candidates.Count
        && s.Rows.Select(r=>r.ArticleId).Distinct().Count()==s.Rows.Count
        && s.History.Select(v=>v.Id).Distinct().Count()==s.History.Count
        && s.Rows.All(r=>s.Candidates.Any(c=>c.ArticleId==r.ArticleId))
        && (s.Version==null||s.Version.IssueId==id&&s.Version.Articles!=null
            &&s.Version.Articles.Select(a=>a.ArticleId).Distinct().Count()==s.Version.Articles.Count&&s.History.Any(v=>v.Id==s.Version.Id));
    public static IssuePreparationResult Read(int id, bool selectedOnly = false)
    {
        string? role = WorkRole; if (role == null || id <= 0) return new(false, "Vai trò không được mở hồ sơ.", null);
        int? actor = AuthService.CurrentUser?.MaNguoiDung; long session = JournalApiClient.CurrentSessionGeneration, roles = Interlocked.Read(ref _roles);
        var available = GetAvailability(); if (!available.Supported) return new(false, available.Error, null);
        var value = JournalApiClient.Read<IssuePreparationSnapshot>(Root(id) + "?workRole=" + role + (selectedOnly ? "&selectedOnly=true" : ""));
        if (value == null) return new(false, JournalApiClient.LastError ?? "Chưa tải được hồ sơ xếp số.", null);
        value = value with { ActorId = actor, SessionGeneration = session, RoleGeneration = roles, WorkRole = role };
        return Valid(value, id) && IsCurrent(value) ? new(true, null, value) : new(false, "Hồ sơ hoặc thông tin đăng nhập không còn khớp. Hãy tải lại.", null);
    }
    internal sealed record Pending(IssuePreparationSnapshot Snapshot,Guid RequestId,IssuePreparationDraft Draft,object Command);
    internal static Pending Prepare(IssuePreparationSnapshot s,IssuePreparationDraft draft)
    {
        if(!GetPermissions(s).CanSave)throw new InvalidOperationException(s.Access.BlockReason??"Không được lưu hồ sơ xếp số.");
        if(!draft.ProofsChecked||draft.Note.Trim().Length is <10 or >2000||draft.Rows==null||draft.Rows.Count>200||draft.Rows.Select(r=>r.ArticleId).Distinct().Count()!=draft.Rows.Count)
            throw new ArgumentException("Đối chiếu PDF/phản hồi, ghi chú 10–2000 ký tự và không chọn trùng bài.");
        var rows=draft.Rows.Select(r=>r with{}).ToArray();
        foreach(var r in rows){var c=s.Candidates.SingleOrDefault(c=>c.ArticleId==r.ArticleId);if(c?.CanSelect!=true||c.EvidenceRevision!=r.EvidenceRevision)throw new ArgumentException(c?.UnavailableReason??"Bài hoặc phiên bản PDF đã đổi.");
            if(r.StartPage.HasValue!=r.EndPage.HasValue||r.StartPage<1||r.EndPage<r.StartPage||r.EndPage>1000000)throw new ArgumentException("Nhập đủ cặp trang hợp lệ hoặc để trống cả hai.");}
        var pages=rows.Where(r=>r.StartPage!=null).OrderBy(r=>r.StartPage).ToArray();for(int n=1;n<pages.Length;n++)if(pages[n].StartPage<=pages[n-1].EndPage)throw new ArgumentException("Khoảng trang bị chồng.");
        Guid request=Guid.NewGuid();var frozen=new IssuePreparationDraft(rows,true,draft.Note.Trim());
        return new(s,request,frozen,new{RequestId=request,ExpectedRevision=s.Revision,WorkRole="Editor",ProofsChecked=true,Note=frozen.Note,Rows=rows});
    }
    internal static async Task<IssuePreparationResult> SendAsync(Pending p,bool retry)
    {
        var s=p.Snapshot;if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi.",null);
        if(!retry&&!GetPermissions(s).CanSave)return new(false,"Không được lưu hồ sơ.",null);
        var result=await JournalApiClient.PostCommandAsync(Root(s.IssueId),p.Command).ConfigureAwait(false);
        if(result.Value==null)return new(false,result.Error,null,result.OutcomeUncertain,result.ReloadRequired);
        if(!IsCurrent(s))return new(false,"Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ.",null,true,true);
        try{
            var value=result.Value.Value.Deserialize<IssuePreparationSnapshot>(Json);var version=value?.Version;
            bool confirmed=value!=null&&Valid(value,s.IssueId)&&version!=null&&version.Id!=s.Version?.Id&&version.Number==s.History.Count+1
                &&version.EditorId==s.ActorId&&version.ProofsChecked&&version.Note==p.Draft.Note&&version.Articles.Count==p.Draft.Rows.Count
                &&version.IssueTitle==s.Title&&version.Volume==s.Volume&&version.IssueNumber==s.Number&&version.Year==s.Year&&version.PlannedDate==s.PlannedDate
                &&value.Rows.Count==p.Draft.Rows.Count&&value.Title==s.Title&&value.Volume==s.Volume&&value.Number==s.Number&&value.Year==s.Year&&value.PlannedDate==s.PlannedDate;
            if(confirmed)confirmed=p.Draft.Rows.All(row=>{
                var before=s.Candidates.Single(c=>c.ArticleId==row.ArticleId);var after=version!.Articles.SingleOrDefault(c=>c.ArticleId==row.ArticleId);
                return after!=null&&after.StartPage==row.StartPage&&after.EndPage==row.EndPage&&after.IssueId==s.IssueId
                    &&after.ProofVersionId==before.ProofVersionId&&after.PdfHash==before.PdfHash&&after.Doi==before.Doi&&after.DoiState==before.DoiState
                    &&value!.Rows.Any(r=>r.ArticleId==row.ArticleId&&r.StartPage==row.StartPage&&r.EndPage==row.EndPage);
            });
            return confirmed?new(true,null,value! with{ActorId=s.ActorId,SessionGeneration=s.SessionGeneration,RoleGeneration=s.RoleGeneration,WorkRole=s.WorkRole})
                :new(false,"Chưa xác nhận đúng thành phần/trang đã lưu. Thử lại yêu cầu này.",null,true);
        }catch(JsonException){return new(false,"Chưa đọc được kết quả. Thử lại yêu cầu này.",null,true);}
    }
    public static async Task<ScreeningDownloadResult> DownloadAsync(IssuePreparationSnapshot s,string key,string target,bool overwrite=false)
    {
        var file=s.Candidates.Concat(s.History.SelectMany(v=>v.Articles)).FirstOrDefault(c=>c.FileKey==key);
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
