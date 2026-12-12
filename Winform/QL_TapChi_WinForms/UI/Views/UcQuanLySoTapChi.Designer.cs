namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcQuanLySoTapChi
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
            pnlToolbar = new Panel();
            pnlIssueActions = new Panel();
            flpActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnSubmitApproval = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnPublish = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnPreparation = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnEdit = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnDelete = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnViewTOC = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnExportCsv = new QL_TapChi_WinForms.UI.Components.ModernButton();
            lblSelectedIssueHeading = new Label();
            pnlAdvancedFilters = new Panel();
            flpAdvancedFilters = new FlowLayoutPanel();
            lblYear = new Label();
            cboYear = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            lblStatus = new Label();
            cboStatus = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            pnlSearchRow = new Panel();
            tlpSearch = new TableLayoutPanel();
            txtSearch = new TextBox();
            btnToggleFilters = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnResetFilter = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnAdd = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlTitleRow = new Panel();
            btnRefresh = new QL_TapChi_WinForms.UI.Components.ModernButton();
            flpTabs = new FlowLayoutPanel();
            btnTabAllIssues = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnTabPendingPublish = new QL_TapChi_WinForms.UI.Components.ModernButton();
            lblTitle = new Label();
            pnlSpacer = new Panel();
            split = new SplitContainer();
            pnlTopGrid = new Panel();
            dgvIssues = new DataGridView();
            pnlBottomGrid = new Panel();
            dgvArticlesInIssue = new DataGridView();
            lblEmptyNotice = new Label();
            pnlSubHeader = new Panel();
            lblIssueArticlesTitle = new Label();
            flpSubActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnArticleAdd = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnArticleEdit = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnArticleRemove = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnArticleDetail = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnArticleExportCsv = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlToolbar.SuspendLayout();
            pnlIssueActions.SuspendLayout();
            flpActions.SuspendLayout();
            pnlAdvancedFilters.SuspendLayout();
            flpAdvancedFilters.SuspendLayout();
            pnlSearchRow.SuspendLayout();
            tlpSearch.SuspendLayout();
            pnlTitleRow.SuspendLayout();
            flpTabs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            pnlTopGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIssues).BeginInit();
            pnlBottomGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticlesInIssue).BeginInit();
            pnlSubHeader.SuspendLayout();
            flpSubActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSize = true;
            pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(pnlIssueActions);
            pnlToolbar.Controls.Add(pnlAdvancedFilters);
            pnlToolbar.Controls.Add(pnlSearchRow);
            pnlToolbar.Controls.Add(pnlTitleRow);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(16, 16);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(16, 12, 16, 8);
            pnlToolbar.Size = new Size(1068, 212);
            pnlToolbar.TabIndex = 0;
            // 
            // pnlIssueActions
            // 
            pnlIssueActions.AutoSize = true;
            pnlIssueActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlIssueActions.Controls.Add(flpActions);
            pnlIssueActions.Controls.Add(lblSelectedIssueHeading);
            pnlIssueActions.Dock = DockStyle.Top;
            pnlIssueActions.Location = new Point(16, 133);
            pnlIssueActions.Name = "pnlIssueActions";
            pnlIssueActions.Padding = new Padding(0, 6, 0, 2);
            pnlIssueActions.Size = new Size(1036, 71);
            pnlIssueActions.TabIndex = 3;
            pnlIssueActions.Visible = false;
            // 
            // flpActions
            // 
            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpActions.Controls.Add(btnSubmitApproval);
            flpActions.Controls.Add(btnPublish);
            flpActions.Controls.Add(btnPreparation);
            flpActions.Controls.Add(btnEdit);
            flpActions.Controls.Add(btnDelete);
            flpActions.Controls.Add(btnViewTOC);
            flpActions.Controls.Add(btnExportCsv);
            flpActions.Dock = DockStyle.Top;
            flpActions.Location = new Point(0, 25);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(0, 4, 0, 0);
            flpActions.Size = new Size(1036, 84);
            flpActions.TabIndex = 1;
            // 
            // btnSubmitApproval
            // 
            btnSubmitApproval.AutoSize = true;
            btnSubmitApproval.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSubmitApproval.BackColor = Color.FromArgb(29, 161, 242);
            btnSubmitApproval.BorderColor = Color.Transparent;
            btnSubmitApproval.BorderRadius = 6;
            btnSubmitApproval.FlatStyle = FlatStyle.Flat;
            btnSubmitApproval.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSubmitApproval.ForeColor = Color.White;
            btnSubmitApproval.HoverColor = Color.FromArgb(13, 141, 220);
            btnSubmitApproval.Location = new Point(71, 4);
            btnSubmitApproval.Margin = new Padding(0, 0, 8, 0);
            btnSubmitApproval.Name = "btnSubmitApproval";
            btnSubmitApproval.NormalColor = Color.FromArgb(29, 161, 242);
            btnSubmitApproval.Padding = new Padding(14, 0, 14, 0);
            btnSubmitApproval.PressedColor = Color.FromArgb(10, 116, 183);
            btnSubmitApproval.Size = new Size(181, 40);
            btnSubmitApproval.TabIndex = 0;
            btnSubmitApproval.Text = "Hồ sơ trình phát hành";
            btnSubmitApproval.UseConfiguredColors = false;
            btnSubmitApproval.UseVisualStyleBackColor = true;
            // 
            // btnPublish
            // 
            btnPublish.AutoSize = true;
            btnPublish.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPublish.BackColor = Color.FromArgb(29, 161, 242);
            btnPublish.BorderColor = Color.Transparent;
            btnPublish.BorderRadius = 6;
            btnPublish.FlatStyle = FlatStyle.Flat;
            btnPublish.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPublish.ForeColor = Color.White;
            btnPublish.HoverColor = Color.FromArgb(13, 141, 220);
            btnPublish.Location = new Point(260, 4);
            btnPublish.Margin = new Padding(0, 0, 8, 0);
            btnPublish.Name = "btnPublish";
            btnPublish.NormalColor = Color.FromArgb(29, 161, 242);
            btnPublish.Padding = new Padding(14, 0, 14, 0);
            btnPublish.PressedColor = Color.FromArgb(10, 116, 183);
            btnPublish.Size = new Size(186, 40);
            btnPublish.TabIndex = 1;
            btnPublish.Text = "Duyệt hồ sơ phát hành";
            btnPublish.UseConfiguredColors = false;
            btnPublish.UseVisualStyleBackColor = true;
            // 
            // btnPreparation
            // 
            btnPreparation.AutoSize = true;
            btnPreparation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPreparation.BackColor = Color.Transparent;
            btnPreparation.BorderColor = Color.Transparent;
            btnPreparation.BorderRadius = 5;
            btnPreparation.FlatStyle = FlatStyle.Flat;
            btnPreparation.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPreparation.ForeColor = Color.White;
            btnPreparation.HoverColor = Color.FromArgb(45, 80, 125);
            btnPreparation.Location = new Point(454, 4);
            btnPreparation.Margin = new Padding(0, 0, 8, 0);
            btnPreparation.Name = "btnPreparation";
            btnPreparation.NormalColor = Color.FromArgb(58, 100, 151);
            btnPreparation.Padding = new Padding(16, 0, 16, 0);
            btnPreparation.PressedColor = Color.FromArgb(30, 60, 100);
            btnPreparation.Size = new Size(168, 40);
            btnPreparation.TabIndex = 0;
            btnPreparation.Text = "Chuẩn bị nội dung";
            btnPreparation.UseConfiguredColors = false;
            btnPreparation.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.AutoSize = true;
            btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEdit.BackColor = Color.White;
            btnEdit.BorderColor = Color.FromArgb(203, 213, 225);
            btnEdit.BorderRadius = 6;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.FromArgb(15, 23, 42);
            btnEdit.HoverColor = Color.FromArgb(243, 248, 253);
            btnEdit.Location = new Point(630, 4);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.NormalColor = Color.White;
            btnEdit.Padding = new Padding(14, 0, 14, 0);
            btnEdit.PressedColor = Color.FromArgb(226, 232, 240);
            btnEdit.Size = new Size(126, 40);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Sửa thông tin";
            btnEdit.UseConfiguredColors = false;
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.AccessibleDescription = "Xóa số nháp và đưa bài báo về danh sách chờ xếp số; giữ bài báo, PDF và lịch sử.";
            btnDelete.AutoSize = true;
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.BackColor = Color.FromArgb(254, 242, 242);
            btnDelete.BorderColor = Color.FromArgb(254, 202, 202);
            btnDelete.BorderRadius = 6;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(220, 38, 38);
            btnDelete.HoverColor = Color.FromArgb(254, 226, 226);
            btnDelete.Location = new Point(764, 4);
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.NormalColor = Color.FromArgb(254, 242, 242);
            btnDelete.Padding = new Padding(14, 0, 14, 0);
            btnDelete.PressedColor = Color.FromArgb(254, 202, 202);
            btnDelete.Size = new Size(119, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa số nháp";
            btnDelete.UseConfiguredColors = true;
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnViewTOC
            // 
            btnViewTOC.AutoSize = true;
            btnViewTOC.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnViewTOC.BackColor = Color.White;
            btnViewTOC.BorderColor = Color.FromArgb(203, 213, 225);
            btnViewTOC.BorderRadius = 6;
            btnViewTOC.FlatStyle = FlatStyle.Flat;
            btnViewTOC.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnViewTOC.ForeColor = Color.FromArgb(15, 23, 42);
            btnViewTOC.HoverColor = Color.FromArgb(243, 248, 253);
            btnViewTOC.Location = new Point(891, 4);
            btnViewTOC.Margin = new Padding(0, 0, 8, 0);
            btnViewTOC.Name = "btnViewTOC";
            btnViewTOC.NormalColor = Color.White;
            btnViewTOC.Padding = new Padding(14, 0, 14, 0);
            btnViewTOC.PressedColor = Color.FromArgb(226, 232, 240);
            btnViewTOC.Size = new Size(137, 40);
            btnViewTOC.TabIndex = 4;
            btnViewTOC.Text = "Mục lục số báo";
            btnViewTOC.UseConfiguredColors = false;
            btnViewTOC.UseVisualStyleBackColor = true;
            // 
            // btnExportCsv
            // 
            btnExportCsv.AutoSize = true;
            btnExportCsv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExportCsv.BackColor = Color.White;
            btnExportCsv.BorderColor = Color.FromArgb(203, 213, 225);
            btnExportCsv.BorderRadius = 6;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportCsv.ForeColor = Color.FromArgb(15, 23, 42);
            btnExportCsv.HoverColor = Color.FromArgb(243, 248, 253);
            btnExportCsv.Location = new Point(891, 44);
            btnExportCsv.Margin = new Padding(0);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.NormalColor = Color.White;
            btnExportCsv.Padding = new Padding(14, 0, 14, 0);
            btnExportCsv.PressedColor = Color.FromArgb(226, 232, 240);
            btnExportCsv.Size = new Size(145, 40);
            btnExportCsv.TabIndex = 5;
            btnExportCsv.Text = "Xuất Excel / CSV";
            btnExportCsv.UseConfiguredColors = false;
            btnExportCsv.UseVisualStyleBackColor = true;
            // 
            // lblSelectedIssueHeading
            // 
            lblSelectedIssueHeading.AutoSize = true;
            lblSelectedIssueHeading.Dock = DockStyle.Top;
            lblSelectedIssueHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedIssueHeading.ForeColor = Color.FromArgb(30, 41, 59);
            lblSelectedIssueHeading.Location = new Point(0, 6);
            lblSelectedIssueHeading.Margin = new Padding(0, 0, 0, 4);
            lblSelectedIssueHeading.Name = "lblSelectedIssueHeading";
            lblSelectedIssueHeading.Size = new Size(220, 19);
            lblSelectedIssueHeading.TabIndex = 0;
            lblSelectedIssueHeading.Text = "Thao tác với số tạp chí đã chọn:";
            // 
            // pnlAdvancedFilters
            // 
            pnlAdvancedFilters.AutoSize = true;
            pnlAdvancedFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAdvancedFilters.Controls.Add(flpAdvancedFilters);
            pnlAdvancedFilters.Dock = DockStyle.Top;
            pnlAdvancedFilters.Location = new Point(16, 100);
            pnlAdvancedFilters.Name = "pnlAdvancedFilters";
            pnlAdvancedFilters.Padding = new Padding(0, 4, 0, 4);
            pnlAdvancedFilters.Size = new Size(1036, 33);
            pnlAdvancedFilters.TabIndex = 2;
            pnlAdvancedFilters.Visible = false;
            // 
            // flpAdvancedFilters
            // 
            flpAdvancedFilters.AutoSize = true;
            flpAdvancedFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAdvancedFilters.Controls.Add(lblYear);
            flpAdvancedFilters.Controls.Add(cboYear);
            flpAdvancedFilters.Controls.Add(lblStatus);
            flpAdvancedFilters.Controls.Add(cboStatus);
            flpAdvancedFilters.Dock = DockStyle.Top;
            flpAdvancedFilters.Location = new Point(0, 4);
            flpAdvancedFilters.Name = "flpAdvancedFilters";
            flpAdvancedFilters.Size = new Size(1036, 25);
            flpAdvancedFilters.TabIndex = 0;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 10F);
            lblYear.ForeColor = Color.FromArgb(71, 85, 105);
            lblYear.Location = new Point(0, 4);
            lblYear.Margin = new Padding(0, 4, 4, 0);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(41, 19);
            lblYear.TabIndex = 0;
            lblYear.Text = "Năm:";
            // 
            // cboYear
            // 
            cboYear.AccessibleDescription = "";
            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.Font = new Font("Segoe UI", 10F);
            cboYear.FormattingEnabled = true;
            cboYear.Location = new Point(45, 0);
            cboYear.Margin = new Padding(0, 0, 16, 0);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(160, 25);
            cboYear.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(221, 4);
            lblStatus.Margin = new Padding(0, 4, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(73, 19);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Trạng thái:";
            // 
            // cboStatus
            // 
            cboStatus.AccessibleDescription = "";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(298, 0);
            cboStatus.Margin = new Padding(0, 0, 8, 0);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 25);
            cboStatus.TabIndex = 3;
            // 
            // pnlSearchRow
            // 
            pnlSearchRow.Controls.Add(tlpSearch);
            pnlSearchRow.Dock = DockStyle.Top;
            pnlSearchRow.Location = new Point(16, 56);
            pnlSearchRow.Name = "pnlSearchRow";
            pnlSearchRow.Padding = new Padding(0, 4, 0, 4);
            pnlSearchRow.Size = new Size(1036, 44);
            pnlSearchRow.TabIndex = 1;
            // 
            // tlpSearch
            // 
            tlpSearch.ColumnCount = 4;
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle());
            tlpSearch.ColumnStyles.Add(new ColumnStyle());
            tlpSearch.ColumnStyles.Add(new ColumnStyle());
            tlpSearch.Controls.Add(txtSearch, 0, 0);
            tlpSearch.Controls.Add(btnToggleFilters, 1, 0);
            tlpSearch.Controls.Add(btnResetFilter, 2, 0);
            tlpSearch.Controls.Add(btnAdd, 3, 0);
            tlpSearch.Dock = DockStyle.Fill;
            tlpSearch.Location = new Point(0, 4);
            tlpSearch.Name = "tlpSearch";
            tlpSearch.RowCount = 1;
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearch.Size = new Size(1036, 36);
            tlpSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(0, 2);
            txtSearch.Margin = new Padding(0, 2, 8, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(741, 26);
            txtSearch.TabIndex = 0;
            // 
            // btnToggleFilters
            // 
            btnToggleFilters.AutoSize = true;
            btnToggleFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnToggleFilters.BackColor = Color.White;
            btnToggleFilters.BorderColor = Color.FromArgb(203, 213, 225);
            btnToggleFilters.BorderRadius = 6;
            btnToggleFilters.FlatStyle = FlatStyle.Flat;
            btnToggleFilters.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleFilters.ForeColor = Color.FromArgb(15, 23, 42);
            btnToggleFilters.HoverColor = Color.FromArgb(243, 248, 253);
            btnToggleFilters.Location = new Point(749, 0);
            btnToggleFilters.Margin = new Padding(0, 0, 8, 0);
            btnToggleFilters.Name = "btnToggleFilters";
            btnToggleFilters.NormalColor = Color.White;
            btnToggleFilters.Padding = new Padding(14, 0, 14, 0);
            btnToggleFilters.PressedColor = Color.FromArgb(226, 232, 240);
            btnToggleFilters.Size = new Size(80, 36);
            btnToggleFilters.TabIndex = 1;
            btnToggleFilters.Text = "Bộ lọc";
            btnToggleFilters.UseConfiguredColors = false;
            btnToggleFilters.UseVisualStyleBackColor = true;
            // 
            // btnResetFilter
            // 
            btnResetFilter.AutoSize = true;
            btnResetFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnResetFilter.BackColor = Color.White;
            btnResetFilter.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetFilter.BorderRadius = 6;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnResetFilter.ForeColor = Color.FromArgb(71, 85, 105);
            btnResetFilter.HoverColor = Color.FromArgb(243, 248, 253);
            btnResetFilter.Location = new Point(837, 0);
            btnResetFilter.Margin = new Padding(0, 0, 8, 0);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.NormalColor = Color.White;
            btnResetFilter.Padding = new Padding(12, 0, 12, 0);
            btnResetFilter.PressedColor = Color.FromArgb(226, 232, 240);
            btnResetFilter.Size = new Size(80, 36);
            btnResetFilter.TabIndex = 2;
            btnResetFilter.Text = "Bỏ lọc";
            btnResetFilter.UseConfiguredColors = false;
            btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = Color.FromArgb(29, 161, 242);
            btnAdd.BorderColor = Color.Transparent;
            btnAdd.BorderRadius = 6;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.HoverColor = Color.FromArgb(13, 141, 220);
            btnAdd.Location = new Point(925, 0);
            btnAdd.Margin = new Padding(0);
            btnAdd.Name = "btnAdd";
            btnAdd.NormalColor = Color.FromArgb(29, 161, 242);
            btnAdd.Padding = new Padding(14, 0, 14, 0);
            btnAdd.PressedColor = Color.FromArgb(10, 116, 183);
            btnAdd.Size = new Size(111, 36);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Tạo số mới";
            btnAdd.UseConfiguredColors = false;
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // pnlTitleRow
            // 
            pnlTitleRow.Controls.Add(btnRefresh);
            pnlTitleRow.Controls.Add(flpTabs);
            pnlTitleRow.Controls.Add(lblTitle);
            pnlTitleRow.Dock = DockStyle.Top;
            pnlTitleRow.Location = new Point(16, 12);
            pnlTitleRow.Name = "pnlTitleRow";
            pnlTitleRow.Size = new Size(1036, 44);
            pnlTitleRow.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.White;
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.BorderRadius = 6;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(15, 23, 42);
            btnRefresh.HoverColor = Color.FromArgb(243, 248, 253);
            btnRefresh.Location = new Point(941, 2);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NormalColor = Color.White;
            btnRefresh.Padding = new Padding(14, 0, 14, 0);
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240);
            btnRefresh.Size = new Size(95, 40);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseConfiguredColors = false;
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // flpTabs
            // 
            flpTabs.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            flpTabs.AutoSize = true;
            flpTabs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTabs.Controls.Add(btnTabAllIssues);
            flpTabs.Controls.Add(btnTabPendingPublish);
            flpTabs.Location = new Point(579, 2);
            flpTabs.Name = "flpTabs";
            flpTabs.Size = new Size(341, 40);
            flpTabs.TabIndex = 1;
            flpTabs.WrapContents = false;
            // 
            // btnTabAllIssues
            // 
            btnTabAllIssues.AutoSize = true;
            btnTabAllIssues.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTabAllIssues.BackColor = Color.Transparent;
            btnTabAllIssues.BorderColor = Color.Transparent;
            btnTabAllIssues.BorderRadius = 6;
            btnTabAllIssues.FlatStyle = FlatStyle.Flat;
            btnTabAllIssues.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTabAllIssues.ForeColor = Color.White;
            btnTabAllIssues.HoverColor = Color.FromArgb(13, 141, 220);
            btnTabAllIssues.Location = new Point(0, 0);
            btnTabAllIssues.Margin = new Padding(0, 0, 8, 0);
            btnTabAllIssues.Name = "btnTabAllIssues";
            btnTabAllIssues.NormalColor = Color.FromArgb(29, 161, 242);
            btnTabAllIssues.Padding = new Padding(12, 0, 12, 0);
            btnTabAllIssues.PressedColor = Color.FromArgb(10, 116, 183);
            btnTabAllIssues.Size = new Size(152, 40);
            btnTabAllIssues.TabIndex = 0;
            btnTabAllIssues.Text = "Quản lý số tạp chí";
            btnTabAllIssues.UseConfiguredColors = false;
            btnTabAllIssues.UseVisualStyleBackColor = true;
            // 
            // btnTabPendingPublish
            // 
            btnTabPendingPublish.AutoSize = true;
            btnTabPendingPublish.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTabPendingPublish.BackColor = Color.Transparent;
            btnTabPendingPublish.BorderColor = Color.FromArgb(203, 213, 225);
            btnTabPendingPublish.BorderRadius = 6;
            btnTabPendingPublish.FlatStyle = FlatStyle.Flat;
            btnTabPendingPublish.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTabPendingPublish.ForeColor = Color.FromArgb(71, 85, 105);
            btnTabPendingPublish.HoverColor = Color.FromArgb(241, 245, 249);
            btnTabPendingPublish.Location = new Point(160, 0);
            btnTabPendingPublish.Margin = new Padding(0);
            btnTabPendingPublish.Name = "btnTabPendingPublish";
            btnTabPendingPublish.NormalColor = Color.White;
            btnTabPendingPublish.Padding = new Padding(12, 0, 12, 0);
            btnTabPendingPublish.PressedColor = Color.FromArgb(226, 232, 240);
            btnTabPendingPublish.Size = new Size(181, 40);
            btnTabPendingPublish.TabIndex = 1;
            btnTabPendingPublish.Text = "Chờ duyệt / phát hành";
            btnTabPendingPublish.UseConfiguredColors = false;
            btnTabPendingPublish.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(115, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Số tạp chí";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Top;
            pnlSpacer.Location = new Point(16, 228);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(1068, 8);
            pnlSpacer.TabIndex = 1;
            // 
            // split
            // 
            split.Dock = DockStyle.Fill;
            split.Location = new Point(16, 236);
            split.Name = "split";
            split.Orientation = Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(pnlTopGrid);
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(pnlBottomGrid);
            split.Size = new Size(1068, 448);
            split.SplitterDistance = 213;
            split.TabIndex = 2;
            // 
            // pnlTopGrid
            // 
            pnlTopGrid.BackColor = Color.White;
            pnlTopGrid.Controls.Add(dgvIssues);
            pnlTopGrid.Dock = DockStyle.Fill;
            pnlTopGrid.Location = new Point(0, 0);
            pnlTopGrid.Name = "pnlTopGrid";
            pnlTopGrid.Padding = new Padding(8);
            pnlTopGrid.Size = new Size(1068, 213);
            pnlTopGrid.TabIndex = 0;
            // 
            // dgvIssues
            // 
            dgvIssues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIssues.Dock = DockStyle.Fill;
            dgvIssues.Location = new Point(8, 8);
            dgvIssues.Name = "dgvIssues";
            dgvIssues.RowHeadersWidth = 51;
            dgvIssues.Size = new Size(1052, 197);
            dgvIssues.TabIndex = 0;
            // 
            // pnlBottomGrid
            // 
            pnlBottomGrid.BackColor = Color.White;
            pnlBottomGrid.Controls.Add(dgvArticlesInIssue);
            pnlBottomGrid.Controls.Add(lblEmptyNotice);
            pnlBottomGrid.Controls.Add(pnlSubHeader);
            pnlBottomGrid.Dock = DockStyle.Fill;
            pnlBottomGrid.Location = new Point(0, 0);
            pnlBottomGrid.Name = "pnlBottomGrid";
            pnlBottomGrid.Padding = new Padding(8);
            pnlBottomGrid.Size = new Size(1068, 231);
            pnlBottomGrid.TabIndex = 0;
            // 
            // dgvArticlesInIssue
            // 
            dgvArticlesInIssue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticlesInIssue.Dock = DockStyle.Fill;
            dgvArticlesInIssue.Location = new Point(8, 84);
            dgvArticlesInIssue.Name = "dgvArticlesInIssue";
            dgvArticlesInIssue.RowHeadersWidth = 51;
            dgvArticlesInIssue.Size = new Size(1052, 139);
            dgvArticlesInIssue.TabIndex = 2;
            // 
            // lblEmptyNotice
            // 
            lblEmptyNotice.BackColor = Color.Transparent;
            lblEmptyNotice.Dock = DockStyle.Top;
            lblEmptyNotice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmptyNotice.ForeColor = Color.FromArgb(22, 32, 43);
            lblEmptyNotice.Location = new Point(8, 52);
            lblEmptyNotice.Name = "lblEmptyNotice";
            lblEmptyNotice.Padding = new Padding(12, 0, 12, 0);
            lblEmptyNotice.Size = new Size(1052, 32);
            lblEmptyNotice.TabIndex = 1;
            lblEmptyNotice.Text = "Số tạp chí này hiện chưa có bài báo nào.";
            lblEmptyNotice.TextAlign = ContentAlignment.MiddleLeft;
            lblEmptyNotice.Visible = false;
            // 
            // pnlSubHeader
            // 
            pnlSubHeader.BackColor = Color.FromArgb(248, 250, 252);
            pnlSubHeader.Controls.Add(lblIssueArticlesTitle);
            pnlSubHeader.Controls.Add(flpSubActions);
            pnlSubHeader.Dock = DockStyle.Top;
            pnlSubHeader.Location = new Point(8, 8);
            pnlSubHeader.Name = "pnlSubHeader";
            pnlSubHeader.Padding = new Padding(8, 4, 8, 4);
            pnlSubHeader.Size = new Size(1052, 44);
            pnlSubHeader.TabIndex = 0;
            // 
            // lblIssueArticlesTitle
            // 
            lblIssueArticlesTitle.AutoEllipsis = true;
            lblIssueArticlesTitle.Dock = DockStyle.Fill;
            lblIssueArticlesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblIssueArticlesTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblIssueArticlesTitle.Location = new Point(8, 4);
            lblIssueArticlesTitle.Name = "lblIssueArticlesTitle";
            lblIssueArticlesTitle.Size = new Size(360, 36);
            lblIssueArticlesTitle.TabIndex = 0;
            lblIssueArticlesTitle.Text = "Danh sách bài báo trong số được chọn";
            lblIssueArticlesTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpSubActions
            // 
            flpSubActions.AutoSize = true;
            flpSubActions.Controls.Add(btnArticleAdd);
            flpSubActions.Controls.Add(btnArticleEdit);
            flpSubActions.Controls.Add(btnArticleRemove);
            flpSubActions.Controls.Add(btnArticleDetail);
            flpSubActions.Controls.Add(btnArticleExportCsv);
            flpSubActions.Dock = DockStyle.Right;
            flpSubActions.Location = new Point(368, 4);
            flpSubActions.Name = "flpSubActions";
            flpSubActions.Size = new Size(676, 36);
            flpSubActions.TabIndex = 1;
            flpSubActions.WrapContents = false;
            // 
            // btnArticleAdd
            // 
            btnArticleAdd.AutoSize = true;
            btnArticleAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnArticleAdd.BackColor = Color.FromArgb(29, 161, 242);
            btnArticleAdd.BorderColor = Color.Transparent;
            btnArticleAdd.BorderRadius = 6;
            btnArticleAdd.FlatStyle = FlatStyle.Flat;
            btnArticleAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnArticleAdd.ForeColor = Color.White;
            btnArticleAdd.HoverColor = Color.FromArgb(13, 141, 220);
            btnArticleAdd.Location = new Point(0, 0);
            btnArticleAdd.Margin = new Padding(0, 0, 6, 0);
            btnArticleAdd.Name = "btnArticleAdd";
            btnArticleAdd.NormalColor = Color.FromArgb(29, 161, 242);
            btnArticleAdd.Padding = new Padding(10, 0, 10, 0);
            btnArticleAdd.PressedColor = Color.FromArgb(10, 116, 183);
            btnArticleAdd.Size = new Size(133, 40);
            btnArticleAdd.TabIndex = 0;
            btnArticleAdd.Text = "Đưa bài vào số";
            btnArticleAdd.UseConfiguredColors = false;
            btnArticleAdd.UseVisualStyleBackColor = true;
            // 
            // btnArticleEdit
            // 
            btnArticleEdit.AutoSize = true;
            btnArticleEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnArticleEdit.BackColor = Color.White;
            btnArticleEdit.BorderColor = Color.FromArgb(203, 213, 225);
            btnArticleEdit.BorderRadius = 6;
            btnArticleEdit.FlatStyle = FlatStyle.Flat;
            btnArticleEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnArticleEdit.ForeColor = Color.FromArgb(15, 23, 42);
            btnArticleEdit.HoverColor = Color.FromArgb(243, 248, 253);
            btnArticleEdit.Location = new Point(139, 0);
            btnArticleEdit.Margin = new Padding(0, 0, 6, 0);
            btnArticleEdit.Name = "btnArticleEdit";
            btnArticleEdit.NormalColor = Color.White;
            btnArticleEdit.Padding = new Padding(10, 0, 10, 0);
            btnArticleEdit.PressedColor = Color.FromArgb(226, 232, 240);
            btnArticleEdit.Size = new Size(129, 40);
            btnArticleEdit.TabIndex = 1;
            btnArticleEdit.Text = "Sửa trang/DOI";
            btnArticleEdit.UseConfiguredColors = false;
            btnArticleEdit.UseVisualStyleBackColor = true;
            // 
            // btnArticleRemove
            // 
            btnArticleRemove.AutoSize = true;
            btnArticleRemove.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnArticleRemove.BackColor = Color.FromArgb(254, 242, 242);
            btnArticleRemove.BorderColor = Color.FromArgb(254, 202, 202);
            btnArticleRemove.BorderRadius = 6;
            btnArticleRemove.FlatStyle = FlatStyle.Flat;
            btnArticleRemove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnArticleRemove.ForeColor = Color.FromArgb(220, 38, 38);
            btnArticleRemove.HoverColor = Color.FromArgb(254, 226, 226);
            btnArticleRemove.Location = new Point(274, 0);
            btnArticleRemove.Margin = new Padding(0, 0, 6, 0);
            btnArticleRemove.Name = "btnArticleRemove";
            btnArticleRemove.NormalColor = Color.FromArgb(254, 242, 242);
            btnArticleRemove.Padding = new Padding(10, 0, 10, 0);
            btnArticleRemove.PressedColor = Color.FromArgb(254, 202, 202);
            btnArticleRemove.Size = new Size(104, 40);
            btnArticleRemove.TabIndex = 2;
            btnArticleRemove.Text = "Gỡ khỏi số";
            btnArticleRemove.UseConfiguredColors = false;
            btnArticleRemove.UseVisualStyleBackColor = true;
            // 
            // btnArticleDetail
            // 
            btnArticleDetail.AutoSize = true;
            btnArticleDetail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnArticleDetail.BackColor = Color.White;
            btnArticleDetail.BorderColor = Color.FromArgb(203, 213, 225);
            btnArticleDetail.BorderRadius = 6;
            btnArticleDetail.FlatStyle = FlatStyle.Flat;
            btnArticleDetail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnArticleDetail.ForeColor = Color.FromArgb(15, 23, 42);
            btnArticleDetail.HoverColor = Color.FromArgb(243, 248, 253);
            btnArticleDetail.Location = new Point(384, 0);
            btnArticleDetail.Margin = new Padding(0, 0, 6, 0);
            btnArticleDetail.Name = "btnArticleDetail";
            btnArticleDetail.NormalColor = Color.White;
            btnArticleDetail.Padding = new Padding(10, 0, 10, 0);
            btnArticleDetail.PressedColor = Color.FromArgb(226, 232, 240);
            btnArticleDetail.Size = new Size(128, 40);
            btnArticleDetail.TabIndex = 3;
            btnArticleDetail.Text = "Xem hồ sơ bài";
            btnArticleDetail.UseConfiguredColors = false;
            btnArticleDetail.UseVisualStyleBackColor = true;
            // 
            // btnArticleExportCsv
            // 
            btnArticleExportCsv.AutoSize = true;
            btnArticleExportCsv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnArticleExportCsv.BackColor = Color.White;
            btnArticleExportCsv.BorderColor = Color.FromArgb(203, 213, 225);
            btnArticleExportCsv.BorderRadius = 6;
            btnArticleExportCsv.FlatStyle = FlatStyle.Flat;
            btnArticleExportCsv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnArticleExportCsv.ForeColor = Color.FromArgb(15, 23, 42);
            btnArticleExportCsv.HoverColor = Color.FromArgb(243, 248, 253);
            btnArticleExportCsv.Location = new Point(518, 0);
            btnArticleExportCsv.Margin = new Padding(0);
            btnArticleExportCsv.Name = "btnArticleExportCsv";
            btnArticleExportCsv.NormalColor = Color.White;
            btnArticleExportCsv.Padding = new Padding(10, 0, 10, 0);
            btnArticleExportCsv.PressedColor = Color.FromArgb(226, 232, 240);
            btnArticleExportCsv.Size = new Size(158, 40);
            btnArticleExportCsv.TabIndex = 4;
            btnArticleExportCsv.Text = "Xuất danh sách bài";
            btnArticleExportCsv.UseConfiguredColors = false;
            btnArticleExportCsv.UseVisualStyleBackColor = true;
            // 
            // UcQuanLySoTapChi
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(split);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlToolbar);
            Font = new Font("Segoe UI", 10.5F);
            Name = "UcQuanLySoTapChi";
            Padding = new Padding(16);
            Size = new Size(1100, 700);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlIssueActions.ResumeLayout(false);
            pnlIssueActions.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlAdvancedFilters.ResumeLayout(false);
            pnlAdvancedFilters.PerformLayout();
            flpAdvancedFilters.ResumeLayout(false);
            flpAdvancedFilters.PerformLayout();
            pnlSearchRow.ResumeLayout(false);
            tlpSearch.ResumeLayout(false);
            tlpSearch.PerformLayout();
            pnlTitleRow.ResumeLayout(false);
            pnlTitleRow.PerformLayout();
            flpTabs.ResumeLayout(false);
            flpTabs.PerformLayout();
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            pnlTopGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIssues).EndInit();
            pnlBottomGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArticlesInIssue).EndInit();
            pnlSubHeader.ResumeLayout(false);
            pnlSubHeader.PerformLayout();
            flpSubActions.ResumeLayout(false);
            flpSubActions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlTitleRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flpTabs;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnTabAllIssues;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnTabPendingPublish;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRefresh;
        private System.Windows.Forms.Panel pnlSearchRow;
        private System.Windows.Forms.TableLayoutPanel tlpSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnToggleFilters;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnResetFilter;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAdd;
        private System.Windows.Forms.Panel pnlAdvancedFilters;
        private System.Windows.Forms.FlowLayoutPanel flpAdvancedFilters;
        private System.Windows.Forms.Label lblYear;
        private QL_TapChi_WinForms.UI.Components.ContentComboBox cboYear;
        private System.Windows.Forms.Label lblStatus;
        private QL_TapChi_WinForms.UI.Components.ContentComboBox cboStatus;
        private System.Windows.Forms.Panel pnlIssueActions;
        private System.Windows.Forms.Label lblSelectedIssueHeading;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnEdit;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSubmitApproval;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnPublish;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnDelete;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewTOC;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnExportCsv;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Panel pnlTopGrid;
        private System.Windows.Forms.DataGridView dgvIssues;
        private System.Windows.Forms.Panel pnlBottomGrid;
        private System.Windows.Forms.Panel pnlSubHeader;
        private System.Windows.Forms.Label lblIssueArticlesTitle;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnArticleAdd;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnArticleEdit;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnArticleRemove;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnArticleDetail;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnArticleExportCsv;
        private System.Windows.Forms.Label lblEmptyNotice;
        private System.Windows.Forms.DataGridView dgvArticlesInIssue;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnPreparation;
        private Components.RightAlignedFlowLayoutPanel flpActions;
        private Components.RightAlignedFlowLayoutPanel flpSubActions;
    }
}
