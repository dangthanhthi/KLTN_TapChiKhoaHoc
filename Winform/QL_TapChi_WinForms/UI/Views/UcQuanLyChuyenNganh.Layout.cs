using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcQuanLyChuyenNganh
    {
        private int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

        private static void ApplyPrimaryStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = ButtonPalette.Primary;
            btn.HoverColor = ButtonPalette.PrimaryHover;
            btn.PressedColor = ButtonPalette.PrimaryPressed;
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = UITheme.FontBodyBold;
        }

        private static void ApplySecondaryStyle(ModernButton btn)
        {
            UITheme.ApplySecondaryButton(btn);
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.White;
            btn.HoverColor = Color.FromArgb(248, 250, 252);
            btn.PressedColor = Color.FromArgb(226, 232, 240);
            btn.BorderColor = Color.FromArgb(203, 213, 225);
            btn.ForeColor = Color.FromArgb(71, 85, 105);
            btn.Font = UITheme.FontBody;
        }

        private static void ApplyDangerStyle(ModernButton btn)
        {
            UITheme.ApplyDangerButton(btn);
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(220, 38, 38);
            btn.HoverColor = Color.FromArgb(185, 28, 28);
            btn.PressedColor = Color.FromArgb(153, 27, 27);
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = UITheme.FontBody;
        }

        internal void ConfigureLayout()
        {
            lblTitle.Font = UITheme.FontTitle;
            lblFormHeader.Font = UITheme.FontSection;
            lblTen.Font = UITheme.FontBodyBold;
            lblMoTa.Font = UITheme.FontBodyBold;
            lblMaDisplay.Font = UITheme.FontSmall;
            lblNotice.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

            txtTen.Font = UITheme.FontBody;
            txtMoTa.Font = UITheme.FontBody;
            txtSearch.Font = UITheme.FontBody;

            ApplyPrimaryStyle(btnAdd);
            ApplySecondaryStyle(btnRefresh);
            ApplySecondaryStyle(btnResetFilter);
            ApplyPrimaryStyle(btnSave);
            ApplySecondaryStyle(btnCancel);
            ApplyDangerStyle(btnDelete);

            // Setup _badgeReadOnly
            _badgeReadOnly.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            _badgeReadOnly.ForeColor = Color.FromArgb(100, 116, 139);
            _badgeReadOnly.BackColor = Color.Transparent;
            _badgeReadOnly.Padding = new Padding(Px(10), Px(4), Px(10), Px(4));
            _badgeReadOnly.Visible = false;

            if (!pnlTitleRow.Controls.Contains(_badgeReadOnly))
            {
                pnlTitleRow.Controls.Add(_badgeReadOnly);
            }
            pnlTitleRow.Resize += (s, e) => UpdateTitleBadgePosition();

            // Grid styling
            UITheme.ApplyModernGridStyle(dgvCategories, enableContentSizing: false);
            dgvCategories.ReadOnly = true;
            dgvCategories.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvCategories.RowTemplate.Height = Px(68);
            dgvCategories.RowTemplate.MinimumHeight = Px(64);
            dgvCategories.ColumnHeadersHeight = Px(40);
            dgvCategories.CellPainting += DgvCategories_CellPainting;
            dgvCategories.CellToolTipTextNeeded += DgvCategories_CellToolTipTextNeeded;
            dgvCategories.ShowCellToolTips = true;

            EditorialLayout.ShowEmptyState(dgvCategories, () => CategoryEmptyMessage);

            SetupCategoryColumns();
            GridTextAlignment.Set(dgvCategories, DataGridViewContentAlignment.MiddleLeft, "Ten", "SoBaiBao", "MoTa");
            GridTextAlignment.AlignHeaderTo(dgvCategories, 10, "Ten", "SoBaiBao", "MoTa");
            SetupCategoryContextMenu();


            UpdateEditorPanelState();
        }

        private void SetupCategoryColumns()
        {
            if (dgvCategories.Columns.Count == 4)
            {
                dgvCategories.Columns["Ten"].HeaderText=LanguageService.CurrentLanguage=="vi"?"Chuyên ngành / Mã":"Subject area / Code";
                dgvCategories.Columns["SoBaiBao"].HeaderText=LanguageService.CurrentLanguage=="vi"?"Số bài":"Articles";
                dgvCategories.Columns["MoTa"].HeaderText=LanguageService.CurrentLanguage=="vi"?"Mô tả":"Description";
                GridTextAlignment.Set(dgvCategories, DataGridViewContentAlignment.MiddleLeft, "Ten", "SoBaiBao", "MoTa");
                GridTextAlignment.AlignHeaderTo(dgvCategories, 10, "Ten", "SoBaiBao", "MoTa");
                return;
            }
            dgvCategories.Columns.Clear();

            // 1. Ma (Hidden)
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ma",
                HeaderText = LanguageService.Get("Col_Id"),
                Visible = false
            });

            // 2. Ten (Visible - 2 lines: Title + Code)
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ten",
                HeaderText = LanguageService.CurrentLanguage == "vi" ? "Chuyên ngành / Mã" : "Subject Area / Code",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 42f,
                MinimumWidth = 30,
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            // 3. SoBaiBao (Visible - Count left aligned)
            var colCount = new DataGridViewTextBoxColumn
            {
                Name = "SoBaiBao",
                HeaderText = LanguageService.CurrentLanguage == "vi" ? "Số bài" : "Articles",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16f,
                MinimumWidth = 30,
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Font = UITheme.FontBodyBold
                }
            };
            colCount.ToolTipText = LanguageService.CurrentLanguage == "vi"
                ? "Tổng số bài thuộc chuyên ngành này"
                : "Total linked articles in the database";
            dgvCategories.Columns.Add(colCount);

            // 4. MoTa (Visible - Description 1-2 lines)
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MoTa",
                HeaderText = LanguageService.CurrentLanguage == "vi" ? "Mô tả" : "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 42f,
                MinimumWidth = 30,
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });
        }

        private void DgvCategories_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (e.RowIndex >= dgvCategories.Rows.Count) return;
            if (dgvCategories.Rows[e.RowIndex].Tag is not ChuyenNganh cn) return;

            var col = dgvCategories.Columns[e.ColumnIndex];
            if (col == null || !col.Visible) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            Color primaryColor = UITheme.TextPrimary;
            Color secondaryColor = UITheme.TextSecondary;

            int padL = Px(10);
            int padR = Px(10);
            int padT = Px(6);
            int padB = Px(6);

            var contentRect = new Rectangle(
                e.CellBounds.Left + padL,
                e.CellBounds.Top + padT,
                Math.Max(1, e.CellBounds.Width - padL - padR),
                Math.Max(1, e.CellBounds.Height - padT - padB)
            );

            if (col.Name == "Ten")
            {
                using var fontTitle = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontMeta = new Font("Segoe UI", 11F, FontStyle.Regular);

                int metaH = TextRenderer.MeasureText("A", fontMeta).Height;
                int gap = Px(2);
                var titleRect = new Rectangle(contentRect.Left, contentRect.Top, contentRect.Width, Math.Max(1, contentRect.Height - metaH - gap));
                var metaRect = new Rectangle(contentRect.Left, contentRect.Bottom - metaH, contentRect.Width, metaH);

                string titleText = cn.TenChuyenNganh ?? string.Empty;
                string metaText = $"CN-{cn.MaChuyenNganh:D3}";

                TextRenderer.DrawText(e.Graphics, titleText, fontTitle, titleRect, primaryColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                TextRenderer.DrawText(e.Graphics, metaText, fontMeta, metaRect, secondaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "SoBaiBao")
            {
                using var fontCount = new Font("Segoe UI", 11F, FontStyle.Regular);
                string countText = cn.SoBaiBao > 0
                    ? (LanguageService.CurrentLanguage == "vi" ? $"{cn.SoBaiBao} bài" : $"{cn.SoBaiBao} articles")
                    : (LanguageService.CurrentLanguage == "vi" ? "0 bài" : "0");

                TextRenderer.DrawText(e.Graphics, countText, fontCount, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "MoTa")
            {
                using var fontDesc = new Font("Segoe UI", 11F, FontStyle.Regular);
                string descText = string.IsNullOrWhiteSpace(cn.MoTa) ? "—" : cn.MoTa;
                Color textColor = string.IsNullOrWhiteSpace(cn.MoTa) ? UITheme.TextMuted : primaryColor;

                TextRenderer.DrawText(e.Graphics, descText, fontDesc, contentRect, textColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
        }

        private void DgvCategories_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCategories.Rows.Count) return;
            if (dgvCategories.Rows[e.RowIndex].Tag is not ChuyenNganh cn) return;

            bool isEn = LanguageService.CurrentLanguage == "en";
            string code = $"CN-{cn.MaChuyenNganh:D3}";
            string name = cn.TenChuyenNganh;
            string count = isEn ? $"{cn.SoBaiBao} articles linked" : $"{cn.SoBaiBao} bài báo liên kết";
            string desc = string.IsNullOrWhiteSpace(cn.MoTa) ? (isEn ? "No description" : "Không có mô tả") : cn.MoTa;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"[{code}] {name}");
            sb.AppendLine(isEn ? $"Linked articles: {count}" : $"Bài báo liên kết: {count}");
            sb.AppendLine(isEn ? $"Description: {desc}" : $"Mô tả: {desc}");

            e.ToolTipText = sb.ToString().TrimEnd();
        }

        private void SetupCategoryContextMenu()
        {
            var cms = new QL_TapChi_WinForms.UI.Components.JournalContextMenu();
            cms.Opening += (s, e) =>
            {
                cms.Items.Clear();
                if (!CategorySourceCurrent || dgvCategories.CurrentRow is not {Selected:true,Tag:ChuyenNganh cn})
                {
                    e.Cancel = true;
                    return;
                }
                e.Cancel = false;
                bool isVi = LanguageService.CurrentLanguage == "vi";
                bool canEdit = AuthService.IsActingAsEIC();

                if (canEdit)
                {
                    cms.Items.Add(isVi ? "Xem / Chỉnh sửa chuyên ngành" : "View / Edit subject area", null, (s, ev) =>
                    {
                        txtTen.Focus();
                    });

                    if (cn.SoBaiBao == 0 && IsDeleteAllowed)
                    {
                        cms.Items.Add(isVi ? "Xóa chuyên ngành" : "Delete subject area", null, BtnDelete_Click);
                    }
                }


                if (cms.Items.Count > 0) cms.Items.Add(new ToolStripSeparator());
                cms.Items.Add(isVi ? "Xuất danh sách ra Excel / CSV" : "Export to Excel / CSV", null,
                    (s, ev) => DataExportHelper.ExportToCsv(dgvCategories, "JST_DanhSachChuyenNganh", "DANH SÁCH CHUYÊN NGÀNH - TÒA SOẠN JST"));
            };
            dgvCategories.ContextMenuStrip = cms;
        }

        private void UpdateTitleBadgePosition()
        {
            if (_badgeReadOnly != null && lblTitle != null)
            {
                int titleW = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font).Width;
                _badgeReadOnly.Location = new Point(lblTitle.Left + titleW + Px(14), Math.Max(2, (pnlTitleRow.Height - _badgeReadOnly.Height) / 2));
            }
        }

        private void UpdateEditorPanelState()
        {
            bool isVi = LanguageService.CurrentLanguage == "vi";
            bool canEdit = AuthService.IsActingAsEIC();

            if (!canEdit)
            {
                pnlRightEditor.Visible = false;
                splitter.Visible = false;
                pnlGridContainer.Padding = Padding.Empty;
                return;
            }

            pnlRightEditor.Visible = true;
            splitter.Visible = true;
            pnlGridContainer.Padding = new Padding(0, 0, Px(6), 0);

            if (_isCreatingNew)
            {
                pnlEditorEmpty.Visible = false;
                pnlEditorContent.Visible = true;

                lblFormHeader.Text = isVi ? "Thêm chuyên ngành mới" : "New subject area";
                lblMaDisplay.Text = isVi ? "Mã: Tự động tạo" : "Code: Auto-generated";
                btnSave.Text = isVi ? "Thêm" : "Add";
                btnCancel.Text = isVi ? "Hủy" : "Cancel";
                btnCancel.Enabled = true;
                pnlDeleteAction.Visible = false;
                pnlNotice.Visible = false;
            }
            else if (_selectedId > 0 && SelectedCategory is ChuyenNganh cn)
            {
                pnlEditorEmpty.Visible = false;
                pnlEditorContent.Visible = true;

                lblFormHeader.Text = isVi ? "Thông tin chuyên ngành" : "Subject area details";
                lblMaDisplay.Text = isVi ? $"Mã: CN-{cn.MaChuyenNganh:D3}" : $"Code: CN-{cn.MaChuyenNganh:D3}";
                btnSave.Text = isVi ? "Lưu" : "Save";
                btnCancel.Text = isVi ? "Bỏ thay đổi" : "Undo";
                btnCancel.Enabled = HasUnsavedChanges;
                pnlDeleteAction.Visible = true;

                if (cn.SoBaiBao > 0)
                {
                    btnDelete.Enabled = false;
                    pnlNotice.Visible = true;
                    lblNotice.Text = isVi
                        ? $"Lưu ý: Chuyên ngành đang có {cn.SoBaiBao} bài báo liên kết trong hệ thống, không thể xóa."
                        : $"Note: Subject area currently has {cn.SoBaiBao} linked articles in the system and cannot be deleted.";
                    _toolTip.SetToolTip(btnDelete, lblNotice.Text);
                }
                else
                {
                    btnDelete.Enabled = IsDeleteAllowed;
                    pnlNotice.Visible = false;
                    _toolTip.SetToolTip(btnDelete, isVi ? "Xóa chuyên ngành này khỏi hệ thống" : "Delete this subject area");
                }
            }
            else
            {
                pnlEditorEmpty.Visible = true;
                pnlEditorContent.Visible = false;
                lblEmptyNotice.Text = isVi
                    ? "Chọn chuyên ngành để xem thông tin."
                    : "Select a subject area to view details.";
            }
        }
    }
}
