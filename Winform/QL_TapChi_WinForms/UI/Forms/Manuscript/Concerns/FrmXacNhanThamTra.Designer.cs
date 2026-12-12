using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanThamTra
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

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        flpHeaderBadges = new FlowLayoutPanel();
        lblActionBadge = new Label();
        lblDialogTitle = new Label();

        pnlBody = new Panel();
        pnlScroll = new Panel();

        pnlArticleCard = new Panel();
        lblArticleCodeAndStatus = new Label();
        lblArticleTitle = new Label();

        pnlCaseCard = new Panel();
        lblCaseCardTitle = new Label();
        tblCaseMeta = new TableLayoutPanel();
        lblMetaTypeTitle = new Label();
        lblMetaTypeValue = new Label();
        lblMetaDecisionTitle = new Label();
        lblMetaDecisionValue = new Label();
        lblMetaReporterTitle = new Label();
        lblMetaReporterValue = new Label();
        lblMetaContactTitle = new Label();
        lblMetaContactValue = new Label();
        lblMetaAuthorityTitle = new Label();
        lblMetaAuthorityValue = new Label();
        lblMetaEvidenceFileTitle = new Label();
        lblMetaEvidenceFileValue = new Label();
        lblMetaReportTitle = new Label();
        txtReport = new TextBox();
        lblMetaVerificationNoteTitle = new Label();
        txtVerificationNote = new TextBox();

        pnlImplicatedCard = new Panel();
        lblImplicatedTitle = new Label();
        dgvImplicated = new DataGridView();
        dgvImplicated.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colImpName = new DataGridViewTextBoxColumn();
        colImpEmail = new DataGridViewTextBoxColumn();

        pnlActionNotesCard = new Panel();
        lblActionNotesTitle = new Label();
        lblAssessmentTitle = new Label();
        lblAssessmentValue = new Label();
        lblNoteTitle = new Label();
        txtNote = new TextBox();

        pnlConsequenceCard = new Panel();
        lblConsequenceTitle = new Label();
        lblConsequenceText = new Label();

        pnlNoticeCard = new Panel();
        lblNotice = new Label();

        pnlFooter = new Panel();
        flpButtons = new FlowLayoutPanel();
        btnConfirm = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCancelAction = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        flpHeaderBadges.SuspendLayout();
        pnlBody.SuspendLayout();
        pnlScroll.SuspendLayout();
        pnlArticleCard.SuspendLayout();
        pnlCaseCard.SuspendLayout();
        tblCaseMeta.SuspendLayout();
        pnlImplicatedCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvImplicated).BeginInit();
        pnlActionNotesCard.SuspendLayout();
        pnlConsequenceCard.SuspendLayout();
        pnlNoticeCard.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpButtons.SuspendLayout();
        SuspendLayout();

        // Header
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(24, 16, 24, 14);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Controls.Add(lblDialogTitle);

        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Padding = new Padding(0, 0, 0, 6);
        lblDialogTitle.Text = "Xác nhận xử lý phản ánh";
        lblDialogTitle.UseMnemonic = false;

        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.FlowDirection = FlowDirection.LeftToRight;
        flpHeaderBadges.Controls.Add(lblActionBadge);

        lblActionBadge.AutoSize = true;
        lblActionBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblActionBadge.Padding = new Padding(8, 4, 8, 4);
        lblActionBadge.Text = "ACTION";
        lblActionBadge.UseMnemonic = false;

        // Body & Scroll
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(pnlScroll);

        pnlScroll.Dock = DockStyle.Fill;
        pnlScroll.AutoScroll = true;
        pnlScroll.Padding = new Padding(24, 14, 24, 14);
        pnlScroll.Controls.Add(pnlNoticeCard);
        pnlScroll.Controls.Add(pnlConsequenceCard);
        pnlScroll.Controls.Add(pnlActionNotesCard);
        pnlScroll.Controls.Add(pnlImplicatedCard);
        pnlScroll.Controls.Add(pnlCaseCard);
        pnlScroll.Controls.Add(pnlArticleCard);

        // Card 1: Article Info
        pnlArticleCard.Dock = DockStyle.Top;
        pnlArticleCard.AutoSize = true;
        pnlArticleCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlArticleCard.BackColor = Color.White;
        pnlArticleCard.Padding = new Padding(16, 12, 16, 12);
        pnlArticleCard.Margin = new Padding(0, 0, 0, 12);
        pnlArticleCard.Controls.Add(lblArticleTitle);
        pnlArticleCard.Controls.Add(lblArticleCodeAndStatus);

        lblArticleCodeAndStatus.Dock = DockStyle.Top;
        lblArticleCodeAndStatus.AutoSize = true;
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblArticleCodeAndStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblArticleCodeAndStatus.Text = "JST-0000 · Trạng thái bài: —";
        lblArticleCodeAndStatus.UseMnemonic = false;

        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 4, 0, 0);
        lblArticleTitle.Text = "Tiêu đề bài báo";
        lblArticleTitle.UseMnemonic = false;

        // Card 2: Case Details
        pnlCaseCard.Dock = DockStyle.Top;
        pnlCaseCard.AutoSize = true;
        pnlCaseCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCaseCard.BackColor = Color.White;
        pnlCaseCard.Padding = new Padding(16, 12, 16, 12);
        pnlCaseCard.Margin = new Padding(0, 0, 0, 12);
        pnlCaseCard.Controls.Add(tblCaseMeta);
        pnlCaseCard.Controls.Add(lblCaseCardTitle);

        lblCaseCardTitle.Dock = DockStyle.Top;
        lblCaseCardTitle.AutoSize = true;
        lblCaseCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCaseCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblCaseCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblCaseCardTitle.Text = "Hồ sơ tiếp nhận phản ánh:";
        lblCaseCardTitle.UseMnemonic = false;

        tblCaseMeta.Dock = DockStyle.Top;
        tblCaseMeta.AutoSize = true;
        tblCaseMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblCaseMeta.ColumnCount = 2;
        tblCaseMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblCaseMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblCaseMeta.Controls.Add(lblMetaTypeTitle, 0, 0);
        tblCaseMeta.Controls.Add(lblMetaTypeValue, 1, 0);
        tblCaseMeta.Controls.Add(lblMetaDecisionTitle, 0, 1);
        tblCaseMeta.Controls.Add(lblMetaDecisionValue, 1, 1);
        tblCaseMeta.Controls.Add(lblMetaReporterTitle, 0, 2);
        tblCaseMeta.Controls.Add(lblMetaReporterValue, 1, 2);
        tblCaseMeta.Controls.Add(lblMetaContactTitle, 0, 3);
        tblCaseMeta.Controls.Add(lblMetaContactValue, 1, 3);
        tblCaseMeta.Controls.Add(lblMetaAuthorityTitle, 0, 4);
        tblCaseMeta.Controls.Add(lblMetaAuthorityValue, 1, 4);
        tblCaseMeta.Controls.Add(lblMetaEvidenceFileTitle, 0, 5);
        tblCaseMeta.Controls.Add(lblMetaEvidenceFileValue, 1, 5);
        tblCaseMeta.Controls.Add(lblMetaReportTitle, 0, 6);
        tblCaseMeta.Controls.Add(txtReport, 1, 6);
        tblCaseMeta.Controls.Add(lblMetaVerificationNoteTitle, 0, 7);
        tblCaseMeta.Controls.Add(txtVerificationNote, 1, 7);

        lblMetaTypeTitle.Dock = DockStyle.Top;
        lblMetaTypeTitle.AutoSize = true;
        lblMetaTypeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaTypeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaTypeTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaTypeTitle.Text = "Loại phản ánh:";
        lblMetaTypeTitle.UseMnemonic = false;

        lblMetaTypeValue.Dock = DockStyle.Top;
        lblMetaTypeValue.AutoSize = true;
        lblMetaTypeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaTypeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaTypeValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaTypeValue.Text = "—";
        lblMetaTypeValue.UseMnemonic = false;

        lblMetaDecisionTitle.Dock = DockStyle.Top;
        lblMetaDecisionTitle.AutoSize = true;
        lblMetaDecisionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaDecisionTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaDecisionTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaDecisionTitle.Text = "Quyết định bị khiếu nại:";
        lblMetaDecisionTitle.UseMnemonic = false;

        lblMetaDecisionValue.Dock = DockStyle.Top;
        lblMetaDecisionValue.AutoSize = true;
        lblMetaDecisionValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaDecisionValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaDecisionValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaDecisionValue.Text = "Không áp dụng";
        lblMetaDecisionValue.UseMnemonic = false;

        lblMetaReporterTitle.Dock = DockStyle.Top;
        lblMetaReporterTitle.AutoSize = true;
        lblMetaReporterTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaReporterTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaReporterTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaReporterTitle.Text = "Nguồn / Người báo:";
        lblMetaReporterTitle.UseMnemonic = false;

        lblMetaReporterValue.Dock = DockStyle.Top;
        lblMetaReporterValue.AutoSize = true;
        lblMetaReporterValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaReporterValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaReporterValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaReporterValue.Text = "—";
        lblMetaReporterValue.UseMnemonic = false;

        lblMetaContactTitle.Dock = DockStyle.Top;
        lblMetaContactTitle.AutoSize = true;
        lblMetaContactTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaContactTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaContactTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaContactTitle.Text = "Thông tin liên hệ:";
        lblMetaContactTitle.UseMnemonic = false;

        lblMetaContactValue.Dock = DockStyle.Top;
        lblMetaContactValue.AutoSize = true;
        lblMetaContactValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaContactValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaContactValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaContactValue.Text = "—";
        lblMetaContactValue.UseMnemonic = false;

        lblMetaAuthorityTitle.Dock = DockStyle.Top;
        lblMetaAuthorityTitle.AutoSize = true;
        lblMetaAuthorityTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaAuthorityTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaAuthorityTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaAuthorityTitle.Text = "Tổng biên tập độc lập thẩm định:";
        lblMetaAuthorityTitle.UseMnemonic = false;

        lblMetaAuthorityValue.Dock = DockStyle.Top;
        lblMetaAuthorityValue.AutoSize = true;
        lblMetaAuthorityValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaAuthorityValue.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblMetaAuthorityValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaAuthorityValue.Text = "—";
        lblMetaAuthorityValue.UseMnemonic = false;

        lblMetaEvidenceFileTitle.Dock = DockStyle.Top;
        lblMetaEvidenceFileTitle.AutoSize = true;
        lblMetaEvidenceFileTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaEvidenceFileTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaEvidenceFileTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaEvidenceFileTitle.Text = "File bằng chứng (PDF):";
        lblMetaEvidenceFileTitle.UseMnemonic = false;

        lblMetaEvidenceFileValue.Dock = DockStyle.Top;
        lblMetaEvidenceFileValue.AutoSize = true;
        lblMetaEvidenceFileValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaEvidenceFileValue.ForeColor = Color.FromArgb(3, 105, 161);
        lblMetaEvidenceFileValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaEvidenceFileValue.Text = "—";
        lblMetaEvidenceFileValue.UseMnemonic = false;

        lblMetaReportTitle.Dock = DockStyle.Top;
        lblMetaReportTitle.AutoSize = true;
        lblMetaReportTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaReportTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaReportTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaReportTitle.Text = "Nội dung phản ánh:";
        lblMetaReportTitle.UseMnemonic = false;

        txtReport.Dock = DockStyle.Top;
        txtReport.Multiline = true;
        txtReport.ReadOnly = true;
        txtReport.BackColor = Color.FromArgb(248, 250, 252);
        txtReport.ForeColor = Color.FromArgb(30, 41, 59);
        txtReport.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReport.Height = 56;
        txtReport.ScrollBars = ScrollBars.Vertical;

        lblMetaVerificationNoteTitle.Dock = DockStyle.Top;
        lblMetaVerificationNoteTitle.AutoSize = true;
        lblMetaVerificationNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaVerificationNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaVerificationNoteTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaVerificationNoteTitle.Text = "Ghi nhận thẩm tra Biên tập viên:";
        lblMetaVerificationNoteTitle.UseMnemonic = false;

        txtVerificationNote.Dock = DockStyle.Top;
        txtVerificationNote.Multiline = true;
        txtVerificationNote.ReadOnly = true;
        txtVerificationNote.BackColor = Color.FromArgb(248, 250, 252);
        txtVerificationNote.ForeColor = Color.FromArgb(30, 41, 59);
        txtVerificationNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtVerificationNote.Height = 56;
        txtVerificationNote.ScrollBars = ScrollBars.Vertical;

        // Card 3: Implicated People
        pnlImplicatedCard.Dock = DockStyle.Top;
        pnlImplicatedCard.AutoSize = true;
        pnlImplicatedCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlImplicatedCard.BackColor = Color.White;
        pnlImplicatedCard.Padding = new Padding(16, 12, 16, 12);
        pnlImplicatedCard.Margin = new Padding(0, 0, 0, 12);
        pnlImplicatedCard.Controls.Add(dgvImplicated);
        pnlImplicatedCard.Controls.Add(lblImplicatedTitle);

        lblImplicatedTitle.Dock = DockStyle.Top;
        lblImplicatedTitle.AutoSize = true;
        lblImplicatedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblImplicatedTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblImplicatedTitle.Padding = new Padding(0, 0, 0, 8);
        lblImplicatedTitle.Text = "Người có liên quan đến phản ánh:";
        lblImplicatedTitle.UseMnemonic = false;

        dgvImplicated.Dock = DockStyle.Top;
        dgvImplicated.Height = 100;
        dgvImplicated.BackgroundColor = Color.White;
        dgvImplicated.BorderStyle = BorderStyle.FixedSingle;
        dgvImplicated.AllowUserToAddRows = false;
        dgvImplicated.AllowUserToDeleteRows = false;
        dgvImplicated.ReadOnly = true;
        dgvImplicated.RowHeadersVisible = false;
        dgvImplicated.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvImplicated.Columns.AddRange(colImpName, colImpEmail);

        colImpName.HeaderText = "Họ và tên";
        colImpName.Name = "colImpName";
        colImpName.FillWeight = 50F;
        colImpName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colImpEmail.HeaderText = "Email";
        colImpEmail.Name = "colImpEmail";
        colImpEmail.FillWeight = 50F;
        colImpEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // Card 4: Action Notes
        pnlActionNotesCard.Dock = DockStyle.Top;
        pnlActionNotesCard.AutoSize = true;
        pnlActionNotesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionNotesCard.BackColor = Color.White;
        pnlActionNotesCard.Padding = new Padding(16, 12, 16, 12);
        pnlActionNotesCard.Margin = new Padding(0, 0, 0, 12);
        pnlActionNotesCard.Controls.Add(txtNote);
        pnlActionNotesCard.Controls.Add(lblNoteTitle);
        pnlActionNotesCard.Controls.Add(lblAssessmentValue);
        pnlActionNotesCard.Controls.Add(lblAssessmentTitle);
        pnlActionNotesCard.Controls.Add(lblActionNotesTitle);

        lblActionNotesTitle.Dock = DockStyle.Top;
        lblActionNotesTitle.AutoSize = true;
        lblActionNotesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblActionNotesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblActionNotesTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionNotesTitle.Text = "Căn cứ & Ghi chú của thao tác thực hiện:";
        lblActionNotesTitle.UseMnemonic = false;

        lblAssessmentTitle.Dock = DockStyle.Top;
        lblAssessmentTitle.AutoSize = true;
        lblAssessmentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAssessmentTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAssessmentTitle.Padding = new Padding(0, 4, 0, 2);
        lblAssessmentTitle.Text = "Hướng thẩm tra của Tổng biên tập độc lập:";
        lblAssessmentTitle.UseMnemonic = false;

        lblAssessmentValue.Dock = DockStyle.Top;
        lblAssessmentValue.AutoSize = true;
        lblAssessmentValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblAssessmentValue.ForeColor = Color.FromArgb(3, 105, 161);
        lblAssessmentValue.Padding = new Padding(0, 2, 0, 6);
        lblAssessmentValue.Text = "—";
        lblAssessmentValue.UseMnemonic = false;

        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblNoteTitle.Padding = new Padding(0, 4, 0, 4);
        lblNoteTitle.Text = "Ghi chú thực hiện:";
        lblNoteTitle.UseMnemonic = false;

        txtNote.Dock = DockStyle.Top;
        txtNote.Multiline = true;
        txtNote.ReadOnly = true;
        txtNote.BackColor = Color.FromArgb(248, 250, 252);
        txtNote.ForeColor = Color.FromArgb(30, 41, 59);
        txtNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtNote.Height = 56;
        txtNote.ScrollBars = ScrollBars.Vertical;

        // Card 5: Consequences
        pnlConsequenceCard.Dock = DockStyle.Top;
        pnlConsequenceCard.AutoSize = true;
        pnlConsequenceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlConsequenceCard.BackColor = Color.FromArgb(240, 249, 255);
        pnlConsequenceCard.Padding = new Padding(16, 12, 16, 12);
        pnlConsequenceCard.Margin = new Padding(0, 0, 0, 12);
        pnlConsequenceCard.Controls.Add(lblConsequenceText);
        pnlConsequenceCard.Controls.Add(lblConsequenceTitle);

        lblConsequenceTitle.Dock = DockStyle.Top;
        lblConsequenceTitle.AutoSize = true;
        lblConsequenceTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblConsequenceTitle.ForeColor = Color.FromArgb(3, 105, 161);
        lblConsequenceTitle.Padding = new Padding(0, 0, 0, 4);
        lblConsequenceTitle.Text = "Kết quả xử lý và trạng thái bài:";
        lblConsequenceTitle.UseMnemonic = false;

        lblConsequenceText.Dock = DockStyle.Top;
        lblConsequenceText.AutoSize = true;
        lblConsequenceText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblConsequenceText.ForeColor = Color.FromArgb(12, 74, 110);
        lblConsequenceText.Text = "—";
        lblConsequenceText.UseMnemonic = false;

        // Card 6: Notice
        pnlNoticeCard.Dock = DockStyle.Top;
        pnlNoticeCard.AutoSize = true;
        pnlNoticeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeCard.BackColor = System.Drawing.Color.White;
        pnlNoticeCard.Padding = new Padding(16, 10, 16, 10);
        pnlNoticeCard.Margin = new Padding(0, 0, 0, 12);
        pnlNoticeCard.Controls.Add(lblNotice);

        lblNotice.Dock = DockStyle.Top;
        lblNotice.AutoSize = true;
        lblNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblNotice.Text = "Lưu ý quy trình...";
        lblNotice.UseMnemonic = false;

        // Footer
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(24, 12, 24, 14);
        pnlFooter.Controls.Add(flpButtons);

        flpButtons.Dock = DockStyle.Top;
        flpButtons.AutoSize = true;
        flpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpButtons.FlowDirection = FlowDirection.LeftToRight;
        flpButtons.Controls.Add(btnCancelAction);
        flpButtons.Controls.Add(btnConfirm);

        btnCancelAction.AutoSize = true;
        btnCancelAction.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCancelAction.BackColor = Color.FromArgb(241, 245, 249);
        btnCancelAction.ForeColor = Color.FromArgb(71, 85, 105);
        btnCancelAction.FlatStyle = FlatStyle.Flat;
        btnCancelAction.FlatAppearance.BorderSize = 0;
        btnCancelAction.Padding = new Padding(16, 6, 16, 6);
        btnCancelAction.Margin = new Padding(0, 0, 8, 0);
        btnCancelAction.Text = "Hủy bỏ";
        btnCancelAction.DialogResult = DialogResult.Cancel;
        btnCancelAction.UseMnemonic = false;

        btnConfirm.AutoSize = true;
        btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnConfirm.BackColor = Color.FromArgb(29, 161, 242);
        btnConfirm.ForeColor = Color.White;
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.Padding = new Padding(20, 6, 20, 6);
        btnConfirm.Margin = new Padding(0);
        btnConfirm.Text = "Xác nhận";
        btnConfirm.DialogResult = DialogResult.OK;
        btnConfirm.UseMnemonic = false;

        // Form setup
        AcceptButton = btnConfirm;
        CancelButton = btnCancelAction;
        ClientSize = new Size(820, 680);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 23, 42);
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận xử lý phản ánh";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        pnlArticleCard.ResumeLayout(false);
        pnlArticleCard.PerformLayout();
        pnlCaseCard.ResumeLayout(false);
        pnlCaseCard.PerformLayout();
        tblCaseMeta.ResumeLayout(false);
        tblCaseMeta.PerformLayout();
        pnlImplicatedCard.ResumeLayout(false);
        pnlImplicatedCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvImplicated).EndInit();
        pnlActionNotesCard.ResumeLayout(false);
        pnlActionNotesCard.PerformLayout();
        pnlConsequenceCard.ResumeLayout(false);
        pnlConsequenceCard.PerformLayout();
        pnlNoticeCard.ResumeLayout(false);
        pnlNoticeCard.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpButtons.ResumeLayout(false);
        flpButtons.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblActionBadge;
    private Label lblDialogTitle;

    private Panel pnlBody;
    private Panel pnlScroll;

    private Panel pnlArticleCard;
    private Label lblArticleCodeAndStatus;
    private Label lblArticleTitle;

    private Panel pnlCaseCard;
    private Label lblCaseCardTitle;
    private TableLayoutPanel tblCaseMeta;
    private Label lblMetaTypeTitle;
    private Label lblMetaTypeValue;
    private Label lblMetaDecisionTitle;
    private Label lblMetaDecisionValue;
    private Label lblMetaReporterTitle;
    private Label lblMetaReporterValue;
    private Label lblMetaContactTitle;
    private Label lblMetaContactValue;
    private Label lblMetaAuthorityTitle;
    private Label lblMetaAuthorityValue;
    private Label lblMetaEvidenceFileTitle;
    private Label lblMetaEvidenceFileValue;
    private Label lblMetaReportTitle;
    private TextBox txtReport;
    private Label lblMetaVerificationNoteTitle;
    private TextBox txtVerificationNote;

    private Panel pnlImplicatedCard;
    private Label lblImplicatedTitle;
    private DataGridView dgvImplicated;
    private DataGridViewTextBoxColumn colImpName;
    private DataGridViewTextBoxColumn colImpEmail;

    private Panel pnlActionNotesCard;
    private Label lblActionNotesTitle;
    private Label lblAssessmentTitle;
    private Label lblAssessmentValue;
    private Label lblNoteTitle;
    private TextBox txtNote;

    private Panel pnlConsequenceCard;
    private Label lblConsequenceTitle;
    private Label lblConsequenceText;

    private Panel pnlNoticeCard;
    private Label lblNotice;

    private Panel pnlFooter;
    private FlowLayoutPanel flpButtons;
    private Button btnConfirm;
    private Button btnCancelAction;
}
