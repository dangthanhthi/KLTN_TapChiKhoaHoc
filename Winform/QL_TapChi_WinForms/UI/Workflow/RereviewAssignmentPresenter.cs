using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class RereviewAssignmentPresenter : IDisposable
{
    private readonly IRereviewAssignmentView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private sealed record Pending(RereviewAssignmentSnapshot Snapshot, string Action, RereviewAssignmentDraft Draft, Guid RequestId);
    private Pending? _pending;
    private RereviewAssignmentSnapshot? _snapshot;
    private RereviewAssignmentSnapshot? _initialSnapshot;
    private RereviewAssignmentRecovery _recovery;
    private bool _busy, _disposed;
    public bool ParentRefreshRequired {get;private set;}
    private long _generation;
    public RereviewAssignmentPresenter(IRereviewAssignmentView view, int articleId, RereviewAssignmentSnapshot? initialSnapshot = null)
    {
        _view = view; _host = view as Control ?? throw new ArgumentException("View must be a WinForms control.");
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        _initialSnapshot = initialSnapshot?.ArticleId == articleId && RereviewAssignmentService.IsCurrent(initialSnapshot) ? initialSnapshot : null;
        view.ReloadRequested += Reload; view.ProposeRequested += Propose; view.ApproveRequested += Approve; view.ReturnRequested += Return;
        view.InviteRequested += Invite; view.RetryRequested += Retry; _host.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += Invalidate; JournalApiClient.OnSessionExpired += Invalidate;
    }
    private bool Current(long g) => !_disposed && !_host.IsDisposed && g == Interlocked.Read(ref _generation);
    private Task Ui(Action action) => RereviewPackageHost.OnUiAsync(_host, action);
    public async Task LoadAsync()
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        long g = Interlocked.Increment(ref _generation); bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = RereviewAssignmentRecovery.ReloadRequired;
        if (!preserve) { _snapshot = null; _view.ClearSnapshot(); }
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var initial = _initialSnapshot; _initialSnapshot = null;
            var result = initial != null && RereviewAssignmentService.IsCurrent(initial) ? new RereviewAssignmentResult(true, null, initial) : await Task.Run(() => {
                var capability = RereviewAssignmentService.GetAvailability();
                return capability.Supported ? RereviewAssignmentService.Read(_articleId) : new(false, capability.Error, null);
            });
            await Ui(() => { if (!Current(g)) return; if (!result.Success) { _view.SetError(result.Error); return; }
                if (!RereviewAssignmentService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot; _recovery = _pending == null ? RereviewAssignmentRecovery.None : RereviewAssignmentRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserve); _view.SetRecovery(_recovery); });
        }
        catch (Exception ex) { await Ui(() => { if (Current(g)) _view.SetError(ex.Message); }); }
        finally { await Ui(() => { if (Current(g)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }
    public Task<bool> ExecuteAsync(string action)
    {
        if (_disposed || _busy || _host.IsDisposed || _snapshot == null || _recovery != RereviewAssignmentRecovery.None) return Task.FromResult(false);
        if (!RereviewAssignmentService.IsCurrent(_snapshot)) { Invalidate(); return Task.FromResult(false); }
        var draft = _view.Draft;
        return Send(new(_snapshot, action, draft with { ReviewerIds = draft.ReviewerIds.ToArray() }, Guid.NewGuid()), false);
    }
    public Task<bool> RetryAsync() => !_disposed && !_busy && _pending != null ? Send(_pending, true) : Task.FromResult(false);
    private async Task<bool> Send(Pending pending, bool replay)
    {
        Action? completion = null;
        if (!RereviewAssignmentService.IsCurrent(pending.Snapshot)) { Invalidate(); return false; }
        ParentRefreshRequired=true;
        long g = Interlocked.Read(ref _generation); _busy = true;
        await Ui(() => { if (Current(g)) { _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null); } });
        try
        {
            var result = replay ? await RereviewAssignmentService.RetryAsync(pending.Snapshot, pending.Action, pending.Draft, pending.RequestId)
                : await RereviewAssignmentService.ExecuteAsync(pending.Snapshot, pending.Action, pending.Draft, pending.RequestId);
            bool success = false;
            await Ui(() => { if (!Current(g)) return;
                if (!RereviewAssignmentService.IsCurrent(pending.Snapshot)) { Invalidate(); return; }
                if (!result.Success) { _pending = result.OutcomeUncertain ? pending : null;
                    _recovery = result.OutcomeUncertain ? RereviewAssignmentRecovery.RetryPending : result.ReloadRequired ? RereviewAssignmentRecovery.ReloadRequired : RereviewAssignmentRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error); return; }
                _pending = null; _snapshot = result.Snapshot; _recovery = RereviewAssignmentRecovery.None;
                _view.BindSnapshot(_snapshot!, false); _view.SetRecovery(_recovery);
                bool en = LanguageService.CurrentLanguage == "en";
                _view.SetOutcome(pending.Action switch {
                    "Propose" => _snapshot!.Stage == "PendingEic" ? (en ? "Roster submitted to Editor-in-Chief for approval." : "Đã trình danh sách tái phản biện lên Tổng biên tập.")
                        : (en ? "Roster saved successfully." : "Đã lưu danh sách chuyên gia tái phản biện."),
                    "Approve" => en ? "Roster approved. Ready to send invitations." : "Đã phê duyệt danh sách chuyên gia tái phản biện.",
                    "Return" => en ? "Roster returned to the editor for adjustment." : "Đã trả lại danh sách để Biên tập viên điều chỉnh.",
                    _ => en ? "Assignments created and invitations queued." : "Đã tạo phân công và yêu cầu gửi thư mời tái phản biện." }); success = true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, _snapshot!.ArticleCode, pending.Action is "Approve" or "Return" or "Invite" || pending.Action == "Propose" && _snapshot!.Stage == "PendingEic");
            }); return success;
        }
        catch (Exception) { await Ui(() => { if (Current(g)) { _pending = pending; _recovery = RereviewAssignmentRecovery.RetryPending;
            _view.SetRecovery(_recovery); _view.SetError("Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."); } }); return false; }
        finally { await Ui(() => { if (Current(g)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }
    private void Invalidate()
    {
        long g = Interlocked.Increment(ref _generation);
        void Clear() { if (!Current(g)) return; _pending = null; _snapshot = null; _busy = false; _recovery = RereviewAssignmentRecovery.None;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null); _view.SetError("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ."); }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private async void Reload(object? s, EventArgs e) => await LoadAsync();
    private async void Propose(object? s, EventArgs e) => await ExecuteAsync("Propose");
    private async void Approve(object? s, EventArgs e) => await ExecuteAsync("Approve");
    private async void Return(object? s, EventArgs e) => await ExecuteAsync("Return");
    private async void Invite(object? s, EventArgs e) => await ExecuteAsync("Invite");
    private async void Retry(object? s, EventArgs e) => await RetryAsync();
    private void ViewDisposed(object? s, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; Interlocked.Increment(ref _generation); _snapshot = null; _pending = null;
        _view.ReloadRequested -= Reload; _view.ProposeRequested -= Propose; _view.ApproveRequested -= Approve; _view.ReturnRequested -= Return;
        _view.InviteRequested -= Invite; _view.RetryRequested -= Retry; _host.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
