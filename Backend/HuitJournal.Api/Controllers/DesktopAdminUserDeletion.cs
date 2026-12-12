using System.Data;
using System.Security.Claims;
using System.Text.Json;
using HuitJournal.Api.Models;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HuitJournal.Api.Controllers;

public partial class DesktopAdminController
{
    // Archive/status remain compatible with existing clients. Deletion is a separate operation.
    [HttpPost("users/{id:int}/delete")]
    public async Task<IActionResult> DeleteUnusedUser(int id, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int actor)) return Unauthorized();
        if (actor == id) return BadRequest(new { message = "Không thể xóa tài khoản đang đăng nhập của chính mình." });

        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        await WorkflowTools.LockAsync(_context, "Journal:UserDeletion");
        if (!await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai &&
                u.NguoiDungVaiTros.Any(v => v.VaiTro.TenVaiTro == "Quản trị hệ thống"), ct)) return Forbid();
        var user = await _context.NguoiDungs.SingleOrDefaultAsync(u => u.MaNguoiDung == id, ct);
        if (user == null) return NotFound(new { message = "Tài khoản không còn tồn tại. Hãy làm mới danh sách." });
        bool isAdmin = await _context.NguoiDungVaiTros.AnyAsync(v => v.MaNguoiDung == id && v.VaiTro.TenVaiTro == "Quản trị hệ thống", ct);
        if (isAdmin && user.TrangThai && await _context.NguoiDungs.CountAsync(u => u.TrangThai && u.NguoiDungVaiTros.Any(v => v.VaiTro.TenVaiTro == "Quản trị hệ thống"), ct) <= 1)
            return Conflict(new { message = "Không thể xóa quản trị viên cuối cùng." });

        // Check every physical FK, including nullable/SET NULL/CASCADE relations. Never let a
        // successful DELETE silently detach authors, erase applications, or remove academic history.
        var conn = (SqlConnection)_context.Database.GetDbConnection();
        var sqlTx = (SqlTransaction)tx.GetDbTransaction();
        var references = new List<(string Schema, string Table, string Column)>();
        using (var cmd = new SqlCommand("""
            SELECT OBJECT_SCHEMA_NAME(fkc.parent_object_id), OBJECT_NAME(fkc.parent_object_id), c.name
            FROM sys.foreign_key_columns fkc
            JOIN sys.columns c ON c.object_id=fkc.parent_object_id AND c.column_id=fkc.parent_column_id
            JOIN sys.columns rc ON rc.object_id=fkc.referenced_object_id AND rc.column_id=fkc.referenced_column_id
            WHERE fkc.referenced_object_id=OBJECT_ID(N'dbo.NguoiDung') AND rc.name=N'MaNguoiDung'
            """, conn, sqlTx))
        using (var reader = await cmd.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct)) references.Add((reader.GetString(0), reader.GetString(1), reader.GetString(2)));
        foreach (var item in references)
        {
            if (item.Schema == "dbo" && item.Table is "NguoiDung_VaiTro" or "NguoiDung_ChuyenMon") continue;
            static string Q(string name) => "[" + name.Replace("]", "]]") + "]";
            using var cmd = new SqlCommand($"SELECT TOP(1) 1 FROM {Q(item.Schema)}.{Q(item.Table)} WHERE {Q(item.Column)}=@id", conn, sqlTx);
            cmd.Parameters.AddWithValue("@id", id);
            if (await cmd.ExecuteScalarAsync(ct) != null) return UserHasHistory();
        }

        // Workflow payloads and emailed invitations can reference a person without a SQL FK.
        var records = await _context.WorkflowRecords.ToListAsync(ct);
        foreach (var record in records)
        {
            if (record.UserId == id && record.ArticleId == null && record.Kind is "AuthVersion" or "OrcidOAuth" or "OrcidLink") continue;
            if (record.UserId == id || PayloadReferencesUser(record.Payload, id, user.Email)) return UserHasHistory();
        }
        if (await _context.EmailOutboxes.AnyAsync(m => m.NguoiNhan == user.Email, ct)) return UserHasHistory();
        // Unlinked coauthors/proposed reviewers may be identified by email rather than account ID.
        if (await _context.DongTacGias.AnyAsync(d => d.Email == user.Email, ct) ||
            await _context.PhanBienDeXuats.AnyAsync(d => d.Email == user.Email, ct)) return UserHasHistory();

        _context.WorkflowRecords.RemoveRange(records.Where(r => r.UserId == id && r.ArticleId == null &&
            r.Kind is "AuthVersion" or "OrcidOAuth" or "OrcidLink"));
        _context.NguoiDungVaiTros.RemoveRange(_context.NguoiDungVaiTros.Where(v => v.MaNguoiDung == id));
        _context.NguoiDungChuyenMons.RemoveRange(_context.NguoiDungChuyenMons.Where(v => v.MaNguoiDung == id));
        _context.NguoiDungs.Remove(user);
        _context.WorkflowRecords.Add(new WorkflowRecord {
            Id = Guid.NewGuid(), Kind = "UserDeletion", State = "Completed", UserId = actor,
            Payload = JsonSerializer.Serialize(new { DeletedUserId = id, DeletedBy = actor, DeletedUtc = DateTime.UtcNow })
        });
        await _context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Ok(new { success = true, deleted = true, maNguoiDung = id, message = "Đã xóa tài khoản chưa phát sinh dữ liệu nghiệp vụ." });
    }

    private ConflictObjectResult UserHasHistory() => Conflict(new {
        message = "Tài khoản đã có bài báo, phản biện, thông báo hoặc lịch sử liên quan nên không thể xóa. Hãy dùng Khóa tài khoản để bảo toàn hồ sơ." });

    private static bool PayloadReferencesUser(string payload, int id, string email)
    {
        try
        {
            using var doc = JsonDocument.Parse(payload);
            return References(doc.RootElement, "");
        }
        catch (JsonException)
        {
            // An unreadable record must not be silently treated as proof that it has no reference.
            return true;
        }
        bool References(JsonElement value, string name)
        {
            if (value.ValueKind == JsonValueKind.Object) return value.EnumerateObject().Any(p => References(p.Value, p.Name));
            if (value.ValueKind == JsonValueKind.Array) return value.EnumerateArray().Any(v => References(v, name));
            if (value.ValueKind == JsonValueKind.String && string.Equals(value.GetString(), email, StringComparison.OrdinalIgnoreCase)) return true;
            string key = name.ToLowerInvariant();
            bool personField = new[] { "userid", "actorid", "editorid", "reviewerid", "authorid", "nguoidung", "nguoithuchien", "nguoiduyet", "tacgia", "phanbien" }.Any(key.Contains);
            return personField && int.TryParse(value.ToString(), out int referenced) && referenced == id;
        }
    }
}
