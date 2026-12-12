using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcEicDashboard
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
            lblUserGreeting = new Label();
            btnRefresh = new QL_TapChi_WinForms.UI.Components.ModernButton();
            tblMetrics = new TableLayoutPanel();
            cardDecisions = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardDisputes = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardPublishApproval = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardIssueRelease = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            pnlContent = new Panel();
            pnlCard = new Panel();
            dgvApprovals = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colRequestType = new DataGridViewTextBoxColumn();
            colSubmitter = new DataGridViewTextBoxColumn();
            colSubmitDate = new DataGridViewTextBoxColumn();
            colWaitTime = new DataGridViewTextBoxColumn();
            colDossierStatus = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            pnlCardHeader = new Panel();
            lblGridTitle = new Label();
            lblTableCount = new Label();
            pnlFilterPill = new Panel();
            lblFilterBadge = new Label();
            btnResetFilter = new QL_TapChi_WinForms.UI.Components.ActionButton();
            cboTypeFilter = new ComboBox();
            txtSearch = new TextBox();
            btnOpenDossier = new QL_TapChi_WinForms.UI.Components.ModernButton();

            // Legacy controls preserved to prevent NRE in any existing callers/tests
            pnlUrgentQueue = new Panel();
            pnlUrgentInner = new Panel();
            lblUrgentTitle = new Label();
            tblCards = new TableLayoutPanel();
            pnlTask1 = new Panel();
            tblTask1 = new TableLayoutPanel();
            lblUrgent1Desc = new Label();
            btnAct1 = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlTask2 = new Panel();
            tblTask2 = new TableLayoutPanel();
            lblUrgent2Desc = new Label();
            btnAct2 = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlTask3 = new Panel();
            tblTask3 = new TableLayoutPanel();
            lblUrgent3Desc = new Label();
            btnAct3 = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlWorkflow = new Panel();
            pnlWorkflowInner = new Panel();
            flpWorkflow = new FlowLayoutPanel();
            lblWorkflowTitle = new Label();
            btnStep1 = new QL_TapChi_WinForms.UI.Components.ActionButton();
            lblArrow1 = new Label();
            btnStep2 = new QL_TapChi_WinForms.UI.Components.ActionButton();
            lblArrow2 = new Label();
            btnStep3 = new QL_TapChi_WinForms.UI.Components.ActionButton();
            lblArrow3 = new Label();
            btnStep4 = new QL_TapChi_WinForms.UI.Components.ActionButton();
            btnViewAll = new QL_TapChi_WinForms.UI.Components.ModernButton();

            pnlTop.SuspendLayout();
            tblMetrics.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlCard.SuspendLayout();
            pnlCardHeader.SuspendLayout();
            pnlFilterPill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovals).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblEyebrow);
            pnlTop.Controls.Add(lblHeaderTitle);
            pnlTop.Controls.Add(lblUserGreeting);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(24, 10, 24, 10);
            pnlTop.Size = new Size(1362, 68);
            pnlTop.TabIndex = 0;

            // 
            // lblEyebrow
            // 
            lblEyebrow.AutoSize = true;
            lblEyebrow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEyebrow.ForeColor = Color.FromArgb(2, 132, 199);
            lblEyebrow.Location = new Point(24, 8);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.Size = new Size(420, 17);
            lblEyebrow.TabIndex = 0;
            lblEyebrow.Text = "BAN LÃNH ĐẠO TÒA SOẠN · TẠP CHÍ Khoa học và Công nghệ (JST - HUIT)";
            lblEyebrow.UseMnemonic = false;
            lblEyebrow.Visible = false;

            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblHeaderTitle.Location = new Point(24, 8);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(245, 30);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "Tổng quan điều hành";
            lblHeaderTitle.UseMnemonic = false;

            // 
            // lblUserGreeting
            // 
            lblUserGreeting.AutoSize = true;
            lblUserGreeting.Font = new Font("Segoe UI", 9.5F);
            lblUserGreeting.ForeColor = Color.FromArgb(100, 116, 139);
            lblUserGreeting.Location = new Point(24, 40);
            lblUserGreeting.Name = "lblUserGreeting";
            lblUserGreeting.Size = new Size(380, 17);
            lblUserGreeting.TabIndex = 2;
            lblUserGreeting.Text = "Theo dõi toàn bộ tờ trình, hồ sơ phản biện bất đồng, hồ sơ chế bản và số báo.";
            lblUserGreeting.UseMnemonic = false;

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
            btnRefresh.Location = new Point(1228, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NormalColor = Color.White;
            btnRefresh.Padding = new Padding(14, 0, 14, 0);
            btnRefresh.PressedColor = Color.FromArgb(228, 239, 250);
            btnRefresh.Size = new Size(110, 40);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;

            // 
            // tblMetrics
            // 
            tblMetrics.BackColor = Color.Transparent;
            tblMetrics.ColumnCount = 4;
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.Controls.Add(cardDecisions, 0, 0);
            tblMetrics.Controls.Add(cardDisputes, 1, 0);
            tblMetrics.Controls.Add(cardPublishApproval, 2, 0);
            tblMetrics.Controls.Add(cardIssueRelease, 3, 0);
            tblMetrics.Dock = DockStyle.Top;
            tblMetrics.Location = new Point(0, 68);
            tblMetrics.Name = "tblMetrics";
            tblMetrics.Padding = new Padding(24, 8, 24, 8);
            tblMetrics.RowCount = 1;
            tblMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMetrics.Size = new Size(1362, 112);
            tblMetrics.TabIndex = 1;

            // 
            // cardDecisions
            // 
            cardDecisions.AccentColor = Color.Transparent;
            cardDecisions.Cursor = Cursors.Hand;
            cardDecisions.Dock = DockStyle.Fill;
            cardDecisions.Location = new Point(24, 8);
            cardDecisions.Margin = new Padding(0, 0, 8, 0);
            cardDecisions.Name = "cardDecisions";
            cardDecisions.Size = new Size(320, 96);
            cardDecisions.Subtext = "";
            cardDecisions.TabIndex = 0;
            cardDecisions.Title = "Hồ sơ chờ quyết định";
            cardDecisions.Value = "—";
            cardDecisions.ValueFontSize = 20F;
            cardDecisions.BoldTitle = false;

            // 
            // cardDisputes
            // 
            cardDisputes.AccentColor = Color.Transparent;
            cardDisputes.Cursor = Cursors.Hand;
            cardDisputes.Dock = DockStyle.Fill;
            cardDisputes.Location = new Point(352, 8);
            cardDisputes.Margin = new Padding(8, 0, 8, 0);
            cardDisputes.Name = "cardDisputes";
            cardDisputes.Size = new Size(320, 96);
            cardDisputes.Subtext = "";
            cardDisputes.TabIndex = 1;
            cardDisputes.Title = "Phản biện bất đồng";
            cardDisputes.Value = "—";
            cardDisputes.ValueFontSize = 20F;
            cardDisputes.BoldTitle = false;

            // 
            // cardPublishApproval
            // 
            cardPublishApproval.AccentColor = Color.Transparent;
            cardPublishApproval.Cursor = Cursors.Hand;
            cardPublishApproval.Dock = DockStyle.Fill;
            cardPublishApproval.Location = new Point(680, 8);
            cardPublishApproval.Margin = new Padding(8, 0, 8, 0);
            cardPublishApproval.Name = "cardPublishApproval";
            cardPublishApproval.Size = new Size(320, 96);
            cardPublishApproval.Subtext = "";
            cardPublishApproval.TabIndex = 2;
            cardPublishApproval.Title = "Duyệt bản in thử";
            cardPublishApproval.Value = "—";
            cardPublishApproval.ValueFontSize = 20F;
            cardPublishApproval.BoldTitle = false;

            // 
            // cardIssueRelease
            // 
            cardIssueRelease.AccentColor = Color.Transparent;
            cardIssueRelease.Cursor = Cursors.Hand;
            cardIssueRelease.Dock = DockStyle.Fill;
            cardIssueRelease.Location = new Point(1008, 8);
            cardIssueRelease.Margin = new Padding(8, 0, 0, 0);
            cardIssueRelease.Name = "cardIssueRelease";
            cardIssueRelease.Size = new Size(330, 96);
            cardIssueRelease.Subtext = "";
            cardIssueRelease.TabIndex = 3;
            cardIssueRelease.Title = "Số tạp chí chờ duyệt";
            cardIssueRelease.Value = "—";
            cardIssueRelease.ValueFontSize = 20F;
            cardIssueRelease.BoldTitle = false;

            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 248, 253);
            pnlContent.Controls.Add(pnlCard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 180);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(24, 8, 24, 16);
            pnlContent.Size = new Size(1362, 620);
            pnlContent.TabIndex = 2;

            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(dgvApprovals);
            pnlCard.Controls.Add(pnlCardHeader);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(24, 8);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(12);
            pnlCard.Size = new Size(1314, 596);
            pnlCard.TabIndex = 0;

            // 
            // dgvApprovals
            // 
            dgvApprovals.AllowUserToAddRows = false;
            dgvApprovals.AllowUserToDeleteRows = false;
            dgvApprovals.AllowUserToResizeRows = false;
            dgvApprovals.BackgroundColor = Color.White;
            dgvApprovals.BorderStyle = BorderStyle.None;
            dgvApprovals.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvApprovals.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvApprovals.ColumnHeadersHeight = 44;
            dgvApprovals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvApprovals.Columns.AddRange(new DataGridViewColumn[] {
                colCode,
                colTitle,
                colRequestType,
                colSubmitter,
                colSubmitDate,
                colWaitTime,
                colDossierStatus,
                colAction
            });
            dgvApprovals.Dock = DockStyle.Fill;
            dgvApprovals.GridColor = Color.FromArgb(225, 233, 241);
            dgvApprovals.Location = new Point(12, 88);
            dgvApprovals.MultiSelect = false;
            dgvApprovals.Name = "dgvApprovals";
            dgvApprovals.ReadOnly = true;
            dgvApprovals.RowHeadersVisible = false;
            dgvApprovals.RowTemplate.Height = 56;
            dgvApprovals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApprovals.Size = new Size(1290, 496);
            dgvApprovals.TabIndex = 1;

            // 
            // colCode
            // 
            colCode.HeaderText = "Mã bài";
            colCode.MinimumWidth = 85;
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            colCode.Width = 95;

            // 
            // colTitle
            // 
            colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTitle.HeaderText = "Tên bài báo / Số tạp chí";
            colTitle.MinimumWidth = 220;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;

            // 
            // colRequestType
            // 
            colRequestType.HeaderText = "Nội dung phê duyệt";
            colRequestType.MinimumWidth = 165;
            colRequestType.Name = "colRequestType";
            colRequestType.ReadOnly = true;
            colRequestType.Visible = false;
            colRequestType.Width = 185;

            // 
            // colSubmitter
            // 
            colSubmitter.HeaderText = "Người trình";
            colSubmitter.MinimumWidth = 100;
            colSubmitter.Name = "colSubmitter";
            colSubmitter.ReadOnly = true;
            colSubmitter.Width = 130;

            // 
            // colSubmitDate
            // 
            colSubmitDate.HeaderText = "Ngày trình";
            colSubmitDate.MinimumWidth = 95;
            colSubmitDate.Name = "colSubmitDate";
            colSubmitDate.ReadOnly = true;
            colSubmitDate.Width = 105;

            // 
            // colWaitTime
            // 
            colWaitTime.HeaderText = "Số ngày chờ";
            colWaitTime.MinimumWidth = 115;
            colWaitTime.Name = "colWaitTime";
            colWaitTime.ReadOnly = true;
            colWaitTime.Width = 115;

            // 
            // colDossierStatus
            // 
            colDossierStatus.HeaderText = "Người xử lý";
            colDossierStatus.MinimumWidth = 160;
            colDossierStatus.Name = "colDossierStatus";
            colDossierStatus.ReadOnly = true;
            colDossierStatus.Width = 220;

            // 
            // colAction
            // 
            colAction.HeaderText = "Thao tác";
            colAction.MinimumWidth = 110;
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            colAction.Width = 115;

            // 
            // pnlCardHeader
            // 
            pnlCardHeader.BackColor = Color.White;
            pnlCardHeader.Controls.Add(lblGridTitle);
            pnlCardHeader.Controls.Add(lblTableCount);
            pnlCardHeader.Controls.Add(txtSearch);
            pnlCardHeader.Controls.Add(cboTypeFilter);
            pnlCardHeader.Controls.Add(pnlFilterPill);
            pnlCardHeader.Controls.Add(btnOpenDossier);
            pnlCardHeader.Dock = DockStyle.Top;
            pnlCardHeader.Location = new Point(12, 12);
            pnlCardHeader.Name = "pnlCardHeader";
            pnlCardHeader.Size = new Size(1290, 76);
            pnlCardHeader.TabIndex = 0;

            // 
            // lblGridTitle
            // 
            lblGridTitle.AutoSize = true;
            lblGridTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblGridTitle.Location = new Point(0, 4);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Size = new Size(160, 21);
            lblGridTitle.TabIndex = 0;
            lblGridTitle.Text = "Hồ sơ chờ quyết định";
            lblGridTitle.UseMnemonic = false;

            // 
            // lblTableCount
            // 
            lblTableCount.AutoSize = true;
            lblTableCount.Font = new Font("Segoe UI", 9.5F);
            lblTableCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblTableCount.Location = new Point(200, 7);
            lblTableCount.Name = "lblTableCount";
            lblTableCount.Size = new Size(116, 17);
            lblTableCount.TabIndex = 1;
            lblTableCount.Text = "Hiển thị 0 hồ sơ";
            lblTableCount.UseMnemonic = false;

            // 
            // pnlFilterPill
            // 
            pnlFilterPill.BackColor = Color.White;
            pnlFilterPill.Controls.Add(lblFilterBadge);
            pnlFilterPill.Controls.Add(btnResetFilter);
            pnlFilterPill.Location = new Point(530, 32);
            pnlFilterPill.Name = "pnlFilterPill";
            pnlFilterPill.Size = new Size(260, 40);
            pnlFilterPill.TabIndex = 2;
            pnlFilterPill.Visible = false;

            // 
            // lblFilterBadge
            // 
            lblFilterBadge.AutoSize = true;
            lblFilterBadge.BackColor = Color.Transparent;
            lblFilterBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFilterBadge.ForeColor = Color.FromArgb(2, 132, 199);
            lblFilterBadge.Location = new Point(8, 9);
            lblFilterBadge.Name = "lblFilterBadge";
            lblFilterBadge.Size = new Size(68, 17);
            lblFilterBadge.TabIndex = 0;
            lblFilterBadge.Text = "Lọc: Tất cả";

            // 
            // btnResetFilter
            // 
            btnResetFilter.BackColor = Color.Transparent;
            btnResetFilter.Cursor = Cursors.Hand;
            btnResetFilter.FlatAppearance.BorderSize = 0;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetFilter.ForeColor = Color.FromArgb(2, 132, 199);
            btnResetFilter.Location = new Point(160, 0);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(92, 40);
            btnResetFilter.TabIndex = 0;
            btnResetFilter.Text = "Bỏ lọc";
            btnResetFilter.UseVisualStyleBackColor = false;

            // 
            // cboTypeFilter
            // 
            cboTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTypeFilter.Font = new Font("Segoe UI", 9.5F);
            cboTypeFilter.ForeColor = Color.FromArgb(22, 32, 43);
            cboTypeFilter.FormattingEnabled = true;
            cboTypeFilter.Location = new Point(330, 32);
            cboTypeFilter.Name = "cboTypeFilter";
            cboTypeFilter.Size = new Size(190, 25);
            cboTypeFilter.TabIndex = 1;

            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.ForeColor = Color.FromArgb(22, 32, 43);
            txtSearch.Location = new Point(0, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(320, 25);
            txtSearch.TabIndex = 0;

            // 
            // btnOpenDossier
            // 
            btnOpenDossier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenDossier.BorderColor = Color.Transparent;
            btnOpenDossier.BorderRadius = 6;
            btnOpenDossier.FlatStyle = FlatStyle.Flat;
            btnOpenDossier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenDossier.ForeColor = Color.White;
            btnOpenDossier.HoverColor = Color.FromArgb(13, 141, 220);
            btnOpenDossier.Location = new Point(1160, 34);
            btnOpenDossier.Name = "btnOpenDossier";
            btnOpenDossier.NormalColor = Color.FromArgb(29, 161, 242);
            btnOpenDossier.Padding = new Padding(14, 0, 14, 0);
            btnOpenDossier.PressedColor = Color.FromArgb(10, 116, 183);
            btnOpenDossier.Size = new Size(130, 38);
            btnOpenDossier.TabIndex = 3;
            btnOpenDossier.Text = "Mở bài báo";
            btnOpenDossier.UseConfiguredColors = true;
            btnOpenDossier.Visible = false;
            btnOpenDossier.UseVisualStyleBackColor = false;

            // 
            // UcEicDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = false;
            BackColor = Color.FromArgb(243, 248, 253);
            Controls.Add(pnlContent);
            Controls.Add(tblMetrics);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F);
            Name = "UcEicDashboard";
            Size = new Size(1362, 800);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tblMetrics.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlCardHeader.ResumeLayout(false);
            pnlCardHeader.PerformLayout();
            pnlFilterPill.ResumeLayout(false);
            pnlFilterPill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovals).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblUserGreeting;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tblMetrics;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardDecisions;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardDisputes;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardPublishApproval;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardIssueRelease;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlCardHeader;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblTableCount;
        private System.Windows.Forms.Panel pnlFilterPill;
        private System.Windows.Forms.Label lblFilterBadge;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.ComboBox cboTypeFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnOpenDossier;
        private System.Windows.Forms.DataGridView dgvApprovals;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubmitter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubmitDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaitTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDossierStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAction;

        // Legacy fields preserved to prevent NRE in any existing callers/tests:
        private System.Windows.Forms.Panel pnlUrgentQueue;
        private System.Windows.Forms.Panel pnlUrgentInner;
        private System.Windows.Forms.Label lblUrgentTitle;
        private System.Windows.Forms.TableLayoutPanel tblCards;
        private System.Windows.Forms.Panel pnlTask1;
        private System.Windows.Forms.TableLayoutPanel tblTask1;
        private System.Windows.Forms.Label lblUrgent1Desc;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAct1;
        private System.Windows.Forms.Panel pnlTask2;
        private System.Windows.Forms.TableLayoutPanel tblTask2;
        private System.Windows.Forms.Label lblUrgent2Desc;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAct2;
        private System.Windows.Forms.Panel pnlTask3;
        private System.Windows.Forms.TableLayoutPanel tblTask3;
        private System.Windows.Forms.Label lblUrgent3Desc;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnAct3;
        private System.Windows.Forms.Panel pnlWorkflow;
        private System.Windows.Forms.Panel pnlWorkflowInner;
        private System.Windows.Forms.FlowLayoutPanel flpWorkflow;
        private System.Windows.Forms.Label lblWorkflowTitle;
        private System.Windows.Forms.Button btnStep1;
        private System.Windows.Forms.Label lblArrow1;
        private System.Windows.Forms.Button btnStep2;
        private System.Windows.Forms.Label lblArrow2;
        private System.Windows.Forms.Button btnStep3;
        private System.Windows.Forms.Label lblArrow3;
        private System.Windows.Forms.Button btnStep4;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewAll;
    }
}
