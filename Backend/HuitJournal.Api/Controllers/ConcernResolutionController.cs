using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("concern-resolution-inbox"),Authorize(Roles="Ban biên tập")]
 public Task<IActionResult> ConcernResolutionInbox()=>Run(async()=>await service.ConcernResolutionInbox(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("concern-resolution-queue"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> ConcernResolutionQueue()=>Run(async()=>await service.ConcernResolutionQueue(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/concern-resolution"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public Task<IActionResult> ConcernResolutionRead(int id,[FromQuery]string workRole="Editor")=>Run(async()=>{RequireScreeningMode(workRole);return await service.ReadConcernResolution(id,UserId,workRole);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpPost("article/{id:int}/concern-resolution"),Authorize(Roles="Ban biên tập,Tổng biên tập"),RequestSizeLimit(32*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=32*1024*1024)]
 public Task<IActionResult> ConcernResolutionWrite(int id,[FromForm]ConcernResolutionCommand c)=>Run(async()=>{RequireScreeningMode(c.WorkRole);return await service.WriteConcernResolution(id,UserId,c);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/concern-resolution/files/{key}"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public async Task<IActionResult> ConcernResolutionFile(int id,string key,[FromQuery]string workRole="Editor"){try{RequireScreeningMode(workRole);var f=await service.DownloadConcernResolution(id,UserId,workRole,key);return PhysicalFile(f.Path,"application/pdf",f.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
}
