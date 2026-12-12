using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

// A present-day source confirmation, never a fabricated historical screening approval.
internal static class LegacyReviewRecoveryBinding
{
    internal const string Kind="LegacyReviewSourceConfirmation";
    internal const string PreparationState="RecoveredInvitations";
    internal static string Hash(object value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value))));
    internal static LegacyReviewIdentity Identity(PhanCongPhanBien p)=>new(p.MaPhanCong,p.MaNguoiDung,p.SoVong,p.TrangThai,
        p.PhieuDanhGia?.MaPhieu,p.PhieuDanhGia==null?null:Hash(new {p.PhieuDanhGia.MaPhieu,p.PhieuDanhGia.KienNghi,
            p.PhieuDanhGia.NhanXetChoTacGia,p.PhieuDanhGia.NhanXetBaoMat,p.PhieuDanhGia.NgayDanhGia,
            p.PhieuDanhGia.DiemTinhMoi,p.PhieuDanhGia.DiemPhuongPhap,p.PhieuDanhGia.DiemKetQua,
            p.PhieuDanhGia.DiemTrinhBay,p.PhieuDanhGia.DiemTongKet}));

    internal static async Task<string?> FileHash(string root,ThuMucBaiBao file)
    {
        var path=UploadStoragePaths.ResolveExistingFile(root,file.DuongDan);
        if(path==null||file.KichThuoc<=0||file.KichThuoc>30L*1024*1024||new FileInfo(path).Length!=file.KichThuoc)return null;
        await using var stream=File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream));
    }

    internal static async Task<(WorkflowRecord Record,LegacyReviewConfirmation Confirmation)?> Current(QLTapChiKhoaHocContext db,string root,int articleId)
    {
        var row=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.ArticleId==articleId&&r.Kind==Kind);
        if(row?.State!="Confirmed")return null;
        var value=JsonSerializer.Deserialize<LegacyReviewConfirmation>(row.Payload);
        if(value==null||value.Id!=row.Id||value.ArticleId!=articleId||value.ConfirmedBy!=row.UserId)return null;
        var prep=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.ArticleId==articleId&&r.Kind=="ReviewPreparation");
        var state=WorkflowTools.Read<ReviewPreparationState>(prep);
        if(prep?.State!=PreparationState||state==null||state.SourceFileId!=value.SourceFileId||state.AnonymousFileId!=value.AnonymousFileId
            ||state.ApprovalRevision!=row.Id.ToString("N")||!state.AuthorsRemoved||!state.MetadataRemoved||!state.ManuscriptChecked)return null;
        var files=await db.ThuMucBaiBaos.AsNoTracking().Where(f=>f.MaBaiBao==articleId).ToListAsync();
        var source=files.SingleOrDefault(f=>f.MaThuMuc==value.SourceFileId&&f.SoVong==1&&f.LoaiThuMuc=="Bản thảo gốc");
        var anon=files.SingleOrDefault(f=>f.MaThuMuc==value.AnonymousFileId&&f.SoVong==1&&(f.LoaiThuMuc=="File ẩn danh"||f.LoaiThuMuc=="Bản thảo ẩn danh"));
        if(source==null||anon==null||source.MaThuMuc==anon.MaThuMuc||files.Any(f=>f.SoVong>1)
            ||files.Where(f=>f.LoaiThuMuc is "Bản thảo gốc" or "Bản chỉnh sửa").OrderByDescending(f=>f.NgayTaiLen).ThenByDescending(f=>f.MaThuMuc).FirstOrDefault()?.MaThuMuc!=source.MaThuMuc
            ||await FileHash(root,source)!=value.SourceHash||await FileHash(root,anon)!=value.AnonymousHash)return null;
        if(await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==articleId&&(r.Kind=="AuthorRevision"||r.Kind=="ScreeningDossier")))return null;
        var assignments=await db.PhanCongPhanBiens.AsNoTracking().Include(p=>p.PhieuDanhGia).Where(p=>p.MaBaiBao==articleId).ToListAsync();
        if(assignments.Any(p=>p.SoVong!=1))return null;
        foreach(var old in value.ExistingAssignments)
        {
            var current=assignments.SingleOrDefault(p=>p.MaPhanCong==old.AssignmentId);
            if(current==null||current.MaNguoiDung!=old.ReviewerId||current.SoVong!=old.Round)return null;
            var identity=Identity(current);
            if(old.EvaluationId.HasValue&&(identity.EvaluationId!=old.EvaluationId||identity.EvaluationHash!=old.EvaluationHash))return null;
            if(old.Status is "Từ chối phản biện" or "Đã hủy" or "Đã đánh giá" && current.TrangThai!=old.Status)return null;
        }
        return (row,value);
    }
}

