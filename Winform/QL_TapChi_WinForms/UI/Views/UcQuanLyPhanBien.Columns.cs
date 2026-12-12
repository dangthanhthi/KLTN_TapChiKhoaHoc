using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private void ConfigureReadableReviewColumns()
    {
        void Apply()
        {
            if (IsDisposed || dgvArticles.IsDisposed || ManualGridColumnSizing.IsManual(dgvArticles)) return;
            int Px(int value) => (int)Math.Ceiling(value * dgvArticles.DeviceDpi / 96.0);
            int TextWidth(string value, Font font) => TextRenderer.MeasureText(value, font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
            bool en = LanguageService.CurrentLanguage == "en";
            using var actionFont = new Font(dgvArticles.Font, FontStyle.Bold);
            string[] labels = en
                ? ["Open manuscript", "Invite reviewer", "Track review", "View proposal", "Supplemental"]
                : ["Mở bài báo", "Mời phản biện", "Theo dõi phản biện", "Xem tờ trình", "Phản biện bổ sung"];
            int actionWidth = labels.Max(label => TextWidth(label, actionFont)) + Px(40);
            int roundWidth = Math.Max(Px(92), TextWidth(en ? "Round 10" : "Vòng 10", dgvArticles.Font) + Px(24));
            foreach (var spec in new[] {
                (Name: "TienDo", Minimum: 190, Sample: en ? "Evaluating: 2/2" : "Đang đánh giá: 2/2"),
                (Name: "HanTheoDoi", Minimum: 220, Sample: en ? "Response: 30/12/2026" : "Trả lời: 30/12/2026"),
                (Name: "CanXuLy", Minimum: 185, Sample: en ? "Editor-in-Chief" : "Người phản biện") })
            {
                var column = dgvArticles.Columns[spec.Name];
                int width = Math.Max(Px(spec.Minimum), TextWidth(spec.Sample, dgvArticles.Font) + Px(24));
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.MinimumWidth = width;
                column.Width = width;
            }
            foreach (var grid in new[] { dgvArticles, dgvReviews })
            {
                var round = grid.Columns["Vong"];
                round.MinimumWidth = roundWidth;
                round.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                round.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
                if (grid == dgvArticles) { round.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; round.Width = roundWidth; }
            }
            var action = dgvArticles.Columns["colAction"];
            action.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            action.MinimumWidth = actionWidth;
            action.Width = actionWidth;
            dgvArticles.ScrollBars = ScrollBars.Both;
            GridHeaderWrapping.Refresh(dgvArticles);
        }
        Apply();
        dgvArticles.DpiChangedAfterParent += (_, _) => Apply();
        dgvArticles.FontChanged += (_, _) => Apply();
        LanguageService.OnLanguageChanged += Apply;
        Disposed += (_, _) => LanguageService.OnLanguageChanged -= Apply;
    }
}
