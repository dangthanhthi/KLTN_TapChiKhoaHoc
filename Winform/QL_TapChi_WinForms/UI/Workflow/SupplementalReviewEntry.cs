using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

internal sealed class SupplementalReviewEntry
{
    internal sealed record Target(object Source, int ArticleId, Guid ProposalId, string Kind, string BasisHash, Guid? SubmissionId, int Round, int? SourceFileId);
    private readonly Control _owner;
    private readonly Button _button;
    private readonly Func<Target?> _getTarget;
    private readonly Func<bool> _blocked;
    private readonly Func<bool>? _hidden;
    private object? _source;
    private SupplementalReviewSnapshot? _snapshot;
    internal Task Loading { get; private set; } = Task.CompletedTask;

    internal SupplementalReviewEntry(Control owner, Button button, Func<Target?> getTarget, Func<bool> blocked, Func<bool>? hidden = null)
    {
        _owner = owner; _button = button; _getTarget = getTarget; _blocked = blocked; _hidden = hidden;
        button.Visible = button.Enabled = false;
        owner.HandleCreated += (_, _) => Refresh();
        AuthService.OnRoleModeChanged += Invalidate;
        JournalApiClient.OnSessionExpired += Invalidate;
        owner.Disposed += (_, _) => {
            _source = null; _snapshot = null;
            AuthService.OnRoleModeChanged -= Invalidate;
            JournalApiClient.OnSessionExpired -= Invalidate;
        };
    }

    internal static Target? For(InitialReviewDecisionSnapshot? source)
    {
        var access = InitialReviewDecisionService.GetPermissions(source);
        return source?.Proposal is { Decision: null } proposal && access.CanView
            && !access.CanSaveProposal && !access.CanSubmit
            && source.Stage is "PendingEic" or "AdditionalReviewRequired" or "Stale"
            && proposal.State is "PendingEic" or "AdditionalReviewRequired"
            ? new(source, source.ArticleId, proposal.Id, "InitialReviewProposal", proposal.BasisHash, null, 1, proposal.Evidence.SourceFileId) : null;
    }

    internal static Target? For(RevisionDecisionSnapshot? source)
    {
        var access = RevisionDecisionService.GetPermissions(source);
        return source?.Proposal is { Decision: null } proposal && access.CanView
            && !access.CanSaveProposal && !access.CanSubmit
            && source.Stage is "PendingEic" or "AdditionalReviewRequired" or "Stale"
            && proposal.State is "PendingEic" or "AdditionalReviewRequired"
            && proposal.Evidence.SubmissionId == source.Intake.SubmissionId
            && proposal.Evidence.SourceReviewRound == source.Intake.SourceReviewRound
            ? new(source, source.ArticleId, proposal.Id, "RevisionProposal", proposal.BasisHash, proposal.Evidence.SubmissionId,
                proposal.Evidence.SourceReviewRound, proposal.Evidence.CleanFileId) : null;
    }

    internal static bool Matches(Target target, SupplementalReviewSnapshot snapshot) => snapshot.ArticleId == target.ArticleId
        && snapshot.Basis is {} basis && basis.ProposalId == target.ProposalId && basis.ProposalKind == target.Kind
        && basis.ProposalBasisHash == target.BasisHash && basis.SubmissionId == target.SubmissionId
        && basis.Round == target.Round && basis.SourceFileId == target.SourceFileId;

    internal bool CanOpen => !_owner.IsDisposed && !_blocked() && _getTarget() is {} target
        && ReferenceEquals(target.Source, _source) && _snapshot is {} snapshot && Matches(target, snapshot)
        && Available(snapshot);

    internal bool MatchesSource(SupplementalReviewSnapshot snapshot) => _getTarget() is {} target
        && ReferenceEquals(target.Source, _source) && Matches(target, snapshot) && Available(snapshot);

    private static bool Available(SupplementalReviewSnapshot snapshot)
    {
        var access = SupplementalReviewService.GetPermissions(snapshot);
        return access.CanView && (access.CanPropose || access.CanApprove || access.CanReturn || access.CanInvite
            || access.CanCancel || access.CanMonitor || snapshot.Plan != null);
    }

    internal void Refresh()
    {
        if (_owner.IsDisposed) return;
        var target = _getTarget();
        if (target == null) { _source = null; _snapshot = null; }
        else if (!ReferenceEquals(_source, target.Source) && _owner.IsHandleCreated)
        {
            _source = target.Source; _snapshot = null;
            Loading = LoadAsync(target);
        }
        bool available = target != null && ReferenceEquals(target.Source, _source) && _snapshot is {} snapshot
            && Matches(target, snapshot) && Available(snapshot);
        _button.Visible = available && _hidden?.Invoke() != true;
        _button.Enabled = available && !_blocked();
        var access = SupplementalReviewService.GetPermissions(_snapshot);
        bool actionable = access.CanPropose || access.CanApprove || access.CanReturn || access.CanInvite || access.CanCancel;
        _button.Text = LanguageService.CurrentLanguage == "en"
            ? (actionable ? "Supplemental review" : "View supplemental review")
            : (actionable ? "Phản biện bổ sung" : "Xem hồ sơ phản biện bổ sung");
    }

    private async Task LoadAsync(Target target)
    {
        SupplementalReviewResult? read;
        try { read = await Task.Run(() => SupplementalReviewService.Read(target.ArticleId)); }
        catch { read = null; }
        await RereviewPackageHost.OnUiAsync(_owner, () => {
            if (!ReferenceEquals(_source, target.Source) || !ReferenceEquals(_getTarget()?.Source, target.Source)) return;
            _snapshot = read?.Success == true && read.Snapshot is {} snapshot && Matches(target, snapshot)
                && SupplementalReviewService.IsCurrent(snapshot) ? snapshot : null;
            Refresh();
        });
    }

    private void Invalidate()
    {
        _source = null; _snapshot = null;
        _ = RereviewPackageHost.OnUiAsync(_owner, () => { _button.Visible = _button.Enabled = false; });
    }
}
