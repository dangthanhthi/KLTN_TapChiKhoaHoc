using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/rereview-package"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadRereviewPackage(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadRereviewPackage(id, UserId, workRole); });

    [HttpPost("article/{id:int}/rereview-package"), Authorize(Roles = "Ban biên tập")]
    [RequestSizeLimit(64 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 64 * 1024 * 1024)]
    public Task<IActionResult> WriteRereviewPackage(int id, [FromForm] RereviewPackageCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.WriteRereviewPackage(id, UserId, command); });

    [HttpGet("article/{id:int}/rereview-package/files/{key}"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public async Task<IActionResult> DownloadRereviewPackageFile(int id, string key, [FromQuery] string workRole = "Editor")
    {
        try
        {
            RequireScreeningMode(workRole);
            var file = await service.DownloadRereviewPackageFile(id, UserId, workRole, key);
            return PhysicalFile(file.Path, Path.GetExtension(file.Name) == ".pdf" ? "application/pdf" : "application/octet-stream", file.Name);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (KeyNotFoundException) { return NotFound(new { message = "Không tìm thấy file thuộc gói." }); }
    }
}
