using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
    [HttpGet("issue/{id:int}/draft-deletion"),Authorize(Roles="Tổng biên tập")]
    public Task<IActionResult> ReadIssueDraftDeletion(int id,[FromQuery]string workRole="EIC")=>Run(async()=>{RequireScreeningMode(workRole);if(workRole!="EIC")throw new UnauthorizedAccessException();return await service.ReadIssueDraftDeletion(id,UserId);});
    [HttpPost("issue/{id:int}/draft-deletion"),Authorize(Roles="Tổng biên tập")]
    public Task<IActionResult> DeleteIssueDraft(int id,IssueDraftDeletionCommand command)=>Run(async()=>{RequireScreeningMode(command.WorkRole);return await service.DeleteIssueDraft(id,UserId,command);});
}
