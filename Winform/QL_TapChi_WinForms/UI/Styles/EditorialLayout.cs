using System.Drawing;

namespace QL_TapChi_WinForms.UI.Styles
{
    internal static class EditorialLayout
    {
        internal static void SelectContextMenuRow(DataGridView grid)
        {
            grid.CellMouseDown += (_, e) =>
            {
                if (e.Button != MouseButtons.Right) return;
                if (e.RowIndex < 0 || grid.Rows[e.RowIndex].IsNewRow)
                {
                    grid.BeginInvoke(new Action(() =>
                    {
                        if (grid.IsDisposed) return;
                        try { grid.ClearSelection(); grid.CurrentCell = null; } catch { }
                    }));
                    return;
                }
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                var column = e.ColumnIndex >= 0 ? grid.Columns[e.ColumnIndex]
                    : grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible);
                if (column == null) return;
                int r = e.RowIndex;
                int c = column.Index;
                grid.BeginInvoke(new Action(() =>
                {
                    if (grid.IsDisposed || r >= grid.Rows.Count || c >= grid.Columns.Count) return;
                    try
                    {
                        grid.CurrentCell = grid.Rows[r].Cells[c];
                        grid.Rows[r].Selected = true;
                    }
                    catch { }
                }));
            };
            if (grid.ContextMenuStrip != null)
                grid.ContextMenuStrip.Opening += (_, e) =>
                    e.Cancel = (grid.CurrentRow == null || grid.CurrentRow.IsNewRow) && grid.SelectedRows.Count == 0;
        }

