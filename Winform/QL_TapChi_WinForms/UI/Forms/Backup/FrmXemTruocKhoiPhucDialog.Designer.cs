namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmXemTruocKhoiPhucDialog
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            pnlHeader = new System.Windows.Forms.Panel();
            lblSub = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pnlFooter = new System.Windows.Forms.Panel();
            btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();
            btnProceed = new QL_TapChi_WinForms.UI.Components.ModernButton();
            pnlContent = new System.Windows.Forms.Panel();
            dgvTables = new System.Windows.Forms.DataGridView();
            colTable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInserted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDeleted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUnchanged = new System.Windows.Forms.DataGridViewTextBoxColumn();
            pnlScope = new System.Windows.Forms.Panel();
            lblScopeNotice = new System.Windows.Forms.Label();
            pnlSpacer1 = new System.Windows.Forms.Panel();
            pnlMeta = new System.Windows.Forms.Panel();
            lblTotals = new System.Windows.Forms.Label();
            lblSourceDb = new System.Windows.Forms.Label();
            lblTime = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTables).BeginInit();
            pnlScope.SuspendLayout();
            pnlMeta.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(24, 16, 24, 12);
            pnlHeader.Size = new System.Drawing.Size(864, 75);
            pnlHeader.TabIndex = 0;
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSub.Location = new System.Drawing.Point(24, 45);
            lblSub.Name = "lblSub";
            lblSub.Size = new System.Drawing.Size(738, 17);
            lblSub.TabIndex = 1;
            lblSub.Text = "Kiểm tra chi tiết các thay đổi trên từng bảng dữ liệu trước khi quyết định đưa toàn bộ CSDL về trạng thái bản sao lưu.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Location = new System.Drawing.Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(438, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Bước 1 / 2: Xem trước & Đánh giá tác động khôi phục";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = System.Drawing.Color.White;
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnProceed);
            pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlFooter.Location = new System.Drawing.Point(0, 567);
            pnlFooter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            pnlFooter.Size = new System.Drawing.Size(864, 64);
            pnlFooter.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnCancel.AutoSize = false;
            btnCancel.BackColor = System.Drawing.Color.White;
            btnCancel.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnCancel.BorderRadius = 5;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnCancel.HoverColor = System.Drawing.Color.FromArgb(243, 248, 253);
            btnCancel.Location = new System.Drawing.Point(520, 12);
            btnCancel.Margin = new System.Windows.Forms.Padding(0);
            btnCancel.Name = "btnCancel";
            btnCancel.NormalColor = System.Drawing.Color.White;
            btnCancel.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btnCancel.PressedColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnCancel.Size = new System.Drawing.Size(120, 40);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnProceed
            // 
            btnProceed.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnProceed.AutoSize = false;
            btnProceed.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
            btnProceed.BorderColor = System.Drawing.Color.Transparent;
            btnProceed.BorderRadius = 5;
            btnProceed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnProceed.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnProceed.ForeColor = System.Drawing.Color.White;
            btnProceed.HoverColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnProceed.Location = new System.Drawing.Point(652, 12);
            btnProceed.Margin = new System.Windows.Forms.Padding(0);
            btnProceed.Name = "btnProceed";
            btnProceed.NormalColor = System.Drawing.Color.FromArgb(2, 132, 199);
            btnProceed.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btnProceed.PressedColor = System.Drawing.Color.FromArgb(2, 84, 130);
            btnProceed.Size = new System.Drawing.Size(188, 40);
            btnProceed.TabIndex = 1;
            btnProceed.Text = "Tiếp tục bước 2 →";
            btnProceed.UseConfiguredColors = true;
            btnProceed.UseVisualStyleBackColor = false;
            btnProceed.Click += BtnProceed_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(dgvTables);
            pnlContent.Controls.Add(pnlScope);
            pnlContent.Controls.Add(pnlSpacer1);
            pnlContent.Controls.Add(pnlMeta);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 75);
            pnlContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            pnlContent.Size = new System.Drawing.Size(864, 492);
            pnlContent.TabIndex = 1;
            // 
            // dgvTables
            // 
            dgvTables.AllowUserToAddRows = false;
            dgvTables.AllowUserToDeleteRows = false;
            dgvTables.BackgroundColor = System.Drawing.Color.White;
            dgvTables.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvTables.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvTables.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTables.ColumnHeadersHeight = 36;
            dgvTables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTables.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colTable, colInFile, colInserted, colUpdated, colDeleted, colUnchanged });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvTables.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTables.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvTables.EnableHeadersVisualStyles = false;
            dgvTables.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvTables.Location = new System.Drawing.Point(24, 102);
            dgvTables.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dgvTables.Name = "dgvTables";
            dgvTables.ReadOnly = true;
            dgvTables.RowHeadersVisible = false;
            dgvTables.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            dgvTables.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvTables.RowTemplate.Height = 32;
            dgvTables.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTables.Size = new System.Drawing.Size(816, 318);
            dgvTables.TabIndex = 2;
            // 
            // colTable
            // 
            colTable.HeaderText = "Tên bảng";
            colTable.MinimumWidth = 150;
            colTable.Name = "colTable";
            colTable.ReadOnly = true;
            colTable.Width = 200;
            // 
            // colInFile
            // 
            colInFile.HeaderText = "Dòng sao lưu";
            colInFile.MinimumWidth = 80;
            colInFile.Name = "colInFile";
            colInFile.ReadOnly = true;
            colInFile.Width = 110;
            // 
            // colInserted
            // 
            colInserted.HeaderText = "Thêm mới";
            colInserted.MinimumWidth = 70;
            colInserted.Name = "colInserted";
            colInserted.ReadOnly = true;
            colInserted.Width = 95;
            // 
            // colUpdated
            // 
            colUpdated.HeaderText = "Cập nhật";
            colUpdated.MinimumWidth = 70;
            colUpdated.Name = "colUpdated";
            colUpdated.ReadOnly = true;
            colUpdated.Width = 95;
            // 
            // colDeleted
            // 
            colDeleted.HeaderText = "Xóa bỏ";
            colDeleted.MinimumWidth = 70;
            colDeleted.Name = "colDeleted";
            colDeleted.ReadOnly = true;
            colDeleted.Width = 95;
            // 
            // colUnchanged
            // 
            colUnchanged.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colUnchanged.HeaderText = "Giữ nguyên";
            colUnchanged.MinimumWidth = 80;
            colUnchanged.Name = "colUnchanged";
            colUnchanged.ReadOnly = true;
            // 
            // pnlScope
            // 
            pnlScope.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlScope.Controls.Add(lblScopeNotice);
            pnlScope.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlScope.Location = new System.Drawing.Point(24, 420);
            pnlScope.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlScope.Name = "pnlScope";
            pnlScope.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            pnlScope.Size = new System.Drawing.Size(816, 56);
            pnlScope.TabIndex = 3;
            // 
            // lblScopeNotice
            // 
            lblScopeNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            lblScopeNotice.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblScopeNotice.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblScopeNotice.Location = new System.Drawing.Point(12, 8);
            lblScopeNotice.Name = "lblScopeNotice";
            lblScopeNotice.Size = new System.Drawing.Size(792, 40);
            lblScopeNotice.TabIndex = 0;
            lblScopeNotice.Text = "LƯU Ý PHẠM VI TÀI LIỆU: File đính kèm bản thảo (PDF/Word trong thư mục Uploads) nằm trên ổ đĩa máy chủ, không thuộc cơ sở dữ liệu. Toàn bộ các file này ĐƯỢC BẢO TOÀN NGUYÊN VẸN, không bị xóa hay thay thế.";
            // 
            // pnlSpacer1
            // 
            pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSpacer1.Location = new System.Drawing.Point(24, 88);
            pnlSpacer1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlSpacer1.Name = "pnlSpacer1";
            pnlSpacer1.Size = new System.Drawing.Size(816, 14);
            pnlSpacer1.TabIndex = 1;
            // 
            // pnlMeta
            // 
            pnlMeta.BackColor = System.Drawing.Color.White;
            pnlMeta.Controls.Add(lblTotals);
            pnlMeta.Controls.Add(lblSourceDb);
            pnlMeta.Controls.Add(lblTime);
            pnlMeta.Dock = System.Windows.Forms.DockStyle.Top;
            pnlMeta.Location = new System.Drawing.Point(24, 16);
            pnlMeta.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            pnlMeta.Name = "pnlMeta";
            pnlMeta.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            pnlMeta.Size = new System.Drawing.Size(816, 72);
            pnlMeta.TabIndex = 0;
            // 
            // lblTotals
            // 
            lblTotals.AutoSize = true;
            lblTotals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTotals.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTotals.Location = new System.Drawing.Point(16, 42);
            lblTotals.Name = "lblTotals";
            lblTotals.Size = new System.Drawing.Size(126, 19);
            lblTotals.TabIndex = 2;
            lblTotals.Text = "Tổng hợp thay đổi:";
            // 
            // lblSourceDb
            // 
            lblSourceDb.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblSourceDb.AutoSize = true;
            lblSourceDb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblSourceDb.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSourceDb.Location = new System.Drawing.Point(540, 12);
            lblSourceDb.Name = "lblSourceDb";
            lblSourceDb.Size = new System.Drawing.Size(84, 17);
            lblSourceDb.TabIndex = 1;
            lblSourceDb.Text = "CSDL nguồn: ";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTime.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            lblTime.Location = new System.Drawing.Point(16, 12);
            lblTime.Name = "lblTime";
            lblTime.Size = new System.Drawing.Size(176, 17);
            lblTime.TabIndex = 0;
            lblTime.Text = "Thời điểm tạo bản sao lưu: ";
            // 
            // FrmXemTruocKhoiPhucDialog
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(864, 631);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmXemTruocKhoiPhucDialog";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Bước 1: Xem trước & Đánh giá tác động khôi phục";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTables).EndInit();
            pnlScope.ResumeLayout(false);
            pnlMeta.ResumeLayout(false);
            pnlMeta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlFooter;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnCancel;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnProceed;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlMeta;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblSourceDb;
        private System.Windows.Forms.Label lblTotals;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.DataGridView dgvTables;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInFile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInserted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnchanged;
        private System.Windows.Forms.Panel pnlScope;
        private System.Windows.Forms.Label lblScopeNotice;
    }
}