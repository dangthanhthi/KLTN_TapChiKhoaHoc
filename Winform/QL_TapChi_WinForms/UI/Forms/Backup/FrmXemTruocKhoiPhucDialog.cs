using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmXemTruocKhoiPhucDialog : Form
    {
        private readonly FullRestoreOutcome _preview;

        public FrmXemTruocKhoiPhucDialog(FullRestoreOutcome preview)
        {
            _preview = preview ?? throw new ArgumentNullException(nameof(preview));
            InitializeComponent();
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

            SetupStyles();
            PopulateData();
        }

        private void SetupStyles()
        {
            Font = UITheme.FontBody;
            UITheme.ApplyPrimaryButton(btnProceed);
            UITheme.ApplySecondaryButton(btnCancel);
            UITheme.ApplyModernGridStyle(dgvTables);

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

            pnlMeta.Paint += (_, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlMeta.Width - 1, pnlMeta.Height - 1);
            };

            pnlScope.Paint += (_, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlScope.Width - 1, pnlScope.Height - 1);
            };
        }

        private void PopulateData()
        {
            string created = _preview.CreatedUtc?.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss") ?? "Không rõ";
            lblTime.Text = $"Thời điểm tạo bản sao lưu: {created}";
            lblSourceDb.Text = $"CSDL nguồn: {_preview.SourceDatabase}";
            lblTotals.Text = $"Tổng hợp thay đổi: Thêm {_preview.TotalInserted} | Cập nhật {_preview.TotalUpdated} | Xóa {_preview.TotalDeleted} | Giữ nguyên {_preview.Tables.Sum(t => t.Unchanged)}";

            dgvTables.Rows.Clear();
            foreach (var t in _preview.Tables.OrderBy(t => t.Table))
            {
                int rowIndex = dgvTables.Rows.Add(t.Table, t.InFile, t.Inserted, t.Updated, t.Deleted, t.Unchanged);
                var row = dgvTables.Rows[rowIndex];
                if (t.Deleted > 0)
                {
                    row.Cells[4].Style.ForeColor = Color.FromArgb(220, 38, 38);
                    row.Cells[4].Style.Font = UITheme.FontBodyBold;
                }
                if (t.Updated > 0)
                {
                    row.Cells[3].Style.ForeColor = Color.FromArgb(2, 132, 199);
                    row.Cells[3].Style.Font = UITheme.FontBodyBold;
                }
                if (t.Inserted > 0)
                {
                    row.Cells[2].Style.ForeColor = Color.FromArgb(22, 163, 74);
                    row.Cells[2].Style.Font = UITheme.FontBodyBold;
                }
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            btnCancel.Focus();
        }

        private void BtnProceed_Click(object? sender, EventArgs e)
        {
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