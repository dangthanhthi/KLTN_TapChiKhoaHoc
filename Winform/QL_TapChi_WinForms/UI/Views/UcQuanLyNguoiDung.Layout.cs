using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcQuanLyNguoiDung
    {
        private bool _advancedFiltersExpanded = false;

        private int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

        private static void ApplyPrimaryStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(29, 161, 242);
            btn.HoverColor = Color.FromArgb(13, 141, 220);
            btn.PressedColor = Color.FromArgb(10, 116, 183);
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = UITheme.FontBodyBold;
        }

        private static void ApplySecondaryStyle(ModernButton btn)
        {
            UITheme.ApplySecondaryButton(btn);
            btn.UseConfiguredColors = false;
            btn.Font = UITheme.FontBody;
        }

        private static void ApplyDangerStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(254, 242, 242);
            btn.ForeColor = Color.FromArgb(220, 38, 38);
            btn.BorderColor = Color.FromArgb(254, 202, 202);
            btn.HoverColor = Color.FromArgb(254, 226, 226);
            btn.PressedColor = Color.FromArgb(254, 202, 202);
            btn.Font = UITheme.FontBody;
        }

        internal void ConfigureLayout()
        {
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblRole.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatus.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSelectionStatus.Font = new Font("Segoe UI", 13F, FontStyle.Regular);

            txtSearch.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            cboRole.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            cboStatus.Font = new Font("Segoe UI", 13F, FontStyle.Regular);

            ApplyPrimaryStyle(btnAdd);
            ApplySecondaryStyle(btnRefresh);
            ApplySecondaryStyle(btnToggleFilters);
            ApplySecondaryStyle(btnResetFilter);
            ApplyPrimaryStyle(btnEdit);
            ApplySecondaryStyle(btnResetPassword);
            ApplySecondaryStyle(btnToggle);
            ApplyDangerStyle(btnDelete);

            pnlAdvancedFilters.Visible = _advancedFiltersExpanded;

            foreach (var b in new[] { btnAdd, btnRefresh, btnToggleFilters, btnResetFilter, btnEdit, btnResetPassword, btnToggle, btnDelete })
            {
                b.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            }

            // Grid styling
            UITheme.ApplyModernGridStyle(dgvUsers, enableContentSizing: false);
            dgvUsers.ReadOnly = true;
            dgvUsers.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvUsers.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dgvUsers.RowTemplate.Height = Px(78);
            dgvUsers.RowTemplate.MinimumHeight = Px(72);
            dgvUsers.ColumnHeadersHeight = Px(46);
            GridHeaderWrapping.Apply(dgvUsers);
            dgvUsers.CellPainting += DgvUsers_CellPainting;
            dgvUsers.CellToolTipTextNeeded += DgvUsers_CellToolTipTextNeeded;
            dgvUsers.ShowCellToolTips = true;

            EditorialLayout.ShowEmptyState(dgvUsers, () => UserEmptyMessage);

            SetupGridColumns();
            SetupUserContextMenu();




            UpdateFilterToggleState();
            UpdateSelectedUserActionState();
        }

        private void SetupGridColumns()
        {
            if(dgvUsers.Columns.Count==8)
            {
                dgvUsers.Columns["HoTen"].HeaderText=LanguageService.CurrentLanguage=="vi"?"Tài khoản / Tên đăng nhập":"Account / Username";
                dgvUsers.Columns["VaiTro"].HeaderText=LanguageService.CurrentLanguage=="vi"?"Vai trò":"Roles";
                dgvUsers.Columns["TrangThai"].HeaderText=LanguageService.CurrentLanguage=="vi"?"Trạng thái":"Status";
                return;
            }
            dgvUsers.Columns.Clear();

            // 1. STT (Hidden)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Number" : "Số thứ tự",
                Visible = false
            });

            // 2. TenDangNhap (Hidden - rendered under HoTen)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenDangNhap",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Username" : "Tên đăng nhập",
                Visible = false
            });

            // 3. HoTen (Visible - Full Name 13pt + username/ID 12pt regular)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoTen",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Account / Username" : "Tài khoản / Tên đăng nhập",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30f,
                MinimumWidth = Px(210),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            // 4. VaiTro (Visible - Multi-role translated individually)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VaiTro",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Roles" : "Vai trò",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 22f,
                MinimumWidth = Px(160),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            // 5. HocVi (Hidden - presented in tooltip & edit dialog)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HocVi",
                HeaderText = LanguageService.Get("Col_Degree"),
                Visible = false
            });

            // 6. Email (Visible - Full email)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = LanguageService.Get("Col_Email"),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 32f,
                MinimumWidth = Px(220),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            // 7. DonVi (Hidden - presented in tooltip & edit dialog)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonVi",
                HeaderText = LanguageService.Get("Col_Affiliation"),
                Visible = false
            });

            // 8. TrangThai (Visible - Status with same left alignment)
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = LanguageService.Get("Col_Status"),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16f,
                MinimumWidth = Px(130),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    WrapMode = DataGridViewTriState.False
                }
            });

            GridTextAlignment.Set(dgvUsers, DataGridViewContentAlignment.MiddleLeft, "HoTen", "VaiTro", "Email", "TrangThai");
            GridTextAlignment.AlignHeaderTo(dgvUsers, 10, "HoTen", "VaiTro", "Email", "TrangThai");
        }

        private void DgvUsers_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (e.RowIndex >= dgvUsers.Rows.Count) return;
            if (dgvUsers.Rows[e.RowIndex].Tag is not NguoiDung u) return;

            var col = dgvUsers.Columns[e.ColumnIndex];
            if (col == null || !col.Visible) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            Color primaryColor = UITheme.TextPrimary;
            Color secondaryColor = UITheme.TextSecondary;

            int padL = Px(10);
            int padR = Px(10);
            int padT = Px(5);
            int padB = Px(5);

            var contentRect = new Rectangle(
                e.CellBounds.Left + padL,
                e.CellBounds.Top + padT,
                Math.Max(1, e.CellBounds.Width - padL - padR),
                Math.Max(1, e.CellBounds.Height - padT - padB)
            );

            if (col.Name == "HoTen")
            {
                using var fontTitle = new Font("Segoe UI", 13F, FontStyle.Regular);
                using var fontMeta = new Font("Segoe UI", 12F, FontStyle.Regular);

                string meta = string.IsNullOrWhiteSpace(u.TenDangNhap) ? $"#{u.MaNguoiDung}" : $"{u.TenDangNhap} · #{u.MaNguoiDung}";
                int metaH = TextRenderer.MeasureText(meta, fontMeta, new Size(contentRect.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                int gap = Px(2);
                var titleRect = new Rectangle(contentRect.Left, contentRect.Top, contentRect.Width, Math.Max(1, contentRect.Height - metaH - gap));
                var metaRect = new Rectangle(contentRect.Left, contentRect.Bottom - metaH, contentRect.Width, metaH);

                string titleText = u.HoTen ?? string.Empty;
                string username = !string.IsNullOrWhiteSpace(u.TenDangNhap)
                    ? u.TenDangNhap
                    : "—";
                string metaText = string.IsNullOrWhiteSpace(u.TenDangNhap) ? $"#{u.MaNguoiDung}" : $"{username} · #{u.MaNguoiDung}";

                TextRenderer.DrawText(e.Graphics, titleText, fontTitle, titleRect, primaryColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

                TextRenderer.DrawText(e.Graphics, metaText, fontMeta, metaRect, secondaryColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "VaiTro")
            {
                using var fontBody = new Font("Segoe UI", 13F, FontStyle.Regular);
                string rolesDisplay = u.DanhSachVaiTro != null && u.DanhSachVaiTro.Count > 0
                    ? string.Join(", ", u.DanhSachVaiTro.Select(r => LanguageService.TranslateRole(r)))
                    : (LanguageService.CurrentLanguage == "en" ? "No roles" : "Chưa phân quyền");

                Color roleColor = primaryColor;

                TextRenderer.DrawText(e.Graphics, rolesDisplay, fontBody, contentRect, roleColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "Email")
            {
                using var fontBody = new Font("Segoe UI", 13F, FontStyle.Regular);
                string emailText = u.Email ?? string.Empty;

                TextRenderer.DrawText(e.Graphics, emailText, fontBody, contentRect, primaryColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "TrangThai")
            {
                using var fontStatus = new Font("Segoe UI", 13F, FontStyle.Regular);
                bool isActive = u.TrangThai;
                string statusText = isActive
                    ? (LanguageService.CurrentLanguage == "en" ? "Active" : "Hoạt động")
                    : (LanguageService.CurrentLanguage == "en" ? "Locked" : "Đã khóa");

                TextRenderer.DrawText(e.Graphics, statusText, fontStatus, contentRect, UITheme.TextPrimary,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
        }

        private void DgvUsers_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvUsers.Rows.Count) return;
            if (dgvUsers.Rows[e.RowIndex].Tag is not NguoiDung u) return;

            bool isEn = LanguageService.CurrentLanguage == "en";
            var sb = new System.Text.StringBuilder();

            string degreeRank = !string.IsNullOrWhiteSpace(u.HocHam) && !string.IsNullOrWhiteSpace(u.HocVi)
                ? $"{u.HocHam}, {u.HocVi}"
                : (!string.IsNullOrWhiteSpace(u.HocVi) ? u.HocVi : (!string.IsNullOrWhiteSpace(u.HocHam) ? u.HocHam : "—"));

            string lblAccount = isEn ? "Account" : "Tài khoản";
            string lblUsername = isEn ? "Username" : "Tên đăng nhập";
            string lblEmail = isEn ? "Email" : "Email";
            string lblDegree = isEn ? "Degree/Rank" : "Học vị/Học hàm";
            string lblAffiliation = isEn ? "Affiliation" : "Đơn vị";
            string lblRoles = isEn ? "Roles" : "Vai trò";
            string lblStatus = isEn ? "Status" : "Trạng thái";
            string lblCreated = isEn ? "Created at" : "Ngày tạo";

            sb.AppendLine($"[{lblAccount}] {u.HoTen} (ID: #{u.MaNguoiDung})");
            sb.AppendLine($"{lblUsername}: {(u.TenDangNhap ?? "—")}");
            sb.AppendLine($"{lblEmail}: {u.Email}");
            if (!string.IsNullOrWhiteSpace(degreeRank) && degreeRank != "—")
                sb.AppendLine($"{lblDegree}: {degreeRank}");
            if (!string.IsNullOrWhiteSpace(u.DonVi))
                sb.AppendLine($"{lblAffiliation}: {u.DonVi}");
            if (!string.IsNullOrWhiteSpace(u.MaORCID))
                sb.AppendLine($"ORCID: {u.MaORCID}");

            string allRoles = u.DanhSachVaiTro != null && u.DanhSachVaiTro.Count > 0
                ? string.Join(", ", u.DanhSachVaiTro.Select(r => LanguageService.TranslateRole(r)))
                : (isEn ? "No roles" : "Chưa phân quyền");
            sb.AppendLine($"{lblRoles}: {allRoles}");

            string statusText = u.TrangThai ? (isEn ? "Active" : "Đang hoạt động") : (isEn ? "Locked" : "Đã khóa");
            sb.AppendLine($"{lblStatus}: {statusText}");
            sb.AppendLine($"{lblCreated}: {u.NgayTao:dd/MM/yyyy HH:mm}");

            e.ToolTipText = sb.ToString().TrimEnd();
        }

        private void SetupUserContextMenu()
        {
            var cms = new QL_TapChi_WinForms.UI.Components.JournalContextMenu();
            cms.Opening += (s, e) =>
            {
                cms.Items.Clear();
                if (_isDeletingUser || !CanUseSelectedUser || dgvUsers.CurrentRow?.Tag is not NguoiDung u)
                {
                    e.Cancel = true;
                    return;
                }

                e.Cancel = false;
                bool isEn = LanguageService.CurrentLanguage == "en";
                bool isSelf = AuthService.CurrentUser != null &&
                    (u.MaNguoiDung == AuthService.CurrentUser.MaNguoiDung ||
                     (!string.IsNullOrWhiteSpace(AuthService.CurrentUser.Email) &&
                      string.Equals(AuthService.CurrentUser.Email, u.Email, StringComparison.OrdinalIgnoreCase)));

                cms.Items.Add(isEn ? "Account & Roles" : "Thông tin và Phân quyền", null, BtnEdit_Click);
                if(!isSelf) cms.Items.Add(isEn?"Reset password":"Đặt lại mật khẩu",null,BtnResetPassword_Click);

                var toggleItem = new ToolStripMenuItem(
                    u.TrangThai ? (isEn ? "Lock account" : "Khóa tài khoản") : (isEn ? "Unlock account" : "Mở khóa tài khoản"),
                    null,
                    BtnToggle_Click
                );
                if (u.TrangThai && isSelf)
                {
                    toggleItem.Enabled = false;
                }
                cms.Items.Add(toggleItem);

                if (AuthService.IsActingAsAdmin())
                {
                    var deleteItem = new ToolStripMenuItem(
                        isEn ? "Delete account" : "Xóa tài khoản",
                        null,
                        BtnDelete_Click
                    ) { Enabled = !isSelf && !_isDeletingUser };
                    cms.Items.Add(deleteItem);
                }

                cms.Items.Add(new ToolStripSeparator());
                cms.Items.Add(isEn ? "Export list to CSV / Excel" : "Xuất danh sách ra Excel / CSV", null,
                    (s2, e2) => DataExportHelper.ExportToCsv(dgvUsers, "JST_DanhSachNguoiDung", "DANH SÁCH TÀI KHOẢN NGƯỜI DÙNG - TÒA SOẠN JST"));
            };

            dgvUsers.ContextMenuStrip = cms;
        }

        private void ToggleAdvancedFilters()
        {
            if (_advancedFiltersExpanded) { ResetFilters(); return; }
            _advancedFiltersExpanded = true;
            pnlAdvancedFilters.Visible = _advancedFiltersExpanded;
            UpdateFilterToggleState();
            ArrangeReceivedUsers();
        }

        private void ResetFilters()
        {
            _advancedFiltersExpanded=false; pnlAdvancedFilters.Visible=false;
            txtSearch.Text = string.Empty;
            if (cboRole.Items.Count > 0) cboRole.SelectedIndex = 0;
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
            RenderUsers(_selectedUserId);
            UpdateFilterToggleState();
        }

        private void UpdateFilterToggleState()
        {
            int activeFilters = 0;
            if (cboRole.SelectedIndex > 0) activeFilters++;
            if (cboStatus.SelectedIndex > 0) activeFilters++;

            bool isEn = LanguageService.CurrentLanguage == "en";
            FilterButtonStyle.ApplyToggle(btnToggleFilters,_advancedFiltersExpanded);
            btnResetFilter.Visible=false;
            btnResetFilter.Enabled=false;
            ArrangeReceivedUsers();
        }

        private void UpdateSelectedUserActionState() => UpdateReceivedUserActions();

        private int CalculateUserRowHeight(DataGridViewRow row, NguoiDung u)
        {
            int hoTenColWidth = dgvUsers.Columns["HoTen"]?.Width ?? Px(240);
            int vaiTroColWidth = dgvUsers.Columns["VaiTro"]?.Width ?? Px(200);

            using var g = dgvUsers.CreateGraphics();
            using var fontTitle = new Font("Segoe UI", 13F, FontStyle.Regular);
            using var fontMeta = new Font("Segoe UI", 12F, FontStyle.Regular);
            using var fontBody = new Font("Segoe UI", 13F, FontStyle.Regular);

            int titleH = TextRenderer.MeasureText(g, u.HoTen ?? "", fontTitle, new Size(Math.Max(100, hoTenColWidth - Px(20)), 0), TextFormatFlags.WordBreak).Height;
            int metaH = TextRenderer.MeasureText(g, $"@{u.TenDangNhap} #{u.MaNguoiDung}", fontMeta, new Size(Math.Max(100, hoTenColWidth - Px(20)), 0), TextFormatFlags.WordBreak).Height;
            int colHoTenH = titleH + metaH + Px(14);

            string rolesDisplay = u.DanhSachVaiTro != null && u.DanhSachVaiTro.Count > 0
                ? string.Join(", ", u.DanhSachVaiTro.Select(r => LanguageService.TranslateRole(r)))
                : "Chưa phân quyền";
            int rolesH = TextRenderer.MeasureText(g, rolesDisplay, fontBody, new Size(Math.Max(100, vaiTroColWidth - Px(20)), 0), TextFormatFlags.WordBreak).Height + Px(16);

            int emailH = TextRenderer.MeasureText(g, u.Email ?? "", fontBody, new Size(Math.Max(100, (dgvUsers.Columns["Email"]?.Width ?? Px(220)) - Px(20)), 0), TextFormatFlags.WordBreak).Height + Px(16);
            int calculatedH = Math.Max(Math.Max(colHoTenH, rolesH), emailH);
            return Math.Max(calculatedH, Px(72));
        }
    }
}
