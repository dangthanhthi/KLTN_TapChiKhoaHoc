using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
 [HttpGet("mail-operations"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> MailOperations([FromQuery]string workRole="EIC")=>Run(async()=>{if(workRole!="EIC")throw new UnauthorizedAccessException();return await service.MailOperationList(UserId);});
 [HttpGet("mail-operations/{id:guid}"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> MailOperation(Guid id,[FromQuery]string workRole="EIC")=>Run(async()=>{if(workRole!="EIC")throw new UnauthorizedAccessException();return await service.ReadMailOperation(id,UserId);});
 [HttpPost("mail-operations/{id:guid}"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> MailOperationWrite(Guid id,MailOperationCommand c)=>Run(async()=>await service.WriteMailOperation(id,UserId,c));
}
