using System;
using System.IO;
using System.Text.Json;

namespace QL_TapChi_WinForms.Services
{
    public static class LoginAccountStorage
    {
        private static string? _cachedFilePath;

        public static string FilePath
        {
            get
            {
                if (_cachedFilePath != null) return _cachedFilePath;
                try
                {
                    string baseFile = Path.Combine(AppContext.BaseDirectory, "user-settings.json");
                    string probe = Path.Combine(AppContext.BaseDirectory, ".write_test_" + Guid.NewGuid().ToString("N"));
                    File.WriteAllText(probe, "1");
                    File.Delete(probe);
                    _cachedFilePath = baseFile;
                }
                catch
                {
                    string localDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "QL_TapChi_WinForms");
                    Directory.CreateDirectory(localDir);
                    _cachedFilePath = Path.Combine(localDir, "user-settings.json");
                }
                return _cachedFilePath;
            }
        }

        public static (bool Remember, string Account) Load()
        {
            try
            {
                string path = FilePath;
                if (!File.Exists(path)) return (false, "");

                string json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                bool rem = root.TryGetProperty("rememberAccount", out var r) && r.GetBoolean();
                string acc = root.TryGetProperty("savedAccount", out var a) ? (a.GetString() ?? "") : "";
                return (rem, rem ? acc.Trim() : "");
            }
            catch
            {
                return (false, "");
            }
        }

        public static void Save(bool remember, string account)
        {
            try
            {
                string path = FilePath;
                var payload = new
                {
                    rememberAccount = remember,
                    savedAccount = remember ? account.Trim() : "",
                    savedAt = DateTime.UtcNow.ToString("o")
                };
                string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch
            {
                // Bỏ qua lỗi I/O để không gián đoạn luồng làm việc
            }
        }

        public static void Clear()
        {
            try
            {
                string path = FilePath;
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch { }
        }
    }
}
