using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace HuitJournal.Api.Services;

public sealed partial class DatabaseBackupService
{
    // A restored identity can own a UNIQUE value currently held by a replacement row.
    // Incremental INSERT/UPDATE cannot resolve this (or a swap of two UNIQUE values).
    // Retry only that case inside the same transaction, using the already validated snapshot.
    // PK/UNIQUE/CHECK constraints stay enforced. FK constraints are checked against the complete
    // target before commit; any bad reference, including one from an excluded table, rolls back.
    private static async Task RebuildValidatedSnapshotAsync(SqlConnection conn, SqlTransaction tx,
        List<Table> tables, Dictionary<string, JsonDocument> documents, CancellationToken ct)
    {
        if (tables.Any(t => t.Pk.Count == 0))
            throw Bad("Không thể giải quyết xung đột khóa duy nhất khi có bảng không có khóa chính.");
        var tableIds = tables.Select(t => t.Id).ToHashSet();
        var foreignKeys = new List<(string Schema, string Table, string Name, bool Untrusted)>();
        using (var cmd = new SqlCommand("""
            SELECT fk.parent_object_id, fk.referenced_object_id, OBJECT_SCHEMA_NAME(fk.parent_object_id),
                OBJECT_NAME(fk.parent_object_id), fk.name, fk.is_not_trusted
            FROM sys.foreign_keys fk WHERE fk.is_disabled=0
            """, conn, tx))
        using (var reader = await cmd.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct))
                if (tableIds.Contains(reader.GetInt32(0)) || tableIds.Contains(reader.GetInt32(1)))
                    foreignKeys.Add((reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetBoolean(5)));

        foreach (var t in tables)
        {
            // IDENTITY_INSERT is session state, not restored by ROLLBACK TO SAVEPOINT.
            if (t.Cols.Any(c => c.Identity)) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} OFF", ct);
            if (t.Triggers.Count > 0)
                await ExecAsync(conn, tx, $"DISABLE TRIGGER {string.Join(",", t.Triggers.Select(Q))} ON {Full(t)}", ct);
        }
        foreach (var fk in foreignKeys)
            await ExecAsync(conn, tx, $"ALTER TABLE {Q(fk.Schema)}.{Q(fk.Table)} NOCHECK CONSTRAINT {Q(fk.Name)}", ct);
        foreach (var t in OrderByDependency(tables).Reverse())
            await ExecAsync(conn, tx, $"DELETE FROM {Full(t)}", ct);

        foreach (var t in OrderByDependency(tables))
        {
            var rows = documents[t.Name].RootElement.EnumerateArray().ToList();
            if (rows.Count == 0) continue;
            var columns = t.Cols.Where(c => rows[0].TryGetProperty(c.Name, out _)).ToList();
            bool identity = columns.Any(c => c.Identity);
            if (identity) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} ON", ct);
            try
            {
                int batchSize = Math.Max(1, Math.Min(50, 2000 / Math.Max(1, columns.Count)));
                for (int offset = 0; offset < rows.Count; offset += batchSize)
                {
                    var sql = new StringBuilder();
                    using var insert = new SqlCommand { Connection = conn, Transaction = tx, CommandTimeout = 300 };
                    int count = Math.Min(batchSize, rows.Count - offset);
                    for (int n = 0; n < count; n++)
                    {
                        var parameters = columns.Select((c, i) => CreateParam($"@r{n}_{i}", c)).ToList();
                        Assign(parameters, columns, rows[offset+n]);
                        insert.Parameters.AddRange(parameters.ToArray());
                        sql.Append($"INSERT INTO {Full(t)} ({string.Join(",", columns.Select(c => Q(c.Name)))}) VALUES ({string.Join(",", parameters.Select(p => p.ParameterName))});");
                    }
                    insert.CommandText = sql.ToString();
                    await insert.ExecuteNonQueryAsync(ct);
                }
            }
            finally
            {
                if (identity) await ExecAsync(conn, tx, $"SET IDENTITY_INSERT {Full(t)} OFF", CancellationToken.None);
            }
        }

        // WITH CHECK validates even previously untrusted relationships. Restore the original
        // trust flag only after this validation, never leave a newly untrusted/disabled FK behind.
        foreach (var fk in foreignKeys)
        {
            string table = $"{Q(fk.Schema)}.{Q(fk.Table)}";
            await ExecAsync(conn, tx, $"ALTER TABLE {table} WITH CHECK CHECK CONSTRAINT {Q(fk.Name)}", ct);
            if (fk.Untrusted)
                await ExecAsync(conn, tx, $"ALTER TABLE {table} NOCHECK CONSTRAINT {Q(fk.Name)}; ALTER TABLE {table} WITH NOCHECK CHECK CONSTRAINT {Q(fk.Name)}", ct);
        }
        foreach (var t in tables.Where(t => t.Triggers.Count > 0))
            await ExecAsync(conn, tx, $"ENABLE TRIGGER {string.Join(",", t.Triggers.Select(Q))} ON {Full(t)}", ct);
    }
}
