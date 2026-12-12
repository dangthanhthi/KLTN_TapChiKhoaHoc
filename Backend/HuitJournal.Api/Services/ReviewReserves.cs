using System.Text.Json;
using HuitJournal.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    // Replenishing an exhausted initial-review roster is distinct from a third review for disagreement.
    public async Task<ReviewMonitoringDocument> AddReviewReserves(int articleId,int actor,ReviewReservesCommand command)
    {
        Validate(command);
        if (!command.MandatoryAssignment)
            throw new ArgumentException("Chỉ định bổ sung hiện là phân công trực tiếp. Vui lòng cập nhật ứng dụng và mở lại hồ sơ.");
        if(command.RequestId==Guid.Empty||command.ReviewerIds.Length is <1 or >4||command.ReviewerIds.Any(i=>i<=0)
            ||command.ReviewerIds.Distinct().Count()!=command.ReviewerIds.Length||command.Reason.Trim().Length<10)
            throw new ArgumentException("Chọn từ 1 đến 4 chuyên gia mới, không trùng nhau, và ghi lý do.");
        var today=WorkflowTools.VietnamNow.Date;
        if(command.CompletionDue.Date<=today||command.CompletionDue.Date>today.AddDays(365))
            throw new ArgumentException("Hạn nộp phiếu phải sau hôm nay và trong vòng 365 ngày.");
        string fingerprint=LegacyReviewRecoveryBinding.Hash(new {articleId,actor,command});
        await using var tx=await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db,"Journal:Article:"+articleId);
        var article=await ScreeningActor(articleId,actor,"Editor");
        var receipt=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==command.RequestId);
        if(receipt!=null)
        {
            using var previous=JsonDocument.Parse(receipt.Payload);
            if(receipt.Kind!="ReviewReservesCommand"||receipt.ArticleId!=articleId||receipt.UserId!=actor||previous.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return previous.RootElement.GetProperty("Document").Deserialize<ReviewMonitoringDocument>()!;
        }
        var before=await ReadReviewMonitoring(articleId,actor,"Editor");
        if(before.Revision!=command.ExpectedRevision)throw new DbUpdateConcurrencyException();
        if(!before.Access.CanManage||before.Round!=1||before.Stage=="SupplementalReview"||before.CompletedCount>=2)
            throw new InvalidOperationException(before.Access.BlockReason??"Không phải bước bổ sung dự phòng vòng đầu còn thiếu phiếu.");
        var existing=await db.PhanCongPhanBiens.Where(p=>p.MaBaiBao==articleId&&p.SoVong==1).ToListAsync();
        int slots = Math.Max(0, 2 - before.AcceptedCount - before.WaitingCount);
        if(command.ReviewerIds.Length>slots)
            throw new ArgumentException($"Chỉ còn thiếu {slots} chuyên gia. Chọn đúng số người cần chỉ định bổ sung.");
        var candidates=await ReviewCandidates(article,actor);
        foreach(int id in command.ReviewerIds)
            if(existing.Any(p=>p.MaNguoiDung==id)||candidates.SingleOrDefault(c=>c.ReviewerId==id)?.CanSelect!=true)
                throw new ArgumentException("Chuyên gia đã có phân công trong vòng này hoặc không còn đủ điều kiện.");
        foreach(int id in command.ReviewerIds)
        {
            var assignment = new Models.PhanCongPhanBien { MaBaiBao=articleId,MaNguoiDung=id,SoVong=1,
                LaChiDinhTrucTiep=true,TrangThai="Đồng ý phản biện",NgayPhanCong=WorkflowTools.VietnamNow,
                HanPhanHoi=null,HanHoanThanh=command.CompletionDue.Date };
            db.PhanCongPhanBiens.Add(assignment);
            await db.SaveChangesAsync();
            var reviewer = (await db.NguoiDungs.FindAsync(id))!;
            db.EmailOutboxes.Add(DirectReviewAssignment.Mail(assignment,reviewer,article,ReviewWebUrl(),null));
            await ReviewQueueCoordinator.NotifyInvitation(db,assignment,article);
        }
        AddScreeningHistory(article,actor,article.TrangThai,ReviewTextPreview("Biên tập viên chỉ định bổ sung nhiệm vụ phản biện bắt buộc. "+command.Reason.Trim(),500),null);
        article.NgayCapNhat=WorkflowTools.VietnamNow;await db.SaveChangesAsync();
        await DirectReviewAssignment.StartArticleIfReady(db,article,1);
        await db.SaveChangesAsync();
        var after=await ReadReviewMonitoring(articleId,actor,"Editor");
        db.WorkflowRecords.Add(new(){Id=command.RequestId,ArticleId=articleId,UserId=actor,Kind="ReviewReservesCommand",State="Applied",Payload=JsonSerializer.Serialize(new {Fingerprint=fingerprint,Document=after})});
        await db.SaveChangesAsync();await tx.CommitAsync();return after;
    }
}
