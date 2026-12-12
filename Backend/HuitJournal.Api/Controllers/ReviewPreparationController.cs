using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("review-preparation-queue"), Authorize(Roles = "Ban biên tập")]
    public Task<IActionResult> ReviewPreparationQueue() => Run(async () => await service.ReviewPreparationQueue(UserId));

    [HttpGet("article/{id:int}/review-preparation"), Authorize(Roles = "Ban biên tập")]
    public Task<IActionResult> ReadReviewPreparation(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    {
        if (workRole != "Editor") throw new UnauthorizedAccessException();
        RequireScreeningMode(workRole);
        return await service.ReadReviewPreparation(id, UserId);
    });

    [HttpPost("article/{id:int}/review-preparation"), Authorize(Roles = "Ban biên tập")]
    [RequestSizeLimit(32 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 32 * 1024 * 1024)]
    public Task<IActionResult> WriteReviewPreparation(int id, [FromForm] ReviewPreparationCommand dto) => Run(async () =>
    {
        if (dto.WorkRole != "Editor") throw new UnauthorizedAccessException();
        RequireScreeningMode(dto.WorkRole);
        return await service.WriteReviewPreparation(id, UserId, dto);
    });
}
