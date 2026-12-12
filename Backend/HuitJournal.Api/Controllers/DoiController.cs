using System.Net;
using System.Security.Claims;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using HuitJournal.Api.Services;
using HuitJournal.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

[ApiController, Route("api/editorial-articles/{id}/doi")]
[Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
public class DoiController(QLTapChiKhoaHocContext db, IHttpClientFactory? clients = null) : ControllerBase
{
    public sealed class DoiRequest { public string? MaDOI { get; set; } public string? ExpectedRevision { get; set; } public int? IssueId { get; set; } }

    [HttpGet]
    public async Task<IActionResult> Status(int id, [FromQuery] int? issueId = null)
    {
        var article = await db.BaiBaos.FindAsync(id);
        if (article == null) return NotFound();
        if(issueId.HasValue && article.MaSoTapChi!=issueId)return Conflict(new{message="Bài không còn thuộc số đang mở. Tải lại hồ sơ xếp số."});
        var record = await Latest(id);
        var state = record?.Payload == DoiTools.Payload(article.MaDOI) ? record.State : (article.MaDOI == null ? "Unassigned" : "Pending");
        var block = await WriteBlock(article);
        return Ok(new { articleId=id, article.MaDOI, state, checkedUtc=record?.UpdatedUtc, revision=await Revision(article),
            canSave=block==null && state!="Verified", canVerify=block==null && article.MaDOI!=null && state!="Verified",
            blockReason=block==null ? (state=="Verified" ? "DOI đã xác thực được giữ cố định." : null) : "Không được sửa DOI: sai vai trò, xung đột tác giả, bài tạm dừng hoặc số đã khóa." });
    }

    [HttpPost]
    public async Task<IActionResult> Save(int id, DoiRequest request)
    {
        string? doi;
        try { doi = DoiTools.Normalize(request.MaDOI); }
        catch (ArgumentException e) { return BadRequest(new { message = e.Message }); }
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        await WorkflowTools.LockAsync(db, "Journal:IssueComposition");
        await WorkflowTools.LockAsync(db, "Journal:Article:" + id);
        var article = await db.BaiBaos.FindAsync(id);
        if (article == null) return NotFound();
        var blocked=await WriteBlock(article); if(blocked!=null)return blocked;
        if(request.IssueId.HasValue && article.MaSoTapChi!=request.IssueId)return Conflict(new{message="Bài không còn thuộc số đang mở. Tải lại hồ sơ xếp số."});
        if(article.MaSoTapChi.HasValue && await JournalWorkflowService.HasIssuePreparation(db,article.MaSoTapChi) && string.IsNullOrWhiteSpace(request.ExpectedRevision))return Conflict(new{message="Mở quản lý DOI trong hồ sơ xếp số để sửa theo nguồn hiện hành."});
        if(request.ExpectedRevision!=null && request.ExpectedRevision!=await Revision(article))return Conflict(new { message="DOI hoặc hồ sơ đã thay đổi. Tải lại trước khi lưu." });
        // Once verified, an identifier must remain stable, including after publication.
        if (await db.WorkflowRecords.AnyAsync(r => r.ArticleId == id && r.Kind == "DOI" && r.State == "Verified"))
            return Conflict(new { message = "DOI đã xác thực không được thay thế. Liên hệ đơn vị đăng ký để xử lý metadata." });
        if(doi==article.MaDOI)return Ok(new { message="DOI không thay đổi.", state=(await Latest(id))?.State ?? (doi==null?"Unassigned":"Pending") });
        if (doi != null && (await db.BaiBaos.AsNoTracking().Where(b=>b.MaBaiBao!=id&&b.MaDOI!=null&&b.MaDOI!="").Select(b=>b.MaDOI).ToListAsync()).Any(other=>DoiTools.SameAssignment(doi,other)))
            return Conflict(new { message = "DOI đã được gán cho một bài khác." });
        article.MaDOI = doi;
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        db.WorkflowRecords.Add(new WorkflowRecord { ArticleId = id, UserId = UserId, Kind = "DOI", State = doi == null ? "Unassigned" : "Pending", Payload = DoiTools.Payload(doi) });
        Audit(id, "Cập nhật DOI: " + (doi ?? "Chưa cấp"), article.TrangThai);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { message = doi==null?"Đã xóa mã DOI trong hồ sơ nháp.":"Đã gán DOI cho bài.", state = doi == null ? "Unassigned" : "Pending" });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify(int id, CancellationToken cancellationToken, [FromQuery] string? expectedRevision = null)
    {
        var article = await db.BaiBaos.Include(b => b.TacGia).Include(b => b.DongTacGias).FirstOrDefaultAsync(b => b.MaBaiBao == id, cancellationToken);
        if (article == null) return NotFound();
        var blocked=await WriteBlock(article);if(blocked!=null)return blocked;
        string originalRevision=await Revision(article);
        if(expectedRevision!=null&&expectedRevision!=originalRevision)return Conflict(new { message="DOI hoặc hồ sơ đã thay đổi. Tải lại trước khi xác thực." });
        string? doi;
        try { doi = DoiTools.Normalize(article.MaDOI); }
        catch (ArgumentException e) { return BadRequest(new { message = e.Message }); }
        if (doi == null) return BadRequest(new { message = "Chưa nhập DOI." });
        if((await Latest(id)) is { State:"Verified" } verified && verified.Payload==DoiTools.Payload(doi))return Ok(new { state="Verified", message="DOI đã được xác thực cho bài này." });
        if (await db.BaiBaos.AnyAsync(b => b.MaBaiBao != id && b.MaDOI == doi, cancellationToken))
            return Conflict(new { message = "DOI đang được gán cho bài khác; kiểm tra dữ liệu trước khi xác thực." });
        var originalTitle = article.TieuDe;
        var originalEnglishTitle = article.TieuDeTiengAnh;
        var state = "Failed";
        var message = "Không xác thực được DOI.";
        using var client = clients?.CreateClient("DoiVerification") ?? new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("HuitJournal/1.0");
        try
        {
            using var metadata = await client.GetAsync("https://api.crossref.org/works/" + Uri.EscapeDataString(doi), cancellationToken);
            if (metadata.StatusCode == HttpStatusCode.NotFound) message = "DOI chưa đăng ký tại Crossref. Đơn vị xuất bản cần đăng ký metadata trước.";
            else if (!metadata.IsSuccessStatusCode) { state = "Pending"; message = "Crossref tạm thời không phản hồi. Giữ trạng thái chờ; thử lại sau."; }
            else
            {
                using var json = JsonDocument.Parse(await metadata.Content.ReadAsStringAsync(cancellationToken));
                var work = json.RootElement.GetProperty("message");
                var titles = work.GetProperty("title").EnumerateArray().Select(t => DoiTools.TitleKey(t.GetString() ?? "")).ToArray();
                var matches = work.GetProperty("DOI").GetString()?.Equals(doi, StringComparison.OrdinalIgnoreCase) == true &&
                    titles.Any(t => t.Length > 0 && (t == DoiTools.TitleKey(article.TieuDe) || t == DoiTools.TitleKey(article.TieuDeTiengAnh ?? "")));
                var localNames = article.DongTacGias.Select(a => DoiTools.NameKey(a.HoTen)).Append(DoiTools.NameKey(article.TacGia.HoTen)).ToHashSet();
                var authorMatches = work.TryGetProperty("author", out var authors) && authors.EnumerateArray().Any(a =>
                    localNames.Contains(DoiTools.NameKey((a.TryGetProperty("given", out var given) ? given.GetString() : "") + " " + (a.TryGetProperty("family", out var family) ? family.GetString() : ""))));
                if (!matches || !authorMatches) message = "DOI đã tồn tại nhưng metadata không khớp tiêu đề hoặc nhóm tác giả. Không được gán DOI của bài khác.";
                else
                {
                    using var resolution = await client.GetAsync("https://doi.org/" + doi, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                    var location = resolution.Headers.Location;
                    if ((int)resolution.StatusCode is >= 300 and < 400 && location?.IsAbsoluteUri == true && location.Scheme is "https" or "http")
                    { state = "Verified"; message = "DOI đã đăng ký, khớp tiêu đề bài và đã hoạt động tại doi.org."; }
                    else message = "Metadata đã có nhưng DOI chưa chuyển tới trang bài. Kiểm tra URL đăng ký rồi xác thực lại.";
                }
            }
        }
        catch (Exception)
        { state = "Pending"; message = "Chưa kết nối được dịch vụ xác thực DOI. Giữ trạng thái chờ; thử lại sau."; }
        // Reject a stale verification if another editor changed the identifier/title during the request.
        await using var transaction = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:IssueComposition");
        await WorkflowTools.LockAsync(db, "Journal:Article:" + id);
        await db.Entry(article).ReloadAsync(cancellationToken);
        blocked=await WriteBlock(article);if(blocked!=null)return blocked;
        if(await Revision(article)!=originalRevision)return Conflict(new { message="Nguồn DOI hoặc hồ sơ đã thay đổi trong khi xác thực. Tải lại và kiểm tra lại." });
        if (DoiTools.Normalize(article.MaDOI) != doi || article.TieuDe != originalTitle || article.TieuDeTiengAnh != originalEnglishTitle)
            return Conflict(new { message = "DOI hoặc tiêu đề đã thay đổi; hãy xác thực lại." });
        var previous = await db.WorkflowRecords.Where(r => r.ArticleId == id && r.Kind == "DOI" && r.State == "Verified").ToListAsync(cancellationToken);
        foreach (var r in previous) { r.State = "Superseded"; r.UpdatedUtc = DateTime.UtcNow; }
        article.MaDOI = doi;
        db.WorkflowRecords.Add(new WorkflowRecord { ArticleId = id, UserId = UserId, Kind = "DOI", State = state, Payload = DoiTools.Payload(doi) });
        Audit(id, message, article.TrangThai);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { state, message });
    }

    private int UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    private Task<WorkflowRecord?> Latest(int id)=>db.WorkflowRecords.AsNoTracking().Where(r=>r.ArticleId==id&&r.Kind=="DOI").OrderByDescending(r=>r.UpdatedUtc).ThenByDescending(r=>r.Id).FirstOrDefaultAsync();
    private async Task<string> Revision(BaiBao article)
    {
        var record=await Latest(article.MaBaiBao);
        var issue=article.MaSoTapChi.HasValue?await db.SoTapChis.AsNoTracking().Where(s=>s.MaSoTapChi==article.MaSoTapChi).Select(s=>new{s.TrangThai,s.TenSo,s.Nam,s.So,s.Tap,s.NgayPhatHanh}).SingleOrDefaultAsync():null;
        var preparation=article.MaSoTapChi.HasValue?await db.WorkflowRecords.AsNoTracking().Where(r=>r.Id==JournalWorkflowService.IssuePreparationId(article.MaSoTapChi.Value)).Select(r=>new{r.Payload,r.RowVersion}).SingleOrDefaultAsync():null;
        var authors=await db.DongTacGias.AsNoTracking().Where(a=>a.MaBaiBao==article.MaBaiBao).OrderBy(a=>a.MaDongTacGia).Select(a=>new{a.MaNguoiDung,a.HoTen,a.Email}).ToArrayAsync();
        var owner=await db.NguoiDungs.AsNoTracking().Where(u=>u.MaNguoiDung==article.MaNguoiDung).Select(u=>u.HoTen).SingleAsync();
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{article.MaBaiBao,article.MaDOI,article.TrangThai,article.TieuDe,article.TieuDeTiengAnh,article.MaNguoiDung,article.MaSoTapChi,Record=record?.Id,State=record?.State,Updated=record?.UpdatedUtc,issue,preparation,authors,owner}))));
    }
    private async Task<IActionResult?> WriteBlock(BaiBao article)
    {
        var actor=await db.NguoiDungs.AsNoTracking().Where(u=>u.MaNguoiDung==UserId&&u.TrangThai&&u.NguoiDungVaiTros.Any(r=>r.VaiTro.TenVaiTro=="Ban biên tập")).Select(u=>new{u.Email}).SingleOrDefaultAsync();
        if(!User.IsInRole("Ban biên tập")||actor==null||article.MaNguoiDung==UserId||await db.DongTacGias.AnyAsync(d=>d.MaBaiBao==article.MaBaiBao&&(d.MaNguoiDung==UserId||d.Email==actor.Email)))return Forbid();
        if(await JournalWorkflowService.HasConcernHold(db,article.MaBaiBao))return Conflict(new{message="Bài đang tạm dừng để thẩm tra; chưa được sửa DOI."});
        if(article.TrangThai is "Đã xuất bản" or "Đã rút" or "Đã rút bài" or "Từ chối" or "Từ chối đăng")return Conflict(new{message="Bài đã kết thúc xử lý; không sửa DOI trong hồ sơ nháp."});
        if(article.MaSoTapChi.HasValue&&!await db.SoTapChis.AnyAsync(s=>s.MaSoTapChi==article.MaSoTapChi&&(s.TrangThai=="Đang biên tập"||s.TrangThai=="Yêu cầu chỉnh sửa"||s.TrangThai=="Cần chỉnh sửa")))return Conflict(new{message="Số đã khóa; cần được trả lại để chỉnh sửa trước khi sửa DOI."});
        return null;
    }
    private void Audit(int id, string note, string status) => db.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
    { MaBaiBao = id, MaNguoiThucHien = UserId, TrangThaiCu = status, TrangThaiMoi = status, GhiChu = note, NgayChuyen = WorkflowTools.VietnamNow });
}
