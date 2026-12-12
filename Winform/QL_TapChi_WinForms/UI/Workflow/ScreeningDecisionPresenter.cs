using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

/// <summary>Real EIC screening commands. No preview or generic post-review decision route.</summary>
public sealed class ScreeningDecisionPresenter : IDisposable
{
    private readonly FrmDuyetSoDuyetBaiBao _view;
    private readonly int _articleId;
    private ScreeningDossierSnapshot? _snapshot;
    private ScreeningServerDocument? _document;
    private long _request;
    private bool _busy, _disposed;
    private bool _reloadRequired;

    public ScreeningDecisionPresenter(FrmDuyetSoDuyetBaiBao view, int articleId)
    {
        _view = view; _articleId = articleId;
        _ = view.Handle;
        view.ClearDossier();
        view.ReloadRequested += Reload;
        view.DecideRequested += Decide;
        view.OpenFileRequested += OpenFile;
        view.DownloadFileRequested += SaveFile;
        view.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += InvalidateAccess;
        JournalApiClient.OnSessionExpired += InvalidateAccess;
    }

    public async Task LoadAsync()
    {
        if (_disposed || _view.IsDisposed || _busy) return;
        long request = Interlocked.Increment(ref _request);
        var before = _document;
        var restoreDraft = before == null ? null : _view.CaptureEditingState();
        _reloadRequired = true;
        _view.RequireReload(true);
        if (before == null) _view.ClearDossier();
        _busy = true; _view.SetBusy(true);
        try
        {
            var snapshot = await Task.Run(() => ScreeningDossierService.LoadForEic(_articleId));
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ScreeningDossierService.IsCurrent(snapshot)) { InvalidateAccess(); return; }
                if (!snapshot.Success || snapshot.ServerFlow == null)
                {
                    _view.SetError(snapshot.Error ?? snapshot.ServerFlowError
                        ?? (En ? "The versioned screening API is not available on this server." : "Chức năng duyệt sơ bộ chưa được hỗ trợ. Liên hệ quản trị viên để cập nhật."));
                    return;
                }
                bool sameSource = before != null && before.ArticleId == snapshot.ArticleId
                    && before.Revision == snapshot.ServerFlow.Revision && before.SourceFileId == snapshot.ServerFlow.SourceFileId;
                _snapshot = snapshot; _document = snapshot.ServerFlow;
                _view.BindDossier(snapshot, _document, ScreeningServerService.GetDecisionPermissions(_document));
                if (sameSource) restoreDraft?.Invoke();
                _reloadRequired = false;
                _view.RequireReload(false);
                var errors = new[] { snapshot.Files.Error, snapshot.Workflow.Error, snapshot.Coauthors.Error, snapshot.History.Error }
                    .Where(s => !string.IsNullOrWhiteSpace(s));
                _view.SetError(string.Join(Environment.NewLine, errors));
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); } }); }
    }

    internal bool ParentRefreshRequired {get;private set;}

    internal async Task<bool> DecideAsync()
    {
        Action? completion = null;
        if (_disposed || _busy || _reloadRequired || _document == null || _snapshot == null || _view.IsDisposed) return false;
        var document = _document;
        if (!ScreeningServerService.IsCurrent(document) || !ScreeningDossierService.IsCurrent(_snapshot))
        { InvalidateAccess(); return false; }
        string? decision = _view.DecisionCode;
        if (decision == null) { _view.SetError(En ? "Choose a decision." : "Chọn quyết định trước khi xác nhận."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, En ? "Choose a decision." : "Chọn quyết định trước khi xác nhận."); return false; }
        long request = Interlocked.Read(ref _request);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            ParentRefreshRequired=true;
            var result = await ScreeningServerService.DecideAsync(document, decision, _view.DecisionReason, Guid.NewGuid());
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ScreeningServerService.IsCurrent(document)) { InvalidateAccess(); return; }
                if (!result.Success) { _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, result.Error); return; }
                _document = result.Document!;
                _view.BindDecisionResult(_document, ScreeningServerService.GetDecisionPermissions(_document));
                success = true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_view, "JST-" + _articleId.ToString("D4"), true,
                    _view.DecisionResultSummary);
            });
            return success;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) { _view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, ex.Message); } }); return false; }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); completion?.Invoke(); } }); }
    }

    internal async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (_disposed || _busy || _snapshot == null || _view.SelectedFileKey == null) return false;
        var snapshot = _snapshot; string key = _view.SelectedFileKey;
        if (!ScreeningDossierService.IsCurrent(snapshot)) { InvalidateAccess(); return false; }
        long request = Interlocked.Read(ref _request);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await ScreeningDossierService.DownloadFileAsync(snapshot, key, path, overwrite);
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ScreeningDossierService.IsCurrent(snapshot)) { InvalidateAccess(); return; }
                if (!result.Success) _view.SetError(result.Error);
                success = result.Success;
            });
            return success;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) _view.SetError(ex.Message); }); return false; }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); } }); }
    }

    private async void Reload(object? sender, EventArgs e) => await LoadAsync();
    private async void Decide(object? sender, EventArgs e) => await DecideAsync();
    private ScreeningFileInfo? SelectedFile() => _snapshot != null && ScreeningDossierService.IsCurrent(_snapshot)
        ? _snapshot.AllFiles.SingleOrDefault(f => f.Key == _view.SelectedFileKey) : null;
    private static string SafeName(ScreeningFileInfo file)
    {
        string name = Path.GetFileName(file.FileName.Replace('\\', '/'));
        foreach (char ch in Path.GetInvalidFileNameChars()) name = name.Replace(ch, '_');
        return string.IsNullOrWhiteSpace(name) ? "screening-file" : name;
    }
    private async void SaveFile(object? sender, EventArgs e)
    {
        var file = SelectedFile();
        if (file == null || _busy) return;
        using var dialog = new SaveFileDialog { FileName = SafeName(file), Filter = "All files (*.*)|*.*", OverwritePrompt = true };
        if (dialog.ShowDialog(_view) == DialogResult.OK) await DownloadSelectedAsync(dialog.FileName, true);
    }
    private async void OpenFile(object? sender, EventArgs e)
    {
        var file = SelectedFile();
        if (file == null || _busy) return;
        string name = SafeName(file);
        if (!new[] { ".pdf", ".docx", ".doc", ".txt", ".rtf" }.Contains(Path.GetExtension(name).ToLowerInvariant()))
        { _view.SetError(En ? "Download this file to open it." : "Hãy tải xuống để mở loại file này."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_Screening", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, name);
        try
        {
            Directory.CreateDirectory(directory);
            if (!await DownloadSelectedAsync(path)) return;
            if (_disposed || _view.IsDisposed || _snapshot == null || !ScreeningDossierService.IsCurrent(_snapshot)) return;
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex) { if (!_disposed && !_view.IsDisposed) _view.SetError(ex.Message); }
        finally
        {
            try { if (!File.Exists(path) && Directory.Exists(directory)) Directory.Delete(directory); }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }
    private void InvalidateAccess()
    {
        Interlocked.Increment(ref _request);
        if (_disposed || _view.IsDisposed) return;
        void Clear()
        {
            if (_disposed || _view.IsDisposed) return;
            _snapshot = null; _document = null; _busy = false;
            _view.ClearDossier(); _view.SetBusy(false);
            _view.SetError(En ? "Session or role changed. Reopen the dossier." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại hồ sơ.");
        }
        if (_view.InvokeRequired) { try { _view.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } }
        else Clear();
    }
    private bool Current(long request) => !_disposed && !_view.IsDisposed && request == Interlocked.Read(ref _request);
    private Task OnUiAsync(Action action)
    {
        if (_disposed || _view.IsDisposed) return Task.CompletedTask;
        if (!_view.InvokeRequired) { action(); return Task.CompletedTask; }
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => completion.TrySetResult();
        _view.Disposed += disposed;
        try
        {
            _view.BeginInvoke(new Action(() =>
            {
                try { if (!_disposed && !_view.IsDisposed) action(); completion.TrySetResult(); }
                catch (Exception ex) { completion.TrySetException(ex); }
                finally { _view.Disposed -= disposed; }
            }));
        }
        catch (InvalidOperationException) { _view.Disposed -= disposed; completion.TrySetResult(); }
        return completion.Task;
    }
    private static bool En => LanguageService.CurrentLanguage == "en";
    private void ViewDisposed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; Interlocked.Increment(ref _request);
        _snapshot = null; _document = null;
        _view.ReloadRequested -= Reload; _view.DecideRequested -= Decide;
        _view.OpenFileRequested -= OpenFile; _view.DownloadFileRequested -= SaveFile;
        _view.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= InvalidateAccess;
        JournalApiClient.OnSessionExpired -= InvalidateAccess;
    }
}
