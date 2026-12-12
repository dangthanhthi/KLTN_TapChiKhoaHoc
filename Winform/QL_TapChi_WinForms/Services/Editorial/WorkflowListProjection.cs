using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

internal static class WorkflowListProjection
{
    internal static IReadOnlyList<WorkflowListCase> Proof(ProofProductionSnapshot s) => Proof(s.Stage, s.BasisCurrent, s.Proof?.Current);

    internal static IReadOnlyList<WorkflowListCase> Proof(string stage, bool basisCurrent, bool? proofCurrent) =>
        !basisCurrent && stage is not ("Preparing" or "Blocked")
        || proofCurrent == false && stage is "AwaitingAuthor" or "Overdue" or "ChangesRequested" or "AuthorApproved"
        ? [WorkflowListCase.ProofStale] : stage switch
    {
        "Preparing" => [WorkflowListCase.ProofPreparing],
        "PdfSaved" => [WorkflowListCase.ProofSaved],
        "AwaitingAuthor" => [WorkflowListCase.ProofAwaitingAuthor],
        "Overdue" => [WorkflowListCase.ProofOverdue],
        "ChangesRequested" => [WorkflowListCase.ProofChanges],
        "AuthorApproved" => [WorkflowListCase.ProofApproved],
        "Stale" => [WorkflowListCase.ProofStale],
        "Blocked" => [WorkflowListCase.ProofBlocked],
        "Ready" => [],
        _ => [WorkflowListCase.Unverified]
    };

    internal static IReadOnlyList<WorkflowListCase> Revision(RevisionDecisionSnapshot s,
        RereviewPackageSnapshot? package, RereviewAssignmentSnapshot? roster)
    {
        if (s.Stage == "Stale" || s.Proposal != null && !s.EvidenceCurrent) return [WorkflowListCase.SourceChanged];
        if (s.Proposal?.State == "PendingEic") return [WorkflowListCase.ProposalPending];
        if (s.Proposal?.State == "Returned") return [WorkflowListCase.ProposalReturned];
        if (s.RereviewRequired)
        {
            if (package?.Stage == "Stale") return [WorkflowListCase.RereviewPackageStale];
            if (roster?.Stage == "Stale") return [WorkflowListCase.RosterStale];
            if (roster?.Stage == "PendingEic") return [WorkflowListCase.RosterPending];
            if (roster?.Stage == "Approved") return [WorkflowListCase.RosterApproved];
            if (roster?.Stage == "Returned") return [WorkflowListCase.RosterReturned];
            if (roster?.Stage == "Invited") return [];
            if (package?.PackageCurrent == true && roster?.Access.CanPropose == true) return [WorkflowListCase.RosterDraft];
            return package == null ? [WorkflowListCase.Unverified] : [WorkflowListCase.RereviewPackage];
        }
        var intake = s.Intake;
        if (intake.Stage == "Paused") return [];
        if (intake.SubmissionId == null) return [];
        if (intake.MissingItems.Count > 0) return [WorkflowListCase.RevisionMissing];
        var check = intake.Checks.Where(c => c.SubmissionId == intake.SubmissionId)
            .OrderByDescending(c => c.AtUtc).ThenByDescending(c => c.Id).FirstOrDefault();
        if (check == null && intake.Access.CanSaveCheck) return [WorkflowListCase.RevisionCheck];
        if (check?.Draft.Outcome == "NeedsSupplement") return [WorkflowListCase.RevisionReady];
        if (s.Access.CanSaveProposal || s.Access.CanSubmit) return [WorkflowListCase.ProposalDraft];
        return [];
    }

    internal static IReadOnlyList<WorkflowListCase> Initial(InitialReviewDecisionSnapshot s,
        SupplementalReviewSnapshot? supplemental)
    {
        if (supplemental?.Plan != null)
        {
            var mapped = supplemental.Stage switch
            {
                "PendingEic" => WorkflowListCase.SupplementalPending,
                "Approved" => WorkflowListCase.SupplementalApproved,
                "Returned" => WorkflowListCase.SupplementalReturned,
                "Invited" => WorkflowListCase.SupplementalReviewing,
                "Stale" => WorkflowListCase.SupplementalSourceChanged,
                _ => (WorkflowListCase?)null
            };
            if (mapped.HasValue) return [mapped.Value];
        }
        if (s.Proposal != null && !s.EvidenceCurrent) return [WorkflowListCase.InitialSourceChanged];
        if (s.Proposal?.State == "PendingEic") return [WorkflowListCase.InitialProposalPending];
        if (s.Proposal?.State == "Returned") return [WorkflowListCase.InitialProposalReturned];
        if (s.Access.CanSaveProposal || s.Access.CanSubmit) return [WorkflowListCase.InitialProposalDraft];
        return [];
    }

    internal static IssueListState Issue(IssueReleaseSnapshot s)
    {
        var cases = new List<WorkflowListCase>();
        if (s.Findings.Count > 0) cases.Add(WorkflowListCase.IssueFindings);
        if (s.Stage == "Stale") cases.Add(WorkflowListCase.IssueChanged);
        if (s.ScheduledAtUtc != null && s.Stage == "Approved") cases.Add(WorkflowListCase.IssueScheduled);
        return new(cases, s.Findings.Count, s.Stage == "Approved" ? s.ScheduledAtUtc : null,
            string.Join(Environment.NewLine, s.Findings.Select(f => f.Message)));
    }
}
