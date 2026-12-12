using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static partial class ReviewMonitoringService
{
    public static Task<ReviewMonitoringResult> ExtendOverdueBatchAsync(ReviewMonitoringSnapshot snapshot,IReadOnlyList<int> assignmentIds,DateTime deadline,string reason,Guid requestId)
        =>ExtendOverdueBatchCoreAsync(snapshot,assignmentIds,deadline,reason,requestId,false);
    internal static Task<ReviewMonitoringResult> RetryOverdueBatchAsync(ReviewMonitoringSnapshot snapshot,IReadOnlyList<int> assignmentIds,DateTime deadline,string reason,Guid requestId)
        =>ExtendOverdueBatchCoreAsync(snapshot,assignmentIds,deadline,reason,requestId,true);
    private static async Task<ReviewMonitoringResult> ExtendOverdueBatchCoreAsync(ReviewMonitoringSnapshot snapshot,IReadOnlyList<int> assignmentIds,DateTime deadline,string reason,Guid requestId,bool replay)
    {
        if(!IsCurrent(snapshot)||!GetPermissions(snapshot).CanManage||!snapshot.Access.CanExtendOverdueBatch||snapshot.WorkRole!="Editor")return new(false,"Thông tin đăng nhập, quyền xử lý hoặc khả năng gia hạn nhiều người đã thay đổi.",null);
        var ids=assignmentIds.ToArray();
        if(ids.Length==0||ids.Distinct().Count()!=ids.Length||ids.Any(id=>id<=0)||requestId==Guid.Empty)return new(false,"Chọn danh sách phản biện hợp lệ.",null);
        string clean=reason.Trim();if(clean.Length is <10 or >2000)return new(false,"Lý do phải từ 10 đến 2000 ký tự.",null);
        var today=TimeZoneHelper.VietnamToday;
        if(!replay)
        {
            if(deadline.Date<=today||deadline.Date>today.AddDays(365))return new(false,"Hạn mới phải sau hôm nay và trong 365 ngày.",null);
            foreach(int id in ids)
            {
                var item=snapshot.Assignments.SingleOrDefault(a=>a.AssignmentId==id);
                if(item==null||!item.Access.CanExtendReview||item.HasEvaluation||!item.CompletionDue.HasValue||item.CompletionDue.Value.Date>=today
                    ||item.Status is not ("Đồng ý phản biện" or "Đang đánh giá")
                    ||deadline.Date<=item.CompletionDue.Value.Date||item.ResponseDue.HasValue&&deadline.Date<item.ResponseDue.Value.Date.AddDays(3))
                    return new(false,"Có phản biện không còn quá hạn hoặc không được gia hạn. Hãy tải lại danh sách.",null);
            }
        }
        var response=await JournalApiClient.PostCommandAsync(Root(snapshot.ArticleId),new{RequestId=requestId,ExpectedRevision=snapshot.Revision,WorkRole="Editor",Action="ExtendReviewBatch",AssignmentId=ids[0],AssignmentIds=ids,CompletionDue=deadline.Date.ToString("yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture),Reason=clean}).ConfigureAwait(false);
        if(response.Value==null)return new(false,response.Error,null,response.OutcomeUncertain,response.ReloadRequired);
        if(!IsCurrent(snapshot))return new(false,"Thông tin đăng nhập thay đổi sau khi gửi. Mở lại để kiểm tra kết quả.",null,true,true);
        try
        {
            var value=response.Value.Value.Deserialize<ReviewMonitoringSnapshot>(Json);
            if(value==null||!Valid(value,snapshot.ArticleId)||value.Round!=snapshot.Round
                ||ids.Any(id=>value.Assignments.SingleOrDefault(a=>a.AssignmentId==id)?.CompletionDue?.Date!=deadline.Date
                    ||!value.Events.Any(e=>e.AssignmentId==id&&e.Action=="ExtendReview"&&e.Reason==clean)))
                return new(false,"Chưa xác nhận được kết quả gia hạn cho đủ danh sách. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.",null,true);
            return new(true,null,value with{ActorId=snapshot.ActorId,SessionGeneration=snapshot.SessionGeneration,RoleGeneration=snapshot.RoleGeneration,WorkRole=snapshot.WorkRole});
        }
        catch(JsonException){return new(false,"Chưa đọc được kết quả gia hạn. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.",null,true);}
    }
}
