using System.Runtime.InteropServices;

namespace QL_TapChi_WinForms.UI.Components;

internal static class MouseWheelScrollRouter
{
    private const int VerticalBar = 1;
    private const uint ScrollRangePagePosition = 0x07;

    internal static bool Route(ref Message message)
    {
        Control? recipient = Control.FromHandle(message.HWnd) ?? Control.FromChildHandle(message.HWnd);
        if (recipient == null || recipient.IsDisposed) return false;
        ComboBox? recipientCombo = ComboAncestor(recipient);
        if (recipientCombo?.DroppedDown == true) return false;
        bool blockSelection = recipientCombo != null;
        if (((long)message.WParam & 0x0C) != 0) return blockSelection;

        int delta = unchecked((short)((long)message.WParam >> 16));
        if (delta == 0 || SystemInformation.MouseWheelScrollLines == 0) return blockSelection;
        var point = new Point(unchecked((short)(long)message.LParam), unchecked((short)((long)message.LParam >> 16)));
        Form? form = recipient.FindForm();
        if (form == null || !form.Enabled || !form.Visible || !form.RectangleToScreen(form.ClientRectangle).Contains(point)) return blockSelection;
        Control hovered = form;
        while (hovered.GetChildAtPoint(hovered.PointToClient(point), GetChildAtPointSkip.Invisible | GetChildAtPointSkip.Transparent) is Control child)
            hovered = child;
        if (ComboAncestor(hovered)?.DroppedDown == true) return false;

        bool inScrollRegion = false;
        for (Control? current = hovered; current != null; current = current.Parent)
        {
            if (current is WebBrowser) return false;
            if (CanScrollContent(current, delta))
            {
                if (current == recipient || current.Contains(recipient)) return false;
                SendMessage(current.Handle, message.Msg, message.WParam, message.LParam);
                return true;
            }
            if (current is ScrollableControl scroll)
            {
                inScrollRegion |= scroll.AutoScroll && scroll.VerticalScroll.Visible;
                if (Scroll(scroll, delta)) return true;
            }
        }
        return inScrollRegion || blockSelection || ComboAncestor(hovered) != null;
    }

    internal static void ScrollParents(Control control, int delta)
    {
        if (delta == 0 || SystemInformation.MouseWheelScrollLines == 0) return;
        for (Control? current = control.Parent; current != null; current = current.Parent)
            if (current is ScrollableControl scroll && Scroll(scroll, delta)) return;
    }

    private static bool Scroll(ScrollableControl scroll, int delta)
    {
        if (!scroll.AutoScroll || !scroll.VerticalScroll.Visible || !scroll.Enabled) return false;
        int before = -scroll.AutoScrollPosition.Y;
        int lines = SystemInformation.MouseWheelScrollLines;
        int distance = lines < 0 ? scroll.ClientSize.Height : lines * scroll.Font.Height;
        long offset = before - (long)Math.Ceiling((double)Math.Abs(delta) * distance / SystemInformation.MouseWheelScrollDelta) * Math.Sign(delta);
        int maximum = Math.Max(scroll.VerticalScroll.Minimum, scroll.VerticalScroll.Maximum - scroll.VerticalScroll.LargeChange + 1);
        int position = (int)Math.Clamp(offset, scroll.VerticalScroll.Minimum, maximum);
        if (position == before) return false;
        scroll.AutoScrollPosition = new Point(-scroll.AutoScrollPosition.X, position);
        return -scroll.AutoScrollPosition.Y != before;
    }

    private static ComboBox? ComboAncestor(Control control)
    {
        for (Control? current = control; current != null; current = current.Parent)
            if (current is ComboBox combo) return combo;
        return null;
    }

    private static bool CanScrollContent(Control control, int delta)
    {
        if (!control.Enabled || !control.IsHandleCreated) return false;
        if (control is DataGridView grid)
        {
            VScrollBar? bar = grid.Controls.OfType<VScrollBar>().FirstOrDefault(b => b.Visible);
            return bar != null && (delta > 0 ? bar.Value > bar.Minimum : bar.Value < bar.Maximum - bar.LargeChange + 1);
        }
        if (control is not (TextBoxBase or ListBox or ListView or TreeView)) return false;
        var info = new ScrollInfo { Size = (uint)Marshal.SizeOf<ScrollInfo>(), Mask = ScrollRangePagePosition };
        if (!GetScrollInfo(control.Handle, VerticalBar, ref info)) return false;
        long maximum = Math.Max(info.Minimum, info.Maximum - Math.Max(0L, (long)info.Page - 1));
        return delta > 0 ? info.Position > info.Minimum : info.Position < maximum;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ScrollInfo
    {
        public uint Size, Mask;
        public int Minimum, Maximum;
        public uint Page;
        public int Position, TrackPosition;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetScrollInfo(nint window, int bar, ref ScrollInfo info);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern nint SendMessage(nint window, int message, nint wParam, nint lParam);
}
