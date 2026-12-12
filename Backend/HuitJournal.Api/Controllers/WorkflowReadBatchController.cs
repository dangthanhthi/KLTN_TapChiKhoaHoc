using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace HuitJournal.Api.Controllers;

public sealed record WorkflowReadBatchRequest(string WorkRole, string[] Paths);

public partial class JournalWorkflowController
{
    // Read-only transport. Never dispatch arbitrary routes, files, or write actions.
    [HttpPost("read-batch"), Authorize(Roles = "Ban biên tập,Tổng biên tập"), RequestSizeLimit(16000)]
    public async Task<IActionResult> ReadWorkflowBatch(WorkflowReadBatchRequest request)
    {
        try { RequireScreeningMode(request.WorkRole); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        if (request.Paths == null || request.Paths.Length is < 1 or > 24
            || request.Paths.Distinct(StringComparer.Ordinal).Count() != request.Paths.Length)
            return BadRequest(new { message = "Nhóm yêu cầu đọc không hợp lệ." });
        var actions = new List<(string Path, Func<Task<IActionResult>> Read)>();
        foreach (string path in request.Paths)
        {
            if (path == null || path.Length > 250) return BadRequest();
            var match = Regex.Match(path, @"^/api/workflows/article/([1-9][0-9]{0,8})/(initial-review-decision|revision-decision|rereview-assignment|rereview-package|supplemental-review|screening-dossier|revision-intake)\?workRole=(Editor|EIC)$");
            if (!match.Success || match.Groups[3].Value != request.WorkRole) return BadRequest();
            int id = int.Parse(match.Groups[1].Value);
            Func<Task<IActionResult>> read = match.Groups[2].Value switch
            {
                "initial-review-decision" => () => ReadInitialReviewDecision(id, request.WorkRole),
                "revision-decision" => () => ReadRevisionDecision(id, request.WorkRole),
                "rereview-assignment" => () => ReadRereviewAssignment(id, request.WorkRole),
                "rereview-package" => () => ReadRereviewPackage(id, request.WorkRole),
                "supplemental-review" => () => ReadSupplementalReview(id, request.WorkRole),
                "screening-dossier" => () => ReadScreeningDossier(id, request.WorkRole),
                _ => () => ReadRevisionIntake(id, request.WorkRole)
            };
            actions.Add((path, read));
        }
        var json = HttpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.JsonSerializerOptions;
        var items = new List<object>();
        // One DbContext cannot run queries concurrently. Small batches bound the work;
        // independent HTTP batches have their own contexts.
        foreach (var action in actions)
        {
            HttpContext.RequestAborted.ThrowIfCancellationRequested();
            var result = await action.Read();
            int status = result is ObjectResult obj ? obj.StatusCode ?? 200
                : result is StatusCodeResult statusResult ? statusResult.StatusCode : 403;
            object? value = result is ObjectResult body ? body.Value : null;
            items.Add(new { path = action.Path, status, value = JsonSerializer.SerializeToElement(value, json) });
        }
        Response.Headers.CacheControl = "no-store";
        return Ok(new { version = 1, items });
    }
}
