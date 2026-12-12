using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private sealed record ArticleFilterChoice(int Key, string Caption)
    {
        public override string ToString() => Caption;
    }

    private bool _updatingFilters;

    internal const int FilterGroupRevisionCheck = 1001;    // Kiểm tra bản sửa
    internal const int FilterGroupRevisionProposal = 1002; // Tờ trình bản sửa
    internal const int FilterGroupRereview = 1003;         // Tái phản biện
    internal const int FilterGroupRevisionStale = 1004;    // Cần đối chiếu lại

    internal const int FilterGroupProofPreparing = 1011;  // Chuẩn bị bản in thử
    internal const int FilterGroupProofAuthor = 1012;     // Chờ tác giả duyệt bản in
    internal const int FilterGroupProofApproved = 1013;   // Chờ hoàn tất xuất bản
    internal const int FilterGroupProofStale = 1014;      // Cần đối chiếu lại

    private int SelectedArticleFilterKey => (cboSpecialFilter.SelectedItem as ArticleFilterChoice)?.Key ?? 0;
    private int SelectedArticleStatusKey => (cboArticleStatus.SelectedItem as ArticleFilterChoice)?.Key ?? 0;

    private void SelectArticleFilter(int key)
    {
        int index = cboSpecialFilter.Items.Cast<ArticleFilterChoice>().ToList().FindIndex(item => item.Key == key);
        cboSpecialFilter.SelectedIndex = Math.Max(0, index);
    }

    private void PopulateArticleFilters(IReadOnlyList<BaiBao>? availableArticles = null,
        IReadOnlyList<PhanCongPhanBien>? availableAssignments = null, int preserveKey = 0)
    {
        bool en = LanguageService.CurrentLanguage == "en";
        var section = _currentSection ?? WorkspaceSection.Intake;

        if (availableArticles == null || cboArticleStatus.Items.Count == 0)
        {
            int prevStatusKey = SelectedArticleStatusKey;
            cboArticleStatus.Items.Clear();
            cboArticleStatus.Items.Add(new ArticleFilterChoice(0, en ? "All statuses" : "Tất cả trạng thái"));
            var statuses = WorkspacePolicy.GetArticleStatuses(section);
            for (int i = 0; i < statuses.Count; i++)
                cboArticleStatus.Items.Add(new ArticleFilterChoice(i + 1, LanguageService.TranslateStatus(statuses[i])));
            cboArticleStatus.SelectedIndex = Math.Clamp(prevStatusKey, 0, Math.Max(0, cboArticleStatus.Items.Count - 1));
            cboArticleStatus.AccessibleName = en ? "Article status" : "Trạng thái bài báo";
        }

        int previousKey = preserveKey != 0 ? preserveKey : SelectedArticleFilterKey;
        var newChoices = new List<ArticleFilterChoice>
        {
            new(0, en ? "All cases" : "Tất cả trường hợp")
        };

        List<ArticleWorkCase> allCases = [];
        if (availableArticles != null && availableArticles.Count > 0)
        {
            var byArticle = (availableAssignments ?? []).ToLookup(p => p.MaBaiBao);
            var today = TimeZoneHelper.VietnamToday;
            allCases = availableArticles
                .SelectMany(b => ArticleWorkCases.Evaluate(b, byArticle[b.MaBaiBao], today))
                .Distinct()
                .ToList();
        }

        if (section == WorkspaceSection.Revisions)
        {
            var groups = new (int Key, string Vi, string En, int[] Cases)[]
            {
                (FilterGroupRevisionCheck, "Kiểm tra bản sửa", "Check revisions", [(int)ArticleWorkCase.RevisionSubmitted, (int)ArticleWorkCase.RevisionMissing, (int)ArticleWorkCase.RevisionCheck, (int)ArticleWorkCase.RevisionReady]),
                (FilterGroupRevisionProposal, "Tờ trình bản sửa", "Revision proposals", [(int)ArticleWorkCase.ProposalDraft, (int)ArticleWorkCase.ProposalPending, (int)ArticleWorkCase.ProposalReturned]),
                (FilterGroupRereview, "Tái phản biện", "Re-review", [(int)ArticleWorkCase.RereviewPackage, (int)ArticleWorkCase.RosterPending, (int)ArticleWorkCase.RosterApproved, (int)ArticleWorkCase.RosterReturned, (int)ArticleWorkCase.RosterDraft]),
                (FilterGroupRevisionStale, "Cần đối chiếu lại", "Need re-checking", [(int)ArticleWorkCase.SourceChanged, (int)ArticleWorkCase.RereviewPackageStale, (int)ArticleWorkCase.RosterStale])
            };

            foreach (var g in groups)
            {
                if (availableArticles != null && !allCases.Any(c => g.Cases.Contains((int)c)))
                    continue;

                newChoices.Add(new ArticleFilterChoice(g.Key, en ? g.En : g.Vi));
            }
        }
        else if (section == WorkspaceSection.Copyediting)
        {
            var groups = new (int Key, string Vi, string En, int[] Cases)[]
            {
                (FilterGroupProofPreparing, "Chuẩn bị bản in thử", "Prepare proof", [(int)ArticleWorkCase.ProofPreparing, (int)ArticleWorkCase.ProofSaved]),
                (FilterGroupProofAuthor, "Chờ tác giả duyệt bản in", "Awaiting author proof", [(int)ArticleWorkCase.ProofAwaitingAuthor, (int)ArticleWorkCase.ProofOverdue, (int)ArticleWorkCase.ProofChanges]),
                (FilterGroupProofApproved, "Chờ hoàn tất xuất bản", "Author approved", [(int)ArticleWorkCase.ProofApproved]),
                (FilterGroupProofStale, "Cần đối chiếu lại", "Need re-checking", [(int)ArticleWorkCase.ProofStale, (int)ArticleWorkCase.ProofBlocked])
            };

            foreach (var g in groups)
            {
                if (availableArticles != null && !allCases.Any(c => g.Cases.Contains((int)c)))
                    continue;

                newChoices.Add(new ArticleFilterChoice(g.Key, en ? g.En : g.Vi));
            }
        }
        else
        {
            ArticleWorkCase[] cases = section switch
            {
                WorkspaceSection.PeerReview => [ArticleWorkCase.ReviewOverdue, ArticleWorkCase.InvitationExpired,
                    ArticleWorkCase.MissingReviewers, ArticleWorkCase.ReviewsReady, ArticleWorkCase.ConflictingReviews,
                    ArticleWorkCase.InitialProposalDraft, ArticleWorkCase.InitialProposalPending, ArticleWorkCase.InitialProposalReturned,
                    ArticleWorkCase.SupplementalPending, ArticleWorkCase.SupplementalApproved, ArticleWorkCase.SupplementalReturned,
                    ArticleWorkCase.SupplementalReviewing, ArticleWorkCase.InitialSourceChanged, ArticleWorkCase.SupplementalSourceChanged],
                WorkspaceSection.Published => [ArticleWorkCase.AmendmentDraft, ArticleWorkCase.AmendmentPending,
                    ArticleWorkCase.AmendmentReturned, ArticleWorkCase.AmendmentApproved, ArticleWorkCase.Corrected, ArticleWorkCase.Retracted],
                _ => []
            };
            foreach (var value in cases.Where(c => ThesisUiScope.IncludesCase((int)c)))
            {
                if (availableArticles != null && !allCases.Contains(value))
                    continue;
                newChoices.Add(new ArticleFilterChoice((int)value, ArticleWorkCases.Caption(value, en)));
            }
        }

        bool choicesMatch = cboSpecialFilter.Items.Count == newChoices.Count
            && cboSpecialFilter.Items.Cast<ArticleFilterChoice>()
                .Select(c => (c.Key, c.Caption))
                .SequenceEqual(newChoices.Select(c => (c.Key, c.Caption)));

        if (!choicesMatch)
        {
            cboSpecialFilter.Items.Clear();
            cboSpecialFilter.AccessibleName = en ? "Cases needing attention" : "Trường hợp cần xử lý";
            foreach (var item in newChoices)
            {
                cboSpecialFilter.Items.Add(item);
            }
            lblSpecialFilter.Visible = cboSpecialFilter.Visible = cboSpecialFilter.Items.Count > 1;
            FitArticleFilterDropDowns();
            SelectArticleFilter(previousKey);
        }
        else
        {
            lblSpecialFilter.Visible = cboSpecialFilter.Visible = cboSpecialFilter.Items.Count > 1;
            FitArticleFilterDropDowns();
        }
    }

    private void FitArticleFilterDropDowns()
    {
        foreach (var combo in new[] { cboCategory, cboArticleStatus, cboSpecialFilter })
            combo.DropDownWidth = Math.Max(combo.Width, combo.Items.Cast<object>().Select(item =>
                TextRenderer.MeasureText(combo.GetItemText(item), combo.Font).Width + Px(32)).DefaultIfEmpty(0).Max());
    }
}
