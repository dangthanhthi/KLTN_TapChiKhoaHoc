using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

internal sealed partial class WorkflowMessageDialog : Form
{
    public WorkflowMessageDialog() : this("Thông báo hệ thống", false) { }

    internal WorkflowMessageDialog(string message, bool error)
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        message = message.ReplaceLineEndings(Environment.NewLine);
        bool en = LanguageService.CurrentLanguage == "en";
        Text = error ? (en ? "Notice" : "Thông báo") : (en ? "Notification" : "Thông báo");
        heading.Visible = false;
        close.Text = en ? "Close" : "Đóng";
        body.Text = message;
        footer.Height = EditorialDialogLayout.Px(this, 64);
        AccountDialogLayout.Button(close);
        close.Click += (_, _) => Close();
        void ArrangeMessage()
        {
            int P(int value) => EditorialDialogLayout.Px(this, value);
            heading.MaximumSize = new Size(Math.Max(P(100), content.ClientSize.Width - content.Padding.Horizontal), 0);
            close.Location = new Point(footer.ClientSize.Width - footer.Padding.Right - close.Width,
                Math.Max(footer.Padding.Top, (footer.ClientSize.Height - close.Height) / 2));
            int textHeight = TextRenderer.MeasureText(message, body.Font,
                new Size(Math.Max(1, body.ClientSize.Width - SystemInformation.VerticalScrollBarWidth), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height;
            body.ScrollBars = textHeight > body.ClientSize.Height ? ScrollBars.Vertical : ScrollBars.None;
        }
        int width = EditorialDialogLayout.Px(this, 540);
        int height = TextRenderer.MeasureText(message, body.Font,
            new Size(width - EditorialDialogLayout.Px(this, 44), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height;
        ClientSize = new Size(width, Math.Clamp(height + EditorialDialogLayout.Px(this, 16), EditorialDialogLayout.Px(this, 60), EditorialDialogLayout.Px(this, 320))
            + footer.Height + content.Padding.Vertical);
        content.SizeChanged += (_, _) => ArrangeMessage();
        footer.SizeChanged += (_, _) => ArrangeMessage();
        Shown += (_, _) => { WorkflowWindowLayout.Fit(this, Screen.FromControl(Owner ?? this).WorkingArea, false); ArrangeMessage(); close.Focus(); };
        ArrangeMessage();
    }
}
