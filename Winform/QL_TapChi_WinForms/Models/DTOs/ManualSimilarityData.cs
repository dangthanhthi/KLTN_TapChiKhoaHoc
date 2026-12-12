namespace QL_TapChi_WinForms.Models;

/// <summary>Editor-entered result from an external checker; this is an unsaved local draft.</summary>
public sealed record ManualSimilarityDraft(decimal? Percent = null, string ReportFilePath = "", string CheckerName = "");

public enum ManualSimilarityState { MissingData, Invalid, BelowThreshold, AtOrAboveThreshold }

/// <summary>A threshold assessment, never evidence of a saved report or an editorial approval.</summary>
public sealed record ManualSimilarityAssessment(ManualSimilarityState State, decimal? Percent,
    bool HasReport, string MessageVi, string MessageEn)
{
    public bool MeetsThreshold => State == ManualSimilarityState.BelowThreshold;
    public bool IsComplete => State is ManualSimilarityState.BelowThreshold or ManualSimilarityState.AtOrAboveThreshold;
}
