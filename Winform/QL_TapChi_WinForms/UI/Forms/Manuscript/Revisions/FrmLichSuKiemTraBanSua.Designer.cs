namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmLichSuKiemTraBanSua
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblDialogTitle = new Label();
        lblSubtitle = new Label();

        pnlContent = new Panel();
        tblSplit = new TableLayoutPanel();
        pnlTopSection = new Panel();
        lblGridTitle = new Label();
        dgvChecks = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colEditor = new DataGridViewTextBoxColumn();
        colScope = new DataGridViewTextBoxColumn();
        colOutcome = new DataGridViewTextBoxColumn();
        colFiles = new DataGridViewTextBoxColumn();
        colResponse = new DataGridViewTextBoxColumn();
        colComments = new DataGridViewTextBoxColumn();

        pnlBottomSection = new Panel();
        lblDetailsHeader = new Label();
        pnlChecklistMeta = new FlowLayoutPanel();
        lblCheckFilesStatus = new Label();
        lblCheckResponseStatus = new Label();
        lblCheckCommentsStatus = new Label();
        txtFindings = new TextBox();

        pnlFooter = new Panel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvChecks).BeginInit();
        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        tblSplit.SuspendLayout();
        pnlTopSection.SuspendLayout();
        pnlBottomSection.SuspendLayout();
        pnlChecklistMeta.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 16, 20, 14);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblDialogTitle);

        // lblDialogTitle
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Text = "Lịch sử kiểm tra & đối chiếu bản sửa";
        lblDialogTitle.UseMnemonic = false;

        // lblSubtitle
        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSubtitle.Padding = new Padding(0, 4, 0, 0);
        lblSubtitle.Text = "Mã bài: — · Bản sửa số: — · Tổng số lượt kiểm tra: —";
        lblSubtitle.UseMnemonic = false;

        // pnlContent
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Padding = new Padding(16);
        pnlContent.Controls.Add(tblSplit);

        // tblSplit
        tblSplit.Dock = DockStyle.Fill;
        tblSplit.ColumnCount = 1;
        tblSplit.RowCount = 2;
        tblSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblSplit.Controls.Add(pnlTopSection, 0, 0);
        tblSplit.Controls.Add(pnlBottomSection, 0, 1);

        // pnlTopSection
        pnlTopSection.Dock = DockStyle.Fill;
        pnlTopSection.Padding = new Padding(0, 0, 0, 8);
        pnlTopSection.Controls.Add(dgvChecks);
        pnlTopSection.Controls.Add(lblGridTitle);

        // lblGridTitle
        lblGridTitle.Dock = DockStyle.Top;
        lblGridTitle.AutoSize = true;
        lblGridTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblGridTitle.Padding = new Padding(0, 0, 0, 6);
        lblGridTitle.Text = "Danh sách các lần đối chiếu đã lưu:";

        // dgvChecks
        dgvChecks.Dock = DockStyle.Fill;
        dgvChecks.BackgroundColor = Color.White;
        dgvChecks.BorderStyle = BorderStyle.FixedSingle;
        dgvChecks.AllowUserToAddRows = false;
        dgvChecks.AllowUserToDeleteRows = false;
        dgvChecks.AllowUserToResizeRows = false;
        dgvChecks.ReadOnly = true;
        dgvChecks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChecks.MultiSelect = false;
        dgvChecks.RowHeadersVisible = false;
        dgvChecks.Columns.AddRange(new DataGridViewColumn[] {
            colTime, colEditor, colScope, colOutcome, colFiles, colResponse, colComments
        });

        colTime.HeaderText = "Thời gian";
        colTime.Width = 135;

        colEditor.HeaderText = "Người kiểm tra";
        colEditor.Width = 145;

        colScope.HeaderText = "Lần nộp";
        colScope.Width = 140;

        colOutcome.HeaderText = "Kết quả kiểm tra";
        colOutcome.Width = 160;

        colFiles.HeaderText = "File";
        colFiles.Width = 60;

        colResponse.HeaderText = "Giải trình";
        colResponse.Width = 75;

        colComments.HeaderText = "Nhận xét";
        colComments.Width = 75;

        // pnlBottomSection
        pnlBottomSection.Dock = DockStyle.Fill;
        pnlBottomSection.Padding = new Padding(0, 8, 0, 0);
        pnlBottomSection.Controls.Add(txtFindings);
        pnlBottomSection.Controls.Add(pnlChecklistMeta);
        pnlBottomSection.Controls.Add(lblDetailsHeader);

        // lblDetailsHeader
        lblDetailsHeader.Dock = DockStyle.Top;
        lblDetailsHeader.AutoSize = true;
        lblDetailsHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblDetailsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblDetailsHeader.Padding = new Padding(0, 0, 0, 4);
        lblDetailsHeader.Text = "Chi tiết nhận xét của lần đối chiếu được chọn:";

        // pnlChecklistMeta
        pnlChecklistMeta.Dock = DockStyle.Top;
        pnlChecklistMeta.AutoSize = true;
        pnlChecklistMeta.FlowDirection = FlowDirection.LeftToRight;
        pnlChecklistMeta.Padding = new Padding(0, 0, 0, 6);
        pnlChecklistMeta.Controls.Add(lblCheckFilesStatus);
        pnlChecklistMeta.Controls.Add(lblCheckResponseStatus);
        pnlChecklistMeta.Controls.Add(lblCheckCommentsStatus);

        lblCheckFilesStatus.AutoSize = true;
        lblCheckFilesStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblCheckFilesStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblCheckFilesStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblCheckFilesStatus.Padding = new Padding(6, 3, 6, 3);
        lblCheckFilesStatus.Margin = new Padding(0, 0, 8, 2);
        lblCheckFilesStatus.UseMnemonic = false;
        lblCheckResponseStatus.AutoSize = true;
        lblCheckResponseStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblCheckResponseStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblCheckResponseStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblCheckResponseStatus.Padding = new Padding(6, 3, 6, 3);
        lblCheckResponseStatus.Margin = new Padding(0, 0, 8, 2);
        lblCheckResponseStatus.UseMnemonic = false;
        lblCheckCommentsStatus.AutoSize = true;
        lblCheckCommentsStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblCheckCommentsStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblCheckCommentsStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblCheckCommentsStatus.Padding = new Padding(6, 3, 6, 3);
        lblCheckCommentsStatus.Margin = new Padding(0, 0, 8, 2);
        lblCheckCommentsStatus.UseMnemonic = false;

        lblCheckFilesStatus.Text = "File bản đã sửa: —";
        lblCheckResponseStatus.Text = "Bản giải trình: —";
        lblCheckCommentsStatus.Text = "Đối chiếu nhận xét: —";

        // txtFindings
        txtFindings.Dock = DockStyle.Fill;
        txtFindings.Multiline = true;
        txtFindings.ReadOnly = true;
        txtFindings.ScrollBars = ScrollBars.Vertical;
        txtFindings.BackColor = Color.White;
        txtFindings.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtFindings.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 54;
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
        pnlFooter.Padding = new Padding(16, 9, 16, 9);
        pnlFooter.Controls.Add(btnClose);

        // btnClose
        btnClose.Dock = DockStyle.Right;
        btnClose.Width = 100;
        btnClose.Text = "Đóng";
        btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.FromArgb(51, 65, 85);
        btnClose.Cursor = Cursors.Hand;

        // Form
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(820, 640);
        MinimumSize = new Size(720, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lịch sử kiểm tra bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlContent);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);

        ((System.ComponentModel.ISupportInitialize)dgvChecks).EndInit();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        tblSplit.ResumeLayout(false);
        pnlTopSection.ResumeLayout(false);
        pnlTopSection.PerformLayout();
        pnlBottomSection.ResumeLayout(false);
        pnlBottomSection.PerformLayout();
        pnlChecklistMeta.ResumeLayout(false);
        pnlChecklistMeta.PerformLayout();
        pnlFooter.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblSubtitle;
    private Panel pnlContent;
    private TableLayoutPanel tblSplit;
    private Panel pnlTopSection;
    private Label lblGridTitle;
    private DataGridView dgvChecks;
    private DataGridViewTextBoxColumn colTime;
    private DataGridViewTextBoxColumn colEditor;
    private DataGridViewTextBoxColumn colScope;
    private DataGridViewTextBoxColumn colOutcome;
    private DataGridViewTextBoxColumn colFiles;
    private DataGridViewTextBoxColumn colResponse;
    private DataGridViewTextBoxColumn colComments;
    private Panel pnlBottomSection;
    private Label lblDetailsHeader;
    private FlowLayoutPanel pnlChecklistMeta;
    private Label lblCheckFilesStatus;
    private Label lblCheckResponseStatus;
    private Label lblCheckCommentsStatus;
    private TextBox txtFindings;
    private Panel pnlFooter;
    private Button btnClose;
}
