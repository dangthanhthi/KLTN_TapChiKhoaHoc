namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChiDinhTrucTiepDialog
{
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel _root = null!, _header = null!, _fields = null!;
    private Panel _body = null!;
    private FlowLayoutPanel _footer = null!;
    private Label _heading = null!, _notice = null!, _reasonLabel = null!, _completionLabel = null!, _error = null!;
    private CheckedListBox _choices = null!;
    private TextBox _reason = null!;
    private DateTimePicker _completion = null!;
    private Button _save = null!, _close = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        Font = new Font("Segoe UI", 11F);
        AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font;
        components = new System.ComponentModel.Container();
        _root = new TableLayoutPanel(); _header = new TableLayoutPanel(); _fields = new TableLayoutPanel();
        _body = new Panel(); _footer = new FlowLayoutPanel();
        _heading = new Label(); _notice = new Label(); _reasonLabel = new Label();
        _completionLabel = new Label(); _error = new Label();
        _choices = new CheckedListBox(); _reason = new TextBox(); _completion = new DateTimePicker();
        _save = new QL_TapChi_WinForms.UI.Components.ActionButton();
        _close = new QL_TapChi_WinForms.UI.Components.ActionButton();
        SuspendLayout(); _root.SuspendLayout(); _header.SuspendLayout(); _fields.SuspendLayout();
        _root.Dock = DockStyle.Fill; _root.ColumnCount = 1; _root.RowCount = 3;
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); _root.Margin = Padding.Empty;
        _header.Dock = DockStyle.Fill; _header.AutoSize = true; _header.ColumnCount = 1; _header.RowCount = 2;
        _header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _header.RowStyles.Add(new RowStyle(SizeType.AutoSize)); _header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _header.Padding = new Padding(20, 14, 20, 12); _header.Margin = Padding.Empty;
        _heading.Name = "lblAssignmentHeading"; _heading.Text = "Chỉ định bổ sung phản biện";
        _heading.AutoSize = true; _heading.Dock = DockStyle.Fill; _heading.Margin = new Padding(0, 0, 0, 8);
        _heading.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        _notice.Name = "lblAssignmentNotice"; _notice.AutoSize = true; _notice.Dock = DockStyle.Fill;
        _notice.Margin = Padding.Empty; _notice.UseMnemonic = false;
        _header.Controls.Add(_heading, 0, 0); _header.Controls.Add(_notice, 0, 1);
        _body.Dock = DockStyle.Fill; _body.AutoScroll = true; _body.Padding = new Padding(20, 0, 20, 12); _body.Margin = Padding.Empty;
        _fields.Dock = DockStyle.Top; _fields.AutoSize = true; _fields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _fields.ColumnCount = 1; _fields.RowCount = 6; _fields.Margin = Padding.Empty;
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize)); _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize)); _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize)); _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _choices.Name = "clbReserveReviewers"; _choices.CheckOnClick = true; _choices.HorizontalScrollbar = true;
        _choices.IntegralHeight = false; _choices.Dock = DockStyle.Top; _choices.Height = 160;
        _choices.Margin = new Padding(0, 0, 0, 14); _choices.TabIndex = 0;
        _reasonLabel.AutoSize = true; _reasonLabel.Dock = DockStyle.Fill;
        _reasonLabel.Text = "Lý do chỉ định (10–2000 ký tự)"; _reasonLabel.Margin = new Padding(0, 0, 0, 6);
        _reason.Name = "txtReserveReason"; _reason.Multiline = true; _reason.MaxLength = 2000;
        _reason.Dock = DockStyle.Top; _reason.Height = 100; _reason.ScrollBars = ScrollBars.Vertical;
        _reason.Margin = new Padding(0, 0, 0, 14); _reason.TabIndex = 1;
        _completionLabel.AutoSize = true; _completionLabel.Dock = DockStyle.Fill;
        _completionLabel.Text = "Hạn nộp phiếu đánh giá"; _completionLabel.Margin = new Padding(0, 0, 0, 6);
        _completion.Name = "dtpAssignmentCompletion"; _completion.Format = DateTimePickerFormat.Custom;
        _completion.CustomFormat = "dd/MM/yyyy"; _completion.Dock = DockStyle.Top;
        _completion.Margin = new Padding(0, 0, 0, 10); _completion.TabIndex = 2;
        _error.Name = "lblAssignmentError"; _error.AutoSize = true; _error.Dock = DockStyle.Fill;
        _error.ForeColor = Color.FromArgb(185, 28, 28); _error.UseMnemonic = false; _error.Margin = new Padding(0, 2, 0, 8);
        _fields.Controls.Add(_choices, 0, 0); _fields.Controls.Add(_reasonLabel, 0, 1);
        _fields.Controls.Add(_reason, 0, 2); _fields.Controls.Add(_completionLabel, 0, 3);
        _fields.Controls.Add(_completion, 0, 4); _fields.Controls.Add(_error, 0, 5); _body.Controls.Add(_fields);
        _footer.Dock = DockStyle.Fill; _footer.AutoSize = true; _footer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _footer.FlowDirection = FlowDirection.RightToLeft; _footer.WrapContents = true;
        _footer.Padding = new Padding(20, 10, 20, 10); _footer.Margin = Padding.Empty;
        _save.Name = "btnSaveReserves"; _save.Text = "Lưu chỉ định"; _save.Size = new Size(180, 44);
        _save.Margin = new Padding(8, 0, 0, 0); _save.TabIndex = 3;
        _close.Name = "btnCloseReserves"; _close.Text = "Đóng"; _close.Size = new Size(100, 44);
        _close.Margin = Padding.Empty; _close.TabIndex = 4;
        _footer.Controls.Add(_save); _footer.Controls.Add(_close);
        _root.Controls.Add(_header, 0, 0); _root.Controls.Add(_body, 0, 1); _root.Controls.Add(_footer, 0, 2);
        BackColor = Color.White; ForeColor = Color.FromArgb(30, 41, 59);
        ClientSize = new Size(760, 540); MinimumSize = new Size(620, 500); StartPosition = FormStartPosition.CenterParent;
        KeyPreview = true; Name = "FrmChiDinhTrucTiepDialog"; Text = "Chỉ định bổ sung phản biện"; Controls.Add(_root);
        _fields.ResumeLayout(false); _fields.PerformLayout(); _header.ResumeLayout(false); _header.PerformLayout();
        _root.ResumeLayout(false); _root.PerformLayout(); ResumeLayout(false);
    }
}
