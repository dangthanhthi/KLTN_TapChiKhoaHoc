#nullable enable
namespace QL_TapChi_WinForms.UI.Components;

partial class ArticleProgressControl
{
    private System.ComponentModel.IContainer? components;
    private Button toggle = null!;
    private WorkflowStepperControl stages = null!;
    private Label note = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        toggle = new Button();
        stages = new WorkflowStepperControl();
        note = new Label();
        SuspendLayout();
        toggle.Name = "btnArticleProgress";
        toggle.Dock = DockStyle.Top;
        toggle.FlatStyle = FlatStyle.Flat;
        toggle.FlatAppearance.BorderSize = 0;
        toggle.BackColor = Color.White;
        toggle.ForeColor = UI.Styles.UITheme.Primary;
        toggle.Font = new Font("Segoe UI", 11F);
        toggle.TextAlign = ContentAlignment.MiddleLeft;
        toggle.Padding = new Padding(16, 0, 16, 0);
        toggle.AutoEllipsis = true;
        toggle.UseMnemonic = false;
        toggle.Cursor = Cursors.Hand;
        stages.Name = "articleProgressStages";
        stages.Dock = DockStyle.Top;
        stages.MinimumSize = Size.Empty;
        stages.BackColor = Color.White;
        stages.CurrentStatus = "";
        stages.Visible = false;
        note.Name = "lblArticleProgressNote";
        note.Dock = DockStyle.Top;
        note.Font = new Font("Segoe UI", 10F);
        note.ForeColor = UI.Styles.UITheme.TextSecondary;
        note.Padding = new Padding(16, 0, 16, 0);
        note.UseMnemonic = false;
        note.Visible = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Name = "articleProgress";
        Size = new Size(940, 38);
        Controls.Add(note);
        Controls.Add(stages);
        Controls.Add(toggle);
        ResumeLayout(false);
    }
}
