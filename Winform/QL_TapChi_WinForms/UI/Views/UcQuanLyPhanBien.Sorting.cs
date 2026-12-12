using System.Collections;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private readonly Dictionary<DataGridView, (string Column, bool Descending)> _reviewColumnSorts = new();

    private void ConfigureArticleSorting()
    {
        foreach (var grid in new[] { dgvArticles, dgvReviewers, dgvReviews })
        {
            foreach (DataGridViewColumn column in grid.Columns) column.SortMode = DataGridViewColumnSortMode.Programmatic;
            grid.ColumnHeaderMouseClick += (_, e) =>
            {
                if (e.ColumnIndex < 0 || !UsableReviewSource) return;
                string name = grid.Columns[e.ColumnIndex].Name;
                bool descending = _reviewColumnSorts.TryGetValue(grid, out var previous) && previous.Column == name && !previous.Descending;
                _reviewColumnSorts[grid] = (name, descending);
                ApplyArticleSort();
            };
            GridSortDefaults.SetResetAction(grid, () =>
            {
                _reviewColumnSorts.Remove(grid);
                var state = new GridReadState(grid, row => row.Tag switch
                {
                    ReviewWorkspaceArticle a => a.ArticleId,
                    ReviewWorkspaceReviewer r => r.ReviewerId,
                    PhanCongPhanBien p => p.MaPhanCong, _ => (int?)null
                });
                RefreshActiveGrid(); state.Restore();
            });
        }
    }

    private void ApplyArticleSort()
    {
        var grid = _viewMode switch { ReviewViewMode.ByArticle => dgvArticles, ReviewViewMode.ByReviewer => dgvReviewers, _ => dgvReviews };
        if (!_reviewColumnSorts.TryGetValue(grid, out var sort))
        {
            foreach (DataGridViewColumn column in grid.Columns) column.HeaderCell.SortGlyphDirection = SortOrder.None;
            return; // Preserve newest-first source order until the user chooses a column.
        }
        var state = new GridReadState(grid, row => row.Tag switch
        {
            ReviewWorkspaceArticle a => a.ArticleId, ReviewWorkspaceReviewer r => r.ReviewerId,
            PhanCongPhanBien p => p.MaPhanCong, _ => (int?)null
        });
        if (grid.Rows.Count > 1) grid.Sort(new ReviewRows(sort.Column, sort.Descending));
        foreach (DataGridViewColumn column in grid.Columns)
            column.HeaderCell.SortGlyphDirection = column.Name == sort.Column
                ? sort.Descending ? SortOrder.Descending : SortOrder.Ascending : SortOrder.None;
        state.Restore(); grid.Invalidate();
    }

    private sealed class ReviewRows(string column, bool descending) : IComparer
    {
        public int Compare(object? x, object? y)
        {
            var left = (DataGridViewRow)x!; var right = (DataGridViewRow)y!;
            int result = 0, tie = 0;
            if (left.Tag is ReviewWorkspaceArticle a && right.Tag is ReviewWorkspaceArticle b)
            {
                result = column switch
                {
                    "BaiBao" => a.ArticleId.CompareTo(b.ArticleId),
                    "Vong" => Nullable.Compare(a.HighestObservedRound, b.HighestObservedRound),
                    "TienDo" => a.CompletedStates.CompareTo(b.CompletedStates),
                    "HanTheoDoi" => Nullable.Compare(NearestDue(a), NearestDue(b)),
                    "CanXuLy" => string.Compare(Convert.ToString(left.Cells[column].Value),
                        Convert.ToString(right.Cells[column].Value), StringComparison.CurrentCulture),
                    _ => 0
                };
                tie = a.ArticleId.CompareTo(b.ArticleId);
            }
            else if (left.Tag is ReviewWorkspaceReviewer r && right.Tag is ReviewWorkspaceReviewer s)
            {
                result = column switch
                {
                    "NguoiPhanBien" => string.Compare(r.Name, s.Name, StringComparison.CurrentCultureIgnoreCase),
                    "DangNhan" => r.ReviewingArticles.CompareTo(s.ReviewingArticles),
                    "ChoDuPhong" => (r.WaitingResponses + r.ReserveAssignments).CompareTo(s.WaitingResponses + s.ReserveAssignments),
                    "QuaHan" => r.OverdueAssignments.CompareTo(s.OverdueAssignments), _ => 0
                };
                tie = r.ReviewerId.CompareTo(s.ReviewerId);
            }
            else if (left.Tag is PhanCongPhanBien p && right.Tag is PhanCongPhanBien q)
            {
                result = column switch
                {
                    "BaiBao" => p.MaBaiBao.CompareTo(q.MaBaiBao), "Vong" => p.SoVong.CompareTo(q.SoVong),
                    "TrangThai" => string.Compare(left.Cells[column].Value?.ToString(), right.Cells[column].Value?.ToString(), StringComparison.CurrentCultureIgnoreCase),
                    "HanPhanHoi" => Nullable.Compare(p.HanPhanHoi, q.HanPhanHoi), "HanNop" => Nullable.Compare(p.HanHoanThanh, q.HanHoanThanh),
                    "Diem" => Nullable.Compare(p.DiemTongKet, q.DiemTongKet),
                    "KienNghi" => string.Compare(p.KienNghi, q.KienNghi, StringComparison.CurrentCultureIgnoreCase), _ => 0
                };
                tie = p.MaPhanCong.CompareTo(q.MaPhanCong);
            }
            if (result == 0) result = tie;
            return descending ? -result : result;
        }
        private static DateTime? NearestDue(ReviewWorkspaceArticle article) => article.Assignments
            .Where(a => a.Round == article.HighestObservedRound && a.RelevantDue.HasValue).Select(a => a.RelevantDue).Min();
    }
}
