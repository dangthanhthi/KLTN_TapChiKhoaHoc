using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

internal partial class WorkflowNoticeCard : UserControl
{
    private bool arranging;
    public WorkflowNoticeCard()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        hide.Click += (_, _) => Visible = false;
        SizeChanged += (_, _) => ArrangeNotice();
        DpiChangedAfterParent += (_, _) => ArrangeNotice();
    }

    internal void Present(string text, bool completed = true)
    {
        bool en = LanguageService.CurrentLanguage == "en";
        title.Text = completed ? (en ? "Notification" : "Thông báo") : (en ? "Notice" : "Thông báo");
        hide.Text = en ? "Hide" : "Ẩn";
        message.Text = text;
        ArrangeNotice();
    }

    private void ArrangeNotice()
    {
        if (arranging || IsDisposed) return;
        arranging = true;
        try
        {
            int P(int value) => EditorialDialogLayout.Px(this, value);
            int inner = Math.Max(1, ClientSize.Width - Padding.Horizontal);
            hide.SetBounds(Math.Max(Padding.Left, ClientSize.Width - Padding.Right - P(64)), Padding.Top, P(64), P(34));
            int titleWidth = Math.Max(1, inner - hide.Width - P(8));
            int titleHeight = TextRenderer.MeasureText(title.Text, title.Font, new Size(titleWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            title.SetBounds(Padding.Left, Padding.Top, titleWidth, Math.Max(P(24), titleHeight));
            int textHeight = TextRenderer.MeasureText(message.Text, message.Font, new Size(inner, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + P(4);
            message.SetBounds(Padding.Left, Math.Max(title.Bottom, hide.Bottom) + P(8), inner, textHeight);
            Height = message.Bottom + Padding.Bottom;
        }
        finally { arranging = false; }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(UITheme.BorderColor);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
