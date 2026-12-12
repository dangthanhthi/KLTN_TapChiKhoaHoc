using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
 [HttpGet("issue/release-queue"),Authorize(Roles="Tổng biên tập")]
 public Task<IActionResult> IssueReleaseQueue()=>Run(async()=>await service.ReadIssueReleaseQueue(UserId));
 [HttpGet("issue/{id:int}/release"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public Task<IActionResult> ReadIssueRelease(int id,[FromQuery]string workRole="Editor")=>Run(async()=>{RequireScreeningMode(workRole);return await service.ReadIssueRelease(id,UserId,workRole);});
 [HttpPost("issue/{id:int}/release"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public Task<IActionResult> WriteIssueRelease(int id,IssueReleaseCommand command)=>Run(async()=>{RequireScreeningMode(command.WorkRole);return await service.WriteIssueRelease(id,UserId,command);});
 [HttpGet("issue/{id:int}/release/files/{key}"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
 public async Task<IActionResult> IssueReleaseFile(int id,string key,[FromQuery]string workRole="Editor")
 {try{RequireScreeningMode(workRole);var f=await service.DownloadIssueReleaseFile(id,UserId,workRole,key);return PhysicalFile(f.Path,"application/pdf",f.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
}
