using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
public sealed record MailOperationBinding(Guid OutboxId,int ArticleId,Guid SourceId,string SourceKind,string SourceHash,string Fingerprint,DateTime BoundUtc,string Basis);
public sealed record MailOperationAudit(string Action,int ActorId,DateTime AtUtc,string Note,string State,int Attempts,MailOperationBinding? Binding);
public sealed record MailOperationRow(Guid Id,string Kind,string Recipient,string Subject,string State,int Attempts,DateTime CreatedUtc,DateTime? LastAttemptUtc,bool Bound);
public sealed record MailOperationAccess(bool CanBind,bool CanRetry,bool CanCancel,bool CanMarkSent,bool CanMarkNotSent,string? BlockReason);
public sealed record MailOperationSource(int ArticleId,string ArticleCode,string Title,Guid SourceId,string SourceKind,DateTime AtUtc,string AuthorMessage);
public sealed record MailOperationSnapshot(Guid Id,string Revision,MailOperationRow Mail,MailOperationBinding? Binding,bool SourceCurrent,string? Text,string DeliveryMode,IReadOnlyList<MailOperationAudit> Actions,IReadOnlyList<MailOperationSource> Sources,MailOperationAccess Access);
public sealed class MailOperationCommand
{
 public Guid RequestId{get;set;}
 [Required,MaxLength(20)]public string WorkRole{get;set;}="EIC";
 [Required,MaxLength(128)]public string ExpectedRevision{get;set;}="";
 [Required,MaxLength(20)]public string Action{get;set;}="";
 public bool Acknowledged{get;set;}public int ArticleId{get;set;}public Guid SourceId{get;set;}
 [Required,MinLength(10),MaxLength(4000)]public string Note{get;set;}="";
}
