using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class SupplementalReviewPresenter : IDisposable
{
    private readonly ISupplementalReviewView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private sealed record Pending(SupplementalReviewSnapshot Snapshot, string Action, SupplementalReviewDraft? Draft, string Reason, Guid RequestId);
    private SupplementalReviewSnapshot? _snapshot;
    private Pending? _pending;
    private SupplementalReviewRecovery _recovery;
    private bool _busy, _disposed;
    private long _generation;
    public bool ParentRefreshRequired {get;private set;}
    public SupplementalReviewPresenter(ISupplementalReviewView view, int articleId)
    {
        _view = view; _host = view as Control ?? throw new ArgumentException("View must be a WinForms control.");
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        view.ClearSnapshot(); view.SetRecovery(SupplementalReviewRecovery.None);
        view.ReloadRequested += Reload; view.ProposeRequested += Propose; view.ApproveRequested += Approve;
        view.ReturnRequested += Return; view.InviteRequested += Invite; view.CancelRequested += Cancel; view.RetryRequested += Retry;
        view.OpenFileRequested += OpenFile; view.DownloadFileRequested += DownloadFile;
        _host.Disposed += ViewDisposed; AuthService.OnRoleModeChanged += Invalidate; JournalApiClient.OnSessionExpired += Invalidate;
    }
    private bool Current(long g) => !_disposed && !_host.IsDisposed && g == Interlocked.Read(ref _generation);
    private Task Ui(Action action) => RereviewPackageHost.OnUiAsync(_host, action);
    public Task LoadAsync()=>LoadCoreAsync(null);
    internal Task LoadAsync(SupplementalReviewSnapshot source)=>LoadCoreAsync(source);
    private async Task LoadCoreAsync(SupplementalReviewSnapshot? source)
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        if (_host.InvokeRequired) { Task? op = null; await Ui(() => op = LoadCoreAsync(source)); if (op != null) await op; return; }
        long g = Interlocked.Increment(ref _generation); bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = SupplementalReviewRecovery.ReloadRequired;
        if (!preserve) { _snapshot = null; _view.ClearSnapshot(); }
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = source==null?await Task.Run(() => SupplementalReviewService.Read(_articleId))
                :source.ArticleId==_articleId&&SupplementalReviewService.IsCurrent(source)?new SupplementalReviewResult(true,null,source)
                :new SupplementalReviewResult(false,"Hồ sơ hoặc thông tin đăng nhập không còn khớp. Mở lại hồ sơ.",null);
            await Ui(() => { if (!Current(g)) return; if (!result.Success) { _view.SetError(result.Error); return; }
                if (!SupplementalReviewService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot; _recovery = _pending == null ? SupplementalReviewRecovery.None : SupplementalReviewRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserve); _view.SetRecovery(_recovery); });
        }
        catch (Exception ex) { await Ui(() => { if (Current(g)) _view.SetError(ex.Message); }); }
        finally { await Ui(() => { if (Current(g)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    public Task<bool> ExecuteAsync(string action)
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired) return UiTask(() => ExecuteAsync(action));
        if (_disposed || _host.IsDisposed || _busy || _snapshot == null || _recovery != SupplementalReviewRecovery.None) return Task.FromResult(false);
        if (!SupplementalReviewService.IsCurrent(_snapshot)) { Invalidate(); return Task.FromResult(false); }
        if (action is not ("Propose" or "Approve" or "Return" or "Invite" or "Cancel")) return Task.FromResult(false);
        return Send(new(_snapshot, action, action == "Propose" ? _view.Draft : null,
            action is "Approve" or "Return" or "Cancel" ? _view.DecisionReason : "", Guid.NewGuid()), false);
    }
    public Task<bool> RetryAsync()
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired) return UiTask(RetryAsync);
        if (_disposed || _host.IsDisposed || _busy || _pending == null) return Task.FromResult(false);
        return Send(_pending, true);
    }
    private async Task<bool> Send(Pending p, bool replay)
    {
        Action? completion = null;
        if (!SupplementalReviewService.IsCurrent(p.Snapshot)) { Invalidate(); return false; }
        ParentRefreshRequired=true;
        long g = Interlocked.Read(ref _generation); _busy = true;
        await Ui(() => { if (Current(g)) { _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null); } });
        try
        {
            var result = replay ? await SupplementalReviewService.RetryAsync(p.Snapshot, p.Action, p.Draft, p.Reason, p.RequestId)
                : await SupplementalReviewService.ExecuteAsync(p.Snapshot, p.Action, p.Draft, p.Reason, p.RequestId);
            bool success = false;
            await Ui(() => { if (!Current(g)) return; if (!SupplementalReviewService.IsCurrent(p.Snapshot)) { Invalidate(); return; }
                if (!result.Success) { _pending = result.OutcomeUncertain ? p : null;
                    _recovery = result.OutcomeUncertain ? SupplementalReviewRecovery.RetryPending : result.ReloadRequired ? SupplementalReviewRecovery.ReloadRequired : SupplementalReviewRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error); return; }
                _pending = null; _snapshot = result.Snapshot; _recovery = SupplementalReviewRecovery.None;
                _view.BindSnapshot(_snapshot!, false); _view.SetRecovery(_recovery);
                bool en = LanguageService.CurrentLanguage == "en";
                _view.SetOutcome(p.Action switch {
                    "Propose" => en ? "Submitted to Editor-in-Chief for approval." : "Đã trình yêu cầu phản biện bổ sung lên Tổng biên tập.",
                    "Approve" => en ? "Supplemental review approved." : "Đã phê duyệt yêu cầu phản biện bổ sung.",
                    "Return" => en ? "Returned to editor for adjustment." : "Đã trả lại yêu cầu để Biên tập viên điều chỉnh.",
                    "Cancel" => en ? "Supplemental request cancelled." : "Đã hủy yêu cầu phản biện bổ sung.",
                    _ => en ? "Assignment created and invitation queued." : "Đã phân công và gửi thư mời phản biện bổ sung." }); success = true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, _snapshot!.ArticleCode, p.Action is "Propose" or "Approve" or "Return" or "Cancel" or "Invite");
            }); return success;
        }
        catch (Exception) { await Ui(() => { if (Current(g)) { _pending = p; _recovery = SupplementalReviewRecovery.RetryPending;
            _view.SetRecovery(_recovery); _view.SetError("Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); } }); return false; }
        finally { await Ui(() => { if (Current(g)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }
    private SupplementalReviewFile? SelectedFile() => _snapshot != null && SupplementalReviewService.IsCurrent(_snapshot)
        ? _snapshot.Basis?.Files.SingleOrDefault(f => f.Key == _view.SelectedFileKey) : null;
    public async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired) return await UiTask(() => DownloadSelectedAsync(path, overwrite));
        if (_disposed || _busy || _snapshot == null || _recovery != SupplementalReviewRecovery.None || SelectedFile() is not { } file) return false;
        var snapshot = _snapshot; long g = Interlocked.Read(ref _generation); _busy = true; _view.SetBusy(true); _view.SetError(null);
        try { var result = await SupplementalReviewService.DownloadAsync(snapshot, file.Key, path, overwrite); bool ok = false;
            await Ui(() => { if (!Current(g)) return; if (!SupplementalReviewService.IsCurrent(snapshot)) { Invalidate(); return; }
                if (!result.Success) _view.SetError(result.Error); ok = result.Success; }); return ok; }
        catch (Exception ex) { await Ui(() => { if (Current(g)) _view.SetError(ex.Message); }); return false; }
        finally { await Ui(() => { if (Current(g)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    private async void DownloadFile(object? s, EventArgs e)
    {
        var file = SelectedFile(); if (file == null || _busy) return;
        using var dialog = new SaveFileDialog { FileName = Path.GetFileName(file.Name.Replace('\\', '/')), Filter = "All files (*.*)|*.*", OverwritePrompt = true };
        if (dialog.ShowDialog(_host) == DialogResult.OK) await DownloadSelectedAsync(dialog.FileName, true);
    }
    private async void OpenFile(object? s, EventArgs e)
    {
        var file = SelectedFile(); if (file == null || _busy) return;
        string name = Path.GetFileName(file.Name.Replace('\\', '/'));
        if (!new[] { ".pdf", ".doc", ".docx" }.Contains(Path.GetExtension(name).ToLowerInvariant())) { _view.SetError("Tải file xuống để mở."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_SupplementalReview", Guid.NewGuid().ToString("N"));
        try { Directory.CreateDirectory(directory); string path = Path.Combine(directory, name);
            if (await DownloadSelectedAsync(path)) await Ui(() => { if (_snapshot != null && SupplementalReviewService.IsCurrent(_snapshot)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }); }
        catch (Exception ex) { await Ui(() => _view.SetError(ex.Message)); }
    }
    private async Task<bool> UiTask(Func<Task<bool>> action) { Task<bool>? op = null; await Ui(() => op = action()); return op != null && await op; }
    private void Invalidate()
    {
        long g = Interlocked.Increment(ref _generation);
        void Clear() { if (!Current(g)) return; _pending = null; _snapshot = null; _busy = false; _recovery = SupplementalReviewRecovery.None;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null); _view.SetError("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ."); }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private async void Reload(object? s, EventArgs e) => await LoadAsync();
    private async void Propose(object? s, EventArgs e) => await ExecuteAsync("Propose");
    private async void Approve(object? s, EventArgs e) => await ExecuteAsync("Approve");
    private async void Return(object? s, EventArgs e) => await ExecuteAsync("Return");
    private async void Invite(object? s, EventArgs e) => await ExecuteAsync("Invite");
    private async void Cancel(object? s, EventArgs e) => await ExecuteAsync("Cancel");
    private async void Retry(object? s, EventArgs e) => await RetryAsync();
    private void ViewDisposed(object? s, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; Interlocked.Increment(ref _generation); _pending = null; _snapshot = null;
        _view.ReloadRequested -= Reload; _view.ProposeRequested -= Propose; _view.ApproveRequested -= Approve; _view.ReturnRequested -= Return;
        _view.InviteRequested -= Invite; _view.CancelRequested -= Cancel; _view.RetryRequested -= Retry; _view.OpenFileRequested -= OpenFile; _view.DownloadFileRequested -= DownloadFile;
        _host.Disposed -= ViewDisposed; AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
