using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

/// <summary>Opens only a configured website. No manuscript or login data is sent by the desktop.</summary>
public static class SimilarityCheckerService
{
    public const string DefaultUrl = "https://home.turnitin.com/";
    public static Uri? GetWebsite(out string? error)
    {
        string? configured = Environment.GetEnvironmentVariable("HUIT_SIMILARITY_CHECKER_URL");
        error = null;
        if (string.IsNullOrWhiteSpace(configured))
        {
            string path = Path.Combine(AppContext.BaseDirectory, "desktop-settings.json");
            try
            {
                if (File.Exists(path))
                {
                    using var document = JsonDocument.Parse(File.ReadAllText(path));
                    if (document.RootElement.TryGetProperty("SimilarityCheckerUrl", out var setting)) configured = setting.GetString();
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
            { error = "Không đọc được cấu hình trang kiểm tra tương đồng."; return null; }
        }
        string url = string.IsNullOrWhiteSpace(configured) ? DefaultUrl : configured.Trim();
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps
            || !string.IsNullOrEmpty(uri.UserInfo))
        { error = "Địa chỉ trang kiểm tra phải là đường dẫn HTTPS hợp lệ."; return null; }
        return uri;
    }
}
