using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmXacNhanCheBan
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
        lblBasisInfo = new Label();
        lblArticleTitle = new Label();
        lblArticleCode = new Label();

        pnlActionCard = new Panel();
        lblActionCardTitle = new Label();
        tblMeta = new TableLayoutPanel();
        lblMeta1Title = new Label();
        lblMeta1Value = new Label();
        lblMeta2Title = new Label();
        lblMeta2Value = new Label();

        pnlDetailText = new Panel();
        txtDetail = new TextBox();
        lblDetailTitle = new Label();

        pnlWarningCard = new Panel();
        lblWarning = new Label();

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
        tblMeta.SuspendLayout();
        pnlDetailText.SuspendLayout();
        pnlWarningCard.SuspendLayout();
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
        lblDialogTitle.Text = "Xác nhận thao tác chế bản";
        lblDialogTitle.UseMnemonic = false;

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
        lblActionBadge.Text = "CHẾ BẢN";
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
        pnlScroll.Controls.Add(pnlWarningCard);
        pnlScroll.Controls.Add(pnlActionCard);
        pnlScroll.Controls.Add(pnlArticleCard);

        // pnlArticleCard
        pnlArticleCard.Dock = DockStyle.Top;
        pnlArticleCard.AutoSize = true;
        pnlArticleCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlArticleCard.BackColor = Color.White;
        pnlArticleCard.Padding = new Padding(14);
        pnlArticleCard.Margin = new Padding(0, 0, 0, 10);
        pnlArticleCard.Controls.Add(lblBasisInfo);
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

        // lblBasisInfo
        lblBasisInfo.Dock = DockStyle.Top;
        lblBasisInfo.AutoSize = true;
        lblBasisInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblBasisInfo.ForeColor = Color.FromArgb(3, 105, 161);
        lblBasisInfo.Text = "Bản được Tổng biên tập chấp nhận: —";
        lblBasisInfo.UseMnemonic = false;

        // pnlActionCard
        pnlActionCard.Dock = DockStyle.Top;
        pnlActionCard.AutoSize = true;
        pnlActionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlActionCard.BackColor = Color.White;
        pnlActionCard.Padding = new Padding(14);
        pnlActionCard.Margin = new Padding(0, 10, 0, 10);
        pnlActionCard.Controls.Add(pnlDetailText);
        pnlActionCard.Controls.Add(tblMeta);
        pnlActionCard.Controls.Add(lblActionCardTitle);

        // lblActionCardTitle
        lblActionCardTitle.Dock = DockStyle.Top;
        lblActionCardTitle.AutoSize = true;
        lblActionCardTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblActionCardTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblActionCardTitle.Padding = new Padding(0, 0, 0, 8);
        lblActionCardTitle.Text = "Thông tin chi tiết:";
        lblActionCardTitle.UseMnemonic = false;

        // tblMeta
        tblMeta.Dock = DockStyle.Top;
        tblMeta.AutoSize = true;
        tblMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblMeta.ColumnCount = 2;
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        tblMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblMeta.RowCount = 2;
        tblMeta.RowStyles.Add(new RowStyle());
        tblMeta.RowStyles.Add(new RowStyle());
        tblMeta.Controls.Add(lblMeta1Title, 0, 0);
        tblMeta.Controls.Add(lblMeta1Value, 1, 0);
        tblMeta.Controls.Add(lblMeta2Title, 0, 1);
        tblMeta.Controls.Add(lblMeta2Value, 1, 1);
        tblMeta.Margin = new Padding(0, 0, 0, 8);

        // lblMeta1Title
        lblMeta1Title.Dock = DockStyle.Top;
        lblMeta1Title.AutoSize = true;
        lblMeta1Title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMeta1Title.ForeColor = Color.FromArgb(51, 65, 85);
        lblMeta1Title.Padding = new Padding(0, 2, 4, 4);
        lblMeta1Title.Text = "File PDF:";
        lblMeta1Title.UseMnemonic = false;

        // lblMeta1Value
        lblMeta1Value.Dock = DockStyle.Top;
        lblMeta1Value.AutoSize = true;
        lblMeta1Value.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMeta1Value.ForeColor = Color.FromArgb(15, 23, 42);
        lblMeta1Value.Padding = new Padding(0, 2, 0, 4);
        lblMeta1Value.Text = "—";
        lblMeta1Value.UseMnemonic = false;

        // lblMeta2Title
        lblMeta2Title.Dock = DockStyle.Top;
        lblMeta2Title.AutoSize = true;
        lblMeta2Title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMeta2Title.ForeColor = Color.FromArgb(51, 65, 85);
        lblMeta2Title.Padding = new Padding(0, 2, 4, 4);
        lblMeta2Title.Text = "Xác nhận kiểm tra:";
        lblMeta2Title.UseMnemonic = false;

        // lblMeta2Value
        lblMeta2Value.Dock = DockStyle.Top;
        lblMeta2Value.AutoSize = true;
        lblMeta2Value.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblMeta2Value.ForeColor = Color.FromArgb(15, 23, 42);
        lblMeta2Value.Padding = new Padding(0, 2, 0, 4);
        lblMeta2Value.Text = "—";
        lblMeta2Value.UseMnemonic = false;

        // pnlDetailText
        pnlDetailText.Dock = DockStyle.Top;
        pnlDetailText.AutoSize = true;
        pnlDetailText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlDetailText.Padding = new Padding(0, 4, 0, 6);
        pnlDetailText.Controls.Add(txtDetail);
        pnlDetailText.Controls.Add(lblDetailTitle);

        // lblDetailTitle
        lblDetailTitle.Dock = DockStyle.Top;
        lblDetailTitle.AutoSize = true;
        lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDetailTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblDetailTitle.Padding = new Padding(0, 0, 0, 3);
        lblDetailTitle.Text = "Nội dung ghi chú / hướng dẫn:";
        lblDetailTitle.UseMnemonic = false;

        // txtDetail
        txtDetail.Dock = DockStyle.Top;
        txtDetail.Height = 70;
        txtDetail.Multiline = true;
        txtDetail.ReadOnly = true;
        txtDetail.ScrollBars = ScrollBars.Vertical;
        txtDetail.BackColor = Color.FromArgb(248, 250, 252);
        txtDetail.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        txtDetail.ForeColor = Color.FromArgb(15, 23, 42);

        // pnlWarningCard
        pnlWarningCard.Dock = DockStyle.Top;
        pnlWarningCard.AutoSize = true;
        pnlWarningCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlWarningCard.BackColor = System.Drawing.Color.White;
        pnlWarningCard.Padding = new Padding(12);
        pnlWarningCard.Margin = new Padding(0, 10, 0, 10);
        pnlWarningCard.Visible = false;
        pnlWarningCard.Controls.Add(lblWarning);

        // lblWarning
        lblWarning.Dock = DockStyle.Top;
        lblWarning.AutoSize = true;
        lblWarning.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblWarning.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblWarning.Text = "Cảnh báo:";
        lblWarning.UseMnemonic = false;

        // pnlNoticeCard
        pnlNoticeCard.Dock = DockStyle.Top;
        pnlNoticeCard.AutoSize = true;
        pnlNoticeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeCard.BackColor = Color.FromArgb(241, 245, 249);
        pnlNoticeCard.Padding = new Padding(12);
        pnlNoticeCard.Margin = new Padding(0, 10, 0, 10);
        pnlNoticeCard.Controls.Add(lblNotice);

        // lblNotice
        lblNotice.Dock = DockStyle.Top;
        lblNotice.AutoSize = true;
        lblNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        lblNotice.ForeColor = Color.FromArgb(71, 85, 105);
        lblNotice.Text = "Lưu ý:";
        lblNotice.UseMnemonic = false;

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
        AcceptButton = btnConfirm;
        CancelButton = btnCancelAction;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(720, 600);
        Controls.AddRange(new Control[] { pnlBody, pnlFooter, pnlHeader });
        MinimumSize = new Size(640, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xác nhận thao tác chế bản";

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
        tblMeta.ResumeLayout(false);
        tblMeta.PerformLayout();
        pnlDetailText.ResumeLayout(false);
        pnlDetailText.PerformLayout();
        pnlWarningCard.ResumeLayout(false);
        pnlWarningCard.PerformLayout();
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
    private Label lblBasisInfo;

    private Panel pnlActionCard;
    private Label lblActionCardTitle;
    private TableLayoutPanel tblMeta;
    private Label lblMeta1Title;
    private Label lblMeta1Value;
    private Label lblMeta2Title;
    private Label lblMeta2Value;

    private Panel pnlDetailText;
    private Label lblDetailTitle;
    private TextBox txtDetail;

    private Panel pnlWarningCard;
    private Label lblWarning;

    private Panel pnlNoticeCard;
    private Label lblNotice;

    private Panel pnlFooter;
    private FlowLayoutPanel flpButtons;
    private Button btnConfirm;
    private Button btnCancelAction;
}
