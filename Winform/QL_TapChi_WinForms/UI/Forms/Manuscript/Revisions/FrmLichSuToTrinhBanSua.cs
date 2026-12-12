using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmLichSuToTrinhBanSua : Form
{
    private readonly Guid? _selectedProposalId;
    private RevisionProposal[]? _history;
    private readonly int? _actor;
    private readonly JournalWorkRole _role;
    private readonly long _session;
    private bool _bindingHistory,_historyShown;

    public FrmLichSuToTrinhBanSua() : this(Array.Empty<RevisionProposal>(), null) { }

    public FrmLichSuToTrinhBanSua(IReadOnlyList<RevisionProposal> history, Guid? selectedProposalId)
    {
        InitializeComponent();
        _selectedProposalId = selectedProposalId;
        _history=history?.ToArray();_actor=AuthService.CurrentUser?.MaNguoiDung;_role=AuthService.CurrentWorkRole;_session=JournalApiClient.CurrentSessionGeneration; if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

        UITheme.ApplyModernGridStyle(dgvProposals, enableContentSizing: false);
        dgvProposals.RowTemplate.Height = 32;
        dgvProposals.ColumnHeadersHeight = 34;

        btnClose.Click += (s, e) => Close();
        dgvProposals.CurrentCellChanged += DgvProposals_SelectionChanged;

        colTime.Name = nameof(colTime); colEditor.Name = nameof(colEditor); colState.Name = nameof(colState);
        colRecommendation.Name = nameof(colRecommendation); colDecision.Name = nameof(colDecision);
        ConfigureReadableProposalHistory();
        LanguageService.OnLanguageChanged+=RefreshProposalHistory;AuthService.OnRoleModeChanged+=RefreshProposalHistory;JournalApiClient.OnSessionExpired+=RefreshProposalHistory;
        Disposed+=(_,_)=>{LanguageService.OnLanguageChanged-=RefreshProposalHistory;AuthService.OnRoleModeChanged-=RefreshProposalHistory;JournalApiClient.OnSessionExpired-=RefreshProposalHistory;_history=null;};
        Shown+=(_,_)=>{RefreshProposalHistory();_historyShown=true;};RefreshProposalHistory();
    }

    private void RefreshProposalHistory()
    {
        if(IsDisposed||Disposing)return;if(InvokeRequired){try{BeginInvoke(RefreshProposalHistory);}catch(InvalidOperationException){}return;}
        ApplyLocalizedTexts();
        if(_history==null||_selectedProposalId==Guid.Empty||!AuthService.IsLoggedIn||_actor is not >0||AuthService.CurrentUser?.MaNguoiDung!=_actor||AuthService.CurrentWorkRole!=_role||_role is not(JournalWorkRole.Editor or JournalWorkRole.EditorInChief)||JournalApiClient.CurrentSessionGeneration!=_session
            ||_history.Any(p=>p==null||p.Id==Guid.Empty||p.EditorId<=0||p.Draft==null||p.Evidence?.ArticleId is not >0||p.Decision!=null&&(p.Decision.ActorId<=0||p.Decision.Draft==null))
            ||_history.Select(p=>p.Id).Distinct().Count()!=_history.Length||_history.Select(p=>p.Evidence.ArticleId).Distinct().Count()>1)
        {
            _history=null;dgvProposals.Rows.Clear();UpdateDetail(null);lblSubtitle.Text=LanguageService.CurrentLanguage=="en"?"Source or session changed. Reopen the dossier.":"Tài liệu hoặc thông tin đăng nhập đã thay đổi. Hãy mở lại hồ sơ.";lblDetailTitle.Text=LanguageService.CurrentLanguage=="en"?"History unavailable":"Không thể hiển thị lịch sử";
        }
        else BindHistory(_history);
        FitReadableProposalHistory();
    }
    private static string ProposalHistoryDate(DateTime value)=>value==default?"—":(value.Kind==DateTimeKind.Unspecified?DateTime.SpecifyKind(value,DateTimeKind.Utc):value).ToVietnamTime().ToString("dd/MM/yyyy HH:mm");

    private void BindHistory(IReadOnlyList<RevisionProposal> history)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        int count = history?.Count ?? 0;
        lblSubtitle.Text = isEn
            ? $"Total proposal sessions recorded: {count}"
            : $"Tổng số lần lập tờ trình đã ghi nhận: {count}";

        Guid? selected=_historyShown?(dgvProposals.CurrentRow?.Tag as RevisionProposal)?.Id:_selectedProposalId;
        _bindingHistory=true;
        try{
        dgvProposals.Rows.Clear();UpdateDetail(null);
        if (history == null || history.Count == 0)
        {
            txtSummary.Text = isEn ? "(No proposal history found)" : "(Không có dữ liệu lịch sử tờ trình)";
            pnlDecisionBox.Visible = false;
            return;
        }

        int targetIndex = -1;
        var ordered = history.OrderByDescending(p => p.AtUtc).ThenByDescending(p=>p.Id).ToList();

        for (int i = 0; i < ordered.Count; i++)
        {
            var p = ordered[i];
            string decisionText = p.Decision != null
                ? TranslateDecision(p.Decision.Draft.Decision)
                : "—";

            int idx = dgvProposals.Rows.Add(
                ProposalHistoryDate(p.AtUtc),
                p.EditorName+Environment.NewLine+ProposalHistoryDate(p.AtUtc),
                TranslateState(p.State),
                TranslateRecommendation(p.Draft.Recommendation),
                decisionText
            );

            dgvProposals.Rows[idx].Tag = p;

            if (selected.HasValue && p.Id == selected.Value)
            {
                targetIndex = idx;
            }
        }

        if (targetIndex >= 0 && targetIndex < dgvProposals.Rows.Count)
        {
            dgvProposals.CurrentCell = dgvProposals.Rows[targetIndex].Cells[colEditor.Index];
            dgvProposals.Rows[targetIndex].Selected = true;
            UpdateDetail(dgvProposals.Rows[targetIndex].Tag as RevisionProposal);
        }
        else {dgvProposals.CurrentCell=null;dgvProposals.ClearSelection();}
        }finally{_bindingHistory=false;}
    }

    private void DgvProposals_SelectionChanged(object? sender, EventArgs e)
    {
        if(_bindingHistory)return;UpdateDetail(dgvProposals.CurrentRow?.Tag as RevisionProposal);FitReadableProposalHistory();
    }

    private void UpdateDetail(RevisionProposal? p)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        txtInternalReason.Clear();txtAuthorNotice.Clear();lblDecisionHeader.Text=lblDecisionMeta.Text="";
        _revisionHistoryDetails.Present([],[]);
        if (p == null)
        {
            lblMetaState.Text = "—";
            lblMetaRec.Text = "—";
            lblMetaEditor.Text = "—";
            txtSummary.Text = string.Empty;
            pnlDecisionBox.Visible = false;
            lblDetailTitle.Text=isEn?"Select a proposal to view details":"Chọn tờ trình để xem chi tiết";
            lblSubtitle.Text=isEn?$"Saved proposals: {_history?.Length??0}":$"Tờ trình đã lưu: {_history?.Length??0}";
            return;
        }

        lblMetaState.Text = TranslateState(p.State);
        lblMetaRec.Text = TranslateRecommendation(p.Draft.Recommendation);
        lblMetaEditor.Text = $"{p.EditorName} ({ProposalHistoryDate(p.AtUtc)})";
        lblDetailTitle.Text=p.Evidence.Title;
        string revision=p.Evidence.RevisionNumber>0?p.Evidence.RevisionNumber.ToString():"—",round=p.Evidence.SourceReviewRound>0?p.Evidence.SourceReviewRound.ToString():"—";
        lblSubtitle.Text = LanguageService.CurrentLanguage == "en"
            ? $"{p.Evidence.ArticleCode} · Revision {revision} · Source round {round}"
            : $"{p.Evidence.ArticleCode} · Bản sửa {revision} · Nhận xét vòng {round}";

        txtSummary.Text = p.Draft.Summary;

        if (p.Decision != null)
        {
            pnlDecisionBox.Visible = true;
            lblDecisionHeader.Text = isEn
                ? $"Editor-in-Chief Decision: {TranslateDecision(p.Decision.Draft.Decision)}"
                : $"Quyết định của Tổng biên tập: {TranslateDecision(p.Decision.Draft.Decision)}";

            lblDecisionMeta.Text = isEn
                ? $"Decided by: {p.Decision.ActorName} · Date: {ProposalHistoryDate(p.Decision.AtUtc)}"
                : $"Người quyết định: {p.Decision.ActorName} · Thời điểm: {ProposalHistoryDate(p.Decision.AtUtc)}";

            txtInternalReason.Text = p.Decision.Draft.InternalReason;
            var decisionFields=new List<(string,string?)>();
            if(p.Decision.Draft.RevisionScope!=null)decisionFields.Add((isEn?"Revision scope":"Mức sửa",p.Decision.Draft.RevisionScope=="Major"?(isEn?"Major":"Chỉnh sửa lớn"):(isEn?"Minor":"Chỉnh sửa nhỏ")));
            if(p.Decision.Draft.RereviewRequired is bool required)decisionFields.Add((isEn?"Re-review":"Tái phản biện",required?(isEn?"Yes":"Có"):(isEn?"No":"Không")));
            if (p.Decision.Draft.RevisionDue is DateTime due)
                decisionFields.Add((isEn?"Revision due":"Hạn sửa",due.ToString("dd/MM/yyyy")));
            if (p.Decision.TargetReviewRound is int targetRound)
                decisionFields.Add((isEn?"Next review round":"Vòng phản biện tiếp theo",targetRound.ToString()));
            _revisionHistoryDetails.Present(decisionFields,[(isEn?"Re-review instructions":"Yêu cầu tái phản biện",p.Decision.Draft.RereviewInstructions)]);

            if (!string.IsNullOrWhiteSpace(p.Decision.Draft.AuthorNotice))
            {
                lblAuthorNoticeHeader.Visible = true;
                txtAuthorNotice.Visible = true;
                txtAuthorNotice.Text = p.Decision.Draft.AuthorNotice;
            }
            else
            {
                lblAuthorNoticeHeader.Visible = false;
                txtAuthorNotice.Visible = false;
            }
        }
        else
        {
            pnlDecisionBox.Visible = false;
        }
    }

    private static string TranslateState(string state) => RevisionProposalLayout.State(state);

    private static string TranslateRecommendation(string rec)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (rec, isEn) switch
        {
            ("Accept", true) => "Accept Manuscript",
            ("Accept", false) => "Chấp nhận đăng",
            ("Reject", true) => "Reject Manuscript",
            ("Reject", false) => "Từ chối đăng",
            ("RequestRevision", true) => "Request Further Revision",
            ("RequestRevision", false) => "Yêu cầu sửa thêm",
            ("RequireRereview", true) => "Require Re-review",
            ("RequireRereview", false) => "Tổ chức tái phản biện",
            ("SeekGuidance", true) => "Seek Editor-in-Chief Guidance",
            ("SeekGuidance", false) => "Xin ý kiến chỉ đạo Tổng biên tập",
            _ => rec
        };
    }

    private static string TranslateDecision(string dec)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (dec, isEn) switch
        {
            ("RequireAdditionalReview", true) => "Require supplemental review",
            ("RequireAdditionalReview", false) => "Yêu cầu phản biện bổ sung",
            ("ReturnToEditor", true) => "Return to Editor",
            ("ReturnToEditor", false) => "Yêu cầu bổ sung",
            ("Accept", true) => "Accept Manuscript",
            ("Accept", false) => "Chấp nhận đăng bài",
            ("Reject", true) => "Reject Manuscript",
            ("Reject", false) => "Từ chối đăng",
            ("RequestRevision", true) => "Request Revision",
            ("RequestRevision", false) => "Yêu cầu tác giả sửa",
            ("RequireRereview", true) => "Require Re-review",
            ("RequireRereview", false) => "Yêu cầu tái phản biện",
            _ => dec
        };
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        Text = isEn
            ? "Revision Processing History · JST HUIT"
            : "Lịch sử xử lý bản sửa · Tạp chí Khoa học và Công nghệ HUIT";
        lblDialogTitle.Text = isEn
            ? "Revision processing history"
            : "Lịch sử xử lý bản sửa";
        lblGridTitle.Text = isEn ? "Saved proposals:" : "Tờ trình đã lưu:";
        lblDetailTitle.Text = isEn ? "Selected proposal details:" : "Chi tiết tờ trình:";
        lblMetaStateTitle.Text = isEn ? "State:" : "Trạng thái:";
        lblMetaRecTitle.Text = isEn ? "Biên tập viên lập tờ trình:" : "Đề xuất Biên tập viên:";
        lblMetaEditorTitle.Text = isEn ? "Editor:" : "Người lập:";
        lblSummaryTitle.Text = isEn ? "Editor Proposal Summary:" : "Tổng hợp nhận xét:";
        lblAuthorNoticeHeader.Text = isEn ? "Author Notification Letter:" : "Thông báo gửi tác giả:";
        btnClose.Text = isEn ? "Close" : "Đóng";

        colTime.HeaderText = isEn ? "Timestamp" : "Thời điểm";
        colEditor.HeaderText = isEn ? "Editor" : "Biên tập viên trình";
        colState.HeaderText = isEn ? "State" : "Trạng thái";
        colRecommendation.HeaderText = isEn ? "Proposal" : "Đề xuất Biên tập viên";
        colDecision.HeaderText = isEn ? "Editor-in-Chief Decision" : "Quyết định Tổng biên tập";
    }
}
