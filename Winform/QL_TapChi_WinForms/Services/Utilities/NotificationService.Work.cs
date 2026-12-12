using System.Text.Json;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services;

public static partial class NotificationService
{
    private static bool Supports(JsonElement status,string key)=>status.TryGetProperty(key,out var value)&&value.TryGetInt32(out int version)&&version>=1;
    private static bool HasSubmittedReview(PhanCongPhanBien review)=>review.DaDanhGia||review.TrangThai is "Đã đánh giá" or "Hoàn thành" or "Completed";
    private static void AddRoleWorkNotifications(List<NotificationItem> items,List<BaiBao> articles,JsonElement status,bool eic,Dictionary<int,ProofProductionListSummary>? productionSummaries = null)
    {
        void Add(string id,int article,string code,string type,string title,string body,string titleEn,string bodyEn,DateTime at)
            =>items.Add(new NotificationItem{Id=id,MaBaiBao=article,LoaiThongBao=type,TieuDeVi=code+" · "+title,NoiDungVi=body,TieuDeEn=code+" · "+titleEn,NoiDungEn=bodyEn,ThoiGian=at==default?default:at.UtcToVietnamTime(),IsActionRequired=true,DaDoc=IsNotificationRead(id)});
        if(Supports(status,"screeningFlowVersion"))
        {
            if(eic)
            {
                var queue=ScreeningServerService.GetEicQueue(out var error)??throw new InvalidOperationException(error);
                foreach(var row in queue)Add($"SCREENING_{row.MaBaiBao}_{row.State}_{row.UpdatedUtc.Ticks}",row.MaBaiBao,$"JST-{row.MaBaiBao:D4}","ScreeningDecision",
                    row.State=="HeldForVerification"?"Bài cần kiểm tra lại":"Bài chờ Tổng biên tập duyệt",row.State=="HeldForVerification"?"Xem kết quả xác minh trước khi quyết định.":"Biên tập viên đã trình bài. Xem kết quả kiểm tra và quyết định.",
                    "Screening decision",row.State=="HeldForVerification"?"Review verification before deciding.":"Review the screening dossier and decide.",row.UpdatedUtc);
            }
            else
            {
                var queue=ReviewPreparationService.GetQueue();if(!queue.Success)throw new InvalidOperationException(queue.Error);
                foreach(var row in queue.Items)Add($"PREPARE_REVIEW_{row.ArticleId}",row.ArticleId,row.ArticleCode,"ReviewPreparation","Mời phản biện","Tổng biên tập đã duyệt. Chuẩn bị bản ẩn danh và mời phản biện.","Invite reviewers","Approved for review. Prepare the anonymous manuscript and invitations.",default);
            }
        }
        if(eic) return;
        if(Supports(status,"revisionIntakeVersion"))foreach(var article in articles.Where(a=>a.HasRevisionSubmission))
        {
            var read=RevisionIntakeService.Read(article.MaBaiBao);if(!read.Success)throw new InvalidOperationException(read.Error);
            var s=read.Snapshot!;if(!s.Access.CanView||s.SubmissionId==null)continue;
            if(s.Stage=="Paused"||s.ArticleStatus is not("Chờ quyết định" or "Đã gửi bản sửa"))continue;
            var latestCheck=s.Checks.Where(c=>c.SubmissionId==s.SubmissionId)
                .OrderByDescending(c=>c.AtUtc).ThenByDescending(c=>c.Id).FirstOrDefault();
            if(s.MissingItems.Count>0)
                Add($"REVISION_MISSING_{s.SubmissionId:N}",s.ArticleId,s.ArticleCode,"RevisionIntake","Bản sửa thiếu file","Kiểm tra file còn thiếu trong hồ sơ bản sửa.","Revision files missing","Check the missing files in the revision dossier.",s.ReceivedAt??default);
            else if(latestCheck==null&&s.Access.CanSaveCheck)
                Add($"REVISION_RECEIVED_{s.SubmissionId:N}",s.ArticleId,s.ArticleCode,"RevisionIntake","Có bản sửa mới","Tác giả đã nộp. Kiểm tra bản sửa và giải trình.","Revised manuscript received","Check the revised manuscript and author response.",s.ReceivedAt??default);
            else if(latestCheck!=null&&Supports(status,"revisionDecisionVersion"))
            {
                var decisionRead=RevisionDecisionService.Read(s.ArticleId);
                if(!decisionRead.Success)throw new InvalidOperationException(decisionRead.Error);
                var decision=decisionRead.Snapshot!;
                if(decision.Intake.SubmissionId!=s.SubmissionId||decision.Intake.Revision!=s.Revision)throw new InvalidOperationException("Bản sửa đã thay đổi. Mở lại thông báo.");
                var access=RevisionDecisionService.GetPermissions(decision);
                if(access.CanSaveProposal||access.CanSubmit)
                {
                    bool returned=decision.Stage=="Returned";
                    bool complete=latestCheck.Draft.Outcome=="Complete"&&latestCheck.Draft.FilesChecked
                        &&latestCheck.Draft.ResponseChecked&&latestCheck.Draft.CommentsCompared;
                    string title=returned?"Tờ trình bản sửa bị trả":latestCheck.Draft.Outcome switch {
                        "NeedsSupplement"=>"Bản sửa cần bổ sung","NeedsEicClarification"=>"Bản sửa cần Tổng biên tập xem xét",_=>"Lập tờ trình bản sửa"};
                    string body=returned?"Sửa tờ trình theo ý kiến Tổng biên tập rồi gửi lại.":latestCheck.Draft.Outcome switch {
                        "NeedsSupplement"=>"Lập tờ trình để Tổng biên tập xem xét yêu cầu bổ sung.",
                        "NeedsEicClarification"=>"Nêu nội dung cần làm rõ trong tờ trình gửi Tổng biên tập.",
                        _=>complete?"Đã đối chiếu bản sửa. Lập tờ trình gửi Tổng biên tập.":"Tổng hợp kết quả đối chiếu trong tờ trình gửi Tổng biên tập."};
                    Add($"REVISION_PROPOSAL_{s.SubmissionId:N}_{latestCheck.Id:N}_{decision.Proposal?.Id:N}_{decision.Stage}",s.ArticleId,s.ArticleCode,"RevisionProposal",title,body,
                        returned?"Revision proposal returned":"Prepare revision proposal",
                        returned?"Revise the proposal following the decision and resubmit.":"Prepare the proposal using the latest revision check.",
                        returned?decision.Proposal?.Decision?.AtUtc??latestCheck.AtUtc:latestCheck.AtUtc);
                }
                else if(s.Access.CanSaveCheck&&decision.Stage is not("PendingEic" or "Accepted" or "Rejected" or "RevisionRequested" or "RereviewRequired"))
                    Add($"REVISION_RECHECK_{s.SubmissionId:N}_{latestCheck.Id:N}_{decision.Revision}",s.ArticleId,s.ArticleCode,"RevisionIntake","Đối chiếu lại bản sửa","Kiểm tra hồ sơ hiện tại và lưu lại kết quả đối chiếu.","Recheck the revision","Check the current dossier and save an updated revision check.",latestCheck.AtUtc);
            }
        }
        if(Supports(status,"proofProductionVersion"))foreach(var article in articles.Where(a=>a.TrangThai is "Đã chấp nhận" or "Đang chế bản" or "Chờ phản hồi bản in" or "Sẵn sàng xuất bản"))
        {
            if(productionSummaries!=null)
            {
                if(!productionSummaries.TryGetValue(article.MaBaiBao,out var summary))throw new InvalidOperationException("Thiếu trạng thái chế bản.");
                if(!summary.CanView||!summary.BasisCurrent||summary.ProofCurrent!=true||summary.RespondedAtUtc==null||summary.VersionId==null||summary.CompletedAtUtc.HasValue
                    ||summary.ProofId==null||summary.ProofState is not("Approved" or "ChangesRequested"))continue;
                Add($"PROOF_RESPONSE_{summary.ProofId:N}_{summary.ProofState}",article.MaBaiBao,$"JST-{article.MaBaiBao:D4}","ProofResponse","Tác giả đã phản hồi bản in",
                    summary.ProofState=="Approved"?"Tác giả đã đồng ý. Kiểm tra để hoàn tất chế bản.":"Tác giả yêu cầu sửa. Cập nhật bản in thử.","Author proof response",
                    summary.ProofState=="Approved"?"The author approved the proof. Check it and complete production.":"The author requested changes. Update the proof.",summary.RespondedAtUtc.Value);
                continue;
            }
            var read=ProofProductionService.Read(article.MaBaiBao);if(!read.Success)throw new InvalidOperationException(read.Error);
            var s=read.Snapshot!;var proof=s.Proof;
            if(!s.Access.CanView||!s.BasisCurrent||proof is not{Current:true,RespondedAtUtc:not null}||s.Version==null||s.Version.CompletedAtUtc.HasValue||proof.State is not("Approved" or "ChangesRequested"))continue;
            Add($"PROOF_RESPONSE_{proof.Id:N}_{proof.State}",s.ArticleId,s.ArticleCode,"ProofResponse","Tác giả đã phản hồi bản in",
                proof.State=="Approved"?"Tác giả đã đồng ý. Kiểm tra để hoàn tất chế bản.":"Tác giả yêu cầu sửa. Cập nhật bản in thử.","Author proof response",
                proof.State=="Approved"?"The author approved the proof. Check it and complete production.":"The author requested changes. Update the proof.",proof.RespondedAtUtc.Value);
        }
    }
    private static bool AwaitingInvitation(PhanCongPhanBien review)=>review.TrangThai is "Chờ phản hồi" or "Pending";
    private static bool AcceptedInvitation(PhanCongPhanBien review)=>review.TrangThai is "Đồng ý" or "Đồng ý phản biện" or "Đang phản biện" or "Đang đánh giá" or "Accepted" or "InProgress" or "Reviewing";
    private static bool ExpiredInvitation(PhanCongPhanBien review)=>review.TrangThai is "Quá hạn" or "Overdue" or "Expired" or "Hết hạn" or "Hết hạn lời mời" or "Invitation Expired"
        ||AwaitingInvitation(review)&&review.HanPhanHoi.HasValue&&review.HanPhanHoi.Value.Date<TimeZoneHelper.VietnamToday;
    private static List<PhanCongPhanBien> CurrentReviewerRows(List<PhanCongPhanBien> reviews)=>reviews
        .Where(r=>r.MaNguoiDung>0&&r.MaPhanCong>0).GroupBy(r=>r.MaNguoiDung)
        .Select(g=>g.OrderByDescending(r=>r.NgayPhanCong).ThenByDescending(r=>r.MaPhanCong).First()).ToList();
    private static void AddReviewStaffingNotification(List<NotificationItem> items,int article,int round,List<PhanCongPhanBien> reviews,ReviewQueueState queue)
    {
        var current=CurrentReviewerRows(reviews);
        int participants=current.Count(r=>!ReviewQueueHelper.IsDeclined(r)&&!ReviewQueueHelper.IsCancelled(r)&&!ReviewQueueHelper.IsInQueue(r)
            &&(AcceptedInvitation(r)||HasSubmittedReview(r)));
        if(participants>=2)return;
        int pending=current.Count(r=>AwaitingInvitation(r)&&!ExpiredInvitation(r));
        int reserves=current.Count(ReviewQueueHelper.IsInQueue);
        bool direct=queue.IsInitialQueueExhausted&&queue.SlotsNeeded>0&&participants+pending<2&&reserves==0;
        bool action=direct||participants+pending<2&&reserves==0;
        string body=direct?$"Có {participants}/2 phản biện. Chọn thêm {Math.Max(0,2-participants-pending)} người để mời."
            :pending>0?$"Có {participants}/2 phản biện. Còn {pending} lời mời chờ trả lời."
            :reserves>0?$"Có {participants}/2 phản biện. Còn {reserves} người dự phòng."
            :$"Có {participants}/2 phản biện. Cần mời thêm người.";
        string signature=string.Join("|",current.OrderBy(r=>r.MaPhanCong).Select(r=>$"{r.MaPhanCong}:{r.TrangThai}:{ExpiredInvitation(r)}"));
        string digest=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(signature)))[..16];
        string key=$"REVIEW_STAFFING_{article}_R{round}_{digest}";
        items.Add(new NotificationItem{Id=key,MaBaiBao=article,SoVong=round,LoaiThongBao=direct?"HangDoiCanKiet":"ReviewProgress",
            TieuDeVi=$"JST-{article:D4} · Chưa đủ 2 phản biện",NoiDungVi=body,
            TieuDeEn=$"JST-{article:D4} · Fewer than two reviewers",NoiDungEn=$"{participants}/2 reviewers participating; {pending} invitations awaiting a response; {reserves} reserve reviewers.",
            IsActionRequired=action,ThoiGian=default,DaDoc=IsNotificationRead(key)});
    }
    private static void AddReviewerWorkNotifications(List<NotificationItem> items,int article,int round,List<PhanCongPhanBien> reviews)
    {
        foreach(var review in CurrentReviewerRows(reviews))
        {
            bool pending=AwaitingInvitation(review)||ExpiredInvitation(review);
            bool accepted=AcceptedInvitation(review);
            if(HasSubmittedReview(review)||(!pending&&!accepted))continue;
            DateTime? due=pending?review.HanPhanHoi:review.HanHoanThanh;
            bool overdue=ExpiredInvitation(review)||due.HasValue&&due.Value.Date<TimeZoneHelper.VietnamToday;
            if(!accepted&&!overdue)continue;
            string key=overdue?$"REVIEW_OVERDUE_{review.MaPhanCong}_{due:yyyyMMdd}":$"REVIEW_ACCEPTED_{review.MaPhanCong}";
            items.Add(new NotificationItem{Id=key,MaBaiBao=article,MaPhanCong=review.MaPhanCong,SoVong=round,LoaiThongBao="ReviewProgress",
                TieuDeVi=$"JST-{article:D4} · "+(overdue?(pending?"Quá hạn trả lời lời mời":"Quá hạn nộp phiếu"):"Phản biện đã nhận lời"),
                NoiDungVi=overdue?$"{review.TenPhanBien}. "+(pending?"Kiểm tra lời mời để nhắc hoặc mời người khác.":"Nhắc nộp phiếu hoặc gia hạn."):$"{review.TenPhanBien}. Theo dõi hạn nộp phiếu.",
                TieuDeEn=$"JST-{article:D4} · "+(overdue?(pending?"Invitation response overdue":"Review overdue"):"Reviewer accepted"),
                NoiDungEn=overdue?$"{review.TenPhanBien}. Check the overdue invitation or review deadline.":$"{review.TenPhanBien}. Track the review deadline.",
                ThoiGian=default,IsActionRequired=overdue,DaDoc=IsNotificationRead(key)});
        }
    }
    // The issues whose release dossier AddIssueReleaseNotifications reads, taken from the lists that
    // were already fetched, so those reads can be requested together.
    private static IEnumerable<string> IssueReleasePaths(Dictionary<string,JournalApiClient.ReadResponse> responses,bool chief)
    {
        string role=chief?"EIC":"Editor";
        string source=chief?"/api/workflows/issue/release-queue":"/api/desktop-editorial/issues";
        if(!responses.TryGetValue(source,out var response)||response.StatusCode!=200||response.Value is not{ValueKind:JsonValueKind.Array} rows)yield break;
        foreach(var row in rows.EnumerateArray())
        {
            if(row.ValueKind!=JsonValueKind.Object)continue;
            if(!chief)
            {
                string? status=Text(row,"trangThai");
                if(status is not("Yêu cầu chỉnh sửa" or "Đã duyệt phát hành"))continue;
            }
            if(Number(row,chief?"issueId":"maSoTapChi") is int id and >0)yield return $"/api/workflows/issue/{id}/release?workRole={role}";
        }
    }
    private static string? Text(JsonElement row,string camel)=>row.TryGetProperty(camel,out var v)||row.TryGetProperty(char.ToUpperInvariant(camel[0])+camel[1..],out v)?v.ValueKind==JsonValueKind.String?v.GetString():null:null;
    private static int? Number(JsonElement row,string camel)=>row.TryGetProperty(camel,out var v)||row.TryGetProperty(char.ToUpperInvariant(camel[0])+camel[1..],out v)?v.TryGetInt32(out int n)?n:null:null;
    private static void AddIssueReleaseNotifications(List<NotificationItem> items,bool chief,int? actor)
    {
        IEnumerable<int> issueIds;
        if(chief)
        {
            var queue=IssueReleaseService.GetQueue();
            if(!queue.Success)throw new InvalidOperationException(queue.Error);
            issueIds=queue.Items.Select(r=>r.IssueId).Distinct();
        }
        else issueIds=SoTapChiService.GetAllSoTapChi(requireSuccess:true)
            .Where(i=>i.TrangThai is "Yêu cầu chỉnh sửa" or "Đã duyệt phát hành")
            .Select(i=>i.MaSoTapChi).Distinct();
        foreach(int issueId in issueIds)
        {
            var read=IssueReleaseService.Read(issueId);
            if(!read.Success)throw new InvalidOperationException(read.Error);
            var s=read.Snapshot!;
            if(!s.Access.CanView||s.Submission is not IssueReleaseSubmission sub||!chief&&sub.EditorId!=actor)continue;
            string body,bodyEn,phase=s.Stage;bool action;DateTime at=sub.DecisionUtc??sub.SubmittedUtc;
            if(s.Stage=="Published"&&sub.State=="Published"&&sub.PublishedUtc.HasValue)
            {body="Số đã được công bố.";bodyEn="The issue has been published.";action=false;at=sub.PublishedUtc.Value;}
            else if(!chief&&s.Stage=="Returned"&&sub.State=="Returned")
            {body="Sửa hồ sơ số theo ý kiến Tổng biên tập rồi gửi lại.";bodyEn="Revise the issue dossier following the decision and resubmit.";action=true;}
            else if(!chief&&s.Stage=="Approved"&&sub.State=="Approved")
            {body="Đã duyệt. Chờ Tổng biên tập công bố số.";bodyEn="Approved. Awaiting publication by the Editor-in-Chief.";action=false;}
            else if(chief&&s.Stage=="Pending"&&sub.State=="Pending")
            {body=s.Access.CanApprove?"Kiểm tra hồ sơ số và duyệt phát hành.":"Kiểm tra hồ sơ số trước khi duyệt phát hành.";bodyEn="Review the issue dossier before approving release.";action=true;at=sub.SubmittedUtc;}
            else if(chief&&s.Stage=="Approved"&&sub.State=="Approved")
            {
                if(s.Access.CanPublish)
                {body="Đã duyệt. Công bố số.";bodyEn="Approved. Publish the issue.";action=true;phase="ReadyToPublish";}
                else if(s.Findings.Any(f=>f.Code=="SourceChanged"))
                {body="Tài liệu trong hồ sơ số đã thay đổi. Kiểm tra và trả Biên tập viên sửa.";bodyEn="The issue source changed. Check it and return the dossier for revision.";action=true;phase="SourceChanged";}
                else if(s.Findings.Count>0&&s.Findings.All(f=>f.Code=="NotDue"))
                {body="Đã duyệt. Chờ đến ngày phát hành dự kiến.";bodyEn="Approved. Awaiting the planned release date.";action=false;phase="NotDue";}
                else
                {body="Đã duyệt. Kiểm tra điều kiện trước khi công bố.";bodyEn="Approved. Check the release conditions before publication.";action=true;phase="ReleaseBlocked";}
            }
            else continue;
            string key=$"ISSUE_RELEASE_{sub.Id:N}_{phase}";
            items.Add(new NotificationItem{Id=key,MaSoTapChi=issueId,LoaiThongBao="IssueRelease",
                TieuDeVi=s.Title+(chief?" · Phát hành số":" · Kết quả phát hành"),TieuDeEn=s.Title+" · Issue release",
                NoiDungVi=body,NoiDungEn=bodyEn,ThoiGian=at==default?default:at.UtcToVietnamTime(),IsActionRequired=action,DaDoc=IsNotificationRead(key)});
        }
    }
    private static string WorkStageCopy(string kind,string stage,bool en)
    {
        if(stage is "Editing" or "Preparing")return en?kind switch {
            "Withdrawal"=>"Check the withdrawal request and add supporting evidence.",
            "Resolution"=>"Prepare the concern resolution dossier for the Editor-in-Chief.",
            "Concern"=>"Prepare the concern assessment dossier for the Editor-in-Chief.",
            _=>"Prepare the correction or retraction notice for the Editor-in-Chief."
        }:kind switch {
            "Withdrawal"=>"Kiểm tra yêu cầu rút bài và bổ sung bằng chứng.",
            "Resolution"=>"Nêu cách xử lý phản ánh để gửi Tổng biên tập duyệt.",
            "Concern"=>"Kiểm tra thông tin phản ánh rồi gửi Tổng biên tập.",
            _=>"Soạn thông báo sửa thông tin hoặc thu hồi bài để gửi Tổng biên tập."
        };
        if(stage=="Returned")return en?"Revise the dossier following the Editor-in-Chief's comments.":kind switch {
            "Withdrawal"=>"Bổ sung thông tin để Tổng biên tập xem xét việc rút bài.",
            "Resolution"=>"Sửa cách xử lý phản ánh theo yêu cầu Tổng biên tập.",
            "Concern"=>"Bổ sung thông tin về phản ánh theo yêu cầu Tổng biên tập.",
            _=>"Sửa nội dung thông báo theo yêu cầu Tổng biên tập."
        };
        if(stage is "PendingAuthority" or "PendingEic")return en?"Awaiting a decision from the assigned Editor-in-Chief.":"Đang chờ Tổng biên tập được phân công quyết định.";
        if(stage=="Approved")return kind=="Withdrawal"
            ?en?"The withdrawal request was approved.":"Đã chấp thuận yêu cầu rút bài."
            :en?"Approved. Awaiting notice publication by the Editor-in-Chief.":"Đã duyệt. Chờ Tổng biên tập công bố thông báo.";
        if(stage=="Published")return en?"The notice has been published.":"Thông báo đã công bố.";
        if(stage=="AwaitingIndependentResolution")return en?"Assessment completed. Concern resolution is required.":"Đã kiểm tra thông tin. Cần xử lý phản ánh.";
        if(stage=="Resolved")return en?"A resolution was issued. Check its outcome.":"Đã có kết quả xử lý. Mở hồ sơ để xem.";
        if(stage=="FollowUp")return en?"Complete the requested follow-up.":"Bổ sung thông tin để xử lý phản ánh theo yêu cầu Tổng biên tập.";
        if(stage=="Stale")return en?"The dossier changed. Check its current source.":"Hồ sơ đã thay đổi. Kiểm tra lại tài liệu trong hồ sơ.";
        if(stage is "Rejected" or "Declined")return en?"The request was not approved.":"Yêu cầu không được chấp thuận.";
        if(stage is "Cancelled" or "Closed" or "Completed")return en?"The dossier has been closed.":"Hồ sơ đã kết thúc.";
        return en?"Check the dossier update.":"Xem cập nhật hồ sơ.";
    }
}
