using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/initial-review-decision"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadInitialReviewDecision(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadInitialReviewDecision(id, UserId, workRole); });

    [HttpPost("article/{id:int}/initial-review-decision"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> WriteInitialReviewDecision(int id, InitialReviewDecisionCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.WriteInitialReviewDecision(id, UserId, command); });

    [HttpGet("initial-review-decision-queue"), Authorize(Roles = "Tổng biên tập")]
    public Task<IActionResult> InitialReviewDecisionQueue() => Run(async () => await service.InitialReviewDecisionQueue(UserId));
}
