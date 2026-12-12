using System;



using System.Collections.Generic;



using System.Drawing;



using System.IO;



using System.Linq;



using System.Net.Http;



using System.Threading;



using System.Threading.Tasks;



using System.Windows.Forms;



using QL_TapChi_WinForms.Models;

using QL_TapChi_WinForms.Services;



using QL_TapChi_WinForms.UI.Components;



using QL_TapChi_WinForms.UI.Styles;



using QL_TapChi_WinForms.UI.Views;



namespace QL_TapChi_WinForms.UI.Forms



{



    public partial class FrmMain : Form



    {



        private Button? _activeNavButton = null;



        private UserControl? _currentView = null;



        private string _currentKey = "Dashboard";



        // Thanh trạng thái chân trang & giám sát kết nối API



        private Panel? _pnlStatusBar;



        private Label? _lblSystemStatus;



        private Label? _lblShortcutHints;



        private Label? _lblApiHealth;



        private ToolTip? _ttHealth;



        private System.Windows.Forms.Timer? _apiHealthTimer;



        private bool _isCheckingApiHealth;



        private long _lastLatencyMs;



        private bool _lastApiHealthOk;



        private bool _hasApiHealthChecked;



        // Cơ chế Real-time "Nhịp tim siêu nhẹ" (Micro-Pulse Delta Check) cho thông báo



        private System.Windows.Forms.Timer? _notificationPulseTimer;



        private bool _isCheckingNotificationPulse;



        // Vai trò đang dùng trên giao diện: Editor, EIC hoặc Admin.



        private string _activeRoleMode = "Editor";



        public string ActiveRoleMode => _activeRoleMode;



        public UserControl? CurrentView => _currentView;



        public string CurrentKey => _currentKey;



        // Bộ nhớ đệm các màn hình giao diện



        private UcDashboard? _viewDashboard;



        private UcEicDashboard? _viewEicDashboard;



        private UcAdminDashboard? _viewAdminDashboard;



        private UcQuanLyBaiBao? _viewBaiBao;



        private UcQuanLyBaiBao? _viewPublished;



        private UcQuanLyNguoiDung? _viewNguoiDung;



        private UcQuanLyPhanBien? _viewPhanBien;



        private UcQuanLySoTapChi? _viewSoTapChi;



        private UcThongKeBaoCao? _viewThongKe;



        private UcSaoLuuPhucHoi? _viewSaoLuu;



        private UcQuanLyChuyenNganh? _viewChuyenNganh;



        private readonly HashSet<string> _loadedViews = new();
        private long _loadedDataRevision = -1;



        private Image? logoHuit = null;



        private ContextMenuStrip? _userContextMenu;



        public FrmMain()



        {

            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            {
                InitializeComponent();
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);
                return;
            }



            var availableRoles = AuthService.GetAvailableWorkRoleKeys();



            if (availableRoles.Contains(AuthService.ActiveRoleMode))



            {



                _activeRoleMode = AuthService.ActiveRoleMode;



            }



            else if (availableRoles.Contains("EIC"))



            {



                _activeRoleMode = "EIC";



            }



            else if (availableRoles.Contains("Editor"))



            {



                _activeRoleMode = "Editor";



            }



            else if (availableRoles.Contains("Admin"))



            {



                _activeRoleMode = "Admin";



            }



            else if (availableRoles.Count > 0)



            {



                _activeRoleMode = availableRoles[0];



            }



            else



            {



                _activeRoleMode = "Editor";



            }



            AuthService.ActiveRoleMode = _activeRoleMode;



            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);



            UpdateStyles();



            KeyPreview = true;



            InitializeComponent();
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            QL_TapChi_WinForms.UI.Styles.RefreshActionPresentation.Apply(this);



                        btnNavPublished.Click += (_, _) => NavigateTo("Published");



            SetupStatusBar();



            SetupCustomEvents();
            ConfigureWorkspaceShell();

            flpSidebar.ClientSizeChanged += (_, _) => ResizeWorkspaceSidebarButtons();

            flpSidebar.DpiChangedAfterParent += (_, _) => ResizeWorkspaceSidebarButtons();



            if (!DesignMode)



