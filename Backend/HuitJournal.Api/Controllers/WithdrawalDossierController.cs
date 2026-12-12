using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("withdrawal-dossier-inbox"),Authorize(Roles="Ban biên tập")]
 public Task<IActionResult> WithdrawalInbox()=>Run(async()=>await service.WithdrawalInbox(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("withdrawal-dossier-queue"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> WithdrawalQueue()=>Run(async()=>await service.WithdrawalDossierQueue(UserId));
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/withdrawal-dossier"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public Task<IActionResult> WithdrawalDossier(int id,[FromQuery]string workRole="Editor")=>Run(async()=>{RequireScreeningMode(workRole);return await service.ReadWithdrawalDossier(id,UserId,workRole);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpPost("article/{id:int}/withdrawal-dossier"),Authorize(Roles="Ban biên tập,Tổng biên tập"),RequestSizeLimit(32*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=32*1024*1024)]
 public Task<IActionResult> WithdrawalDossierWrite(int id,[FromForm]WithdrawalCommand c)=>Run(async()=>{RequireScreeningMode(c.WorkRole);return await service.WriteWithdrawalDossier(id,UserId,c);});
 [HuitJournal.Api.Infrastructure.RetiredEditorialWorkflow]
 [HttpGet("article/{id:int}/withdrawal-dossier/files/{key}"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public async Task<IActionResult> WithdrawalDossierFile(int id,string key,[FromQuery]string workRole="Editor")
 {try{RequireScreeningMode(workRole);var f=await service.DownloadWithdrawalEvidence(id,UserId,workRole,key);return PhysicalFile(f.Path,"application/pdf",f.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
}
