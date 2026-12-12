using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("proof-production-summaries"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadProofProductionSummaries([FromQuery] string ids = "", [FromQuery] string workRole = "Editor") => Run(async () =>
    {
        RequireScreeningMode(workRole);
        var tokens = ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length > 200 || tokens.Any(t => !int.TryParse(t, out int id) || id <= 0)) throw new ArgumentException("Mã bài không hợp lệ.");
        return await service.ReadProofProductionSummaries(tokens.Select(int.Parse).ToArray(), UserId, workRole);
    });
    [HttpGet("article/{id:int}/proof-production"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadProofProduction(int id, [FromQuery] string workRole = "Editor") => Run(async () =>
    { RequireScreeningMode(workRole); return await service.ReadProofProduction(id, UserId, workRole); });
    [HttpPost("article/{id:int}/proof-production"), Authorize(Roles = "Ban biên tập")]
    public Task<IActionResult> WriteProofProduction(int id, ProofProductionCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.WriteProofProduction(id, UserId, command); });
    [HttpPost("article/{id:int}/proof-production/upload"), Authorize(Roles = "Ban biên tập")]
    [RequestSizeLimit(32 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 32 * 1024 * 1024)]
    public Task<IActionResult> UploadProofProduction(int id, [FromForm] ProofProductionUploadCommand command) => Run(async () =>
    { RequireScreeningMode(command.WorkRole); return await service.UploadProofProduction(id, UserId, command); });
    [HttpGet("article/{id:int}/proof-production/files/{key}"), Authorize(Roles = "Ban biên tập,Tổng biên tập")]
    public async Task<IActionResult> ProofProductionFile(int id, string key, [FromQuery] string workRole = "Editor")
    {
        try { RequireScreeningMode(workRole); var file = await service.DownloadProofProductionFile(id, UserId, workRole, key); return PhysicalFile(file.Path, "application/octet-stream", file.Name); }
        catch (UnauthorizedAccessException) { return Forbid(); } catch (KeyNotFoundException) { return NotFound(); }
    }
}
