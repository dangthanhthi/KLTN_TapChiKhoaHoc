namespace QL_TapChi_WinForms.UI.Components;

partial class WorkflowNoticeCard
{
    private void InitializeComponent()
    {
        title = new Label();
        message = new Label();
        hide = new ActionButton();
        SuspendLayout();
        BackColor = Color.White;
        Padding = new Padding(16, 12, 16, 12);
        Size = new Size(440, 140);
        Font = new Font("Segoe UI", 11F);
        title.Name = "lblNoticeTitle";
        title.Text = "Đã thực hiện";
        title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        title.AutoSize = false;
        title.UseMnemonic = false;
        title.ForeColor = Color.FromArgb(30, 41, 59);
        message.Name = "lblNoticeMessage";
        message.AutoSize = false;
        message.UseMnemonic = false;
        message.ForeColor = Color.FromArgb(30, 41, 59);
        hide.Name = "btnHideNotice";
        hide.Text = "Ẩn";
        hide.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        hide.Size = new Size(64, 36);
        Controls.Add(message);
        Controls.Add(title);
        Controls.Add(hide);
        Name = "WorkflowNoticeCard";
        ResumeLayout(false);
    }

    private Label title;
    private Label message;
    private ActionButton hide;
}
