using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class ReleaseAuthorResponseRequest
{
    [Range(1, int.MaxValue)] public int ResponseFileId { get; set; }
    [Range(1, 1000)] public int SourceReviewRound { get; set; }
    [Range(2, 1000)] public int TargetReviewRound { get; set; }
    public bool ConfirmAnonymized { get; set; }
    [Required] public IFormFile AnonymousFile { get; set; } = null!;
}
