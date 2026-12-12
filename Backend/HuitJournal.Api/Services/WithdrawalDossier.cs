using System.Text.Json;
using System.Security.Cryptography;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
 public async Task<IReadOnlyList<WithdrawalQueueItem>> WithdrawalDossierQueue(int actor)
 {
  await IssuePreparationActor(actor,"EIC");var ids=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="WithdrawalDossier"&&r.State=="PendingEic"&&r.ArticleId!=null).Select(r=>r.ArticleId!.Value).Distinct().ToListAsync();var items=new List<WithdrawalQueueItem>();
  foreach(int id in ids){try{var s=await ReadWithdrawalDossier(id,actor,"EIC");if(s.Access.CanReturn&&s.Version?.SubmittedUtc is DateTime at)items.Add(new(id,s.ArticleCode,s.Title,s.Version.Id,at,s.Access.CanApprove||s.Access.CanReject));}catch(UnauthorizedAccessException){}}
  return items.OrderBy(i=>i.SubmittedUtc).ThenBy(i=>i.ArticleId).ToArray();
 }
 public async Task<IReadOnlyList<WithdrawalInboxItem>> WithdrawalInbox(int actor)
 {
  await IssuePreparationActor(actor,"Editor");
  var ids=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="Withdrawal"&&r.ArticleId!=null&&db.BaiBaos.Any(a=>a.MaBaiBao==r.ArticleId)).Select(r=>r.ArticleId!.Value).Distinct().ToListAsync();var result=new List<WithdrawalInboxItem>();
  foreach(int id in ids){try{
   var article=await ScreeningActor(id,actor,"Editor");
   var request=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="Withdrawal").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).FirstAsync();
   var versions=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="WithdrawalDossier").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).Select(r=>r.Payload).ToListAsync();
   var v=versions.Select(p=>JsonSerializer.Deserialize<WithdrawalVersion>(p)!).FirstOrDefault(v=>v.Basis.RequestId==request.Id);
   string stage=v?.State??"Preparing";using var json=JsonDocument.Parse(request.Payload);
   if(request.State=="Pending"&&stage is "Preparing" or "Editing" or "Returned" || v?.EditorId==actor&&stage is "Approved" or "Rejected")
    result.Add(new(id,$"JST-{id:D4}",article.TieuDe,request.Id,v?.DecisionUtc??DateTime.SpecifyKind(request.CreatedUtc,DateTimeKind.Utc),stage,v?.DecisionNote??(json.RootElement.TryGetProperty("Reason",out var reason)?reason.GetString():"Yêu cầu cũ; mở hồ sơ để kiểm tra căn cứ.")??""));
  }catch(UnauthorizedAccessException){}}
  return result.OrderByDescending(i=>i.AtUtc).ToArray();
 }
 private static string articleTitle(BaiBao a)=>a.TieuDe;
 private async Task<WithdrawalBasis?> WithdrawalSource(BaiBao a,WorkflowRecord? request)
 {
  if(request==null)return null;using var json=JsonDocument.Parse(request.Payload);string reason=json.RootElement.GetProperty("Reason").GetString()??"";
  var author=(await db.NguoiDungs.AsNoTracking().SingleAsync(u=>u.MaNguoiDung==a.MaNguoiDung));
  var authors=new List<WithdrawalAuthor>{new(a.MaNguoiDung,author.HoTen,author.Email,true)};
  authors.AddRange(await db.DongTacGias.AsNoTracking().Where(d=>d.MaBaiBao==a.MaBaiBao).OrderBy(d=>d.ThuTu).ThenBy(d=>d.MaDongTacGia).Select(d=>new WithdrawalAuthor(d.MaNguoiDung,d.HoTen,d.Email,false)).ToListAsync());
  var files=await db.ThuMucBaiBaos.AsNoTracking().Where(f=>f.MaBaiBao==a.MaBaiBao).OrderBy(f=>f.MaThuMuc).Select(f=>new{f.MaThuMuc,f.TenThuMuc,f.KichThuoc,f.NgayTaiLen,f.DuongDan}).ToListAsync();
  var fileEvidence=new List<object>();foreach(var f in files)fileEvidence.Add(new{f.MaThuMuc,f.TenThuMuc,f.KichThuoc,f.NgayTaiLen,Hash=await RereviewAssignmentBinding.Hash(env.ContentRootPath,f.DuongDan)});
  var assignments=await db.PhanCongPhanBiens.AsNoTracking().Where(p=>p.MaBaiBao==a.MaBaiBao).OrderBy(p=>p.MaPhanCong).Select(p=>new{p.MaPhanCong,p.MaNguoiDung,p.TrangThai,p.SoVong,p.HanHoanThanh}).ToListAsync();
  return new(request.Id,reason,request.UserId??a.MaNguoiDung,DateTime.SpecifyKind(request.CreatedUtc,DateTimeKind.Utc),a.TrangThai,a.MaSoTapChi,authors,
   RevisionHash(new{a.MaBaiBao,a.TieuDe,a.TrangThai,a.MaSoTapChi,a.TrangBatDau,a.TrangKetThuc,Authors=authors,Files=fileEvidence,Assignments=assignments,Request=request.Id,request.Payload,request.State,request.RowVersion}),articleTitle(a));
 }
 public async Task<WithdrawalSnapshot> ReadWithdrawalDossier(int id,int actor,string role)
 {
  var article=await ScreeningActor(id,actor,role);
  var requests=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="Withdrawal").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  var request=requests.FirstOrDefault(r=>r.State=="Pending")??requests.FirstOrDefault();var basis=await WithdrawalSource(article,request);
  var rows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="WithdrawalDossier").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  var history=rows.Select(r=>JsonSerializer.Deserialize<WithdrawalVersion>(r.Payload)!).ToArray();var version=history.FirstOrDefault(v=>v.Basis.RequestId==request?.Id);
  var auditRows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="WithdrawalAudit").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
  var actions=auditRows.Select(r=>JsonSerializer.Deserialize<WithdrawalAudit>(r.Payload)!).ToArray();
  bool pending=request?.State=="Pending"&&article.TrangThai is not ("Đã xuất bản" or "Đã phát hành" or "Đã rút");
  bool current=basis!=null&&version?.Basis.SourceRevision==basis.SourceRevision;
  bool proof=version!=null&&await WithdrawalEvidenceValid(id,version.Evidence);
  string stage=version?.State??(basis==null?"NoRequest":"Preparing");bool editing=stage is "Preparing" or "Editing" or "Returned";
  bool ready=version!=null&&current&&proof;
  bool agreement=version?.ConsentStatus=="AllAgreed";
  bool concernHeld=await HasConcernHold(db,id);
  return new(id,$"JST-{id:D4}",article.TieuDe,article.TrangThai,stage,RevisionHash(new{Basis=basis,Version=version,Requests=requests.Select(r=>new{r.Id,r.State,r.RowVersion}),EvidenceValid=proof,ConcernHeld=concernHeld}),basis,version,
   requests.Select(r=>{using var j=JsonDocument.Parse(r.Payload);return new WithdrawalRequestInfo(r.Id,r.UserId??article.MaNguoiDung,DateTime.SpecifyKind(r.CreatedUtc,DateTimeKind.Utc),j.RootElement.GetProperty("Reason").GetString()??"",r.State);}).ToArray(),history,actions,
   new(true,role=="Editor"&&pending&&editing,role=="Editor"&&pending&&editing&&ready,role=="EIC"&&pending&&stage=="PendingEic",role=="EIC"&&pending&&stage=="PendingEic"&&ready&&agreement&&!concernHeld,role=="EIC"&&pending&&stage=="PendingEic"&&ready,history.Length>0,
    concernHeld?"Đang có vụ việc cần thẩm tra độc lập; chưa chấp thuận rút để bỏ qua việc xác minh.":!pending?"Không có yêu cầu rút đang chờ hoặc bài đã kết thúc; chỉ xem.":!current&&version!=null?"Nguồn hồ sơ thay đổi. Trả Biên tập viên để đối chiếu và trình lại.":!proof&&version!=null?"File bằng chứng thiếu hoặc đã đổi; cần lưu lại.":version?.ConsentStatus is "Incomplete" or "Disputed"?"Đồng thuận chưa đầy đủ hoặc đang tranh chấp; không được chấp thuận rút.":null));
 }
 private async Task<bool> WithdrawalEvidenceValid(int id,WithdrawalEvidence evidence)
 {
  var file=await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f=>f.Id==evidence.Id&&f.ArticleId==id&&f.Kind=="WithdrawalEvidence");
  return file!=null&&await RereviewAssignmentBinding.Hash(env.ContentRootPath,file.Path)==evidence.Hash;
 }
 public async Task<WithdrawalSnapshot> WriteWithdrawalDossier(int id,int actor,WithdrawalCommand c)
 {
  HuitJournal.Shared.EditorialFeatureScope.RequireExtendedWorkflows();
  Validate(c);await ScreeningActor(id,actor,c.WorkRole);
  if(c.RequestId==Guid.Empty||!c.RequestReviewed||c.Note.Trim().Length<10||c.Action is not ("Save" or "Submit" or "Return" or "Approve" or "Reject"))throw new ArgumentException("Chọn thao tác, đối chiếu yêu cầu và nhập căn cứ 10–2000 ký tự.");
  if(c.WorkRole!=(c.Action is "Save" or "Submit"?"Editor":"EIC"))throw new UnauthorizedAccessException();
  if(c.Action!="Save"&&c.Evidence!=null)throw new ArgumentException("Chỉ thay bằng chứng khi lưu hồ sơ Biên tập viên.");
  string? hash=null;if(c.Evidence!=null){await WorkflowFileStorage.ValidateAsync(c.Evidence);if(Path.GetExtension(c.Evidence.FileName).ToLowerInvariant()!=".pdf")throw new ArgumentException("Chọn bằng chứng PDF.");await using var stream=c.Evidence.OpenReadStream();hash=Convert.ToHexString(await SHA256.HashDataAsync(stream));}
  string fingerprint=RevisionHash(new{id,actor,c.RequestId,c.ExpectedRevision,c.WorkRole,c.Action,c.WithdrawalRequestId,c.VersionId,c.RequestReviewed,c.ConsentStatus,c.ConsentNote,c.Recommendation,c.Note,c.AuthorMessage,EvidenceHash=hash});
  await using var tx=await db.Database.BeginTransactionAsync();await WorkflowTools.LockAsync(db,"Journal:IssueComposition");await WorkflowTools.LockAsync(db,"Journal:Article:"+id);
  var receipt=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==c.RequestId);
  if(receipt!=null){using var j=JsonDocument.Parse(receipt.Payload);if(receipt.Kind!="WithdrawalCommand"||receipt.ArticleId!=id||receipt.UserId!=actor||j.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return j.RootElement.GetProperty("Document").Deserialize<WithdrawalSnapshot>()!;}
  var before=await ReadWithdrawalDossier(id,actor,c.WorkRole);if(before.Revision!=c.ExpectedRevision||before.Basis?.RequestId!=c.WithdrawalRequestId)throw new DbUpdateConcurrencyException();
  bool allowed=c.Action switch{"Save"=>before.Access.CanSave,"Submit"=>before.Access.CanSubmit,"Return"=>before.Access.CanReturn,"Approve"=>before.Access.CanApprove,"Reject"=>before.Access.CanReject,_=>false};if(!allowed)throw new InvalidOperationException(before.Access.BlockReason??"Không được thực hiện ở bước hiện tại.");
  var user=(await db.NguoiDungs.FindAsync(actor))!;WorkflowFile? added=null;WithdrawalVersion next;
  try{
   if(c.Action=="Save"){
    if(c.ConsentStatus is not ("AllAgreed" or "Incomplete" or "Disputed")||c.ConsentNote.Trim().Length<20||c.Recommendation is not ("ApproveWithdrawal" or "RejectWithdrawal"))throw new ArgumentException("Ghi rõ đồng thuận/chưa đủ/tranh chấp, căn cứ 20–2000 ký tự và đề xuất xử lý.");
    var row=new WorkflowRecord{ArticleId=id,UserId=actor,Kind="WithdrawalDossier",State="Editing"};WithdrawalEvidence? evidence=before.Version?.Evidence;
    if(c.Evidence!=null){added=await WorkflowFileStorage.SaveAsync(env.ContentRootPath,row,actor,"WithdrawalEvidence",c.Evidence);if(await RereviewAssignmentBinding.Hash(env.ContentRootPath,added.Path)!=hash)throw new ArgumentException("File đã thay đổi khi tải.");evidence=new(added.Id,"evidence-"+added.Id.ToString("N"),added.Name,added.Size,hash!);db.WorkflowFiles.Add(added);}
    if(evidence==null||c.Evidence==null&&!await WithdrawalEvidenceValid(id,evidence))throw new ArgumentException("Cần PDF bằng chứng liên hệ/đồng thuận thật, không xác nhận chỉ bằng checkbox.");
    next=new(row.Id,before.History.Count+1,before.Basis!,c.ConsentStatus,c.ConsentNote.Trim(),c.Recommendation,c.Note.Trim(),evidence,actor,user.HoTen,DateTime.UtcNow,"Editing",null,null,null,null,null);
    row.Payload=JsonSerializer.Serialize(next);db.WorkflowRecords.Add(row);
   }else{
    if(before.Version==null||c.VersionId!=before.Version.Id)throw new DbUpdateConcurrencyException();next=before.Version;
    if(c.Action=="Submit"){
     if(next.Recommendation=="ApproveWithdrawal"&&next.ConsentStatus!="AllAgreed")throw new InvalidOperationException("Chưa đủ đồng thuận để trình đề xuất chấp thuận rút; có thể đề xuất chưa chấp thuận.");
     next=next with{State="PendingEic",SubmittedUtc=DateTime.UtcNow,SubmissionNote=c.Note.Trim()};
    }else if(c.Action=="Return")next=next with{State="Returned",DecisionActorId=actor,DecisionActorName=user.HoTen,DecisionUtc=DateTime.UtcNow,DecisionNote=c.Note.Trim()};
    else{
     if(c.AuthorMessage.Trim().Length<10)throw new ArgumentException("Nhập thông báo tác giả riêng 10–2000 ký tự.");
     bool approve=c.Action=="Approve";next=next with{State=approve?"Approved":"Rejected",DecisionActorId=actor,DecisionActorName=user.HoTen,DecisionUtc=DateTime.UtcNow,DecisionNote=c.Note.Trim(),AuthorMessage=c.AuthorMessage.Trim()};
     var request=(await db.WorkflowRecords.SingleAsync(r=>r.Id==c.WithdrawalRequestId));request.State=next.State;request.UpdatedUtc=DateTime.UtcNow;
     var article=(await db.BaiBaos.Include(a=>a.TacGia).SingleAsync(a=>a.MaBaiBao==id));
     if(approve){
      string old=article.TrangThai;article.TrangThai="Đã rút";article.NgayCapNhat=WorkflowTools.VietnamNow;
      var assignments=await db.PhanCongPhanBiens.Where(p=>p.MaBaiBao==id&&(p.TrangThai=="Chờ phản hồi"||p.TrangThai=="Đồng ý phản biện"||p.TrangThai=="Đang đánh giá"||p.TrangThai=="Trong hàng đợi")).ToListAsync();foreach(var p in assignments)p.TrangThai="Đã hủy";
      var tasks=await db.WorkflowRecords.Where(r=>r.ArticleId==id&&r.Kind=="Proof"&&r.State=="Pending").ToListAsync();foreach(var t in tasks){t.State="Cancelled";t.UpdatedUtc=DateTime.UtcNow;}
      db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="WithdrawalEffect",State="Applied",Payload=JsonSerializer.Serialize(new{RequestId=c.WithdrawalRequestId,DossierId=next.Id,Assignments=assignments.Select(p=>p.MaPhanCong),Proofs=tasks.Select(t=>t.Id)})});
      db.LichSuTrangThais.Add(new(){MaBaiBao=id,MaNguoiThucHien=actor,TrangThaiCu=old,TrangThaiMoi="Đã rút",NgayChuyen=article.NgayCapNhat,GhiChu="Tổng biên tập chấp thuận rút theo hồ sơ bằng chứng có phiên bản.",ThongBaoChoTacGia=c.AuthorMessage.Trim()});
     }
     MailOperationPolicy.Queue(db,WorkflowTools.Mail("KetQuaRutBai",article.TacGia.Email,"[HUIT Journal] Kết quả yêu cầu rút bài #"+id,c.AuthorMessage.Trim()),id,next.Id,"WithdrawalDossier",JsonSerializer.Serialize(next));
     NotifyAuthor(article,"KetQuaRutBai","Kết quả yêu cầu rút bài #"+id,c.AuthorMessage.Trim(),$"article-workflow.html?id={id}");
    }
    var record=await db.WorkflowRecords.SingleAsync(r=>r.Id==next.Id);record.State=next.State;record.Payload=JsonSerializer.Serialize(next);record.UpdatedUtc=DateTime.UtcNow;
   }
   if(c.Action=="Submit"){
    var eics=await db.NguoiDungs.AsNoTracking().Where(u=>u.TrangThai&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Tổng biên tập")).Select(u=>u.MaNguoiDung).ToListAsync();
    foreach(int eic in eics)if(await CanReadEditorialData(id,eic,true))db.ThongBaos.Add(new(){MaNguoiDung=eic,MaBaiBao=id,VaiTroScope="Chung",LoaiSuKien="WithdrawalDossier",TieuDe="Hồ sơ yêu cầu rút bài chờ Tổng biên tập",NoiDung="Biên tập viên đã trình bằng chứng và đề xuất xử lý yêu cầu rút.",LienKetDieuHuong="withdrawal-dossier:"+id,NgayTaoUtc=DateTime.UtcNow});
   }
   if(c.Action is "Return" or "Approve" or "Reject")db.ThongBaos.Add(new(){MaNguoiDung=next.EditorId,MaBaiBao=id,VaiTroScope="Chung",LoaiSuKien="WithdrawalDossier",TieuDe="Kết quả hồ sơ yêu cầu rút bài",NoiDung=c.Note.Trim(),LienKetDieuHuong="withdrawal-dossier:"+id,NgayTaoUtc=DateTime.UtcNow});
   db.WorkflowRecords.Add(new(){ArticleId=id,UserId=actor,Kind="WithdrawalAudit",State=c.Action,Payload=JsonSerializer.Serialize(new WithdrawalAudit(c.Action,actor,user.HoTen,DateTime.UtcNow,c.Note.Trim(),next))});
   await db.SaveChangesAsync();var after=await ReadWithdrawalDossier(id,actor,c.WorkRole);db.WorkflowRecords.Add(new(){Id=c.RequestId,ArticleId=id,UserId=actor,Kind="WithdrawalCommand",State="Succeeded",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=after})});await db.SaveChangesAsync();await tx.CommitAsync();return after;
  }catch{if(added!=null)WorkflowFileStorage.Delete(env.ContentRootPath,added);throw;}
 }
 public async Task<(string Path,string Name)> DownloadWithdrawalEvidence(int id,int actor,string role,string key)
 {
  var s=await ReadWithdrawalDossier(id,actor,role);var e=s.History.Select(v=>v.Evidence).FirstOrDefault(e=>e.Key==key);if(e==null||!s.Access.CanDownloadFile||!await WithdrawalEvidenceValid(id,e))throw new UnauthorizedAccessException();
  var file=await db.WorkflowFiles.AsNoTracking().SingleAsync(f=>f.Id==e.Id&&f.Kind=="WithdrawalEvidence"&&f.ArticleId==id);return(UploadStoragePaths.ResolveExistingFile(env.ContentRootPath,file.Path)??throw new KeyNotFoundException(),file.Name);
 }
}
