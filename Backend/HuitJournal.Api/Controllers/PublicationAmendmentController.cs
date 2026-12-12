using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("publication-amendment-inbox"),Authorize(Roles="Ban biên tập")]
 public Task<IActionResult> PublicationAmendmentInbox()=>Run(async()=>await service.PublicationAmendmentInbox(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("publication-amendment-queue"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> PublicationAmendmentQueue()=>Run(async()=>await service.PublicationAmendmentQueue(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/publication-amendment"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public Task<IActionResult> PublicationAmendmentRead(int id,[FromQuery]string workRole="Editor")=>Run(async()=>{RequireScreeningMode(workRole);return await service.ReadPublicationAmendment(id,UserId,workRole);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpPost("article/{id:int}/publication-amendment"),Authorize(Roles="Ban biên tập,Tổng biên tập"),RequestSizeLimit(95*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=95*1024*1024)]
 public Task<IActionResult> PublicationAmendmentWrite(int id,[FromForm]PublicationAmendmentCommand c)=>Run(async()=>{RequireScreeningMode(c.WorkRole);return await service.WritePublicationAmendment(id,UserId,c);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/publication-amendment/files/{key}"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public async Task<IActionResult> PublicationAmendmentFile(int id,string key,[FromQuery]string workRole="Editor"){try{RequireScreeningMode(workRole);var f=await service.DownloadPublicationAmendment(id,UserId,workRole,key);return PhysicalFile(f.Path,"application/pdf",f.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/publication-notices/{noticeId:guid}/files/{key}"),AllowAnonymous]
 public async Task<IActionResult> PublicationAmendmentPublicFile(int id,Guid noticeId,string key){try{var f=await service.DownloadPublicAmendment(id,noticeId,key);return PhysicalFile(f.Path,"application/pdf",f.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
}
