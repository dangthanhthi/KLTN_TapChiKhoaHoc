using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanRutBai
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

        pnlRequestCard = new Panel();
        lblRequestCardTitle = new Label();
        tblRequestMeta = new TableLayoutPanel();
        lblMetaRequestedByTitle = new Label();
        lblMetaRequestedByValue = new Label();
        lblMetaRequestedTimeTitle = new Label();
        lblMetaRequestedTimeValue = new Label();
        lblMetaReasonTitle = new Label();
        txtRequestReason = new TextBox();
        lblAuthorsTitle = new Label();
        dgvAuthors = new DataGridView();
        dgvAuthors.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        colAuthorName = new DataGridViewTextBoxColumn();
        colAuthorEmail = new DataGridViewTextBoxColumn();
        colAuthorRole = new DataGridViewTextBoxColumn();

        pnlEvaluationCard = new Panel();
        lblEvaluationCardTitle = new Label();
        tblEvaluationMeta = new TableLayoutPanel();
        lblMetaConsentStatusTitle = new Label();
        lblMetaConsentStatusValue = new Label();
        lblMetaRecommendationTitle = new Label();
        lblMetaRecommendationValue = new Label();
        lblMetaEvidenceFileTitle = new Label();
        lblMetaEvidenceFileValue = new Label();
        lblMetaConsentNoteTitle = new Label();
        txtConsentNote = new TextBox();

        pnlActionNotesCard = new Panel();
        lblActionNotesTitle = new Label();
        lblNoteTitle = new Label();
        txtNote = new TextBox();
        lblAuthorMessageTitle = new Label();
        txtAuthorMessage = new TextBox();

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
        pnlRequestCard.SuspendLayout();
        tblRequestMeta.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
        pnlEvaluationCard.SuspendLayout();
        tblEvaluationMeta.SuspendLayout();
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
        lblDialogTitle.Text = "Xác nhận xử lý yêu cầu rút bài";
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
        pnlScroll.Controls.Add(pnlEvaluationCard);
        pnlScroll.Controls.Add(pnlRequestCard);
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
        lblArticleCodeAndStatus.Text = "JST-0000 · Trạng thái: —";
        lblArticleCodeAndStatus.UseMnemonic = false;

        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblArticleTitle.Padding = new Padding(0, 4, 0, 0);
        lblArticleTitle.Text = "Tiêu đề bài báo";
        lblArticleTitle.UseMnemonic = false;

        // Card 2: Author Request Info
        pnlRequestCard.Dock = DockStyle.Top;
        pnlRequestCard.AutoSize = true;
        pnlRequestCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRequestCard.BackColor = Color.White;
        pnlRequestCard.Padding = new Padding(16, 12, 16, 12);
        pnlRequestCard.Margin = new Padding(0, 0, 0, 12);
        pnlRequestCard.Controls.Add(dgvAuthors);
        pnlRequestCard.Controls.Add(lblAuthorsTitle);
        pnlRequestCard.Controls.Add(tblRequestMeta);
        pnlRequestCard.Controls.Add(lblRequestCardTitle);

        lblRequestCardTitle.Dock = DockStyle.Top;
        lblRequestCardTitle.AutoSize = true;
        lblRequestCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRequestCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblRequestCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblRequestCardTitle.Text = "Yêu cầu rút bài từ tác giả:";
        lblRequestCardTitle.UseMnemonic = false;

        tblRequestMeta.Dock = DockStyle.Top;
        tblRequestMeta.AutoSize = true;
        tblRequestMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblRequestMeta.ColumnCount = 2;
        tblRequestMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        tblRequestMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblRequestMeta.Controls.Add(lblMetaRequestedByTitle, 0, 0);
        tblRequestMeta.Controls.Add(lblMetaRequestedByValue, 1, 0);
        tblRequestMeta.Controls.Add(lblMetaRequestedTimeTitle, 0, 1);
        tblRequestMeta.Controls.Add(lblMetaRequestedTimeValue, 1, 1);
        tblRequestMeta.Controls.Add(lblMetaReasonTitle, 0, 2);
        tblRequestMeta.Controls.Add(txtRequestReason, 1, 2);

        lblMetaRequestedByTitle.Dock = DockStyle.Top;
        lblMetaRequestedByTitle.AutoSize = true;
        lblMetaRequestedByTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaRequestedByTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaRequestedByTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedByTitle.Text = "Người yêu cầu:";
        lblMetaRequestedByTitle.UseMnemonic = false;

        lblMetaRequestedByValue.Dock = DockStyle.Top;
        lblMetaRequestedByValue.AutoSize = true;
        lblMetaRequestedByValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaRequestedByValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaRequestedByValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedByValue.Text = "—";
        lblMetaRequestedByValue.UseMnemonic = false;

        lblMetaRequestedTimeTitle.Dock = DockStyle.Top;
        lblMetaRequestedTimeTitle.AutoSize = true;
        lblMetaRequestedTimeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaRequestedTimeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaRequestedTimeTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedTimeTitle.Text = "Thời điểm gửi:";
        lblMetaRequestedTimeTitle.UseMnemonic = false;

        lblMetaRequestedTimeValue.Dock = DockStyle.Top;
        lblMetaRequestedTimeValue.AutoSize = true;
        lblMetaRequestedTimeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaRequestedTimeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaRequestedTimeValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaRequestedTimeValue.Text = "—";
        lblMetaRequestedTimeValue.UseMnemonic = false;

        lblMetaReasonTitle.Dock = DockStyle.Top;
        lblMetaReasonTitle.AutoSize = true;
        lblMetaReasonTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaReasonTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaReasonTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaReasonTitle.Text = "Lý do tác giả nêu:";
        lblMetaReasonTitle.UseMnemonic = false;

        txtRequestReason.Dock = DockStyle.Top;
        txtRequestReason.Multiline = true;
        txtRequestReason.ReadOnly = true;
        txtRequestReason.BackColor = Color.FromArgb(248, 250, 252);
        txtRequestReason.ForeColor = Color.FromArgb(30, 41, 59);
        txtRequestReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtRequestReason.Height = 56;
        txtRequestReason.ScrollBars = ScrollBars.Vertical;

        lblAuthorsTitle.Dock = DockStyle.Top;
        lblAuthorsTitle.AutoSize = true;
        lblAuthorsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuthorsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAuthorsTitle.Padding = new Padding(0, 8, 0, 4);
        lblAuthorsTitle.Text = "Danh sách nhóm tác giả:";
        lblAuthorsTitle.UseMnemonic = false;

        dgvAuthors.Dock = DockStyle.Top;
        dgvAuthors.Height = 110;
        dgvAuthors.BackgroundColor = Color.White;
        dgvAuthors.BorderStyle = BorderStyle.FixedSingle;
        dgvAuthors.AllowUserToAddRows = false;
        dgvAuthors.AllowUserToDeleteRows = false;
        dgvAuthors.ReadOnly = true;
        dgvAuthors.RowHeadersVisible = false;
        dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuthors.Columns.AddRange(colAuthorName, colAuthorEmail, colAuthorRole);

        colAuthorName.HeaderText = "Họ và tên";
        colAuthorName.Name = "colAuthorName";
        colAuthorName.FillWeight = 40F;
        colAuthorName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colAuthorEmail.HeaderText = "Email";
        colAuthorEmail.Name = "colAuthorEmail";
        colAuthorEmail.FillWeight = 40F;
        colAuthorEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        colAuthorRole.HeaderText = "Vai trò";
        colAuthorRole.Name = "colAuthorRole";
        colAuthorRole.FillWeight = 20F;
        colAuthorRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // Card 3: Evaluation & Evidence
        pnlEvaluationCard.Dock = DockStyle.Top;
        pnlEvaluationCard.AutoSize = true;
        pnlEvaluationCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlEvaluationCard.BackColor = Color.White;
        pnlEvaluationCard.Padding = new Padding(16, 12, 16, 12);
        pnlEvaluationCard.Margin = new Padding(0, 0, 0, 12);
        pnlEvaluationCard.Controls.Add(tblEvaluationMeta);
        pnlEvaluationCard.Controls.Add(lblEvaluationCardTitle);

        lblEvaluationCardTitle.Dock = DockStyle.Top;
        lblEvaluationCardTitle.AutoSize = true;
        lblEvaluationCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEvaluationCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblEvaluationCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblEvaluationCardTitle.Text = "Kết quả kiểm tra và ý kiến đồng ý của tác giả:";
        lblEvaluationCardTitle.UseMnemonic = false;

        tblEvaluationMeta.Dock = DockStyle.Top;
        tblEvaluationMeta.AutoSize = true;
        tblEvaluationMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblEvaluationMeta.ColumnCount = 2;
        tblEvaluationMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblEvaluationMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblEvaluationMeta.Controls.Add(lblMetaConsentStatusTitle, 0, 0);
        tblEvaluationMeta.Controls.Add(lblMetaConsentStatusValue, 1, 0);
        tblEvaluationMeta.Controls.Add(lblMetaRecommendationTitle, 0, 1);
        tblEvaluationMeta.Controls.Add(lblMetaRecommendationValue, 1, 1);
        tblEvaluationMeta.Controls.Add(lblMetaEvidenceFileTitle, 0, 2);
        tblEvaluationMeta.Controls.Add(lblMetaEvidenceFileValue, 1, 2);
        tblEvaluationMeta.Controls.Add(lblMetaConsentNoteTitle, 0, 3);
        tblEvaluationMeta.Controls.Add(txtConsentNote, 1, 3);

        lblMetaConsentStatusTitle.Dock = DockStyle.Top;
        lblMetaConsentStatusTitle.AutoSize = true;
        lblMetaConsentStatusTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaConsentStatusTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaConsentStatusTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaConsentStatusTitle.Text = "Tình trạng đồng thuận:";
        lblMetaConsentStatusTitle.UseMnemonic = false;

        lblMetaConsentStatusValue.Dock = DockStyle.Top;
        lblMetaConsentStatusValue.AutoSize = true;
        lblMetaConsentStatusValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaConsentStatusValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaConsentStatusValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaConsentStatusValue.Text = "—";
        lblMetaConsentStatusValue.UseMnemonic = false;

        lblMetaRecommendationTitle.Dock = DockStyle.Top;
        lblMetaRecommendationTitle.AutoSize = true;
        lblMetaRecommendationTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaRecommendationTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaRecommendationTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaRecommendationTitle.Text = "Đề xuất của Biên tập viên:";
        lblMetaRecommendationTitle.UseMnemonic = false;

        lblMetaRecommendationValue.Dock = DockStyle.Top;
        lblMetaRecommendationValue.AutoSize = true;
        lblMetaRecommendationValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaRecommendationValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaRecommendationValue.Padding = new Padding(0, 4, 0, 4);
        lblMetaRecommendationValue.Text = "—";
        lblMetaRecommendationValue.UseMnemonic = false;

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

        lblMetaConsentNoteTitle.Dock = DockStyle.Top;
        lblMetaConsentNoteTitle.AutoSize = true;
        lblMetaConsentNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaConsentNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaConsentNoteTitle.Padding = new Padding(0, 4, 0, 4);
        lblMetaConsentNoteTitle.Text = "Ghi nhận đối chiếu:";
        lblMetaConsentNoteTitle.UseMnemonic = false;

        txtConsentNote.Dock = DockStyle.Top;
        txtConsentNote.Multiline = true;
        txtConsentNote.ReadOnly = true;
        txtConsentNote.BackColor = Color.FromArgb(248, 250, 252);
        txtConsentNote.ForeColor = Color.FromArgb(30, 41, 59);
        txtConsentNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtConsentNote.Height = 56;
        txtConsentNote.ScrollBars = ScrollBars.Vertical;

        // Card 4: Action Notes & Author Message
        pnlActionNotesCard.Dock = DockStyle.Top;
        pnlActionNotesCard.AutoSize = true;
        pnlActionNotesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionNotesCard.BackColor = Color.White;
        pnlActionNotesCard.Padding = new Padding(16, 12, 16, 12);
        pnlActionNotesCard.Margin = new Padding(0, 0, 0, 12);
        pnlActionNotesCard.Controls.Add(txtAuthorMessage);
        pnlActionNotesCard.Controls.Add(lblAuthorMessageTitle);
        pnlActionNotesCard.Controls.Add(txtNote);
        pnlActionNotesCard.Controls.Add(lblNoteTitle);
        pnlActionNotesCard.Controls.Add(lblActionNotesTitle);

        lblActionNotesTitle.Dock = DockStyle.Top;
        lblActionNotesTitle.AutoSize = true;
        lblActionNotesTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblActionNotesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblActionNotesTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionNotesTitle.Text = "Nội dung ghi chú & căn cứ của thao tác:";
        lblActionNotesTitle.UseMnemonic = false;

        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblNoteTitle.Padding = new Padding(0, 2, 0, 4);
        lblNoteTitle.Text = "Ghi chú nội bộ:";
        lblNoteTitle.UseMnemonic = false;

        txtNote.Dock = DockStyle.Top;
        txtNote.Multiline = true;
        txtNote.ReadOnly = true;
        txtNote.BackColor = Color.FromArgb(248, 250, 252);
        txtNote.ForeColor = Color.FromArgb(30, 41, 59);
        txtNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtNote.Height = 56;
        txtNote.ScrollBars = ScrollBars.Vertical;

        lblAuthorMessageTitle.Dock = DockStyle.Top;
        lblAuthorMessageTitle.AutoSize = true;
        lblAuthorMessageTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAuthorMessageTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblAuthorMessageTitle.Padding = new Padding(0, 8, 0, 4);
        lblAuthorMessageTitle.Text = "Thông báo gửi tác giả:";
        lblAuthorMessageTitle.UseMnemonic = false;

        txtAuthorMessage.Dock = DockStyle.Top;
        txtAuthorMessage.Multiline = true;
        txtAuthorMessage.ReadOnly = true;
        txtAuthorMessage.BackColor = Color.FromArgb(248, 250, 252);
        txtAuthorMessage.ForeColor = Color.FromArgb(30, 41, 59);
        txtAuthorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtAuthorMessage.Height = 56;
        txtAuthorMessage.ScrollBars = ScrollBars.Vertical;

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
        lblConsequenceTitle.Text = "Sau khi xác nhận:";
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
        Text = "Xác nhận xử lý yêu cầu rút bài";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        pnlArticleCard.ResumeLayout(false);
        pnlArticleCard.PerformLayout();
        pnlRequestCard.ResumeLayout(false);
        pnlRequestCard.PerformLayout();
        tblRequestMeta.ResumeLayout(false);
        tblRequestMeta.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
        pnlEvaluationCard.ResumeLayout(false);
        pnlEvaluationCard.PerformLayout();
        tblEvaluationMeta.ResumeLayout(false);
        tblEvaluationMeta.PerformLayout();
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

    private Panel pnlRequestCard;
    private Label lblRequestCardTitle;
    private TableLayoutPanel tblRequestMeta;
    private Label lblMetaRequestedByTitle;
    private Label lblMetaRequestedByValue;
    private Label lblMetaRequestedTimeTitle;
    private Label lblMetaRequestedTimeValue;
    private Label lblMetaReasonTitle;
    private TextBox txtRequestReason;
    private Label lblAuthorsTitle;
    private DataGridView dgvAuthors;
    private DataGridViewTextBoxColumn colAuthorName;
    private DataGridViewTextBoxColumn colAuthorEmail;
    private DataGridViewTextBoxColumn colAuthorRole;

    private Panel pnlEvaluationCard;
    private Label lblEvaluationCardTitle;
    private TableLayoutPanel tblEvaluationMeta;
    private Label lblMetaConsentStatusTitle;
    private Label lblMetaConsentStatusValue;
    private Label lblMetaRecommendationTitle;
    private Label lblMetaRecommendationValue;
    private Label lblMetaEvidenceFileTitle;
    private Label lblMetaEvidenceFileValue;
    private Label lblMetaConsentNoteTitle;
    private TextBox txtConsentNote;

    private Panel pnlActionNotesCard;
    private Label lblActionNotesTitle;
    private Label lblNoteTitle;
    private TextBox txtNote;
    private Label lblAuthorMessageTitle;
    private TextBox txtAuthorMessage;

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
