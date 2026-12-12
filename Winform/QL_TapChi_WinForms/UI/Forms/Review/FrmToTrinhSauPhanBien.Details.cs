using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
{
    private DossierSummaryView? _proposalDetailsView,_decisionDetailsView;
    private InitialReviewDecisionSnapshot? _details19Source;
    private string? _details19Language;
    private void ConfigureProposalDetails()
    {
        DossierSummaryView Replace(TextBox original,string name)
        {
            var parent=original.Parent!;int index=parent.Controls.GetChildIndex(original);
            var view=new DossierSummaryView{Name=name,Visible=false};
            parent.Controls.Add(view);parent.Controls.SetChildIndex(view,index);return view;
        }
        _proposalDetailsView=Replace(txtProposalReadOnly,"proposalDetailsView");
        _decisionDetailsView=Replace(txtDecisionReadOnly,"decisionDetailsView");
    }
    private void RenderProposalDetails()
    {
        if(_proposalDetailsView==null||_decisionDetailsView==null)return;
        var access=InitialReviewDecisionService.GetPermissions(_snapshot);
        bool en=LanguageService.CurrentLanguage=="en",eic=_snapshot?.WorkRole=="EIC";
        var proposal=_snapshot?.Proposal;var receipt=proposal?.Decision;
        _proposalDetailsView.Visible=proposal!=null&&(eic||!(access.CanSaveProposal||access.CanSubmit));
        _decisionDetailsView.Visible=receipt!=null&&(!eic||!(access.CanReturnToEditor||access.CanAccept||access.CanReject||access.CanRequestRevision));
        if(proposal!=null)txtProposalReadOnly.Visible=false;
        if(receipt!=null)txtDecisionReadOnly.Visible=false;
        if(ReferenceEquals(_details19Source,_snapshot)&&_details19Language==LanguageService.CurrentLanguage)return;
        _details19Source=_snapshot;_details19Language=LanguageService.CurrentLanguage;
        var fields=new List<(string,string?)>();var sections=new List<(string,string?)>();
        if(proposal!=null)
        {
            fields.Add((en?"Proposed by":"Người đề nghị",proposal.EditorName));
            fields.Add((en?"Submitted":"Ngày đề nghị",proposal.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm")));
            fields.Add((en?"Recommendation":"Kiến nghị",TranslateRecommendation(proposal.Draft.Recommendation)));
            sections.Add((en?"Editorial summary":"Tổng hợp nhận xét",proposal.Draft.Summary));
            sections.Add((en?"Different recommendations":"Ý kiến khác nhau",proposal.Draft.DisagreementSummary));
        }
        _proposalDetailsView.Present(fields,sections);fields.Clear();sections.Clear();
        if(receipt!=null)
        {
            fields.Add((en?"Decided by":"Người quyết định",receipt.ActorName));
            fields.Add((en?"Decision date":"Ngày quyết định",receipt.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm")));
            fields.Add((en?"Decision":"Quyết định",TranslateDecision(receipt.Draft.Decision)));
            sections.Add((en?"Internal comments":"Ý kiến xử lý nội bộ",receipt.Draft.InternalReason));
            sections.Add((en?"Notice to author":"Thông báo gửi tác giả",receipt.Draft.AuthorNotice));
            sections.Add((en?"Disagreement resolution":"Xử lý ý kiến khác nhau",proposal?.DisagreementResolution));
            if(receipt.Draft.Decision=="RequestRevision")
            {
                fields.Add((en?"Revision scope":"Mức sửa",receipt.Draft.RevisionScope=="Major"?(en?"Major":"Chỉnh sửa lớn"):(en?"Minor":"Chỉnh sửa nhỏ")));
                fields.Add((en?"Due date":"Hạn nộp bản sửa",receipt.Draft.RevisionDue?.ToString("dd/MM/yyyy")));
                fields.Add((en?"Re-review":"Tái phản biện",receipt.Draft.RereviewRequired==true?(en?"Yes":"Có"):(en?"No":"Không")));
                if(receipt.Draft.RereviewRequired==true)sections.Add((en?"Re-review instructions":"Yêu cầu tái phản biện",receipt.Draft.RereviewInstructions));
            }
        }
        _decisionDetailsView.Present(fields,sections);
    }
}
