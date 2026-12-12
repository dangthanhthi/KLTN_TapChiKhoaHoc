using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

internal partial class UcConcernCases : UserControl
{
    internal sealed record Row(Guid Id, string Code, string Report, string Stage, DateTime At, string Details, bool Current, bool Resolution)
    { public string DateText => At.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm"); }
    internal Func<Task>? Reload { get; set; }
    internal Func<Guid?, bool, Task>? Open { get; set; }
    private bool En => LanguageService.CurrentLanguage == "en";
    public UcConcernCases()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        UITheme.ApplyModernGridStyle(grid, enableContentSizing: false);
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        foreach (DataGridViewColumn column in grid.Columns) column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        UITheme.ApplyPrimaryButton(btnNew); UITheme.ApplySecondaryButton(btnOpen); UITheme.ApplySecondaryButton(btnReload);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True; grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.SelectionChanged += (_, _) => ShowSelection();
        btnReload.Click += async (_, _) => { if (Reload != null) await Reload(); };
        btnNew.Click += async (_, _) => { if (btnNew.Enabled && Open != null) await Open(null, false); };
        btnOpen.Click += async (_, _) => await OpenSelectedAsync();
        grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await OpenSelectedAsync(); };
        grid.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = e.SuppressKeyPress = true; await OpenSelectedAsync(); } };
    }
    private async Task OpenSelectedAsync()
    { if (grid.CurrentRow?.DataBoundItem is Row { Current: true } row && Open != null) await Open(row.Id, row.Resolution); }
    private void ShowSelection()
    {
        var row = grid.CurrentRow?.DataBoundItem as Row;
        txtDetails.Text = row?.Details ?? "";
        btnOpen.Enabled = row?.Current == true;
    }
    internal void Bind(IReadOnlyList<Row> rows, bool canCreate, string? error)
    {
        lblHeading.Text = En ? "Concerns for this article" : "Phản ánh của bài báo";
        lblNotice.Text = error ?? (rows.Count == 0 ? (En ? "No concern dossier in the available source." : "Chưa có hồ sơ phản ánh trong dữ liệu đã đọc.")
            : (En ? "Select a case to view its evidence. Earlier cases are read-only here." : "Chọn vụ việc để xem hồ sơ. Vụ cũ được xem trong phần nội dung bên dưới."));
        btnNew.Text = En ? "Record a new concern" : "Ghi nhận phản ánh mới";
        btnNew.Visible = btnNew.Enabled = canCreate;
        btnOpen.Text = En ? "Open selected dossier" : "Mở hồ sơ đang chọn";
        btnReload.Text = En ? "Reload" : "Tải lại";
        grid.Columns["Case"].HeaderText = En ? "Case" : "Vụ việc";
        grid.Columns["Report"].HeaderText = En ? "Report" : "Nội dung";
        grid.Columns["Stage"].HeaderText = En ? "Status" : "Tình trạng";
        grid.Columns["Updated"].HeaderText = En ? "Updated" : "Cập nhật";
        grid.DataSource = rows.OrderByDescending(r => r.At).ToList();
        ShowSelection();
    }
}
