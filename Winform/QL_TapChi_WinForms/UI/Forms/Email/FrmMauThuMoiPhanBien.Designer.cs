#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmMauThuMoiPhanBien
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
        components = new System.ComponentModel.Container();
        root = new TableLayoutPanel();
        header = new TableLayoutPanel();
        lblTitle = new Label();
        typeBar = new FlowLayoutPanel();
        lblKind = new Label();
        cboKind = new ComboBox();
        btnDefault = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        historyBar = new FlowLayoutPanel();
        cboHistory = new ComboBox();
        btnRestore = new QL_TapChi_WinForms.UI.Components.ActionButton();
        contentHost = new Panel();
        layoutPanes = new TableLayoutPanel();
        editPanel = new Panel();
        editorTable = new TableLayoutPanel();
        lblSubject = new Label();
        subjectFrame = new Panel();
        txtSubject = new TextBox();
        lblSubjectError = new Label();
        bodyBar = new FlowLayoutPanel();
        lblBody = new Label();
        btnInsert = new QL_TapChi_WinForms.UI.Components.ActionButton();
        txtBody = new TextBox();
        lblBodyError = new Label();
        previewPanel = new Panel();
        txtPreview = new TextBox();
        lblPreview = new Label();
        tabs = new TabControl();
        pageEdit = new TabPage();
        pagePreview = new TabPage();
        testTable = new TableLayoutPanel();
        testBar = new FlowLayoutPanel();
        lblRecipient = new Label();
        recipientFrame = new Panel();
        txtRecipient = new TextBox();
        btnTest = new QL_TapChi_WinForms.UI.Components.ActionButton();
        lblRecipientError = new Label();
        footer = new TableLayoutPanel();
        lblStatus = new Label();
        actions = new FlowLayoutPanel();
        btnSave = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        insertMenu = new ContextMenuStrip(components);
        itemRecipient = new ToolStripMenuItem();
        itemArticle = new ToolStripMenuItem();
        itemCode = new ToolStripMenuItem();
        itemRound = new ToolStripMenuItem();
        itemDetails = new ToolStripMenuItem();
        root.SuspendLayout();
        header.SuspendLayout();
        typeBar.SuspendLayout();
        historyBar.SuspendLayout();
        contentHost.SuspendLayout();
        layoutPanes.SuspendLayout();
        editPanel.SuspendLayout();
        editorTable.SuspendLayout();
        subjectFrame.SuspendLayout();
        bodyBar.SuspendLayout();
        previewPanel.SuspendLayout();
        tabs.SuspendLayout();
        testTable.SuspendLayout();
        testBar.SuspendLayout();
        recipientFrame.SuspendLayout();
        footer.SuspendLayout();
        actions.SuspendLayout();
        insertMenu.SuspendLayout();
        SuspendLayout();
        // 
        // root
        // 
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(header, 0, 0);
        root.Controls.Add(historyBar, 0, 1);
        root.Controls.Add(contentHost, 0, 2);
        root.Controls.Add(testTable, 0, 3);
        root.Controls.Add(footer, 0, 4);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Name = "root";
        root.Padding = new Padding(20);
        root.RowCount = 5;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        root.RowStyles.Add(new RowStyle());
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle());
        root.RowStyles.Add(new RowStyle());
        root.Size = new Size(1240, 820);
        root.TabIndex = 1;
        // 
        // header
        // 
        header.ColumnCount = 1;
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.Controls.Add(lblTitle, 0, 0);
        header.Controls.Add(typeBar, 0, 1);
        header.Dock = DockStyle.Fill;
        header.Location = new Point(20, 20);
        header.Margin = new Padding(0);
        header.Name = "header";
        header.RowCount = 2;
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        header.Size = new Size(1200, 100);
        header.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Margin = new Padding(0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1200, 44);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Quản lý mẫu thư mời phản biện";
        // 
        // typeBar
        // 
        typeBar.Controls.Add(lblKind);
        typeBar.Controls.Add(cboKind);
        typeBar.Controls.Add(btnDefault);
        typeBar.Controls.Add(btnHistory);
        typeBar.Dock = DockStyle.Fill;
        typeBar.Location = new Point(0, 44);
        typeBar.Margin = new Padding(0);
        typeBar.Name = "typeBar";
        typeBar.Size = new Size(1200, 56);
        typeBar.TabIndex = 1;
        typeBar.WrapContents = false;
        // 
        // lblKind
        // 
        lblKind.AutoSize = true;
        lblKind.Location = new Point(0, 10);
        lblKind.Margin = new Padding(0, 10, 8, 0);
        lblKind.Name = "lblKind";
        lblKind.Size = new Size(80, 25);
        lblKind.TabIndex = 0;
        lblKind.Text = "Loại thư";
        // 
        // cboKind
        // 
        cboKind.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKind.Items.AddRange(new object[] { "Mời phản biện vòng đầu", "Mời phản biện bổ sung", "Mời đánh giá bản sửa" });
        cboKind.Location = new Point(88, 8);
        cboKind.Margin = new Padding(0, 8, 8, 0);
        cboKind.Name = "cboKind";
        cboKind.Size = new Size(280, 33);
        cboKind.TabIndex = 1;
        // 
        // btnDefault
        // 
        btnDefault.AutoSize = true;
        btnDefault.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDefault.BackColor = Color.White;
        btnDefault.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDefault.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnDefault.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnDefault.FlatStyle = FlatStyle.Flat;
        btnDefault.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDefault.ForeColor = Color.FromArgb(2, 132, 199);
        btnDefault.Location = new Point(376, 4);
        btnDefault.Margin = new Padding(0, 4, 8, 4);
        btnDefault.MinimumSize = new Size(88, 40);
        btnDefault.Name = "btnDefault";
        btnDefault.Padding = new Padding(12, 0, 12, 0);
        btnDefault.Size = new Size(166, 40);
        btnDefault.TabIndex = 2;
        btnDefault.Text = "Mẫu ban đầu";
        btnDefault.UseConfiguredColors = true;
        btnDefault.UseVisualStyleBackColor = false;
        // 
        // btnHistory
        // 
        btnHistory.AutoSize = true;
        btnHistory.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnHistory.BackColor = Color.White;
        btnHistory.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnHistory.ForeColor = Color.FromArgb(2, 132, 199);
        btnHistory.Location = new Point(550, 4);
        btnHistory.Margin = new Padding(0, 4, 8, 4);
        btnHistory.MinimumSize = new Size(88, 40);
        btnHistory.Name = "btnHistory";
        btnHistory.Padding = new Padding(12, 0, 12, 0);
        btnHistory.Size = new Size(109, 40);
        btnHistory.TabIndex = 3;
        btnHistory.Text = "Lịch sử";
        btnHistory.UseConfiguredColors = true;
        btnHistory.UseVisualStyleBackColor = false;
        // 
        // historyBar
        // 
        historyBar.AutoSize = true;
        historyBar.Controls.Add(cboHistory);
        historyBar.Controls.Add(btnRestore);
        historyBar.Dock = DockStyle.Top;
        historyBar.Location = new Point(20, 120);
        historyBar.Margin = new Padding(0);
        historyBar.Name = "historyBar";
        historyBar.Size = new Size(1200, 48);
        historyBar.TabIndex = 1;
        historyBar.Visible = false;
        historyBar.WrapContents = false;
        // 
        // cboHistory
        // 
        cboHistory.AccessibleName = "Lịch sử mẫu";
        cboHistory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHistory.Location = new Point(0, 8);
        cboHistory.Margin = new Padding(0, 8, 8, 8);
        cboHistory.Name = "cboHistory";
        cboHistory.Size = new Size(380, 33);
        cboHistory.TabIndex = 0;
        // 
        // btnRestore
        // 
        btnRestore.AutoSize = true;
        btnRestore.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRestore.BackColor = Color.White;
        btnRestore.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnRestore.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnRestore.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnRestore.FlatStyle = FlatStyle.Flat;
        btnRestore.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnRestore.ForeColor = Color.FromArgb(2, 132, 199);
        btnRestore.Location = new Point(388, 4);
        btnRestore.Margin = new Padding(0, 4, 8, 4);
        btnRestore.MinimumSize = new Size(88, 40);
        btnRestore.Name = "btnRestore";
        btnRestore.Padding = new Padding(12, 0, 12, 0);
        btnRestore.Size = new Size(179, 40);
        btnRestore.TabIndex = 1;
        btnRestore.Text = "Dùng mẫu này";
        btnRestore.UseConfiguredColors = true;
        btnRestore.UseVisualStyleBackColor = false;
        // 
        // contentHost
        // 
        contentHost.Controls.Add(layoutPanes);
        contentHost.Controls.Add(tabs);
        contentHost.Dock = DockStyle.Fill;
        contentHost.Location = new Point(20, 168);
        contentHost.Margin = new Padding(0, 0, 0, 8);
        contentHost.Name = "contentHost";
        contentHost.Size = new Size(1200, 456);
        contentHost.TabIndex = 2;
        // 
        // layoutPanes
        // 
        layoutPanes.ColumnCount = 2;
        layoutPanes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layoutPanes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layoutPanes.Controls.Add(editPanel, 0, 0);
        layoutPanes.Controls.Add(previewPanel, 1, 0);
        layoutPanes.Dock = DockStyle.Fill;
        layoutPanes.Location = new Point(0, 0);
        layoutPanes.Margin = new Padding(0);
        layoutPanes.Name = "layoutPanes";
        layoutPanes.RowCount = 1;
        layoutPanes.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanes.Size = new Size(1200, 456);
        layoutPanes.TabIndex = 0;
        // 
        // editPanel
        // 
        editPanel.Controls.Add(editorTable);
        editPanel.Dock = DockStyle.Fill;
        editPanel.Location = new Point(0, 0);
        editPanel.Margin = new Padding(0);
        editPanel.Name = "editPanel";
        editPanel.Padding = new Padding(0, 0, 12, 0);
        editPanel.Size = new Size(660, 456);
        editPanel.TabIndex = 0;
        // 
        // editorTable
        // 
        editorTable.ColumnCount = 1;
        editorTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        editorTable.Controls.Add(lblSubject, 0, 0);
        editorTable.Controls.Add(subjectFrame, 0, 1);
        editorTable.Controls.Add(lblSubjectError, 0, 2);
        editorTable.Controls.Add(bodyBar, 0, 3);
        editorTable.Controls.Add(txtBody, 0, 4);
        editorTable.Controls.Add(lblBodyError, 0, 5);
        editorTable.Dock = DockStyle.Fill;
        editorTable.Location = new Point(0, 0);
        editorTable.Margin = new Padding(0);
        editorTable.Name = "editorTable";
        editorTable.RowCount = 6;
        editorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        editorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        editorTable.RowStyles.Add(new RowStyle());
        editorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        editorTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        editorTable.RowStyles.Add(new RowStyle());
        editorTable.Size = new Size(648, 456);
        editorTable.TabIndex = 0;
        // 
        // lblSubject
        // 
        lblSubject.Dock = DockStyle.Fill;
        lblSubject.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSubject.Location = new Point(0, 0);
        lblSubject.Margin = new Padding(0);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(648, 28);
        lblSubject.TabIndex = 0;
        lblSubject.Text = "Tiêu đề thư";
        // 
        // subjectFrame
        // 
        subjectFrame.BackColor = Color.White;
        subjectFrame.BorderStyle = BorderStyle.FixedSingle;
        subjectFrame.Controls.Add(txtSubject);
        subjectFrame.Dock = DockStyle.Top;
        subjectFrame.Location = new Point(0, 28);
        subjectFrame.Margin = new Padding(0);
        subjectFrame.Name = "subjectFrame";
        subjectFrame.Size = new Size(648, 40);
        subjectFrame.TabIndex = 1;
        // 
        // txtSubject
        // 
        txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSubject.BorderStyle = BorderStyle.None;
        txtSubject.Font = new Font("Segoe UI", 11F);
        txtSubject.Location = new Point(12, 8);
        txtSubject.Margin = new Padding(0, 0, 0, 6);
        txtSubject.MaxLength = 220;
        txtSubject.Name = "txtSubject";
        txtSubject.Size = new Size(622, 25);
        txtSubject.TabIndex = 0;
        // 
        // lblSubjectError
        // 
        lblSubjectError.AutoSize = true;
        lblSubjectError.Dock = DockStyle.Top;
        lblSubjectError.ForeColor = Color.FromArgb(220, 38, 38);
        lblSubjectError.Location = new Point(0, 68);
        lblSubjectError.Margin = new Padding(0, 0, 0, 6);
        lblSubjectError.Name = "lblSubjectError";
        lblSubjectError.Size = new Size(648, 25);
        lblSubjectError.TabIndex = 2;
        lblSubjectError.Visible = false;
        // 
        // bodyBar
        // 
        bodyBar.Controls.Add(lblBody);
        bodyBar.Controls.Add(btnInsert);
        bodyBar.Dock = DockStyle.Fill;
        bodyBar.Location = new Point(0, 99);
        bodyBar.Margin = new Padding(0);
        bodyBar.Name = "bodyBar";
        bodyBar.Size = new Size(648, 48);
        bodyBar.TabIndex = 3;
        bodyBar.WrapContents = false;
        // 
        // lblBody
        // 
        lblBody.AutoSize = true;
        lblBody.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBody.Location = new Point(0, 12);
        lblBody.Margin = new Padding(0, 12, 12, 0);
        lblBody.Name = "lblBody";
        lblBody.Size = new Size(133, 25);
        lblBody.TabIndex = 0;
        lblBody.Text = "Nội dung thư";
        // 
        // btnInsert
        // 
        btnInsert.AutoSize = true;
        btnInsert.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnInsert.BackColor = Color.White;
        btnInsert.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnInsert.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnInsert.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnInsert.FlatStyle = FlatStyle.Flat;
        btnInsert.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnInsert.ForeColor = Color.FromArgb(2, 132, 199);
        btnInsert.Location = new Point(145, 4);
        btnInsert.Margin = new Padding(0, 4, 8, 4);
        btnInsert.MinimumSize = new Size(88, 40);
        btnInsert.Name = "btnInsert";
        btnInsert.Padding = new Padding(12, 0, 12, 0);
        btnInsert.Size = new Size(181, 40);
        btnInsert.TabIndex = 1;
        btnInsert.Text = "Chèn thông tin";
        btnInsert.UseConfiguredColors = true;
        btnInsert.UseVisualStyleBackColor = false;
        // 
        // txtBody
        // 
        txtBody.AcceptsReturn = true;
        txtBody.Dock = DockStyle.Fill;
        txtBody.Font = new Font("Segoe UI", 11F);
        txtBody.Location = new Point(0, 147);
        txtBody.Margin = new Padding(0);
        txtBody.MaxLength = 8000;
        txtBody.Multiline = true;
        txtBody.Name = "txtBody";
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Size = new Size(648, 278);
        txtBody.TabIndex = 4;
        // 
        // lblBodyError
        // 
        lblBodyError.AutoSize = true;
        lblBodyError.Dock = DockStyle.Top;
        lblBodyError.ForeColor = Color.FromArgb(220, 38, 38);
        lblBodyError.Location = new Point(0, 425);
        lblBodyError.Margin = new Padding(0, 0, 0, 6);
        lblBodyError.Name = "lblBodyError";
        lblBodyError.Size = new Size(648, 25);
        lblBodyError.TabIndex = 5;
        lblBodyError.Visible = false;
        // 
        // previewPanel
        // 
        previewPanel.BackColor = Color.White;
        previewPanel.BorderStyle = BorderStyle.FixedSingle;
        previewPanel.Controls.Add(txtPreview);
        previewPanel.Controls.Add(lblPreview);
        previewPanel.Dock = DockStyle.Fill;
        previewPanel.Location = new Point(660, 0);
        previewPanel.Margin = new Padding(0);
        previewPanel.Name = "previewPanel";
        previewPanel.Padding = new Padding(12);
        previewPanel.Size = new Size(540, 456);
        previewPanel.TabIndex = 1;
        // 
        // txtPreview
        // 
        txtPreview.BackColor = Color.White;
        txtPreview.BorderStyle = BorderStyle.None;
        txtPreview.Dock = DockStyle.Fill;
        txtPreview.Font = new Font("Segoe UI", 11F);
        txtPreview.Location = new Point(12, 46);
        txtPreview.Multiline = true;
        txtPreview.Name = "txtPreview";
        txtPreview.ReadOnly = true;
        txtPreview.ScrollBars = ScrollBars.Vertical;
        txtPreview.Size = new Size(514, 396);
        txtPreview.TabIndex = 0;
        // 
        // lblPreview
        // 
        lblPreview.Dock = DockStyle.Top;
        lblPreview.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPreview.Location = new Point(12, 12);
        lblPreview.Name = "lblPreview";
        lblPreview.Size = new Size(514, 34);
        lblPreview.TabIndex = 1;
        lblPreview.Text = "Xem trước";
        // 
        // tabs
        // 
        tabs.Controls.Add(pageEdit);
        tabs.Controls.Add(pagePreview);
        tabs.Dock = DockStyle.Fill;
        tabs.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        tabs.Location = new Point(0, 0);
        tabs.Name = "tabs";
        tabs.Padding = new Point(18, 8);
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(1200, 456);
        tabs.TabIndex = 1;
        tabs.Visible = false;
        // 
        // pageEdit
        // 
        pageEdit.Font = new Font("Segoe UI", 11F);
        pageEdit.Location = new Point(4, 44);
        pageEdit.Name = "pageEdit";
        pageEdit.Padding = new Padding(12);
        pageEdit.Size = new Size(1192, 408);
        pageEdit.TabIndex = 0;
        pageEdit.Text = "Soạn mẫu";
        // 
        // pagePreview
        // 
        pagePreview.Font = new Font("Segoe UI", 11F);
        pagePreview.Location = new Point(4, 44);
        pagePreview.Name = "pagePreview";
        pagePreview.Padding = new Padding(12);
        pagePreview.Size = new Size(152, 0);
        pagePreview.TabIndex = 1;
        pagePreview.Text = "Xem trước";
        // 
        // testTable
        // 
        testTable.AutoSize = true;
        testTable.ColumnCount = 1;
        testTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        testTable.Controls.Add(testBar, 0, 0);
        testTable.Controls.Add(lblRecipientError, 0, 1);
        testTable.Dock = DockStyle.Top;
        testTable.Location = new Point(20, 632);
        testTable.Margin = new Padding(0);
        testTable.Name = "testTable";
        testTable.RowCount = 2;
        testTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        testTable.RowStyles.Add(new RowStyle());
        testTable.Size = new Size(1200, 83);
        testTable.TabIndex = 3;
        // 
        // testBar
        // 
        testBar.Controls.Add(lblRecipient);
        testBar.Controls.Add(recipientFrame);
        testBar.Controls.Add(btnTest);
        testBar.Dock = DockStyle.Fill;
        testBar.Location = new Point(0, 0);
        testBar.Margin = new Padding(0);
        testBar.Name = "testBar";
        testBar.Size = new Size(1200, 52);
        testBar.TabIndex = 0;
        testBar.WrapContents = false;
        // 
        // lblRecipient
        // 
        lblRecipient.AutoSize = true;
        lblRecipient.Location = new Point(0, 12);
        lblRecipient.Margin = new Padding(0, 12, 8, 0);
        lblRecipient.Name = "lblRecipient";
        lblRecipient.Size = new Size(111, 25);
        lblRecipient.TabIndex = 0;
        lblRecipient.Text = "Gửi thử đến";
        // 
        // recipientFrame
        // 
        recipientFrame.BackColor = Color.White;
        recipientFrame.BorderStyle = BorderStyle.FixedSingle;
        recipientFrame.Controls.Add(txtRecipient);
        recipientFrame.Location = new Point(119, 4);
        recipientFrame.Margin = new Padding(0, 4, 8, 4);
        recipientFrame.Name = "recipientFrame";
        recipientFrame.Size = new Size(260, 40);
        recipientFrame.TabIndex = 1;
        // 
        // txtRecipient
        // 
        txtRecipient.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtRecipient.BorderStyle = BorderStyle.None;
        txtRecipient.Font = new Font("Segoe UI", 11F);
        txtRecipient.Location = new Point(12, 8);
        txtRecipient.Margin = new Padding(0, 8, 8, 0);
        txtRecipient.MaxLength = 150;
        txtRecipient.Name = "txtRecipient";
        txtRecipient.Size = new Size(234, 25);
        txtRecipient.TabIndex = 0;
        // 
        // btnTest
        // 
        btnTest.AutoSize = true;
        btnTest.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnTest.BackColor = Color.White;
        btnTest.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnTest.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnTest.FlatStyle = FlatStyle.Flat;
        btnTest.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnTest.ForeColor = Color.FromArgb(2, 132, 199);
        btnTest.Location = new Point(387, 4);
        btnTest.Margin = new Padding(0, 4, 8, 4);
        btnTest.MinimumSize = new Size(88, 40);
        btnTest.Name = "btnTest";
        btnTest.Padding = new Padding(12, 0, 12, 0);
        btnTest.Size = new Size(116, 40);
        btnTest.TabIndex = 2;
        btnTest.Text = "Gửi thử";
        btnTest.UseConfiguredColors = true;
        btnTest.UseVisualStyleBackColor = false;
        // 
        // lblRecipientError
        // 
        lblRecipientError.AutoSize = true;
        lblRecipientError.Dock = DockStyle.Top;
        lblRecipientError.ForeColor = Color.FromArgb(220, 38, 38);
        lblRecipientError.Location = new Point(0, 52);
        lblRecipientError.Margin = new Padding(0, 0, 0, 6);
        lblRecipientError.Name = "lblRecipientError";
        lblRecipientError.Size = new Size(1200, 25);
        lblRecipientError.TabIndex = 1;
        lblRecipientError.Visible = false;
        // 
        // footer
        // 
        footer.AutoSize = true;
        footer.ColumnCount = 1;
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.Controls.Add(lblStatus, 0, 0);
        footer.Controls.Add(actions, 0, 1);
        footer.Dock = DockStyle.Top;
        footer.Location = new Point(20, 715);
        footer.Margin = new Padding(0);
        footer.Name = "footer";
        footer.RowCount = 2;
        footer.RowStyles.Add(new RowStyle());
        footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        footer.Size = new Size(1200, 85);
        footer.TabIndex = 4;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Dock = DockStyle.Top;
        lblStatus.Location = new Point(0, 0);
        lblStatus.Margin = new Padding(0, 0, 0, 8);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1200, 25);
        lblStatus.TabIndex = 0;
        lblStatus.Visible = false;
        // 
        // actions
        // 
        actions.Controls.Add(btnSave);
        actions.Controls.Add(btnClose);
        actions.Dock = DockStyle.Fill;
        actions.FlowDirection = FlowDirection.RightToLeft;
        actions.Location = new Point(0, 33);
        actions.Margin = new Padding(0);
        actions.Name = "actions";
        actions.Size = new Size(1200, 52);
        actions.TabIndex = 1;
        actions.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.White;
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSave.ForeColor = Color.FromArgb(2, 132, 199);
        btnSave.Location = new Point(1029, 4);
        btnSave.Margin = new Padding(0, 4, 8, 4);
        btnSave.MinimumSize = new Size(88, 40);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(163, 40);
        btnSave.TabIndex = 0;
        btnSave.Text = "Lưu mẫu thư";
        btnSave.UseConfiguredColors = true;
        btnSave.UseVisualStyleBackColor = false;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.White;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnClose.ForeColor = Color.Black;
        btnClose.Location = new Point(923, 4);
        btnClose.Margin = new Padding(0, 4, 8, 4);
        btnClose.MinimumSize = new Size(88, 40);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(98, 40);
        btnClose.TabIndex = 1;
        btnClose.Text = "Đóng";
        btnClose.UseConfiguredColors = true;
        btnClose.UseVisualStyleBackColor = false;
        // 
        // insertMenu
        // 
        insertMenu.Font = new Font("Segoe UI", 11F);
        insertMenu.ImageScalingSize = new Size(20, 20);
        insertMenu.Items.AddRange(new ToolStripItem[] { itemRecipient, itemArticle, itemCode, itemRound, itemDetails });
        insertMenu.Name = "insertMenu";
        insertMenu.Size = new Size(296, 154);
        // 
        // itemRecipient
        // 
        itemRecipient.Name = "itemRecipient";
        itemRecipient.Size = new Size(295, 30);
        itemRecipient.Text = "Tên người nhận";
        // 
        // itemArticle
        // 
        itemArticle.Name = "itemArticle";
        itemArticle.Size = new Size(295, 30);
        itemArticle.Text = "Tên bài";
        // 
        // itemCode
        // 
        itemCode.Name = "itemCode";
        itemCode.Size = new Size(295, 30);
        itemCode.Text = "Mã bài";
        // 
        // itemRound
        // 
        itemRound.Name = "itemRound";
        itemRound.Size = new Size(295, 30);
        itemRound.Text = "Vòng phản biện";
        // 
        // itemDetails
        // 
        itemDetails.Name = "itemDetails";
        itemDetails.Size = new Size(295, 30);
        itemDetails.Text = "Thông tin bài và thời hạn";
        // 
        // FrmMauThuMoiPhanBien
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1240, 820);
        Controls.Add(root);
        Font = new Font("Segoe UI", 11F);
        ForeColor = Color.FromArgb(30, 41, 59);
        MinimumSize = new Size(760, 650);
        Name = "FrmMauThuMoiPhanBien";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý mẫu thư mời phản biện";
        root.ResumeLayout(false);
        root.PerformLayout();
        header.ResumeLayout(false);
        typeBar.ResumeLayout(false);
        typeBar.PerformLayout();
        historyBar.ResumeLayout(false);
        historyBar.PerformLayout();
        contentHost.ResumeLayout(false);
        layoutPanes.ResumeLayout(false);
        editPanel.ResumeLayout(false);
        editorTable.ResumeLayout(false);
        editorTable.PerformLayout();
        subjectFrame.ResumeLayout(false);
        subjectFrame.PerformLayout();
        bodyBar.ResumeLayout(false);
        bodyBar.PerformLayout();
        previewPanel.ResumeLayout(false);
        previewPanel.PerformLayout();
        tabs.ResumeLayout(false);
        testTable.ResumeLayout(false);
        testTable.PerformLayout();
        testBar.ResumeLayout(false);
        testBar.PerformLayout();
        recipientFrame.ResumeLayout(false);
        recipientFrame.PerformLayout();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        insertMenu.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel root;
    private TableLayoutPanel header;
    private TableLayoutPanel layoutPanes;
    private TableLayoutPanel editorTable;
    private TableLayoutPanel footer;
    private TableLayoutPanel testTable;
    private Panel contentHost;
    private Panel editPanel;
    private Panel previewPanel;
    private Panel subjectFrame;
    private Panel recipientFrame;
    private FlowLayoutPanel typeBar;
    private FlowLayoutPanel historyBar;
    private FlowLayoutPanel bodyBar;
    private FlowLayoutPanel testBar;
    private FlowLayoutPanel actions;
    private TabControl tabs;
    private TabPage pageEdit;
    private TabPage pagePreview;
    private Label lblTitle;
    private Label lblKind;
    private Label lblSubject;
    private Label lblBody;
    private Label lblPreview;
    private Label lblRecipient;
    private Label lblStatus;
    private Label lblSubjectError;
    private Label lblBodyError;
    private Label lblRecipientError;
    private ComboBox cboKind;
    private ComboBox cboHistory;
    private TextBox txtSubject;
    private TextBox txtBody;
    private TextBox txtPreview;
    private TextBox txtRecipient;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnDefault;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnHistory;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnRestore;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnInsert;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnTest;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnSave;
    private QL_TapChi_WinForms.UI.Components.ActionButton btnClose;
    private ContextMenuStrip insertMenu;
    private ToolStripMenuItem itemRecipient;
    private ToolStripMenuItem itemArticle;
    private ToolStripMenuItem itemCode;
    private ToolStripMenuItem itemRound;
    private ToolStripMenuItem itemDetails;
}
