using System.Text.Json;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal interface IWorkflowWorkspaceView
{
    bool WorkspaceBusy { get; }
    bool WorkspaceRecovery { get; }
    bool WorkspaceDirty { get; }
}

internal sealed class WorkflowDraftBaseline
{
    private string? _saved;
    internal void Accept(object value) => _saved = JsonSerializer.Serialize(value);
    internal void Clear() => _saved = null;
    internal bool IsDirty(object value) => _saved != null && _saved != JsonSerializer.Serialize(value);
}

internal sealed class WorkflowWorkspacePart(Control view, IDisposable? presenter, Func<Task> load,
    Func<bool>? changed = null)
{
    internal Control View { get; } = view;
    internal Func<Task> Load { get; } = load;
    internal bool Changed => changed?.Invoke() == true;
    internal bool Busy => View is IWorkflowWorkspaceView state && state.WorkspaceBusy;
    internal bool Recovery => View is IWorkflowWorkspaceView state && state.WorkspaceRecovery;
    internal bool Dirty => View is IWorkflowWorkspaceView state && state.WorkspaceDirty;
    internal void DisposePresenter() => presenter?.Dispose();
}
