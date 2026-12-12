using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/rereview-assignment"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadRereviewAssignment(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadRereviewAssignment(id, UserId, workRole); });
    [HttpPost("article/{id:int}/rereview-assignment"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> WriteRereviewAssignment(int id, [FromBody] RereviewAssignmentCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.WriteRereviewAssignment(id, UserId, command); });
    [HttpGet("rereview-assignment-queue"), Authorize(Roles = "Tổng biên tập")]
    public Task<IActionResult> RereviewAssignmentQueue() => Run(async () => await service.RereviewAssignmentQueue(UserId));
}
