using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public sealed record RestoreTableReport(string Table, int InFile, int Missing, int Existing);
public sealed record RestoreReport(bool Applied, string SourceDatabase, DateTime CreatedUtc,
    List<RestoreTableReport> Tables, List<string> Warnings);

public sealed record FullRestoreTableReport(string Table, int InFile, int Inserted, int Updated, int Deleted, int Unchanged);
public sealed record FullRestoreReport(bool Applied, string SourceDatabase, DateTime CreatedUtc,
    List<FullRestoreTableReport> Tables, int TotalInserted, int TotalUpdated, int TotalDeleted,
    string? PreRestoreBackupPath, List<string> Warnings);

/// <summary>
/// Sao lưu: xuất mọi bảng dữ liệu (chỉ đọc) ra một tệp ZIP gồm manifest + một JSON mỗi bảng, có SHA-256.
/// Phục hồi bổ sung: chỉ BỔ SUNG những dòng còn thiếu (so khóa chính) trong một giao dịch; không ghi đè, không xóa.
/// Phục hồi toàn bộ: đưa toàn bộ cơ sở dữ liệu về trạng thái tại thời điểm sao lưu (xóa dòng mới tạo, cập nhật dòng bị sửa, thêm dòng bị xóa).
/// Tệp tải lên (thư mục Uploads) không nằm trong cơ sở dữ liệu nên được bảo toàn trên máy chủ.
/// </summary>
public sealed partial class DatabaseBackupService(QLTapChiKhoaHocContext context, ILogger<DatabaseBackupService> logger)
{
    public const string Format = "huit-journal-backup-v1";
    private const long MaxEntryBytes = 200L * 1024 * 1024;
    private static readonly SemaphoreSlim Gate = new(1, 1);
    // Bảng tạm thời (mã OTP, hàng đợi email, đăng ký chờ xác nhận): phục hồi lại sẽ gây gửi lại email/mã cũ.
    private static readonly string[] Transient = ["outbox", "maxacnhanemail", "dangkychoxacnhan", "sysdiagrams", "__efmigrationshistory"];
    private static readonly Regex SafeName = new("^[A-Za-z0-9_]{1,128}$", RegexOptions.Compiled);

    private sealed record Col(string Name, string Type, bool Identity, bool Nullable);
    private sealed class Table(int id, string name)
    {
        public int Id { get; } = id;
        public string Name { get; } = name;
        public List<Col> Cols { get; } = new();
        public List<string> Pk { get; } = new();
        public HashSet<int> Parents { get; } = new();
        public List<string> Triggers { get; } = new();
    }

    private static InvalidOperationException Bad(string message) => new(message);
    private static string Q(string name) => "[" + name.Replace("]", "]]") + "]";
    private static string Full(Table t) => "[dbo]." + Q(t.Name);
    private static bool IsBackedUp(Table t) => !Transient.Any(x => t.Name.Contains(x, StringComparison.OrdinalIgnoreCase));

    public async Task ExportAsync(Stream output, CancellationToken ct)
    {
        await EnterAsync(ct);
        try
        {
            var conn = await OpenAsync(ct);
            var tables = (await LoadSchemaAsync(conn, ct)).Where(IsBackedUp).ToList();
            await ExportCoreAsync(conn, null, tables, output, ct);
            logger.LogInformation("Đã xuất bản sao lưu: {Count} bảng.", tables.Count);
        }
        finally { Gate.Release(); }
    }

