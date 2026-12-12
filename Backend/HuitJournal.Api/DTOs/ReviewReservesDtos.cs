using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class ReviewReservesCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; }="";
    [Required] public int[] ReviewerIds { get; set; }=[];
    public DateTime ResponseDue { get; set; }
    public DateTime CompletionDue { get; set; }
    public bool MandatoryAssignment { get; set; }
    [Required, MinLength(10), MaxLength(2000)] public string Reason { get; set; }="";
}
