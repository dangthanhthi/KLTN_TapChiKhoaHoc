using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;

public sealed record IssueDraftDeletionSnapshot(int IssueId,string Title,string Status,string Revision,
    int ArticleCount,bool CanDelete,string? BlockReason);
public sealed record IssueDraftDeletionReceipt(int IssueId,string Title,int ReturnedArticles,DateTime DeletedUtc,Guid RequestId);
public sealed class IssueDraftDeletionCommand
{
    public Guid RequestId { get; set; }
    [Required,MaxLength(128)] public string ExpectedRevision { get; set; }="";
    [Required,MaxLength(20)] public string WorkRole { get; set; }="EIC";
}
