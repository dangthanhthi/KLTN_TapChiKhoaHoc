namespace QL_TapChi_WinForms.Models;

public sealed record ReviewMonitoringAccess(bool CanView, bool CanManage, string? BlockReason, bool CanExtendOverdueBatch=false);
public sealed record ReviewAssignmentAccess(bool CanRemind, bool CanExtendResponse, bool CanExtendReview,
    bool CanReplaceWithReserve, string? BlockReason);
public sealed record ReviewMonitoringAssignment(int AssignmentId, int ReviewerId, string Name, string? Affiliation,
    int? Priority, string Status, DateTime? ResponseDue, DateTime? CompletionDue, bool IsOverdue,
    bool HasEvaluation, int? EvaluationId, DateTime? EvaluatedAt, string? Recommendation,
    DateTime? LastReminderDate, ReviewAssignmentAccess Access, bool IsDirectAssignment=false);
public sealed record ReviewMonitoringEvent(Guid Id, int AssignmentId, string Action, string Reason, DateTime AtUtc);
public sealed record ReviewMonitoringSnapshot(int ArticleId, string ArticleCode, string Title, int Round,
    string Stage, string Revision, int WaitingCount, int AcceptedCount, int CompletedCount, int ReserveCount,
    IReadOnlyList<ReviewMonitoringAssignment> Assignments, IReadOnlyList<ReviewMonitoringEvent> Events,
    ReviewMonitoringAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record ReviewMonitoringDraft(DateTime? ResponseDue, DateTime? CompletionDue, string Reason);
public sealed record ReviewMonitoringResult(bool Success, string? Error, ReviewMonitoringSnapshot? Snapshot,
    bool OutcomeUncertain = false, bool ReloadRequired = false);
public enum ReviewMonitoringRecovery { None, RetryPending, ReloadRequired }
