using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private bool _openingListWork;
    private async Task OpenSelectedListWorkAsync()
    {
        if (_openingListWork || !CanUseSelectedArticle() || dgvArticles.CurrentRow?.Tag is not BaiBao article) return;
        _openingListWork = true;
        try
        {
            string actionText = GetEditorActionText(article, false);

            if (await WorkflowListNavigation.OpenAsync(this, article.MaBaiBao, article.WorkflowState, LoadArticles)) return;
            if (!CanUseSelectedArticle() || dgvArticles.CurrentRow?.Tag is not BaiBao current || current.MaBaiBao != article.MaBaiBao) return;

            switch (actionText)
            {
                case "Mời phản biện":
                {
                    using var frm = new FrmChiTietBaiBao(article.MaBaiBao, initialTabIndex: 1);
                    frm.ShowDialog((IWin32Window?)FindForm() ?? this);
                    if (frm.ParentRefreshRequired) LoadArticles();
                    break;
                }
                case "Xem tờ trình":
                case "Lập tờ trình":
                {
                    if (article.TrangThai is "Đã gửi bản sửa" or "Chờ chỉnh sửa" or "Chờ quyết định" || article.HasRevisionSubmission)
                    {
                        if (await RevisionWorkspaceHost.OpenAsync(this, article.MaBaiBao, proposal: true, LoadArticles)) break;
                    }
                    if (await InitialReviewDecisionHost.OpenAsync(this, article.MaBaiBao, LoadArticles)) break;
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                case "Chế bản":
                case "Chuyển chế bản":
                {
                    await OpenProofProductionDossierAsync(article.MaBaiBao);
                    break;
                }
                case "Tái phản biện":
                {
                    if (await RereviewPackageHost.OpenAsync(this, article.MaBaiBao, changed: LoadArticles)) break;
                    if (await RereviewAssignmentHost.OpenAsync(this, article.MaBaiBao, LoadArticles)) break;
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                case "Phản biện bổ sung":
                case "PB bổ sung":
                {
                    if (await SupplementalReviewHost.OpenAsync(this, article.MaBaiBao, changed: LoadArticles)) break;
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                case "Xử lý rút bài":
                {
                    if (await WithdrawalHost.OpenAsync(this, article.MaBaiBao, LoadArticles)) break;
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                case "Xử lý phản ánh":
                {
                    if (await ConcernResolutionHost.OpenAsync(this, article.MaBaiBao, LoadArticles)) break;
                    if (await ConcernHost.OpenAsync(this, article.MaBaiBao, LoadArticles)) break;
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                case "Đính chính":
                {
                    if (await PublicationAmendmentHost.OpenAsync(this, article.MaBaiBao, LoadArticles)) break;
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                case "Xem hồ sơ":
                {
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
                default:
                {
                    BtnDetail_Click(this, EventArgs.Empty);
                    break;
                }
            }
        }
        finally { _openingListWork = false; }
    }
}
