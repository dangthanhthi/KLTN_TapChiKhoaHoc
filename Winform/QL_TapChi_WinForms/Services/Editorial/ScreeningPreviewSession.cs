using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>
/// In-memory screening simulation requested by the user while the deployed API source is pending.
/// No HTTP, database writes, email or real academic decisions. The view must identify this mode.
/// </summary>
public sealed class ScreeningPreviewSession
{
    private readonly ScreeningDossierSnapshot _snapshot;
    private readonly object _gate = new();
    private readonly Dictionary<Guid, (string Signature, ScreeningPreviewRecord Receipt)> _receipts = new();
    private ScreeningPreviewRecord _record;

    private ScreeningPreviewSession(ScreeningDossierSnapshot snapshot)
    {
        _snapshot = snapshot;
        _record = new(snapshot.ArticleId, 1, ScreeningPreviewStage.Editing, new(),
            Array.Empty<ScreeningPreviewEvent>());
    }

    public static ScreeningPreviewSession? Start(ScreeningDossierSnapshot snapshot) =>
        ScreeningDossierService.GetPermissions(snapshot).CanEditLocalDraft ? new(snapshot) : null;

    public ScreeningPreviewResult Read()
    {
        lock (_gate) return Current() ? new(true, null, _record) : Denied();
    }

    public ScreeningWorkflowAccess GetPermissions()
    {
        lock (_gate)
        {
            var actual = ScreeningDossierService.GetPermissions(_snapshot);
            bool current = Current(), edit = current && _record.Stage == ScreeningPreviewStage.Editing;
            string reason = !current ? "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi."
                : _record.Stage == ScreeningPreviewStage.AwaitingAuthor ? "Chờ tác giả bổ sung (chạy thử)."
                : _record.Stage is ScreeningPreviewStage.AwaitingEic or ScreeningPreviewStage.HeldForVerification
                    ? "Chờ Tổng biên tập xử lý (chạy thử)." : "";
            return new(current, actual.CanOpenFile && current, actual.CanDownloadFile && current,
                edit, edit, edit, edit, edit, reason, !current ? "Session or role changed."
                    : edit ? "" : "Awaiting the next recipient (preview).");
        }
    }

    public ScreeningPreviewResult SaveDraft(ScreeningDossierDraft draft, long expectedRevision, Guid requestId) =>
        Execute("SaveDraft", draft, expectedRevision, requestId, () =>
            (null, ScreeningPreviewStage.Editing, "Biên tập viên"));

    public ScreeningPreviewResult SaveSimilarity(ScreeningDossierDraft draft, long expectedRevision, Guid requestId) =>
        Execute("SaveSimilarity", draft, expectedRevision, requestId, () =>
        {
            var assessment = ManualSimilarityService.Evaluate(draft.Similarity);
            return (assessment.IsComplete ? null : assessment.MessageVi, ScreeningPreviewStage.Editing, "Biên tập viên");
        });

    public ScreeningPreviewResult Send(ScreeningDossierDraft draft, long expectedRevision, Guid requestId) =>
        Execute("Send", draft, expectedRevision, requestId, () =>
        {
            var routing = ScreeningRoutingPolicy.Evaluate(_snapshot, draft, DateTime.Today);
            var stage = draft.Recommendation switch
            {
                ScreeningRecommendation.RequestSupplement => ScreeningPreviewStage.AwaitingAuthor,
                ScreeningRecommendation.HoldForVerification => ScreeningPreviewStage.HeldForVerification,
                _ => ScreeningPreviewStage.AwaitingEic
            };
            return (routing.InputReady ? null : string.Join(Environment.NewLine, routing.Errors), stage, routing.Recipient);
        });

    private ScreeningPreviewResult Execute(string action, ScreeningDossierDraft draft, long revision, Guid requestId,
        Func<(string? Error, ScreeningPreviewStage Stage, string Recipient)> evaluate)
    {
        lock (_gate)
        {
            if (!Current()) return Denied();
            if (requestId == Guid.Empty) return new(false, "Thiếu mã thao tác chạy thử.", null);
            string signature = JsonSerializer.Serialize(new { action, draft, revision });
            if (_receipts.TryGetValue(requestId, out var previous))
                return previous.Signature == signature ? new(true, null, previous.Receipt)
                    : new(false, "Mã thao tác đã được dùng cho nội dung khác.", null);
            if (revision != _record.Revision) return new(false, "Bản chạy thử đã thay đổi. Hãy đọc lại trước khi thao tác.", null);
            if (_record.Stage != ScreeningPreviewStage.Editing) return new(false, "Bản chạy thử đang chờ người nhận xử lý.", null);
            var result = evaluate();
            if (result.Error != null) return new(false, result.Error, null);
            var events = _record.Events.Append(new ScreeningPreviewEvent(DateTimeOffset.UtcNow,
                action, result.Recipient, draft.Notes)).ToArray();
            _record = new(_snapshot.ArticleId, _record.Revision + 1, result.Stage, draft, Array.AsReadOnly(events));
            _receipts.Add(requestId, (signature, _record));
            return new(true, null, _record);
        }
    }

    private bool Current() => ScreeningDossierService.IsCurrent(_snapshot);
    private static ScreeningPreviewResult Denied() => new(false, "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại hồ sơ.", null);
}
