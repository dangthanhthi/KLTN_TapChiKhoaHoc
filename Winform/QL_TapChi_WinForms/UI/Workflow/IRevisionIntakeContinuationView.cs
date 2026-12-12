namespace QL_TapChi_WinForms.UI.Workflow;

public interface IRevisionIntakeContinuationView
{
    event EventHandler? SaveAndOpenProposalRequested;
    event EventHandler? OpenProposalRequested;
}
