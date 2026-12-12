using System.Security.Cryptography;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string SampleRepairKind="LegacySampleSourceRepair";
    private bool SampleRepairAllowed(int articleId)=>(config.GetSection("Workflow:LegacySampleRepair:ArticleIds").Get<int[]>()??[]).Contains(articleId);
    private static string SampleTitle(string title)=>title.StartsWith("[MẪU KIỂM THỬ] ")?title:"[MẪU KIỂM THỬ] "+title;
    private object SampleScalar(object value)=>db.Entry(value).Properties.OrderBy(p=>p.Metadata.Name).ToDictionary(p=>p.Metadata.Name,p=>p.CurrentValue);

    private async Task<string> SampleBeforeSnapshot(int articleId)
    {
        var article=await db.BaiBaos.AsNoTracking().SingleAsync(a=>a.MaBaiBao==articleId);
        var files=await db.ThuMucBaiBaos.AsNoTracking().Where(f=>f.MaBaiBao==articleId).OrderBy(f=>f.MaThuMuc).ToListAsync();
        var assignments=await db.PhanCongPhanBiens.AsNoTracking().Include(p=>p.PhieuDanhGia).Where(p=>p.MaBaiBao==articleId).OrderBy(p=>p.MaPhanCong).ToListAsync();
        var history=await db.LichSuTrangThais.AsNoTracking().Where(h=>h.MaBaiBao==articleId).OrderBy(h=>h.MaLichSu).ToListAsync();
        var records=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==articleId).OrderBy(r=>r.Id).ToListAsync();
        var fileSnapshots=new List<object>();
        foreach(var file in files)fileSnapshots.Add(new {Metadata=SampleScalar(file),PhysicalHash=await LegacyReviewRecoveryBinding.FileHash(env.ContentRootPath,file)});
        return JsonSerializer.Serialize(new {Article=SampleScalar(article),Files=fileSnapshots,
            Assignments=assignments.Select(p=>new {Assignment=SampleScalar(p),Evaluation=p.PhieuDanhGia==null?null:SampleScalar(p.PhieuDanhGia)}),
            History=history.Select(SampleScalar),Records=records.Select(SampleScalar)});
    }

    public async Task<LegacySampleRepairDocument> ReadLegacySampleRepair(int articleId,int actor)
    {
        var article=await ScreeningActor(articleId,actor,"EIC");
        var assignments=await db.PhanCongPhanBiens.AsNoTracking().Where(p=>p.MaBaiBao==articleId).ToListAsync();
        var records=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==articleId).ToListAsync();
        var prior=records.SingleOrDefault(r=>r.Kind==SampleRepairKind);
        string mode=assignments.Count>0&&assignments.All(p=>p.SoVong==1)&&article.TrangThai is "Đang phản biện" or "Chờ quyết định" or "Chờ chỉnh sửa"?"Review"
            :assignments.Count==0&&article.TrangThai is "Chờ chỉnh sửa" or "Đang chế bản"?"RestartScreening":"Unavailable";
        string? block=!SampleRepairAllowed(articleId)?"Hồ sơ không thuộc danh sách dữ liệu mẫu được phép sửa."
            :prior!=null?"Nguồn mẫu đã được dựng lại; tiếp tục theo quy trình hiện tại."
            :mode=="Unavailable"||article.MaSoTapChi.HasValue?"Không sửa hồ sơ đã chuyển bước, có vòng mới hoặc đã xếp số."
            :SampleTitle(article.TieuDe).Length>500?"Tiêu đề quá dài để ghi nhãn dữ liệu mẫu."
            :records.Any(r=>r.Kind is "ScreeningDossier" or "ReviewPreparation" or "InitialReviewProposal" or "RevisionProposal" or "AuthorRevision" or "ProofProduction" or "AcademicAcceptanceSource" or "LegacyReviewSourceConfirmation"
                ||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="Withdrawal"&&r.State=="Pending"))||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="ConcernHold"&&r.State=="Active")))?"Hồ sơ đã có liên kết quy trình hoặc đang tạm dừng; không ghi đè.":null;
        int? source=null,anonymous=null;
        if(prior!=null)
        {using var payload=JsonDocument.Parse(prior.Payload);source=payload.RootElement.GetProperty("SourceFileId").GetInt32();anonymous=payload.RootElement.GetProperty("AnonymousFileId").GetInt32();}
        string snapshot=await SampleBeforeSnapshot(articleId);
        string revision=LegacyReviewRecoveryBinding.Hash(new {Snapshot=snapshot,Allowed=SampleRepairAllowed(articleId),mode});
        return new(articleId,article.TieuDe,SampleTitle(article.TieuDe),article.TrangThai,mode,revision,block==null,block,prior?.Id,source,anonymous);
    }

    private static async Task<byte[]> FrozenSamplePdf(IFormFile file)
    {
        if(file==null||Path.GetExtension(file.FileName).ToLowerInvariant()!=".pdf")throw new ArgumentException("Nguồn mẫu và bản ẩn danh phải là PDF.");
        await WorkflowFileStorage.ValidateAsync(file);
        await using var input=file.OpenReadStream();using var memory=new MemoryStream();var buffer=new byte[81920];int count;
        while((count=await input.ReadAsync(buffer))>0)
        {if(memory.Length+count>30L*1024*1024)throw new ArgumentException("File quá lớn.");await memory.WriteAsync(buffer.AsMemory(0,count));}
        var bytes=memory.ToArray();
        if(bytes.LongLength!=file.Length||bytes.Length<5||!bytes.AsSpan(0,5).SequenceEqual("%PDF-"u8))throw new ArgumentException("Nội dung PDF không hợp lệ.");
        return bytes;
    }

    public async Task<LegacySampleRepairDocument> RepairLegacySample(int articleId,int actor,LegacySampleRepairCommand command)
    {
        Validate(command);
        if(command.RequestId==Guid.Empty||!command.SampleDataConfirmed||!command.AnonymousCopyChecked||!command.ClearImportedDoi||command.Reason.Trim().Length<20)
            throw new ArgumentException("Cần xác nhận đây là dữ liệu mẫu, đã rà bản ẩn danh và bỏ DOI nhập mẫu.");
        byte[] source=await FrozenSamplePdf(command.Source),anonymous=await FrozenSamplePdf(command.Anonymous);
        string sourceHash=Convert.ToHexString(SHA256.HashData(source)),anonymousHash=Convert.ToHexString(SHA256.HashData(anonymous));
        if(sourceHash==anonymousHash)throw new ArgumentException("Cần bản nguồn và bản ẩn danh riêng.");
        string fingerprint=LegacyReviewRecoveryBinding.Hash(new {articleId,actor,command.ExpectedRevision,command.Mode,command.SampleDataConfirmed,command.AnonymousCopyChecked,command.ClearImportedDoi,command.Reason,sourceHash,anonymousHash});
        await using var tx=await db.Database.BeginTransactionAsync();await WorkflowTools.LockAsync(db,"Journal:Article:"+articleId);
        var article=await ScreeningActor(articleId,actor,"EIC");
        var receipt=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==command.RequestId);
        if(receipt!=null)
        {
            using var old=JsonDocument.Parse(receipt.Payload);
            if(receipt.Kind!="LegacySampleRepairCommand"||receipt.ArticleId!=articleId||receipt.UserId!=actor||old.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return old.RootElement.GetProperty("Document").Deserialize<LegacySampleRepairDocument>()!;
        }
        var before=await ReadLegacySampleRepair(articleId,actor);
        if(before.Revision!=command.ExpectedRevision)throw new DbUpdateConcurrencyException();
        if(!before.CanRepair||command.Mode!=before.Mode)throw new InvalidOperationException(before.BlockReason??"Hướng sửa hồ sơ mẫu không khớp.");
        string snapshot=await SampleBeforeSnapshot(articleId);
        var previousFiles=await db.ThuMucBaiBaos.Where(f=>f.MaBaiBao==articleId).ToListAsync();
        var removedMissingIds=new List<int>();var archivedIds=new List<int>();
        var cancelledInvalidIds=new List<int>();var renewedDeadlineIds=new List<int>();
        var physicals=new List<string>();
        try
        {
            async Task<ThuMucBaiBao> Store(byte[] bytes,bool isAnonymous)
            {
                string relative="Submissions/SampleRepair_"+Guid.NewGuid().ToString("N")+".pdf";
                string physical=Path.Combine(UploadStoragePaths.GetRoot(env.ContentRootPath),relative.Replace('/',Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(physical)!);physicals.Add(physical);
                await using(var output=new FileStream(physical,FileMode.CreateNew))await output.WriteAsync(bytes);
                var file=new ThuMucBaiBao{MaBaiBao=articleId,TenThuMuc=$"JST{articleId:D4}_MAU_"+(isAnonymous?"AnDanh":"Nguon")+".pdf",
                    DuongDan="/Uploads/"+relative,LoaiThuMuc=isAnonymous?"File ẩn danh":"Bản thảo gốc",KichThuoc=bytes.Length,SoVong=1,NgayTaiLen=WorkflowTools.VietnamNow};
                db.ThuMucBaiBaos.Add(file);return file;
            }
            var sourceFile=await Store(source,false);var anonymousFile=await Store(anonymous,true);
            foreach(var oldFile in previousFiles)
            {
                if(UploadStoragePaths.ResolveExistingFile(env.ContentRootPath,oldFile.DuongDan)==null)
                {removedMissingIds.Add(oldFile.MaThuMuc);db.ThuMucBaiBaos.Remove(oldFile);}
                else
                {
                    archivedIds.Add(oldFile.MaThuMuc);oldFile.LoaiThuMuc="Phụ lục";
                    oldFile.TenThuMuc="TepMauNhapCu_"+oldFile.MaThuMuc+Path.GetExtension(oldFile.TenThuMuc);
                }
            }
            string oldStatus=article.TrangThai;article.TieuDe=before.TestTitle;article.MaDOI=null;
            if(before.Mode=="Review")
            {
                if(article.TrangThai=="Chờ chỉnh sửa")article.TrangThai="Đang phản biện";
                var eligible=(await ReviewCandidates(article,actor)).Where(c=>c.CanSelect).Select(c=>c.ReviewerId).ToHashSet();
                var assignments=await db.PhanCongPhanBiens.Include(p=>p.PhieuDanhGia).Where(p=>p.MaBaiBao==articleId).ToListAsync();
                foreach(var assignment in assignments.Where(p=>p.PhieuDanhGia==null&&p.TrangThai is "Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá" or "Trong hàng đợi"))
                {
                    if(!eligible.Contains(assignment.MaNguoiDung))
                    {cancelledInvalidIds.Add(assignment.MaPhanCong);assignment.TrangThai="Đã hủy";}
                    else
                    {
                        renewedDeadlineIds.Add(assignment.MaPhanCong);
                        assignment.NgayPhanCong=WorkflowTools.VietnamNow;
                        assignment.HanPhanHoi=WorkflowTools.VietnamNow.Date.AddDays(7);assignment.HanHoanThanh=WorkflowTools.VietnamNow.Date.AddDays(21);
                    }
                }
            }
            if(before.Mode=="RestartScreening")article.TrangThai="Chờ sơ duyệt";
            if(article.NgayGui>WorkflowTools.VietnamNow)article.NgayGui=WorkflowTools.VietnamNow;
            article.NgayCapNhat=WorkflowTools.VietnamNow;await db.SaveChangesAsync();
            db.WorkflowRecords.Add(new(){ArticleId=articleId,UserId=actor,Kind=SampleRepairKind,State="Restored",
                Payload=JsonSerializer.Serialize(new {BeforeSnapshot=snapshot,Mode=before.Mode,SourceFileId=sourceFile.MaThuMuc,AnonymousFileId=anonymousFile.MaThuMuc,
                    SourceHash=sourceHash,AnonymousHash=anonymousHash,Actor=actor,RepairedAtUtc=DateTime.UtcNow,Reason=command.Reason.Trim(),SyntheticContent=true,HistoricalReviewsUnchanged=true,
                    RemovedMissingFileIds=removedMissingIds,ArchivedFileIds=archivedIds,CancelledIneligibleSampleAssignments=cancelledInvalidIds,RenewedSampleDeadlines=renewedDeadlineIds})});
            AddScreeningHistory(article,actor,oldStatus,ReviewTextPreview("Dựng lại NGUỒN MẪU, không phải bản thảo học thuật gốc; giữ file và phiếu cũ. "+(before.Mode=="RestartScreening"?"Mẫu thiếu căn cứ được đưa về sơ duyệt để chạy lại đúng bước. ":oldStatus=="Chờ chỉnh sửa"?"Mẫu đã có phiếu nhưng thiếu quyết định được đưa về tổng hợp phản biện để trình quyết định mới. ":"")+command.Reason.Trim(),500),null);
            await db.SaveChangesAsync();var after=await ReadLegacySampleRepair(articleId,actor);
            db.WorkflowRecords.Add(new(){Id=command.RequestId,ArticleId=articleId,UserId=actor,Kind="LegacySampleRepairCommand",State="Applied",Payload=JsonSerializer.Serialize(new {Fingerprint=fingerprint,Document=after})});
            await db.SaveChangesAsync();await tx.CommitAsync();return after;
        }
        catch{foreach(string physical in physicals)if(File.Exists(physical))File.Delete(physical);throw;}
    }
}
