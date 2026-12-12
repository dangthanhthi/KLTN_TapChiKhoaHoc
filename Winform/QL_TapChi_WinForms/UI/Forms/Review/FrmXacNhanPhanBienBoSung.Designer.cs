using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanPhanBienBoSung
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
        lblRound = new Label();
        lblArticleTitle = new Label();
        lblArticleCode = new Label();

        pnlActionCard = new Panel();
        tblReviewerInfo = new TableLayoutPanel();
        lblReviewerTitle = new Label();
        lblReviewerValue = new Label();
        lblDatesTitle = new Label();
        lblDatesValue = new Label();

        pnlScopeSection = new Panel();
        txtScope = new TextBox();
        lblScopeTitle = new Label();

        pnlReasonSection = new Panel();
        txtReason = new TextBox();
        lblReasonTitle = new Label();

        pnlDecisionReasonSection = new Panel();
        txtDecisionReason = new TextBox();
        lblDecisionReasonTitle = new Label();

        lblActionCardTitle = new Label();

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
        pnlActionCard.SuspendLayout();
        tblReviewerInfo.SuspendLayout();
        pnlScopeSection.SuspendLayout();
        pnlReasonSection.SuspendLayout();
        pnlDecisionReasonSection.SuspendLayout();
        pnlNoticeCard.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpButtons.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Padding = new Padding(20, 14, 20, 12);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Controls.Add(lblDialogTitle);

        // lblDialogTitle
        lblDialogTitle.Dock = DockStyle.Top;
        lblDialogTitle.AutoSize = true;
        lblDialogTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDialogTitle.Padding = new Padding(0, 0, 0, 6);
        lblDialogTitle.Text = "Xác nhận thao tác phản biện bổ sung";

        // flpHeaderBadges
        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.AutoSize = true;
        flpHeaderBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderBadges.Controls.Add(lblActionBadge);

        // lblActionBadge
        lblActionBadge.AutoSize = true;
        lblActionBadge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblActionBadge.BackColor = System.Drawing.Color.Transparent;
        lblActionBadge.Padding = new Padding(8, 3, 8, 3);
        lblActionBadge.Margin = new Padding(0);
        lblActionBadge.Text = "PHẢN BIỆN BỔ SUNG";
        lblActionBadge.UseMnemonic = false;

        // pnlBody
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.BackColor = Color.FromArgb(243, 248, 253);
        pnlBody.Padding = new Padding(20, 12, 20, 10);
        pnlBody.Controls.Add(pnlScroll);

        // pnlScroll
        pnlScroll.Dock = DockStyle.Fill;
        pnlScroll.AutoScroll = true;
        pnlScroll.Controls.Add(pnlNoticeCard);
        pnlScroll.Controls.Add(pnlActionCard);
        pnlScroll.Controls.Add(pnlArticleCard);

        // pnlArticleCard
        pnlArticleCard.Dock = DockStyle.Top;
        pnlArticleCard.AutoSize = true;
        pnlArticleCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlArticleCard.BackColor = Color.White;
        pnlArticleCard.Padding = new Padding(14);
        pnlArticleCard.Margin = new Padding(0, 0, 0, 10);
        pnlArticleCard.Controls.Add(lblRound);
        pnlArticleCard.Controls.Add(lblArticleTitle);
        pnlArticleCard.Controls.Add(lblArticleCode);

        // lblArticleCode
        lblArticleCode.Dock = DockStyle.Top;
        lblArticleCode.AutoSize = true;
        lblArticleCode.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblArticleCode.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticleCode.Padding = new Padding(0, 0, 0, 4);
        lblArticleCode.Text = "Mã bài: —";
        lblArticleCode.UseMnemonic = false;

        // lblArticleTitle
        lblArticleTitle.Dock = DockStyle.Top;
        lblArticleTitle.AutoSize = true;
        lblArticleTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblArticleTitle.Padding = new Padding(0, 0, 0, 4);
        lblArticleTitle.Text = "Tiêu đề: —";
        lblArticleTitle.UseMnemonic = false;

        // lblRound
        lblRound.Dock = DockStyle.Top;
        lblRound.AutoSize = true;
        lblRound.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRound.ForeColor = Color.FromArgb(3, 105, 161);
        lblRound.Text = "Vòng phản biện trước: —";

        // pnlActionCard
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(14);
        pnlActionCard.Margin = new Padding(0, 10, 0, 10);
        pnlActionCard.Controls.Add(pnlDecisionReasonSection);
        pnlActionCard.Controls.Add(pnlScopeSection);
        pnlActionCard.Controls.Add(pnlReasonSection);
        pnlActionCard.Controls.Add(tblReviewerInfo);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        // lblActionCardTitle
        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionCardTitle.Text = "Thông tin chi tiết:";

        // tblReviewerInfo
        tblReviewerInfo.Dock = DockStyle.Top;
        tblReviewerInfo.AutoSize = true;
        tblReviewerInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblReviewerInfo.ColumnCount = 2;
        tblReviewerInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        tblReviewerInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblReviewerInfo.RowCount = 2;
        tblReviewerInfo.RowStyles.Add(new RowStyle());
        tblReviewerInfo.RowStyles.Add(new RowStyle());
        tblReviewerInfo.Controls.Add(lblReviewerTitle, 0, 0);
        tblReviewerInfo.Controls.Add(lblReviewerValue, 1, 0);
        tblReviewerInfo.Controls.Add(lblDatesTitle, 0, 1);
        tblReviewerInfo.Controls.Add(lblDatesValue, 1, 1);
        tblReviewerInfo.Margin = new Padding(0, 0, 0, 8);

        // lblReviewerTitle
        lblReviewerTitle.Dock = DockStyle.Top;
        lblReviewerTitle.AutoSize = true;
        lblReviewerTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReviewerTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblReviewerTitle.Padding = new Padding(0, 2, 4, 4);
        lblReviewerTitle.Text = "Chuyên gia đề xuất:";

        // lblReviewerValue
        lblReviewerValue.Dock = DockStyle.Top;
        lblReviewerValue.AutoSize = true;
        lblReviewerValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblReviewerValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblReviewerValue.Padding = new Padding(0, 2, 0, 4);
        lblReviewerValue.Text = "—";
        lblReviewerValue.UseMnemonic = false;

        // lblDatesTitle
        lblDatesTitle.Dock = DockStyle.Top;
        lblDatesTitle.AutoSize = true;
        lblDatesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDatesTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblDatesTitle.Padding = new Padding(0, 2, 4, 4);
        lblDatesTitle.Text = "Hạn trả lời / nộp:";

        // lblDatesValue
        lblDatesValue.Dock = DockStyle.Top;
        lblDatesValue.AutoSize = true;
        lblDatesValue.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblDatesValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblDatesValue.Padding = new Padding(0, 2, 0, 4);
        lblDatesValue.Text = "—";

        // pnlReasonSection
        pnlReasonSection.Dock = DockStyle.Top;
        pnlReasonSection.AutoSize = true;
        pnlReasonSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlReasonSection.Padding = new Padding(0, 4, 0, 6);
        pnlReasonSection.Controls.Add(txtReason);
        pnlReasonSection.Controls.Add(lblReasonTitle);

        // lblReasonTitle
        lblReasonTitle.Dock = DockStyle.Top;
        lblReasonTitle.AutoSize = true;
        lblReasonTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblReasonTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblReasonTitle.Padding = new Padding(0, 0, 0, 3);
        lblReasonTitle.Text = "Lý do đề nghị:";

        // txtReason
        txtReason.Dock = DockStyle.Top;
        txtReason.Height = 60;
        txtReason.Multiline = true;
        txtReason.ReadOnly = true;
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.BackColor = Color.White;
        txtReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtReason.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlScopeSection
        pnlScopeSection.Dock = DockStyle.Top;
        pnlScopeSection.AutoSize = true;
        pnlScopeSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlScopeSection.Padding = new Padding(0, 4, 0, 6);
        pnlScopeSection.Controls.Add(txtScope);
        pnlScopeSection.Controls.Add(lblScopeTitle);

        // lblScopeTitle
        lblScopeTitle.Dock = DockStyle.Top;
        lblScopeTitle.AutoSize = true;
        lblScopeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblScopeTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblScopeTitle.Padding = new Padding(0, 0, 0, 3);
        lblScopeTitle.Text = "Phạm vi yêu cầu chuyên gia nhận xét:";

        // txtScope
        txtScope.Dock = DockStyle.Top;
        txtScope.Height = 70;
        txtScope.Multiline = true;
        txtScope.ReadOnly = true;
        txtScope.ScrollBars = ScrollBars.Vertical;
        txtScope.BackColor = Color.White;
        txtScope.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtScope.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlDecisionReasonSection
        pnlDecisionReasonSection.Dock = DockStyle.Top;
        pnlDecisionReasonSection.AutoSize = true;
        pnlDecisionReasonSection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDecisionReasonSection.Padding = new Padding(0, 4, 0, 6);
        pnlDecisionReasonSection.Controls.Add(txtDecisionReason);
        pnlDecisionReasonSection.Controls.Add(lblDecisionReasonTitle);

        // lblDecisionReasonTitle
        lblDecisionReasonTitle.Dock = DockStyle.Top;
        lblDecisionReasonTitle.AutoSize = true;
        lblDecisionReasonTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDecisionReasonTitle.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblDecisionReasonTitle.Padding = new Padding(0, 0, 0, 3);
        lblDecisionReasonTitle.Text = "Ý kiến xử lý của Tổng biên tập:";

        // txtDecisionReason
        txtDecisionReason.Dock = DockStyle.Top;
        txtDecisionReason.Height = 65;
        txtDecisionReason.Multiline = true;
        txtDecisionReason.ReadOnly = true;
        txtDecisionReason.ScrollBars = ScrollBars.Vertical;
        txtDecisionReason.BackColor = Color.White;
        txtDecisionReason.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtDecisionReason.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlNoticeCard
        pnlNoticeCard.Dock = DockStyle.Top;
        pnlNoticeCard.AutoSize = true;
        pnlNoticeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeCard.BackColor = System.Drawing.Color.White;
        pnlNoticeCard.Padding = new Padding(12);
        pnlNoticeCard.Margin = new Padding(0, 10, 0, 10);
        pnlNoticeCard.Controls.Add(lblNotice);

        // lblNotice
        lblNotice.Dock = DockStyle.Top;
        lblNotice.AutoSize = true;
        lblNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNotice.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblNotice.Text = "Lưu ý:";

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.BackColor = Color.White;
        pnlFooter.Padding = new Padding(20, 10, 20, 10);
        pnlFooter.Controls.Add(flpButtons);

        // flpButtons
        flpButtons.Dock = DockStyle.Right;
        flpButtons.AutoSize = true;
        flpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpButtons.FlowDirection = FlowDirection.RightToLeft;
        flpButtons.Controls.Add(btnConfirm);
        flpButtons.Controls.Add(btnCancelAction);

        // btnConfirm
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Xác nhận";
        btnConfirm.DialogResult = DialogResult.OK;
        btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.BackColor = Color.FromArgb(29, 161, 242);
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Padding = new Padding(16, 4, 16, 4);
        btnConfirm.Margin = new Padding(8, 0, 0, 0);
        btnConfirm.Height = 36;
        btnConfirm.AutoSize = true;
        btnConfirm.Cursor = Cursors.Hand;

        // btnCancelAction
        btnCancelAction.Name = "btnCancelAction";
        btnCancelAction.Text = "Hủy bỏ";
        btnCancelAction.DialogResult = DialogResult.Cancel;
        btnCancelAction.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCancelAction.FlatStyle = FlatStyle.Flat;
        btnCancelAction.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancelAction.BackColor = Color.White;
        btnCancelAction.ForeColor = Color.FromArgb(71, 85, 105);
        btnCancelAction.Padding = new Padding(14, 4, 14, 4);
        btnCancelAction.Margin = new Padding(0);
        btnCancelAction.Height = 36;
        btnCancelAction.AutoSize = true;
        btnCancelAction.Cursor = Cursors.Hand;

        // Form setup
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(720, 600);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        AcceptButton = btnConfirm;
        CancelButton = btnCancelAction;
        MinimumSize = new Size(640, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận thao tác phản biện bổ sung";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        flpHeaderBadges.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        pnlArticleCard.ResumeLayout(false);
        pnlArticleCard.PerformLayout();
        pnlActionCard.ResumeLayout(false);
        pnlActionCard.PerformLayout();
        tblReviewerInfo.ResumeLayout(false);
        tblReviewerInfo.PerformLayout();
        pnlScopeSection.ResumeLayout(false);
        pnlScopeSection.PerformLayout();
        pnlReasonSection.ResumeLayout(false);
        pnlReasonSection.PerformLayout();
        pnlDecisionReasonSection.ResumeLayout(false);
        pnlDecisionReasonSection.PerformLayout();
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
    private Label lblDialogTitle;
    private FlowLayoutPanel flpHeaderBadges;
    private Label lblActionBadge;

    private Panel pnlBody;
    private Panel pnlScroll;

    private Panel pnlArticleCard;
    private Label lblArticleCode;
    private Label lblArticleTitle;
    private Label lblRound;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private TableLayoutPanel tblReviewerInfo;
    private Label lblReviewerTitle;
    private Label lblReviewerValue;
    private Label lblDatesTitle;
    private Label lblDatesValue;
    private Panel pnlReasonSection;
    private Label lblReasonTitle;
    private TextBox txtReason;
    private Panel pnlScopeSection;
    private Label lblScopeTitle;
    private TextBox txtScope;
    private Panel pnlDecisionReasonSection;
    private Label lblDecisionReasonTitle;
    private TextBox txtDecisionReason;

    private Panel pnlNoticeCard;
    private Label lblNotice;

    private Panel pnlFooter;
    private FlowLayoutPanel flpButtons;
    private Button btnConfirm;
    private Button btnCancelAction;
}
