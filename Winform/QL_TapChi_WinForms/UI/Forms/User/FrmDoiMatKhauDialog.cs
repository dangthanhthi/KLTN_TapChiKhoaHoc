using System.Text;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmDoiMatKhauDialog : Form
{
    private readonly NguoiDungService.SelfProfilePin _passwordPin = new();
    private bool _passwordBusy, _passwordUnknown, _passwordInvalid, _passwordSucceeded;
    private string? _passwordError;
    public FrmDoiMatKhauDialog()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigurePasswordLayout(); ApplyLanguage();
        btnSave.Click += async (_, _) => await SavePasswordAsync(); btnCancel.Click += (_, _) => Close();
        chkShowPassword.CheckedChanged += (_, _) => MaskSecrets();
        FormClosing += (_, e) => { if (_passwordBusy && !_passwordSucceeded) e.Cancel = true; else ClearSecrets(); };
        LanguageService.OnLanguageChanged += ApplyLanguage;
        AuthService.OnRoleModeChanged += InvalidatePassword;
        JournalApiClient.OnSessionExpired += InvalidatePassword;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= ApplyLanguage; AuthService.OnRoleModeChanged -= InvalidatePassword; JournalApiClient.OnSessionExpired -= InvalidatePassword; ClearSecrets(); };
        if (!_passwordPin.IsCurrent) InvalidatePassword();
    }
    private void ConfigurePasswordLayout()
    {
        FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimumSize = new Size(520, 570); Size = new Size(620, 660);
        foreach (var text in new[] { txtOldPassword, txtNewPassword, txtConfirmPassword }) text.UseSystemPasswordChar = true;
        chkShowPassword.Font = new Font("Segoe UI", 11F); chkShowPassword.AutoSize = true;
        chkShowPassword.CheckAlign = chkShowPassword.TextAlign = ContentAlignment.TopLeft;
        _passwordStatus.Font = new Font("Segoe UI", 11F); _passwordStatus.Margin = new Padding(0, 12, 0, 12);
        _passwordScroll.BringToFront();
        AccountDialogLayout.Shell(this, pnlHeader, lblTitle, lblSub, _passwordFooter, btnSave, btnCancel);
    }
    private void ApplyLanguage()
    {
        if (IsDisposed) return;
        bool en = LanguageService.CurrentLanguage == "en";
        Text = lblTitle.Text = en ? "Change password" : "Đổi mật khẩu";
        lblSub.Text = _passwordPin.IsCurrent ? (AuthService.CurrentUser?.Email ?? "") : "";
        lblOld.Text = en ? "Current password *:" : "Mật khẩu hiện tại *:"; lblNew.Text = en ? "New password *:" : "Mật khẩu mới *:";
        lblConfirm.Text = en ? "Confirm new password *:" : "Nhập lại mật khẩu mới *:";
        chkShowPassword.Text = en ? "Show passwords" : "Hiện mật khẩu"; btnSave.Text = en ? "Change password" : "Đổi mật khẩu"; btnCancel.Text = en ? "Close" : "Đóng";
        UpdatePasswordState();
    }
    private void MaskSecrets()
    {
        foreach (var text in new[] { txtOldPassword, txtNewPassword, txtConfirmPassword }) text.UseSystemPasswordChar = !chkShowPassword.Checked;
    }
    private void ClearSecrets()
    {
        txtOldPassword.Clear(); txtNewPassword.Clear(); txtConfirmPassword.Clear(); chkShowPassword.Checked = false; MaskSecrets();
    }
    private void InvalidatePassword()
    {
        if (_passwordSucceeded) return;
        _passwordInvalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            ClearSecrets(); lblSub.Text = "";
            _passwordError = LanguageService.CurrentLanguage == "en" ? "The session or role changed. Close this dialog and reopen it." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Đóng hộp này và mở lại.";
            UpdatePasswordState();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void UpdatePasswordState()
    {
        bool ready = !_passwordBusy && !_passwordUnknown && !_passwordInvalid && _passwordPin.IsCurrent;
        _passwordBody.Enabled = ready; btnSave.Enabled = ready; btnCancel.Enabled = !_passwordBusy;
        _passwordStatus.Text = _passwordBusy ? (LanguageService.CurrentLanguage == "en" ? "Please wait…" : "Đang xử lý…") : _passwordError ?? (LanguageService.CurrentLanguage == "en" ? "You will need to sign in again after changing your password." : "Sau khi đổi mật khẩu, bạn cần đăng nhập lại.");
        _passwordStatus.ForeColor = _passwordError == null ? Color.FromArgb(100, 116, 139) : Color.FromArgb(185, 28, 28);
        _passwordStatus.MaximumSize = new Size(Math.Max(200, _passwordBody.Width - 30), 0);
        AccountDialogLayout.Button(btnSave, true);
    }
    private async Task<bool> SavePasswordAsync()
    {
        if (_passwordBusy || _passwordUnknown || _passwordInvalid || !_passwordPin.IsCurrent) return false;
        bool en = LanguageService.CurrentLanguage == "en";
        bool Fail(string vi, string english) { _passwordError = en ? english : vi; UpdatePasswordState(); return false; }
        string old = txtOldPassword.Text, next = txtNewPassword.Text, confirm = txtConfirmPassword.Text;
        if (old.Length == 0 || next.Length < 8 || Encoding.UTF8.GetByteCount(next) > 72) return Fail("Nhập mật khẩu hiện tại; mật khẩu mới ít nhất 8 ký tự, tối đa 72 byte.", "Enter the current password; use 8 or more characters and no more than 72 bytes for the new password.");
        if (old == next) return Fail("Mật khẩu mới cần khác mật khẩu hiện tại.", "The new password must differ from the current password.");
        if (next != confirm) return Fail("Mật khẩu nhập lại chưa khớp.", "The new passwords do not match.");
        _passwordBusy = true; _passwordError = null; UpdatePasswordState();
        try
        {
            var result = await AuthService.ChangeOwnPasswordAsync(_passwordPin, old, next);
            if (IsDisposed || !_passwordPin.IsCurrent || _passwordInvalid) return false;
            if (!result.Success) { _passwordUnknown = result.Uncertain; _passwordError = result.Error; QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _passwordError, true); return false; }
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, en ? "Password changed. Please sign in again." : "Đã đổi mật khẩu. Vui lòng đăng nhập lại.");
                _passwordSucceeded = true; ClearSecrets(); _passwordBusy = false; DialogResult = DialogResult.OK;
            AuthService.Logout(); Close(); return true;
        }
        catch { if (!IsDisposed) { _passwordUnknown = true; _passwordError = en ? "The result is uncertain. Close this dialog and sign in again before trying another change." : "Chưa rõ kết quả. Đóng hộp này và đăng nhập lại trước khi đổi tiếp."; if (_passwordPin.IsCurrent && !_passwordInvalid) QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _passwordError, true); } return false; }
        finally { _passwordBusy = false; if (!IsDisposed) UpdatePasswordState(); }
    }
}
