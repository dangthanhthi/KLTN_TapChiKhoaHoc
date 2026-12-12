using System;
using System.IO;
using System.Text.Json;

namespace QL_TapChi_WinForms
{
    public static class AppConfig
    {
        public static string AppName => "TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ";
        public static string ShortName => "JST";
        public static string Version => "1.0.0 (KLCN-2026)";

        public static string[] ConnectionStrings { get; set; } = new[]
        {
            "Server=.;Database=QL_TapChi;Trusted_Connection=True;TrustServerCertificate=True;",
            "Server=localhost;Database=QL_TapChi;Trusted_Connection=True;TrustServerCertificate=True;"
        };
        public static string CurrentConnectionString { get; set; } = "Server=.;Database=QL_TapChi;Trusted_Connection=True;TrustServerCertificate=True;";

        // WinForms chỉ đọc và ghi qua Cloud API dùng chung với Web (https://kltn-tap-chi-khoa-hoc.vercel.app/)
        // API Base URL cấu hình cố định hoặc qua biến môi trường HUIT_JOURNAL_API_URL
        private static readonly Lazy<string> ConfiguredApiBaseUrl = new(LoadApiBaseUrl);
        public static string ApiBaseUrl => ConfiguredApiBaseUrl.Value;

        private static string LoadApiBaseUrl()
        {
            var raw = Environment.GetEnvironmentVariable("HUIT_JOURNAL_API_URL");
            if (string.IsNullOrWhiteSpace(raw))
            {
                var configPath = Path.Combine(AppContext.BaseDirectory, "desktop-settings.json");
                if (File.Exists(configPath))
                {
                    try
                    {
                        using var document = JsonDocument.Parse(File.ReadAllText(configPath));
                        raw = document.RootElement.GetProperty("ApiBaseUrl").GetString();
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException)
                    {
                        raw = "https://huit-journal-api.runasp.net";
                    }
                }
            }

            raw = string.IsNullOrWhiteSpace(raw) ? "https://huit-journal-api.runasp.net" : raw.Trim().TrimEnd('/');
            if (!Uri.TryCreate(raw, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback)) ||
                uri.AbsolutePath != "/" || !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment) || !string.IsNullOrEmpty(uri.UserInfo))
            {
                return "https://huit-journal-api.runasp.net";
            }
            return uri.GetLeftPart(UriPartial.Authority);
        }

        // Public journal website, used to open a published issue exactly as readers see it.
        // desktop-settings.json may set "PublicWebUrl"; otherwise the deployed Vercel site is used.
        private static readonly Lazy<string> ConfiguredPublicWebUrl = new(LoadPublicWebUrl);
        public static string PublicWebUrl => ConfiguredPublicWebUrl.Value;

        private static string LoadPublicWebUrl()
        {
            const string fallback = "https://kltn-tap-chi-khoa-hoc.vercel.app";
            try
            {
                var configPath = Path.Combine(AppContext.BaseDirectory, "desktop-settings.json");
                if (!File.Exists(configPath)) return fallback;
                using var document = JsonDocument.Parse(File.ReadAllText(configPath));
                if (!document.RootElement.TryGetProperty("PublicWebUrl", out var value)) return fallback;
                var raw = value.GetString()?.Trim().TrimEnd('/');
                return Uri.TryCreate(raw, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.IsLoopback)
                    ? uri.GetLeftPart(UriPartial.Authority) : fallback;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
            {
                return fallback;
            }
        }
    }
}
