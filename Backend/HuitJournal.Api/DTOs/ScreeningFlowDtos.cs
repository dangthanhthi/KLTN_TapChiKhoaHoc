using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class ScreeningFlowCommand
{
    public Guid RequestId { get; set; }
    [Required] public string ExpectedRevision { get; set; } = "";
    public int SourceFileId { get; set; }
    [Required] public string WorkRole { get; set; } = "Editor";
    [Required] public string Action { get; set; } = "Save";
    public bool MetadataReviewed { get; set; }
    public bool OriginalFileReviewed { get; set; }
    public bool AttachmentsReviewed { get; set; }
    [Range(0, 100), Microsoft.AspNetCore.Mvc.ModelBinder(BinderType = typeof(HuitJournal.Api.Infrastructure.InvariantDecimalFormBinder))]
    public decimal? SimilarityPercent { get; set; }
    [MaxLength(150)] public string? CheckerName { get; set; }
    [MaxLength(4000)] public string? Reason { get; set; }
    public string Recommendation { get; set; } = "TransferToReview";
    public DateTime? SupplementDueDate { get; set; }
    public string? Decision { get; set; }
    public IFormFile? Report { get; set; }
    public IFormFile? Evidence { get; set; }
}

public sealed class ScreeningFlowDraft
{
    public int SourceFileId { get; set; }
    public int SubmissionVersion { get; set; } = 1;
    public bool MetadataReviewed { get; set; }
    public bool OriginalFileReviewed { get; set; }
    public bool AttachmentsReviewed { get; set; }
    public decimal? SimilarityPercent { get; set; }
    public string CheckerName { get; set; } = "";
    public Guid? ReportFileId { get; set; }
    public Guid? EvidenceFileId { get; set; }
    public string Reason { get; set; } = "";
    public string Recommendation { get; set; } = "TransferToReview";
    public DateTime? SupplementDueDate { get; set; }
    public int? EditorId { get; set; }
    public string? Decision { get; set; }
    public string? DecisionReason { get; set; }
}

public sealed record ScreeningFlowAccess(bool CanView, bool CanEdit, bool CanSaveSimilarity, bool CanSubmit, bool CanDecide);
public sealed record ScreeningFlowDocument(int ArticleId, string Stage, string Revision, int SourceFileId,
    ScreeningFlowDraft Draft, ScreeningFlowAccess Permissions);
