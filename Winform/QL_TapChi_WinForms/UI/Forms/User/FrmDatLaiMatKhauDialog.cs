using System.Security.Cryptography;
using System.Text;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;
public partial class FrmDatLaiMatKhauDialog : Form
{
    private readonly NguoiDung _user;
    private readonly Label _passwordValidation = new() { AutoSize = false, ForeColor=Color.FromArgb(185,28,28), Visible=false };
    private string? _revision;
    private long _generation;
    private int _actor;
    private bool _busy, _ready, _uncertain;
    public string GeneratedPassword => txtNewPassword.Text;
    public bool RequirePasswordChange => false;
    private bool English => LanguageService.CurrentLanguage == "en";
    private bool Current => AuthService.IsActingAsAdmin() && AuthService.IsLoggedIn && _generation == JournalApiClient.CurrentSessionGeneration && _actor == AuthService.CurrentUser?.MaNguoiDung;
    public FrmDatLaiMatKhauDialog() : this(new NguoiDung()) { }
    public FrmDatLaiMatKhauDialog(NguoiDung user)
    {
        _user = user ?? throw new ArgumentNullException(nameof(user));
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return; Font = UITheme.FontBody;
        Controls.Add(_passwordValidation); chkRequireChange.Visible = false;
        txtNewPassword.TextChanged+=(_,_)=>{_passwordValidation.Text="";_passwordValidation.Visible=false;AdjustPasswordRowLayout();};
        pnlHeader.BackColor = Color.White; lblTitle.ForeColor = UITheme.TextPrimary; lblTitle.Font = UITheme.FontTitle;
        lblSub.Visible = false; lblTitle.AutoSize = false;
        pnlCard.BackColor = UITheme.AppBackground; pnlCard.BorderStyle = BorderStyle.None;
        foreach (var label in new[] { lblUserInfo, lblAccountDetail, lblRoleDetail }) { label.Dock = DockStyle.None; label.ForeColor = UITheme.TextPrimary; }
        lblUserInfo.Font = UITheme.FontBodyBold; lblAccountDetail.Font = UITheme.FontBody; lblRoleDetail.Font = UITheme.FontBody;
        lblNewPass.Font = UITheme.FontBodyBold; lblSecurityNote.BackColor = Color.White; lblSecurityNote.ForeColor = UITheme.TextSecondary;
        lblSecurityNote.Font = UITheme.FontBody; lblSecurityNote.BorderStyle=BorderStyle.None;
        pnlFooter.BorderStyle=BorderStyle.None;pnlFooter.BackColor=Color.White;
        pnlFooter.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawLine(pen,0,0,pnlFooter.Width,0);};
        txtNewPassword.UseSystemPasswordChar = true; txtNewPassword.MaxLength = 100;
        UITheme.ApplyPrimaryButton(btnConfirm); UITheme.ApplySecondaryButton(btnCancel);
        UITheme.ApplySecondaryButton(btnGenerateRandom); UITheme.ApplySecondaryButton(btnCopyPassword);
        foreach (var button in new Button[] { btnConfirm, btnCancel, btnGenerateRandom, btnCopyPassword }) button.Font = UITheme.FontBody;
        btnGenerateRandom.Click += (_, _) => GenerateRandomPassword(); btnCopyPassword.Click += (_, _) => CopyPassword();
        btnConfirm.Click += BtnConfirm_Click; btnCancel.Click += (_, _) => Close();
        LanguageService.OnLanguageChanged += ApplyLanguage; AuthService.OnRoleModeChanged += RoleChanged;
        FormClosing += (_, e) => { if (_busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; };
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= ApplyLanguage; AuthService.OnRoleModeChanged -= RoleChanged; txtNewPassword.Clear(); };
        SizeChanged += (_, _) => AdjustPasswordRowLayout(); DpiChanged += (_, _) => AdjustPasswordRowLayout();
        ApplyLanguage(); GenerateRandomPassword(); SetReady(false);
    }
    protected override async void OnShown(EventArgs e) { base.OnShown(e); await LoadResetContextAsync(); }
    private async Task LoadResetContextAsync()
    {
        _generation = JournalApiClient.CurrentSessionGeneration; _actor = AuthService.CurrentUser?.MaNguoiDung ?? 0; SetReady(false);
        var result = await Task.Run(() => { var data = AuthService.ReadPasswordResetContext(_user.MaNguoiDung, out var error); return (data, error); });
        if (IsDisposed || Disposing) return;
        if (!Current || result.data == null) { lblSecurityNote.Text = result.error ?? "Thông tin đăng nhập đã thay đổi. Đóng và mở lại tài khoản."; AdjustPasswordRowLayout(); return; }
        var context = result.data.Value; _revision = context.GetProperty("revision").GetString();
        lblUserInfo.Text = $"#{_user.MaNguoiDung} · {context.GetProperty("hoTen").GetString()}";
        lblAccountDetail.Text = context.GetProperty("email").GetString(); SetReady(true);
    }
    private void RoleChanged()
    {
        if (IsDisposed) return; SetReady(false); txtNewPassword.Clear();
        lblSecurityNote.Text = English ? "Role changed. Close and reopen this account." : "Vai trò đã thay đổi. Đóng và mở lại tài khoản.";
    }
    private void SetReady(bool ready)
    {
        _ready = ready; btnConfirm.Enabled = ready && !_busy && !_uncertain;
        btnGenerateRandom.Enabled = txtNewPassword.Enabled = !_busy && !_uncertain;
        btnCopyPassword.Enabled = ready && !_busy && !_uncertain; btnCancel.Enabled = !_busy;
    }
    private void ApplyLanguage()
    {
        Text = English ? "Reset account password" : "Đặt lại mật khẩu tài khoản"; lblTitle.Text = English ? "Reset password" : "Đặt lại mật khẩu";
        lblNewPass.Text = English ? "New password" : "Mật khẩu mới";
        btnGenerateRandom.Text = English ? "Generate password" : "Tạo mật khẩu"; btnCopyPassword.Text = English ? "Copy" : "Sao chép";
        btnConfirm.Text = English ? "Reset password" : "Đặt lại mật khẩu"; btnCancel.Text = English ? "Close" : "Đóng";
        lblUserInfo.Text = $"#{_user.MaNguoiDung} · {_user.HoTen}"; lblAccountDetail.Text = _user.Email;
        lblRoleDetail.Text = string.Join(", ", _user.DanhSachVaiTro.Select(LanguageService.TranslateRole));
        if (!_uncertain) lblSecurityNote.Text = English ? "Resetting signs the account out of its current sessions." : "Đặt lại mật khẩu sẽ đăng xuất tài khoản này trên tất cả thiết bị.";
        AdjustPasswordRowLayout();
    }
    private void AdjustPasswordRowLayout()
    {
        if (IsDisposed || Disposing || txtNewPassword == null || pnlFooter == null) return;
        int Px(int n) => (int)Math.Round(n * DeviceDpi / 96f);
        int pad = Px(24), gap = Px(8), height = Px(40), right = ClientSize.Width - pad;
        pnlHeader.Height = Px(64); lblTitle.SetBounds(pad,Px(12),right-pad,Px(42));
        pnlCard.SetBounds(pad,pnlHeader.Bottom+Px(8),right-pad,Px(104));
        lblUserInfo.SetBounds(Px(12),Px(10),pnlCard.Width-Px(24),Px(28));
        lblAccountDetail.SetBounds(Px(12),lblUserInfo.Bottom,pnlCard.Width-Px(24),Px(28));
        lblRoleDetail.SetBounds(Px(12),lblAccountDetail.Bottom,pnlCard.Width-Px(24),Px(26));
        lblNewPass.Location = new Point(pad,pnlCard.Bottom+Px(16));
        foreach (var b in new Button[] { btnGenerateRandom, btnCopyPassword, btnCancel, btnConfirm }) { b.AutoSize = false; b.Padding = new Padding(Px(14), 0, Px(14), 0); b.Size = new Size(TextRenderer.MeasureText(b.Text,b.Font).Width + Px(28), height); }
        QL_TapChi_WinForms.UI.Components.SearchFieldLayout.Place(txtNewPassword,this,new Rectangle(pad,lblNewPass.Bottom+gap,right-pad,Px(44)));
        var passwordRow=txtNewPassword.Parent!;
        _passwordValidation.Font=UITheme.FontBody;
        int validationHeight=_passwordValidation.Visible?TextRenderer.MeasureText(_passwordValidation.Text,_passwordValidation.Font,new Size(right-pad,int.MaxValue),TextFormatFlags.WordBreak).Height+gap:0;
        _passwordValidation.SetBounds(pad,passwordRow.Bottom+Px(3),right-pad,validationHeight);
        btnGenerateRandom.Location = new Point(pad, passwordRow.Bottom + validationHeight + gap); btnCopyPassword.Location = new Point(btnGenerateRandom.Right + gap, btnGenerateRandom.Top);
        lblSecurityNote.SetBounds(pad, btnCopyPassword.Bottom + Px(12), right - pad, Px(72));
        lblSecurityNote.Height = TextRenderer.MeasureText(lblSecurityNote.Text, lblSecurityNote.Font, new Size(Math.Max(1,lblSecurityNote.Width-lblSecurityNote.Padding.Horizontal),int.MaxValue), TextFormatFlags.WordBreak).Height + lblSecurityNote.Padding.Vertical + gap;
        int needed = lblSecurityNote.Bottom + Px(16) + pnlFooter.Height; if (ClientSize.Height != needed) ClientSize = new Size(ClientSize.Width, needed);
        btnConfirm.Location = new Point(pnlFooter.ClientSize.Width - pad - btnConfirm.Width, Px(12)); btnCancel.Location = new Point(btnConfirm.Left-gap-btnCancel.Width,Px(12));
    }
    private void GenerateRandomPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789@#$%&*!"; var value = new char[18];
        do { for (int n=0;n<value.Length;n++) value[n]=chars[RandomNumberGenerator.GetInt32(chars.Length)]; } while (!value.Any(char.IsUpper)||!value.Any(char.IsLower)||!value.Any(char.IsDigit));
        txtNewPassword.Text = new string(value);
    }
    private void CopyPassword()
    {
        if (!_ready||_uncertain||_busy) return;
        try { Clipboard.SetText(txtNewPassword.Text); } catch { MessageBox.Show(English?"Unable to copy password.":"Không thể sao chép mật khẩu.",Text); }
    }
    private async void BtnConfirm_Click(object? sender, EventArgs e)
    {
        if (!_ready||_busy||_uncertain||!Current||_revision==null) return;
        if (string.IsNullOrWhiteSpace(txtNewPassword.Text)||txtNewPassword.Text.Length<8||Encoding.UTF8.GetByteCount(txtNewPassword.Text)>72)
        { _passwordValidation.Text=English?"Use at least 8 characters and no more than 72 UTF-8 bytes.":"Mật khẩu cần từ 8 ký tự, tối đa 72 byte.";_passwordValidation.Visible=true;AdjustPasswordRowLayout();txtNewPassword.Focus();return; }
        if (MessageBox.Show(English?$"Reset password for #{_user.MaNguoiDung} · {_user.HoTen}? Previous sessions will end.":$"Đặt lại mật khẩu cho #{_user.MaNguoiDung} · {_user.HoTen}? Các phiên đăng nhập cũ sẽ kết thúc.",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
        _busy=true; SetReady(true); Cursor=Cursors.WaitCursor;
        try
        {
            var result=await AuthService.ResetUserPasswordAsync(_user.MaNguoiDung,_revision,txtNewPassword.Text,_generation,_actor);
            if(IsDisposed||Disposing)return;
            if (result.Success)
            {
                if (MessageBox.Show(English?"Password reset successfully. Copy the new password?":"Đã đặt lại mật khẩu. Sao chép mật khẩu mới?",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)
                    try { Clipboard.SetText(txtNewPassword.Text); } catch { MessageBox.Show(English?"Password saved, but copying failed.":"Mật khẩu đã lưu nhưng chưa sao chép được.",Text); }
                _busy=false; DialogResult=DialogResult.OK; Close(); return;
            }
            _uncertain=result.Uncertain;
            lblSecurityNote.Text=_uncertain?(English?"Result unknown. Do not repeat this request. Close and check the account before attempting a new reset.":"Chưa biết mật khẩu đã đổi hay chưa. Đóng cửa sổ và kiểm tra tài khoản trước khi đặt lại lần nữa."):result.Error;
            MessageBox.Show(lblSecurityNote.Text,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
        finally { if (!IsDisposed) { _busy=false; Cursor=Cursors.Default; SetReady(_ready&&Current); AdjustPasswordRowLayout(); } }
    }
}
