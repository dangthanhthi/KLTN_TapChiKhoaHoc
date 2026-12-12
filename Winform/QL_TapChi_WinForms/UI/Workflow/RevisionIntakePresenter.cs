using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed partial class RevisionIntakePresenter : IDisposable
{
    private readonly IRevisionIntakeView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private RevisionIntakeSnapshot? _snapshot;
    private sealed record Pending(RevisionIntakeSnapshot Snapshot, RevisionIntakeDraft Draft, Guid RequestId);
    private Pending? _pending;
    private RevisionIntakeRecovery _recovery;
    private long _generation;
    private bool _busy, _disposed;
    public bool ParentRefreshRequired {get;private set;}
    private static bool En => LanguageService.CurrentLanguage == "en";

    public RevisionIntakePresenter(IRevisionIntakeView view, int articleId)
    {
        _view = view; _host = view as Control ?? throw new ArgumentException("View must be a WinForms control.", nameof(view));
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        _view.ClearSnapshot(); _view.SetRecovery(RevisionIntakeRecovery.None);
        view.ReloadRequested += Reload; view.SaveCheckRequested += Save; view.RetryRequested += Retry;
        view.OpenFileRequested += OpenFile; view.DownloadFileRequested += DownloadFile;
        WireProposalContinuation();
        _host.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += Invalidate; JournalApiClient.OnSessionExpired += Invalidate;
    }

    public async Task LoadAsync()
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        long generation = Interlocked.Increment(ref _generation);
        bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = RevisionIntakeRecovery.ReloadRequired;
        if (!preserve) { _snapshot = null; _view.ClearSnapshot(); }
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = await Task.Run(() => RevisionIntakeService.Read(_articleId));
            await OnUiAsync(() =>
            {
                if (!Current(generation)) return;
                if (!result.Success) { _view.SetError(result.Error); return; }
                if (!RevisionIntakeService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot;
                _recovery = _pending == null ? RevisionIntakeRecovery.None : RevisionIntakeRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserve); _view.SetRecovery(_recovery);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }

    public Task<bool> SaveAsync()
    {
        if (_disposed || _busy || _snapshot == null || _host.IsDisposed) return Task.FromResult(false);
        if (!RevisionIntakeService.IsCurrent(_snapshot)) { Invalidate(); return Task.FromResult(false); }
        if (_recovery != RevisionIntakeRecovery.None)
        { _view.SetError(En ? "Use 'Retry' to check the previous request." : "Bấm 'Thử lại' để kiểm tra yêu cầu trước."); return Task.FromResult(false); }
        return SendAsync(new(_snapshot, _view.Draft with { Findings = _view.Draft.Findings?.Trim() ?? "" }, Guid.NewGuid()), false);
    }
    public Task<bool> RetryAsync()
    {
        if (_disposed || _busy || _pending == null || _host.IsDisposed) return Task.FromResult(false);
        if (!RevisionIntakeService.IsCurrent(_pending.Snapshot)) { Invalidate(); return Task.FromResult(false); }
        return SendAsync(_pending, true);
    }
    private async Task<bool> SendAsync(Pending command, bool retry)
    {
        Action? completion = null;
        ParentRefreshRequired=true;
        long generation = Interlocked.Read(ref _generation);
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = retry ? await RevisionIntakeService.RetryAsync(command.Snapshot, command.Draft, command.RequestId)
                : await RevisionIntakeService.SaveAsync(command.Snapshot, command.Draft, command.RequestId);
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(generation)) return;
                if (!RevisionIntakeService.IsCurrent(command.Snapshot)) { Invalidate(); return; }
                if (!result.Success)
                {
                    _pending = result.OutcomeUncertain ? command : null;
                    _recovery = result.OutcomeUncertain ? RevisionIntakeRecovery.RetryPending
                        : result.ReloadRequired ? RevisionIntakeRecovery.ReloadRequired : RevisionIntakeRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error); return;
                }
                _pending = null; _snapshot = result.Snapshot; _recovery = RevisionIntakeRecovery.None;
                _view.BindSnapshot(_snapshot!, false); _view.SetRecovery(_recovery);
                _view.SetOutcome(En ? "Revision check saved successfully." : "Đã lưu kết quả kiểm tra bản sửa đổi.");

                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, "", false, En ? "Revision check saved successfully." : "Đã lưu kết quả kiểm tra bản sửa đổi.");
 success = true;
            });
            return success;
        }
        catch (Exception)
        {
            await OnUiAsync(() => { if (!Current(generation)) return; _pending = command; _recovery = RevisionIntakeRecovery.RetryPending;
                _view.SetRecovery(_recovery); _view.SetError(En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả. Bấm Thử lại yêu cầu này."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả. Bấm Thử lại yêu cầu này."); });
            return false;
        }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }

    public async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (_disposed || _busy || _snapshot == null || _view.SelectedFileId is not int id) return false;
        var snapshot = _snapshot;
        if (!RevisionIntakeService.IsCurrent(snapshot)) { Invalidate(); return false; }
        long generation = Interlocked.Read(ref _generation);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await RevisionIntakeService.DownloadAsync(snapshot, id, path, overwrite);
            bool success = false;
            await OnUiAsync(() => { if (!Current(generation)) return;
                if (!RevisionIntakeService.IsCurrent(snapshot)) { Invalidate(); return; }
                if (!result.Success) _view.SetError(result.Error); success = result.Success; });
            return success;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); return false; }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    private RevisionIntakeFile? SelectedFile() => _snapshot != null && RevisionIntakeService.IsCurrent(_snapshot)
        ? _snapshot.Files.SingleOrDefault(f => f.FileId == _view.SelectedFileId) : null;
    private static string SafeName(RevisionIntakeFile file) => Path.GetFileName(file.Name.Replace('\\', '/'));
    private async void DownloadFile(object? sender, EventArgs e)
    {
        var file = SelectedFile(); if (file == null || _busy) return;
        using var dialog = new SaveFileDialog { FileName = SafeName(file), OverwritePrompt = true, Filter = "All files (*.*)|*.*" };
        if (dialog.ShowDialog(_host) == DialogResult.OK) await DownloadSelectedAsync(dialog.FileName, true);
    }
    private async void OpenFile(object? sender, EventArgs e)
    {
        var file = SelectedFile(); if (file == null || _busy) return;
        string name = SafeName(file);
        if (!new[] { ".pdf", ".doc", ".docx", ".txt", ".rtf" }.Contains(Path.GetExtension(name).ToLowerInvariant()))
        { _view.SetError(En ? "Download this file to open it." : "Hãy tải file này xuống để mở."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_Revisions", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, name);
        try
        {
            Directory.CreateDirectory(directory);
            if (await DownloadSelectedAsync(path) && !_disposed && _snapshot != null && RevisionIntakeService.IsCurrent(_snapshot))
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex) { if (!_disposed && !_host.IsDisposed) _view.SetError(ex.Message); }
    }

    private async void Reload(object? sender, EventArgs e) => await LoadAsync();
    private async void Save(object? sender, EventArgs e) => await SaveAsync();
    private async void Retry(object? sender, EventArgs e) => await RetryAsync();
    private bool Current(long generation) => !_disposed && !_host.IsDisposed && generation == Interlocked.Read(ref _generation);
    private void Invalidate()
    {
        long generation = Interlocked.Increment(ref _generation);
        void Clear() { if (!Current(generation)) return; _snapshot = null; _pending = null; _busy = false; _recovery = RevisionIntakeRecovery.None;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null);
            _view.SetError(En ? "Session or role changed. Reopen the dossier." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại hồ sơ."); }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private Task OnUiAsync(Action action)
    {
        if (_disposed || _host.IsDisposed) return Task.CompletedTask;
        if (!_host.InvokeRequired) { action(); return Task.CompletedTask; }
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => completion.TrySetResult(); _host.Disposed += disposed;
        try { _host.BeginInvoke(new Action(() => { try { if (!_disposed && !_host.IsDisposed) action(); completion.TrySetResult(); }
            catch (Exception ex) { completion.TrySetException(ex); } finally { _host.Disposed -= disposed; } })); }
        catch (InvalidOperationException) { _host.Disposed -= disposed; completion.TrySetResult(); }
        return completion.Task;
    }
    private void ViewDisposed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; Interlocked.Increment(ref _generation); _pending = null; _snapshot = null;
        _view.ReloadRequested -= Reload; _view.SaveCheckRequested -= Save; _view.RetryRequested -= Retry;
        _view.OpenFileRequested -= OpenFile; _view.DownloadFileRequested -= DownloadFile; _host.Disposed -= ViewDisposed;
        UnwireProposalContinuation();
        AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
