using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

internal static class ReviewReservesService
{
    internal sealed record Source(ReviewMonitoringSnapshot Monitoring, ReviewPreparationSnapshot Preparation);
    internal sealed record Result(bool Success,string? Error,Source? Data=null,bool Uncertain=false);
    internal static bool Current(Source s)=>AuthService.IsLoggedIn&&AuthService.IsActingAsEditor()
        &&ReviewMonitoringService.IsCurrent(s.Monitoring)&&ReviewPreparationService.IsCurrent(s.Preparation)
        &&s.Monitoring.ArticleId==s.Preparation.ArticleId;
    internal static bool CanAdd(Source s)=>Current(s)&&s.Monitoring.Access.CanManage&&s.Monitoring.Round==1&&s.Preparation.Round==1
        &&s.Preparation.Access.CanView&&s.Monitoring.Stage!="SupplementalReview"&&s.Monitoring.CompletedCount<2
        &&SlotsNeeded(s)>0&&Candidates(s).Length>0;
    internal static int SlotsNeeded(Source s)=>Math.Max(0,2-s.Monitoring.AcceptedCount-s.Monitoring.WaitingCount);
    internal static ReviewCandidate[] Candidates(Source s)=>s.Preparation.Candidates.Where(c=>c.CanSelect&&!s.Monitoring.Assignments.Any(a=>a.ReviewerId==c.ReviewerId)).ToArray();
    internal static Result Read(int article,int round)
    {
        if(!AuthService.IsLoggedIn||!AuthService.IsActingAsEditor()||article<=0||round!=1)return new(false,"Chỉ Biên tập viên bổ sung dự phòng vòng đầu. Phản biện bổ sung do nhận xét trái chiều dùng hồ sơ riêng.");
        var pin=new NguoiDungService.SelfProfilePin();
        var capability=JournalApiClient.Get("/api/workflows/status");
        if(capability?.ValueKind!=JsonValueKind.Object||!capability.Value.TryGetProperty("reviewReservesVersion",out var version)
            ||!version.TryGetInt32(out int supported)||supported<2)
            return new(false,"Hệ thống chưa hỗ trợ chỉ định bắt buộc. Cần cập nhật API trước khi lưu phân công.");
        if(!pin.IsCurrent||!AuthService.IsLoggedIn||!AuthService.IsActingAsEditor())return new(false,"Thông tin đăng nhập đã thay đổi. Mở lại hồ sơ.");
        var monitor=ReviewMonitoringService.Read(article);if(!monitor.Success)return new(false,monitor.Error);
        var prep=ReviewPreparationService.Read(article);if(!prep.Success)return new(false,prep.Error);
        var source=new Source(monitor.Snapshot!,prep.Snapshot!);
        if(!pin.IsCurrent||!Current(source))return new(false,"Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại.");
        string? reason=CanAdd(source)?null:monitor.Snapshot!.Access.BlockReason;
        reason??=CanAdd(source)?null:monitor.Snapshot!.CompletedCount>=2||monitor.Snapshot.Stage=="SupplementalReview"
            ?"Đã có đủ hai phiếu hoặc đang xử lý phản biện bổ sung. Dùng hồ sơ tờ trình/phản biện bổ sung để tiếp tục."
            :Candidates(source).Length==0?"Chưa có chuyên gia mới đủ điều kiện. Kiểm tra chuyên ngành, xung đột và phân công hiện có; quản trị viên có thể bổ sung hồ sơ chuyên gia."
            :SlotsNeeded(source)==0?"Đã đủ chuyên gia đang xử lý hoặc chờ trả lời. Theo dõi phân công hiện có."
            :"Hồ sơ không ở bước chỉ định bổ sung vòng đầu.";
        return new(true,reason,source);
    }
    internal static Task<Result> SaveAsync(Source source,int[] reviewers,DateTime response,DateTime completion,string reason)
        =>SaveAsync(source,reviewers,completion,reason);
    internal static async Task<Result> SaveAsync(Source source,int[] reviewers,DateTime completion,string reason)
    {
        if(!CanAdd(source))return new(false,"Thông tin đăng nhập hoặc quyền xử lý đã thay đổi. Tải lại hồ sơ.");
        var allowed=Candidates(source).Select(c=>c.ReviewerId).ToHashSet();
        if(reviewers.Length is <1 or >4||reviewers.Distinct().Count()!=reviewers.Length||reviewers.Any(id=>!allowed.Contains(id))
            ||reviewers.Length>SlotsNeeded(source))return new(false,$"Chọn từ 1 đến {SlotsNeeded(source)} chuyên gia đủ điều kiện theo số lượng còn thiếu.");
        var today=TimeZoneHelper.VietnamToday;
        if(completion.Date<=today||completion.Date>today.AddDays(365))return new(false,"Hạn nộp phiếu phải sau hôm nay và trong vòng 365 ngày.");
        reason=reason.Trim();if(reason.Length is <10 or >2000)return new(false,"Nhập lý do từ 10 đến 2000 ký tự.");
        var result=await JournalApiClient.PostCommandAsync($"/api/workflows/article/{source.Monitoring.ArticleId}/review-reserves",new{requestId=Guid.NewGuid(),expectedRevision=source.Monitoring.Revision,reviewerIds=reviewers,mandatoryAssignment=true,completionDue=completion.Date,reason}).ConfigureAwait(false);
        if(!Current(source))return new(false,"Thông tin đăng nhập đã thay đổi sau khi gửi. Mở lại hồ sơ để kiểm tra.",Uncertain:true);
        if(result.Value==null)return new(false,result.Error??"Chưa xác nhận được kết quả. Tải lại để kiểm tra trước khi gửi tiếp.",Uncertain:result.OutcomeUncertain);
        try
        {
            var receipt=result.Value.Value.Deserialize<ReviewMonitoringSnapshot>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if(receipt==null||receipt.ArticleId!=source.Monitoring.ArticleId||receipt.Round!=1||string.IsNullOrWhiteSpace(receipt.Revision)
                ||receipt.Revision==source.Monitoring.Revision||receipt.Assignments==null)throw new InvalidOperationException();
            bool Contains(ReviewMonitoringSnapshot m)=>reviewers.All(id=>m.Assignments.Count(a=>a.ReviewerId==id&&a.AssignmentId>0
                &&a.Status=="Đồng ý phản biện"&&a.IsDirectAssignment&&a.ResponseDue==null&&a.CompletionDue?.Date==completion.Date)==1)
                &&source.Monitoring.Assignments.All(old=>m.Assignments.Any(a=>a.AssignmentId==old.AssignmentId&&a.ReviewerId==old.ReviewerId&&a.EvaluationId==old.EvaluationId));
            if(!Contains(receipt))throw new InvalidOperationException();
            var fresh=await Task.Run(()=>Read(source.Monitoring.ArticleId,1)).ConfigureAwait(false);
            if(!fresh.Success||fresh.Data==null||!Current(source)||!Contains(fresh.Data.Monitoring)||fresh.Data.Monitoring.Revision!=receipt.Revision)throw new InvalidOperationException();
            return new(true,null,fresh.Data);
        }
        catch(Exception ex) when(ex is JsonException or InvalidOperationException or NullReferenceException)
        {return new(false,"Chưa đối chiếu được kết quả bổ sung. Tải lại tiến độ trước khi gửi tiếp.",Uncertain:true);}
    }
}
