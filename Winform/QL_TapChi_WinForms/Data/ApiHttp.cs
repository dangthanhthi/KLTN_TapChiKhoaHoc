using System.Diagnostics;
using System.Net;
using System.Net.Http;

namespace QL_TapChi_WinForms.Services;

// One shared connection setup for every API call: HTTP/2 multiplexing when the server offers it
// (HTTP/1.1 otherwise), a warm shared connection and a timing line per request in Logs/.
internal static class ApiHttp
{
    internal static HttpClient Create(TimeSpan timeout, bool compress = false)
    {
        var inner = new SocketsHttpHandler
        {
            // Large collection snapshots need compression; short calls keep their existing transport.
            AutomaticDecompression = compress
                ? DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
                : DecompressionMethods.None,
            PooledConnectionLifetime = TimeSpan.FromMinutes(10),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            EnableMultipleHttp2Connections = true,
            KeepAlivePingDelay = TimeSpan.FromSeconds(30),
            KeepAlivePingTimeout = TimeSpan.FromSeconds(10),
            KeepAlivePingPolicy = HttpKeepAlivePingPolicy.Always
        };
        return new HttpClient(new TimingHandler(inner), disposeHandler: true)
        {
            Timeout = timeout,
            DefaultRequestVersion = HttpVersion.Version20,
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower
        };
    }

    private sealed class TimingHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        // Lines are queued and written by one background task, so a slow disk never delays a request.
        private static readonly System.Threading.Channels.Channel<string> Lines =
            System.Threading.Channels.Channel.CreateUnbounded<string>(new() { SingleReader = true });
        private static int _writerStarted;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
                Write(request, $"{(int)response.StatusCode} HTTP/{response.Version} {response.Content.Headers.ContentEncoding.FirstOrDefault() ?? "-"}", watch);
                return response;
            }
            catch (Exception ex)
            {
                Write(request, "FAILED " + ex.GetType().Name, watch);
                throw;
            }
        }

        // Milliseconds until the response headers arrive. Query strings and bodies are never written.
        private static void Write(HttpRequestMessage request, string outcome, Stopwatch watch)
        {
            if (Interlocked.Exchange(ref _writerStarted, 1) == 0) _ = Task.Run(WriteLoop);
            Lines.Writer.TryWrite($"{DateTime.Now:HH:mm:ss.fff} {request.Method} {request.RequestUri?.AbsolutePath} {outcome} {watch.ElapsedMilliseconds}ms");
        }

        private static async Task WriteLoop()
        {
            var batch = new List<string>();
            while (await Lines.Reader.WaitToReadAsync().ConfigureAwait(false))
            {
                await Task.Delay(500).ConfigureAwait(false);
                batch.Clear();
                while (Lines.Reader.TryRead(out string? line)) batch.Add(line);
                try
                {
                    string directory = Path.Combine(AppContext.BaseDirectory, "Logs");
                    Directory.CreateDirectory(directory);
                    File.AppendAllLines(Path.Combine(directory, $"api-timing-{DateTime.Now:yyyyMMdd}.log"), batch);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }
    }
}
