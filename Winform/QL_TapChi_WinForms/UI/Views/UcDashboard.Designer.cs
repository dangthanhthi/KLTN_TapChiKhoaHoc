using System.Windows.Forms;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views
{
    partial class UcDashboard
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
            cardScreening = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardReview = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardDecision = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            cardPublished = new QL_TapChi_WinForms.UI.Components.MetricCardControl();
            pnlContent = new Panel();
            pnlCard = new Panel();
            dgvRecent = new DataGridView();
            pnlCardHeader = new Panel();
            lblGridTitle = new Label();
            lblTableCount = new Label();
            pnlFilterPill = new Panel();
            lblFilterBadge = new Label();
            btnResetFilter = new QL_TapChi_WinForms.UI.Components.ActionButton();
            pnlOverviewSearch = new Panel();
            txtSearch = new TextBox();
            btnOverviewFilters = new QL_TapChi_WinForms.UI.Components.ActionButton();
            btnOpenDossier = new QL_TapChi_WinForms.UI.Components.ModernButton();

            // Legacy controls preserved to prevent NRE
            pnlUrgentQueue = new Panel();
            pnlUrgentQueue.Visible = false;
            pnlUrgentInner = new Panel();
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
            lblUrgentTitle = new Label();
            pnlWorkflow = new Panel();
            pnlWorkflow.Visible = false;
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
            lblArrow4 = new Label();
            btnStep5 = new QL_TapChi_WinForms.UI.Components.ActionButton();
            btnViewAll = new QL_TapChi_WinForms.UI.Components.ModernButton();

            pnlTop.SuspendLayout();
            tblMetrics.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlCard.SuspendLayout();
            pnlCardHeader.SuspendLayout();
            pnlFilterPill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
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
            pnlTop.Padding = new Padding(24, 12, 24, 12);
            pnlTop.Size = new Size(1362, 74);
            pnlTop.TabIndex = 0;
            // 
            // lblEyebrow
            // 
            lblEyebrow.AutoSize = true;
            lblEyebrow.Location = new Point(0, 0);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.Size = new Size(0, 20);
            lblEyebrow.TabIndex = 0;
            lblEyebrow.Visible = false;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblHeaderTitle.Location = new Point(24, 12);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(265, 37);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "Tổng quan công việc";
            lblHeaderTitle.UseMnemonic = false;
            // 
            // lblUserGreeting
            // 
            lblUserGreeting.AutoSize = true;
            lblUserGreeting.Font = new Font("Segoe UI", 10F);
            lblUserGreeting.ForeColor = Color.FromArgb(100, 116, 139);
            lblUserGreeting.Location = new Point(25, 48);
            lblUserGreeting.Name = "lblUserGreeting";
            lblUserGreeting.Size = new Size(357, 23);
            lblUserGreeting.TabIndex = 2;
            lblUserGreeting.Text = "";
            lblUserGreeting.Visible = false;
            lblUserGreeting.UseMnemonic = false;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.AutoSize = false;
            btnRefresh.BackColor = Color.White;
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.BorderRadius = 6;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(22, 32, 43);
            btnRefresh.HoverColor = Color.FromArgb(243, 248, 253);
            btnRefresh.Location = new Point(1228, 18);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NormalColor = Color.White;
            btnRefresh.Padding = new Padding(14, 0, 14, 0);
            btnRefresh.PressedColor = Color.FromArgb(228, 239, 250);
            btnRefresh.Size = new Size(110, 38);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Làm mới";
            btnRefresh.Visible = false;
            btnRefresh.TabStop = false;
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // tblMetrics
            // 
            tblMetrics.BackColor = Color.FromArgb(243, 248, 253);
            tblMetrics.ColumnCount = 4;
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMetrics.Controls.Add(cardScreening, 0, 0);
            tblMetrics.Controls.Add(cardReview, 1, 0);
            tblMetrics.Controls.Add(cardDecision, 2, 0);
            tblMetrics.Controls.Add(cardPublished, 3, 0);
            tblMetrics.Dock = DockStyle.Top;
            tblMetrics.Location = new Point(0, 74);
            tblMetrics.Name = "tblMetrics";
            tblMetrics.Padding = new Padding(24, 6, 24, 6);
            tblMetrics.RowCount = 1;
            tblMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMetrics.Size = new Size(1362, 94);
            tblMetrics.TabIndex = 1;
            // 
            // cardScreening
            // 
            cardScreening.AccentColor = Color.Transparent;
            cardScreening.BackColor = Color.White;
            cardScreening.Cursor = Cursors.Hand;
            cardScreening.Dock = DockStyle.Fill;
            cardScreening.IsSelected = false;
            cardScreening.Location = new Point(24, 6);
            cardScreening.Margin = new Padding(0, 0, 6, 0);
            cardScreening.Name = "cardScreening";
            cardScreening.Size = new Size(322, 82);
            cardScreening.Subtext = "";
            cardScreening.TabIndex = 0;
            cardScreening.Title = "Sơ duyệt";
            cardScreening.Value = "—";
            // 
            // cardReview
            // 
            cardReview.AccentColor = Color.Transparent;
            cardReview.BackColor = Color.White;
            cardReview.Cursor = Cursors.Hand;
            cardReview.Dock = DockStyle.Fill;
            cardReview.IsSelected = false;
            cardReview.Location = new Point(355, 6);
            cardReview.Margin = new Padding(3, 0, 3, 0);
            cardReview.Name = "cardReview";
            cardReview.Size = new Size(322, 82);
            cardReview.Subtext = "";
            cardReview.TabIndex = 1;
            cardReview.Title = "Phản biện";
            cardReview.Value = "—";
            // 
            // cardDecision
            // 
            cardDecision.AccentColor = Color.Transparent;
            cardDecision.BackColor = Color.White;
            cardDecision.Cursor = Cursors.Hand;
            cardDecision.Dock = DockStyle.Fill;
            cardDecision.IsSelected = false;
            cardDecision.Location = new Point(683, 6);
            cardDecision.Margin = new Padding(3, 0, 3, 0);
            cardDecision.Name = "cardDecision";
            cardDecision.Size = new Size(322, 82);
            cardDecision.Subtext = "";
            cardDecision.TabIndex = 2;
            cardDecision.Title = "Bản sửa và tờ trình";
            cardDecision.Value = "—";
            // 
            // cardPublished
            // 
            cardPublished.AccentColor = Color.Transparent;
            cardPublished.BackColor = Color.White;
            cardPublished.Cursor = Cursors.Hand;
            cardPublished.Dock = DockStyle.Fill;
            cardPublished.IsSelected = false;
            cardPublished.Location = new Point(1014, 6);
            cardPublished.Margin = new Padding(6, 0, 0, 0);
            cardPublished.Name = "cardPublished";
            cardPublished.Size = new Size(324, 82);
            cardPublished.Subtext = "";
            cardPublished.TabIndex = 3;
            cardPublished.Title = "Chế bản";
            cardPublished.Value = "—";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 248, 253);
            pnlContent.Controls.Add(pnlCard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 168);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(24, 6, 24, 20);
            pnlContent.Size = new Size(1362, 548);
            pnlContent.TabIndex = 2;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(dgvRecent);
            pnlCard.Controls.Add(pnlCardHeader);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(24, 6);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(16);
            pnlCard.Size = new Size(1314, 522);
            pnlCard.TabIndex = 0;
            // 
            // dgvRecent
            // 
            dgvRecent.BackgroundColor = Color.White;
            dgvRecent.BorderStyle = BorderStyle.None;
            dgvRecent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecent.Dock = DockStyle.Fill;
            dgvRecent.Location = new Point(16, 100);
            dgvRecent.Name = "dgvRecent";
            dgvRecent.RowHeadersVisible = false;
            dgvRecent.RowHeadersWidth = 51;
            dgvRecent.Size = new Size(1282, 406);
            dgvRecent.TabIndex = 1;
            // 
            // pnlCardHeader
            // 
            pnlCardHeader.BackColor = Color.White;
            pnlCardHeader.Controls.Add(lblGridTitle);
            pnlCardHeader.Controls.Add(lblTableCount);
            pnlCardHeader.Controls.Add(pnlOverviewSearch);
            pnlCardHeader.Controls.Add(btnOverviewFilters);
            pnlCardHeader.Controls.Add(pnlFilterPill);
            pnlCardHeader.Controls.Add(btnOpenDossier);
            pnlCardHeader.Dock = DockStyle.Top;
            pnlCardHeader.Location = new Point(16, 16);
            pnlCardHeader.Name = "pnlCardHeader";
            pnlCardHeader.Size = new Size(1282, 84);
            pnlCardHeader.TabIndex = 0;
            // 
            // lblGridTitle
            // 
            lblGridTitle.AutoSize = true;
            lblGridTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(22, 32, 43);
            lblGridTitle.Location = new Point(0, 0);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Size = new Size(244, 30);
            lblGridTitle.TabIndex = 0;
            lblGridTitle.Text = "Bản thảo đang theo dõi";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // lblTableCount
            // 
            lblTableCount.AutoSize = true;
            lblTableCount.Font = new Font("Segoe UI", 10F);
            lblTableCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblTableCount.Location = new Point(1116, 4);
            lblTableCount.Name = "lblTableCount";
            lblTableCount.Size = new Size(166, 23);
            lblTableCount.TabIndex = 1;
            lblTableCount.Text = "";
            lblTableCount.Visible = false;
            lblTableCount.TextAlign = ContentAlignment.MiddleRight;
            lblTableCount.UseMnemonic = false;
            // 
            // pnlFilterPill
            // 
            pnlFilterPill.AutoSize = true;
            pnlFilterPill.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFilterPill.BackColor = Color.White;
            pnlFilterPill.Controls.Add(lblFilterBadge);
            pnlFilterPill.Controls.Add(btnResetFilter);
            pnlFilterPill.Location = new Point(440, 38);
            pnlFilterPill.Name = "pnlFilterPill";
            pnlFilterPill.Padding = Padding.Empty;
            pnlFilterPill.Size = new Size(198, 38);
            pnlFilterPill.TabIndex = 2;
            // 
            // lblFilterBadge
            // 
            lblFilterBadge.AutoSize = true;
            lblFilterBadge.BackColor = Color.Transparent;
            lblFilterBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFilterBadge.ForeColor = Color.FromArgb(58, 100, 151);
            lblFilterBadge.Location = new Point(6, 7);
            lblFilterBadge.Name = "lblFilterBadge";
            lblFilterBadge.Size = new Size(125, 23);
            lblFilterBadge.TabIndex = 0;
            lblFilterBadge.Text = "Tất cả bản thảo";
            lblFilterBadge.TextAlign = ContentAlignment.MiddleLeft;
            lblFilterBadge.UseMnemonic = false;
            // 
            // btnResetFilter
            // 
            btnResetFilter.AutoSize = true;
            btnResetFilter.BackColor = Color.Transparent;
            btnResetFilter.Cursor = Cursors.Hand;
            btnResetFilter.FlatAppearance.BorderSize = 0;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetFilter.ForeColor = Color.FromArgb(58, 100, 151);
            btnResetFilter.Location = new Point(137, 3);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(55, 31);
            btnResetFilter.TabIndex = 1;
            btnResetFilter.Text = "✕ Bỏ lọc";
            btnResetFilter.UseVisualStyleBackColor = false;
            btnResetFilter.Visible = false;
            // 
            // txtSearch
            // 
            pnlOverviewSearch.Name = "pnlOverviewSearch";
            pnlOverviewSearch.BackColor = Color.White;
            pnlOverviewSearch.Controls.Add(txtSearch);
            pnlOverviewSearch.Location = new Point(0, 38);
            pnlOverviewSearch.Size = new Size(320, 40);
            pnlOverviewSearch.TabIndex = 0;
            btnOverviewFilters.Name = "btnOverviewFilters";
            btnOverviewFilters.Text = "Bộ lọc";
            btnOverviewFilters.Location = new Point(330, 38);
            btnOverviewFilters.Size = new Size(100, 40);
            btnOverviewFilters.TabIndex = 1;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(10, 7);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm mã hoặc tên bài...";
            txtSearch.Size = new Size(300, 31);
            txtSearch.TabIndex = 0;
            // 
            // btnOpenDossier
            // 
            btnOpenDossier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenDossier.AutoSize = false;
            btnOpenDossier.BackColor = Color.FromArgb(29, 161, 242);
            btnOpenDossier.BorderColor = Color.Transparent;
            btnOpenDossier.BorderRadius = 6;
            btnOpenDossier.Enabled = false;
            btnOpenDossier.FlatStyle = FlatStyle.Flat;
            btnOpenDossier.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnOpenDossier.ForeColor = Color.White;
            btnOpenDossier.HoverColor = Color.FromArgb(13, 141, 220);
            btnOpenDossier.Location = new Point(1152, 38);
            btnOpenDossier.Name = "btnOpenDossier";
            btnOpenDossier.NormalColor = Color.FromArgb(29, 161, 242);
            btnOpenDossier.Padding = new Padding(16, 0, 16, 0);
            btnOpenDossier.PressedColor = Color.FromArgb(10, 116, 183);
            btnOpenDossier.Size = new Size(130, 38);
            btnOpenDossier.TabIndex = 3;
            btnOpenDossier.Text = "Mở bài báo";
            btnOpenDossier.UseVisualStyleBackColor = false;
            btnOpenDossier.Visible = false;
            // 
            // UcDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 248, 253);
            Controls.Add(pnlContent);
            Controls.Add(tblMetrics);
            Controls.Add(pnlTop);
            Name = "UcDashboard";
            Size = new Size(1362, 716);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tblMetrics.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlCardHeader.ResumeLayout(false);
            pnlCardHeader.PerformLayout();
            pnlFilterPill.ResumeLayout(false);
            pnlFilterPill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblUserGreeting;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tblMetrics;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardScreening;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardReview;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardDecision;
        private QL_TapChi_WinForms.UI.Components.MetricCardControl cardPublished;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlCardHeader;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblTableCount;
        private System.Windows.Forms.Panel pnlFilterPill;
        private System.Windows.Forms.Label lblFilterBadge;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Panel pnlOverviewSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private QL_TapChi_WinForms.UI.Components.ActionButton btnOverviewFilters;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnOpenDossier;
        private System.Windows.Forms.DataGridView dgvRecent;

        // Legacy fields preserved to prevent NRE in any existing callers:
        private System.Windows.Forms.Panel pnlUrgentQueue;
        private System.Windows.Forms.Panel pnlUrgentInner;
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
        private System.Windows.Forms.Label lblUrgentTitle;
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
        private System.Windows.Forms.Label lblArrow4;
        private System.Windows.Forms.Button btnStep5;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnViewAll;
    }
}
