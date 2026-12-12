namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanPhanCongTaiPhanBien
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
        pnlNoticeCard = new Panel();
        lblNoticeText = new Label();

        pnlMetaCard = new Panel();
        tblMeta = new TableLayoutPanel();
        lblTitleLabel = new Label();
        lblTitleValue = new Label();
        lblRoundLabel = new Label();
        lblRoundValue = new Label();

        lblReviewersHeader = new Label();
        pnlReviewersCard = new Panel();
        tblReviewers = new TableLayoutPanel();

        lblDatesHeader = new Label();
        pnlDatesCard = new Panel();
        tblDates = new TableLayoutPanel();
        lblResponseDueLabel = new Label();
        lblResponseDueValue = new Label();
        lblCompletionDueLabel = new Label();
        lblCompletionDueValue = new Label();

        lblReasonHeader = new Label();
        txtReason = new TextBox();

        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnConfirm = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCancel = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlNoticeCard.SuspendLayout();
        pnlMetaCard.SuspendLayout();
        tblMeta.SuspendLayout();
        pnlReviewersCard.SuspendLayout();
        pnlDatesCard.SuspendLayout();
        tblDates.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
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
        lblDialogTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Text = "Xác nhận phân công tái phản biện";
        lblDialogTitle.UseMnemonic = false;

        // lblSubtitle
        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSubtitle.Padding = new Padding(0, 4, 0, 0);
        lblSubtitle.Text = "Mã bài: — · Nhận xét vòng — → Tái phản biện vòng —";
        lblSubtitle.UseMnemonic = false;

        // pnlContent
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.AutoScroll = true;
        pnlContent.Padding = new Padding(16, 12, 16, 12);
        pnlContent.Controls.Add(txtReason);
        pnlContent.Controls.Add(lblReasonHeader);
        pnlContent.Controls.Add(pnlDatesCard);
        pnlContent.Controls.Add(lblDatesHeader);
        pnlContent.Controls.Add(pnlReviewersCard);
        pnlContent.Controls.Add(lblReviewersHeader);
        pnlContent.Controls.Add(pnlMetaCard);
        pnlContent.Controls.Add(pnlNoticeCard);

        // pnlNoticeCard
        pnlNoticeCard.Dock = DockStyle.Top;
        pnlNoticeCard.AutoSize = true;
        pnlNoticeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeCard.BackColor = Color.FromArgb(239, 246, 255);
        pnlNoticeCard.Padding = new Padding(14, 10, 14, 10);
        pnlNoticeCard.Margin = new Padding(0, 0, 0, 12);
        pnlNoticeCard.Controls.Add(lblNoticeText);

        // lblNoticeText
        lblNoticeText.Dock = DockStyle.Top;
        lblNoticeText.AutoSize = true;
        lblNoticeText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNoticeText.ForeColor = Color.FromArgb(30, 64, 175);
        lblNoticeText.Text = "Thông tin cần lưu ý.";
        lblNoticeText.UseMnemonic = false;

        // pnlMetaCard
        pnlMetaCard.Dock = DockStyle.Top;
        pnlMetaCard.AutoSize = true;
        pnlMetaCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlMetaCard.BackColor = Color.White;
        pnlMetaCard.Padding = new Padding(14);
        pnlMetaCard.Margin = new Padding(0, 8, 0, 10);
        pnlMetaCard.Controls.Add(tblMeta);

        // tblMeta
        tblMeta.Dock = DockStyle.Top;
        tblMeta.AutoSize = true;
        tblMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblMeta.ColumnCount = 2;
        tblMeta.RowCount = 2;
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblMeta.Controls.Add(lblTitleLabel, 0, 0);
        tblMeta.Controls.Add(lblTitleValue, 1, 0);
        tblMeta.Controls.Add(lblRoundLabel, 0, 1);
        tblMeta.Controls.Add(lblRoundValue, 1, 1);

        lblTitleLabel.Text = "Tên bản thảo:";
        lblTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitleLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblTitleLabel.Dock = DockStyle.Fill;
        lblTitleLabel.Margin = new Padding(0, 2, 6, 6);

        lblTitleValue.Text = "—";
        lblTitleValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblTitleValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblTitleValue.Dock = DockStyle.Fill;
        lblTitleValue.Margin = new Padding(0, 2, 0, 6);
        lblTitleValue.UseMnemonic = false;

        lblRoundLabel.Text = "Vòng phản biện:";
        lblRoundLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRoundLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblRoundLabel.Dock = DockStyle.Fill;
        lblRoundLabel.Margin = new Padding(0, 2, 6, 2);

        lblRoundValue.Text = "—";
        lblRoundValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblRoundValue.ForeColor = Color.FromArgb(3, 105, 161);
        lblRoundValue.Dock = DockStyle.Fill;
        lblRoundValue.Margin = new Padding(0, 2, 0, 2);
        lblRoundValue.UseMnemonic = false;

        // lblReviewersHeader
        lblReviewersHeader.Dock = DockStyle.Top;
        lblReviewersHeader.AutoSize = true;
        lblReviewersHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewersHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblReviewersHeader.Padding = new Padding(0, 10, 0, 4);
        lblReviewersHeader.Text = "Danh sách chuyên gia:";

        // pnlReviewersCard
        pnlReviewersCard.Dock = DockStyle.Top;
        pnlReviewersCard.AutoSize = true;
        pnlReviewersCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReviewersCard.BackColor = Color.White;
        pnlReviewersCard.Padding = new Padding(14);
        pnlReviewersCard.Margin = new Padding(0, 0, 0, 10);
        pnlReviewersCard.Controls.Add(tblReviewers);

        // tblReviewers
        tblReviewers.Dock = DockStyle.Top;
        tblReviewers.AutoSize = true;
        tblReviewers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblReviewers.ColumnCount = 2;
        tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblReviewers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        // lblDatesHeader
        lblDatesHeader.Dock = DockStyle.Top;
        lblDatesHeader.AutoSize = true;
        lblDatesHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDatesHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblDatesHeader.Padding = new Padding(0, 10, 0, 4);
        lblDatesHeader.Text = "Thời hạn dự kiến:";

        // pnlDatesCard
        pnlDatesCard.Dock = DockStyle.Top;
        pnlDatesCard.AutoSize = true;
        pnlDatesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDatesCard.BackColor = Color.White;
        pnlDatesCard.Padding = new Padding(14);
        pnlDatesCard.Margin = new Padding(0, 0, 0, 10);
        pnlDatesCard.Controls.Add(tblDates);

        // tblDates
        tblDates.Dock = DockStyle.Top;
        tblDates.AutoSize = true;
        tblDates.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblDates.ColumnCount = 2;
        tblDates.RowCount = 2;
        tblDates.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblDates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblDates.Controls.Add(lblResponseDueLabel, 0, 0);
        tblDates.Controls.Add(lblResponseDueValue, 1, 0);
        tblDates.Controls.Add(lblCompletionDueLabel, 0, 1);
        tblDates.Controls.Add(lblCompletionDueValue, 1, 1);

        lblResponseDueLabel.Text = "Hạn trả lời lời mời:";
        lblResponseDueLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseDueLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblResponseDueLabel.Dock = DockStyle.Fill;
        lblResponseDueLabel.Margin = new Padding(0, 2, 6, 6);

        lblResponseDueValue.Text = "—";
        lblResponseDueValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblResponseDueValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblResponseDueValue.Dock = DockStyle.Fill;
        lblResponseDueValue.Margin = new Padding(0, 2, 0, 6);
        lblResponseDueValue.UseMnemonic = false;

        lblCompletionDueLabel.Text = "Hạn nộp kết quả:";
        lblCompletionDueLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCompletionDueLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblCompletionDueLabel.Dock = DockStyle.Fill;
        lblCompletionDueLabel.Margin = new Padding(0, 2, 6, 2);

        lblCompletionDueValue.Text = "—";
        lblCompletionDueValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblCompletionDueValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblCompletionDueValue.Dock = DockStyle.Fill;
        lblCompletionDueValue.Margin = new Padding(0, 2, 0, 2);
        lblCompletionDueValue.UseMnemonic = false;

        // lblReasonHeader
        lblReasonHeader.Dock = DockStyle.Top;
        lblReasonHeader.AutoSize = true;
        lblReasonHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReasonHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblReasonHeader.Padding = new Padding(0, 10, 0, 4);
        lblReasonHeader.Text = "Lý do / Căn cứ:";

        // txtReason
        txtReason.Dock = DockStyle.Top;
        txtReason.Height = 70;
        txtReason.Multiline = true;
        txtReason.ReadOnly = true;
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.BackColor = Color.White;
        txtReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReason.ForeColor = Color.FromArgb(15, 23, 42);
        txtReason.Margin = new Padding(0, 0, 0, 10);

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(16, 9, 16, 9);
        pnlFooter.Controls.Add(flpFooterButtons);

        // flpFooterButtons
        flpFooterButtons.Dock = DockStyle.Fill;
        flpFooterButtons.AutoSize = false;
        flpFooterButtons.WrapContents = false;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Controls.Add(btnConfirm);
        flpFooterButtons.Controls.Add(btnCancel);

        // btnConfirm
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Xác nhận";
        btnConfirm.DialogResult = DialogResult.OK;
        btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.BackColor = Color.FromArgb(29, 161, 242);
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Padding = new Padding(16, 4, 16, 4);
        btnConfirm.Margin = new Padding(0, 0, 8, 0);
        btnConfirm.Height = 38;
        btnConfirm.AutoSize = true;
        btnConfirm.Cursor = Cursors.Hand;

        // btnCancel
        btnCancel.Name = "btnCancel";
        btnCancel.Text = "Hủy bỏ";
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.BackColor = Color.White;
        btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
        btnCancel.Padding = new Padding(14, 4, 14, 4);
        btnCancel.Margin = new Padding(0);
        btnCancel.Height = 38;
        btnCancel.AutoSize = true;
        btnCancel.Cursor = Cursors.Hand;

        // Form setup
        AcceptButton = btnConfirm;
        CancelButton = btnCancel;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(760, 640);
        MinimumSize = new Size(660, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận phân công tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlContent);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        pnlNoticeCard.ResumeLayout(false);
        pnlNoticeCard.PerformLayout();
        pnlMetaCard.ResumeLayout(false);
        pnlMetaCard.PerformLayout();
        tblMeta.ResumeLayout(false);
        tblMeta.PerformLayout();
        pnlReviewersCard.ResumeLayout(false);
        pnlReviewersCard.PerformLayout();
        pnlDatesCard.ResumeLayout(false);
        pnlDatesCard.PerformLayout();
        tblDates.ResumeLayout(false);
        tblDates.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblSubtitle;
    private Panel pnlContent;
    private Panel pnlNoticeCard;
    private Label lblNoticeText;
    private Panel pnlMetaCard;
    private TableLayoutPanel tblMeta;
    private Label lblTitleLabel;
    private Label lblTitleValue;
    private Label lblRoundLabel;
    private Label lblRoundValue;
    private Label lblReviewersHeader;
    private Panel pnlReviewersCard;
    private TableLayoutPanel tblReviewers;
    private Label lblDatesHeader;
    private Panel pnlDatesCard;
    private TableLayoutPanel tblDates;
    private Label lblResponseDueLabel;
    private Label lblResponseDueValue;
    private Label lblCompletionDueLabel;
    private Label lblCompletionDueValue;
    private Label lblReasonHeader;
    private TextBox txtReason;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnConfirm;
    private Button btnCancel;
}