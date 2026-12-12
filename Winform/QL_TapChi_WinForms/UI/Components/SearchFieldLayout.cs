using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

internal static class SearchFieldLayout
{
    internal static void AttachCell(TextBox input, TableLayoutPanel table)
    {
        if (input.Parent != table) return;
        var cell = table.GetPositionFromControl(input);
        var margin = input.Margin;
        Place(input, table, input.Bounds);
        var frame = (Panel)input.Parent!;
        table.SetCellPosition(frame, cell);
        frame.Dock = DockStyle.Fill;
        frame.Margin = margin;
        frame.SizeChanged += (_, _) => Place(input, table, frame.Bounds);
    }
    // Keep the native single-line editor (including keyboard behavior) inside a full-height border.
    internal static void Place(TextBox input, Control parent, Rectangle bounds)
    {
        string name = input.Name + "SearchFrame";
        var frame = parent.Controls[name] as Panel;
        if (frame == null)
        {
            frame = new Panel { Name = name, BackColor = parent.BackColor, TabIndex = input.TabIndex };
            frame.Paint += (_, e) =>
            {
                e.Graphics.Clear(frame.Parent?.BackColor ?? Color.White);
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var path=UITheme.CreateRoundedRectangle(new Rectangle(0,0,Math.Max(1,frame.Width-1),Math.Max(1,frame.Height-1)),Math.Max(4,(int)Math.Round(6*input.DeviceDpi/96f)));
                using var fill=new SolidBrush(input.Enabled?Color.White:Color.FromArgb(248,250,252));
                using var pen=new Pen(input.Focused?ButtonPalette.Primary:UITheme.BorderColor);
                e.Graphics.FillPath(fill,path);e.Graphics.DrawPath(pen,path);
            };
            parent.Controls.Add(frame);
            frame.Controls.Add(input);
            input.BorderStyle = BorderStyle.None;
            input.Dock = DockStyle.None;
            input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            frame.Click += (_, _) => input.Focus();
            input.BackColor=Color.White;
            SearchPlaceholderWindow.Attach(input);
            input.GotFocus+=(_,_)=>frame.Invalidate();input.LostFocus+=(_,_)=>frame.Invalidate();
        }
        // A caller may re-parent the editor to the row after the frame exists; the frame would then
        // paint over it and hide the typed text.
        if (input.Parent != frame)
        {
            frame.Controls.Add(input);
            input.BorderStyle = BorderStyle.None;
            input.Dock = DockStyle.None;
            input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }
        frame.Bounds = bounds;
        int pad = Math.Max(8, (int)Math.Round(12 * input.DeviceDpi / 96f));
        input.SetBounds(pad, Math.Max(2, (bounds.Height - input.PreferredHeight) / 2), Math.Max(1, bounds.Width - 2 * pad), input.PreferredHeight);
    }
}
