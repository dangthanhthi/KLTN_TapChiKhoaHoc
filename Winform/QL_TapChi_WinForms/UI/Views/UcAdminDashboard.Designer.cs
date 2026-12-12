using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CancelPendingRead();
                LanguageService.OnLanguageChanged -= ApplyLanguage;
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
            pnlTop = new Panel();
            lblEyebrow = new Label();
            lblHeaderTitle = new Label();
            lblAdminGreeting = new Label();
            btnRefresh = new QL_TapChi_WinForms.UI.Components.ModernButton();
            tblMetrics = new TableLayoutPanel();
            cardUsers = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardReviewers = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardDatabase = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardAuditCount = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            pnlActionBar = new Panel();
            btnGoUsers = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnBackupQuick = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnViewAllAudit = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlContent = new Panel();
            split = new SplitContainer();
            pnlLeftCard = new Panel();
            dgvRecentAudit = new DataGridView();
            colThoiGian = new DataGridViewTextBoxColumn();
            colNguoiThucHien = new DataGridViewTextBoxColumn();
            colHanhDong = new DataGridViewTextBoxColumn();
            pnlLeftHeader = new Panel();
            lblRightTitle = new Label();
            pnlRightCard = new Panel();
            dgvRolesDistribution = new DataGridView();
            colVaiTro = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            pnlRightHeader = new Panel();
            lblLeftTitle = new Label();

            pnlTop.SuspendLayout();
            tblMetrics.SuspendLayout();
            pnlActionBar.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentAudit).BeginInit();
            pnlLeftHeader.SuspendLayout();
            pnlRightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRolesDistribution).BeginInit();
            pnlRightHeader.SuspendLayout();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblEyebrow);
            pnlTop.Controls.Add(lblHeaderTitle);
            pnlTop.Controls.Add(lblAdminGreeting);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(24, 10, 24, 10);
            pnlTop.Size = new Size(1150, 60);
            pnlTop.TabIndex = 0;

            // 
            // lblEyebrow
            // 
            lblEyebrow.AutoSize = true;
            lblEyebrow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEyebrow.ForeColor = Color.FromArgb(2, 132, 199);
            lblEyebrow.Location = new Point(24, 8);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.Size = new Size(120, 17);
            lblEyebrow.TabIndex = 0;
            lblEyebrow.Text = "Quản trị hệ thống";
            lblEyebrow.UseMnemonic = false;
            lblEyebrow.Visible = false;

            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblHeaderTitle.Location = new Point(24, 14);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(215, 30);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "Tổng quan hệ thống";
            lblHeaderTitle.UseMnemonic = false;

            // 
            // lblAdminGreeting
            // 
            lblAdminGreeting.AutoSize = true;
            lblAdminGreeting.Font = new Font("Segoe UI", 9.5F);
            lblAdminGreeting.ForeColor = Color.FromArgb(100, 116, 139);
            lblAdminGreeting.Location = new Point(24, 44);
            lblAdminGreeting.Name = "lblAdminGreeting";
            lblAdminGreeting.Size = new Size(0, 17);
            lblAdminGreeting.TabIndex = 2;
            lblAdminGreeting.UseMnemonic = false;
            lblAdminGreeting.Visible = false;

            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BorderColor = Color.FromArgb(225, 233, 241);
            btnRefresh.BorderRadius = 6;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(22, 32, 43);
            btnRefresh.HoverColor = Color.FromArgb(243, 248, 253);
            btnRefresh.Location = new Point(1016, 11);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NormalColor = Color.White;
            btnRefresh.Padding = new Padding(14, 0, 14, 0);
            btnRefresh.PressedColor = Color.FromArgb(228, 239, 250);
            btnRefresh.Size = new Size(110, 38);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;

            // 
            // tblMetrics
            // 
            tblMetrics.BackColor = Color.Transparent;
            tblMetrics.ColumnCount = 3;
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tblMetrics.Controls.Add(cardUsers, 0, 0);
            tblMetrics.Controls.Add(cardReviewers, 1, 0);
            tblMetrics.Controls.Add(cardAuditCount, 2, 0);
            tblMetrics.Dock = DockStyle.Top;
            tblMetrics.Location = new Point(0, 60);
            tblMetrics.Name = "tblMetrics";
            tblMetrics.Padding = new Padding(24, 10, 24, 6);
            tblMetrics.RowCount = 1;
            tblMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMetrics.Size = new Size(1150, 112);
            tblMetrics.TabIndex = 1;

            // 
            // cardUsers
            // 
            cardUsers.AccentColor = Color.Transparent;
            cardUsers.BackColor = Color.White;
            cardUsers.Dock = DockStyle.Fill;
            cardUsers.Location = new Point(24, 10);
            cardUsers.Margin = new Padding(0, 0, 6, 0);
            cardUsers.Name = "cardUsers";
            cardUsers.Size = new Size(360, 96);
            cardUsers.Subtext = "";
            cardUsers.TabIndex = 0;
            cardUsers.Title = "Tài khoản";
            cardUsers.Value = "—";
            cardUsers.ValueFontSize = 20F;
            cardUsers.BoldTitle = false;

            // 
            // cardReviewers
            // 
            cardReviewers.AccentColor = Color.Transparent;
            cardReviewers.BackColor = Color.White;
            cardReviewers.Dock = DockStyle.Fill;
            cardReviewers.Location = new Point(390, 10);
            cardReviewers.Margin = new Padding(6, 0, 6, 0);
            cardReviewers.Name = "cardReviewers";
            cardReviewers.Size = new Size(360, 96);
            cardReviewers.Subtext = "";
            cardReviewers.TabIndex = 1;
            cardReviewers.Title = "Tài khoản phản biện";
            cardReviewers.Value = "—";
            cardReviewers.ValueFontSize = 20F;
            cardReviewers.BoldTitle = false;

            // 
            // cardDatabase
            // 
            cardDatabase.AccentColor = Color.Transparent;
            cardDatabase.BackColor = Color.White;
            cardDatabase.Name = "cardDatabase";
            cardDatabase.Size = new Size(0, 0);
            cardDatabase.TabIndex = 2;
            cardDatabase.Title = "Dữ liệu hệ thống";
            cardDatabase.Value = "—";
            cardDatabase.Visible = false;

            // 
            // cardAuditCount
            // 
            cardAuditCount.AccentColor = Color.Transparent;
            cardAuditCount.BackColor = Color.White;
            cardAuditCount.Dock = DockStyle.Fill;
            cardAuditCount.Location = new Point(756, 10);
            cardAuditCount.Margin = new Padding(6, 0, 0, 0);
            cardAuditCount.Name = "cardAuditCount";
            cardAuditCount.Size = new Size(370, 96);
            cardAuditCount.Subtext = "";
            cardAuditCount.TabIndex = 3;
            cardAuditCount.Title = "Hoạt động gần đây";
            cardAuditCount.Value = "—";
            cardAuditCount.ValueFontSize = 20F;
            cardAuditCount.BoldTitle = false;

            // 
            // btnViewAllAudit
            // 
            btnViewAllAudit.AutoSize = true;
            btnViewAllAudit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnViewAllAudit.Location = new Point(340, 6);
            btnViewAllAudit.Name = "btnViewAllAudit";
            btnViewAllAudit.Size = new Size(130, 38);
            btnViewAllAudit.TabIndex = 2;
            btnViewAllAudit.Text = "Xem nhật ký";
            btnViewAllAudit.Visible = false;
            // 
            // 
            // 
            // pnlActionBar
            // 
            pnlActionBar.BackColor = Color.Transparent;
            pnlActionBar.Controls.Add(btnGoUsers);
            pnlActionBar.Controls.Add(btnBackupQuick);
            pnlActionBar.Controls.Add(btnViewAllAudit);
            pnlActionBar.Dock = DockStyle.Top;
            pnlActionBar.Location = new Point(0, 172);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Padding = new Padding(24, 4, 24, 6);
            pnlActionBar.Size = new Size(1150, 46);
            pnlActionBar.TabIndex = 2;

            // 
            // btnGoUsers
            // 
            btnGoUsers.BorderColor = Color.Transparent;
            btnGoUsers.BorderRadius = 6;
            btnGoUsers.FlatStyle = FlatStyle.Flat;
            btnGoUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGoUsers.ForeColor = Color.White;
            btnGoUsers.HoverColor = Color.FromArgb(13, 141, 220);
            btnGoUsers.Location = new Point(24, 4);
            btnGoUsers.Name = "btnGoUsers";
            btnGoUsers.NormalColor = Color.FromArgb(29, 161, 242);
            btnGoUsers.Padding = new Padding(16, 0, 16, 0);
            btnGoUsers.PressedColor = Color.FromArgb(10, 116, 183);
            btnGoUsers.Size = new Size(160, 38);
            btnGoUsers.TabIndex = 0;
            btnGoUsers.Text = "Quản lý tài khoản";
            btnGoUsers.UseConfiguredColors = true;
            btnGoUsers.UseVisualStyleBackColor = false;

            // 
            // btnBackupQuick
            // 
            btnBackupQuick.Name = "btnBackupQuick";
            btnBackupQuick.Size = new Size(0, 0);
            btnBackupQuick.TabIndex = 1;
            btnBackupQuick.Visible = false;

            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 248, 253);
            pnlContent.Controls.Add(split);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 218);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(24, 4, 24, 16);
            pnlContent.Size = new Size(1150, 498);
            pnlContent.TabIndex = 3;

            // 
            // split
            // 
            split.Dock = DockStyle.Fill;
            split.Location = new Point(24, 4);
            split.Name = "split";
            split.Panel1Collapsed = true;
            split.IsSplitterFixed = true;
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(pnlLeftCard);
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(pnlRightCard);
            split.Size = new Size(1102, 478);
            split.SplitterDistance = 730;
            split.SplitterWidth = 10;
            split.TabIndex = 0;

            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(dgvRecentAudit);
            pnlLeftCard.Controls.Add(pnlLeftHeader);
            pnlLeftCard.Dock = DockStyle.Fill;
            pnlLeftCard.Location = new Point(0, 0);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(14);
            pnlLeftCard.Size = new Size(730, 478);
            pnlLeftCard.TabIndex = 0;

            // 
            // dgvRecentAudit
            // 
            dgvRecentAudit.AllowUserToAddRows = false;
            dgvRecentAudit.AllowUserToDeleteRows = false;
            dgvRecentAudit.AllowUserToResizeRows = false;
            dgvRecentAudit.BackgroundColor = Color.White;
            dgvRecentAudit.BorderStyle = BorderStyle.None;
            dgvRecentAudit.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentAudit.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRecentAudit.ColumnHeadersHeight = 40;
            dgvRecentAudit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentAudit.Columns.AddRange(new DataGridViewColumn[] {
                colThoiGian,
                colNguoiThucHien,
                colHanhDong
            });
            dgvRecentAudit.Dock = DockStyle.Fill;
            dgvRecentAudit.GridColor = Color.FromArgb(225, 233, 241);
            dgvRecentAudit.Location = new Point(14, 50);
            dgvRecentAudit.MultiSelect = false;
            dgvRecentAudit.Name = "dgvRecentAudit";
            dgvRecentAudit.ReadOnly = true;
            dgvRecentAudit.RowHeadersVisible = false;
            dgvRecentAudit.RowTemplate.Height = 52;
            dgvRecentAudit.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentAudit.Size = new Size(702, 414);
            dgvRecentAudit.TabIndex = 1;

            // 
            // colThoiGian
            // 
            colThoiGian.HeaderText = "Thời điểm";
            colThoiGian.MinimumWidth = 120;
            colThoiGian.Name = "colThoiGian";
            colThoiGian.ReadOnly = true;
            colThoiGian.Width = 140;

            // 
            // colNguoiThucHien
            // 
            colNguoiThucHien.HeaderText = "Người thực hiện";
            colNguoiThucHien.MinimumWidth = 140;
            colNguoiThucHien.Name = "colNguoiThucHien";
            colNguoiThucHien.ReadOnly = true;
            colNguoiThucHien.Width = 160;

            // 
            // colHanhDong
            // 
            colHanhDong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHanhDong.HeaderText = "Nội dung";
            colHanhDong.MinimumWidth = 200;
            colHanhDong.Name = "colHanhDong";
            colHanhDong.ReadOnly = true;

            // 
            // pnlLeftHeader
            // 
            pnlLeftHeader.Controls.Add(lblRightTitle);
            pnlLeftHeader.Dock = DockStyle.Top;
            pnlLeftHeader.Location = new Point(14, 14);
            pnlLeftHeader.Name = "pnlLeftHeader";
            pnlLeftHeader.Size = new Size(702, 36);
            pnlLeftHeader.TabIndex = 0;

            // 
            // lblRightTitle
            // 
            lblRightTitle.AutoSize = true;
            lblRightTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRightTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRightTitle.Location = new Point(0, 4);
            lblRightTitle.Name = "lblRightTitle";
            lblRightTitle.Size = new Size(160, 21);
            lblRightTitle.TabIndex = 0;
            lblRightTitle.Text = "Hoạt động gần đây";
            lblRightTitle.UseMnemonic = false;

            // 
            // pnlRightCard
            // 
            pnlRightCard.BackColor = Color.White;
            pnlRightCard.Controls.Add(dgvRolesDistribution);
            pnlRightCard.Controls.Add(pnlRightHeader);
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Location = new Point(0, 0);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Padding = new Padding(14);
            pnlRightCard.Size = new Size(362, 478);
            pnlRightCard.TabIndex = 0;

            // 
            // dgvRolesDistribution
            // 
            dgvRolesDistribution.AllowUserToAddRows = false;
            dgvRolesDistribution.AllowUserToDeleteRows = false;
            dgvRolesDistribution.AllowUserToResizeRows = false;
            dgvRolesDistribution.BackgroundColor = Color.White;
            dgvRolesDistribution.BorderStyle = BorderStyle.None;
            dgvRolesDistribution.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRolesDistribution.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRolesDistribution.ColumnHeadersHeight = 40;
            dgvRolesDistribution.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRolesDistribution.Columns.AddRange(new DataGridViewColumn[] {
                colVaiTro,
                colSoLuong
            });
            dgvRolesDistribution.Dock = DockStyle.Fill;
            dgvRolesDistribution.GridColor = Color.FromArgb(225, 233, 241);
            dgvRolesDistribution.Location = new Point(14, 50);
            dgvRolesDistribution.MultiSelect = false;
            dgvRolesDistribution.Name = "dgvRolesDistribution";
            dgvRolesDistribution.ReadOnly = true;
            dgvRolesDistribution.RowHeadersVisible = false;
            dgvRolesDistribution.RowTemplate.Height = 44;
            dgvRolesDistribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRolesDistribution.Size = new Size(334, 414);
            dgvRolesDistribution.TabIndex = 1;

            // 
            // colVaiTro
            // 
            colVaiTro.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colVaiTro.HeaderText = "Vai trò";
            colVaiTro.MinimumWidth = 150;
            colVaiTro.Name = "colVaiTro";
            colVaiTro.ReadOnly = true;

            // 
            // colSoLuong
            // 
            colSoLuong.HeaderText = "Số tài khoản";
            colSoLuong.MinimumWidth = 80;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            colSoLuong.Width = 95;

            // 
            // pnlRightHeader
            // 
            pnlRightHeader.Controls.Add(lblLeftTitle);
            pnlRightHeader.Dock = DockStyle.Top;
            pnlRightHeader.Location = new Point(14, 14);
            pnlRightHeader.Name = "pnlRightHeader";
            pnlRightHeader.Size = new Size(334, 36);
            pnlRightHeader.TabIndex = 0;

            // 
            // lblLeftTitle
            // 
            lblLeftTitle.AutoSize = true;
            lblLeftTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLeftTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblLeftTitle.Location = new Point(0, 4);
            lblLeftTitle.Name = "lblLeftTitle";
            lblLeftTitle.Size = new Size(130, 21);
            lblLeftTitle.TabIndex = 0;
            lblLeftTitle.Text = "Số tài khoản theo vai trò";
            lblLeftTitle.UseMnemonic = false;

            // 
            // UcAdminDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = false;
            BackColor = Color.FromArgb(243, 248, 253);
            Controls.Add(pnlContent);
            Controls.Add(pnlActionBar);
            Controls.Add(tblMetrics);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F);
            Name = "UcAdminDashboard";
            Size = new Size(1150, 716);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tblMetrics.ResumeLayout(false);
            pnlActionBar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentAudit).EndInit();
            pnlLeftHeader.ResumeLayout(false);
            pnlLeftHeader.PerformLayout();
            pnlRightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRolesDistribution).EndInit();
            pnlRightHeader.ResumeLayout(false);
            pnlRightHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblAdminGreeting;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tblMetrics;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardUsers;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardReviewers;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardDatabase;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardAuditCount;
        private System.Windows.Forms.Panel pnlActionBar;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnGoUsers;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnBackupQuick;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Panel pnlLeftCard;
        private System.Windows.Forms.Panel pnlLeftHeader;
        private System.Windows.Forms.Label lblRightTitle;
        private System.Windows.Forms.DataGridView dgvRecentAudit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNguoiThucHien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanhDong;
        private System.Windows.Forms.Panel pnlRightCard;
        private System.Windows.Forms.Panel pnlRightHeader;
        private System.Windows.Forms.Label lblLeftTitle;
        private System.Windows.Forms.DataGridView dgvRolesDistribution;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVaiTro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewAllAudit;
    }
}
