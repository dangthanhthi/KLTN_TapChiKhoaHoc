using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

/// <summary>Frontend explicitly identifies simulation before the presenter enables preview actions.</summary>
public interface IScreeningPreviewView
{
    void SetPreviewMode(bool enabled);
    void BindPreviewResult(ScreeningPreviewRecord record, ScreeningWorkflowAccess access);
}

/// <summary>Server-backed rendering is separate from labelled simulation receipts.</summary>
public interface IScreeningWorkflowView : IScreeningPreviewView
{
    void BindServerResult(ScreeningServerDocument document, ScreeningWorkflowAccess access);
    void ShowSubmissionResult(string message) { }
}
