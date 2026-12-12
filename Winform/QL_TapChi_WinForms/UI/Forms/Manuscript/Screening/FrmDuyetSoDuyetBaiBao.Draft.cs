using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmDuyetSoDuyetBaiBao
{
    private bool _reloadRequired;
    internal void RequireReload(bool required)
    {
        _reloadRequired = required;
        SetBusy(_isBusy);
    }

    internal Action CaptureEditingState()
    {
        var restore = WorkflowInputDraft.Capture(DecisionChoices.Cast<Control>().Append(txtDecisionReason).ToArray());
        bool expanded = _isReasonExpanded;
        return () => { restore(); ToggleReasonBox(expanded); SetBusy(_isBusy); };
    }
}
