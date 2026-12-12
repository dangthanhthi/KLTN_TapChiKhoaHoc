using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace QL_TapChi_WinForms.Services
{
    public sealed record RestoreTable(string Table, int InFile, int Missing, int Existing);

    public sealed record RestoreOutcome(bool Success, string Message, DateTime? CreatedUtc,
        IReadOnlyList<RestoreTable> Tables, IReadOnlyList<string> Warnings)
    {
        public int Missing => Tables.Sum(t => t.Missing);
    }

    public sealed record FullRestoreTable(string Table, int InFile, int Inserted, int Updated, int Deleted, int Unchanged);

    public sealed record FullRestoreOutcome(bool Success, string Message, string SourceDatabase, DateTime? CreatedUtc,
        IReadOnlyList<FullRestoreTable> Tables, int TotalInserted, int TotalUpdated, int TotalDeleted,
        string? PreRestoreBackupPath, IReadOnlyList<string> Warnings)
    {
        public int TotalChanges => TotalInserted + TotalUpdated + TotalDeleted;
    }

    // Sao lưu/phục hồi dữ liệu qua API (chỉ quản trị viên): bản sao lưu là file ZIP gồm JSON từng bảng.
    // Phục hồi chỉ bổ sung dòng còn thiếu; không ghi đè và không xóa dữ liệu đang có. file tải lên (Uploads) không thuộc bản sao lưu.
    public class BackupRestoreService
    {
        private const string ApiRoot = "/api/desktop-admin/backup";

        public static bool HasAuthorizedBackupApi()
        {
            // Nút "Sao lưu" nhanh trên bảng điều khiển chưa có thao tác riêng nên vẫn ẩn; chức năng nằm ở trang Sao lưu và phục hồi.
            return false;
        }

        private static string T(string vi, string en) => LanguageService.CurrentLanguage == "en" ? en : vi;

        public static async Task<(bool Success, string Message)> BackupDatabaseAsync(string backupFolder)
        {
            if (string.IsNullOrWhiteSpace(backupFolder))
                return (false, T("Vui lòng chọn thư mục lưu bản sao lưu.", "Please choose a folder for the backup."));
            string target;
            try
            {
                Directory.CreateDirectory(backupFolder);
                target = Path.Combine(backupFolder, $"HUIT_Journal_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                return (false, T("Không tạo được thư mục: ", "Cannot create the folder: ") + ex.Message);
            }

            if (!await JournalApiClient.DownloadFileAsync(ApiRoot + "/export", target))
            {
                TryDelete(target);
                return (false, T("Sao lưu không thành công: ", "Backup failed: ") + (JournalApiClient.LastError ?? "?"));
            }
            try
            {
                using var zip = ZipFile.OpenRead(target);
                int tables = zip.Entries.Count(e => e.FullName.StartsWith("data/", StringComparison.Ordinal));
                return (true, T($"Đã sao lưu {tables} bảng dữ liệu vào:\r\n{target}\r\n(Chưa gồm các file tải lên của bài báo.)",
                    $"Backed up {tables} tables to:\r\n{target}\r\n(Uploaded article files are not included.)"));
            }
            catch (InvalidDataException)
            {
                TryDelete(target);
                return (false, T("File sao lưu tải về không hợp lệ. Hãy thử lại.", "The downloaded backup is not valid. Please try again."));
            }
        }

        public static Task<RestoreOutcome> PreviewRestoreAsync(string backupFile) => RestoreAsync(backupFile, ApiRoot + "/restore/preview");

        public static Task<RestoreOutcome> ApplyRestoreAsync(string backupFile) => RestoreAsync(backupFile, ApiRoot + "/restore");

        public static Task<FullRestoreOutcome> PreviewFullRestoreAsync(string backupFile) => FullRestoreCoreAsync(backupFile, ApiRoot + "/full-restore/preview");

        public static Task<FullRestoreOutcome> ApplyFullRestoreAsync(string backupFile) => FullRestoreCoreAsync(backupFile, ApiRoot + "/full-restore");

        private static async Task<FullRestoreOutcome> FullRestoreCoreAsync(string backupFile, string path)
        {
            if (string.IsNullOrWhiteSpace(backupFile) || !File.Exists(backupFile))
                return FullFail(T("Vui lòng chọn file sao lưu (.zip) hợp lệ.", "Please choose a valid backup file (.zip)."));
            var json = await JournalApiClient.PostFormAsync(path, new Dictionary<string, string>(),
                new Dictionary<string, string> { ["file"] = backupFile });
            if (json is null) return FullFail(JournalApiClient.LastError ?? T("Không nhận được phản hồi từ máy chủ.", "No response from the server."));
            try
            {
                if (json.Value.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
                {
                    string msg = json.Value.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "";
                    return FullFail(string.IsNullOrWhiteSpace(msg) ? T("Thao tác khôi phục thất bại.", "Restore operation failed.") : msg);
                }
                var reportProp = json.Value.GetProperty("report");
                var report = JsonSerializer.Deserialize<FullReportDto>(reportProp.GetRawText(), new JsonSerializerOptions(JsonSerializerDefaults.Web));
                if (report is null) return FullFail(T("Phản hồi của máy chủ không hợp lệ.", "Invalid server response."));
                return new FullRestoreOutcome(true, "", report.SourceDatabase ?? "", report.CreatedUtc,
                    (report.Tables ?? new()).Select(t => new FullRestoreTable(t.Table, t.InFile, t.Inserted, t.Updated, t.Deleted, t.Unchanged)).ToList(),
                    report.TotalInserted, report.TotalUpdated, report.TotalDeleted,
                    report.PreRestoreBackupPath,
                    report.Warnings ?? new());
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                return FullFail(T("Phản hồi của máy chủ không hợp lệ: ", "Invalid server response: ") + ex.Message);
            }
        }

        private static FullRestoreOutcome FullFail(string message) => new(false, message, "", null, Array.Empty<FullRestoreTable>(), 0, 0, 0, null, Array.Empty<string>());

        private static async Task<RestoreOutcome> RestoreAsync(string backupFile, string path)
        {
            if (string.IsNullOrWhiteSpace(backupFile) || !File.Exists(backupFile))
                return Fail(T("Vui lòng chọn file sao lưu (.zip) hợp lệ.", "Please choose a valid backup file (.zip)."));
            var json = await JournalApiClient.PostFormAsync(path, new Dictionary<string, string>(),
                new Dictionary<string, string> { ["file"] = backupFile });
            if (json is null) return Fail(JournalApiClient.LastError ?? T("Không nhận được phản hồi từ máy chủ.", "No response from the server."));
            try
            {
                var report = JsonSerializer.Deserialize<ReportDto>(json.Value.GetProperty("report").GetRawText(), new JsonSerializerOptions(JsonSerializerDefaults.Web));
                if (report is null) return Fail(T("Phản hồi của máy chủ không hợp lệ.", "Invalid server response."));
                return new RestoreOutcome(true, "", report.CreatedUtc,
                    (report.Tables ?? new()).Select(t => new RestoreTable(t.Table, t.InFile, t.Missing, t.Existing)).ToList(),
                    report.Warnings ?? new());
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                return Fail(T("Phản hồi của máy chủ không hợp lệ.", "Invalid server response."));
            }
        }

        private static RestoreOutcome Fail(string message) => new(false, message, null, Array.Empty<RestoreTable>(), Array.Empty<string>());

        private static void TryDelete(string path)
        {
            try { File.Delete(path); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        private sealed class ReportDto
        {
            public DateTime? CreatedUtc { get; set; }
            public List<TableDto>? Tables { get; set; }
            public List<string>? Warnings { get; set; }
        }

        private sealed class TableDto
        {
            public string Table { get; set; } = "";
            public int InFile { get; set; }
            public int Missing { get; set; }
            public int Existing { get; set; }
        }

        private sealed class FullReportDto
        {
            public bool Applied { get; set; }
            public string? SourceDatabase { get; set; }
            public DateTime? CreatedUtc { get; set; }
            public List<FullTableDto>? Tables { get; set; }
            public int TotalInserted { get; set; }
            public int TotalUpdated { get; set; }
            public int TotalDeleted { get; set; }
            public string? PreRestoreBackupPath { get; set; }
            public List<string>? Warnings { get; set; }
        }

        private sealed class FullTableDto
        {
            public string Table { get; set; } = "";
            public int InFile { get; set; }
            public int Inserted { get; set; }
            public int Updated { get; set; }
            public int Deleted { get; set; }
            public int Unchanged { get; set; }
        }
    }
}
