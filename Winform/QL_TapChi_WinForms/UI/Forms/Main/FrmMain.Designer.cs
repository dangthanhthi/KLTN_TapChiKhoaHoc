using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                logoHuit?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderRight = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLang = new System.Windows.Forms.Panel();
            this.btnFlagVN = new QL_TapChi_WinForms.UI.Components.FlagButton();
            this.btnFlagEN = new QL_TapChi_WinForms.UI.Components.FlagButton();
            this.btnLogout = new QL_TapChi_WinForms.UI.Components.ModernButton();
            this.btnNotification = new QL_TapChi_WinForms.UI.Components.NotificationBellButton();
            this.pnlUserInfo = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.pnlHeaderAvatar = new QL_TapChi_WinForms.UI.Components.HeaderAvatarPanel();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.pnlBadge = new QL_TapChi_WinForms.UI.Components.JournalBadgePanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.flpSidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNavDashboard = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavEicApprovals = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.lblSecWorkflow = new System.Windows.Forms.Label();
            this.btnNavBaiBao = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavPhanBien = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavSoTapChi = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavPublished = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.lblSecAcademic = new System.Windows.Forms.Label();
            this.btnNavChuyenNganh = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavThongKe = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavAdminDashboard = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.lblSecSystem = new System.Windows.Forms.Label();
            this.btnNavNguoiDung = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.btnNavSaoLuu = new QL_TapChi_WinForms.UI.Components.ActionButton();
            this.lblSecData = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlStatusBar = new System.Windows.Forms.Panel();
            this.lblSystemStatus = new System.Windows.Forms.Label();
            this.lblShortcutHints = new System.Windows.Forms.Label();
            this.lblApiHealth = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.pnlLang.SuspendLayout();
            this.pnlUserInfo.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.flpSidebar.SuspendLayout();
            this.pnlStatusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(161)))), ((int)(((byte)(242)))));
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 96);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderRight
            // 
            this.pnlHeaderRight.AutoSize = true;
            this.pnlHeaderRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlHeaderRight.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeaderRight.Controls.Add(this.pnlLang);
            this.pnlHeaderRight.Controls.Add(this.btnNotification);
            this.pnlHeaderRight.Controls.Add(this.pnlUserInfo);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlHeaderRight.Location = new System.Drawing.Point(618, 0);
            this.pnlHeaderRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHeaderRight.Name = "pnlHeaderRight";
            this.pnlHeaderRight.Padding = new System.Windows.Forms.Padding(7, 24, 18, 0);
            this.pnlHeaderRight.Size = new System.Drawing.Size(662, 72);
            this.pnlHeaderRight.TabIndex = 1;
            this.pnlHeaderRight.WrapContents = false;
            // 
            // pnlLang
            // 
            this.pnlLang.BackColor = System.Drawing.Color.Transparent;
            this.pnlLang.Controls.Add(this.btnFlagVN);
            this.pnlLang.Controls.Add(this.btnFlagEN);
            this.pnlLang.Controls.Add(this.btnLogout);
            this.pnlLang.Location = new System.Drawing.Point(419, 24);
            this.pnlLang.Margin = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlLang.Name = "pnlLang";
            this.pnlLang.Size = new System.Drawing.Size(225, 48);
            this.pnlLang.TabIndex = 1;
            // 
            // btnFlagVN
            // 
            this.btnFlagVN.IsActive = true;
            this.btnFlagVN.LanguageCode = "vi";
            this.btnFlagVN.Location = new System.Drawing.Point(0, 8);
            this.btnFlagVN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFlagVN.Name = "btnFlagVN";
            this.btnFlagVN.Size = new System.Drawing.Size(39, 32);
            this.btnFlagVN.TabIndex = 0;
            this.btnFlagVN.Text = "VN";
            // 
            // btnFlagEN
            // 
            this.btnFlagEN.IsActive = false;
            this.btnFlagEN.LanguageCode = "en";
            this.btnFlagEN.Location = new System.Drawing.Point(46, 8);
            this.btnFlagEN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFlagEN.Name = "btnFlagEN";
            this.btnFlagEN.Size = new System.Drawing.Size(39, 32);
            this.btnFlagEN.TabIndex = 1;
            this.btnFlagEN.Text = "EN";
            // 
            // btnLogout
            // 
            this.btnLogout.AutoSize = false;
            this.btnLogout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.BorderColor = System.Drawing.Color.Transparent;
            this.btnLogout.BorderRadius = 6;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnLogout.Location = new System.Drawing.Point(102, 5);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.btnLogout.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnLogout.Size = new System.Drawing.Size(118, 38);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseConfiguredColors = true;
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnNotification
            // 
            this.btnNotification.BackColor = System.Drawing.Color.Transparent;
            this.btnNotification.BadgeCount = 0;
            this.btnNotification.Location = new System.Drawing.Point(343, 24);
            this.btnNotification.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btnNotification.Name = "btnNotification";
            this.btnNotification.Size = new System.Drawing.Size(55, 48);
            this.btnNotification.TabIndex = 2;
            // 
            // pnlUserInfo
            // 
            this.pnlUserInfo.BackColor = System.Drawing.Color.Transparent;
            this.pnlUserInfo.Controls.Add(this.lblUserName);
            this.pnlUserInfo.Controls.Add(this.lblUserRole);
            this.pnlUserInfo.Controls.Add(this.pnlHeaderAvatar);
            this.pnlUserInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlUserInfo.Location = new System.Drawing.Point(6, 24);
            this.pnlUserInfo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUserInfo.Name = "pnlUserInfo";
            this.pnlUserInfo.Size = new System.Drawing.Size(330, 48);
            this.pnlUserInfo.TabIndex = 2;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoEllipsis = true;
            this.lblUserName.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(0, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(270, 24);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Ban Thư Ký Tòa Soạn";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUserName.UseMnemonic = false;
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoEllipsis = true;
            this.lblUserRole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.lblUserRole.Location = new System.Drawing.Point(0, 24);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(270, 24);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Biên tập viên ▾";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUserRole.UseMnemonic = false;
            // 
            // pnlHeaderAvatar
            // 
            this.pnlHeaderAvatar.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeaderAvatar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlHeaderAvatar.Location = new System.Drawing.Point(278, 0);
            this.pnlHeaderAvatar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHeaderAvatar.Name = "pnlHeaderAvatar";
            this.pnlHeaderAvatar.Size = new System.Drawing.Size(48, 48);
            this.pnlHeaderAvatar.TabIndex = 2;
            // 
            // pnlHeaderLeft
            // 
            this.pnlHeaderLeft.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeaderLeft.Controls.Add(this.pnlBadge);
            this.pnlHeaderLeft.Controls.Add(this.lblTitle);
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlHeaderLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHeaderLeft.Name = "pnlHeaderLeft";
            this.pnlHeaderLeft.Size = new System.Drawing.Size(610, 96);
            this.pnlHeaderLeft.TabIndex = 0;
            // 
            // pnlBadge
            // 
            this.pnlBadge.BackColor = System.Drawing.Color.Transparent;
            this.pnlBadge.Location = new System.Drawing.Point(18, 19);
            this.pnlBadge.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlBadge.Name = "pnlBadge";
            this.pnlBadge.Size = new System.Drawing.Size(56, 58);
            this.pnlBadge.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(84, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(516, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            // 
            // lblRoleBadge
            // 
            this.lblRoleBadge.AutoSize = false;
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.White;
            this.lblRoleBadge.Location = new System.Drawing.Point(84, 58);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(220, 22);
            this.lblRoleBadge.TabIndex = 2;
            this.lblRoleBadge.Text = "Biên tập viên";
            this.lblRoleBadge.UseMnemonic = false;
            this.lblRoleBadge.Visible = false;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.AutoScroll = false;
            this.pnlSidebar.BackColor = System.Drawing.Color.White;
            this.pnlSidebar.Controls.Add(this.flpSidebar);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 96);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(280, 704);
            this.pnlSidebar.TabIndex = 1;
            // 
            // flpSidebar
            // 
            this.flpSidebar.AutoScroll = true;
            this.flpSidebar.BackColor = System.Drawing.Color.White;
            this.flpSidebar.Controls.Add(this.btnNavDashboard);
            this.flpSidebar.Controls.Add(this.btnNavBaiBao);
            this.flpSidebar.Controls.Add(this.btnNavPhanBien);
            this.flpSidebar.Controls.Add(this.btnNavSoTapChi);
            this.flpSidebar.Controls.Add(this.btnNavPublished);
            this.flpSidebar.Controls.Add(this.btnNavChuyenNganh);
            this.flpSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSidebar.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpSidebar.Location = new System.Drawing.Point(0, 0);
            this.flpSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.flpSidebar.Name = "flpSidebar";
            this.flpSidebar.Padding = new System.Windows.Forms.Padding(0, 12, 0, 20);
            this.flpSidebar.Size = new System.Drawing.Size(280, 704);
            this.flpSidebar.TabIndex = 0;
            this.flpSidebar.WrapContents = false;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 12);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(276, 48);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "Tổng quan biên tập";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavEicApprovals
            // 
            this.btnNavEicApprovals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavEicApprovals.FlatAppearance.BorderSize = 0;
            this.btnNavEicApprovals.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavEicApprovals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEicApprovals.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavEicApprovals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavEicApprovals.Location = new System.Drawing.Point(0, 62);
            this.btnNavEicApprovals.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavEicApprovals.Name = "btnNavEicApprovals";
            this.btnNavEicApprovals.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavEicApprovals.Size = new System.Drawing.Size(276, 48);
            this.btnNavEicApprovals.TabIndex = 1;
            this.btnNavEicApprovals.Text = "Công việc chờ duyệt";
            this.btnNavEicApprovals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEicApprovals.UseVisualStyleBackColor = true;
            this.btnNavEicApprovals.Visible = false;
            // 
            // lblSecWorkflow
            // 
            this.lblSecWorkflow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSecWorkflow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSecWorkflow.Location = new System.Drawing.Point(0, 114);
            this.lblSecWorkflow.Name = "lblSecWorkflow";
            this.lblSecWorkflow.Size = new System.Drawing.Size(276, 32);
            this.lblSecWorkflow.TabIndex = 1;
            this.lblSecWorkflow.Text = "QUY TRÌNH XUẤT BẢN";
            this.lblSecWorkflow.Visible = false;
            // 
            // btnNavBaiBao
            // 
            this.btnNavBaiBao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBaiBao.FlatAppearance.BorderSize = 0;
            this.btnNavBaiBao.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavBaiBao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBaiBao.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavBaiBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavBaiBao.Location = new System.Drawing.Point(0, 62);
            this.btnNavBaiBao.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavBaiBao.Name = "btnNavBaiBao";
            this.btnNavBaiBao.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavBaiBao.Size = new System.Drawing.Size(276, 48);
            this.btnNavBaiBao.TabIndex = 2;
            this.btnNavBaiBao.Text = "Quản lý bài báo";
            this.btnNavBaiBao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBaiBao.UseVisualStyleBackColor = true;
            // 
            // btnNavPhanBien
            // 
            this.btnNavPhanBien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPhanBien.FlatAppearance.BorderSize = 0;
            this.btnNavPhanBien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavPhanBien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPhanBien.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavPhanBien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavPhanBien.Location = new System.Drawing.Point(0, 112);
            this.btnNavPhanBien.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavPhanBien.Name = "btnNavPhanBien";
            this.btnNavPhanBien.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavPhanBien.Size = new System.Drawing.Size(276, 48);
            this.btnNavPhanBien.TabIndex = 3;
            this.btnNavPhanBien.Text = "Phản biện";
            this.btnNavPhanBien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPhanBien.UseVisualStyleBackColor = true;
            // 
            // btnNavSoTapChi
            // 
            this.btnNavSoTapChi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSoTapChi.FlatAppearance.BorderSize = 0;
            this.btnNavSoTapChi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavSoTapChi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSoTapChi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavSoTapChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavSoTapChi.Location = new System.Drawing.Point(0, 162);
            this.btnNavSoTapChi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavSoTapChi.Name = "btnNavSoTapChi";
            this.btnNavSoTapChi.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavSoTapChi.Size = new System.Drawing.Size(276, 48);
            this.btnNavSoTapChi.TabIndex = 4;
            this.btnNavSoTapChi.Text = "Số tạp chí";
            this.btnNavSoTapChi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSoTapChi.UseVisualStyleBackColor = true;
            // 
            // btnNavPublished
            // 
            this.btnNavPublished.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPublished.FlatAppearance.BorderSize = 0;
            this.btnNavPublished.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavPublished.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPublished.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavPublished.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavPublished.Location = new System.Drawing.Point(0, 212);
            this.btnNavPublished.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavPublished.Name = "btnNavPublished";
            this.btnNavPublished.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavPublished.Size = new System.Drawing.Size(276, 48);
            this.btnNavPublished.TabIndex = 5;
            this.btnNavPublished.Text = "Đã xuất bản";
            this.btnNavPublished.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPublished.UseVisualStyleBackColor = true;
            // 
            // lblSecAcademic
            // 
            this.lblSecAcademic.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSecAcademic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSecAcademic.Location = new System.Drawing.Point(0, 264);
            this.lblSecAcademic.Name = "lblSecAcademic";
            this.lblSecAcademic.Size = new System.Drawing.Size(276, 32);
            this.lblSecAcademic.TabIndex = 5;
            this.lblSecAcademic.Text = "CHUYÊN NGÀNH VÀ BÁO CÁO";
            this.lblSecAcademic.Visible = false;
            // 
            // btnNavChuyenNganh
            // 
            this.btnNavChuyenNganh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavChuyenNganh.FlatAppearance.BorderSize = 0;
            this.btnNavChuyenNganh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNavChuyenNganh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavChuyenNganh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavChuyenNganh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavChuyenNganh.Location = new System.Drawing.Point(0, 262);
            this.btnNavChuyenNganh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavChuyenNganh.Name = "btnNavChuyenNganh";
            this.btnNavChuyenNganh.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.btnNavChuyenNganh.Size = new System.Drawing.Size(276, 48);
            this.btnNavChuyenNganh.TabIndex = 6;
            this.btnNavChuyenNganh.Text = "Chuyên ngành";
            this.btnNavChuyenNganh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavChuyenNganh.UseVisualStyleBackColor = true;
            // 
            // btnNavThongKe
            // 
            this.btnNavThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavThongKe.FlatAppearance.BorderSize = 0;
            this.btnNavThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavThongKe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavThongKe.Location = new System.Drawing.Point(0, 312);
            this.btnNavThongKe.Name = "btnNavThongKe";
            this.btnNavThongKe.Size = new System.Drawing.Size(276, 48);
            this.btnNavThongKe.TabIndex = 7;
            this.btnNavThongKe.Text = "Thống kê và báo cáo";
            this.btnNavThongKe.Visible = false;
            // 
            // btnNavAdminDashboard
            // 
            this.btnNavAdminDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavAdminDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavAdminDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAdminDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavAdminDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavAdminDashboard.Location = new System.Drawing.Point(0, 362);
            this.btnNavAdminDashboard.Name = "btnNavAdminDashboard";
            this.btnNavAdminDashboard.Size = new System.Drawing.Size(276, 48);
            this.btnNavAdminDashboard.TabIndex = 8;
            this.btnNavAdminDashboard.Text = "Tổng quan quản trị";
            this.btnNavAdminDashboard.Visible = false;
            // 
            // lblSecSystem
            // 
            this.lblSecSystem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSecSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSecSystem.Location = new System.Drawing.Point(0, 412);
            this.lblSecSystem.Name = "lblSecSystem";
            this.lblSecSystem.Size = new System.Drawing.Size(276, 32);
            this.lblSecSystem.TabIndex = 9;
            this.lblSecSystem.Text = "QUẢN TRỊ HỆ THỐNG";
            this.lblSecSystem.Visible = false;
            // 
            // btnNavNguoiDung
            // 
            this.btnNavNguoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavNguoiDung.FlatAppearance.BorderSize = 0;
            this.btnNavNguoiDung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavNguoiDung.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavNguoiDung.Location = new System.Drawing.Point(0, 446);
            this.btnNavNguoiDung.Name = "btnNavNguoiDung";
            this.btnNavNguoiDung.Size = new System.Drawing.Size(276, 48);
            this.btnNavNguoiDung.TabIndex = 10;
            this.btnNavNguoiDung.Text = "Quản lý tài khoản";
            this.btnNavNguoiDung.Visible = false;
            // 
            // btnNavSaoLuu
            // 
            this.btnNavSaoLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSaoLuu.FlatAppearance.BorderSize = 0;
            this.btnNavSaoLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSaoLuu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnNavSaoLuu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnNavSaoLuu.Location = new System.Drawing.Point(0, 496);
            this.btnNavSaoLuu.Name = "btnNavSaoLuu";
            this.btnNavSaoLuu.Size = new System.Drawing.Size(276, 48);
            this.btnNavSaoLuu.TabIndex = 11;
            this.btnNavSaoLuu.Text = "Sao lưu và phục hồi";
            this.btnNavSaoLuu.Visible = false;
            // 
            // lblSecData
            // 
            this.lblSecData.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSecData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSecData.Location = new System.Drawing.Point(0, 546);
            this.lblSecData.Name = "lblSecData";
            this.lblSecData.Size = new System.Drawing.Size(276, 32);
            this.lblSecData.TabIndex = 12;
            this.lblSecData.Text = "QUẢN TRỊ DỮ LIỆU";
            this.lblSecData.Visible = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(280, 96);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1000, 676);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlStatusBar
            // 
            this.pnlStatusBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlStatusBar.Controls.Add(this.lblSystemStatus);
            this.pnlStatusBar.Controls.Add(this.lblShortcutHints);
            this.pnlStatusBar.Controls.Add(this.lblApiHealth);
            this.pnlStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusBar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.pnlStatusBar.Location = new System.Drawing.Point(280, 772);
            this.pnlStatusBar.Name = "pnlStatusBar";
            this.pnlStatusBar.Size = new System.Drawing.Size(1000, 28);
            this.pnlStatusBar.TabIndex = 3;
            // 
            // lblSystemStatus
            // 
            this.lblSystemStatus.AutoSize = true;
            this.lblSystemStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSystemStatus.Location = new System.Drawing.Point(14, 5);
            this.lblSystemStatus.Name = "lblSystemStatus";
            this.lblSystemStatus.Size = new System.Drawing.Size(68, 19);
            this.lblSystemStatus.TabIndex = 0;
            this.lblSystemStatus.Text = "Sẵn sàng";
            // 
            // lblShortcutHints
            // 
            this.lblShortcutHints.AutoSize = true;
            this.lblShortcutHints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblShortcutHints.Location = new System.Drawing.Point(320, 5);
            this.lblShortcutHints.Name = "lblShortcutHints";
            this.lblShortcutHints.Size = new System.Drawing.Size(270, 19);
            this.lblShortcutHints.TabIndex = 1;
            this.lblShortcutHints.Text = "Phím tắt: F5 - Làm mới | Ctrl+K - Tìm kiếm";
            // 
            // lblApiHealth
            // 
            this.lblApiHealth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblApiHealth.AutoSize = true;
            this.lblApiHealth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblApiHealth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblApiHealth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblApiHealth.Location = new System.Drawing.Point(800, 5);
            this.lblApiHealth.Name = "lblApiHealth";
            this.lblApiHealth.Size = new System.Drawing.Size(180, 19);
            this.lblApiHealth.TabIndex = 2;
            this.lblApiHealth.Text = "Kết nối: Đang kiểm tra...";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlStatusBar);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Tạp chí Khoa học và Công nghệ (JST)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlHeaderRight.ResumeLayout(false);
            this.pnlLang.ResumeLayout(false);
            this.pnlUserInfo.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.flpSidebar.ResumeLayout(false);
            this.pnlStatusBar.ResumeLayout(false);
            this.pnlStatusBar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Panel pnlBadge;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.FlowLayoutPanel pnlHeaderRight;
        private QL_TapChi_WinForms.UI.Components.ModernButton btnLogout;
        private System.Windows.Forms.Panel pnlLang;
        private QL_TapChi_WinForms.UI.Components.FlagButton btnFlagVN;
        private QL_TapChi_WinForms.UI.Components.FlagButton btnFlagEN;
        private QL_TapChi_WinForms.UI.Components.NotificationBellButton btnNotification;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel pnlHeaderAvatar;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.FlowLayoutPanel flpSidebar;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavEicApprovals;
        private System.Windows.Forms.Label lblSecWorkflow;
        private System.Windows.Forms.Button btnNavBaiBao;
        private System.Windows.Forms.Button btnNavPhanBien;
        private System.Windows.Forms.Button btnNavSoTapChi;
        private System.Windows.Forms.Button btnNavPublished;
        private System.Windows.Forms.Label lblSecAcademic;
        private System.Windows.Forms.Button btnNavChuyenNganh;
        private System.Windows.Forms.Button btnNavThongKe;
        private System.Windows.Forms.Button btnNavAdminDashboard;
        private System.Windows.Forms.Label lblSecSystem;
        private System.Windows.Forms.Button btnNavNguoiDung;
        private System.Windows.Forms.Button btnNavSaoLuu;
        private System.Windows.Forms.Label lblSecData;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlStatusBar;
        private System.Windows.Forms.Label lblSystemStatus;
        private System.Windows.Forms.Label lblShortcutHints;
        private System.Windows.Forms.Label lblApiHealth;
    }
}
