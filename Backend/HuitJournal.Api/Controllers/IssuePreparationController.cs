using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
    [HttpGet("issue/{id:int}/preparation"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> ReadIssuePreparation(int id,[FromQuery]string workRole="Editor",[FromQuery]bool selectedOnly=false)=>Run(async()=>{RequireScreeningMode(workRole);return selectedOnly ? await service.ReadIssuePreparationMembers(id,UserId,workRole) : await service.ReadIssuePreparation(id,UserId,workRole);});
    [HttpPost("issue/{id:int}/preparation"),Authorize(Roles="Ban biên tập")]
    public Task<IActionResult> SaveIssuePreparation(int id,IssuePreparationCommand command)=>Run(async()=>{RequireScreeningMode(command.WorkRole);return await service.SaveIssuePreparation(id,UserId,command);});
    [HttpGet("issue/{id:int}/preparation/files/{key}"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
    public async Task<IActionResult> IssuePreparationFile(int id,string key,[FromQuery]string workRole="Editor")
    {try{RequireScreeningMode(workRole);var file=await service.DownloadIssuePreparationFile(id,UserId,workRole,key);return PhysicalFile(file.Path,"application/pdf",file.Name);}catch(UnauthorizedAccessException){return Forbid();}catch(KeyNotFoundException){return NotFound();}}
}
