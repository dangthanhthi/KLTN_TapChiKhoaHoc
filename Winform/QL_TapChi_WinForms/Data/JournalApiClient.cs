using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace QL_TapChi_WinForms.Services
{
    internal static partial class JournalApiClient
    {
        private static readonly HttpClient Client = ApiHttp.Create(TimeSpan.FromSeconds(15));
        // The initial article snapshot can exceed 1 MB. Its body must finish before
        // this timeout, even when headers arrived quickly on a slow connection.
        private static readonly HttpClient CollectionClient = ApiHttp.Create(TimeSpan.FromSeconds(60), compress: true);
        private static readonly HttpClient TransferClient = ApiHttp.Create(TimeSpan.FromMinutes(2));
        private static HttpClient? _customClient;
        private static HttpClient? _customTransferClient;
        internal static HttpClient ActiveClient => _customClient ?? Client;
        internal static HttpClient ActiveCollectionClient => _customClient ?? CollectionClient;
        internal static HttpClient ActiveTransferClient => _customTransferClient ?? TransferClient;

        internal static void SetHttpClientForTesting(HttpClient? client, HttpClient? transferClient = null)
        {
            _customClient = client;
            _customTransferClient = transferClient;
        }

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private static string? _token;
        private static long _sessionGeneration = 0;
        private static long _notifiedExpiredGeneration = 0;
        private static readonly object _sessionLock = new();

        internal static string? Token
        {
            get
            {
                lock (_sessionLock) return _token;
            }
            set
            {
                lock (_sessionLock)
                {
                    _token = value;
                    _collections.Clear();
                    if (!string.IsNullOrEmpty(value))
                    {
                        _sessionGeneration++;
                        _notifiedExpiredGeneration = 0;
                    }
                }
            }
        }

        internal static long CurrentSessionGeneration
        {
            get
            {
                lock (_sessionLock) return _sessionGeneration;
            }
        }

        internal static string? LastError { get; private set; }
        internal static bool IsLastCallTimeout { get; set; }
        internal static event Action? OnSessionExpired;

        internal static void TriggerSessionExpired(long requestGen = 0)
        {
            bool shouldNotify = false;
            lock (_sessionLock)
            {
                // Nếu là response muộn từ một session thế hệ cũ -> bỏ qua, không xóa token mới
                if (requestGen > 0 && requestGen != _sessionGeneration)
                {
                    return;
                }

                // Chỉ thông báo đúng 1 lần cho thế hệ phiên hiện tại
                if (_sessionGeneration > 0 && _notifiedExpiredGeneration != _sessionGeneration)
                {
                    _notifiedExpiredGeneration = _sessionGeneration;
                    _token = null;
                    shouldNotify = true;
                }
                else if (_sessionGeneration == 0 && _token != null)
                {
                    _token = null;
                    shouldNotify = true;
                }
            }

            if (shouldNotify)
            {
                try
                {
                    OnSessionExpired?.Invoke();
                }
                catch { }
            }
        }

        internal static JsonElement? Post(string path, object payload, bool requireToken = true)
            => Send(HttpMethod.Post, path, payload, requireToken);

        // Return the outcome with this request, rather than inferring it from shared LastError.
        // A lost response must not authorize a new command with a different idempotency key.
        internal sealed record CommandResponse(JsonElement? Value, string? Error, bool OutcomeUncertain = false,
            bool ReloadRequired = false);
        internal static Task<CommandResponse> PostCommandAsync(string path, object payload) => SendCommandAsync(path,
            () => new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json"), false);

        internal static Task<CommandResponse> PostCommandPinnedAsync(string path, object payload, long expectedGeneration) => SendCommandAsync(path,
            () => new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json"), false,
            expectedGeneration: expectedGeneration);

        internal static Task<CommandResponse> PutCommandAsync(string path, object payload) => SendCommandAsync(path,
            () => new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json"), false, HttpMethod.Put);
        internal static Task<CommandResponse> DeleteCommandAsync(string path) => SendCommandAsync(path, () => new StringContent(""), false, HttpMethod.Delete);

        internal static Task<CommandResponse> PostMultipartCommandAsync(string path, IReadOnlyDictionary<string, string> fields,
            IReadOnlyDictionary<string, (string Name, byte[] Bytes)> files) => SendCommandAsync(path, () =>
        {
            var form = new MultipartFormDataContent();
            foreach (var field in fields) form.Add(new StringContent(field.Value, Encoding.UTF8), field.Key);
            foreach (var file in files) form.Add(new ByteArrayContent(file.Value.Bytes), file.Key, file.Value.Name);
            return form;
        }, true);

        private static async Task<CommandResponse> SendCommandAsync(string path, Func<HttpContent> content, bool transfer, HttpMethod? method = null, long? expectedGeneration = null)
        {
            string? token;
            long generation;
            lock (_sessionLock) { token = _token; generation = _sessionGeneration; }
            if (expectedGeneration.HasValue && expectedGeneration.Value != generation)
                return new(null, "Phiên xác nhận đã thay đổi. Hãy chọn lại tài khoản và xác nhận lại thao tác.", ReloadRequired: true);
            if (string.IsNullOrWhiteSpace(token)) return new(null, "Vui lòng đăng nhập lại.", ReloadRequired: true);
            bool submitted = false;
            try
            {
                using var request = new HttpRequestMessage(method ?? HttpMethod.Post, AppConfig.ApiBaseUrl + path);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Content = content();
                submitted = true;
                using var dataCommand = BeginDataCommand(request);
                using var response = await (transfer ? ActiveTransferClient : ActiveClient).SendAsync(request).ConfigureAwait(false);
                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                JsonElement json = default;
                try { using var document = JsonDocument.Parse(body); json = document.RootElement.Clone(); }
                catch (JsonException) { }
                if (!response.IsSuccessStatusCode)
                {
                    int status = (int)response.StatusCode;
                    if (status == 401) TriggerSessionExpired(generation);
                    bool uncertain = status is 408 or 429 || status >= 500;
                    string error = ReadMessage(json) ?? (status switch {
                        401 => "Bạn đã hết thời gian đăng nhập. Vui lòng đăng nhập lại.",
                        403 => "Bạn không có quyền thực hiện thao tác này.",
                        404 => "Không tìm thấy hồ sơ.",
                        409 => "Hồ sơ đã thay đổi. Hãy tải lại trước khi tiếp tục.",
                        _ => uncertain ? "Chưa xác nhận được kết quả thao tác. Vui lòng thử lại." : "Thao tác chưa được chấp nhận. Kiểm tra lại thông tin." });
                    return new(null, error, uncertain, status is 401 or 403 or 404 or 409);
                }
                if (json.ValueKind != JsonValueKind.Object)
                    return new(null, "Chưa đọc được kết quả thao tác. Vui lòng thử lại.", true);
                if (json.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
                    return new(null, ReadMessage(json) ?? "Thao tác chưa được chấp nhận.");
                return new(json, null);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or InvalidOperationException)
            {
                return new(null, submitted ? "Chưa xác nhận được kết quả thao tác. Vui lòng thử lại." : "Chưa gửi được yêu cầu. Vui lòng thử lại.", submitted);
            }
        }

        internal static JsonElement? Put(string path, object payload, bool requireToken = true)
            => Send(HttpMethod.Put, path, payload, requireToken);

        internal static JsonElement? Delete(string path, bool requireToken = true)
            => Send(HttpMethod.Delete, path, null, requireToken);

        internal static JsonElement? Get(string path, bool requireToken = true)
        {
            if (requireToken && TryReadBatch(path, out var value)) return value;
            return Send(HttpMethod.Get, path, null, requireToken);
        }

        internal sealed record ReadResponse(JsonElement? Value, int? StatusCode, string? Error);
        internal static async Task<ReadResponse> GetReadAsync(string path, CancellationToken cancellationToken = default)
        {
            if (IsCollection(path)) return await ReadCollectionAsync(path, cancellationToken).ConfigureAwait(false);
            string? token; long generation;
            lock (_sessionLock) { token = _token; generation = _sessionGeneration; }
            if (string.IsNullOrWhiteSpace(token)) return new(null, null, "Vui lòng đăng nhập lại.");
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, AppConfig.ApiBaseUrl + path);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using var response = await ActiveClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
                string body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                int status = (int)response.StatusCode;
                if (status == 401) TriggerSessionExpired(generation);
                if (generation != CurrentSessionGeneration) return new(null, status, "Thông tin đăng nhập đã thay đổi.");
                if (!response.IsSuccessStatusCode)
                {
                    string? message = null;
                    try { using var error = JsonDocument.Parse(body); message = ReadMessage(error.RootElement); }
                    catch (JsonException) { }
                    return new(null, status, status == 404 ? null : message ?? "Chưa đọc được dữ liệu. Vui lòng thử lại.");
                }
                using var document = JsonDocument.Parse(body);
                return new(document.RootElement.Clone(), status, null);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or JsonException or InvalidOperationException)
            { return new(null, null, "Chưa đọc được dữ liệu. Vui lòng thử lại."); }
        }

        internal static T? Read<T>(string path) where T : class
        {
            var json = Get(path);
            if (json is null || json.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined) return null;
            try { return JsonSerializer.Deserialize<T>(json.Value.GetRawText(), JsonOptions); }
            catch (JsonException ex)
            {
                LastError = $"Dữ liệu từ máy chủ không đúng định dạng: {ex.Message}";
                return null;
            }
        }

        public record UploadResult(bool Success, string? Url, int? FileId, string? Error);

        internal static async Task<JsonElement?> PostFormAsync(string path, IReadOnlyDictionary<string, string> fields,
            IReadOnlyDictionary<string, string> files)
        {
            LastError = null; IsLastCallTimeout = false;
            if (string.IsNullOrWhiteSpace(Token)) { LastError = "Vui lòng đăng nhập lại."; return null; }
            long generation = CurrentSessionGeneration;
            try
            {
                using var form = new MultipartFormDataContent();
                foreach (var field in fields) form.Add(new StringContent(field.Value, Encoding.UTF8), field.Key);
                foreach (var file in files)
                    form.Add(new StreamContent(new FileStream(file.Value, FileMode.Open, FileAccess.Read, FileShare.Read)), file.Key, Path.GetFileName(file.Value));
                using var request = new HttpRequestMessage(HttpMethod.Post, AppConfig.ApiBaseUrl + path) { Content = form };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
                using var dataCommand = BeginDataCommand(request);
                using var response = await ActiveTransferClient.SendAsync(request, timeout.Token).ConfigureAwait(false);
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
                if (!response.IsSuccessStatusCode)
                {
                    LastError = $"HTTP {(int)response.StatusCode}: " + (ReadMessage(json.RootElement) ?? response.ReasonPhrase);
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) TriggerSessionExpired(generation);
                    return null;
                }
                if (json.RootElement.ValueKind != JsonValueKind.Object) { LastError = "Phản hồi lưu không hợp lệ."; return null; }
                if (json.RootElement.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
                { LastError = ReadMessage(json.RootElement) ?? "Máy chủ từ chối thao tác."; return null; }
                return json.RootElement.Clone();
            }
            catch (TaskCanceledException)
            { IsLastCallTimeout = true; LastError = "Chưa nhận được phản hồi. Yêu cầu có thể đã được lưu; hãy mở lại hồ sơ để kiểm tra trước khi gửi tiếp."; return null; }
            catch (Exception ex) when (ex is IOException or HttpRequestException or UnauthorizedAccessException or JsonException)
            { LastError = "Không xác nhận được kết quả lưu: " + ex.Message; return null; }
        }

        internal static Task<UploadResult> UploadFileResultAsync(
            string path,
            string filePath,
            Dictionary<string, string>? additionalFields = null,
            string fileFieldName = "file")
        {
            return Task.Run(async () =>
            {
                LastError = null;
                if (string.IsNullOrWhiteSpace(Token))
                {
                    LastError = "Vui lòng đăng nhập lại.";
                    return new UploadResult(false, null, null, LastError);
                }
                if (!File.Exists(filePath))
                {
                    LastError = "Không tìm thấy file tin cần tải lên.";
                    return new UploadResult(false, null, null, LastError);
                }

                long reqGen = CurrentSessionGeneration;
                try
                {
                    using var stream = File.OpenRead(filePath);
                    using var form = new MultipartFormDataContent();
                    using var content = new StreamContent(stream);
                    string fileName = Path.GetFileName(filePath);
                    form.Add(content, fileFieldName, fileName);

                    if (additionalFields != null)
                    {
                        foreach (var kvp in additionalFields)
                        {
                            form.Add(new StringContent(kvp.Value, Encoding.UTF8), kvp.Key);
                        }
                    }

                    using var request = new HttpRequestMessage(HttpMethod.Post, AppConfig.ApiBaseUrl + path);
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                    request.Content = form;
                    using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
                    using var dataCommand = BeginDataCommand(request);
                using var response = await ActiveTransferClient.SendAsync(request, timeout.Token).ConfigureAwait(false);
                    var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        LastError = "Bạn đã hết thời gian đăng nhập. Vui lòng đăng nhập lại.";
                        TriggerSessionExpired(reqGen);
                        return new UploadResult(false, null, null, LastError);
                    }

                    JsonElement json = default;
                    try { json = JsonDocument.Parse(body).RootElement; }
                    catch (JsonException) { }

                    if (!response.IsSuccessStatusCode)
                    {
                        string? err = json.ValueKind == JsonValueKind.Object ? ReadMessage(json) : null;
                        LastError = err ?? $"Máy chủ báo lỗi {(int)response.StatusCode}.";
                        return new UploadResult(false, null, null, LastError);
                    }

                    // Thành công: Đọc URL và FileId từ response JSON
                    string? returnedUrl = null;
                    int? returnedId = null;

                    if (json.ValueKind == JsonValueKind.Object)
                    {
                        if (json.TryGetProperty("success", out var succ) && succ.ValueKind == JsonValueKind.False)
                        {
                            LastError = ReadMessage(json) ?? "Tải file không thành công.";
                            return new UploadResult(false, null, null, LastError);
                        }

                        JsonElement target = json;
                        if (json.TryGetProperty("data", out var dataProp) && dataProp.ValueKind == JsonValueKind.Object)
                        {
                            target = dataProp;
                        }

                        if (target.TryGetProperty("url", out var urlProp) && urlProp.ValueKind == JsonValueKind.String)
                            returnedUrl = urlProp.GetString();
                        else if (target.TryGetProperty("avatarUrl", out var aUrlProp) && aUrlProp.ValueKind == JsonValueKind.String)
                            returnedUrl = aUrlProp.GetString();
                        else if (target.TryGetProperty("fileUrl", out var fUrlProp) && fUrlProp.ValueKind == JsonValueKind.String)
                            returnedUrl = fUrlProp.GetString();
                        else if (target.TryGetProperty("duongDan", out var pProp) && pProp.ValueKind == JsonValueKind.String)
                            returnedUrl = pProp.GetString();
                        else if (target.TryGetProperty("path", out var pathProp) && pathProp.ValueKind == JsonValueKind.String)
                            returnedUrl = pathProp.GetString();
                        else if (json.TryGetProperty("url", out var rUrlProp) && rUrlProp.ValueKind == JsonValueKind.String)
                            returnedUrl = rUrlProp.GetString();
                        else if (json.TryGetProperty("avatarUrl", out var rAUrlProp) && rAUrlProp.ValueKind == JsonValueKind.String)
                            returnedUrl = rAUrlProp.GetString();

                        if (target.TryGetProperty("fileId", out var idProp))
                        {
                            if (idProp.ValueKind == JsonValueKind.Number && idProp.TryGetInt32(out var idNum)) returnedId = idNum;
                            else if (idProp.ValueKind == JsonValueKind.String && int.TryParse(idProp.GetString(), out var idStr)) returnedId = idStr;
                        }
                        else if (target.TryGetProperty("id", out var idProp2))
                        {
                            if (idProp2.ValueKind == JsonValueKind.Number && idProp2.TryGetInt32(out var idNum2)) returnedId = idNum2;
                            else if (idProp2.ValueKind == JsonValueKind.String && int.TryParse(idProp2.GetString(), out var idStr2)) returnedId = idStr2;
                        }
                        else if (target.TryGetProperty("maTapTin", out var idProp3))
                        {
                            if (idProp3.ValueKind == JsonValueKind.Number && idProp3.TryGetInt32(out var idNum3)) returnedId = idNum3;
                            else if (idProp3.ValueKind == JsonValueKind.String && int.TryParse(idProp3.GetString(), out var idStr3)) returnedId = idStr3;
                        }
                        else if (json.TryGetProperty("fileId", out var rIdProp) && rIdProp.ValueKind == JsonValueKind.Number && rIdProp.TryGetInt32(out var rIdNum))
                        {
                            returnedId = rIdNum;
                        }
                    }

                    return new UploadResult(true, returnedUrl, returnedId, null);
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or InvalidOperationException)
                {
                    LastError = $"Không thể tải file lên: {ex.Message}";
                    return new UploadResult(false, null, null, LastError);
                }
            });
        }

        internal static UploadResult UploadFileResult(
            string path,
            string filePath,
            Dictionary<string, string>? additionalFields = null,
            string fileFieldName = "file")
        {
            return UploadFileResultAsync(path, filePath, additionalFields, fileFieldName).GetAwaiter().GetResult();
        }

        internal static async Task<bool> UploadFileAsync(string path, string filePath)
        {
            var res = await UploadFileResultAsync(path, filePath).ConfigureAwait(false);
            return res.Success;
        }

        internal static async Task<bool> DownloadFileAsync(string path, string targetPath)
        {
            LastError = null;
            if (string.IsNullOrWhiteSpace(Token)) { LastError = "Vui lòng đăng nhập lại."; return false; }
            long reqGen = CurrentSessionGeneration;
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, AppConfig.ApiBaseUrl + path);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
                using var response = await ActiveTransferClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        LastError = "Bạn đã hết thời gian đăng nhập. Vui lòng đăng nhập lại.";
                        TriggerSessionExpired(reqGen);
                        return false;
                    }
                    var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    try { LastError = ReadMessage(JsonDocument.Parse(body).RootElement); }
                    catch (JsonException) { }
                    LastError ??= $"Máy chủ báo lỗi {(int)response.StatusCode}.";
                    return false;
                }
                using var source = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                using var target = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None);
                await source.CopyToAsync(target).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or InvalidOperationException)
            { LastError = $"Không thể tải file về: {ex.Message}"; return false; }
        }

        private static JsonElement? Send(HttpMethod method, string path, object? payload, bool requireToken)
        {
            LastError = null;
            IsLastCallTimeout = false;
            if (method == HttpMethod.Get && requireToken && IsCollection(path))
            {
                var read = ReadCollectionAsync(path).ConfigureAwait(false).GetAwaiter().GetResult();
                LastError = read.Error;
                return read.Value;
            }
            if (requireToken && string.IsNullOrWhiteSpace(Token))
            {
                LastError = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.";
                return null;
            }

            long reqGen = CurrentSessionGeneration;
            try
            {
                using var request = new HttpRequestMessage(method, AppConfig.ApiBaseUrl + path);
                if (payload != null)
                    request.Content = new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json");
                if (requireToken) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                using var dataCommand = BeginDataCommand(request);
                using var response = ActiveClient.SendAsync(request).ConfigureAwait(false).GetAwaiter().GetResult();
                var body = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
                JsonElement json;
                try { json = JsonDocument.Parse(body).RootElement.Clone(); }
                catch { json = default; }

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        LastError = requireToken 
                            ? "Bạn đã hết thời gian đăng nhập. Vui lòng đăng nhập lại." 
                            : (ReadMessage(json) ?? "Tài khoản hoặc mật khẩu không chính xác.");
                        if (requireToken) TriggerSessionExpired(reqGen);
                        return null;
                    }

                    LastError = ReadMessage(json) ?? (response.StatusCode == System.Net.HttpStatusCode.Forbidden
                        ? "Tài khoản hiện tại không có quyền thực hiện thao tác này."
                        : $"Máy chủ báo lỗi {(int)response.StatusCode}.");
                    return null;
                }

                if (json.ValueKind == JsonValueKind.Undefined)
                {
                    LastError = "Không đọc được dữ liệu máy chủ trả về.";
                    return null;
                }

                if (json.ValueKind == JsonValueKind.Object && json.TryGetProperty("success", out var succ) && succ.ValueKind == JsonValueKind.False)
                {
                    LastError = ReadMessage(json) ?? "Thao tác không thành công.";
                    return null;
                }

                return json;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
            {
                bool isTimeout = ex is TaskCanceledException ||
                    (ex.InnerException is TimeoutException) ||
                    ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase) ||
                    ex.Message.Contains("timed out", StringComparison.OrdinalIgnoreCase);

                IsLastCallTimeout = isTimeout;

                if (isTimeout)
                {
                    LastError = "Máy chủ chưa phản hồi. Yêu cầu có thể đã được lưu. Kiểm tra lại trạng thái bài và kết quả trước khi gửi lại.";
                }
                else
                {
                    LastError = ex is InvalidOperationException
                        ? ex.Message
                        : $"Không kết nối được máy chủ: {ex.Message}";
                }
                return null;
            }
        }

        internal static string? ReadMessage(JsonElement json)
        {
            if (json.ValueKind != JsonValueKind.Object) return null;
            if (json.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.String)
                return message.GetString();
            if (json.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                return title.GetString();
            return null;
        }
    }
}
