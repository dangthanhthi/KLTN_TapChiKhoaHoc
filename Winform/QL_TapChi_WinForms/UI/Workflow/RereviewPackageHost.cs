namespace QL_TapChi_WinForms.UI.Workflow;
internal static class RereviewPackageHost
{
    internal static Task<bool> OpenAsync(Control owner, int articleId, bool allowAssignmentNavigation = true, Action? changed = null)
        => RereviewWorkspaceHost.OpenAsync(owner, articleId, false, changed);
    internal static Task OnUiAsync(Control owner, Action action)
    {
        if (owner.IsDisposed || !owner.IsHandleCreated) return Task.CompletedTask;
        if (!owner.InvokeRequired) { action(); return Task.CompletedTask; }
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => done.TrySetResult(); owner.Disposed += disposed;
        try { owner.BeginInvoke((Action)(() => { try { if (!owner.IsDisposed) action(); done.TrySetResult(); }
            catch (Exception ex) { done.TrySetException(ex); } finally { owner.Disposed -= disposed; } })); }
        catch (InvalidOperationException) { owner.Disposed -= disposed; done.TrySetResult(); }
        return done.Task;
    }
}
