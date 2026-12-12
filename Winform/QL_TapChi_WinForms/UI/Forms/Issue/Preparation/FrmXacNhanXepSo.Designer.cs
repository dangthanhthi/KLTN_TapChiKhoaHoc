using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanXepSo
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
        flpHeaderBadges = new FlowLayoutPanel();
        lblActionBadge = new Label();
        lblDialogTitle = new Label();

        pnlBody = new Panel();
        pnlScroll = new Panel();

        pnlIssueCard = new Panel();
        lblIssueStatus = new Label();
        lblIssueMeta = new Label();
        lblIssueTitle = new Label();

        pnlSummaryCard = new Panel();
        lblSummaryTitle = new Label();
        tblMeta = new TableLayoutPanel();
        lblMetaArticleCountTitle = new Label();
        lblMetaArticleCountValue = new Label();
        lblMetaPageRangeTitle = new Label();
        lblMetaPageRangeValue = new Label();
        lblMetaProofCheckTitle = new Label();
        lblMetaProofCheckValue = new Label();
        lblMetaChangesTitle = new Label();
        lblMetaChangesValue = new Label();

        lblArticlesListTitle = new Label();
        dgvDraftArticles = new DataGridView();
        dgvDraftArticles.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colArtCode = new DataGridViewTextBoxColumn();
        colArtTitle = new DataGridViewTextBoxColumn();
        colArtPages = new DataGridViewTextBoxColumn();
        colArtDoi = new DataGridViewTextBoxColumn();
        colArtChange = new DataGridViewTextBoxColumn();

        lblNoteTitle = new Label();
        txtNote = new TextBox();

        pnlNoticeCard = new Panel();
        lblNotice = new Label();

        pnlFooter = new Panel();
        flpButtons = new FlowLayoutPanel();
        btnConfirm = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCancelAction = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        flpHeaderBadges.SuspendLayout();
        pnlBody.SuspendLayout();
        pnlScroll.SuspendLayout();
        pnlIssueCard.SuspendLayout();
        pnlSummaryCard.SuspendLayout();
        tblMeta.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDraftArticles).BeginInit();
        pnlNoticeCard.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpButtons.SuspendLayout();
        SuspendLayout();

        // ==========================================
        // pnlHeader
        // ==========================================
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 14, 20, 12);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Controls.Add(lblDialogTitle);

        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Padding = new Padding(0, 0, 0, 6);
        lblDialogTitle.Text = "Xác nhận lưu hồ sơ xếp số & phân trang";
        lblDialogTitle.UseMnemonic = false;

        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.Controls.Add(lblActionBadge);

        lblActionBadge.AutoSize = true;
        lblActionBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblActionBadge.BackColor = System.Drawing.Color.Transparent;
        lblActionBadge.Padding = new Padding(8, 3, 8, 3);
        lblActionBadge.Margin = new Padding(0);
        lblActionBadge.Text = "LƯU HỒ SƠ XẾP SỐ";
        lblActionBadge.UseMnemonic = false;

        // ==========================================
        // pnlBody
        // ==========================================
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.BackColor = Color.FromArgb(243, 248, 253);
        pnlBody.Padding = new Padding(20, 12, 20, 10);
        pnlBody.Controls.Add(pnlScroll);

        pnlScroll.Dock = DockStyle.Fill;
        pnlScroll.AutoScroll = true;
        pnlScroll.Controls.Add(pnlNoticeCard);
        pnlScroll.Controls.Add(pnlSummaryCard);
        pnlScroll.Controls.Add(pnlIssueCard);

        // pnlIssueCard
        pnlIssueCard.Dock = DockStyle.Top;
        pnlIssueCard.AutoSize = true;
        pnlIssueCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlIssueCard.BackColor = Color.White;
        pnlIssueCard.Padding = new Padding(14);
        pnlIssueCard.Margin = new Padding(0, 0, 0, 10);
        pnlIssueCard.Controls.Add(lblIssueStatus);
        pnlIssueCard.Controls.Add(lblIssueMeta);
        pnlIssueCard.Controls.Add(lblIssueTitle);

        lblIssueTitle.Dock = DockStyle.Top;
        lblIssueTitle.AutoSize = true;
        lblIssueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblIssueTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblIssueTitle.Padding = new Padding(0, 0, 0, 4);
        lblIssueTitle.Text = "Số tạp chí: —";
        lblIssueTitle.UseMnemonic = false;

        lblIssueMeta.Dock = DockStyle.Top;
        lblIssueMeta.AutoSize = true;
        lblIssueMeta.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblIssueMeta.ForeColor = Color.FromArgb(71, 85, 105);
        lblIssueMeta.Padding = new Padding(0, 0, 0, 4);
        lblIssueMeta.Text = "Tập / Số / Năm: —";
        lblIssueMeta.UseMnemonic = false;

        lblIssueStatus.Dock = DockStyle.Top;
        lblIssueStatus.AutoSize = true;
        lblIssueStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblIssueStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblIssueStatus.Text = "Trạng thái số: —";
        lblIssueStatus.UseMnemonic = false;

        // pnlSummaryCard
        pnlSummaryCard.Dock = DockStyle.Top;
        pnlSummaryCard.AutoSize = true;
        pnlSummaryCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlSummaryCard.BackColor = Color.White;
        pnlSummaryCard.Padding = new Padding(14);
        pnlSummaryCard.Margin = new Padding(0, 10, 0, 10);
        pnlSummaryCard.Controls.Add(txtNote);
        pnlSummaryCard.Controls.Add(lblNoteTitle);
        pnlSummaryCard.Controls.Add(dgvDraftArticles);
        pnlSummaryCard.Controls.Add(lblArticlesListTitle);
        pnlSummaryCard.Controls.Add(tblMeta);
        pnlSummaryCard.Controls.Add(lblSummaryTitle);

        lblSummaryTitle.Dock = DockStyle.Top;
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSummaryTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblSummaryTitle.Padding = new Padding(0, 0, 0, 8);
        lblSummaryTitle.Text = "Thông tin thành phần số báo:";
        lblSummaryTitle.UseMnemonic = false;

        // tblMeta
        tblMeta.Dock = DockStyle.Top;
        tblMeta.AutoSize = true;
        tblMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblMeta.ColumnCount = 2;
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblMeta.RowCount = 4;
        tblMeta.RowStyles.Add(new RowStyle());
        tblMeta.RowStyles.Add(new RowStyle());
        tblMeta.RowStyles.Add(new RowStyle());
        tblMeta.RowStyles.Add(new RowStyle());
        tblMeta.Controls.Add(lblMetaArticleCountTitle, 0, 0);
        tblMeta.Controls.Add(lblMetaArticleCountValue, 1, 0);
        tblMeta.Controls.Add(lblMetaPageRangeTitle, 0, 1);
        tblMeta.Controls.Add(lblMetaPageRangeValue, 1, 1);
        tblMeta.Controls.Add(lblMetaProofCheckTitle, 0, 2);
        tblMeta.Controls.Add(lblMetaProofCheckValue, 1, 2);
        tblMeta.Controls.Add(lblMetaChangesTitle, 0, 3);
        tblMeta.Controls.Add(lblMetaChangesValue, 1, 3);
        tblMeta.Margin = new Padding(0, 0, 0, 8);

        lblMetaArticleCountTitle.Dock = DockStyle.Top;
        lblMetaArticleCountTitle.AutoSize = true;
        lblMetaArticleCountTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaArticleCountTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblMetaArticleCountTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaArticleCountTitle.Text = "Số lượng bài trong số:";
        lblMetaArticleCountTitle.UseMnemonic = false;

        lblMetaArticleCountValue.Dock = DockStyle.Top;
        lblMetaArticleCountValue.AutoSize = true;
        lblMetaArticleCountValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaArticleCountValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaArticleCountValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaArticleCountValue.Text = "0 bài";
        lblMetaArticleCountValue.UseMnemonic = false;

        lblMetaPageRangeTitle.Dock = DockStyle.Top;
        lblMetaPageRangeTitle.AutoSize = true;
        lblMetaPageRangeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaPageRangeTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblMetaPageRangeTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaPageRangeTitle.Text = "Khoảng trang số báo:";
        lblMetaPageRangeTitle.UseMnemonic = false;

        lblMetaPageRangeValue.Dock = DockStyle.Top;
        lblMetaPageRangeValue.AutoSize = true;
        lblMetaPageRangeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaPageRangeValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaPageRangeValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaPageRangeValue.Text = "—";
        lblMetaPageRangeValue.UseMnemonic = false;

        lblMetaProofCheckTitle.Dock = DockStyle.Top;
        lblMetaProofCheckTitle.AutoSize = true;
        lblMetaProofCheckTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaProofCheckTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblMetaProofCheckTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaProofCheckTitle.Text = "Đối chiếu PDF & Tác giả:";
        lblMetaProofCheckTitle.UseMnemonic = false;

        lblMetaProofCheckValue.Dock = DockStyle.Top;
        lblMetaProofCheckValue.AutoSize = true;
        lblMetaProofCheckValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaProofCheckValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaProofCheckValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaProofCheckValue.Text = "—";
        lblMetaProofCheckValue.UseMnemonic = false;

        lblMetaChangesTitle.Dock = DockStyle.Top;
        lblMetaChangesTitle.AutoSize = true;
        lblMetaChangesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaChangesTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblMetaChangesTitle.Padding = new Padding(0, 2, 4, 3);
        lblMetaChangesTitle.Text = "Thay đổi danh sách bài:";
        lblMetaChangesTitle.UseMnemonic = false;

        lblMetaChangesValue.Dock = DockStyle.Top;
        lblMetaChangesValue.AutoSize = true;
        lblMetaChangesValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaChangesValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaChangesValue.Padding = new Padding(0, 2, 0, 3);
        lblMetaChangesValue.Text = "Không có thay đổi";
        lblMetaChangesValue.UseMnemonic = false;

        // lblArticlesListTitle
        lblArticlesListTitle.Dock = DockStyle.Top;
        lblArticlesListTitle.AutoSize = true;
        lblArticlesListTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblArticlesListTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblArticlesListTitle.Padding = new Padding(0, 8, 0, 4);
        lblArticlesListTitle.Text = "Danh sách bài, trang và DOI:";
        lblArticlesListTitle.UseMnemonic = false;

        // dgvDraftArticles
        dgvDraftArticles.Dock = DockStyle.Top;
        dgvDraftArticles.Height = 160;
        dgvDraftArticles.BackgroundColor = Color.White;
        dgvDraftArticles.BorderStyle = BorderStyle.FixedSingle;
        dgvDraftArticles.AllowUserToAddRows = false;
        dgvDraftArticles.AllowUserToDeleteRows = false;
        dgvDraftArticles.ReadOnly = true;
        dgvDraftArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDraftArticles.MultiSelect = false;
        dgvDraftArticles.Columns.AddRange(new DataGridViewColumn[] {
            colArtCode, colArtTitle, colArtPages, colArtDoi, colArtChange
        });

        colArtCode.Name = "colArtCode";
        colArtCode.HeaderText = "Mã bài";
        colArtCode.Width = 95;

        colArtTitle.Name = "colArtTitle";
        colArtTitle.HeaderText = "Tiêu đề";
        colArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colArtPages.Name = "colArtPages";
        colArtPages.HeaderText = "Khoảng trang";
        colArtPages.Width = 110;

        colArtDoi.Name = "colArtDoi";
        colArtDoi.HeaderText = "Mã DOI & Trạng thái";
        colArtDoi.Width = 150;

        colArtChange.Name = "colArtChange";
        colArtChange.HeaderText = "Thay đổi";
        colArtChange.Width = 100;

        // lblNoteTitle
        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblNoteTitle.Padding = new Padding(0, 8, 0, 3);
        lblNoteTitle.Text = "Ghi chú nội bộ Biên tập viên:";
        lblNoteTitle.UseMnemonic = false;

        // txtNote
        txtNote.Dock = DockStyle.Top;
        txtNote.Height = 56;
        txtNote.Multiline = true;
        txtNote.ReadOnly = true;
        txtNote.ScrollBars = ScrollBars.Vertical;
        txtNote.BackColor = Color.FromArgb(248, 250, 252);
        txtNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtNote.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlNoticeCard
        pnlNoticeCard.Dock = DockStyle.Top;
        pnlNoticeCard.AutoSize = true;
        pnlNoticeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeCard.BackColor = Color.FromArgb(241, 245, 249);
        pnlNoticeCard.Padding = new Padding(12);
        pnlNoticeCard.Margin = new Padding(0, 10, 0, 10);
        pnlNoticeCard.Controls.Add(lblNotice);

        lblNotice.Dock = DockStyle.Top;
        lblNotice.AutoSize = true;
        lblNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNotice.ForeColor = Color.FromArgb(71, 85, 105);
        lblNotice.Text = "Lưu ý:";
        lblNotice.UseMnemonic = false;

        // ==========================================
        // pnlFooter
        // ==========================================
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(20, 10, 20, 10);
        pnlFooter.Controls.Add(flpButtons);

        flpButtons.Dock = DockStyle.Right;
        flpButtons.AutoSize = true;
        flpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpButtons.FlowDirection = FlowDirection.RightToLeft;
        flpButtons.Controls.Add(btnConfirm);
        flpButtons.Controls.Add(btnCancelAction);

        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Xác nhận lưu nháp";
        btnConfirm.DialogResult = DialogResult.OK;
        btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.BackColor = Color.FromArgb(29, 161, 242);
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Padding = new Padding(16, 4, 16, 4);
        btnConfirm.Margin = new Padding(8, 0, 0, 0);
        btnConfirm.Height = 36;
        btnConfirm.AutoSize = true;
        btnConfirm.Cursor = Cursors.Hand;
        btnConfirm.UseVisualStyleBackColor = false;

        btnCancelAction.Name = "btnCancelAction";
        btnCancelAction.Text = "Hủy bỏ";
        btnCancelAction.DialogResult = DialogResult.Cancel;
        btnCancelAction.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCancelAction.FlatStyle = FlatStyle.Flat;
        btnCancelAction.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancelAction.BackColor = Color.White;
        btnCancelAction.ForeColor = Color.FromArgb(71, 85, 105);
        btnCancelAction.Padding = new Padding(14, 4, 14, 4);
        btnCancelAction.Margin = new Padding(0);
        btnCancelAction.Height = 36;
        btnCancelAction.AutoSize = true;
        btnCancelAction.Cursor = Cursors.Hand;
        btnCancelAction.UseVisualStyleBackColor = false;

        // Form setup
        AcceptButton = btnConfirm;
        CancelButton = btnCancelAction;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(760, 620);
        MinimumSize = new Size(680, 520);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận lưu hồ sơ xếp số";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        pnlIssueCard.ResumeLayout(false);
        pnlIssueCard.PerformLayout();
        pnlSummaryCard.ResumeLayout(false);
        pnlSummaryCard.PerformLayout();
        tblMeta.ResumeLayout(false);
        tblMeta.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDraftArticles).EndInit();
        pnlNoticeCard.ResumeLayout(false);
        pnlNoticeCard.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpButtons.ResumeLayout(false);
        flpButtons.PerformLayout();
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblActionBadge;

    private Panel pnlBody;
    private Panel pnlScroll;

    private Panel pnlIssueCard;
    private Label lblIssueTitle;
    private Label lblIssueMeta;
    private Label lblIssueStatus;

    private Panel pnlSummaryCard;
    private Label lblSummaryTitle;
    private TableLayoutPanel tblMeta;
    private Label lblMetaArticleCountTitle;
    private Label lblMetaArticleCountValue;
    private Label lblMetaPageRangeTitle;
    private Label lblMetaPageRangeValue;
    private Label lblMetaProofCheckTitle;
    private Label lblMetaProofCheckValue;
    private Label lblMetaChangesTitle;
    private Label lblMetaChangesValue;

    private Label lblArticlesListTitle;
    private DataGridView dgvDraftArticles;
    private DataGridViewTextBoxColumn colArtCode;
    private DataGridViewTextBoxColumn colArtTitle;
    private DataGridViewTextBoxColumn colArtPages;
    private DataGridViewTextBoxColumn colArtDoi;
    private DataGridViewTextBoxColumn colArtChange;

    private Label lblNoteTitle;
    private TextBox txtNote;

    private Panel pnlNoticeCard;
    private Label lblNotice;

    private Panel pnlFooter;
    private FlowLayoutPanel flpButtons;
    private Button btnConfirm;
    private Button btnCancelAction;
}
