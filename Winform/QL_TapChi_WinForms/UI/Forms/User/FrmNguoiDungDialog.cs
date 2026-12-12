using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmNguoiDungDialog : Form
    {
        private NguoiDung _user;
        private bool _isAutoGeneratingUsername = false;

        public FrmNguoiDungDialog() : this(null)
        {
        }

        public FrmNguoiDungDialog(NguoiDung? user = null)
        {
            _user = UserEditingCopy.Create(user);
            InitializeComponent();
            if (!DesignMode && System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !global::QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            {
                SetupCustomStyles();
                ConfigureAccountDialog();
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
            }
        }

        private void SetupCustomStyles()
        {
            if (DesignMode) return;

            int btnH = EditorialDialogLayout.Px(this, 40);
            int topPos = Math.Max(4, (pnlBottom.ClientSize.Height - btnH) / 2);
            if (btnSave != null) { btnSave.Height = btnH; btnSave.Top = topPos; }
            if (btnCancel != null) { btnCancel.Height = btnH; btnCancel.Top = topPos; }

            txtChuTaiKhoan.CharacterCasing = CharacterCasing.Upper;

            // Ràng buộc học thuật HĐGSNN: PGS/GS bắt buộc phải có học vị tối thiểu là Tiến sĩ
            cboHocHam.SelectedIndexChanged += (s, e) =>
            {
                string ham = cboHocHam.SelectedItem?.ToString() ?? "";
                if (ham == "Phó giáo sư" || ham == "Giáo sư")
                {
                    string vi = cboHocVi.SelectedItem?.ToString() ?? "";
                    if (vi == "Không" || vi == "Cử nhân" || vi == "Kỹ sư" || vi == "Thạc sĩ")
                    {
                        cboHocVi.SelectedItem = "Tiến sĩ";
                    }
                }
            };

            cboHocVi.SelectedIndexChanged += (s, e) =>
            {
                string vi = cboHocVi.SelectedItem?.ToString() ?? "";
                string ham = cboHocHam.SelectedItem?.ToString() ?? "";
                if ((ham == "Phó giáo sư" || ham == "Giáo sư") && (vi == "Không" || vi == "Cử nhân" || vi == "Kỹ sư" || vi == "Thạc sĩ"))
                {
                    cboHocHam.SelectedItem = "Không";
                }
            };

            cboHocVi.Format += (s, e) =>
            {
                if (LanguageService.CurrentLanguage == "en")
                {
                    e.Value = e.Value?.ToString() switch
                    {
                        "Không" => "None",
                        "Cử nhân" => "Bachelor",
                        "Kỹ sư" => "Engineer",
                        "Thạc sĩ" => "Master",
                        "Tiến sĩ" => "Doctorate / Ph.D.",
                        "TSKH" => "Dr.Sc. (Doctor of Science)",
                        _ => e.Value
                    };
                }
            };

            cboHocHam.Format += (s, e) =>
            {
                if (LanguageService.CurrentLanguage == "en")
                {
                    e.Value = e.Value?.ToString() switch
                    {
                        "Không" => "None",
                        "Phó giáo sư" => "Associate Professor (Assoc. Prof.)",
                        "Giáo sư" => "Professor (Prof.)",
                        _ => e.Value
                    };
                }
            };

            cboGioiTinh.Format += (s, e) =>
            {
                if (LanguageService.CurrentLanguage == "en")
                {
                    e.Value = e.Value?.ToString() switch
                    {
                        "Nam" => "Male",
                        "Nữ" => "Female",
                        "Khác" => "Other",
                        _ => e.Value
                    };
                }
            };

            cboNgonNgu.Format += (s, e) =>
            {
                if (LanguageService.CurrentLanguage == "en")
                {
                    e.Value = e.Value?.ToString() switch
                    {
                        "Tiếng Việt" => "Vietnamese",
                        "English" => "English",
                        _ => e.Value
                    };
                }
            };

            cboQuocGia.Format += (s, e) =>
            {
                if (LanguageService.CurrentLanguage == "en")
                {
                    e.Value = e.Value?.ToString() switch
                    {
                        "Khác" => "Other",
                        _ => e.Value
                    };
                }
            };

            // Tự động gợi ý tên đăng nhập không dấu khi nhập họ tên (nếu thêm mới và chưa nhập tên đăng nhập)
            if (_user != null && _user.MaNguoiDung == 0)
            {
                txtHoDem.TextChanged += AutoSuggestUsername;
                txtTen.TextChanged += AutoSuggestUsername;
                txtTenDangNhap.TextChanged += (_, _) => { if (!_isAutoGeneratingUsername) txtTenDangNhap.Tag = "manual"; };
            }

            if (btnSave != null) { btnSave.Font = UITheme.FontBodyBold; btnSave.Height = EditorialDialogLayout.Px(this, 40); }
            if (btnCancel != null) { btnCancel.Font = UITheme.FontBodyBold; btnCancel.Height = EditorialDialogLayout.Px(this, 40); }
            if (btnSave != null) btnSave.Click += BtnSave_Click;
            if (btnCancel != null) btnCancel.Click += (s, e) => Close();
        }

        private void ApplyLanguage()
        {
            if (IsDisposed) return;
            bool en = LanguageService.CurrentLanguage == "en";
            Text = lblTitle.Text = _user.MaNguoiDung > 0
                ? (en ? "Edit account" : "Sửa tài khoản") : (en ? "Create account" : "Thêm tài khoản");
            lblSectionLeft.Text = en ? "Personal information" : "Thông tin cá nhân";
            lblSectionRight.Text = en ? "Login and roles" : "Đăng nhập và vai trò";
            lblHoDem.Text = en ? "Family and middle names:" : "Họ và tên đệm:";
            lblTen.Text = en ? "Given name *:" : "Tên *:";
            lblHocVi.Text = en ? "Academic degree:" : "Học vị:";
            lblHocHam.Text = en ? "Academic title:" : "Học hàm:";
            lblGioiTinh.Text = en ? "Gender:" : "Giới tính:";
            lblNgonNgu.Text = en ? "Language:" : "Ngôn ngữ:";
            lblQuocGia.Text = en ? "Country:" : "Quốc gia:";
            lblPhone.Text = en ? "Phone number:" : "Điện thoại:";
            lblDonVi.Text = en ? "Institution:" : "Đơn vị công tác:";
            lblDiaChi.Text = en ? "Contact address:" : "Địa chỉ liên hệ:";
            lblBanking.Text = en ? "Bank details" : "Thông tin ngân hàng";
            lblChuyenNganh.Text = en ? "Primary specialty:" : "Chuyên ngành chính:";
            lblEmail.Text = en ? "Email *:" : "Email *:";
            lblTenDangNhap.Text = en ? "Username *:" : "Tên đăng nhập *:";
            lblPass.Text = en ? "Initial password *:" : "Mật khẩu *:";
            lblXacNhanMatKhau.Text = en ? "Confirm password *:" : "Nhập lại mật khẩu *:";
            lblOrcid.Text = "ORCID:";
            lblRoles.Text = en ? "Roles *:" : "Vai trò *:";
            chkTrangThai.Text = en ? "Allow this account to sign in" : "Cho phép tài khoản đăng nhập";
            btnCancel.Text = en ? "Close" : "Đóng";
            btnSave.Text = en ? "Save account" : "Lưu";
            _accountRetry.Text = en ? "Reload" : "Tải lại";
            lblTenDangNhapHint.Text = en ? "" : "";
            lblChuyenNganhHint.Text = en ? "Extended profile fields are currently read-only."
                : "Chưa thể sửa thông tin bổ sung tại đây.";
            NetCompatibility.SetPlaceholder(txtMatKhau, en ? "Uppercase, lowercase, digit and symbol" : "Có chữ hoa, chữ thường, số và ký hiệu");
            NetCompatibility.SetPlaceholder(txtXacNhanMatKhau, en ? "Re-enter the initial password" : "Nhập lại mật khẩu ban đầu");
            NetCompatibility.SetPlaceholder(txtHoDem, en ? "e.g. Nguyen Van" : "Ví dụ: Nguyễn Văn");
            NetCompatibility.SetPlaceholder(txtTen, en ? "e.g. An" : "Ví dụ: An");
            NetCompatibility.SetPlaceholder(txtEmail, "name@example.com");
            foreach (var combo in new[] { cboHocVi, cboHocHam, cboGioiTinh, cboNgonNgu, cboQuocGia, cboChuyenNganh }) combo.Refresh();
            clbRoles.Refresh();
            UpdateAccountState();
        }

        private void AutoSuggestUsername(object? sender, EventArgs e)
        {
            if (_isAutoGeneratingUsername || !_accountSourceReady || _accountBusy) return;
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || txtTenDangNhap.Tag?.ToString() == "auto")
            {
                string raw = $"{txtHoDem.Text.Trim()} {txtTen.Text.Trim()}".Trim();
                if (!string.IsNullOrEmpty(raw))
                {
                    string slug = RemoveDiacritics(raw).ToLowerInvariant();
                    slug = Regex.Replace(slug, @"[^a-z0-9]", "");
                    _isAutoGeneratingUsername = true;
                    txtTenDangNhap.Text = slug;
                    txtTenDangNhap.Tag = "auto";
                    _isAutoGeneratingUsername = false;
                }
            }
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(normalizedString.Length);

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC).Replace("đ", "d").Replace("Đ", "D");
        }

        private void BindUser()
        {
            if (_user.MaNguoiDung > 0)
            {
                // Tách Họ đệm và Tên nếu chưa có
                if (string.IsNullOrWhiteSpace(_user.HoDem) && string.IsNullOrWhiteSpace(_user.Ten) && !string.IsNullOrWhiteSpace(_user.HoTen))
                {
                    string full = _user.HoTen.Trim();
                    int lastSpace = full.LastIndexOf(' ');
                    if (lastSpace > 0)
                    {
                        txtHoDem.Text = full.Substring(0, lastSpace);
                        txtTen.Text = full.Substring(lastSpace + 1);
                    }
                    else
                    {
                        txtHoDem.Text = "";
                        txtTen.Text = full;
                    }
                }
                else
                {
                    txtHoDem.Text = _user.HoDem ?? "";
                    txtTen.Text = _user.Ten ?? "";
                }

                txtTenDangNhap.Text = _user.TenDangNhap ?? "";
                txtEmail.Text = _user.Email;
                txtDonVi.Text = _user.DonVi ?? "";
                txtDiaChi.Text = _user.DiaChi ?? "";
                txtPhone.Text = _user.SoDienThoai ?? "";
                txtOrcid.Text = _user.MaORCID ?? "";
                txtSoTaiKhoan.Text = _user.SoTaiKhoan ?? "";
                txtChuTaiKhoan.Text = _user.ChuTaiKhoan ?? "";
                txtNganHang.Text = _user.NganHang ?? "";
                chkTrangThai.Checked = _user.TrangThai;

                if (AuthService.CurrentUser != null && AuthService.CurrentUser.MaNguoiDung == _user.MaNguoiDung)
                {
                    chkTrangThai.Enabled = false;
                    chkTrangThai.Text += " (Đang đăng nhập)";
                }

                SelectComboText(cboHocVi, _user.HocVi, "Không");
                SelectComboText(cboHocHam, _user.HocHam, "Không");
                SelectComboText(cboGioiTinh, _user.GioiTinh, "Nam");
                SelectComboText(cboNgonNgu, _user.NgonNgu, "Tiếng Việt");
                SelectComboText(cboQuocGia, _user.QuocGia, "Vietnam");

                // Chọn chuyên ngành chính
                if (_user.MaChuyenNganhChinh.HasValue && _user.MaChuyenNganhChinh.Value > 0)
                {
                    for (int i = 0; i < cboChuyenNganh.Items.Count; i++)
                    {
                        if (cboChuyenNganh.Items[i] is CategoryItem ci && ci.Category.MaChuyenNganh == _user.MaChuyenNganhChinh.Value)
                        {
                            cboChuyenNganh.SelectedIndex = i;
                            break;
                        }
                    }
                }

                // Kiểm tra các vai trò được phân quyền
                for (int i = 0; i < clbRoles.Items.Count; i++)
                {
                    if (clbRoles.Items[i] is RoleItem item && _user.DanhSachVaiTro.Contains(item.Role.TenVaiTro))
                    {
                        clbRoles.SetItemChecked(i, true);
                    }
                }
            }
            else
            {
                // Thiết lập mặc định cho tài khoản mới
                SelectComboText(cboHocVi, "Không", "Không");
                SelectComboText(cboHocHam, "Không", "Không");
                SelectComboText(cboGioiTinh, "Nam", "Nam");
                SelectComboText(cboNgonNgu, "Tiếng Việt", "Tiếng Việt");
                SelectComboText(cboQuocGia, "Vietnam", "Vietnam");
                chkTrangThai.Checked = true;

                // Mặc định chọn vai trò "Tác giả" cho người dùng mới
                for (int i = 0; i < clbRoles.Items.Count; i++)
                {
                    if (clbRoles.Items[i] is RoleItem item && (item.Role.TenVaiTro.Contains("Tác giả") || item.Role.TenVaiTro.Equals("TacGia", StringComparison.OrdinalIgnoreCase)))
                    {
                        clbRoles.SetItemChecked(i, true);
                        break;
                    }
                }
            }
        }

        private static void SelectComboText(ComboBox cbo, string? value, string defaultValue)
        {
            string target = string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
            int idx = cbo.FindStringExact(target);
            if (idx >= 0)
            {
                cbo.SelectedIndex = idx;
            }
            else
            {
                cbo.Items.Add(target); cbo.SelectedIndex = cbo.Items.Count - 1;
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e) => await SaveAccountAsync();

        private async Task<bool> SaveAccountAsync()
        {
            if (_accountBusy || !_accountSourceReady || _accountUnknown || !AccountSessionCurrent()) return false;
            bool en = LanguageService.CurrentLanguage == "en";
            bool Fail(string vi, string english, Control? control = null)
            { _accountError = en ? english : vi; UpdateAccountState(); control?.Focus(); return false; }
            string family = txtHoDem.Text.Trim(), given = txtTen.Text.Trim(), username = txtTenDangNhap.Text.Trim().ToLowerInvariant(), email = txtEmail.Text.Trim();
            if (given.Length == 0) return Fail("Nhập tên người dùng.", "Enter the given name.", txtTen);
            if (!System.Net.Mail.MailAddress.TryCreate(email, out var address) || address.Address != email)
                return Fail("Nhập email hợp lệ.", "Enter a valid email address.", txtEmail);
            if (!Regex.IsMatch(username, "^[a-z0-9_.-]{3,30}$"))
                return Fail("Tên đăng nhập cần ", "Use  for the username.", txtTenDangNhap);
            var selected = clbRoles.CheckedItems.OfType<RoleItem>().ToList();
            if (selected.Count == 0) return Fail("Chọn ít nhất một vai trò.", "Select at least one role.", clbRoles);
            bool newlyReviewer = selected.Any(r => IsReviewerRole(r.Role.TenVaiTro)) && !_user.DanhSachVaiTro.Any(IsReviewerRole);
            if (newlyReviewer && !_accountExtended) return Fail("Chưa thể cấp vai trò Phản biện vì chưa hỗ trợ gán chuyên ngành tại đây.",
                "Assigning a specialty is not supported here yet, so a new Reviewer role cannot be granted.", clbRoles);
            string password = txtMatKhau.Text;
            if (_user.MaNguoiDung == 0)
            {
                if (password.Length < 8 || Encoding.UTF8.GetByteCount(password) > 72)
                    return Fail("Mật khẩu cần ít nhất 8 ký tự và không vượt quá 72 byte.", "Use at least 8 characters and no more than 72 bytes.", txtMatKhau);
                if (password != txtXacNhanMatKhau.Text) return Fail("Mật khẩu nhập lại chưa khớp.", "The passwords do not match.", txtXacNhanMatKhau);
            }
            string orcid = txtOrcid.Text.Trim().Replace("https://orcid.org/", "", StringComparison.OrdinalIgnoreCase).Replace("http://orcid.org/", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
            if (!txtOrcid.ReadOnly && orcid.Length > 0 && !Regex.IsMatch(orcid, @"^\d{4}-\d{4}-\d{4}-\d{3}[\dX]$"))
                return Fail("ORCID có dạng 0000-0000-0000-0000. Có thể để trống.", "Use the ORCID format 0000-0000-0000-0000, or leave it blank.", txtOrcid);
            var draft = UserEditingCopy.Create(_user);
            draft.HoDem = family; draft.Ten = given; draft.HoTen = $"{family} {given}".Trim();
            draft.TenDangNhap = username; draft.Email = email; draft.MatKhau = draft.MaNguoiDung == 0 ? password : "";
            draft.SoDienThoai = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            draft.DonVi = string.IsNullOrWhiteSpace(txtDonVi.Text) ? null : txtDonVi.Text.Trim();
            draft.HocVi = cboHocVi.SelectedItem?.ToString() ?? "Không";
            if (_accountExtended)
            {
                draft.HocHam = cboHocHam.SelectedItem?.ToString() ?? "Không";
                draft.GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "Nam";
                draft.NgonNgu = cboNgonNgu.SelectedItem?.ToString() ?? "Tiếng Việt";
                draft.QuocGia = cboQuocGia.SelectedItem?.ToString() ?? "Vietnam";
                draft.DiaChi = txtDiaChi.Text.Trim(); draft.SoTaiKhoan = txtSoTaiKhoan.Text.Trim();
                draft.ChuTaiKhoan = txtChuTaiKhoan.Text.Trim().ToUpperInvariant(); draft.NganHang = txtNganHang.Text.Trim();
                draft.MaChuyenNganhChinh = (cboChuyenNganh.SelectedItem as CategoryItem)?.Category.MaChuyenNganh;
                if (selected.Any(r => IsReviewerRole(r.Role.TenVaiTro)) && !draft.MaChuyenNganhChinh.HasValue)
                    return Fail("Chọn chuyên ngành chính cho tài khoản Phản biện.", "Select a primary specialty for this Reviewer.", cboChuyenNganh);
                var bank = new[] { draft.SoTaiKhoan, draft.ChuTaiKhoan, draft.NganHang };
                if (bank.Any(s => s.Length > 0) && bank.Any(s => s.Length == 0))
                    return Fail("Nhập đủ ba thông tin ngân hàng hoặc để trống cả ba.", "Complete all three bank details or leave all three blank.", txtSoTaiKhoan);
            }
            draft.MaORCID = txtOrcid.ReadOnly ? _user.MaORCID : orcid.Length == 0 ? null : orcid; draft.TrangThai = chkTrangThai.Checked;
            var ids = selected.Select(r => r.Role.MaVaiTro).ToList();
            _accountBusy = true; _accountError = null; UpdateAccountState();
            try
            {
                var result = await Task.Run(() =>
                {
                    bool ok = NguoiDungService.SaveUser(draft, ids, draft.MaChuyenNganhChinh, out string? error, out bool uncertain, _accountExtended ? 2 : 0);
                    return (ok, error, uncertain);
                });
                if (IsDisposed || Disposing) return false;
                if (!AccountSessionCurrent()) { _accountUnknown = true; return false; }
                if (!result.ok)
                {
                    _accountUnknown = result.uncertain;
                    _accountError = result.error ?? (en ? "The account could not be saved." : "Chưa lưu được tài khoản.");
                    QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _accountError, true);
                    return false;
                }
                QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, en ? "Account saved." : "Đã lưu tài khoản.");
                draft.MatKhau = ""; _user = draft; txtMatKhau.Clear(); txtXacNhanMatKhau.Clear();
                DialogResult = DialogResult.OK; _accountBusy = false; Close(); return true;
            }
            catch (Exception)
            {
                if (!IsDisposed) { _accountUnknown = true; _accountError = en ? "The saving result is uncertain. Check the account list before trying again." : "Chưa rõ kết quả lưu. Kiểm tra danh sách tài khoản trước khi thực hiện lại."; if (AccountSessionCurrent()) QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _accountError, true); }
                return false;
            }
            finally
            {
                _accountBusy = false;
                if (!IsDisposed && !Disposing) UpdateAccountState();
            }
        }

        private static bool IsReviewerRole(string name) => name.Contains("Phản biện", StringComparison.OrdinalIgnoreCase)
            || name.Equals("PhanBien", StringComparison.OrdinalIgnoreCase) || name.Equals("Reviewer", StringComparison.OrdinalIgnoreCase);

        private class RoleItem
        {
            public VaiTro Role { get; }
            public RoleItem(VaiTro role) => Role = role;
            public override string ToString() => LanguageService.TranslateRole(Role.TenVaiTro);
        }

        private class CategoryItem
        {
            public ChuyenNganh Category { get; }
            public CategoryItem(ChuyenNganh category) => Category = category;
            public override string ToString() => LanguageService.TranslateField(Category.TenChuyenNganh);
        }
    }
}