        internal static FlowLayoutPanel FilterGroup(Label label, Control field)
        {
            var group = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false, Margin = new Padding(0, 0, 12, 4), Padding = Padding.Empty,
                FlowDirection = FlowDirection.TopDown
            };
            label.Dock = field.Dock = DockStyle.None;
            label.Font = UITheme.FontBody;
            label.ForeColor = UITheme.TextSecondary;
            label.AutoSize = true;
            label.Margin = new Padding(0, 0, 0, 4);
            field.Margin = Padding.Empty;
            label.UseMnemonic = false;
            group.Controls.AddRange(new[] { (Control)label, field });
            return group;
        }

        internal static void ConfigureToolbar(Panel toolbar, params Control[] rows)
        {
            bool arranging = false;
            void Arrange()
            {
                if (arranging || toolbar.IsDisposed || toolbar.ClientSize.Width < 80) return;
                arranging = true;
                toolbar.SuspendLayout();
                try
                {
                    int Px(int n) => (int)Math.Round(n * toolbar.DeviceDpi / 96.0);
                    toolbar.Padding = new Padding(Px(16), Px(10), Px(16), Px(10));
                    int width = Math.Max(1, toolbar.ClientSize.Width - toolbar.Padding.Horizontal);
                    void AlignFlow(FlowLayoutPanel flow)
                    {
                        foreach (Control child in flow.Controls)
                        {
                            if (child is FlowLayoutPanel nested) AlignFlow(nested);
                            if (child is Button button)
                            {
                                button.AutoSize = false;
                                button.Padding = new Padding(Px(12), 0, Px(12), 0);
                                var preferred = button.GetPreferredSize(Size.Empty);
                                button.Size = new Size(Math.Max(button.MinimumSize.Width, preferred.Width),
                                    Math.Max(button.MinimumSize.Height, Math.Max(Px(40), preferred.Height)));
                                button.Margin = new Padding(0, button.Margin.Top, Px(10), button.Margin.Bottom);
                            }
                        }
                        var children = flow.Controls.Cast<Control>().Where(c => c.Visible).ToArray();
                        int line = children.Select(c => c.AutoSize ? c.GetPreferredSize(Size.Empty).Height : c.Height).DefaultIfEmpty(0).Max();
                        foreach (Control child in children)
                        {
                            int height = child.AutoSize ? child.GetPreferredSize(Size.Empty).Height : child.Height;
                            child.Margin = new Padding(child.Margin.Left, Math.Max(0, (line - height) / 2), child.Margin.Right, Px(6));
                        }
                    }
                    int y = toolbar.Padding.Top;
                    foreach (var row in rows)
                    {
                        if (!row.Visible) continue;
                        int height;
                        if (row is FlowLayoutPanel flow)
                        {
                            AlignFlow(flow);
                            int used = 0, rowHeight = 0, total = 0;
                            foreach (Control child in flow.Controls)
                            {
                                if (!child.Visible) continue;
                                var size = child.AutoSize ? child.GetPreferredSize(Size.Empty) : child.Size;
                                int outerWidth = size.Width + child.Margin.Horizontal;
                                if (used > 0 && used + outerWidth > width - flow.Padding.Horizontal)
                                {
                                    total += rowHeight; used = 0; rowHeight = 0;
                                }
                                used += outerWidth;
                                rowHeight = Math.Max(rowHeight, size.Height + child.Margin.Vertical);
                            }
                            height = flow.Padding.Vertical + total + rowHeight;
                        }
                        else
                        {
                            height = TextRenderer.MeasureText(row.Text, row.Font, new Size(Math.Max(1, width - row.Padding.Horizontal), int.MaxValue),
                                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height + row.Padding.Vertical + Px(4);
                        }
                        row.SetBounds(toolbar.Padding.Left, y, width, height);
                        row.PerformLayout();
                        if (row is FlowLayoutPanel laidOut)
                        {
                            height = laidOut.Controls.Cast<Control>().Where(c => c.Visible)
                                .Select(c => c.Bottom + c.Margin.Bottom).DefaultIfEmpty(laidOut.Padding.Top).Max() + laidOut.Padding.Bottom;
                            row.Height = height;
                        }
                        y += height + Px(4);
                    }
                    toolbar.Height = y - Px(4) + toolbar.Padding.Bottom;
                }
                finally { toolbar.ResumeLayout(true); arranging = false; }
            }
            void Observe(Control control)
            {
                control.TextChanged += (_, _) => Arrange();
                control.FontChanged += (_, _) => Arrange();
                control.VisibleChanged += (_, _) => Arrange();
                control.SizeChanged += (_, _) => Arrange();
                control.ControlAdded += (_, e) => { if (e.Control != null) Observe(e.Control); Arrange(); };
                foreach (Control child in control.Controls) Observe(child);
            }
            toolbar.AutoSize = false;
            toolbar.Controls.Clear();
            foreach (var row in rows)
            {
                row.Dock = DockStyle.None;
                row.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                row.AutoSize = false;
                if (row is FlowLayoutPanel flow)
                {
                    flow.AutoScroll = false;
                    flow.WrapContents = true;
                    flow.FlowDirection = FlowDirection.LeftToRight;
                }
                toolbar.Controls.Add(row);
                Observe(row);
            }
            toolbar.ClientSizeChanged += (_, _) => Arrange();
            toolbar.HandleCreated += (_, _) => Arrange();
            toolbar.DpiChangedAfterParent += (_, _) => Arrange();
            Arrange();
        }

        // Native Fill keeps the main text column readable and enables horizontal scrolling
        // when the minimum widths no longer fit. Do not also enable UITheme content sizing.
        internal static void ConfigureGrid(DataGridView? grid, string titleColumn, int titleWidth,
            params (string Name, int Width)[] columns)
        {
            if (grid == null) return;
            void SizeColumns()
            {
                if (grid.IsDisposed) return;
                int Px(int n) => (int)Math.Round(n * grid.DeviceDpi / 96.0);
                grid.ColumnHeadersHeight = Px(42);
                foreach (var (name, width) in columns)
                {
                    if (grid.Columns[name] is not { } column) continue;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    int header = TextRenderer.MeasureText(column.HeaderText, grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font).Width + Px(22);
                    column.MinimumWidth = Math.Max(Px(width), header);
                    column.Width = column.MinimumWidth;
                }
                if (grid.Columns[titleColumn] is { } title)
                {
                    title.MinimumWidth = Px(titleWidth);
                    title.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    title.FillWeight = 100;
                    title.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
                grid.RowTemplate.MinimumHeight = Px(52);
                grid.ResumeLayout(true);
            }
            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ShowCellToolTips = true;
            grid.HandleCreated += (_, _) => SizeColumns();
            grid.DpiChangedAfterParent += (_, _) => SizeColumns();
            Action onLang = () =>
            {
                if (grid.IsDisposed) return;
                if (grid.IsHandleCreated) grid.BeginInvoke((Action)SizeColumns);
                else SizeColumns();
            };
            Services.LanguageService.OnLanguageChanged += onLang;
            grid.Disposed += (_, _) => Services.LanguageService.OnLanguageChanged -= onLang;
            SizeColumns();
        }

        internal static void ConfigureProportionalGrid(DataGridView? grid,
            params (string Name, int MinWidth, int FillWeight)[] columns)
        {
            if (grid == null) return;
            ManualGridColumnSizing.Configure(grid);
            void SizeColumns()
            {
                if (grid.IsDisposed) return;
                if (ManualGridColumnSizing.IsManual(grid)) return;
                int Px(int n) => (int)Math.Round(n * grid.DeviceDpi / 96.0);
                grid.SuspendLayout();
                grid.ColumnHeadersHeight = Px(42);
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                foreach (var (name, minWidth, fillWeight) in columns)
                {
                    if (grid.Columns[name] is not { } column) continue;
                    int header = TextRenderer.MeasureText(column.HeaderText, grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font).Width + Px(22);
                    column.MinimumWidth = Math.Max(Px(minWidth), header);
                    column.FillWeight = fillWeight;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                grid.RowTemplate.MinimumHeight = Px(48);
                grid.ResumeLayout(true);
            }
            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ShowCellToolTips = true;
            grid.HandleCreated += (_, _) => SizeColumns();
            grid.DpiChangedAfterParent += (_, _) => SizeColumns();
            Action onLang = () =>
            {
                if (grid.IsDisposed) return;
                if (grid.IsHandleCreated) grid.BeginInvoke((Action)SizeColumns);
                else SizeColumns();
            };
            Services.LanguageService.OnLanguageChanged += onLang;
            grid.Disposed += (_, _) => Services.LanguageService.OnLanguageChanged -= onLang;
            SizeColumns();
        }

        internal static void ShowEmptyState(DataGridView? grid, Func<string> message)
        {
            if (grid == null) return;
            grid.Paint += (_, e) =>
            {
                if (grid.Rows.Count != 0) return;
                string text = message();
                if (string.IsNullOrWhiteSpace(text)) return;
                int inset = (int)Math.Round(24 * grid.DeviceDpi / 96.0);
                int availableWidth = Math.Max(1, grid.ClientSize.Width - inset * 2);
                int availableHeight = Math.Max(1, grid.ClientSize.Height - grid.ColumnHeadersHeight - inset * 2);
                var bounds = new Rectangle(inset, grid.ColumnHeadersHeight + inset, availableWidth, availableHeight);

                bool isError = text.IndexOf("lỗi", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               text.IndexOf("error", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               text.IndexOf("không tải", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               text.IndexOf("unable to load", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               text.IndexOf("chưa tải", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               text.IndexOf("failed", StringComparison.OrdinalIgnoreCase) >= 0;

                bool isLoading = text.IndexOf("đang tải", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 text.IndexOf("loading", StringComparison.OrdinalIgnoreCase) >= 0;

                Color textColor = isError ? UITheme.Danger : (isLoading ? UITheme.Info : UITheme.TextSecondary);
                Font textFont = isError ? UITheme.FontBodyBold : grid.Font;

                Size measured = TextRenderer.MeasureText(text, textFont, new Size(availableWidth, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

                var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;
                if (measured.Height < availableHeight)
                {
                    flags |= TextFormatFlags.VerticalCenter;
                }

                TextRenderer.DrawText(e.Graphics, text, textFont, bounds, textColor, flags);
            };
            grid.RowsAdded += (_, _) => grid.Invalidate();
            grid.RowsRemoved += (_, _) => grid.Invalidate();
            Action onLang = () =>
            {
                if (grid.IsDisposed) return;
                grid.Invalidate();
            };
            Services.LanguageService.OnLanguageChanged += onLang;
            grid.Disposed += (_, _) => Services.LanguageService.OnLanguageChanged -= onLang;
        }

        internal static void FitToScreen(Form form)
        {
            var area = Screen.FromControl(form.Owner ?? form).WorkingArea;
            int gap = (int)Math.Round(12 * form.DeviceDpi / 96.0);
            area.Inflate(-gap, -gap);
            form.MinimumSize = new Size(Math.Min(form.MinimumSize.Width, area.Width), Math.Min(form.MinimumSize.Height, area.Height));
            form.Size = new Size(Math.Min(form.Width, area.Width), Math.Min(form.Height, area.Height));
            form.Location = new Point(area.Left + (area.Width - form.Width) / 2, area.Top + (area.Height - form.Height) / 2);
        }

        internal static void ConfigureScrollableWorkspace(UserControl view, Control content, int minimumContentHeight)
        {
            var controls = view.Controls.Cast<Control>().ToArray();
            var viewport = new Panel { Name = "pnlWorkspaceViewport", Dock = DockStyle.Fill, AutoScroll = true, BackColor = view.BackColor };
            var surface = new Panel { Name = "pnlWorkspaceSurface", BackColor = view.BackColor };
            view.Controls.Clear();
            surface.Controls.AddRange(controls);
            viewport.Controls.Add(surface);
            view.Controls.Add(viewport);
            bool arranging = false;
            void Arrange()
            {
                if (arranging || view.IsDisposed) return;
                arranging = true;
                try
                {
                    int fixedHeight = controls.Where(c => c.Visible && c != content && c.Dock is DockStyle.Top or DockStyle.Bottom).Sum(c => c.Height);
                    int height = Math.Max(viewport.ClientSize.Height, fixedHeight + (int)Math.Round(minimumContentHeight * view.DeviceDpi / 96.0));
                    surface.SetBounds(viewport.AutoScrollPosition.X, viewport.AutoScrollPosition.Y, Math.Max(1, viewport.ClientSize.Width), height);
                }
                finally { arranging = false; }
            }
            foreach (var control in controls.Where(c => c != content))
            {
                control.SizeChanged += (_, _) => Arrange();
                control.VisibleChanged += (_, _) => Arrange();
            }
            viewport.ClientSizeChanged += (_, _) => Arrange();
            viewport.VisibleChanged += (_, _) => Arrange();
            view.HandleCreated += (_, _) => Arrange();
            view.DpiChangedAfterParent += (_, _) => Arrange();
            Arrange();
        }

        internal static void PrepareDialog(Form form)
        {
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.Load += (_, _) => FitToScreen(form);
        }
    }
}
