using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Data;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
    internal static Guid IssuePreparationId(int id) => Guid.Parse("130a0000-0000-4000-8000-"+id.ToString("x12"));
    internal static async Task<bool> HasIssuePreparation(QLTapChiKhoaHocContext db,int? id) => id.HasValue&&await db.WorkflowRecords.AnyAsync(r=>r.Id==IssuePreparationId(id.Value)&&r.Kind=="IssuePreparation");
    private async Task IssuePreparationActor(int actor,string role)
    {
        string required=role=="Editor"?"Ban biên tập":role=="EIC"?"Tổng biên tập":"";
        if(required==""||!await db.NguoiDungs.AnyAsync(u=>u.MaNguoiDung==actor&&u.TrangThai&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro==required)))throw new UnauthorizedAccessException();
    }
    private async Task<bool> IssueArticleConflict(BaiBao a,int actor,string email) => a.MaNguoiDung==actor
        ||await db.DongTacGias.AnyAsync(d=>d.MaBaiBao==a.MaBaiBao&&(d.MaNguoiDung==actor||d.Email==email));
    private async Task<IssuePreparationArticle> IssueCandidate(BaiBao a,int issueId,int actor,string email,ProductionReadSet? readSet = null)
    {
        var row=readSet != null ? readSet.Latest(a.MaBaiBao,ProductionKind) : await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==a.MaBaiBao&&r.Kind==ProductionKind).OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).FirstOrDefaultAsync();
        var version=row==null?null:JsonSerializer.Deserialize<ProofProductionVersion>(row.Payload);
        var doi=readSet != null ? readSet.Rows(a.MaBaiBao,"DOI").OrderByDescending(r=>r.UpdatedUtc).ThenByDescending(r=>r.Id).FirstOrDefault() : await db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==a.MaBaiBao&&r.Kind=="DOI").OrderByDescending(r=>r.UpdatedUtc).ThenByDescending(r=>r.Id).FirstOrDefaultAsync();
        bool conflict=readSet != null ? readSet.Conflict(a.MaBaiBao) : await IssueArticleConflict(a,actor,email);
        string state=string.IsNullOrWhiteSpace(a.MaDOI)?"Unassigned":doi?.Payload==DoiTools.Payload(a.MaDOI)?doi.State:"Pending";
        bool held=HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && (readSet != null ? readSet.Rows(a.MaBaiBao,"ConcernHold").Any(r=>r.State=="Active") : await db.WorkflowRecords.AnyAsync(r=>r.ArticleId==a.MaBaiBao&&r.Kind=="ConcernHold"&&r.State=="Active"));
        bool ready=!held&&version!=null&&await ProductionReadyCore(db,env.ContentRootPath,a.MaBaiBao,readSet);
        string? reason=held?"Bài tạm dừng để thẩm tra khiếu nại/xung đột/đạo đức.":conflict?"Bài có xung đột tác giả/đồng tác giả với vai trò đang xử lý."
            :a.MaSoTapChi.HasValue&&a.MaSoTapChi!=issueId?"Bài đã được xếp trong số khác."
            :a.TrangThai!="Sẵn sàng xuất bản"?"Bài chưa ở trạng thái Sẵn sàng xuất bản."
            :!ready?"Chưa xác minh đúng PDF hiện hành đã được tác giả đồng ý và hoàn tất chế bản.":null;
        // SQL rowversions change on restore; the issue pins semantic evidence.
        // Live source/decision/file validity is still checked independently above.
        var stableVersion=version==null?null:version with{Basis=version.Basis with{DecisionVersion=""}};
        string revision=RevisionHash(new{a.MaBaiBao,a.TieuDe,a.TrangThai,a.MaNguoiDung,a.MaSoTapChi,a.TrangBatDau,a.TrangKetThuc,a.MaDOI,
            version=stableVersion,Ready=ready,Conflict=conflict,DoiId=doi?.Id,DoiState=state,DoiPayload=doi?.Payload});
        return new(a.MaBaiBao,$"JST-{a.MaBaiBao:D4}",a.TieuDe,a.TrangThai,a.MaSoTapChi,a.TrangBatDau,a.TrangKetThuc,a.MaDOI,state,
            version?.Id,version?.Number,version?.FileName,version?.Hash,version==null||conflict?null:"proof-"+version.Id.ToString("N"),revision,reason==null,reason);
    }
    public Task<IssuePreparationSnapshot> ReadIssuePreparation(int id,int actor,string role)
        => ReadIssuePreparationCore(id,actor,role,true);
    public Task<IssuePreparationSnapshot> ReadIssuePreparationMembers(int id,int actor,string role) => ReadIssuePreparationCore(id,actor,role,false);
    private async Task<IssuePreparationSnapshot> ReadIssuePreparationCore(int id,int actor,string role,bool includeCandidates)
    {
        await IssuePreparationActor(actor,role);var issue=await db.SoTapChis.AsNoTracking().SingleOrDefaultAsync(s=>s.MaSoTapChi==id)??throw new KeyNotFoundException();
        var members=await db.BaiBaos.AsNoTracking().Where(a=>a.MaSoTapChi==id||(includeCandidates&&a.TrangThai=="Sẵn sàng xuất bản")).OrderBy(a=>a.MaBaiBao).ToListAsync();
        string email=(await db.NguoiDungs.AsNoTracking().SingleAsync(u=>u.MaNguoiDung==actor)).Email;
        var readSet=await LoadProductionReadSet(members,actor,email);
        foreach(var a in members.Where(a=>a.MaSoTapChi==id))if(readSet.Conflict(a.MaBaiBao))throw new UnauthorizedAccessException();
        var candidates=new List<IssuePreparationArticle>();foreach(var a in members)candidates.Add(await IssueCandidate(a,id,actor,email,readSet));
        var selected=candidates.Where(c=>c.IssueId==id).OrderBy(c=>c.StartPage??int.MaxValue).ThenBy(c=>c.ArticleId).ToArray();
        var historyRows=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind=="IssuePreparationVersion").OrderByDescending(r=>r.CreatedUtc).ThenByDescending(r=>r.Id).ToListAsync();
        var history=historyRows.Select(r=>JsonSerializer.Deserialize<IssuePreparationVersion>(r.Payload)!).Where(v=>v.IssueId==id).ToArray();var version=history.FirstOrDefault();
        var findings=new List<IssuePreparationFinding>();
        int minArticles=WorkflowTools.MinimumArticlesForRelease;
        if(selected.Length==0)findings.Add(new("Empty","Chưa có bài trong số.",null));
        else if(selected.Length<minArticles)findings.Add(new("InsufficientArticles",$"Số tạp chí hiện có {selected.Length}/{minArticles} bài báo. Cần tối thiểu {minArticles} bài để đủ điều kiện trình Tổng biên tập duyệt phát hành.",null));
        foreach(var a in selected){
            if(!a.CanSelect)findings.Add(new("Proof",a.UnavailableReason!,a.ArticleId));
            if(a.StartPage==null||a.EndPage==null)findings.Add(new("MissingPages","Chưa nhập đủ khoảng trang.",a.ArticleId));
            if(DoiTools.AssignmentError(a.Doi) is {} doiError)findings.Add(new("Doi",doiError,a.ArticleId));
        }
        var assignedDois=await db.BaiBaos.AsNoTracking().Where(a=>a.MaDOI!=null&&a.MaDOI!="").Select(a=>new{a.MaBaiBao,a.MaDOI}).ToListAsync();
        foreach(var article in selected.Where(a=>!string.IsNullOrWhiteSpace(a.Doi)))if(assignedDois.Any(other=>other.MaBaiBao!=article.ArticleId&&DoiTools.SameAssignment(article.Doi,other.MaDOI)))findings.Add(new("DuplicateDoi","DOI đã được gán cho bài khác trong hệ thống.",article.ArticleId));
        var pages=selected.Where(a=>a.StartPage!=null&&a.EndPage!=null).OrderBy(a=>a.StartPage).ToArray();
        for(int n=0;n<pages.Length;n++){
            if(pages[n].StartPage<1||pages[n].EndPage<pages[n].StartPage||pages[n].EndPage>1000000)findings.Add(new("InvalidPages","Khoảng trang không hợp lệ.",pages[n].ArticleId));
            if(n>0&&pages[n].StartPage!=pages[n-1].EndPage+1)findings.Add(new("PageSequence","Khoảng trang bị chồng hoặc không liền mạch.",pages[n].ArticleId));
        }
        bool sourcesCurrent=version!=null&&version.Articles.Count==selected.Length&&version.Articles.All(old=>selected.Any(a=>a.ArticleId==old.ArticleId&&a.EvidenceRevision==old.EvidenceRevision))
            &&version.IssueTitle==issue.TenSo&&version.Volume==issue.Tap&&version.IssueNumber==issue.So&&version.Year==issue.Nam&&version.PlannedDate==issue.NgayPhatHanh;
        if(!sourcesCurrent)findings.Add(new("Unsaved","Hồ sơ chưa lưu hoặc nguồn/trang/DOI/metadata đã đổi; cần đối chiếu và lưu lại.",null));
        bool complete=sourcesCurrent&&version!.ProofsChecked&&findings.Count==0;
        bool editable=issue.TrangThai is "Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa";
        string revision=RevisionHash(new{issue.MaSoTapChi,issue.TenSo,issue.Tap,issue.So,issue.Nam,issue.NgayPhatHanh,issue.TrangThai,Members=selected,VersionId=version?.Id});
        return new(id,issue.TenSo,issue.Tap,issue.So,issue.Nam,issue.NgayPhatHanh,issue.TrangThai,!editable?"ReadOnly":complete?"ContentsReady":"NeedsAttention",revision,complete,
            selected.Select(a=>new IssuePreparationRow(a.ArticleId,a.StartPage,a.EndPage,a.EvidenceRevision)).ToArray(),candidates,version,history,findings,
            new(true,role=="Editor"&&editable,candidates.Any(c=>c.FileKey!=null),!editable?"Số đang chờ duyệt hoặc đã kết thúc; chỉ được xem.":role=="EIC"?"Tổng biên tập xem hồ sơ xếp số. Chưa phải bước duyệt/phát hành.":null));
    }
    public async Task<IssuePreparationSnapshot> SaveIssuePreparation(int id,int actor,IssuePreparationCommand command)
    {
        Validate(command);if(command.WorkRole!="Editor")throw new UnauthorizedAccessException();await IssuePreparationActor(actor,"Editor");
        string actorEmail=(await db.NguoiDungs.AsNoTracking().SingleAsync(u=>u.MaNguoiDung==actor)).Email;
        if(await db.BaiBaos.AnyAsync(a=>a.MaSoTapChi==id&&(a.MaNguoiDung==actor||a.DongTacGias.Any(d=>d.MaNguoiDung==actor||d.Email==actorEmail))))throw new UnauthorizedAccessException();
        if(command.RequestId==Guid.Empty||!command.ProofsChecked||command.Note.Trim().Length<10||command.Rows==null||command.Rows.Count>200
            ||command.Rows.Any(r=>r==null||r.ArticleId<=0||string.IsNullOrWhiteSpace(r.EvidenceRevision))||command.Rows.Select(r=>r.ArticleId).Distinct().Count()!=command.Rows.Count)throw new ArgumentException("Đối chiếu PDF/phản hồi, ghi chú 10–2000 ký tự; mỗi bài chỉ được chọn một lần, tối đa 200 bài.");
        foreach(var r in command.Rows)if(r.StartPage.HasValue!=r.EndPage.HasValue||r.StartPage<1||r.EndPage<r.StartPage||r.EndPage>1000000)throw new ArgumentException("Nhập đủ cặp trang hợp lệ hoặc để trống cả hai.");
        var pages=command.Rows.Where(r=>r.StartPage!=null).OrderBy(r=>r.StartPage).ToArray();for(int n=1;n<pages.Length;n++)if(pages[n].StartPage<=pages[n-1].EndPage)throw new ArgumentException("Khoảng trang bị chồng.");
        string fingerprint=RevisionHash(new{id,actor,command});
        await using var tx=await db.Database.BeginTransactionAsync();await WorkflowTools.LockAsync(db,"Journal:IssueComposition");await WorkflowTools.LockAsync(db,"Journal:IssuePreparation:"+id);
        var old=await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r=>r.Id==command.RequestId);
        if(old!=null){using var json=JsonDocument.Parse(old.Payload);if(old.Kind!="IssuePreparationCommand"||old.UserId!=actor||json.RootElement.GetProperty("Fingerprint").GetString()!=fingerprint)throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");return json.RootElement.GetProperty("Document").Deserialize<IssuePreparationSnapshot>()!;}
        var existing=await db.BaiBaos.AsNoTracking().Where(a=>a.MaSoTapChi==id).Select(a=>a.MaBaiBao).ToListAsync();
        foreach(int aid in existing.Concat(command.Rows.Select(r=>r.ArticleId)).Distinct().Order())await WorkflowTools.LockAsync(db,"Journal:Article:"+aid);
        var before=await ReadIssuePreparation(id,actor,"Editor");if(before.Revision!=command.ExpectedRevision)throw new DbUpdateConcurrencyException();if(!before.Access.CanSave)throw new InvalidOperationException(before.Access.BlockReason);
        foreach(var line in command.Rows){var c=before.Candidates.SingleOrDefault(c=>c.ArticleId==line.ArticleId);if(c==null||c.EvidenceRevision!=line.EvidenceRevision)throw new DbUpdateConcurrencyException();if(!c.CanSelect)throw new InvalidOperationException(c.UnavailableReason);}
        var wanted=command.Rows.Select(r=>r.ArticleId).ToArray();
        var articles=await db.BaiBaos.Where(a=>a.MaSoTapChi==id||wanted.Contains(a.MaBaiBao)).ToListAsync();
        foreach(var a in articles){var line=command.Rows.SingleOrDefault(r=>r.ArticleId==a.MaBaiBao);a.MaSoTapChi=line==null?null:id;a.TrangBatDau=line?.StartPage;a.TrangKetThuc=line?.EndPage;a.NgayCapNhat=WorkflowTools.VietnamNow;}
        await db.SaveChangesAsync();
        var interim=await ReadIssuePreparation(id,actor,"Editor");var user=(await db.NguoiDungs.FindAsync(actor))!;
        var receipt=new IssuePreparationVersion(Guid.NewGuid(),id,before.History.Count+1,actor,user.HoTen,DateTime.UtcNow,interim.Title,interim.Volume,interim.Number,interim.Year,interim.PlannedDate,true,command.Note.Trim(),interim.Candidates.Where(a=>a.IssueId==id).OrderBy(a=>a.StartPage??int.MaxValue).ThenBy(a=>a.ArticleId).ToArray());
        db.WorkflowRecords.Add(new(){Id=receipt.Id,UserId=actor,Kind="IssuePreparationVersion",State="Saved",Payload=JsonSerializer.Serialize(receipt)});
        Guid marker=IssuePreparationId(id);var row=await db.WorkflowRecords.SingleOrDefaultAsync(r=>r.Id==marker);if(row==null){row=new(){Id=marker,UserId=actor,Kind="IssuePreparation"};db.WorkflowRecords.Add(row);}row.State="Draft";row.Payload=JsonSerializer.Serialize(new{IssueId=id,VersionId=receipt.Id});row.UpdatedUtc=DateTime.UtcNow;
        await db.SaveChangesAsync();var after=await ReadIssuePreparation(id,actor,"Editor");
        db.WorkflowRecords.Add(new(){Id=command.RequestId,UserId=actor,Kind="IssuePreparationCommand",State="Succeeded",Payload=JsonSerializer.Serialize(new{Fingerprint=fingerprint,Document=after})});await db.SaveChangesAsync();await tx.CommitAsync();return after;
    }
    public async Task<(string Path,string Name)> DownloadIssuePreparationFile(int id,int actor,string role,string key)
    {
        var snapshot=await ReadIssuePreparation(id,actor,role);var candidate=snapshot.Candidates.Concat(snapshot.History.SelectMany(v=>v.Articles)).FirstOrDefault(c=>c.FileKey==key);
        if(!snapshot.Access.CanDownloadFile||candidate==null)throw new UnauthorizedAccessException();return await DownloadProofProductionFile(candidate.ArticleId,actor,role,key);
    }
}
