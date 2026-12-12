namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcQuanLyNguoiDung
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
            pnlAdvancedFilters = new Panel();
            flpAdvancedFilters = new FlowLayoutPanel();
            lblRole = new Label();
            cboRole = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            lblStatus = new Label();
            cboStatus = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            pnlSearchRow = new Panel();
            tlpSearch = new TableLayoutPanel();
            txtSearch = new TextBox();
            btnToggleFilters = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnResetFilter = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlTitleRow = new Panel();
            flpTopActions = new FlowLayoutPanel();
            btnAdd = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnRefresh = new QL_TapChi_WinForms.UI.Components.ModernButton();
            lblTitle = new Label();
            flpFilters = new FlowLayoutPanel();
            flpActions = new FlowLayoutPanel();
            lblSearch = new Label();
            pnlSpacer = new Panel();
            pnlSelectionBar = new Panel();
            flpUserActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnEdit = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnResetPassword = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnToggle = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnDelete = new QL_TapChi_WinForms.UI.Components.ModernButton();
            lblSelectionStatus = new Label();
            pnlSpacer2 = new Panel();
            pnlGrid = new Panel();
            dgvUsers = new DataGridView();
            pnlToolbar.SuspendLayout();
            pnlAdvancedFilters.SuspendLayout();
            flpAdvancedFilters.SuspendLayout();
            pnlSearchRow.SuspendLayout();
            tlpSearch.SuspendLayout();
            pnlTitleRow.SuspendLayout();
            flpTopActions.SuspendLayout();
            pnlSelectionBar.SuspendLayout();
            flpUserActions.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSize = true;
            pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(pnlAdvancedFilters);
            pnlToolbar.Controls.Add(pnlSearchRow);
            pnlToolbar.Controls.Add(pnlTitleRow);
            pnlToolbar.Controls.Add(flpFilters);
            pnlToolbar.Controls.Add(flpActions);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(16, 16);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(16, 12, 16, 10);
            pnlToolbar.Size = new Size(1268, 144);
            pnlToolbar.TabIndex = 0;
            // 
            // pnlAdvancedFilters
            // 
            pnlAdvancedFilters.Controls.Add(flpAdvancedFilters);
            pnlAdvancedFilters.Dock = DockStyle.Top;
            pnlAdvancedFilters.Location = new Point(16, 92);
            pnlAdvancedFilters.Name = "pnlAdvancedFilters";
            pnlAdvancedFilters.Padding = new Padding(0, 6, 0, 0);
            pnlAdvancedFilters.Size = new Size(1236, 42);
            pnlAdvancedFilters.TabIndex = 2;
            pnlAdvancedFilters.Visible = false;
            // 
            // flpAdvancedFilters
            // 
            flpAdvancedFilters.Controls.Add(lblRole);
            flpAdvancedFilters.Controls.Add(cboRole);
            flpAdvancedFilters.Controls.Add(lblStatus);
            flpAdvancedFilters.Controls.Add(cboStatus);
            flpAdvancedFilters.Dock = DockStyle.Fill;
            flpAdvancedFilters.Location = new Point(0, 6);
            flpAdvancedFilters.Name = "flpAdvancedFilters";
            flpAdvancedFilters.Size = new Size(1236, 36);
            flpAdvancedFilters.TabIndex = 0;
            flpAdvancedFilters.WrapContents = false;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(100, 116, 139);
            lblRole.Location = new Point(0, 4);
            lblRole.Margin = new Padding(0, 4, 6, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(57, 19);
            lblRole.TabIndex = 0;
            lblRole.Text = "Vai trò:";
            // 
            // cboRole
            // 
            cboRole.AccessibleDescription = "";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 10.5F);
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(63, 0);
            cboRole.Margin = new Padding(0, 0, 24, 0);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(210, 27);
            cboRole.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Location = new Point(297, 4);
            lblStatus.Margin = new Padding(0, 4, 6, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(80, 19);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Trạng thái:";
            // 
            // cboStatus
            // 
            cboStatus.AccessibleDescription = "";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10.5F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(383, 0);
            cboStatus.Margin = new Padding(0);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(180, 27);
            cboStatus.TabIndex = 3;
            // 
            // pnlSearchRow
            // 
            pnlSearchRow.Controls.Add(tlpSearch);
            pnlSearchRow.Dock = DockStyle.Top;
            pnlSearchRow.Location = new Point(16, 52);
            pnlSearchRow.Name = "pnlSearchRow";
            pnlSearchRow.Padding = new Padding(0, 6, 0, 0);
            pnlSearchRow.Size = new Size(1236, 40);
            pnlSearchRow.TabIndex = 1;
            // 
            // tlpSearch
            // 
            tlpSearch.ColumnCount = 3;
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle());
            tlpSearch.ColumnStyles.Add(new ColumnStyle());
            tlpSearch.Controls.Add(txtSearch, 0, 0);
            tlpSearch.Controls.Add(btnToggleFilters, 1, 0);
            tlpSearch.Controls.Add(btnResetFilter, 2, 0);
            tlpSearch.Dock = DockStyle.Fill;
            tlpSearch.Location = new Point(0, 6);
            tlpSearch.Name = "tlpSearch";
            tlpSearch.RowCount = 1;
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearch.Size = new Size(1236, 34);
            tlpSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(0, 0);
            txtSearch.Margin = new Padding(0, 0, 8, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(1060, 26);
            txtSearch.TabIndex = 0;
            // 
            // btnToggleFilters
            // 
            btnToggleFilters.AutoSize = true;
            btnToggleFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnToggleFilters.BackColor = Color.White;
            btnToggleFilters.BorderColor = Color.FromArgb(203, 213, 225);
            btnToggleFilters.BorderRadius = 6;
            btnToggleFilters.Dock = DockStyle.Fill;
            btnToggleFilters.FlatStyle = FlatStyle.Flat;
            btnToggleFilters.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleFilters.ForeColor = Color.FromArgb(15, 23, 42);
            btnToggleFilters.HoverColor = Color.FromArgb(45, 80, 125);
            btnToggleFilters.Location = new Point(1068, 0);
            btnToggleFilters.Margin = new Padding(0, 0, 8, 0);
            btnToggleFilters.Name = "btnToggleFilters";
            btnToggleFilters.NormalColor = Color.FromArgb(58, 100, 151);
            btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
            btnToggleFilters.PressedColor = Color.FromArgb(30, 60, 100);
            btnToggleFilters.Size = new Size(80, 34);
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
            btnResetFilter.Dock = DockStyle.Fill;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnResetFilter.ForeColor = Color.FromArgb(15, 23, 42);
            btnResetFilter.HoverColor = Color.FromArgb(45, 80, 125);
            btnResetFilter.Location = new Point(1156, 0);
            btnResetFilter.Margin = new Padding(0);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.NormalColor = Color.FromArgb(58, 100, 151);
            btnResetFilter.Padding = new Padding(12, 0, 12, 0);
            btnResetFilter.PressedColor = Color.FromArgb(30, 60, 100);
            btnResetFilter.Size = new Size(80, 34);
            btnResetFilter.TabIndex = 2;
            btnResetFilter.Text = "Bỏ lọc";
            btnResetFilter.UseConfiguredColors = false;
            btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // pnlTitleRow
            // 
            pnlTitleRow.Controls.Add(flpTopActions);
            pnlTitleRow.Controls.Add(lblTitle);
            pnlTitleRow.Dock = DockStyle.Top;
            pnlTitleRow.Location = new Point(16, 12);
            pnlTitleRow.Name = "pnlTitleRow";
            pnlTitleRow.Size = new Size(1236, 40);
            pnlTitleRow.TabIndex = 0;
            // 
            // flpTopActions
            // 
            flpTopActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            flpTopActions.AutoSize = true;
            flpTopActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTopActions.Controls.Add(btnAdd);
            flpTopActions.Controls.Add(btnRefresh);
            flpTopActions.Location = new Point(1005, 0);
            flpTopActions.Name = "flpTopActions";
            flpTopActions.Size = new Size(231, 40);
            flpTopActions.TabIndex = 1;
            flpTopActions.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = Color.FromArgb(29, 161, 242);
            btnAdd.BorderColor = Color.Transparent;
            btnAdd.BorderRadius = 6;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.HoverColor = Color.FromArgb(45, 80, 125);
            btnAdd.Location = new Point(0, 0);
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.NormalColor = Color.FromArgb(58, 100, 151);
            btnAdd.Padding = new Padding(14, 0, 14, 0);
            btnAdd.PressedColor = Color.FromArgb(30, 60, 100);
            btnAdd.Size = new Size(128, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Tạo tài khoản";
            btnAdd.UseConfiguredColors = false;
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.White;
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.BorderRadius = 6;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(15, 23, 42);
            btnRefresh.HoverColor = Color.FromArgb(45, 80, 125);
            btnRefresh.Location = new Point(136, 0);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NormalColor = Color.FromArgb(58, 100, 151);
            btnRefresh.Padding = new Padding(14, 0, 14, 0);
            btnRefresh.PressedColor = Color.FromArgb(30, 60, 100);
            btnRefresh.Size = new Size(95, 40);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseConfiguredColors = false;
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(111, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Tài khoản";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpFilters
            // 
            flpFilters.Location = new Point(0, 0);
            flpFilters.Name = "flpFilters";
            flpFilters.Size = new Size(200, 100);
            flpFilters.TabIndex = 3;
            flpFilters.Visible = false;
            // 
            // flpActions
            // 
            flpActions.Location = new Point(0, 0);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(200, 100);
            flpActions.TabIndex = 4;
            flpActions.Visible = false;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(0, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(100, 23);
            lblSearch.TabIndex = 0;
            lblSearch.Visible = false;
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Top;
            pnlSpacer.Location = new Point(16, 160);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(1268, 8);
            pnlSpacer.TabIndex = 1;
            // 
            // pnlSelectionBar
            // 
            pnlSelectionBar.BackColor = Color.White;
            pnlSelectionBar.Controls.Add(flpUserActions);
            pnlSelectionBar.Controls.Add(lblSelectionStatus);
            pnlSelectionBar.Dock = DockStyle.Top;
            pnlSelectionBar.Location = new Point(16, 168);
            pnlSelectionBar.Name = "pnlSelectionBar";
            pnlSelectionBar.Padding = new Padding(16, 6, 16, 6);
            pnlSelectionBar.Size = new Size(1268, 48);
            pnlSelectionBar.TabIndex = 2;
            // 
            // flpUserActions
            // 
            flpUserActions.AutoSize = true;
            flpUserActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpUserActions.Controls.Add(btnEdit);
            flpUserActions.Controls.Add(btnResetPassword);
            flpUserActions.Controls.Add(btnToggle);
            flpUserActions.Controls.Add(btnDelete);
            flpUserActions.Dock = DockStyle.Right;
            flpUserActions.Location = new Point(664, 6);
            flpUserActions.Name = "flpUserActions";
            flpUserActions.Size = new Size(588, 36);
            flpUserActions.TabIndex = 1;
            flpUserActions.Visible = false;
            flpUserActions.WrapContents = false;
            // 
            // btnEdit
            // 
            btnEdit.AutoSize = true;
            btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEdit.BackColor = Color.FromArgb(29, 161, 242);
            btnEdit.BorderColor = Color.Transparent;
            btnEdit.BorderRadius = 6;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.HoverColor = Color.FromArgb(45, 80, 125);
            btnEdit.Location = new Point(0, 0);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.NormalColor = Color.FromArgb(58, 100, 151);
            btnEdit.Padding = new Padding(12, 0, 12, 0);
            btnEdit.PressedColor = Color.FromArgb(30, 60, 100);
            btnEdit.Size = new Size(164, 40);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Thông tin và vai trò";
            btnEdit.UseConfiguredColors = false;
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnResetPassword
            // 
            btnResetPassword.AutoSize = true;
            btnResetPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnResetPassword.BackColor = Color.White;
            btnResetPassword.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetPassword.BorderRadius = 6;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.FromArgb(15, 23, 42);
            btnResetPassword.HoverColor = Color.FromArgb(45, 80, 125);
            btnResetPassword.Location = new Point(172, 0);
            btnResetPassword.Margin = new Padding(0, 0, 8, 0);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.NormalColor = Color.FromArgb(58, 100, 151);
            btnResetPassword.Padding = new Padding(12, 0, 12, 0);
            btnResetPassword.PressedColor = Color.FromArgb(30, 60, 100);
            btnResetPassword.Size = new Size(142, 40);
            btnResetPassword.TabIndex = 1;
            btnResetPassword.Text = "Đặt lại mật khẩu";
            btnResetPassword.UseConfiguredColors = false;
            btnResetPassword.UseVisualStyleBackColor = true;
            // 
            // btnToggle
            // 
            btnToggle.AutoSize = true;
            btnToggle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnToggle.BackColor = Color.White;
            btnToggle.BorderColor = Color.FromArgb(203, 213, 225);
            btnToggle.BorderRadius = 6;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggle.ForeColor = Color.FromArgb(15, 23, 42);
            btnToggle.HoverColor = Color.FromArgb(45, 80, 125);
            btnToggle.Location = new Point(322, 0);
            btnToggle.Margin = new Padding(0, 0, 8, 0);
            btnToggle.Name = "btnToggle";
            btnToggle.NormalColor = Color.FromArgb(58, 100, 151);
            btnToggle.Padding = new Padding(12, 0, 12, 0);
            btnToggle.PressedColor = Color.FromArgb(30, 60, 100);
            btnToggle.Size = new Size(133, 40);
            btnToggle.TabIndex = 2;
            btnToggle.Text = "Khóa tài khoản";
            btnToggle.UseConfiguredColors = false;
            btnToggle.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.AutoSize = true;
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.BackColor = Color.FromArgb(254, 242, 242);
            btnDelete.BorderColor = Color.FromArgb(254, 202, 202);
            btnDelete.BorderRadius = 6;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(220, 38, 38);
            btnDelete.HoverColor = Color.FromArgb(45, 80, 125);
            btnDelete.Location = new Point(463, 0);
            btnDelete.Margin = new Padding(0);
            btnDelete.Name = "btnDelete";
            btnDelete.NormalColor = Color.FromArgb(58, 100, 151);
            btnDelete.Padding = new Padding(12, 0, 12, 0);
            btnDelete.PressedColor = Color.FromArgb(30, 60, 100);
            btnDelete.Size = new Size(125, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa tài khoản";
            btnDelete.UseConfiguredColors = false;
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblSelectionStatus
            // 
            lblSelectionStatus.AutoEllipsis = true;
            lblSelectionStatus.Dock = DockStyle.Fill;
            lblSelectionStatus.Font = new Font("Segoe UI", 10.5F);
            lblSelectionStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblSelectionStatus.Location = new Point(16, 6);
            lblSelectionStatus.Name = "lblSelectionStatus";
            lblSelectionStatus.Size = new Size(1236, 36);
            lblSelectionStatus.TabIndex = 0;
            lblSelectionStatus.Text = "Chọn một tài khoản trong danh sách để quản lý vai trò và trạng thái.";
            lblSelectionStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSpacer2
            // 
            pnlSpacer2.Dock = DockStyle.Top;
            pnlSpacer2.Location = new Point(16, 216);
            pnlSpacer2.Name = "pnlSpacer2";
            pnlSpacer2.Size = new Size(1268, 8);
            pnlSpacer2.TabIndex = 3;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvUsers);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(16, 224);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(1);
            pnlGrid.Size = new Size(1268, 460);
            pnlGrid.TabIndex = 4;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(1, 1);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1266, 458);
            dgvUsers.TabIndex = 0;
            // 
            // UcQuanLyNguoiDung
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(pnlGrid);
            Controls.Add(pnlSpacer2);
            Controls.Add(pnlSelectionBar);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlToolbar);
            Font = new Font("Segoe UI", 10.5F);
            Name = "UcQuanLyNguoiDung";
            Padding = new Padding(16);
            Size = new Size(1300, 700);
            pnlToolbar.ResumeLayout(false);
            pnlAdvancedFilters.ResumeLayout(false);
            flpAdvancedFilters.ResumeLayout(false);
            flpAdvancedFilters.PerformLayout();
            pnlSearchRow.ResumeLayout(false);
            tlpSearch.ResumeLayout(false);
            tlpSearch.PerformLayout();
            pnlTitleRow.ResumeLayout(false);
            pnlTitleRow.PerformLayout();
            flpTopActions.ResumeLayout(false);
            flpTopActions.PerformLayout();
            pnlSelectionBar.ResumeLayout(false);
            pnlSelectionBar.PerformLayout();
            flpUserActions.ResumeLayout(false);
            flpUserActions.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlTitleRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flpTopActions;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAdd;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRefresh;

        private System.Windows.Forms.Panel pnlSearchRow;
        private System.Windows.Forms.TableLayoutPanel tlpSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnToggleFilters;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnResetFilter;

        private System.Windows.Forms.Panel pnlAdvancedFilters;
        private System.Windows.Forms.FlowLayoutPanel flpAdvancedFilters;
        private System.Windows.Forms.Label lblRole;
        private QL_TapChi_WinForms.UI.Components.ContentComboBox cboRole;
        private System.Windows.Forms.Label lblStatus;
        private QL_TapChi_WinForms.UI.Components.ContentComboBox cboStatus;

        private System.Windows.Forms.Panel pnlSpacer;

        private System.Windows.Forms.Panel pnlSelectionBar;
        private System.Windows.Forms.Label lblSelectionStatus;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnEdit;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnResetPassword;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnToggle;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnDelete;

        private System.Windows.Forms.Panel pnlSpacer2;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvUsers;

        private System.Windows.Forms.FlowLayoutPanel flpFilters;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Label lblSearch;
        private Components.RightAlignedFlowLayoutPanel flpUserActions;
    }
}
