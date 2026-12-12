using System.Drawing;

using System.Windows.Forms;

using QL_TapChi_WinForms.UI.Components;



namespace QL_TapChi_WinForms.UI.Forms

{

    partial class FrmGiaHanPhanBienDialog

    {

        private System.ComponentModel.IContainer components = null!;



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

            this.pnlHeader = new System.Windows.Forms.Panel();

            this.lblTitle = new System.Windows.Forms.Label();

            this.lblSub = new System.Windows.Forms.Label();

            this.pnlCard = new System.Windows.Forms.Panel();

            this.lblArticleInfo = new System.Windows.Forms.Label();

            this.lblReviewerInfo = new System.Windows.Forms.Label();

            this.lblCurrentDeadline = new System.Windows.Forms.Label();

            this.lblQuickChoice = new System.Windows.Forms.Label();

            this.pnlQuickButtons = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel();

            this.btnPlus7 = new QL_TapChi_WinForms.UI.Components.ModernButton();

            this.btnPlus15 = new QL_TapChi_WinForms.UI.Components.ModernButton();

            this.btnPlus30 = new QL_TapChi_WinForms.UI.Components.ModernButton();

            this.lblNewDeadline = new System.Windows.Forms.Label();

            this.dtpNewDeadline = new System.Windows.Forms.DateTimePicker();

            this.lblDaysAdded = new System.Windows.Forms.Label();

            this.lblReason = new System.Windows.Forms.Label();

            this.txtReason = new System.Windows.Forms.TextBox();

            this.pnlFooter = new System.Windows.Forms.Panel();

            this.btnCancel = new QL_TapChi_WinForms.UI.Components.ModernButton();

            this.btnConfirm = new QL_TapChi_WinForms.UI.Components.ModernButton();

            this.pnlHeader.SuspendLayout();

            this.pnlCard.SuspendLayout();

            this.pnlQuickButtons.SuspendLayout();

            this.pnlFooter.SuspendLayout();

            this.SuspendLayout();

            // 

            // pnlHeader

            // 

            this.pnlHeader.BackColor = System.Drawing.Color.White;

            this.pnlHeader.Controls.Add(this.lblTitle);

            this.pnlHeader.Controls.Add(this.lblSub);

            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;

            this.pnlHeader.Location = new System.Drawing.Point(0, 0);

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);

            this.pnlHeader.Size = new System.Drawing.Size(620, 70);

            this.pnlHeader.TabIndex = 0;

            // 

            // lblTitle

            // 

            this.lblTitle.AutoSize = true;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.lblTitle.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            this.lblTitle.Location = new System.Drawing.Point(20, 12);

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Size = new System.Drawing.Size(370, 20);

            this.lblTitle.TabIndex = 0;

            this.lblTitle.Text = "GIA HẠN THỜI GIAN THẨM ĐỊNH BẢN THẢO";

            // 

            // lblSub

            // 

            this.lblSub.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 