            {



                LanguageService.OnLanguageChanged += SetupHeaderAndMenu;



                AuthService.OnRoleModeChanged += HandleRoleModeChanged;



                JournalApiClient.OnSessionExpired += HandleSessionExpired;



                SetupHeaderAndMenu();



            }



        }



        protected override void OnHandleDestroyed(EventArgs e)



        {
            if (RecreatingHandle) { base.OnHandleDestroyed(e); return; }




            _notificationPulseTimer?.Stop();



            _notificationPulseTimer?.Dispose();



            _notificationPulseTimer = null;



            _apiHealthTimer?.Stop();



            _apiHealthTimer?.Dispose();



            _apiHealthTimer = null;



            _ttHealth?.Dispose();



            _ttHealth = null;



            _ttUser?.Dispose();



            _ttUser = null;



            LanguageService.OnLanguageChanged -= SetupHeaderAndMenu;



            AuthService.OnRoleModeChanged -= HandleRoleModeChanged;



            JournalApiClient.OnSessionExpired -= HandleSessionExpired;



            base.OnHandleDestroyed(e);



        }



        protected override void OnActivated(EventArgs e)



        {



            base.OnActivated(e);



            _ = CheckNotificationPulseAsync();



        }



        private ToolTip? _ttUser;



        private void SetupCustomEvents()



        {



            SetupHeaderLogo();



            if (btnFlagVN != null) btnFlagVN.Click += (s, e) => LanguageService.SetLanguage("vi");



            if (btnFlagEN != null) btnFlagEN.Click += (s, e) => LanguageService.SetLanguage("en");



            if (btnLogout != null)



            {



                btnLogout.Click += BtnLogout_Click;



                AlignHeaderLogoutButton();



            }



            if (pnlHeaderRight != null)



            {



                pnlHeaderRight.Layout += (s, e) => AlignHeaderLogoutButton();



            }



            pnlLang.Layout += (s, e) => AlignHeaderLogoutButton();



            DpiChanged += (s, e) => AlignHeaderLogoutButton();



            if (pnlSidebar != null)



            {



                pnlSidebar.Paint += (s, e) =>



                {



                    using var pen = new Pen(UITheme.SidebarBorder, 1);



                    e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);



                };



            }



            if (pnlHeaderAvatar != null)



            {



                pnlHeaderAvatar.Cursor = Cursors.Hand;



                pnlHeaderAvatar.Paint += (s, e) => DrawHeaderAvatar(e.Graphics, pnlHeaderAvatar.ClientRectangle);



                pnlHeaderAvatar.Click += (s, e) => ShowUserContextMenu(pnlHeaderAvatar);



            }



            if (pnlUserInfo != null)



            {



                pnlUserInfo.Cursor = Cursors.Hand;



                pnlUserInfo.Click += (s, e) => ShowUserContextMenu(pnlUserInfo);



            }



            if (lblUserName != null)



            {



                lblUserName.Cursor = Cursors.Hand;



                lblUserName.Click += (s, e) => ShowUserContextMenu(lblUserName);



            }



            if (lblUserRole != null)



            {



                lblUserRole.Cursor = Cursors.Hand;



                lblUserRole.Click += (s, e) => ShowUserContextMenu(lblUserRole);



            }



            _ttUser = new ToolTip();



            if (btnNotification != null)



            {



                btnNotification.Click += BtnNotification_Click;



            }



            NotificationService.OnNotificationsChanged += UpdateNotificationBadge;
            JournalApiClient.OnDataCommandCompleted += OnNotificationDataCommandCompleted;



            UpdateNotificationBadge();



            // Đăng ký sự kiện chuyển mục thanh điều hướng



            btnNavDashboard.Click += (s, e) => NavigateTo("Dashboard");



            btnNavEicApprovals.Click += (s, e) => NavigateTo("EicDashboard");



            btnNavBaiBao.Click += (s, e) => NavigateTo("BaiBao");



            btnNavPhanBien.Click += (s, e) => NavigateTo("PhanBien");



            btnNavSoTapChi.Click += (s, e) => NavigateTo("SoTapChi");



            btnNavChuyenNganh.Click += (s, e) => NavigateTo("ChuyenNganh");



            btnNavThongKe.Click += (s, e) => NavigateTo("ThongKe");



            btnNavAdminDashboard.Click += (s, e) => NavigateTo("AdminDashboard");



            btnNavNguoiDung.Click += (s, e) => NavigateTo("NguoiDung");



            btnNavSaoLuu.Click += (s, e) => NavigateTo("SaoLuu");



            // Vẽ vạch chỉ thị mục đang chọn ở mép trái nút bấm



            var allNavButtons = new[]



            {



                btnNavDashboard, btnNavEicApprovals, btnNavBaiBao, btnNavPublished, btnNavPhanBien, btnNavSoTapChi,



                btnNavChuyenNganh, btnNavAdminDashboard,



                btnNavNguoiDung, btnNavSaoLuu



            };



            foreach (var btn in allNavButtons)



            {



                btn.UseMnemonic = false;



                btn.Paint += (s, e) =>



                {



                    if (s is Button b && b == _activeNavButton)



                    {



                        using var barBrush = new SolidBrush(UITheme.PrimaryDark);



                        e.Graphics.FillRectangle(barBrush, 0, 4, 4, b.Height - 8);



                    }



                };



            }



            var secFont = UITheme.FontSmallBold;



            if (lblSecWorkflow != null) { lblSecWorkflow.UseMnemonic = false; lblSecWorkflow.Font = secFont; }



            if (lblSecAcademic != null) { lblSecAcademic.UseMnemonic = false; lblSecAcademic.Font = secFont; }



            if (lblSecSystem != null) { lblSecSystem.UseMnemonic = false; lblSecSystem.Font = secFont; }



            if (lblSecData != null) { lblSecData.UseMnemonic = false; lblSecData.Font = secFont; }



        }



        private void SetupHeaderLogo()



        {



            try



            {



                string path1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "huit_logo.png");



                string path2 = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "huit_logo.png");



                string path = File.Exists(path1) ? path1 : (File.Exists(path2) ? path2 : "");



                if (!string.IsNullOrEmpty(path))



                {



                    using var stream = new MemoryStream(File.ReadAllBytes(path));



                    logoHuit = Image.FromStream(stream);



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



                        TextRenderer.DrawText(e.Graphics, "HUIT", new Font("Segoe UI", 10f, FontStyle.Bold), circleRect, UITheme.PrimaryDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);



                    }



                    using var pen = new Pen(Color.FromArgb(186, 230, 253), 2f);



                    e.Graphics.DrawEllipse(pen, circleRect);



                };



            }



        }



        private void OpenProfileDialog(object? s, EventArgs e)



        {



            using var frm = new FrmThongTinCaNhanDialog();



            if (frm.ShowDialog(this) == DialogResult.OK)



            {



                SetupHeaderAndMenu();



                pnlHeaderAvatar?.Invalidate();



            }



        }



        private void ShowUserContextMenu(Control anchor)



        {



            _userContextMenu?.Dispose();



            _userContextMenu = new QL_TapChi_WinForms.UI.Components.JournalContextMenu



            {



                Font = UITheme.FontBody,



                ShowImageMargin = true,



                ShowCheckMargin = true



            };



            bool isEn = LanguageService.CurrentLanguage == "en";



            var itemProfile = new ToolStripMenuItem(isEn ? "Profile" : "Thông tin cá nhân", null, OpenProfileDialog);



            _userContextMenu.Items.Add(itemProfile);




            var availableRoles = AuthService.GetAvailableWorkRoleKeys();



            if (availableRoles.Count > 1)



            {



                _userContextMenu.Items.Add(new ToolStripSeparator());



                var headerRole = new ToolStripMenuItem(isEn ? "Working role" : "Vai trò làm việc")



                {



                    Enabled = false,



                    ForeColor = Color.FromArgb(100, 116, 139)



                };



                _userContextMenu.Items.Add(headerRole);



                foreach (var roleKey in availableRoles)



                {



                    var itemRole = new ToolStripMenuItem(AuthService.GetRoleDisplayName(roleKey), null, (s, e) => SwitchRoleMode(roleKey))



                    {



                        Checked = (_activeRoleMode == roleKey),



                        CheckOnClick = false



                    };



                    _userContextMenu.Items.Add(itemRole);



                }



            }



            _userContextMenu.Items.Add(new ToolStripSeparator());



            var itemLogout = new ToolStripMenuItem(isEn ? "Sign out" : "Đăng xuất", null, BtnLogout_Click)



            {



                ForeColor = Color.FromArgb(220, 38, 38)



            };



            _userContextMenu.Items.Add(itemLogout);



            _userContextMenu.Show(anchor, new Point(0, anchor.Height + 2));



        }



        public void SwitchRoleMode(string targetRole)



        {



            var availableRoles = AuthService.GetAvailableWorkRoleKeys();



            if (!availableRoles.Contains(targetRole)) return;



            if (_activeRoleMode == targetRole) return;



            if (_currentView is UcQuanLyChuyenNganh category && !category.CanLeaveCategoryWorkspace()) return;

            _activeRoleMode = targetRole;



            AuthService.ActiveRoleMode = targetRole;



            NotificationService.ClearCache();



            // Đóng tất cả các form con đang mở (ngoại trừ FrmMain) để tránh giữ quyền của vai trò cũ



            var openForms = Application.OpenForms.Cast<Form>().Where(f => f != this).ToList();



            foreach (var f in openForms)



            {



                try



                {



                    f.Close();



                }



                catch { }



            }



            // Dọn dẹp toàn bộ bộ nhớ đệm các view để tránh giữ lại quyền hoặc dữ liệu cũ



            if (_viewDashboard != null) { pnlContent.Controls.Remove(_viewDashboard); _viewDashboard.Dispose(); _viewDashboard = null; }



            if (_viewEicDashboard != null) { pnlContent.Controls.Remove(_viewEicDashboard); _viewEicDashboard.Dispose(); _viewEicDashboard = null; }



            if (_viewAdminDashboard != null) { pnlContent.Controls.Remove(_viewAdminDashboard); _viewAdminDashboard.Dispose(); _viewAdminDashboard = null; }



            DisposeIntakeView();
            if (_viewBaiBao != null) { pnlContent.Controls.Remove(_viewBaiBao); _viewBaiBao.Dispose(); _viewBaiBao = null; }



            if (_viewPublished != null) { pnlContent.Controls.Remove(_viewPublished); _viewPublished.Dispose(); _viewPublished = null; }



            if (_viewNguoiDung != null) { pnlContent.Controls.Remove(_viewNguoiDung); _viewNguoiDung.Dispose(); _viewNguoiDung = null; }



            if (_viewPhanBien != null) { pnlContent.Controls.Remove(_viewPhanBien); _viewPhanBien.Dispose(); _viewPhanBien = null; }



            if (_viewSoTapChi != null) { pnlContent.Controls.Remove(_viewSoTapChi); _viewSoTapChi.Dispose(); _viewSoTapChi = null; }



            if (_viewThongKe != null) { pnlContent.Controls.Remove(_viewThongKe); _viewThongKe.Dispose(); _viewThongKe = null; }



            if (_viewSaoLuu != null) { pnlContent.Controls.Remove(_viewSaoLuu); _viewSaoLuu.Dispose(); _viewSaoLuu = null; }



            if (_viewChuyenNganh != null) { pnlContent.Controls.Remove(_viewChuyenNganh); _viewChuyenNganh.Dispose(); _viewChuyenNganh = null; }



            pnlContent.Controls.Clear();



            _currentView = null;



            _currentKey = "";



            _loadedViews.Clear();



            SetupHeaderAndMenu();



            var defaultSec = WorkspaceService.GetDefaultSection();



            if (defaultSec.HasValue)



                NavigateTo(defaultSec.Value);



            else if (_activeRoleMode == "Admin")



                NavigateTo("AdminDashboard");



            else if (_activeRoleMode == "EIC")



                NavigateTo("EicOverview");



            else



                NavigateTo("Dashboard");



        }



        private void HandleRoleModeChanged()



        {



            if (IsDisposed) return;



            if (InvokeRequired)



            {



                BeginInvoke(new Action(HandleRoleModeChanged));



                return;



            }



            if (_activeRoleMode != AuthService.ActiveRoleMode)



            {



                _activeRoleMode = AuthService.ActiveRoleMode;



                // Dọn dẹp toàn bộ bộ nhớ đệm các view để tránh giữ lại quyền hoặc dữ liệu cũ



                if (_viewDashboard != null) { pnlContent.Controls.Remove(_viewDashboard); _viewDashboard.Dispose(); _viewDashboard = null; }



                if (_viewEicDashboard != null) { pnlContent.Controls.Remove(_viewEicDashboard); _viewEicDashboard.Dispose(); _viewEicDashboard = null; }



                if (_viewAdminDashboard != null) { pnlContent.Controls.Remove(_viewAdminDashboard); _viewAdminDashboard.Dispose(); _viewAdminDashboard = null; }



                DisposeIntakeView();
                if (_viewBaiBao != null) { pnlContent.Controls.Remove(_viewBaiBao); _viewBaiBao.Dispose(); _viewBaiBao = null; }



                if (_viewPublished != null) { pnlContent.Controls.Remove(_viewPublished); _viewPublished.Dispose(); _viewPublished = null; }



                if (_viewNguoiDung != null) { pnlContent.Controls.Remove(_viewNguoiDung); _viewNguoiDung.Dispose(); _viewNguoiDung = null; }



                if (_viewPhanBien != null) { pnlContent.Controls.Remove(_viewPhanBien); _viewPhanBien.Dispose(); _viewPhanBien = null; }



                if (_viewSoTapChi != null) { pnlContent.Controls.Remove(_viewSoTapChi); _viewSoTapChi.Dispose(); _viewSoTapChi = null; }



                if (_viewThongKe != null) { pnlContent.Controls.Remove(_viewThongKe); _viewThongKe.Dispose(); _viewThongKe = null; }



                if (_viewSaoLuu != null) { pnlContent.Controls.Remove(_viewSaoLuu); _viewSaoLuu.Dispose(); _viewSaoLuu = null; }



                if (_viewChuyenNganh != null) { pnlContent.Controls.Remove(_viewChuyenNganh); _viewChuyenNganh.Dispose(); _viewChuyenNganh = null; }



                pnlContent.Controls.Clear();



                _currentView = null;



                _currentKey = "";



                _loadedViews.Clear();



                SetupHeaderAndMenu();



                var defaultSec = WorkspaceService.GetDefaultSection();



                if (defaultSec.HasValue)



                    NavigateTo(defaultSec.Value);



                else if (_activeRoleMode == "Admin")



                    NavigateTo("AdminDashboard");



                else if (_activeRoleMode == "EIC")



                    NavigateTo("EicOverview");



                else



                    NavigateTo("Dashboard");



            }



        }



        protected override void OnFormClosed(FormClosedEventArgs e)



        {



            DisposeIntakeView();
            base.OnFormClosed(e);



            LanguageService.OnLanguageChanged -= SetupHeaderAndMenu;



            AuthService.OnRoleModeChanged -= HandleRoleModeChanged;



            NotificationService.OnNotificationsChanged -= UpdateNotificationBadge;
            JournalApiClient.OnDataCommandCompleted -= OnNotificationDataCommandCompleted;



            _userContextMenu?.Dispose();



        }



        private readonly Dictionary<WorkspaceSection, Button> _sectionButtons = new();



        private readonly List<Button> _dynamicSidebarButtons = new();

        private bool _resizingWorkspaceSidebar;



        private void SetupHeaderAndMenu()



        {



            if (DesignMode) return;



            UpdateNotificationBadge();



            Text = (LanguageService.CurrentLanguage == "en")



                ? "Journal of Science and Technology Management System (JST)"



                : "Hệ thống Quản lý Tạp chí Khoa học và Công nghệ (JST)";



            if (lblTitle != null) lblTitle.Text = LanguageService.Get("AppTitle");



            if (btnLogout != null)



            {



                btnLogout.Font = UITheme.FontBodyBold;
                ApplyWorkspaceLogoutStyle();



                btnLogout.Text = LanguageService.Get("Logout");



                AlignHeaderLogoutButton();



            }



            if (btnFlagVN != null) btnFlagVN.IsActive = (LanguageService.CurrentLanguage == "vi");



            if (btnFlagEN != null) btnFlagEN.IsActive = (LanguageService.CurrentLanguage == "en");



            if (pnlHeader != null) pnlHeader.BackColor = UITheme.HeaderBg;



            // Header role badge: strictly reflect AuthService.CurrentWorkRole



            var currentRole = AuthService.CurrentWorkRole;



            if (lblRoleBadge != null)



            {



                if (currentRole == JournalWorkRole.EditorInChief)



                {



                    lblRoleBadge.Text = LanguageService.Get("Role_EIC");



                    lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;



                }



                else if (currentRole == JournalWorkRole.Administrator)



                {



                    lblRoleBadge.Text = LanguageService.Get("RoleAdmin");



                    lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;



                }



                else



                {



                    lblRoleBadge.Text = LanguageService.Get("RoleEditor");



                    lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;



                }



            }



            if (lblUserName != null)



            {



                lblUserName.ForeColor = Color.White;
                lblUserName.Font = UITheme.FontBodyBold;
                lblUserName.Text = !string.IsNullOrEmpty(AuthService.CurrentUser?.HoTen)



                    ? AuthService.CurrentUser.HoTen



                    : (currentRole == JournalWorkRole.Administrator ? (LanguageService.CurrentLanguage == "en" ? "Journal Administrator" : "Quản trị Tạp chí") : (currentRole == JournalWorkRole.EditorInChief ? (LanguageService.CurrentLanguage == "en" ? "Editor-in-Chief" : "Tổng biên tập") : (LanguageService.CurrentLanguage == "en" ? "Editorial Secretariat" : "Ban Thư Ký Tòa Soạn")));



            }



            if (lblUserRole != null)



            {



                var availableRoles = AuthService.GetAvailableWorkRoleKeys();



                bool canSwitch = availableRoles.Count > 1;



                string roleDisplay = AuthService.GetRoleDisplayName(_activeRoleMode);



                lblUserRole.Text = canSwitch ? $"{roleDisplay} ▾" : roleDisplay;
                lblUserRole.ForeColor = Color.White;
                lblUserRole.Font = UITheme.FontBody;



                lblUserRole.Cursor = canSwitch ? Cursors.Hand : Cursors.Default;



            }



            if (_ttUser != null)



            {



                string userMenuHint = LanguageService.CurrentLanguage == "en" ? "Click to view profile or switch workspace role" : "Bấm để xem thông tin cá nhân hoặc đổi vai trò làm việc";



                if (pnlUserInfo != null) _ttUser.SetToolTip(pnlUserInfo, userMenuHint);



                if (lblUserName != null) _ttUser.SetToolTip(lblUserName, lblUserName.Text + "\n" + userMenuHint);



                if (lblUserRole != null) _ttUser.SetToolTip(lblUserRole, userMenuHint);



                if (pnlHeaderAvatar != null) _ttUser.SetToolTip(pnlHeaderAvatar, userMenuHint);



                if (btnNotification != null) _ttUser.SetToolTip(btnNotification, NotificationBadgeHint());



            }



            pnlHeaderAvatar?.Invalidate();



            // Populate Sidebar dynamically from WorkspaceService.GetMenu()



            PopulateSidebarFromWorkspace();



            if (_currentView == null)



            {



                var defSec = WorkspaceService.GetDefaultSection();



                if (defSec.HasValue)



                {



                    NavigateTo(defSec.Value);



                }



                else if (currentRole == JournalWorkRole.Administrator)



                {



                    NavigateTo(WorkspaceSection.AdminOverview);



                }



                else if (currentRole == JournalWorkRole.EditorInChief)



                {



                    NavigateTo(WorkspaceSection.EicOverview);



                }



                else



                {



                    NavigateTo(WorkspaceSection.EditorOverview);



                }



            }



            else



            {



                HighlightNavButton(_currentKey);



            }



            if (_lblSystemStatus != null) _lblSystemStatus.Text = LanguageService.Get("Status_Ready");



            if (_lblShortcutHints != null) _lblShortcutHints.Text = LanguageService.Get("Status_ShortcutHints");



            if (_ttHealth != null && _lblApiHealth != null) _ttHealth.SetToolTip(_lblApiHealth, LanguageService.Get("Status_ApiTooltip"));



            UpdateApiHealthDisplay();



            UpdateStatusBarLayout();



        }



        private void PopulateSidebarFromWorkspace()



        {



            if (flpSidebar == null) return;



            flpSidebar.SuspendLayout();



            // Hide old hardcoded controls to avoid duplicate controls in the sidebar



            if (btnNavDashboard != null) btnNavDashboard.Visible = false;



            if (btnNavEicApprovals != null) btnNavEicApprovals.Visible = false;



            if (btnNavBaiBao != null) btnNavBaiBao.Visible = false;



            if (btnNavPhanBien != null) btnNavPhanBien.Visible = false;



            if (btnNavSoTapChi != null) btnNavSoTapChi.Visible = false;



            if (btnNavPublished != null) btnNavPublished.Visible = false;



            if (btnNavChuyenNganh != null) btnNavChuyenNganh.Visible = false;



            if (btnNavThongKe != null) btnNavThongKe.Visible = false;



            if (btnNavAdminDashboard != null) btnNavAdminDashboard.Visible = false;



            if (btnNavNguoiDung != null) btnNavNguoiDung.Visible = false;



            if (btnNavSaoLuu != null) btnNavSaoLuu.Visible = false;



            if (lblSecWorkflow != null) lblSecWorkflow.Visible = false;



            if (lblSecAcademic != null) lblSecAcademic.Visible = false;



            if (lblSecSystem != null) lblSecSystem.Visible = false;



            if (lblSecData != null) lblSecData.Visible = false;



            // Dispose old dynamic buttons



            foreach (var b in _dynamicSidebarButtons)



            {



                flpSidebar.Controls.Remove(b);



                b.Dispose();



            }



            _dynamicSidebarButtons.Clear();



            _sectionButtons.Clear();



            var menu = WorkspaceService.GetMenu().Where(item => QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesSection(item.Section));



            string lang = LanguageService.CurrentLanguage;



            foreach (var item in menu)



            {



                // Unavailable items are hidden or displayed disabled with limitation tooltip



                if (item.Availability == WorkspaceAvailability.Unavailable)



                {



                    // Per contract: Unavailable is hidden from main workflow sidebar to avoid fake views



                    continue;



                }



                var btn = new Button



                {



                    Size = new Size(1, (int)Math.Round(48 * flpSidebar.DeviceDpi / 96.0)),



                    AutoEllipsis = false,



                    Margin = new Padding(0, 0, 0, 2),



                    Padding = new Padding(20, 0, 10, 0),



                    FlatStyle = FlatStyle.Flat,



                    TextAlign = ContentAlignment.MiddleLeft,



                    Font = UITheme.FontBody,



                    ForeColor = UITheme.SidebarText,



                    BackColor = Color.Transparent,



                    Cursor = Cursors.Hand,



                    UseMnemonic = false,



                    Tag = item.Section,



                    Text = item.GetTitle(lang)



                };



                btn.FlatAppearance.BorderSize = 0;



                btn.FlatAppearance.MouseOverBackColor = UITheme.SidebarHover;



                string itemTitle = item.GetTitle(lang);
                string tooltip = itemTitle;
                if (item.Availability == WorkspaceAvailability.Limited && !string.IsNullOrEmpty(item.GetLimitation(lang)))



                {



                    tooltip += $" ({item.GetLimitation(lang)})";
                }
                _ttUser?.SetToolTip(btn, tooltip);



                btn.Paint += (s, e) =>



                {



                    if (s is Button b && b == _activeNavButton)



                    {



                        using var barBrush = new SolidBrush(UITheme.PrimaryDark);



                        e.Graphics.FillRectangle(barBrush, 0, 4, 4, b.Height - 8);



                    }



                };



                var sec = item.Section;



                btn.Click += (s, e) => NavigateTo(sec);



                _sectionButtons[sec] = btn;



                _dynamicSidebarButtons.Add(btn);



                flpSidebar.Controls.Add(btn);



            }



            flpSidebar.ResumeLayout(true);

            ResizeWorkspaceSidebarButtons();



        }



        private void ResizeWorkspaceSidebarButtons()

        {

            if (_resizingWorkspaceSidebar || flpSidebar == null || flpSidebar.IsDisposed) return;

            _resizingWorkspaceSidebar = true;

            try

            {

                // ClientSize already excludes a visible native scrollbar. No fixed minimum:

                // it would reintroduce horizontal scrolling in a narrow/scaled sidebar.

                for (int pass = 0; pass < 3; pass++)

                {

                    int available = Math.Max(1, flpSidebar.ClientSize.Width - flpSidebar.Padding.Horizontal - 2);

                    foreach (var button in _dynamicSidebarButtons)

                    {

                        if (button.IsDisposed) continue;

                        int width = Math.Max(1, available - button.Margin.Horizontal);

                        if (button.Width != width) button.Width = width;
                        int textWidth = Math.Max(1, width - button.Padding.Horizontal);
                        int textHeight = TextRenderer.MeasureText(button.Text, UITheme.FontBodyBold, new Size(textWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                        button.Height = Math.Max((int)Math.Round(48 * DeviceDpi / 96.0), textHeight + (int)Math.Round(16 * DeviceDpi / 96.0));

                    }

                    flpSidebar.PerformLayout();

                }

            }

            finally { _resizingWorkspaceSidebar = false; }

        }



        private void HighlightNavButton(string key)



        {



            Button? target = null;



            if (Enum.TryParse<WorkspaceSection>(key, out var sec) && _sectionButtons.TryGetValue(sec, out var btnSec))



            {



                target = btnSec;



            }



            _activeNavButton = target;



            foreach (var btn in _dynamicSidebarButtons)



            {



                if (btn == target)



                {



                    btn.BackColor = UITheme.SidebarActive;
                    btn.FlatAppearance.MouseOverBackColor = UITheme.SidebarActive;
                    btn.FlatAppearance.MouseDownBackColor = UITheme.Sky200;



                    btn.ForeColor = UITheme.SidebarTextActive;



                    btn.Font = UITheme.FontBodyBold;



                }



                else



                {



                    btn.BackColor = Color.Transparent;
                    btn.FlatAppearance.MouseOverBackColor = UITheme.SidebarHover;
                    btn.FlatAppearance.MouseDownBackColor = UITheme.Sky100;



                    btn.ForeColor = UITheme.SidebarText;



                    btn.Font = UITheme.FontBody;



                }



                btn.Invalidate();



            }



        }



        public void NavigateTo(string key)



        {



            string mainKey = key.Contains(":") ? key.Split(new[] { ':' })[0] : key;



            string? subFilter = key.Contains(":") ? key.Split(new[] { ':' })[1] : null;



            WorkspaceSection sec = mainKey switch



            {



                "Dashboard" or "EditorOverview" => WorkspaceSection.EditorOverview,



                "Intake" => WorkspaceSection.Intake,



                "PeerReview" or "PhanBien" => WorkspaceSection.PeerReview,



                "Revisions" => WorkspaceSection.Revisions,



                "Copyediting" => WorkspaceSection.Copyediting,



                "IssuePreparation" or "SoTapChi" or "QuanLySoTapChi" =>



                    AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? WorkspaceSection.IssueApproval : WorkspaceSection.IssuePreparation,



                "Categories" or "ChuyenNganh" or "QuanLyChuyenNganh" => WorkspaceSection.Categories,



                "Reports" or "ThongKe" => WorkspaceSection.Reports,

                "EicOverview" => WorkspaceSection.EicOverview,



                "EicDashboard" or "Decisions" => WorkspaceSection.Decisions,



                "Disputes" => WorkspaceSection.Disputes,



                "ProductionDossiers" => WorkspaceSection.ProductionDossiers,



                "IssueApproval" => WorkspaceSection.IssueApproval,



                "Published" or "BaiBaoDaXuatBan" or "XuatBan" or "DaXuatBan" => WorkspaceSection.Published,



                "AdminDashboard" or "AdminOverview" => WorkspaceSection.AdminOverview,



                "Accounts" or "NguoiDung" or "QuanLyNguoiDung" => WorkspaceSection.Accounts,
                "Backups" or "SaoLuu" or "BackupRestore" => WorkspaceSection.Backups,



                "BaiBao" or "QuanLyBaiBao" =>



                    AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? WorkspaceSection.Decisions : WorkspaceSection.Intake,



                _ => WorkspaceService.GetDefaultSection() ?? WorkspaceSection.EditorOverview



            };



            if (AuthService.CurrentWorkRole == JournalWorkRole.Editor && mainKey is "BaiBao" or "QuanLyBaiBao"

                && !string.IsNullOrWhiteSpace(subFilter))

            {

                if (subFilter.Contains("chế bản", StringComparison.OrdinalIgnoreCase)) sec = WorkspaceSection.Copyediting;

                else if (subFilter.Contains("quyết định", StringComparison.OrdinalIgnoreCase)

                    || subFilter.Contains("chỉnh sửa", StringComparison.OrdinalIgnoreCase)

                    || subFilter.Contains("bản sửa", StringComparison.OrdinalIgnoreCase)) sec = WorkspaceSection.Revisions;

                else if (subFilter.Contains("phản biện", StringComparison.OrdinalIgnoreCase)

                    || subFilter.Contains("pb2", StringComparison.OrdinalIgnoreCase)) sec = WorkspaceSection.PeerReview;

            }

            NavigateTo(sec, subFilter);



        }



        public void NavigateTo(WorkspaceSection section, string? subFilter = null)



        {



            if (!QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesSection(section) || !WorkspaceService.CanOpen(section))



            {



                var def = WorkspaceService.GetDefaultSection();



                if (def.HasValue && def.Value != section && WorkspaceService.CanOpen(def.Value))



                {



                    NavigateTo(def.Value, subFilter);



                }



                return;



            }



            if (section == WorkspaceSection.InvitationTemplates && InvitationTemplateService.CanOpen)
            {
                OpenInvitationTemplates();
                return;
            }

            if (_currentView is UcQuanLyChuyenNganh category && section != WorkspaceSection.Categories
                && !category.CanLeaveCategoryWorkspace()) return;

            string mainKey = section.ToString();



            _currentKey = mainKey;



            HighlightNavButton(mainKey);



            UserControl targetView;



            switch (section)



            {



                case WorkspaceSection.EditorOverview:



                    targetView = _viewDashboard ??= CreateDashboard();



                    break;



                case WorkspaceSection.Intake:
                    targetView = _viewIntake ??= CreateIntakeView();
                    break;



                case WorkspaceSection.Revisions:



                case WorkspaceSection.Copyediting:



                    targetView = _viewBaiBao ??= new UcQuanLyBaiBao(isPublishedOnly: false);



                    break;



                case WorkspaceSection.PeerReview:



                    targetView = _viewPhanBien ??= new UcQuanLyPhanBien();



                    break;



                case WorkspaceSection.IssuePreparation:



                    targetView = _viewSoTapChi ??= new UcQuanLySoTapChi();



                    break;



                case WorkspaceSection.Categories:



                    targetView = _viewChuyenNganh ??= new UcQuanLyChuyenNganh();



                    break;



                case WorkspaceSection.EicOverview:



                case WorkspaceSection.Decisions:



                case WorkspaceSection.Disputes:



                case WorkspaceSection.ProductionDossiers:



                    targetView = _viewEicDashboard ??= CreateEicDashboard();



                    break;



                case WorkspaceSection.IssueApproval:



                    targetView = _viewSoTapChi ??= new UcQuanLySoTapChi();



                    break;



                case WorkspaceSection.Published:



                    targetView = _viewPublished ??= new UcQuanLyBaiBao(isPublishedOnly: true);



                    break;



                case WorkspaceSection.Reports:
                    targetView = _viewThongKe ??= CreateThongKeBaoCao();
                    break;

                case WorkspaceSection.AdminOverview:



                    targetView = _viewAdminDashboard ??= CreateAdminDashboard();



                    break;



                case WorkspaceSection.Accounts:



                    targetView = _viewNguoiDung ??= new UcQuanLyNguoiDung();



                    break;
                case WorkspaceSection.Backups:
                    targetView = _viewSaoLuu ??= new UcSaoLuuPhucHoi();
                    break;



                default:



                    return;



            }



            // Apply the executive route before showing this shared control, so
            // records from its previous queue are never displayed first.
            if (targetView is UcEicDashboard executiveView)
                executiveView.SetSection(section);

            pnlContent.SuspendLayout();



            if (_currentView != null && _currentView != targetView)



            {



                _currentView.Visible = false;



            }



            if (!pnlContent.Controls.Contains(targetView))



            {



                targetView.Dock = DockStyle.Fill;



                pnlContent.Controls.Add(targetView);



            }



            targetView.Visible = true;



            targetView.BringToFront();



            _currentView = targetView;







            long dataRevision = JournalApiClient.CurrentDataRevision;
            if(_loadedDataRevision != dataRevision) { _loadedViews.Clear(); _loadedDataRevision=dataRevision; }
            bool isFirstLoad = !_loadedViews.Contains(mainKey);



            bool hasSubFilter = !string.IsNullOrEmpty(subFilter);



            // Configure context and load data



            if (targetView is UcIntakeListView)
            {
                LoadIntake(subFilter);
            }
            else if (targetView is UcQuanLyBaiBao b)



            {



                b.SetSection(section);



                if (hasSubFilter) b.SetStatusFilter(subFilter!);



                else b.EnsureArticlesLoaded();



            }



            else if (targetView is UcEicDashboard eic)



            {






                eic.EnsureLoaded();



            }



            else if (targetView is UcQuanLyPhanBien reviews)

            {

                reviews.ApplyPermissions();

                if (hasSubFilter) reviews.SetStatusFilter(subFilter!);

                reviews.EnsureLoaded();

            }



            else if (targetView is UcQuanLySoTapChi s)



            {



                s.ApplyPermissions();



                if (section == WorkspaceSection.IssueApproval)



                {



                    s.SwitchTab(IssueTabMode.PendingPublish);



                }



                else



                {



                    s.SwitchTab(IssueTabMode.AllIssues);



                }



                if (hasSubFilter) s.SetFilterMode(subFilter!);

                s.EnsureIssuesLoaded();



            }



            else if (targetView is UcThongKeBaoCao reports)
            {
                reports.EnsureLoaded();
            }
            else if (targetView is UcDashboard d)



            {



                d.EnsureLoaded();



            }



            else if (targetView is UcAdminDashboard ad)



            {



                if (isFirstLoad) ad.LoadData();



            }



            else if (targetView is UcQuanLyNguoiDung u)



            {



                if (isFirstLoad) u.LoadUsers();



            }



            else if (targetView is UcQuanLyChuyenNganh cn)



            {



                cn.ApplyPermissions();



                if (isFirstLoad) cn.LoadData();



            }



            _loadedViews.Add(mainKey);
            pnlContent.ResumeLayout(true);
            UpdateStatusBarLayout();
            if (IsHandleCreated) BeginInvoke((Action)(() => _ = RefreshVisibleWorkspaceAsync()));



        }



        private UcDashboard CreateDashboard()



        {



            var dash = new UcDashboard();



            dash.OnNavigateRequested += (dest) => NavigateTo(dest);



            return dash;



        }



        private UcEicDashboard CreateEicDashboard()



        {



            var dash = new UcEicDashboard();



            dash.OnNavigateRequested += (dest) => NavigateTo(dest);



            return dash;



        }



        private UcAdminDashboard CreateAdminDashboard()



        {



            var dash = new UcAdminDashboard();



            dash.OnNavigateRequested += (dest) => NavigateTo(dest);



            return dash;



        }



        private UcThongKeBaoCao CreateThongKeBaoCao()



        {



            var tk = new UcThongKeBaoCao();



            tk.OnNavigateRequested += (dest) => NavigateTo(dest);



            return tk;



        }



        private void DrawHeaderAvatar(Graphics g, Rectangle bounds)



        {



            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;



            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;



            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;



            int size = Math.Min(bounds.Width, bounds.Height) - 2;



            var rect = new Rectangle(bounds.X + 1, bounds.Y + 1, size, size);



            using var path = new System.Drawing.Drawing2D.GraphicsPath();



            path.AddEllipse(rect);



            var user = AuthService.CurrentUser;



            string? localAvatar = !string.IsNullOrEmpty(user?.AnhDaiDien)



                ? AvatarHelper.EnsureLocalAvatar(user.AnhDaiDien)



                : null;



            if (!string.IsNullOrEmpty(localAvatar) && File.Exists(localAvatar))



            {



                try



                {



                    using var stream = new MemoryStream(File.ReadAllBytes(localAvatar));



                    using var img = Image.FromStream(stream);



                    var prevClip = g.Clip;



                    g.SetClip(path);



                    int cropSize = Math.Min(img.Width, img.Height);



                    int cropX = (img.Width - cropSize) / 2;



                    int cropY = (img.Height - cropSize) / 2;



                    var srcRect = new Rectangle(cropX, cropY, cropSize, cropSize);



                    g.DrawImage(img, rect, srcRect, GraphicsUnit.Pixel);



                    g.Clip = prevClip;



                    using var borderPen = new Pen(Color.FromArgb(186, 230, 253), 1.5f);



                    g.DrawEllipse(borderPen, rect);



                    return;



                }



                catch { }



            }



            // Dùng chữ viết tắt khi không có ảnh đại diện.



            Color bgCircle = (user != null && user.DanhSachVaiTro.Contains("Tổng biên tập"))



                ? Color.FromArgb(15, 76, 129) // Màu xanh navy học thuật cho Tổng biên tập



                : Color.FromArgb(14, 116, 144); // Cyan/Teal for other users



            using var brush = new SolidBrush(bgCircle);



            g.FillEllipse(brush, rect);



            using var pen = new Pen(Color.FromArgb(224, 242, 254), 1.5f);



            g.DrawEllipse(pen, rect);



            string initials = "ND";



            if (!string.IsNullOrWhiteSpace(user?.HoTen))



            {



                var parts = user.HoTen.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);



                initials = (parts.Length == 1)



                    ? parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper()



                    : (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();



            }



            using var font = new Font("Segoe UI", 11f, FontStyle.Bold);



            using var textBrush = new SolidBrush(Color.White);



            var sf = new StringFormat



            {



                Alignment = StringAlignment.Center,



                LineAlignment = StringAlignment.Center



            };



            g.DrawString(initials, font, textBrush, rect, sf);



        }



        private void UpdateNotificationBadge() => UpdateNotificationBadge(false);



        private void BtnNotification_Click(object? sender, EventArgs e)



        {



            if (btnNotification == null) return;



            var popup = new FrmThongBaoPopup(HandleNotificationNavigation);



            Point screenPoint = btnNotification.PointToScreen(new Point(btnNotification.Width - popup.Width, btnNotification.Height + 6));



            var screen = Screen.FromControl(btnNotification);



            if (screenPoint.X < screen.WorkingArea.Left + 8) screenPoint.X = screen.WorkingArea.Left + 8;



            if (screenPoint.X + popup.Width > screen.WorkingArea.Right - 8) screenPoint.X = screen.WorkingArea.Right - popup.Width - 8;



            popup.Location = screenPoint;



            popup.FormClosed += (_, _) => UpdateNotificationBadge(false);



            popup.Show(this);



        }



        private void HandleNotificationNavigation(Services.NotificationItem item)



        {
            if (!QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesNotification(item)) return;



            if (IsDisposed) return;



            if (InvokeRequired)



            {



                try { BeginInvoke(new Action(() => HandleNotificationNavigation(item))); } catch { }



                return;



            }



            // Kiểm tra tính hợp lệ của phiên đăng nhập và quyền truy cập hiện tại



            if (!AuthService.IsLoggedIn)



            {



                MessageBox.Show(



                    LanguageService.CurrentLanguage == "en" ? "Session expired. Please log in again." : "Bạn đã hết thời gian đăng nhập. Vui lòng đăng nhập lại.",



                    LanguageService.Get("Warning") ?? "Cảnh báo",



                    MessageBoxButtons.OK,



                    MessageBoxIcon.Warning);



                return;



            }



            bool isEditorOrAdmin = EditorialAccess.CanManage;



            switch (item.LoaiThongBao)



            {



                case "ScreeningDecision":
                case "ReviewPreparation":
                case "RevisionIntake":
                case "ReviewProgress":
                case "PhanBienTuChoi":
                    OpenNotificationWorkItem(item);
                    break;
                case "ProofResponse":
                    if(AuthService.IsActingAsEditor()&&item.MaBaiBao>0)_=QL_TapChi_WinForms.UI.Workflow.ProofProductionHost.OpenAsync(this,item.MaBaiBao);
                    break;
                case "BatDongYKien":
                    if(AuthService.IsActingAsEIC()&&item.MaBaiBao>0)
                    {
                        NavigateTo(WorkspaceSection.Decisions);
                        if(_viewEicDashboard!=null)_=_viewEicDashboard.OpenSupplementalReviewDossierAsync(item.MaBaiBao);
                    }
                    break;
                case "IssueRelease":
                    if(item.MaSoTapChi is int issueId && IssueReleaseService.CanOpen) _=QL_TapChi_WinForms.UI.Workflow.IssueReleaseHost.OpenAsync(this,issueId);
                    break;
                case "PublicationAmendment":
                    if(item.MaBaiBao>0&&(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled && PublicationAmendmentService.CanOpen))_=QL_TapChi_WinForms.UI.Workflow.PublicationAmendmentHost.OpenAsync(this,item.MaBaiBao);
                    break;
                case "ConcernResolution":
                    if(item.MaBaiBao>0&&(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled && ConcernResolutionService.CanOpen))_=QL_TapChi_WinForms.UI.Workflow.ConcernResolutionHost.OpenAsync(this,item.MaBaiBao);
                    break;
                case "ConcernIntake":
                    if(item.MaBaiBao>0&&(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled && ConcernService.CanOpen))_=QL_TapChi_WinForms.UI.Workflow.ConcernHost.OpenAsync(this,item.MaBaiBao);
                    break;
                case "WithdrawalDossier":
                    if(item.MaBaiBao>0&&(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled && WithdrawalService.CanOpen))_=QL_TapChi_WinForms.UI.Workflow.WithdrawalHost.OpenAsync(this,item.MaBaiBao);
                    break;
                case "SupplementalReview":
                    if (item.MaBaiBao > 0 && SupplementalReviewService.CanOpen)
                        _ = QL_TapChi_WinForms.UI.Workflow.SupplementalReviewHost.OpenAsync(this, item.MaBaiBao);

                    break;

                case "InitialReviewDecision":
                    if (item.MaBaiBao > 0 && AuthService.IsActingAsEditor())
                    { _ = QL_TapChi_WinForms.UI.Workflow.InitialReviewDecisionHost.OpenAsync(this, item.MaBaiBao); break; }
                    if (item.MaBaiBao > 0 && AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief)
                    {
                        NavigateTo(WorkspaceSection.Decisions);
                        if (_viewEicDashboard != null) _ = _viewEicDashboard.OpenInitialReviewDossierAsync(item.MaBaiBao);
                    }
                    break;
                case "RereviewRoster":
                    if (item.MaBaiBao > 0 && AuthService.IsActingAsEditor())
                    { _ = QL_TapChi_WinForms.UI.Workflow.RereviewAssignmentHost.OpenAsync(this, item.MaBaiBao); break; }
                    if (item.MaBaiBao > 0 && AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief)
                    {
                        NavigateTo(WorkspaceSection.Decisions);
                        if (_viewEicDashboard != null) _ = _viewEicDashboard.OpenRereviewAssignmentDossierAsync(item.MaBaiBao);
                    }
                    break;
                case "RevisionProposal":

                case "RevisionDecision":

                    if (item.MaBaiBao <= 0) return;

                    if (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief)

                    {

                        NavigateTo(WorkspaceSection.Decisions);

                        _viewEicDashboard?.OpenRevisionDecisionDossier(item.MaBaiBao);

                    }

                    else if (AuthService.CurrentWorkRole == JournalWorkRole.Editor)

                    {

                        NavigateTo(WorkspaceSection.Revisions);

                        _viewBaiBao?.OpenRevisionProposal(item.MaBaiBao);

                    }

                    break;



                case "HangDoiCanKiet":



                    if (!isEditorOrAdmin)



                    {



                        MessageBox.Show(



                            LanguageService.CurrentLanguage == "en" ? "You do not have permission to manage the review assignment queue." : "Bạn không có quyền quản lý hàng đợi phân công phản biện.",



                            LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",



                            MessageBoxButtons.OK, MessageBoxIcon.Warning);



                        return;



                    }



                    NavigateTo("PhanBien");



                    if (_viewPhanBien != null && item.MaBaiBao > 0)



                    {



                        int round = item.SoVong ?? 1;



                        _viewPhanBien.OpenReviewReservesDossier(item.MaBaiBao, round);



                    }



                    break;



                case "BaiBaoMoi":
                    if (!IntakeListService.CanOpen) return;
                    NavigateTo(WorkspaceSection.Intake);
                    if (item.MaBaiBao > 0) _ = OpenIntakeNotificationAsync(item.MaBaiBao);
                    break;



                case "BanSuaVong2":



                    if (!isEditorOrAdmin)



                    {



                        MessageBox.Show(



                            LanguageService.CurrentLanguage == "en" ? "You do not have permission to manage article manuscripts." : "Bạn không có quyền quản lý bản thảo bài báo.",



                            LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",



                            MessageBoxButtons.OK, MessageBoxIcon.Warning);



                        return;



                    }



                    NavigateTo(WorkspaceSection.Revisions);



                    if (_viewBaiBao != null && item.MaBaiBao > 0)



                    {



                        _viewBaiBao.SelectAndHighlightArticle(item.MaBaiBao, openDetailDialog: true);



                    }



                    break;



                case "PheDuyetQuyetDinh":



                    if (!isEditorOrAdmin)



                    {



                        MessageBox.Show(



                            LanguageService.CurrentLanguage == "en" ? "You do not have permission to manage article manuscripts." : "Bạn không có quyền quản lý bản thảo bài báo.",



                            LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",



                            MessageBoxButtons.OK, MessageBoxIcon.Warning);



                        return;



                    }



                    NavigateTo("BaiBao");



                    if (_viewBaiBao != null && item.MaBaiBao > 0)



                    {



                        _viewBaiBao.SelectAndHighlightArticle(item.MaBaiBao, openDetailDialog: true);



                    }



                    break;



                case "PheDuyetXuatBanSo":



                    NavigateTo("SoTapChi");



                    break;



                case "PhanBienTuChoiDang":



                case "DanhGiaMoi":



                case "KienNghiChinhSua":











                    if (!isEditorOrAdmin)



                    {



                        MessageBox.Show(



                            LanguageService.CurrentLanguage == "en" ? "You do not have permission to view review information for this manuscript." : "Bạn không có quyền xem thông tin phản biện của bản thảo này.",



                            LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",



                            MessageBoxButtons.OK, MessageBoxIcon.Warning);



                        return;



                    }



                    NavigateTo("PhanBien");



                    if (_viewPhanBien != null)



                    {



                        _viewPhanBien.SelectAndHighlightReview(item.MaPhanCong, item.MaBaiBao, openScoreDialog: true);



                    }



                    break;



                default:



                    if (item.MaPhanCong.HasValue && item.MaPhanCong.Value > 0)



                    {



                        if (!isEditorOrAdmin)



                        {



                            MessageBox.Show(



                                LanguageService.CurrentLanguage == "en" ? "You do not have permission to access this review outcome." : "Bạn không có quyền truy cập kết quả phản biện này.",



                                LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",



                                MessageBoxButtons.OK, MessageBoxIcon.Warning);



                            return;



                        }



                        NavigateTo("PhanBien");



                        _viewPhanBien?.SelectAndHighlightReview(item.MaPhanCong, item.MaBaiBao, openScoreDialog: true);



                    }



                    else if (item.MaBaiBao > 0)



                    {



                        if (!isEditorOrAdmin)



                        {



                            MessageBox.Show(



                                LanguageService.CurrentLanguage == "en" ? "You do not have permission to access this manuscript dossier." : "Bạn không có quyền truy cập hồ sơ bản thảo này.",



                                LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",



                                MessageBoxButtons.OK, MessageBoxIcon.Warning);



                            return;



                        }



                        NavigateTo("BaiBao");



                        _viewBaiBao?.SelectAndHighlightArticle(item.MaBaiBao, openDetailDialog: true);



                    }



                    else



                    {



                        NavigateTo("Dashboard");



                    }



                    break;



            }



        }



        private void AlignHeaderLogoutButton() => ArrangeWorkspaceShell();

        private void BtnLogout_Click(object? sender, EventArgs e)



        {
            if (_currentView is UcQuanLyChuyenNganh category && !category.CanLeaveCategoryWorkspace()) return;




            var res = MessageBox.Show(LanguageService.Get("LogoutConfirm"), LanguageService.Get("LogoutTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);



            if (res == DialogResult.Yes)



            {



                AuthService.Logout();



                Close();



            }



        }



        private void HandleSessionExpired()



        {



            if (IsDisposed) return;



            if (InvokeRequired)



            {



                try { BeginInvoke(new Action(HandleSessionExpired)); } catch { }



                return;



            }



            MessageBox.Show(



                LanguageService.CurrentLanguage == "en" ? "Your session has expired or the account was logged in from another location. Please log in again!" : "Bạn đã hết thời gian đăng nhập hoặc tài khoản được đăng nhập từ nơi khác. Vui lòng đăng nhập lại!",



                LanguageService.CurrentLanguage == "en" ? "Session Expired" : "Cần đăng nhập lại",



                MessageBoxButtons.OK, MessageBoxIcon.Warning);



            AuthService.Logout();



            Close();



        }



        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)



        {



            if (keyData == Keys.F5 || keyData == (Keys.Control | Keys.F5))



            {



                RefreshCurrentView();



                return true;



            }



            if (keyData == (Keys.Control | Keys.F))



            {



                FocusCurrentSearch();



                return true;



            }



            if (keyData == Keys.Escape)



            {



                if (ActiveControl is TextBox tb && !string.IsNullOrEmpty(tb.Text))



                {



                    tb.Clear();



                    return true;



                }



            }



            return base.ProcessCmdKey(ref msg, keyData);



        }



        private DateTime _lastRefreshTime = DateTime.MinValue;



        public void RefreshCurrentView()



        {



            if (_currentView == null) return;



            // Chống spam phím F5: Giới hạn tần suất tối thiểu 500ms giữa 2 lần làm mới



            if ((DateTime.Now - _lastRefreshTime).TotalMilliseconds < 500)



            {



                return;



            }



            _lastRefreshTime = DateTime.Now;
            if (_currentView is UcIntakeListView)
            {
                _ = RefreshIntakeAsync();
                return;
            }



            try



            {



                Cursor = Cursors.WaitCursor;



                if (_lblSystemStatus != null) _lblSystemStatus.Text = string.Format(LanguageService.Get("Status_Refreshing"), DateTime.Now.ToString("HH:mm:ss"));



                if (_currentView is UcDashboard d) d.LoadData();



                else if (_currentView is UcEicDashboard eic) eic.LoadData();



                else if (_currentView is UcAdminDashboard ad) ad.LoadData();



                else if (_currentView is UcQuanLyBaiBao b) { b.ApplyPermissions(); b.LoadArticles(); }



                else if (_currentView is UcQuanLyNguoiDung u) u.LoadUsers();



                else if (_currentView is UcQuanLyPhanBien p) { p.ApplyPermissions(); p.LoadData(); }



                else if (_currentView is UcQuanLySoTapChi s) { s.ApplyPermissions(); s.LoadIssues(); }



                else if (_currentView is UcQuanLyChuyenNganh cn) { cn.ApplyPermissions(); cn.LoadData(); }



                else if (_currentView is UcThongKeBaoCao t) t.LoadData();



                // F5: Làm mới view hiện tại và đánh dấu các view khác cần tải lại từ CSDL khi chuyển đến



                _loadedViews.Clear();



                if (!string.IsNullOrEmpty(_currentKey)) _loadedViews.Add(_currentKey);



                if (_lblSystemStatus != null) _lblSystemStatus.Text = string.Format(LanguageService.Get("Status_Refreshed"), DateTime.Now.ToString("HH:mm:ss"));



            }



            catch (Exception ex)



            {



                if (_lblSystemStatus != null) _lblSystemStatus.Text = string.Format(LanguageService.Get("Status_RefreshError"), ex.Message);



            }



            finally



            {



                Cursor = Cursors.Default;



            }



        }



        private void FocusCurrentSearch()



        {



            if (_currentView == null) return;



            var searchBox = _currentView.Controls.Find("txtSearch", true).OfType<TextBox>().FirstOrDefault()



                ?? FindChildControl<TextBox>(_currentView, c => c.Name.Contains("Search", StringComparison.OrdinalIgnoreCase) || c.Name.Contains("TimKiem", StringComparison.OrdinalIgnoreCase));



            if (searchBox != null && searchBox.Visible && searchBox.Enabled)



            {



                searchBox.Focus();



                searchBox.SelectAll();



                return;



            }



            var firstTextBox = FindChildControl<TextBox>(_currentView, c => c.Visible && c.Enabled && !c.ReadOnly);



            if (firstTextBox != null)



            {



                firstTextBox.Focus();



                firstTextBox.SelectAll();



            }



        }



        private static T? FindChildControl<T>(Control parent, Func<T, bool> predicate) where T : Control



        {



            foreach (Control child in parent.Controls)



            {



                if (child is T typed && predicate(typed))



                    return typed;



                var found = FindChildControl<T>(child, predicate);



                if (found != null)



                    return found;



            }



            return null;



        }



        private void SetupStatusBar()
        {
            _pnlStatusBar = pnlStatusBar;
            _lblSystemStatus = lblSystemStatus;
            _lblShortcutHints = lblShortcutHints;
            _lblApiHealth = lblApiHealth;

            _pnlStatusBar.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawLine(pen, 0, 0, _pnlStatusBar.Width, 0);
            };

            _lblSystemStatus.Text = LanguageService.Get("Status_Ready");
            _lblShortcutHints.Text = LanguageService.Get("Status_ShortcutHints");
            _lblApiHealth.Text = LanguageService.Get("Status_ApiChecking");

            _ttHealth = new ToolTip();
            _ttHealth.SetToolTip(_lblApiHealth, LanguageService.Get("Status_ApiTooltip"));
            _lblApiHealth.Click += (s, e) => _ = CheckApiHealthAsync(isManual: true);

            _pnlStatusBar.Resize += (s, e) => UpdateStatusBarLayout();
            _lblSystemStatus.TextChanged += (s, e) => UpdateStatusBarLayout();
            _lblSystemStatus.SizeChanged += (s, e) => UpdateStatusBarLayout();
            _lblApiHealth.SizeChanged += (s, e) => UpdateStatusBarLayout();

            UpdateStatusBarLayout();

            if (!this.Controls.Contains(_pnlStatusBar)) { this.Controls.Add(_pnlStatusBar); }
            this.Controls.SetChildIndex(_pnlStatusBar, this.Controls.IndexOf(pnlContent));
            this.Controls.SetChildIndex(pnlContent, 0);

            _apiHealthTimer = new System.Windows.Forms.Timer



            {



                Interval = 30000



            };



            _apiHealthTimer.Tick += (s, e) => _ = CheckApiHealthAsync(isManual: false);



            _apiHealthTimer.Start();



            _notificationPulseTimer = new System.Windows.Forms.Timer



            {



                Interval = 10000 // Kiểm tra cập nhật danh sách mỗi 10 giây.



            };



            _notificationPulseTimer.Tick += (s, e) => _ = CheckNotificationPulseAsync();



            _notificationPulseTimer.Start();
            // Coming back to the window checks straight away instead of waiting for the next tick.
            Activated += (_, _) => { if (!_isCheckingNotificationPulse) _ = CheckNotificationPulseAsync(); };



            _ = Task.Delay(800).ContinueWith(_ =>



            {



                if (!IsDisposed && IsHandleCreated)



                    this.BeginInvoke(() =>



                    {



                        _ = CheckApiHealthAsync(isManual: false);



                        _ = CheckNotificationPulseAsync();



                    });



            });



        }



        private void UpdateStatusBarLayout()



        {



            if (_pnlStatusBar == null || _pnlStatusBar.IsDisposed) return;



            if (_lblSystemStatus == null || _lblShortcutHints == null || _lblApiHealth == null) return;



            bool english = LanguageService.CurrentLanguage == "en";
            bool canSearch = _currentView != null && FindChildControl<TextBox>(_currentView, c => c.Visible && c.Enabled && !c.ReadOnly) != null;
            _lblShortcutHints.Text = (english ? "F5: Refresh" : "F5: Làm mới") + (canSearch ? (english ? "  |  Ctrl+F: Search" : "  |  Ctrl+F: Tìm kiếm") : "");
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int top = Math.Max(2, (_pnlStatusBar.Height - _lblSystemStatus.PreferredHeight) / 2);
            _lblSystemStatus.Location = new Point(Px(14), top);



            int apiLeft = Math.Max(_pnlStatusBar.Width - _lblApiHealth.PreferredWidth - Px(16), Px(14));



            _lblApiHealth.Location = new Point(apiLeft, top);



            int statusRight = _lblSystemStatus.Right;



            int availSpace = apiLeft - statusRight - Px(32);



            int hintW = _lblShortcutHints.PreferredWidth;



            if (availSpace >= hintW && _pnlStatusBar.Width > Px(800))



            {



                int targetX = statusRight + 16 + (availSpace - hintW) / 2;



                _lblShortcutHints.Location = new Point(targetX, top);



                _lblShortcutHints.Visible = true;



            }



            else



            {



                _lblShortcutHints.Visible = false;



            }



        }



        private void UpdateApiHealthDisplay(bool isChecking = false)



        {



            if (_lblApiHealth == null || _lblApiHealth.IsDisposed) return;



            if (isChecking)



            {



                _lblApiHealth.Text = LanguageService.Get("Status_ApiChecking");



                _lblApiHealth.ForeColor = Color.FromArgb(100, 116, 139);



                return;



            }



            if (!_hasApiHealthChecked)



            {



                _lblApiHealth.Text = LanguageService.Get("Status_ApiChecking");



                _lblApiHealth.ForeColor = Color.FromArgb(100, 116, 139);



                return;



            }



            if (_lastApiHealthOk)



            {



                if (_lastLatencyMs <= 400)



                {



                    _lblApiHealth.Text = string.Format(LanguageService.Get("Status_ApiStable"), _lastLatencyMs);



                    _lblApiHealth.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;



                }



                else



                {



                    _lblApiHealth.Text = string.Format(LanguageService.Get("Status_ApiSlow"), _lastLatencyMs);



                    _lblApiHealth.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;



                }



            }



            else



            {



                _lblApiHealth.Text = LanguageService.Get("Status_ApiDisconnected");



                _lblApiHealth.ForeColor = Color.FromArgb(185, 28, 28);



            }



        }



        private async Task CheckApiHealthAsync(bool isManual = false)



        {



            if (_isCheckingApiHealth) return;



            _isCheckingApiHealth = true;



            try



            {



                if (_lblApiHealth != null && !_lblApiHealth.IsDisposed)



                {



                    UpdateApiHealthDisplay(isChecking: true);



                }



                var sw = System.Diagnostics.Stopwatch.StartNew();



                bool isOk = false;



                long latencyMs = 0;



                await Task.Run(async () =>



                {



                    try



                    {



                        using var req = new HttpRequestMessage(HttpMethod.Get, AppConfig.ApiBaseUrl + "/api/health");



                        if (!string.IsNullOrWhiteSpace(JournalApiClient.Token))



                        {



                            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", JournalApiClient.Token);



                        }



                        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(6));



                        using var resp = await JournalApiClient.ActiveClient.SendAsync(req, timeoutCts.Token).ConfigureAwait(false);



                        sw.Stop();



                        latencyMs = sw.ElapsedMilliseconds;



                        isOk = resp.IsSuccessStatusCode || ((int)resp.StatusCode >= 200 && (int)resp.StatusCode < 500);



                    }



                    catch



                    {



                        sw.Stop();



                        latencyMs = sw.ElapsedMilliseconds;



                        isOk = false;



                    }



                });



                if (IsDisposed || _lblApiHealth == null || _lblApiHealth.IsDisposed) return;



                this.BeginInvoke(() =>



                {



                    if (_lblApiHealth == null || _lblApiHealth.IsDisposed) return;



                    _lastLatencyMs = latencyMs;



                    _lastApiHealthOk = isOk;



                    _hasApiHealthChecked = true;



                    UpdateApiHealthDisplay();



                    if (_pnlStatusBar != null && !_pnlStatusBar.IsDisposed)



                    {



                        UpdateStatusBarLayout();



                    }



                    if (isManual)



                    {



                        bool isEn = LanguageService.CurrentLanguage == "en";



                        string statusDesc = latencyMs <= 400 ? (isEn ? "Stable" : "Ổn định") : (isEn ? "Slow" : "Phản hồi chậm");



                        string msg = isOk



                            ? (isEn



                                ? $"Backend Cloud API connected successfully!\n• Server URL: {AppConfig.ApiBaseUrl}\n• Latency: {latencyMs} ms\n• Status: {statusDesc}"



                                : $"Đã kết nối hệ thống đám mây.\n• Địa chỉ: {AppConfig.ApiBaseUrl}\n• Thời gian phản hồi: {latencyMs} ms\n• Trạng thái: {statusDesc}")



                            : (isEn



                                ? $"Unable to connect to Backend Cloud API!\n• Server URL: {AppConfig.ApiBaseUrl}\n• Error: {JournalApiClient.LastError ?? "Server did not respond"}"



                                : $"Không kết nối được hệ thống đám mây.\n• Địa chỉ: {AppConfig.ApiBaseUrl}\n• Chi tiết lỗi: {JournalApiClient.LastError ?? "Hệ thống không phản hồi"}");



                        string dlgTitle = isEn ? "Cloud API Connection Check" : "Kiểm tra kết nối hệ thống";



                        MessageBox.Show(this, msg, dlgTitle, MessageBoxButtons.OK, isOk ? MessageBoxIcon.Information : MessageBoxIcon.Warning);



                    }



                });



            }



            catch { }



            finally



            {



                _isCheckingApiHealth = false;



            }



        }



        private async Task CheckNotificationPulseAsync()



        {



            if (_isCheckingNotificationPulse || IsDisposed) return;



            _isCheckingNotificationPulse = true;



            try



            {



                using var fresh = JournalApiClient.FreshCollectionReads();
                _ = RefreshWorkspaceIndependentlyAsync();
                bool hasDelta = await Task.Run(() => NotificationService.CheckForUpdatesQuick());



                if (hasDelta && !IsDisposed)



                {



                    this.BeginInvoke(() => UpdateNotificationBadge(forceRefresh: true));



                }



            }



            catch { }



            finally



            {



                _isCheckingNotificationPulse = false;



            }



        }



        private class SidebarMenuItem : UserControl

        {
            public SidebarMenuItem() : this("Dashboard", "📊", "Tổng quan")
            {
            }

            public string Key { get; }



            private readonly string _icon;



            private readonly string _title;



            private bool _isActive = false;



            private bool _isHovered = false;



            public bool IsActive



            {



                get => _isActive;



                set { _isActive = value; Invalidate(); }



            }



            public SidebarMenuItem(string key, string icon, string title)



            {



                Key = key;



                _icon = icon;



                _title = title;



                DoubleBuffered = true;



                Cursor = Cursors.Hand;



                BackColor = UITheme.SidebarBg;



                MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };



                MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };



            }



            protected override void OnPaint(PaintEventArgs e)



            {



                base.OnPaint(e);



                var g = e.Graphics;



                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;



                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;



                Color bg = _isActive ? UITheme.SidebarActive : (_isHovered ? UITheme.SidebarHover : UITheme.SidebarBg);



                using (var brush = new SolidBrush(bg))



                {



                    g.FillRectangle(brush, ClientRectangle);



                }



                if (_isActive)



                {



                    using var barBrush = new SolidBrush(UITheme.PrimaryDark);



                    g.FillRectangle(barBrush, 0, 4, 4, Height - 8);



                }



                // Vẽ biểu tượng căn giữa theo chiều dọc



                var iconRect = new RectangleF(14, 0, 26, Height);



                using (var brush = new SolidBrush(_isActive ? UITheme.Primary : (_isHovered ? UITheme.PrimaryDark : Color.FromArgb(100, 116, 139))))



                using (var iconFont = new Font("Segoe UI Emoji", 11f))



                using (var sfIcon = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })



                {



                    g.DrawString(_icon, iconFont, brush, iconRect, sfIcon);



                }



                // Vẽ tiêu đề căn giữa theo chiều dọc



                Color textColor = _isActive ? UITheme.SidebarTextActive : UITheme.SidebarText;



                using (var brush = new SolidBrush(textColor))



                using (var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })



                {



                    Font textFont = _isActive ? UITheme.FontBodyBold : UITheme.FontBody;



                    var textRect = new RectangleF(46, 0, Width - 50, Height);



                    g.DrawString(_title, textFont, brush, textRect, sf);



                }



            }



        }



    }



}



