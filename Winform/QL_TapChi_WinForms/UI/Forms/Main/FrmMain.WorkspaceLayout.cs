using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMain
{
    private bool _arrangingWorkspaceShell;
    private bool _workspaceShellConfigured;

    private void ConfigureWorkspaceShell()
    {
        if (_workspaceShellConfigured) return;
        _workspaceShellConfigured = true;
        var screen = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(1000, screen.Width), Math.Min(600, screen.Height));
        pnlHeader.BackColor = UITheme.HeaderBg;
        lblTitle.ForeColor = Color.White;
        lblTitle.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        lblTitle.AutoSize = false;
        lblTitle.AutoEllipsis = false;
        lblUserName.ForeColor = lblUserRole.ForeColor = Color.White;
        lblUserName.Font = UITheme.FontBodyBold;
        lblUserRole.Font = UITheme.FontBody;
        lblUserName.AutoEllipsis = true;
        lblUserRole.AutoEllipsis = false;
        lblRoleBadge.Visible = false;
        ApplyWorkspaceLogoutStyle();
        pnlSidebar.BackColor = flpSidebar.BackColor = UITheme.SidebarBg;
        pnlContent.BackColor = UITheme.AppBackground;

        // One layout owner prevents competing logout positions during DPI/resize.
        pnlHeaderLeft.Dock = pnlHeaderRight.Dock = DockStyle.None;
        pnlHeaderRight.AutoSize = false;
        pnlHeaderRight.FlowDirection = FlowDirection.LeftToRight;
        pnlHeaderRight.WrapContents = false;
        pnlHeaderRight.Padding = Padding.Empty;
        pnlHeaderRight.Controls.SetChildIndex(pnlUserInfo, 0);
        pnlHeaderRight.Controls.SetChildIndex(btnNotification, 1);
        pnlHeaderRight.Controls.SetChildIndex(pnlLang, 2);

        SizeChanged += (_, _) => ArrangeWorkspaceShell();
        DpiChanged += (_, _) => ArrangeWorkspaceShell();
        Shown += (_, _) => ArrangeWorkspaceShell();
        lblTitle.TextChanged += (_, _) => ArrangeWorkspaceShell();
        lblUserName.TextChanged += (_, _) => ArrangeWorkspaceShell();
        lblUserRole.TextChanged += (_, _) => ArrangeWorkspaceShell();
        btnLogout.TextChanged += (_, _) => ArrangeWorkspaceShell();
        ArrangeWorkspaceShell();
    }

    private void ApplyWorkspaceLogoutStyle()
    {
        btnLogout.UseConfiguredColors = true;
        btnLogout.NormalColor = UITheme.Danger;
        btnLogout.HoverColor = Color.FromArgb(185, 28, 28);
        btnLogout.PressedColor = Color.FromArgb(153, 27, 27);
        btnLogout.BorderColor = Color.Transparent;
        btnLogout.ForeColor = Color.White;
        btnLogout.Font = UITheme.FontBodyBold;
        btnLogout.Padding = new Padding(16, 0, 16, 0);
        btnLogout.BorderRadius = 6;
    }

    private void ArrangeWorkspaceShell()
    {
        if (!_workspaceShellConfigured || _arrangingWorkspaceShell || IsDisposed) return;
        _arrangingWorkspaceShell = true;
        pnlHeaderRight.SuspendLayout();
        try
        {
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int TextWidth(Control c) => TextRenderer.MeasureText(c.Text,c.Font).Width;
            pnlSidebar.Width = Px(236);
            int gap = Px(12), edge = Px(18), avatar = Px(38);
            int rowHeight = Math.Max(Px(48), lblUserName.PreferredHeight + lblUserRole.PreferredHeight + Px(4));
            int buttonHeight = Math.Max(Px(40), btnLogout.PreferredSize.Height);
            btnLogout.AutoSize = false;
            btnFlagVN.Size = btnFlagEN.Size = new Size(Px(38), Px(30));
            pnlLang.Size = new Size(Px(38)*2+Px(8)+gap+Math.Max(Px(108),TextWidth(btnLogout)+Px(32)),rowHeight);
            btnFlagVN.Location = new Point(0,(rowHeight-btnFlagVN.Height)/2);
            btnFlagEN.Location = new Point(btnFlagVN.Right+Px(8),btnFlagVN.Top);
            btnLogout.SetBounds(btnFlagEN.Right+gap,(rowHeight-buttonHeight)/2,pnlLang.Width-btnFlagEN.Right-gap,buttonHeight);
            btnNotification.Size = new Size(Px(44),Px(40));

            int roleWidth = TextWidth(lblUserRole)+Px(4);
            int minUserWidth = roleWidth+avatar+gap;
            int desiredUserWidth = Math.Max(minUserWidth,Math.Min(Px(280),TextWidth(lblUserName)+avatar+gap));
            int fixedToolsWidth = btnNotification.Width+pnlLang.Width+gap*2;
            int titleWidth = TextWidth(lblTitle)+Px(44)+gap+edge;
            int available = Math.Max(1,pnlHeader.ClientSize.Width-edge*2);
            bool stacked = available < titleWidth+minUserWidth+fixedToolsWidth+gap;
            int userWidth = stacked ? desiredUserWidth : Math.Min(desiredUserWidth,available-titleWidth-fixedToolsWidth-gap);
            userWidth = Math.Max(minUserWidth,userWidth);
            int toolsWidth = userWidth+fixedToolsWidth;
            int brandHeight = Px(56), headerHeight = stacked ? brandHeight+rowHeight+Px(16) : Math.Max(Px(76),rowHeight+Px(24));
            pnlHeader.Height = headerHeight;
            int toolsTop = stacked ? brandHeight : (headerHeight-rowHeight)/2;
            pnlHeaderRight.SetBounds(Math.Max(edge,pnlHeader.Width-edge-toolsWidth),toolsTop,toolsWidth,rowHeight);
            pnlUserInfo.Size = new Size(userWidth,rowHeight);
            pnlUserInfo.Margin = new Padding(0,0,gap,0);
            btnNotification.Margin = new Padding(0,(rowHeight-btnNotification.Height)/2,gap,0);
            pnlLang.Margin = Padding.Empty;
            pnlHeaderAvatar.SetBounds(userWidth-avatar,(rowHeight-avatar)/2,avatar,avatar);
            int nameHeight = lblUserName.PreferredHeight;
            int roleHeight = lblUserRole.PreferredHeight;
            int textTop = Math.Max(0,(rowHeight-nameHeight-roleHeight)/2);
            lblUserName.SetBounds(0,textTop,userWidth-avatar-gap,nameHeight);
            lblUserRole.SetBounds(0,textTop+nameHeight,userWidth-avatar-gap,roleHeight);
            pnlHeaderLeft.SetBounds(0,0,stacked?pnlHeader.Width:pnlHeaderRight.Left-gap,stacked?brandHeight:headerHeight);
            pnlBadge.SetBounds(edge,(pnlHeaderLeft.Height-Px(44))/2,Px(44),Px(44));
            lblTitle.SetBounds(pnlBadge.Right+gap,0,Math.Max(1,pnlHeaderLeft.Width-pnlBadge.Right-gap-edge),pnlHeaderLeft.Height);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            ResizeWorkspaceSidebarButtons();
            UpdateStatusBarLayout();
        }
        finally
        {
            pnlHeaderRight.ResumeLayout(true);
            _arrangingWorkspaceShell = false;
        }
    }
}
