using System.Net.Http;
using System.Threading;

namespace QL_TapChi_WinForms.Services;

internal static partial class JournalApiClient
{
    internal static event Action? OnDataCommandCompleted;
    private static long _dataRevision;
    internal static long CurrentDataRevision => Interlocked.Read(ref _dataRevision);

    // A missing response may still mean the server committed the command.
    // Invalidate both before dispatch and after completion, including failures.
    private static DataCommandScope BeginDataCommand(HttpRequestMessage request) => new(
        request.Method != HttpMethod.Get && request.Method != HttpMethod.Head
        && request.Headers.Authorization != null, CurrentSessionGeneration);

    private sealed class DataCommandScope : IDisposable
    {
        private readonly bool _tracked;
        private readonly long _session;
        public DataCommandScope(bool tracked, long session)
        {
            _tracked = tracked;
            _session = session;
            if (tracked) Interlocked.Increment(ref _dataRevision);
        }

        public void Dispose()
        {
            if (_tracked && _session == CurrentSessionGeneration)
            {
                Interlocked.Increment(ref _dataRevision);
                try { OnDataCommandCompleted?.Invoke(); } catch { /* A view cannot change a completed command result. */ }
            }
        }
    }
}
