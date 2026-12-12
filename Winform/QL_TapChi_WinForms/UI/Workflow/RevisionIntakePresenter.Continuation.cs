using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed partial class RevisionIntakePresenter
{
    internal Func<RevisionDecisionSnapshot, Task<bool>>? ProposalOpener { get; set; }

    private void WireProposalContinuation()
    {
        if (_view is not IRevisionIntakeContinuationView continuation) return;
        continuation.SaveAndOpenProposalRequested += SaveAndOpenProposal;
        continuation.OpenProposalRequested += OpenProposal;
    }

    private void UnwireProposalContinuation()
    {
        if (_view is not IRevisionIntakeContinuationView continuation) return;
        continuation.SaveAndOpenProposalRequested -= SaveAndOpenProposal;
        continuation.OpenProposalRequested -= OpenProposal;
    }

    private async void SaveAndOpenProposal(object? sender, EventArgs e) => await SaveAndOpenProposalAsync();
    private async void OpenProposal(object? sender, EventArgs e) => await OpenProposalAsync();

    public async Task<bool> SaveAndOpenProposalAsync()
    {
        if (!await SaveAsync()) return false;
        return await OpenProposalAsync();
    }

    public async Task<bool> OpenProposalAsync()
    {
        if (_disposed || _host.IsDisposed || _busy || _snapshot == null || _recovery != RevisionIntakeRecovery.None
            || AuthService.CurrentWorkRole != JournalWorkRole.Editor) return false;
        var intake = _snapshot;
        if (!RevisionIntakeService.IsCurrent(intake)) { Invalidate(); return false; }
        var saved = intake.Checks.Where(c => c.SubmissionId == intake.SubmissionId).OrderByDescending(c => c.AtUtc).FirstOrDefault();
        if (saved == null || saved.Draft != _view.Draft) return false;
        long generation = Interlocked.Read(ref _generation);
        bool changed = false, opened = false;
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            var result = await Task.Run(() => RevisionDecisionService.Read(_articleId));
            if (!Current(generation) || !RevisionIntakeService.IsCurrent(intake)) return false;
            if (!result.Success) { _view.SetError(result.Error); return false; }
            var proposal = result.Snapshot!;
            var access = RevisionDecisionService.GetPermissions(proposal);
            if (!RevisionDecisionService.IsCurrent(proposal) || proposal.Intake.SubmissionId != intake.SubmissionId
                || proposal.Intake.Revision != intake.Revision || !access.CanView)
            {
                _view.SetError(access.BlockReason ?? (En ? "The dossier changed. Reload before preparing the proposal."
                    : "Hồ sơ đã thay đổi. Tải lại trước khi lập tờ trình."));
                return false;
            }
            changed = ProposalOpener != null ? await ProposalOpener(proposal) : OpenProposalForm(proposal);
            ParentRefreshRequired |= changed;
            opened = true;
        }
        catch (Exception ex) { if (Current(generation)) _view.SetError(ex.Message); }
        finally { if (Current(generation)) { _busy = false; _view.SetBusy(false); } }
        if (changed && Current(generation)) await LoadAsync();
        return opened;
    }

    private bool OpenProposalForm(RevisionDecisionSnapshot snapshot)
    {
        using var form = new FrmToTrinhBanSua();
        using var presenter = new RevisionDecisionPresenter(form, snapshot.ArticleId);
        form.Shown += async (_, _) => await presenter.LoadAsync();
        form.ShowDialog(_host);
        return presenter.ParentRefreshRequired;
    }
}
