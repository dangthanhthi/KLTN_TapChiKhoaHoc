using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using HuitJournal.Api.Data;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HuitJournal.Api.Services;

public sealed record IssueReleaseSchemaSnapshot(string StoreFingerprint,string ConstraintHash,string Definition,
    bool SupportedDefinition,bool Disabled,bool Trusted,long IssueCount,IReadOnlyList<string> AllowedStates,IReadOnlyList<string> MissingStates)
{
    public bool Ready=>SupportedDefinition&&!Disabled&&Trusted&&MissingStates.Count==0;
}

public static class IssueReleaseStorageSchema
{
    public const string ConstraintName="CHK_SoTapChi_TrangThai";
    public static readonly string[] RequiredStates=["Đang biên tập","Đã đóng","Chờ duyệt phát hành","Đã duyệt phát hành","Yêu cầu chỉnh sửa","Cần chỉnh sửa","Đã xuất bản","Đã phát hành"];
    private static string Hash(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    public static async Task<IssueReleaseSchemaSnapshot> Inspect(QLTapChiKhoaHocContext db,CancellationToken ct=default)
    {
        await db.Database.OpenConnectionAsync(ct);var connection=db.Database.GetDbConnection();
        await using var command=connection.CreateCommand();command.Transaction=db.Database.CurrentTransaction?.GetDbTransaction();
        command.CommandText="SELECT [definition],is_disabled,is_not_trusted FROM sys.check_constraints WHERE [name]=N'CHK_SoTapChi_TrangThai' AND parent_object_id=OBJECT_ID(N'dbo.SoTapChi');";
        string definition="";bool disabled=false,trusted=false;
        await using(var reader=await command.ExecuteReaderAsync(ct)){if(await reader.ReadAsync(ct)){definition=reader.GetString(0);disabled=reader.GetBoolean(1);trusted=!reader.GetBoolean(2);}}
        command.CommandText="SELECT COUNT_BIG(*) FROM dbo.SoTapChi;";long count=Convert.ToInt64(await command.ExecuteScalarAsync(ct));
        var literals=Regex.Matches(definition,@"N?'((?:''|[^'])*)'",RegexOptions.IgnoreCase).Select(m=>m.Groups[1].Value.Replace("''","'")).Distinct(StringComparer.Ordinal).ToArray();
        string remaining=Regex.Replace(definition,@"N?'((?:''|[^'])*)'","",RegexOptions.IgnoreCase);
        remaining=Regex.Replace(remaining,@"\[TrangThai\]|\bTrangThai\b|\bOR\b|\bIN\b","",RegexOptions.IgnoreCase);
        remaining=Regex.Replace(remaining,@"[\s(),=]","");
        bool supported=definition.Length>0&&remaining.Length==0&&literals.Length>0&&literals.All(s=>s.Length is >0 and <=50)
            &&new[]{"Đang biên tập","Đã xuất bản","Đã đóng"}.All(s=>literals.Contains(s,StringComparer.Ordinal));
        return new(Hash(connection.DataSource+"\n"+connection.Database),Hash(definition),definition,supported,disabled,trusted,count,literals,
            RequiredStates.Where(s=>!literals.Contains(s,StringComparer.Ordinal)).ToArray());
    }
    public static string UpgradeSql(IssueReleaseSchemaSnapshot before)
    {
        if(!before.SupportedDefinition||before.Disabled||!before.Trusted)throw new InvalidOperationException("Constraint is absent, disabled, untrusted or has an unsupported expression; manual schema review required.");
        var states=before.AllowedStates.Concat(RequiredStates).Distinct(StringComparer.Ordinal).Select(s=>"N'"+s.Replace("'","''")+"'");
        return "ALTER TABLE [dbo].[SoTapChi] DROP CONSTRAINT [CHK_SoTapChi_TrangThai];\nALTER TABLE [dbo].[SoTapChi] WITH CHECK ADD CONSTRAINT [CHK_SoTapChi_TrangThai] CHECK ([TrangThai] IN ("+string.Join(",",states)+"));\nALTER TABLE [dbo].[SoTapChi] CHECK CONSTRAINT [CHK_SoTapChi_TrangThai];";
    }
    public static async Task<IssueReleaseSchemaSnapshot> Apply(QLTapChiKhoaHocContext db,string expectedStore,string expectedConstraint,string backupDirectory,CancellationToken ct=default)
    {
        if(expectedStore.Length!=64||expectedConstraint.Length!=64)throw new ArgumentException("Expected schema fingerprints required.");
        await using var transaction=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        await WorkflowTools.LockAsync(db,"Journal:IssueComposition");
        var before=await Inspect(db,ct);
        if(before.StoreFingerprint!=expectedStore||before.ConstraintHash!=expectedConstraint)throw new InvalidOperationException("Database target or constraint changed; inspect again before applying.");
        if(before.Ready){await transaction.CommitAsync(ct);return before;}
        string sql=UpgradeSql(before);Directory.CreateDirectory(backupDirectory);
        string stem=Path.Combine(backupDirectory,"issue-release-status-"+DateTime.UtcNow.ToString("yyyyMMddTHHmmssfff")+"-"+Guid.NewGuid().ToString("N"));
        await File.WriteAllTextAsync(stem+".before.json",JsonSerializer.Serialize(before,new JsonSerializerOptions{WriteIndented=true}),ct);
        await File.WriteAllTextAsync(stem+".rollback.sql","SET XACT_ABORT ON;\nBEGIN TRY\nBEGIN TRANSACTION;\nALTER TABLE [dbo].[SoTapChi] DROP CONSTRAINT [CHK_SoTapChi_TrangThai];\nALTER TABLE [dbo].[SoTapChi] WITH CHECK ADD CONSTRAINT [CHK_SoTapChi_TrangThai] CHECK "+before.Definition+";\nCOMMIT TRANSACTION;\nEND TRY\nBEGIN CATCH\nIF XACT_STATE()<>0 ROLLBACK TRANSACTION;\nTHROW;\nEND CATCH;",ct);
        await db.Database.ExecuteSqlRawAsync(sql,ct);
        var after=await Inspect(db,ct);
        if(!after.Ready||after.IssueCount!=before.IssueCount)throw new InvalidOperationException("Post-migration readiness or issue-count check failed; transaction rolls back.");
        await transaction.CommitAsync(ct);
        await File.WriteAllTextAsync(stem+".after.json",JsonSerializer.Serialize(after,new JsonSerializerOptions{WriteIndented=true}),ct);
        return after;
    }
}

public sealed class IssueReleaseSchemaUpgrade(IServiceScopeFactory scopes,IConfiguration config,IWebHostEnvironment env,ILogger<IssueReleaseSchemaUpgrade> logger,NativeRecoveryGate? recoveryGate=null):IHostedService
{
    public async Task StartAsync(CancellationToken ct)
    {
        using var recoveryLease=recoveryGate?.TryEnter(automation:true);
        if(recoveryGate is not null && recoveryLease is null)return;
        if(!config.GetValue<bool>("Maintenance:UpgradeIssueReleaseStatus"))return;
        try{
            using var scope=scopes.CreateScope();var db=scope.ServiceProvider.GetRequiredService<QLTapChiKhoaHocContext>();
            var current=await IssueReleaseStorageSchema.Inspect(db,ct);
            if(current.Ready){logger.LogInformation("Issue release status schema is already ready; no changes.");return;}
            await IssueReleaseStorageSchema.Apply(db,config["Maintenance:ExpectedStoreFingerprint"]??"",config["Maintenance:ExpectedConstraintHash"]??"",Path.Combine(env.ContentRootPath,"App_Data","schema-backups"),ct);
            logger.LogInformation("Issue release status schema updated; row count preserved.");
        }catch(Exception e){logger.LogError("Issue release status schema update did not complete. Error type: {ErrorType}. Inspect storage readiness before retrying.",e.GetType().Name);}
    }
    public Task StopAsync(CancellationToken ct)=>Task.CompletedTask;
}
