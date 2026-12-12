using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class InitialReviewDecisionPresenter : IDisposable
{
    private readonly IInitialReviewDecisionView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private InitialReviewDecisionSnapshot? _snapshot;
    private sealed record Pending(InitialReviewDecisionSnapshot Snapshot, string Action, InitialReviewProposalDraft? Proposal,
        InitialReviewDecisionDraft? Decision, Guid RequestId);
    private Pending? _pending;
    internal bool ParentRefreshRequired {get;private set;}
    private InitialReviewDecisionRecovery _recovery;
    private long _generation;
    private bool _busy, _disposed;
    private static bool En => LanguageService.CurrentLanguage == "en";

    public InitialReviewDecisionPresenter(IInitialReviewDecisionView view, int articleId)
    {
        _view = view; _host = view as Control ?? throw new ArgumentException("View must be a WinForms control.", nameof(view));
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        view.ClearSnapshot(); view.SetRecovery(InitialReviewDecisionRecovery.None);
        view.ReloadRequested += Reload; view.SaveProposalRequested += Save; view.SubmitRequested += Submit; view.DecideRequested += Decide;
        view.RetryRequested += Retry; view.OpenFileRequested += OpenFile; view.DownloadFileRequested += DownloadFile;
        _host.Disposed += ViewDisposed; AuthService.OnRoleModeChanged += Invalidate; JournalApiClient.OnSessionExpired += Invalidate;
    }
    public Task LoadAsync()=>LoadCoreAsync(null);
    internal Task LoadAsync(InitialReviewDecisionSnapshot source)=>LoadCoreAsync(source);
    private async Task LoadCoreAsync(InitialReviewDecisionSnapshot? source)
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        if (_host.InvokeRequired)
        {
            Task? load = null; await OnUiAsync(() => load = LoadCoreAsync(source));
            if (load != null) await load;
            return;
        }
        long generation = Interlocked.Increment(ref _generation); bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = InitialReviewDecisionRecovery.ReloadRequired;
        if (!preserve) { _snapshot = null; _view.ClearSnapshot(); }
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = source==null?await Task.Run(() => InitialReviewDecisionService.Read(_articleId))
                :source.ArticleId==_articleId&&InitialReviewDecisionService.IsCurrent(source)?new InitialReviewDecisionResult(true,null,source)
                :new InitialReviewDecisionResult(false,"Hồ sơ hoặc thông tin đăng nhập không còn khớp. Mở lại hồ sơ.",null);
            await OnUiAsync(() => {
                if (!Current(generation)) return;
                if (!result.Success) { _view.SetError(result.Error); return; }
                if (!InitialReviewDecisionService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot; _recovery = _pending == null ? InitialReviewDecisionRecovery.None : InitialReviewDecisionRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserve); _view.SetRecovery(_recovery);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    public Task<bool> ExecuteAsync(string action)
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired) return OnUiTaskAsync(() => ExecuteAsync(action));
        if (_disposed || _busy || _snapshot == null || _host.IsDisposed) return Task.FromResult(false);
        if (!InitialReviewDecisionService.IsCurrent(_snapshot)) { Invalidate(); return Task.FromResult(false); }
        if (_recovery != InitialReviewDecisionRecovery.None)
        { _view.SetError(En ? "Use 'Retry' to check the previous request." : "Bấm 'Thử lại' để kiểm tra yêu cầu trước."); return Task.FromResult(false); }
        if (action is not ("SaveProposal" or "Submit" or "Decide")) return Task.FromResult(false);
        // Capture once. Retry uses these exact immutable values, even after a read or a language change.
        return SendAsync(new(_snapshot, action, action == "Decide" ? null : _view.ProposalDraft,
            action == "Decide" ? _view.DecisionDraft : null, Guid.NewGuid()), false);
    }
    public Task<bool> RetryAsync()
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired) return OnUiTaskAsync(RetryAsync);
        if (_disposed || _busy || _pending == null || _host.IsDisposed) return Task.FromResult(false);
        if (!InitialReviewDecisionService.IsCurrent(_pending.Snapshot)) { Invalidate(); return Task.FromResult(false); }
        return SendAsync(_pending, true);
    }
    private async Task<bool> SendAsync(Pending command, bool retry)
    {
        Action? completion = null;
        ParentRefreshRequired=true;
        long generation = Interlocked.Read(ref _generation); _busy = true;
        _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = retry
                ? await InitialReviewDecisionService.RetryAsync(command.Snapshot, command.Action, command.Proposal, command.Decision, command.RequestId)
                : await InitialReviewDecisionService.ExecuteAsync(command.Snapshot, command.Action, command.Proposal, command.Decision, command.RequestId);
            bool success = false;
            await OnUiAsync(() => {
                if (!Current(generation)) return;
                if (!InitialReviewDecisionService.IsCurrent(command.Snapshot)) { Invalidate(); return; }
                if (!result.Success)
                {
                    _pending = result.OutcomeUncertain ? command : null;
                    _recovery = result.OutcomeUncertain ? InitialReviewDecisionRecovery.RetryPending
                        : result.ReloadRequired ? InitialReviewDecisionRecovery.ReloadRequired : InitialReviewDecisionRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error); return;
                }
                _pending = null; _snapshot = result.Snapshot; _recovery = InitialReviewDecisionRecovery.None;
                _view.BindSnapshot(_snapshot!, false); _view.SetRecovery(_recovery);
                _view.SetOutcome(command.Action switch {
                    "SaveProposal" => En ? "Proposal draft saved." : "Đã lưu nháp tờ trình.",
                    "Submit" => En ? "Submitted to the Editor-in-Chief for approval." : "Đã trình tờ trình lên Tổng biên tập.",
                    _ when command.Decision?.Decision.Decision == "ReturnToEditor" => En ? "Returned to the editor for supplementation." : "Đã trả lại tờ trình để Biên tập viên bổ sung.",
                    _ => En ? "Decision recorded successfully." : "Đã ban hành quyết định xử lý bài báo." });
                success = true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, _snapshot!.ArticleCode, command.Action is "Submit" or "Decide");
            });
            return success;
        }
        catch (Exception)
        {
            await OnUiAsync(() => { if (!Current(generation)) return;
                _pending = command; _recovery = InitialReviewDecisionRecovery.RetryPending;
                _view.SetRecovery(_recovery); _view.SetError(En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); });
            return false;
        }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }
    public async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired) return await OnUiTaskAsync(() => DownloadSelectedAsync(path, overwrite));
        if (_disposed || _busy || _snapshot == null || _view.SelectedFileId is not int id) return false;
        var snapshot = _snapshot; if (!InitialReviewDecisionService.IsCurrent(snapshot)) { Invalidate(); return false; }
        long generation = Interlocked.Read(ref _generation); _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await InitialReviewDecisionService.DownloadAsync(snapshot, id, path, overwrite); bool ok = false;
            await OnUiAsync(() => { if (!Current(generation)) return;
                if (!InitialReviewDecisionService.IsCurrent(snapshot)) { Invalidate(); return; }
                if (!result.Success) _view.SetError(result.Error); ok = result.Success; }); return ok;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); return false; }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); } }); }
    }
    private RevisionIntakeFile? SelectedFile() => _snapshot == null || !InitialReviewDecisionService.IsCurrent(_snapshot) ? null
        : (_snapshot.WorkRole == "EIC" && _snapshot.Proposal != null ? _snapshot.Proposal.Evidence.Files : _snapshot.Evidence.Files)
            .SingleOrDefault(f => f.FileId == _view.SelectedFileId);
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
        { _view.SetError(En ? "Download this file to open it." : "Tải file này xuống để mở."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_InitialReviewProposals", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, name);
        try { Directory.CreateDirectory(directory);
            if (await DownloadSelectedAsync(path)) await OnUiAsync(() => {
                if (!_disposed && _snapshot != null && InitialReviewDecisionService.IsCurrent(_snapshot))
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }); }
        catch (Exception ex) { await OnUiAsync(() => _view.SetError(ex.Message)); }
    }
    private async void Reload(object? s, EventArgs e) => await LoadAsync();
    private async void Save(object? s, EventArgs e) => await ExecuteAsync("SaveProposal");
    private async void Submit(object? s, EventArgs e) => await ExecuteAsync("Submit");
    private async void Decide(object? s, EventArgs e) => await ExecuteAsync("Decide");
    private async void Retry(object? s, EventArgs e) => await RetryAsync();
    private bool Current(long generation) => !_disposed && !_host.IsDisposed && generation == Interlocked.Read(ref _generation);
    private void Invalidate()
    {
        long generation = Interlocked.Increment(ref _generation);
        void Clear() { if (!Current(generation)) return; _snapshot = null; _pending = null; _busy = false; _recovery = InitialReviewDecisionRecovery.None;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null);
            _view.SetError(En ? "Session or role changed. Reopen the dossier." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ."); }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private async Task<bool> OnUiTaskAsync(Func<Task<bool>> action)
    {
        Task<bool>? operation = null;
        await OnUiAsync(() => operation = action());
        return operation != null && await operation;
    }
    private Task OnUiAsync(Action action)
    {
        if (_disposed || _host.IsDisposed) return Task.CompletedTask;
        if (!_host.InvokeRequired) { action(); return Task.CompletedTask; }
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => done.TrySetResult(); _host.Disposed += disposed;
        try { _host.BeginInvoke(new Action(() => { try { if (!_disposed && !_host.IsDisposed) action(); done.TrySetResult(); }
            catch (Exception ex) { done.TrySetException(ex); } finally { _host.Disposed -= disposed; } })); }
        catch (InvalidOperationException) { _host.Disposed -= disposed; done.TrySetResult(); }
        return done.Task;
    }
    private void ViewDisposed(object? s, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; Interlocked.Increment(ref _generation); _pending = null; _snapshot = null;
        _view.ReloadRequested -= Reload; _view.SaveProposalRequested -= Save; _view.SubmitRequested -= Submit; _view.DecideRequested -= Decide;
        _view.RetryRequested -= Retry; _view.OpenFileRequested -= OpenFile; _view.DownloadFileRequested -= DownloadFile;
        _host.Disposed -= ViewDisposed; AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
