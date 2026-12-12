using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class WorkflowListNavigation
{
    internal static async Task<bool> OpenAsync(Control owner, int articleId, WorkflowListState? state, Action? changed = null)
    {
        if (owner.IsDisposed || articleId <= 0 || !WorkflowListService.IsCurrent(state)) return false;
        if (ThesisUiScope.ExtensionsEnabled && state!.WithdrawalKnown && state.HasWithdrawal) return await WithdrawalHost.OpenAsync(owner, articleId, changed);
        if (ThesisUiScope.ExtensionsEnabled && state!.ConcernsKnown && state.HasConcernResolution) return await ConcernResolutionHost.OpenAsync(owner, articleId, changed);
        if (ThesisUiScope.ExtensionsEnabled && state!.ConcernsKnown && state.HasConcern) return await ConcernHost.OpenAsync(owner, articleId, changed);
        int code = state!.Cases.Where(c => ThesisUiScope.IncludesCase((int)c) && c != WorkflowListCase.Unverified).Select(c => (int)c).FirstOrDefault();
        if (code is >= 130 and <= 137 or (>= 170 and <= 172)) return await ProofProductionHost.OpenAsync(owner, articleId, changed);
        if (code is >= 160 and <= 165) return await PublicationAmendmentHost.OpenAsync(owner, articleId, changed);
        if (code is 147 or 152) return await RereviewPackageHost.OpenAsync(owner, articleId, changed: changed);
        if (code is >= 148 and <= 151 or 153) return await RereviewAssignmentHost.OpenAsync(owner, articleId, changed);
        if (code is >= 193 and <= 196 or 198) return await SupplementalReviewHost.OpenAsync(owner, articleId, changed: changed);
        if (code is >= 190 and <= 192 or 197) return await InitialReviewDecisionHost.OpenAsync(owner, articleId, changed);
        if (code is not (>= 140 and <= 146)) return false;
        return await RevisionWorkspaceHost.OpenAsync(owner, articleId, code is >= 143 and <= 146, changed);
    }
}
