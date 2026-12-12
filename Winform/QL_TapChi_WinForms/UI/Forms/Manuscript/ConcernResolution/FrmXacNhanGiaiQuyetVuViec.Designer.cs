using System;
using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanGiaiQuyetVuViec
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
        lblStageBadge = new Label();
        lblArticleCodeAndStatus = new Label();
        lblArticleTitle = new Label();
        lblSubtitle = new Label();
        lblTitle = new Label();

        pnlScroll = new Panel();

        // Card 1: Intake Basis
        pnlIntakeBasisCard = new Panel();
        lblIntakeBasisCardTitle = new Label();
        tblIntakeMeta = new TableLayoutPanel();
        lblMetaTypeTitle = new Label();
        lblMetaTypeValue = new Label();
        lblMetaReporterTitle = new Label();
        lblMetaReporterValue = new Label();
        lblMetaContactTitle = new Label();
        lblMetaContactValue = new Label();
        lblMetaAppealedDecTitle = new Label();
        lblMetaAppealedDecValue = new Label();
        lblMetaImplicatedTitle = new Label();
        lblMetaImplicatedValue = new Label();
        lblMetaB1AssessmentTitle = new Label();
        lblMetaB1AssessmentValue = new Label();
        lblMetaB1EvidenceTitle = new Label();
        lblMetaB1EvidenceValue = new Label();

        // Card 2: Verification Basis
        pnlVerificationCard = new Panel();
        lblVerificationCardTitle = new Label();
        tblVerificationMeta = new TableLayoutPanel();
        lblMetaAuthorityTitle = new Label();
        lblMetaAuthorityValue = new Label();
        lblMetaProcessBasisTitle = new Label();
        lblMetaProcessBasisValue = new Label();
        lblMetaResponseStateTitle = new Label();
        lblMetaResponseStateValue = new Label();
        lblMetaResponseNoteTitle = new Label();
        lblMetaResponseNoteValue = new Label();
        lblMetaFindingTitle = new Label();
        lblMetaFindingValue = new Label();
        lblMetaFindingsTitle = new Label();
        lblMetaFindingsValue = new Label();
        lblMetaProposedOutcomeTitle = new Label();
        lblMetaProposedOutcomeValue = new Label();
        lblMetaB2EvidenceTitle = new Label();
        lblMetaB2EvidenceValue = new Label();

        // Card 3: Action Details
        pnlActionCard = new Panel();
        lblActionCardTitle = new Label();
        tblActionMeta = new TableLayoutPanel();
        lblMetaActionNameTitle = new Label();
        lblMetaActionNameValue = new Label();
        lblMetaDecisionOutcomeTitle = new Label();
        lblMetaDecisionOutcomeValue = new Label();
        lblMetaNoteTitle = new Label();
        lblMetaNoteValue = new Label();
        lblMetaAuthorMessageTitle = new Label();
        lblMetaAuthorMessageValue = new Label();

        // Card 4: Consequence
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
        pnlIntakeBasisCard.SuspendLayout();
        tblIntakeMeta.SuspendLayout();
        pnlVerificationCard.SuspendLayout();
        tblVerificationMeta.SuspendLayout();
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
        lblTitle.Text = "Xác nhận Hồ sơ & Quyết định Giải quyết Độc lập";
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
        lblArticleTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticleTitle.Padding = new Padding(0, 2, 0, 8);
        lblArticleTitle.Text = "Tiêu đề bài báo";
        lblArticleTitle.UseMnemonic = false;

        flpBadges.Dock = DockStyle.Top;
        flpBadges.AutoSize = true;
        flpBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBadges.FlowDirection = FlowDirection.LeftToRight;
        flpBadges.Controls.Add(lblActionBadge);
        flpBadges.Controls.Add(lblStageBadge);

        lblActionBadge.AutoSize = true;
        lblActionBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblActionBadge.BackColor = System.Drawing.Color.Transparent;
        lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblActionBadge.Padding = new Padding(8, 4, 8, 4);
        lblActionBadge.Margin = new Padding(0, 0, 8, 0);
        lblActionBadge.Text = "THAO TÁC";
        lblActionBadge.UseMnemonic = false;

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
        pnlScroll.Controls.Add(pnlVerificationCard);
        pnlScroll.Controls.Add(pnlIntakeBasisCard);

        // ==========================================
        // Card 1: Intake Basis (B1)
        // ==========================================
        pnlIntakeBasisCard.Dock = DockStyle.Top;
        pnlIntakeBasisCard.AutoSize = true;
        pnlIntakeBasisCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlIntakeBasisCard.BackColor = Color.White;
        pnlIntakeBasisCard.Padding = new Padding(16, 14, 16, 14);
        pnlIntakeBasisCard.Margin = new Padding(0, 0, 0, 14);
        pnlIntakeBasisCard.Controls.Add(tblIntakeMeta);
        pnlIntakeBasisCard.Controls.Add(lblIntakeBasisCardTitle);

        lblIntakeBasisCardTitle.Dock = DockStyle.Top;
        lblIntakeBasisCardTitle.AutoSize = true;
        lblIntakeBasisCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblIntakeBasisCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblIntakeBasisCardTitle.Padding = new Padding(0, 0, 0, 10);
        lblIntakeBasisCardTitle.Text = "1. Hồ sơ và căn cứ tiếp nhận phản ánh:";
        lblIntakeBasisCardTitle.UseMnemonic = false;

        tblIntakeMeta.Dock = DockStyle.Top;
        tblIntakeMeta.AutoSize = true;
        tblIntakeMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblIntakeMeta.ColumnCount = 2;
        tblIntakeMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblIntakeMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblIntakeMeta.Controls.Add(lblMetaTypeTitle, 0, 0);
        tblIntakeMeta.Controls.Add(lblMetaTypeValue, 1, 0);
        tblIntakeMeta.Controls.Add(lblMetaReporterTitle, 0, 1);
        tblIntakeMeta.Controls.Add(lblMetaReporterValue, 1, 1);
        tblIntakeMeta.Controls.Add(lblMetaContactTitle, 0, 2);
        tblIntakeMeta.Controls.Add(lblMetaContactValue, 1, 2);
        tblIntakeMeta.Controls.Add(lblMetaAppealedDecTitle, 0, 3);
        tblIntakeMeta.Controls.Add(lblMetaAppealedDecValue, 1, 3);
        tblIntakeMeta.Controls.Add(lblMetaImplicatedTitle, 0, 4);
        tblIntakeMeta.Controls.Add(lblMetaImplicatedValue, 1, 4);
        tblIntakeMeta.Controls.Add(lblMetaB1AssessmentTitle, 0, 5);
        tblIntakeMeta.Controls.Add(lblMetaB1AssessmentValue, 1, 5);
        tblIntakeMeta.Controls.Add(lblMetaB1EvidenceTitle, 0, 6);
        tblIntakeMeta.Controls.Add(lblMetaB1EvidenceValue, 1, 6);

        lblMetaTypeTitle.Dock = DockStyle.Top;
        lblMetaTypeTitle.AutoSize = true;
        lblMetaTypeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaTypeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaTypeTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaTypeTitle.Text = "Loại phản ánh:";
        lblMetaTypeTitle.UseMnemonic = false;
        lblMetaTypeValue.Dock = DockStyle.Top;
        lblMetaTypeValue.AutoSize = true;
        lblMetaTypeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaTypeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaTypeValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaTypeValue.Text = "—";
        lblMetaTypeValue.UseMnemonic = false;

        lblMetaReporterTitle.Dock = DockStyle.Top;
        lblMetaReporterTitle.AutoSize = true;
        lblMetaReporterTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaReporterTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaReporterTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaReporterTitle.Text = "Nguồn / Người báo:";
        lblMetaReporterTitle.UseMnemonic = false;
        lblMetaReporterValue.Dock = DockStyle.Top;
        lblMetaReporterValue.AutoSize = true;
        lblMetaReporterValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaReporterValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaReporterValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaReporterValue.Text = "—";
        lblMetaReporterValue.UseMnemonic = false;

        lblMetaContactTitle.Dock = DockStyle.Top;
        lblMetaContactTitle.AutoSize = true;
        lblMetaContactTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaContactTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaContactTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaContactTitle.Text = "Thông tin liên hệ:";
        lblMetaContactTitle.UseMnemonic = false;
        lblMetaContactValue.Dock = DockStyle.Top;
        lblMetaContactValue.AutoSize = true;
        lblMetaContactValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaContactValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaContactValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaContactValue.Text = "—";
        lblMetaContactValue.UseMnemonic = false;

        lblMetaAppealedDecTitle.Dock = DockStyle.Top;
        lblMetaAppealedDecTitle.AutoSize = true;
        lblMetaAppealedDecTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaAppealedDecTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaAppealedDecTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaAppealedDecTitle.Text = "Quyết định bị khiếu nại:";
        lblMetaAppealedDecTitle.UseMnemonic = false;
        lblMetaAppealedDecValue.Dock = DockStyle.Top;
        lblMetaAppealedDecValue.AutoSize = true;
        lblMetaAppealedDecValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaAppealedDecValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaAppealedDecValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaAppealedDecValue.Text = "—";
        lblMetaAppealedDecValue.UseMnemonic = false;

        lblMetaImplicatedTitle.Dock = DockStyle.Top;
        lblMetaImplicatedTitle.AutoSize = true;
        lblMetaImplicatedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaImplicatedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaImplicatedTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaImplicatedTitle.Text = "Cá nhân liên quan:";
        lblMetaImplicatedTitle.UseMnemonic = false;
        lblMetaImplicatedValue.Dock = DockStyle.Top;
        lblMetaImplicatedValue.AutoSize = true;
        lblMetaImplicatedValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaImplicatedValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaImplicatedValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaImplicatedValue.Text = "—";
        lblMetaImplicatedValue.UseMnemonic = false;

        lblMetaB1AssessmentTitle.Dock = DockStyle.Top;
        lblMetaB1AssessmentTitle.AutoSize = true;
        lblMetaB1AssessmentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaB1AssessmentTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaB1AssessmentTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaB1AssessmentTitle.Text = "Kết quả thẩm tra ban đầu:";
        lblMetaB1AssessmentTitle.UseMnemonic = false;
        lblMetaB1AssessmentValue.Dock = DockStyle.Top;
        lblMetaB1AssessmentValue.AutoSize = true;
        lblMetaB1AssessmentValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaB1AssessmentValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaB1AssessmentValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaB1AssessmentValue.Text = "—";
        lblMetaB1AssessmentValue.UseMnemonic = false;

        lblMetaB1EvidenceTitle.Dock = DockStyle.Top;
        lblMetaB1EvidenceTitle.AutoSize = true;
        lblMetaB1EvidenceTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaB1EvidenceTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaB1EvidenceTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaB1EvidenceTitle.Text = "Tài liệu tiếp nhận:";
        lblMetaB1EvidenceTitle.UseMnemonic = false;
        lblMetaB1EvidenceValue.Dock = DockStyle.Top;
        lblMetaB1EvidenceValue.AutoSize = true;
        lblMetaB1EvidenceValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaB1EvidenceValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaB1EvidenceValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaB1EvidenceValue.Text = "—";
        lblMetaB1EvidenceValue.UseMnemonic = false;

        // ==========================================
        // Card 2: Verification Basis (B2)
        // ==========================================
        pnlVerificationCard.Dock = DockStyle.Top;
        pnlVerificationCard.AutoSize = true;
        pnlVerificationCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlVerificationCard.BackColor = Color.White;
        pnlVerificationCard.Padding = new Padding(16, 14, 16, 14);
        pnlVerificationCard.Margin = new Padding(0, 0, 0, 14);
        pnlVerificationCard.Controls.Add(tblVerificationMeta);
        pnlVerificationCard.Controls.Add(lblVerificationCardTitle);

        lblVerificationCardTitle.Dock = DockStyle.Top;
        lblVerificationCardTitle.AutoSize = true;
        lblVerificationCardTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblVerificationCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblVerificationCardTitle.Padding = new Padding(0, 0, 0, 10);
        lblVerificationCardTitle.Text = "2. Hồ sơ xác minh và người phê duyệt độc lập:";
        lblVerificationCardTitle.UseMnemonic = false;

        tblVerificationMeta.Dock = DockStyle.Top;
        tblVerificationMeta.AutoSize = true;
        tblVerificationMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblVerificationMeta.ColumnCount = 2;
        tblVerificationMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblVerificationMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblVerificationMeta.Controls.Add(lblMetaAuthorityTitle, 0, 0);
        tblVerificationMeta.Controls.Add(lblMetaAuthorityValue, 1, 0);
        tblVerificationMeta.Controls.Add(lblMetaProcessBasisTitle, 0, 1);
        tblVerificationMeta.Controls.Add(lblMetaProcessBasisValue, 1, 1);
        tblVerificationMeta.Controls.Add(lblMetaResponseStateTitle, 0, 2);
        tblVerificationMeta.Controls.Add(lblMetaResponseStateValue, 1, 2);
        tblVerificationMeta.Controls.Add(lblMetaResponseNoteTitle, 0, 3);
        tblVerificationMeta.Controls.Add(lblMetaResponseNoteValue, 1, 3);
        tblVerificationMeta.Controls.Add(lblMetaFindingTitle, 0, 4);
        tblVerificationMeta.Controls.Add(lblMetaFindingValue, 1, 4);
        tblVerificationMeta.Controls.Add(lblMetaFindingsTitle, 0, 5);
        tblVerificationMeta.Controls.Add(lblMetaFindingsValue, 1, 5);
        tblVerificationMeta.Controls.Add(lblMetaProposedOutcomeTitle, 0, 6);
        tblVerificationMeta.Controls.Add(lblMetaProposedOutcomeValue, 1, 6);
        tblVerificationMeta.Controls.Add(lblMetaB2EvidenceTitle, 0, 7);
        tblVerificationMeta.Controls.Add(lblMetaB2EvidenceValue, 1, 7);

        lblMetaAuthorityTitle.Dock = DockStyle.Top;
        lblMetaAuthorityTitle.AutoSize = true;
        lblMetaAuthorityTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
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
        lblMetaProcessBasisTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaProcessBasisTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaProcessBasisTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaProcessBasisTitle.Text = "Căn cứ xử lý và phân công:";
        lblMetaProcessBasisTitle.UseMnemonic = false;
        lblMetaProcessBasisValue.Dock = DockStyle.Top;
        lblMetaProcessBasisValue.AutoSize = true;
        lblMetaProcessBasisValue.Font = new Font("Segoe UI", 9F);
        lblMetaProcessBasisValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaProcessBasisValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaProcessBasisValue.Text = "—";
        lblMetaProcessBasisValue.UseMnemonic = false;

        lblMetaResponseStateTitle.Dock = DockStyle.Top;
        lblMetaResponseStateTitle.AutoSize = true;
        lblMetaResponseStateTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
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
        lblMetaResponseNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaResponseNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaResponseNoteTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaResponseNoteTitle.Text = "Ghi nhận giải trình:";
        lblMetaResponseNoteTitle.UseMnemonic = false;
        lblMetaResponseNoteValue.Dock = DockStyle.Top;
        lblMetaResponseNoteValue.AutoSize = true;
        lblMetaResponseNoteValue.Font = new Font("Segoe UI", 9F);
        lblMetaResponseNoteValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaResponseNoteValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaResponseNoteValue.Text = "—";
        lblMetaResponseNoteValue.UseMnemonic = false;

        lblMetaFindingTitle.Dock = DockStyle.Top;
        lblMetaFindingTitle.AutoSize = true;
        lblMetaFindingTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaFindingTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaFindingTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaFindingTitle.Text = "Kết quả xác minh:";
        lblMetaFindingTitle.UseMnemonic = false;
        lblMetaFindingValue.Dock = DockStyle.Top;
        lblMetaFindingValue.AutoSize = true;
        lblMetaFindingValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaFindingValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaFindingValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaFindingValue.Text = "—";
        lblMetaFindingValue.UseMnemonic = false;

        lblMetaFindingsTitle.Dock = DockStyle.Top;
        lblMetaFindingsTitle.AutoSize = true;
        lblMetaFindingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaFindingsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaFindingsTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaFindingsTitle.Text = "Chi tiết xác minh:";
        lblMetaFindingsTitle.UseMnemonic = false;
        lblMetaFindingsValue.Dock = DockStyle.Top;
        lblMetaFindingsValue.AutoSize = true;
        lblMetaFindingsValue.Font = new Font("Segoe UI", 9F);
        lblMetaFindingsValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaFindingsValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaFindingsValue.Text = "—";
        lblMetaFindingsValue.UseMnemonic = false;

        lblMetaProposedOutcomeTitle.Dock = DockStyle.Top;
        lblMetaProposedOutcomeTitle.AutoSize = true;
        lblMetaProposedOutcomeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaProposedOutcomeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaProposedOutcomeTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaProposedOutcomeTitle.Text = "Đề xuất của Biên tập viên:";
        lblMetaProposedOutcomeTitle.UseMnemonic = false;
        lblMetaProposedOutcomeValue.Dock = DockStyle.Top;
        lblMetaProposedOutcomeValue.AutoSize = true;
        lblMetaProposedOutcomeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaProposedOutcomeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaProposedOutcomeValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaProposedOutcomeValue.Text = "—";
        lblMetaProposedOutcomeValue.UseMnemonic = false;

        lblMetaB2EvidenceTitle.Dock = DockStyle.Top;
        lblMetaB2EvidenceTitle.AutoSize = true;
        lblMetaB2EvidenceTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaB2EvidenceTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaB2EvidenceTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaB2EvidenceTitle.Text = "Tài liệu xác minh (PDF):";
        lblMetaB2EvidenceTitle.UseMnemonic = false;
        lblMetaB2EvidenceValue.Dock = DockStyle.Top;
        lblMetaB2EvidenceValue.AutoSize = true;
        lblMetaB2EvidenceValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaB2EvidenceValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaB2EvidenceValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaB2EvidenceValue.Text = "—";
        lblMetaB2EvidenceValue.UseMnemonic = false;

        // ==========================================
        // Card 3: Action Details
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
        lblActionCardTitle.Text = "3. Cách xử lý và căn cứ:";
        lblActionCardTitle.UseMnemonic = false;

        tblActionMeta.Dock = DockStyle.Top;
        tblActionMeta.AutoSize = true;
        tblActionMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblActionMeta.ColumnCount = 2;
        tblActionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tblActionMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblActionMeta.Controls.Add(lblMetaActionNameTitle, 0, 0);
        tblActionMeta.Controls.Add(lblMetaActionNameValue, 1, 0);
        tblActionMeta.Controls.Add(lblMetaDecisionOutcomeTitle, 0, 1);
        tblActionMeta.Controls.Add(lblMetaDecisionOutcomeValue, 1, 1);
        tblActionMeta.Controls.Add(lblMetaNoteTitle, 0, 2);
        tblActionMeta.Controls.Add(lblMetaNoteValue, 1, 2);
        tblActionMeta.Controls.Add(lblMetaAuthorMessageTitle, 0, 3);
        tblActionMeta.Controls.Add(lblMetaAuthorMessageValue, 1, 3);

        lblMetaActionNameTitle.Dock = DockStyle.Top;
        lblMetaActionNameTitle.AutoSize = true;
        lblMetaActionNameTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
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

        lblMetaDecisionOutcomeTitle.Dock = DockStyle.Top;
        lblMetaDecisionOutcomeTitle.AutoSize = true;
        lblMetaDecisionOutcomeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaDecisionOutcomeTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaDecisionOutcomeTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaDecisionOutcomeTitle.Text = "Kết quả giải quyết:";
        lblMetaDecisionOutcomeTitle.UseMnemonic = false;
        lblMetaDecisionOutcomeValue.Dock = DockStyle.Top;
        lblMetaDecisionOutcomeValue.AutoSize = true;
        lblMetaDecisionOutcomeValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaDecisionOutcomeValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaDecisionOutcomeValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaDecisionOutcomeValue.Text = "—";
        lblMetaDecisionOutcomeValue.UseMnemonic = false;

        lblMetaNoteTitle.Dock = DockStyle.Top;
        lblMetaNoteTitle.AutoSize = true;
        lblMetaNoteTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaNoteTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaNoteTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaNoteTitle.Text = "Ghi chú / Căn cứ nội bộ:";
        lblMetaNoteTitle.UseMnemonic = false;
        lblMetaNoteValue.Dock = DockStyle.Top;
        lblMetaNoteValue.AutoSize = true;
        lblMetaNoteValue.Font = new Font("Segoe UI", 9F);
        lblMetaNoteValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaNoteValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaNoteValue.Text = "—";
        lblMetaNoteValue.UseMnemonic = false;

        lblMetaAuthorMessageTitle.Dock = DockStyle.Top;
        lblMetaAuthorMessageTitle.AutoSize = true;
        lblMetaAuthorMessageTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMetaAuthorMessageTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblMetaAuthorMessageTitle.Padding = new Padding(0, 3, 0, 3);
        lblMetaAuthorMessageTitle.Text = "Thông báo gửi tác giả:";
        lblMetaAuthorMessageTitle.UseMnemonic = false;
        lblMetaAuthorMessageValue.Dock = DockStyle.Top;
        lblMetaAuthorMessageValue.AutoSize = true;
        lblMetaAuthorMessageValue.Font = new Font("Segoe UI", 9F);
        lblMetaAuthorMessageValue.ForeColor = Color.FromArgb(30, 41, 59);
        lblMetaAuthorMessageValue.Padding = new Padding(0, 3, 0, 5);
        lblMetaAuthorMessageValue.Text = "—";
        lblMetaAuthorMessageValue.UseMnemonic = false;

        // ==========================================
        // Card 4: Consequence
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
        lblConsequenceTitle.Text = "4. Kết quả xử lý và trạng thái bài:";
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
        lblConsequenceNotice.Text = "Các thao tác được kiểm tra điều kiện trước khi thực hiện và lưu trong lịch sử.";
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
        lblFooterWarning.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblFooterWarning.ForeColor = Color.FromArgb(100, 116, 139);
        lblFooterWarning.Padding = new Padding(0, 8, 0, 0);
        lblFooterWarning.Text = "Hồ sơ xác minh và quyết định được lưu vĩnh viễn trong nhật ký.";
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
        ClientSize = new Size(820, 680);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 23, 42);
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlScroll);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận Hồ sơ & Quyết định Giải quyết Độc lập";
        AcceptButton = btnConfirm;
        CancelButton = btnCancelAction;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpBadges.ResumeLayout(false);
        flpBadges.PerformLayout();
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        pnlIntakeBasisCard.ResumeLayout(false);
        pnlIntakeBasisCard.PerformLayout();
        tblIntakeMeta.ResumeLayout(false);
        tblIntakeMeta.PerformLayout();
        pnlVerificationCard.ResumeLayout(false);
        pnlVerificationCard.PerformLayout();
        tblVerificationMeta.ResumeLayout(false);
        tblVerificationMeta.PerformLayout();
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
    private Label lblStageBadge;

    // Content scroll & cards
    private Panel pnlScroll;

    // Card 1: Intake Basis
    private Panel pnlIntakeBasisCard;
    private Label lblIntakeBasisCardTitle;
    private TableLayoutPanel tblIntakeMeta;
    private Label lblMetaTypeTitle;
    private Label lblMetaTypeValue;
    private Label lblMetaReporterTitle;
    private Label lblMetaReporterValue;
    private Label lblMetaContactTitle;
    private Label lblMetaContactValue;
    private Label lblMetaAppealedDecTitle;
    private Label lblMetaAppealedDecValue;
    private Label lblMetaImplicatedTitle;
    private Label lblMetaImplicatedValue;
    private Label lblMetaB1AssessmentTitle;
    private Label lblMetaB1AssessmentValue;
    private Label lblMetaB1EvidenceTitle;
    private Label lblMetaB1EvidenceValue;

    // Card 2: Verification Basis
    private Panel pnlVerificationCard;
    private Label lblVerificationCardTitle;
    private TableLayoutPanel tblVerificationMeta;
    private Label lblMetaAuthorityTitle;
    private Label lblMetaAuthorityValue;
    private Label lblMetaProcessBasisTitle;
    private Label lblMetaProcessBasisValue;
    private Label lblMetaResponseStateTitle;
    private Label lblMetaResponseStateValue;
    private Label lblMetaResponseNoteTitle;
    private Label lblMetaResponseNoteValue;
    private Label lblMetaFindingTitle;
    private Label lblMetaFindingValue;
    private Label lblMetaFindingsTitle;
    private Label lblMetaFindingsValue;
    private Label lblMetaProposedOutcomeTitle;
    private Label lblMetaProposedOutcomeValue;
    private Label lblMetaB2EvidenceTitle;
    private Label lblMetaB2EvidenceValue;

    // Card 3: Action Details
    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private TableLayoutPanel tblActionMeta;
    private Label lblMetaActionNameTitle;
    private Label lblMetaActionNameValue;
    private Label lblMetaDecisionOutcomeTitle;
    private Label lblMetaDecisionOutcomeValue;
    private Label lblMetaNoteTitle;
    private Label lblMetaNoteValue;
    private Label lblMetaAuthorMessageTitle;
    private Label lblMetaAuthorMessageValue;

    // Card 4: Consequence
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
