using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcIntakeListView
{
    private void ConfigureWorkflowRows() => WorkspaceRowDensity.BindRows(dgvArticles, row =>
    {
        int Px(int value) => (int)Math.Ceiling(value * dgvArticles.DeviceDpi / 96.0);
        if (row.DataBoundItem is not IntakeListItem item) return Px(64);
        using var graphics = dgvArticles.CreateGraphics();
        int Measure(string? text, Font font, DataGridViewColumn column) => TextRenderer.MeasureText(
            graphics, string.IsNullOrEmpty(text) ? "Ag" : text, font,
            new Size(Math.Max(1, column.Width - Px(20)), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
        using var fRegular = new Font("Segoe UI", 11F, FontStyle.Regular);
        using var fBold = new Font("Segoe UI", 11F, FontStyle.Bold);
        int title = Measure(item.ArticleCode, fRegular, colTitle)
            + Measure(item.Title, fRegular, colTitle) + Px(4);
        int author = Measure(item.Author, fRegular, colAuthor)
            + Measure(item.Field, fRegular, colAuthor) + Px(4);
        bool isEn = LanguageService.CurrentLanguage == "en";
        int status = Measure(WorkflowHandlerText.Resolve(item, isEn), fRegular, colStatus);
        return Math.Max(Px(64), Math.Max(title, Math.Max(author, status)) + Px(16));
    });
}
