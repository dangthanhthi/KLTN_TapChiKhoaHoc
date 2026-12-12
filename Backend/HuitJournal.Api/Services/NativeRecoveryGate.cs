using System.Text.Json;

namespace HuitJournal.Api.Services;

// Deliberately stored outside SQL: recovery must remain reachable when SQL is damaged.
public sealed class NativeRecoveryGate
{
    private readonly object sync = new();
    private readonly string stateFile;
    private int active;
    private RecoveryGateState state;
    public NativeRecoveryGate(IWebHostEnvironment environment)
    {
        DirectoryPath = Path.Combine(environment.ContentRootPath, "App_Data", "NativeBackups");
        Directory.CreateDirectory(DirectoryPath);
        stateFile = Path.Combine(DirectoryPath, "maintenance.json");
        state = File.Exists(stateFile)
            ? JsonSerializer.Deserialize<RecoveryGateState>(File.ReadAllText(stateFile)) ?? throw new InvalidDataException("Invalid recovery state.")
            : new();
    }
    public string DirectoryPath { get; }
    public RecoveryGateState Snapshot { get { lock(sync) return state with { }; } }
    public bool SessionIsCurrent(System.Security.Claims.ClaimsPrincipal? principal)
    {
        var epoch=Snapshot.SessionsInvalidBeforeUtc;
        if(!epoch.HasValue)return true;
        if(!long.TryParse(principal?.FindFirst("iat")?.Value,out var issued))return false;
        return issued>epoch.Value.ToUnixTimeSeconds();
    }
    public IDisposable? TryEnter(bool automation = false)
    {
        lock(sync)
        {
            if (state.Maintenance || (automation && state.AutomationPaused)) return null;
            active++;
            return new Lease(this);
        }
    }
    private void Exit() { lock(sync) active--; }
    public async Task PauseAndDrainAsync()
    {
        Set(s => s with { Maintenance = true, AutomationPaused = true });
        var deadline = DateTime.UtcNow.AddSeconds(45);
        while(DateTime.UtcNow < deadline)
        {
            lock(sync) if(active == 0) return;
            await Task.Delay(100);
        }
        throw new InvalidOperationException("Còn thao tác đang chạy. Hệ thống được giữ tạm dừng; kiểm tra trước khi mở lại.");
    }
    public void Hold() => Set(s => s with { Maintenance = true, AutomationPaused = true });
    public void RestoreVerified() => Set(s => s with { Maintenance = false, AutomationPaused = true, SessionsInvalidBeforeUtc = DateTimeOffset.UtcNow });
    public void ResumeRequests() => Set(s => s with { Maintenance = false });
    public void ResumeAutomation() => Set(s => s with { AutomationPaused = false });
    private void Set(Func<RecoveryGateState,RecoveryGateState> change)
    {
        lock(sync) { var next = change(state); SaveJson(stateFile,next); state = next; }
    }
    public static void SaveJson<T>(string path,T value)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { File.WriteAllText(temporary,JsonSerializer.Serialize(value)); File.Move(temporary,path,true); }
        finally { if(File.Exists(temporary)) File.Delete(temporary); }
    }
    private sealed class Lease(NativeRecoveryGate gate) : IDisposable
    {
        private NativeRecoveryGate? owner = gate;
        public void Dispose() => Interlocked.Exchange(ref owner,null)?.Exit();
    }
}
public sealed record RecoveryGateState
{
    public bool Maintenance { get; init; }
    public bool AutomationPaused { get; init; }
    public DateTimeOffset? SessionsInvalidBeforeUtc { get; init; }
}
