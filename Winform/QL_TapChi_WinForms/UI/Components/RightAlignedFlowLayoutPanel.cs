namespace QL_TapChi_WinForms.UI.Components;

public class RightAlignedFlowLayoutPanel : FlowLayoutPanel
{
    private bool _arranging;
    protected override void OnLayout(LayoutEventArgs levent)
    {
        if (_arranging) return;
        _arranging = true;
        try
        {
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            {
                base.OnLayout(levent);
                AlignRows(this);
                return;
            }
            if (WrapContents && FlowDirection == FlowDirection.LeftToRight)
            {
                int gap = (int)Math.Round(8 * DeviceDpi / 96f);
                foreach (var button in Controls.OfType<Button>())
                {
                    var nextMargin = new Padding(button.Margin.Left, button.Margin.Top,
                        Math.Max(gap, button.Margin.Right), Math.Max(gap, button.Margin.Bottom));
                    if (button.Margin != nextMargin)
                        button.Margin = nextMargin;
                }
            }
            base.OnLayout(levent);
            AlignRows(this);
            if (WrapContents && !AutoSize && Dock != DockStyle.Fill)
            {
                int height = Controls.Cast<Control>().Where(c => c.Visible)
                    .Select(c => c.Bottom + c.Margin.Bottom).DefaultIfEmpty(Padding.Top).Max() + Padding.Bottom;
                if (Height != height) Height = height;
            }
        }
        finally { _arranging = false; }
    }

    internal static void AlignRows(FlowLayoutPanel flow)
    {
        if (flow.FlowDirection != FlowDirection.LeftToRight) return;
        foreach (var row in flow.Controls.Cast<Control>().Where(c => c.Visible).GroupBy(c => c.Top - c.Margin.Top))
        {
            var buttons = row.OfType<Button>().ToArray();
            if (buttons.Length == 0) continue;
            int offset = flow.ClientSize.Width - flow.Padding.Right - buttons.Max(c => c.Right + c.Margin.Right);
            if (offset <= 0) continue;
            foreach (var button in buttons) button.Left += offset;
        }
    }
}
