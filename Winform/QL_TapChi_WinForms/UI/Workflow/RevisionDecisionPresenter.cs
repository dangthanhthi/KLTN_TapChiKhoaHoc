using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class RevisionDecisionPresenter : IDisposable
{
    private readonly IRevisionDecisionView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private RevisionDecisionSnapshot? _snapshot;
    private sealed record Pending(RevisionDecisionSnapshot Snapshot, string Action, RevisionProposalDraft? Proposal,
        RevisionDecisionDraft? Decision, Guid RequestId);
    private Pending? _pending;
    private RevisionDecisionRecovery _recovery;
    private long _generation;
    private bool _busy, _disposed;
    public bool ParentRefreshRequired {get;private set;}
    private static bool En => LanguageService.CurrentLanguage == "en";

    public RevisionDecisionPresenter(IRevisionDecisionView view, int articleId)
    {
        _view = view; _host = view as Control ?? throw new ArgumentException("View must be a WinForms control.", nameof(view));
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        view.ClearSnapshot(); view.SetRecovery(RevisionDecisionRecovery.None);
        view.ReloadRequested += Reload; view.SaveProposalRequested += Save; view.SubmitRequested += Submit; view.DecideRequested += Decide;
        view.RetryRequested += Retry; view.OpenFileRequested += OpenFile; view.DownloadFileRequested += DownloadFile;
        _host.Disposed += ViewDisposed; AuthService.OnRoleModeChanged += Invalidate; JournalApiClient.OnSessionExpired += Invalidate;
    }
    public async Task LoadAsync()
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        long generation = Interlocked.Increment(ref _generation); bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = RevisionDecisionRecovery.ReloadRequired;
        if (!preserve) { _snapshot = null; _view.ClearSnapshot(); }
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = await Task.Run(() => RevisionDecisionService.Read(_articleId));
            await OnUiAsync(() => {
                if (!Current(generation)) return;
                if (!result.Success) { _view.SetError(result.Error); return; }
                if (!RevisionDecisionService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot; _recovery = _pending == null ? RevisionDecisionRecovery.None : RevisionDecisionRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserve); _view.SetRecovery(_recovery);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    public Task<bool> ExecuteAsync(string action)
    {
        if (_disposed || _busy || _snapshot == null || _host.IsDisposed) return Task.FromResult(false);
        if (!RevisionDecisionService.IsCurrent(_snapshot)) { Invalidate(); return Task.FromResult(false); }
        if (_recovery != RevisionDecisionRecovery.None)
        { _view.SetError(En ? "Use 'Retry' to check the previous request." : "Bấm 'Thử lại' để kiểm tra yêu cầu trước."); return Task.FromResult(false); }
        if (action is not ("SaveProposal" or "Submit" or "Decide")) return Task.FromResult(false);
        // Capture once. Retry uses these exact immutable values, even after a read or a language change.
        return SendAsync(new(_snapshot, action, action == "Decide" ? null : _view.ProposalDraft,
            action == "Decide" ? _view.DecisionDraft : null, Guid.NewGuid()), false);
    }
    public Task<bool> RetryAsync()
    {
        if (_disposed || _busy || _pending == null || _host.IsDisposed) return Task.FromResult(false);
        if (!RevisionDecisionService.IsCurrent(_pending.Snapshot)) { Invalidate(); return Task.FromResult(false); }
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
                ? await RevisionDecisionService.RetryAsync(command.Snapshot, command.Action, command.Proposal, command.Decision, command.RequestId)
                : await RevisionDecisionService.ExecuteAsync(command.Snapshot, command.Action, command.Proposal, command.Decision, command.RequestId);
            bool success = false;
            await OnUiAsync(() => {
                if (!Current(generation)) return;
                if (!RevisionDecisionService.IsCurrent(command.Snapshot)) { Invalidate(); return; }
                if (!result.Success)
                {
                    _pending = result.OutcomeUncertain ? command : null;
                    _recovery = result.OutcomeUncertain ? RevisionDecisionRecovery.RetryPending
                        : result.ReloadRequired ? RevisionDecisionRecovery.ReloadRequired : RevisionDecisionRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error); return;
                }
                _pending = null; _snapshot = result.Snapshot; _recovery = RevisionDecisionRecovery.None;
                _view.BindSnapshot(_snapshot!, false); _view.SetRecovery(_recovery);
                _view.SetOutcome(command.Action switch {
                    "SaveProposal" => En ? "Proposal draft saved." : "Đã lưu nháp tờ trình bản sửa.",
                    "Submit" => En ? "Submitted to the Editor-in-Chief for approval." : "Đã trình tờ trình bản sửa lên Tổng biên tập.",
                    _ when command.Decision?.Decision == "ReturnToEditor" => En ? "Returned to the editor for supplementation." : "Đã trả lại tờ trình để Biên tập viên bổ sung.",
                    _ when command.Decision?.Decision == "RequireRereview" => En ? "Re-review approved. Ready to prepare reviewer roster." : "Đã duyệt yêu cầu tái phản biện.",
                    _ => En ? "Decision recorded successfully." : "Đã ban hành quyết định xử lý bản sửa." });
                success = true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, _snapshot!.ArticleCode, command.Action is "Submit" or "Decide");
            });
            return success;
        }
        catch (Exception)
        {
            await OnUiAsync(() => { if (!Current(generation)) return;
                _pending = command; _recovery = RevisionDecisionRecovery.RetryPending;
                _view.SetRecovery(_recovery); _view.SetError(En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, En ? "Outcome not confirmed. Retry this request." : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); });
            return false;
        }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }
    public async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (_disposed || _busy || _snapshot == null || _view.SelectedFileId is not int id) return false;
        var snapshot = _snapshot; if (!RevisionDecisionService.IsCurrent(snapshot)) { Invalidate(); return false; }
        long generation = Interlocked.Read(ref _generation); _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await RevisionDecisionService.DownloadAsync(snapshot, id, path, overwrite); bool ok = false;
            await OnUiAsync(() => { if (!Current(generation)) return;
                if (!RevisionDecisionService.IsCurrent(snapshot)) { Invalidate(); return; }
                if (!result.Success) _view.SetError(result.Error); ok = result.Success; }); return ok;
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); return false; }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); } }); }
    }
    private RevisionIntakeFile? SelectedFile() => _snapshot == null || !RevisionDecisionService.IsCurrent(_snapshot) ? null
        : (_snapshot.WorkRole == "EIC" && _snapshot.Proposal != null ? _snapshot.Proposal.Evidence.Files : _snapshot.Intake.Files)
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
        string directory = Path.Combine(Path.GetTempPath(), "JST_RevisionProposals", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, name);
        try { Directory.CreateDirectory(directory);
            if (await DownloadSelectedAsync(path) && !_disposed && _snapshot != null && RevisionDecisionService.IsCurrent(_snapshot))
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Exception ex) { if (!_disposed && !_host.IsDisposed) _view.SetError(ex.Message); }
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
        void Clear() { if (!Current(generation)) return; _snapshot = null; _pending = null; _busy = false; _recovery = RevisionDecisionRecovery.None;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null);
            _view.SetError(En ? "Session or role changed. Reopen the dossier." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ."); }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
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
