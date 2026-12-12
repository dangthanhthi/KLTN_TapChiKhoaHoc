namespace QL_TapChi_WinForms.UI.Components;

internal static class WorkflowDialogOwner
{
    internal static Form? Resolve(Control host)
    {
        for (Control? current = host; current != null; current = current.Parent)
            if (current is Form { TopLevel: true, IsDisposed: false } form)
                return form;
        var top = host.FindForm();
        if (top != null && !top.IsDisposed && top.TopLevel) return top;
        return Form.ActiveForm;
    }
}
