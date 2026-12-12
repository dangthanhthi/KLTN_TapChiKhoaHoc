using HuitJournal.Api.DTOs;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class SystemEnvironmentController
{
    // Inherits the controller's Administrator-only authorization. Sends exactly
    // the requested test message and never flushes the existing outbox.
    [HttpPost("test-email")]
    public async Task<IActionResult> SendTestEmail([FromBody] TestEmailRequest request,
        [FromServices] IEmailSenderService sender)
    {
        if (request.RequestId == Guid.Empty) return BadRequest(new { message = "Thiếu mã yêu cầu gửi thử." });
        return Ok(await sender.SendTestEmailAsync(request.RequestId, request.Recipient, request.Template));
    }
}
