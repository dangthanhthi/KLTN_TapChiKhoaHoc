using System.Text.Json;
using System.Security.Cryptography;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
 internal static Task<bool> HasConcernHold(HuitJournal.Api.Data.QLTapChiKhoaHocContext db,int id)=>HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows ? db.WorkflowRecords.AnyAsync(r=>r.ArticleId==id&&r.Kind=="ConcernHold"&&r.State=="Active") : Task.FromResult(false);
 private async Task<ConcernSource> ConcernSourceFor(int id,int actor,string role)
 {
  var a=await ScreeningActor(id,actor,role);var owner=await db.NguoiDungs.AsNoTracking().SingleAsync(u=>u.MaNguoiDung==a.MaNguoiDung);
  var authors=new List<ConcernPerson>{new(owner.MaNguoiDung,owner.HoTen,owner.Email)};
  authors.AddRange(await db.DongTacGias.AsNoTracking().Where(d=>d.MaBaiBao==id).OrderBy(d=>d.ThuTu).ThenBy(d=>d.MaDongTacGia).Select(d=>new ConcernPerson(d.MaNguoiDung??0,d.HoTen,d.Email)).ToListAsync());
  var decisions=new List<ConcernDecision>();
  var records=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&(r.Kind=="InitialReviewProposal"||r.Kind=="RevisionProposal")).OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  foreach(var r in records){using var j=JsonDocument.Parse(r.Payload);if(!j.RootElement.TryGetProperty("Decision",out var dec)||dec.ValueKind!=JsonValueKind.Object)continue;var receipt=dec.Deserialize<RevisionDecisionReceipt>();if(receipt!=null)decisions.Add(new(r.Id,r.Kind,receipt.Draft.Decision,receipt.ActorId,receipt.ActorName,receipt.AtUtc,RevisionHash(new{r.Id,r.State,r.Payload})));}
  var reviewerIds=await db.PhanCongPhanBiens.AsNoTracking().Where(p=>p.MaBaiBao==id).Select(p=>p.MaNguoiDung).Distinct().OrderBy(i=>i).ToListAsync();
  var files=await db.ThuMucBaiBaos.AsNoTracking().Where(f=>f.MaBaiBao==id).OrderBy(f=>f.MaThuMuc).Select(f=>new{f.MaThuMuc,f.DuongDan,f.NgayTaiLen}).ToListAsync();var hashes=new List<object>();foreach(var f in files)hashes.Add(new{f.MaThuMuc,Hash=await RereviewAssignmentBinding.Hash(env.ContentRootPath,f.DuongDan),f.NgayTaiLen});
  return new(id,a.TieuDe,a.TrangThai,RevisionHash(new{id,a.TieuDe,a.TrangThai,a.MaSoTapChi,Authors=authors,Decisions=decisions,Reviewers=reviewerIds,Files=hashes}),authors,decisions);
 }
 private async Task<bool> ConcernEvidenceValid(int id,ConcernEvidence e)
 {
  var f=await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f=>f.Id==e.Id&&f.ArticleId==id&&f.Kind=="ConcernEvidence");return f!=null&&f.Size==e.Size&&await RereviewAssignmentBinding.Hash(env.ContentRootPath,f.Path)==e.Hash;
 }
 public async Task<ConcernSnapshot> ReadConcern(int id,int actor,string role)
 {
  var source=await ConcernSourceFor(id,actor,role);var rows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernVersion").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  var history=rows.Select(r=>JsonSerializer.Deserialize<ConcernVersion>(r.Payload)!).ToArray();var v=history.FirstOrDefault();
  if(v!=null&&(v.ImplicatedIds.Contains(actor)||role=="EIC"&&v.AuthorityId!=actor))throw new UnauthorizedAccessException();
  var authorities=await db.NguoiDungs.AsNoTracking().Where(u=>u.TrangThai&&!db.PhanCongPhanBiens.Any(p=>p.MaBaiBao==id&&p.MaNguoiDung==u.MaNguoiDung)&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Tổng biên tập")).OrderBy(u=>u.MaNguoiDung).Select(u=>new ConcernPerson(u.MaNguoiDung,u.HoTen,u.Email)).ToListAsync();
  authorities=authorities.Where(u=>!source.Authors.Any(a=>a.Id==u.Id||a.Email.Equals(u.Email,StringComparison.OrdinalIgnoreCase))&&!(v?.ImplicatedIds.Contains(u.Id)??false)).ToList();
  var authorIds=source.Authors.Select(a=>a.Id).ToArray();var decisionActors=source.Decisions.Select(d=>d.ActorId).ToArray();var implicatedIds=v?.ImplicatedIds.ToArray()??[];
  var participants=await db.NguoiDungs.AsNoTracking().Where(u=>authorIds.Contains(u.MaNguoiDung)||decisionActors.Contains(u.MaNguoiDung)||implicatedIds.Contains(u.MaNguoiDung)||db.PhanCongPhanBiens.Any(p=>p.MaBaiBao==id&&p.MaNguoiDung==u.MaNguoiDung)||u.TrangThai&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Ban biên tập"||r.VaiTro.TenVaiTro=="Tổng biên tập")).OrderBy(u=>u.MaNguoiDung).Select(u=>new ConcernPerson(u.MaNguoiDung,u.HoTen,u.Email)).ToListAsync();
  var audits=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernAudit").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).Select(r=>r.Payload).ToListAsync();var actions=audits.Select(j=>JsonSerializer.Deserialize<ConcernAudit>(j)!).ToArray();
  bool closed=v!=null&&(await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernCaseClosure").Select(r=>r.Payload).ToListAsync()).Any(payload=>{using var j=JsonDocument.Parse(payload);return j.RootElement.GetProperty("CaseId").GetGuid()==v.CaseId;});
  string stage=closed?"Resolved":v?.State??"NoCase";bool editable=source.ArticleStatus is not ("Đã xuất bản" or "Đã phát hành" or "Đã rút")&&stage is "NoCase" or "Editing" or "Returned";
  bool authority=v!=null&&authorities.Any(u=>u.Id==v.AuthorityId)&&!v.ImplicatedIds.Contains(v.AuthorityId)&&!(v.Type=="Appeal"&&source.Decisions.Any(d=>d.Id==v.DecisionId&&d.ActorId==v.AuthorityId));
  bool current=v!=null&&source.Revision==v.Source.Revision&&await ConcernEvidenceValid(id,v.Evidence)&&authority;
  string? block=stage=="AwaitingIndependentResolution"?"Đã ghi nhận hướng thẩm tra; bài vẫn tạm dừng, cần bước xử lý độc lập tiếp theo.":!authority&&v!=null?"Chưa có người có thẩm quyền độc lập hợp lệ; cần trả và phân công lại.":!current&&v!=null?"Nguồn hoặc bằng chứng đổi; cần đối chiếu lại.":authorities.Count==0?"Chưa có Tổng biên tập độc lập phù hợp. Cần cơ chế phân công theo quy chế, không dùng Admin thay thế.":null;
  return new(id,$"JST-{id:D4}",stage,RevisionHash(new{source,v,Authorities=authorities,Participants=participants,Current=current}),source,v,history,actions,authorities,participants,new(true,role=="Editor"&&editable&&authorities.Count>0,role=="Editor"&&editable&&current,role=="EIC"&&stage=="PendingAuthority",role=="EIC"&&stage=="PendingAuthority"&&current,history.Length>0,block));
 }
 public async Task<IReadOnlyList<ConcernInboxItem>> ConcernInbox(int actor)
 {
  await IssuePreparationActor(actor,"Editor");var ids=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="ConcernVersion"&&r.ArticleId!=null&&db.BaiBaos.Any(a=>a.MaBaiBao==r.ArticleId)).Select(r=>r.ArticleId!.Value).Distinct().ToListAsync();var items=new List<ConcernInboxItem>();
  foreach(int id in ids){var row=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="ConcernVersion"&&r.ArticleId==id).OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).FirstAsync();var v=JsonSerializer.Deserialize<ConcernVersion>(row.Payload)!;if(v.EditorId!=actor||v.ImplicatedIds.Contains(actor))continue;try{var a=await ScreeningActor(id,actor,"Editor");items.Add(new(id,$"JST-{id:D4}",a.TieuDe,v.CaseId,v.Id,(await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="ConcernCaseClosure").Select(r=>r.Payload).ToListAsync()).Any(payload=>{using var j=JsonDocument.Parse(payload);return j.RootElement.GetProperty("CaseId").GetGuid()==v.CaseId;})?"Resolved":v.State,v.AssessedUtc??v.SubmittedUtc??v.SavedUtc));}catch(UnauthorizedAccessException){}}
  return items.OrderByDescending(i=>i.UpdatedUtc).ToArray();
 }
 public async Task<IReadOnlyList<ConcernQueueItem>> ConcernQueue(int actor)
 {
  await IssuePreparationActor(actor,"EIC");var ids=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="ConcernVersion"&&r.State=="PendingAuthority"&&r.ArticleId!=null).Select(r=>r.ArticleId!.Value).Distinct().ToListAsync();var items=new List<ConcernQueueItem>();foreach(int id in ids){try{var s=await ReadConcern(id,actor,"EIC");if(s.Access.CanReturn&&s.Version?.SubmittedUtc is DateTime at)items.Add(new(id,s.ArticleCode,s.Source.Title,s.Version.CaseId,s.Version.Id,s.Version.AuthorityId,at,s.Stage));}catch(UnauthorizedAccessException){}}return items;
 }
 public async Task<ConcernSnapshot> WriteConcern(int id,int actor,ConcernCommand c)
 {
  HuitJournal.Shared.EditorialFeatureScope.RequireExtendedWorkflows();
  Validate(c);if(c.RequestId==Guid.Empty||!c.Acknowledged||c.Note.Trim().Length<10||c.Action is not ("Save" or "Submit" or "Return" or "Assess"))throw new ArgumentException("Đối chiếu hồ sơ, chọn thao tác và nhập căn cứ từ 10 ký tự.");
  if(c.WorkRole!=(c.Action is "Save" or "Submit"?"Editor":"EIC"))throw new UnauthorizedAccessException();await ScreeningActor(id,actor,c.WorkRole);
  if(c.Evidence!=null&&c.Action!="Save")throw new ArgumentException("Chỉ tải bằng chứng khi lưu phiên hồ sơ.");string? hash=null;
  if(c.Evidence!=null){await WorkflowFileStorage.ValidateAsync(c.Evidence);if(Path.GetExtension(c.Evidence.FileName).ToLowerInvariant()!=".pdf")throw new ArgumentException("Chọn PDF bằng chứng.");await using var stream=c.Evidence.OpenReadStream();hash=Convert.ToHexString(await SHA256.HashDataAsync(stream));}
  string fingerprint=RevisionHash(new{id,actor,c.RequestId,c.ExpectedRevision,c.WorkRole,c.Action,c.VersionId,c.Acknowledged,c.Type,c.Reporter,c.Contact,c.Report,c.VerificationNote,ImplicatedIds=c.ImplicatedIds.Distinct().Order(),c.DecisionId,c.AuthorityId,c.Note,c.Assessment,Hash=hash});
  await using var tx=await db.Database.BeginTransactionAsync();await WorkflowTools.LockAsync(db,"Journal:IssueComposition");await WorkflowTools.LockAsync(db,"Journal:Article:"+id);
  var receipt=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==c.RequestId);if(receipt!=null){using var j=JsonDocument.Parse(receipt.Payload);if(receipt.Kind!="ConcernCommand"||receipt.ArticleId!=id||receipt.UserId!=actor||j.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return j.RootElement.GetProperty("Document").Deserialize<ConcernSnapshot>()!;}
  var before=await ReadConcern(id,actor,c.WorkRole);if(before.Revision!=c.ExpectedRevision)throw new DbUpdateConcurrencyException();bool allowed=c.Action switch{"Save"=>before.Access.CanSave,"Submit"=>before.Access.CanSubmit,"Return"=>before.Access.CanReturn,_=>before.Access.CanAssess};if(!allowed)throw new InvalidOperationException(before.Access.BlockReason??"Không được thao tác ở bước hiện tại.");
  var user=(await db.NguoiDungs.FindAsync(actor))!;ConcernVersion next;WorkflowFile? added=null;
  try{
   if(c.Action=="Save"){
    if(c.Type is not ("Appeal" or "Conflict" or "Ethics")||c.Reporter.Trim().Length<3||c.Contact.Trim().Length<5||c.Report.Trim().Length<20||c.VerificationNote.Trim().Length<20||c.ImplicatedIds.Count>30||c.ImplicatedIds.Any(i=>i<=0)||c.ImplicatedIds.Contains(actor))throw new ArgumentException("Nhập người báo/cách liên hệ, nội dung và ghi nhận thẩm tra có căn cứ; người liên quan phải hợp lệ, không tự xử lý vụ việc của mình.");
    if(c.ImplicatedIds.Distinct().Count()!=before.Participants.Count(u=>c.ImplicatedIds.Contains(u.Id)))throw new ArgumentException("Danh sách người liên quan không hợp lệ.");
    if(before.Version!=null&&(c.Type!=before.Version.Type||c.DecisionId!=before.Version.DecisionId))throw new InvalidOperationException("Giữ loại vụ việc và quyết định nguồn của hồ sơ đã mở.");
    var decision=before.Source.Decisions.SingleOrDefault(d=>d.Id==c.DecisionId);if(c.Type=="Appeal"&&decision==null||c.Type!="Appeal"&&c.DecisionId!=null)throw new ArgumentException("Khiếu nại phải chọn đúng quyết định đã ban hành; không suy từ trạng thái bài.");
    var authority=before.Authorities.SingleOrDefault(a=>a.Id==c.AuthorityId);if(authority==null||c.ImplicatedIds.Contains(c.AuthorityId)||authority.Email.Equals(c.Contact.Trim(),StringComparison.OrdinalIgnoreCase)||decision?.ActorId==c.AuthorityId)throw new ArgumentException("Chọn Tổng biên tập độc lập; loại tác giả/người liên quan/người ra quyết định bị khiếu nại.");
    var row=new WorkflowRecord{ArticleId=id,UserId=actor,Kind="ConcernVersion",State="Editing"};ConcernEvidence? evidence=before.Version?.Evidence;
    if(c.Evidence!=null){added=await WorkflowFileStorage.SaveAsync(env.ContentRootPath,row,actor,"ConcernEvidence",c.Evidence);if(await RereviewAssignmentBinding.Hash(env.ContentRootPath,added.Path)!=hash)throw new ArgumentException("PDF đã đổi khi tải.");db.WorkflowFiles.Add(added);evidence=new(added.Id,"evidence-"+added.Id.ToString("N"),added.Name,added.Size,hash!);}
    if(evidence==null||c.Evidence==null&&!await ConcernEvidenceValid(id,evidence))throw new ArgumentException("Cần PDF nguồn tiếp nhận/bằng chứng thật; không chỉ dùng checkbox.");
    next=new(row.Id,before.Version?.CaseId??Guid.NewGuid(),before.History.Count+1,c.Type,c.Reporter.Trim(),c.Contact.Trim(),c.Report.Trim(),c.VerificationNote.Trim(),c.ImplicatedIds.Distinct().Order().ToArray(),c.DecisionId,c.AuthorityId,authority.Name,actor,user.HoTen,before.Source,evidence,DateTime.UtcNow,"Editing",ImplicatedPeople:before.Participants.Where(u=>c.ImplicatedIds.Contains(u.Id)).ToArray());row.Payload=JsonSerializer.Serialize(next);db.WorkflowRecords.Add(row);
    if(!await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==id&&r.Kind=="ConcernHold"&&r.State=="Active"))db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="ConcernHold",State="Active",Payload=JsonSerializer.Serialize(new{next.CaseId,Reason="Tiếp nhận vụ việc cần thẩm tra độc lập."})});
   }else{
    if(before.Version==null||c.VersionId!=before.Version.Id)throw new DbUpdateConcurrencyException();next=before.Version;
    if(c.Action=="Submit")next=next with{State="PendingAuthority",SubmittedUtc=DateTime.UtcNow,SubmissionNote=c.Note.Trim()};
    else{if(next.AuthorityId!=actor)throw new UnauthorizedAccessException();if(c.Action=="Assess"&&c.Assessment is not ("NeedClarification" or "ReferInvestigation" or "ReadyForIndependentDecision"))throw new ArgumentException("Chọn hướng thẩm tra hợp lệ; chưa phải quyết định học thuật.");next=next with{State=c.Action=="Return"?"Returned":"AwaitingIndependentResolution",AssessorId=actor,AssessedUtc=DateTime.UtcNow,Assessment=c.Action=="Assess"?c.Assessment:null,AssessmentNote=c.Note.Trim()};}
    var row=await db.WorkflowRecords.SingleAsync(r=>r.Id==next.Id);row.State=next.State;row.Payload=JsonSerializer.Serialize(next);row.UpdatedUtc=DateTime.UtcNow;
   }
   db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="ConcernAudit",State=c.Action,Payload=JsonSerializer.Serialize(new ConcernAudit(c.Action,actor,user.HoTen,DateTime.UtcNow,c.Note.Trim(),next))});
   int recipient=c.Action=="Submit"?next.AuthorityId:next.EditorId;if(c.Action!="Save")db.ThongBaos.Add(new(){MaNguoiDung=recipient,MaBaiBao=id,VaiTroScope="Chung",LoaiSuKien="ConcernIntake",TieuDe="Hồ sơ khiếu nại/xung đột/đạo đức",NoiDung="Có cập nhật hồ sơ thẩm tra độc lập.",LienKetDieuHuong="concern-intake:"+id,NgayTaoUtc=DateTime.UtcNow});
   await db.SaveChangesAsync();var after=await ReadConcern(id,actor,c.WorkRole);db.WorkflowRecords.Add(new(){Id=c.RequestId,ArticleId=id,UserId=actor,Kind="ConcernCommand",State="Succeeded",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=after})});await db.SaveChangesAsync();await tx.CommitAsync();return after;
  }catch{if(added!=null)WorkflowFileStorage.Delete(env.ContentRootPath,added);throw;}
 }
 public async Task<(string Path,string Name)> DownloadConcern(int id,int actor,string role,string key)
 {var s=await ReadConcern(id,actor,role);var e=s.History.Select(v=>v.Evidence).FirstOrDefault(e=>e.Key==key);if(e==null||!s.Access.CanDownloadFile||!await ConcernEvidenceValid(id,e))throw new UnauthorizedAccessException();var file=await db.WorkflowFiles.AsNoTracking().SingleAsync(f=>f.Id==e.Id&&f.ArticleId==id&&f.Kind=="ConcernEvidence");return(UploadStoragePaths.ResolveExistingFile(env.ContentRootPath,file.Path)??throw new KeyNotFoundException(),file.Name);}
}
