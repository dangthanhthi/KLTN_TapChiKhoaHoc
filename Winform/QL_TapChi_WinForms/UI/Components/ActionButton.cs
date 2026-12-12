using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

// Native Button sizing and dialog behavior, with the same palette as ModernButton.
public class ActionButton : Button
{
    internal bool? ChoiceSelected { get; set; }
    public bool UseConfiguredColors { get; set; }
    private bool _hovered, _pressed, _settingFont;
    protected override void SetVisibleCore(bool value)
    {
        if (!value && Name == "btnHistory")
        {
            Console.WriteLine($"[WHO HID btnHistory?!] StackTrace:\n{new System.Diagnostics.StackTrace(true)}");
        }
        base.SetVisibleCore(value);
    }
    public ActionButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        MakeBold();
    }
    private void MakeBold()
    {
        if (_settingFont || Font.Bold) return;
        _settingFont = true;
        try { Font = new Font(Font, Font.Style | FontStyle.Bold); }
        finally { _settingFont = false; }
    }
    protected override void OnFontChanged(EventArgs e) { MakeBold(); base.OnFontChanged(e); }
    protected override void OnMouseEnter(EventArgs e) { _hovered=true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _hovered=_pressed=false; base.OnMouseLeave(e); Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { if(e.Button==MouseButtons.Left)_pressed=true; base.OnMouseDown(e); Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed=false; base.OnMouseUp(e); Invalidate(); }
    protected override void OnKeyDown(KeyEventArgs e) { if(e.KeyCode==Keys.Space)_pressed=true; base.OnKeyDown(e); Invalidate(); }
    protected override void OnKeyUp(KeyEventArgs e) { _pressed=false; base.OnKeyUp(e); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { _pressed=_hovered=false; base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Control? parent=Parent;
        while(parent!=null&&(parent.BackColor.A!=255||parent.BackColor==Color.Transparent))parent=parent.Parent;
        using var brush=new SolidBrush(parent?.BackColor??Color.White);
        e.Graphics.Clear(parent?.BackColor??Color.White);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        OnPaintBackground(e);
        var colors=UseConfiguredColors && Enabled
            ? new ButtonPalette.Colors(BackColor,FlatAppearance.MouseOverBackColor,FlatAppearance.MouseDownBackColor,ForeColor,FlatAppearance.BorderColor)
            : ButtonPalette.Resolve(BackColor, Enabled, DialogResult==DialogResult.Cancel || ButtonPalette.IsDismiss(Text), ChoiceSelected);
        colors=ButtonPalette.Display(colors,DialogResult==DialogResult.Cancel||ButtonPalette.IsDismiss(Text),ChoiceSelected);
        Color fill=_pressed?colors.Pressed:_hovered?colors.Hover:colors.Fill;
        var rect=new Rectangle(0,0,Math.Max(1,Width-1),Math.Max(1,Height-1));
        e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int radius=Math.Max(4,(int)Math.Round(5*DeviceDpi/96f));
        using(var outline=UITheme.CreateRoundedRectangle(rect,radius))
        {
            using(var brush=new SolidBrush(fill))e.Graphics.FillPath(brush,outline);
            using(var pen=new Pen(colors.Border))e.Graphics.DrawPath(pen,outline);
        }
        var text=Rectangle.Inflate(ClientRectangle,-Math.Max(4,Padding.Horizontal/2),-2);
        if(Image!=null)
        {
            int x=Padding.Left+4,y=(Height-Image.Height)/2;
            e.Graphics.DrawImage(Image,x,y,Image.Width,Image.Height);
            text.X=x+Image.Width+4;text.Width=Math.Max(1,Width-text.X-Padding.Right-4);
        }
        var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine;
        flags|=TextAlign is ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft
            ? TextFormatFlags.Left : TextAlign is ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight
            ? TextFormatFlags.Right : TextFormatFlags.HorizontalCenter;
        if(!UseMnemonic)flags|=TextFormatFlags.NoPrefix;
        if(AutoEllipsis)flags|=TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(e.Graphics,Text,Font,text,colors.Ink,flags);
        if(Focused&&Enabled)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(rect,-4,-4),colors.Ink,fill);
    }
}
