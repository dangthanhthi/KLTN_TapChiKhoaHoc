namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmNhanXetNguonBanSua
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
        lblReviewerMeta = new Label();
        lblRecommendationBadge = new Label();

        pnlContent = new Panel();
        tblComments = new TableLayoutPanel();
        pnlAuthorSection = new Panel();
        lblAuthorHeader = new Label();
        txtAuthorComments = new TextBox();

        pnlConfidentialSection = new Panel();
        lblConfidentialHeader = new Label();
        txtConfidentialComments = new TextBox();

        pnlFooter = new Panel();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        tblComments.SuspendLayout();
        pnlAuthorSection.SuspendLayout();
        pnlConfidentialSection.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 16, 20, 14);
        pnlHeader.Controls.Add(lblRecommendationBadge);
        pnlHeader.Controls.Add(lblReviewerMeta);
        pnlHeader.Controls.Add(lblDialogTitle);

        // lblDialogTitle
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Text = "Nhận xét của chuyên gia phản biện";
        lblDialogTitle.UseMnemonic = false;

        // lblReviewerMeta
        lblReviewerMeta.Dock = DockStyle.Top;
        lblReviewerMeta.AutoSize = true;
        lblReviewerMeta.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        lblReviewerMeta.ForeColor = Color.FromArgb(71, 85, 105);
        lblReviewerMeta.Padding = new Padding(0, 4, 0, 6);
        lblReviewerMeta.Text = "Chuyên gia: — · Đánh giá: — · Ngày: —";
        lblReviewerMeta.UseMnemonic = false;

        // lblRecommendationBadge
        lblRecommendationBadge.Dock = DockStyle.Top;
        lblRecommendationBadge.AutoSize = true;
        lblRecommendationBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRecommendationBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRecommendationBadge.BackColor = System.Drawing.Color.Transparent;
        lblRecommendationBadge.Padding = new Padding(8, 4, 8, 4);
        lblRecommendationBadge.Margin = new Padding(0, 4, 0, 0);
        lblRecommendationBadge.Text = "Kiến nghị: —";
        lblRecommendationBadge.UseMnemonic = false;

        // pnlContent
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Padding = new Padding(16);
        pnlContent.Controls.Add(tblComments);

        // tblComments
        tblComments.Dock = DockStyle.Fill;
        tblComments.ColumnCount = 1;
        tblComments.RowCount = 2;
        tblComments.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tblComments.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        tblComments.Controls.Add(pnlAuthorSection, 0, 0);
        tblComments.Controls.Add(pnlConfidentialSection, 0, 1);

        // pnlAuthorSection
        pnlAuthorSection.Dock = DockStyle.Fill;
        pnlAuthorSection.Padding = new Padding(0, 0, 0, 8);
        pnlAuthorSection.Controls.Add(txtAuthorComments);
        pnlAuthorSection.Controls.Add(lblAuthorHeader);

        // lblAuthorHeader
        lblAuthorHeader.Dock = DockStyle.Top;
        lblAuthorHeader.AutoSize = true;
        lblAuthorHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblAuthorHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblAuthorHeader.Padding = new Padding(0, 0, 0, 6);
        lblAuthorHeader.Text = "1. Nhận xét gửi tác giả:";

        // txtAuthorComments
        txtAuthorComments.Dock = DockStyle.Fill;
        txtAuthorComments.Multiline = true;
        txtAuthorComments.ReadOnly = true;
        txtAuthorComments.ScrollBars = ScrollBars.Vertical;
        txtAuthorComments.BackColor = Color.White;
        txtAuthorComments.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAuthorComments.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlConfidentialSection
        pnlConfidentialSection.Dock = DockStyle.Fill;
        pnlConfidentialSection.Padding = new Padding(0, 6, 0, 0);
        pnlConfidentialSection.Controls.Add(txtConfidentialComments);
        pnlConfidentialSection.Controls.Add(lblConfidentialHeader);

        // lblConfidentialHeader
        lblConfidentialHeader.Dock = DockStyle.Top;
        lblConfidentialHeader.AutoSize = true;
        lblConfidentialHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblConfidentialHeader.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblConfidentialHeader.Padding = new Padding(0, 0, 0, 6);
        lblConfidentialHeader.Text = "2. Nhận xét riêng gửi Ban biên tập:";

        // txtConfidentialComments
        txtConfidentialComments.Dock = DockStyle.Fill;
        txtConfidentialComments.Multiline = true;
        txtConfidentialComments.ReadOnly = true;
        txtConfidentialComments.ScrollBars = ScrollBars.Vertical;
        txtConfidentialComments.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        txtConfidentialComments.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtConfidentialComments.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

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
        ClientSize = new Size(740, 640);
        MinimumSize = new Size(640, 520);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nhận xét chuyên gia phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        Controls.Add(pnlContent);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        tblComments.ResumeLayout(false);
        pnlAuthorSection.ResumeLayout(false);
        pnlAuthorSection.PerformLayout();
        pnlConfidentialSection.ResumeLayout(false);
        pnlConfidentialSection.PerformLayout();
        pnlFooter.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblReviewerMeta;
    private Label lblRecommendationBadge;
    private Panel pnlContent;
    private TableLayoutPanel tblComments;
    private Panel pnlAuthorSection;
    private Label lblAuthorHeader;
    private TextBox txtAuthorComments;
    private Panel pnlConfidentialSection;
    private Label lblConfidentialHeader;
    private TextBox txtConfidentialComments;
    private Panel pnlFooter;
    private Button btnClose;
}
