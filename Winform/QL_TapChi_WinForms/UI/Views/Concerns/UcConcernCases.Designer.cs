#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Views;

partial class UcConcernCases
{
    private System.ComponentModel.IContainer? components;
    private Label lblHeading = null!;
    private Label lblNotice = null!;
    private DataGridView grid = null!;
    private DataGridViewTextBoxColumn colCase = null!;
    private DataGridViewTextBoxColumn colReport = null!;
    private DataGridViewTextBoxColumn colStage = null!;
    private DataGridViewTextBoxColumn colUpdated = null!;
    private TextBox txtDetails = null!;
    private FlowLayoutPanel actions = null!;
    private Components.ModernButton btnNew = null!;
    private Components.ModernButton btnOpen = null!;
    private Components.ModernButton btnReload = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblHeading = new Label();
        lblNotice = new Label();
        grid = new DataGridView();
        colCase = new DataGridViewTextBoxColumn();
        colReport = new DataGridViewTextBoxColumn();
        colStage = new DataGridViewTextBoxColumn();
        colUpdated = new DataGridViewTextBoxColumn();
        txtDetails = new TextBox();
        actions = new FlowLayoutPanel();
        btnNew = new Components.ModernButton();
        btnOpen = new Components.ModernButton();
        btnReload = new Components.ModernButton();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        actions.SuspendLayout();
        SuspendLayout();

        // lblHeading
        lblHeading.Dock = DockStyle.Top;
        lblHeading.AutoSize = true;
        lblHeading.Padding = new Padding(0, 0, 0, 14);
        lblHeading.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblHeading.Text = "Các trường hợp rà soát học thuật";

        // lblNotice
        lblNotice.Dock = DockStyle.Top;
        lblNotice.AutoSize = true;
        lblNotice.Padding = new Padding(0, 0, 0, 12);
        lblNotice.Font = new Font("Segoe UI", 11F);

        // grid
        grid.Name = "dgvConcernCases";
        grid.Dock = DockStyle.Top;
        grid.Height = 240;
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.Font = new Font("Segoe UI", 11F);
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowTemplate.Height = 42;
        grid.ColumnHeadersHeight = 40;
        grid.Columns.AddRange(new DataGridViewColumn[] { colCase, colReport, colStage, colUpdated });

        // colCase
        colCase.Name = "Case";
        colCase.DataPropertyName = "Code";
        colCase.HeaderText = "Vụ việc";
        colCase.FillWeight = 18F;

        // colReport
        colReport.Name = "Report";
        colReport.DataPropertyName = "Report";
        colReport.HeaderText = "Nội dung";
        colReport.FillWeight = 44F;

        // colStage
        colStage.Name = "Stage";
        colStage.DataPropertyName = "Stage";
        colStage.HeaderText = "Tình trạng";
        colStage.FillWeight = 23F;

        // colUpdated
        colUpdated.Name = "Updated";
        colUpdated.DataPropertyName = "DateText";
        colUpdated.HeaderText = "Cập nhật";
        colUpdated.FillWeight = 22F;

        // txtDetails
        txtDetails.Dock = DockStyle.Fill;
        txtDetails.Multiline = true;
        txtDetails.ReadOnly = true;
        txtDetails.ScrollBars = ScrollBars.Vertical;
        txtDetails.BackColor = Color.White;
        txtDetails.BorderStyle = BorderStyle.FixedSingle;
        txtDetails.Font = new Font("Segoe UI", 11F);

        // actions
        actions.Dock = DockStyle.Bottom;
        actions.AutoSize = true;
        actions.Padding = new Padding(0, 12, 0, 0);
        actions.WrapContents = true;
        actions.Controls.Add(btnNew);
        actions.Controls.Add(btnOpen);
        actions.Controls.Add(btnReload);

        // btnNew
        btnNew.Name = "btnNewConcern";
        btnNew.Text = "Ghi nhận vụ việc";
        btnNew.AutoSize = true;
        btnNew.Font = new Font("Segoe UI", 11F);
        btnNew.Margin = new Padding(0, 0, 10, 8);
        btnNew.Padding = new Padding(12, 6, 12, 6);

        // btnOpen
        btnOpen.Name = "btnOpenConcernCase";
        btnOpen.Text = "Mở hồ sơ xử lý";
        btnOpen.AutoSize = true;
        btnOpen.Font = new Font("Segoe UI", 11F);
        btnOpen.Margin = new Padding(0, 0, 10, 8);
        btnOpen.Padding = new Padding(12, 6, 12, 6);

        // btnReload
        btnReload.Name = "btnReloadConcernCases";
        btnReload.Text = "Tải lại";
        btnReload.AutoSize = true;
        btnReload.Font = new Font("Segoe UI", 11F);
        btnReload.Margin = new Padding(0, 0, 10, 8);
        btnReload.Padding = new Padding(12, 6, 12, 6);

        // UcConcernCases
        Padding = new Padding(18);
        BackColor = Color.White;
        Controls.Add(txtDetails);
        Controls.Add(grid);
        Controls.Add(lblNotice);
        Controls.Add(lblHeading);
        Controls.Add(actions);
        Size = new Size(1100, 680);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
