using HuitJournal.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

public partial class JournalWorkflowController
{
    [HttpGet("article/{id:int}/legacy-review-recovery"),Authorize(Roles="Tổng biên tập")]
    public Task<IActionResult> ReadLegacyRecovery(int id)=>Run(async ()=>await service.ReadLegacyReviewRecovery(id,UserId));

    [HttpPost("article/{id:int}/legacy-review-recovery"),Authorize(Roles="Tổng biên tập")]
    public Task<IActionResult> ConfirmLegacyRecovery(int id,[FromBody] LegacyReviewRecoveryCommand command)=>Run(async ()=>await service.ConfirmLegacyReviewRecovery(id,UserId,command));

    [HttpPost("article/{id:int}/legacy-review-recovery/anonymous-copy"),Authorize(Roles="Tổng biên tập")]
    [RequestSizeLimit(32*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=32*1024*1024)]
    public Task<IActionResult> CorrectLegacyAnonymousCopy(int id,[FromForm] LegacyAnonymousCopyCommand command)=>Run(async ()=>await service.CorrectLegacyAnonymousCopy(id,UserId,command));

    [HttpPost("article/{id:int}/review-reserves"),Authorize(Roles="Ban biên tập")]
    public Task<IActionResult> AddLegacyReviewReserves(int id,[FromBody] ReviewReservesCommand command)=>Run(async ()=>await service.AddReviewReserves(id,UserId,command));
}
