using HuitJournal.Api.Data;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

[ApiController]
[Route("api/desktop-reports")]
[Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
public sealed class DesktopReportsController(QLTapChiKhoaHocContext db) : ControllerBase
{
    [HttpGet("monthly")]
    public async Task<IActionResult> Monthly([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    {
        if (year is < 1900 or > 9998 || month is < 1 or > 12)
            return BadRequest(new { message = "Chọn tháng từ 1 đến 12 và năm hợp lệ." });
        return Ok(await new MonthlyEditorialReport(db).ReadAsync(year, month, cancellationToken));
    }
}
