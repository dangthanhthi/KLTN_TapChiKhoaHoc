using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;
namespace QL_TapChi_WinForms.UI.Views;
public partial class UcQuanLyBaiBao
{
 private bool _withdrawalOpen;private ModernButton? _withdrawalButton;
 private void SetupWithdrawalAction(){_withdrawalButton = btnWithdrawal;UITheme.ApplySecondaryButton(_withdrawalButton);if (!flpActions.Controls.Contains(btnWithdrawal)) flpActions.Controls.Add(btnWithdrawal);_withdrawalButton.Click+=async(_,_)=>{if(dgvArticles.CurrentRow?.Tag is BaiBao a)await OpenWithdrawalDossierAsync(a.MaBaiBao);};dgvArticles.CurrentCellChanged+=(_,_)=>UpdateWithdrawalAction();UpdateWithdrawalAction();}
 private void UpdateWithdrawalAction(){if(_withdrawalButton==null)return;_withdrawalButton.Text=LanguageService.CurrentLanguage=="en"?"Open withdrawal request":"Xử lý yêu cầu rút bài";_withdrawalButton.Visible=false;_withdrawalButton.Enabled=_withdrawalButton.Visible&&!_withdrawalOpen&&dgvArticles.CurrentRow?.Tag is BaiBao{MaBaiBao:>0};}
 public async Task<bool> OpenWithdrawalDossierAsync(int id){if(_withdrawalOpen||IsDisposed||_currentSection is {} section&&!WorkspaceService.CanOpen(section))return false;_withdrawalOpen=true;UpdateWithdrawalAction();bool changed=false;try{return await WithdrawalHost.OpenAsync(this,id,()=>changed=true);}finally{await RereviewPackageHost.OnUiAsync(this,()=>{_withdrawalOpen=false;if(!IsDisposed){if(changed)LoadArticles();UpdateWithdrawalAction();}});}}
}
