using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/revision-decision"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadRevisionDecision(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadRevisionDecision(id, UserId, workRole); });

    [HttpPost("article/{id:int}/revision-decision"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> WriteRevisionDecision(int id, RevisionDecisionCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.WriteRevisionDecision(id, UserId, command); });

    [HttpGet("revision-decision-queue"), Authorize(Roles = "Tổng biên tập")]
    public Task<IActionResult> RevisionDecisionQueue() => Run(async () => await service.RevisionDecisionQueue(UserId));
}
