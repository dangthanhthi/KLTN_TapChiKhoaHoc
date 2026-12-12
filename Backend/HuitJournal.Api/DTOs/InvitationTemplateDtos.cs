using HuitJournal.Shared;
namespace HuitJournal.Api.DTOs;

public sealed record InvitationTemplateVersion(Guid Id, string Kind, InvitationTemplate Template, int ActorId, string ActorName, DateTime AtUtc);
public sealed record InvitationTemplateDocument(string Kind, Guid Version, InvitationTemplate Template,
    InvitationTemplate DefaultTemplate, string Sender, InvitationFacts Sample, IReadOnlyList<InvitationTemplateVersion> History);
public sealed record SaveInvitationTemplate(Guid RequestId, Guid ExpectedVersion, InvitationTemplate Template, string WorkRole = "EIC");
public sealed record TestInvitationTemplate(Guid RequestId, string Recipient, InvitationTemplate Template, string WorkRole = "EIC");
