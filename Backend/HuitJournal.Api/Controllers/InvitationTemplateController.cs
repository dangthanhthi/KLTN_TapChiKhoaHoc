using HuitJournal.Api.DTOs;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("invitation-templates/{kind}/current"), Authorize(Roles = "Tổng biên tập,Ban biên tập")]
    public Task<IActionResult> CurrentInvitationTemplate(string kind, [FromQuery] string workRole = "Editor") => Run(async () => {
        RequireScreeningMode(workRole); return await service.CurrentInvitationTemplate(kind, UserId, workRole); });
    [HttpGet("invitation-templates/{kind}"), Authorize(Roles = "Tổng biên tập")]
    public Task<IActionResult> ReadInvitationTemplate(string kind, [FromQuery] string workRole = "EIC") => Run(async () => {
        RequireScreeningMode(workRole); if (workRole != "EIC") throw new UnauthorizedAccessException();
        return await service.ReadInvitationTemplate(kind, UserId); });
    [HttpPost("invitation-templates/{kind}"), Authorize(Roles = "Tổng biên tập"), RequestSizeLimit(65536)]
    public Task<IActionResult> SaveInvitationTemplate(string kind, SaveInvitationTemplate command) => Run(async () => {
        RequireScreeningMode(command.WorkRole); return await service.SaveInvitationTemplate(kind, UserId, command); });
    [HttpPost("invitation-templates/{kind}/test"), Authorize(Roles = "Tổng biên tập"), RequestSizeLimit(65536)]
    public Task<IActionResult> TestInvitationTemplate(string kind, TestInvitationTemplate command, [FromServices] IEmailSenderService sender) => Run(async () => {
        RequireScreeningMode(command.WorkRole);
        var text = await service.PrepareInvitationTemplateTest(kind, UserId, command);
        return await sender.SendInvitationTemplateTestAsync(command.RequestId, UserId, command.Recipient, text.Subject, text.Body); });
}
