using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmNhanXetNguonBanSua : Form
{
    private RevisionSourceReview? _sourceReview;
    private readonly int _sourceRound;
    private readonly int? _actor;
    private readonly JournalWorkRole _role;
    private readonly long _session;
    public FrmNhanXetNguonBanSua() : this(new RevisionSourceReview(1, 1, "Chuyên gia mẫu", 1, "Accept", "Nhận xét mẫu", null, DateTime.Now), 1) { }

    public FrmNhanXetNguonBanSua(RevisionSourceReview review, int round)
    {
        _actor=AuthService.CurrentUser?.MaNguoiDung;_role=AuthService.CurrentWorkRole;_session=JournalApiClient.CurrentSessionGeneration;
        _sourceRound=round;_sourceReview=review;
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        btnClose.Click += (s, e) => Close();
        ConfigureReadableSourceComments();
        LanguageService.OnLanguageChanged+=RefreshSourceComments;
        AuthService.OnRoleModeChanged+=RefreshSourceComments;
        JournalApiClient.OnSessionExpired+=RefreshSourceComments;
        Disposed+=(_,_)=>{LanguageService.OnLanguageChanged-=RefreshSourceComments;AuthService.OnRoleModeChanged-=RefreshSourceComments;JournalApiClient.OnSessionExpired-=RefreshSourceComments;_sourceReview=null;};
        RefreshSourceComments();
    }

    private void RefreshSourceComments()
    {
        if(IsDisposed||Disposing)return;
        if(InvokeRequired){try{BeginInvoke(RefreshSourceComments);}catch(InvalidOperationException){}return;}
        ApplyLocalizedTexts();
        if(_sourceReview==null||_sourceReview.AssignmentId<=0||_sourceReview.EvaluationId<=0||_sourceReview.ReviewerId<=0||_sourceRound<=0
            ||!AuthService.IsLoggedIn||_actor is not >0||AuthService.CurrentUser?.MaNguoiDung!=_actor||AuthService.CurrentWorkRole!=_role
            ||_role is not(JournalWorkRole.Editor or JournalWorkRole.EditorInChief)||JournalApiClient.CurrentSessionGeneration!=_session)
        {
            _sourceReview=null;bool en=LanguageService.CurrentLanguage=="en";
            lblDialogTitle.Text=en?"Source comments unavailable":"Không thể hiển thị nhận xét làm căn cứ";
            lblReviewerMeta.Text=en?"The source or session changed. Reopen the dossier.":"Tài liệu hoặc thông tin đăng nhập đã thay đổi. Hãy mở lại hồ sơ.";
            lblRecommendationBadge.Text="";txtAuthorComments.Clear();txtConfidentialComments.Clear();
        }
        else BindReview(_sourceReview,_sourceRound);
        FitReadableSourceComments();
    }

    private void BindReview(RevisionSourceReview review, int round)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string date=review.EvaluatedAt==default?"—":review.EvaluatedAt.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");

        lblDialogTitle.Text = isEn
            ? $"Source review · Round {round}"
            : $"Nhận xét làm căn cứ · Vòng {round}";

        lblReviewerMeta.Text = isEn
            ? $"Reviewer: {review.ReviewerName} · Submitted: {date}"
            : $"Chuyên gia: {review.ReviewerName} · Ngày nộp: {date}";

        string rec = !string.IsNullOrWhiteSpace(review.Recommendation) ? review.Recommendation : "—";
        lblRecommendationBadge.Text = isEn ? $"Recommendation: {rec}" : $"Kiến nghị: {rec}";

        string author = !string.IsNullOrWhiteSpace(review.AuthorComments)
            ? review.AuthorComments
            : (isEn ? "No comments for the author." : "Không có nhận xét gửi tác giả.");
        if(txtAuthorComments.Text!=author)txtAuthorComments.Text=author;

        string confidential = !string.IsNullOrWhiteSpace(review.ConfidentialComments)
            ? review.ConfidentialComments
            : (isEn ? "No private comments for editors." : "Không có nhận xét riêng gửi Ban biên tập.");
        if(txtConfidentialComments.Text!=confidential)txtConfidentialComments.Text=confidential;
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        Text = isEn ? "Reviewer Evaluation Comments · JST HUIT" : "Nhận xét chuyên gia phản biện · Tạp chí Khoa học và Công nghệ HUIT";
        btnClose.Text = isEn ? "Close" : "Đóng";
        lblAuthorHeader.Text = isEn
            ? "Comments for the author"
            : "Nhận xét gửi tác giả";
        lblConfidentialHeader.Text = isEn
            ? "Private comments for editors"
            : "Nhận xét riêng gửi Ban biên tập";
    }
}
