using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("concern-intake-inbox"),Authorize(Roles="Ban biên tập")]
 public Task<IActionResult> ConcernInbox()=>Run(async()=>await service.ConcernInbox(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("concern-intake-queue"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> ConcernQueue()=>Run(async()=>await service.ConcernQueue(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/concern-intake"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public Task<IActionResult> ConcernRead(int id,[FromQuery]string workRole="Editor")=>Run(async()=>{RequireScreeningMode(workRole);return await service.ReadConcern(id,UserId,workRole);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpPost("article/{id:int}/concern-intake"),Authorize(Roles="Ban biên tập,Tổng biên tập"),RequestSizeLimit(32*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=32*1024*1024)]
 public Task<IActionResult> ConcernWrite(int id,[FromForm]ConcernCommand c)=>Run(async()=>{RequireScreeningMode(c.WorkRole);return await service.WriteConcern(id,UserId,c);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/concern-intake/files/{key}"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public async Task<IActionResult> ConcernFile(int id,string key,[FromQuery]string workRole="Editor"){try{RequireScreeningMode(workRole);var f=await service.DownloadConcern(id,UserId,workRole,key);return PhysicalFile(f.Path,"application/pdf",f.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
}
