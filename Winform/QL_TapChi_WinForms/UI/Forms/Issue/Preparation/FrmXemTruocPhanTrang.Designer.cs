using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXemTruocPhanTrang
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
        DataGridViewCellStyle dataGridViewCellStyleHeader = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyleBody = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyleOrder = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyleTitle = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStylePdf = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyleOldRange = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyleNewRange = new DataGridViewCellStyle();
        pnlHeader = new Panel();
        lblDialogSubtitle = new Label();
        lblDialogTitle = new Label();
        pnlControls = new Panel();
        btnMoveDown = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnMoveUp = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnPreview = new QL_TapChi_WinForms.UI.Components.ActionButton();
        numStartPage = new NumericUpDown();
        lblStartPage = new Label();
        pnlGridContainer = new Panel();
        dgvArticles = new DataGridView();
        colOrder = new DataGridViewTextBoxColumn();
        colCode = new DataGridViewTextBoxColumn();
        colTitle = new DataGridViewTextBoxColumn();
        colPdfPages = new DataGridViewTextBoxColumn();
        colOldRange = new DataGridViewTextBoxColumn();
        colNewRange = new DataGridViewTextBoxColumn();
        pnlFooter = new Panel();
        lblStatus = new Label();
        flpFooterActions = new FlowLayoutPanel();
        btnCancel = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnApply = new QL_TapChi_WinForms.UI.Components.ActionButton();
        pnlHeader.SuspendLayout();
        pnlControls.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numStartPage).BeginInit();
        pnlGridContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvArticles).BeginInit();
        pnlFooter.SuspendLayout();
        flpFooterActions.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(240, 249, 255);
        pnlHeader.Controls.Add(lblDialogSubtitle);
        pnlHeader.Controls.Add(lblDialogTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(20, 12, 20, 8);
        pnlHeader.Size = new Size(960, 78);
        pnlHeader.TabIndex = 0;
        // 
        // lblDialogSubtitle
        // 
        lblDialogSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDialogSubtitle.Font = new Font("Segoe UI", 10F);
        lblDialogSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblDialogSubtitle.Location = new Point(20, 42);
        lblDialogSubtitle.Name = "lblDialogSubtitle";
        lblDialogSubtitle.Size = new Size(920, 26);
        lblDialogSubtitle.TabIndex = 1;
        lblDialogSubtitle.Text = "Chỉ xếp khoảng trang trong hồ sơ số, không sửa nội dung PDF; áp dụng xong vẫn cần đối chiếu và Lưu số tạp chí.";
        // 
        // lblDialogTitle
        // 
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(12, 74, 110);
        lblDialogTitle.Location = new Point(20, 12);
        lblDialogTitle.Name = "lblDialogTitle";
        lblDialogTitle.Size = new Size(273, 25);
        lblDialogTitle.TabIndex = 0;
        lblDialogTitle.Text = "Xem trước phân trang tự động";
        // 
        // pnlControls
        // 
        pnlControls.BackColor = Color.White;
        pnlControls.Controls.Add(btnMoveDown);
        pnlControls.Controls.Add(btnMoveUp);
        pnlControls.Controls.Add(btnPreview);
        pnlControls.Controls.Add(numStartPage);
        pnlControls.Controls.Add(lblStartPage);
        pnlControls.Dock = DockStyle.Top;
        pnlControls.Location = new Point(0, 78);
        pnlControls.Name = "pnlControls";
        pnlControls.Padding = new Padding(20, 8, 20, 8);
        pnlControls.Size = new Size(960, 54);
        pnlControls.TabIndex = 1;
        // 
        // btnMoveDown
        // 
        btnMoveDown.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnMoveDown.Location = new Point(525, 8);
        btnMoveDown.Name = "btnMoveDown";
        btnMoveDown.Size = new Size(100, 36);
        btnMoveDown.TabIndex = 4;
        btnMoveDown.Text = "▼ Xuống";
        btnMoveDown.UseConfiguredColors = false;
        btnMoveDown.UseVisualStyleBackColor = true;
        // 
        // btnMoveUp
        // 
        btnMoveUp.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnMoveUp.Location = new Point(415, 8);
        btnMoveUp.Name = "btnMoveUp";
        btnMoveUp.Size = new Size(100, 36);
        btnMoveUp.TabIndex = 3;
        btnMoveUp.Text = "▲ Lên";
        btnMoveUp.UseConfiguredColors = false;
        btnMoveUp.UseVisualStyleBackColor = true;
        // 
        // btnPreview
        // 
        btnPreview.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPreview.Location = new Point(265, 8);
        btnPreview.Name = "btnPreview";
        btnPreview.Size = new Size(130, 36);
        btnPreview.TabIndex = 2;
        btnPreview.Text = "Xem trước";
        btnPreview.UseConfiguredColors = false;
        btnPreview.UseVisualStyleBackColor = true;
        // 
        // numStartPage
        // 
        numStartPage.Font = new Font("Segoe UI", 11F);
        numStartPage.Location = new Point(135, 13);
        numStartPage.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numStartPage.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numStartPage.Name = "numStartPage";
        numStartPage.Size = new Size(110, 27);
        numStartPage.TabIndex = 1;
        numStartPage.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblStartPage
        // 
        lblStartPage.AutoSize = true;
        lblStartPage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStartPage.Location = new Point(20, 16);
        lblStartPage.Name = "lblStartPage";
        lblStartPage.Size = new Size(110, 20);
        lblStartPage.TabIndex = 0;
        lblStartPage.Text = "Trang bắt đầu:";
        // 
        // pnlGridContainer
        // 
        pnlGridContainer.Controls.Add(dgvArticles);
        pnlGridContainer.Dock = DockStyle.Fill;
        pnlGridContainer.Location = new Point(0, 132);
        pnlGridContainer.Name = "pnlGridContainer";
        pnlGridContainer.Padding = new Padding(20, 6, 20, 6);
        pnlGridContainer.Size = new Size(960, 374);
        pnlGridContainer.TabIndex = 2;
        // 
        // dgvArticles
        // 
        dgvArticles.AllowUserToAddRows = false;
        dgvArticles.AllowUserToDeleteRows = false;
        dgvArticles.AllowUserToResizeRows = false;
        dgvArticles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvArticles.BackgroundColor = Color.White;
        dgvArticles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dataGridViewCellStyleHeader.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyleHeader.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyleHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        dataGridViewCellStyleHeader.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyleHeader.Padding = new Padding(6, 8, 6, 8);
        dataGridViewCellStyleHeader.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyleHeader.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyleHeader.WrapMode = DataGridViewTriState.False;
        dgvArticles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyleHeader;
        dgvArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvArticles.Columns.AddRange(new DataGridViewColumn[] { colOrder, colCode, colTitle, colPdfPages, colOldRange, colNewRange });
        dataGridViewCellStyleBody.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyleBody.BackColor = Color.White;
        dataGridViewCellStyleBody.Font = new Font("Segoe UI", 11F);
        dataGridViewCellStyleBody.ForeColor = Color.FromArgb(15, 23, 42);
        dataGridViewCellStyleBody.Padding = new Padding(6, 6, 6, 6);
        dataGridViewCellStyleBody.SelectionBackColor = Color.FromArgb(224, 242, 254);
        dataGridViewCellStyleBody.SelectionForeColor = Color.FromArgb(12, 74, 110);
        dataGridViewCellStyleBody.WrapMode = DataGridViewTriState.False;
        dgvArticles.DefaultCellStyle = dataGridViewCellStyleBody;
        dgvArticles.Dock = DockStyle.Fill;
        dgvArticles.EnableHeadersVisualStyles = false;
        dgvArticles.GridColor = Color.FromArgb(226, 232, 240);
        dgvArticles.Location = new Point(20, 6);
        dgvArticles.MultiSelect = false;
        dgvArticles.Name = "dgvArticles";
        dgvArticles.ReadOnly = true;
        dgvArticles.RowHeadersVisible = false;
        dgvArticles.RowTemplate.Height = 42;
        dgvArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvArticles.Size = new Size(920, 362);
        dgvArticles.TabIndex = 0;
        // 
        // colOrder
        // 
        dataGridViewCellStyleOrder.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colOrder.DefaultCellStyle = dataGridViewCellStyleOrder;
        colOrder.HeaderText = "STT";
        colOrder.Name = "colOrder";
        colOrder.ReadOnly = true;
        colOrder.SortMode = DataGridViewColumnSortMode.NotSortable;
        colOrder.Width = 60;
        // 
        // colCode
        // 
        colCode.HeaderText = "Mã bài";
        colCode.Name = "colCode";
        colCode.ReadOnly = true;
        colCode.SortMode = DataGridViewColumnSortMode.NotSortable;
        colCode.Width = 140;
        // 
        // colTitle
        // 
        colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyleTitle.WrapMode = DataGridViewTriState.True;
        colTitle.DefaultCellStyle = dataGridViewCellStyleTitle;
        colTitle.HeaderText = "Tiêu đề bài báo";
        colTitle.MinimumWidth = 280;
        colTitle.Name = "colTitle";
        colTitle.ReadOnly = true;
        colTitle.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPdfPages
        // 
        dataGridViewCellStylePdf.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colPdfPages.DefaultCellStyle = dataGridViewCellStylePdf;
        colPdfPages.HeaderText = "Số trang PDF";
        colPdfPages.Name = "colPdfPages";
        colPdfPages.ReadOnly = true;
        colPdfPages.SortMode = DataGridViewColumnSortMode.NotSortable;
        colPdfPages.Width = 120;
        // 
        // colOldRange
        // 
        dataGridViewCellStyleOldRange.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colOldRange.DefaultCellStyle = dataGridViewCellStyleOldRange;
        colOldRange.HeaderText = "Trang hiện tại";
        colOldRange.Name = "colOldRange";
        colOldRange.ReadOnly = true;
        colOldRange.SortMode = DataGridViewColumnSortMode.NotSortable;
        colOldRange.Width = 130;
        // 
        // colNewRange
        // 
        dataGridViewCellStyleNewRange.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colNewRange.DefaultCellStyle = dataGridViewCellStyleNewRange;
        colNewRange.HeaderText = "Trang dự kiến";
        colNewRange.Name = "colNewRange";
        colNewRange.ReadOnly = true;
        colNewRange.SortMode = DataGridViewColumnSortMode.NotSortable;
        colNewRange.Width = 130;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
        pnlFooter.Controls.Add(lblStatus);
        pnlFooter.Controls.Add(flpFooterActions);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 506);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(20, 12, 20, 12);
        pnlFooter.Size = new Size(960, 64);
        pnlFooter.TabIndex = 3;
        // 
        // lblStatus
        // 
        lblStatus.AutoEllipsis = true;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Font = new Font("Segoe UI", 11F);
        lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblStatus.Location = new Point(20, 12);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(635, 40);
        lblStatus.TabIndex = 0;
        lblStatus.Text = "Nhấn 'Xem trước' để hệ thống đọc file PDF và tự động tính toán khoảng trang.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // flpFooterActions
        // 
        flpFooterActions.AutoSize = true;
        flpFooterActions.Controls.Add(btnCancel);
        flpFooterActions.Controls.Add(btnApply);
        flpFooterActions.Dock = DockStyle.Right;
        flpFooterActions.FlowDirection = FlowDirection.RightToLeft;
        flpFooterActions.Location = new Point(655, 12);
        flpFooterActions.Name = "flpFooterActions";
        flpFooterActions.Size = new Size(285, 40);
        flpFooterActions.TabIndex = 1;
        flpFooterActions.WrapContents = false;
        // 
        // btnCancel
        // 
        btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCancel.Location = new Point(175, 0);
        btnCancel.Margin = new Padding(10, 0, 0, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 40);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Hủy";
        btnCancel.UseConfiguredColors = false;
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // btnApply
        // 
        btnApply.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnApply.Location = new Point(0, 0);
        btnApply.Margin = new Padding(0);
        btnApply.Name = "btnApply";
        btnApply.Size = new Size(165, 40);
        btnApply.TabIndex = 0;
        btnApply.Text = "Áp dụng phân trang";
        btnApply.UseConfiguredColors = false;
        btnApply.UseVisualStyleBackColor = true;
        // 
        // FrmXemTruocPhanTrang
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(960, 570);
        Controls.Add(pnlGridContainer);
        Controls.Add(pnlFooter);
        Controls.Add(pnlControls);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 11F);
        MinimumSize = new Size(880, 560);
        Name = "FrmXemTruocPhanTrang";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xem trước phân trang tự động";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlControls.ResumeLayout(false);
        pnlControls.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numStartPage).EndInit();
        pnlGridContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvArticles).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblDialogTitle;
    private Label lblDialogSubtitle;
    private Panel pnlControls;
    private Label lblStartPage;
    private NumericUpDown numStartPage;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnPreview;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnMoveUp;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnMoveDown;
    private Panel pnlGridContainer;
    private DataGridView dgvArticles;
    private DataGridViewTextBoxColumn colOrder;
    private DataGridViewTextBoxColumn colCode;
    private DataGridViewTextBoxColumn colTitle;
    private DataGridViewTextBoxColumn colPdfPages;
    private DataGridViewTextBoxColumn colOldRange;
    private DataGridViewTextBoxColumn colNewRange;
    private Panel pnlFooter;
    private Label lblStatus;
    private FlowLayoutPanel flpFooterActions;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnApply;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnCancel;
}
