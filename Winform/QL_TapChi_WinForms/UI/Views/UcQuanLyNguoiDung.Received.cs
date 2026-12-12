using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyNguoiDung
{
    private bool _syncUsers,_arrangingUsers,_usersDisposed,_userRowsScheduled,_isDeletingUser;
    private long _userGeneration=-1;
    private int _userLoadVersion;
    private int? _userActor;
    private string? _userLoadError;
    private bool CanUseUsers => !_isLoadingUsers&&_userLoadError==null&&!IsDisposed&&AuthService.IsActingAsAdmin()
        && _userGeneration==JournalApiClient.CurrentSessionGeneration&&_userActor==AuthService.CurrentUser?.MaNguoiDung;
    private bool CanUseSelectedUser => CanUseUsers&&dgvUsers.CurrentRow is {Selected:true,Tag:NguoiDung u}&&u.MaNguoiDung==_selectedUserId&&_allUsersCache.Contains(u);
    private string UserEmptyMessage=>_isLoadingUsers?(LanguageService.CurrentLanguage=="vi"?"Đang tải tài khoản…":"Loading accounts…")
        :_userLoadError??(_allUsersCache.Count==0?(LanguageService.CurrentLanguage=="vi"?"Chưa có tài khoản.":"No accounts yet."):(LanguageService.CurrentLanguage=="vi"?"Không có tài khoản phù hợp.":"No matching accounts."));

    private void ConfigureReceivedUsers()
    {
        Padding=Padding.Empty;pnlToolbar.AutoSize=false;
        foreach(var c in new Control[]{pnlTitleRow,pnlSearchRow,pnlAdvancedFilters,lblTitle,flpTopActions,flpUserActions,lblSelectionStatus}){c.Dock=DockStyle.None;c.AutoSize=false;}
        txtSearch.Parent=pnlSearchRow;btnResetFilter.Parent=pnlSearchRow;btnToggleFilters.Parent=pnlSearchRow;
        txtSearch.Dock=btnResetFilter.Dock=btnToggleFilters.Dock=DockStyle.None;tlpSearch.Visible=false;
        flpUserActions.WrapContents=true;lblSelectionStatus.AutoEllipsis=false;
        foreach(var b in new[]{btnAdd,btnRefresh,btnEdit,btnResetPassword,btnToggle,btnDelete,btnResetFilter,btnToggleFilters})b.AutoSize=false;
        foreach(var g in new[]{dgvUsers.DefaultCellStyle,dgvUsers.RowsDefaultCellStyle,dgvUsers.AlternatingRowsDefaultCellStyle})g.SelectionBackColor=Color.FromArgb(228,239,250);
        dgvUsers.CurrentCellChanged+=DgvUsers_SelectionChanged;
        dgvUsers.MouseDown+=(_,e)=>
        {
            if(e.Button!=MouseButtons.Right)return;int i=dgvUsers.HitTest(e.X,e.Y).RowIndex;dgvUsers.ClearSelection();
            dgvUsers.CurrentCell=i<0?null:dgvUsers.Rows[i].Cells["HoTen"];if(i>=0)dgvUsers.Rows[i].Selected=true;UpdateSelectedUserActionState();
        };
        dgvUsers.ColumnWidthChanged+=(_,e)=>{if(e.Column.Name=="HoTen"||e.Column.Name=="VaiTro")ScheduleUserRows();};dgvUsers.Scroll+=(_,_)=>ScheduleUserRows();dgvUsers.SizeChanged+=(_,_)=>ScheduleUserRows();SizeChanged+=(_,_)=>ArrangeReceivedUsers();
        HandleCreated+=(_,_)=>ArrangeReceivedUsers();DpiChangedAfterParent+=(_,_)=>{ArrangeReceivedUsers();ScheduleUserRows(force:true);};
        AuthService.OnRoleModeChanged+=InvalidateUserRole;Disposed+=(_,_)=>ReleaseUserSubscriptions();UpdateReceivedUserActions();
    }

    private void ReleaseUserSubscriptions()
    {
        if(_usersDisposed)return;_usersDisposed=true;++_userLoadVersion;
        LanguageService.OnLanguageChanged-=ApplyLanguage;AuthService.OnRoleModeChanged-=InvalidateUserRole;_toolTip.Dispose();dgvUsers.ContextMenuStrip?.Dispose();
    }
    private void InvalidateUserRole()
    {
        if(IsDisposed)return;++_userLoadVersion;_isLoadingUsers=false;_allUsersCache.Clear();_selectedUserId=0;dgvUsers.Rows.Clear();UpdateReceivedUserActions();
    }
    public async Task LoadUsersAsync()
    {
        if(IsDisposed||Disposing)return;
        int target=_selectedUserId,version=++_userLoadVersion;long generation=JournalApiClient.CurrentSessionGeneration;int? actor=AuthService.CurrentUser?.MaNguoiDung;
        bool Current()=>!IsDisposed&&version==_userLoadVersion&&generation==JournalApiClient.CurrentSessionGeneration&&actor==AuthService.CurrentUser?.MaNguoiDung&&AuthService.IsActingAsAdmin();
        _isLoadingUsers=true;_userLoadError=null;_selectedUserId=0;_allUsersCache.Clear();dgvUsers.Rows.Clear();UpdateReceivedUserActions();
        try
        {
            if(!AuthService.IsActingAsAdmin())throw new InvalidOperationException();
            var users=await Task.Run(()=>NguoiDungService.GetAllUsers(requireSuccess:true));if(!Current())return;
            if(users.Any(u=>u.MaNguoiDung<=0)||users.Select(u=>u.MaNguoiDung).Distinct().Count()!=users.Count)throw new InvalidOperationException();
            _userGeneration=generation;_userActor=actor;_allUsersCache=users;_isLoadingUsers=false;RenderUsers(target);
        }
        catch(Exception){if(!IsDisposed&&version==_userLoadVersion)_userLoadError=LanguageService.CurrentLanguage=="vi"?"Chưa tải được tài khoản. Đóng và mở lại màn hình để thử lại.":"Unable to load accounts. Close and reopen this view to retry.";}
        finally{if(!IsDisposed&&version==_userLoadVersion){_isLoadingUsers=false;UpdateReceivedUserActions();UpdateFilterToggleState();dgvUsers.Invalidate();}}
    }
    private void UpdateReceivedUserActions()
    {
        if(_syncUsers||IsDisposed)return;bool en=LanguageService.CurrentLanguage=="en",selected=CanUseSelectedUser;
        bool admin=AuthService.IsActingAsAdmin();
        pnlSelectionBar.Visible=selected;btnAdd.Visible=admin;btnAdd.Enabled=CanUseUsers && !_isDeletingUser;btnRefresh.Enabled=!_isLoadingUsers && !_isDeletingUser;
        btnResetPassword.Visible=false;btnResetPassword.Enabled=false;
        btnEdit.Visible=btnToggle.Visible=selected;btnEdit.Enabled=selected && !_isDeletingUser;flpUserActions.Visible=selected;
        btnEdit.Text=en?"Account and roles":"Thông tin và vai trò";
        btnResetPassword.Text=en?"Reset password":"Đặt lại mật khẩu";
        btnToggle.Text=selected&&dgvUsers.CurrentRow?.Tag is NguoiDung { TrangThai:false }
            ?(en?"Unlock account":"Mở khóa tài khoản"):(en?"Lock account":"Khóa tài khoản");
        if(selected)
        {
            var user=(NguoiDung)dgvUsers.CurrentRow!.Tag!;
            lblSelectionStatus.Text=$"#{user.MaNguoiDung} · {user.HoTen}";_toolTip.SetToolTip(lblSelectionStatus,lblSelectionStatus.Text);
            bool self=user.MaNguoiDung==AuthService.CurrentUser?.MaNguoiDung||!string.IsNullOrWhiteSpace(user.Email)&&string.Equals(user.Email,AuthService.CurrentUser?.Email,StringComparison.OrdinalIgnoreCase);
            btnResetPassword.Visible=!self;btnResetPassword.Enabled=!self && !_isDeletingUser;btnResetPassword.Text=en?"Reset password":"Đặt lại mật khẩu";
            UITheme.ApplyDangerButton(btnToggle);
            if (!user.TrangThai) UITheme.ApplyPrimaryButton(btnToggle);
            btnToggle.UseConfiguredColors = true;
            btnToggle.Text=user.TrangThai?(en?"Lock account":"Khóa tài khoản"):(en?"Unlock account":"Mở khóa tài khoản");btnToggle.Enabled=(!self||!user.TrangThai) && !_isDeletingUser;
            _toolTip.SetToolTip(btnToggle,self?(en?"Cannot lock your current account.":"Không thể tự khóa tài khoản đang đăng nhập."):" ");

            btnDelete.Visible = admin;
            btnDelete.Enabled = admin && !self && !_isDeletingUser;
            btnDelete.Text = en ? "Delete account" : "Xóa tài khoản";
            btnDelete.NormalColor = System.Drawing.Color.FromArgb(254, 242, 242);
            btnDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnDelete.BorderColor = System.Drawing.Color.FromArgb(254, 202, 202);
            btnDelete.HoverColor = System.Drawing.Color.FromArgb(254, 226, 226);
            btnDelete.PressedColor = System.Drawing.Color.FromArgb(254, 202, 202);
            btnDelete.UseConfiguredColors = true;
            _toolTip.SetToolTip(btnDelete, self
                ? (en ? "Cannot delete your current account." : "Không thể tự xóa tài khoản đang đăng nhập.")
                : (en ? "Delete unused account (accounts with academic history must be locked)." : "Xóa tài khoản chưa phát sinh dữ liệu (tài khoản đã có dữ liệu cần được khóa)."));
        }
        else
        {
            btnDelete.Visible = false;
            btnDelete.Enabled = false;
        }
        ArrangeReceivedUsers();
    }
    private int _lastHoTenWidth;
    private int _lastVaiTroWidth;
    private int _lastFirstDisplayedRow = -1;
    private int _lastDeviceDpi = -1;
    private int _lastGridHeight = -1;
    private int _lastDisplayedRowCount = -1;

    private void ScheduleUserRows(bool force = false, int pass = 0)
    {
        if (_userRowsScheduled || _syncUsers || IsDisposed || !IsHandleCreated || dgvUsers.RowCount == 0) return;

        int hw = dgvUsers.Columns["HoTen"]?.Width ?? 0;
        int vw = dgvUsers.Columns["VaiTro"]?.Width ?? 0;
        int first = dgvUsers.FirstDisplayedScrollingRowIndex;
        int dpi = DeviceDpi;
        int gh = dgvUsers.ClientSize.Height;
        int drc = dgvUsers.DisplayedRowCount(true);

        if (!force && hw > 0 && vw > 0 && hw == _lastHoTenWidth && vw == _lastVaiTroWidth && first == _lastFirstDisplayedRow && dpi == _lastDeviceDpi && gh == _lastGridHeight && drc == _lastDisplayedRowCount)
        {
            return;
        }

        _userRowsScheduled = true;
        try
        {
            BeginInvoke((Action)(() =>
            {
                bool needFollowUp = false;
                try
                {
                    if (IsDisposed || _syncUsers || !IsHandleCreated || dgvUsers.RowCount == 0) return;

                    int curHw = dgvUsers.Columns["HoTen"]?.Width ?? Px(240);
                    int curVw = dgvUsers.Columns["VaiTro"]?.Width ?? Px(200);
                    int curFirst = dgvUsers.FirstDisplayedScrollingRowIndex;
                    int curDpi = DeviceDpi;
                    int curGh = dgvUsers.ClientSize.Height;
                    int curDrc = dgvUsers.DisplayedRowCount(true);

                    if (!force && curHw == _lastHoTenWidth && curVw == _lastVaiTroWidth && curFirst == _lastFirstDisplayedRow && curDpi == _lastDeviceDpi && curGh == _lastGridHeight && curDrc == _lastDisplayedRowCount)
                    {
                        return;
                    }

                    int displayedCount = curDrc;
                    int firstIdx = curFirst >= 0 ? curFirst : 0;
                    int count = displayedCount > 0 ? displayedCount : Math.Min(25, dgvUsers.RowCount);
                    int buffer = 10;
                    int start = Math.Max(0, firstIdx - buffer);
                    int end = Math.Min(dgvUsers.RowCount - 1, firstIdx + count + buffer);

                    using var g = dgvUsers.CreateGraphics();
                    using var fontTitle = new Font("Segoe UI", 13F, FontStyle.Regular);
                    using var fontMeta = new Font("Segoe UI", 12F, FontStyle.Regular);
                    using var fontBody = new Font("Segoe UI", 13F, FontStyle.Regular);

                    for (int i = start; i <= end; i++)
                    {
                        var row = dgvUsers.Rows[i];
                        if (row.Tag is NguoiDung user)
                        {
                            int targetH = MeasureUserRowHeight(g, fontTitle, fontMeta, fontBody, curHw, curVw, user);
                            if (row.Height != targetH)
                            {
                                row.MinimumHeight = Px(72);
                                row.Height = targetH;
                            }
                        }
                    }

                    int finalHw = dgvUsers.Columns["HoTen"]?.Width ?? Px(240);
                    int finalVw = dgvUsers.Columns["VaiTro"]?.Width ?? Px(200);
                    int finalDpi = DeviceDpi;
                    int finalGh = dgvUsers.ClientSize.Height;
                    int finalFirst = dgvUsers.FirstDisplayedScrollingRowIndex;
                    int finalCount = dgvUsers.DisplayedRowCount(true);
                    int finalFirstIdx = finalFirst >= 0 ? finalFirst : 0;
                    int finalEnd = finalFirstIdx + (finalCount > 0 ? finalCount : 1) - 1;

                    bool paramsChanged = finalHw != curHw || finalVw != curVw || finalDpi != curDpi || finalGh != curGh;
                    bool rangeExceeded = finalFirstIdx < start || finalEnd > end;

                    if (paramsChanged || rangeExceeded)
                    {
                        _lastHoTenWidth = -1;
                        _lastVaiTroWidth = -1;
                        _lastFirstDisplayedRow = -1;
                        _lastDeviceDpi = -1;
                        _lastGridHeight = -1;
                        _lastDisplayedRowCount = -1;
                        if (pass < 3) needFollowUp = true;
                    }
                    else
                    {
                        _lastHoTenWidth = curHw;
                        _lastVaiTroWidth = curVw;
                        _lastFirstDisplayedRow = curFirst;
                        _lastDeviceDpi = curDpi;
                        _lastGridHeight = curGh;
                        _lastDisplayedRowCount = curDrc;
                    }
                }
                finally
                {
                    _userRowsScheduled = false;
                }

                if (needFollowUp)
                {
                    ScheduleUserRows(force: true, pass: pass + 1);
                }
            }));
        }
        catch
        {
            _userRowsScheduled = false;
            throw;
        }
    }

    private void ArrangeReceivedUsers()
    {
        if(_arrangingUsers||IsDisposed||!IsHandleCreated)return;_arrangingUsers=true;
        try
        {
            int pad=Px(16),gap=Px(8),h=Px(46),w=Math.Max(1,ClientSize.Width-pad*2);
            int Measure(Button b){b.Font=new Font("Segoe UI", 13F, FontStyle.Bold);b.Padding=new Padding(Px(14),0,Px(14),0);b.Size=new Size(TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+Px(20),h);return b.Width;}
            pnlToolbar.Padding=Padding.Empty;pnlTitleRow.SetBounds(pad,Px(8),w,h);btnAdd.Text=LanguageService.CurrentLanguage=="vi"?"Tạo tài khoản":"New account";
            int aw=Measure(btnAdd);flpTopActions.SetBounds(w-aw,0,aw,h);btnAdd.Margin=Padding.Empty;btnRefresh.Margin=Padding.Empty;
            lblTitle.SetBounds(0,0,Math.Max(1,flpTopActions.Left-gap),h);
            FilterButtonStyle.Apply(btnResetFilter);
            pnlSearchRow.SetBounds(pad,pnlTitleRow.Bottom+gap,w,h);int clear=Measure(btnResetFilter),filter=Measure(btnToggleFilters);
            btnResetFilter.Location=new Point(w-clear,0);btnToggleFilters.Location=new Point(w-(btnResetFilter.Visible?clear+gap:0)-filter,0);QL_TapChi_WinForms.UI.Components.SearchFieldLayout.Place(txtSearch,pnlSearchRow,new Rectangle(0,0,Math.Max(1,btnToggleFilters.Left-gap),h));
            pnlAdvancedFilters.SetBounds(pad,pnlSearchRow.Bottom+gap,w,Px(46));flpAdvancedFilters.WrapContents=false;flpAdvancedFilters.Dock=DockStyle.Fill;
            cboRole.Width=Px(220);cboStatus.Width=Px(185);
            pnlToolbar.Height=(_advancedFiltersExpanded?pnlAdvancedFilters.Bottom:pnlSearchRow.Bottom)+gap;

            // Bố trí thông tin người dùng được chọn trên hàng riêng đầy đủ, không cắt chữ
            var nameSize = TextRenderer.MeasureText(lblSelectionStatus.Text, lblSelectionStatus.Font, new Size(w, 0), TextFormatFlags.WordBreak | TextFormatFlags.Left);
            int nameHeight = Math.Max(Px(28), nameSize.Height + Px(4));
            lblSelectionStatus.SetBounds(Px(12), Px(4), w, nameHeight);

            // Bố trí hàng nút hành động phía dưới hàng tên, đo chính xác chiều cao khi wrap
            int actionTop = lblSelectionStatus.Bottom + Px(4);
            int currentLineWidth = 0;
            int actionRows = 1;
            var visibleButtons = flpUserActions.Controls.Cast<Control>().Where(c => c.Visible).ToArray();
            foreach (Control c in visibleButtons)
            {
                if (c is Button b) Measure(b);
                c.Margin = new Padding(0, 0, gap, Px(4));
                int btnW = c.Width + gap;
                if (currentLineWidth > 0 && currentLineWidth + btnW > w)
                {
                    actionRows++;
                    currentLineWidth = 0;
                }
                currentLineWidth += btnW;
            }
            int actionHeight = visibleButtons.Length > 0 ? actionRows * (h + Px(4)) : 0;
            flpUserActions.SetBounds(Px(12), actionTop, w, actionHeight);
            flpUserActions.PerformLayout();
            pnlSelectionBar.Height = actionTop + actionHeight + Px(8);

            foreach(DataGridViewColumn c in dgvUsers.Columns)if(c.Visible)c.MinimumWidth=30;
        }
        finally{_arrangingUsers=false;}
    }
}