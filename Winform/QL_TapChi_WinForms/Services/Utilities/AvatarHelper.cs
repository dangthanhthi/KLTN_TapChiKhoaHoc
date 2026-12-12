using System;
using System.IO;
using System.Net.Http;

namespace QL_TapChi_WinForms.Services
{
    public static class AvatarHelper
    {
        public static string? EnsureLocalAvatar(string? avatarPathOrUrl)
        {
            if (string.IsNullOrWhiteSpace(avatarPathOrUrl)) return null;

            // 1. Nếu đã là đường dẫn tệp hợp lệ trên ổ đĩa
            if (File.Exists(avatarPathOrUrl)) return avatarPathOrUrl;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string rel = Path.Combine(baseDir, avatarPathOrUrl.TrimStart('/', '\\'));
            if (File.Exists(rel)) return rel;

            string fileName = Path.GetFileName(avatarPathOrUrl);
            string inAvatars = Path.Combine(baseDir, "Avatars", fileName);
            if (File.Exists(inAvatars)) return inAvatars;

            // 2. Nếu là đường dẫn ảnh từ máy chủ Cloud API (/uploads/avatars/... hoặc http...)
            try
            {
                string avatarDir = Path.Combine(baseDir, "Avatars");
                if (!Directory.Exists(avatarDir)) Directory.CreateDirectory(avatarDir);

                string fullUrl = avatarPathOrUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    ? avatarPathOrUrl
                    : AppConfig.ApiBaseUrl + (avatarPathOrUrl.StartsWith("/") ? avatarPathOrUrl : "/" + avatarPathOrUrl);

                using var req = new HttpRequestMessage(HttpMethod.Get, fullUrl);
                using var resp = JournalApiClient.ActiveClient.SendAsync(req).ConfigureAwait(false).GetAwaiter().GetResult();
                if (resp.IsSuccessStatusCode)
                {
                    var bytes = resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false).GetAwaiter().GetResult();
                    if (bytes != null && bytes.Length > 0)
                    {
                        File.WriteAllBytes(inAvatars, bytes);
                        return inAvatars;
                    }
                }
            }
            catch { }

            return null;
        }
    }
}
