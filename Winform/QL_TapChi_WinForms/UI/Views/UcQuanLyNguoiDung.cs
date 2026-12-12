using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcQuanLyNguoiDung : UserControl
    {
        private int _selectedUserId = 0;
        private bool _isLoadingUsers = false;
        private bool _isUpdatingRoleFilter = false;
        private List<NguoiDung> _allUsersCache = new();
        private readonly ToolTip _toolTip = new();

        public UcQuanLyNguoiDung()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            SetupCustomEvents();
            ConfigureLayout();
            ConfigureReceivedUsers();
            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
            }
        }

        private void SetupCustomEvents()
        {
            pnlToolbar.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            };

            pnlSelectionBar.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlSelectionBar.Width - 1, pnlSelectionBar.Height - 1);
            };

            pnlGrid.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlGrid.Width - 1, pnlGrid.Height - 1);
            };

            txtSearch.TextChanged += (s, e) =>
            {
                RenderUsers(_selectedUserId);
                UpdateFilterToggleState();
            };

            btnToggleFilters.Click += (s, e) => ToggleAdvancedFilters();
            btnResetFilter.Click += (s, e) => ResetFilters();

            cboRole.SelectedIndexChanged += (s, e) =>
            {
                if (!_isUpdatingRoleFilter)
                {
                    RenderUsers(_selectedUserId);
                    UpdateFilterToggleState();
                }
            };

            cboStatus.SelectedIndexChanged += (s, e) =>
            {
                if (!_isUpdatingRoleFilter)
                {
                    RenderUsers(_selectedUserId);
                    UpdateFilterToggleState();
                }
            };

            btnAdd.Click += BtnAdd_Click;
            btnRefresh.Click += (s, e) => LoadUsers();
            btnEdit.Click += BtnEdit_Click;
            btnResetPassword.Click += BtnResetPassword_Click;
            btnToggle.Click += BtnToggle_Click;
            btnDelete.Click += BtnDelete_Click;

            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            dgvUsers.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && !_isDeletingUser) BtnEdit_Click(s, e);
            };
            dgvUsers.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && dgvUsers.CurrentRow != null)
                {
                    e.Handled = e.SuppressKeyPress = true;
                    BtnEdit_Click(s, e);
                }
            };
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (!RecreatingHandle) ReleaseUserSubscriptions();
            base.OnHandleDestroyed(e);
        }

        public void LoadUsers() => _ = LoadUsersAsync();

        private int MeasureUserRowHeight(Graphics g, Font fontTitle, Font fontMeta, Font fontBody, int hoTenColWidth, int vaiTroColWidth, NguoiDung u)
        {
            int titleH = TextRenderer.MeasureText(g, u.HoTen ?? "", fontTitle, new Size(Math.Max(100, hoTenColWidth - Px(20)), 0), TextFormatFlags.WordBreak).Height;
            int metaH = TextRenderer.MeasureText(g, $"@{u.TenDangNhap} #{u.MaNguoiDung}", fontMeta, new Size(Math.Max(100, hoTenColWidth - Px(20)), 0), TextFormatFlags.WordBreak).Height;
            int colHoTenH = titleH + metaH + Px(16);

            string rolesDisplay = u.DanhSachVaiTro != null && u.DanhSachVaiTro.Count > 0
                ? string.Join(", ", u.DanhSachVaiTro.Select(r => LanguageService.TranslateRole(r)))
                : "Chưa phân quyền";
            int rolesH = TextRenderer.MeasureText(g, rolesDisplay, fontBody, new Size(Math.Max(100, vaiTroColWidth - Px(20)), 0), TextFormatFlags.WordBreak).Height + Px(18);

            int emailH = TextRenderer.MeasureText(g, u.Email ?? "", fontBody, new Size(Math.Max(100, (dgvUsers.Columns["Email"]?.Width ?? Px(220)) - Px(20)), 0), TextFormatFlags.WordBreak).Height + Px(16);
            int calculatedH = Math.Max(Math.Max(colHoTenH, rolesH), emailH);
            return Math.Max(calculatedH, Px(72));
        }

        private void RenderUsers(int targetSelectedId = -1)
        {
            if (_syncUsers || IsDisposed) return;
            int idToSelect = targetSelectedId >= 0 ? targetSelectedId : _selectedUserId;
            _syncUsers = true;
            dgvUsers.SuspendLayout();
            try
            {
                dgvUsers.Rows.Clear();

                string kw = txtSearch?.Text.Trim().ToLowerInvariant() ?? "";
                string? selectedRoleName = cboRole?.SelectedIndex > 0 ? GetRoleInternalName(cboRole.SelectedIndex) : null;
                int statusMode = cboStatus?.SelectedIndex ?? 0;

                var filtered = (_allUsersCache ?? Enumerable.Empty<NguoiDung>()).Where(u =>
                {
                    if (!string.IsNullOrEmpty(kw))
                    {
                        bool matchKw = (u.HoTen != null && u.HoTen.ToLowerInvariant().Contains(kw)) ||
                                       (u.Email != null && u.Email.ToLowerInvariant().Contains(kw)) ||
                                       (u.TenDangNhap != null && u.TenDangNhap.ToLowerInvariant().Contains(kw)) ||
                                       (u.DonVi != null && u.DonVi.ToLowerInvariant().Contains(kw)) ||
                                       u.MaNguoiDung.ToString() == kw;
                        if (!matchKw) return false;
                    }

                    if (!string.IsNullOrEmpty(selectedRoleName) && selectedRoleName != "Tất cả")
                    {
                        bool matchRole = u.DanhSachVaiTro != null && u.DanhSachVaiTro.Any(r =>
                            r.Equals(selectedRoleName, StringComparison.OrdinalIgnoreCase) ||
                            IsRoleEquivalent(r, selectedRoleName));
                        if (!matchRole) return false;
                    }

                    if (statusMode == 1 && !u.TrangThai) return false;
                    if (statusMode == 2 && u.TrangThai) return false;

                    return true;
                }).ToList();

                var ordered = filtered
                    .OrderByDescending(u => u.HasCreatedDate && u.NgayTao.Year > 1900 ? (DateTime?)u.NgayTao : null)
                    .ThenByDescending(u => u.MaNguoiDung)
                    .ToList();

                int hoTenColWidth = dgvUsers.Columns["HoTen"]?.Width ?? Px(240);
                int vaiTroColWidth = dgvUsers.Columns["VaiTro"]?.Width ?? Px(200);
                using var g = dgvUsers.CreateGraphics();
                using var fontTitle = new Font("Segoe UI", 13F, FontStyle.Regular);
                using var fontMeta = new Font("Segoe UI", 12F, FontStyle.Regular);
                using var fontBody = new Font("Segoe UI", 13F, FontStyle.Regular);

                var rows = new DataGridViewRow[ordered.Count];
                DataGridViewRow? rowToSelect = null;
                int stt = 1;

                for (int i = 0; i < ordered.Count; i++)
                {
                    var u = ordered[i];
                    string username = !string.IsNullOrWhiteSpace(u.TenDangNhap) ? u.TenDangNhap : "—";
                    string statusText = u.TrangThai
                        ? (LanguageService.CurrentLanguage == "en" ? "Active" : "Hoạt động")
                        : (LanguageService.CurrentLanguage == "en" ? "Locked" : "Đã khóa");

                    string rolesDisplay = u.DanhSachVaiTro != null && u.DanhSachVaiTro.Count > 0
                        ? string.Join(", ", u.DanhSachVaiTro.Select(r => LanguageService.TranslateRole(r)))
                        : (LanguageService.CurrentLanguage == "en" ? "No roles" : "Chưa phân quyền");

                    var row = new DataGridViewRow();
                    row.CreateCells(dgvUsers,
                        stt++,
                        username,
                        u.HoTen,
                        rolesDisplay,
                        u.HocVi ?? "—",
                        u.Email,
                        u.DonVi ?? "—",
                        statusText
                    );
                    row.Tag = u;
                    row.MinimumHeight = Px(44);
                    row.Height = MeasureUserRowHeight(g, fontTitle, fontMeta, fontBody, hoTenColWidth, vaiTroColWidth, u);

                    if (idToSelect > 0 && u.MaNguoiDung == idToSelect)
                    {
                        rowToSelect = row;
                    }
                    rows[i] = row;
                }

                if (rows.Length > 0)
                {
                    dgvUsers.Rows.AddRange(rows);
                }

                _lastHoTenWidth = hoTenColWidth;
                _lastVaiTroWidth = vaiTroColWidth;

                if (rowToSelect != null)
                {
                    dgvUsers.CurrentCell = rowToSelect.Cells["HoTen"] ?? rowToSelect.Cells[2];
                    rowToSelect.Selected = true;
                    _selectedUserId = (rowToSelect.Tag as NguoiDung)?.MaNguoiDung ?? 0;
                }
                else
                {
                    dgvUsers.ClearSelection();
                    dgvUsers.CurrentCell = null;
                    _selectedUserId = 0;
                }
            }
            finally
            {
                dgvUsers.ResumeLayout();
                _syncUsers = false;
            }

            ScheduleUserRows(force: true);
            UpdateSelectedUserActionState();
        }

        private void DgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (_syncUsers || _isDeletingUser) return;
            if (dgvUsers.SelectedRows.Count > 0 && dgvUsers.CurrentRow?.Tag is NguoiDung u)
            {
                _selectedUserId = u.MaNguoiDung;
            }
            else
            {
                _selectedUserId = 0;
            }
            UpdateSelectedUserActionState();
        }

        private static string? GetRoleInternalName(int index) => index switch
        {
            1 => "Tổng biên tập",
            2 => "Ban biên tập",
            3 => "Quản trị hệ thống",
            4 => "Chuyên gia phản biện",
            5 => "Tác giả",
            6 => "Độc giả",
            _ => null
        };

        private static bool IsRoleEquivalent(string userRole, string filterRole)
        {
            if (string.Equals(userRole, filterRole, StringComparison.OrdinalIgnoreCase)) return true;
            if (filterRole.Contains("Tổng biên tập") && (userRole.Contains("Tổng biên tập") || userRole.Equals("EIC", StringComparison.OrdinalIgnoreCase))) return true;
            if (filterRole.Contains("Ban biên tập") && (userRole.Contains("Ban biên tập") || userRole.Contains("Biên tập") || userRole.Equals("Editor", StringComparison.OrdinalIgnoreCase))) return true;
            if (filterRole.Contains("Quản trị") && (userRole.Contains("Quản trị") || userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))) return true;
            if (filterRole.Contains("phản biện") && (userRole.Contains("phản biện") || userRole.Contains("PhanBien") || userRole.Equals("Reviewer", StringComparison.OrdinalIgnoreCase))) return true;
            if (filterRole.Contains("Tác giả") && (userRole.Contains("Tác giả") || userRole.Equals("Author", StringComparison.OrdinalIgnoreCase))) return true;
            if (filterRole.Contains("Độc giả") && (userRole.Contains("Độc giả") || userRole.Equals("Reader", StringComparison.OrdinalIgnoreCase))) return true;
            return false;
        }

        private void ApplyLanguage()
        {
            int selectedId = _selectedUserId;
            _syncUsers = true;
            bool isVi = LanguageService.CurrentLanguage == "vi";
            lblTitle.Text = isVi ? "Tài khoản" : "User accounts";
            btnAdd.Text = isVi ? "Tạo tài khoản" : "New account";
            btnRefresh.Text = isVi ? "Làm mới" : "Refresh";
            btnResetFilter.Text = isVi ? "Bỏ lọc" : "Clear";
            FilterButtonStyle.Apply(btnResetFilter);
            lblRole.Text = isVi ? "Vai trò:" : "Role:";
            lblStatus.Text = isVi ? "Trạng thái:" : "Status:";

            NetCompatibility.SetSearchPlaceholder(txtSearch, isVi
                ? "Tìm kiếm theo họ tên, email, tên đăng nhập, đơn vị..."
                : "Search by full name, email, username, affiliation...");

            _isUpdatingRoleFilter = true;
            try
            {
                int prevRoleIdx = cboRole.SelectedIndex;
                cboRole.Items.Clear();
                cboRole.Items.AddRange(new object[]
                {
                    LanguageService.Get("Role_All"),
                    LanguageService.Get("Role_EIC"),
                    LanguageService.Get("Role_Editor"),
                    LanguageService.Get("Role_Admin"),
                    LanguageService.Get("Role_Reviewer"),
                    LanguageService.Get("Role_Author"),
                    LanguageService.Get("Role_Reader")
                });
                cboRole.SelectedIndex = (prevRoleIdx >= 0 && prevRoleIdx < cboRole.Items.Count) ? prevRoleIdx : 0;

                int prevStatusIdx = cboStatus.SelectedIndex;
                cboStatus.Items.Clear();
                cboStatus.Items.AddRange(new object[]
                {
                    isVi ? "Tất cả trạng thái" : "All statuses",
                    isVi ? "Hoạt động" : "Active",
                    isVi ? "Đã khóa" : "Locked"
                });
                cboStatus.SelectedIndex = (prevStatusIdx >= 0 && prevStatusIdx < cboStatus.Items.Count) ? prevStatusIdx : 0;
            }
            finally
            {
                _isUpdatingRoleFilter = false;
            }

            SetupGridColumns();
            _syncUsers = false;
            _selectedUserId = selectedId;
            UpdateFilterToggleState();
            UpdateSelectedUserActionState();

            // Re-render in-memory without extra HTTP calls
            if (_allUsersCache != null && _allUsersCache.Count > 0)
            {
                RenderUsers(selectedId);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!CanUseUsers || _isDeletingUser) return;
            using var frm = new FrmNguoiDungDialog();
            if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedUser || _isDeletingUser) return;
            if (dgvUsers.CurrentRow?.Tag is NguoiDung u)
            {
                using var frm = new FrmNguoiDungDialog(u);
                if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select a user account to view details or edit roles." : "Vui lòng chọn một tài khoản người dùng để xem thông tin hoặc phân quyền.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnToggle_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedUser || _isDeletingUser) return;
            if (dgvUsers.CurrentRow?.Tag is NguoiDung u)
            {
                if (AuthService.CurrentUser != null && (u.MaNguoiDung == AuthService.CurrentUser.MaNguoiDung || u.Email.Equals(AuthService.CurrentUser.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show(
                        LanguageService.CurrentLanguage == "en" ? "You cannot lock your own currently logged-in administrator account!" : "Bạn không thể tự khóa tài khoản quản trị đang đăng nhập của chính mình!",
                        LanguageService.CurrentLanguage == "en" ? "Security Warning" : "Cảnh báo bảo mật",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool isEn = LanguageService.CurrentLanguage == "en";
                bool nextStatus = !u.TrangThai;
                string actionName = nextStatus ? (isEn ? "unlock" : "Mở khóa") : (isEn ? "lock" : "Khóa");
                string confirmPrompt = isEn
                    ? $"Are you sure you want to {actionName} the account of '{u.HoTen}'?\n\n{(nextStatus ? "The user will be able to log in normally." : "The user will be prevented from logging in and any active sessions will be terminated.")}"
                    : $"Bạn có chắc chắn muốn {actionName} tài khoản của '{u.HoTen}'?\n\n{(nextStatus ? "Người dùng sẽ có thể đăng nhập bình thường vào hệ thống." : "Người dùng sẽ không thể đăng nhập và sẽ bị đăng xuất trên tất cả thiết bị.")}";
                string confirmTitle = isEn ? "Confirmation" : "Xác nhận";

                var res = MessageBox.Show(confirmPrompt, confirmTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    if (!CanUseSelectedUser || !ReferenceEquals(dgvUsers.CurrentRow?.Tag,u)) return;
                    bool ok = NguoiDungService.ToggleUserStatus(u.MaNguoiDung, nextStatus, out string? err);
                    if (ok)
                    {
                        QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, nextStatus
                            ? (isEn ? "Account unlocked." : "Đã mở khóa tài khoản.")
                            : (isEn ? "Account locked." : "Đã khóa tài khoản."));
                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show(
                            err ?? (isEn ? "Cannot update account status." : "Không thể cập nhật trạng thái tài khoản."),
                            isEn ? "Error" : "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedUser || !btnResetPassword.Enabled || _isDeletingUser) return;
            if (dgvUsers.CurrentRow?.Tag is NguoiDung u)
            {
                using var dlg = new FrmDatLaiMatKhauDialog(u);
                if (dlg.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select a user account to reset password." : "Vui lòng chọn tài khoản người dùng cần đặt lại mật khẩu.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

                private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (IsDisposed || !CanUseSelectedUser || _isDeletingUser || !AuthService.IsActingAsAdmin()) return;
            if (dgvUsers.CurrentRow?.Tag is not NguoiDung u) return;

            if (AuthService.CurrentUser != null && (u.MaNguoiDung == AuthService.CurrentUser.MaNguoiDung || (!string.IsNullOrWhiteSpace(u.Email) && string.Equals(u.Email, AuthService.CurrentUser.Email, StringComparison.OrdinalIgnoreCase))))
            {
                MessageBox.Show(
                    this,
                    LanguageService.CurrentLanguage == "en" ? "You cannot delete your own currently logged-in administrator account!" : "Bạn không thể xóa tài khoản quản trị đang đăng nhập của chính mình!",
                    LanguageService.CurrentLanguage == "en" ? "Security Warning" : "Cảnh báo bảo mật",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pin = new NguoiDungService.SelfProfilePin();

            bool isEn = LanguageService.CurrentLanguage == "en";
            string deletePrompt = isEn
                ? $"Are you sure you want to delete the account '{u.HoTen}' (User ID: #{u.MaNguoiDung})?\n\nNotice:\n- The system only allows deleting accounts that have not created academic data (no submitted manuscripts, reviews, assignments, or decisions).\n- Accounts with existing data will be rejected by the server and must be locked instead to preserve academic history.\n- This action cannot be undone."
                : $"Bạn có chắc chắn muốn xóa tài khoản '{u.HoTen}' (Mã người dùng: #{u.MaNguoiDung})?\n\nLưu ý:\n- Hệ thống chỉ cho phép xóa tài khoản chưa phát sinh dữ liệu nghiệp vụ (chưa có bài báo, phản biện, phân công hoặc quyết định).\n- Tài khoản đã có dữ liệu sẽ bị máy chủ chặn và cần dùng chức năng Khóa tài khoản để bảo toàn lịch sử học thuật.\n- Thao tác này không thể hoàn tác.";
            string deleteTitle = isEn ? "Confirm Account Deletion" : "Xác nhận xóa tài khoản";

            var dr = MessageBox.Show(this, deletePrompt, deleteTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (dr != DialogResult.Yes) return;

            if (IsDisposed || !pin.IsCurrent || !CanUseSelectedUser || !ReferenceEquals(dgvUsers.CurrentRow?.Tag, u)) return;

            _isDeletingUser = true;
            UpdateReceivedUserActions();
            var prevCursor = Cursor;
            Cursor = Cursors.WaitCursor;

            try
            {
                var (ok, msg) = await Task.Run(() =>
                {
                    if (!pin.IsCurrent) return (false, isEn ? "Session changed before dispatch." : "Phiên làm việc đã thay đổi trước khi thực thi.");
                    bool success = NguoiDungService.DeleteUser(u.MaNguoiDung, pin, out string message, out _);
                    return (success, message);
                });

                if (IsDisposed || !pin.IsCurrent) return;

                if (ok)
                {
                    MessageBox.Show(this, msg, isEn ? "Deleted Successfully" : "Xóa thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show(this, msg, isEn ? "Cannot Delete Account" : "Không thể xóa tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, ex.Message, isEn ? "Error" : "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _isDeletingUser = false;
                if (!IsDisposed)
                {
                    Cursor = prevCursor;
                    if (pin.IsCurrent)
                    {
                        if (dgvUsers.SelectedRows.Count > 0 && dgvUsers.CurrentRow?.Tag is NguoiDung selectedUser)
                        {
                            _selectedUserId = selectedUser.MaNguoiDung;
                        }
                        else
                        {
                            _selectedUserId = 0;
                        }
                        DgvUsers_SelectionChanged(null, EventArgs.Empty);
                    }
                    UpdateReceivedUserActions();
                }
            }
        }
    }
}
