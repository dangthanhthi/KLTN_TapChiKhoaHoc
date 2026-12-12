using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmXacNhanKhoiPhucDialog : Form
    {
        private const string ChallengeWord = "KHÔI PHỤC TOÀN BỘ";
        private string requiredChallenge = ChallengeWord;

        public FrmXacNhanKhoiPhucDialog()
        {
            InitializeComponent();
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

            SetupStyles();
        }

        public FrmXacNhanKhoiPhucDialog(string challenge, string description) : this()
        {
            requiredChallenge = challenge;
            lblKeyword.Text = challenge;
            lblWarningBody.Text = description;
            lblSnapshotInfo.Text = "Nhập đúng database đích để xác nhận khôi phục BAK.";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F,96F);
            ClientSize = new Size(820,680);
            Font = new Font("Segoe UI",13F);
            lblTitle.Font = new Font("Segoe UI",19F,FontStyle.Bold);
            lblSub.AutoSize=false;lblSub.SetBounds(24,52,760,52);lblSub.Font=Font;
            pnlHeader.Height=112;pnlFooter.Height=76;pnlWarningBox.Height=240;
            lblWarningBody.Font=Font;lblWarningHeader.Font=Font;
            lblChallengePrompt.Font=Font;lblKeyword.Font=new Font("Segoe UI",15F,FontStyle.Bold);
            txtChallenge.Font=Font;txtChallenge.SetBounds(80,86,610,38);
            lblSnapshotInfo.Font=Font;lblSnapshotInfo.Height=50;
            btnCancel.Font=btnConfirm.Font=Font;btnCancel.SetBounds(330,14,180,46);btnConfirm.SetBounds(525,14,270,46);
        }

        private void SetupStyles()
        {
            Font = UITheme.FontBody;
            UITheme.ApplySecondaryButton(btnCancel);

            btnConfirm.NormalColor = Color.FromArgb(203, 213, 225);
            btnConfirm.BorderColor = Color.Transparent;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.UseConfiguredColors = true;
            btnConfirm.Enabled = false;

            pnlFooter.Paint += (_, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawLine(p, 0, 0, pnlFooter.Width, 0);
            };

            pnlHeader.Paint += (_, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            pnlWarningBox.Paint += (_, e) =>
            {
                using var p = new Pen(Color.FromArgb(254, 202, 202));
                e.Graphics.DrawRectangle(p, 0, 0, pnlWarningBox.Width - 1, pnlWarningBox.Height - 1);
            };

            pnlChallenge.Paint += (_, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlChallenge.Width - 1, pnlChallenge.Height - 1);
            };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            btnCancel.Focus();
        }

        private void TxtChallenge_TextChanged(object? sender, EventArgs e)
        {
            bool match = string.Equals(txtChallenge.Text.Trim(), requiredChallenge, requiredChallenge==ChallengeWord?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal);
            btnConfirm.Enabled = match;
            if (match)
            {
                btnConfirm.NormalColor = Color.FromArgb(220, 38, 38);
                btnConfirm.HoverColor = Color.FromArgb(185, 28, 28);
                btnConfirm.PressedColor = Color.FromArgb(153, 27, 27);
            }
            else
            {
                btnConfirm.NormalColor = Color.FromArgb(203, 213, 225);
                btnConfirm.HoverColor = Color.FromArgb(203, 213, 225);
            }
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(txtChallenge.Text.Trim(), requiredChallenge, requiredChallenge==ChallengeWord?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal))
            {
                MessageBox.Show(this, "Vui lòng nhập đúng cụm từ xác nhận để thực hiện.", "Xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
