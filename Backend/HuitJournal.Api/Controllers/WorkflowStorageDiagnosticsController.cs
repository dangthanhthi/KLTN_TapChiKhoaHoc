using HuitJournal.Api.Data;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

[ApiController,Route("api/desktop-admin/workflow-storage-readiness"),Authorize(Roles="Quản trị hệ thống")]
public class WorkflowStorageDiagnosticsController(QLTapChiKhoaHocContext db):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Inspect(CancellationToken ct)=>Ok(await IssueReleaseStorageSchema.Inspect(db,ct));
}
