using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

internal static partial class JournalApiClient
{
    private static readonly ConcurrentDictionary<string, CollectionState> _collections = new();
    private static readonly AsyncLocal<bool> _freshCollections = new();
    private static readonly AsyncLocal<DateTime?> _freshStarted = new();
    private sealed class CollectionState
    {
        internal readonly SemaphoreSlim Gate = new(1, 1);
        internal string? Cursor;
        internal Dictionary<string, JsonElement> Rows = new(StringComparer.Ordinal);
        internal string[] Order = [];
        internal JsonElement? Value;
        internal DateTime Checked;
        internal long Revision = -1;
    }
    internal static IDisposable FreshCollectionReads() => new FreshReadScope();
    private sealed class FreshReadScope : IDisposable
    {
        private readonly bool _previous = _freshCollections.Value;
        private readonly DateTime? _previousStart = _freshStarted.Value;
        internal FreshReadScope() { _freshCollections.Value = true; if (!_previous) _freshStarted.Value = DateTime.UtcNow; }
        public void Dispose() { _freshCollections.Value = _previous; _freshStarted.Value = _previousStart; }
    }
    private static bool IsCollection(string path)
    {
        string route = path.Split('?')[0];
        return route is "/api/workflows/status" or "/api/desktop-editorial/articles" or "/api/desktop-editorial/assignments" or "/api/desktop-editorial/issues" or "/api/desktop-editorial/categories"
            or "/api/workflows/screening-queue" or "/api/workflows/review-preparation-queue" or "/api/workflows/initial-review-decision-queue"
            or "/api/workflows/revision-decision-queue" or "/api/workflows/rereview-assignment-queue" or "/api/workflows/supplemental-review-queue"
            or "/api/workflows/publication-amendment-queue" or "/api/workflows/publication-amendment-inbox"
            or "/api/workflows/concern-intake-queue" or "/api/workflows/concern-intake-inbox"
            or "/api/workflows/concern-resolution-queue" or "/api/workflows/concern-resolution-inbox"
            or "/api/workflows/withdrawal-dossier-queue" or "/api/workflows/withdrawal-dossier-inbox" or "/api/workflows/issue/release-queue";
    }
    private static async Task<ReadResponse> ReadCollectionAsync(string path, CancellationToken ct = default)
    {
        var pin = new NguoiDungService.SelfProfilePin();
        if (!pin.IsCurrent) return new(null, null, "Vui lòng đăng nhập lại.");
        long generation = CurrentSessionGeneration, revision = CurrentDataRevision;
        DateTime requested = DateTime.UtcNow;
        string role = AuthService.ActiveRoleMode;
        var client = ActiveCollectionClient;
        string key = generation + "|" + pin.Id + "|" + role + "|" + client.GetHashCode() + "|" + path;
        var state = _collections.GetOrAdd(key, _ => new());
        await state.Gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (!pin.IsCurrent) return new(null, null, "Thông tin đăng nhập đã thay đổi.");
            if (state.Value.HasValue && state.Revision == revision && (state.Checked >= requested
                || _freshCollections.Value && _freshStarted.Value.HasValue && state.Checked >= _freshStarted.Value.Value
                || !_freshCollections.Value && DateTime.UtcNow - state.Checked < TimeSpan.FromSeconds(15)))
                return new(state.Value, 200, null);
            // A failed check must not make the previous snapshot look newly confirmed.
            state.Checked = DateTime.MinValue;
            using var request = new HttpRequestMessage(HttpMethod.Get, AppConfig.ApiBaseUrl + path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            bool metadata = path == "/api/workflows/status";
            if (!metadata) { request.Headers.Add("X-Desktop-Delta", "1"); request.Headers.Add("X-Desktop-Role", role); }
            if (state.Cursor != null) request.Headers.Add("X-Desktop-Cursor", state.Cursor);
            using var response = await client.SendAsync(request, ct).ConfigureAwait(false);
            string body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            int status = (int)response.StatusCode;
            if (status == 401) TriggerSessionExpired(generation);
            if (!pin.IsCurrent || generation != CurrentSessionGeneration) return new(null, status, "Thông tin đăng nhập đã thay đổi.");
            JsonElement json;
            try { using var doc = JsonDocument.Parse(body); json = doc.RootElement.Clone(); }
            catch (JsonException) { return new(null, status, "Chưa đọc được dữ liệu máy chủ."); }
            if (!response.IsSuccessStatusCode) return new(null, status, ReadMessage(json) ?? "Chưa đọc được danh sách. Vui lòng thử lại.");
            JsonElement complete;
            if (json.ValueKind == JsonValueKind.Object && json.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
                return new(null, status, ReadMessage(json) ?? "Chưa đọc được dữ liệu máy chủ.");
            if (json.ValueKind == JsonValueKind.Array || metadata && json.ValueKind == JsonValueKind.Object)
            {
                // Older servers ignore the opt-in headers. Retain their array contract.
                complete = json; state.Cursor = null; state.Rows = new(); state.Order = [];
            }
            else
            {
                if (json.ValueKind != JsonValueKind.Object || !json.TryGetProperty("desktopDeltaVersion", out var version)
                    || version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int protocol) || protocol != 1
                    || !json.TryGetProperty("cursor", out var cursorValue) || cursorValue.ValueKind != JsonValueKind.String)
                    return new(null, status, ReadMessage(json) ?? "Dữ liệu cập nhật chưa đúng định dạng.");
                string cursor = cursorValue.GetString()!;
                bool reset = json.GetProperty("reset").GetBoolean();
                if (cursor.Length is 0 or > 64 || (!reset && state.Cursor == null)) throw new JsonException("Invalid cursor");
                var rows = reset ? new Dictionary<string, JsonElement>(StringComparer.Ordinal) : new(state.Rows, StringComparer.Ordinal);
                var removed = json.GetProperty("removed").EnumerateArray().Select(v => v.GetString() ?? throw new JsonException()).ToArray();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var row in json.GetProperty("upserts").EnumerateArray())
                {
                    string id = row.GetProperty("key").GetString() ?? throw new JsonException();
                    var value = row.GetProperty("value");
                    if (id.Length == 0 || !seen.Add(id) || removed.Contains(id) || value.ValueKind != JsonValueKind.Object) throw new JsonException("Invalid delta row");
                    rows[id] = value.Clone();
                }
                if (removed.Distinct().Count() != removed.Length) throw new JsonException("Duplicate removal");
                foreach (string id in removed) rows.Remove(id);
                string[] order = json.TryGetProperty("order", out var ordered) && ordered.ValueKind == JsonValueKind.Array
                    ? ordered.EnumerateArray().Select(v => v.GetString() ?? throw new JsonException()).ToArray() : state.Order;
                if (order.Length != rows.Count || order.Distinct().Count() != rows.Count || order.Any(id => !rows.ContainsKey(id))) throw new JsonException("Invalid delta order");
                complete = JsonSerializer.SerializeToElement(order.Select(id => rows[id]).ToArray());
                if (!pin.IsCurrent) return new(null, status, "Thông tin đăng nhập đã thay đổi.");
                state.Cursor = cursor; state.Rows = rows; state.Order = order;
            }
            if (!pin.IsCurrent) return new(null, status, "Thông tin đăng nhập đã thay đổi.");
            state.Value = complete; state.Checked = DateTime.UtcNow; state.Revision = revision;
            return new(complete, status, null);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (TaskCanceledException)
        { return new(null, null, "Tải danh sách quá thời gian chờ. Vui lòng bấm Làm mới để thử lại."); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        { return new(null, null, "Chưa cập nhật được danh sách. Hệ thống sẽ thử lại."); }
        finally { state.Gate.Release(); }
    }
}
