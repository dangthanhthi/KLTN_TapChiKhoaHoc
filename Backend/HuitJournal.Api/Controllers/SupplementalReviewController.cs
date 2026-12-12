using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/supplemental-review"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadSupplementalReview(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadSupplementalReview(id, UserId, workRole); });
    [HttpPost("article/{id:int}/supplemental-review"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> WriteSupplementalReview(int id, SupplementalReviewCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.WriteSupplementalReview(id, UserId, command); });
    [HttpGet("supplemental-review-queue"), Authorize(Roles = "Tổng biên tập")]
    public Task<IActionResult> SupplementalReviewQueue() => Run(async () => await service.SupplementalReviewQueue(UserId));
    [HttpGet("article/{id:int}/supplemental-review/files/{key}"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public async Task<IActionResult> SupplementalReviewFile(int id, string key, [FromQuery] string workRole = "Editor")
    {
        try { RequireScreeningMode(workRole); var file = await service.DownloadSupplementalReviewFile(id, UserId, workRole, key); return PhysicalFile(file.Path, "application/octet-stream", file.Name); }
        catch (UnauthorizedAccessException) { return Forbid(); } catch (KeyNotFoundException) { return NotFound(); }
    }
}
