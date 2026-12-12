using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class ReviewMonitoringCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required] public string WorkRole { get; set; } = "Editor";
    [Required] public string Action { get; set; } = "";
    [Range(1, int.MaxValue)] public int AssignmentId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? AssignmentIds { get; set; }
    public DateTime? ResponseDue { get; set; }
    public DateTime? CompletionDue { get; set; }
    [MaxLength(2000)] public string? Reason { get; set; }
}

public sealed record ReviewMonitoringAccess(bool CanView, bool CanManage, string? BlockReason, bool CanExtendOverdueBatch=false);
public sealed record ReviewAssignmentAccess(bool CanRemind, bool CanExtendResponse, bool CanExtendReview,
    bool CanReplaceWithReserve, string? BlockReason);
public sealed record ReviewMonitoringAssignment(int AssignmentId, int ReviewerId, string Name, string? Affiliation,
    int? Priority, string Status, DateTime? ResponseDue, DateTime? CompletionDue, bool IsOverdue,
    bool HasEvaluation, int? EvaluationId, DateTime? EvaluatedAt, string? Recommendation,
    DateTime? LastReminderDate, ReviewAssignmentAccess Access, bool IsDirectAssignment=false);
public sealed record ReviewMonitoringEvent(Guid Id, int AssignmentId, string Action, string Reason, DateTime AtUtc);
public sealed record ReviewMonitoringDocument(int ArticleId, string ArticleCode, string Title, int Round,
    string Stage, string Revision, int WaitingCount, int AcceptedCount, int CompletedCount, int ReserveCount,
    IReadOnlyList<ReviewMonitoringAssignment> Assignments, IReadOnlyList<ReviewMonitoringEvent> Events,
    ReviewMonitoringAccess Access);
