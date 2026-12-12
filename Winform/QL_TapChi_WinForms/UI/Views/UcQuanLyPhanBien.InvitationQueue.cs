using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _awaitingInvitationsOnly;
    private void ConfigureInvitationQueue()
    {
        foreach (var choice in QuickReviewChoices())
        {
            int key = choice.Key;
            UITheme.ApplySecondaryButton(choice.Button);
            choice.Button.Click += (_, _) => SelectQuickReviewFilter(key);
        }
        LanguageService.OnLanguageChanged+=UpdateInvitationQueueActions;
        Disposed+=(_,_)=>LanguageService.OnLanguageChanged-=UpdateInvitationQueueActions;
        UpdateInvitationQueueActions();
        UpdateReviewFilterCounts();
    }
    private void UpdateInvitationQueueActions()
    {
        if(IsDisposed)return;bool en=LanguageService.CurrentLanguage=="en";
        _awaitingInvitationsOnly = _viewMode == ReviewViewMode.ByArticle && _statusFilterIndex == AwaitingInvitationFilter;
        ApplyTabButtonStyle(btnModeByArticle,_viewMode==ReviewViewMode.ByArticle);
        ApplyTabButtonStyle(btnModeByReviewer,_viewMode is ReviewViewMode.ByReviewer or ReviewViewMode.ReviewerDetail);
    }
}
