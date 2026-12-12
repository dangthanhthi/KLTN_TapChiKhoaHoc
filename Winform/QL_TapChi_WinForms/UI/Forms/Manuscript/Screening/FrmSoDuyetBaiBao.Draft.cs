using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmSoDuyetBaiBao
{
    private bool _reloadRequired;
    internal void RequireReload(bool required)
    {
        _reloadRequired = required;
        UpdateControlPermissions();
        UpdateRoutingFields();
    }

    internal Action CaptureEditingState()
    {
        var restore = WorkflowInputDraft.Capture(chkMetadataReviewed, chkOriginalFileReviewed, chkAttachmentsReviewed,
            rdoTransferToReview, rdoRecommendRejection, rdoRequestException, _rdoRequestSupplement,
            txtProposalNotes, txtSimilarityPercent, txtSimilarityReportPath, txtSimilarityCheckerName, _evidencePath, _supplementDue);
        int step = _selectedStepIndex;
        return () =>
        {
            _isResetting = true;
            try { restore(); }
            finally { _isResetting = false; }
            SelectStep(step);
            UpdateControlPermissions();
            UpdateRoutingFields();
            UpdateManualSimilarityResult();
            UpdateStep3Summary();
        };
    }
}
