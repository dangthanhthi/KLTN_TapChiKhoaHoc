namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanToTrinhBanSua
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
        lblActionTypeTitle = new Label();
        lblActionTypeValue = new Label();
        lblSecondaryTitle = new Label();
        lblSecondaryValue = new Label();

        lblMainTextHeader = new Label();
        txtMainText = new TextBox();

        lblSecondaryTextHeader = new Label();
        txtSecondaryText = new TextBox();

        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        btnConfirm = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCancel = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlNoticeCard.SuspendLayout();
        pnlMetaCard.SuspendLayout();
        tblMeta.SuspendLayout();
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
        lblDialogTitle.Text = "Xác nhận thao tác";
        lblDialogTitle.UseMnemonic = false;

        // lblSubtitle
        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSubtitle.Padding = new Padding(0, 4, 0, 0);
        lblSubtitle.Text = "Bài báo: — · Bản sửa số: —";
        lblSubtitle.UseMnemonic = false;

        // pnlContent
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.AutoScroll = true;
        pnlContent.Padding = new Padding(16);
        pnlContent.Controls.Add(txtSecondaryText);
        pnlContent.Controls.Add(lblSecondaryTextHeader);
        pnlContent.Controls.Add(txtMainText);
        pnlContent.Controls.Add(lblMainTextHeader);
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
        pnlMetaCard.Margin = new Padding(0, 0, 0, 10);
        pnlMetaCard.Controls.Add(tblMeta);

        // tblMeta
        tblMeta.Dock = DockStyle.Top;
        tblMeta.AutoSize = true;
        tblMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblMeta.ColumnCount = 2;
        tblMeta.RowCount = 2;
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblMeta.Controls.Add(lblActionTypeTitle, 0, 0);
        tblMeta.Controls.Add(lblActionTypeValue, 1, 0);
        tblMeta.Controls.Add(lblSecondaryTitle, 0, 1);
        tblMeta.Controls.Add(lblSecondaryValue, 1, 1);

        lblActionTypeTitle.Text = "Đề xuất / Quyết định:";
        lblActionTypeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblActionTypeTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblActionTypeTitle.Dock = DockStyle.Fill;
        lblActionTypeTitle.Margin = new Padding(0, 2, 4, 6);

        lblActionTypeValue.Text = "—";
        lblActionTypeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblActionTypeValue.ForeColor = Color.FromArgb(3, 105, 161);
        lblActionTypeValue.Dock = DockStyle.Fill;
        lblActionTypeValue.Margin = new Padding(0, 2, 0, 6);
        lblActionTypeValue.UseMnemonic = false;

        lblSecondaryTitle.Text = "Chi tiết bổ sung:";
        lblSecondaryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSecondaryTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSecondaryTitle.Dock = DockStyle.Fill;
        lblSecondaryTitle.Margin = new Padding(0, 2, 4, 2);

        lblSecondaryValue.Text = "—";
        lblSecondaryValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSecondaryValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSecondaryValue.Dock = DockStyle.Fill;
        lblSecondaryValue.Margin = new Padding(0, 2, 0, 2);
        lblSecondaryValue.UseMnemonic = false;

        // lblMainTextHeader
        lblMainTextHeader.Dock = DockStyle.Top;
        lblMainTextHeader.AutoSize = true;
        lblMainTextHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMainTextHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblMainTextHeader.Padding = new Padding(0, 8, 0, 4);
        lblMainTextHeader.Text = "Nội dung tổng hợp / Căn cứ nội bộ:";

        // txtMainText
        txtMainText.Dock = DockStyle.Top;
        txtMainText.Height = 85;
        txtMainText.Multiline = true;
        txtMainText.ReadOnly = true;
        txtMainText.ScrollBars = ScrollBars.Vertical;
        txtMainText.BackColor = Color.White;
        txtMainText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtMainText.ForeColor = Color.FromArgb(15, 23, 42);
        txtMainText.Margin = new Padding(0, 0, 0, 8);

        // lblSecondaryTextHeader
        lblSecondaryTextHeader.Dock = DockStyle.Top;
        lblSecondaryTextHeader.AutoSize = true;
        lblSecondaryTextHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSecondaryTextHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblSecondaryTextHeader.Padding = new Padding(0, 8, 0, 4);
        lblSecondaryTextHeader.Text = "Thông báo gửi tác giả / Hướng dẫn tái phản biện:";

        // txtSecondaryText
        txtSecondaryText.Dock = DockStyle.Top;
        txtSecondaryText.Height = 75;
        txtSecondaryText.Multiline = true;
        txtSecondaryText.ReadOnly = true;
        txtSecondaryText.ScrollBars = ScrollBars.Vertical;
        txtSecondaryText.BackColor = Color.White;
        txtSecondaryText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtSecondaryText.ForeColor = Color.FromArgb(15, 23, 42);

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
        btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.BackColor = Color.White;
        btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
        btnCancel.Padding = new Padding(14, 4, 14, 4);
        btnCancel.Margin = new Padding(0);
        btnCancel.Height = 38;
        btnCancel.AutoSize = true;
        btnCancel.Cursor = Cursors.Hand;

        // Form
        AcceptButton = btnConfirm;
        CancelButton = btnCancel;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(720, 600);
        MinimumSize = new Size(620, 480);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận · Tạp chí Khoa học và Công nghệ HUIT";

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
    private Label lblActionTypeTitle;
    private Label lblActionTypeValue;
    private Label lblSecondaryTitle;
    private Label lblSecondaryValue;
    private Label lblMainTextHeader;
    private TextBox txtMainText;
    private Label lblSecondaryTextHeader;
    private TextBox txtSecondaryText;
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnConfirm;
    private Button btnCancel;
}
