using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
    [HttpGet("issue/{id:int}/pagination-preview"), Authorize(Roles = "Ban biên tập")]
    public Task<IActionResult> PreviewIssuePagination(int id, [FromQuery] string expectedRevision,
        [FromQuery] string ids, [FromQuery] int startPage = 1, [FromQuery] string workRole = "Editor") => Run(async () =>
    {
        RequireScreeningMode(workRole);
        if (string.IsNullOrWhiteSpace(ids) || ids.Length > 2400) throw new ArgumentException("Chọn danh sách bài cần phân trang.");
        var parts = ids.Split(','); var parsed = new List<int>();
        foreach (string part in parts)
        { if (!int.TryParse(part, out int aid)) throw new ArgumentException("Mã bài không hợp lệ."); parsed.Add(aid); }
        return await service.PreviewIssuePagination(id, UserId, workRole, expectedRevision, startPage, parsed, HttpContext.RequestAborted);
    });
}
