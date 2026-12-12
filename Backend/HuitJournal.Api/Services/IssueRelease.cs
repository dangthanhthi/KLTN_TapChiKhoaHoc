using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
 private async Task<List<IssueReleaseSubmission>> ReleaseHistory(int id)
 {
  var rows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssueReleaseSubmission").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  return rows.Select(r=>JsonSerializer.Deserialize<IssueReleaseSubmission>(r.Payload)!).Where(s=>s.IssueId==id).OrderByDescending(s=>s.Number).ToList();
 }
 public async Task<IReadOnlyList<IssueReleaseQueueItem>> ReadIssueReleaseQueue(int actor)
 {
  await IssuePreparationActor(actor,"EIC");
  var rows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssueReleaseSubmission"&&(r.State=="Pending"||r.State=="Approved")).ToListAsync();
  var ids=rows.Select(r=>JsonSerializer.Deserialize<IssueReleaseSubmission>(r.Payload)!.IssueId).Distinct().Order().ToArray();
  var items=new List<IssueReleaseQueueItem>();
  foreach(int id in ids){try{var s=await ReadIssueRelease(id,actor,"EIC");if(s.Stage is "Pending" or "Approved" && s.Submission!=null)items.Add(new(id,s.Title,s.Status,s.Stage,s.Submission.Id,s.Submission.SubmittedUtc,s.Submission.EditorName,s.Access.CanApprove,s.Access.CanPublish,s.Access.BlockReason));}catch(UnauthorizedAccessException){}}
  return items.OrderBy(i=>i.SubmittedUtc).ThenBy(i=>i.IssueId).ToArray();
 }
 private static bool ReleaseSourcesCurrent(IssuePreparationSnapshot p,IssueReleaseSubmission s)=>p.ContentsComplete&&p.Version?.Id==s.Contents.Id
  &&p.Title==s.Contents.IssueTitle&&p.Volume==s.Contents.Volume&&p.Number==s.Contents.IssueNumber&&p.Year==s.Contents.Year&&p.PlannedDate==s.Contents.PlannedDate
  &&p.Rows.Count==s.Contents.Articles.Count&&s.Contents.Articles.All(a=>p.Candidates.Any(c=>c.IssueId==p.IssueId&&c.ArticleId==a.ArticleId&&c.EvidenceRevision==a.EvidenceRevision));
 public async Task<IssueReleaseSnapshot> ReadIssueRelease(int id,int actor,string role)
 {
  var p=await ReadIssuePreparationCore(id,actor,role,false);var history=await ReleaseHistory(id);var current=history.FirstOrDefault();
  // Also protect archived contents after a conflicted article was removed from the current issue.
  string email=(await db.NguoiDungs.AsNoTracking().SingleAsync(u=>u.MaNguoiDung==actor)).Email;
  int[] oldIds=history.SelectMany(s=>s.Contents.Articles).Select(a=>a.ArticleId).Distinct().ToArray();
  if(await db.BaiBaos.AnyAsync(a=>oldIds.Contains(a.MaBaiBao)&&(a.MaNguoiDung==actor||a.DongTacGias.Any(d=>d.MaNguoiDung==actor||d.Email==email))))throw new UnauthorizedAccessException();
  string state=current?.State??"Draft";bool published=state=="Published"&&p.Status=="Đã xuất bản";
  bool sources=current!=null&&ReleaseSourcesCurrent(p,current);
  bool editable=p.Status is "Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa";
  bool submit=role=="Editor"&&editable&&p.ContentsComplete&&(state is "Draft" or "Returned");
  bool pending=state=="Pending"&&p.Status=="Chờ duyệt phát hành";
  bool approved=state=="Approved"&&p.Status=="Đã duyệt phát hành";
  bool due=!p.PlannedDate.HasValue||p.PlannedDate.Value<=WorkflowTools.VietnamNow;
  var findings=published?new List<IssuePreparationFinding>():p.Findings.ToList();
  if(current!=null&&!sources&&!published)findings.Add(new("SourceChanged","Nguồn đã đổi so với hồ sơ trình. Trả sửa và lưu/đối chiếu lại trước khi trình mới.",null));
  if(approved&&!due)findings.Add(new("NotDue","Chưa đến ngày phát hành dự kiến. Tổng biên tập có thể hẹn phát hành.",null));
  var actionRows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssueReleaseAction").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  var actions=actionRows.Select(r=>JsonSerializer.Deserialize<IssueReleaseAudit>(r.Payload)!).Where(a=>a.IssueId==id).ToArray();
  string stage=published?"Published":state=="Returned"?"Returned":pending?"Pending":approved?"Approved":"Draft";
  var schedule = current == null ? null : await CurrentReleaseSchedule(id, current.Id);
  string revision=RevisionHash(new{p.Revision,Current=current,Schedule=schedule?.Id,History=history.Select(s=>new{s.Id,s.State,s.DecisionUtc,s.PublishedUtc})});
  return new(id,p.Title,p.Status,stage,revision,p.Version,current,history,findings,actions,
   new(true,submit,role=="EIC"&&(pending||approved),role=="EIC"&&pending&&sources,role=="EIC"&&approved&&sources&&due,
    p.Access.CanDownloadFile||history.Any(s=>s.Contents.Articles.Any(a=>a.FileKey!=null)),
    published?"Số đã phát hành; hồ sơ chỉ xem.":(pending||approved)&&!sources?"Nguồn đã đổi; cần trả sửa và trình hồ sơ mới.":approved&&!due?"Chưa đến ngày phát hành dự kiến.":null) { CanSchedule = role=="EIC" && approved && sources && !due && schedule==null }) { ScheduledAtUtc = schedule?.UpdatedUtc };
 }
 public async Task<IssueReleaseSnapshot> WriteIssueRelease(int id,int actor,IssueReleaseCommand c)
 {
  Validate(c);await IssuePreparationActor(actor,c.WorkRole);
  if(c.RequestId==Guid.Empty||c.Action is not ("Submit" or "Return" or "Approve" or "Publish" or "Schedule")||c.Note.Trim().Length<10||!c.ContentsChecked)throw new ArgumentException("Chọn thao tác, xác nhận đối chiếu và ghi rõ nội dung 10–2000 ký tự.");
  if(c.WorkRole!=(c.Action=="Submit"?"Editor":"EIC"))throw new UnauthorizedAccessException();
  string fingerprint=RevisionHash(new{id,actor,Command=c});
  await using var tx=db.Database.CurrentTransaction==null?await db.Database.BeginTransactionAsync():null;await WorkflowTools.LockAsync(db,"Journal:IssueComposition");await WorkflowTools.LockAsync(db,"Journal:IssuePreparation:"+id);
  // Revalidate authority/COI even for a stored retry receipt.
  await ReadIssueRelease(id,actor,c.WorkRole);
  var prior=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==c.RequestId);
  if(prior!=null){using var json=JsonDocument.Parse(prior.Payload);if(prior.Kind!="IssueReleaseCommand"||prior.UserId!=actor||json.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return json.RootElement.GetProperty("Document").Deserialize<IssueReleaseSnapshot>()!;}
  var members=await db.BaiBaos.AsNoTracking().Where(a=>a.MaSoTapChi==id).Select(a=>a.MaBaiBao).OrderBy(a=>a).ToListAsync();foreach(var aid in members)await WorkflowTools.LockAsync(db,"Journal:Article:"+aid);
  var before=await ReadIssueRelease(id,actor,c.WorkRole);if(before.Revision!=c.ExpectedRevision)throw new DbUpdateConcurrencyException();
  bool permitted=c.Action switch{"Submit"=>before.Access.CanSubmit,"Return"=>before.Access.CanReturn,"Approve"=>before.Access.CanApprove,"Publish"=>before.Access.CanPublish,"Schedule"=>before.Access.CanSchedule,_=>false};
  if(!permitted)throw new InvalidOperationException(before.Access.BlockReason??"Hồ sơ chưa đủ điều kiện cho thao tác này.");
  var user=(await db.NguoiDungs.FindAsync(actor))!;var issue=(await db.SoTapChis.FindAsync(id))!;IssueReleaseSubmission next;
  if(c.Action=="Submit"){
   if(c.PreparationVersionId!=before.CurrentContents?.Id||c.SubmissionId!=null)throw new DbUpdateConcurrencyException();
   next=new(Guid.NewGuid(),id,before.History.Count+1,actor,user.HoTen,DateTime.UtcNow,c.Note.Trim(),before.CurrentContents!,"Pending",null,null,null,null,null);
   issue.TrangThai="Chờ duyệt phát hành";
   db.WorkflowRecords.Add(new(){Id=next.Id,UserId=actor,Kind="IssueReleaseSubmission",State=next.State,Payload=JsonSerializer.Serialize(next)});
  }else{
   if(before.Submission==null||c.SubmissionId!=before.Submission.Id||c.PreparationVersionId!=before.Submission.Contents.Id)throw new DbUpdateConcurrencyException();
   next=before.Submission;
   if(c.Action=="Return"){next=next with{State="Returned",DecisionActorId=actor,DecisionActorName=user.HoTen,DecisionUtc=DateTime.UtcNow,DecisionNote=c.Note.Trim()};issue.TrangThai="Yêu cầu chỉnh sửa";}
   if(c.Action=="Approve"){next=next with{State="Approved",DecisionActorId=actor,DecisionActorName=user.HoTen,DecisionUtc=DateTime.UtcNow,DecisionNote=c.Note.Trim()};issue.TrangThai="Đã duyệt phát hành";}
   if(c.Action=="Schedule") await SaveReleaseSchedule(id,actor,before,c.Note.Trim());
   if(c.Action is "Return" or "Publish") await FinishReleaseSchedules(id, c.Action=="Publish" ? "Published" : "Cancelled");
   if(c.Action=="Publish"){
    await PublishReleaseContents(issue,actor,next);
    next=next with{State="Published",PublishedUtc=DateTime.UtcNow};
   }
   var record=(await db.WorkflowRecords.SingleAsync(r=>r.Id==next.Id));record.State=next.State;record.Payload=JsonSerializer.Serialize(next);record.UpdatedUtc=DateTime.UtcNow;
  }
  if(c.Action=="Submit")
  {
   var reviewers=await db.NguoiDungs.AsNoTracking().Where(u=>u.TrangThai&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Tổng biên tập")).ToListAsync();
   foreach(var reviewer in reviewers){if(await db.BaiBaos.AnyAsync(a=>members.Contains(a.MaBaiBao)&&(a.MaNguoiDung==reviewer.MaNguoiDung||a.DongTacGias.Any(d=>d.MaNguoiDung==reviewer.MaNguoiDung||d.Email==reviewer.Email))))continue;
    db.ThongBaos.Add(new(){MaNguoiDung=reviewer.MaNguoiDung,VaiTroScope="Chung",LoaiSuKien="IssueRelease",TieuDe="Hồ sơ số chờ duyệt phát hành: "+issue.TenSo,NoiDung="Biên tập viên đã trình bộ hồ sơ cố định. Mở hồ sơ để xem và quyết định.",LienKetDieuHuong="issue-release:"+id,NgayTaoUtc=DateTime.UtcNow});}
  }
  else if(c.Action is "Return" or "Approve")
   db.ThongBaos.Add(new(){MaNguoiDung=next.EditorId,VaiTroScope="Chung",LoaiSuKien="IssueRelease",TieuDe=c.Action=="Return"?"Hồ sơ số được trả sửa":"Hồ sơ số đã được duyệt phát hành",NoiDung=c.Note.Trim(),LienKetDieuHuong="issue-release:"+id,NgayTaoUtc=DateTime.UtcNow});
  // Append immutable action evidence, including publication note; later decisions never rewrite this trail.
  db.WorkflowRecords.Add(new(){UserId=actor,Kind="IssueReleaseAction",State=c.Action,Payload=JsonSerializer.Serialize(new IssueReleaseAudit(id,actor,user.HoTen,c.WorkRole,DateTime.UtcNow,c.Action,c.Note.Trim(),next))});
  await db.SaveChangesAsync();var after=await ReadIssueRelease(id,actor,c.WorkRole);
  db.WorkflowRecords.Add(new(){Id=c.RequestId,UserId=actor,Kind="IssueReleaseCommand",State="Succeeded",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=after})});
  await db.SaveChangesAsync();if(tx!=null)await tx.CommitAsync();return after;
 }
 private async Task PublishReleaseContents(SoTapChi issue,int actor,IssueReleaseSubmission submission)
 {
  var articles=await db.BaiBaos.Include(a=>a.TacGia).Include(a=>a.DongTacGias).ThenInclude(d=>d.NguoiDung).Where(a=>a.MaSoTapChi==issue.MaSoTapChi).ToListAsync();
  if(articles.Count==0||articles.Count!=submission.Contents.Articles.Count)throw new DbUpdateConcurrencyException();
  var now=WorkflowTools.VietnamNow;issue.TrangThai="Đã xuất bản";issue.NgayPhatHanh??=now;
  foreach(var a in articles){
   string old=a.TrangThai;a.TrangThai="Đã xuất bản";a.NgayCapNhat=now;
   db.LichSuTrangThais.Add(new(){MaBaiBao=a.MaBaiBao,TrangThaiCu=old,TrangThaiMoi=a.TrangThai,NgayChuyen=now,MaNguoiThucHien=actor,GhiChu="Phát hành theo hồ sơ số đã được Tổng biên tập duyệt: "+submission.Id,ThongBaoChoTacGia=$"Bài đã phát hành trong số {issue.TenSo}."});
   var recipients=a.DongTacGias.Where(d=>d.NguoiDung?.TrangThai==true).Select(d=>d.NguoiDung!).Append(a.TacGia).Where(u=>u.TrangThai&&!string.IsNullOrWhiteSpace(u.Email)).DistinctBy(u=>u.Email.Trim().ToLowerInvariant());
   foreach(var u in recipients){
    db.EmailOutboxes.Add(AuthorWorkflowNotifications.Publication(u.Email,u.HoTen,a,issue,config["EmailVerification:PublicWebBaseUrl"]??"https://kltn-tap-chi-khoa-hoc.vercel.app"));
    db.ThongBaos.Add(new(){MaNguoiDung=u.MaNguoiDung,VaiTroScope="TacGia",LoaiSuKien="XuatBan",TieuDe=$"[Xuất bản] Bài báo #{a.MaBaiBao}",NoiDung=$"Bài báo đã phát hành trong số {issue.TenSo}.",LienKetDieuHuong=$"article-detail.html?id={a.MaBaiBao}",MaBaiBao=a.MaBaiBao,NgayTaoUtc=DateTime.UtcNow});
   }
  }
 }
 public async Task<(string Path,string Name)> DownloadIssueReleaseFile(int id,int actor,string role,string key)
 {
  var s=await ReadIssueRelease(id,actor,role);var a=(s.CurrentContents?.Articles??[]).Concat(s.History.SelectMany(h=>h.Contents.Articles)).FirstOrDefault(a=>a.FileKey==key);
  if(!s.Access.CanDownloadFile||a==null)throw new UnauthorizedAccessException();return await DownloadProofProductionFile(a.ArticleId,actor,role,key);
 }
}
