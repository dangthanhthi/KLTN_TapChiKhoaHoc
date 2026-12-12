using System.Net;
using HuitJournal.Api.Data;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HuitJournal.Api.Controllers;

[ApiController, AllowAnonymous, Route("api/review-invitations"), EnableRateLimiting("auth")]
public class ReviewerMailResponseController(QLTapChiKhoaHocContext db, IPhanBienService reviews, IConfiguration config) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Open(Guid id, [FromQuery] string? token, [FromQuery] string? choice)
    {
        var found = await ReviewerMailResponse.Read(db, id, token);
        if (found == null) return Page("Lời mời phản biện", "Link không hợp lệ hoặc đã hết hạn. Bạn có thể mở lời mời trên web.", 404);
        var (record, _, assignment) = found.Value;
        if (assignment.LaChiDinhTrucTiep && assignment.TrangThai != "Chờ phản hồi")
            return Page("Nhiệm vụ phản biện được chỉ định", "Nhiệm vụ không có bước nhận lời hoặc từ chối. Hạn nộp phiếu: " + assignment.HanHoanThanh?.ToString("dd/MM/yyyy") + ". Mở trang phản biện để thực hiện; liên hệ Biên tập viên nếu cần đổi người.");
        if (record.State != "Active" || assignment.TrangThai != "Chờ phản hồi")
            return Page("Lời mời đã được trả lời", "Trạng thái hiện tại: " + assignment.TrangThai);
        if (assignment.HanPhanHoi == null || assignment.HanPhanHoi.Value.Date < WorkflowTools.VietnamNow.Date)
            return Page("Lời mời đã hết hạn", "Vui lòng liên hệ tòa soạn nếu bạn vẫn muốn nhận phản biện.", 410);
        string options = $"<form method=\"post\" action=\"/api/review-invitations/{id}\"><input type=\"hidden\" name=\"token\" value=\"{E(token)}\">"
            + (assignment.LaChiDinhTrucTiep ? "" : "<label for=\"reason\">Lý do từ chối (không bắt buộc)</label><textarea id=\"reason\" name=\"reason\" maxlength=\"1000\" rows=\"3\"></textarea>") + "<div class=\"actions\">"
            + $"<button name=\"choice\" value=\"accept\"{(choice == "decline" ? " class=\"secondary\"" : "")}>Nhận lời phản biện</button>"
            + (assignment.LaChiDinhTrucTiep ? "" : $"<button name=\"choice\" value=\"decline\"{(choice == "decline" ? "" : " class=\"secondary\"")}>Từ chối</button>") + "</div></form>";
        return Page("Trả lời lời mời phản biện", $"Mã bài: JST-{assignment.MaBaiBao:D4}\nTên bài: {assignment.BaiBao.TieuDe}\nNgười được mời: {assignment.ChuyenGia.HoTen}\nVòng phản biện: {assignment.SoVong}\nHạn trả lời: {assignment.HanPhanHoi:dd/MM/yyyy}\nHạn nộp nhận xét: {assignment.HanHoanThanh:dd/MM/yyyy}", extra: options);
    }

    [HttpPost("{id:guid}"), RequestSizeLimit(8192)]
    public async Task<IActionResult> Respond(Guid id, [FromForm] string token, [FromForm] string choice, [FromForm] string? reason)
    {
        if (choice is not ("accept" or "decline") || reason?.Length > 1000)
            return Page("Chưa lưu phản hồi", "Lựa chọn không hợp lệ hoặc lý do dài quá 1.000 ký tự.", 400);
        if (reviews is not PhanBienService service) return StatusCode(503);
        var result = await service.RespondFromMail(id, token, choice == "accept", reason);
        return Page(result.Success ? "Đã lưu phản hồi" : "Chưa lưu phản hồi", result.Message, result.Success ? 200 : 409);
    }

    private static string E(string? value) => WebUtility.HtmlEncode(value) ?? "";
    private ContentResult Page(string title, string text, int status = 200, string extra = "")
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["X-Frame-Options"] = "DENY";
        Response.Headers["Content-Security-Policy"] = "default-src 'none'; style-src 'unsafe-inline'; form-action 'self'; base-uri 'none'; frame-ancestors 'none'";
        var web = config["EmailVerification:PublicWebBaseUrl"]?.TrimEnd('/');
        string back = Uri.TryCreate(web, UriKind.Absolute, out var url) && (url.Scheme == "https" || url.IsLoopback)
            ? $"<a href=\"{E(web + "/reviewer.html")}\" rel=\"noreferrer\">Mở trang phản biện</a>" : "";
        return new ContentResult { StatusCode = status, ContentType = "text/html; charset=utf-8", Content = $$$"""
            <!doctype html><html lang="vi"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>{{{E(title)}}}</title>
            <style>body{margin:0;background:#f3f8fc;color:#172b3a;font:17px/1.6 system-ui,sans-serif}header{background:#169fe5;color:white;padding:20px}main{max-width:640px;margin:32px auto;padding:28px;background:white;border:1px solid #dce7ef;border-radius:8px}h1{font-size:26px;margin-top:0}p{white-space:pre-wrap;overflow-wrap:anywhere}label{display:block;margin-top:20px}textarea{box-sizing:border-box;width:100%;font:inherit;border:1px solid #bccddb;border-radius:5px;padding:8px}.actions{display:flex;gap:12px;flex-wrap:wrap;margin:20px 0}button{font:inherit;font-weight:600;border:1px solid #008ac4;border-radius:5px;background:#008ac4;color:white;padding:10px 18px;cursor:pointer}button.secondary{background:white;color:#334b5e;border-color:#bccddb}a{color:#007cab}@media(max-width:700px){main{margin:16px;padding:20px}}</style></head>
            <body><header>Tạp chí Khoa học và Công nghệ</header><main><h1>{{{E(title)}}}</h1><p>{{{E(text)}}}</p>{{{extra}}}{{{back}}}</main></body></html>
            """ };
    }
}
