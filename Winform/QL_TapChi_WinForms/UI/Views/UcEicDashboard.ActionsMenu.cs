using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcEicDashboard
{
    private readonly JournalContextMenu _dossierActions = new();
    private readonly ToolStripMenuItem _contextOpenDossier = new();
    private readonly ToolStripMenuItem _contextSupplemental = new();
    private readonly ToolStripMenuItem _contextCopyCode = new();
    private string? _contextDossierKey;

    private void SetupDossierActions()
    {
        _dossierActions.Items.AddRange(new ToolStripItem[]{_contextOpenDossier,_contextSupplemental,new ToolStripSeparator(),_contextCopyCode});
        dgvApprovals.ContextMenuStrip=_dossierActions;
        dgvApprovals.MouseDown+=(_,e)=>
        {
            if(e.Button!=MouseButtons.Right)return;
            _contextDossierKey=null;
            int row=dgvApprovals.HitTest(e.X,e.Y).RowIndex;
            if(row<0)
            {
                BeginInvoke(new Action(()=>
                {
                    if(dgvApprovals.IsDisposed)return;
                    try{dgvApprovals.ClearSelection();dgvApprovals.CurrentCell=null;}catch{}
                    UpdateOpenAction();
                }));
                return;
            }
            dgvApprovals.ClearSelection();
            dgvApprovals.Rows[row].Selected=true;
            if(dgvApprovals.Rows[row].Tag is EicApprovalItem item)
            {
                _contextDossierKey=DossierIdentity(item);
            }
            BeginInvoke(new Action(()=>
            {
                if(dgvApprovals.IsDisposed||row>=dgvApprovals.Rows.Count)return;
                var cell=dgvApprovals.Rows[row].Cells.Cast<DataGridViewCell>().FirstOrDefault(c=>c.Visible);
                if(cell!=null&&dgvApprovals.CurrentCell!=cell)
                {
                    try{dgvApprovals.CurrentCell=cell;}catch{}
                }
                UpdateOpenAction();
            }));
        };
        _dossierActions.Opening+=(_,e)=>
        {
            _contextDossierKey=null;
            if(!TrySelectedContextDossier(out var item)){e.Cancel=true;return;}
            _contextDossierKey=DossierIdentity(item!);
            bool en=LanguageService.CurrentLanguage=="en";
            _contextOpenDossier.Text=DossierActionCaption(item!,en);
            _contextSupplemental.Text=en?"Open supplemental review dossier":"Hồ sơ phản biện bổ sung";
            _contextSupplemental.Visible=item!.RequestTypeKey is "Dispute" or "SupplementalReview";
            _contextCopyCode.Text=en?"Copy manuscript code":"Sao chép mã bài";
        };
        _contextOpenDossier.Click+=(_,_)=>{if(TrySelectedContextDossier(out var item,true))ExecuteActionForItem(item!);};
        _contextSupplemental.Click+=async(_,_)=>
        {
            if(TrySelectedContextDossier(out var item,true)&&item!.RequestTypeKey is "Dispute" or "SupplementalReview")
                await OpenSupplementalReviewDossierAsync(item!.Id);
        };
        _contextCopyCode.Click+=(_,_)=>
        {
            if(!TrySelectedContextDossier(out var item,true))return;
            try{Clipboard.SetText(item!.Code);}
            catch(System.Runtime.InteropServices.ExternalException)
            { MessageBox.Show(this,LanguageService.CurrentLanguage=="en"?"Clipboard is busy. Try again.":"Chưa sao chép được. Hãy thử lại."); }
        };
        Disposed+=(_,_)=>_dossierActions.Dispose();
    }

        private static string DossierActionCaption(EicApprovalItem item, bool en) => GetPendingActionText(item, en);

    private bool TrySelectedContextDossier(out EicApprovalItem? item,bool requirePinned=false)
    {
        item=null;
        if(!AuthService.IsLoggedIn||AuthService.CurrentWorkRole!=JournalWorkRole.EditorInChief||!CanUseLoadedDossiers)return false;
        var row=(dgvApprovals.CurrentRow is {Selected:true}?dgvApprovals.CurrentRow:null)
            ??(dgvApprovals.SelectedRows.Count>0?dgvApprovals.SelectedRows[0]:null);
        if(row is not {Selected:true,Tag:EicApprovalItem selected}||selected.Id<=0)return false;
        string key=DossierIdentity(selected);
        if(!_filteredItems.Any(x=>DossierIdentity(x)==key)||requirePinned&&_contextDossierKey!=key)return false;
        item=selected;return true;
    }
}
