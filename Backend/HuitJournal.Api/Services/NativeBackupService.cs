using System.Collections.Concurrent;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace HuitJournal.Api.Services;

public sealed class NativeBackupService
{
    private readonly object sync = new();
    private readonly string connection,masterConnection,catalogFile,keyFile,targetIdentity;
    private readonly NativeRecoveryGate gate;
    private readonly ILogger<NativeBackupService> logger;
    private readonly ConcurrentDictionary<string,DateTimeOffset> sessions = new();
    private readonly ConcurrentDictionary<Guid,NativeRestorePlan> plans = new();
    private readonly SemaphoreSlim operation = new(1,1);
    private NativeBackupCatalog catalog;
    public string Database { get; }
    public NativeBackupService(IConfiguration config,NativeRecoveryGate gate,ILogger<NativeBackupService> logger)
    {
        this.gate=gate; this.logger=logger;
        var builder=new SqlConnectionStringBuilder(config.GetConnectionString("DefaultConnection"));
        Database=builder.InitialCatalog;
        if(!Regex.IsMatch(Database,@"^[\p{L}\p{Nd}_-]{1,128}$")) throw new InvalidOperationException("Database name is not valid for native recovery.");
        targetIdentity=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(builder.DataSource.ToLowerInvariant()+"/"+Database.ToLowerInvariant())));
        builder.Pooling=false;builder.ConnectTimeout=15;builder.MultipleActiveResultSets=false;
        connection=builder.ConnectionString;
        builder.InitialCatalog="master";masterConnection=builder.ConnectionString;
        catalogFile=Path.Combine(gate.DirectoryPath,"catalog.json");keyFile=Path.Combine(gate.DirectoryPath,"recovery-key.json");
        catalog=File.Exists(catalogFile)?JsonSerializer.Deserialize<NativeBackupCatalog>(File.ReadAllText(catalogFile))??throw new InvalidDataException("Invalid backup catalog."):new();
        foreach(var job in catalog.Jobs.Where(j=>j.Status=="Running"))
        {
            job.Status="Uncertain";job.Message="API đã khởi động lại khi tác vụ đang chạy. Kiểm tra database trước khi thực hiện tiếp.";
            if(job.Kind=="Restore") gate.Hold();
        }
        Save();
    }
    public string IssueSession()
    {
        var token=NewSecret();sessions[Hash(token)]=DateTimeOffset.UtcNow.AddMinutes(30);return token;
    }
    public bool Authenticate(string token)
    {
        if(token.Length is < 32 or > 256) return false;
        var hash=Hash(token);
        if(sessions.TryGetValue(hash,out var expiry)) return expiry>DateTimeOffset.UtcNow;
        if(!File.Exists(keyFile)) return false;
        var key=JsonSerializer.Deserialize<RecoveryKey>(File.ReadAllText(keyFile));
        return key is not null && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(hash),Encoding.UTF8.GetBytes(key.Sha256));
    }
    public string CreateRecoveryKey(bool replace=false,string confirmation="")
    {
        lock(sync)
        {
            if(File.Exists(keyFile) && (!replace || confirmation!="THAY MA PHUC HOI")) throw new InvalidOperationException("Mã phục hồi đã được thiết lập. Xác nhận thay mã hiện có trước khi tạo mã mới.");
            var token=NewSecret();NativeRecoveryGate.SaveJson(keyFile,new RecoveryKey(Hash(token),DateTimeOffset.UtcNow));return token;
        }
    }
    public object State()
    {
        lock(sync) return new {
            database=Database, gate=gate.Snapshot, recoveryKeyConfigured=File.Exists(keyFile),
            backups=catalog.Backups.Where(Matches).OrderByDescending(b=>b.CreatedUtc).Select(b=>new { b.Id,b.Database,b.FileName,b.CreatedUtc,b.Kind,b.Status }).ToArray(),
            jobs=catalog.Jobs.Where(j=>j.TargetIdentity==targetIdentity).OrderByDescending(j=>j.CreatedUtc).Take(20).ToArray()
        };
    }
    public NativeRestorePlan Prepare(Guid backupId)
    {
        lock(sync)
        {
            var backup=Find(backupId);
            var plan=new NativeRestorePlan(Guid.NewGuid(),backup.Id,Database,backup.CreatedUtc,DateTimeOffset.UtcNow.AddMinutes(5),"KHOI PHUC "+Database);
            plans[plan.Token]=plan;return plan;
        }
    }
    public NativeBackupJob StartBackup(Guid commandId) => Start(commandId,"Backup",null,null);
    public NativeBackupJob StartRestore(NativeRestoreRequest request)
    {
        lock(sync)
        {
            var existing=catalog.Jobs.FirstOrDefault(j=>j.Id==request.CommandId);
            if(existing is not null)
            {
                if(existing.Kind!="Restore" || existing.BackupId!=request.BackupId || existing.TargetIdentity!=targetIdentity) throw new InvalidOperationException("Mã thao tác đã được dùng cho yêu cầu khác.");
                return existing;
            }
        }
        if(!request.AcceptReplace || request.Confirmation!="KHOI PHUC "+Database ||
            !plans.TryRemove(request.PlanToken,out var plan) || plan.BackupId!=request.BackupId || plan.ExpiresUtc<DateTimeOffset.UtcNow)
            throw new InvalidOperationException("Xác nhận khôi phục không hợp lệ hoặc đã hết hạn. Xem trước và xác nhận lại.");
        return Start(request.CommandId,"Restore",request.BackupId,request);
    }
    private NativeBackupJob Start(Guid commandId,string kind,Guid? backupId,NativeRestoreRequest? request)
    {
        if(commandId==Guid.Empty) throw new InvalidOperationException("Thiếu mã thao tác.");
        lock(sync)
        {
            var existing=catalog.Jobs.FirstOrDefault(j=>j.Id==commandId);
            if(existing is not null)
            {
                if(existing.Kind!=kind || existing.TargetIdentity!=targetIdentity) throw new InvalidOperationException("Mã thao tác đã được dùng.");
                return existing;
            }
            if(backupId is not null) _=Find(backupId.Value);
            if(!operation.Wait(0)) throw new InvalidOperationException("Đang có tác vụ sao lưu hoặc khôi phục. Theo dõi tác vụ hiện tại, không gửi lại yêu cầu mới.");
            var job=new NativeBackupJob { Id=commandId,Kind=kind,BackupId=backupId,Database=Database,TargetIdentity=targetIdentity,CreatedUtc=DateTimeOffset.UtcNow,Status="Running",Message="Đã tiếp nhận tác vụ." };
            catalog.Jobs.Add(job);
            try { Save(); } catch { catalog.Jobs.Remove(job);operation.Release();throw; }
            _=Task.Run(()=>ExecuteJob(job,request));return job;
        }
    }
    public NativeBackupJob Job(Guid id)
    {
        lock(sync) return catalog.Jobs.SingleOrDefault(j=>j.Id==id && j.TargetIdentity==targetIdentity)??throw new InvalidOperationException("Không tìm thấy tác vụ.");
    }
    private async Task ExecuteJob(NativeBackupJob job,NativeRestoreRequest? request)
    {
        bool restoreIssued=false;
        try
        {
            if(job.Kind=="Backup")
            {
                var backup=await CreateBackup("Manual");lock(sync)job.BackupId=backup.Id;
                Update(job,"Succeeded","Đã tạo bản BAK trên máy chủ. File đính kèm được lưu riêng.");
            }
            else
            {
                NativeBackupEntry backup;lock(sync)backup=Find(job.BackupId!.Value);
                Update(job,"Running","Đang tạm dừng thao tác và chờ các yêu cầu đang chạy hoàn tất...");
                await gate.PauseAndDrainAsync();
                if(await CanReadDatabase())
                {
                    Update(job,"Running","Đang tạo bản dự phòng trước khi khôi phục...");
                    var safety=await CreateBackup("BeforeRestore");lock(sync){job.SafetyBackupId=safety.Id;Save();}
                }
                else if(request?.AllowWithoutSafety!=true) throw new InvalidOperationException("Không đọc được database để tạo bản dự phòng. Chỉ bỏ qua bước này khi đã xác nhận chế độ database hỏng.");
                SqlConnection.ClearAllPools();
                Update(job,"Running","Đang phục hồi BAK. Không tắt ứng dụng hoặc gửi yêu cầu lần nữa.");
                await using(var sql=new SqlConnection(masterConnection))
                {
                    await sql.OpenAsync();await using var cmd=sql.CreateCommand();cmd.CommandTimeout=600;
                    // REPLACE is permitted only for a catalog entry bound to this exact configured
                    // server/database, after the preview token and typed overwrite confirmation.
                    // It is also required to roll back a FULL-recovery database whose tail log is unavailable.
                    cmd.CommandText="RESTORE DATABASE "+Quote(Database)+" FROM DISK=@path WITH REPLACE,RECOVERY;";
                    cmd.Parameters.Add("@path",SqlDbType.NVarChar,4000).Value=backup.SqlPath;
                    restoreIssued=true;await cmd.ExecuteNonQueryAsync();
                }
                var verification=await VerifyDatabase();
                if(!verification.Online || verification.Tables==0) throw new InvalidOperationException("Chưa xác minh được database sau khôi phục.");
                gate.RestoreVerified();
                Update(job,"Succeeded","Khôi phục thành công. Đăng nhập lại; tác vụ gửi thư và phát hành tự động đang tạm dừng để quản trị viên kiểm tra.");
            }
        }
        catch(Exception error)
        {
            logger.LogError(error,"Native backup job {Id} failed at {Kind}",job.Id,job.Kind);
            if(job.Kind=="Restore") gate.Hold();
            Update(job,restoreIssued?"Uncertain":"Failed",(restoreIssued?"Chưa xác nhận được kết quả khôi phục. ":"")+SafeMessage(error)+ (job.Kind=="Restore"?" Hệ thống đang tạm dừng; dùng chức năng kiểm tra và mở lại.":""));
        }
        finally { operation.Release(); }
    }
    private async Task<NativeBackupEntry> CreateBackup(string kind)
    {
        await using var sql=new SqlConnection(connection);await sql.OpenAsync();
        await using var location=sql.CreateCommand();location.CommandText="SELECT CONVERT(nvarchar(4000),SERVERPROPERTY('InstanceDefaultBackupPath'));";
        var directory=Convert.ToString(await location.ExecuteScalarAsync());
        if(string.IsNullOrWhiteSpace(directory)) throw new InvalidOperationException("SQL Server không cung cấp thư mục sao lưu.");
        var id=Guid.NewGuid();var name=Database+"_huit_"+id.ToString("N")+".bak";
        var path=directory.TrimEnd('\\','/')+(directory.Contains('\\')?"\\":"/")+name;
        var entry=new NativeBackupEntry(id,Database,targetIdentity,name,path,DateTimeOffset.UtcNow,kind,"Creating");
        lock(sync){catalog.Backups.Add(entry);Save();}
        try
        {
            await using var cmd=sql.CreateCommand();cmd.CommandTimeout=300;
            cmd.CommandText="IF DB_NAME()<>@database THROW 51000,'Wrong backup target.',1; BACKUP DATABASE "+Quote(Database)+" TO DISK=@path WITH COPY_ONLY,CHECKSUM,NOFORMAT,NOINIT;";
            cmd.Parameters.Add("@database",SqlDbType.NVarChar,128).Value=Database;cmd.Parameters.Add("@path",SqlDbType.NVarChar,4000).Value=path;
            await cmd.ExecuteNonQueryAsync();
            lock(sync){entry=entry with { Status="Ready" };catalog.Backups[catalog.Backups.FindIndex(b=>b.Id==id)]=entry;Save();}
            return entry;
        }
        catch { lock(sync){catalog.Backups[catalog.Backups.FindIndex(b=>b.Id==id)]=entry with { Status="Failed" };Save();}throw; }
    }
    private bool Matches(NativeBackupEntry entry) => entry.Database==Database && entry.TargetIdentity==targetIdentity;
    private NativeBackupEntry Find(Guid id)
    {
        var entry=catalog.Backups.SingleOrDefault(b=>b.Id==id && Matches(b) && b.Status=="Ready")??throw new InvalidOperationException("Bản sao lưu không hợp lệ hoặc không thuộc database đang cấu hình.");
        if(entry.FileName!=Database+"_huit_"+id.ToString("N")+".bak" || !entry.SqlPath.EndsWith(entry.FileName,StringComparison.Ordinal)) throw new InvalidDataException("Backup path validation failed.");
        return entry;
    }
    public async Task<NativeDatabaseVerification> VerifyDatabase()
    {
        await using var sql=new SqlConnection(connection);await sql.OpenAsync();await using var cmd=sql.CreateCommand();cmd.CommandTimeout=30;
        cmd.CommandText="SELECT CASE WHEN DATABASEPROPERTYEX(DB_NAME(),'Status')='ONLINE' THEN 1 ELSE 0 END,(SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0);";
        await using var reader=await cmd.ExecuteReaderAsync();await reader.ReadAsync();return new(reader.GetInt32(0)==1,reader.GetInt32(1));
    }
    private async Task<bool> CanReadDatabase()
    {
        try { var info=await VerifyDatabase();return info.Online; }
        catch(SqlException error) when(error.Errors.Cast<SqlError>().Any(e=>e.Number is 4060 or 945 or 926 or 942 or 927)) { return false; }
    }
    public async Task<object> Resume(bool automation,string confirmation)
    {
        if(confirmation!="MO LAI "+Database) throw new InvalidOperationException("Xác nhận mở lại không đúng database.");
        if(!await operation.WaitAsync(0)) throw new InvalidOperationException("Tác vụ vẫn đang chạy. Chờ kết quả trước khi mở lại.");
        try
        {
            var check=await VerifyDatabase();if(!check.Online || check.Tables==0) throw new InvalidOperationException("Database chưa sẵn sàng.");
            if(gate.Snapshot.Maintenance)gate.RestoreVerified();else gate.ResumeRequests();
            if(automation)gate.ResumeAutomation();return State();
        }
        finally { operation.Release(); }
    }
    private void Update(NativeBackupJob job,string status,string message)
    {
        lock(sync){job.Status=status;job.Message=message;job.UpdatedUtc=DateTimeOffset.UtcNow;Save();}
    }
    private void Save() => NativeRecoveryGate.SaveJson(catalogFile,catalog);
    private static string NewSecret() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    private static string Quote(string name) => "["+name.Replace("]","]]")+"]";
    private static string SafeMessage(Exception error) => error is SqlException sql?"SQL "+sql.Number+": "+sql.Message:error is InvalidOperationException?error.Message:"Không ghi được trạng thái tác vụ. Kiểm tra nhật ký máy chủ.";
}
public sealed record RecoveryKey(string Sha256,DateTimeOffset CreatedUtc);
public sealed record NativeBackupEntry(Guid Id,string Database,string TargetIdentity,string FileName,string SqlPath,DateTimeOffset CreatedUtc,string Kind,string Status);
public sealed record NativeRestorePlan(Guid Token,Guid BackupId,string Database,DateTimeOffset BackupCreatedUtc,DateTimeOffset ExpiresUtc,string Challenge);
public sealed record NativeRestoreRequest(Guid CommandId,Guid BackupId,Guid PlanToken,string Confirmation,bool AcceptReplace,bool AllowWithoutSafety);
public sealed record NativeDatabaseVerification(bool Online,int Tables);
public sealed class NativeBackupCatalog
{
    public List<NativeBackupEntry> Backups { get; set; }=[];
    public List<NativeBackupJob> Jobs { get; set; }=[];
}
public sealed class NativeBackupJob
{
    public Guid Id { get; set; }
    public string Database { get; set; }="";
    public string TargetIdentity { get; set; }="";
    public string Kind { get; set; }="";
    public string Status { get; set; }="";
    public string Message { get; set; }="";
    public Guid? BackupId { get; set; }
    public Guid? SafetyBackupId { get; set; }
    public DateTimeOffset CreatedUtc { get; set; }
    public DateTimeOffset? UpdatedUtc { get; set; }
}
