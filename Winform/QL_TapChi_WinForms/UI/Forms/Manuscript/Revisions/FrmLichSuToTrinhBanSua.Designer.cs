namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmLichSuToTrinhBanSua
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

        // Left Panel (List of Proposals)
        pnlLeft = new Panel();
        lblGridTitle = new Label();
        dgvProposals = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colEditor = new DataGridViewTextBoxColumn();
        colState = new DataGridViewTextBoxColumn();
        colRecommendation = new DataGridViewTextBoxColumn();
        colDecision = new DataGridViewTextBoxColumn();

        // Right Panel (Proposal & Decision Detail)
        pnlRight = new Panel();
        lblDetailTitle = new Label();
        tblDetailMeta = new TableLayoutPanel();
        lblMetaStateTitle = new Label();
        lblMetaState = new Label();
        lblMetaRecTitle = new Label();
        lblMetaRec = new Label();
        lblMetaEditorTitle = new Label();
        lblMetaEditor = new Label();

        lblSummaryTitle = new Label();
        txtSummary = new TextBox();

        pnlDecisionBox = new Panel();
        lblDecisionHeader = new Label();
        lblDecisionMeta = new Label();
        txtInternalReason = new TextBox();
        lblAuthorNoticeHeader = new Label();
        txtAuthorNotice = new TextBox();

        pnlFooter = new Panel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();

        ((System.ComponentModel.ISupportInitialize)dgvProposals).BeginInit();
        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        tblSplit.SuspendLayout();
        pnlLeft.SuspendLayout();
        pnlRight.SuspendLayout();
        tblDetailMeta.SuspendLayout();
        pnlDecisionBox.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 14, 20, 12);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblDialogTitle);

        // lblDialogTitle
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Text = "Lịch sử xử lý bản sửa";
        lblDialogTitle.UseMnemonic = false;

        // lblSubtitle
        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSubtitle.Padding = new Padding(0, 4, 0, 0);
        lblSubtitle.Text = "Tổng số lần lập tờ trình đã ghi nhận: —";
        lblSubtitle.UseMnemonic = false;

        // pnlContent
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Padding = new Padding(16);
        pnlContent.Controls.Add(tblSplit);

        // tblSplit
        tblSplit.Dock = DockStyle.Fill;
        tblSplit.ColumnCount = 2;
        tblSplit.RowCount = 1;
        tblSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        tblSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        tblSplit.Controls.Add(pnlLeft, 0, 0);
        tblSplit.Controls.Add(pnlRight, 1, 0);

        // pnlLeft
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.Padding = new Padding(0, 0, 8, 0);
        pnlLeft.Controls.Add(dgvProposals);
        pnlLeft.Controls.Add(lblGridTitle);

        // lblGridTitle
        lblGridTitle.Dock = DockStyle.Top;
        lblGridTitle.AutoSize = true;
        lblGridTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblGridTitle.Padding = new Padding(0, 0, 0, 6);
        lblGridTitle.Text = "Danh sách tờ trình đã lưu:";

        // dgvProposals
        dgvProposals.Dock = DockStyle.Fill;
        dgvProposals.BackgroundColor = Color.White;
        dgvProposals.BorderStyle = BorderStyle.FixedSingle;
        dgvProposals.AllowUserToAddRows = false;
        dgvProposals.AllowUserToDeleteRows = false;
        dgvProposals.AllowUserToResizeRows = false;
        dgvProposals.ReadOnly = true;
        dgvProposals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProposals.MultiSelect = false;
        dgvProposals.RowHeadersVisible = false;
        dgvProposals.Columns.AddRange(new DataGridViewColumn[] {
            colTime, colEditor, colState, colRecommendation, colDecision
        });

        colTime.HeaderText = "Thời điểm";
        colTime.Width = 125;

        colEditor.HeaderText = "Biên tập viên trình";
        colEditor.Width = 110;

        colState.HeaderText = "Trạng thái";
        colState.Width = 100;

        colRecommendation.HeaderText = "Đề xuất Biên tập viên";
        colRecommendation.Width = 115;

        colDecision.HeaderText = "Quyết định Tổng biên tập";
        colDecision.Width = 115;

        // pnlRight
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.AutoScroll = true;
        pnlRight.Padding = new Padding(8, 0, 0, 0);
        pnlRight.Controls.Add(pnlDecisionBox);
        pnlRight.Controls.Add(txtSummary);
        pnlRight.Controls.Add(lblSummaryTitle);
        pnlRight.Controls.Add(tblDetailMeta);
        pnlRight.Controls.Add(lblDetailTitle);

        // lblDetailTitle
        lblDetailTitle.Dock = DockStyle.Top;
        lblDetailTitle.AutoSize = true;
        lblDetailTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDetailTitle.Padding = new Padding(0, 0, 0, 6);
        lblDetailTitle.Text = "Chi tiết tờ trình đã chọn:";

        // tblDetailMeta
        tblDetailMeta.Dock = DockStyle.Top;
        tblDetailMeta.AutoSize = true;
        tblDetailMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDetailMeta.ColumnCount = 2;
        tblDetailMeta.RowCount = 3;
        tblDetailMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tblDetailMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblDetailMeta.Controls.Add(lblMetaStateTitle, 0, 0);
        tblDetailMeta.Controls.Add(lblMetaState, 1, 0);
        tblDetailMeta.Controls.Add(lblMetaRecTitle, 0, 1);
        tblDetailMeta.Controls.Add(lblMetaRec, 1, 1);
        tblDetailMeta.Controls.Add(lblMetaEditorTitle, 0, 2);
        tblDetailMeta.Controls.Add(lblMetaEditor, 1, 2);
        tblDetailMeta.Padding = new Padding(0, 0, 0, 6);

        lblMetaStateTitle.Text = "Trạng thái:";
        lblMetaStateTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblMetaStateTitle.ForeColor = Color.FromArgb(71, 85, 105);

        lblMetaState.Text = "—";
        lblMetaState.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblMetaState.ForeColor = Color.FromArgb(3, 105, 161);
        lblMetaState.UseMnemonic = false;

        lblMetaRecTitle.Text = "Đề xuất Biên tập viên:";
        lblMetaRecTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblMetaRecTitle.ForeColor = Color.FromArgb(71, 85, 105);

        lblMetaRec.Text = "—";
        lblMetaRec.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblMetaRec.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaRec.UseMnemonic = false;

        lblMetaEditorTitle.Text = "Người lập:";
        lblMetaEditorTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblMetaEditorTitle.ForeColor = Color.FromArgb(71, 85, 105);

        lblMetaEditor.Text = "—";
        lblMetaEditor.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblMetaEditor.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaEditor.UseMnemonic = false;

        // lblSummaryTitle
        lblSummaryTitle.Dock = DockStyle.Top;
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSummaryTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblSummaryTitle.Padding = new Padding(0, 4, 0, 4);
        lblSummaryTitle.Text = "Nội dung tổng hợp của Biên tập viên:";

        // txtSummary
        txtSummary.Dock = DockStyle.Top;
        txtSummary.Height = 100;
        txtSummary.Multiline = true;
        txtSummary.ReadOnly = true;
        txtSummary.ScrollBars = ScrollBars.Vertical;
        txtSummary.BackColor = Color.FromArgb(248, 250, 252);
        txtSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtSummary.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlDecisionBox
        pnlDecisionBox.Dock = DockStyle.Top;
        pnlDecisionBox.AutoSize = true;
        pnlDecisionBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDecisionBox.BackColor = Color.FromArgb(240, 249, 255);
        pnlDecisionBox.Padding = new Padding(12);
        pnlDecisionBox.Margin = new Padding(0, 10, 0, 0);
        pnlDecisionBox.Controls.Add(txtAuthorNotice);
        pnlDecisionBox.Controls.Add(lblAuthorNoticeHeader);
        pnlDecisionBox.Controls.Add(txtInternalReason);
        pnlDecisionBox.Controls.Add(lblDecisionMeta);
        pnlDecisionBox.Controls.Add(lblDecisionHeader);

        // lblDecisionHeader
        lblDecisionHeader.Dock = DockStyle.Top;
        lblDecisionHeader.AutoSize = true;
        lblDecisionHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblDecisionHeader.ForeColor = Color.FromArgb(3, 105, 161);
        lblDecisionHeader.Padding = new Padding(0, 0, 0, 2);
        lblDecisionHeader.Text = "Quyết định của Tổng biên tập:";

        // lblDecisionMeta
        lblDecisionMeta.Dock = DockStyle.Top;
        lblDecisionMeta.AutoSize = true;
        lblDecisionMeta.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblDecisionMeta.ForeColor = Color.FromArgb(71, 85, 105);
        lblDecisionMeta.Padding = new Padding(0, 0, 0, 6);
        lblDecisionMeta.Text = "Người phê duyệt: — · Thời điểm: —";
        lblDecisionMeta.UseMnemonic = false;

        // txtInternalReason
        txtInternalReason.Dock = DockStyle.Top;
        txtInternalReason.Height = 80;
        txtInternalReason.Multiline = true;
        txtInternalReason.ReadOnly = true;
        txtInternalReason.ScrollBars = ScrollBars.Vertical;
        txtInternalReason.BackColor = Color.White;
        txtInternalReason.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtInternalReason.ForeColor = Color.FromArgb(15, 23, 42);

        // lblAuthorNoticeHeader
        lblAuthorNoticeHeader.Dock = DockStyle.Top;
        lblAuthorNoticeHeader.AutoSize = true;
        lblAuthorNoticeHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblAuthorNoticeHeader.ForeColor = Color.FromArgb(51, 65, 85);
        lblAuthorNoticeHeader.Padding = new Padding(0, 6, 0, 4);
        lblAuthorNoticeHeader.Text = "Thông báo gửi tác giả:";

        // txtAuthorNotice
        txtAuthorNotice.Dock = DockStyle.Top;
        txtAuthorNotice.Height = 70;
        txtAuthorNotice.Multiline = true;
        txtAuthorNotice.ReadOnly = true;
        txtAuthorNotice.ScrollBars = ScrollBars.Vertical;
        txtAuthorNotice.BackColor = Color.White;
        txtAuthorNotice.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtAuthorNotice.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 52;
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
        pnlFooter.Padding = new Padding(16, 8, 16, 8);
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
        ClientSize = new Size(960, 640);
        MinimumSize = new Size(860, 540);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lịch sử xử lý bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlContent);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);

        ((System.ComponentModel.ISupportInitialize)dgvProposals).EndInit();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        tblSplit.ResumeLayout(false);
        pnlLeft.ResumeLayout(false);
        pnlLeft.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        tblDetailMeta.ResumeLayout(false);
        tblDetailMeta.PerformLayout();
        pnlDecisionBox.ResumeLayout(false);
        pnlDecisionBox.PerformLayout();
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
    private Panel pnlLeft;
    private Label lblGridTitle;
    private DataGridView dgvProposals;
    private DataGridViewTextBoxColumn colTime;
    private DataGridViewTextBoxColumn colEditor;
    private DataGridViewTextBoxColumn colState;
    private DataGridViewTextBoxColumn colRecommendation;
    private DataGridViewTextBoxColumn colDecision;
    private Panel pnlRight;
    private Label lblDetailTitle;
    private TableLayoutPanel tblDetailMeta;
    private Label lblMetaStateTitle;
    private Label lblMetaState;
    private Label lblMetaRecTitle;
    private Label lblMetaRec;
    private Label lblMetaEditorTitle;
    private Label lblMetaEditor;
    private Label lblSummaryTitle;
    private TextBox txtSummary;
    private Panel pnlDecisionBox;
    private Label lblDecisionHeader;
    private Label lblDecisionMeta;
    private TextBox txtInternalReason;
    private Label lblAuthorNoticeHeader;
    private TextBox txtAuthorNotice;
    private Panel pnlFooter;
    private Button btnClose;
}
