using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class ComboBoxFieldLayout
{
    private static readonly ConditionalWeakTable<ComboBox, SizeState> Sizes = new();
    private static readonly ConditionalWeakTable<FlowLayoutPanel, FlowState> Flows = new();

    internal static void MatchHeight(ComboBox combo, int height)
    {
        if (combo.IsDisposed || combo.Disposing || combo.DropDownStyle != ComboBoxStyle.DropDownList
            || combo.DrawMode == DrawMode.OwnerDrawVariable) return;
        var state = Sizes.GetValue(combo, c => new SizeState(c));
        state.Height = height;
        state.Apply(combo);
    }

    private sealed class SizeState
    {
        internal int Height;
        private bool applying, drawsText;
        internal SizeState(ComboBox combo)
        {
            combo.HandleCreated += (_, _) => Apply(combo);
            combo.FontChanged += (_, _) => Apply(combo);
        }
        internal void Apply(ComboBox combo)
        {
            if (applying || Height <= 0 || combo.IsDisposed || combo.Disposing) return;
            applying = true;
            try
            {
                // Native DropDownList ignores Height in Normal mode. Existing custom
                // renderers keep their draw handlers; editable/variable lists are excluded.
                if (combo.DrawMode == DrawMode.Normal)
                {
                    combo.DrawMode = DrawMode.OwnerDrawFixed;
                    if (!drawsText) { combo.DrawItem += DrawText; drawsText = true; }
                }
                for (int i = 0; i < 2; i++)
                {
                    int border = Math.Max(0, combo.Height - combo.ItemHeight);
                    int item = Math.Clamp(Math.Max(combo.Font.Height, Height - border), 1, 255);
                    if (combo.ItemHeight == item) break;
                    combo.ItemHeight = item;
                }
            }
            finally { applying = false; }
        }
        private static void DrawText(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox combo) return;
            e.DrawBackground();
            if (e.Index >= 0 && e.Index < combo.Items.Count)
            {
                int gap = EditorialDialogLayout.Px(combo, 4);
                var bounds = new Rectangle(e.Bounds.Left + gap, e.Bounds.Top, Math.Max(1, e.Bounds.Width - gap * 2), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font, bounds,
                    combo.Enabled ? e.ForeColor : SystemColors.GrayText,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
            e.DrawFocusRectangle();
        }
    }

    internal static void AlignFlow(FlowLayoutPanel flow)
    {
        if (Flows.TryGetValue(flow, out _)) return;
        var state = new FlowState(); Flows.Add(flow, state);
        void Arrange()
        {
            if (state.Running || flow.IsDisposed || flow.Disposing) return;
            state.Running = true;
            try
            {
                var children = flow.Controls.Cast<Control>().Where(c => c.Visible).ToArray();
                int height = children.OfType<Button>().Select(b => b.AutoSize ? b.GetPreferredSize(Size.Empty).Height : b.Height)
                    .DefaultIfEmpty(EditorialDialogLayout.Px(flow, 40)).Max();
                foreach (var combo in flow.Controls.OfType<ComboBox>()) MatchHeight(combo, height);
                int top = EditorialDialogLayout.Px(flow, 4);
                foreach (Control child in flow.Controls)
                {
                    int ownHeight = child.AutoSize ? child.GetPreferredSize(Size.Empty).Height : child.Height;
                    var margin = child.Margin;
                    var next = new Padding(margin.Left, top + Math.Max(0, (height - ownHeight) / 2), margin.Right, margin.Bottom);
                    if (margin != next) child.Margin = next;
                }
            }
            finally { state.Running = false; }
        }
        flow.Layout += (_, _) => Arrange();
        flow.HandleCreated += (_, _) => Arrange();
        flow.DpiChangedAfterParent += (_, _) => Arrange();
        Arrange();
    }
    private sealed class FlowState { internal bool Running; }
}
