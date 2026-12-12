using System.Net.Http.Headers;
using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

internal static partial class JournalApiClient
{
    private static bool BatchPath(string path) => System.Text.RegularExpressions.Regex.IsMatch(path,
        @"^/api/workflows/article/[1-9][0-9]{0,8}/(initial-review-decision|revision-decision|rereview-assignment|rereview-package|supplemental-review|screening-dossier|revision-intake)\?workRole=(Editor|EIC)$");

    private static async Task<IReadOnlyList<(string Path, ReadResponse Response)>> ReadBatchTransport(string[] paths)
    {
        long generation = CurrentSessionGeneration, revision = CurrentDataRevision;
        int? actor = AuthService.CurrentUser?.MaNguoiDung;
        var role = AuthService.CurrentWorkRole;
        string mode = role == JournalWorkRole.Editor ? "Editor" : "EIC";
        bool Current() => generation == CurrentSessionGeneration && revision == CurrentDataRevision
            && actor == AuthService.CurrentUser?.MaNguoiDung && role == AuthService.CurrentWorkRole;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, AppConfig.ApiBaseUrl + "/api/workflows/read-batch");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            request.Content = new StringContent(JsonSerializer.Serialize(new { workRole = mode, paths }), System.Text.Encoding.UTF8, "application/json");
            using var response = await ActiveCollectionClient.SendAsync(request).ConfigureAwait(false);
            if ((int)response.StatusCode == 401) TriggerSessionExpired(generation);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!Current()) throw new InvalidOperationException("Phiên làm việc đã thay đổi.");
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Không tải được nhóm hồ sơ.");
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.GetProperty("version").GetInt32() != 1) throw new InvalidOperationException("Nhóm hồ sơ không hợp lệ.");
            var wanted = paths.ToHashSet(StringComparer.Ordinal);
            var result = new List<(string, ReadResponse)>();
            foreach (var item in root.GetProperty("items").EnumerateArray())
            {
                string path = item.GetProperty("path").GetString()!;
                if (!wanted.Remove(path)) throw new InvalidOperationException("Nhóm hồ sơ không khớp yêu cầu.");
                int status = item.GetProperty("status").GetInt32();
                var value = item.GetProperty("value").Clone();
                result.Add((path, new(status == 200 ? value : null, status, status == 200 ? null : ReadMessage(value) ?? "Không đọc được hồ sơ.")));
            }
            if (wanted.Count != 0) throw new InvalidOperationException("Nhóm hồ sơ thiếu kết quả.");
            return result;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or KeyNotFoundException)
        {
            return paths.Select(path => (path, new ReadResponse(null, null, "Chưa tải được nhóm hồ sơ. Vui lòng làm mới."))).ToArray();
        }
    }
}
