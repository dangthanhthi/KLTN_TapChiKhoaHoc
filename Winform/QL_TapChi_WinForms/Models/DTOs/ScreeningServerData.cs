namespace QL_TapChi_WinForms.Models;

public sealed record ScreeningServerAccess(bool CanView, bool CanEdit, bool CanSaveSimilarity, bool CanSubmit, bool CanDecide);
public sealed record ScreeningServerDraft(int SourceFileId, int SubmissionVersion, bool MetadataReviewed,
    bool OriginalFileReviewed, bool AttachmentsReviewed, decimal? SimilarityPercent, string CheckerName,
    Guid? ReportFileId, Guid? EvidenceFileId, string Reason, string Recommendation, DateTime? SupplementDueDate,
    int? EditorId, string? Decision, string? DecisionReason)
{
    public ScreeningDossierDraft ToLocalDraft() => new(MetadataReviewed, OriginalFileReviewed, AttachmentsReviewed,
        Enum.TryParse<ScreeningRecommendation>(Recommendation, out var route) ? route : ScreeningRecommendation.TransferToReview,
        Reason, SimilarityPercent.HasValue ? new(SimilarityPercent, "", CheckerName) : null, SupplementDueDate);
}
public sealed record ScreeningServerDocument(int ArticleId, string Stage, string Revision, int SourceFileId,
    ScreeningServerDraft Draft, ScreeningServerAccess Permissions)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
}
public sealed record ScreeningServerResult(bool Success, string? Error, ScreeningServerDocument? Document);
public sealed record ScreeningQueueEntry(int MaBaiBao, string TieuDe, string State, DateTime UpdatedUtc);

public sealed record ScreeningDecisionAccess(bool CanView, bool CanApproveReview, bool CanReturnToEditor,
    bool CanReject, bool CanContinueVerification);
