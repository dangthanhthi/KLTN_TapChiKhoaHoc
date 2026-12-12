using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanPhatHanhSo : Form
{
    private readonly IssueReleaseSnapshot? _snapshot, _sourceSnapshot;
    private readonly IssueReleaseDraft? _draft;
    private Action? _languageChangedHandler;

    public FrmXacNhanPhatHanhSo() : this(null, null) { }
    public FrmXacNhanPhatHanhSo(IssueReleaseSnapshot? snapshot, IssueReleaseDraft? draft)
    {
        InitializeComponent();
        _sourceSnapshot = snapshot; _draft = draft == null ? null : draft with { };
        _snapshot = snapshot == null ? null : snapshot with
        {
            CurrentContents = CopyContents(snapshot.CurrentContents),
            Submission = snapshot.Submission == null ? null : snapshot.Submission with { Contents = CopyContents(snapshot.Submission.Contents)! },
            History = snapshot.History?.Select(s => s == null ? null! : s with { Contents = CopyContents(s.Contents)! }).ToArray() ?? []
        };
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureReleaseConfirmationLayout(); ConfigureReleaseConfirmationGuard(); SetupLanguageSubscription(); ApplyLocalizedTexts();
    }
    private static IssuePreparationVersion? CopyContents(IssuePreparationVersion? value) => value == null ? null : value with { Articles = value.Articles?.ToArray() ?? [] };
    private IssuePreparationVersion? Target => _draft?.Action == "Submit" ? _snapshot?.CurrentContents : _snapshot?.Submission?.Contents;
    internal bool HasCurrentConfirmation => CanConfirmRelease();
    private void SetupLanguageSubscription()
    {
        _languageChangedHandler = () => { if (IsDisposed) return; if (InvokeRequired) { try { BeginInvoke((Action)ApplyLocalizedTexts); } catch (InvalidOperationException) { } } else ApplyLocalizedTexts(); };
        LanguageService.OnLanguageChanged += _languageChangedHandler;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= _languageChangedHandler; _languageChangedHandler = null; };
    }
    private void ApplyLocalizedTexts()
    {
        if (!CanConfirmRelease()) { InvalidateRelease(); return; }
        bool en = LanguageService.CurrentLanguage == "en";
        string action = _draft!.Action; var target = Target!;
        var caption = action switch
        {
            "Submit" => (en ? "Send issue for approval" : "Gửi số tạp chí để duyệt", en ? "Send for approval" : "Gửi Tổng biên tập"),
            "Return" => (en ? "Request issue corrections" : "Yêu cầu sửa hồ sơ số tạp chí", en ? "Request dossier updates" : "Yêu cầu bổ sung"),
            "Approve" => (en ? "Approve issue release" : "Duyệt phát hành số tạp chí", en ? "Approve release" : "Duyệt phát hành"),
            "Schedule" => (en ? "Schedule publication" : "Hẹn phát hành số tạp chí", en ? "Schedule publication" : "Hẹn phát hành"),
            _ => (en ? "Publish journal issue" : "Phát hành số tạp chí", en ? "Publish issue" : "Phát hành")
        };
        Text = lblDialogTitle.Text = caption.Item1; btnConfirm.Text = caption.Item2; btnCancelAction.Text = en ? "Back" : "Quay lại";
        lblIssueTitle.Text = (en ? "Issue: " : "Số tạp chí: ") + target.IssueTitle;
        lblIssueMeta.Text = en ? $"Volume {target.Volume}, issue {target.IssueNumber}, {target.Year}" : $"Tập {target.Volume}, số {target.IssueNumber}, năm {target.Year}";
        if (target.PlannedDate.HasValue) lblIssueMeta.Text += (en ? " · Planned date: " : " · Ngày dự kiến: ") + target.PlannedDate.Value.ToString("dd/MM/yyyy");
        lblIssueStatus.Text = (en ? "Issue status: " : "Trạng thái số: ") + LanguageService.TranslateStatus(_snapshot!.Status);
        lblDossierCardTitle.Text = en ? "Dossier being confirmed" : "Hồ sơ đang xác nhận";
        lblMetaVersionTitle.Text = en ? "Saved contents:" : "Nội dung đã lưu:";
        string saved = target.AtUtc == default ? (en ? "Time not recorded" : "Chưa ghi nhận thời điểm") : target.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm");
        lblMetaVersionValue.Text = $"v{target.Number} · {target.EditorName} · {saved}";
        if (_snapshot.Submission is { } sub && action != "Submit")
        {
            string at = sub.SubmittedUtc == default ? (en ? "Time not recorded" : "Chưa ghi nhận thời điểm") : sub.SubmittedUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm");
            lblMetaVersionValue.Text += en ? $"\nSubmission {sub.Number} · {sub.EditorName} · {at}" : $"\nLần gửi duyệt {sub.Number} · {sub.EditorName} · {at}";
            if (action is "Publish" or "Schedule") lblMetaVersionValue.Text += (en ? "\nApproved by: " : "\nNgười duyệt: ") + sub.DecisionActorName + " · " + sub.DecisionUtc!.Value.ToVietnamTime().ToString("dd/MM/yyyy HH:mm") + (en ? "\nApproval grounds: " : "\nCăn cứ đã duyệt: ") + sub.DecisionNote;
        }
        lblMetaArticleCountTitle.Text = en ? "Articles:" : "Số bài:"; lblMetaArticleCountValue.Text = target.Articles.Count.ToString();
        lblMetaPageRangeTitle.Text = en ? "Pages:" : "Trang:";
        var pages = target.Articles.Where(a => a.StartPage.HasValue && a.EndPage.HasValue).ToArray();
        lblMetaPageRangeValue.Text = pages.Length == 0 ? (en ? "Not paged" : "Chưa phân trang") : $"{pages.Min(a => a.StartPage)} – {pages.Max(a => a.EndPage)} ({pages.Length}/{target.Articles.Count})";
        lblMetaVerificationTitle.Text = en ? "Review confirmation:" : "Xác nhận đã kiểm tra:";
        lblMetaVerificationValue.Text = action == "Return" ? (en ? "Reason and correction request checked" : "Đã kiểm tra lý do và yêu cầu sửa") : (en ? "Article list, pages and source PDFs checked" : "Đã kiểm tra danh sách bài, phân trang và file PDF làm căn cứ");
        lblArticlesListTitle.Text = en ? "Articles in this dossier" : "Danh sách bài trong hồ sơ này";
        colArtCode.HeaderText = en ? "Code" : "Mã bài"; colArtTitle.HeaderText = en ? "Title" : "Tiêu đề"; colArtPages.HeaderText = en ? "Pages" : "Trang"; colArtDoi.HeaderText = "DOI";
        dgvArticles.Columns["colPdf"].HeaderText = en ? "PDF file" : "File PDF";
        dgvArticles.Rows.Clear();
        foreach (var a in target.Articles)
        {
            string state = a.DoiState switch { "Verified" => en ? "Verified" : "Đã xác thực", "Pending" => en ? "Pending verification" : "Chờ xác thực", "Failed" => en ? "Verification failed" : "Lỗi xác thực", "Superseded" => en ? "Superseded" : "Đã thay thế", _ => a.DoiState };
            string doi = string.IsNullOrWhiteSpace(a.Doi) ? (en ? "No DOI" : "Chưa có DOI") : $"{a.Doi}\n{state}";
            int row = dgvArticles.Rows.Add(a.ArticleCode, a.Title, a.StartPage.HasValue && a.EndPage.HasValue ? $"{a.StartPage} – {a.EndPage}" : en ? "Not paged" : "Chưa phân trang", doi, a.PdfName ?? "—");
            dgvArticles.Rows[row].Tag = a;
            foreach (DataGridViewCell cell in dgvArticles.Rows[row].Cells) cell.ToolTipText = cell.Value?.ToString() ?? "";
        }
        txtNote.Text = _draft.Note;
        lblNoteTitle.Text = action switch { "Submit" => en ? "Editor submission note" : "Ghi chú gửi Tổng biên tập", "Return" => en ? "Reason and requested corrections" : "Lý do và yêu cầu sửa", "Approve" => en ? "Approval grounds" : "Căn cứ duyệt phát hành", _ => en ? "Publication note" : "Ghi chú phát hành" };
        lblConsequenceTitle.Text = en ? "After confirmation" : "Sau khi xác nhận";
        lblConsequenceText.Text = action switch
        {
            "Submit" => en ? "This saved article list and pagination will be sent to the Editor-in-Chief and locked for review. The issue is not yet published." : "Danh sách bài và phân trang đã lưu sẽ được gửi đến Tổng biên tập và khóa để duyệt. Số tạp chí chưa được phát hành.",
            "Return" => en ? "The dossier will be sent back to the editor with the reason shown above. The editor can correct it, save a new version and send it for approval again." : "Hồ sơ được gửi lại cho Biên tập viên kèm lý do ở trên. Biên tập viên có thể sửa, lưu phiên bản mới và gửi duyệt lại.",
            "Approve" => en ? "Release will be approved. Publishing is a separate action; this approval does not make the issue public." : "Số tạp chí được duyệt phát hành. Cần thực hiện riêng thao tác Phát hành để công bố cho bạn đọc.",
            "Schedule" => en ? $"The issue will be published at {target.PlannedDate:dd/MM/yyyy HH:mm} after the system checks this approved dossier again." : $"Hệ thống sẽ kiểm tra lại hồ sơ đã duyệt và phát hành lúc {target.PlannedDate:dd/MM/yyyy HH:mm}.",
            _ => en ? "The issue and its articles will be published on the journal website. Author notifications will be queued; delivery results are tracked separately." : "Số tạp chí và các bài trong số được công bố trên website. Thư thông báo tác giả được đưa vào hàng đợi; kết quả gửi được theo dõi riêng."
        };
        lblNotice.Text = action == "Schedule" ? "" : action == "Publish" ? (en ? "Published contents become read-only in this workflow. Check the article list and PDF files before proceeding." : "Sau khi phát hành, hồ sơ chuyển sang chỉ xem. Kiểm tra kỹ danh sách bài và PDF trước khi thực hiện.")
            : action == "Return" && !SameContents(_snapshot.CurrentContents, target) ? (en ? "Current contents have changed. This confirmation shows the saved submission that needs corrections." : "Nội dung hiện tại đã đổi. Hộp này hiển thị đúng hồ sơ đã gửi duyệt đang cần chỉnh sửa.")
            : (en ? "This confirmation uses the saved dossier shown below." : "Thao tác áp dụng cho đúng hồ sơ đã lưu hiển thị bên dưới.");
        if (action == "Schedule") ConfigureCompactSchedule(target, en);
        dgvArticles.ClearSelection(); dgvArticles.CurrentCell = null; btnConfirm.Enabled = true; ConfigureReleaseActionButton(); FitReleaseContent();
    }
}
