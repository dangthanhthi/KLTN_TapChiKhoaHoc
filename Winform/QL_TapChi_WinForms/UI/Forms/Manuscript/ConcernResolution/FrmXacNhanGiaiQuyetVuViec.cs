using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanGiaiQuyetVuViec : Form
{
    private readonly ConcernResolutionSnapshot? _snapshot, _sourceSnapshot;
    private readonly ConcernResolutionDraft? _draft;
    private readonly string _sourceStamp, _copyStamp;
    private Action? _languageChangedHandler;
    public ConcernResolutionSnapshot? Snapshot => _snapshot;
    public ConcernResolutionDraft? Draft => _draft;
    public FrmXacNhanGiaiQuyetVuViec() : this(null, null) { }
    public FrmXacNhanGiaiQuyetVuViec(ConcernResolutionSnapshot? snapshot, ConcernResolutionDraft? draft)
    {
        InitializeComponent();
        _sourceSnapshot = snapshot; _snapshot = CopySnapshot(snapshot); _draft = draft == null ? null : draft with { };
        _sourceStamp = Stamp(snapshot); _copyStamp = Stamp(_snapshot);
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureResolutionLayout(); ConfigureResolutionGuard();
        if (CanConfirmResolution(false)) HoldEvidence();
        _languageChangedHandler = () => { if (IsDisposed) return; if (InvokeRequired) { try { BeginInvoke((Action)ApplyLocalizedTexts); } catch (InvalidOperationException) { } } else ApplyLocalizedTexts(); };
        LanguageService.OnLanguageChanged += _languageChangedHandler;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= _languageChangedHandler; _languageChangedHandler = null; ReleaseEvidence(); };
        ApplyLocalizedTexts();
    }
    internal bool HasCurrentConfirmation
    {
        get { if (CanConfirmResolution()) return true; InvalidateResolution(); return false; }
    }
    private ConcernResolutionBasis? TargetBasis => _draft?.Action == "Save" ? _snapshot?.Basis : _snapshot?.Version?.Basis;
    private void ApplyLocalizedTexts()
    {
        if (!CanConfirmResolution()) { InvalidateResolution(); return; }
        bool en = LanguageService.CurrentLanguage == "en"; var s = _snapshot!; var d = _draft!; var v = s.Version; var b = TargetBasis!; var intake = b.Intake;
        var caption = d.Action switch {
            "Save" => (en ? "Save verification dossier" : "Lưu", en ? "Save dossier" : "Lưu"),
            "Submit" => (en ? "Submit verification dossier" : "Gửi duyệt hồ sơ xác minh", en ? "Submit for independent approval" : "Gửi Tổng biên tập"),
            "Return" => (en ? "Request verification dossier updates" : "Yêu cầu bổ sung hồ sơ xác minh", en ? "Request dossier updates" : "Yêu cầu bổ sung"),
            _ => (en ? "Issue independent resolution decision" : "Ban hành", en ? "Issue decision" : "Ban hành quyết định") };
        Text = lblTitle.Text = caption.Item1; btnConfirm.Text = d.Action=="Decide"?ResolutionActionCaption(d.DecisionOutcome,en):caption.Item2; btnCancelAction.Text = en ? "Back" : "Quay lại";
        _context.Text = s.ArticleCode;
        lblArticleCodeAndStatus.Text = en ? "Article status recorded in this dossier: " : "Trạng thái bài trong hồ sơ: "; lblArticleCodeAndStatus.Text += en ? LanguageService.TranslateStatus(b.Source.ArticleStatus) : b.Source.ArticleStatus;
        lblArticleTitle.Text = string.IsNullOrWhiteSpace(b.Source.Title) ? (en ? "Title not recorded in this dossier" : "Chưa ghi nhận tiêu đề trong hồ sơ này") : b.Source.Title;
        lblSubtitle.Text = d.Action == "Return" && Stamp(s.Basis) != Stamp(b) ? (en ? "Current sources have changed. The saved dossier being returned is shown below." : "Bài đã thay đổi. Bên dưới là hồ sơ đã gửi duyệt cần bổ sung.")
            : (en ? "Check the evidence, independent authority and action before confirming." : "Kiểm tra hồ sơ và thao tác trước khi xác nhận.");
        _versionInfo.Text = d.Action == "Save" ? (en ? "Save as a new verification dossier version." : "Lưu thành một phiên bản hồ sơ xác minh mới.")
            : (en ? $"Version {v!.Number} · Saved by {v.EditorName} · " : $"Phiên bản {v!.Number} · Người lưu: {v.EditorName} · ") + DisplayTime(v.SavedUtc, en);
        if (d.Action is "Return" or "Decide") _versionInfo.Text += (en ? "\nSubmitted: " : "\nGửi duyệt lúc: ") + DisplayTime(v!.SubmittedUtc, en);
        lblIntakeBasisCardTitle.Text = en ? "Concern and initial evidence" : "Phản ánh và bằng chứng";
        lblMetaTypeTitle.Text = en ? "Concern type" : "Loại phản ánh"; lblMetaTypeValue.Text = TranslateType(intake.Type, en);
        lblMetaReporterTitle.Text = en ? "Reported by" : "Người phản ánh"; lblMetaReporterValue.Text = intake.Reporter;
        lblMetaContactTitle.Text = en ? "Contact" : "Thông tin liên hệ"; lblMetaContactValue.Text = intake.Contact;
        lblMetaAppealedDecTitle.Text = en ? "Decision being appealed" : "Quyết định bị khiếu nại";
        var appealed = intake.Source.Decisions.FirstOrDefault(x => x.Id == intake.DecisionId);
        lblMetaAppealedDecValue.Text = intake.Type != "Appeal" ? (en ? "Not an appeal" : "Không phải phản ánh khiếu nại") : appealed == null ? (en ? "Decision details not recorded" : "Chưa ghi nhận chi tiết quyết định") : $"{DecisionKind(appealed.Kind, en)} · {DecisionName(appealed.Decision, en)}\n{appealed.ActorName} · {DisplayTime(appealed.AtUtc, en)}";
        lblMetaImplicatedTitle.Text = en ? "People involved in the intake dossier" : "Người liên quan trong hồ sơ tiếp nhận";
        lblMetaImplicatedValue.Text = intake.ImplicatedIds.Count == 0 ? (en ? "No system participant listed" : "Không ghi nhận người liên quan trong hệ thống") : string.Join("; ", intake.ImplicatedIds.Select(id => intake.ImplicatedPeople?.FirstOrDefault(p => p.Id == id) is { } person ? $"{person.Name} <{person.Email}>" : en ? $"Name not recorded (ID {id})" : $"Chưa ghi nhận tên (mã {id})"));
        lblMetaB1AssessmentTitle.Text = en ? "Initial investigation direction" : "Hướng thẩm tra ban đầu"; lblMetaB1AssessmentValue.Text = TranslateAssessment(intake.Assessment, en);
        lblMetaB1EvidenceTitle.Text = en ? "Intake evidence PDF" : "PDF bằng chứng tiếp nhận"; lblMetaB1EvidenceValue.Text = EvidenceName(intake.Evidence);
        _intakeReport.Text = intake.Report; _intakeVerification.Text = intake.VerificationNote;
        lblVerificationCardTitle.Text = en ? "Verification dossier" : "Hồ sơ xác minh";
        lblMetaAuthorityTitle.Text = en ? "Independent Editor-in-Chief" : "Tổng biên tập";
        lblMetaAuthorityValue.Text = d.Action == "Save" ? FormatPerson(s.Authorities.Single(a => a.Id == d.AuthorityId)) : string.IsNullOrWhiteSpace(v!.AuthorityName) ? (en ? "Name not recorded" : "Chưa ghi nhận tên") : v.AuthorityName;
        lblMetaProcessBasisTitle.Text = en ? "Basis for independent assignment" : "Căn cứ xử lý"; _processText.Text = d.Action == "Save" ? d.ProcessBasis : v!.ProcessBasis;
        lblMetaResponseStateTitle.Text = en ? "Explanation status" : "Tình trạng giải trình"; lblMetaResponseStateValue.Text = TranslateResponseState(d.Action == "Save" ? d.ResponseState : v!.ResponseState, en);
        lblMetaResponseNoteTitle.Text = en ? "Explanation findings" : "Ghi nhận giải trình"; _responseText.Text = d.Action == "Save" ? d.ResponseNote : v!.ResponseNote;
        lblMetaFindingTitle.Text = en ? "Verification finding" : "Kết quả xác minh"; lblMetaFindingValue.Text = TranslateFinding(d.Action == "Save" ? d.Finding : v!.Finding, en);
        lblMetaFindingsTitle.Text = en ? "Verification details" : "Chi tiết xác minh"; _findingsText.Text = d.Action == "Save" ? d.Findings : v!.Findings;
        lblMetaProposedOutcomeTitle.Text = en ? "Editor's recommendation" : "Đề xuất của Biên tập viên"; lblMetaProposedOutcomeValue.Text = TranslateOutcome(d.Action == "Save" ? d.ProposedOutcome : v!.ProposedOutcome, en);
        lblMetaB2EvidenceTitle.Text = en ? "Verification evidence PDF" : "PDF hồ sơ xác minh";
        lblMetaB2EvidenceValue.Text = d.Action == "Save" && _evidenceStream != null ? Path.GetFileName(d.EvidencePath) + (en ? " · New file to save" : " · File mới sẽ lưu") : EvidenceName(v!.Evidence);
        lblActionCardTitle.Text = en ? "Action being confirmed" : "Thao tác đang xác nhận";
        lblMetaActionNameTitle.Text = en ? "Action" : "Thao tác"; lblMetaActionNameValue.Text = TranslateAction(d.Action, en);
        lblMetaNoteTitle.Text = en ? "Internal reason for this action" : "Lý do xử lý nội bộ"; _noteText.Text = d.Note;
        lblMetaDecisionOutcomeTitle.Text = en ? "Resolution decision" : "Quyết định giải quyết"; lblMetaDecisionOutcomeValue.Text = d.Action == "Decide" ? TranslateOutcome(d.DecisionOutcome, en) : "";
        lblMetaAuthorMessageTitle.Text = en ? "Official notice to author" : "Thông báo chính thức gửi tác giả"; _authorText.Text = d.Action == "Decide" ? d.AuthorMessage : "";
        lblMetaDecisionOutcomeTitle.Visible = lblMetaDecisionOutcomeValue.Visible = lblMetaAuthorMessageTitle.Visible = _authorText.Visible = d.Action == "Decide";
        lblConsequenceTitle.Text = en ? "After confirmation" : "Sau khi xác nhận";
        lblConsequenceText.Text = d.Action switch {
            "Save" => en ? "Save the evidence dossier. The article remains on hold; the dossier has not yet been submitted for independent approval." : "Lưu hồ sơ xác minh. Bài vẫn tạm dừng; hồ sơ chưa gửi Tổng biên tập.",
            "Submit" => en ? "Send this saved version to the assigned independent Editor-in-Chief. Editor changes are locked while awaiting approval; the article remains on hold." : "Gửi đúng phiên bản đã lưu này đến Tổng biên tập được phân công. Biên tập viên không sửa hồ sơ khi đang chờ duyệt; bài tiếp tục tạm dừng.",
            "Return" => en ? "Return this saved dossier to the editor with the reason above. The editor can correct and resubmit it; the article remains on hold and no resolution decision is issued." : "Gửi lại đúng hồ sơ đã lưu cho Biên tập viên kèm lý do ở trên để bổ sung và gửi lại. Bài tiếp tục tạm dừng; chưa ban hành quyết định giải quyết.",
            _ => DecisionEffect(d.DecisionOutcome, en) };
        lblConsequenceNotice.Text = d.Action == "Decide" ? (en ? "The official author notice is queued separately after the decision is accepted. This confirmation does not prove that an email has been delivered." : "Thông báo cho tác giả được xếp hàng riêng sau khi quyết định được ghi nhận. Xác nhận này chưa có nghĩa thư đã được gửi thành công.") : "";
        lblConsequenceNotice.Visible = d.Action == "Decide"; btnConfirm.Enabled = true; StyleResolutionAction(); FitResolutionContent();
    }
    private static string DecisionKind(string kind, bool en) => kind switch { "InitialReviewProposal" => en ? "First-round review decision" : "Quyết định sau phản biện vòng đầu", "RevisionProposal" => en ? "Revision decision" : "Quyết định bản sửa", _ => en ? "Academic decision" : "Quyết định bài báo" };
    private static string DecisionName(string decision, bool en) => decision switch { "Accept" => en ? "Accept" : "Chấp nhận đăng", "Reject" => en ? "Reject" : "Từ chối đăng", "RequestRevision" => en ? "Request revision" : "Yêu cầu sửa bài", _ => LanguageService.TranslateStatus(decision) };
    private static string ResolutionActionCaption(string? outcome,bool en)=>outcome switch
    {
        "RejectForViolation"=>en?"Reject manuscript":"Từ chối bài",
        "CloseNoAction"=>en?"Close concern":"Kết thúc phản ánh",
        "UpholdDecision"=>en?"Uphold decision":"Giữ quyết định",
        "ReopenDecision"=>en?"Reconsider decision":"Xem xét lại quyết định",
        "ResumeAfterRemedy"=>en?"Resume processing":"Tiếp tục xử lý",
        "KeepSuspended"=>en?"Continue verification":"Tạm dừng để kiểm tra thêm",
        _=>en?"Confirm decision":"Xác nhận quyết định"
    };
    private static string FormatPerson(ConcernPerson p) => $"{p.Name} <{p.Email}>";
    private static string EvidenceName(ConcernEvidence e) => Path.GetFileName(e.Name.Replace('\\', '/')) + $" · {e.Size:N0} bytes";
    private static string DisplayTime(DateTime? at, bool en) => at.HasValue && at.Value != default ? at.Value.ToVietnamTime().ToString("dd/MM/yyyy HH:mm") : en ? "Time not recorded" : "Chưa ghi nhận thời điểm";
    private static string DecisionEffect(string outcome, bool en) => outcome switch {
        "KeepSuspended" => en ? "Keep this case open for further verification. The article remains on hold." : "Tiếp tục kiểm tra phản ánh. Bài chưa được xử lý tiếp. Bài vẫn tạm dừng xử lý để bổ sung căn cứ.",
        "CloseNoAction" => en ? "Close this case with no violation found. Release this case's hold and preserve the academic process." : "Đóng phản ánh vì không có vi phạm cần xử lý. Gỡ tạm dừng do phản ánh này; tiến trình bài giữ nguyên.",
        "UpholdDecision" => en ? "Uphold the appealed academic decision. Close this case and release its hold." : "Giữ nguyên quyết định bị khiếu nại. Đóng phản ánh và gỡ tạm dừng của phản ánh này.",
        "ReopenDecision" => en ? "Reopen the current academic decision for independent reconsideration. The editor prepares a new proposal; the prior decision maker is excluded from reconsideration." : "Xem xét lại quyết định. Biên tập viên lập tờ trình mới; người đã ra quyết định trước đó không tham gia lần xét lại này.",
        "RejectForViolation" => en ? "Reject the article for a confirmed ethics violation. Cancel active review assignments and pending proof tasks, close this case and retain its record." : "Từ chối đăng do vi phạm đã được xác minh. Hủy các phân công phản biện đang hoạt động và yêu cầu duyệt bản in thử đang chờ; đóng phản ánh và giữ lịch sử.",
        _ => en ? "Resume processing after verified conflict remedy. Cancel implicated participants' tasks where applicable and release this case's hold." : "Tiếp tục xử lý bài sau khi xác minh việc khắc phục xung đột. Hủy công việc của người liên quan nếu có và gỡ tạm dừng của phản ánh này." };
    private static string TranslateType(string? type, bool isEn) => type switch
    {
        "Appeal" => isEn ? "Decision Appeal" : "Khiếu nại quyết định",
        "Conflict" => isEn ? "Authorship / Conflict of Interest" : "Xung đột / tranh chấp",
        "Ethics" => isEn ? "Research / Academic Ethics Concern" : "Nghi vấn đạo đức",
        _ => type ?? "—"
    };

    private static string TranslateAssessment(string? assessment, bool isEn) => assessment switch
    {
        "NeedClarification" => isEn ? "Request Clarification Statement" : "Yêu cầu giải trình",
        "ReferInvestigation" => isEn ? "Refer to Investigation" : "Chuyển xác minh",
        "ReadyForIndependentDecision" => isEn ? "Ready for Independent Decision" : "Đủ hồ sơ trình duyệt",
        _ => assessment ?? "—"
    };

    private static string TranslateResponseState(string state, bool isEn) => state switch
    {
        "Received" => isEn ? "Response Received" : "Đã nhận giải trình",
        "NotApplicableByPolicy" => isEn ? "Not Applicable by Policy" : "Không yêu cầu theo quy chế",
        "Pending" => isEn ? "Pending Response" : "Chưa hoàn tất giải trình",
        _ => state
    };

    private static string TranslateFinding(string finding, bool isEn) => finding switch
    {
        "NoViolation" => isEn ? "No Violation Identified" : "Không xác định có vi phạm",
        "AppealReviewed" => isEn ? "Appeal Grounds Reviewed" : "Đã xem xét căn cứ khiếu nại",
        "RemedyVerified" => isEn ? "Conflict Remedy Verified" : "Đã xác minh việc khắc phục",
        "ViolationConfirmed" => isEn ? "Ethics Violation Confirmed" : "Đã xác minh vi phạm",
        "Unresolved" => isEn ? "Inconclusive / Unresolved" : "Chưa đủ căn cứ",
        _ => finding
    };

    private static string TranslateOutcome(string? outcome, bool isEn) => outcome switch
    {
        "KeepSuspended" => isEn ? "Keep Suspended / Further Investigation" : "Tạm dừng để kiểm tra thêm",
        "CloseNoAction" => isEn ? "Close Case - No Action" : "Kết thúc phản ánh vì không có vi phạm cần xử lý",
        "UpholdDecision" => isEn ? "Uphold Appealed Decision" : "Giữ quyết định bị khiếu nại",
        "ReopenDecision" => isEn ? "Reopen Decision for Independent Review" : "Xem xét lại quyết định",
        "RejectForViolation" => isEn ? "Reject Article for Confirmed Violation" : "Từ chối bài do vi phạm đã được xác minh",
        "ResumeAfterRemedy" => isEn ? "Resume Article After Conflict Remedy" : "Tiếp tục xử lý sau khi khắc phục xung đột lợi ích",
        _ => outcome ?? "—"
    };

    private static string TranslateAction(string action, bool isEn) => action switch
    {
        "Save" => isEn ? "Save Evidence Dossier" : "Lưu",
        "Submit" => isEn ? "Submit to Independent Editor-in-Chief" : "Gửi Tổng biên tập",
        "Return" => isEn ? "Return to Editor" : "Yêu cầu bổ sung",
        "Decide" => isEn ? "Enact Independent Decision" : "Ban hành",
        _ => action
    };

    private static string TranslateStage(string stage, bool isEn) => stage switch
    {
        "Preparing" => isEn ? "PREPARING" : "CHƯA TRÌNH",
        "Editing" => isEn ? "VERIFICATION IN PROGRESS" : "Biên tập viên ĐANG LẬP HỒ SƠ",
        "PendingAuthority" => isEn ? "PENDING INDEPENDENT Editor-in-Chief" : "CHỜ DUYỆT",
        "Returned" => isEn ? "RETURNED FOR REVISION" : "Tổng biên tập TRẢ BỔ SUNG",
        "FollowUp" => isEn ? "FOLLOW-UP · HOLD" : "THEO DÕI THÊM · TẠM DỪNG",
        "Resolved" => isEn ? "CASE RESOLVED" : "ĐÃ GIẢI QUYẾT XONG",
        _ => stage
    };
}
