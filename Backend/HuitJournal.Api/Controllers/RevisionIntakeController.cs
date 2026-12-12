using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/revision-intake"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadRevisionIntake(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    {
        RequireScreeningMode(workRole);
        return await service.ReadRevisionIntake(id, UserId, workRole);
    });

    [HttpPost("article/{id:int}/revision-intake"), Authorize(Roles = "Ban biên tập")]
    public Task<IActionResult> WriteRevisionIntake(int id, RevisionIntakeCommand dto) => Run(async () =>
    {
        if (dto.WorkRole != "Editor") throw new UnauthorizedAccessException();
        RequireScreeningMode(dto.WorkRole);
        return await service.WriteRevisionIntake(id, UserId, dto);
    });
}
