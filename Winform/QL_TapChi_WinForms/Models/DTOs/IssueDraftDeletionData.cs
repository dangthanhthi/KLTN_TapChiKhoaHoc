namespace QL_TapChi_WinForms.Models;
public sealed record IssueDraftDeletionSnapshot(int IssueId,string Title,string Status,string Revision,int ArticleCount,bool CanDelete,string? BlockReason)
{
    internal int? ActorId {get;init;}
    internal long Session {get;init;}
    internal long RoleGeneration {get;init;}
    internal string Role {get;init;}="";
}
public sealed record IssueDraftDeletionReadResult(bool Success,string? Error,IssueDraftDeletionSnapshot? Snapshot);
public sealed record IssueDraftDeletionResult(bool Success,string? Error,int ReturnedArticles,bool OutcomeUncertain=false,bool ReloadRequired=false);
