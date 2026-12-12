using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanThamTra : Form
{
    private readonly ConcernSnapshot? _snapshot, _sourceSnapshot;
    private readonly ConcernDraft? _draft, _sourceDraft;
    private Action? _languageChangedHandler;
    public ConcernSnapshot? Snapshot => _snapshot;
    public ConcernDraft? Draft => _draft;
    public FrmXacNhanThamTra() : this(null, null) { }
    public FrmXacNhanThamTra(ConcernSnapshot? snapshot, ConcernDraft? draft)
    {
        InitializeComponent(); _sourceSnapshot = snapshot; _sourceDraft = draft;
        _draft = draft == null ? null : draft with { ImplicatedIds = draft.ImplicatedIds?.ToArray() ?? [] };
        _snapshot = snapshot == null ? null : snapshot with { Source = CopySource(snapshot.Source)!, Version = CopyVersion(snapshot.Version),
            History = snapshot.History?.Select(v => CopyVersion(v)!).ToArray() ?? [],
            Actions = snapshot.Actions?.Select(a => a == null ? null! : a with { Version = CopyVersion(a.Version)! }).ToArray() ?? [],
            Authorities = snapshot.Authorities?.ToArray() ?? [], Participants = snapshot.Participants?.ToArray() ?? [] };
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureConcernConfirmationLayout(); ConfigureConcernConfirmationGuard();
        if (CanConfirmConcern(false)) HoldEvidence();
        _languageChangedHandler = () => { if (IsDisposed) return; if (InvokeRequired) { try { BeginInvoke((Action)ApplyLocalizedTexts); } catch (InvalidOperationException) { } } else ApplyLocalizedTexts(); };
        LanguageService.OnLanguageChanged += _languageChangedHandler;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= _languageChangedHandler; _languageChangedHandler = null; ReleaseEvidence(); };
        ApplyLocalizedTexts();
    }
    private static ConcernSource? CopySource(ConcernSource? s) => s == null ? null : s with { Authors = s.Authors?.ToArray() ?? [], Decisions = s.Decisions?.ToArray() ?? [] };
    private static ConcernVersion? CopyVersion(ConcernVersion? v) => v == null ? null : v with { Source = CopySource(v.Source)!, ImplicatedIds = v.ImplicatedIds?.ToArray() ?? [], ImplicatedPeople = v.ImplicatedPeople?.ToArray() };
    private ConcernSource? TargetSource => _draft?.Action == "Save" ? _snapshot?.Source : _snapshot?.Version?.Source;
    internal bool HasCurrentConfirmation => CanConfirmConcern();
    private void ApplyLocalizedTexts()
    {
        if (!CanConfirmConcern()) { InvalidateConcern(); return; }
        bool en = LanguageService.CurrentLanguage == "en"; string action = _draft!.Action; var s = _snapshot!; var source = TargetSource!; var v = s.Version;
        var caption = action switch {
            "Save" => (en ? "Save concern dossier" : "Lưu hồ sơ thẩm tra", en ? "Save dossier" : "Lưu"),
            "Submit" => (en ? "Send dossier for independent review" : "Gửi hồ sơ thẩm tra", en ? "Send for investigation" : "Gửi thẩm tra"),
            "Return" => (en ? "Request concern dossier corrections" : "Yêu cầu bổ sung hồ sơ thẩm tra", en ? "Request dossier updates" : "Yêu cầu bổ sung"),
            _ => (en ? "Record investigation direction" : "Ghi nhận hướng xử lý phản ánh", en ? "Record direction" : "Ghi nhận hướng xử lý") };
        Text = lblDialogTitle.Text = caption.Item1; btnConfirm.Text = caption.Item2; btnCancelAction.Text = en ? "Back" : "Quay lại";
        lblArticleCodeAndStatus.Text = s.ArticleCode + (en ? " · Article status in this dossier: " : " · Trạng thái bài trong hồ sơ: ") + LanguageService.TranslateStatus(source.ArticleStatus);
        lblArticleTitle.Text = string.IsNullOrWhiteSpace(source.Title) ? (en ? "Title not recorded in this dossier" : "Chưa ghi nhận tiêu đề trong hồ sơ này") : source.Title;
        lblCaseCardTitle.Text = en ? "Concern and evidence" : "Phản ánh và bằng chứng";
        _versionInfo.Text = action == "Save" ? (en ? "The information below will be saved as a new dossier version." : "Thông tin bên dưới sẽ được lưu thành một phiên bản hồ sơ mới.")
            : (en ? $"Version {v!.Number} · Saved by {v.EditorName} · " : $"Phiên bản {v!.Number} · Người lưu: {v.EditorName} · ") + DisplayTime(v.SavedUtc, en);
        if (action is "Return" or "Assess") _versionInfo.Text += (en ? "\nSent for review: " : "\nGửi thẩm tra lúc: ") + DisplayTime(v!.SubmittedUtc, en);
        string type = action == "Save" ? _draft.Type : v!.Type;
        lblMetaTypeTitle.Text = en ? "Concern type" : "Loại phản ánh"; lblMetaTypeValue.Text = TranslateType(type, en);
        lblMetaDecisionTitle.Text = en ? "Decision being appealed" : "Quyết định bị khiếu nại";
        var decision = source.Decisions.FirstOrDefault(d => d.Id == (action == "Save" ? _draft.DecisionId : v!.DecisionId));
        lblMetaDecisionValue.Text = type != "Appeal" ? (en ? "Not an appeal" : "Không phải phản ánh khiếu nại") : decision == null ? (en ? "Decision details not recorded" : "Chưa ghi nhận chi tiết quyết định")
            : $"{DecisionKind(decision.Kind, en)} · {DecisionName(decision.Decision, en)}\n{decision.ActorName} · {DisplayTime(decision.AtUtc, en)}";
        lblMetaReporterTitle.Text = en ? "Reported by" : "Người phản ánh"; lblMetaReporterValue.Text = action == "Save" ? _draft.Reporter : v!.Reporter;
        lblMetaContactTitle.Text = en ? "Contact" : "Thông tin liên hệ"; lblMetaContactValue.Text = action == "Save" ? _draft.Contact : v!.Contact;
        lblMetaAuthorityTitle.Text = en ? "Independent Editor-in-Chief" : "Tổng biên tập";
        lblMetaAuthorityValue.Text = action == "Save" ? FormatPerson(s.Authorities.Single(a => a.Id == _draft.AuthorityId)) : string.IsNullOrWhiteSpace(v!.AuthorityName) ? (en ? "Name not recorded" : "Chưa ghi nhận tên") : v.AuthorityName;
        lblMetaEvidenceFileTitle.Text = en ? "Evidence PDF" : "PDF bằng chứng";
        lblMetaEvidenceFileValue.Text = action == "Save" && _evidenceStream != null ? Path.GetFileName(_draft.EvidencePath) + (en ? " · New file to save" : " · File mới sẽ lưu") : Path.GetFileName(v!.Evidence.Name.Replace('\\', '/')) + $" · {v.Evidence.Size:N0} bytes";
        lblMetaReportTitle.Text = en ? "Concern report" : "Nội dung phản ánh"; txtReport.Text = action == "Save" ? _draft.Report : v!.Report;
        lblMetaVerificationNoteTitle.Text = en ? "Editor's verification findings" : "Kết quả kiểm tra của Biên tập viên"; txtVerificationNote.Text = action == "Save" ? _draft.VerificationNote : v!.VerificationNote;
        lblImplicatedTitle.Text = en ? "People involved in this dossier" : "Người liên quan trong hồ sơ";
        colImpName.HeaderText = en ? "Name" : "Họ và tên"; colImpEmail.HeaderText = "Email"; dgvImplicated.Rows.Clear();
        var ids = action == "Save" ? _draft.ImplicatedIds : v!.ImplicatedIds;
        var people = action == "Save" ? s.Participants : v!.ImplicatedPeople ?? [];
        foreach (int id in ids) { var matches = people.Where(p => p != null && p.Id == id).ToArray(); var person = matches.Length == 1 ? matches[0] : null; int row = dgvImplicated.Rows.Add(person?.Name ?? (en ? $"Name not recorded (ID {id})" : $"Chưa ghi nhận tên (mã {id})"), person?.Email ?? "—"); dgvImplicated.Rows[row].Tag = id; }
        _peopleNotice.Text = ids.Count == 0 ? (en ? "No system participant is listed as involved in this dossier." : "Hồ sơ không ghi nhận người liên quan trong hệ thống.") : ""; _peopleNotice.Visible = ids.Count == 0; dgvImplicated.Visible = ids.Count > 0;
        lblActionNotesTitle.Text = en ? "Action being confirmed" : "Thao tác đang xác nhận";
        lblAssessmentTitle.Text = en ? "Investigation direction" : "Hướng xử lý phản ánh"; lblAssessmentTitle.Visible = lblAssessmentValue.Visible = action == "Assess"; lblAssessmentValue.Text = action == "Assess" ? TranslateAssessment(_draft.Assessment, en) : "";
        lblNoteTitle.Text = action == "Submit" ? (en ? "Note to the independent Editor-in-Chief" : "Ghi chú gửi Tổng biên tập") : (en ? "Internal reason for this action" : "Lý do xử lý nội bộ"); txtNote.Text = _draft.Note;
        lblConsequenceTitle.Text = en ? "After confirmation" : "Sau khi xác nhận";
        lblConsequenceText.Text = action switch {
            "Save" => en ? "Save the evidence and verification findings. Academic processing is put on hold or remains on hold; the dossier has not yet been sent to the independent Editor-in-Chief." : "Lưu tài liệu và kết quả kiểm tra. Bài tạm dừng xử lý; hồ sơ chưa được gửi Tổng biên tập.",
            "Submit" => en ? "Send this saved dossier to the assigned independent Editor-in-Chief. The editor cannot change it while awaiting review; the article remains on hold." : "Gửi hồ sơ đã lưu cho Tổng biên tập được phân công. Hồ sơ không thể sửa khi chờ thẩm tra; bài vẫn tạm dừng.",
            "Return" => en ? "Send this dossier back to the editor with the reason above. The editor can correct the dossier and send it again; the article remains on hold." : "Gửi lại hồ sơ cho Biên tập viên kèm lý do ở trên để chỉnh sửa và gửi thẩm tra lại. Bài vẫn tạm dừng xử lý.",
            _ => en ? "Record an internal direction for the next independent resolution step. This does not decide the case or release the hold, and no decision email is sent to authors." : "Ghi nhận hướng xử lý để tiếp tục xác minh. Bài vẫn tạm dừng; chưa có quyết định hoặc thư gửi tác giả." };
        lblNotice.Text = action == "Return" && !SameSource(s.Source, source) ? (en ? "Current sources have changed. This confirmation shows the saved dossier that needs corrections." : "Bài đã thay đổi. Bạn đang xem hồ sơ đã gửi thẩm tra cần bổ sung.")
            : (en ? "Check the people involved, independent reviewer and evidence before confirming. The note is internal." : "Kiểm tra người liên quan và bằng chứng. Ghi chú chỉ dùng nội bộ.");
        dgvImplicated.ClearSelection(); dgvImplicated.CurrentCell = null; btnConfirm.Enabled = true; StyleConcernAction(); FitConcernContent();
    }
    private static string FormatPerson(ConcernPerson p) => $"{p.Name} <{p.Email}>";
    private static string DisplayTime(DateTime? at, bool en) => at.HasValue && at != default(DateTime) ? at.Value.ToVietnamTime().ToString("dd/MM/yyyy HH:mm") : en ? "Time not recorded" : "Chưa ghi nhận thời điểm";
    private static string TranslateType(string type, bool en) => type switch { "Appeal" => en ? "Decision appeal" : "Khiếu nại quyết định", "Conflict" => en ? "Conflict or dispute" : "Xung đột hoặc tranh chấp", _ => en ? "Ethics concern" : "Nghi vấn đạo đức" };
    private static string TranslateAssessment(string type, bool en) => type switch { "NeedClarification" => en ? "Collect explanations" : "Thu thập giải trình", "ReferInvestigation" => en ? "Refer for investigation" : "Chuyển xác minh", _ => en ? "Ready for independent resolution" : "Đủ hồ sơ trình duyệt" };
    private static string DecisionKind(string kind, bool en) => kind switch { "InitialReviewProposal" => en ? "First-round review decision" : "Quyết định sau phản biện vòng đầu", "RevisionProposal" => en ? "Revision decision" : "Quyết định bản sửa", _ => kind };
    private static string DecisionName(string decision, bool en) => decision switch { "Accept" => en ? "Accept" : "Chấp nhận đăng", "Reject" => en ? "Reject" : "Từ chối đăng", "RequestRevision" => en ? "Request revision" : "Yêu cầu sửa bài", _ => LanguageService.TranslateStatus(decision) };
}

