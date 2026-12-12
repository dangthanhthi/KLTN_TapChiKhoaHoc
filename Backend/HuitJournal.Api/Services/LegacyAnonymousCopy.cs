using System.Security.Cryptography;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    // Correct a mislabelled imported test file before a new reviewer starts work.
    // The source bytes, frozen legacy report and recovery identity remain intact.
    public async Task<LegacyRecoveryDocument> CorrectLegacyAnonymousCopy(int articleId,int actor,LegacyAnonymousCopyCommand command)
    {
        Validate(command);
        if(command.RequestId==Guid.Empty||!command.IdentityRemoved||!command.MetadataRemoved||!command.ContentMatched
            ||command.Reason.Trim().Length<20||command.File==null||Path.GetExtension(command.File.FileName).ToLowerInvariant()!=".pdf")
            throw new ArgumentException("Cần bản PDF riêng và xác nhận đã bỏ thông tin tác giả, thuộc tính file, đối chiếu nội dung nguồn thử.");
        await WorkflowFileStorage.ValidateAsync(command.File);
        // Freeze upload bytes once so validation, fingerprint and storage cannot diverge.
        byte[] bytes;
        await using(var input=command.File.OpenReadStream())
        {
            using var frozen=new MemoryStream();var buffer=new byte[81920];int count;
            while((count=await input.ReadAsync(buffer))>0)
            {if(frozen.Length+count>30L*1024*1024)throw new ArgumentException("File quá lớn.");await frozen.WriteAsync(buffer.AsMemory(0,count));}
            bytes=frozen.ToArray();
        }
        if(bytes.LongLength!=command.File.Length||bytes.Length<5||!bytes.AsSpan(0,5).SequenceEqual("%PDF-"u8))throw new ArgumentException("File PDF không hợp lệ.");
        string hash=Convert.ToHexString(SHA256.HashData(bytes));
        string fingerprint=LegacyReviewRecoveryBinding.Hash(new {articleId,actor,command.ExpectedRevision,command.IdentityRemoved,command.MetadataRemoved,command.ContentMatched,command.Reason,hash});
        await using var tx=await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db,"Journal:Article:"+articleId);
        var article=await ScreeningActor(articleId,actor,"EIC");
        var receipt=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==command.RequestId);
        if(receipt!=null)
        {
            using var prior=JsonDocument.Parse(receipt.Payload);
            if(receipt.Kind!="LegacyAnonymousCopyCommand"||receipt.ArticleId!=articleId||receipt.UserId!=actor||prior.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return prior.RootElement.GetProperty("Document").Deserialize<LegacyRecoveryDocument>()!;
        }
        var before=await ReadLegacyReviewRecovery(articleId,actor);
        if(before.Revision!=command.ExpectedRevision)throw new DbUpdateConcurrencyException();
        var bound=await LegacyReviewRecoveryBinding.Current(db,env.ContentRootPath,articleId);
        if(!AnonymousTestRecoveryAllowed(articleId)||bound==null||!bound.Value.Confirmation.AnonymousTestSource||article.TrangThai!="Đang phản biện")
            throw new InvalidOperationException("Chỉ sửa bản ẩn danh của hồ sơ thử đã được chỉ định và đang phản biện.");
        var confirmation=bound.Value.Confirmation;
        if(await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==articleId&&(r.Kind=="InitialReviewProposal"||r.Kind=="LegacyAnonymityCorrection"
            ||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="Withdrawal"&&r.State=="Pending"))||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="ConcernHold"&&r.State=="Active")))))
            throw new InvalidOperationException("Hồ sơ đã chuyển bước, tạm dừng hoặc đã sửa bản ẩn danh.");
        int[] frozenIds=confirmation.ExistingAssignments.Select(a=>a.AssignmentId).ToArray();
        if(await db.PhanCongPhanBiens.AnyAsync(p=>p.MaBaiBao==articleId&&!frozenIds.Contains(p.MaPhanCong)
            &&(p.PhieuDanhGia!=null||p.TrangThai=="Đồng ý phản biện"||p.TrangThai=="Đang đánh giá"||p.TrangThai=="Đã đánh giá")))
            throw new InvalidOperationException("Người phản biện mới đã bắt đầu xử lý; không thay bản ẩn danh giữa lượt đánh giá.");
        if(hash==confirmation.AnonymousHash||hash==confirmation.SourceHash)throw new ArgumentException("Bản ẩn danh phải là bản đã xử lý riêng, không dùng lại nguyên file nhập cũ.");
        var old=await db.ThuMucBaiBaos.SingleAsync(f=>f.MaThuMuc==confirmation.AnonymousFileId&&f.MaBaiBao==articleId);
        string oldKind=old.LoaiThuMuc,oldName=old.TenThuMuc;
        string relative="Submissions/LegacyTestAnonymous_"+Guid.NewGuid().ToString("N")+".pdf";
        string physical=Path.Combine(UploadStoragePaths.GetRoot(env.ContentRootPath),relative.Replace('/',Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(physical)!);
        try
        {
            await using(var target=new FileStream(physical,FileMode.CreateNew))await target.WriteAsync(bytes);
            var file=new ThuMucBaiBao{MaBaiBao=articleId,TenThuMuc="JST"+articleId.ToString("D4")+"_BanAnDanh_ChiDungThu.pdf",
                DuongDan="/Uploads/"+relative,LoaiThuMuc="File ẩn danh",KichThuoc=bytes.Length,SoVong=1,NgayTaiLen=WorkflowTools.VietnamNow};
            db.ThuMucBaiBaos.Add(file);await db.SaveChangesAsync();
            // Use the existing attachment category; deployed databases restrict file kinds.
            old.LoaiThuMuc="Phụ lục";
            old.TenThuMuc="TepNhapCu_ChuaAnDanh_"+old.MaThuMuc+Path.GetExtension(old.TenThuMuc);
            var record=await db.WorkflowRecords.SingleAsync(r=>r.Id==confirmation.Id);
            record.Payload=JsonSerializer.Serialize(confirmation with {AnonymousFileId=file.MaThuMuc,AnonymousHash=hash});record.UpdatedUtc=DateTime.UtcNow;
            var prep=await db.WorkflowRecords.SingleAsync(r=>r.ArticleId==articleId&&r.Kind=="ReviewPreparation");
            var state=WorkflowTools.Read<ReviewPreparationState>(prep)!;state.AnonymousFileId=file.MaThuMuc;
            state.AuthorsRemoved=true;state.MetadataRemoved=true;state.ManuscriptChecked=true;
            prep.Payload=JsonSerializer.Serialize(state);prep.UpdatedUtc=DateTime.UtcNow;
            db.WorkflowRecords.Add(new(){ArticleId=articleId,UserId=actor,Kind="LegacyAnonymityCorrection",State="Applied",
                Payload=JsonSerializer.Serialize(new {RecoveryId=confirmation.Id,OldFileId=old.MaThuMuc,OldKind=oldKind,OldName=oldName,OldHash=confirmation.AnonymousHash,
                    NewFileId=file.MaThuMuc,NewHash=hash,Actor=actor,CorrectedAtUtc=DateTime.UtcNow,Reason=command.Reason.Trim(),TestOnly=true})});
            AddScreeningHistory(article,actor,article.TrangThai,ReviewTextPreview("Sửa nhãn file nhập cũ và lưu bản ẩn danh RIÊNG cho hồ sơ THỬ; giữ nguồn, phiếu cũ. "+command.Reason.Trim(),500),null);
            article.NgayCapNhat=WorkflowTools.VietnamNow;await db.SaveChangesAsync();
            if(await LegacyReviewRecoveryBinding.Current(db,env.ContentRootPath,articleId)==null)throw new InvalidOperationException("Chưa nối được bản ẩn danh mới với nguồn thử.");
            var document=await ReadLegacyReviewRecovery(articleId,actor);
            db.WorkflowRecords.Add(new(){Id=command.RequestId,ArticleId=articleId,UserId=actor,Kind="LegacyAnonymousCopyCommand",State="Applied",Payload=JsonSerializer.Serialize(new {Fingerprint=fingerprint,Document=document})});
            await db.SaveChangesAsync();await tx.CommitAsync();return document;
        }
        catch {if(System.IO.File.Exists(physical))System.IO.File.Delete(physical);throw;}
    }
}
