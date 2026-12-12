#nullable enable
namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmWorkflowWorkspace
{
    private System.ComponentModel.IContainer? components;
    private TabControl tabs = null!;
    private Label lblNotice = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseParts(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tabs = new TabControl();
        lblNotice = new Label();
        SuspendLayout();
        tabs.Name = "tabsWorkspace";
        tabs.Dock = DockStyle.Fill;
        tabs.Font = new Font("Segoe UI", 11F);
        tabs.Padding = new Point(18, 8);
        lblNotice.Name = "lblWorkspaceNotice";
        lblNotice.Dock = DockStyle.Top;
        lblNotice.AutoSize = true;
        lblNotice.Padding = new Padding(16, 10, 16, 10);
        lblNotice.Font = new Font("Segoe UI", 11F);
        lblNotice.Visible = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1340, 860);
        MinimumSize = new Size(940, 680);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Controls.Add(tabs);
        Controls.Add(lblNotice);
        Name = "FrmWorkflowWorkspace";
        ResumeLayout(false);
        PerformLayout();
    }
}
