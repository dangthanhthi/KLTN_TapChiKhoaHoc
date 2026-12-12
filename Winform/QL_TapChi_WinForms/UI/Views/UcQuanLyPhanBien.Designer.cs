namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcQuanLyPhanBien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CancelReviewLoad();
                Services.LanguageService.OnLanguageChanged -= ApplyLanguage;
                Services.AuthService.OnRoleModeChanged -= ApplyPermissions;
                if (components != null)
                {
                    components.Dispose();
                }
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
            pnlModeAndFilters = new Panel();
            pnlReviewScope = new Panel();
            lblReviewScope = new Label();
            btnReviewRetry = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnReviewClear = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlFilterRow = new FlowLayoutPanel();
            txtSearch = new TextBox();
            lblFilter = new Label();
            cboStatus = new QL_TapChi_WinForms.UI.Components.ContentComboBox();
            btnFilterAll = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnFilterUpcoming = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnFilterOverdue = new QL_TapChi_WinForms.UI.Components.ModernButton();
            chkIncludeClosed = new CheckBox();
            btnResetFilter = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlReviewQuickFilters = new FlowLayoutPanel();
            btnQuickReviewAll = new QL_TapChi_WinForms.UI.Components.ModernButton();
            _awaitingInvitationsButton = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnQuickReviewOverdue = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnQuickReviewMissing = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnQuickReviewReady = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnQuickReviewMore = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlModeRow = new FlowLayoutPanel();
            btnModeByArticle = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnModeByReviewer = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlHeaderActions = new FlowLayoutPanel();
            btnOpenArticle = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnAssignNew = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnReviewMonitoring = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnInitialReviewProposal = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnViewScore = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnViewReviewerAssignments = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnRefresh = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlGrid = new Panel();
            pnlReviewerDetailHeader = new Panel();
            lblReviewerDetailTitle = new Label();
            btnBackToReviewers = new QL_TapChi_WinForms.UI.Components.ModernButton();
            dgvArticles = new DataGridView();
            dgvReviewers = new DataGridView();
            dgvReviews = new DataGridView();
            pnlFooter = new Panel();
            flpActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();
            btnDirectAssign = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnInviteReviewer3 = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnRemind = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnExtend = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnDownloadBlind = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnAcceptReview = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlToolbar.SuspendLayout();
            pnlModeAndFilters.SuspendLayout();
            pnlReviewScope.SuspendLayout();
            pnlFilterRow.SuspendLayout();
            pnlReviewQuickFilters.SuspendLayout();
            pnlModeRow.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlHeaderActions.SuspendLayout();
            pnlGrid.SuspendLayout();
            pnlReviewerDetailHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReviewers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
            pnlFooter.SuspendLayout();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(pnlModeAndFilters);
            pnlToolbar.Controls.Add(pnlHeader);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1280, 136);
            pnlToolbar.TabIndex = 0;
            // 
            // pnlModeAndFilters
            // 
            pnlModeAndFilters.BackColor = Color.White;
            pnlModeAndFilters.Controls.Add(pnlReviewScope);
            pnlModeAndFilters.Controls.Add(pnlFilterRow);
            pnlModeAndFilters.Controls.Add(pnlReviewQuickFilters);
            pnlModeAndFilters.Controls.Add(pnlModeRow);
            pnlModeAndFilters.Dock = DockStyle.Fill;
            pnlModeAndFilters.Location = new Point(0, 48);
            pnlModeAndFilters.Name = "pnlModeAndFilters";
            pnlModeAndFilters.Padding = new Padding(16, 0, 16, 4);
            pnlModeAndFilters.Size = new Size(1280, 88);
            pnlModeAndFilters.TabIndex = 1;
            // 
            // pnlReviewScope
            // 
            pnlReviewScope.Controls.Add(lblReviewScope);
            pnlReviewScope.Controls.Add(btnReviewRetry);
            pnlReviewScope.Controls.Add(btnReviewClear);
            pnlReviewScope.Dock = DockStyle.Top;
            pnlReviewScope.Location = new Point(16, 128);
            pnlReviewScope.Name = "pnlReviewScope";
            pnlReviewScope.Size = new Size(1248, 52);
            pnlReviewScope.TabIndex = 4;
            // 
            // lblReviewScope
            // 
            lblReviewScope.Font = new Font("Segoe UI", 9F);
            lblReviewScope.ForeColor = Color.FromArgb(71, 85, 105);
            lblReviewScope.Location = new Point(0, 0);
            lblReviewScope.Name = "lblReviewScope";
            lblReviewScope.Size = new Size(960, 48);
            lblReviewScope.TabIndex = 0;
            lblReviewScope.Text = "Phạm vi đang xem";
            lblReviewScope.UseMnemonic = false;
            // 
            // btnReviewRetry
            // 
            btnReviewRetry.AutoSize = true;
            btnReviewRetry.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReviewRetry.BackColor = Color.Transparent;
            btnReviewRetry.BorderColor = Color.Transparent;
            btnReviewRetry.BorderRadius = 5;
            btnReviewRetry.FlatStyle = FlatStyle.Flat;
            btnReviewRetry.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReviewRetry.ForeColor = Color.White;
            btnReviewRetry.HoverColor = Color.FromArgb(45, 80, 125);
            btnReviewRetry.Location = new Point(0, 0);
            btnReviewRetry.Name = "btnReviewRetry";
            btnReviewRetry.NormalColor = Color.FromArgb(58, 100, 151);
            btnReviewRetry.Padding = new Padding(16, 0, 16, 0);
            btnReviewRetry.PressedColor = Color.FromArgb(30, 60, 100);
            btnReviewRetry.Size = new Size(82, 40);
            btnReviewRetry.TabIndex = 1;
            btnReviewRetry.Text = "Tải lại";
            btnReviewRetry.UseConfiguredColors = false;
            btnReviewRetry.UseVisualStyleBackColor = false;
            btnReviewRetry.Visible = false;
            // 
            // btnReviewClear
            // 
            btnReviewClear.AutoSize = true;
            btnReviewClear.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReviewClear.BackColor = Color.Transparent;
            btnReviewClear.BorderColor = Color.Transparent;
            btnReviewClear.BorderRadius = 5;
            btnReviewClear.FlatStyle = FlatStyle.Flat;
            btnReviewClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReviewClear.ForeColor = Color.White;
            btnReviewClear.HoverColor = Color.FromArgb(45, 80, 125);
            btnReviewClear.Location = new Point(0, 0);
            btnReviewClear.Name = "btnReviewClear";
            btnReviewClear.NormalColor = Color.FromArgb(58, 100, 151);
            btnReviewClear.Padding = new Padding(16, 0, 16, 0);
            btnReviewClear.PressedColor = Color.FromArgb(30, 60, 100);
            btnReviewClear.Size = new Size(84, 40);
            btnReviewClear.TabIndex = 2;
            btnReviewClear.Text = "Bỏ lọc";
            btnReviewClear.UseConfiguredColors = false;
            btnReviewClear.UseVisualStyleBackColor = false;
            btnReviewClear.Visible = false;
            // 
            // pnlFilterRow
            // 
            pnlFilterRow.Controls.Add(txtSearch);
            pnlFilterRow.Controls.Add(lblFilter);
            pnlFilterRow.Controls.Add(cboStatus);
            pnlFilterRow.Controls.Add(btnFilterAll);
            pnlFilterRow.Controls.Add(btnFilterUpcoming);
            pnlFilterRow.Controls.Add(btnFilterOverdue);
            pnlFilterRow.Controls.Add(chkIncludeClosed);
            pnlFilterRow.Controls.Add(btnResetFilter);
            pnlFilterRow.Dock = DockStyle.Top;
            pnlFilterRow.Location = new Point(16, 84);
            pnlFilterRow.Name = "pnlFilterRow";
            pnlFilterRow.Size = new Size(1248, 44);
            pnlFilterRow.TabIndex = 1;
            pnlFilterRow.WrapContents = false;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(0, 4);
            txtSearch.Margin = new Padding(0, 4, 8, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm mã bài, tiêu đề...";
            txtSearch.Size = new Size(260, 26);
            txtSearch.TabIndex = 0;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10.5F);
            lblFilter.ForeColor = Color.FromArgb(100, 116, 139);
            lblFilter.Location = new Point(272, 8);
            lblFilter.Margin = new Padding(4, 8, 4, 0);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(73, 19);
            lblFilter.TabIndex = 1;
            lblFilter.Text = "Trạng thái:";
            // 
            // cboStatus
            // 
            cboStatus.AccessibleDescription = "";
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10.5F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(353, 4);
            cboStatus.Margin = new Padding(4, 4, 8, 0);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(160, 27);
            cboStatus.TabIndex = 2;
            // 
            // btnFilterAll
            // 
            btnFilterAll.AutoSize = true;
            btnFilterAll.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFilterAll.BackColor = Color.Transparent;
            btnFilterAll.BorderColor = Color.FromArgb(29, 161, 242);
            btnFilterAll.BorderRadius = 4;
            btnFilterAll.FlatStyle = FlatStyle.Flat;
            btnFilterAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFilterAll.ForeColor = Color.FromArgb(15, 23, 42);
            btnFilterAll.HoverColor = Color.FromArgb(45, 80, 125);
            btnFilterAll.Location = new Point(525, 4);
            btnFilterAll.Margin = new Padding(4, 4, 4, 0);
            btnFilterAll.Name = "btnFilterAll";
            btnFilterAll.NormalColor = Color.FromArgb(228, 239, 250);
            btnFilterAll.Padding = new Padding(8, 0, 8, 0);
            btnFilterAll.PressedColor = Color.FromArgb(30, 60, 100);
            btnFilterAll.Size = new Size(96, 40);
            btnFilterAll.TabIndex = 3;
            btnFilterAll.Text = "Tất cả hạn";
            btnFilterAll.UseConfiguredColors = false;
            btnFilterAll.UseVisualStyleBackColor = true;
            // 
            // btnFilterUpcoming
            // 
            btnFilterUpcoming.AutoSize = true;
            btnFilterUpcoming.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFilterUpcoming.BackColor = Color.Transparent;
            btnFilterUpcoming.BorderColor = Color.FromArgb(209, 213, 219);
            btnFilterUpcoming.BorderRadius = 4;
            btnFilterUpcoming.FlatStyle = FlatStyle.Flat;
            btnFilterUpcoming.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFilterUpcoming.ForeColor = Color.FromArgb(51, 65, 85);
            btnFilterUpcoming.HoverColor = Color.FromArgb(45, 80, 125);
            btnFilterUpcoming.Location = new Point(629, 4);
            btnFilterUpcoming.Margin = new Padding(4, 4, 4, 0);
            btnFilterUpcoming.Name = "btnFilterUpcoming";
            btnFilterUpcoming.NormalColor = Color.White;
            btnFilterUpcoming.Padding = new Padding(8, 0, 8, 0);
            btnFilterUpcoming.PressedColor = Color.FromArgb(30, 60, 100);
            btnFilterUpcoming.Size = new Size(176, 40);
            btnFilterUpcoming.TabIndex = 4;
            btnFilterUpcoming.Text = "Sắp đến hạn (≤ 3 ngày)";
            btnFilterUpcoming.UseConfiguredColors = false;
            btnFilterUpcoming.UseVisualStyleBackColor = true;
            // 
            // btnFilterOverdue
            // 
            btnFilterOverdue.AutoSize = true;
            btnFilterOverdue.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFilterOverdue.BackColor = Color.Transparent;
            btnFilterOverdue.BorderColor = Color.FromArgb(209, 213, 219);
            btnFilterOverdue.BorderRadius = 4;
            btnFilterOverdue.FlatStyle = FlatStyle.Flat;
            btnFilterOverdue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFilterOverdue.ForeColor = Color.FromArgb(51, 65, 85);
            btnFilterOverdue.HoverColor = Color.FromArgb(45, 80, 125);
            btnFilterOverdue.Location = new Point(813, 4);
            btnFilterOverdue.Margin = new Padding(4, 4, 8, 0);
            btnFilterOverdue.Name = "btnFilterOverdue";
            btnFilterOverdue.NormalColor = Color.White;
            btnFilterOverdue.Padding = new Padding(8, 0, 8, 0);
            btnFilterOverdue.PressedColor = Color.FromArgb(30, 60, 100);
            btnFilterOverdue.Size = new Size(103, 40);
            btnFilterOverdue.TabIndex = 5;
            btnFilterOverdue.Text = "Đã quá hạn";
            btnFilterOverdue.UseConfiguredColors = false;
            btnFilterOverdue.UseVisualStyleBackColor = true;
            // 
            // chkIncludeClosed
            // 
            chkIncludeClosed.AutoSize = true;
            chkIncludeClosed.Font = new Font("Segoe UI", 11F);
            chkIncludeClosed.ForeColor = Color.FromArgb(51, 65, 85);
            chkIncludeClosed.Location = new Point(928, 8);
            chkIncludeClosed.Margin = new Padding(4, 8, 8, 0);
            chkIncludeClosed.Name = "chkIncludeClosed";
            chkIncludeClosed.Size = new Size(245, 24);
            chkIncludeClosed.TabIndex = 6;
            chkIncludeClosed.Text = "Bao gồm hồ sơ đã đóng / lịch sử";
            chkIncludeClosed.UseVisualStyleBackColor = true;
            // 
            // btnResetFilter
            // 
            btnResetFilter.AutoSize = true;
            btnResetFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnResetFilter.BackColor = Color.Transparent;
            btnResetFilter.BorderColor = Color.FromArgb(209, 213, 219);
            btnResetFilter.BorderRadius = 4;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetFilter.ForeColor = Color.FromArgb(71, 85, 105);
            btnResetFilter.HoverColor = Color.FromArgb(45, 80, 125);
            btnResetFilter.Location = new Point(1185, 4);
            btnResetFilter.Margin = new Padding(4, 4, 0, 0);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.NormalColor = Color.White;
            btnResetFilter.Padding = new Padding(8, 0, 8, 0);
            btnResetFilter.PressedColor = Color.FromArgb(30, 60, 100);
            btnResetFilter.Size = new Size(80, 40);
            btnResetFilter.TabIndex = 7;
            btnResetFilter.Text = "Bỏ lọc";
            btnResetFilter.UseConfiguredColors = false;
            btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // pnlReviewQuickFilters
            // 
            pnlReviewQuickFilters.AccessibleName = "Lọc nhanh bài báo";
            pnlReviewQuickFilters.AutoScroll = true;
            pnlReviewQuickFilters.Controls.Add(btnQuickReviewAll);
            pnlReviewQuickFilters.Controls.Add(_awaitingInvitationsButton);
            pnlReviewQuickFilters.Controls.Add(btnQuickReviewOverdue);
            pnlReviewQuickFilters.Controls.Add(btnQuickReviewMissing);
            pnlReviewQuickFilters.Controls.Add(btnQuickReviewReady);
            pnlReviewQuickFilters.Controls.Add(btnQuickReviewMore);
            pnlReviewQuickFilters.Dock = DockStyle.Top;
            pnlReviewQuickFilters.Location = new Point(16, 40);
            pnlReviewQuickFilters.Name = "pnlReviewQuickFilters";
            pnlReviewQuickFilters.Size = new Size(1248, 44);
            pnlReviewQuickFilters.TabIndex = 2;
            pnlReviewQuickFilters.WrapContents = false;
            // 
            // btnQuickReviewAll
            // 
            btnQuickReviewAll.AutoSize = true;
            btnQuickReviewAll.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnQuickReviewAll.BackColor = Color.Transparent;
            btnQuickReviewAll.BorderColor = Color.Transparent;
            btnQuickReviewAll.BorderRadius = 5;
            btnQuickReviewAll.FlatStyle = FlatStyle.Flat;
            btnQuickReviewAll.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnQuickReviewAll.ForeColor = Color.White;
            btnQuickReviewAll.HoverColor = Color.FromArgb(45, 80, 125);
            btnQuickReviewAll.Location = new Point(0, 0);
            btnQuickReviewAll.Margin = new Padding(0, 0, 6, 6);
            btnQuickReviewAll.Name = "btnQuickReviewAll";
            btnQuickReviewAll.NormalColor = Color.FromArgb(58, 100, 151);
            btnQuickReviewAll.Padding = new Padding(10, 0, 10, 0);
            btnQuickReviewAll.PressedColor = Color.FromArgb(30, 60, 100);
            btnQuickReviewAll.Size = new Size(106, 40);
            btnQuickReviewAll.TabIndex = 0;
            btnQuickReviewAll.Text = "Tất cả (—)";
            btnQuickReviewAll.UseConfiguredColors = false;
            btnQuickReviewAll.UseVisualStyleBackColor = false;
            // 
            // _awaitingInvitationsButton
            // 
            _awaitingInvitationsButton.AutoSize = true;
            _awaitingInvitationsButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _awaitingInvitationsButton.BackColor = Color.Transparent;
            _awaitingInvitationsButton.BorderColor = Color.Transparent;
            _awaitingInvitationsButton.BorderRadius = 5;
            _awaitingInvitationsButton.FlatStyle = FlatStyle.Flat;
            _awaitingInvitationsButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _awaitingInvitationsButton.ForeColor = Color.White;
            _awaitingInvitationsButton.HoverColor = Color.FromArgb(45, 80, 125);
            _awaitingInvitationsButton.Location = new Point(112, 0);
            _awaitingInvitationsButton.Margin = new Padding(0, 0, 6, 6);
            _awaitingInvitationsButton.Name = "_awaitingInvitationsButton";
            _awaitingInvitationsButton.NormalColor = Color.FromArgb(58, 100, 151);
            _awaitingInvitationsButton.Padding = new Padding(10, 0, 10, 0);
            _awaitingInvitationsButton.PressedColor = Color.FromArgb(30, 60, 100);
            _awaitingInvitationsButton.Size = new Size(131, 40);
            _awaitingInvitationsButton.TabIndex = 1;
            _awaitingInvitationsButton.Text = "Chưa mời (—)";
            _awaitingInvitationsButton.UseConfiguredColors = false;
            _awaitingInvitationsButton.UseVisualStyleBackColor = false;
            // 
            // btnQuickReviewOverdue
            // 
            btnQuickReviewOverdue.AutoSize = true;
            btnQuickReviewOverdue.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnQuickReviewOverdue.BackColor = Color.Transparent;
            btnQuickReviewOverdue.BorderColor = Color.Transparent;
            btnQuickReviewOverdue.BorderRadius = 5;
            btnQuickReviewOverdue.FlatStyle = FlatStyle.Flat;
            btnQuickReviewOverdue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnQuickReviewOverdue.ForeColor = Color.White;
            btnQuickReviewOverdue.HoverColor = Color.FromArgb(45, 80, 125);
            btnQuickReviewOverdue.Location = new Point(249, 0);
            btnQuickReviewOverdue.Margin = new Padding(0, 0, 6, 6);
            btnQuickReviewOverdue.Name = "btnQuickReviewOverdue";
            btnQuickReviewOverdue.NormalColor = Color.FromArgb(58, 100, 151);
            btnQuickReviewOverdue.Padding = new Padding(10, 0, 10, 0);
            btnQuickReviewOverdue.PressedColor = Color.FromArgb(30, 60, 100);
            btnQuickReviewOverdue.Size = new Size(122, 40);
            btnQuickReviewOverdue.TabIndex = 2;
            btnQuickReviewOverdue.Text = "Quá hạn (—)";
            btnQuickReviewOverdue.UseConfiguredColors = false;
            btnQuickReviewOverdue.UseVisualStyleBackColor = false;
            // 
            // btnQuickReviewMissing
            // 
            btnQuickReviewMissing.AutoSize = true;
            btnQuickReviewMissing.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnQuickReviewMissing.BackColor = Color.Transparent;
            btnQuickReviewMissing.BorderColor = Color.Transparent;
            btnQuickReviewMissing.BorderRadius = 5;
            btnQuickReviewMissing.FlatStyle = FlatStyle.Flat;
            btnQuickReviewMissing.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnQuickReviewMissing.ForeColor = Color.White;
            btnQuickReviewMissing.HoverColor = Color.FromArgb(45, 80, 125);
            btnQuickReviewMissing.Location = new Point(377, 0);
            btnQuickReviewMissing.Margin = new Padding(0, 0, 6, 6);
            btnQuickReviewMissing.Name = "btnQuickReviewMissing";
            btnQuickReviewMissing.NormalColor = Color.FromArgb(58, 100, 151);
            btnQuickReviewMissing.Padding = new Padding(10, 0, 10, 0);
            btnQuickReviewMissing.PressedColor = Color.FromArgb(30, 60, 100);
            btnQuickReviewMissing.Size = new Size(176, 40);
            btnQuickReviewMissing.TabIndex = 3;
            btnQuickReviewMissing.Text = "Thiếu phản biện (—)";
            btnQuickReviewMissing.UseConfiguredColors = false;
            btnQuickReviewMissing.UseVisualStyleBackColor = false;
            // 
            // btnQuickReviewReady
            // 
            btnQuickReviewReady.AutoSize = true;
            btnQuickReviewReady.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnQuickReviewReady.BackColor = Color.Transparent;
            btnQuickReviewReady.BorderColor = Color.Transparent;
            btnQuickReviewReady.BorderRadius = 5;
            btnQuickReviewReady.FlatStyle = FlatStyle.Flat;
            btnQuickReviewReady.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnQuickReviewReady.ForeColor = Color.White;
            btnQuickReviewReady.HoverColor = Color.FromArgb(45, 80, 125);
            btnQuickReviewReady.Location = new Point(559, 0);
            btnQuickReviewReady.Margin = new Padding(0, 0, 6, 6);
            btnQuickReviewReady.Name = "btnQuickReviewReady";
            btnQuickReviewReady.NormalColor = Color.FromArgb(58, 100, 151);
            btnQuickReviewReady.Padding = new Padding(10, 0, 10, 0);
            btnQuickReviewReady.PressedColor = Color.FromArgb(30, 60, 100);
            btnQuickReviewReady.Size = new Size(127, 40);
            btnQuickReviewReady.TabIndex = 4;
            btnQuickReviewReady.Text = "Đủ phiếu (—)";
            btnQuickReviewReady.UseConfiguredColors = false;
            btnQuickReviewReady.UseVisualStyleBackColor = false;
            // 
            // btnQuickReviewMore
            // 
            btnQuickReviewMore.AutoSize = true;
            btnQuickReviewMore.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnQuickReviewMore.BackColor = Color.Transparent;
            btnQuickReviewMore.BorderColor = Color.Transparent;
            btnQuickReviewMore.BorderRadius = 5;
            btnQuickReviewMore.FlatStyle = FlatStyle.Flat;
            btnQuickReviewMore.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnQuickReviewMore.ForeColor = Color.White;
            btnQuickReviewMore.HoverColor = Color.FromArgb(45, 80, 125);
            btnQuickReviewMore.Location = new Point(695, 3);
            btnQuickReviewMore.Name = "btnQuickReviewMore";
            btnQuickReviewMore.NormalColor = Color.FromArgb(58, 100, 151);
            btnQuickReviewMore.Padding = new Padding(16, 0, 16, 0);
            btnQuickReviewMore.PressedColor = Color.FromArgb(30, 60, 100);
            btnQuickReviewMore.Size = new Size(101, 40);
            btnQuickReviewMore.TabIndex = 5;
            btnQuickReviewMore.Text = "Lọc khác";
            btnQuickReviewMore.UseConfiguredColors = false;
            btnQuickReviewMore.UseVisualStyleBackColor = false;
            btnQuickReviewMore.Click += OnOtherReviewFiltersClicked;
            // 
            // pnlModeRow
            // 
            pnlModeRow.Controls.Add(btnModeByArticle);
            pnlModeRow.Controls.Add(btnModeByReviewer);
            pnlModeRow.Dock = DockStyle.Top;
            pnlModeRow.Location = new Point(16, 0);
            pnlModeRow.Name = "pnlModeRow";
            pnlModeRow.Size = new Size(1248, 40);
            pnlModeRow.TabIndex = 0;
            pnlModeRow.WrapContents = false;
            // 
            // btnModeByArticle
            // 
            btnModeByArticle.AutoSize = true;
            btnModeByArticle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnModeByArticle.BackColor = Color.Transparent;
            btnModeByArticle.BorderColor = Color.FromArgb(29, 161, 242);
            btnModeByArticle.BorderRadius = 5;
            btnModeByArticle.FlatStyle = FlatStyle.Flat;
            btnModeByArticle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnModeByArticle.ForeColor = Color.FromArgb(15, 23, 42);
            btnModeByArticle.HoverColor = Color.FromArgb(45, 80, 125);
            btnModeByArticle.Location = new Point(0, 0);
            btnModeByArticle.Margin = new Padding(0, 0, 8, 0);
            btnModeByArticle.Name = "btnModeByArticle";
            btnModeByArticle.NormalColor = Color.FromArgb(228, 239, 250);
            btnModeByArticle.Padding = new Padding(16, 0, 16, 0);
            btnModeByArticle.PressedColor = Color.FromArgb(30, 60, 100);
            btnModeByArticle.Size = new Size(99, 40);
            btnModeByArticle.TabIndex = 0;
            btnModeByArticle.Text = "Theo bài";
            btnModeByArticle.UseConfiguredColors = false;
            btnModeByArticle.UseVisualStyleBackColor = true;
            // 
            // btnModeByReviewer
            // 
            btnModeByReviewer.AutoSize = true;
            btnModeByReviewer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnModeByReviewer.BackColor = Color.Transparent;
            btnModeByReviewer.BorderColor = Color.FromArgb(226, 232, 240);
            btnModeByReviewer.BorderRadius = 5;
            btnModeByReviewer.FlatStyle = FlatStyle.Flat;
            btnModeByReviewer.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnModeByReviewer.ForeColor = Color.FromArgb(71, 85, 105);
            btnModeByReviewer.HoverColor = Color.FromArgb(45, 80, 125);
            btnModeByReviewer.Location = new Point(107, 0);
            btnModeByReviewer.Margin = new Padding(0, 0, 8, 0);
            btnModeByReviewer.Name = "btnModeByReviewer";
            btnModeByReviewer.NormalColor = Color.White;
            btnModeByReviewer.Padding = new Padding(16, 0, 16, 0);
            btnModeByReviewer.PressedColor = Color.FromArgb(30, 60, 100);
            btnModeByReviewer.Size = new Size(117, 40);
            btnModeByReviewer.TabIndex = 1;
            btnModeByReviewer.Text = "Theo người";
            btnModeByReviewer.UseConfiguredColors = false;
            btnModeByReviewer.UseVisualStyleBackColor = true;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlHeaderActions);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(16, 6, 16, 4);
            pnlHeader.Size = new Size(1280, 48);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(16, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 2, 0, 0);
            lblTitle.Size = new Size(201, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý phản biện";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderActions
            // 
            pnlHeaderActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeaderActions.Controls.Add(btnOpenArticle);
            pnlHeaderActions.Controls.Add(btnAssignNew);
            pnlHeaderActions.Controls.Add(btnReviewMonitoring);
            pnlHeaderActions.Controls.Add(btnInitialReviewProposal);
            pnlHeaderActions.Controls.Add(btnViewScore);
            pnlHeaderActions.Controls.Add(btnViewReviewerAssignments);
            pnlHeaderActions.Controls.Add(btnRefresh);
            pnlHeaderActions.FlowDirection = FlowDirection.RightToLeft;
            pnlHeaderActions.Location = new Point(380, 6);
            pnlHeaderActions.Name = "pnlHeaderActions";
            pnlHeaderActions.Size = new Size(884, 44);
            pnlHeaderActions.TabIndex = 1;
            // 
            // btnOpenArticle
            // 
            btnOpenArticle.AutoSize = true;
            btnOpenArticle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOpenArticle.BackColor = Color.Transparent;
            btnOpenArticle.BorderColor = Color.FromArgb(209, 213, 219);
            btnOpenArticle.BorderRadius = 5;
            btnOpenArticle.FlatStyle = FlatStyle.Flat;
            btnOpenArticle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnOpenArticle.ForeColor = Color.FromArgb(31, 41, 55);
            btnOpenArticle.HoverColor = Color.FromArgb(45, 80, 125);
            btnOpenArticle.Location = new Point(766, 0);
            btnOpenArticle.Margin = new Padding(0, 0, 8, 0);
            btnOpenArticle.Name = "btnOpenArticle";
            btnOpenArticle.NormalColor = Color.White;
            btnOpenArticle.Padding = new Padding(12, 0, 12, 0);
            btnOpenArticle.PressedColor = Color.FromArgb(30, 60, 100);
            btnOpenArticle.Size = new Size(110, 40);
            btnOpenArticle.TabIndex = 1;
            btnOpenArticle.Text = "Mở bài báo";
            btnOpenArticle.UseConfiguredColors = false;
            btnOpenArticle.UseVisualStyleBackColor = true;
            btnOpenArticle.Visible = false;
            // 
            // btnAssignNew
            // 
            btnAssignNew.AutoSize = true;
            btnAssignNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAssignNew.BackColor = Color.Transparent;
            btnAssignNew.BorderColor = Color.FromArgb(29, 161, 242);
            btnAssignNew.BorderRadius = 5;
            btnAssignNew.FlatStyle = FlatStyle.Flat;
            btnAssignNew.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAssignNew.ForeColor = Color.White;
            btnAssignNew.HoverColor = Color.FromArgb(45, 80, 125);
            btnAssignNew.Location = new Point(567, 0);
            btnAssignNew.Margin = new Padding(0, 0, 8, 0);
            btnAssignNew.Name = "btnAssignNew";
            btnAssignNew.NormalColor = Color.FromArgb(29, 161, 242);
            btnAssignNew.Padding = new Padding(14, 0, 14, 0);
            btnAssignNew.PressedColor = Color.FromArgb(30, 60, 100);
            btnAssignNew.Size = new Size(191, 40);
            btnAssignNew.TabIndex = 0;
            btnAssignNew.Text = "Chọn và mời phản biện";
            btnAssignNew.UseConfiguredColors = false;
            btnAssignNew.UseVisualStyleBackColor = true;
            btnAssignNew.Visible = false;
            // 
            // btnReviewMonitoring
            // 
            btnReviewMonitoring.AutoSize = true;
            btnReviewMonitoring.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReviewMonitoring.BackColor = Color.Transparent;
            btnReviewMonitoring.BorderColor = Color.Transparent;
            btnReviewMonitoring.BorderRadius = 5;
            btnReviewMonitoring.FlatStyle = FlatStyle.Flat;
            btnReviewMonitoring.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReviewMonitoring.ForeColor = Color.White;
            btnReviewMonitoring.HoverColor = Color.FromArgb(45, 80, 125);
            btnReviewMonitoring.Location = new Point(384, 0);
            btnReviewMonitoring.Margin = new Padding(0, 0, 8, 0);
            btnReviewMonitoring.Name = "btnReviewMonitoring";
            btnReviewMonitoring.NormalColor = Color.FromArgb(58, 100, 151);
            btnReviewMonitoring.Padding = new Padding(16, 0, 16, 0);
            btnReviewMonitoring.PressedColor = Color.FromArgb(30, 60, 100);
            btnReviewMonitoring.Size = new Size(175, 40);
            btnReviewMonitoring.TabIndex = 1;
            btnReviewMonitoring.Text = "Theo dõi phản biện";
            btnReviewMonitoring.UseConfiguredColors = false;
            btnReviewMonitoring.UseVisualStyleBackColor = false;
            btnReviewMonitoring.Visible = false;
            // 
            // btnInitialReviewProposal
            // 
            btnInitialReviewProposal.AutoSize = true;
            btnInitialReviewProposal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInitialReviewProposal.BackColor = Color.Transparent;
            btnInitialReviewProposal.BorderColor = Color.Transparent;
            btnInitialReviewProposal.BorderRadius = 5;
            btnInitialReviewProposal.FlatStyle = FlatStyle.Flat;
            btnInitialReviewProposal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnInitialReviewProposal.ForeColor = Color.White;
            btnInitialReviewProposal.HoverColor = Color.FromArgb(45, 80, 125);
            btnInitialReviewProposal.Location = new Point(178, 0);
            btnInitialReviewProposal.Margin = new Padding(0, 0, 8, 0);
            btnInitialReviewProposal.Name = "btnInitialReviewProposal";
            btnInitialReviewProposal.NormalColor = Color.FromArgb(58, 100, 151);
            btnInitialReviewProposal.Padding = new Padding(16, 0, 16, 0);
            btnInitialReviewProposal.PressedColor = Color.FromArgb(30, 60, 100);
            btnInitialReviewProposal.Size = new Size(198, 40);
            btnInitialReviewProposal.TabIndex = 2;
            btnInitialReviewProposal.Text = "Tờ trình sau phản biện";
            btnInitialReviewProposal.UseConfiguredColors = false;
            btnInitialReviewProposal.UseVisualStyleBackColor = false;
            btnInitialReviewProposal.Visible = false;
            // 
            // btnViewScore
            // 
            btnViewScore.AutoSize = true;
            btnViewScore.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnViewScore.BackColor = Color.Transparent;
            btnViewScore.BorderColor = Color.FromArgb(209, 213, 219);
            btnViewScore.BorderRadius = 5;
            btnViewScore.FlatStyle = FlatStyle.Flat;
            btnViewScore.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnViewScore.ForeColor = Color.FromArgb(31, 41, 55);
            btnViewScore.HoverColor = Color.FromArgb(45, 80, 125);
            btnViewScore.Location = new Point(4, 0);
            btnViewScore.Margin = new Padding(0, 0, 8, 0);
            btnViewScore.Name = "btnViewScore";
            btnViewScore.NormalColor = Color.White;
            btnViewScore.Padding = new Padding(12, 0, 12, 0);
            btnViewScore.PressedColor = Color.FromArgb(30, 60, 100);
            btnViewScore.Size = new Size(166, 40);
            btnViewScore.TabIndex = 2;
            btnViewScore.Text = "Xem phiếu đánh giá";
            btnViewScore.UseConfiguredColors = false;
            btnViewScore.UseVisualStyleBackColor = true;
            btnViewScore.Visible = false;
            // 
            // btnViewReviewerAssignments
            // 
            btnViewReviewerAssignments.AutoSize = true;
            btnViewReviewerAssignments.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnViewReviewerAssignments.BackColor = Color.Transparent;
            btnViewReviewerAssignments.BorderColor = Color.FromArgb(29, 161, 242);
            btnViewReviewerAssignments.BorderRadius = 5;
            btnViewReviewerAssignments.FlatStyle = FlatStyle.Flat;
            btnViewReviewerAssignments.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnViewReviewerAssignments.ForeColor = Color.White;
            btnViewReviewerAssignments.HoverColor = Color.FromArgb(45, 80, 125);
            btnViewReviewerAssignments.Location = new Point(688, 40);
            btnViewReviewerAssignments.Margin = new Padding(0, 0, 8, 0);
            btnViewReviewerAssignments.Name = "btnViewReviewerAssignments";
            btnViewReviewerAssignments.NormalColor = Color.FromArgb(29, 161, 242);
            btnViewReviewerAssignments.Padding = new Padding(12, 0, 12, 0);
            btnViewReviewerAssignments.PressedColor = Color.FromArgb(30, 60, 100);
            btnViewReviewerAssignments.Size = new Size(188, 40);
            btnViewReviewerAssignments.TabIndex = 0;
            btnViewReviewerAssignments.Text = "Xem các bài đang nhận";
            btnViewReviewerAssignments.UseConfiguredColors = false;
            btnViewReviewerAssignments.UseVisualStyleBackColor = true;
            btnViewReviewerAssignments.Visible = false;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefresh.BorderRadius = 5;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(31, 41, 55);
            btnRefresh.HoverColor = Color.FromArgb(45, 80, 125);
            btnRefresh.Location = new Point(597, 40);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NormalColor = Color.FromArgb(58, 100, 151);
            btnRefresh.Padding = new Padding(12, 0, 12, 0);
            btnRefresh.PressedColor = Color.FromArgb(30, 60, 100);
            btnRefresh.Size = new Size(91, 40);
            btnRefresh.TabIndex = 1;
            btnRefresh.TabStop = false;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseConfiguredColors = false;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Visible = false;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(pnlReviewerDetailHeader);
            pnlGrid.Controls.Add(dgvArticles);
            pnlGrid.Controls.Add(dgvReviewers);
            pnlGrid.Controls.Add(dgvReviews);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(0, 136);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(16, 8, 16, 8);
            pnlGrid.Size = new Size(1280, 510);
            pnlGrid.TabIndex = 1;
            // 
            // pnlReviewerDetailHeader
            // 
            pnlReviewerDetailHeader.BackColor = Color.FromArgb(241, 245, 249);
            pnlReviewerDetailHeader.Controls.Add(lblReviewerDetailTitle);
            pnlReviewerDetailHeader.Controls.Add(btnBackToReviewers);
            pnlReviewerDetailHeader.Dock = DockStyle.Top;
            pnlReviewerDetailHeader.Location = new Point(16, 8);
            pnlReviewerDetailHeader.Name = "pnlReviewerDetailHeader";
            pnlReviewerDetailHeader.Padding = new Padding(12, 6, 12, 6);
            pnlReviewerDetailHeader.Size = new Size(1248, 44);
            pnlReviewerDetailHeader.TabIndex = 0;
            pnlReviewerDetailHeader.Visible = false;
            // 
            // lblReviewerDetailTitle
            // 
            lblReviewerDetailTitle.AutoSize = true;
            lblReviewerDetailTitle.Dock = DockStyle.Left;
            lblReviewerDetailTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblReviewerDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblReviewerDetailTitle.Location = new Point(283, 6);
            lblReviewerDetailTitle.Name = "lblReviewerDetailTitle";
            lblReviewerDetailTitle.Padding = new Padding(12, 4, 0, 0);
            lblReviewerDetailTitle.Size = new Size(142, 23);
            lblReviewerDetailTitle.TabIndex = 1;
            lblReviewerDetailTitle.Text = "Chi tiết phân công";
            lblReviewerDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBackToReviewers
            // 
            btnBackToReviewers.AutoSize = true;
            btnBackToReviewers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnBackToReviewers.BackColor = Color.Transparent;
            btnBackToReviewers.BorderColor = Color.FromArgb(209, 213, 219);
            btnBackToReviewers.BorderRadius = 4;
            btnBackToReviewers.Dock = DockStyle.Left;
            btnBackToReviewers.FlatStyle = FlatStyle.Flat;
            btnBackToReviewers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBackToReviewers.ForeColor = Color.FromArgb(31, 41, 55);
            btnBackToReviewers.HoverColor = Color.FromArgb(45, 80, 125);
            btnBackToReviewers.Location = new Point(12, 6);
            btnBackToReviewers.Margin = new Padding(0, 0, 16, 0);
            btnBackToReviewers.Name = "btnBackToReviewers";
            btnBackToReviewers.NormalColor = Color.White;
            btnBackToReviewers.Padding = new Padding(12, 0, 12, 0);
            btnBackToReviewers.PressedColor = Color.FromArgb(30, 60, 100);
            btnBackToReviewers.Size = new Size(271, 32);
            btnBackToReviewers.TabIndex = 0;
            btnBackToReviewers.Text = "← Quay lại danh sách người phản biện";
            btnBackToReviewers.UseConfiguredColors = false;
            btnBackToReviewers.UseVisualStyleBackColor = true;
            // 
            // dgvArticles
            // 
            dgvArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticles.Dock = DockStyle.Fill;
            dgvArticles.Location = new Point(16, 8);
            dgvArticles.Name = "dgvArticles";
            dgvArticles.RowHeadersVisible = false;
            dgvArticles.Size = new Size(1248, 494);
            dgvArticles.TabIndex = 1;
            // 
            // dgvReviewers
            // 
            dgvReviewers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviewers.Dock = DockStyle.Fill;
            dgvReviewers.Location = new Point(16, 8);
            dgvReviewers.Name = "dgvReviewers";
            dgvReviewers.RowHeadersVisible = false;
            dgvReviewers.Size = new Size(1248, 494);
            dgvReviewers.TabIndex = 2;
            dgvReviewers.Visible = false;
            // 
            // dgvReviews
            // 
            dgvReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviews.Dock = DockStyle.Fill;
            dgvReviews.Location = new Point(16, 8);
            dgvReviews.Name = "dgvReviews";
            dgvReviews.RowHeadersVisible = false;
            dgvReviews.Size = new Size(1248, 494);
            dgvReviews.TabIndex = 3;
            dgvReviews.Visible = false;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(flpActions);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 646);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(16, 6, 16, 6);
            pnlFooter.Size = new Size(1280, 54);
            pnlFooter.TabIndex = 2;
            pnlFooter.Visible = false;
            // 
            // flpActions
            // 
            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpActions.Controls.Add(btnDirectAssign);
            flpActions.Controls.Add(btnInviteReviewer3);
            flpActions.Controls.Add(btnRemind);
            flpActions.Controls.Add(btnExtend);
            flpActions.Controls.Add(btnDownloadBlind);
            flpActions.Controls.Add(btnAcceptReview);
            flpActions.Controls.Add(btnCancel);
            flpActions.Dock = DockStyle.Fill;
            flpActions.Location = new Point(16, 6);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(1248, 42);
            flpActions.TabIndex = 0;
            flpActions.WrapContents = false;
            // 
            // btnDirectAssign
            // 
            btnDirectAssign.AutoSize = true;
            btnDirectAssign.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDirectAssign.BackColor = Color.Transparent;
            btnDirectAssign.BorderColor = Color.Transparent;
            btnDirectAssign.BorderRadius = 5;
            btnDirectAssign.FlatStyle = FlatStyle.Flat;
            btnDirectAssign.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDirectAssign.ForeColor = Color.White;
            btnDirectAssign.HoverColor = Color.FromArgb(45, 80, 125);
            btnDirectAssign.Location = new Point(649, 3);
            btnDirectAssign.Name = "btnDirectAssign";
            btnDirectAssign.NormalColor = Color.FromArgb(58, 100, 151);
            btnDirectAssign.Padding = new Padding(16, 0, 16, 0);
            btnDirectAssign.PressedColor = Color.FromArgb(30, 60, 100);
            btnDirectAssign.Size = new Size(80, 40);
            btnDirectAssign.TabIndex = 0;
            btnDirectAssign.UseConfiguredColors = false;
            btnDirectAssign.UseVisualStyleBackColor = false;
            btnDirectAssign.Visible = false;
            // 
            // btnInviteReviewer3
            // 
            btnInviteReviewer3.AutoSize = true;
            btnInviteReviewer3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInviteReviewer3.BackColor = Color.Transparent;
            btnInviteReviewer3.BorderColor = Color.Transparent;
            btnInviteReviewer3.BorderRadius = 5;
            btnInviteReviewer3.FlatStyle = FlatStyle.Flat;
            btnInviteReviewer3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnInviteReviewer3.ForeColor = Color.White;
            btnInviteReviewer3.HoverColor = Color.FromArgb(45, 80, 125);
            btnInviteReviewer3.Location = new Point(735, 3);
            btnInviteReviewer3.Name = "btnInviteReviewer3";
            btnInviteReviewer3.NormalColor = Color.FromArgb(58, 100, 151);
            btnInviteReviewer3.Padding = new Padding(16, 0, 16, 0);
            btnInviteReviewer3.PressedColor = Color.FromArgb(30, 60, 100);
            btnInviteReviewer3.Size = new Size(80, 40);
            btnInviteReviewer3.TabIndex = 1;
            btnInviteReviewer3.UseConfiguredColors = false;
            btnInviteReviewer3.UseVisualStyleBackColor = false;
            btnInviteReviewer3.Visible = false;
            // 
            // btnRemind
            // 
            btnRemind.AutoSize = true;
            btnRemind.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemind.BackColor = Color.Transparent;
            btnRemind.BorderColor = Color.Transparent;
            btnRemind.BorderRadius = 5;
            btnRemind.FlatStyle = FlatStyle.Flat;
            btnRemind.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRemind.ForeColor = Color.White;
            btnRemind.HoverColor = Color.FromArgb(45, 80, 125);
            btnRemind.Location = new Point(821, 3);
            btnRemind.Name = "btnRemind";
            btnRemind.NormalColor = Color.FromArgb(58, 100, 151);
            btnRemind.Padding = new Padding(16, 0, 16, 0);
            btnRemind.PressedColor = Color.FromArgb(30, 60, 100);
            btnRemind.Size = new Size(80, 40);
            btnRemind.TabIndex = 2;
            btnRemind.UseConfiguredColors = false;
            btnRemind.UseVisualStyleBackColor = false;
            btnRemind.Visible = false;
            // 
            // btnExtend
            // 
            btnExtend.AutoSize = true;
            btnExtend.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExtend.BackColor = Color.Transparent;
            btnExtend.BorderColor = Color.Transparent;
            btnExtend.BorderRadius = 5;
            btnExtend.FlatStyle = FlatStyle.Flat;
            btnExtend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnExtend.ForeColor = Color.White;
            btnExtend.HoverColor = Color.FromArgb(45, 80, 125);
            btnExtend.Location = new Point(907, 3);
            btnExtend.Name = "btnExtend";
            btnExtend.NormalColor = Color.FromArgb(58, 100, 151);
            btnExtend.Padding = new Padding(16, 0, 16, 0);
            btnExtend.PressedColor = Color.FromArgb(30, 60, 100);
            btnExtend.Size = new Size(80, 40);
            btnExtend.TabIndex = 3;
            btnExtend.UseConfiguredColors = false;
            btnExtend.UseVisualStyleBackColor = false;
            btnExtend.Visible = false;
            // 
            // btnDownloadBlind
            // 
            btnDownloadBlind.AutoSize = true;
            btnDownloadBlind.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDownloadBlind.BackColor = Color.Transparent;
            btnDownloadBlind.BorderColor = Color.Transparent;
            btnDownloadBlind.BorderRadius = 5;
            btnDownloadBlind.FlatStyle = FlatStyle.Flat;
            btnDownloadBlind.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDownloadBlind.ForeColor = Color.White;
            btnDownloadBlind.HoverColor = Color.FromArgb(45, 80, 125);
            btnDownloadBlind.Location = new Point(993, 3);
            btnDownloadBlind.Name = "btnDownloadBlind";
            btnDownloadBlind.NormalColor = Color.FromArgb(58, 100, 151);
            btnDownloadBlind.Padding = new Padding(16, 0, 16, 0);
            btnDownloadBlind.PressedColor = Color.FromArgb(30, 60, 100);
            btnDownloadBlind.Size = new Size(80, 40);
            btnDownloadBlind.TabIndex = 4;
            btnDownloadBlind.UseConfiguredColors = false;
            btnDownloadBlind.UseVisualStyleBackColor = false;
            btnDownloadBlind.Visible = false;
            // 
            // btnAcceptReview
            // 
            btnAcceptReview.AutoSize = true;
            btnAcceptReview.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAcceptReview.BackColor = Color.Transparent;
            btnAcceptReview.BorderColor = Color.Transparent;
            btnAcceptReview.BorderRadius = 5;
            btnAcceptReview.FlatStyle = FlatStyle.Flat;
            btnAcceptReview.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAcceptReview.ForeColor = Color.White;
            btnAcceptReview.HoverColor = Color.FromArgb(45, 80, 125);
            btnAcceptReview.Location = new Point(1079, 3);
            btnAcceptReview.Name = "btnAcceptReview";
            btnAcceptReview.NormalColor = Color.FromArgb(58, 100, 151);
            btnAcceptReview.Padding = new Padding(16, 0, 16, 0);
            btnAcceptReview.PressedColor = Color.FromArgb(30, 60, 100);
            btnAcceptReview.Size = new Size(80, 40);
            btnAcceptReview.TabIndex = 5;
            btnAcceptReview.UseConfiguredColors = false;
            btnAcceptReview.UseVisualStyleBackColor = false;
            btnAcceptReview.Visible = false;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.Transparent;
            btnCancel.BorderColor = Color.Transparent;
            btnCancel.BorderRadius = 5;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.HoverColor = Color.FromArgb(45, 80, 125);
            btnCancel.Location = new Point(1165, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = Color.FromArgb(58, 100, 151);
            btnCancel.Padding = new Padding(16, 0, 16, 0);
            btnCancel.PressedColor = Color.FromArgb(30, 60, 100);
            btnCancel.Size = new Size(80, 40);
            btnCancel.TabIndex = 6;
            btnCancel.UseConfiguredColors = false;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Visible = false;
            // 
            // UcQuanLyPhanBien
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(pnlGrid);
            Controls.Add(pnlFooter);
            Controls.Add(pnlToolbar);
            Font = new Font("Segoe UI", 10.5F);
            Name = "UcQuanLyPhanBien";
            Size = new Size(1280, 700);
            pnlToolbar.ResumeLayout(false);
            pnlModeAndFilters.ResumeLayout(false);
            pnlReviewScope.ResumeLayout(false);
            pnlReviewScope.PerformLayout();
            pnlFilterRow.ResumeLayout(false);
            pnlFilterRow.PerformLayout();
            pnlReviewQuickFilters.ResumeLayout(false);
            pnlReviewQuickFilters.PerformLayout();
            pnlModeRow.ResumeLayout(false);
            pnlModeRow.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlHeaderActions.ResumeLayout(false);
            pnlHeaderActions.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlReviewerDetailHeader.ResumeLayout(false);
            pnlReviewerDetailHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticles).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReviewers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel pnlHeaderActions;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRefresh;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAssignNew;

        private System.Windows.Forms.Panel pnlModeAndFilters;
        private System.Windows.Forms.FlowLayoutPanel pnlModeRow;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnModeByArticle;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnModeByReviewer;

        private System.Windows.Forms.Panel pnlReviewScope;
        private System.Windows.Forms.Label lblReviewScope;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnReviewRetry;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnReviewClear;
        private System.Windows.Forms.FlowLayoutPanel pnlReviewQuickFilters;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnQuickReviewAll;
        private QL_TapChi_WinForms.UI.Components.ModernButton _awaitingInvitationsButton;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnQuickReviewOverdue;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnQuickReviewMissing;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnQuickReviewReady;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnQuickReviewMore;
        private System.Windows.Forms.FlowLayoutPanel pnlFilterRow;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilter;
        private QL_TapChi_WinForms.UI.Components.ContentComboBox cboStatus;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnFilterAll;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnFilterUpcoming;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnFilterOverdue;
        private System.Windows.Forms.CheckBox chkIncludeClosed;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnResetFilter;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Panel pnlReviewerDetailHeader;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnBackToReviewers;
        private System.Windows.Forms.Label lblReviewerDetailTitle;

        private System.Windows.Forms.DataGridView dgvArticles;
        private System.Windows.Forms.DataGridView dgvReviewers;
        private System.Windows.Forms.DataGridView dgvReviews;

        private System.Windows.Forms.Panel pnlFooter;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewReviewerAssignments;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnOpenArticle;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewScore;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnDirectAssign;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnInviteReviewer3;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRemind;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnExtend;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnDownloadBlind;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAcceptReview;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnReviewMonitoring;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnInitialReviewProposal;
        private Components.RightAlignedFlowLayoutPanel flpActions;
    }
}
