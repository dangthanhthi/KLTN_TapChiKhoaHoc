using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HuitJournal.Api.Controllers;
public partial class JournalWorkflowController
{
    [HttpGet("notification-pulse"),Authorize(Roles="Ban biên tập,Tổng biên tập")]
    public Task<IActionResult> NotificationPulse([FromQuery]string workRole="Editor")=>Run(async()=>{RequireScreeningMode(workRole);return await service.ReadNotificationPulse(UserId,workRole);});
}
