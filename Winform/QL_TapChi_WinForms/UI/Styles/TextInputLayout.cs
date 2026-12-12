namespace QL_TapChi_WinForms.UI.Styles;

internal static class TextInputLayout
{
    internal static Panel WrapCell(TextBox input, TableLayoutPanel table)
    {
        var position = table.GetPositionFromControl(input);
        int span = table.GetColumnSpan(input);
        var margin = input.Margin;
        var frame = new Panel { Name = input.Name + "InputFrame", Height = EditorialDialogLayout.Px(input, 40),
            Dock = DockStyle.Top, Margin = margin, BorderStyle = BorderStyle.FixedSingle, TabIndex = input.TabIndex,
            BackColor = input.ReadOnly ? Color.FromArgb(248, 250, 252) : Color.White };
        table.Controls.Remove(input); frame.Controls.Add(input);
        input.Dock = DockStyle.None; input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        input.BorderStyle = BorderStyle.None; input.BackColor = frame.BackColor;
        table.Controls.Add(frame, position.Column, position.Row); table.SetColumnSpan(frame, span);
        Attach(input, frame);
        return frame;
    }
    internal static void Attach(TextBox input, Panel frame)
    {
        void Fit()
        {
            if (frame.IsDisposed || input.IsDisposed) return;
            int pad = EditorialDialogLayout.Px(input, 12);
            input.SetBounds(pad, Math.Max(2, (frame.ClientSize.Height - input.PreferredHeight) / 2),
                Math.Max(1, frame.ClientSize.Width - 2 * pad), input.PreferredHeight);
        }
        frame.Resize += (_, _) => Fit();
        input.FontChanged += (_, _) => Fit();
        frame.DpiChangedAfterParent += (_, _) => Fit();
        frame.Click += (_, _) => input.Focus();
        Fit();
    }
    internal static void AlignFlow(FlowLayoutPanel flow)
    {
        bool arranging = false;
        void Fit()
        {
            if (arranging || flow.IsDisposed) return;
            arranging = true;
            try
            {
                int height = flow.Controls.OfType<Button>().Select(b => b.AutoSize ? b.GetPreferredSize(Size.Empty).Height : b.Height)
                    .DefaultIfEmpty(EditorialDialogLayout.Px(flow, 40)).Max();
                int top = EditorialDialogLayout.Px(flow, 4);
                foreach (Control child in flow.Controls)
                {
                    if (child is Panel panel && panel.Controls.OfType<TextBox>().Any(t => !t.Multiline) && panel.Height != height) panel.Height = height;
                    int own = child.AutoSize ? child.GetPreferredSize(Size.Empty).Height : child.Height;
                    var margin = child.Margin;
                    var next = new Padding(margin.Left, top + Math.Max(0, (height - own) / 2), margin.Right, margin.Bottom);
                    if (child.Margin != next) child.Margin = next;
                }
            }
            finally { arranging = false; }
        }
        flow.Layout += (_, _) => Fit();
        flow.DpiChangedAfterParent += (_, _) => Fit();
        flow.HandleCreated += (_, _) => Fit();
        Fit();
    }
}
