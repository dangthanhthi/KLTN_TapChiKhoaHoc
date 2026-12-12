using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;

public sealed record LegacySampleRepairDocument(int ArticleId,string Title,string TestTitle,string Status,string Mode,
    string Revision,bool CanRepair,string? BlockReason,Guid? RepairId,int? SourceFileId,int? AnonymousFileId);

public sealed class LegacySampleRepairCommand
{
    public Guid RequestId { get; set; }
    [Required,MaxLength(128)] public string ExpectedRevision { get; set; }="";
    [Required,MaxLength(30)] public string Mode { get; set; }="";
    public bool SampleDataConfirmed { get; set; }
    public bool AnonymousCopyChecked { get; set; }
    public bool ClearImportedDoi { get; set; }
    [Required,MinLength(20),MaxLength(2000)] public string Reason { get; set; }="";
    [Required] public IFormFile Source { get; set; }=null!;
    [Required] public IFormFile Anonymous { get; set; }=null!;
}
