using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;

public sealed record DoiManagementState(int ArticleId,string? MaDOI,string State,DateTime? CheckedUtc,string Revision,bool CanSave,bool CanVerify,string? BlockReason);
public sealed record DoiManagementResult(bool Success,string? Message,DoiManagementState? State,bool ReloadRequired=false);
public sealed record DoiManagementBatchResult(bool Success,string? Message,int GeneratedCount,int SkippedCount,bool ReloadRequired=false);

public static class DoiManagementService
{
    public static bool CanGenerate(DoiManagementState state) => CanGenerate(state, false);
    public static bool CanGenerate(DoiManagementState state,bool replaceExisting) => state.CanSave && state.State!="Verified" && (replaceExisting || string.IsNullOrWhiteSpace(state.MaDOI));
    private static string Root(int id)=>$"/api/editorial-articles/{id}/doi";
    public static bool IsCurrent(IssuePreparationSnapshot source)=>AuthService.IsLoggedIn&&IssuePreparationService.IsCurrent(source)
        &&AuthService.CurrentWorkRole==JournalWorkRole.Editor;
    public static DoiManagementResult Read(IssuePreparationSnapshot source,int articleId)
    {
        if(!AuthService.IsLoggedIn||!IsCurrent(source)||!source.Rows.Any(r=>r.ArticleId==articleId))return new(false,"Phiên hoặc bài trong số đã thay đổi.",null);
        var state=JournalApiClient.Read<DoiManagementState>(Root(articleId)+"?issueId="+source.IssueId);
        if(!IsCurrent(source))return new(false,"Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.",null);
        return Valid(state,articleId)?new(true,null,state):new(false,JournalApiClient.LastError??"Chưa đọc được trạng thái DOI. Hãy tải lại.",null);
    }
    private static bool Valid(DoiManagementState? state,int id)=>state!=null&&state.ArticleId==id&&!string.IsNullOrWhiteSpace(state.Revision)
        &&state.State is "Unassigned" or "Pending" or "Failed" or "Verified";
    public static async Task<DoiManagementResult> SaveAsync(IssuePreparationSnapshot source,DoiManagementState state,string? value)
    {
        if(!IsCurrent(source)||!IssuePreparationService.GetPermissions(source).CanSave||!state.CanSave||!source.Rows.Any(r=>r.ArticleId==state.ArticleId))return new(false,"Không được sửa DOI trong phiên hoặc hồ sơ này.",null);
        if(!BaiBaoService.ChuanHoaVaKiemTraDoi(value,out var normalized,out var error))return new(false,error,null);
        var result=await Send(source,state,Root(state.ArticleId),new{MaDOI=normalized,ExpectedRevision=state.Revision,IssueId=source.IssueId},normalized);
        return result.Success&&result.State?.MaDOI!=normalized?new(false,"DOI đọc lại chưa khớp mã vừa lưu. Mở lại hồ sơ để kiểm tra.",null,true):result;
    }
    public static Task<DoiManagementResult> GenerateAsync(IssuePreparationSnapshot source,DoiManagementState state) => GenerateAsync(source,state,false);
    public static async Task<DoiManagementBatchResult> GenerateBatchAsync(IssuePreparationSnapshot source,bool replaceExisting=false)
    {
        bool en=LanguageService.CurrentLanguage=="en";
        if(!IsCurrent(source)||!IssuePreparationService.GetPermissions(source).CanSave)
            return new(false,"Không được cấp DOI trong phiên hoặc hồ sơ này.",0,0);
        if(source.Rows.Count==0)
            return new(false,en?"Add articles to the issue before assigning DOIs.":"Cần thêm bài vào số trước khi cấp DOI.",0,0);
        if(source.Rows.Any(row=>!source.Candidates.Any(c=>c.ArticleId==row.ArticleId&&c.IssueId==source.IssueId)))
            return new(false,en?"Save the current issue composition before assigning DOIs.":"Cần lưu danh sách bài trong số trước khi cấp DOI.",0,0);
        var targetArticles=source.Candidates
            .Where(c=>c.IssueId==source.IssueId&&source.Rows.Any(r=>r.ArticleId==c.ArticleId)&&(replaceExisting||string.IsNullOrWhiteSpace(c.Doi)))
            .ToList();
        if(targetArticles.Count==0)
            return new(true,en?"All articles in this issue already have a DOI. Registration verification is a separate step.":"Các bài trong số đã có mã DOI. Việc xác thực đăng ký DOI được thực hiện riêng.",0,source.Rows.Count);
        int generated=0,skipped=source.Rows.Count-targetArticles.Count;bool reloadRequired=false;string? failure=null;
        foreach(var art in targetArticles)
        {
            if(!IsCurrent(source))return new(false,"Thông tin đăng nhập hoặc hồ sơ đã thay đổi trong khi cấp DOI.",generated,skipped,true);
            var readState=await Task.Run(()=>Read(source,art.ArticleId)).ConfigureAwait(false);
            if(!readState.Success||readState.State==null)
            {failure=readState.Message??(en?"Cannot read the current DOI state.":"Chưa đọc được trạng thái DOI hiện tại.");reloadRequired=true;break;}
            if(!CanGenerate(readState.State,replaceExisting))
            {
                if(readState.State.State=="Verified"||!replaceExisting&&!string.IsNullOrWhiteSpace(readState.State.MaDOI)){skipped++;continue;}
                failure=readState.State.BlockReason??(en?"DOI editing is not permitted for this article.":"Chưa được phép cấp DOI cho bài này.");reloadRequired=true;break;
            }
            string doi="10.9999/"+Guid.NewGuid().ToString("N");
            var saveResult=await SaveAsync(source,readState.State,doi).ConfigureAwait(false);
            if(saveResult.Success){generated++;reloadRequired=true;}
            else{failure=saveResult.Message??(en?"The DOI assignment was not confirmed.":"Chưa xác nhận được kết quả cấp DOI.");reloadRequired=true;break;}
        }
        bool ok=failure==null;
        int remaining=Math.Max(0,source.Rows.Count-generated-skipped);
        string msg=en?$"Assigned DOIs: {generated}. Kept existing DOIs: {skipped}. Not confirmed: {remaining}.":$"Đã cấp DOI cho {generated} bài. Giữ nguyên mã đã có của {skipped} bài. Chưa xác nhận cấp mã cho {remaining} bài.";
        if(failure!=null)msg+="\n"+failure+(en?"\nReload the issue and check the result before trying again.":"\nTải lại hồ sơ và kiểm tra kết quả trước khi thử lại.");
        return new(ok,msg,generated,skipped,reloadRequired);
    }
    public static async Task<DoiManagementResult> GenerateAsync(IssuePreparationSnapshot source,DoiManagementState state,bool replaceExisting)
    {
        if(!IsCurrent(source)||!IssuePreparationService.GetPermissions(source).CanSave||!Valid(state,state.ArticleId)
            ||!CanGenerate(state,replaceExisting)||!source.Rows.Any(r=>r.ArticleId==state.ArticleId))
            return new(false,"Không được cấp DOI trong phiên hoặc hồ sơ này.",null);
        string doi="10.9999/"+Guid.NewGuid().ToString("N");
        var result=await SaveAsync(source,state,doi);
        return result.Success?result with{Message="Đã tạo và gán DOI cho bài."}:result;
    }
    private static async Task<DoiManagementResult> Send(IssuePreparationSnapshot source,DoiManagementState state,string path,object body,string? normalized)
    {
        var result=await JournalApiClient.PostCommandAsync(path,body);
        if(!IsCurrent(source))return new(false,"Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ để kiểm tra kết quả.",null,true);
        if(result.Value==null)return new(false,result.Error??"Chưa xác nhận kết quả. Tải lại trước khi gửi tiếp.",null,true);
        var receipt=result.Value.Value;
        if(receipt.ValueKind!=System.Text.Json.JsonValueKind.Object
            ||!receipt.TryGetProperty("state",out var receiptState)||receiptState.ValueKind!=System.Text.Json.JsonValueKind.String
            ||receiptState.GetString()!=(normalized==null?"Unassigned":"Pending")
            ||receipt.TryGetProperty("success",out var success)&&success.ValueKind!=System.Text.Json.JsonValueKind.True)
            return new(false,"Chưa nhận được xác nhận gán DOI hợp lệ. Mở lại hồ sơ để kiểm tra.",null,true);
        var read=await Task.Run(()=>Read(source,state.ArticleId)).ConfigureAwait(false);
        return read.Success?read with{Message=JournalApiClient.ReadMessage(result.Value.Value)}:read with{ReloadRequired=true};
    }
}
