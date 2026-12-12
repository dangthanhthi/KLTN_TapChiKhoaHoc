using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

/// <summary>Owns real monitoring commands; the future FE only raises intent and displays results.</summary>
public sealed class ReviewMonitoringPresenter : IDisposable
{
    private readonly IReviewMonitoringView _view;
    private readonly Control _host;
    private readonly int _articleId;
    private ReviewMonitoringSnapshot? _snapshot;
    private PendingCommand? _pending;
    private ReviewMonitoringRecovery _recovery;
    private long _generation;
    private bool _busy, _disposed;
    private bool _refreshing;
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 20000 };
    public bool ParentRefreshRequired {get;private set;}
    private sealed record PendingCommand(ReviewMonitoringSnapshot Snapshot, int AssignmentId, string Action,
        ReviewMonitoringDraft Draft, Guid RequestId);

    public ReviewMonitoringPresenter(IReviewMonitoringView view, int articleId)
    {
        _view = view;
        _host = view as Control ?? throw new ArgumentException("Monitoring view must be a WinForms control.", nameof(view));
        if (articleId <= 0) throw new ArgumentOutOfRangeException(nameof(articleId));
        _articleId = articleId; _ = _host.Handle;
        _view.ClearSnapshot(); _view.SetRecovery(ReviewMonitoringRecovery.None); _view.SetOutcome(null);
        view.ReloadRequested += Reload;
        view.RemindRequested += Remind;
        view.ExtendResponseRequested += ExtendResponse;
        view.ExtendReviewRequested += ExtendReview;
        view.ReplaceWithReserveRequested += Replace;
        view.RetryRequested += Retry;
        _host.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += Invalidate;
        JournalApiClient.OnSessionExpired += Invalidate;
        _refreshTimer.Tick += RefreshTick;
        _refreshTimer.Start();
    }

    public async Task LoadAsync(bool keepCurrent = false)
    {
        if (_disposed || _host.IsDisposed || _busy) return;
        long generation = Interlocked.Increment(ref _generation);
        bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = ReviewMonitoringRecovery.ReloadRequired;
        if (!preserve && !keepCurrent) { _snapshot = null; _view.ClearSnapshot(); }
        _view.SetError(null); _view.SetOutcome(null); _busy = true; _view.SetBusy(true);
        try
        {
            var result = await Task.Run(() => ReviewMonitoringService.Read(_articleId));
            await OnUiAsync(() =>
            {
                if (!Current(generation)) return;
                if (!result.Success) { _view.SetError(result.Error); return; }
                if (!ReviewMonitoringService.IsCurrent(result.Snapshot!)) { Invalidate(); return; }
                if (_snapshot != null && _snapshot.Revision != result.Snapshot!.Revision) ParentRefreshRequired = true;
                if (_pending != null && _snapshot != null && _snapshot.Revision != result.Snapshot!.Revision)
                {
                    _view.SetError(LanguageService.CurrentLanguage == "en"
                        ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                        : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                    return;
                }
                preserve = preserve && (_pending != null || _snapshot?.Revision == result.Snapshot!.Revision);
                _snapshot = result.Snapshot;
                _recovery = _pending == null ? ReviewMonitoringRecovery.None : ReviewMonitoringRecovery.RetryPending;
                _view.BindSnapshot(_snapshot!, preserveDraft: preserve);
                _view.SetRecovery(_recovery);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(generation)) _view.SetError(ex.Message); }); }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); } }); }
    }

    public Task<bool> ExecuteAsync(string action)
    {
        if (_disposed || _host.IsDisposed || _busy || _snapshot == null) return Task.FromResult(false);
        if (!ReviewMonitoringService.IsCurrent(_snapshot)) { Invalidate(); return Task.FromResult(false); }
        if (_recovery != ReviewMonitoringRecovery.None)
        {
            _view.SetError(En ? "Use 'Retry' to check the previous request before continuing."
                : "Bấm 'Thử lại' để kiểm tra yêu cầu trước.");
            return Task.FromResult(false);
        }
        if (_view.SelectedAssignmentId is not int id || !_snapshot.Assignments.Any(a => a.AssignmentId == id))
        { _view.SetError(En ? "Select an assignment." : "Chọn một phân công phản biện."); return Task.FromResult(false); }
        var source = _view.Draft;
        var draft = source with { ResponseDue = source.ResponseDue?.Date, CompletionDue = source.CompletionDue?.Date };
        return SendAsync(new(_snapshot, id, action, draft, Guid.NewGuid()), replay: false);
    }

    private async void RefreshTick(object? sender, EventArgs e) => await RefreshFromServerAsync();

    public async Task RefreshFromServerAsync()
    {
        if (_disposed || _host.IsDisposed || !_host.Visible || !_host.Enabled || _busy || _refreshing
            || _pending != null || _recovery != ReviewMonitoringRecovery.None || _snapshot == null
            || _host is QL_TapChi_WinForms.UI.Forms.FrmTheoDoiPhanBien { CanAutoRefresh: false }) return;
        _refreshing = true;
        long generation = _generation;
        var pin = new NguoiDungService.SelfProfilePin();
        try
        {
            var result = await Task.Run(() => ReviewMonitoringService.Read(_articleId));
            if (!Current(generation) || !pin.IsCurrent || _busy || _pending != null || !_host.Visible || !_host.Enabled
                || _host is QL_TapChi_WinForms.UI.Forms.FrmTheoDoiPhanBien { CanAutoRefresh: false }) return;
            if (!result.Success) { _view.SetError(result.Error); return; }
            if (result.Snapshot == null || !ReviewMonitoringService.IsCurrent(result.Snapshot)) return;
            _view.SetError(null);
            if (System.Text.Json.JsonSerializer.Serialize(_snapshot) == System.Text.Json.JsonSerializer.Serialize(result.Snapshot)) return;
            _snapshot = result.Snapshot; ParentRefreshRequired = true;
            _view.BindSnapshot(_snapshot, preserveDraft: true);
        }
        catch (Exception)
        {
            if (Current(generation) && pin.IsCurrent)
                _view.SetError(En ? "Could not update review status. It will retry automatically."
                    : "Chưa cập nhật được trạng thái phản biện. Hệ thống sẽ tự thử lại.");
        }
        finally { _refreshing = false; }
    }

    public Task<bool> RetryAsync()
    {
        if (_disposed || _host.IsDisposed || _busy || _pending == null) return Task.FromResult(false);
        if (!ReviewMonitoringService.IsCurrent(_pending.Snapshot)) { Invalidate(); return Task.FromResult(false); }
        return SendAsync(_pending, replay: true);
    }

    private async Task<bool> SendAsync(PendingCommand command, bool replay)
    {
        Action? completion = null;
        ParentRefreshRequired=true;
        long generation = Interlocked.Read(ref _generation);
        _busy = true; _view.SetBusy(true); _view.SetError(null); _view.SetOutcome(null);
        try
        {
            var result = replay
                ? await ReviewMonitoringService.RetryAsync(command.Snapshot, command.AssignmentId, command.Action, command.Draft, command.RequestId)
                : await ReviewMonitoringService.ExecuteAsync(command.Snapshot, command.AssignmentId, command.Action, command.Draft, command.RequestId);
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(generation)) return;
                if (!ReviewMonitoringService.IsCurrent(command.Snapshot)) { Invalidate(); return; }
                if (!result.Success)
                {
                    _pending = result.OutcomeUncertain ? command : null;
                    _recovery = result.OutcomeUncertain ? ReviewMonitoringRecovery.RetryPending
                        : result.ReloadRequired ? ReviewMonitoringRecovery.ReloadRequired : ReviewMonitoringRecovery.None;
                    _view.SetRecovery(_recovery); _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, result.Error);
                    return;
                }
                _snapshot = result.Snapshot; _pending = null; _recovery = ReviewMonitoringRecovery.None;
                _view.BindSnapshot(_snapshot!, preserveDraft: false);
                _view.SetRecovery(_recovery); _view.SetOutcome(Outcome(command.Action));
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, "", false, Outcome(command.Action)); success = true;
            });
            return success;
        }
        catch (Exception)
        {
            await OnUiAsync(() =>
            {
                if (!Current(generation)) return;
                _pending = command; _recovery = ReviewMonitoringRecovery.RetryPending;
                _view.SetRecovery(_recovery);
                _view.SetError(En ? "The outcome is not confirmed. Retry to check this request."
                    : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu này."); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, En ? "The outcome is not confirmed. Retry to check this request."
                    : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu này.");
            });
            return false;
        }
        finally { await OnUiAsync(() => { if (Current(generation)) { _busy = false; _view.SetBusy(false); _view.SetRecovery(_recovery); completion?.Invoke(); } }); }
    }

    private static string Outcome(string action) => (action, En) switch {
        ("Remind", false) => "Đã gửi thư nhắc hạn cho chuyên gia phản biện.", ("Remind", true) => "Reminder request created.",
        ("ExtendResponse", false) => "Đã gia hạn thời gian trả lời lời mời.", ("ExtendResponse", true) => "Response deadline extended.",
        ("ExtendReview", false) => "Đã gia hạn thời gian nộp phiếu đánh giá.", ("ExtendReview", true) => "Review deadline extended.",
        ("ReplaceWithReserve", false) => "Đã kết thúc phân công quá hạn và kích hoạt chuyên gia dự phòng.",
        _ => "Overdue assignment ended and standby assignment updated." };

    private async void Reload(object? sender, EventArgs e) => await LoadAsync();
    private async void Remind(object? sender, EventArgs e) => await ExecuteAsync("Remind");
    private async void ExtendResponse(object? sender, EventArgs e) => await ExecuteAsync("ExtendResponse");
    private async void ExtendReview(object? sender, EventArgs e) => await ExecuteAsync("ExtendReview");
    private async void Replace(object? sender, EventArgs e) => await ExecuteAsync("ReplaceWithReserve");
    private async void Retry(object? sender, EventArgs e) => await RetryAsync();

    private void Invalidate()
    {
        long generation = Interlocked.Increment(ref _generation);
        void Clear()
        {
            if (!Current(generation)) return;
            _snapshot = null; _pending = null; _recovery = ReviewMonitoringRecovery.None; _busy = false;
            _view.ClearSnapshot(); _view.SetBusy(false); _view.SetRecovery(_recovery); _view.SetOutcome(null);
            _view.SetError(En ? "Session or role changed. Reopen the dossier." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại hồ sơ.");
        }
        if (_disposed || _host.IsDisposed) return;
        if (_host.InvokeRequired) { try { _host.BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } }
        else Clear();
    }
    private bool Current(long generation) => !_disposed && !_host.IsDisposed && generation == Interlocked.Read(ref _generation);
    private static bool En => LanguageService.CurrentLanguage == "en";
    private Task OnUiAsync(Action action)
    {
        if (_disposed || _host.IsDisposed) return Task.CompletedTask;
        if (!_host.InvokeRequired) { action(); return Task.CompletedTask; }
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => completion.TrySetResult();
        _host.Disposed += disposed;
        try
        {
            _host.BeginInvoke(new Action(() =>
            {
                try { if (!_disposed && !_host.IsDisposed) action(); completion.TrySetResult(); }
                catch (Exception ex) { completion.TrySetException(ex); }
                finally { _host.Disposed -= disposed; }
            }));
        }
        catch (InvalidOperationException) { _host.Disposed -= disposed; completion.TrySetResult(); }
        return completion.Task;
    }
    private void ViewDisposed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; Interlocked.Increment(ref _generation); _snapshot = null; _pending = null;
        _refreshTimer.Stop(); _refreshTimer.Tick -= RefreshTick; _refreshTimer.Dispose();
        _view.ReloadRequested -= Reload; _view.RemindRequested -= Remind;
        _view.ExtendResponseRequested -= ExtendResponse; _view.ExtendReviewRequested -= ExtendReview;
        _view.ReplaceWithReserveRequested -= Replace; _view.RetryRequested -= Retry;
        _host.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= Invalidate; JournalApiClient.OnSessionExpired -= Invalidate;
    }
}
