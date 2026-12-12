using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcIntakeListView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DetachEvents();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            pnlHeaderTitles = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            btnReceiveArticle = new ModernButton();
            pnlToolbar = new Panel();
            pnlAdvancedFilters = new FlowLayoutPanel();
            pnlFilterRow1 = new FlowLayoutPanel();
            lblCategory = new Label();
            cboCategory = new ContentComboBox();
            lblReceivedPeriod = new Label();
            cboReceivedPeriod = new ContentComboBox();
            pnlCustomDateRange = new FlowLayoutPanel();
            lblReceivedDate = new Label();
            dtpReceivedFrom = new DateTimePicker();
            lblTo = new Label();
            dtpReceivedTo = new DateTimePicker();
            tlpSearchRow = new TableLayoutPanel();
            txtSearch = new TextBox();
            btnSearch = new ModernButton();
            btnMoreFilters = new ModernButton();
            btnClearFilters = new ModernButton();
            pnlGroups = new Panel();
            tlpGroups = new TableLayoutPanel();
            flpGroups = new FlowLayoutPanel();
            btnNeedsAction = new ModernButton();
            btnWaitingAuthor = new ModernButton();
            btnOpenDossier = new ModernButton();
            pnlStatusBanners = new Panel();
            pnlError = new Panel();
            btnRetry = new ModernButton();
            lblError = new Label();
            pnlLoading = new Panel();
            lblLoading = new Label();
            pnlGridContainer = new Panel();
            dgvArticles = new DataGridView();
            colArticleCode = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colField = new DataGridViewTextBoxColumn();
            colReceivedAt = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colNextAction = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            ctxGrid = new JournalContextMenu(components);
            tsmiOpen = new ToolStripMenuItem();
            tsmiCopyCode = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            tsmiSortBy = new ToolStripMenuItem();
            tsmiSortReceivedAt = new ToolStripMenuItem();
            tsmiSortArticleCode = new ToolStripMenuItem();
            tsmiSortTitle = new ToolStripMenuItem();
            tsmiSortAuthor = new ToolStripMenuItem();
            tsmiSortField = new ToolStripMenuItem();
            tsmiSortStatus = new ToolStripMenuItem();
            tsmiSortNextAction = new ToolStripMenuItem();
            pnlFooter = new Panel();
            tlpFooter = new TableLayoutPanel();
            lblFooterHint = new Label();
            lblCount = new Label();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            pnlHeaderTitles.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlAdvancedFilters.SuspendLayout();
            pnlFilterRow1.SuspendLayout();
            pnlCustomDateRange.SuspendLayout();
            tlpSearchRow.SuspendLayout();
            pnlGroups.SuspendLayout();
            tlpGroups.SuspendLayout();
            flpGroups.SuspendLayout();
            pnlStatusBanners.SuspendLayout();
            pnlError.SuspendLayout();
            pnlLoading.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticles).BeginInit();
            ctxGrid.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 9, 18, 6);
            pnlHeader.Size = new Size(962, 39);
            pnlHeader.TabIndex = 0;
            // 
            // tlpHeader
            // 
            tlpHeader.ColumnCount = 2;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle());
            tlpHeader.Controls.Add(pnlHeaderTitles, 0, 0);
            tlpHeader.Controls.Add(btnReceiveArticle, 1, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(18, 9);
            tlpHeader.Margin = new Padding(3, 2, 3, 2);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeader.Size = new Size(926, 24);
            tlpHeader.TabIndex = 0;
            // 
            // pnlHeaderTitles
            // 
            pnlHeaderTitles.Controls.Add(lblHeaderTitle);
            pnlHeaderTitles.Controls.Add(lblHeaderSubtitle);
            pnlHeaderTitles.Dock = DockStyle.Fill;
            pnlHeaderTitles.Location = new Point(0, 0);
            pnlHeaderTitles.Margin = new Padding(0);
            pnlHeaderTitles.Name = "pnlHeaderTitles";
            pnlHeaderTitles.Size = new Size(809, 24);
            pnlHeaderTitles.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoEllipsis = true;
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblHeaderTitle.Location = new Point(0, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(809, 24);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Bản thảo và Sơ duyệt";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblHeaderTitle.UseMnemonic = false;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoEllipsis = true;
            lblHeaderSubtitle.Dock = DockStyle.Top;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9.25F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(0, 0);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(809, 0);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            lblHeaderSubtitle.UseMnemonic = false;
            lblHeaderSubtitle.Visible = false;
            // 
            // btnReceiveArticle
            // 
            btnReceiveArticle.Anchor = AnchorStyles.Right;
            btnReceiveArticle.AutoSize = true;
            btnReceiveArticle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReceiveArticle.BackColor = Color.FromArgb(29, 161, 242);
            btnReceiveArticle.BorderColor = Color.Transparent;
            btnReceiveArticle.BorderRadius = 6;
            btnReceiveArticle.Enabled = false;
            btnReceiveArticle.FlatStyle = FlatStyle.Flat;
            btnReceiveArticle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnReceiveArticle.ForeColor = Color.White;
            btnReceiveArticle.HoverColor = Color.FromArgb(13, 141, 220);
            btnReceiveArticle.Location = new Point(809, 0);
            btnReceiveArticle.Margin = new Padding(0);
            btnReceiveArticle.Name = "btnReceiveArticle";
            btnReceiveArticle.NormalColor = Color.FromArgb(29, 161, 242);
            btnReceiveArticle.PressedColor = Color.FromArgb(58, 100, 151);
            btnReceiveArticle.Size = new Size(117, 24);
            btnReceiveArticle.TabIndex = 1;
            btnReceiveArticle.TabStop = false;
            btnReceiveArticle.Text = "Tiếp nhận bài";
            btnReceiveArticle.UseConfiguredColors = false;
            btnReceiveArticle.UseVisualStyleBackColor = false;
            btnReceiveArticle.Visible = false;
            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSize = true;
            pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(pnlAdvancedFilters);
            pnlToolbar.Controls.Add(tlpSearchRow);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 75);
            pnlToolbar.Margin = new Padding(3, 2, 3, 2);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(18, 0, 18, 6);
            pnlToolbar.Size = new Size(962, 106);
            pnlToolbar.TabIndex = 1;
            // 
            // pnlAdvancedFilters
            // 
            pnlAdvancedFilters.AutoSize = true;
            pnlAdvancedFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAdvancedFilters.BackColor = Color.FromArgb(248, 250, 252);
            pnlAdvancedFilters.Controls.Add(pnlFilterRow1);
            pnlAdvancedFilters.Controls.Add(pnlCustomDateRange);
            pnlAdvancedFilters.Dock = DockStyle.Top;
            pnlAdvancedFilters.FlowDirection = FlowDirection.TopDown;
            pnlAdvancedFilters.Location = new Point(18, 27);
            pnlAdvancedFilters.Margin = new Padding(0);
            pnlAdvancedFilters.Name = "pnlAdvancedFilters";
            pnlAdvancedFilters.Padding = new Padding(9, 6, 9, 6);
            pnlAdvancedFilters.Size = new Size(926, 73);
            pnlAdvancedFilters.TabIndex = 1;
            pnlAdvancedFilters.Visible = false;
            pnlAdvancedFilters.WrapContents = false;
            // 
            // pnlFilterRow1
            // 
            pnlFilterRow1.AutoSize = true;
            pnlFilterRow1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFilterRow1.Controls.Add(lblCategory);
            pnlFilterRow1.Controls.Add(cboCategory);
            pnlFilterRow1.Controls.Add(lblReceivedPeriod);
            pnlFilterRow1.Controls.Add(cboReceivedPeriod);
            pnlFilterRow1.Location = new Point(9, 6);
            pnlFilterRow1.Margin = new Padding(0);
            pnlFilterRow1.Name = "pnlFilterRow1";
            pnlFilterRow1.Size = new Size(552, 29);
            pnlFilterRow1.TabIndex = 0;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.25F);
            lblCategory.ForeColor = Color.FromArgb(61, 74, 87);
            lblCategory.Location = new Point(0, 4);
            lblCategory.Margin = new Padding(0, 4, 5, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(93, 17);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Chuyên ngành:";
            lblCategory.TextAlign = ContentAlignment.MiddleLeft;
            lblCategory.UseMnemonic = false;
            // 
            // cboCategory
            // 
            cboCategory.AccessibleDescription = "";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 9.5F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(98, 2);
            cboCategory.Margin = new Padding(0, 2, 14, 2);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(202, 25);
            cboCategory.TabIndex = 1;
            // 
            // lblReceivedPeriod
            // 
            lblReceivedPeriod.AutoSize = true;
            lblReceivedPeriod.Font = new Font("Segoe UI", 9.25F);
            lblReceivedPeriod.ForeColor = Color.FromArgb(61, 74, 87);
            lblReceivedPeriod.Location = new Point(314, 4);
            lblReceivedPeriod.Margin = new Padding(0, 4, 5, 0);
            lblReceivedPeriod.Name = "lblReceivedPeriod";
            lblReceivedPeriod.Size = new Size(74, 17);
            lblReceivedPeriod.TabIndex = 2;
            lblReceivedPeriod.Text = "Ngày nhận:";
            lblReceivedPeriod.TextAlign = ContentAlignment.MiddleLeft;
            lblReceivedPeriod.UseMnemonic = false;
            // 
            // cboReceivedPeriod
            // 
            cboReceivedPeriod.AccessibleDescription = "";
            cboReceivedPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReceivedPeriod.Font = new Font("Segoe UI", 9.5F);
            cboReceivedPeriod.FormattingEnabled = true;
            cboReceivedPeriod.Items.AddRange(new object[] { "Tất cả thời gian", "Khoảng ngày" });
            cboReceivedPeriod.Location = new Point(393, 2);
            cboReceivedPeriod.Margin = new Padding(0, 2, 14, 2);
            cboReceivedPeriod.Name = "cboReceivedPeriod";
            cboReceivedPeriod.Size = new Size(145, 25);
            cboReceivedPeriod.TabIndex = 3;
            // 
            // pnlCustomDateRange
            // 
            pnlCustomDateRange.AutoSize = true;
            pnlCustomDateRange.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlCustomDateRange.Controls.Add(lblReceivedDate);
            pnlCustomDateRange.Controls.Add(dtpReceivedFrom);
            pnlCustomDateRange.Controls.Add(lblTo);
            pnlCustomDateRange.Controls.Add(dtpReceivedTo);
            pnlCustomDateRange.Location = new Point(9, 39);
            pnlCustomDateRange.Margin = new Padding(0, 4, 0, 0);
            pnlCustomDateRange.Name = "pnlCustomDateRange";
            pnlCustomDateRange.Size = new Size(431, 28);
            pnlCustomDateRange.TabIndex = 1;
            pnlCustomDateRange.Visible = false;
            // 
            // lblReceivedDate
            // 
            lblReceivedDate.AutoSize = true;
            lblReceivedDate.Font = new Font("Segoe UI", 9.25F);
            lblReceivedDate.ForeColor = Color.FromArgb(61, 74, 87);
            lblReceivedDate.Location = new Point(0, 4);
            lblReceivedDate.Margin = new Padding(0, 4, 5, 0);
            lblReceivedDate.Name = "lblReceivedDate";
            lblReceivedDate.Size = new Size(58, 17);
            lblReceivedDate.TabIndex = 0;
            lblReceivedDate.Text = "Từ ngày:";
            lblReceivedDate.TextAlign = ContentAlignment.MiddleLeft;
            lblReceivedDate.UseMnemonic = false;
            // 
            // dtpReceivedFrom
            // 
            dtpReceivedFrom.CustomFormat = "dd/MM/yyyy";
            dtpReceivedFrom.Font = new Font("Segoe UI", 9.5F);
            dtpReceivedFrom.Format = DateTimePickerFormat.Custom;
            dtpReceivedFrom.Location = new Point(63, 2);
            dtpReceivedFrom.Margin = new Padding(0, 2, 14, 2);
            dtpReceivedFrom.Name = "dtpReceivedFrom";
            dtpReceivedFrom.Size = new Size(158, 24);
            dtpReceivedFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9.25F);
            lblTo.ForeColor = Color.FromArgb(61, 74, 87);
            lblTo.Location = new Point(235, 4);
            lblTo.Margin = new Padding(0, 4, 5, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(33, 17);
            lblTo.TabIndex = 2;
            lblTo.Text = "đến:";
            lblTo.TextAlign = ContentAlignment.MiddleLeft;
            lblTo.UseMnemonic = false;
            // 
            // dtpReceivedTo
            // 
            dtpReceivedTo.CustomFormat = "dd/MM/yyyy";
            dtpReceivedTo.Font = new Font("Segoe UI", 9.5F);
            dtpReceivedTo.Format = DateTimePickerFormat.Custom;
            dtpReceivedTo.Location = new Point(273, 2);
            dtpReceivedTo.Margin = new Padding(0, 2, 0, 2);
            dtpReceivedTo.Name = "dtpReceivedTo";
            dtpReceivedTo.Size = new Size(158, 24);
            dtpReceivedTo.TabIndex = 3;
            // 
            // tlpSearchRow
            // 
            tlpSearchRow.ColumnCount = 4;
            tlpSearchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearchRow.ColumnStyles.Add(new ColumnStyle());
            tlpSearchRow.ColumnStyles.Add(new ColumnStyle());
            tlpSearchRow.ColumnStyles.Add(new ColumnStyle());
            tlpSearchRow.Controls.Add(txtSearch, 0, 0);
            tlpSearchRow.Controls.Add(btnSearch, 1, 0);
            tlpSearchRow.Controls.Add(btnMoreFilters, 2, 0);
            tlpSearchRow.Controls.Add(btnClearFilters, 3, 0);
            tlpSearchRow.Dock = DockStyle.Top;
            tlpSearchRow.Location = new Point(18, 0);
            tlpSearchRow.Margin = new Padding(3, 2, 3, 2);
            tlpSearchRow.Name = "tlpSearchRow";
            tlpSearchRow.RowCount = 1;
            tlpSearchRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearchRow.Size = new Size(926, 27);
            tlpSearchRow.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(0, 2);
            txtSearch.Margin = new Padding(0, 2, 7, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo mã bài, tiêu đề hoặc tác giả...";
            txtSearch.Size = new Size(665, 25);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Right;
            btnSearch.AutoSize = true;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.BackColor = Color.FromArgb(243, 248, 253);
            btnSearch.BorderColor = Color.FromArgb(201, 223, 244);
            btnSearch.BorderRadius = 5;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(22, 32, 43);
            btnSearch.HoverColor = Color.FromArgb(228, 239, 250);
            btnSearch.Location = new Point(672, 0);
            btnSearch.Margin = new Padding(0, 0, 7, 0);
            btnSearch.Name = "btnSearch";
            btnSearch.NormalColor = Color.FromArgb(243, 248, 253);
            btnSearch.Padding = new Padding(10, 3, 10, 3);
            btnSearch.PressedColor = Color.FromArgb(201, 223, 244);
            btnSearch.Size = new Size(80, 27);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm";
            btnSearch.UseConfiguredColors = false;
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnMoreFilters
            // 
            btnMoreFilters.Anchor = AnchorStyles.Right;
            btnMoreFilters.AutoSize = true;
            btnMoreFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnMoreFilters.BackColor = Color.White;
            btnMoreFilters.BorderColor = Color.FromArgb(225, 233, 241);
            btnMoreFilters.BorderRadius = 5;
            btnMoreFilters.Cursor = Cursors.Hand;
            btnMoreFilters.FlatStyle = FlatStyle.Flat;
            btnMoreFilters.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMoreFilters.ForeColor = Color.FromArgb(61, 74, 87);
            btnMoreFilters.HoverColor = Color.FromArgb(243, 248, 253);
            btnMoreFilters.Location = new Point(759, 0);
            btnMoreFilters.Margin = new Padding(0, 0, 7, 0);
            btnMoreFilters.Name = "btnMoreFilters";
            btnMoreFilters.NormalColor = Color.White;
            btnMoreFilters.Padding = new Padding(10, 3, 10, 3);
            btnMoreFilters.PressedColor = Color.FromArgb(228, 239, 250);
            btnMoreFilters.Size = new Size(80, 27);
            btnMoreFilters.TabIndex = 2;
            btnMoreFilters.Text = "Bộ lọc";
            btnMoreFilters.UseConfiguredColors = false;
            btnMoreFilters.UseVisualStyleBackColor = false;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Anchor = AnchorStyles.Right;
            btnClearFilters.AutoSize = true;
            btnClearFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClearFilters.BackColor = Color.White;
            btnClearFilters.BorderColor = Color.FromArgb(225, 233, 241);
            btnClearFilters.BorderRadius = 5;
            btnClearFilters.Cursor = Cursors.Hand;
            btnClearFilters.Enabled = false;
            btnClearFilters.FlatStyle = FlatStyle.Flat;
            btnClearFilters.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearFilters.ForeColor = Color.FromArgb(107, 118, 132);
            btnClearFilters.HoverColor = Color.FromArgb(243, 248, 253);
            btnClearFilters.Location = new Point(846, 0);
            btnClearFilters.Margin = new Padding(0);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.NormalColor = Color.White;
            btnClearFilters.Padding = new Padding(10, 3, 10, 3);
            btnClearFilters.PressedColor = Color.FromArgb(228, 239, 250);
            btnClearFilters.Size = new Size(80, 27);
            btnClearFilters.TabIndex = 3;
            btnClearFilters.Text = "Bỏ lọc";
            btnClearFilters.UseConfiguredColors = false;
            btnClearFilters.UseVisualStyleBackColor = false;
            // 
            // pnlGroups
            // 
            pnlGroups.BackColor = Color.FromArgb(243, 248, 253);
            pnlGroups.Controls.Add(tlpGroups);
            pnlGroups.Dock = DockStyle.Top;
            pnlGroups.Location = new Point(0, 39);
            pnlGroups.Margin = new Padding(3, 2, 3, 2);
            pnlGroups.Name = "pnlGroups";
            pnlGroups.Padding = new Padding(18, 4, 18, 4);
            pnlGroups.Size = new Size(962, 36);
            pnlGroups.TabIndex = 2;
            // 
            // tlpGroups
            // 
            tlpGroups.ColumnCount = 2;
            tlpGroups.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGroups.ColumnStyles.Add(new ColumnStyle());
            tlpGroups.Controls.Add(flpGroups, 0, 0);
            tlpGroups.Controls.Add(btnOpenDossier, 1, 0);
            tlpGroups.Dock = DockStyle.Fill;
            tlpGroups.Location = new Point(18, 4);
            tlpGroups.Margin = new Padding(0);
            tlpGroups.Name = "tlpGroups";
            tlpGroups.RowCount = 1;
            tlpGroups.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGroups.Size = new Size(926, 28);
            tlpGroups.TabIndex = 0;
            // 
            // flpGroups
            // 
            flpGroups.Controls.Add(btnNeedsAction);
            flpGroups.Controls.Add(btnWaitingAuthor);
            flpGroups.Dock = DockStyle.Fill;
            flpGroups.Location = new Point(0, 0);
            flpGroups.Margin = new Padding(0);
            flpGroups.Name = "flpGroups";
            flpGroups.Size = new Size(813, 28);
            flpGroups.TabIndex = 0;
            flpGroups.WrapContents = false;
            // 
            // btnNeedsAction
            // 
            btnNeedsAction.AutoSize = true;
            btnNeedsAction.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNeedsAction.BackColor = Color.FromArgb(228, 239, 250);
            btnNeedsAction.BorderColor = Color.FromArgb(29, 161, 242);
            btnNeedsAction.BorderRadius = 6;
            btnNeedsAction.Cursor = Cursors.Hand;
            btnNeedsAction.FlatStyle = FlatStyle.Flat;
            btnNeedsAction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNeedsAction.ForeColor = Color.FromArgb(15, 23, 42);
            btnNeedsAction.HoverColor = Color.FromArgb(212, 231, 247);
            btnNeedsAction.Location = new Point(0, 2);
            btnNeedsAction.Margin = new Padding(0, 2, 9, 2);
            btnNeedsAction.Name = "btnNeedsAction";
            btnNeedsAction.NormalColor = Color.FromArgb(228, 239, 250);
            btnNeedsAction.Padding = new Padding(14, 4, 14, 4);
            btnNeedsAction.PressedColor = Color.FromArgb(196, 222, 244);
            btnNeedsAction.Size = new Size(121, 40);
            btnNeedsAction.TabIndex = 0;
            btnNeedsAction.Text = "Cần xử lý (—)";
            btnNeedsAction.UseConfiguredColors = true;
            btnNeedsAction.UseVisualStyleBackColor = false;
            // 
            // btnWaitingAuthor
            // 
            btnWaitingAuthor.AutoSize = true;
            btnWaitingAuthor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnWaitingAuthor.BackColor = Color.White;
            btnWaitingAuthor.BorderColor = Color.FromArgb(225, 233, 241);
            btnWaitingAuthor.BorderRadius = 6;
            btnWaitingAuthor.Cursor = Cursors.Hand;
            btnWaitingAuthor.FlatStyle = FlatStyle.Flat;
            btnWaitingAuthor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnWaitingAuthor.ForeColor = Color.FromArgb(71, 85, 105);
            btnWaitingAuthor.HoverColor = Color.FromArgb(243, 248, 253);
            btnWaitingAuthor.Location = new Point(130, 2);
            btnWaitingAuthor.Margin = new Padding(0, 2, 9, 2);
            btnWaitingAuthor.Name = "btnWaitingAuthor";
            btnWaitingAuthor.NormalColor = Color.White;
            btnWaitingAuthor.Padding = new Padding(14, 4, 14, 4);
            btnWaitingAuthor.PressedColor = Color.FromArgb(228, 239, 250);
            btnWaitingAuthor.Size = new Size(132, 40);
            btnWaitingAuthor.TabIndex = 1;
            btnWaitingAuthor.Text = "Chờ tác giả (—)";
            btnWaitingAuthor.UseConfiguredColors = true;
            btnWaitingAuthor.UseVisualStyleBackColor = false;
            // 
            // btnOpenDossier
            // 
            btnOpenDossier.Anchor = AnchorStyles.Right;
            btnOpenDossier.AutoSize = true;
            btnOpenDossier.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOpenDossier.BackColor = Color.FromArgb(29, 161, 242);
            btnOpenDossier.BorderColor = Color.Transparent;
            btnOpenDossier.BorderRadius = 6;
            btnOpenDossier.Cursor = Cursors.Hand;
            btnOpenDossier.Enabled = false;
            btnOpenDossier.FlatStyle = FlatStyle.Flat;
            btnOpenDossier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnOpenDossier.ForeColor = Color.White;
            btnOpenDossier.HoverColor = Color.FromArgb(13, 141, 220);
            btnOpenDossier.Location = new Point(820, 2);
            btnOpenDossier.Margin = new Padding(7, 2, 0, 2);
            btnOpenDossier.Name = "btnOpenDossier";
            btnOpenDossier.NormalColor = Color.FromArgb(29, 161, 242);
            btnOpenDossier.Padding = new Padding(14, 4, 14, 4);
            btnOpenDossier.PressedColor = Color.FromArgb(10, 116, 183);
            btnOpenDossier.Size = new Size(106, 24);
            btnOpenDossier.TabIndex = 2;
            btnOpenDossier.Text = "Mở bài báo";
            btnOpenDossier.UseConfiguredColors = true;
            btnOpenDossier.UseVisualStyleBackColor = false;
            btnOpenDossier.Visible = false;
            // 
            // pnlStatusBanners
            // 
            pnlStatusBanners.AutoSize = true;
            pnlStatusBanners.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlStatusBanners.Controls.Add(pnlError);
            pnlStatusBanners.Controls.Add(pnlLoading);
            pnlStatusBanners.Dock = DockStyle.Top;
            pnlStatusBanners.Location = new Point(0, 181);
            pnlStatusBanners.Margin = new Padding(3, 2, 3, 2);
            pnlStatusBanners.Name = "pnlStatusBanners";
            pnlStatusBanners.Size = new Size(962, 63);
            pnlStatusBanners.TabIndex = 3;
            // 
            // pnlError
            // 
            pnlError.BackColor = Color.FromArgb(254, 226, 226);
            pnlError.Controls.Add(btnRetry);
            pnlError.Controls.Add(lblError);
            pnlError.Dock = DockStyle.Top;
            pnlError.Location = new Point(0, 30);
            pnlError.Margin = new Padding(3, 2, 3, 2);
            pnlError.Name = "pnlError";
            pnlError.Padding = new Padding(18, 4, 18, 4);
            pnlError.Size = new Size(962, 33);
            pnlError.TabIndex = 1;
            pnlError.Visible = false;
            // 
            // btnRetry
            // 
            btnRetry.Anchor = AnchorStyles.Right;
            btnRetry.AutoSize = true;
            btnRetry.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRetry.BackColor = Color.FromArgb(220, 38, 38);
            btnRetry.BorderColor = Color.Transparent;
            btnRetry.BorderRadius = 5;
            btnRetry.Cursor = Cursors.Hand;
            btnRetry.FlatStyle = FlatStyle.Flat;
            btnRetry.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRetry.ForeColor = Color.White;
            btnRetry.HoverColor = Color.FromArgb(185, 28, 28);
            btnRetry.Location = new Point(854, 5);
            btnRetry.Margin = new Padding(9, 0, 0, 0);
            btnRetry.Name = "btnRetry";
            btnRetry.NormalColor = Color.FromArgb(220, 38, 38);
            btnRetry.Padding = new Padding(10, 3, 10, 3);
            btnRetry.PressedColor = Color.FromArgb(153, 27, 27);
            btnRetry.Size = new Size(80, 40);
            btnRetry.TabIndex = 1;
            btnRetry.Text = "Thử lại";
            btnRetry.UseConfiguredColors = false;
            btnRetry.UseVisualStyleBackColor = false;
            // 
            // lblError
            // 
            lblError.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblError.AutoEllipsis = true;
            lblError.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(18, 4);
            lblError.Name = "lblError";
            lblError.Size = new Size(831, 24);
            lblError.TabIndex = 0;
            lblError.Text = "Có lỗi xảy ra khi tải danh sách bản thảo.";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.UseMnemonic = false;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(224, 242, 254);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Top;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Margin = new Padding(3, 2, 3, 2);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Padding = new Padding(18, 6, 18, 6);
            pnlLoading.Size = new Size(962, 30);
            pnlLoading.TabIndex = 0;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.AutoEllipsis = true;
            lblLoading.Dock = DockStyle.Fill;
            lblLoading.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(2, 132, 199);
            lblLoading.Location = new Point(18, 6);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(926, 18);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Đang tải…";
            lblLoading.TextAlign = ContentAlignment.MiddleLeft;
            lblLoading.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvArticles);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(0, 244);
            pnlGridContainer.Margin = new Padding(3, 2, 3, 2);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(18, 4, 18, 4);
            pnlGridContainer.Size = new Size(962, 276);
            pnlGridContainer.TabIndex = 4;
            // 
            // dgvArticles
            // 
            dgvArticles.AllowUserToAddRows = false;
            dgvArticles.AllowUserToDeleteRows = false;
            dgvArticles.BackgroundColor = Color.White;
            dgvArticles.BorderStyle = BorderStyle.None;
            dgvArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvArticles.Columns.AddRange(new DataGridViewColumn[] { colArticleCode, colTitle, colAuthor, colField, colReceivedAt, colStatus, colNextAction, colAction });
            dgvArticles.ContextMenuStrip = ctxGrid;
            dgvArticles.Dock = DockStyle.Fill;
            dgvArticles.Location = new Point(18, 4);
            dgvArticles.Margin = new Padding(3, 2, 3, 2);
            dgvArticles.MultiSelect = false;
            dgvArticles.Name = "dgvArticles";
            dgvArticles.ReadOnly = true;
            dgvArticles.RowHeadersVisible = false;
            dgvArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArticles.Size = new Size(926, 268);
            dgvArticles.TabIndex = 0;
            // 
            // colArticleCode
            // 
            colArticleCode.DataPropertyName = "ArticleCode";
            colArticleCode.HeaderText = "Mã bài";
            colArticleCode.Name = "colArticleCode";
            colArticleCode.ReadOnly = true;
            colArticleCode.Visible = false;
            colArticleCode.Width = 95;
            // 
            // colTitle
            // 
            colTitle.DataPropertyName = "Title";
            colTitle.HeaderText = "Bản thảo";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.DataPropertyName = "Author";
            colAuthor.HeaderText = "Tác giả / Chuyên ngành";
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            colAuthor.Width = 140;
            // 
            // colField
            // 
            colField.DataPropertyName = "Field";
            colField.HeaderText = "Chuyên ngành";
            colField.Name = "colField";
            colField.ReadOnly = true;
            colField.Visible = false;
            colField.Width = 140;
            // 
            // colReceivedAt
            // 
            colReceivedAt.DataPropertyName = "ReceivedAt";
            colReceivedAt.HeaderText = "Ngày nhận";
            colReceivedAt.Name = "colReceivedAt";
            colReceivedAt.ReadOnly = true;
            colReceivedAt.Width = 105;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "StatusText";
            colStatus.HeaderText = "Người xử lý";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 130;
            // 
            // colNextAction
            // 
            colNextAction.DataPropertyName = "NextActionText";
            colNextAction.HeaderText = "Việc tiếp theo";
            colNextAction.Name = "colNextAction";
            colNextAction.ReadOnly = true;
            colNextAction.Visible = false;
            colNextAction.Width = 150;
            // 
            // colAction
            // 
            colAction.HeaderText = "Thao tác";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            colAction.Width = 150;
            // 
            // ctxGrid
            // 
            ctxGrid.Font = new Font("Segoe UI", 9.5F);
            ctxGrid.ImageScalingSize = new Size(20, 20);
            ctxGrid.Items.AddRange(new ToolStripItem[] { tsmiOpen, tsmiCopyCode, toolStripSeparator1, tsmiSortBy });
            ctxGrid.Name = "ctxGrid";
            ctxGrid.Size = new Size(175, 76);
            // 
            // tsmiOpen
            // 
            tsmiOpen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            tsmiOpen.Name = "tsmiOpen";
            tsmiOpen.Size = new Size(174, 22);
            tsmiOpen.Text = "Mở hồ sơ";
            // 
            // tsmiCopyCode
            // 
            tsmiCopyCode.Name = "tsmiCopyCode";
            tsmiCopyCode.Size = new Size(174, 22);
            tsmiCopyCode.Text = "Sao chép mã bài";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(171, 6);
            // 
            // tsmiSortBy
            // 
            tsmiSortBy.DropDownItems.AddRange(new ToolStripItem[] { tsmiSortReceivedAt, tsmiSortArticleCode, tsmiSortTitle, tsmiSortAuthor, tsmiSortField, tsmiSortStatus, tsmiSortNextAction });
            tsmiSortBy.Name = "tsmiSortBy";
            tsmiSortBy.Size = new Size(174, 22);
            tsmiSortBy.Text = "Sắp xếp theo";
            // 
            // tsmiSortReceivedAt
            // 
            tsmiSortReceivedAt.Name = "tsmiSortReceivedAt";
            tsmiSortReceivedAt.Size = new Size(158, 22);
            tsmiSortReceivedAt.Tag = "ReceivedAt";
            tsmiSortReceivedAt.Text = "Ngày nhận";
            // 
            // tsmiSortArticleCode
            // 
            tsmiSortArticleCode.Name = "tsmiSortArticleCode";
            tsmiSortArticleCode.Size = new Size(158, 22);
            tsmiSortArticleCode.Tag = "ArticleCode";
            tsmiSortArticleCode.Text = "Mã bài";
            // 
            // tsmiSortTitle
            // 
            tsmiSortTitle.Name = "tsmiSortTitle";
            tsmiSortTitle.Size = new Size(158, 22);
            tsmiSortTitle.Tag = "Title";
            tsmiSortTitle.Text = "Tiêu đề";
            // 
            // tsmiSortAuthor
            // 
            tsmiSortAuthor.Name = "tsmiSortAuthor";
            tsmiSortAuthor.Size = new Size(158, 22);
            tsmiSortAuthor.Tag = "Author";
            tsmiSortAuthor.Text = "Tác giả";
            // 
            // tsmiSortField
            // 
            tsmiSortField.Name = "tsmiSortField";
            tsmiSortField.Size = new Size(158, 22);
            tsmiSortField.Tag = "Field";
            tsmiSortField.Text = "Chuyên ngành";
            // 
            // tsmiSortStatus
            // 
            tsmiSortStatus.Name = "tsmiSortStatus";
            tsmiSortStatus.Size = new Size(158, 22);
            tsmiSortStatus.Tag = "StatusText";
            tsmiSortStatus.Text = "Tình trạng";
            // 
            // tsmiSortNextAction
            // 
            tsmiSortNextAction.Name = "tsmiSortNextAction";
            tsmiSortNextAction.Size = new Size(158, 22);
            tsmiSortNextAction.Tag = "NextActionText";
            tsmiSortNextAction.Text = "Việc tiếp theo";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooter.Controls.Add(tlpFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 520);
            pnlFooter.Margin = new Padding(3, 2, 3, 2);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(18, 6, 18, 6);
            pnlFooter.Size = new Size(962, 28);
            pnlFooter.TabIndex = 5;
            pnlFooter.Visible = false;
            // 
            // tlpFooter
            // 
            tlpFooter.ColumnCount = 2;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpFooter.Controls.Add(lblFooterHint, 0, 0);
            tlpFooter.Controls.Add(lblCount, 1, 0);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(18, 6);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.RowCount = 1;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFooter.Size = new Size(926, 16);
            tlpFooter.TabIndex = 0;
            // 
            // lblFooterHint
            // 
            lblFooterHint.AutoEllipsis = true;
            lblFooterHint.Dock = DockStyle.Fill;
            lblFooterHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblFooterHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooterHint.Location = new Point(0, 0);
            lblFooterHint.Margin = new Padding(0);
            lblFooterHint.Name = "lblFooterHint";
            lblFooterHint.Size = new Size(555, 16);
            lblFooterHint.TabIndex = 0;
            lblFooterHint.TextAlign = ContentAlignment.MiddleLeft;
            lblFooterHint.UseMnemonic = false;
            // 
            // lblCount
            // 
            lblCount.AutoEllipsis = true;
            lblCount.Dock = DockStyle.Fill;
            lblCount.Font = new Font("Segoe UI", 9.25F);
            lblCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblCount.Location = new Point(555, 0);
            lblCount.Margin = new Padding(0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(371, 16);
            lblCount.TabIndex = 1;
            lblCount.Text = "Tổng số: —";
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.UseMnemonic = false;
            // 
            // UcIntakeListView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 248, 253);
            Controls.Add(pnlGridContainer);
            Controls.Add(pnlFooter);
            Controls.Add(pnlStatusBanners);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlGroups);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UcIntakeListView";
            Size = new Size(962, 548);
            pnlHeader.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            pnlHeaderTitles.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlAdvancedFilters.ResumeLayout(false);
            pnlAdvancedFilters.PerformLayout();
            pnlFilterRow1.ResumeLayout(false);
            pnlFilterRow1.PerformLayout();
            pnlCustomDateRange.ResumeLayout(false);
            pnlCustomDateRange.PerformLayout();
            tlpSearchRow.ResumeLayout(false);
            tlpSearchRow.PerformLayout();
            pnlGroups.ResumeLayout(false);
            tlpGroups.ResumeLayout(false);
            tlpGroups.PerformLayout();
            flpGroups.ResumeLayout(false);
            flpGroups.PerformLayout();
            pnlStatusBanners.ResumeLayout(false);
            pnlError.ResumeLayout(false);
            pnlError.PerformLayout();
            pnlLoading.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArticles).EndInit();
            ctxGrid.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            tlpFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        #endregion

        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private Panel pnlHeaderTitles;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private ModernButton btnReceiveArticle;
        private Panel pnlToolbar;
        private TableLayoutPanel tlpSearchRow;
        private TextBox txtSearch;
        private ModernButton btnSearch;
        private ModernButton btnMoreFilters;
        private FlowLayoutPanel pnlAdvancedFilters;
        private FlowLayoutPanel pnlFilterRow1;
        private Label lblCategory;
        private ContentComboBox cboCategory;
        private Label lblReceivedPeriod;
        private ContentComboBox cboReceivedPeriod;
        private ModernButton btnClearFilters;
        private FlowLayoutPanel pnlCustomDateRange;
        private Label lblReceivedDate;
        private DateTimePicker dtpReceivedFrom;
        private Label lblTo;
        private DateTimePicker dtpReceivedTo;
        private Panel pnlGroups;
        private TableLayoutPanel tlpGroups;
        private FlowLayoutPanel flpGroups;
        private ModernButton btnNeedsAction;
        private ModernButton btnWaitingAuthor;
        private ModernButton btnOpenDossier;
        private Panel pnlStatusBanners;
        private Panel pnlLoading;
        private Label lblLoading;
        private Panel pnlError;
        private Label lblError;
        private ModernButton btnRetry;
        private Panel pnlGridContainer;
        private DataGridView dgvArticles;
        private DataGridViewTextBoxColumn colArticleCode;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colField;
        private DataGridViewTextBoxColumn colReceivedAt;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colNextAction;
        private DataGridViewTextBoxColumn colAction;
        private ToolStripMenuItem tsmiOpen;
        private ToolStripMenuItem tsmiCopyCode;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem tsmiSortBy;
        private ToolStripMenuItem tsmiSortReceivedAt;
        private ToolStripMenuItem tsmiSortArticleCode;
        private ToolStripMenuItem tsmiSortTitle;
        private ToolStripMenuItem tsmiSortAuthor;
        private ToolStripMenuItem tsmiSortField;
        private ToolStripMenuItem tsmiSortStatus;
        private ToolStripMenuItem tsmiSortNextAction;
        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Label lblFooterHint;
        private Label lblCount;
        private JournalContextMenu ctxGrid;
    }
}