public partial class JournalWorkflowService
{
    private bool AnonymousTestRecoveryAllowed(int articleId)=>(config.GetSection("Workflow:LegacyReviewRecovery:AnonymousTestSourceArticleIds").Get<int[]>()??[]).Contains(articleId);

    public async Task<LegacyRecoveryDocument> ReadLegacyReviewRecovery(int articleId,int actor)
    {
        var article=await ScreeningActor(articleId,actor,"EIC");
        var files=await db.ThuMucBaiBaos.AsNoTracking().Where(f=>f.MaBaiBao==articleId).OrderBy(f=>f.MaThuMuc).ToListAsync();
        var rows=new List<LegacyRecoveryFile>();
        foreach(var f in files)rows.Add(new(f.MaThuMuc,f.TenThuMuc,f.LoaiThuMuc,f.KichThuoc,await LegacyReviewRecoveryBinding.FileHash(env.ContentRootPath,f)));
        var assignments=await db.PhanCongPhanBiens.AsNoTracking().Include(p=>p.PhieuDanhGia).Where(p=>p.MaBaiBao==articleId).OrderBy(p=>p.MaPhanCong).ToListAsync();
        var records=await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==articleId).ToListAsync();
        var confirmation=records.SingleOrDefault(r=>r.Kind==LegacyReviewRecoveryBinding.Kind);
        bool fallback=AnonymousTestRecoveryAllowed(articleId);
        string? block=article.TrangThai is not ("Đang phản biện" or "Chờ quyết định")?"Chỉ phục hồi hồ sơ phản biện vòng đầu đang xử lý."
            :confirmation!=null?"Hồ sơ đã có xác nhận phục hồi; kiểm tra nguồn đã xác nhận, không ghi đè."
            :records.Any(r=>r.Kind is "ScreeningDossier" or "ReviewPreparation" or "InitialReviewProposal" or "AuthorRevision")?"Hồ sơ đã có liên kết quy trình; không phục hồi đè lên quy trình hiện tại."
            :records.Any(r=>((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="Withdrawal"&&r.State=="Pending"))||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="ConcernHold"&&r.State=="Active")))?"Bài đang tạm dừng do yêu cầu rút/vụ việc."
            :assignments.Count==0||assignments.Any(p=>p.SoVong!=1)||files.Any(f=>f.SoVong>1)?"Chỉ phục hồi các phân công vòng đầu hiện có, chưa có bản sửa/vòng mới."
            :!rows.Any(f=>f.Hash!=null&&(f.Kind is "File ẩn danh" or "Bản thảo ẩn danh"))?"Chưa có file ẩn danh tải được; cần phục hồi đúng nội dung file."
            :!fallback&&!rows.Any(f=>f.Hash!=null&&f.Kind=="Bản thảo gốc")?"Thiếu bản gốc. Chỉ hồ sơ thử được chỉ định trên máy chủ mới được dùng lại file ẩn danh làm nguồn thử.":null;
        string revision=LegacyReviewRecoveryBinding.Hash(new {articleId,article.TieuDe,article.TrangThai,article.MaNguoiDung,article.MaChuyenNganh,
            Files=rows,Assignments=assignments.Select(LegacyReviewRecoveryBinding.Identity),Records=records.OrderBy(r=>r.Id).Select(r=>new {r.Id,r.Kind,r.State,Version=Convert.ToBase64String(r.RowVersion)}),fallback});
        return new(articleId,$"JST-{articleId:D4}",article.TrangThai,revision,block==null,fallback,block,rows,confirmation?.Id);
    }

    public async Task<LegacyRecoveryDocument> ConfirmLegacyReviewRecovery(int articleId,int actor,LegacyReviewRecoveryCommand command)
    {
        Validate(command);
        if(command.RequestId==Guid.Empty||!command.SourceVerified||!command.AnonymityVerified||command.Reason.Trim().Length<20)
            throw new ArgumentException("Cần xác nhận nguồn, file ẩn danh và ghi rõ căn cứ phục hồi hiện tại.");
        string fingerprint=LegacyReviewRecoveryBinding.Hash(new {articleId,actor,command});
        await using var tx=await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db,"Journal:Article:"+articleId);
        var article=await ScreeningActor(articleId,actor,"EIC");
        var old=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==command.RequestId);
        if(old!=null)
        {
            using var previous=JsonDocument.Parse(old.Payload);
            if(old.Kind!="LegacyReviewRecoveryCommand"||old.ArticleId!=articleId||old.UserId!=actor||previous.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return previous.RootElement.GetProperty("Document").Deserialize<LegacyRecoveryDocument>()!;
        }
        var before=await ReadLegacyReviewRecovery(articleId,actor);
        if(before.Revision!=command.ExpectedRevision)throw new DbUpdateConcurrencyException();
        if(!before.CanConfirm)throw new InvalidOperationException(before.BlockReason);
        var files=await db.ThuMucBaiBaos.Where(f=>f.MaBaiBao==articleId).ToListAsync();
        var anon=files.SingleOrDefault(f=>f.MaThuMuc==command.AnonymousFileId&&f.SoVong==1&&(f.LoaiThuMuc=="File ẩn danh"||f.LoaiThuMuc=="Bản thảo ẩn danh"))??throw new ArgumentException("Chọn đúng file ẩn danh của bài và vòng đầu.");
        var source=files.SingleOrDefault(f=>f.MaThuMuc==command.SourceFileId&&f.SoVong==1)??throw new ArgumentException("File nguồn không thuộc bài/vòng đầu.");
        string anonHash=await LegacyReviewRecoveryBinding.FileHash(env.ContentRootPath,anon)??throw new ArgumentException("Không đọc được file ẩn danh.");
        string sourceHash=await LegacyReviewRecoveryBinding.FileHash(env.ContentRootPath,source)??throw new ArgumentException("Không đọc được nguồn.");
        if(command.UseAnonymousAsTestSource)
        {
            if(!before.AnonymousTestSourceAllowed||source.MaThuMuc!=anon.MaThuMuc||files.Any(f=>f.LoaiThuMuc is "Bản thảo gốc" or "Bản chỉnh sửa"))
                throw new ArgumentException("Không được thay bản gốc bằng file khác; nguồn thử phải chính là file ẩn danh được chỉ định.");
            source=new ThuMucBaiBao {MaBaiBao=articleId,TenThuMuc="NguonThu_PhucHoiTuAnDanh_"+anon.MaThuMuc+Path.GetExtension(anon.TenThuMuc),
                DuongDan=anon.DuongDan,LoaiThuMuc="Bản thảo gốc",KichThuoc=anon.KichThuoc,SoVong=1,NgayTaiLen=WorkflowTools.VietnamNow};
            db.ThuMucBaiBaos.Add(source);await db.SaveChangesAsync();
        }
        else if(source.LoaiThuMuc!="Bản thảo gốc"||source.MaThuMuc==anon.MaThuMuc)throw new ArgumentException("Chọn bản gốc riêng; dùng lại bản ẩn danh cần chỉ định hồ sơ thử trên máy chủ.");
        var identities=(await db.PhanCongPhanBiens.AsNoTracking().Include(p=>p.PhieuDanhGia).Where(p=>p.MaBaiBao==articleId).OrderBy(p=>p.MaPhanCong).ToListAsync()).Select(LegacyReviewRecoveryBinding.Identity).ToArray();
        var id=Guid.NewGuid();var now=DateTime.UtcNow;
        var confirmation=new LegacyReviewConfirmation(id,articleId,source.MaThuMuc,anon.MaThuMuc,sourceHash,anonHash,command.UseAnonymousAsTestSource,actor,now,command.Reason.Trim(),identities);
        db.WorkflowRecords.Add(new(){Id=id,ArticleId=articleId,UserId=actor,Kind=LegacyReviewRecoveryBinding.Kind,State="Confirmed",Payload=JsonSerializer.Serialize(confirmation)});
        db.WorkflowRecords.Add(new(){ArticleId=articleId,UserId=actor,Kind="ReviewPreparation",State=LegacyReviewRecoveryBinding.PreparationState,
            Payload=JsonSerializer.Serialize(new ReviewPreparationState {SourceFileId=source.MaThuMuc,AnonymousFileId=anon.MaThuMuc,ApprovalRevision=id.ToString("N"),AuthorsRemoved=true,MetadataRemoved=true,ManuscriptChecked=true})});
        var status=article.TrangThai;
        if(identities.Count(i=>i.EvaluationId.HasValue&&i.Status=="Đã đánh giá")<2)article.TrangThai="Đang phản biện";
        AddScreeningHistory(article,actor,status,ReviewTextPreview("Xác nhận phục hồi nguồn hồ sơ cũ tại thời điểm hiện tại; giữ nguyên phiếu/phân công cũ. "+(command.UseAnonymousAsTestSource?"Nguồn thử lấy từ chính file ẩn danh. ":"")+command.Reason.Trim(),500),null);
        article.NgayCapNhat=WorkflowTools.VietnamNow;await db.SaveChangesAsync();
        var after=await ReadLegacyReviewRecovery(articleId,actor);
        db.WorkflowRecords.Add(new(){Id=command.RequestId,ArticleId=articleId,UserId=actor,Kind="LegacyReviewRecoveryCommand",State="Applied",Payload=JsonSerializer.Serialize(new {Fingerprint=fingerprint,Document=after})});
        await db.SaveChangesAsync();await tx.CommitAsync();return after;
    }
}
