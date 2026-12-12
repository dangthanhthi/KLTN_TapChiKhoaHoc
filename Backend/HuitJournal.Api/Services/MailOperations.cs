using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;
public static class MailOperationPolicy
{
 public static string Hash(object value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value))));
 public static string Envelope(EmailOutbox m)=>Hash(new{m.MaOutbox,m.LoaiThu,m.NguoiNhan,m.TieuDe,m.NoiDungText,m.NoiDungHtml});
 public static void Queue(QLTapChiKhoaHocContext db,EmailOutbox mail,int articleId,Guid sourceId,string sourceKind,string sourcePayload)
 {db.EmailOutboxes.Add(mail);var b=new MailOperationBinding(mail.MaOutbox,articleId,sourceId,sourceKind,Hash(sourcePayload),Envelope(mail),DateTime.UtcNow,"Bound atomically by the originating workflow.");db.WorkflowRecords.Add(new(){Id=mail.MaOutbox,ArticleId=articleId,Kind="MailOperationBinding",State="Bound",Payload=JsonSerializer.Serialize(b)});}
 public static async Task<MailOperationBinding?> Binding(QLTapChiKhoaHocContext db,Guid id)
 {var r=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==id&&r.Kind=="MailOperationBinding");return r==null?null:JsonSerializer.Deserialize<MailOperationBinding>(r.Payload);}
 public static async Task DeliveryAudit(QLTapChiKhoaHocContext db,EmailOutbox m,string note)
 {var b=await Binding(db,m.MaOutbox);if(b!=null)db.WorkflowRecords.Add(new(){ArticleId=b.ArticleId,Kind="MailOperationAudit",State="Delivery",Payload=JsonSerializer.Serialize(new{OutboxId=m.MaOutbox,Audit=new MailOperationAudit("Delivery",0,DateTime.UtcNow,note,m.TrangThai,m.SoLanThuLai,b)})});}
 public static async Task<bool> SourceValid(QLTapChiKhoaHocContext db,EmailOutbox mail,MailOperationBinding b)
 {
  if(!HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && HuitJournal.Shared.EditorialFeatureScope.RetiredMailKinds.Contains(mail.LoaiThu))return false;
  if(b.OutboxId!=mail.MaOutbox||b.Fingerprint!=Envelope(mail))return false;var source=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==b.SourceId&&r.ArticleId==b.ArticleId&&r.Kind==b.SourceKind);if(source==null||Hash(source.Payload)!=b.SourceHash)return false;
  string? official=null;bool terminal=false;
  if(source.Kind=="WithdrawalDossier"){var v=JsonSerializer.Deserialize<WithdrawalVersion>(source.Payload)!;official=v.AuthorMessage;terminal=v.State is "Approved" or "Rejected";}
  else if(source.Kind=="ConcernResolutionVersion"){var v=JsonSerializer.Deserialize<ConcernResolutionVersion>(source.Payload)!;official=v.AuthorMessage;terminal=v.State is "Resolved" or "FollowUp";}
  else if(source.Kind=="PublicationAmendmentVersion"){var v=JsonSerializer.Deserialize<PublicationAmendmentVersion>(source.Payload)!;official=v.AuthorMessage;terminal=v.State=="Published";}
  else return false;
  string expectedKind=source.Kind switch{"WithdrawalDossier"=>"KetQuaRutBai","ConcernResolutionVersion"=>"ConcernResolution",_=>"PublicationAmendment"};if(mail.LoaiThu!=expectedKind||!terminal||official==null||official!=mail.NoiDungText||mail.NoiDungHtml!=$"<p style=\"white-space:pre-wrap\">{System.Net.WebUtility.HtmlEncode(official)}</p>")return false;
  var latest=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==b.ArticleId&&r.Kind==b.SourceKind).OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).Select(r=>r.Id).FirstOrDefaultAsync();if(latest!=source.Id)return false;
  var a=await db.BaiBaos.AsNoTracking().Include(a=>a.TacGia).Include(a=>a.DongTacGias).ThenInclude(d=>d.NguoiDung).SingleOrDefaultAsync(a=>a.MaBaiBao==b.ArticleId);return a!=null&&(a.TacGia.TrangThai&&a.TacGia.Email.Equals(mail.NguoiNhan,StringComparison.OrdinalIgnoreCase)||source.Kind=="PublicationAmendmentVersion"&&a.DongTacGias.Any(d=>d.NguoiDung!=null&&d.NguoiDung.TrangThai&&d.NguoiDung.Email.Equals(mail.NguoiNhan,StringComparison.OrdinalIgnoreCase)));
 }
}
public partial class JournalWorkflowService
{
 private async Task MailOperator(int actor){if(!await db.NguoiDungs.AnyAsync(u=>u.MaNguoiDung==actor&&u.TrangThai&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Tổng biên tập")))throw new UnauthorizedAccessException();}
 public async Task<IReadOnlyList<MailOperationRow>> MailOperationList(int actor)
 {
  await MailOperator(actor);
  var bound=(await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="MailOperationBinding").Select(r=>r.Id).ToListAsync()).ToHashSet();
  // The list needs envelope metadata only; keep large HTML/text bodies in the selected-message read.
  var rows=await db.EmailOutboxes.AsNoTracking().Where(m=>m.LoaiThu!="XacNhanDangKy"&&m.LoaiThu!="KhoiPhucMatKhau")
   .OrderByDescending(m=>m.TaoLucUtc).Take(200)
   .Select(m=>new MailOperationRow(m.MaOutbox,m.LoaiThu,m.NguoiNhan,m.TieuDe,m.TrangThai,m.SoLanThuLai,m.TaoLucUtc,m.GuiLucUtc,false)).ToListAsync();
  return rows.Select(row=>row with{Bound=bound.Contains(row.Id)}).ToArray();
 }
 private async Task<IReadOnlyList<MailOperationSource>> MailOperationSources(EmailOutbox m)
 {string? kind=m.LoaiThu switch{"KetQuaRutBai"=>"WithdrawalDossier","ConcernResolution"=>"ConcernResolutionVersion","PublicationAmendment"=>"PublicationAmendmentVersion",_=>null};if(kind==null)return [];var rows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind==kind&&r.ArticleId!=null).OrderByDescending(r=>r.CreatedUtc).Take(200).ToListAsync();var result=new List<MailOperationSource>();foreach(var r in rows){var b=new MailOperationBinding(m.MaOutbox,r.ArticleId!.Value,r.Id,r.Kind,MailOperationPolicy.Hash(r.Payload),MailOperationPolicy.Envelope(m),DateTime.UtcNow,"Candidate, not yet verified by operator.");if(await MailOperationPolicy.SourceValid(db,m,b)){var article=await db.BaiBaos.AsNoTracking().SingleAsync(a=>a.MaBaiBao==r.ArticleId);result.Add(new(article.MaBaiBao,$"JST-{article.MaBaiBao:D4}",article.TieuDe,r.Id,r.Kind,r.UpdatedUtc,m.NoiDungText??""));}}return result;}
 public async Task<MailOperationSnapshot> ReadMailOperation(Guid id,int actor)
 {await MailOperator(actor);var m=await db.EmailOutboxes.AsNoTracking().SingleOrDefaultAsync(m=>m.MaOutbox==id)??throw new KeyNotFoundException();if(m.LoaiThu is "XacNhanDangKy" or "KhoiPhucMatKhau")throw new UnauthorizedAccessException();var binding=await MailOperationPolicy.Binding(db,id);bool current=binding!=null&&await MailOperationPolicy.SourceValid(db,m,binding);var audit=(await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="MailOperationAudit").OrderByDescending(r=>r.CreatedUtc).Select(r=>r.Payload).ToListAsync()).Select(p=>JsonSerializer.Deserialize<MailOperationAuditEnvelope>(p)!).Where(a=>a.OutboxId==id).Select(a=>a.Audit).ToArray();bool uncertain=m.TrangThai=="DeliveryUncertain";bool supported=m.LoaiThu is "KetQuaRutBai" or "ConcernResolution" or "PublicationAmendment";bool failed=m.TrangThai=="Failed";string? reason=binding==null?"Thư cũ chưa có ràng buộc nguồn; không suy hồ sơ từ tiêu đề/địa chỉ. Chỉ đối soát theo ID nguồn chính thức phù hợp.":!current?"Nguồn/người nhận/nội dung đã đổi hoặc bị thay thế; không đưa gửi lại.":uncertain?"Chưa biết máy chủ thư đã nhận hay chưa; cần bằng chứng vận hành trước khi đối soát.":null;var candidates=binding==null?await MailOperationSources(m):[];var row=new MailOperationRow(m.MaOutbox,m.LoaiThu,m.NguoiNhan,m.TieuDe,m.TrangThai,m.SoLanThuLai,m.TaoLucUtc,m.GuiLucUtc,binding!=null);return new(id,MailOperationPolicy.Hash(new{m.MaOutbox,m.TrangThai,m.SoLanThuLai,m.GuiLucUtc,Envelope=MailOperationPolicy.Envelope(m),binding,current,Audit=audit.Length}),row,binding,current,binding!=null?m.NoiDungText:null,settings.Value.SimulateDeliveryInDev?"Simulation":"SMTP",audit,candidates,new(binding==null&&supported&&(m.TrangThai is "Failed" or "Pending" or "LegacyReview"),current&&failed,m.TrangThai is "Pending" or "Failed" or "DeliveryUncertain" or "LegacyReview" or "BlockedSource",current&&uncertain,current&&uncertain,reason));}
 private sealed record MailOperationAuditEnvelope(Guid OutboxId,MailOperationAudit Audit);
 public async Task<MailOperationSnapshot> WriteMailOperation(Guid id,int actor,MailOperationCommand c)
 {
  await MailOperator(actor);if(c.WorkRole!="EIC")throw new UnauthorizedAccessException();Validate(c);if(c.RequestId==Guid.Empty||!c.Acknowledged||c.Action is not ("Bind" or "Retry" or "Cancel" or "MarkSent" or "MarkNotSent"))throw new ArgumentException("Chọn thao tác và xác nhận bằng chứng vận hành.");await using var tx=await db.Database.BeginTransactionAsync();await WorkflowTools.LockAsync(db,"Journal:Mail:"+id);var before=await ReadMailOperation(id,actor);string fingerprint=MailOperationPolicy.Hash(new{id,actor,Command=c});var prior=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==c.RequestId);if(prior!=null){using var j=JsonDocument.Parse(prior.Payload);if(prior.Kind!="MailOperationCommand"||prior.UserId!=actor||j.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return j.RootElement.GetProperty("Document").Deserialize<MailOperationSnapshot>()!;}if(before.Revision!=c.ExpectedRevision)throw new DbUpdateConcurrencyException();bool allowed=c.Action switch{"Bind"=>before.Access.CanBind,"Retry"=>before.Access.CanRetry,"Cancel"=>before.Access.CanCancel,"MarkSent"=>before.Access.CanMarkSent,_=>before.Access.CanMarkNotSent};if(!allowed)throw new InvalidOperationException(before.Access.BlockReason??"Không được thực hiện ở trạng thái hiện tại.");var m=await db.EmailOutboxes.SingleAsync(m=>m.MaOutbox==id);MailOperationBinding? binding=before.Binding;
  if(c.Action=="Bind"){var source=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==c.SourceId&&r.ArticleId==c.ArticleId)??throw new ArgumentException("Chọn đúng nguồn có ID đã kiểm chứng.");binding=new(id,c.ArticleId,source.Id,source.Kind,MailOperationPolicy.Hash(source.Payload),MailOperationPolicy.Envelope(m),DateTime.UtcNow,c.Note.Trim());if(!await MailOperationPolicy.SourceValid(db,m,binding))throw new ArgumentException("Nguồn không khớp loại thư/nội dung chính thức/người nhận hoặc không còn hiện hành.");db.WorkflowRecords.Add(new(){Id=id,ArticleId=c.ArticleId,UserId=actor,Kind="MailOperationBinding",State="Bound",Payload=JsonSerializer.Serialize(binding)});if(m.TrangThai is "Pending" or "LegacyReview")m.TrangThai="Failed";}
  else if(c.Action=="Retry"){m.TrangThai="Pending";m.SoLanThuLai=0;m.GuiLucUtc=null;m.LoiKyThuat=null;}
  else if(c.Action=="Cancel")m.TrangThai="Cancelled";
  else if(c.Action=="MarkSent"){m.TrangThai="SentConfirmed";m.LoiKyThuat=null;}
  else {m.TrangThai="Failed";m.LoiKyThuat="Vận hành đã đối soát chưa được máy chủ thư chấp nhận; cần lệnh đưa gửi lại riêng.";}
  db.WorkflowRecords.Add(new(){UserId=actor,ArticleId=binding?.ArticleId,Kind="MailOperationAudit",State=c.Action,Payload=JsonSerializer.Serialize(new MailOperationAuditEnvelope(id,new(c.Action,actor,DateTime.UtcNow,c.Note.Trim(),m.TrangThai,m.SoLanThuLai,binding)))});await db.SaveChangesAsync();var after=await ReadMailOperation(id,actor);db.WorkflowRecords.Add(new(){Id=c.RequestId,UserId=actor,ArticleId=binding?.ArticleId,Kind="MailOperationCommand",State="Succeeded",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=after})});await db.SaveChangesAsync();await tx.CommitAsync();return after;
 }
}
