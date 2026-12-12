using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace QL_TapChi_WinForms.UI.Components;

// Keep the native editor and its keyboard/IME behavior. Paint the cue after the native
// client both on screen and in WM_PRINT, where the standard cue is otherwise omitted.
internal sealed class SearchPlaceholderWindow : NativeWindow
{
    private static readonly ConditionalWeakTable<TextBox,SearchPlaceholderWindow> Applied=new();
    private readonly TextBox _input;
    private bool _allowPasswordCue;
    private SearchPlaceholderWindow(TextBox input)
    {
        _input=input;
        input.HandleCreated+=(_,_)=>AssignHandle(input.Handle);
        // HandleDestroyed is raised during WM_DESTROY. Stay in the window chain
        // until WM_NCDESTROY so the editor also clears its native handle.
        input.TextChanged+=(_,_)=>InvalidateEditor();
        input.GotFocus+=(_,_)=>InvalidateEditor();input.LostFocus+=(_,_)=>InvalidateEditor();
        input.Disposed+=(_,_)=>ReleaseHandle();
        if(input.IsHandleCreated)AssignHandle(input.Handle);
    }
    internal static void Attach(TextBox input, bool allowPasswordCue = false)
    {
        var window = Applied.GetValue(input, control => new SearchPlaceholderWindow(control));
        window._allowPasswordCue |= allowPasswordCue;
    }
    private void InvalidateEditor()
    {
        // The native editor may repaint only the newly typed characters. Erase the
        // whole client area as well so no pixels of our previous cue remain.
        if (!_input.IsDisposed && _input.IsHandleCreated)
            InvalidateRect(_input.Handle, IntPtr.Zero, true);
    }
    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool InvalidateRect(IntPtr window, IntPtr rectangle, [MarshalAs(UnmanagedType.Bool)] bool erase);
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if(m.Msg==0x0082){if(Handle!=IntPtr.Zero)ReleaseHandle();return;}
        if(m.Msg is not(0x000F or 0x0317 or 0x0318)||_input.IsDisposed||_input.TextLength!=0||(_input.UseSystemPasswordChar&&!_allowPasswordCue)||string.IsNullOrWhiteSpace(_input.PlaceholderText))return;
        using var graphics=m.Msg==0x000F?Graphics.FromHwnd(_input.Handle):m.WParam!=IntPtr.Zero?Graphics.FromHdc(m.WParam):null;
        if(graphics==null)return;
        using var fill=new SolidBrush(_input.BackColor);graphics.FillRectangle(fill,_input.ClientRectangle);
        TextRenderer.DrawText(graphics,_input.PlaceholderText,_input.Font,_input.ClientRectangle,Color.FromArgb(100,116,139),
            TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding);
    }
}
