using Microsoft.AspNetCore.Authorization;

namespace HuitJournal.Api.Services;

public static class NativeBackupEndpoints
{
    public static void UseNativeRecoveryGate(this WebApplication app)
    {
        var gate=app.Services.GetRequiredService<NativeRecoveryGate>();
        _=app.Services.GetRequiredService<NativeBackupService>();
        app.Use(async(context,next)=> {
            var path=context.Request.Path;
            if(!path.StartsWithSegments("/api") || path.StartsWithSegments("/api/system-recovery") || path.StartsWithSegments("/api/health")) { await next();return; }
            using var lease=gate.TryEnter();
            if(lease is null) { context.Response.StatusCode=503;context.Response.Headers.RetryAfter="5";await context.Response.WriteAsJsonAsync(new { message="Hệ thống đang phục hồi dữ liệu. Quản trị viên có thể truy cập chế độ phục hồi BAK bằng mã riêng." });return; }
            await next();
        });
    }
    public static void MapNativeBackups(this WebApplication app)
    {
        var admin=app.MapGroup("/api/desktop-admin/native-backups").RequireAuthorization(new AuthorizeAttribute { Roles="Quản trị hệ thống" });
        admin.MapPost("/session",(NativeBackupService service)=>Results.Ok(new { token=service.IssueSession() }));
        admin.MapPost("/recovery-key",(NativeKeySetup request,NativeBackupService service)=>Safe(()=>Results.Ok(new { recoveryKey=service.CreateRecoveryKey(request.ReplaceExisting,request.Confirmation) })));
        var recovery=app.MapGroup("/api/system-recovery").AllowAnonymous().RequireRateLimiting("native-recovery");
        recovery.AddEndpointFilter(async(context,next)=> {
            var service=context.HttpContext.RequestServices.GetRequiredService<NativeBackupService>();
            var token=context.HttpContext.Request.Headers["X-Recovery-Token"].ToString();
            if(!service.Authenticate(token))return Results.Json(new { message="Mã phục hồi không hợp lệ hoặc phiên đã hết hạn." },statusCode:401);
            try { return await next(context); }
            catch(InvalidOperationException error){return Results.Json(new {message=error.Message},statusCode:409);}
            catch(Exception error) when(error is IOException or Microsoft.Data.SqlClient.SqlException){return Results.Json(new {message="Chưa xác minh được trạng thái máy chủ. Không gửi lại thao tác khi chưa biết kết quả."},statusCode:503);}
        });
        recovery.MapGet("/state",(NativeBackupService service)=>Results.Ok(service.State()));
        recovery.MapPost("/backups",(NativeCommand request,NativeBackupService service)=>Results.Accepted(value:service.StartBackup(request.CommandId)));
        recovery.MapPost("/prepare",(NativeSelection request,NativeBackupService service)=>Results.Ok(service.Prepare(request.BackupId)));
        recovery.MapPost("/restore",(NativeRestoreRequest request,NativeBackupService service)=>Results.Accepted(value:service.StartRestore(request)));
        recovery.MapGet("/jobs/{id:guid}",(Guid id,NativeBackupService service)=>Results.Ok(service.Job(id)));
        recovery.MapPost("/resume",async(NativeResume request,NativeBackupService service)=>Results.Ok(await service.Resume(request.Automation,request.Confirmation)));
    }
    private static IResult Safe(Func<IResult> action)
    {
        try{return action();}catch(InvalidOperationException error){return Results.Conflict(new {message=error.Message});}
    }
}
public sealed record NativeCommand(Guid CommandId);
public sealed record NativeSelection(Guid BackupId);
public sealed record NativeResume(bool Automation,string Confirmation);
public sealed record NativeKeySetup(bool ReplaceExisting,string Confirmation);
