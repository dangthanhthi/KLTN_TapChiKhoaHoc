using System.Text.Json;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;
public static class IssueDraftDeletionService
{
    private static long _roles;
    static IssueDraftDeletionService()=>AuthService.OnRoleModeChanged+=()=>Interlocked.Increment(ref _roles);
    public static bool IsCurrent(IssueDraftDeletionSnapshot s)=>AuthService.IsActingAsEIC()&&s.ActorId==AuthService.CurrentUser?.MaNguoiDung
        &&s.Session==JournalApiClient.CurrentSessionGeneration&&s.Role==AuthService.ActiveRoleMode
        &&s.RoleGeneration==Interlocked.Read(ref _roles);
    public static async Task<IssueDraftDeletionReadResult> ReadAsync(int id)
    {
        if(!AuthService.IsActingAsEIC()||id<=0)return new(false,"Chỉ Tổng biên tập được xóa số nháp.",null);
        var pin=new NguoiDungService.SelfProfilePin();long session=JournalApiClient.CurrentSessionGeneration, roles=Interlocked.Read(ref _roles);string role=AuthService.ActiveRoleMode;
        var result=await JournalApiClient.GetReadAsync($"/api/workflows/issue/{id}/draft-deletion?workRole=EIC");
        if(!pin.IsCurrent)return new(false,"Thông tin đăng nhập hoặc vai trò đã thay đổi.",null);
        if(result.Value==null)return new(false,result.Error??"Chưa đọc được điều kiện xóa số nháp.",null);
        try{var s=result.Value.Value.Deserialize<IssueDraftDeletionSnapshot>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if(s==null||s.IssueId!=id||s.ArticleCount<0||string.IsNullOrWhiteSpace(s.Revision))return new(false,"Chưa xác minh được số nháp.",null);
            s=s with{ActorId=pin.Id,Session=session,Role=role,RoleGeneration=roles};return IsCurrent(s)?new(true,null,s):new(false,"Vai trò đã thay đổi.",null);
        }catch(JsonException){return new(false,"Chưa đọc được phản hồi điều kiện xóa.",null);}
    }
    private sealed record Receipt(int IssueId,string Title,int ReturnedArticles,DateTime DeletedUtc,Guid RequestId);
    public static async Task<IssueDraftDeletionResult> DeleteAsync(IssueDraftDeletionSnapshot s)
    {
        if(!IsCurrent(s)||!s.CanDelete)return new(false,s.BlockReason??"Hồ sơ hoặc vai trò không còn phù hợp.",0);
        Guid request=Guid.NewGuid();var result=await JournalApiClient.PostCommandPinnedAsync($"/api/workflows/issue/{s.IssueId}/draft-deletion",new{RequestId=request,ExpectedRevision=s.Revision,WorkRole="EIC"},s.Session);
        if(!IsCurrent(s))return new(false,"Phiên đã thay đổi sau khi gửi; mở lại danh sách để kiểm tra kết quả.",0,true,true);
        if(result.Value==null)return new(false,result.Error,0,result.OutcomeUncertain,result.ReloadRequired);
        try{var receipt=result.Value.Value.Deserialize<Receipt>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            bool ok=receipt?.IssueId==s.IssueId&&receipt.RequestId==request&&receipt.Title==s.Title&&receipt.ReturnedArticles==s.ArticleCount;
            return ok?new(true,null,receipt!.ReturnedArticles):new(false,"Chưa xác nhận được kết quả xóa. Mở lại danh sách để kiểm tra.",0,true,true);
        }catch(JsonException){return new(false,"Chưa đọc được kết quả xóa. Mở lại danh sách để kiểm tra.",0,true,true);}
    }
}
