using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

internal static partial class JournalApiClient
{
    private static readonly AsyncLocal<ReadBatch?> _readBatch = new();

    // Request-local results cannot cross a session, role, invalidation or a later read.
    internal sealed class ReadBatch : IDisposable
    {
        internal readonly Dictionary<string, ReadResponse> Responses = new(StringComparer.Ordinal);
        internal readonly Func<bool> Current;
        private readonly ReadBatch? _previous;
        internal ReadBatch(Func<bool> current)
        {
            Current = current;
            _previous = _readBatch.Value;
            _readBatch.Value = this;
        }
        internal ReadBatch(JsonElement status, Func<bool> current) : this(current)
        {
            Responses.Add("/api/workflows/status", new(status, 200, null));
        }
        internal void Prefetch(IEnumerable<string> paths)
        {
            var distinct = paths.Distinct(StringComparer.Ordinal).Where(p => !Responses.ContainsKey(p)).ToArray();
            bool supported = Responses.TryGetValue("/api/workflows/status", out var status)
                && status.Value?.TryGetProperty("readBatchVersion", out var version) == true && version.GetInt32() >= 1;
            var grouped = supported ? distinct.Where(BatchPath).ToArray() : [];
            if (grouped.Length > 1)
            {
                var chunks = grouped.Chunk(24).ToArray();
                using var batchSlots = new SemaphoreSlim(3);
                var batches = chunks.Select(async chunk => {
                    await batchSlots.WaitAsync().ConfigureAwait(false);
                    try { return await ReadBatchTransport(chunk).ConfigureAwait(false); }
                    finally { batchSlots.Release(); }
                });
                foreach (var response in Task.WhenAll(batches).ConfigureAwait(false).GetAwaiter().GetResult().SelectMany(x => x))
                    Responses.Add(response.Path, response.Response);
                distinct = distinct.Where(p => !Responses.ContainsKey(p)).ToArray();
            }
            using var slots = new SemaphoreSlim(8);
            var reads = distinct.Select(async path =>
            {
                await slots.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (!Current()) return (path, new ReadResponse(null, null, "Thông tin đăng nhập hoặc nội dung thông báo đã thay đổi."));
                    return (path, await GetReadAsync(path).ConfigureAwait(false));
                }
                finally { slots.Release(); }
            }).ToArray();
            var results = Task.WhenAll(reads).ConfigureAwait(false).GetAwaiter().GetResult();
            foreach (var (path, response) in results) Responses.Add(path, response);
        }
        public void Dispose() { _readBatch.Value = _previous; }
    }

    private static bool TryReadBatch(string path, out JsonElement? value)
    {
        value = null;
        var batch = _readBatch.Value;
        if (batch == null || !batch.Responses.TryGetValue(path, out var response)) return false;
        IsLastCallTimeout = false;
        if (!batch.Current()) { LastError = "Thông tin đăng nhập hoặc nội dung thông báo đã thay đổi."; return true; }
        LastError = response.Error;
        if (response.StatusCode != 200 || !response.Value.HasValue)
        { LastError ??= "Chưa đọc được dữ liệu thông báo. Vui lòng thử lại."; return true; }
        if (response.Value.Value.ValueKind == JsonValueKind.Object
            && response.Value.Value.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
        { LastError = ReadMessage(response.Value.Value) ?? "Chưa đọc được dữ liệu thông báo."; return true; }
        value = response.Value;
        return true;
    }
}
