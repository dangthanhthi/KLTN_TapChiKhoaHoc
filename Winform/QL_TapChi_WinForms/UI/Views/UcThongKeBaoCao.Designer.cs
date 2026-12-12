namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcThongKeBaoCao
    {
        private System.ComponentModel.IContainer components = null!;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            root = new System.Windows.Forms.TableLayoutPanel();
            pnlHeader = new System.Windows.Forms.TableLayoutPanel();
            lblTitle = new System.Windows.Forms.Label();
            flpActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnExportArticles = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnExportSummary = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlFilterBar = new System.Windows.Forms.FlowLayoutPanel();
            lblPeriod = new System.Windows.Forms.Label();
            btnPrevMonth = new QL_TapChi_WinForms.UI.Components.ModernButton();
            cboMonth = new System.Windows.Forms.ComboBox();
            cboYear = new System.Windows.Forms.ComboBox();
            btnNextMonth = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnCurrentMonth = new QL_TapChi_WinForms.UI.Components.ModernButton();
            _reload = new QL_TapChi_WinForms.UI.Components.ModernButton();
            _notice = new System.Windows.Forms.Label();
            tabMain = new System.Windows.Forms.TabControl();
            tabMonthly = new System.Windows.Forms.TabPage();
            pnlMonthly = new System.Windows.Forms.Panel();
            pnlMonthlyTable = new System.Windows.Forms.Panel();
            dgvMonthlyMetrics = new System.Windows.Forms.DataGridView();
            colMetricWork = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMetricCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMetricUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMetricDefinition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblMonthlyScopeNote = new System.Windows.Forms.Label();
            lblMonthlyTableTitle = new System.Windows.Forms.Label();
            tblMonthlyCards = new System.Windows.Forms.TableLayoutPanel();
            cardReceived = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardInvitations = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardEvaluations = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardDecisions = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            tabManuscripts = new System.Windows.Forms.TabPage();
            _tables = new System.Windows.Forms.TableLayoutPanel();
            pnlLeft = new System.Windows.Forms.Panel();
            dgvStatus = new System.Windows.Forms.DataGridView();
            colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSoLuongStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblStatusTitle = new System.Windows.Forms.Label();
            pnlRight = new System.Windows.Forms.Panel();
            dgvCategory = new System.Windows.Forms.DataGridView();
            colChuyenNganh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSoLuongCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblCatTitle = new System.Windows.Forms.Label();
            tabReviewers = new System.Windows.Forms.TabPage();
            pnlReviewers = new System.Windows.Forms.Panel();
            dgvReviewers = new System.Windows.Forms.DataGridView();
            colRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colReviewerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colReviewerDonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInvitations = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDeclined = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDeclineRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblReviewersScopeNote = new System.Windows.Forms.Label();
            pnlReviewersHeader = new System.Windows.Forms.TableLayoutPanel();
            lblReviewersTitle = new System.Windows.Forms.Label();
            chkReviewersAllTime = new System.Windows.Forms.CheckBox();
            root.SuspendLayout();
            pnlHeader.SuspendLayout();
            flpActions.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            tabMain.SuspendLayout();
            tabMonthly.SuspendLayout();
            pnlMonthly.SuspendLayout();
            pnlMonthlyTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonthlyMetrics).BeginInit();
            tblMonthlyCards.SuspendLayout();
            tabManuscripts.SuspendLayout();
            _tables.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatus).BeginInit();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategory).BeginInit();
            tabReviewers.SuspendLayout();
            pnlReviewers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReviewers).BeginInit();
            pnlReviewersHeader.SuspendLayout();
            SuspendLayout();
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            root.Controls.Add(pnlHeader, 0, 0);
            root.Controls.Add(pnlFilterBar, 0, 1);
            root.Controls.Add(_notice, 0, 2);
            root.Controls.Add(tabMain, 0, 3);
            root.Dock = System.Windows.Forms.DockStyle.Fill;
            root.Location = new System.Drawing.Point(20, 20);
            root.Margin = new System.Windows.Forms.Padding(0);
            root.Name = "root";
            root.RowCount = 4;
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            root.Size = new System.Drawing.Size(1318, 676);
            root.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.AutoSize = true;
            pnlHeader.ColumnCount = 2;
            pnlHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            pnlHeader.Controls.Add(lblTitle, 0, 0);
            pnlHeader.Controls.Add(flpActions, 1, 0);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.RowCount = 1;
            pnlHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            pnlHeader.Size = new System.Drawing.Size(1318, 50);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Margin = new System.Windows.Forms.Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1138, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thống kê và báo cáo";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;
            // 
            // flpActions
            // 
            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpActions.BackColor = System.Drawing.Color.Transparent;
            flpActions.Controls.Add(btnExportArticles);
            flpActions.Controls.Add(btnExportSummary);
            flpActions.Dock = System.Windows.Forms.DockStyle.Right;
            flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flpActions.Location = new System.Drawing.Point(1138, 0);
            flpActions.Margin = new System.Windows.Forms.Padding(0);
            flpActions.Name = "flpActions";
            flpActions.Padding = new System.Windows.Forms.Padding(0);
            flpActions.Size = new System.Drawing.Size(180, 50);
            flpActions.TabIndex = 1;
            flpActions.WrapContents = false;
            // 
            // btnExportArticles
            // 
            btnExportArticles.AutoSize = true;
            btnExportArticles.BackColor = System.Drawing.Color.Transparent;
            btnExportArticles.BorderColor = System.Drawing.Color.Transparent;
            btnExportArticles.BorderRadius = 5;
            btnExportArticles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportArticles.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnExportArticles.ForeColor = System.Drawing.Color.White;
            btnExportArticles.HoverColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnExportArticles.Location = new System.Drawing.Point(8, 0);
            btnExportArticles.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnExportArticles.MinimumSize = new System.Drawing.Size(160, 44);
            btnExportArticles.Name = "btnExportArticles";
            btnExportArticles.NormalColor = System.Drawing.Color.FromArgb(2, 132, 199);
            btnExportArticles.Padding = new System.Windows.Forms.Padding(16, 6, 16, 6);
            btnExportArticles.PressedColor = System.Drawing.Color.FromArgb(7, 89, 133);
            btnExportArticles.Size = new System.Drawing.Size(172, 44);
            btnExportArticles.TabIndex = 0;
            btnExportArticles.Text = "Xuất báo cáo ▾";
            btnExportArticles.UseConfiguredColors = true;
            btnExportArticles.UseVisualStyleBackColor = true;
            // 
            // btnExportSummary
            // 
            btnExportSummary.AutoSize = true;
            btnExportSummary.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnExportSummary.Location = new System.Drawing.Point(0, 0);
            btnExportSummary.Margin = new System.Windows.Forms.Padding(0);
            btnExportSummary.Name = "btnExportSummary";
            btnExportSummary.Size = new System.Drawing.Size(0, 0);
            btnExportSummary.TabIndex = 1;
            btnExportSummary.UseConfiguredColors = true;
            btnExportSummary.Visible = false;
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.AutoSize = true;
            pnlFilterBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            pnlFilterBar.BackColor = System.Drawing.Color.Transparent;
            pnlFilterBar.Controls.Add(lblPeriod);
            pnlFilterBar.Controls.Add(btnPrevMonth);
            pnlFilterBar.Controls.Add(cboMonth);
            pnlFilterBar.Controls.Add(cboYear);
            pnlFilterBar.Controls.Add(btnNextMonth);
            pnlFilterBar.Controls.Add(btnCurrentMonth);
            pnlFilterBar.Controls.Add(_reload);
            pnlFilterBar.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlFilterBar.Location = new System.Drawing.Point(0, 54);
            pnlFilterBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new System.Drawing.Size(1318, 52);
            pnlFilterBar.TabIndex = 1;
            pnlFilterBar.WrapContents = true;
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = false;
            lblPeriod.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblPeriod.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblPeriod.Location = new System.Drawing.Point(0, 2);
            lblPeriod.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new System.Drawing.Size(120, 44);
            lblPeriod.TabIndex = 0;
            lblPeriod.Text = "Kỳ báo cáo:";
            lblPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblPeriod.UseMnemonic = false;
            // 
            // btnPrevMonth
            // 
            btnPrevMonth.AutoSize = false;
            btnPrevMonth.BackColor = System.Drawing.Color.Transparent;
            btnPrevMonth.BorderColor = System.Drawing.Color.Transparent;
            btnPrevMonth.BorderRadius = 4;
            btnPrevMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPrevMonth.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnPrevMonth.ForeColor = System.Drawing.Color.White;
            btnPrevMonth.HoverColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnPrevMonth.Location = new System.Drawing.Point(111, 2);
            btnPrevMonth.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            btnPrevMonth.MinimumSize = new System.Drawing.Size(46, 44);
            btnPrevMonth.Name = "btnPrevMonth";
            btnPrevMonth.NormalColor = System.Drawing.Color.FromArgb(2, 132, 199);
            btnPrevMonth.Padding = new System.Windows.Forms.Padding(0);
            btnPrevMonth.PressedColor = System.Drawing.Color.FromArgb(7, 89, 133);
            btnPrevMonth.Size = new System.Drawing.Size(46, 44);
            btnPrevMonth.TabIndex = 1;
            btnPrevMonth.Text = "◀";
            btnPrevMonth.UseConfiguredColors = true;
            btnPrevMonth.UseVisualStyleBackColor = true;
            // 
            // cboMonth
            // 
            cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboMonth.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboMonth.FormattingEnabled = true;
            cboMonth.Location = new System.Drawing.Point(174, 2);
            cboMonth.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new System.Drawing.Size(140, 44);
            cboMonth.TabIndex = 2;
            // 
            // cboYear
            // 
            cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboYear.Font = new System.Drawing.Font("Segoe UI", 13F);
            cboYear.FormattingEnabled = true;
            cboYear.Location = new System.Drawing.Point(320, 2);
            cboYear.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            cboYear.Name = "cboYear";
            cboYear.Size = new System.Drawing.Size(110, 44);
            cboYear.TabIndex = 3;
            // 
            // btnNextMonth
            // 
            btnNextMonth.AutoSize = false;
            btnNextMonth.BackColor = System.Drawing.Color.Transparent;
            btnNextMonth.BorderColor = System.Drawing.Color.Transparent;
            btnNextMonth.BorderRadius = 4;
            btnNextMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNextMonth.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnNextMonth.ForeColor = System.Drawing.Color.White;
            btnNextMonth.HoverColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnNextMonth.Location = new System.Drawing.Point(421, 2);
            btnNextMonth.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            btnNextMonth.MinimumSize = new System.Drawing.Size(46, 44);
            btnNextMonth.Name = "btnNextMonth";
            btnNextMonth.NormalColor = System.Drawing.Color.FromArgb(2, 132, 199);
            btnNextMonth.Padding = new System.Windows.Forms.Padding(0);
            btnNextMonth.PressedColor = System.Drawing.Color.FromArgb(7, 89, 133);
            btnNextMonth.Size = new System.Drawing.Size(46, 44);
            btnNextMonth.TabIndex = 4;
            btnNextMonth.Text = "▶";
            btnNextMonth.UseConfiguredColors = true;
            btnNextMonth.UseVisualStyleBackColor = true;
            // 
            // btnCurrentMonth
            // 
            btnCurrentMonth.AutoSize = false;
            btnCurrentMonth.BackColor = System.Drawing.Color.Transparent;
            btnCurrentMonth.BorderColor = System.Drawing.Color.Transparent;
            btnCurrentMonth.BorderRadius = 4;
            btnCurrentMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCurrentMonth.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnCurrentMonth.ForeColor = System.Drawing.Color.White;
            btnCurrentMonth.HoverColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnCurrentMonth.Location = new System.Drawing.Point(475, 2);
            btnCurrentMonth.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            btnCurrentMonth.MinimumSize = new System.Drawing.Size(156, 44);
            btnCurrentMonth.Name = "btnCurrentMonth";
            btnCurrentMonth.NormalColor = System.Drawing.Color.FromArgb(2, 132, 199);
            btnCurrentMonth.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btnCurrentMonth.PressedColor = System.Drawing.Color.FromArgb(7, 89, 133);
            btnCurrentMonth.Size = new System.Drawing.Size(156, 44);
            btnCurrentMonth.TabIndex = 5;
            btnCurrentMonth.Text = "Tháng này";
            btnCurrentMonth.UseConfiguredColors = true;
            btnCurrentMonth.UseVisualStyleBackColor = true;
            // 
            // _reload
            // 
            _reload.AutoSize = false;
            _reload.BackColor = System.Drawing.Color.Transparent;
            _reload.BorderColor = System.Drawing.Color.Transparent;
            _reload.BorderRadius = 4;
            _reload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            _reload.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            _reload.ForeColor = System.Drawing.Color.White;
            _reload.HoverColor = System.Drawing.Color.FromArgb(3, 105, 161);
            _reload.Location = new System.Drawing.Point(639, 2);
            _reload.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            _reload.MinimumSize = new System.Drawing.Size(136, 44);
            _reload.Name = "_reload";
            _reload.NormalColor = System.Drawing.Color.FromArgb(2, 132, 199);
            _reload.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            _reload.PressedColor = System.Drawing.Color.FromArgb(7, 89, 133);
            _reload.Size = new System.Drawing.Size(136, 44);
            _reload.TabIndex = 6;
            _reload.Text = "Làm mới";
            _reload.UseConfiguredColors = true;
            _reload.UseVisualStyleBackColor = true;
            // 
            // _notice
            // 
            _notice.AutoSize = true;
            _notice.Dock = System.Windows.Forms.DockStyle.Fill;
            _notice.Font = new System.Drawing.Font("Segoe UI", 12F);
            _notice.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            _notice.Location = new System.Drawing.Point(0, 104);
            _notice.Margin = new System.Windows.Forms.Padding(0);
            _notice.Name = "_notice";
            _notice.Size = new System.Drawing.Size(1318, 0);
            _notice.TabIndex = 2;
            _notice.Text = "";
            _notice.UseMnemonic = false;
            _notice.Visible = false;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabMonthly);
            tabMain.Controls.Add(tabManuscripts);
            tabMain.Controls.Add(tabReviewers);
            tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tabMain.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            tabMain.ItemSize = new System.Drawing.Size(210, 44);
            tabMain.Location = new System.Drawing.Point(0, 133);
            tabMain.Margin = new System.Windows.Forms.Padding(0);
            tabMain.Name = "tabMain";
            tabMain.Padding = new System.Drawing.Point(16, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new System.Drawing.Size(1318, 543);
            tabMain.TabIndex = 3;
            // 
            // tabMonthly
            // 
            tabMonthly.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            tabMonthly.Controls.Add(pnlMonthly);
            tabMonthly.Location = new System.Drawing.Point(4, 48);
            tabMonthly.Margin = new System.Windows.Forms.Padding(0);
            tabMonthly.Name = "tabMonthly";
            tabMonthly.Padding = new System.Windows.Forms.Padding(0);
            tabMonthly.Size = new System.Drawing.Size(1310, 491);
            tabMonthly.TabIndex = 0;
            tabMonthly.Text = "Theo tháng";
            // 
            // pnlMonthly
            // 
            pnlMonthly.BackColor = System.Drawing.Color.White;
            pnlMonthly.Controls.Add(pnlMonthlyTable);
            pnlMonthly.Controls.Add(tblMonthlyCards);
            pnlMonthly.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMonthly.Location = new System.Drawing.Point(0, 0);
            pnlMonthly.Margin = new System.Windows.Forms.Padding(0);
            pnlMonthly.Name = "pnlMonthly";
            pnlMonthly.Padding = new System.Windows.Forms.Padding(16);
            pnlMonthly.Size = new System.Drawing.Size(1310, 491);
            pnlMonthly.TabIndex = 0;
            // 
            // pnlMonthlyTable
            // 
            pnlMonthlyTable.Controls.Add(dgvMonthlyMetrics);
            pnlMonthlyTable.Controls.Add(lblMonthlyScopeNote);
            pnlMonthlyTable.Controls.Add(lblMonthlyTableTitle);
            pnlMonthlyTable.Dock = System.Windows.Forms.DockStyle.Top;
            pnlMonthlyTable.Location = new System.Drawing.Point(16, 148);
            pnlMonthlyTable.Margin = new System.Windows.Forms.Padding(0);
            pnlMonthlyTable.Name = "pnlMonthlyTable";
            pnlMonthlyTable.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            pnlMonthlyTable.Size = new System.Drawing.Size(1278, 502);
            pnlMonthlyTable.TabIndex = 1;
            // 
            // dgvMonthlyMetrics
            // 
            dgvMonthlyMetrics.AllowUserToAddRows = false;
            dgvMonthlyMetrics.AllowUserToDeleteRows = false;
            dgvMonthlyMetrics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonthlyMetrics.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvMonthlyMetrics.BackgroundColor = System.Drawing.Color.White;
            dgvMonthlyMetrics.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvMonthlyMetrics.ColumnHeadersHeight = 52;
            dgvMonthlyMetrics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvMonthlyMetrics.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colMetricWork, colMetricCount, colMetricUnit, colMetricDefinition });
            dgvMonthlyMetrics.Dock = System.Windows.Forms.DockStyle.Top;
            dgvMonthlyMetrics.Font = new System.Drawing.Font("Segoe UI", 13F);
            dgvMonthlyMetrics.Location = new System.Drawing.Point(0, 14);
            dgvMonthlyMetrics.Margin = new System.Windows.Forms.Padding(0);
            dgvMonthlyMetrics.Name = "dgvMonthlyMetrics";
            dgvMonthlyMetrics.ReadOnly = true;
            dgvMonthlyMetrics.RowHeadersVisible = false;
            dgvMonthlyMetrics.RowHeadersWidth = 51;
            dgvMonthlyMetrics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMonthlyMetrics.Size = new System.Drawing.Size(1278, 486);
            dgvMonthlyMetrics.TabIndex = 2;
            // 
            // colMetricWork
            // 
            colMetricWork.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            colMetricWork.DefaultCellStyle = dataGridViewCellStyle1;
            colMetricWork.FillWeight = 52F;
            colMetricWork.HeaderText = "Công việc ghi nhận";
            colMetricWork.MinimumWidth = 320;
            colMetricWork.Name = "colMetricWork";
            colMetricWork.ReadOnly = true;
            // 
            // colMetricCount
            // 
            colMetricCount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            colMetricCount.DefaultCellStyle = dataGridViewCellStyle2;
            colMetricCount.FillWeight = 24F;
            colMetricCount.HeaderText = "Số lượng";
            colMetricCount.MinimumWidth = 140;
            colMetricCount.Name = "colMetricCount";
            colMetricCount.ReadOnly = true;
            // 
            // colMetricUnit
            // 
            colMetricUnit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colMetricUnit.DefaultCellStyle = dataGridViewCellStyle7;
            colMetricUnit.FillWeight = 24F;
            colMetricUnit.HeaderText = "Đơn vị";
            colMetricUnit.MinimumWidth = 140;
            colMetricUnit.Name = "colMetricUnit";
            colMetricUnit.ReadOnly = true;
            // 
            // colMetricDefinition
            // 
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            colMetricDefinition.DefaultCellStyle = dataGridViewCellStyle3;
            colMetricDefinition.FillWeight = 48F;
            colMetricDefinition.HeaderText = "Cách tính & Định nghĩa";
            colMetricDefinition.MinimumWidth = 300;
            colMetricDefinition.Name = "colMetricDefinition";
            colMetricDefinition.ReadOnly = true;
            colMetricDefinition.Visible = false;
            // 
            // lblMonthlyScopeNote
            // 
            lblMonthlyScopeNote.Dock = System.Windows.Forms.DockStyle.Top;
            lblMonthlyScopeNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblMonthlyScopeNote.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblMonthlyScopeNote.Location = new System.Drawing.Point(0, 0);
            lblMonthlyScopeNote.Margin = new System.Windows.Forms.Padding(0);
            lblMonthlyScopeNote.Name = "lblMonthlyScopeNote";
            lblMonthlyScopeNote.Size = new System.Drawing.Size(1278, 0);
            lblMonthlyScopeNote.TabIndex = 1;
            lblMonthlyScopeNote.Text = "";
            lblMonthlyScopeNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblMonthlyScopeNote.UseMnemonic = false;
            lblMonthlyScopeNote.Visible = false;
            // 
            // lblMonthlyTableTitle
            // 
            lblMonthlyTableTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblMonthlyTableTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblMonthlyTableTitle.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            lblMonthlyTableTitle.Location = new System.Drawing.Point(0, 0);
            lblMonthlyTableTitle.Margin = new System.Windows.Forms.Padding(0);
            lblMonthlyTableTitle.Name = "lblMonthlyTableTitle";
            lblMonthlyTableTitle.Size = new System.Drawing.Size(1278, 0);
            lblMonthlyTableTitle.TabIndex = 0;
            lblMonthlyTableTitle.Text = "Công việc ghi nhận trong tháng";
            lblMonthlyTableTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblMonthlyTableTitle.UseMnemonic = false;
            lblMonthlyTableTitle.Visible = false;
            // 
            // tblMonthlyCards
            // 
            tblMonthlyCards.ColumnCount = 4;
            tblMonthlyCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblMonthlyCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblMonthlyCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblMonthlyCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tblMonthlyCards.Controls.Add(cardReceived, 0, 0);
            tblMonthlyCards.Controls.Add(cardInvitations, 1, 0);
            tblMonthlyCards.Controls.Add(cardEvaluations, 2, 0);
            tblMonthlyCards.Controls.Add(cardDecisions, 3, 0);
            tblMonthlyCards.Dock = System.Windows.Forms.DockStyle.Top;
            tblMonthlyCards.Location = new System.Drawing.Point(16, 16);
            tblMonthlyCards.Margin = new System.Windows.Forms.Padding(0);
            tblMonthlyCards.Name = "tblMonthlyCards";
            tblMonthlyCards.RowCount = 1;
            tblMonthlyCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tblMonthlyCards.Size = new System.Drawing.Size(1278, 132);
            tblMonthlyCards.TabIndex = 0;
            // 
            // cardReceived
            // 
            cardReceived.AccentColor = System.Drawing.Color.Transparent;
            cardReceived.BackColor = System.Drawing.Color.White;
            cardReceived.BoldTitle = false;
            cardReceived.Cursor = System.Windows.Forms.Cursors.Hand;
            cardReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            cardReceived.InlineValue = false;
            cardReceived.IsSelected = false;
            cardReceived.Location = new System.Drawing.Point(0, 0);
            cardReceived.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            cardReceived.Name = "cardReceived";
            cardReceived.ShowAccentBar = false;
            cardReceived.Size = new System.Drawing.Size(313, 132);
            cardReceived.Subtext = "";
            cardReceived.TabIndex = 0;
            cardReceived.Title = "Tiếp nhận bản thảo";
            cardReceived.TitleFontSize = 13F;
            cardReceived.Value = "—";
            cardReceived.ValueColor = System.Drawing.Color.FromArgb(2, 132, 199);
            cardReceived.ValueFontSize = 32F;
            // 
            // cardInvitations
            // 
            cardInvitations.AccentColor = System.Drawing.Color.Transparent;
            cardInvitations.BackColor = System.Drawing.Color.White;
            cardInvitations.BoldTitle = false;
            cardInvitations.Cursor = System.Windows.Forms.Cursors.Hand;
            cardInvitations.Dock = System.Windows.Forms.DockStyle.Fill;
            cardInvitations.InlineValue = false;
            cardInvitations.IsSelected = false;
            cardInvitations.Location = new System.Drawing.Point(321, 0);
            cardInvitations.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            cardInvitations.Name = "cardInvitations";
            cardInvitations.ShowAccentBar = false;
            cardInvitations.Size = new System.Drawing.Size(313, 132);
            cardInvitations.Subtext = "";
            cardInvitations.TabIndex = 1;
            cardInvitations.Title = "Lời mời phản biện";
            cardInvitations.TitleFontSize = 13F;
            cardInvitations.Value = "—";
            cardInvitations.ValueColor = System.Drawing.Color.FromArgb(2, 132, 199);
            cardInvitations.ValueFontSize = 32F;
            // 
            // cardEvaluations
            // 
            cardEvaluations.AccentColor = System.Drawing.Color.Transparent;
            cardEvaluations.BackColor = System.Drawing.Color.White;
            cardEvaluations.BoldTitle = false;
            cardEvaluations.Cursor = System.Windows.Forms.Cursors.Hand;
            cardEvaluations.Dock = System.Windows.Forms.DockStyle.Fill;
            cardEvaluations.InlineValue = false;
            cardEvaluations.IsSelected = false;
            cardEvaluations.Location = new System.Drawing.Point(642, 0);
            cardEvaluations.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            cardEvaluations.Name = "cardEvaluations";
            cardEvaluations.ShowAccentBar = false;
            cardEvaluations.Size = new System.Drawing.Size(313, 132);
            cardEvaluations.Subtext = "";
            cardEvaluations.TabIndex = 2;
            cardEvaluations.Title = "Kết quả phản biện";
            cardEvaluations.TitleFontSize = 13F;
            cardEvaluations.Value = "—";
            cardEvaluations.ValueColor = System.Drawing.Color.FromArgb(2, 132, 199);
            cardEvaluations.ValueFontSize = 32F;
            // 
            // cardDecisions
            // 
            cardDecisions.AccentColor = System.Drawing.Color.Transparent;
            cardDecisions.BackColor = System.Drawing.Color.White;
            cardDecisions.BoldTitle = false;
            cardDecisions.Cursor = System.Windows.Forms.Cursors.Hand;
            cardDecisions.Dock = System.Windows.Forms.DockStyle.Fill;
            cardDecisions.InlineValue = false;
            cardDecisions.IsSelected = false;
            cardDecisions.Location = new System.Drawing.Point(963, 0);
            cardDecisions.Margin = new System.Windows.Forms.Padding(0);
            cardDecisions.Name = "cardDecisions";
            cardDecisions.ShowAccentBar = false;
            cardDecisions.Size = new System.Drawing.Size(323, 132);
            cardDecisions.Subtext = "";
            cardDecisions.TabIndex = 3;
            cardDecisions.Title = "Quyết định tòa soạn";
            cardDecisions.TitleFontSize = 13F;
            cardDecisions.Value = "—";
            cardDecisions.ValueColor = System.Drawing.Color.FromArgb(2, 132, 199);
            cardDecisions.ValueFontSize = 32F;
            // 
            // tabManuscripts
            // 
            tabManuscripts.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            tabManuscripts.Controls.Add(_tables);
            tabManuscripts.Location = new System.Drawing.Point(4, 40);
            tabManuscripts.Margin = new System.Windows.Forms.Padding(0);
            tabManuscripts.Name = "tabManuscripts";
            tabManuscripts.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            tabManuscripts.Size = new System.Drawing.Size(1310, 499);
            tabManuscripts.TabIndex = 1;
            tabManuscripts.Text = "Tổng hợp";
            // 
            // _tables
            // 
            _tables.ColumnCount = 2;
            _tables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            _tables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            _tables.Controls.Add(pnlLeft, 0, 0);
            _tables.Controls.Add(pnlRight, 1, 0);
            _tables.Dock = System.Windows.Forms.DockStyle.Fill;
            _tables.Location = new System.Drawing.Point(0, 8);
            _tables.Margin = new System.Windows.Forms.Padding(0);
            _tables.Name = "_tables";
            _tables.RowCount = 1;
            _tables.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            _tables.Size = new System.Drawing.Size(1310, 491);
            _tables.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = System.Drawing.Color.White;
            pnlLeft.Controls.Add(dgvStatus);
            pnlLeft.Controls.Add(lblStatusTitle);
            pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlLeft.Location = new System.Drawing.Point(0, 0);
            pnlLeft.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new System.Windows.Forms.Padding(16);
            pnlLeft.Size = new System.Drawing.Size(647, 491);
            pnlLeft.TabIndex = 0;
            // 
            // dgvStatus
            // 
            dgvStatus.AllowUserToAddRows = false;
            dgvStatus.AllowUserToDeleteRows = false;
            dgvStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatus.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvStatus.BackgroundColor = System.Drawing.Color.White;
            dgvStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvStatus.ColumnHeadersHeight = 52;
            dgvStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colTrangThai, colSoLuongStatus });
            dgvStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvStatus.Font = new System.Drawing.Font("Segoe UI", 13F);
            dgvStatus.Location = new System.Drawing.Point(16, 64);
            dgvStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dgvStatus.Name = "dgvStatus";
            dgvStatus.ReadOnly = true;
            dgvStatus.RowHeadersVisible = false;
            dgvStatus.RowHeadersWidth = 51;
            dgvStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvStatus.Size = new System.Drawing.Size(615, 411);
            dgvStatus.TabIndex = 1;
            // 
            // colTrangThai
            // 
            colTrangThai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            colTrangThai.DefaultCellStyle = dataGridViewCellStyle4;
            colTrangThai.FillWeight = 60F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 240;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // colSoLuongStatus
            // 
            colSoLuongStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            colSoLuongStatus.DefaultCellStyle = dataGridViewCellStyle5;
            colSoLuongStatus.FillWeight = 40F;
            colSoLuongStatus.HeaderText = "Số bài";
            colSoLuongStatus.MinimumWidth = 150;
            colSoLuongStatus.Name = "colSoLuongStatus";
            colSoLuongStatus.ReadOnly = true;
            // 
            // lblStatusTitle
            // 
            lblStatusTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblStatusTitle.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            lblStatusTitle.Location = new System.Drawing.Point(16, 16);
            lblStatusTitle.Name = "lblStatusTitle";
            lblStatusTitle.Size = new System.Drawing.Size(615, 48);
            lblStatusTitle.TabIndex = 0;
            lblStatusTitle.Text = "Bài báo theo trạng thái";
            lblStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblStatusTitle.UseMnemonic = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = System.Drawing.Color.White;
            pnlRight.Controls.Add(dgvCategory);
            pnlRight.Controls.Add(lblCatTitle);
            pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlRight.Location = new System.Drawing.Point(655, 0);
            pnlRight.Margin = new System.Windows.Forms.Padding(0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new System.Windows.Forms.Padding(16);
            pnlRight.Size = new System.Drawing.Size(655, 491);
            pnlRight.TabIndex = 1;
            // 
            // dgvCategory
            // 
            dgvCategory.AllowUserToAddRows = false;
            dgvCategory.AllowUserToDeleteRows = false;
            dgvCategory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategory.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvCategory.BackgroundColor = System.Drawing.Color.White;
            dgvCategory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvCategory.ColumnHeadersHeight = 52;
            dgvCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvCategory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colChuyenNganh, colSoLuongCat });
            dgvCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvCategory.Font = new System.Drawing.Font("Segoe UI", 13F);
            dgvCategory.Location = new System.Drawing.Point(16, 64);
            dgvCategory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dgvCategory.Name = "dgvCategory";
            dgvCategory.ReadOnly = true;
            dgvCategory.RowHeadersVisible = false;
            dgvCategory.RowHeadersWidth = 51;
            dgvCategory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCategory.Size = new System.Drawing.Size(623, 411);
            dgvCategory.TabIndex = 1;
            // 
            // colChuyenNganh
            // 
            colChuyenNganh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            colChuyenNganh.DefaultCellStyle = dataGridViewCellStyle6;
            colChuyenNganh.FillWeight = 60F;
            colChuyenNganh.HeaderText = "Chuyên ngành";
            colChuyenNganh.MinimumWidth = 240;
            colChuyenNganh.Name = "colChuyenNganh";
            colChuyenNganh.ReadOnly = true;
            // 
            // colSoLuongCat
            // 
            colSoLuongCat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colSoLuongCat.DefaultCellStyle = dataGridViewCellStyle5;
            colSoLuongCat.FillWeight = 40F;
            colSoLuongCat.HeaderText = "Số bài";
            colSoLuongCat.MinimumWidth = 150;
            colSoLuongCat.Name = "colSoLuongCat";
            colSoLuongCat.ReadOnly = true;
            // 
            // lblCatTitle
            // 
            lblCatTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblCatTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblCatTitle.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            lblCatTitle.Location = new System.Drawing.Point(16, 16);
            lblCatTitle.Name = "lblCatTitle";
            lblCatTitle.Size = new System.Drawing.Size(623, 48);
            lblCatTitle.TabIndex = 0;
            lblCatTitle.Text = "Bài báo theo chuyên ngành";
            lblCatTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblCatTitle.UseMnemonic = false;
            // 
            // tabReviewers
            // 
            tabReviewers.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            tabReviewers.Controls.Add(pnlReviewers);
            tabReviewers.Location = new System.Drawing.Point(4, 40);
            tabReviewers.Margin = new System.Windows.Forms.Padding(0);
            tabReviewers.Name = "tabReviewers";
            tabReviewers.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            tabReviewers.Size = new System.Drawing.Size(1310, 499);
            tabReviewers.TabIndex = 2;
            tabReviewers.Text = "Phản biện";
            // 
            // pnlReviewers
            // 
            pnlReviewers.BackColor = System.Drawing.Color.White;
            pnlReviewers.Controls.Add(dgvReviewers);
            pnlReviewers.Controls.Add(lblReviewersScopeNote);
            pnlReviewers.Controls.Add(pnlReviewersHeader);
            pnlReviewers.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlReviewers.Location = new System.Drawing.Point(0, 8);
            pnlReviewers.Margin = new System.Windows.Forms.Padding(0);
            pnlReviewers.Name = "pnlReviewers";
            pnlReviewers.Padding = new System.Windows.Forms.Padding(16);
            pnlReviewers.Size = new System.Drawing.Size(1310, 491);
            pnlReviewers.TabIndex = 0;
            // 
            // dgvReviewers
            // 
            dgvReviewers.AllowUserToAddRows = false;
            dgvReviewers.AllowUserToDeleteRows = false;
            dgvReviewers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviewers.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dgvReviewers.BackgroundColor = System.Drawing.Color.White;
            dgvReviewers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvReviewers.ColumnHeadersHeight = 52;
            dgvReviewers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvReviewers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colRank, colReviewerName, colReviewerDonVi, colInvitations, colDeclined, colDeclineRate });
            dgvReviewers.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvReviewers.Font = new System.Drawing.Font("Segoe UI", 13F);
            dgvReviewers.Location = new System.Drawing.Point(16, 64);
            dgvReviewers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dgvReviewers.Name = "dgvReviewers";
            dgvReviewers.ReadOnly = true;
            dgvReviewers.RowHeadersVisible = false;
            dgvReviewers.RowHeadersWidth = 51;
            dgvReviewers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvReviewers.Size = new System.Drawing.Size(1278, 411);
            dgvReviewers.TabIndex = 2;
            // 
            // colRank
            // 
            colRank.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            colRank.FillWeight = 8F;
            colRank.HeaderText = "STT";
            colRank.MinimumWidth = 65;
            colRank.Name = "colRank";
            colRank.ReadOnly = true;
            colRank.Width = 75;
            // 
            // colReviewerName
            // 
            colReviewerName.FillWeight = 28F;
            colReviewerName.HeaderText = "Người phản biện";
            colReviewerName.MinimumWidth = 220;
            colReviewerName.Name = "colReviewerName";
            colReviewerName.ReadOnly = true;
            // 
            // colReviewerDonVi
            // 
            colReviewerDonVi.FillWeight = 34F;
            colReviewerDonVi.HeaderText = "Đơn vị";
            colReviewerDonVi.MinimumWidth = 240;
            colReviewerDonVi.Name = "colReviewerDonVi";
            colReviewerDonVi.ReadOnly = true;
            // 
            // colInvitations
            // 
            colInvitations.FillWeight = 12F;
            colInvitations.HeaderText = "Số lần mời";
            colInvitations.MinimumWidth = 120;
            colInvitations.Name = "colInvitations";
            colInvitations.ReadOnly = true;
            // 
            // colDeclined
            // 
            colDeclined.FillWeight = 13F;
            colDeclined.HeaderText = "Số lần từ chối";
            colDeclined.MinimumWidth = 120;
            colDeclined.Name = "colDeclined";
            colDeclined.ReadOnly = true;
            // 
            // colDeclineRate
            // 
            colDeclineRate.FillWeight = 13F;
            colDeclineRate.HeaderText = "Tỉ lệ từ chối";
            colDeclineRate.MinimumWidth = 120;
            colDeclineRate.Name = "colDeclineRate";
            colDeclineRate.ReadOnly = true;
            // 
            // lblReviewersScopeNote
            // 
            lblReviewersScopeNote.Dock = System.Windows.Forms.DockStyle.Top;
            lblReviewersScopeNote.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblReviewersScopeNote.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblReviewersScopeNote.Location = new System.Drawing.Point(16, 60);
            lblReviewersScopeNote.Margin = new System.Windows.Forms.Padding(0);
            lblReviewersScopeNote.Name = "lblReviewersScopeNote";
            lblReviewersScopeNote.Size = new System.Drawing.Size(1278, 0);
            lblReviewersScopeNote.TabIndex = 1;
            lblReviewersScopeNote.Text = "";
            lblReviewersScopeNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblReviewersScopeNote.UseMnemonic = false;
            lblReviewersScopeNote.Visible = false;
            // 
            // pnlReviewersHeader
            // 
            pnlReviewersHeader.ColumnCount = 2;
            pnlReviewersHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlReviewersHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            pnlReviewersHeader.Controls.Add(lblReviewersTitle, 0, 0);
            pnlReviewersHeader.Controls.Add(chkReviewersAllTime, 1, 0);
            pnlReviewersHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlReviewersHeader.Location = new System.Drawing.Point(16, 16);
            pnlReviewersHeader.Margin = new System.Windows.Forms.Padding(0);
            pnlReviewersHeader.Name = "pnlReviewersHeader";
            pnlReviewersHeader.RowCount = 1;
            pnlReviewersHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlReviewersHeader.Size = new System.Drawing.Size(1278, 48);
            pnlReviewersHeader.TabIndex = 0;
            // 
            // lblReviewersTitle
            // 
            lblReviewersTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblReviewersTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblReviewersTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblReviewersTitle.Location = new System.Drawing.Point(0, 0);
            lblReviewersTitle.Margin = new System.Windows.Forms.Padding(0);
            lblReviewersTitle.Name = "lblReviewersTitle";
            lblReviewersTitle.Size = new System.Drawing.Size(1022, 48);
            lblReviewersTitle.TabIndex = 0;
            lblReviewersTitle.Text = "Top 30 người phản biện từ chối lời mời nhiều nhất";
            lblReviewersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblReviewersTitle.UseMnemonic = false;
            // 
            // chkReviewersAllTime
            // 
            chkReviewersAllTime.Anchor = System.Windows.Forms.AnchorStyles.Right;
            chkReviewersAllTime.AutoSize = true;
            chkReviewersAllTime.Cursor = System.Windows.Forms.Cursors.Hand;
            chkReviewersAllTime.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            chkReviewersAllTime.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            chkReviewersAllTime.Location = new System.Drawing.Point(1022, 10);
            chkReviewersAllTime.Margin = new System.Windows.Forms.Padding(0);
            chkReviewersAllTime.Name = "chkReviewersAllTime";
            chkReviewersAllTime.Size = new System.Drawing.Size(256, 29);
            chkReviewersAllTime.TabIndex = 1;
            chkReviewersAllTime.Text = "Xem toàn thời gian (lũy kế)";
            chkReviewersAllTime.UseVisualStyleBackColor = true;
            // 
            // UcThongKeBaoCao
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(root);
            Font = new System.Drawing.Font("Segoe UI", 11F);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "UcThongKeBaoCao";
            Padding = new System.Windows.Forms.Padding(20);
            Size = new System.Drawing.Size(1358, 716);
            root.ResumeLayout(false);
            root.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            tabMain.ResumeLayout(false);
            tabMonthly.ResumeLayout(false);
            pnlMonthly.ResumeLayout(false);
            pnlMonthlyTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMonthlyMetrics).EndInit();
            tblMonthlyCards.ResumeLayout(false);
            tabManuscripts.ResumeLayout(false);
            _tables.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStatus).EndInit();
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategory).EndInit();
            tabReviewers.ResumeLayout(false);
            pnlReviewers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReviewers).EndInit();
            pnlReviewersHeader.ResumeLayout(false);
            pnlReviewersHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel root = null!;
        private System.Windows.Forms.TableLayoutPanel pnlHeader = null!;
        private System.Windows.Forms.Label lblTitle = null!;
        private QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel flpActions = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnExportArticles = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnExportSummary = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlFilterBar = null!;
        private System.Windows.Forms.Label lblPeriod = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnPrevMonth = null!;
        private System.Windows.Forms.ComboBox cboMonth = null!;
        private System.Windows.Forms.ComboBox cboYear = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnNextMonth = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCurrentMonth = null!;
        private QL_TapChi_WinForms.UI.Components.ModernButton _reload = null!;
        private System.Windows.Forms.Label _notice = null!;
        private System.Windows.Forms.TabControl tabMain = null!;
        private System.Windows.Forms.TabPage tabMonthly = null!;
        private System.Windows.Forms.Panel pnlMonthly = null!;
        private System.Windows.Forms.TableLayoutPanel tblMonthlyCards = null!;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardReceived = null!;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardInvitations = null!;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardEvaluations = null!;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardDecisions = null!;
        private System.Windows.Forms.Panel pnlMonthlyTable = null!;
        private System.Windows.Forms.Label lblMonthlyTableTitle = null!;
        private System.Windows.Forms.Label lblMonthlyScopeNote = null!;
        private System.Windows.Forms.DataGridView dgvMonthlyMetrics = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricWork = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricCount = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricUnit = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricDefinition = null!;
        private System.Windows.Forms.TabPage tabManuscripts = null!;
        private System.Windows.Forms.TableLayoutPanel _tables = null!;
        private System.Windows.Forms.Panel pnlLeft = null!;
        private System.Windows.Forms.Label lblStatusTitle = null!;
        private System.Windows.Forms.DataGridView dgvStatus = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongStatus = null!;
        private System.Windows.Forms.Panel pnlRight = null!;
        private System.Windows.Forms.Label lblCatTitle = null!;
        private System.Windows.Forms.DataGridView dgvCategory = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChuyenNganh = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongCat = null!;
        private System.Windows.Forms.TabPage tabReviewers = null!;
        private System.Windows.Forms.Panel pnlReviewers = null!;
        private System.Windows.Forms.TableLayoutPanel pnlReviewersHeader = null!;
        private System.Windows.Forms.Label lblReviewersTitle = null!;
        private System.Windows.Forms.CheckBox chkReviewersAllTime = null!;
        private System.Windows.Forms.Label lblReviewersScopeNote = null!;
        private System.Windows.Forms.DataGridView dgvReviewers = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRank = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewerName = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewerDonVi = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvitations = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeclined = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeclineRate = null!;
    }
}
