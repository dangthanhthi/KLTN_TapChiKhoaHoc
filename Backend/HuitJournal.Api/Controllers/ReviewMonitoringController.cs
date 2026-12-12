using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/review-monitoring"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadReviewMonitoring(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    {
        RequireScreeningMode(workRole);
        return await service.ReadReviewMonitoring(id, UserId, workRole);
    });

    [HttpPost("article/{id:int}/review-monitoring"), Authorize(Roles = "Ban biên tập")]
    public Task<IActionResult> WriteReviewMonitoring(int id, [FromBody] ReviewMonitoringCommand dto) => Run(async () =>
    {
        if (dto.WorkRole != "Editor") throw new UnauthorizedAccessException();
        RequireScreeningMode(dto.WorkRole);
        return await service.WriteReviewMonitoring(id, UserId, dto);
    });
}