    private static async Task ExportCoreAsync(SqlConnection conn, SqlTransaction? tx, List<Table> tables, Stream output, CancellationToken ct)
    {
        // Để đảm bảo tính nhất quán đa bảng và loại trừ triệt để tham chiếu mồ côi (orphan foreign keys)
        // khi có giao dịch ghi đồng thời cha/con:
        // Đọc các bảng theo thứ tự phụ thuộc NGƯỢC (bảng con đọc trước, bảng cha đọc sau).
        // Mọi khóa ngoại của dòng con đọc tại t1 đều được SQL Server bảo đảm khóa cha tương ứng tồn tại tại t2.
        var exportTables = OrderByDependency(tables).Reverse().ToList();

        SqlTransaction localTx = tx ?? (SqlTransaction)await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        try
        {
            using var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true);
            var infos = new List<object>();
            foreach (var t in exportTables)
            {
                Console.WriteLine($"[ExportCoreAsync] Exporting {t.Name}...");
                using var data = new MemoryStream();
                int rows = await WriteTableAsync(conn, localTx, t, data, ct);
                string hash = Convert.ToHexString(SHA256.HashData(data.ToArray()));
                data.Position = 0;
                using (var entry = zip.CreateEntry($"data/{t.Name}.json", CompressionLevel.Fastest).Open())
                    await data.CopyToAsync(entry, ct);
                infos.Add(new { name = t.Name, rows, sha256 = hash });
            }
            using var manifest = zip.CreateEntry("manifest.json", CompressionLevel.Fastest).Open();
            await JsonSerializer.SerializeAsync(manifest, new
            {
                format = Format,
                createdUtc = DateTime.UtcNow,
                database = conn.Database,
                tables = infos
            }, cancellationToken: ct);

            if (tx == null)
            {
                await localTx.CommitAsync(ct);
            }
        }
        catch
        {
            if (tx == null)
            {
                try { await localTx.RollbackAsync(CancellationToken.None); } catch (InvalidOperationException) { }
            }
            throw;
        }
        finally
        {
            if (tx == null)
            {
                await localTx.DisposeAsync();
            }
        }
    }

    /// <summary>apply=false chạy đúng logic phục hồi rồi hủy giao dịch, nên bản xem trước báo cả lỗi ràng buộc.</summary>
    public async Task<RestoreReport> RestoreAsync(Stream file, bool apply, CancellationToken ct)
    {
        await EnterAsync(ct);
        try
        {
            var (source, created, payload) = await ReadAndValidateBackupAsync(file, ct);

            var conn = await OpenAsync(ct);
            var schema = (await LoadSchemaAsync(conn, ct)).Where(IsBackedUp).ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);
            var warnings = new List<string>();
            foreach (var missing in payload.Keys.Where(k => !schema.ContainsKey(k)))
                warnings.Add($"Bảng {missing} có trong tệp nhưng không còn trong cơ sở dữ liệu nên bị bỏ qua.");

            var reports = new List<RestoreTableReport>();
            await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);
            try
            {
                foreach (var t in OrderByDependency(schema.Values.Where(t => payload.ContainsKey(t.Name))))
                {
                    try { reports.Add(await RestoreTableAsync(conn, tx, t, payload[t.Name], warnings, ct)); }
                    catch (SqlException ex) { throw Bad($"Bảng {t.Name}: {ex.Message}"); }
                    catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException or InvalidCastException or OverflowException)
                    { throw Bad($"Bảng {t.Name}: {ex.Message}"); }
                }
                if (apply) await tx.CommitAsync(ct); else await tx.RollbackAsync(ct);
            }
            catch
            {
                try { await tx.RollbackAsync(CancellationToken.None); } catch (InvalidOperationException) { }
                throw;
            }
            if (apply) logger.LogWarning("Đã phục hồi dữ liệu từ bản sao lưu: {Rows} dòng được bổ sung.", reports.Sum(r => r.Missing));
            return new RestoreReport(apply, source, created, reports, warnings);
        }
        finally { Gate.Release(); }
    }

    private sealed record TablePlan(
        Table Table,
        List<Col> Cols,
        List<JsonElement> RowsToInsert,
        List<JsonElement> RowsToUpdate,
        List<object[]> DbRowsToDelete,
        int UnchangedCount
    );

    private static async Task AcquireAppLockAsync(SqlConnection conn, string resource, int timeoutMs, CancellationToken ct)
    {
        using var cmd = new SqlCommand(@"
            DECLARE @res int;
            EXEC @res = sp_getapplock @Resource = @r, @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = @t;
            IF @res < 0 THROW 51000, 'Không thể chiếm khóa ứng dụng CSDL (sp_getapplock)', 1;", conn)
        {
            CommandTimeout = (timeoutMs / 1000) + 30
        };
        cmd.Parameters.AddWithValue("@r", resource);
        cmd.Parameters.AddWithValue("@t", timeoutMs);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task ReleaseAppLockAsync(SqlConnection conn, string resource)
    {
        try
        {
            if (conn.State == ConnectionState.Open)
            {
                using var cmd = new SqlCommand("EXEC sp_releaseapplock @Resource = @r, @LockOwner = 'Session';", conn) { CommandTimeout = 30 };
                cmd.Parameters.AddWithValue("@r", resource);
                await cmd.ExecuteNonQueryAsync(CancellationToken.None);
            }
        }
        catch
        {
            // Ignore on session termination/error
        }
    }

    /// <summary>
    /// Khôi phục toàn bộ: đưa cơ sở dữ liệu về đúng trạng thái bản sao lưu.
    /// - apply=false: Xem trước và tính toán chính xác số dòng sẽ Thêm, Sửa, Xóa mà không ghi dữ liệu.
    /// - apply=true: Tự động sao lưu snapshot trước khi khôi phục, sau đó thực hiện khôi phục trong một giao dịch.
    /// </summary>
    public async Task<FullRestoreReport> FullRestoreAsync(Stream file, bool apply, CancellationToken ct)
    {
        await EnterAsync(ct);
        SqlConnection? conn = null;
        bool appLockAcquired = false;
        try
        {
            var (source, created, payload) = await ReadAndValidateBackupAsync(file, ct);

            conn = await OpenAsync(ct);
            var allTables = (await LoadSchemaAsync(conn, ct)).Where(IsBackedUp).ToList();
            var schema = allTables.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);

            // Bắt buộc toàn bộ schema: tệp sao lưu phải chứa đủ tất cả các bảng không tạm thời
            var missingRequiredTables = allTables.Where(t => !payload.ContainsKey(t.Name)).Select(t => t.Name).ToList();
            if (missingRequiredTables.Count > 0)
                throw Bad($"Tệp sao lưu không đủ phạm vi bắt buộc để khôi phục toàn bộ. Thiếu dữ liệu các bảng: {string.Join(", ", missingRequiredTables)}.");

            var unknownTables = payload.Keys.Where(k => !schema.ContainsKey(k)).ToList();
            if (unknownTables.Count > 0)
                throw Bad($"Tệp sao lưu chứa các bảng không hợp lệ hoặc không thuộc sơ đồ cơ sở dữ liệu: {string.Join(", ", unknownTables)}.");

            // Parse và giữ JsonDocument sống trong suốt vòng đời của FullRestoreAsync
            var parsedDocs = new Dictionary<string, JsonDocument>(StringComparer.OrdinalIgnoreCase);
            try
            {
                // Tiền kiểm tra tính toàn vẹn Primary Key và Schema của TOÀN BỘ các bảng TRƯỚC BẤT KỲ thao tác ghi/xóa/snapshot nào:
                foreach (var t in allTables)
                {
                    var doc = JsonDocument.Parse(payload[t.Name]);
                    parsedDocs[t.Name] = doc;
                    if (doc.RootElement.ValueKind != JsonValueKind.Array)
                        throw Bad($"Dữ liệu bảng {t.Name} không phải danh sách (mảng JSON) hợp lệ.");

                    var fileRows = doc.RootElement.EnumerateArray().ToList();
                    if (fileRows.Count == 0) continue;

                    // 1. Kiểm tra khóa chính bắt buộc
                    if (t.Pk.Count > 0)
                    {
                        foreach (var pkCol in t.Pk)
                        {
                            if (!fileRows[0].TryGetProperty(pkCol, out _))
                                throw Bad($"Tệp sao lưu không hợp lệ: Bảng {t.Name} thiếu cột khóa chính '{pkCol}'. Khôi phục toàn bộ bị từ chối để bảo vệ toàn vẹn dữ liệu.");
                        }
                    }

                    // 2. Kiểm tra các cột bắt buộc (NOT NULL, không phải identity)
                    var requiredCols = t.Cols.Where(c => !c.Nullable && !c.Identity).ToList();
                    foreach (var reqCol in requiredCols)
                    {
                        if (!fileRows[0].TryGetProperty(reqCol.Name, out _))
                            throw Bad($"Tệp sao lưu không hợp lệ: Bảng {t.Name} thiếu cột bắt buộc '{reqCol.Name}'. Khôi phục toàn bộ bị từ chối để bảo vệ toàn vẹn dữ liệu.");
                    }

                    // 3. Kiểm tra từng dòng: không được thiếu hoặc null ở cột bắt buộc và không trùng lặp PK
                    var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    for (int rowIdx = 0; rowIdx < fileRows.Count; rowIdx++)
                    {
                        var r = fileRows[rowIdx];
                        foreach (var pkCol in t.Pk)
                        {
                            if (!r.TryGetProperty(pkCol, out var val) || val.ValueKind == JsonValueKind.Null || val.ValueKind == JsonValueKind.Undefined)
                                throw Bad($"Tệp sao lưu không hợp lệ: Bảng {t.Name} dòng {rowIdx + 1} chứa khóa chính '{pkCol}' mang giá trị null.");
                        }
                        foreach (var reqCol in requiredCols)
                        {
                            if (!r.TryGetProperty(reqCol.Name, out var val) || val.ValueKind == JsonValueKind.Null || val.ValueKind == JsonValueKind.Undefined)
                                throw Bad($"Tệp sao lưu không hợp lệ: Bảng {t.Name} dòng {rowIdx + 1} thiếu cột bắt buộc '{reqCol.Name}' hoặc mang giá trị null.");
                        }
                        if (t.Pk.Count > 0)
                        {
                            string pkKey = BuildPkKey(t.Pk, col => r.TryGetProperty(col, out var p) ? p.ToString() : null);
                            if (!seenKeys.Add(pkKey))
                                throw Bad($"Tệp sao lưu không hợp lệ: Bảng {t.Name} chứa khóa chính trùng lặp '{pkKey}'.");
                        }
                    }
                }

                var warnings = new List<string>
                {
                    "Tệp đính kèm bản thảo (PDF/Word trong thư mục Uploads) không nằm trong tệp sao lưu CSDL này nên được bảo toàn trên máy chủ.",
                    "Các bảng tạm thời (outbox, mã xác nhận email) được giữ nguyên để ngăn ngừa gửi thư lặp."
                };

                // Nếu apply=true: Chiếm khóa ứng dụng CSDL (sp_getapplock) bao trùm cả snapshot lẫn restore
                // để loại trừ khoảng trống ghi đồng thời giữa các tiến trình / instance khác.
                if (apply)
                {
                    await AcquireAppLockAsync(conn, "HuitJournal_FullRestore_Lock", timeoutMs: 30000, ct);
                    appLockAcquired = true;
                }

                // Khi apply=true, mở transaction ngay từ đầu để bao trùm cả quá trình tạo snapshot lẫn phục hồi dữ liệu.
                // Điều này bảo đảm không có khoảng trống (zero-gap) giữa pre-restore snapshot và restore transaction,
                // loại trừ hoàn toàn nguy cơ mất các bản ghi nghiệp vụ ghi đồng thời.
                await using var tx = apply ? (SqlTransaction)await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct) : null;
                string? preRestoreSnapshotPath = null;
                try
                {
                    if (apply)
                    {
                        try
                        {
                            string backupFolder = Path.Combine(AppContext.BaseDirectory, "PreRestoreBackups");
                            Directory.CreateDirectory(backupFolder);
                            preRestoreSnapshotPath = Path.Combine(backupFolder, $"PreRestore_{conn.Database}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.zip");
                            using (var preStream = File.Create(preRestoreSnapshotPath))
                            {
                                await ExportCoreAsync(conn, tx, allTables, preStream, ct);
                            }
                            warnings.Add($"Đã tạo bản sao lưu snapshot tự động trước khi khôi phục tại: {preRestoreSnapshotPath}");
                            Console.WriteLine($"[FullRestoreAsync] Snapshot created: {preRestoreSnapshotPath}");
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Tạo bản sao lưu snapshot tự động trước khi khôi phục thất bại: {Message}", ex.Message);
                            throw Bad($"Bắt buộc phải tạo bản sao lưu snapshot tự động trước khi khôi phục toàn bộ, nhưng quá trình tạo snapshot thất bại: {ex.Message}. Thao tác khôi phục đã bị hủy bỏ hoàn toàn để bảo vệ an toàn dữ liệu.");
                        }
                    }

                    // Phân tích đối chiếu dữ liệu cho tất cả các bảng (lập TablePlan)
                    var tablePlans = new Dictionary<string, TablePlan>(StringComparer.OrdinalIgnoreCase);
                    foreach (var t in allTables)
                    {
                        var doc = parsedDocs[t.Name];
                        var fileRows = doc.RootElement.EnumerateArray().ToList();
                        if (t.Pk.Count == 0)
                        {
                            warnings.Add($"Bảng {t.Name} không có khóa chính nên không thực hiện khôi phục.");
                            tablePlans[t.Name] = new TablePlan(t, new List<Col>(), new List<JsonElement>(), new List<JsonElement>(), new List<object[]>(), fileRows.Count);
                            continue;
                        }

                        var cols = t.Cols.Where(c => fileRows.Count == 0 || fileRows[0].TryGetProperty(c.Name, out _)).ToList();

                        // Đọc dữ liệu hiện có trong CSDL (dùng tx nếu apply=true)
                        string selectSql = $"SELECT {string.Join(",", cols.Select(c => Q(c.Name)))} FROM {Full(t)}";
                        var dbRowsByPk = new Dictionary<string, (object[] AllVals, object[] PkVals)>(StringComparer.OrdinalIgnoreCase);
                        using (var cmd = tx != null ? new SqlCommand(selectSql, conn, tx) { CommandTimeout = 300 } : new SqlCommand(selectSql, conn) { CommandTimeout = 300 })
                        using (var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct))
                        {
                            while (await reader.ReadAsync(ct))
                            {
                                var vals = new object[cols.Count];
                                reader.GetValues(vals);
                                var pkVals = new object[t.Pk.Count];
                                for (int pi = 0; pi < t.Pk.Count; pi++)
                                {
                                    int ci = cols.FindIndex(c => c.Name == t.Pk[pi]);
                                    pkVals[pi] = ci >= 0 ? vals[ci] : DBNull.Value;
                                }
                                string pkKey = BuildPkKey(t.Pk, col => {
                                    int idx = t.Pk.IndexOf(col);
                                    return idx >= 0 && pkVals[idx] != DBNull.Value ? pkVals[idx].ToString() : null;
                                });
                                dbRowsByPk[pkKey] = (vals, pkVals);
                            }
                        }

                        var rowsToInsert = new List<JsonElement>();
                        var rowsToUpdate = new List<JsonElement>();
                        int unchangedCount = 0;
                        var fileKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        foreach (var row in fileRows)
                        {
                            string pkKey = BuildPkKey(t.Pk, col => row.TryGetProperty(col, out var val) ? val.ToString() : null);
                            fileKeys.Add(pkKey);

                            if (dbRowsByPk.TryGetValue(pkKey, out var existing))
                            {
                                bool hasDiff = false;
                                for (int i = 0; i < cols.Count; i++)
                                {
                                    if (t.Pk.Contains(cols[i].Name)) continue;
                                    object fileVal = row.TryGetProperty(cols[i].Name, out var v) ? ToValue(v, cols[i].Type) : DBNull.Value;
                                    object dbVal = existing.AllVals[i];
                                    if (!AreValuesEqual(fileVal, dbVal))
                                    {
                                        hasDiff = true;
                                        break;
                                    }
                                }
                                if (hasDiff) rowsToUpdate.Add(row);
                                else unchangedCount++;
                            }
                            else
                            {
                                rowsToInsert.Add(row);
                            }
                        }

                        var dbRowsToDelete = new List<object[]>();
                        foreach (var kvp in dbRowsByPk)
                        {
                            if (!fileKeys.Contains(kvp.Key))
                            {
                                dbRowsToDelete.Add(kvp.Value.PkVals);
                            }
                        }

                        tablePlans[t.Name] = new TablePlan(t, cols, rowsToInsert, rowsToUpdate, dbRowsToDelete, unchangedCount);
                    }

                    var forwardTables = OrderByDependency(allTables).ToList();
                    var reverseTables = forwardTables.AsEnumerable().Reverse().ToList();

                    if (apply && tx != null)
                    {
                        await tx.SaveAsync("BeforeRestoreData", ct);
                        try
                        {
                            // =========================================================================
                            // BƯỚC 1: Thứ tự THUẬN (Cha trước, con sau) -> INSERT các dòng còn thiếu
                            // (Đảm bảo tất cả các cha từ file sao lưu đã có mặt trong CSDL)
                            // =========================================================================
                            foreach (var t in forwardTables)
                            {
                                if (!tablePlans.TryGetValue(t.Name, out var plan) || plan.RowsToInsert.Count == 0) continue;
                                Console.WriteLine($"[Restore Phase 1 INSERT] {t.Name}: {plan.RowsToInsert.Count} rows");

                                string triggers = string.Join(",", t.Triggers.Select(Q));
                                bool identity = plan.Cols.Any(c => c.Identity);
                                if (triggers.Length > 0) await ExecAsync(conn, tx, $"DISABLE TRIGGER {triggers} ON {Full(t)}", ct);
                                if (identity) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} ON", ct);

                                int batchSize = Math.Max(1, Math.Min(50, 2000 / Math.Max(1, plan.Cols.Count)));
                                for (int offset = 0; offset < plan.RowsToInsert.Count; offset += batchSize)
                                {
                                    var batch = plan.RowsToInsert.Skip(offset).Take(batchSize).ToList();
                                    var sb = new StringBuilder();
                                    var batchParams = new List<SqlParameter>();

                                    for (int r = 0; r < batch.Count; r++)
                                    {
                                        var rowParams = plan.Cols.Select((c, i) => CreateParam($"@p_{r}_{i}", c)).ToList();
                                        Assign(rowParams, plan.Cols, batch[r]);
                                        batchParams.AddRange(rowParams);
                                        sb.Append($"INSERT INTO {Full(t)} ({string.Join(",", plan.Cols.Select(c => Q(c.Name)))}) VALUES ({string.Join(",", rowParams.Select(p => p.ParameterName))}); ");
                                    }

                                    using var insertCmd = new SqlCommand(sb.ToString(), conn, tx) { CommandTimeout = 300 };
                                    insertCmd.Parameters.AddRange(batchParams.ToArray());
                                    await insertCmd.ExecuteNonQueryAsync(ct);
                                }

                                if (identity) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} OFF", ct);
                                if (triggers.Length > 0) await ExecAsync(conn, tx, $"ENABLE TRIGGER {triggers} ON {Full(t)}", ct);
                            }

                            // =========================================================================
                            // BƯỚC 2: Thứ tự THUẬN (Cha trước, con sau) -> UPDATE các dòng bị sửa đổi
                            // (Đảm bảo retained children được trỏ ngược về cha backup TRƯỚC KHI cha mới bị xóa)
                            // =========================================================================
                            foreach (var t in forwardTables)
                            {
                                if (!tablePlans.TryGetValue(t.Name, out var plan) || plan.RowsToUpdate.Count == 0) continue;
                                Console.WriteLine($"[Restore Phase 2 UPDATE] {t.Name}: {plan.RowsToUpdate.Count} rows");

                                var nonPkCols = plan.Cols.Where(c => !t.Pk.Contains(c.Name)).ToList();
                                if (nonPkCols.Count == 0) continue;

                                string triggers = string.Join(",", t.Triggers.Select(Q));
                                if (triggers.Length > 0) await ExecAsync(conn, tx, $"DISABLE TRIGGER {triggers} ON {Full(t)}", ct);

                                int updateBatchSize = 25;
                                for (int offset = 0; offset < plan.RowsToUpdate.Count; offset += updateBatchSize)
                                {
                                    var batch = plan.RowsToUpdate.Skip(offset).Take(updateBatchSize).ToList();
                                    var sb = new StringBuilder();
                                    var cmdParams = new List<SqlParameter>();
                                    for (int r = 0; r < batch.Count; r++)
                                    {
                                        var rowParams = plan.Cols.Select((c, i) => CreateParam($"@up_{r}_{i}", c)).ToList();
                                        Assign(rowParams, plan.Cols, batch[r]);
                                        cmdParams.AddRange(rowParams);
                                        string set = string.Join(",", nonPkCols.Select(c => $"{Q(c.Name)}=@up_{r}_{plan.Cols.IndexOf(c)}"));
                                        string where = string.Join(" AND ", t.Pk.Select(k => $"{Q(k)}=@up_{r}_{plan.Cols.FindIndex(c => c.Name == k)}"));
                                        sb.Append($"UPDATE {Full(t)} SET {set} WHERE {where}; ");
                                    }
                                    using var updateCmd = new SqlCommand(sb.ToString(), conn, tx) { CommandTimeout = 300 };
                                    updateCmd.Parameters.AddRange(cmdParams.ToArray());
                                    await updateCmd.ExecuteNonQueryAsync(ct);
                                }

                                if (triggers.Length > 0) await ExecAsync(conn, tx, $"ENABLE TRIGGER {triggers} ON {Full(t)}", ct);
                            }

                            // =========================================================================
                            // BƯỚC 3: Thứ tự NGƯỢC (Con trước, cha sau) -> DELETE các dòng mới sinh
                            // (Lúc này không còn con nào tham chiếu tới cha mới nữa, xóa an toàn)
                            // =========================================================================
                            foreach (var t in reverseTables)
                            {
                                if (!tablePlans.TryGetValue(t.Name, out var plan) || plan.DbRowsToDelete.Count == 0) continue;
                                Console.WriteLine($"[Restore Phase 3 DELETE] {t.Name}: {plan.DbRowsToDelete.Count} rows");

                                string triggers = string.Join(",", t.Triggers.Select(Q));
                                if (triggers.Length > 0) await ExecAsync(conn, tx, $"DISABLE TRIGGER {triggers} ON {Full(t)}", ct);

                                int batchSize = Math.Max(1, Math.Min(50, 2000 / Math.Max(1, t.Pk.Count)));
                                for (int offset = 0; offset < plan.DbRowsToDelete.Count; offset += batchSize)
                                {
                                    var batch = plan.DbRowsToDelete.Skip(offset).Take(batchSize).ToList();
                                    var delParams = new List<SqlParameter>();
                                    var orClauses = new List<string>();

                                    for (int r = 0; r < batch.Count; r++)
                                    {
                                        var pkVals = batch[r];
                                        var rowClauses = new List<string>();
                                        for (int i = 0; i < t.Pk.Count; i++)
                                        {
                                            var pkColDef = plan.Cols.First(c => c.Name == t.Pk[i]);
                                            var p = new SqlParameter($"@pk_{r}_{i}", ToDbType(pkColDef.Type)) { Value = pkVals[i] };
                                            delParams.Add(p);
                                            rowClauses.Add($"{Q(t.Pk[i])} = {p.ParameterName}");
                                        }
                                        orClauses.Add($"({string.Join(" AND ", rowClauses)})");
                                    }

                                    using var delCmd = new SqlCommand($"DELETE FROM {Full(t)} WHERE {string.Join(" OR ", orClauses)}", conn, tx) { CommandTimeout = 300 };
                                    delCmd.Parameters.AddRange(delParams.ToArray());
                                    await delCmd.ExecuteNonQueryAsync(ct);
                                }

                                if (triggers.Length > 0) await ExecAsync(conn, tx, $"ENABLE TRIGGER {triggers} ON {Full(t)}", ct);
                            }

                        }
                        catch (SqlException ex) when (ex.Number is 2601 or 2627)
                        {
                            using var state = new SqlCommand("SELECT XACT_STATE()", conn, tx);
                            if (Convert.ToInt32(await state.ExecuteScalarAsync(ct)) != 1) throw;
                            await tx.RollbackAsync("BeforeRestoreData", ct);
                            await RebuildValidatedSnapshotAsync(conn, tx, allTables, parsedDocs, ct);
                            warnings.Add("Xung đột khóa duy nhất đã được xử lý bằng nạp lại đầy đủ dữ liệu trong cùng giao dịch; các ràng buộc được kiểm tra trước khi hoàn tất.");
                        }

                        // =========================================================================
                        // BƯỚC 4: Đồng bộ RowVersion cho các liên kết quy trình học thuật
                        // =========================================================================
                        await SyncWorkflowRowVersionsAsync(conn, tx, ct);

                        await tx.CommitAsync(ct);
                    }

                    var reportList = allTables.Select(t =>
                    {
                        if (tablePlans.TryGetValue(t.Name, out var plan))
                        {
                            var doc = parsedDocs[t.Name];
                            int fileCount = doc.RootElement.EnumerateArray().Count();
                            return new FullRestoreTableReport(t.Name, fileCount, plan.RowsToInsert.Count, plan.RowsToUpdate.Count, plan.DbRowsToDelete.Count, plan.UnchangedCount);
                        }
                        return new FullRestoreTableReport(t.Name, 0, 0, 0, 0, 0);
                    }).ToList();

                    int totalInserted = reportList.Sum(r => r.Inserted);
                    int totalUpdated = reportList.Sum(r => r.Updated);
                    int totalDeleted = reportList.Sum(r => r.Deleted);

                    if (apply)
                    {
                        logger.LogWarning("Khôi phục toàn bộ hoàn tất: +{Ins} thêm, ~{Upd} sửa, -{Del} xóa.", totalInserted, totalUpdated, totalDeleted);
                    }

                    return new FullRestoreReport(apply, source, created, reportList, totalInserted, totalUpdated, totalDeleted, preRestoreSnapshotPath, warnings);
                }
                catch
                {
                    if (tx != null)
                    {
                        try { await tx.RollbackAsync(CancellationToken.None); } catch (InvalidOperationException) { }
                    }
                    throw;
                }
            }
            finally
            {
                foreach (var d in parsedDocs.Values) d.Dispose();
            }
        }
        finally
        {
            if (appLockAcquired && conn != null)
            {
                await ReleaseAppLockAsync(conn, "HuitJournal_FullRestore_Lock");
            }
            Gate.Release();
        }
    }

    private static string BuildPkKey(List<string> pkCols, Func<string, string?> getVal)
    {
        return string.Join("\0", pkCols.Select(c => (getVal(c) ?? "").Trim().ToLowerInvariant()));
    }

    private static bool AreValuesEqual(object? v1, object? v2)
    {
        if (v1 == null || v1 == DBNull.Value) return v2 == null || v2 == DBNull.Value;
        if (v2 == null || v2 == DBNull.Value) return false;
        if (v1 is byte[] b1 && v2 is byte[] b2) return b1.SequenceEqual(b2);
        if (v1 is DateTime dt1 && v2 is DateTime dt2) return Math.Abs((dt1 - dt2).TotalSeconds) < 1;
        if (v1 is DateTimeOffset dto1 && v2 is DateTimeOffset dto2) return Math.Abs((dto1 - dto2).TotalSeconds) < 1;
        return Equals(v1, v2) || string.Equals(v1.ToString(), v2.ToString(), StringComparison.Ordinal);
    }

    private static async Task SyncWorkflowRowVersionsAsync(SqlConnection conn, SqlTransaction tx, CancellationToken ct)
    {
        using var checkCmd = new SqlCommand("SELECT 1 FROM sys.tables WHERE name = 'JournalWorkflowRecord' AND schema_id = SCHEMA_ID('dbo')", conn, tx) { CommandTimeout = 60 };
        if (await checkCmd.ExecuteScalarAsync(ct) is null) return;

        // Đọc các bản ghi cần đồng bộ RowVersion vào bộ nhớ (không giữ open reader để tránh xung đột MARS)
        var allRecords = new List<(Guid Id, int? ArticleId, string Kind, string Payload)>();
        using (var readAllCmd = new SqlCommand(@"
            SELECT Id, ArticleId, Kind, Payload 
            FROM [dbo].[JournalWorkflowRecord]
            WHERE Kind IN ('ScreeningDossier', 'ReviewPreparation', 'InitialReviewProposal', 'ProofProduction', 'RereviewAssignmentPlan', 'SupplementalReviewPlan')
               OR Kind LIKE '%Command'", conn, tx) { CommandTimeout = 300 })
        using (var reader = await readAllCmd.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                allRecords.Add((
                    reader.GetGuid(0),
                    reader.IsDBNull(1) ? null : reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3)
                ));
            }
        }

        if (allRecords.Count == 0) return;

        // Helper đọc Live RowVersions của tất cả bản ghi hiện tại
        async Task<Dictionary<Guid, string>> FetchLiveRowVersionsAsync()
        {
            var dict = new Dictionary<Guid, string>();
            using var cmd = new SqlCommand("SELECT Id, CAST(RowVersion AS varbinary(8)) FROM [dbo].[JournalWorkflowRecord]", conn, tx) { CommandTimeout = 300 };
            using var rdr = await cmd.ExecuteReaderAsync(ct);
            while (await rdr.ReadAsync(ct))
            {
                dict[rdr.GetGuid(0)] = Convert.ToBase64String((byte[])rdr[1]);
            }
            return dict;
        }

        var pendingUpdates = new List<(Guid Id, string Payload)>();

        async Task FlushBatchUpdatesAsync()
        {
            if (pendingUpdates.Count == 0) return;
            int batchSize = 50;
            for (int offset = 0; offset < pendingUpdates.Count; offset += batchSize)
            {
                var batch = pendingUpdates.Skip(offset).Take(batchSize).ToList();
                var sb = new StringBuilder();
                var pars = new List<SqlParameter>();
                for (int i = 0; i < batch.Count; i++)
                {
                    sb.Append($"UPDATE [dbo].[JournalWorkflowRecord] SET Payload = @p_{i} WHERE Id = @id_{i}; ");
                    pars.Add(new SqlParameter($"@p_{i}", SqlDbType.NVarChar, -1) { Value = batch[i].Payload });
                    pars.Add(new SqlParameter($"@id_{i}", SqlDbType.UniqueIdentifier) { Value = batch[i].Id });
                }
                using var cmd = new SqlCommand(sb.ToString(), conn, tx) { CommandTimeout = 300 };
                cmd.Parameters.AddRange(pars.ToArray());
                await cmd.ExecuteNonQueryAsync(ct);
            }
            pendingUpdates.Clear();
        }

        // Bản đồ bài báo -> ScreeningDossier Id (bản ghi duyệt sơ duyệt)
        var dossiersByArticle = allRecords
            .Where(r => r.Kind == "ScreeningDossier" && r.ArticleId.HasValue)
            .GroupBy(r => r.ArticleId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Id).First().Id);

        // Bản đồ bài báo -> ReviewPreparation Id
        var prepsByArticle = allRecords
            .Where(r => r.Kind == "ReviewPreparation" && r.ArticleId.HasValue)
            .GroupBy(r => r.ArticleId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Id).First().Id);

        // Bản ghi nhận các cặp (oldBase64, newBase64) để đồng bộ chuỗi các command receipt
        var rebindVersionMap = new Dictionary<string, string>(StringComparer.Ordinal);
        var proposalHashChanges = new Dictionary<Guid, (string Old, string New)>();
        static string EvidenceHash(InitialReviewEvidence evidence) => Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evidence))));

        // =========================================================================
        // GIAI ĐOẠN 1: ReviewPreparation -> Đồng bộ ApprovalRevision từ ScreeningDossier
        // =========================================================================
        var liveVersions = await FetchLiveRowVersionsAsync();
        foreach (var r in allRecords.Where(x => x.Kind == "ReviewPreparation" && x.ArticleId.HasValue))
        {
            if (!dossiersByArticle.TryGetValue(r.ArticleId!.Value, out var dossierId)) continue;
            if (!liveVersions.TryGetValue(dossierId, out var newDossierVersion)) continue;

            using var doc = JsonDocument.Parse(r.Payload);
            var root = doc.RootElement;
            string? oldApprovalRevision = root.TryGetProperty("ApprovalRevision", out var ar) ? ar.GetString() : null;

            if (oldApprovalRevision != null && oldApprovalRevision != newDossierVersion)
            {
                rebindVersionMap[oldApprovalRevision] = newDossierVersion;
            }

            var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(r.Payload);
            if (dict != null)
            {
                dict["ApprovalRevision"] = newDossierVersion;
                string newPayload = JsonSerializer.Serialize(dict);
                pendingUpdates.Add((r.Id, newPayload));
            }
        }
        await FlushBatchUpdatesAsync();

        // =========================================================================
        // GIAI ĐOẠN 2: InitialReviewProposal -> Đồng bộ PreparationVersion & ApprovalVersion
        // =========================================================================
        liveVersions = await FetchLiveRowVersionsAsync();
        foreach (var r in allRecords.Where(x => x.Kind == "InitialReviewProposal"))
        {
            using var doc = JsonDocument.Parse(r.Payload);
            var root = doc.RootElement;
            if (!root.TryGetProperty("Evidence", out var ev)) continue;

            Guid? prepId = ev.TryGetProperty("PreparationId", out var pId) && pId.TryGetGuid(out var g) ? g : null;
            if (!prepId.HasValue && r.ArticleId.HasValue && prepsByArticle.TryGetValue(r.ArticleId.Value, out var mappedPrepId))
            {
                prepId = mappedPrepId;
            }

            Guid? dossierId = null;
            if (ev.TryGetProperty("LegacyRecoveryId", out var legId) && legId.TryGetGuid(out var legG))
            {
                dossierId = legG;
            }
            else if (r.ArticleId.HasValue && dossiersByArticle.TryGetValue(r.ArticleId.Value, out var dId))
            {
                dossierId = dId;
            }

            string? newPrepVer = prepId.HasValue && liveVersions.TryGetValue(prepId.Value, out var pv) ? pv : null;
            string? newAppVer = dossierId.HasValue && liveVersions.TryGetValue(dossierId.Value, out var av) ? av : null;

            if (newPrepVer != null || newAppVer != null)
            {
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(r.Payload);
                if (dict != null && dict.TryGetValue("Evidence", out var evObj) && evObj is JsonElement evElem)
                {
                    var evDict = JsonSerializer.Deserialize<Dictionary<string, object>>(evElem.GetRawText()) ?? new();
                    if (newPrepVer != null)
                    {
                        if (evDict.TryGetValue("PreparationVersion", out var oldPv) && oldPv is string oldPvStr)
                            rebindVersionMap[oldPvStr] = newPrepVer;
                        evDict["PreparationVersion"] = newPrepVer;
                    }
                    if (newAppVer != null)
                    {
                        if (evDict.TryGetValue("ApprovalVersion", out var oldAv) && oldAv is string oldAvStr)
                            rebindVersionMap[oldAvStr] = newAppVer;
                        evDict["ApprovalVersion"] = newAppVer;
                    }
                    dict["Evidence"] = evDict;
                    // Only migrate a hash that already authenticates the stored evidence.
                    // Do not turn genuinely stale or altered evidence into current evidence.
                    string? oldHash = root.TryGetProperty("BasisHash", out var bh) ? bh.GetString() : null;
                    var oldEvidence = JsonSerializer.Deserialize<InitialReviewEvidence>(ev.GetRawText());
                    if (oldEvidence != null && oldHash == EvidenceHash(oldEvidence))
                    {
                        var newEvidence = JsonSerializer.Deserialize<InitialReviewEvidence>(JsonSerializer.Serialize(evDict))!;
                        string newHash = EvidenceHash(newEvidence);
                        dict["BasisHash"] = newHash;
                        proposalHashChanges[r.Id] = (oldHash!, newHash);
                    }
                    string newPayload = JsonSerializer.Serialize(dict);
                    pendingUpdates.Add((r.Id, newPayload));
                }
            }
        }
        await FlushBatchUpdatesAsync();

        // =========================================================================
        // GIAI ĐOẠN 3: ProofProduction, RereviewAssignmentPlan, SupplementalReviewPlan
        // =========================================================================
        liveVersions = await FetchLiveRowVersionsAsync();

        // 3a. ProofProduction -> Đồng bộ DecisionVersion
        foreach (var r in allRecords.Where(x => x.Kind == "ProofProduction"))
        {
            using var doc = JsonDocument.Parse(r.Payload);
            var root = doc.RootElement;
            if (root.TryGetProperty("Basis", out var basis) &&
                basis.TryGetProperty("DecisionId", out var decIdProp) &&
                decIdProp.TryGetGuid(out var decisionId) &&
                liveVersions.TryGetValue(decisionId, out var newDecVersion))
            {
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(r.Payload);
                if (dict != null && dict.TryGetValue("Basis", out var basisObj) && basisObj is JsonElement basisElem)
                {
                    var basisDict = JsonSerializer.Deserialize<Dictionary<string, object>>(basisElem.GetRawText()) ?? new();
                    if (basisDict.TryGetValue("DecisionVersion", out var oldDv) && oldDv is string oldDvStr)
                        rebindVersionMap[oldDvStr] = newDecVersion;
                    basisDict["DecisionVersion"] = newDecVersion;
                    dict["Basis"] = basisDict;
                    string newPayload = JsonSerializer.Serialize(dict);
                    pendingUpdates.Add((r.Id, newPayload));
                }
            }
        }

        // 3b. RereviewAssignmentPlan -> Đồng bộ DecisionVersion & SubmissionVersion
        foreach (var r in allRecords.Where(x => x.Kind == "RereviewAssignmentPlan"))
        {
            using var doc = JsonDocument.Parse(r.Payload);
            var root = doc.RootElement;
            if (root.TryGetProperty("Package", out var pkg))
            {
                Guid? decId = pkg.TryGetProperty("DecisionId", out var dProp) && dProp.TryGetGuid(out var dg) ? dg : null;
                Guid? subId = pkg.TryGetProperty("SubmissionId", out var sProp) && sProp.TryGetGuid(out var sg) ? sg : null;

                string? newDecVer = decId.HasValue && liveVersions.TryGetValue(decId.Value, out var dv) ? dv : null;
                string? newSubVer = subId.HasValue && liveVersions.TryGetValue(subId.Value, out var sv) ? sv : null;

                if (newDecVer != null || newSubVer != null)
                {
                    var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(r.Payload);
                    if (dict != null)
                    {
                        if (newDecVer != null)
                        {
                            if (dict.TryGetValue("DecisionVersion", out var oldDv) && oldDv is string oldDvStr)
                                rebindVersionMap[oldDvStr] = newDecVer;
                            dict["DecisionVersion"] = newDecVer;
                        }
                        if (newSubVer != null)
                        {
                            if (dict.TryGetValue("SubmissionVersion", out var oldSv) && oldSv is string oldSvStr)
                                rebindVersionMap[oldSvStr] = newSubVer;
                            dict["SubmissionVersion"] = newSubVer;
                        }
                        string newPayload = JsonSerializer.Serialize(dict);
                        pendingUpdates.Add((r.Id, newPayload));
                    }
                }
            }
        }

        // 3c. SupplementalReviewPlan -> Đồng bộ ParentVersion, PreparationVersion, ApprovalVersion
        foreach (var r in allRecords.Where(x => x.Kind == "SupplementalReviewPlan"))
        {
            using var doc = JsonDocument.Parse(r.Payload);
            var root = doc.RootElement;
            if (root.TryGetProperty("Basis", out var basis))
            {
                Guid? propId = basis.TryGetProperty("ProposalId", out var pProp) && pProp.TryGetGuid(out var pg) ? pg : null;
                Guid? dossierId = r.ArticleId.HasValue && dossiersByArticle.TryGetValue(r.ArticleId.Value, out var dId) ? dId : null;
                Guid? prepId = r.ArticleId.HasValue && prepsByArticle.TryGetValue(r.ArticleId.Value, out var prId) ? prId : null;

                string? newParentVer = propId.HasValue && liveVersions.TryGetValue(propId.Value, out var pv) ? pv : null;
                string? newAppVer = dossierId.HasValue && liveVersions.TryGetValue(dossierId.Value, out var av) ? av : null;
                string? newPrepVer = prepId.HasValue && liveVersions.TryGetValue(prepId.Value, out var prv) ? prv : null;

                if (newParentVer != null || newAppVer != null || newPrepVer != null)
                {
                    var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(r.Payload);
                    if (dict != null)
                    {
                        if (newParentVer != null)
                        {
                            if (dict.TryGetValue("ParentVersion", out var oldPv) && oldPv is string oldPvStr)
                                rebindVersionMap[oldPvStr] = newParentVer;
                            dict["ParentVersion"] = newParentVer;
                        }
                        if (dict.TryGetValue("Basis", out var basisObj) && basisObj is JsonElement basisElem)
                        {
                            var basisDict = JsonSerializer.Deserialize<Dictionary<string, object>>(basisElem.GetRawText()) ?? new();
                            if (propId.HasValue && proposalHashChanges.TryGetValue(propId.Value, out var change)
                                && basis.TryGetProperty("ProposalBasisHash", out var pinnedHash)
                                && pinnedHash.GetString() == change.Old)
                                basisDict["ProposalBasisHash"] = change.New;
                            if (newAppVer != null)
                            {
                                if (basisDict.TryGetValue("ApprovalVersion", out var oldAv) && oldAv is string oldAvStr)
                                    rebindVersionMap[oldAvStr] = newAppVer;
                                basisDict["ApprovalVersion"] = newAppVer;
                            }
                            if (newPrepVer != null)
                            {
                                if (basisDict.TryGetValue("PreparationVersion", out var oldPrv) && oldPrv is string oldPrvStr)
                                    rebindVersionMap[oldPrvStr] = newPrepVer;
                                basisDict["PreparationVersion"] = newPrepVer;
                            }
                            dict["Basis"] = basisDict;
                        }
                        string newPayload = JsonSerializer.Serialize(dict);
                        pendingUpdates.Add((r.Id, newPayload));
                    }
                }
            }
        }
        await FlushBatchUpdatesAsync();

        // =========================================================================
        // GIAI ĐOẠN 4: Đồng bộ các bản ghi lệnh (Command Receipts) nếu chứa chuỗi phiên bản cũ
        // =========================================================================
        if (rebindVersionMap.Count > 0)
        {
            var commandRecords = allRecords.Where(r => r.Kind.EndsWith("Command", StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var r in commandRecords)
            {
                string payload = r.Payload;
                bool modified = false;
                foreach (var (oldVer, newVer) in rebindVersionMap)
                {
                    if (payload.Contains(oldVer))
                    {
                        payload = payload.Replace(oldVer, newVer);
                        modified = true;
                    }
                }
                if (modified)
                {
                    pendingUpdates.Add((r.Id, payload));
                }
            }
            await FlushBatchUpdatesAsync();
        }
    }

    private static async Task<(string SourceDatabase, DateTime CreatedUtc, Dictionary<string, byte[]> Payload)> ReadAndValidateBackupAsync(Stream file, CancellationToken ct)
    {
        using var zip = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: true);
        var manifestEntry = zip.GetEntry("manifest.json") ?? throw Bad("Tệp này không phải bản sao lưu của hệ thống (thiếu manifest.json).");
        using var manifestStream = manifestEntry.Open();
        using var manifest = await JsonDocument.ParseAsync(manifestStream, cancellationToken: ct);
        var root = manifest.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("format", out var format) || format.GetString() != Format
            || !root.TryGetProperty("tables", out var tableList) || tableList.ValueKind != JsonValueKind.Array)
            throw Bad("Tệp sao lưu không đúng định dạng hoặc phiên bản không được hỗ trợ.");
        string source = root.TryGetProperty("database", out var db) ? db.GetString() ?? "" : "";
        DateTime created = root.TryGetProperty("createdUtc", out var cu) && cu.TryGetDateTime(out var parsed) ? parsed : default;

        var payload = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in tableList.EnumerateArray())
        {
            string name = item.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
            if (!SafeName.IsMatch(name)) throw Bad("Tệp sao lưu có tên bảng không hợp lệ.");
            var entry = zip.GetEntry($"data/{name}.json") ?? throw Bad($"Tệp sao lưu thiếu dữ liệu bảng {name}.");
            if (entry.Length > MaxEntryBytes) throw Bad($"Dữ liệu bảng {name} quá lớn.");
            using var s = entry.Open();
            using var ms = new MemoryStream();
            await s.CopyToAsync(ms, ct);
            byte[] bytes = ms.ToArray();
            string expected = item.TryGetProperty("sha256", out var h) ? h.GetString() ?? "" : "";
            if (!string.Equals(Convert.ToHexString(SHA256.HashData(bytes)), expected, StringComparison.OrdinalIgnoreCase))
                throw Bad($"Bảng {name} trong tệp bị hỏng hoặc đã bị chỉnh sửa (sai mã kiểm tra SHA-256). Không có gì được ghi.");
            payload[name] = bytes;
        }

        return (source, created, payload);
    }

    private static async Task<RestoreTableReport> RestoreTableAsync(SqlConnection conn, SqlTransaction tx, Table t, byte[] json,
        List<string> warnings, CancellationToken ct)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array) throw Bad("dữ liệu không phải mảng.");
        var rows = doc.RootElement.EnumerateArray().ToList();
        if (rows.Count == 0) return new(t.Name, 0, 0, 0);
        if (t.Pk.Count == 0) { warnings.Add($"Bảng {t.Name} không có khóa chính nên bị bỏ qua."); return new(t.Name, rows.Count, 0, rows.Count); }
        var cols = t.Cols.Where(c => rows[0].TryGetProperty(c.Name, out _)).ToList();
        if (t.Pk.Any(k => cols.All(c => c.Name != k)))
        { warnings.Add($"Bảng {t.Name}: tệp thiếu cột khóa chính nên bị bỏ qua."); return new(t.Name, rows.Count, 0, rows.Count); }

        var parameters = cols.Select((c, i) => new SqlParameter("@p" + i, ToDbType(c.Type))).ToList();
        string where = string.Join(" AND ", t.Pk.Select(k => $"{Q(k)}=@p{cols.FindIndex(c => c.Name == k)}"));
        using var exists = new SqlCommand($"SELECT 1 FROM {Full(t)} WHERE {where}", conn, tx) { CommandTimeout = 120 };
        foreach (var k in t.Pk) exists.Parameters.Add(parameters[cols.FindIndex(c => c.Name == k)]);

        var missing = new List<JsonElement>();
        foreach (var row in rows)
        {
            Assign(parameters, cols, row);
            if (await exists.ExecuteScalarAsync(ct) is null) missing.Add(row);
        }
        if (missing.Count > 0)
        {
            string triggers = string.Join(",", t.Triggers.Select(Q));
            bool identity = cols.Any(c => c.Identity);
            // Dữ liệu cũ vốn đã hợp lệ; trigger nghiệp vụ (kiểm tra chuyên môn, đổi NgayCapNhat) sẽ làm sai lệch bản phục hồi.
            if (triggers.Length > 0) await ExecAsync(conn, tx, $"DISABLE TRIGGER {triggers} ON {Full(t)}", ct);
            if (identity) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} ON", ct);
            using var insert = new SqlCommand($"INSERT INTO {Full(t)} ({string.Join(",", cols.Select(c => Q(c.Name)))}) VALUES ({string.Join(",", parameters.Select(p => p.ParameterName))})",
                conn, tx) { CommandTimeout = 120 };
            exists.Parameters.Clear();
            insert.Parameters.AddRange(parameters.ToArray());
            foreach (var row in missing) { Assign(parameters, cols, row); await insert.ExecuteNonQueryAsync(ct); }
            if (identity) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} OFF", ct);
            if (triggers.Length > 0) await ExecAsync(conn, tx, $"ENABLE TRIGGER {triggers} ON {Full(t)}", ct);
        }
        return new(t.Name, rows.Count, missing.Count, rows.Count - missing.Count);
    }

    private static void Assign(List<SqlParameter> parameters, List<Col> cols, JsonElement row)
    {
        for (int i = 0; i < cols.Count; i++)
            parameters[i].Value = row.TryGetProperty(cols[i].Name, out var v) ? ToValue(v, cols[i].Type) : DBNull.Value;
    }

    private static object ToValue(JsonElement v, string type)
    {
        if (v.ValueKind == JsonValueKind.Null) return DBNull.Value;
        return type switch
        {
            "int" => v.GetInt32(),
            "bigint" => v.GetInt64(),
            "smallint" => v.GetInt16(),
            "tinyint" => v.GetByte(),
            "bit" => v.GetBoolean(),
            "decimal" or "numeric" or "money" or "smallmoney" => v.GetDecimal(),
            "float" => v.GetDouble(),
            "real" => (float)v.GetDouble(),
            "date" or "datetime" or "datetime2" or "smalldatetime" => DateTime.Parse(v.GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            "datetimeoffset" => DateTimeOffset.Parse(v.GetString()!, CultureInfo.InvariantCulture),
            "time" => TimeSpan.Parse(v.GetString()!, CultureInfo.InvariantCulture),
            "uniqueidentifier" => v.GetGuid(),
            "varbinary" or "binary" or "image" => v.GetBytesFromBase64(),
            _ => v.GetString()!
        };
    }

    private static SqlParameter CreateParam(string name, Col c)
    {
        var p = new SqlParameter(name, ToDbType(c.Type));
        if (c.Type is "nvarchar" or "varchar" or "varbinary" or "text" or "ntext" or "image")
            p.Size = -1;
        return p;
    }

    private static SqlDbType ToDbType(string type) => type switch
    {
        "int" => SqlDbType.Int, "bigint" => SqlDbType.BigInt, "smallint" => SqlDbType.SmallInt, "tinyint" => SqlDbType.TinyInt,
        "bit" => SqlDbType.Bit, "decimal" or "numeric" => SqlDbType.Decimal, "money" => SqlDbType.Money, "smallmoney" => SqlDbType.SmallMoney,
        "float" => SqlDbType.Float, "real" => SqlDbType.Real, "date" => SqlDbType.Date, "datetime" => SqlDbType.DateTime,
        "datetime2" => SqlDbType.DateTime2, "smalldatetime" => SqlDbType.SmallDateTime, "datetimeoffset" => SqlDbType.DateTimeOffset,
        "time" => SqlDbType.Time, "uniqueidentifier" => SqlDbType.UniqueIdentifier, "varbinary" => SqlDbType.VarBinary,
        "binary" => SqlDbType.Binary, "image" => SqlDbType.Image, "char" => SqlDbType.Char, "varchar" => SqlDbType.VarChar,
        "nchar" => SqlDbType.NChar, "nvarchar" => SqlDbType.NVarChar, "text" => SqlDbType.Text, "ntext" => SqlDbType.NText,
        "xml" => SqlDbType.Xml,
        _ => throw Bad($"Kiểu dữ liệu {type} chưa được hỗ trợ.")
    };

    private static async Task<int> WriteTableAsync(SqlConnection conn, SqlTransaction? tx, Table t, Stream target, CancellationToken ct)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        string order = t.Pk.Count > 0 ? " ORDER BY " + string.Join(",", t.Pk.Select(Q)) : "";
        using var cmd = tx != null
            ? new SqlCommand($"SELECT {string.Join(",", t.Cols.Select(c => Q(c.Name)))} FROM {Full(t)} WITH (HOLDLOCK){order}", conn, tx) { CommandTimeout = 300 }
            : new SqlCommand($"SELECT {string.Join(",", t.Cols.Select(c => Q(c.Name)))} FROM {Full(t)} WITH (HOLDLOCK){order}", conn) { CommandTimeout = 300 };
        using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct);
        await using var w = new Utf8JsonWriter(target);
        w.WriteStartArray();
        int count = 0;
        while (await reader.ReadAsync(ct))
        {
            w.WriteStartObject();
            for (int i = 0; i < t.Cols.Count; i++)
            {
                w.WritePropertyName(t.Cols[i].Name);
                WriteValue(w, reader.GetValue(i));
            }
            w.WriteEndObject();
            count++;
        }
        w.WriteEndArray();
        await w.FlushAsync(ct);
        Console.WriteLine($"[WriteTableAsync] {t.Name}: {count} rows in {sw.ElapsedMilliseconds} ms");
        return count;
    }

    private static void WriteValue(Utf8JsonWriter w, object v)
    {
        switch (v)
        {
            case DBNull: w.WriteNullValue(); break;
            case bool b: w.WriteBooleanValue(b); break;
            case byte x: w.WriteNumberValue(x); break;
            case short x: w.WriteNumberValue(x); break;
            case int x: w.WriteNumberValue(x); break;
            case long x: w.WriteNumberValue(x); break;
            case decimal x: w.WriteNumberValue(x); break;
            case double x: w.WriteNumberValue(x); break;
            case float x: w.WriteNumberValue(x); break;
            case DateTime x: w.WriteStringValue(x.ToString("o", CultureInfo.InvariantCulture)); break;
            case DateTimeOffset x: w.WriteStringValue(x.ToString("o", CultureInfo.InvariantCulture)); break;
            case TimeSpan x: w.WriteStringValue(x.ToString("c", CultureInfo.InvariantCulture)); break;
            case Guid x: w.WriteStringValue(x); break;
            case byte[] x: w.WriteBase64StringValue(x); break;
            default: w.WriteStringValue(Convert.ToString(v, CultureInfo.InvariantCulture)); break;
        }
    }

    private static IEnumerable<Table> OrderByDependency(IEnumerable<Table> input)
    {
        var pending = input.ToList();
        var ids = pending.Select(t => t.Id).ToHashSet();
        var done = new HashSet<int>();
        while (pending.Count > 0)
        {
            // Bảng cha trước; vòng phụ thuộc/tự tham chiếu thì lấy phần còn lại theo tên (ràng buộc sẽ báo lỗi rõ nếu sai).
            var ready = pending.Where(t => t.Parents.All(p => p == t.Id || done.Contains(p) || !ids.Contains(p))).ToList();
            if (ready.Count == 0) ready = pending.ToList();
            foreach (var t in ready.OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)) { yield return t; done.Add(t.Id); pending.Remove(t); }
        }
    }

    private static async Task EnterAsync(CancellationToken ct)
    {
        if (!await Gate.WaitAsync(0, ct)) throw Bad("Đang có một thao tác sao lưu/phục hồi khác. Hãy thử lại sau ít phút.");
    }

    private async Task<SqlConnection> OpenAsync(CancellationToken ct)
    {
        if (context.Database.GetDbConnection() is not SqlConnection conn) throw Bad("Chỉ hỗ trợ cơ sở dữ liệu SQL Server.");
        if (conn.State != ConnectionState.Open) await conn.OpenAsync(ct);
        return conn;
    }

    private static async Task<List<object[]>> QueryAsync(SqlConnection conn, string sql, CancellationToken ct)
    {
        using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 120 };
        using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct);
        var rows = new List<object[]>();
        while (await reader.ReadAsync(ct)) { var row = new object[reader.FieldCount]; reader.GetValues(row); rows.Add(row); }
        return rows;
    }

    private static async Task ExecAsync(SqlConnection conn, SqlTransaction tx, string sql, CancellationToken ct)
    {
        using var cmd = new SqlCommand(sql, conn, tx) { CommandTimeout = 300 };
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<List<Table>> LoadSchemaAsync(SqlConnection conn, CancellationToken ct)
    {
        var tables = (await QueryAsync(conn, "SELECT object_id, name FROM sys.tables WHERE is_ms_shipped = 0 AND SCHEMA_NAME(schema_id) = 'dbo'", ct))
            .ToDictionary(r => (int)r[0], r => new Table((int)r[0], (string)r[1]));
        // Cột tính toán và rowversion do SQL Server tự sinh nên không sao lưu.
        foreach (var r in await QueryAsync(conn, @"SELECT c.object_id, c.name, ty.name, c.is_identity, c.is_nullable FROM sys.columns c
            JOIN sys.types ty ON ty.user_type_id = c.user_type_id
            WHERE c.is_computed = 0 AND ty.name <> 'timestamp' ORDER BY c.object_id, c.column_id", ct))
            if (tables.TryGetValue((int)r[0], out var t)) t.Cols.Add(new((string)r[1], (string)r[2], (bool)r[3], (bool)r[4]));
        foreach (var r in await QueryAsync(conn, @"SELECT ic.object_id, c.name FROM sys.index_columns ic
            JOIN sys.indexes i ON i.object_id = ic.object_id AND i.index_id = ic.index_id
            JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
            WHERE i.is_primary_key = 1 ORDER BY ic.object_id, ic.key_ordinal", ct))
            if (tables.TryGetValue((int)r[0], out var t)) t.Pk.Add((string)r[1]);
        foreach (var r in await QueryAsync(conn, "SELECT parent_object_id, referenced_object_id FROM sys.foreign_keys", ct))
            if (tables.TryGetValue((int)r[0], out var t)) t.Parents.Add((int)r[1]);
        foreach (var r in await QueryAsync(conn, "SELECT parent_id, name FROM sys.triggers WHERE parent_class = 1 AND is_ms_shipped = 0 AND is_disabled = 0", ct))
            if (tables.TryGetValue((int)r[0], out var t)) t.Triggers.Add((string)r[1]);
        return tables.Values.Where(t => t.Cols.Count > 0).ToList();
    }
}
