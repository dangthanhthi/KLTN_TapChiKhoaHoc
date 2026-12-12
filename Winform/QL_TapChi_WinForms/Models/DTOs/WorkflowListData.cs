namespace QL_TapChi_WinForms.Models;

public enum WorkflowListCase
{
    Unverified = 100,
    WithdrawalCheck = 110, WithdrawalPending, WithdrawalReturned,
    ConcernCheck = 120, ConcernPending, ConcernResolve, ConcernDecision, ConcernFollowUp,
    ProofPreparing = 130, ProofSaved, ProofAwaitingAuthor, ProofOverdue, ProofChanges, ProofApproved, ProofStale, ProofBlocked,
    RevisionMissing = 140, RevisionCheck, RevisionReady, ProposalDraft, ProposalPending, ProposalReturned,
    SourceChanged, RereviewPackage, RosterPending, RosterApproved, RosterReturned, RosterDraft, RereviewPackageStale, RosterStale,
    AmendmentDraft = 160, AmendmentPending, AmendmentReturned, AmendmentApproved, Corrected, Retracted,
    IssueFindings = 170, IssueChanged, IssueScheduled,
    DoiPending = 180, DoiFailed, PagesNeedChecking,
    InitialProposalDraft = 190, InitialProposalPending, InitialProposalReturned,
    SupplementalPending, SupplementalApproved, SupplementalReturned, SupplementalReviewing, InitialSourceChanged, SupplementalSourceChanged
}

public sealed record WorkflowListState(IReadOnlyList<WorkflowListCase> Cases,
    bool WithdrawalKnown = false, bool HasWithdrawal = false,
    bool ConcernsKnown = false, bool HasConcern = false, bool HasConcernResolution = false,
    int? OpenConcernCount = null, string? Detail = null)
{
    internal long Session { get; init; }
    internal int? Actor { get; init; }
    internal string Role { get; init; } = "";
    internal long RoleEpoch { get; init; }
    internal long DataRevision { get; set; }
    internal DateTime ReadUtc { get; set; }
    public string Signature => string.Join(",", Cases.Select(c => (int)c)) + "|" + WithdrawalKnown + "|"
        + HasWithdrawal + "|" + ConcernsKnown + "|" + HasConcern + "|" + HasConcernResolution + "|" + OpenConcernCount + "|" + Detail;
}

public sealed record IssueListState(IReadOnlyList<WorkflowListCase> Cases, int FindingsCount,
    DateTime? ScheduledAtUtc, string Detail)
{
    public string Signature => string.Join(",", Cases.Select(c => (int)c)) + "|" + FindingsCount + "|" + ScheduledAtUtc?.Ticks + "|" + Detail;
}
