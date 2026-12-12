using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/author-response-template")]
    public async Task<IActionResult> AuthorResponseTemplate(int id)
    {
        Response.Headers.CacheControl = "private, no-store";
        try { return File(await service.AuthorResponseDocument(id, UserId, Staff),
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Phieu-phan-hoi-bai-{id}.docx"); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (ArgumentException e) { return BadRequest(new { message = e.Message }); }
        catch (InvalidOperationException e) { return Conflict(new { message = e.Message }); }
    }

    [HttpGet("article/{id:int}/author-responses"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> AuthorResponses(int id) => Run(() => service.AuthorResponses(id, UserId, Staff)!);

    [HttpPost("article/{id:int}/author-responses/release"), Authorize(Roles = "Quản trị hệ thống,Tổng biên tập,Ban biên tập")]
    [RequestSizeLimit(32 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 32 * 1024 * 1024)]
    public Task<IActionResult> ReleaseAuthorResponse(int id, [FromForm] ReleaseAuthorResponseRequest dto) => Run(async () => {
        await service.ReleaseAuthorResponse(id, UserId, Staff, dto); return new { success = true };
    });

    [HttpGet("assignments/{id:int}/author-responses")]
    public Task<IActionResult> ReviewerAuthorResponses(int id) => Run(async () =>
        (await service.ReviewerResponseFiles(id, UserId)).Select(f => new { f.Id, f.Name, f.Size }));

    [HttpGet("assignments/{id:int}/author-responses/{fileId:guid}")]
    public async Task<IActionResult> ReviewerAuthorResponse(int id, Guid fileId)
    {
        Response.Headers.CacheControl = "private, no-store";
        try
        {
            var file = (await service.ReviewerResponseFiles(id, UserId)).SingleOrDefault(f => f.Id == fileId);
            var path = file == null ? null : UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, file.Path);
            return path == null ? NotFound() : PhysicalFile(path, "application/pdf", file!.Name, true);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}
