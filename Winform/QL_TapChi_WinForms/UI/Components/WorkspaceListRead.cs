using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Models;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace QL_TapChi_WinForms.UI.Components;

internal sealed class WorkspaceListRead
{
    private static readonly JsonSerializerOptions SignatureOptions = CreateSignatureOptions();
    internal static string Signature<T>(T value) => JsonSerializer.Serialize(value, SignatureOptions);

    private static JsonSerializerOptions CreateSignatureOptions()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(info =>
        {
            foreach (var property in info.Properties)
            {
                if (info.Type == typeof(BaiBao) && property.Name == nameof(BaiBao.NgayGui))
                    property.ShouldSerialize = (value, _) => ((BaiBao)value).HasReceivedDate;
                if (info.Type == typeof(BaiBao) && property.Name == nameof(BaiBao.NgayCapNhat))
                    property.ShouldSerialize = (value, _) => ((BaiBao)value).HasUpdatedDate;
                if (info.Type == typeof(PhanCongPhanBien) && property.Name == nameof(PhanCongPhanBien.NgayPhanCong))
                    property.ShouldSerialize = (value, _) => ((PhanCongPhanBien)value).HasAssignedDate;
            }
        });
        return new JsonSerializerOptions { TypeInfoResolver = resolver };
    }
    private Task _pending = Task.CompletedTask;
    private NguoiDungService.SelfProfilePin? _pendingPin, _confirmedPin;
    private long _pendingRevision, _confirmedRevision = -1, _confirmedAt;
    private long _request;
    private string? _pendingKey, _confirmedKey;

    internal bool HasSource => _confirmedPin?.IsCurrent == true;

    internal void Confirm(string? key = null)
    {
        _confirmedKey = key;
        _confirmedPin = new NguoiDungService.SelfProfilePin();
        _confirmedRevision = JournalApiClient.CurrentDataRevision;
        _confirmedAt = Environment.TickCount64;
    }

    internal Task RunAsync(bool force, Func<Task<bool>> read, string? key = null)
    {
        var pin = new NguoiDungService.SelfProfilePin();
        if (!pin.IsCurrent) return Task.CompletedTask;
        long revision = JournalApiClient.CurrentDataRevision;
        if (!_pending.IsCompleted && _pendingPin?.IsCurrent == true && _pendingRevision == revision && _pendingKey == key) return _pending;
        if (!force && HasSource && _confirmedKey == key && _confirmedRevision == revision && Environment.TickCount64 - _confirmedAt < 15000)
            return Task.CompletedTask;
        _pendingPin = pin;
        _pendingKey = key;
        _pendingRevision = revision;
        long request = ++_request;
        return _pending = ReadAsync();

        async Task ReadAsync()
        {
            // Store the shared task before a synchronous continuation can request another read.
            await Task.Yield();
            bool success = await read();
            if (request != _request || !pin.IsCurrent || revision != JournalApiClient.CurrentDataRevision) return;
            if (success) Confirm(key);
            else _confirmedAt = 0;
        }
    }
}
