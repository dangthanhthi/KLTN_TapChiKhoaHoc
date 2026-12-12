namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmThongBaoPopup
    {
        private System.ComponentModel.IContainer components = new System.ComponentModel.Container();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ReleaseResources();
                components?.Dispose();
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBadge = new System.Windows.Forms.Label();
            this.btnMarkAllRead = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.txtNotificationSearch = new System.Windows.Forms.TextBox();
            this.btnClearNotificationFilter = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.cboNotificationType = new System.Windows.Forms.ComboBox();
            this.dtpNotificationFrom = new QL_TapChi_WinForms.UI.Forms.FrmThongBaoPopup.NotificationDatePicker();
            this.dtpNotificationTo = new QL_TapChi_WinForms.UI.Forms.FrmThongBaoPopup.NotificationDatePicker();
            this.lblNotificationFrom = new System.Windows.Forms.Label();
            this.lblNotificationTo = new System.Windows.Forms.Label();
            this.lblNotificationDateError = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlState = new System.Windows.Forms.Panel();
            this.lblState = new System.Windows.Forms.Label();
            this.btnRetry = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.pnlHeader.SuspendLayout();
            this.pnlState.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblBadge);
            this.pnlHeader.Controls.Add(this.btnMarkAllRead);
            this.pnlHeader.Controls.Add(this.txtNotificationSearch);
            this.pnlHeader.Controls.Add(this.btnClearNotificationFilter);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(600, 116);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(164, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Thông báo";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = false;
            this.lblBadge.BackColor = System.Drawing.Color.Transparent;
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblBadge.Location = new System.Drawing.Point(186, 18);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(104, 28);
            this.lblBadge.TabIndex = 1;
            this.lblBadge.Text = "0 chưa xem";
            this.lblBadge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnMarkAllRead
            // 
            this.btnMarkAllRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMarkAllRead.AutoSize = false;
            this.btnMarkAllRead.BackColor = System.Drawing.Color.White;
            this.btnMarkAllRead.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnMarkAllRead.BorderRadius = 6;
            this.btnMarkAllRead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkAllRead.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnMarkAllRead.FlatAppearance.BorderSize = 1;
            this.btnMarkAllRead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkAllRead.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMarkAllRead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnMarkAllRead.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnMarkAllRead.Location = new System.Drawing.Point(344, 12);
            this.btnMarkAllRead.Name = "btnMarkAllRead";
            this.btnMarkAllRead.NormalColor = System.Drawing.Color.White;
            this.btnMarkAllRead.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnMarkAllRead.Size = new System.Drawing.Size(240, 40);
            this.btnMarkAllRead.TabIndex = 2;
            this.btnMarkAllRead.Text = "Đánh dấu đã xem tất cả";
            this.btnMarkAllRead.UseVisualStyleBackColor = false;
            // 
            // txtNotificationSearch
            // 
            this.txtNotificationSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotificationSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotificationSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNotificationSearch.Location = new System.Drawing.Point(16, 64);
            this.txtNotificationSearch.Name = "txtNotificationSearch";
            this.txtNotificationSearch.PlaceholderText = "Tìm mã bài hoặc tiêu đề…";
            this.txtNotificationSearch.Size = new System.Drawing.Size(462, 34);
            this.txtNotificationSearch.TabIndex = 3;
            // 
            // btnClearNotificationFilter
            // 
            this.btnClearNotificationFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearNotificationFilter.AutoSize = false;
            this.btnClearNotificationFilter.BackColor = System.Drawing.Color.White;
            this.btnClearNotificationFilter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnClearNotificationFilter.BorderRadius = 6;
            this.btnClearNotificationFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearNotificationFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnClearNotificationFilter.FlatAppearance.BorderSize = 1;
            this.btnClearNotificationFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearNotificationFilter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClearNotificationFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnClearNotificationFilter.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClearNotificationFilter.Location = new System.Drawing.Point(486, 62);
            this.btnClearNotificationFilter.Name = "btnClearNotificationFilter";
            this.btnClearNotificationFilter.NormalColor = System.Drawing.Color.White;
            this.btnClearNotificationFilter.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnClearNotificationFilter.Size = new System.Drawing.Size(98, 38);
            this.btnClearNotificationFilter.TabIndex = 4;
            this.btnClearNotificationFilter.Text = "Bộ lọc";
            this.btnClearNotificationFilter.UseVisualStyleBackColor = false;
            // 
            // cboNotificationType
            // 
            this.cboNotificationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNotificationType.Location = new System.Drawing.Point(16, 112);
            this.cboNotificationType.Name = "cboNotificationType";
            this.cboNotificationType.Size = new System.Drawing.Size(568, 30);
            this.cboNotificationType.TabIndex = 5;
            this.cboNotificationType.Visible = false;
            // 
            // dtpNotificationFrom
            // 
            this.dtpNotificationFrom.Location = new System.Drawing.Point(16, 172);
            this.dtpNotificationFrom.Name = "dtpNotificationFrom";
            this.dtpNotificationFrom.Size = new System.Drawing.Size(280, 30);
            this.dtpNotificationFrom.TabIndex = 6;
            this.dtpNotificationFrom.Visible = false;
            // 
            // dtpNotificationTo
            // 
            this.dtpNotificationTo.Location = new System.Drawing.Point(304, 172);
            this.dtpNotificationTo.Name = "dtpNotificationTo";
            this.dtpNotificationTo.Size = new System.Drawing.Size(280, 30);
            this.dtpNotificationTo.TabIndex = 7;
            this.dtpNotificationTo.Visible = false;
            // 
            // lblNotificationFrom
            // 
            this.lblNotificationFrom.AutoSize = false;
            this.lblNotificationFrom.Location = new System.Drawing.Point(16, 148);
            this.lblNotificationFrom.Name = "lblNotificationFrom";
            this.lblNotificationFrom.Size = new System.Drawing.Size(280, 22);
            this.lblNotificationFrom.TabIndex = 8;
            this.lblNotificationFrom.Text = "Từ ngày";
            this.lblNotificationFrom.UseMnemonic = false;
            this.lblNotificationFrom.Visible = false;
            // 
            // lblNotificationTo
            // 
            this.lblNotificationTo.AutoSize = false;
            this.lblNotificationTo.Location = new System.Drawing.Point(304, 148);
            this.lblNotificationTo.Name = "lblNotificationTo";
            this.lblNotificationTo.Size = new System.Drawing.Size(280, 22);
            this.lblNotificationTo.TabIndex = 9;
            this.lblNotificationTo.Text = "Đến ngày";
            this.lblNotificationTo.UseMnemonic = false;
            this.lblNotificationTo.Visible = false;
            // 
            // lblNotificationDateError
            // 
            this.lblNotificationDateError.AutoSize = false;
            this.lblNotificationDateError.Location = new System.Drawing.Point(16, 206);
            this.lblNotificationDateError.Name = "lblNotificationDateError";
            this.lblNotificationDateError.Size = new System.Drawing.Size(568, 22);
            this.lblNotificationDateError.TabIndex = 10;
            this.lblNotificationDateError.UseMnemonic = false;
            this.lblNotificationDateError.Visible = false;
            // 
            // pnlState
            // 
            this.pnlState.BackColor = System.Drawing.Color.White;
            this.pnlState.Controls.Add(this.lblState);
            this.pnlState.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlState.Location = new System.Drawing.Point(0, 116);
            this.pnlState.Name = "pnlState";
            this.pnlState.Padding = new System.Windows.Forms.Padding(20);
            this.pnlState.Size = new System.Drawing.Size(600, 120);
            this.pnlState.TabIndex = 1;
            // 
            // lblState
            // 
            this.lblState.AutoSize = false;
            this.lblState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblState.Location = new System.Drawing.Point(16, 16);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(568, 88);
            this.lblState.TabIndex = 0;
            this.lblState.Text = "Chưa có thông báo mới\r\n\r\nCác thông báo về bài báo và phản biện sẽ hiển thị tại đây.";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblState.UseMnemonic = false;
            // 
            // btnRetry
            // 
            this.btnRetry.AutoSize = false;
            this.btnRetry.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.btnRetry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnRetry.Location = new System.Drawing.Point(16, 108);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(110, 36);
            this.btnRetry.TabIndex = 1;
            this.btnRetry.Text = "Thử lại";
            this.btnRetry.Visible = false;
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 236);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(600, 444);
            this.pnlContent.TabIndex = 2;
            // 
            // FrmThongBaoPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 680);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlState);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmThongBaoPopup";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Thông báo";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlState.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblBadge;
        private UI.Components.ModernButton btnMarkAllRead;
        private Panel pnlContent;
        private Panel pnlState;
        private Label lblState;
        private UI.Components.ModernButton btnRetry;
        private TextBox txtNotificationSearch;
        private ComboBox cboNotificationType;
        private UI.Components.ModernButton btnClearNotificationFilter;
        private NotificationDatePicker dtpNotificationFrom;
        private NotificationDatePicker dtpNotificationTo;
        private Label lblNotificationFrom;
        private Label lblNotificationTo;
        private Label lblNotificationDateError;
    }
}
