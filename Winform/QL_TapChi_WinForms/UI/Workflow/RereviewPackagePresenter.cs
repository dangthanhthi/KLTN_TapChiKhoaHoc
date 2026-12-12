using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class RereviewPackagePresenter : IDisposable
{
    private readonly IRereviewPackageView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private RereviewPackageSnapshot? _snapshot;
    private RereviewPackageService.Upload? _pending;
    private RereviewPackageRecovery _recovery;
    private long _generation;
    private bool _busy, _disposed;
    public bool ParentRefreshRequired {get;private set;}
    private static bool En => LanguageService.CurrentLanguage == "en";
    public RereviewPackagePresenter(IRereviewPackageView view, int articleId)
    {
        _view = view; _host = view as Control ?? throw new ArgumentException("View must be a WinForms control.");
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        view.ReloadRequested += Reload; view.SavePackageRequested += Save; view.RetryRequested += Retry;
        view.OpenFileRequested += OpenFile; view.DownloadFileRequested += Download;
        _host.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += Invalidate; JournalApiClient.OnSessionExpired += Invalidate;
    }
    public Task LoadAsync()=>LoadCoreAsync(null);
    internal Task LoadAsync(RereviewPackageSnapshot snapshot)=>LoadCoreAsync(snapshot);
    private async Task LoadCoreAsync(RereviewPackageSnapshot? supplied)
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        long generation = Interlocked.Increment(ref _generation);
        bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = RereviewPackageRecovery.ReloadRequired;
        if (!preserve) { _snapshot = null; _view.ClearSnapshot(); }
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = supplied==null?await Task.Run(() => RereviewPackageService.Read(_articleId))
                :supplied.ArticleId==_articleId&&RereviewPackageService.IsCurrent(supplied)?new RereviewPackageResult(true,null,supplied):new RereviewPackageResult(false,"Tài liệu hoặc thông tin đăng nhập không còn khớp. Hãy mở lại hồ sơ.",null);
            await OnUiAsync(() => {
                if (!Current(generation)) return;
                if (!result.Success) { _view.SetError(result.Error); return; }
                if (!RereviewPackageService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot;
                _recovery = _pending == null ? RereviewPackageRecovery.None : RereviewPackageRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserve); _view.SetRecovery(_recovery);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    public async Task<bool> SaveAsync()
    {
        if (_disposed || _busy || _snapshot == null || _host.IsDisposed || _recovery != RereviewPackageRecovery.None) return false;
        var snapshot = _snapshot;
        if (!RereviewPackageService.IsCurrent(snapshot)) { Invalidate(); return false; }
        long generation = Interlocked.Read(ref _generation);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        RereviewPackageService.Upload? upload = null;
        Action? preparationError = null;
        try { upload = await RereviewPackageService.PrepareAsync(snapshot, _view.Draft); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
        { await OnUiAsync(() => { if (Current(generation)) { _view.SetError(ex.Message); preparationError = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message); } }); }
        if (!Current(generation)) return false;
        if (upload == null)
        {
            await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); preparationError?.Invoke(); } });
            return false;
        }
        return await SendAsync(upload, false);
    }
    public Task<bool> RetryAsync() => !_disposed && !_busy && _pending != null ? SendAsync(_pending, true) : Task.FromResult(false);
    private async Task<bool> SendAsync(RereviewPackageService.Upload upload, bool replay)
    {
        Action? completion = null;
        if (!RereviewPackageService.IsCurrent(upload.Snapshot)) { Invalidate(); return false; }
        ParentRefreshRequired=true;
        long generation = Interlocked.Read(ref _generation);
        _busy = true;
        await OnUiAsync(() => { if (Current(generation)) { _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null); } });
        if (!Current(generation)) return false;
        try
        {
            var result = await RereviewPackageService.SendAsync(upload, replay);
            bool success = false;
            await OnUiAsync(() => {
                if (!Current(generation)) return;
                if (!RereviewPackageService.IsCurrent(upload.Snapshot)) { Invalidate(); return; }
                if (!result.Success)
                {
                    _pending = result.OutcomeUncertain ? upload : null;
                    _recovery = result.OutcomeUncertain ? RereviewPackageRecovery.RetryPending : result.ReloadRequired ? RereviewPackageRecovery.ReloadRequired : RereviewPackageRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error); return;
                }
                _pending = null; _snapshot = result.Snapshot; _recovery = RereviewPackageRecovery.None;
                _view.BindSnapshot(_snapshot!, false); _view.SetRecovery(_recovery);
                _view.SetOutcome(En ? "The anonymous files have been saved." : "Đã lưu bộ tài liệu ẩn danh tái phản biện.");
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, "", false, En ? "The anonymous files have been saved." : "Đã lưu bộ tài liệu ẩn danh tái phản biện.");
                success = true;
            });
            return success;
        }
        catch (Exception)
        {
            await OnUiAsync(() => { if (!Current(generation)) return; _pending = upload; _recovery = RereviewPackageRecovery.RetryPending;
                _view.SetRecovery(_recovery); _view.SetError(En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả lưu. Thử lại yêu cầu này."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả lưu. Thử lại yêu cầu này."); });
            return false;
        }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }
    public async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (_disposed || _busy || _snapshot == null || _view.SelectedFileKey is not string key) return false;
        var snapshot = _snapshot;
        if (!RereviewPackageService.IsCurrent(snapshot)) { Invalidate(); return false; }
        long generation = Interlocked.Read(ref _generation);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await RereviewPackageService.DownloadAsync(snapshot, key, path, overwrite);
            bool success = false;
            await OnUiAsync(() => { if (!Current(generation)) return; if (!result.Success) _view.SetError(result.Error); success = result.Success; });
            return success;
        }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    private RereviewPackageFile? Selected() => _snapshot != null && RereviewPackageService.IsCurrent(_snapshot)
        ? _snapshot.Files.SingleOrDefault(f => f.Key == _view.SelectedFileKey) : null;
    private async void Download(object? sender, EventArgs e)
    {
        var file = Selected(); if (file == null || _busy) return;
        using var dialog = new SaveFileDialog { FileName = Path.GetFileName(file.Name.Replace('\\', '/')), OverwritePrompt = true, Filter = "All files (*.*)|*.*" };
        if (dialog.ShowDialog(_host) == DialogResult.OK) await DownloadSelectedAsync(dialog.FileName, true);
    }
    private async void OpenFile(object? sender, EventArgs e)
    {
        var file = Selected(); if (file == null || _busy) return;
        string name = Path.GetFileName(file.Name.Replace('\\', '/'));
        if (!new[] { ".pdf", ".doc", ".docx" }.Contains(Path.GetExtension(name).ToLowerInvariant())) { _view.SetError("Hãy tải xuống để mở loại file này."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_Rereview", Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(directory); string path = Path.Combine(directory, name);
            if (await DownloadSelectedAsync(path) && _snapshot != null && RereviewPackageService.IsCurrent(_snapshot) && !_disposed)
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex) { if (!_disposed && !_host.IsDisposed) _view.SetError(ex.Message); }
    }
    private void Invalidate()
    {
        long generation = Interlocked.Increment(ref _generation);
        void Clear() { if (!Current(generation)) return; _snapshot = null; _pending = null; _busy = false; _recovery = RereviewPackageRecovery.None;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null);
            _view.SetError(En ? "Session or role changed. Reopen the dossier." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ."); }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private bool Current(long g) => !_disposed && !_host.IsDisposed && g == Interlocked.Read(ref _generation);
    private Task OnUiAsync(Action action)
    {
        if (_disposed || _host.IsDisposed) return Task.CompletedTask;
        if (!_host.InvokeRequired) { action(); return Task.CompletedTask; }
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => completion.TrySetResult(); _host.Disposed += disposed;
        try { _host.BeginInvoke((Action)(() => { try { if (!_disposed && !_host.IsDisposed) action(); completion.TrySetResult(); }
            catch (Exception ex) { completion.TrySetException(ex); } finally { _host.Disposed -= disposed; } })); }
        catch (InvalidOperationException) { _host.Disposed -= disposed; completion.TrySetResult(); }
        return completion.Task;
    }
    private async void Reload(object? sender, EventArgs e) => await LoadAsync();
    private async void Save(object? sender, EventArgs e) => await SaveAsync();
    private async void Retry(object? sender, EventArgs e) => await RetryAsync();
    private void ViewDisposed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; Interlocked.Increment(ref _generation); _snapshot = null; _pending = null;
        _view.ReloadRequested -= Reload; _view.SavePackageRequested -= Save; _view.RetryRequested -= Retry;
        _view.OpenFileRequested -= OpenFile; _view.DownloadFileRequested -= Download; _host.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
