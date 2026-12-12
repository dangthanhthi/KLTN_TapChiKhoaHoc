using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

public sealed class NativeBackupClient : IDisposable
{
    private readonly HttpClient client;
    private string? recoveryToken;
    private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web);
    public NativeBackupClient() { client=ApiHttp.Create(TimeSpan.FromSeconds(40)); }
    internal NativeBackupClient(HttpClient client) { this.client=client; }
    public async Task ConnectAdminAsync()
    {
        var reply=await Send<JsonElement>(HttpMethod.Post,"/api/desktop-admin/native-backups/session",new { },true);
        recoveryToken=reply.GetProperty("token").GetString();
    }
    public void UseRecoveryKey(string key) => recoveryToken=key.Trim();
    public Task<NativeBakState> StateAsync() => Send<NativeBakState>(HttpMethod.Get,"/api/system-recovery/state");
    public Task<NativeBakJob> BackupAsync(Guid command) => Send<NativeBakJob>(HttpMethod.Post,"/api/system-recovery/backups",new {commandId=command});
    public Task<NativeBakPlan> PrepareAsync(Guid backup) => Send<NativeBakPlan>(HttpMethod.Post,"/api/system-recovery/prepare",new {backupId=backup});
    public Task<NativeBakJob> RestoreAsync(Guid command,NativeBakPlan plan,bool noSafety) => Send<NativeBakJob>(HttpMethod.Post,"/api/system-recovery/restore",new { commandId=command,backupId=plan.BackupId,planToken=plan.Token,confirmation=plan.Challenge,acceptReplace=true,allowWithoutSafety=noSafety });
    public Task<NativeBakJob> JobAsync(Guid job) => Send<NativeBakJob>(HttpMethod.Get,"/api/system-recovery/jobs/"+job);
    public Task<NativeBakState> ResumeAsync(string database,bool automation) => Send<NativeBakState>(HttpMethod.Post,"/api/system-recovery/resume",new {automation,confirmation="MO LAI "+database});
    public async Task<string> SetupKeyAsync(bool replace)
    {
        var result=await Send<JsonElement>(HttpMethod.Post,"/api/desktop-admin/native-backups/recovery-key",new {replaceExisting=replace,confirmation=replace?"THAY MA PHUC HOI":""},true);
        return result.GetProperty("recoveryKey").GetString()??throw new InvalidDataException("Không nhận được mã phục hồi.");
    }
    private async Task<T> Send<T>(HttpMethod method,string path,object? payload=null,bool admin=false)
    {
        using var request=new HttpRequestMessage(method,AppConfig.ApiBaseUrl+path);
        if(admin) request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",JournalApiClient.Token??throw new InvalidOperationException("Vui lòng đăng nhập quản trị viên."));
        else request.Headers.Add("X-Recovery-Token",recoveryToken??throw new InvalidOperationException("Chưa kết nối chế độ phục hồi."));
        if(payload is not null) request.Content=JsonContent.Create(payload,options:Json);
        using var reply=await client.SendAsync(request);
        var text=await reply.Content.ReadAsStringAsync();
        if(!reply.IsSuccessStatusCode)
        {
            string message="Máy chủ chưa xác nhận yêu cầu. HTTP "+(int)reply.StatusCode+".";
            try{using var document=JsonDocument.Parse(text);if(document.RootElement.TryGetProperty("message",out var detail))message=detail.GetString()??message;}catch(JsonException){}
            throw new NativeBakApiException(message,(int)reply.StatusCode);
        }
        return JsonSerializer.Deserialize<T>(text,Json)??throw new InvalidDataException("Phản hồi máy chủ không hợp lệ.");
    }
    public void Dispose(){recoveryToken=null;client.Dispose();}
}
public sealed record NativeBakEntry(Guid Id,string Database,string FileName,DateTimeOffset CreatedUtc,string Kind,string Status);
public sealed record NativeBakGate(bool Maintenance,bool AutomationPaused,DateTimeOffset? SessionsInvalidBeforeUtc);
public sealed record NativeBakJob(Guid Id,string Database,string Kind,string Status,string Message,Guid? BackupId,Guid? SafetyBackupId,DateTimeOffset CreatedUtc,DateTimeOffset? UpdatedUtc);
public sealed record NativeBakState(string Database,NativeBakGate Gate,bool RecoveryKeyConfigured,List<NativeBakEntry> Backups,List<NativeBakJob> Jobs);
public sealed record NativeBakPlan(Guid Token,Guid BackupId,string Database,DateTimeOffset BackupCreatedUtc,DateTimeOffset ExpiresUtc,string Challenge);
public sealed class NativeBakApiException(string message,int statusCode) : InvalidOperationException(message)
{
    public int StatusCode { get; }=statusCode;
}
