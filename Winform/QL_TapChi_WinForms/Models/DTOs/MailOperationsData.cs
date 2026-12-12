namespace QL_TapChi_WinForms.Models;
public sealed record MailOperationBinding(Guid OutboxId,int ArticleId,Guid SourceId,string SourceKind,string SourceHash,string Fingerprint,DateTime BoundUtc,string Basis);
public sealed record MailOperationAudit(string Action,int ActorId,DateTime AtUtc,string Note,string State,int Attempts,MailOperationBinding? Binding);
public sealed record MailOperationRow(Guid Id,string Kind,string Recipient,string Subject,string State,int Attempts,DateTime CreatedUtc,DateTime? LastAttemptUtc,bool Bound);
public sealed record MailOperationAccess(bool CanBind,bool CanRetry,bool CanCancel,bool CanMarkSent,bool CanMarkNotSent,string? BlockReason);
public sealed record MailOperationSource(int ArticleId,string ArticleCode,string Title,Guid SourceId,string SourceKind,DateTime AtUtc,string AuthorMessage);
public sealed record MailOperationSnapshot(Guid Id,string Revision,MailOperationRow Mail,MailOperationBinding? Binding,bool SourceCurrent,string? Text,string DeliveryMode,IReadOnlyList<MailOperationAudit> Actions,IReadOnlyList<MailOperationSource> Sources,MailOperationAccess Access)
{
 internal int? ActorId{get;init;}internal long SessionGeneration{get;init;}internal long RoleGeneration{get;init;}
}
public sealed record MailOperationDraft(string Action,bool Acknowledged,int ArticleId,Guid SourceId,string Note);
public sealed record MailOperationResult(bool Success,string? Error,MailOperationSnapshot? Snapshot,bool OutcomeUncertain=false,bool ReloadRequired=false);
public enum MailOperationRecovery{None,RetryPending,ReloadRequired}
