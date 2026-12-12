using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmLogin : Form
    {
        private Image? logoHuit = null;
        private bool _loginBusy;
        private bool _validationAttempted;
        private string _loginIssueKind="";

        public FrmLogin()
        {
            InitializeComponent();
            btnRecovery.LinkClicked += (_, _) => { using var recovery = new FrmNativeBak(recoveryMode: true); recovery.ShowDialog(this); txtPassword.Clear(); };
            btnCloseLogin.Click += (_, _) => { if (!_loginBusy) { DialogResult = DialogResult.Cancel; Close(); } };
            ControlBox = true;
            txtEmail.TextChanged += (_, _) => RefreshLoginValidation();
            txtPassword.TextChanged += (_, _) => RefreshLoginValidation();
            chkRememberAccount.CheckedChanged += (_, _) =>
            {
                if (!_loginBusy && !chkRememberAccount.Checked)
                {
                    LoginAccountStorage.Save(false, "");
                }
            };
            SetupCustomStyles();
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !UiDesignMode.IsActive)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
            }
            FormClosing += (_, e) => { if (_loginBusy) e.Cancel = true; };
            Disposed += (_, _) => { txtPassword.Clear(); logoHuit?.Dispose(); };
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            base.OnHandleDestroyed(e);
        }

        private void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            Text = isEn ? "System Login · Journal of Science and Technology" : "Đăng nhập";
            if (lblJournalTitle != null) lblJournalTitle.Text = isEn ? "JOURNAL OF SCIENCE AND TECHNOLOGY" : "TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ";
            if (lblJournalSub != null) lblJournalSub.Text = isEn ? "HUIT JOURNAL OF SCIENCE AND TECHNOLOGY" : "JOURNAL OF SCIENCE AND TECHNOLOGY";
            if (lblTagline != null) lblTagline.Visible = false;
            lblLoginHeading.Text = isEn ? "Sign in" : "Đăng nhập";
            if (lblEmail != null) lblEmail.Text = isEn ? "Username or email" : "Tên đăng nhập hoặc email";
            if (lblPassword != null) lblPassword.Text = isEn ? "Password" : "Mật khẩu";
            txtEmail.PlaceholderText = isEn ? "Enter username or email" : "Nhập tên đăng nhập hoặc email";
            txtPassword.PlaceholderText = isEn ? "Enter password" : "Nhập mật khẩu";
            if (chkRememberAccount != null) chkRememberAccount.Text = isEn ? "Remember account" : "Ghi nhớ tài khoản";
            if (btnLogin != null) btnLogin.Text = _loginBusy ? (isEn ? "Signing in…" : "Đang đăng nhập…") : (isEn ? "Sign in" : "Đăng nhập");
            btnCloseLogin.Text=isEn?"Close":"Đóng";
            btnRecovery.Text=isEn?"System recovery":"Phục hồi hệ thống";
            RefreshLoginValidation(false);
            CenterControls();
        }

        private void SetupCustomStyles()
        {
            try
            {
                string path1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "huit_logo.png");
                string path2 = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "huit_logo.png");
                string path = File.Exists(path1) ? path1 : (File.Exists(path2) ? path2 : "");
                if (!string.IsNullOrEmpty(path))
                {
                    using var stream = new MemoryStream(File.ReadAllBytes(path));
                    using var loadedLogo = Image.FromStream(stream);
                    logoHuit = new Bitmap(loadedLogo);
                }
            }
            catch { }

            if (pnlBadge != null)
            {
                pnlBadge.BackColor = Color.Transparent;
                pnlBadge.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                    int size = Math.Min(pnlBadge.Width, pnlBadge.Height) - 4;
                    if (size < 10) return;
                    int x = (pnlBadge.Width - size) / 2;
                    int y = (pnlBadge.Height - size) / 2;
                    var circleRect = new Rectangle(x, y, size, size);

                    using var brush = new SolidBrush(Color.White);
                    e.Graphics.FillEllipse(brush, circleRect);

                    if (logoHuit != null)
                    {
                        var state = e.Graphics.Save();
                        using var clipPath = new System.Drawing.Drawing2D.GraphicsPath();
                        clipPath.AddEllipse(circleRect);
                        e.Graphics.SetClip(clipPath);

                        int imgPadding = 2;
                        int innerW = size - (imgPadding * 2);
                        int innerH = size - (imgPadding * 2);
                        e.Graphics.DrawImage(logoHuit, x + imgPadding, y + imgPadding, innerW, innerH);
                        e.Graphics.Restore(state);
                    }
                    else
                    {
                        TextRenderer.DrawText(e.Graphics, "HUIT", new Font("Segoe UI", 12f, FontStyle.Bold), circleRect, UITheme.PrimaryDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }

                    using var pen = new Pen(Color.FromArgb(186, 230, 253), 2f);
                    e.Graphics.DrawEllipse(pen, circleRect);
                };
            }

            BackColor = Color.White;
            pnlHeader.BackColor = Color.FromArgb(239, 248, 255);
            lblJournalTitle.ForeColor = Color.FromArgb(3, 105, 161);
            lblJournalTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblJournalSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblJournalSub.Font = new Font("Segoe UI", 11F);
            lblLoginHeading.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblLoginHeading.ForeColor = Color.FromArgb(15, 23, 42);
            if (lblTagline != null) lblTagline.Visible = false;
            if (btnLogin != null)
            {
                UITheme.ApplyPrimaryButton(btnLogin);
                btnLogin.Click += BtnLogin_Click;
            }

            pnlCard.BorderStyle = BorderStyle.None;
            foreach (var hint in new Control?[] { lblAccountValidation, lblPasswordValidation, lblError })
            {
                if (hint != null && !pnlCard.Controls.Contains(hint))
                    pnlCard.Controls.Add(hint);
            }
            int P(int value) => (int)Math.Round(value * DeviceDpi / 96f);
            MinimumSize = new Size(P(480), P(500));
            ClientSize = new Size(P(600), P(550));
            foreach (var label in new[] {lblEmail, lblPassword}) { label.Font = new Font("Segoe UI",11F,FontStyle.Bold); label.UseMnemonic=false; }
            lblError.Font=new Font("Segoe UI",11F);lblError.UseMnemonic=false;
            txtEmail.Font=txtPassword.Font=new Font("Segoe UI",13F);
            lblAccountValidation.Font=lblPasswordValidation.Font=new Font("Segoe UI",11F);
            lblError.AutoSize=false;
            var (remember, savedAccount) = LoginAccountStorage.Load();
            if (remember && !string.IsNullOrWhiteSpace(savedAccount))
            {
                txtEmail.Text = savedAccount;
                if (chkRememberAccount != null) chkRememberAccount.Checked = true;
            }
            else
            {
                txtEmail.Text = "";
                if (chkRememberAccount != null) chkRememberAccount.Checked = false;
            }
            txtPassword.Text = "";

            Shown += (_, _) =>
            {
                if (IsDisposed) return;
                if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                }
                else
                {
                    txtEmail.Focus();
                }
            };

            Resize += (s, e) => CenterControls();
            CenterControls();
            QL_TapChi_WinForms.UI.Components.SearchPlaceholderWindow.Attach(txtPassword, allowPasswordCue: true);
        }

        private void CenterControls()
        {
            if (pnlHeader != null && pnlBadge != null && lblJournalTitle != null && lblJournalSub != null)
            {
                int P(int v) => (int)Math.Round(v * DeviceDpi / 96f);
                pnlBadge.Left = P(20);
                int left = pnlBadge.Right + P(12), width = Math.Max(P(180), pnlHeader.ClientSize.Width - left - P(16));
                foreach (var label in new[] { lblJournalTitle, lblJournalSub })
                {
                    label.AutoSize = false; label.AutoEllipsis = false; label.UseMnemonic = false;
                    label.Width = width; label.Left = left;
                    label.Height = TextRenderer.MeasureText(label.Text, label.Font, new Size(width, int.MaxValue),
                        TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + P(2);
                }
                int total = lblJournalTitle.Height + P(4) + lblJournalSub.Height;
                pnlHeader.Height = Math.Max(P(76), Math.Max(total, pnlBadge.Height) + P(20));
                lblJournalTitle.Top = (pnlHeader.Height - total) / 2;
                lblJournalSub.Top = lblJournalTitle.Bottom + P(4);
                pnlBadge.Top = (pnlHeader.Height - pnlBadge.Height) / 2;
                if (lblTagline != null) lblTagline.Visible = false;
            }
            if (pnlCard != null && pnlHeader != null)
            {
                int P(int v) => (int)Math.Round(v * DeviceDpi / 96f);
                pnlCard.Width=Math.Min(P(480),Math.Max(P(200),ClientSize.Width-P(40)));
                int width=pnlCard.Width-P(48);
                lblLoginHeading.SetBounds(P(24),P(16),width,P(42));
                int y=lblLoginHeading.Bottom+P(18);
                foreach(var pair in new[]{(lblEmail,txtEmail),(lblPassword,txtPassword)})
                {
                    pair.Item1.AutoSize=false;pair.Item1.SetBounds(P(24),y,width,Math.Max(P(24),pair.Item1.Font.Height+P(4)));
                    QL_TapChi_WinForms.UI.Components.SearchFieldLayout.Place(pair.Item2,pnlCard,new Rectangle(P(24),pair.Item1.Bottom+P(8),width,P(44)));
                    var inputFrame=pair.Item2.Parent!;
                    var hint=pair.Item2==txtEmail?lblAccountValidation:lblPasswordValidation;
                    hint.Visible=!string.IsNullOrWhiteSpace(hint.Text);
                    int hintHeight=hint.Visible?TextRenderer.MeasureText(hint.Text,hint.Font,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(4):0;
                    hint.SetBounds(P(24),inputFrame.Bottom+P(3),width,hintHeight);
                    y=inputFrame.Bottom+hintHeight+P(16);
                }
                if (chkRememberAccount != null)
                {
                    chkRememberAccount.SetBounds(P(24), y - P(4), width, P(26));
                    y = chkRememberAccount.Bottom + P(10);
                }
                lblError.Visible=_loginIssueKind=="Credentials"&&!string.IsNullOrWhiteSpace(lblError.Text);
                int errorHeight=lblError.Visible?TextRenderer.MeasureText(lblError.Text,lblError.Font,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(6):0;
                lblError.SetBounds(P(24),y,width,errorHeight);
                AccountDialogLayout.Button(btnLogin,true);btnLogin.Width=(width-P(12))/2;btnLogin.Location=new Point(P(24),lblError.Bottom+P(6));
                AccountDialogLayout.Button(btnCloseLogin,false);
                btnLogin.Height=P(44);
                btnCloseLogin.Size=btnLogin.Size;
                btnCloseLogin.Location=new Point(btnLogin.Right+P(12),btnLogin.Top);
                btnRecovery.SetBounds(P(24),btnCloseLogin.Bottom+P(10),width,P(28));
                pnlCard.Height=btnRecovery.Bottom+P(20);
                pnlCard.Left = Math.Max(P(12), (ClientSize.Width - pnlCard.Width) / 2);
                pnlCard.Top = pnlHeader.Bottom + Math.Max(P(12), (ClientSize.Height - pnlHeader.Height - pnlCard.Height) / 2);
                AutoScrollMinSize=new Size(0,pnlCard.Bottom+P(12));AutoScroll=true;
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Enter && txtEmail.ContainsFocus)
            {
                if (!_loginBusy) txtPassword.Focus();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            if(_loginBusy)return;
            bool success=await LoginAsync();
            if(!success&&!IsDisposed&&!_loginBusy&&(_loginIssueKind is "Network" or "Access")&&!string.IsNullOrWhiteSpace(lblError.Text))
            {
                using var message=new QL_TapChi_WinForms.UI.Components.WorkflowMessageDialog(lblError.Text,true);
                message.ShowDialog(this);
            }
        }
        private async Task<bool> LoginAsync()
        {
            if (_loginBusy || IsDisposed) return false;
            bool en=LanguageService.CurrentLanguage=="en";
            string account=txtEmail.Text.Trim(),password=txtPassword.Text;
            _validationAttempted=true;RefreshLoginValidation();
            if (account.Length==0 || password.Length==0)
            {_loginIssueKind="Fields";lblError.Text="";CenterControls();if(account.Length==0)txtEmail.Focus();else txtPassword.Focus();return false;}
            _loginIssueKind="";
            _loginBusy=true;txtEmail.ReadOnly=txtPassword.ReadOnly=true;btnLogin.Enabled=false;Cursor=Cursors.WaitCursor;
            btnCloseLogin.Enabled=false;btnRecovery.Enabled=false;
            if(chkRememberAccount!=null)chkRememberAccount.Enabled=false;
            lblError.ForeColor=UITheme.Primary;lblError.Text=en?"Checking credentials…":"Đang kiểm tra thông tin đăng nhập…";ApplyLanguage();
            try
            {
                bool success=await Task.Run(()=>AuthService.Login(account,password));
                if(IsDisposed)return false;
                if(success&&AuthService.IsLoggedIn&&AuthService.CurrentUser?.MaNguoiDung>0)
                {
                    LoginAccountStorage.Save(chkRememberAccount != null && chkRememberAccount.Checked, account);
                    txtPassword.Clear();_loginBusy=false;DialogResult=DialogResult.OK;Close();return true;
                }
                string error=AuthService.LastError??"";
                bool access=error.Contains("Desktop WinForms",StringComparison.OrdinalIgnoreCase)||error.Contains("Tác giả và Chuyên gia")||error.Contains("Editorial Board");
                bool network=error.Contains("kết nối",StringComparison.OrdinalIgnoreCase)||error.Contains("API",StringComparison.OrdinalIgnoreCase)||error.Contains("máy chủ",StringComparison.OrdinalIgnoreCase)||error.Contains("timeout",StringComparison.OrdinalIgnoreCase);
                lblError.ForeColor=UITheme.Danger;
                _loginIssueKind=access?"Access":network?"Network":"Credentials";
                lblError.Text=access?(en?"Authors and reviewers sign in on the website. This application is for journal staff.":"Tác giả và người phản biện đăng nhập trên Website. Ứng dụng này dành cho nhân viên tạp chí.")
                    :network?(en?"Unable to sign in. Check your connection and try again.":"Chưa đăng nhập được vào hệ thống. Kiểm tra kết nối và thử lại.")
                    :en?"Sign-in failed. Check your username/email and password.":string.IsNullOrWhiteSpace(error)?"Kiểm tra lại tên đăng nhập/email và mật khẩu.":error;
                return false;
            }
            catch(Exception){if(!IsDisposed){_loginIssueKind="Network";lblError.ForeColor=UITheme.Danger;lblError.Text=en?"Unable to sign in. Please try again.":"Chưa đăng nhập được. Vui lòng thử lại.";}return false;}
            finally
            {
                _loginBusy=false;
                if(!IsDisposed){txtEmail.ReadOnly=txtPassword.ReadOnly=false;if(chkRememberAccount!=null)chkRememberAccount.Enabled=true;btnLogin.Enabled=true;btnCloseLogin.Enabled=true;btnRecovery.Enabled=true;Cursor=Cursors.Default;ApplyLanguage();}
            }
        }
        private void RefreshLoginValidation(bool relayout=true)
        {
            bool en=LanguageService.CurrentLanguage=="en";
            lblAccountValidation.Text=_validationAttempted&&string.IsNullOrWhiteSpace(txtEmail.Text)?(en?"Enter your username or email.":"Nhập tên đăng nhập hoặc email."):"";
            lblPasswordValidation.Text=_validationAttempted&&txtPassword.Text.Length==0?(en?"Enter your password.":"Nhập mật khẩu."):"";
            if(!_loginBusy&&relayout){if(_loginIssueKind=="Credentials"){_loginIssueKind="";lblError.Text="";}CenterControls();}
        }
    }
}
