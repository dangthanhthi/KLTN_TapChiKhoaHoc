namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmNativeBak
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if(disposing) { timerPoll?.Dispose(); api?.Dispose(); components?.Dispose(); }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layout = new TableLayoutPanel();
            lblTitle = new Label();
            lblDescription = new Label();
            authRow = new FlowLayoutPanel();
            lblKey = new Label();
            txtKey = new TextBox();
            btnConnect = new Button();
            btnSetupKey = new Button();
            btnSaveKey = new Button();
            actions = new FlowLayoutPanel();
            btnRefresh = new Button();
            btnBackup = new Button();
            btnResume = new Button();
            btnAutomation = new Button();
            grid = new DataGridView();
            colCreated = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colKind = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            lblStatus = new Label();
            chkBroken = new CheckBox();
            footer = new FlowLayoutPanel();
            btnRestore = new Button();
            btnClose = new Button();
            timerPoll = new System.Windows.Forms.Timer(components);
            layout.SuspendLayout(); authRow.SuspendLayout(); actions.SuspendLayout(); footer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit(); SuspendLayout();
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100F));
            layout.RowCount = 8;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Dock = DockStyle.Fill; layout.Padding = new Padding(24); layout.Name = "layout";
            layout.Controls.Add(lblTitle,0,0); layout.Controls.Add(lblDescription,0,1); layout.Controls.Add(authRow,0,2);
            layout.Controls.Add(actions,0,3); layout.Controls.Add(grid,0,4); layout.Controls.Add(lblStatus,0,5);
            layout.Controls.Add(chkBroken,0,6); layout.Controls.Add(footer,0,7);
            lblTitle.AutoSize = true; lblTitle.Dock = DockStyle.Fill; lblTitle.Font = new Font("Segoe UI",20F,FontStyle.Bold);
            lblTitle.Margin = new Padding(0,0,0,12); lblTitle.Text = "Sao lưu và khôi phục BAK"; lblTitle.Name = "lblTitle";
            lblDescription.AutoSize = true; lblDescription.Dock = DockStyle.Fill; lblDescription.Margin = new Padding(0,0,0,16);
            lblDescription.Text = "Bản BAK được lưu trên máy chủ SQL. File PDF, Word và ảnh trong Uploads được lưu riêng."; lblDescription.Name = "lblDescription";
            authRow.AutoSize = true; authRow.Dock = DockStyle.Fill; authRow.Margin = new Padding(0,0,0,12); authRow.Name = "authRow";
            authRow.Controls.Add(lblKey); authRow.Controls.Add(txtKey); authRow.Controls.Add(btnConnect);authRow.Controls.Add(btnSetupKey);authRow.Controls.Add(btnSaveKey);
            lblKey.AutoSize = true; lblKey.Text = "Mã phục hồi:"; lblKey.Margin = new Padding(0,12,10,0); lblKey.Name = "lblKey";
            txtKey.Name = "txtKey";txtKey.Width = 460;txtKey.Margin = new Padding(0,7,12,7);txtKey.UseSystemPasswordChar = true;
            btnConnect.AutoSize = true;btnConnect.MinimumSize = new Size(140,44);btnConnect.Text = "Kết nối";btnConnect.Name = "btnConnect";
            btnSetupKey.AutoSize = true;btnSetupKey.MinimumSize = new Size(230,44);btnSetupKey.Text = "Tạo / đổi mã phục hồi";btnSetupKey.Name = "btnSetupKey";
            btnSaveKey.AutoSize = true;btnSaveKey.MinimumSize = new Size(160,44);btnSaveKey.Text = "Lưu mã ra file";btnSaveKey.Name = "btnSaveKey";
            actions.AutoSize = true;actions.Dock = DockStyle.Fill;actions.Margin = new Padding(0,0,0,12);actions.Name = "actions";
            actions.Controls.Add(btnRefresh);actions.Controls.Add(btnBackup);actions.Controls.Add(btnResume);actions.Controls.Add(btnAutomation);
            btnRefresh.AutoSize = true;btnRefresh.MinimumSize = new Size(130,44);btnRefresh.Text = "Làm mới";btnRefresh.Name = "btnRefresh";
            btnBackup.AutoSize = true;btnBackup.MinimumSize = new Size(180,44);btnBackup.Text = "Tạo bản BAK";btnBackup.Name = "btnBackup";
            btnResume.AutoSize = true;btnResume.MinimumSize = new Size(260,44);btnResume.Text = "Kiểm tra và mở lại hệ thống";btnResume.Name = "btnResume";
            btnAutomation.AutoSize = true;btnAutomation.MinimumSize = new Size(270,44);btnAutomation.Text = "Cho phép tác vụ tự động";btnAutomation.Name = "btnAutomation";
            grid.Dock = DockStyle.Fill;grid.Name = "grid";grid.BackgroundColor = Color.White;grid.BorderStyle = BorderStyle.FixedSingle;
            grid.ReadOnly = true;grid.AllowUserToAddRows = false;grid.AllowUserToDeleteRows = false;grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;grid.RowHeadersVisible = false;
            grid.AutoGenerateColumns = false;grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;grid.ColumnHeadersHeight = 54;grid.RowTemplate.Height = 62;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10,6,10,6);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;grid.DefaultCellStyle.Padding = new Padding(10);
            grid.Columns.AddRange(colCreated,colName,colKind,colState);
            colCreated.Name = "colCreated";colCreated.HeaderText = "Ngày tạo";colCreated.FillWeight = 21F;colCreated.MinimumWidth = 180;
            colName.Name = "colName";colName.HeaderText = "File sao lưu trên máy chủ";colName.FillWeight = 48F;colName.MinimumWidth = 300;
            colKind.Name = "colKind";colKind.HeaderText = "Loại bản sao lưu";colKind.FillWeight = 19F;colKind.MinimumWidth = 160;
            colState.Name = "colState";colState.HeaderText = "Tình trạng";colState.FillWeight = 12F;colState.MinimumWidth = 120;
            colName.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblStatus.AutoSize = true;lblStatus.Dock = DockStyle.Fill;lblStatus.MinimumSize = new Size(0,36);lblStatus.Margin = new Padding(0,14,0,10);lblStatus.Text = "Chưa kết nối.";lblStatus.Name = "lblStatus";
            chkBroken.AutoSize = true;chkBroken.Dock = DockStyle.Fill;chkBroken.Text = "Database đã hỏng: cho phép phục hồi nếu không đọc được dữ liệu để tạo bản dự phòng.";
            chkBroken.Name = "chkBroken";chkBroken.Margin = new Padding(0,0,0,12);
            footer.AutoSize = true;footer.Dock = DockStyle.Fill;footer.FlowDirection = FlowDirection.RightToLeft;footer.Margin = new Padding(0);footer.Name = "footer";
            footer.Controls.Add(btnClose);footer.Controls.Add(btnRestore);
            btnClose.AutoSize = true;btnClose.MinimumSize = new Size(120,46);btnClose.Text = "Đóng";btnClose.Name = "btnClose";
            btnRestore.AutoSize = true;btnRestore.MinimumSize = new Size(290,46);btnRestore.Text = "Khôi phục bản đã chọn";btnRestore.Name = "btnRestore";
            timerPoll.Interval = 2500;
            AutoScaleDimensions = new SizeF(96F,96F);AutoScaleMode = AutoScaleMode.Dpi;ClientSize = new Size(1400,820);
            MinimumSize = new Size(1050,700);Font = new Font("Segoe UI",13F);BackColor = Color.White;
            Controls.Add(layout);Name = "FrmNativeBak";Text = "Sao lưu và khôi phục BAK";StartPosition = FormStartPosition.CenterParent;
            layout.ResumeLayout(false);layout.PerformLayout();authRow.ResumeLayout(false);authRow.PerformLayout();actions.ResumeLayout(false);actions.PerformLayout();footer.ResumeLayout(false);footer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();ResumeLayout(false);
        }
        private TableLayoutPanel layout;
        private Label lblTitle,lblDescription,lblKey,lblStatus;
        private FlowLayoutPanel authRow,actions,footer;
        private TextBox txtKey;
        private Button btnConnect,btnSetupKey,btnSaveKey,btnRefresh,btnBackup,btnResume,btnAutomation,btnRestore,btnClose;
        private CheckBox chkBroken;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colCreated,colName,colKind,colState;
        private System.Windows.Forms.Timer timerPoll;
    }
}
