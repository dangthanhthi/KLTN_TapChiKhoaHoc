namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanGoiTaiPhanBien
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

        lblInstructionsHeader = new Label();
        txtInstructions = new TextBox();

        lblFilesHeader = new Label();
        pnlFilesCard = new Panel();
        tblFiles = new TableLayoutPanel();
        lblManuscriptLabel = new Label();
        lblManuscriptValue = new Label();
        lblResponseLabel = new Label();
        lblResponseValue = new Label();

        lblChecklistHeader = new Label();
        pnlChecklistCard = new Panel();
        lblChecklistItems = new Label();

        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnConfirm = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCancel = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlNoticeCard.SuspendLayout();
        pnlMetaCard.SuspendLayout();
        tblMeta.SuspendLayout();
        pnlFilesCard.SuspendLayout();
        tblFiles.SuspendLayout();
        pnlChecklistCard.SuspendLayout();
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
        lblDialogTitle.Text = "Xác nhận lưu bộ file ẩn danh gửi phản biện lại";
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
        pnlContent.Controls.Add(pnlChecklistCard);
        pnlContent.Controls.Add(lblChecklistHeader);
        pnlContent.Controls.Add(pnlFilesCard);
        pnlContent.Controls.Add(lblFilesHeader);
        pnlContent.Controls.Add(txtInstructions);
        pnlContent.Controls.Add(lblInstructionsHeader);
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
        lblNoticeText.Text = "ℹ️ Lưu ý: Thao tác này lưu bộ file ẩn danh đã chuẩn bị. Hệ thống chưa tạo phân công hoặc gửi lời mời chuyên gia.";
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
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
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

        // lblInstructionsHeader
        lblInstructionsHeader.Dock = DockStyle.Top;
        lblInstructionsHeader.AutoSize = true;
        lblInstructionsHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblInstructionsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblInstructionsHeader.Padding = new Padding(0, 10, 0, 4);
        lblInstructionsHeader.Text = "Yêu cầu của Tổng biên tập:";

        // txtInstructions
        txtInstructions.Dock = DockStyle.Top;
        txtInstructions.Height = 70;
        txtInstructions.Multiline = true;
        txtInstructions.ReadOnly = true;
        txtInstructions.ScrollBars = ScrollBars.Vertical;
        txtInstructions.BackColor = Color.White;
        txtInstructions.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtInstructions.ForeColor = Color.FromArgb(15, 23, 42);
        txtInstructions.Margin = new Padding(0, 0, 0, 10);

        // lblFilesHeader
        lblFilesHeader.Dock = DockStyle.Top;
        lblFilesHeader.AutoSize = true;
        lblFilesHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFilesHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblFilesHeader.Padding = new Padding(0, 10, 0, 4);
        lblFilesHeader.Text = "File ẩn danh sắp lưu:";

        // pnlFilesCard
        pnlFilesCard.Dock = DockStyle.Top;
        pnlFilesCard.AutoSize = true;
        pnlFilesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFilesCard.BackColor = Color.White;
        pnlFilesCard.Padding = new Padding(14);
        pnlFilesCard.Margin = new Padding(0, 0, 0, 10);
        pnlFilesCard.Controls.Add(tblFiles);

        // tblFiles
        tblFiles.Dock = DockStyle.Top;
        tblFiles.AutoSize = true;
        tblFiles.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblFiles.ColumnCount = 2;
        tblFiles.RowCount = 2;
        tblFiles.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        tblFiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblFiles.Controls.Add(lblManuscriptLabel, 0, 0);
        tblFiles.Controls.Add(lblManuscriptValue, 1, 0);
        tblFiles.Controls.Add(lblResponseLabel, 0, 1);
        tblFiles.Controls.Add(lblResponseValue, 1, 1);

        lblManuscriptLabel.Text = "Bản sửa ẩn danh:";
        lblManuscriptLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblManuscriptLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblManuscriptLabel.Dock = DockStyle.Fill;
        lblManuscriptLabel.Margin = new Padding(0, 2, 6, 6);

        lblManuscriptValue.Text = "—";
        lblManuscriptValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblManuscriptValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblManuscriptValue.Dock = DockStyle.Fill;
        lblManuscriptValue.Margin = new Padding(0, 2, 0, 6);
        lblManuscriptValue.UseMnemonic = false;

        lblResponseLabel.Text = "Bản giải trình ẩn danh:";
        lblResponseLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResponseLabel.ForeColor = Color.FromArgb(71, 85, 105);
        lblResponseLabel.Dock = DockStyle.Fill;
        lblResponseLabel.Margin = new Padding(0, 2, 6, 2);

        lblResponseValue.Text = "—";
        lblResponseValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblResponseValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblResponseValue.Dock = DockStyle.Fill;
        lblResponseValue.Margin = new Padding(0, 2, 0, 2);
        lblResponseValue.UseMnemonic = false;

        // lblChecklistHeader
        lblChecklistHeader.Dock = DockStyle.Top;
        lblChecklistHeader.AutoSize = true;
        lblChecklistHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblChecklistHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblChecklistHeader.Padding = new Padding(0, 10, 0, 4);
        lblChecklistHeader.Text = "Xác nhận đối chiếu & ẩn danh (4/4):";

        // pnlChecklistCard
        pnlChecklistCard.Dock = DockStyle.Top;
        pnlChecklistCard.AutoSize = true;
        pnlChecklistCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlChecklistCard.BackColor = Color.White;
        pnlChecklistCard.Padding = new Padding(14);
        pnlChecklistCard.Margin = new Padding(0, 0, 0, 10);
        pnlChecklistCard.Controls.Add(lblChecklistItems);

        // lblChecklistItems
        lblChecklistItems.Dock = DockStyle.Top;
        lblChecklistItems.AutoSize = true;
        lblChecklistItems.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblChecklistItems.ForeColor = Color.FromArgb(30, 41, 59);
        lblChecklistItems.Text = "- Đã bỏ tên, đơn vị và thông tin nhận diện trong bản sửa\r\n- Đã xóa thông tin nhận diện tác giả trong thuộc tính file, chú thích và dấu sửa\r\n- Bản giải trình dạng PDF đã bỏ tên, chữ ký, email và thông tin nhận diện\r\n- Nội dung hai file khớp bản nguồn và yêu cầu Tổng biên tập";
        lblChecklistItems.UseMnemonic = false;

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
        btnConfirm.Text = "Xác nhận lưu bộ file";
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
        ClientSize = new Size(740, 620);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận bộ file gửi phản biện lại · Tạp chí Khoa học và Công nghệ HUIT";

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
        pnlFilesCard.ResumeLayout(false);
        pnlFilesCard.PerformLayout();
        tblFiles.ResumeLayout(false);
        tblFiles.PerformLayout();
        pnlChecklistCard.ResumeLayout(false);
        pnlChecklistCard.PerformLayout();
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
    private Label lblInstructionsHeader;
    private TextBox txtInstructions;
    private Label lblFilesHeader;
    private Panel pnlFilesCard;
    private TableLayoutPanel tblFiles;
    private Label lblManuscriptLabel;
    private Label lblManuscriptValue;
    private Label lblResponseLabel;
    private Label lblResponseValue;
    private Label lblChecklistHeader;
    private Panel pnlChecklistCard;
    private Label lblChecklistItems;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnConfirm;
    private Button btnCancel;
}