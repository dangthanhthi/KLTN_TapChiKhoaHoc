namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcQuanLyChuyenNganh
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
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlTitleRow = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblBadgeReadOnly = new System.Windows.Forms.Label();
            flpTopActions = new System.Windows.Forms.FlowLayoutPanel();
            btnAdd = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnRefresh = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlSearchRow = new System.Windows.Forms.Panel();
            tlpSearch = new System.Windows.Forms.TableLayoutPanel();
            txtSearch = new System.Windows.Forms.TextBox();
            btnResetFilter = new QL_TapChi_WinForms.UI.Components.ModernButton();
            flpActions = new System.Windows.Forms.FlowLayoutPanel();
            lblSearch = new System.Windows.Forms.Label();
            pnlSpacer = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            pnlGridContainer = new System.Windows.Forms.Panel();
            pnlGridBox = new System.Windows.Forms.Panel();
            dgvCategories = new System.Windows.Forms.DataGridView();
            splitter = new System.Windows.Forms.Splitter();
            pnlRightEditor = new System.Windows.Forms.Panel();
            pnlEditorEmpty = new System.Windows.Forms.Panel();
            lblEmptyNotice = new System.Windows.Forms.Label();
            pnlEditorContent = new System.Windows.Forms.Panel();
            lblFormHeader = new System.Windows.Forms.Label();
            lblMaDisplay = new System.Windows.Forms.Label();
            lblTen = new System.Windows.Forms.Label();
            txtTen = new System.Windows.Forms.TextBox();
            pnlGap1 = new System.Windows.Forms.Panel();
            lblMoTa = new System.Windows.Forms.Label();
            txtMoTa = new System.Windows.Forms.TextBox();
            pnlGap2 = new System.Windows.Forms.Panel();
            pnlNotice = new System.Windows.Forms.Panel();
            lblNotice = new System.Windows.Forms.Label();
            pnlGap3 = new System.Windows.Forms.Panel();
            flpFormActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnSave = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlDeleteAction = new System.Windows.Forms.Panel();
            btnDelete = new QL_TapChi_WinForms.UI.Components.ModernButton();

            pnlToolbar.SuspendLayout();
            pnlTitleRow.SuspendLayout();
            flpTopActions.SuspendLayout();
            pnlSearchRow.SuspendLayout();
            tlpSearch.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            pnlGridBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            pnlRightEditor.SuspendLayout();
            pnlEditorEmpty.SuspendLayout();
            pnlEditorContent.SuspendLayout();
            pnlNotice.SuspendLayout();
            flpFormActions.SuspendLayout();
            pnlDeleteAction.SuspendLayout();
            SuspendLayout();

            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSize = true;
            pnlToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            pnlToolbar.BackColor = System.Drawing.Color.White;
            pnlToolbar.Controls.Add(pnlSearchRow);
            pnlToolbar.Controls.Add(pnlTitleRow);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(16, 16);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            pnlToolbar.Size = new System.Drawing.Size(1268, 96);
            pnlToolbar.TabIndex = 0;

            // 
            // lblBadgeReadOnly
            // 
            lblBadgeReadOnly.AutoSize = true;
            lblBadgeReadOnly.BackColor = System.Drawing.Color.Transparent;
            lblBadgeReadOnly.Font = new Font("Segoe UI", 9.5F);
            lblBadgeReadOnly.ForeColor = Color.FromArgb(100, 116, 139);
            lblBadgeReadOnly.Location = new Point(220, 6);
            lblBadgeReadOnly.Name = "lblBadgeReadOnly";
            lblBadgeReadOnly.Padding = new Padding(10, 4, 10, 4);
            lblBadgeReadOnly.Size = new Size(80, 25);
            lblBadgeReadOnly.TabIndex = 2;
            lblBadgeReadOnly.Text = "Chỉ xem";
            lblBadgeReadOnly.Visible = false;
            // 
            // pnlTitleRow
            // 
            pnlTitleRow.Controls.Add(flpTopActions);
            pnlTitleRow.Controls.Add(lblTitle);
            pnlTitleRow.Controls.Add(lblBadgeReadOnly);
            pnlTitleRow.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTitleRow.Location = new System.Drawing.Point(16, 12);
            pnlTitleRow.Name = "pnlTitleRow";
            pnlTitleRow.Size = new System.Drawing.Size(1236, 40);
            pnlTitleRow.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = System.Windows.Forms.DockStyle.Left;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(180, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Chuyên ngành";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // flpTopActions
            // 
            flpTopActions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            flpTopActions.AutoSize = true;
            flpTopActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpTopActions.Controls.Add(btnAdd);
            flpTopActions.Controls.Add(btnRefresh);
            flpTopActions.Location = new System.Drawing.Point(920, 0);
            flpTopActions.Name = "flpTopActions";
            flpTopActions.Size = new System.Drawing.Size(316, 38);
            flpTopActions.TabIndex = 1;
            flpTopActions.WrapContents = false;

            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = System.Drawing.Color.FromArgb(29, 161, 242);
            btnAdd.BorderColor = System.Drawing.Color.Transparent;
            btnAdd.BorderRadius = 6;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(0, 0);
            btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            btnAdd.Size = new System.Drawing.Size(196, 38);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Tạo chuyên ngành";
            btnAdd.UseVisualStyleBackColor = true;

            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = System.Drawing.Color.White;
            btnRefresh.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnRefresh.BorderRadius = 6;
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnRefresh.Location = new System.Drawing.Point(204, 0);
            btnRefresh.Margin = new System.Windows.Forms.Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            btnRefresh.Size = new System.Drawing.Size(108, 38);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = true;

            // 
            // pnlSearchRow
            // 
            pnlSearchRow.Controls.Add(tlpSearch);
            pnlSearchRow.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSearchRow.Location = new System.Drawing.Point(16, 52);
            pnlSearchRow.Name = "pnlSearchRow";
            pnlSearchRow.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            pnlSearchRow.Size = new System.Drawing.Size(1236, 38);
            pnlSearchRow.TabIndex = 1;

            // 
            // tlpSearch
            // 
            tlpSearch.ColumnCount = 2;
            tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            tlpSearch.Controls.Add(txtSearch, 0, 0);
            tlpSearch.Controls.Add(btnResetFilter, 1, 0);
            tlpSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSearch.Location = new System.Drawing.Point(0, 4);
            tlpSearch.Name = "tlpSearch";
            tlpSearch.RowCount = 1;
            tlpSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSearch.Size = new System.Drawing.Size(1236, 34);
            tlpSearch.TabIndex = 0;

            // 
            // txtSearch
            // 
            txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtSearch.Location = new System.Drawing.Point(0, 0);
            txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(1136, 31);
            txtSearch.TabIndex = 0;

            // 
            // btnResetFilter
            // 
            btnResetFilter.AutoSize = true;
            btnResetFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnResetFilter.BackColor = System.Drawing.Color.White;
            btnResetFilter.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnResetFilter.BorderRadius = 6;
            btnResetFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnResetFilter.Location = new System.Drawing.Point(1144, 0);
            btnResetFilter.Margin = new System.Windows.Forms.Padding(0);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btnResetFilter.Size = new System.Drawing.Size(92, 34);
            btnResetFilter.TabIndex = 1;
            btnResetFilter.Text = "Bỏ lọc";
            btnResetFilter.UseVisualStyleBackColor = true;

            // 
            // flpActions & lblSearch (preserved for compatibility)
            // 
            flpActions.Visible = false;
            lblSearch.Visible = false;

            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSpacer.Height = 8;
            pnlSpacer.Location = new System.Drawing.Point(16, 112);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new System.Drawing.Size(1268, 8);
            pnlSpacer.TabIndex = 1;

            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlGridContainer);
            pnlBody.Controls.Add(splitter);
            pnlBody.Controls.Add(pnlRightEditor);
            pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBody.Location = new System.Drawing.Point(16, 120);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new System.Drawing.Size(1268, 564);
            pnlBody.TabIndex = 2;

            // 
            // pnlGridContainer
            // 
            pnlGridContainer.Controls.Add(pnlGridBox);
            pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlGridContainer.Location = new System.Drawing.Point(0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);
            pnlGridContainer.Size = new System.Drawing.Size(880, 564);
            pnlGridContainer.TabIndex = 0;

            // 
            // pnlGridBox
            // 
            pnlGridBox.BackColor = System.Drawing.Color.White;
            pnlGridBox.Controls.Add(dgvCategories);
            pnlGridBox.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlGridBox.Location = new System.Drawing.Point(0, 0);
            pnlGridBox.Name = "pnlGridBox";
            pnlGridBox.Padding = new System.Windows.Forms.Padding(1);
            pnlGridBox.Size = new System.Drawing.Size(874, 564);
            pnlGridBox.TabIndex = 0;

            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AllowUserToResizeRows = false;
            dgvCategories.BackgroundColor = System.Drawing.Color.White;
            dgvCategories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvCategories.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvCategories.Location = new System.Drawing.Point(1, 1);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new System.Drawing.Size(872, 562);
            dgvCategories.TabIndex = 0;

            // 
            // splitter
            // 
            splitter.Dock = System.Windows.Forms.DockStyle.Right;
            splitter.Location = new System.Drawing.Point(880, 0);
            splitter.MinExtra = 340;
            splitter.MinSize = 280;
            splitter.Name = "splitter";
            splitter.Size = new System.Drawing.Size(8, 564);
            splitter.TabIndex = 1;
            splitter.TabStop = false;

            // 
            // pnlRightEditor
            // 
            pnlRightEditor.BackColor = System.Drawing.Color.White;
            pnlRightEditor.Controls.Add(pnlEditorContent);
            pnlRightEditor.Controls.Add(pnlEditorEmpty);
            pnlRightEditor.Dock = System.Windows.Forms.DockStyle.Right;
            pnlRightEditor.Location = new System.Drawing.Point(888, 0);
            pnlRightEditor.Name = "pnlRightEditor";
            pnlRightEditor.Size = new System.Drawing.Size(380, 564);
            pnlRightEditor.TabIndex = 2;

            // 
            // pnlEditorEmpty
            // 
            pnlEditorEmpty.Controls.Add(lblEmptyNotice);
            pnlEditorEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlEditorEmpty.Location = new System.Drawing.Point(0, 0);
            pnlEditorEmpty.Name = "pnlEditorEmpty";
            pnlEditorEmpty.Padding = new System.Windows.Forms.Padding(24);
            pnlEditorEmpty.Size = new System.Drawing.Size(380, 564);
            pnlEditorEmpty.TabIndex = 0;

            // 
            // lblEmptyNotice
            // 
            lblEmptyNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            lblEmptyNotice.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblEmptyNotice.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblEmptyNotice.Location = new System.Drawing.Point(24, 24);
            lblEmptyNotice.Name = "lblEmptyNotice";
            lblEmptyNotice.Size = new System.Drawing.Size(332, 516);
            lblEmptyNotice.TabIndex = 0;
            lblEmptyNotice.Text = "Chọn một chuyên ngành trong danh sách để xem thông tin hoặc bấm \"+ Tạo chuyên ngành\" để thêm mới.";
            lblEmptyNotice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlEditorContent
            // 
            pnlEditorContent.AutoScroll = true;
            pnlEditorContent.Controls.Add(pnlDeleteAction);
            pnlEditorContent.Controls.Add(flpFormActions);
            pnlEditorContent.Controls.Add(pnlGap3);
            pnlEditorContent.Controls.Add(pnlNotice);
            pnlEditorContent.Controls.Add(pnlGap2);
            pnlEditorContent.Controls.Add(txtMoTa);
            pnlEditorContent.Controls.Add(lblMoTa);
            pnlEditorContent.Controls.Add(pnlGap1);
            pnlEditorContent.Controls.Add(txtTen);
            pnlEditorContent.Controls.Add(lblTen);
            pnlEditorContent.Controls.Add(lblMaDisplay);
            pnlEditorContent.Controls.Add(lblFormHeader);
            pnlEditorContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlEditorContent.Location = new System.Drawing.Point(0, 0);
            pnlEditorContent.Name = "pnlEditorContent";
            pnlEditorContent.Padding = new System.Windows.Forms.Padding(18);
            pnlEditorContent.Size = new System.Drawing.Size(380, 564);
            pnlEditorContent.TabIndex = 1;
            pnlEditorContent.Visible = false;

            // 
            // lblFormHeader
            // 
            lblFormHeader.AutoSize = true;
            lblFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
            lblFormHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblFormHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblFormHeader.Location = new System.Drawing.Point(18, 18);
            lblFormHeader.Margin = new System.Windows.Forms.Padding(0);
            lblFormHeader.Name = "lblFormHeader";
            lblFormHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            lblFormHeader.Size = new System.Drawing.Size(248, 34);
            lblFormHeader.TabIndex = 0;
            lblFormHeader.Text = "Thông tin chuyên ngành";

            // 
            // lblMaDisplay
            // 
            lblMaDisplay.AutoSize = true;
            lblMaDisplay.Dock = System.Windows.Forms.DockStyle.Top;
            lblMaDisplay.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblMaDisplay.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblMaDisplay.Location = new System.Drawing.Point(18, 52);
            lblMaDisplay.Margin = new System.Windows.Forms.Padding(0);
            lblMaDisplay.Name = "lblMaDisplay";
            lblMaDisplay.Padding = new System.Windows.Forms.Padding(0, 0, 0, 14);
            lblMaDisplay.Size = new System.Drawing.Size(130, 37);
            lblMaDisplay.TabIndex = 1;
            lblMaDisplay.Text = "Mã: CN-001";

            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Dock = System.Windows.Forms.DockStyle.Top;
            lblTen.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTen.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTen.Location = new System.Drawing.Point(18, 89);
            lblTen.Margin = new System.Windows.Forms.Padding(0);
            lblTen.Name = "lblTen";
            lblTen.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            lblTen.Size = new System.Drawing.Size(201, 29);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên chuyên ngành *:";

            // 
            // txtTen
            // 
            txtTen.Dock = System.Windows.Forms.DockStyle.Top;
            txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTen.Location = new System.Drawing.Point(18, 118);
            txtTen.MaxLength = 255;
            txtTen.Name = "txtTen";
            txtTen.Size = new System.Drawing.Size(344, 31);
            txtTen.TabIndex = 3;

            // 
            // pnlGap1
            // 
            pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            pnlGap1.Height = 10;
            pnlGap1.Location = new System.Drawing.Point(18, 149);
            pnlGap1.Name = "pnlGap1";
            pnlGap1.Size = new System.Drawing.Size(344, 10);
            pnlGap1.TabIndex = 4;

            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Dock = System.Windows.Forms.DockStyle.Top;
            lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblMoTa.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblMoTa.Location = new System.Drawing.Point(18, 159);
            lblMoTa.Margin = new System.Windows.Forms.Padding(0);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            lblMoTa.Size = new System.Drawing.Size(68, 29);
            lblMoTa.TabIndex = 5;
            lblMoTa.Text = "Mô tả:";

            // 
            // txtMoTa
            // 
            txtMoTa.Dock = System.Windows.Forms.DockStyle.Top;
            txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMoTa.Location = new System.Drawing.Point(18, 188);
            txtMoTa.MaxLength = 500;
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtMoTa.Size = new System.Drawing.Size(344, 95);
            txtMoTa.TabIndex = 6;

            // 
            // pnlGap2
            // 
            pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            pnlGap2.Height = 12;
            pnlGap2.Location = new System.Drawing.Point(18, 283);
            pnlGap2.Name = "pnlGap2";
            pnlGap2.Size = new System.Drawing.Size(344, 12);
            pnlGap2.TabIndex = 7;

            // 
            // pnlNotice
            // 
            pnlNotice.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            pnlNotice.Controls.Add(lblNotice);
            pnlNotice.Dock = System.Windows.Forms.DockStyle.Top;
            pnlNotice.Location = new System.Drawing.Point(18, 295);
            pnlNotice.Name = "pnlNotice";
            pnlNotice.Padding = new System.Windows.Forms.Padding(10);
            pnlNotice.Size = new System.Drawing.Size(344, 66);
            pnlNotice.TabIndex = 8;

            // 
            // lblNotice
            // 
            lblNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNotice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblNotice.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblNotice.Location = new System.Drawing.Point(10, 10);
            lblNotice.Name = "lblNotice";
            lblNotice.Size = new System.Drawing.Size(324, 46);
            lblNotice.TabIndex = 0;
            lblNotice.Text = "Lưu ý: Không thể xóa chuyên ngành đã có bài báo khoa học liên kết.";

            // 
            // pnlGap3
            // 
            pnlGap3.Dock = System.Windows.Forms.DockStyle.Top;
            pnlGap3.Height = 14;
            pnlGap3.Location = new System.Drawing.Point(18, 361);
            pnlGap3.Name = "pnlGap3";
            pnlGap3.Size = new System.Drawing.Size(344, 14);
            pnlGap3.TabIndex = 9;

            // 
            // flpFormActions
            // 
            flpFormActions.AutoSize = true;
            flpFormActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpFormActions.Controls.Add(btnSave);
            flpFormActions.Controls.Add(btnCancel);
            flpFormActions.Dock = System.Windows.Forms.DockStyle.Top;
            flpFormActions.Location = new System.Drawing.Point(18, 375);
            flpFormActions.Name = "flpFormActions";
            flpFormActions.Size = new System.Drawing.Size(344, 38);
            flpFormActions.TabIndex = 10;
            flpFormActions.WrapContents = false;

            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnSave.BackColor = System.Drawing.Color.FromArgb(29, 161, 242);
            btnSave.BorderColor = System.Drawing.Color.Transparent;
            btnSave.BorderRadius = 6;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(0, 0);
            btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            btnSave.Size = new System.Drawing.Size(126, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Lưu thay đổi";
            btnSave.UseVisualStyleBackColor = true;

            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = System.Drawing.Color.White;
            btnCancel.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 6;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnCancel.Location = new System.Drawing.Point(134, 0);
            btnCancel.Margin = new System.Windows.Forms.Padding(0);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            btnCancel.Size = new System.Drawing.Size(96, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Bỏ thay đổi";
            btnCancel.UseVisualStyleBackColor = true;

            // 
            // pnlDeleteAction
            // 
            pnlDeleteAction.Controls.Add(btnDelete);
            pnlDeleteAction.Dock = System.Windows.Forms.DockStyle.Top;
            pnlDeleteAction.Location = new System.Drawing.Point(18, 413);
            pnlDeleteAction.Name = "pnlDeleteAction";
            pnlDeleteAction.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            pnlDeleteAction.Size = new System.Drawing.Size(344, 52);
            pnlDeleteAction.TabIndex = 11;

            // 
            // btnDelete
            // 
            btnDelete.AutoSize = true;
            btnDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnDelete.BorderColor = System.Drawing.Color.Transparent;
            btnDelete.BorderRadius = 6;
            btnDelete.Dock = System.Windows.Forms.DockStyle.Left;
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location = new System.Drawing.Point(0, 14);
            btnDelete.Margin = new System.Windows.Forms.Padding(0);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            btnDelete.Size = new System.Drawing.Size(156, 38);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Xóa chuyên ngành";
            btnDelete.UseVisualStyleBackColor = true;

            // 
            // UcQuanLyChuyenNganh
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(pnlBody);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlToolbar);
            Font = new System.Drawing.Font("Segoe UI", 10.5F);
            Name = "UcQuanLyChuyenNganh";
            Padding = new System.Windows.Forms.Padding(16);
            Size = new System.Drawing.Size(1300, 700);

            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlTitleRow.ResumeLayout(false);
            pnlTitleRow.PerformLayout();
            flpTopActions.ResumeLayout(false);
            flpTopActions.PerformLayout();
            pnlSearchRow.ResumeLayout(false);
            tlpSearch.ResumeLayout(false);
            tlpSearch.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            pnlGridBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            pnlRightEditor.ResumeLayout(false);
            pnlEditorEmpty.ResumeLayout(false);
            pnlEditorContent.ResumeLayout(false);
            pnlEditorContent.PerformLayout();
            pnlNotice.ResumeLayout(false);
            flpFormActions.ResumeLayout(false);
            flpFormActions.PerformLayout();
            pnlDeleteAction.ResumeLayout(false);
            pnlDeleteAction.PerformLayout();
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
        private QL_TapChi_WinForms.UI.Components.ModernButton btnResetFilter;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlGridContainer;
        private System.Windows.Forms.Panel pnlGridBox;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Splitter splitter;
        private System.Windows.Forms.Panel pnlRightEditor;
        private System.Windows.Forms.Panel pnlEditorEmpty;
        private System.Windows.Forms.Label lblEmptyNotice;
        private System.Windows.Forms.Panel pnlEditorContent;
        private System.Windows.Forms.Label lblFormHeader;
        private System.Windows.Forms.Label lblMaDisplay;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Panel pnlGap1;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.Panel pnlNotice;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Panel pnlGap3;
        private System.Windows.Forms.FlowLayoutPanel flpFormActions;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnSave;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private System.Windows.Forms.Panel pnlDeleteAction;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnDelete;
        private System.Windows.Forms.Label lblBadgeReadOnly;
    }
}
