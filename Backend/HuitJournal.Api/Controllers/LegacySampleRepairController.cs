using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/legacy-sample-repair"),Authorize(Roles="Tổng biên tập")]
    public Task<IActionResult> ReadLegacySampleRepair(int id)=>Run(async()=>await service.ReadLegacySampleRepair(id,UserId));

    [HttpPost("article/{id:int}/legacy-sample-repair"),Authorize(Roles="Tổng biên tập")]
    [RequestSizeLimit(64*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=64*1024*1024)]
    public Task<IActionResult> RepairLegacySample(int id,[FromForm]LegacySampleRepairCommand command)=>Run(async()=>await service.RepairLegacySample(id,UserId,command));
}
