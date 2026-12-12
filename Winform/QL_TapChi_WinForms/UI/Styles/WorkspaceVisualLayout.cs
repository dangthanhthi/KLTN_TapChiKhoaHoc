using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkspaceVisualLayout
{
    internal static void ConfigureMetrics(TableLayoutPanel table, params MetricCardControl[] cards)
    {
        bool arranging = false;
        void Arrange()
        {
            if (arranging || table.IsDisposed) return;
            arranging = true;
            try
            {
                int Px(int n) => (int)Math.Round(n * table.DeviceDpi / 96.0);
                int available = table.ClientSize.Width - table.Padding.Horizontal;
                int columns = available < Px(640) ? 2 : 4;
                int rows = (cards.Length + columns - 1) / columns;
                table.SuspendLayout();
                table.ColumnCount = columns; table.RowCount = rows;
                table.ColumnStyles.Clear(); table.RowStyles.Clear();
                for (int i = 0; i < columns; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
                for (int i = 0; i < rows; i++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
                for (int i = 0; i < cards.Length; i++)
                {
                    table.SetCellPosition(cards[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
                    cards[i].AccentColor = UITheme.PrimaryDark;
                    cards[i].Margin = new Padding(0, 0, i % columns == columns - 1 ? 0 : Px(10), i < cards.Length - columns ? Px(10) : 0);
                }
                table.Height = rows * Px(124) + table.Padding.Vertical;
            }
            finally { table.ResumeLayout(true); arranging = false; }
        }
        table.ClientSizeChanged += (_, _) => Arrange();
        table.DpiChangedAfterParent += (_, _) => Arrange();
        Arrange();
    }

    internal static void ConfigureDashboard(Control view)
    {
        var heading = Find<Label>(view, "lblHeaderTitle");
        if (heading != null) heading.Font = UITheme.FontTitle;
        var eyebrow = Find<Label>(view, "lblEyebrow");
        if (eyebrow != null) eyebrow.Visible = false;
        foreach (string name in new[] { "lblUserGreeting", "lblAdminGreeting" })
        {
            var greeting = Find<Label>(view, name);
            if (greeting != null) { greeting.Font = UITheme.FontBody; greeting.ForeColor = UITheme.TextSecondary; }
        }
        for (int i = 1; i <= 3; i++)
        {
            var table = Find<TableLayoutPanel>(view, $"tblTask{i}");
            var label = Find<Label>(view, $"lblUrgent{i}Desc");
            var button = Find<ModernButton>(view, $"btnAct{i}");
            if (table == null || label == null || button == null) continue;
            table.SuspendLayout();
            table.ColumnCount = 1; table.RowCount = 2;
            table.ColumnStyles.Clear(); table.RowStyles.Clear();
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.SetCellPosition(label, new TableLayoutPanelCellPosition(0, 0));
            table.SetCellPosition(button, new TableLayoutPanelCellPosition(0, 1));
            label.Font = UITheme.FontBody; label.ForeColor = UITheme.TextPrimary;
            button.Anchor = AnchorStyles.Left;
            button.Margin = new Padding(4, 4, 4, 4);
            UITheme.ApplySecondaryButton(button);
            var card = table.Parent!;
            card.BackColor = UITheme.CardBackground;
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            table.ResumeLayout(true);
        }
        var urgent = Find<Panel>(view, "pnlUrgentQueue");
        if (urgent != null)
        {
            void ArrangeUrgent()
            {
                int Px(int n) => (int)Math.Round(n * urgent.DeviceDpi / 96.0);
                urgent.Height = Px(160);
                var title = Find<Label>(urgent, "lblUrgentTitle");
                if (title != null) title.Height = TextRenderer.MeasureText(title.Text, title.Font).Height + Px(12);
            }
            urgent.DpiChangedAfterParent += (_, _) => ArrangeUrgent();
            ArrangeUrgent();
        }
        var workflow = Find<FlowLayoutPanel>(view, "flpWorkflow");
        var wrapper = Find<Panel>(view, "pnlWorkflow");
        if (workflow == null || wrapper == null) return;
        workflow.WrapContents = true;
        foreach (Control control in workflow.Controls)
        {
            if (control.Name.StartsWith("lblArrow")) { control.Visible = false; continue; }
            if (control is Button button)
            {
                button.AutoSize = true; button.Font = UITheme.FontBodyBold;
                button.Padding = new Padding(12, 8, 12, 8);
                button.Margin = new Padding(0, 0, 10, 8);
                button.BackColor = UITheme.Sky100; button.ForeColor = UITheme.PrimaryDark;
            }
        }
        bool arrangingFlow = false;
        void ArrangeFlow()
        {
            if (arrangingFlow || workflow.IsDisposed || workflow.Width < 80) return;
            arrangingFlow = true;
            try
            {
                int used = 0, line = 0, height = 0;
                foreach (Control child in workflow.Controls)
                {
                    if (!child.Visible) continue;
                    var size = child.AutoSize ? child.GetPreferredSize(Size.Empty) : child.Size;
                    int width = size.Width + child.Margin.Horizontal;
                    if (used > 0 && used + width > workflow.ClientSize.Width - workflow.Padding.Horizontal) { height += line; line = 0; used = 0; }
                    used += width; line = Math.Max(line, size.Height + child.Margin.Vertical);
                }
                wrapper.Height = height + line + workflow.Padding.Vertical + wrapper.Padding.Vertical + (workflow.Parent?.Padding.Vertical ?? 0);
            }
            finally { arrangingFlow = false; }
        }
        foreach (Control control in workflow.Controls)
        {
            control.TextChanged += (_, _) => ArrangeFlow();
            control.SizeChanged += (_, _) => ArrangeFlow();
        }
        workflow.ClientSizeChanged += (_, _) => ArrangeFlow();
        workflow.VisibleChanged += (_, _) => ArrangeFlow();
        ArrangeFlow();
    }

    private static T? Find<T>(Control root, string name) where T : Control => root.Controls.Find(name, true).OfType<T>().FirstOrDefault();
}
