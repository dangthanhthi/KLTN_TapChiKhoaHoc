namespace QL_TapChi_WinForms.Models;

// Presentation-only. Commands always load their own current dossier and permissions.
public sealed record ProofProductionListSummary(int ArticleId, string Stage, bool BasisCurrent,
    bool? ProofCurrent, string? BlockReason, bool CanView)
{
    public Guid? VersionId { get; init; }
    public Guid? ProofId { get; init; }
    public string? ProofState { get; init; }
    public DateTime? RespondedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
}
