namespace QL_TapChi_WinForms.Models;

public enum ScreeningReadState { NotLoaded, Loaded, Failed }
public enum ScreeningRecommendation { TransferToReview, RecommendRejection, RequestException, RequestSupplement, HoldForVerification }

public sealed record ScreeningArticleInfo(int ArticleId, string Title, string? EnglishTitle,
    string? Abstract, string? EnglishAbstract, string? Keywords, string Status,
    int SubmitterId, string SubmitterName, string? SubmitterEmail, string? SubmitterAffiliation,
    int FieldId, string FieldName, DateTime? ReceivedAt, DateTime? UpdatedAt);

public sealed record ScreeningFileInfo(int FileId, int ArticleId, string FileName, string FileType,
    long SizeBytes, int? Round, DateTime? UploadedAt, Guid? WorkflowFileId = null)
{
    public string Key => WorkflowFileId.HasValue ? $"workflow:{WorkflowFileId:D}" : $"desktop:{FileId}";
}

public sealed record ScreeningSubmissionMetadata(string? EnglishKeywords, string? ArticleType,
    string? FullTextLanguage, string? References);

public sealed record ScreeningWorkflowData(ScreeningReadState State, ScreeningSubmissionMetadata? Metadata,
    IReadOnlyList<ScreeningFileInfo> Files, string? Error = null, int ScreeningFlowVersion = 0);
public sealed record ScreeningCoauthorInfo(int CoauthorId, int ArticleId, string Name,
    string? Email, string? Affiliation, int Order);
public sealed record ScreeningHistoryInfo(int HistoryId, int ArticleId, string? OldStatus,
    string NewStatus, DateTime? ChangedAt, string? ActorName, string? Note);

public sealed class ScreeningSection<T>
{
    public ScreeningReadState State { get; }
    public IReadOnlyList<T> Items { get; }
    public string? Error { get; }
    public int? Count => State == ScreeningReadState.Loaded ? Items.Count : null;
    private ScreeningSection(ScreeningReadState state, IEnumerable<T> items, string? error)
    { State = state; Items = Array.AsReadOnly(items.ToArray()); Error = error; }
    internal static ScreeningSection<T> Loaded(IEnumerable<T> items) => new(ScreeningReadState.Loaded, items, null);
    internal static ScreeningSection<T> Failed(string error) => new(ScreeningReadState.Failed, Array.Empty<T>(), error);
    internal static ScreeningSection<T> NotLoaded() => new(ScreeningReadState.NotLoaded, Array.Empty<T>(), null);
}

/// <summary>Immutable, session-scoped read data. Local checks are never evidence of a server approval.</summary>
public sealed class ScreeningDossierSnapshot
{
    public int ArticleId { get; }
    public ScreeningArticleInfo? Article { get; }
    public ScreeningSection<ScreeningFileInfo> Files { get; }
    public ScreeningSection<ScreeningCoauthorInfo> Coauthors { get; }
    public ScreeningSection<ScreeningHistoryInfo> History { get; }
    public string? Error { get; }
    public bool Success => Article != null && Error == null;
    public bool SimilarityVerified => ServerFlow?.Draft.ReportFileId != null && ServerFlow.Draft.SourceFileId == ServerFlow.SourceFileId;
    public decimal? SimilarityPercent => SimilarityVerified ? ServerFlow?.Draft.SimilarityPercent : null;
    public string? ServerRevision => ServerFlow?.Revision;
    public ScreeningServerDocument? ServerFlow { get; }
    public string? ServerFlowError { get; }
    public ScreeningWorkflowData Workflow { get; }
    public IReadOnlyList<ScreeningFileInfo> AllFiles => Array.AsReadOnly(Files.Items.Concat(Workflow.Files).ToArray());
    public int? TotalFileCount => Files.State == ScreeningReadState.Loaded && Workflow.State == ScreeningReadState.Loaded
        ? AllFiles.Count : null;
    public IReadOnlyList<string> UnavailableMetadata => Array.AsReadOnly(new[]
    {
        ("EnglishKeywords", Workflow.Metadata?.EnglishKeywords), ("ArticleType", Workflow.Metadata?.ArticleType),
        ("FullTextLanguage", Workflow.Metadata?.FullTextLanguage), ("References", Workflow.Metadata?.References),
        ("AuthorOrcid", (string?)null), ("CorrespondingAuthorEvidence", (string?)null)
    }.Where(p => string.IsNullOrWhiteSpace(p.Item2)).Select(p => p.Item1).ToArray());
    internal int? UserId { get; }
    internal long SessionGeneration { get; }
    internal long RoleGeneration { get; }

    internal ScreeningDossierSnapshot(int articleId, ScreeningArticleInfo? article,
        ScreeningSection<ScreeningFileInfo> files, ScreeningSection<ScreeningCoauthorInfo> coauthors,
        ScreeningSection<ScreeningHistoryInfo> history, int? userId, long sessionGeneration,
        long roleGeneration, string? error = null, ScreeningWorkflowData? workflow = null,
        ScreeningServerDocument? serverFlow = null, string? serverFlowError = null)
    {
        ArticleId = articleId; Article = article; Files = files; Coauthors = coauthors;
        History = history; UserId = userId; SessionGeneration = sessionGeneration;
        RoleGeneration = roleGeneration; Error = error;
        Workflow = workflow ?? new(ScreeningReadState.NotLoaded, null, Array.Empty<ScreeningFileInfo>());
        ServerFlow = serverFlow; ServerFlowError = serverFlowError;
    }

    internal ScreeningDossierSnapshot WithServerFlow(ScreeningServerDocument document) => new(
        ArticleId, Article, Files, Coauthors, History, UserId, SessionGeneration, RoleGeneration,
        Error, Workflow, document, null);
}

public sealed record ScreeningDossierDraft(bool MetadataReviewed = false, bool OriginalFileReviewed = false,
    bool AttachmentsReviewed = false, ScreeningRecommendation Recommendation = ScreeningRecommendation.TransferToReview,
    string Notes = "", ManualSimilarityDraft? Similarity = null, DateTime? SupplementDueDate = null,
    string EvidenceFilePath = "");

public sealed record ScreeningRoutingAssessment(string Recipient, IReadOnlyList<string> Errors)
{
    // Input readiness is separate from server permission, persistence and actual delivery.
    public bool InputReady => Errors.Count == 0;
}

public sealed record ScreeningWorkflowAccess(bool CanView, bool CanOpenFile, bool CanDownloadFile,
    bool CanEditLocalDraft, bool CanRequestSupplement, bool CanSaveSimilarity, bool CanSaveProposal,
    bool CanSubmitToEic, string BlockReasonVi, string BlockReasonEn);

public sealed record ScreeningDownloadResult(bool Success, string? Error);
