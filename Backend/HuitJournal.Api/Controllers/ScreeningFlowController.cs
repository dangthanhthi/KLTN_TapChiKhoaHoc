using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    private void RequireScreeningMode(string workRole)
    {
        if (!(workRole == "Editor" && User.IsInRole("Ban biên tập"))
            && !(workRole == "EIC" && User.IsInRole("Tổng biên tập"))) throw new UnauthorizedAccessException();
    }

    [HttpGet("article/{id:int}/screening-dossier"), Authorize(Roles = "Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> ReadScreeningDossier(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadScreeningDossier(id, UserId, workRole); });

    [HttpPost("article/{id:int}/screening-dossier"), Authorize(Roles = "Tổng biên tập,Ban biên tập")]
    [RequestSizeLimit(65 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 65 * 1024 * 1024)]
    public Task<IActionResult> WriteScreeningDossier(int id, [FromForm] ScreeningFlowCommand dto) => Run(async () =>
    { RequireScreeningMode(dto.WorkRole); return await service.WriteScreeningDossier(id, UserId, dto); });

    [HttpGet("screening-queue"), Authorize(Roles = "Tổng biên tập")]
    public Task<IActionResult> ScreeningQueue() => Run(async () => await service.ScreeningQueue(UserId));
}
