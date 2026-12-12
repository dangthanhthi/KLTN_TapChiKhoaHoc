namespace QL_TapChi_WinForms.Models;

public enum ScreeningPreviewStage { Editing, AwaitingAuthor, AwaitingEic, HeldForVerification }

public sealed record ScreeningPreviewEvent(DateTimeOffset At, string Action, string Recipient, string Note);

/// <summary>Explicit simulation data. Never represents a server receipt or a real notification.</summary>
public sealed record ScreeningPreviewRecord(int ArticleId, long Revision, ScreeningPreviewStage Stage,
    ScreeningDossierDraft Draft, IReadOnlyList<ScreeningPreviewEvent> Events)
{
    public bool IsPreview => true;
}

public sealed record ScreeningPreviewResult(bool Success, string? Error, ScreeningPreviewRecord? Record);
