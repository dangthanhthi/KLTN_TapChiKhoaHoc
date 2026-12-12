using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanRutBai : Form
{
    private readonly WithdrawalSnapshot? _snapshot, _sourceSnapshot;
    private readonly WithdrawalDraft? _draft;
    private Action? _languageChangedHandler;
    public FrmXacNhanRutBai() : this(null, null) { }
    public FrmXacNhanRutBai(WithdrawalSnapshot? snapshot, WithdrawalDraft? draft)
    {
        InitializeComponent(); _sourceSnapshot = snapshot; _draft = draft == null ? null : draft with { };
        _snapshot = snapshot == null ? null : snapshot with { Basis = CopyBasis(snapshot.Basis), Version = CopyVersion(snapshot.Version), Requests = snapshot.Requests?.ToArray() ?? [], History = snapshot.History?.Select(v => CopyVersion(v)!).ToArray() ?? [] };
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureWithdrawalConfirmationLayout(); ConfigureWithdrawalConfirmationGuard();
        if (CanConfirmWithdrawal(false)) HoldEvidence();
        _languageChangedHandler = () => { if (IsDisposed) return; if (InvokeRequired) { try { BeginInvoke((Action)ApplyLocalizedTexts); } catch (InvalidOperationException) { } } else ApplyLocalizedTexts(); };
        LanguageService.OnLanguageChanged += _languageChangedHandler;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= _languageChangedHandler; _languageChangedHandler = null; ReleaseEvidence(); };
        ApplyLocalizedTexts();
    }
    private static WithdrawalBasis? CopyBasis(WithdrawalBasis? b) => b == null ? null : b with { Authors = b.Authors?.ToArray() ?? [] };
    private static WithdrawalVersion? CopyVersion(WithdrawalVersion? v) => v == null ? null : v with { Basis = CopyBasis(v.Basis)! };
    private WithdrawalBasis? TargetBasis => _draft?.Action == "Save" ? _snapshot?.Basis : _snapshot?.Version?.Basis;
    internal bool HasCurrentConfirmation => CanConfirmWithdrawal();
    private void ApplyLocalizedTexts()
    {
        if (!CanConfirmWithdrawal()) { InvalidateWithdrawal(); return; }
        bool en = LanguageService.CurrentLanguage == "en"; string action = _draft!.Action; var basis = TargetBasis!; var version = _snapshot!.Version;
        var caption = action switch
        {
            "Save" => (en ? "Save withdrawal dossier" : "Lưu hồ sơ yêu cầu rút bài", en ? "Save dossier" : "Lưu"),
            "Submit" => (en ? "Send withdrawal dossier for approval" : "Gửi hồ sơ rút bài để duyệt", en ? "Send for approval" : "Gửi Tổng biên tập"),
            "Return" => (en ? "Request withdrawal dossier corrections" : "Yêu cầu bổ sung hồ sơ rút bài", en ? "Request dossier updates" : "Yêu cầu bổ sung"),
            "Approve" => (en ? "Allow article withdrawal" : "Đồng ý cho rút bài", en ? "Allow withdrawal" : "Đồng ý cho rút bài"),
            _ => (en ? "Decline withdrawal request" : "Không đồng ý rút bài", en ? "Decline withdrawal" : "Không đồng ý rút bài")
        };
        Text = lblDialogTitle.Text = caption.Item1; btnConfirm.Text = caption.Item2; btnCancelAction.Text = en ? "Back" : "Quay lại";
        lblArticleCodeAndStatus.Text = _snapshot.ArticleCode + (en ? " · Article status in this dossier: " : " · Trạng thái bài trong hồ sơ: ") + LanguageService.TranslateStatus(basis.ArticleStatus);
        lblArticleTitle.Text = string.IsNullOrWhiteSpace(basis.Title) ? (en ? "Title not recorded in this dossier" : "Chưa ghi nhận tiêu đề trong hồ sơ này") : basis.Title;
        lblRequestCardTitle.Text = en ? "Author's withdrawal request" : "Yêu cầu rút bài của tác giả";
        lblMetaRequestedByTitle.Text = en ? "Requested by" : "Người yêu cầu";
        var author = basis.Authors.Single(a => a.UserId == basis.RequestedBy);
        lblMetaRequestedByValue.Text = $"{author.Name} <{author.Email}>";
        lblMetaRequestedTimeTitle.Text = en ? "Request time" : "Thời điểm gửi yêu cầu";
        lblMetaRequestedTimeValue.Text = basis.RequestedUtc == default ? (en ? "Not recorded" : "Chưa ghi nhận") : basis.RequestedUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
        lblMetaReasonTitle.Text = en ? "Author's reason" : "Lý do tác giả nêu"; txtRequestReason.Text = basis.Reason;
        lblAuthorsTitle.Text = en ? "Authors in this dossier" : "Danh sách tác giả trong hồ sơ";
        colAuthorName.HeaderText = en ? "Name" : "Họ và tên"; colAuthorEmail.HeaderText = "Email"; colAuthorRole.HeaderText = en ? "Role" : "Vai trò";
        dgvAuthors.Rows.Clear();
        foreach (var a in basis.Authors)
        {
            int row = dgvAuthors.Rows.Add(a.Name, a.Email, a.Primary ? (en ? "Main author" : "Tác giả chính") : (en ? "Co-author" : "Đồng tác giả")); dgvAuthors.Rows[row].Tag = a;
            foreach (DataGridViewCell cell in dgvAuthors.Rows[row].Cells) cell.ToolTipText = cell.Value?.ToString() ?? "";
        }
        lblEvaluationCardTitle.Text = en ? "Evidence and editor's recommendation" : "Bằng chứng và đề nghị của Biên tập viên";
        string consent = action == "Save" ? _draft.ConsentStatus : version!.ConsentStatus;
        string recommendation = action == "Save" ? _draft.Recommendation : version!.Recommendation;
        lblMetaConsentStatusTitle.Text = en ? "Author agreement" : "Ý kiến của các tác giả";
        lblMetaConsentStatusValue.Text = consent switch { "AllAgreed" => en ? "All authors have agreed" : "Tất cả tác giả đã đồng ý", "Incomplete" => en ? "Not all authors have agreed" : "Chưa đủ ý kiến đồng ý", _ => en ? "Authors disagree" : "Có ý kiến không đồng ý" };
        lblMetaRecommendationTitle.Text = en ? "Editor's recommendation" : "Đề nghị của Biên tập viên";
        lblMetaRecommendationValue.Text = recommendation == "ApproveWithdrawal" ? (en ? "Allow withdrawal" : "Đề nghị cho rút bài") : (en ? "Decline withdrawal" : "Đề nghị không cho rút bài");
        lblMetaEvidenceFileTitle.Text = en ? "Evidence PDF" : "PDF bằng chứng";
        lblMetaEvidenceFileValue.Text = action == "Save" && _evidenceStream != null ? Path.GetFileName(_draft.EvidencePath) + (en ? " · New file to save" : " · File mới sẽ lưu") : Path.GetFileName(version!.Evidence.Name.Replace('\\', '/')) + $" · {version.Evidence.Size:N0} bytes";
        _versionInfo.Text = action == "Save" ? (en ? "The information shown here will be saved as a new dossier version." : "Thông tin bên dưới sẽ được lưu thành một phiên bản hồ sơ mới.")
            : (en ? $"Version {version!.Number} · Saved by {version.EditorName} · " : $"Phiên bản {version!.Number} · Người lưu: {version.EditorName} · ") + (version.SavedUtc == default ? (en ? "Time not recorded" : "Chưa ghi nhận thời điểm") : version.SavedUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"));
        if (action is "Return" or "Approve" or "Reject") _versionInfo.Text += (en ? "\nSent for approval: " : "\nGửi duyệt lúc: ") + (version!.SubmittedUtc is { } sent && sent != default ? sent.ToVietnamTime().ToString("dd/MM/yyyy HH:mm") : en ? "Not recorded" : "Chưa ghi nhận");
        lblMetaConsentNoteTitle.Text = en ? "Recorded author agreement" : "Ghi nhận ý kiến các tác giả"; txtConsentNote.Text = action == "Save" ? _draft.ConsentNote : version!.ConsentNote;
        lblNoteTitle.Text = action == "Save" ? (en ? "Internal save note" : "Ghi chú lưu hồ sơ") : action == "Submit" ? (en ? "Note to the Editor-in-Chief" : "Ghi chú gửi Tổng biên tập") : (en ? "Internal reason for this action" : "Lý do xử lý nội bộ"); txtNote.Text = _draft.Note;
        bool decision = action is "Approve" or "Reject"; lblAuthorMessageTitle.Text = en ? "Message to the author" : "Thông báo gửi tác giả";
        txtAuthorMessage.Text = decision ? _draft.AuthorMessage : ""; lblAuthorMessageTitle.Visible = txtAuthorMessage.Visible = decision;
        lblConsequenceTitle.Text = en ? "After confirmation" : "Sau khi xác nhận";
        lblConsequenceText.Text = action switch
        {
            "Save" => en ? "Save the evidence and recorded author agreement. No withdrawal decision is made; the dossier can then be checked and sent for approval." : "Lưu bằng chứng và ghi nhận ý kiến tác giả. Chưa quyết định cho rút bài; sau đó có thể kiểm tra và gửi Tổng biên tập duyệt.",
            "Submit" => en ? "Send this saved dossier to the Editor-in-Chief. The editor cannot change it while waiting for a decision." : "Gửi đúng hồ sơ đã lưu này đến Tổng biên tập. Biên tập viên không sửa hồ sơ trong khi chờ quyết định.",
            "Return" => en ? "Send the saved dossier back to the editor with the reason shown above. The author's withdrawal request remains pending." : "Gửi lại hồ sơ đã lưu cho Biên tập viên kèm lý do ở trên để chỉnh sửa. Yêu cầu rút bài của tác giả vẫn chờ xử lý.",
            "Approve" => en ? "The article will become Withdrawn. Active review assignments and pending proofs will be cancelled. The dossier, files and history are retained; the author's message is queued for delivery." : "Bài chuyển sang Đã rút. Các phân công phản biện đang hoạt động và bản in thử đang chờ sẽ bị hủy. Hồ sơ, file và lịch sử vẫn được giữ; thông báo tác giả được đưa vào hàng đợi gửi.",
            _ => en ? "Decline only the withdrawal request. The article continues its editorial workflow; this does not reject the manuscript. The author's message is queued for delivery." : "Không đồng ý yêu cầu rút bài. Bài tiếp tục quy trình biên tập; đây không phải quyết định từ chối bài. Thông báo tác giả được đưa vào hàng đợi gửi."
        };
        lblNotice.Text = action == "Return" && !SameBasis(_snapshot.Basis, basis) ? (en ? "Current sources have changed. This confirmation shows the saved dossier that needs corrections." : "Bài đã thay đổi. Bạn đang xem hồ sơ đã gửi duyệt cần bổ sung.")
            : decision ? (en ? "The internal reason and the author's message are separate. Check both before confirming; mail delivery is tracked separately." : "Lý do nội bộ và thông báo tác giả được ghi riêng. Kiểm tra cả hai trước khi xác nhận; kết quả gửi thư được theo dõi riêng.")
            : (en ? "Check the request, authors and evidence in this dossier before confirming." : "Kiểm tra yêu cầu, tác giả và bằng chứng trong hồ sơ này trước khi xác nhận.");
        dgvAuthors.ClearSelection(); dgvAuthors.CurrentCell = null; btnConfirm.Enabled = true; StyleWithdrawalAction(); FitWithdrawalContent();
    }
}
