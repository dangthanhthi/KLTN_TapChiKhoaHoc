using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class ReviewPreparationPresenter : IDisposable
{
    private readonly FrmChuanBiPhanBien _view;
    private readonly int _articleId;
    private ReviewPreparationSnapshot? _snapshot;
    private long _request;
    private bool _busy, _disposed;

    public ReviewPreparationPresenter(FrmChuanBiPhanBien view, int articleId)
    {
        _view = view; _articleId = articleId; _ = view.Handle;
        view.ClearSnapshot();
        view.ReloadRequested += Reload;
        view.UploadAnonymousRequested += Upload;
        view.InviteRequested += Invite;
        view.OpenFileRequested += OpenFile;
        view.DownloadFileRequested += SaveFile;
        view.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += Invalidate;
        JournalApiClient.OnSessionExpired += Invalidate;
    }

    public async Task LoadAsync()
    {
        if (_disposed || _view.IsDisposed || _busy) return;
        long request = Interlocked.Increment(ref _request);
        bool preserve = _snapshot != null;
        if (!preserve) _view.ClearSnapshot();
        _view.RequireReload(true);
        _busy = true; _view.SetBusy(true);
        try
        {
            var result = await Task.Run(() => ReviewPreparationService.Read(_articleId));
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!result.Success) { _view.SetError(result.Error); return; }
                if (!ReviewPreparationService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                preserve = preserve && _snapshot?.Revision == result.Snapshot!.Revision
                    && _snapshot.SourceFileId == result.Snapshot.SourceFileId && _snapshot.Round == result.Snapshot.Round;
                _snapshot = result.Snapshot;
                _view.BindSnapshot(_snapshot!, preserveDraft: preserve);
                _view.RequireReload(false);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); } }); }
    }

    internal bool ParentRefreshRequired {get;private set;}
    internal int? InvitedArticleId { get; private set; }

    internal async Task<bool> ExecuteAsync(bool upload)
    {
        Action? completion = null;
        if (_disposed || _busy || _view.IsDisposed || _snapshot == null || _view.ReloadRequired) return false;
        var snapshot = _snapshot;
        if (!ReviewPreparationService.IsCurrent(snapshot)) { Invalidate(); return false; }
        var draft = _view.Draft;
        long request = Interlocked.Read(ref _request);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            ParentRefreshRequired=true;
            var result = upload ? await ReviewPreparationService.UploadAnonymousAsync(snapshot, draft, Guid.NewGuid())
                : await ReviewPreparationService.InviteAsync(snapshot, draft, Guid.NewGuid());
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ReviewPreparationService.IsCurrent(snapshot)) { Invalidate(); return; }
                if (!result.Success) { _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, result.Error); return; }
                if (!upload && result.Snapshot?.Assignments.Count is not > 0)
                {
                    _view.SetError(En ? "The system has not confirmed the review assignments. Reload the manuscript."
                        : "Hệ thống chưa xác nhận các phân công phản biện. Hãy tải lại bài báo."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, En ? "The system has not confirmed the review assignments. Reload the manuscript."
                        : "Hệ thống chưa xác nhận các phân công phản biện. Hãy tải lại bài báo.");
                    return;
                }
                _snapshot = result.Snapshot;
                _view.BindSnapshot(_snapshot!, preserveDraft: true);
                if (!upload)
                {
                    InvitedArticleId = _articleId;
                    completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_view, _snapshot!.ArticleCode, true,
                        En ? "Review assignments recorded and invitation emails queued."
                            : "Đã ghi nhận phân công và gửi thư mời phản biện.");
                }
                if (upload)
                    completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_view, _snapshot!.ArticleCode, false,
                        En ? "Anonymous manuscript saved." : "Đã lưu bản thảo ẩn danh.");
                success = true;
            });
            return success;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) { _view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, ex.Message); } }); return false; }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); completion?.Invoke(); } }); }
    }

    internal async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (_disposed || _busy || _snapshot == null || !_view.SelectedFileId.HasValue) return false;
        var snapshot = _snapshot; int fileId = _view.SelectedFileId.Value;
        if (!ReviewPreparationService.IsCurrent(snapshot)) { Invalidate(); return false; }
        long request = Interlocked.Read(ref _request);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await ReviewPreparationService.DownloadFileAsync(snapshot, fileId, path, overwrite);
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ReviewPreparationService.IsCurrent(snapshot)) { Invalidate(); return; }
                if (!result.Success) _view.SetError(result.Error);
                success = result.Success;
            });
            return success;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) _view.SetError(ex.Message); }); return false; }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); } }); }
    }
    private async void Reload(object? sender, EventArgs e) => await LoadAsync();
    private async void Upload(object? sender, EventArgs e) => await ExecuteAsync(upload: true);
    private async void Invite(object? sender, EventArgs e) => await ExecuteAsync(upload: false);
    private ReviewPreparationFile? SelectedFile() => _snapshot != null && ReviewPreparationService.IsCurrent(_snapshot)
        ? _snapshot.Files.SingleOrDefault(f => f.FileId == _view.SelectedFileId) : null;
    private static string SafeName(ReviewPreparationFile file)
    {
        string name = Path.GetFileName(file.Name.Replace('\\', '/'));
        foreach (char ch in Path.GetInvalidFileNameChars()) name = name.Replace(ch, '_');
        return string.IsNullOrWhiteSpace(name) ? "review-file" : name;
    }
    private async void SaveFile(object? sender, EventArgs e)
    {
        var file = SelectedFile(); if (file == null || _busy) return;
        using var dialog = new SaveFileDialog { FileName = SafeName(file), OverwritePrompt = true, Filter = "All files (*.*)|*.*" };
        if (dialog.ShowDialog(_view) == DialogResult.OK) await DownloadSelectedAsync(dialog.FileName, true);
    }
    private async void OpenFile(object? sender, EventArgs e)
    {
        var file = SelectedFile(); if (file == null || _busy) return;
        string name = SafeName(file);
        if (!new[] { ".pdf", ".docx", ".doc", ".txt", ".rtf" }.Contains(Path.GetExtension(name).ToLowerInvariant()))
        { _view.SetError(En ? "Download this file to open it." : "Hãy tải xuống để mở loại file này."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_Review", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, name);
        try
        {
            Directory.CreateDirectory(directory);
            if (!await DownloadSelectedAsync(path)) return;
            if (_disposed || _view.IsDisposed || _snapshot == null || !ReviewPreparationService.IsCurrent(_snapshot)) return;
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex) { if (!_disposed && !_view.IsDisposed) _view.SetError(ex.Message); }
        finally
        { try { if (!File.Exists(path) && Directory.Exists(directory)) Directory.Delete(directory); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
    }
    private void Invalidate()
    {
        Interlocked.Increment(ref _request);
        if (_disposed || _view.IsDisposed) return;
        void Clear()
        {
            if (_disposed || _view.IsDisposed) return;
            _snapshot = null; _busy = false; _view.ClearSnapshot(); _view.SetBusy(false);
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
        _disposed = true; Interlocked.Increment(ref _request); _snapshot = null;
        _view.ReloadRequested -= Reload; _view.UploadAnonymousRequested -= Upload; _view.InviteRequested -= Invite;
        _view.OpenFileRequested -= OpenFile; _view.DownloadFileRequested -= SaveFile; _view.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
