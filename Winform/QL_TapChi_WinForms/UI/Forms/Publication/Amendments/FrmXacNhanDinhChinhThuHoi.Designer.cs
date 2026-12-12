using System;
using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanDinhChinhThuHoi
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
        flpBadges = new FlowLayoutPanel();
        lblActionBadge = new Label();
        lblKindBadge = new Label();
        lblStageBadge = new Label();
        lblArticleCodeAndStatus = new Label();
        lblArticleTitle = new Label();
        lblSubtitle = new Label();
        lblTitle = new Label();

        pnlScroll = new Panel();

        // Card 1: Published Basis
        pnlPublishedBasisCard = new Panel();
        lblPublishedBasisTitle = new Label();
        tblPublishedMeta = new TableLayoutPanel();
        lblMetaIssueTitle = new Label();
        lblMetaIssueValue = new Label();
        lblMetaDoiTitle = new Label();
        lblMetaDoiValue = new Label();
        lblMetaPagesTitle = new Label();
        lblMetaPagesValue = new Label();
        lblMetaOrigPdfTitle = new Label();
        lblMetaOrigPdfValue = new Label();

        // Card 2: Internal Mechanism
        pnlInternalMechanismCard = new Panel();
        lblInternalMechTitle = new Label();
        tblInternalMeta = new TableLayoutPanel();
        lblMetaKindTitle = new Label();
        lblMetaKindValue = new Label();
        lblMetaAuthorityTitle = new Label();
        lblMetaAuthorityValue = new Label();
        lblMetaProcessBasisTitle = new Label();
        lblMetaProcessBasisValue = new Label();
        lblMetaResponseStateTitle = new Label();
        lblMetaResponseStateValue = new Label();
        lblMetaResponseNoteTitle = new Label();
        lblMetaResponseNoteValue = new Label();
        lblMetaFindingsTitle = new Label();
        lblMetaFindingsValue = new Label();
        lblMetaEvidencePdfTitle = new Label();
        lblMetaEvidencePdfValue = new Label();

        // Card 3: Public Block
        pnlPublicBlockCard = new Panel();
        lblPublicBlockTitle = new Label();
        lblPublicTitleHeader = new Label();
        lblMetaPublicTitle = new Label();
        lblPublicTextHeader = new Label();
        txtMetaPublicText = new TextBox();
        pnlPublicPdfsRow = new Panel();
        tblPublicPdfs = new TableLayoutPanel();
        lblNoticePdfHeader = new Label();
        lblMetaNoticePdf = new Label();
        lblCorrectedPdfHeader = new Label();
        lblMetaCorrectedPdf = new Label();

        // Card 4: Author Message
        pnlAuthorMessageCard = new Panel();
        lblAuthorMsgCardTitle = new Label();
        txtMetaAuthorMessage = new TextBox();

        // Card 5: Action Details
        pnlActionCard = new Panel();
        lblActionCardTitle = new Label();
        tblActionMeta = new TableLayoutPanel();
        lblMetaActionNameTitle = new Label();
        lblMetaActionNameValue = new Label();
        lblMetaNoteTitle = new Label();
        lblMetaNoteValue = new Label();

        // Card 6: Consequence
        pnlConsequenceCard = new Panel();
        lblConsequenceTitle = new Label();
        lblConsequenceText = new Label();
        lblConsequenceNotice = new Label();

        // Footer
        pnlFooter = new Panel();
        lblFooterWarning = new Label();
        flpFooterButtons = new FlowLayoutPanel();
        btnCancelAction = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnConfirm = new QL_TapChi_WinForms.UI.Components.ActionButton();

        pnlHeader.SuspendLayout();
        flpBadges.SuspendLayout();
        pnlScroll.SuspendLayout();
        pnlPublishedBasisCard.SuspendLayout();
        tblPublishedMeta.SuspendLayout();
        pnlInternalMechanismCard.SuspendLayout();
        tblInternalMeta.SuspendLayout();
        pnlPublicBlockCard.SuspendLayout();
        pnlPublicPdfsRow.SuspendLayout();
        tblPublicPdfs.SuspendLayout();
        pnlAuthorMessageCard.SuspendLayout();
        pnlActionCard.SuspendLayout();
        tblActionMeta.SuspendLayout();
        pnlConsequenceCard.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();

        // ==========================================
        // pnlHeader
        // ==========================================
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(24, 18, 24, 16);
        pnlHeader.Controls.Add(flpBadges);
        pnlHeader.Controls.Add(lblArticleTitle);
        pnlHeader.Controls.Add(lblArticleCodeAndStatus);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);

        lblTitle.Dock = DockStyle.Top;
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblTitle.Text = "Xác nhận Hồ sơ Đính chính / Thu hồi sau Xuất bản";
        lblTitle.UseMnemonic = false;

        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSubtitle.Padding = new Padding(0, 4, 0, 8);
        lblSubtitle.Text = "";
        lblSubtitle.UseMnemonic = false;

        lblArticleCodeAndStatus.Dock = DockStyle.Top;
        lblArticleCodeAndStatus.AutoSize = true;
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblArticleCodeAndStatus.ForeColor = Color.FromArgb(3, 105, 161);
        lblArticleCodeAndStatus.Padding = new Padding(0, 2, 0, 2);
        lblArticleCodeAndStatus.Text = "Mã bài: —";
        lblArticleCodeAndStatus.UseMnemonic = false;

        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticleTitle.Padding = new Padding(0, 2, 0, 8);
        lblArticleTitle.Text = "Tiêu đề bài báo";
        lblArticleTitle.UseMnemonic = false;

        flpBadges.Dock = DockStyle.Top;
        flpBadges.AutoSize = true;
        flpBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBadges.FlowDirection = FlowDirection.LeftToRight;
        flpBadges.Controls.Add(lblActionBadge);
        flpBadges.Controls.Add(lblKindBadge);
        flpBadges.Controls.Add(lblStageBadge);

        lblActionBadge.AutoSize = true;
        lblActionBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblActionBadge.BackColor = System.Drawing.Color.Transparent;
        lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblActionBadge.Padding = new Padding(8, 4, 8, 4);
        lblActionBadge.Margin = new Padding(0, 0, 8, 0);
        lblActionBadge.Text = "THAO TÁC";
        lblActionBadge.UseMnemonic = false;

        lblKindBadge.AutoSize = true;
        lblKindBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblKindBadge.BackColor = System.Drawing.Color.Transparent;
        lblKindBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblKindBadge.Padding = new Padding(8, 4, 8, 4);
        lblKindBadge.Margin = new Padding(0, 0, 8, 0);
        lblKindBadge.Text = "LOẠI HỒ SƠ";
        lblKindBadge.UseMnemonic = false;

        lblStageBadge.AutoSize = true;
        lblStageBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblStageBadge.Padding = new Padding(8, 4, 8, 4);
        lblStageBadge.Margin = new Padding(0);
        lblStageBadge.Text = "GIAI ĐOẠN";
        lblStageBadge.UseMnemonic = false;

        // ==========================================
        // pnlScroll
        // ==========================================
        pnlScroll.Dock = DockStyle.Fill;
        pnlScroll.AutoScroll = true;
        pnlScroll.Padding = new Padding(24, 16, 24, 16);
        pnlScroll.Controls.Add(pnlConsequenceCard);
        pnlScroll.Controls.Add(pnlActionCard);
        pnlScroll.Controls.Add(pnlAuthorMessageCard);
        pnlScroll.Controls.Add(pnlPublicBlockCard);
        pnlScroll.Controls.Add(pnlInternalMechanismCard);
        pnlScroll.Controls.Add(pnlPublishedBasisCard);

        // ==========================================
        // Card 1: Published Basis
        // ==========================================
        pnlPublishedBasisCard.Dock = DockStyle.Top;
        pnlPublishedBasisCard.AutoSize = true;
        pnlPublishedBasisCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPublishedBasisCard.BackColor = Color.White;
        pnlPublishedBasisCard.Padding = new Padding(16, 14, 16, 14);
        pnlPublishedBasisCard.Margin = new Padding(0, 0, 0, 14);
        pnlPublishedBasisCard.Controls.Add(tblPublishedMeta);
        pnlPublishedBasisCard.Controls.Add(lblPublishedBasisTitle);

        lblPublishedBasisTitle.Dock = DockStyle.Top;
        lblPublishedBasisTitle.AutoSize = true;
        lblPublishedBasisTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblPublishedBasisTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblPublishedBasisTitle.Padding = new Padding(0, 0, 0, 10);
        lblPublishedBasisTitle.Text = "1. Căn cứ bài báo & số phát hành đã xuất bản:";
        lblPublishedBasisTitle.UseMnemonic = false;

        tblPublishedMeta.Dock = DockStyle.Top;
        tblPublishedMeta.AutoSize = true;
        tblPublishedMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblPublishedMeta.ColumnCount = 2;
        tblPublishedMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblPublishedMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblPublishedMeta.Controls.Add(lblMetaIssueTitle, 0, 0);
        tblPublishedMeta.Controls.Add(lblMetaIssueValue, 1, 0);
        tblPublishedMeta.Controls.Add(lblMetaDoiTitle, 0, 1);
        tblPublishedMeta.Controls.Add(lblMetaDoiValue, 1, 1);
        tblPublishedMeta.Controls.Add(lblMetaPagesTitle, 0, 2);
        tblPublishedMeta.Controls.Add(lblMetaPagesValue, 1, 2);
        tblPublishedMeta.Controls.Add(lblMetaOrigPdfTitle, 0, 3);
        tblPublishedMeta.Controls.Add(lblMetaOrigPdfValue, 1, 3);

                lblMetaIssueTitle.Dock = DockStyle.Top;
        lblMetaIssueTitle.AutoSize = true;
        lblMetaIssueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaIssueTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaIssueTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaIssueTitle.Text = "Số tạp chí đã phát hành:";
        lblMetaIssueTitle.UseMnemonic = false;

        lblMetaIssueValue.Dock = DockStyle.Top;
        lblMetaIssueValue.AutoSize = true;
        lblMetaIssueValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaIssueValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaIssueValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaIssueValue.Text = "—";
        lblMetaIssueValue.UseMnemonic = false;
                lblMetaDoiTitle.Dock = DockStyle.Top;
        lblMetaDoiTitle.AutoSize = true;
        lblMetaDoiTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaDoiTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaDoiTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaDoiTitle.Text = "DOI:";
        lblMetaDoiTitle.UseMnemonic = false;

        lblMetaDoiValue.Dock = DockStyle.Top;
        lblMetaDoiValue.AutoSize = true;
        lblMetaDoiValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaDoiValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaDoiValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaDoiValue.Text = "—";
        lblMetaDoiValue.UseMnemonic = false;
                lblMetaPagesTitle.Dock = DockStyle.Top;
        lblMetaPagesTitle.AutoSize = true;
        lblMetaPagesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaPagesTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaPagesTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaPagesTitle.Text = "Phân trang trong số:";
        lblMetaPagesTitle.UseMnemonic = false;

        lblMetaPagesValue.Dock = DockStyle.Top;
        lblMetaPagesValue.AutoSize = true;
        lblMetaPagesValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaPagesValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaPagesValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaPagesValue.Text = "—";
        lblMetaPagesValue.UseMnemonic = false;
                lblMetaOrigPdfTitle.Dock = DockStyle.Top;
        lblMetaOrigPdfTitle.AutoSize = true;
        lblMetaOrigPdfTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaOrigPdfTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaOrigPdfTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaOrigPdfTitle.Text = "Bản PDF gốc đã xuất bản:";
        lblMetaOrigPdfTitle.UseMnemonic = false;

        lblMetaOrigPdfValue.Dock = DockStyle.Top;
        lblMetaOrigPdfValue.AutoSize = true;
        lblMetaOrigPdfValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaOrigPdfValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaOrigPdfValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaOrigPdfValue.Text = "—";
        lblMetaOrigPdfValue.UseMnemonic = false;

        // ==========================================
        // Card 2: Internal Mechanism
        // ==========================================
        pnlInternalMechanismCard.Dock = DockStyle.Top;
        pnlInternalMechanismCard.AutoSize = true;
        pnlInternalMechanismCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlInternalMechanismCard.BackColor = Color.White;
        pnlInternalMechanismCard.Padding = new Padding(16, 14, 16, 14);
        pnlInternalMechanismCard.Margin = new Padding(0, 0, 0, 14);
        pnlInternalMechanismCard.Controls.Add(tblInternalMeta);
        pnlInternalMechanismCard.Controls.Add(lblInternalMechTitle);

        lblInternalMechTitle.Dock = DockStyle.Top;
        lblInternalMechTitle.AutoSize = true;
        lblInternalMechTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblInternalMechTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblInternalMechTitle.Padding = new Padding(0, 0, 0, 10);
        lblInternalMechTitle.Text = "2. Căn cứ xử lý, phân công và xác minh nội bộ:";
        lblInternalMechTitle.UseMnemonic = false;

        tblInternalMeta.Dock = DockStyle.Top;
        tblInternalMeta.AutoSize = true;
        tblInternalMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblInternalMeta.ColumnCount = 2;
        tblInternalMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblInternalMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblInternalMeta.Controls.Add(lblMetaKindTitle, 0, 0);
        tblInternalMeta.Controls.Add(lblMetaKindValue, 1, 0);
        tblInternalMeta.Controls.Add(lblMetaAuthorityTitle, 0, 1);
        tblInternalMeta.Controls.Add(lblMetaAuthorityValue, 1, 1);
        tblInternalMeta.Controls.Add(lblMetaProcessBasisTitle, 0, 2);
        tblInternalMeta.Controls.Add(lblMetaProcessBasisValue, 1, 2);
        tblInternalMeta.Controls.Add(lblMetaResponseStateTitle, 0, 3);
        tblInternalMeta.Controls.Add(lblMetaResponseStateValue, 1, 3);
        tblInternalMeta.Controls.Add(lblMetaResponseNoteTitle, 0, 4);
        tblInternalMeta.Controls.Add(lblMetaResponseNoteValue, 1, 4);
        tblInternalMeta.Controls.Add(lblMetaFindingsTitle, 0, 5);
        tblInternalMeta.Controls.Add(lblMetaFindingsValue, 1, 5);
        tblInternalMeta.Controls.Add(lblMetaEvidencePdfTitle, 0, 6);
        tblInternalMeta.Controls.Add(lblMetaEvidencePdfValue, 1, 6);

                lblMetaKindTitle.Dock = DockStyle.Top;
        lblMetaKindTitle.AutoSize = true;
        lblMetaKindTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaKindTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaKindTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaKindTitle.Text = "Loại hồ sơ xử lý:";
        lblMetaKindTitle.UseMnemonic = false;

        lblMetaKindValue.Dock = DockStyle.Top;
        lblMetaKindValue.AutoSize = true;
        lblMetaKindValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaKindValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaKindValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaKindValue.Text = "—";
        lblMetaKindValue.UseMnemonic = false;
                lblMetaAuthorityTitle.Dock = DockStyle.Top;
        lblMetaAuthorityTitle.AutoSize = true;
        lblMetaAuthorityTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaAuthorityTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaAuthorityTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaAuthorityTitle.Text = "Tổng biên tập độc lập thẩm định:";
        lblMetaAuthorityTitle.UseMnemonic = false;

        lblMetaAuthorityValue.Dock = DockStyle.Top;
        lblMetaAuthorityValue.AutoSize = true;
        lblMetaAuthorityValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaAuthorityValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaAuthorityValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaAuthorityValue.Text = "—";
        lblMetaAuthorityValue.UseMnemonic = false;
                lblMetaProcessBasisTitle.Dock = DockStyle.Top;
        lblMetaProcessBasisTitle.AutoSize = true;
        lblMetaProcessBasisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaProcessBasisTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaProcessBasisTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaProcessBasisTitle.Text = "Căn cứ xử lý và phân công:";
        lblMetaProcessBasisTitle.UseMnemonic = false;

        lblMetaProcessBasisValue.Dock = DockStyle.Top;
        lblMetaProcessBasisValue.AutoSize = true;
        lblMetaProcessBasisValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaProcessBasisValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaProcessBasisValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaProcessBasisValue.Text = "—";
        lblMetaProcessBasisValue.UseMnemonic = false;
                lblMetaResponseStateTitle.Dock = DockStyle.Top;
        lblMetaResponseStateTitle.AutoSize = true;
        lblMetaResponseStateTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaResponseStateTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaResponseStateTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaResponseStateTitle.Text = "Tình trạng giải trình:";
        lblMetaResponseStateTitle.UseMnemonic = false;

        lblMetaResponseStateValue.Dock = DockStyle.Top;
        lblMetaResponseStateValue.AutoSize = true;
        lblMetaResponseStateValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaResponseStateValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaResponseStateValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaResponseStateValue.Text = "—";
        lblMetaResponseStateValue.UseMnemonic = false;
                lblMetaResponseNoteTitle.Dock = DockStyle.Top;
        lblMetaResponseNoteTitle.AutoSize = true;
        lblMetaResponseNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaResponseNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaResponseNoteTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaResponseNoteTitle.Text = "Ghi nhận giải trình:";
        lblMetaResponseNoteTitle.UseMnemonic = false;

        lblMetaResponseNoteValue.Dock = DockStyle.Top;
        lblMetaResponseNoteValue.AutoSize = true;
        lblMetaResponseNoteValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaResponseNoteValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaResponseNoteValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaResponseNoteValue.Text = "—";
        lblMetaResponseNoteValue.UseMnemonic = false;
                lblMetaFindingsTitle.Dock = DockStyle.Top;
        lblMetaFindingsTitle.AutoSize = true;
        lblMetaFindingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaFindingsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaFindingsTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaFindingsTitle.Text = "Chi tiết thẩm tra / kết luận:";
        lblMetaFindingsTitle.UseMnemonic = false;

        lblMetaFindingsValue.Dock = DockStyle.Top;
        lblMetaFindingsValue.AutoSize = true;
        lblMetaFindingsValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaFindingsValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaFindingsValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaFindingsValue.Text = "—";
        lblMetaFindingsValue.UseMnemonic = false;
                lblMetaEvidencePdfTitle.Dock = DockStyle.Top;
        lblMetaEvidencePdfTitle.AutoSize = true;
        lblMetaEvidencePdfTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaEvidencePdfTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaEvidencePdfTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaEvidencePdfTitle.Text = "Bằng chứng nội bộ (PDF):";
        lblMetaEvidencePdfTitle.UseMnemonic = false;

        lblMetaEvidencePdfValue.Dock = DockStyle.Top;
        lblMetaEvidencePdfValue.AutoSize = true;
        lblMetaEvidencePdfValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaEvidencePdfValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaEvidencePdfValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaEvidencePdfValue.Text = "—";
        lblMetaEvidencePdfValue.UseMnemonic = false;

        // ==========================================
        // Card 3: Public Block (Distinct color!)
        // ==========================================
        pnlPublicBlockCard.Dock = DockStyle.Top;
        pnlPublicBlockCard.AutoSize = true;
        pnlPublicBlockCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPublicBlockCard.BackColor = Color.FromArgb(240, 249, 255); // Sky tint
        pnlPublicBlockCard.Padding = new Padding(16, 14, 16, 14);
        pnlPublicBlockCard.Margin = new Padding(0, 0, 0, 14);
        pnlPublicBlockCard.Controls.Add(pnlPublicPdfsRow);
        pnlPublicBlockCard.Controls.Add(txtMetaPublicText);
        pnlPublicBlockCard.Controls.Add(lblPublicTextHeader);
        pnlPublicBlockCard.Controls.Add(lblMetaPublicTitle);
        pnlPublicBlockCard.Controls.Add(lblPublicTitleHeader);
        pnlPublicBlockCard.Controls.Add(lblPublicBlockTitle);

        lblPublicBlockTitle.Dock = DockStyle.Top;
        lblPublicBlockTitle.AutoSize = true;
        lblPublicBlockTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblPublicBlockTitle.ForeColor = Color.FromArgb(3, 105, 161);
        lblPublicBlockTitle.Padding = new Padding(0, 0, 0, 10);
        lblPublicBlockTitle.Text = "3. NỘI DUNG VÀ FILE SẼ CÔNG KHAI:";
        lblPublicBlockTitle.UseMnemonic = false;

        lblPublicTitleHeader.Dock = DockStyle.Top;
        lblPublicTitleHeader.AutoSize = true;
        lblPublicTitleHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPublicTitleHeader.ForeColor = Color.FromArgb(71, 85, 105);
        lblPublicTitleHeader.Padding = new Padding(0, 2, 0, 2);
        lblPublicTitleHeader.Text = "Tiêu đề thông báo công khai:";
        lblPublicTitleHeader.UseMnemonic = false;

        lblMetaPublicTitle.Dock = DockStyle.Top;
        lblMetaPublicTitle.AutoSize = true;
        lblMetaPublicTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaPublicTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblMetaPublicTitle.Padding = new Padding(0, 2, 0, 8);
        lblMetaPublicTitle.Text = "Tiêu đề công khai...";
        lblMetaPublicTitle.UseMnemonic = false;

        lblPublicTextHeader.Dock = DockStyle.Top;
        lblPublicTextHeader.AutoSize = true;
        lblPublicTextHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPublicTextHeader.ForeColor = Color.FromArgb(71, 85, 105);
        lblPublicTextHeader.Padding = new Padding(0, 2, 0, 2);
        lblPublicTextHeader.Text = "Nội dung tuyên bố công khai:";
        lblPublicTextHeader.UseMnemonic = false;

        txtMetaPublicText.Dock = DockStyle.Top;
        txtMetaPublicText.Multiline = true;
        txtMetaPublicText.ReadOnly = true;
        txtMetaPublicText.BackColor = Color.White;
        txtMetaPublicText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtMetaPublicText.Height = 70;
        txtMetaPublicText.ScrollBars = ScrollBars.Vertical;

        pnlPublicPdfsRow.Dock = DockStyle.Top;
        pnlPublicPdfsRow.AutoSize = true;
        pnlPublicPdfsRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPublicPdfsRow.Padding = new Padding(0, 8, 0, 0);
        pnlPublicPdfsRow.Controls.Add(tblPublicPdfs);

        tblPublicPdfs.Dock = DockStyle.Top;
        tblPublicPdfs.AutoSize = true;
        tblPublicPdfs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblPublicPdfs.ColumnCount = 2;
        tblPublicPdfs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        tblPublicPdfs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblPublicPdfs.Controls.Add(lblNoticePdfHeader, 0, 0);
        tblPublicPdfs.Controls.Add(lblMetaNoticePdf, 1, 0);
        tblPublicPdfs.Controls.Add(lblCorrectedPdfHeader, 0, 1);
        tblPublicPdfs.Controls.Add(lblMetaCorrectedPdf, 1, 1);

                lblNoticePdfHeader.Dock = DockStyle.Top;
        lblNoticePdfHeader.AutoSize = true;
        lblNoticePdfHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblNoticePdfHeader.ForeColor = Color.FromArgb(100, 116, 139);
        lblNoticePdfHeader.Padding = new Padding(0, 3, 0, 3);
        lblNoticePdfHeader.Text = "PDF thông báo công khai:";
        lblNoticePdfHeader.UseMnemonic = false;

        lblMetaNoticePdf.Dock = DockStyle.Top;
        lblMetaNoticePdf.AutoSize = true;
        lblMetaNoticePdf.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaNoticePdf.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaNoticePdf.Padding = new Padding(0, 3, 0, 5);
        lblMetaNoticePdf.Text = "—";
        lblMetaNoticePdf.UseMnemonic = false;
                lblCorrectedPdfHeader.Dock = DockStyle.Top;
        lblCorrectedPdfHeader.AutoSize = true;
        lblCorrectedPdfHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCorrectedPdfHeader.ForeColor = Color.FromArgb(100, 116, 139);
        lblCorrectedPdfHeader.Padding = new Padding(0, 3, 0, 3);
        lblCorrectedPdfHeader.Text = "PDF bản sửa công khai:";
        lblCorrectedPdfHeader.UseMnemonic = false;

        lblMetaCorrectedPdf.Dock = DockStyle.Top;
        lblMetaCorrectedPdf.AutoSize = true;
        lblMetaCorrectedPdf.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaCorrectedPdf.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaCorrectedPdf.Padding = new Padding(0, 3, 0, 5);
        lblMetaCorrectedPdf.Text = "—";
        lblMetaCorrectedPdf.UseMnemonic = false;

        // ==========================================
        // Card 4: Author Message
        // ==========================================
        pnlAuthorMessageCard.Dock = DockStyle.Top;
        pnlAuthorMessageCard.AutoSize = true;
        pnlAuthorMessageCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAuthorMessageCard.BackColor = Color.White;
        pnlAuthorMessageCard.Padding = new Padding(16, 14, 16, 14);
        pnlAuthorMessageCard.Margin = new Padding(0, 0, 0, 14);
        pnlAuthorMessageCard.Controls.Add(txtMetaAuthorMessage);
        pnlAuthorMessageCard.Controls.Add(lblAuthorMsgCardTitle);

        lblAuthorMsgCardTitle.Dock = DockStyle.Top;
        lblAuthorMsgCardTitle.AutoSize = true;
        lblAuthorMsgCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAuthorMsgCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblAuthorMsgCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblAuthorMsgCardTitle.Text = "Thư gửi tác giả:";
        lblAuthorMsgCardTitle.UseMnemonic = false;

        txtMetaAuthorMessage.Dock = DockStyle.Top;
        txtMetaAuthorMessage.Multiline = true;
        txtMetaAuthorMessage.ReadOnly = true;
        txtMetaAuthorMessage.BackColor = Color.FromArgb(248, 250, 252);
        txtMetaAuthorMessage.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtMetaAuthorMessage.Height = 56;
        txtMetaAuthorMessage.ScrollBars = ScrollBars.Vertical;

        // ==========================================
        // Card 5: Action Details
        // ==========================================
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(16, 14, 16, 14);
        pnlActionCard.Margin = new Padding(0, 0, 0, 14);
        pnlActionCard.Controls.Add(tblActionMeta);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 10);
        lblActionCardTitle.Text = "5. Cách xử lý và căn cứ:";
        lblActionCardTitle.UseMnemonic = false;

        tblActionMeta.Dock = DockStyle.Top;
        tblActionMeta.AutoSize = true;
        tblActionMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblActionMeta.ColumnCount = 2;
        tblActionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblActionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblActionMeta.Controls.Add(lblMetaActionNameTitle, 0, 0);
        tblActionMeta.Controls.Add(lblMetaActionNameValue, 1, 0);
        tblActionMeta.Controls.Add(lblMetaNoteTitle, 0, 1);
        tblActionMeta.Controls.Add(lblMetaNoteValue, 1, 1);

                lblMetaActionNameTitle.Dock = DockStyle.Top;
        lblMetaActionNameTitle.AutoSize = true;
        lblMetaActionNameTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaActionNameTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaActionNameTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaActionNameTitle.Text = "Thao tác:";
        lblMetaActionNameTitle.UseMnemonic = false;

        lblMetaActionNameValue.Dock = DockStyle.Top;
        lblMetaActionNameValue.AutoSize = true;
        lblMetaActionNameValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaActionNameValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaActionNameValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaActionNameValue.Text = "—";
        lblMetaActionNameValue.UseMnemonic = false;
                lblMetaNoteTitle.Dock = DockStyle.Top;
        lblMetaNoteTitle.AutoSize = true;
        lblMetaNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMetaNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaNoteTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaNoteTitle.Text = "Ghi chú / Căn cứ nội bộ:";
        lblMetaNoteTitle.UseMnemonic = false;

        lblMetaNoteValue.Dock = DockStyle.Top;
        lblMetaNoteValue.AutoSize = true;
        lblMetaNoteValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaNoteValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaNoteValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaNoteValue.Text = "—";
        lblMetaNoteValue.UseMnemonic = false;

        // ==========================================
        // Card 6: Consequence
        // ==========================================
        pnlConsequenceCard.Dock = DockStyle.Top;
        pnlConsequenceCard.AutoSize = true;
        pnlConsequenceCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlConsequenceCard.BackColor = System.Drawing.Color.White;
        pnlConsequenceCard.Padding = new Padding(16, 14, 16, 14);
        pnlConsequenceCard.Margin = new Padding(0, 0, 0, 14);
        pnlConsequenceCard.Controls.Add(lblConsequenceNotice);
        pnlConsequenceCard.Controls.Add(lblConsequenceText);
        pnlConsequenceCard.Controls.Add(lblConsequenceTitle);

        lblConsequenceTitle.Dock = DockStyle.Top;
        lblConsequenceTitle.AutoSize = true;
        lblConsequenceTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblConsequenceTitle.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblConsequenceTitle.Padding = new Padding(0, 0, 0, 6);
        lblConsequenceTitle.Text = "6. Kết quả công bố và trạng thái bài:";
        lblConsequenceTitle.UseMnemonic = false;

        lblConsequenceText.Dock = DockStyle.Top;
        lblConsequenceText.AutoSize = true;
        lblConsequenceText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblConsequenceText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblConsequenceText.Padding = new Padding(0, 0, 0, 6);
        lblConsequenceText.Text = "Kết quả chi tiết...";
        lblConsequenceText.UseMnemonic = false;

        lblConsequenceNotice.Dock = DockStyle.Top;
        lblConsequenceNotice.AutoSize = true;
        lblConsequenceNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblConsequenceNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblConsequenceNotice.Text = "Lưu ý: Bài báo gốc và file PDF gốc được giữ nguyên vĩnh viễn. Thư gửi tác giả được xếp hàng gửi riêng.";
        lblConsequenceNotice.UseMnemonic = false;

        // ==========================================
        // pnlFooter
        // ==========================================
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(24, 12, 24, 14);
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Controls.Add(lblFooterWarning);

        lblFooterWarning.Dock = DockStyle.Left;
        lblFooterWarning.AutoSize = true;
        lblFooterWarning.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblFooterWarning.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterWarning.Padding = new Padding(0, 8, 0, 0);
        lblFooterWarning.Text = "Mọi thông tin công khai và nhật ký quyết định được lưu vĩnh viễn.";
        lblFooterWarning.UseMnemonic = false;

        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        flpFooterButtons.Controls.Add(btnCancelAction);
        flpFooterButtons.Controls.Add(btnConfirm);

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
        btnConfirm.Text = "Xác nhận thực hiện";
        btnConfirm.DialogResult = DialogResult.OK;
        btnConfirm.UseMnemonic = false;

        // Form setup
        ClientSize = new Size(840, 720);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 23, 42);
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlScroll);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận Hồ sơ Đính chính / Thu hồi sau Xuất bản";
        AcceptButton = btnConfirm;
        CancelButton = btnCancelAction;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpBadges.ResumeLayout(false);
        flpBadges.PerformLayout();
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        pnlPublishedBasisCard.ResumeLayout(false);
        pnlPublishedBasisCard.PerformLayout();
        tblPublishedMeta.ResumeLayout(false);
        tblPublishedMeta.PerformLayout();
        pnlInternalMechanismCard.ResumeLayout(false);
        pnlInternalMechanismCard.PerformLayout();
        tblInternalMeta.ResumeLayout(false);
        tblInternalMeta.PerformLayout();
        pnlPublicBlockCard.ResumeLayout(false);
        pnlPublicBlockCard.PerformLayout();
        pnlPublicPdfsRow.ResumeLayout(false);
        pnlPublicPdfsRow.PerformLayout();
        tblPublicPdfs.ResumeLayout(false);
        tblPublicPdfs.PerformLayout();
        pnlAuthorMessageCard.ResumeLayout(false);
        pnlAuthorMessageCard.PerformLayout();
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        tblActionMeta.ResumeLayout(false);
        tblActionMeta.PerformLayout();
        pnlConsequenceCard.ResumeLayout(false);
        pnlConsequenceCard.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    // Header controls
    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblArticleCodeAndStatus;
    private Label lblArticleTitle;
    private FlowLayoutPanel flpBadges;
    private Label lblActionBadge;
    private Label lblKindBadge;
    private Label lblStageBadge;

    // Content scroll & cards
    private Panel pnlScroll;

    // Card 1: Published Basis
    private Panel pnlPublishedBasisCard;
    private Label lblPublishedBasisTitle;
    private TableLayoutPanel tblPublishedMeta;
    private Label lblMetaIssueTitle;
    private Label lblMetaIssueValue;
    private Label lblMetaDoiTitle;
    private Label lblMetaDoiValue;
    private Label lblMetaPagesTitle;
    private Label lblMetaPagesValue;
    private Label lblMetaOrigPdfTitle;
    private Label lblMetaOrigPdfValue;

    // Card 2: Internal Mechanism
    private Panel pnlInternalMechanismCard;
    private Label lblInternalMechTitle;
    private TableLayoutPanel tblInternalMeta;
    private Label lblMetaKindTitle;
    private Label lblMetaKindValue;
    private Label lblMetaAuthorityTitle;
    private Label lblMetaAuthorityValue;
    private Label lblMetaProcessBasisTitle;
    private Label lblMetaProcessBasisValue;
    private Label lblMetaResponseStateTitle;
    private Label lblMetaResponseStateValue;
    private Label lblMetaResponseNoteTitle;
    private Label lblMetaResponseNoteValue;
    private Label lblMetaFindingsTitle;
    private Label lblMetaFindingsValue;
    private Label lblMetaEvidencePdfTitle;
    private Label lblMetaEvidencePdfValue;

    // Card 3: Public Block
    private Panel pnlPublicBlockCard;
    private Label lblPublicBlockTitle;
    private Label lblPublicTitleHeader;
    private Label lblMetaPublicTitle;
    private Label lblPublicTextHeader;
    private TextBox txtMetaPublicText;
    private Panel pnlPublicPdfsRow;
    private TableLayoutPanel tblPublicPdfs;
    private Label lblNoticePdfHeader;
    private Label lblMetaNoticePdf;
    private Label lblCorrectedPdfHeader;
    private Label lblMetaCorrectedPdf;

    // Card 4: Author Message
    private Panel pnlAuthorMessageCard;
    private Label lblAuthorMsgCardTitle;
    private TextBox txtMetaAuthorMessage;

    // Card 5: Action Details
    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private TableLayoutPanel tblActionMeta;
    private Label lblMetaActionNameTitle;
    private Label lblMetaActionNameValue;
    private Label lblMetaNoteTitle;
    private Label lblMetaNoteValue;

    // Card 6: Consequence
    private Panel pnlConsequenceCard;
    private Label lblConsequenceTitle;
    private Label lblConsequenceText;
    private Label lblConsequenceNotice;

    // Footer controls
    private Panel pnlFooter;
    private Label lblFooterWarning;
    private FlowLayoutPanel flpFooterButtons;
    private Button btnCancelAction;
    private Button btnConfirm;
}