            | System.Windows.Forms.AnchorStyles.Right)));

            this.lblSub.AutoEllipsis = true;

            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.lblSub.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            this.lblSub.Location = new System.Drawing.Point(20, 36);

            this.lblSub.Name = "lblSub";

            this.lblSub.Size = new System.Drawing.Size(580, 26);

            this.lblSub.TabIndex = 1;

            this.lblSub.Text = "";
            lblSub.Visible = false;

            // 

            // pnlCard

            // 

            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));

            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlCard.Controls.Add(this.lblArticleInfo);

            this.pnlCard.Controls.Add(this.lblReviewerInfo);

            this.pnlCard.Controls.Add(this.lblCurrentDeadline);

            this.pnlCard.Location = new System.Drawing.Point(24, 84);

            this.pnlCard.Name = "pnlCard";

            this.pnlCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);

            this.pnlCard.Size = new System.Drawing.Size(572, 90);

            this.pnlCard.TabIndex = 1;

            // 

            // lblArticleInfo

            // 

            this.lblArticleInfo.AutoEllipsis = true;

            this.lblArticleInfo.Dock = System.Windows.Forms.DockStyle.Top;

            this.lblArticleInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.lblArticleInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));

            this.lblArticleInfo.Location = new System.Drawing.Point(16, 12);

            this.lblArticleInfo.Name = "lblArticleInfo";

            this.lblArticleInfo.Size = new System.Drawing.Size(538, 22);

            this.lblArticleInfo.TabIndex = 0;

            this.lblArticleInfo.Text = "Bản thảo: JST-0000 - Tiêu đề bản thảo";

            // 

            // lblReviewerInfo

            // 

            this.lblReviewerInfo.AutoEllipsis = true;

            this.lblReviewerInfo.Dock = System.Windows.Forms.DockStyle.Top;

            this.lblReviewerInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.lblReviewerInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));

            this.lblReviewerInfo.Location = new System.Drawing.Point(16, 34);

            this.lblReviewerInfo.Name = "lblReviewerInfo";

            this.lblReviewerInfo.Size = new System.Drawing.Size(538, 22);

            this.lblReviewerInfo.TabIndex = 1;

            this.lblReviewerInfo.Text = "Chuyên gia: Phó giáo sư, Tiến sĩ Nguyễn Văn A • Vòng thẩm định: Vòng 1";

            // 

            // lblCurrentDeadline

            // 

            this.lblCurrentDeadline.AutoEllipsis = true;

            this.lblCurrentDeadline.Dock = System.Windows.Forms.DockStyle.Top;

            this.lblCurrentDeadline.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.lblCurrentDeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));

            this.lblCurrentDeadline.Location = new System.Drawing.Point(16, 56);

            this.lblCurrentDeadline.Name = "lblCurrentDeadline";

            this.lblCurrentDeadline.Size = new System.Drawing.Size(538, 22);

            this.lblCurrentDeadline.TabIndex = 2;

            this.lblCurrentDeadline.Text = "Hạn nộp hiện tại: 15/10/2026 (Còn 3 ngày)";

            // 

            // lblQuickChoice

            // 

            this.lblQuickChoice.AutoSize = true;

            this.lblQuickChoice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.lblQuickChoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));

            this.lblQuickChoice.Location = new System.Drawing.Point(24, 188);

            this.lblQuickChoice.Name = "lblQuickChoice";

            this.lblQuickChoice.Size = new System.Drawing.Size(200, 22);

            this.lblQuickChoice.TabIndex = 2;

            this.lblQuickChoice.Text = "Chọn nhanh thời gian:";

            // 

            // pnlQuickButtons

            // 

            this.pnlQuickButtons.Controls.Add(this.btnPlus7);

            this.pnlQuickButtons.Controls.Add(this.btnPlus15);

            this.pnlQuickButtons.Controls.Add(this.btnPlus30);

            this.pnlQuickButtons.Location = new System.Drawing.Point(24, 210);

            this.pnlQuickButtons.Name = "pnlQuickButtons";

            this.pnlQuickButtons.Size = new System.Drawing.Size(572, 42);

            this.pnlQuickButtons.TabIndex = 3;

            // 

            // btnPlus7

            // 

            this.btnPlus7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.btnPlus7.Location = new System.Drawing.Point(0, 0);

            this.btnPlus7.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);

            this.btnPlus7.Name = "btnPlus7";

            this.btnPlus7.Size = new System.Drawing.Size(130, 36);

            this.btnPlus7.TabIndex = 0;

            this.btnPlus7.Text = "+7 ngày";

            this.btnPlus7.UseVisualStyleBackColor = true;

            // 

            // btnPlus15

            // 

            this.btnPlus15.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.btnPlus15.Location = new System.Drawing.Point(140, 0);

            this.btnPlus15.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);

            this.btnPlus15.Name = "btnPlus15";

            this.btnPlus15.Size = new System.Drawing.Size(165, 36);

            this.btnPlus15.TabIndex = 1;

            this.btnPlus15.Text = "+15 ngày";

            this.btnPlus15.UseVisualStyleBackColor = true;

            // 

            // btnPlus30

            // 

            this.btnPlus30.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.btnPlus30.Location = new System.Drawing.Point(310, 0);

            this.btnPlus30.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);

            this.btnPlus30.Name = "btnPlus30";

            this.btnPlus30.Size = new System.Drawing.Size(130, 36);

            this.btnPlus30.TabIndex = 2;

            this.btnPlus30.Text = "+30 ngày";

            this.btnPlus30.UseVisualStyleBackColor = true;

            // 

            // lblNewDeadline

            // 

            this.lblNewDeadline.AutoSize = true;

            this.lblNewDeadline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.lblNewDeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));

            this.lblNewDeadline.Location = new System.Drawing.Point(24, 260);

            this.lblNewDeadline.Name = "lblNewDeadline";

            this.lblNewDeadline.Size = new System.Drawing.Size(220, 22);

            this.lblNewDeadline.TabIndex = 4;

            this.lblNewDeadline.Text = "Hạn nộp mới sau gia hạn:";

            // 

            // dtpNewDeadline

            // 

            this.dtpNewDeadline.CustomFormat = "dd/MM/yyyy";

            this.dtpNewDeadline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.dtpNewDeadline.Format = System.Windows.Forms.DateTimePickerFormat.Custom;

            this.dtpNewDeadline.Location = new System.Drawing.Point(24, 282);

            this.dtpNewDeadline.Name = "dtpNewDeadline";

            this.dtpNewDeadline.Size = new System.Drawing.Size(200, 25);

            this.dtpNewDeadline.TabIndex = 5;

            // 

            // lblDaysAdded

            // 

            this.lblDaysAdded.AutoSize = true;

            this.lblDaysAdded.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.lblDaysAdded.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            this.lblDaysAdded.Location = new System.Drawing.Point(234, 287);

            this.lblDaysAdded.Name = "lblDaysAdded";

            this.lblDaysAdded.Size = new System.Drawing.Size(220, 22);

            this.lblDaysAdded.TabIndex = 6;

            this.lblDaysAdded.Text = string.Empty;

            // 

            // lblReason

            // 

            this.lblReason.AutoSize = true;

            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));

            this.lblReason.Location = new System.Drawing.Point(24, 324);

            this.lblReason.Name = "lblReason";

            this.lblReason.Size = new System.Drawing.Size(220, 22);

            this.lblReason.TabIndex = 7;

            this.lblReason.Text = "Lý do / Ghi chú gia hạn:";

            // 

            // txtReason

            // 

            this.txtReason.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.txtReason.Location = new System.Drawing.Point(24, 346);

            this.txtReason.Multiline = true;

            this.txtReason.Name = "txtReason";

            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.txtReason.Size = new System.Drawing.Size(572, 68);

            this.txtReason.TabIndex = 8;

            // 

            // pnlFooter

            // 

            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));

            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlFooter.Controls.Add(this.btnCancel);

            this.pnlFooter.Controls.Add(this.btnConfirm);

            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;

            this.pnlFooter.Location = new System.Drawing.Point(0, 432);

            this.pnlFooter.Name = "pnlFooter";

            this.pnlFooter.Size = new System.Drawing.Size(620, 60);

            this.pnlFooter.TabIndex = 9;

            // 

            // btnCancel

            // 

            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));

            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.btnCancel.Location = new System.Drawing.Point(388, 11);

            this.btnCancel.Name = "btnCancel";

            this.btnCancel.Size = new System.Drawing.Size(110, 36);

            this.btnCancel.TabIndex = 0;

            this.btnCancel.Text = "Hủy bỏ";

            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            btnCancel.NormalColor = System.Drawing.Color.White;

            btnCancel.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);

            btnCancel.PressedColor = System.Drawing.Color.FromArgb(226, 232, 240);

            btnCancel.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);

            btnCancel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);

            this.btnCancel.UseVisualStyleBackColor = true;

            // 

            // btnConfirm

            // 

            this.btnConfirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));

            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            this.btnConfirm.Location = new System.Drawing.Point(492, 11);

            this.btnConfirm.Name = "btnConfirm";

            this.btnConfirm.Size = new System.Drawing.Size(125, 36);

            this.btnConfirm.TabIndex = 1;

            this.btnConfirm.Text = "Lưu gia hạn";

            this.btnConfirm.UseVisualStyleBackColor = true;

            // 

            // FrmGiaHanPhanBienDialog

            // 

            this.AcceptButton = this.btnConfirm;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor = System.Drawing.Color.White;

            this.CancelButton = this.btnCancel;

            this.ClientSize = new System.Drawing.Size(840, 760);

            this.Controls.Add(this.pnlFooter);

            this.Controls.Add(this.txtReason);

            this.Controls.Add(this.lblReason);

            this.Controls.Add(this.lblDaysAdded);

            this.Controls.Add(this.dtpNewDeadline);

            this.Controls.Add(this.lblNewDeadline);

            this.Controls.Add(this.pnlQuickButtons);

            this.Controls.Add(this.lblQuickChoice);

            this.Controls.Add(this.pnlCard);

            this.Controls.Add(this.pnlHeader);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.Name = "FrmGiaHanPhanBienDialog";

            this.ShowIcon = false;

            this.ShowInTaskbar = false;

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text = "Gia hạn thời gian thẩm định · JST HUIT";

            this.pnlHeader.ResumeLayout(false);

            this.pnlHeader.PerformLayout();

            this.pnlCard.ResumeLayout(false);

            this.pnlQuickButtons.ResumeLayout(false);

            this.pnlFooter.ResumeLayout(false);

            this.ResumeLayout(false);

            this.PerformLayout();



        }



        #endregion



        private Panel pnlHeader;

        private Label lblTitle;

        private Label lblSub;

        private Panel pnlCard;

        private Label lblArticleInfo;

        private Label lblReviewerInfo;

        private Label lblCurrentDeadline;

        private Label lblQuickChoice;

        private FlowLayoutPanel pnlQuickButtons;

        private ModernButton btnPlus7;

        private ModernButton btnPlus15;

        private ModernButton btnPlus30;

        private Label lblNewDeadline;

        private DateTimePicker dtpNewDeadline;

        private Label lblDaysAdded;

        private Label lblReason;

        private TextBox txtReason;

        private Panel pnlFooter;

        private ModernButton btnCancel;

        private ModernButton btnConfirm;

    }

}

