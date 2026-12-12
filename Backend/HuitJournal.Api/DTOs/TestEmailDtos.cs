using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class TestEmailRequest
{
    public Guid RequestId { get; set; }
    [Required, EmailAddress, MaxLength(150)] public string Recipient { get; set; } = "";
    [RegularExpression("^(Invitation|Templates)$")] public string Template { get; set; } = "Invitation";
}

public sealed record TestEmailResult(Guid Id, bool SmtpAccepted, string State, string SenderEmail, string Message);
