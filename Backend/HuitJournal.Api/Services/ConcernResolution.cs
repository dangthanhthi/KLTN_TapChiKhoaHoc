using System.Text.Json;
using System.Security.Cryptography;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
 private sealed record ConcernReconsideration(Guid ResolutionId,Guid SourceDecisionId,string DecisionKind,int AuthorityId,int EditorId,IReadOnlyList<int> ExcludedIds);
 private async Task<ConcernReconsideration?> ConcernReconsiderationFor(int id)
 {var row=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernReconsideration").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).FirstOrDefaultAsync();return row==null?null:JsonSerializer.Deserialize<ConcernReconsideration>(row.Payload);}
 private async Task<ConcernReconsideration?> ConcernAcademicActor(int id,int actor,string role)
 {var grant=await ConcernReconsiderationFor(id);if(grant!=null){if(grant.ExcludedIds.Contains(actor)||role=="EIC"&&grant.AuthorityId!=actor||role=="Editor"&&grant.EditorId!=actor)throw new UnauthorizedAccessException();await ScreeningActor(id,grant.AuthorityId,"EIC");if(await db.PhanCongPhanBiens.AnyAsync(p=>p.MaBaiBao==id&&p.MaNguoiDung==grant.AuthorityId))throw new UnauthorizedAccessException();}return grant;}
 private async Task<ConcernResolutionBasis> ResolutionBasisFor(int id,int actor,string role)
 {
  var source=await ConcernSourceFor(id,actor,role);var row=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernVersion").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).FirstOrDefaultAsync()??throw new KeyNotFoundException();var intake=JsonSerializer.Deserialize<ConcernVersion>(row.Payload)!;
  if(intake.ImplicatedIds.Contains(actor)||role=="Editor"&&intake.EditorId!=actor)throw new UnauthorizedAccessException();
  var taskRows=await db.PhanCongPhanBiens.AsNoTracking().Include(p=>p.PhieuDanhGia).Include(p=>p.ChuyenGia).Where(p=>p.MaBaiBao==id).OrderBy(p=>p.MaPhanCong).ToListAsync();
  var tasks=taskRows.Select(p=>new ConcernResolutionTask(p.MaPhanCong,p.MaNguoiDung,p.ChuyenGia.HoTen,p.TrangThai,p.PhieuDanhGia!=null,p.PhieuDanhGia is {} review?RevisionHash(new{review.MaPhieu,review.KienNghi,review.NhanXetChoTacGia,review.NhanXetBaoMat,review.DiemTinhMoi,review.DiemPhuongPhap,review.DiemKetQua,review.DiemTrinhBay,review.DiemTongKet,review.NgayDanhGia}):"")).ToArray();
  bool withdrawal=await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==id&&r.Kind=="Withdrawal"&&r.State=="Pending");
  return new(intake,source,tasks,RevisionHash(new{source,Intake=intake,Tasks=tasks,Withdrawal=withdrawal}),withdrawal);
 }
 private async Task<bool> ResolutionEvidenceValid(int id,ConcernEvidence e)
 {var f=await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f=>f.Id==e.Id&&f.ArticleId==id&&f.Kind=="ConcernResolutionEvidence");return f!=null&&f.Size==e.Size&&await RereviewAssignmentBinding.Hash(env.ContentRootPath,f.Path)==e.Hash;}
 private static bool ResolutionOutcome(string outcome,ConcernResolutionVersion v)
 {
  bool findingMatches=v.Finding=="Unresolved"||v.Basis.Intake.Type switch{"Appeal"=>v.Finding=="AppealReviewed","Conflict"=>v.Finding is "NoViolation" or "RemedyVerified","Ethics"=>v.Finding is "NoViolation" or "ViolationConfirmed",_=>false};
  if(!findingMatches)return false;
  if(outcome=="KeepSuspended")return true;
  if(v.Basis.WithdrawalPending&&outcome is "RejectForViolation" or "ReopenDecision")return false;
  if(v.ResponseState=="Pending")return false;
  if(outcome=="CloseNoAction")return v.Basis.Intake.Type!="Appeal"&&v.Finding=="NoViolation";
  if(outcome=="UpholdDecision")return v.Basis.Intake.Type=="Appeal"&&v.Finding=="AppealReviewed";
  if(outcome=="RejectForViolation")return v.Basis.Intake.Type=="Ethics"&&v.Finding=="ViolationConfirmed";
  if(outcome=="ResumeAfterRemedy")return v.Basis.Intake.Type=="Conflict"&&v.Finding=="RemedyVerified"&&!v.Basis.Tasks.Any(t=>v.Basis.Intake.ImplicatedIds.Contains(t.ReviewerId)&&t.HasReview&&t.State!="Đã hủy")&&!v.Basis.Source.Decisions.Any(d=>v.Basis.Intake.ImplicatedIds.Contains(d.ActorId));
  return outcome=="ReopenDecision"&&v.ReconsiderDecisionId!=null&&v.Finding is "AppealReviewed" or "RemedyVerified";
 }
 public async Task<ConcernResolutionSnapshot> ReadConcernResolution(int id,int actor,string role)
 {
  var basis=await ResolutionBasisFor(id,actor,role);var rows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernResolutionVersion").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();var history=rows.Select(r=>JsonSerializer.Deserialize<ConcernResolutionVersion>(r.Payload)!).ToArray();var v=history.FirstOrDefault(x=>x.CaseId==basis.Intake.CaseId);
  int authority=v?.AuthorityId??basis.Intake.AuthorityId;if(role=="EIC"&&authority!=actor)throw new UnauthorizedAccessException();
  var authorities=await db.NguoiDungs.AsNoTracking().Where(u=>u.TrangThai&&!db.PhanCongPhanBiens.Any(p=>p.MaBaiBao==id&&p.MaNguoiDung==u.MaNguoiDung)&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Tổng biên tập")).OrderBy(u=>u.MaNguoiDung).Select(u=>new ConcernPerson(u.MaNguoiDung,u.HoTen,u.Email)).ToListAsync();
  var sourceDecision=basis.Source.Decisions.FirstOrDefault(d=>d.Id==(v?.ReconsiderDecisionId??basis.Intake.DecisionId));
  authorities=authorities.Where(u=>!basis.Source.Authors.Any(a=>a.Id==u.Id||a.Email.Equals(u.Email,StringComparison.OrdinalIgnoreCase))&&!basis.Intake.ImplicatedIds.Contains(u.Id)&&u.Id!=sourceDecision?.ActorId&&!u.Email.Equals(basis.Intake.Contact.Trim(),StringComparison.OrdinalIgnoreCase)).ToList();
  var actions=(await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernResolutionAudit").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).Select(r=>r.Payload).ToListAsync()).Select(j=>JsonSerializer.Deserialize<ConcernResolutionAudit>(j)!).ToArray();
  bool intakeReady=basis.Intake.State=="AwaitingIndependentResolution";bool held=await HasConcernHold(db,id);bool authorityValid=authorities.Any(a=>a.Id==authority);
  bool intakeProof=await ConcernEvidenceValid(id,basis.Intake.Evidence);
  bool current=v!=null&&v.Basis.Revision==basis.Revision&&await ResolutionEvidenceValid(id,v.Evidence)&&intakeProof&&authorityValid;
  string stage=v?.State??"Preparing";bool editable=stage is "Preparing" or "Editing" or "Returned" or "FollowUp";bool eligible=intakeReady&&held&&basis.Source.ArticleStatus is not ("Đã xuất bản" or "Đã phát hành" or "Đã rút");
  string? reason=!intakeReady?"Hoàn tất bước ghi hướng thẩm tra trước khi giải quyết.":!eligible?"Vụ việc đã giải quyết hoặc bài đã kết thúc; chỉ xem.":!authorityValid?"Chưa có Tổng biên tập độc lập hợp lệ. Biên tập viên lưu văn bản cơ chế/phân công và chọn Tổng biên tập độc lập khác.":v!=null&&!current?"Nguồn/PDF đã đổi; cần trả và đối chiếu lại.":null;
  return new(id,$"JST-{id:D4}",stage,RevisionHash(new{basis,v,Authorities=authorities,Current=current,Held=held}),basis,v,history,actions,authorities,new(true,role=="Editor"&&eligible&&editable&&authorities.Count>0,role=="Editor"&&eligible&&editable&&current,role=="EIC"&&eligible&&stage=="PendingAuthority",role=="EIC"&&eligible&&stage=="PendingAuthority"&&current,history.Length>0||intakeProof,reason));
 }
 public async Task<IReadOnlyList<ConcernResolutionInboxItem>> ConcernResolutionInbox(int actor)
 {await IssuePreparationActor(actor,"Editor");var intake=await ConcernInbox(actor);var items=new List<ConcernResolutionInboxItem>();foreach(var entry in intake){if(entry.Stage is not ("AwaitingIndependentResolution" or "Resolved"))continue;var row=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==entry.ArticleId&&r.Kind=="ConcernResolutionVersion").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).FirstOrDefaultAsync();var v=row==null?null:JsonSerializer.Deserialize<ConcernResolutionVersion>(row.Payload);if(v!=null&&v.CaseId!=entry.CaseId)continue;items.Add(new(entry.ArticleId,entry.ArticleCode,entry.Title,entry.CaseId,v?.Id??entry.VersionId,v?.State??"Preparing",v?.DecidedUtc??v?.SubmittedUtc??v?.SavedUtc??entry.UpdatedUtc));}return items.OrderByDescending(i=>i.UpdatedUtc).ToArray();}
 public async Task<IReadOnlyList<ConcernResolutionQueueItem>> ConcernResolutionQueue(int actor)
 {await IssuePreparationActor(actor,"EIC");var ids=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="ConcernResolutionVersion"&&r.State=="PendingAuthority"&&r.ArticleId!=null).Select(r=>r.ArticleId!.Value).Distinct().ToListAsync();var items=new List<ConcernResolutionQueueItem>();foreach(int id in ids){try{var s=await ReadConcernResolution(id,actor,"EIC");if(s.Access.CanReturn&&s.Version?.SubmittedUtc is DateTime at)items.Add(new(id,s.ArticleCode,s.Basis.Source.Title,s.Version.CaseId,s.Version.Id,s.Version.AuthorityId,at));}catch(UnauthorizedAccessException){}}return items;}
 public async Task<ConcernResolutionSnapshot> WriteConcernResolution(int id,int actor,ConcernResolutionCommand c)
 {
  HuitJournal.Shared.EditorialFeatureScope.RequireExtendedWorkflows();
  Validate(c);if(c.RequestId==Guid.Empty||!c.Acknowledged||c.Note.Trim().Length<10||c.Action is not ("Save" or "Submit" or "Return" or "Decide"))throw new ArgumentException("Đối chiếu đúng hồ sơ và nhập căn cứ 10–4000 ký tự.");if(c.WorkRole!=(c.Action is "Save" or "Submit"?"Editor":"EIC"))throw new UnauthorizedAccessException();await ScreeningActor(id,actor,c.WorkRole);
  if(c.Evidence!=null&&c.Action!="Save")throw new ArgumentException("Chỉ thay PDF khi lưu hồ sơ xác minh.");string? hash=null;if(c.Evidence!=null){await WorkflowFileStorage.ValidateAsync(c.Evidence);if(Path.GetExtension(c.Evidence.FileName).ToLowerInvariant()!=".pdf")throw new ArgumentException("Chọn PDF xác minh/giải trình.");await using var stream=c.Evidence.OpenReadStream();hash=Convert.ToHexString(await SHA256.HashDataAsync(stream));}
  string fingerprint=RevisionHash(new{id,actor,c.RequestId,c.VersionId,c.ExpectedRevision,c.WorkRole,c.Action,c.Acknowledged,c.AuthorityId,c.ProcessBasis,c.ResponseState,c.ResponseNote,c.Finding,c.Findings,c.ProposedOutcome,c.ReconsiderDecisionId,c.Note,c.DecisionOutcome,c.AuthorMessage,Hash=hash});
  await using var tx=await db.Database.BeginTransactionAsync();await WorkflowTools.LockAsync(db,"Journal:IssueComposition");await WorkflowTools.LockAsync(db,"Journal:Article:"+id);var before=await ReadConcernResolution(id,actor,c.WorkRole);var receipt=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==c.RequestId);if(receipt!=null){using var j=JsonDocument.Parse(receipt.Payload);if(receipt.Kind!="ConcernResolutionCommand"||receipt.ArticleId!=id||receipt.UserId!=actor||j.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return j.RootElement.GetProperty("Document").Deserialize<ConcernResolutionSnapshot>()!;}
  if(before.Revision!=c.ExpectedRevision)throw new DbUpdateConcurrencyException();bool permitted=c.Action switch{"Save"=>before.Access.CanSave,"Submit"=>before.Access.CanSubmit,"Return"=>before.Access.CanReturn,_=>before.Access.CanDecide};if(!permitted)throw new InvalidOperationException(before.Access.BlockReason??"Không được thực hiện ở bước hiện tại.");var user=(await db.NguoiDungs.FindAsync(actor))!;WorkflowFile? added=null;ConcernResolutionVersion next;
  try{
   if(c.Action=="Save"){
    if(c.ProcessBasis.Trim().Length<20||c.ResponseState is not ("Received" or "NotApplicableByPolicy" or "Pending")||c.ResponseNote.Trim().Length<20||c.Finding is not ("NoViolation" or "AppealReviewed" or "RemedyVerified" or "ViolationConfirmed" or "Unresolved")||c.Findings.Trim().Length<20)throw new ArgumentException("Ghi rõ cơ chế thẩm quyền độc lập, việc giải trình, căn cứ xác minh và kết quả.");
    Guid? decisionId=before.Basis.Intake.Type=="Appeal"?before.Basis.Intake.DecisionId:c.ReconsiderDecisionId;if(before.Basis.Intake.Type=="Appeal"&&c.ReconsiderDecisionId!=decisionId)throw new ArgumentException("Giữ đúng quyết định bị khiếu nại.");var decision=before.Basis.Source.Decisions.FirstOrDefault(d=>d.Id==decisionId);
    if(before.Basis.Intake.Type=="Appeal"&&(decision==null||before.Basis.Source.Decisions.FirstOrDefault()?.Id!=decision.Id||before.Basis.Intake.Source.Decisions.FirstOrDefault(d=>d.Id==decision.Id)?.Hash!=decision.Hash))throw new InvalidOperationException("Quyết định bị khiếu nại đã đổi hoặc được thay thế; cần xác minh lại vụ việc, không duyệt căn cứ cũ.");
    var target=before.Authorities.FirstOrDefault(a=>a.Id==c.AuthorityId);if(target==null||target.Id==decision?.ActorId)throw new ArgumentException("Chọn Tổng biên tập độc lập và lưu văn bản căn cứ phân công; không chọn người quyết định nguồn.");
    if(c.Finding=="NoViolation"&&before.History.Any(v=>v.Finding=="ViolationConfirmed"&&v.DeciderId!=null))throw new InvalidOperationException("Không dùng đóng không vi phạm để bỏ qua kết luận vi phạm đã được Tổng biên tập xác nhận; cần quy trình xem xét lại kết luận riêng.");
    if(c.Evidence==null&&before.Version is {} oldVersion&&(c.ResponseState!=oldVersion.ResponseState||c.Finding!=oldVersion.Finding||c.AuthorityId!=oldVersion.AuthorityId))throw new ArgumentException("Cần PDF mới khi thay kết quả xác minh, tình trạng giải trình hoặc thẩm quyền độc lập.");
    var row=new WorkflowRecord{ArticleId=id,UserId=actor,Kind="ConcernResolutionVersion",State="Editing"};ConcernEvidence? evidence=before.Version?.Evidence;
    if(c.Evidence!=null){added=await WorkflowFileStorage.SaveAsync(env.ContentRootPath,row,actor,"ConcernResolutionEvidence",c.Evidence);if(await RereviewAssignmentBinding.Hash(env.ContentRootPath,added.Path)!=hash)throw new ArgumentException("PDF đã đổi khi tải.");db.WorkflowFiles.Add(added);evidence=new(added.Id,"resolution-"+added.Id.ToString("N"),added.Name,added.Size,hash!);}
    if(evidence==null||c.Evidence==null&&!await ResolutionEvidenceValid(id,evidence))throw new ArgumentException("Cần PDF tổng hợp xác minh/giải trình và căn cứ cơ chế độc lập.");
    next=new(row.Id,before.Basis.Intake.CaseId,before.History.Count+1,before.Basis,actor,user.HoTen,target.Id,target.Name,c.ProcessBasis.Trim(),c.ResponseState,c.ResponseNote.Trim(),c.Finding,c.Findings.Trim(),c.ProposedOutcome,decisionId,evidence,DateTime.UtcNow,"Editing");if(!ResolutionOutcome(c.ProposedOutcome,next))throw new ArgumentException("Đề xuất chưa phù hợp loại vụ việc, kết quả xác minh hoặc tình trạng giải trình.");if(c.ProposedOutcome=="ReopenDecision"&&(decision==null||before.Basis.Source.Decisions.FirstOrDefault()?.Id!=decision.Id))throw new ArgumentException("Chỉ mở lại đúng quyết định hiện hành đã ban hành; không mở vòng phản biện tự động.");row.Payload=JsonSerializer.Serialize(next);db.WorkflowRecords.Add(row);
   }else{
    if(before.Version==null||before.Version.Id!=c.VersionId)throw new DbUpdateConcurrencyException();next=before.Version;
    if(c.Action=="Submit")next=next with{State="PendingAuthority",SubmittedUtc=DateTime.UtcNow,SubmissionNote=c.Note.Trim()};
    else if(c.Action=="Return")next=next with{State="Returned",DeciderId=actor,DecidedUtc=DateTime.UtcNow,DecisionNote=c.Note.Trim()};
    else{
     if(c.AuthorMessage.Trim().Length<10||!ResolutionOutcome(c.DecisionOutcome,next))throw new ArgumentException("Chọn quyết định đúng căn cứ hồ sơ và nhập thông báo tác giả riêng 10–4000 ký tự.");
     string outcome=c.DecisionOutcome;if(outcome=="ReopenDecision"&&(next.ReconsiderDecisionId==null||before.Basis.Source.Decisions.FirstOrDefault()?.Id!=next.ReconsiderDecisionId))throw new InvalidOperationException("Quyết định nguồn đã đổi; không mở lại phiên cũ.");
     var article=(await db.BaiBaos.Include(a=>a.TacGia).SingleAsync(a=>a.MaBaiBao==id));string old=article.TrangThai;var cancelled=new List<int>();
     if(outcome is "RejectForViolation" or "ReopenDecision" or "ResumeAfterRemedy"){
      var tasks=await db.PhanCongPhanBiens.Where(p=>p.MaBaiBao==id&&(outcome=="RejectForViolation"||next.Basis.Intake.ImplicatedIds.Contains(p.MaNguoiDung))&&p.TrangThai!="Đã hủy"&&(p.TrangThai=="Chờ phản hồi"||p.TrangThai=="Đồng ý phản biện"||p.TrangThai=="Đang đánh giá"||p.TrangThai=="Trong hàng đợi"||outcome=="ReopenDecision")).ToListAsync();foreach(var task in tasks){task.TrangThai="Đã hủy";cancelled.Add(task.MaPhanCong);}
     }
     if(outcome=="ReopenDecision"){
      var decision=before.Basis.Source.Decisions.Single(d=>d.Id==next.ReconsiderDecisionId);article.TrangThai="Chờ quyết định";
      db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="ConcernReconsideration",State="Authorized",Payload=JsonSerializer.Serialize(new ConcernReconsideration(next.Id,decision.Id,decision.Kind,actor,next.EditorId,next.Basis.Intake.ImplicatedIds.Append(decision.ActorId).Distinct().ToArray()))});
     }else if(outcome=="RejectForViolation"){article.TrangThai="Từ chối";var proofs=await db.WorkflowRecords.Where(r=>r.ArticleId==id&&r.Kind=="Proof"&&r.State=="Pending").ToListAsync();foreach(var proof in proofs){proof.State="Cancelled";proof.UpdatedUtc=DateTime.UtcNow;}}
     if(outcome!="KeepSuspended"){
      var holds=await db.WorkflowRecords.Where(r=>r.ArticleId==id&&r.Kind=="ConcernHold"&&r.State=="Active").ToListAsync();foreach(var hold in holds){using var j=JsonDocument.Parse(hold.Payload);if(j.RootElement.TryGetProperty("CaseId",out var caseId)&&caseId.GetGuid()==next.CaseId){hold.State="Released";hold.UpdatedUtc=DateTime.UtcNow;}}
      db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="ConcernCaseClosure",State=outcome,Payload=JsonSerializer.Serialize(new{next.CaseId,ResolutionId=next.Id})});
     }
     next=next with{State=outcome=="KeepSuspended"?"FollowUp":"Resolved",DeciderId=actor,DecidedUtc=DateTime.UtcNow,DecisionOutcome=outcome,DecisionNote=c.Note.Trim(),AuthorMessage=c.AuthorMessage.Trim()};
     db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="ConcernResolutionEffect",State=outcome,Payload=JsonSerializer.Serialize(new{next.CaseId,ResolutionId=next.Id,OldStatus=old,NewStatus=article.TrangThai,Cancelled=cancelled})});
     if(article.TrangThai!=old)db.LichSuTrangThais.Add(new(){MaBaiBao=id,TrangThaiCu=old,TrangThaiMoi=article.TrangThai,MaNguoiThucHien=actor,NgayChuyen=WorkflowTools.VietnamNow,GhiChu=c.Note.Trim()[..Math.Min(500,c.Note.Trim().Length)],ThongBaoChoTacGia=c.AuthorMessage.Trim()[..Math.Min(2000,c.AuthorMessage.Trim().Length)]});
     MailOperationPolicy.Queue(db,WorkflowTools.Mail("ConcernResolution",article.TacGia.Email,"[HUIT Journal] Kết quả xử lý vụ việc "+before.ArticleCode,c.AuthorMessage.Trim()),id,next.Id,"ConcernResolutionVersion",JsonSerializer.Serialize(next));NotifyAuthor(article,"ConcernResolution","Cập nhật xử lý vụ việc "+before.ArticleCode,c.AuthorMessage.Trim()[..Math.Min(1000,c.AuthorMessage.Trim().Length)],"article-workflow.html?id="+id);
    }
    var row=await db.WorkflowRecords.SingleAsync(r=>r.Id==next.Id);row.State=next.State;row.Payload=JsonSerializer.Serialize(next);row.UpdatedUtc=DateTime.UtcNow;
   }
   db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="ConcernResolutionAudit",State=c.Action,Payload=JsonSerializer.Serialize(new ConcernResolutionAudit(c.Action,actor,user.HoTen,DateTime.UtcNow,c.Note.Trim(),next))});int recipient=c.Action=="Submit"?next.AuthorityId:next.EditorId;if(c.Action!="Save")db.ThongBaos.Add(new(){MaNguoiDung=recipient,MaBaiBao=id,VaiTroScope="Chung",LoaiSuKien="ConcernResolution",TieuDe="Cập nhật hồ sơ giải quyết độc lập",NoiDung="Có cập nhật hồ sơ được phân công.",LienKetDieuHuong="concern-resolution:"+id,NgayTaoUtc=DateTime.UtcNow});await db.SaveChangesAsync();var after=await ReadConcernResolution(id,actor,c.WorkRole);db.WorkflowRecords.Add(new(){Id=c.RequestId,ArticleId=id,UserId=actor,Kind="ConcernResolutionCommand",State="Succeeded",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=after})});await db.SaveChangesAsync();await tx.CommitAsync();return after;
  }catch{if(added!=null)WorkflowFileStorage.Delete(env.ContentRootPath,added);throw;}
 }
 public async Task<(string Path,string Name)> DownloadConcernResolution(int id,int actor,string role,string key)
 {var s=await ReadConcernResolution(id,actor,role);var candidates=s.History.Select(v=>v.Evidence).Append(s.Basis.Intake.Evidence);var e=candidates.FirstOrDefault(e=>e.Key==key);if(e==null||!s.Access.CanDownloadFile)throw new UnauthorizedAccessException();var file=await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f=>f.Id==e.Id&&f.ArticleId==id&&(f.Kind=="ConcernResolutionEvidence"||f.Kind=="ConcernEvidence"));if(file==null||await RereviewAssignmentBinding.Hash(env.ContentRootPath,file.Path)!=e.Hash)throw new UnauthorizedAccessException();return(UploadStoragePaths.ResolveExistingFile(env.ContentRootPath,file.Path)??throw new KeyNotFoundException(),file.Name);}
}
