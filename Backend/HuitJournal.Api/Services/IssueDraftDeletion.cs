using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
    private async Task<(IssueDraftDeletionSnapshot Snapshot,SoTapChi Issue,List<BaiBao> Articles)> DraftDeletionState(int id,int actor)
    {
        await IssuePreparationActor(actor,"EIC");
        var issue=await db.SoTapChis.SingleOrDefaultAsync(i=>i.MaSoTapChi==id)??throw new KeyNotFoundException();
        var articles=await db.BaiBaos.Where(a=>a.MaSoTapChi==id).OrderBy(a=>a.MaBaiBao).ToListAsync();
        string email=await db.NguoiDungs.Where(u=>u.MaNguoiDung==actor).Select(u=>u.Email).SingleAsync();
        int[] articleIds=articles.Select(a=>a.MaBaiBao).ToArray();
        bool conflict=await db.DongTacGias.AnyAsync(d=>articleIds.Contains(d.MaBaiBao)&&(d.MaNguoiDung==actor||d.Email==email))
            ||articles.Any(a=>a.MaNguoiDung==actor);
        var releaseRows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssueReleaseSubmission").ToListAsync();
        var releases=releaseRows.Where(r=>JsonSerializer.Deserialize<IssueReleaseSubmission>(r.Payload)?.IssueId==id).ToArray();
        bool published=releases.Any(r=>r.State=="Published"||JsonSerializer.Deserialize<IssueReleaseSubmission>(r.Payload)?.PublishedUtc!=null);
        var latestRelease=releases.Select(r=>JsonSerializer.Deserialize<IssueReleaseSubmission>(r.Payload)!).OrderByDescending(r=>r.Number).FirstOrDefault();
        var cover=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==IssueCoverStore.BindingId(id)&&r.Kind==IssueCoverStore.BindingKind);
        var preparationRows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssuePreparationVersion").ToListAsync();
        var versions=preparationRows.Where(r=>JsonSerializer.Deserialize<IssuePreparationVersion>(r.Payload)?.IssueId==id).ToArray();
        string? block=issue.TrangThai is "Đã xuất bản" or "Đã phát hành"||published
            ?"Không thể xóa số đã phát hành hoặc có lịch sử phát hành."
            :latestRelease?.State is "Pending" or "Approved"?"Hồ sơ đang chờ duyệt hoặc đã duyệt phát hành; cần trả về chỉnh sửa trước khi xóa số nháp."
            :issue.TrangThai is not("Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa")
                ?"Chỉ xóa số nháp hoặc số đã được trả về để chỉnh sửa."
            :conflict?"Số có bài do bạn đứng tên tác giả hoặc đồng tác giả; cần Tổng biên tập độc lập xử lý."
            :articles.Any(a=>a.TrangThai is "Đã xuất bản" or "Đã phát hành")?"Có bài đã phát hành trong số; cần đối chiếu dữ liệu trước khi xử lý.":null;
        string revision=RevisionHash(new{issue.MaSoTapChi,issue.TenSo,issue.Tap,issue.So,issue.Nam,issue.TrangThai,issue.NgayPhatHanh,
            Articles=articles.Select(a=>new{a.MaBaiBao,a.TieuDe,a.MaNguoiDung,a.TrangThai,a.MaSoTapChi,a.TrangBatDau,a.TrangKetThuc,a.NgayCapNhat}),
            Versions=versions.OrderBy(r=>r.Id).Select(r=>new{r.Id,r.State,r.Payload,Version=Convert.ToBase64String(r.RowVersion)}),
            Releases=releases.OrderBy(r=>r.Id).Select(r=>new{r.Id,r.State,r.Payload,Version=Convert.ToBase64String(r.RowVersion)}),
            Cover=cover==null?null:new{cover.Id,cover.State,cover.Payload,Version=Convert.ToBase64String(cover.RowVersion)},conflict});
        return(new(id,issue.TenSo,issue.TrangThai,revision,articles.Count,block==null,block),issue,articles);
    }
    public async Task<IssueDraftDeletionSnapshot> ReadIssueDraftDeletion(int id,int actor) => (await DraftDeletionState(id,actor)).Snapshot;

    public async Task<IssueDraftDeletionReceipt> DeleteIssueDraft(int id,int actor,IssueDraftDeletionCommand command)
    {
        Validate(command);await IssuePreparationActor(actor,"EIC");
        if(command.WorkRole!="EIC")throw new UnauthorizedAccessException();
        if(command.RequestId==Guid.Empty||string.IsNullOrWhiteSpace(command.ExpectedRevision))throw new ArgumentException("Tải lại số nháp trước khi xóa.");
        string fingerprint=RevisionHash(new{id,actor,command});
        await using var tx=await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db,"Journal:IssueComposition");
        await WorkflowTools.LockAsync(db,"Journal:IssuePreparation:"+id);
        var prior=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==command.RequestId);
        if(prior!=null){using var old=JsonDocument.Parse(prior.Payload);if(prior.Kind!="IssueDraftDeletionCommand"||prior.UserId!=actor||old.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return old.RootElement.GetProperty("Receipt").Deserialize<IssueDraftDeletionReceipt>()!;}
        var state=await DraftDeletionState(id,actor);
        foreach(var article in state.Articles)await WorkflowTools.LockAsync(db,"Journal:Article:"+article.MaBaiBao);
        // Reload after article locks; article-level commands may have completed while waiting.
        foreach(var article in state.Articles)await db.Entry(article).ReloadAsync();
        state=await DraftDeletionState(id,actor);
        if(state.Snapshot.Revision!=command.ExpectedRevision)throw new DbUpdateConcurrencyException();
        if(!state.Snapshot.CanDelete)throw new InvalidOperationException(state.Snapshot.BlockReason);
        var receipt=new IssueDraftDeletionReceipt(id,state.Issue.TenSo,state.Articles.Count,DateTime.UtcNow,command.RequestId);
        var archivedIssue=new{state.Issue.MaSoTapChi,state.Issue.TenSo,state.Issue.Tap,state.Issue.So,state.Issue.Nam,state.Issue.TrangThai,state.Issue.NgayPhatHanh,
            Articles=state.Articles.Select(a=>new{a.MaBaiBao,a.MaSoTapChi,a.TrangBatDau,a.TrangKetThuc,a.TrangThai}).ToArray()};
        foreach(var article in state.Articles){article.MaSoTapChi=null;article.TrangBatDau=null;article.TrangKetThuc=null;article.NgayCapNhat=WorkflowTools.VietnamNow;
            db.LichSuTrangThais.Add(new(){MaBaiBao=article.MaBaiBao,MaNguoiThucHien=actor,TrangThaiCu=article.TrangThai,TrangThaiMoi=article.TrangThai,NgayChuyen=article.NgayCapNhat,GhiChu=$"Xóa số nháp #{id}: đưa bài về danh sách chờ xếp số; giữ bài báo và tài liệu."});}
        db.WorkflowRecords.Add(new(){Id=command.RequestId,UserId=actor,Kind="IssueDraftDeletionCommand",State="Succeeded",
            Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Receipt=receipt,ArchivedIssue=archivedIssue})});
        // Preserve every workflow version, audit record and physical file. Clear FKs before deleting metadata.
        await db.SaveChangesAsync();db.SoTapChis.Remove(state.Issue);await db.SaveChangesAsync();
        await tx.CommitAsync();return receipt;
    }
}
