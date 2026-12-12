using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLySoTapChi
{
    private bool _arrangingReceivedIssue, _syncingIssueFilters, _subscriptionsReleased;
    private long _issueSourceGeneration=-1;
    private long _issueDataRevision=-1;
    private int? _issueSourceActor, _selectedArticleId, _boundIssueArticleId, _restoreIssueArticleId, _restoreIssueId;
    private JournalWorkRole _issueSourceRole;
    private ModernButton? _issueTools;
    private bool _manualIssueSplit, _ensureSelectedIssueVisible;
    public void EnsureIssuesLoaded()
    {
        if (_isLoadingIssues) return;
        if (!IssueActorCurrent) LoadIssues();
        else _ = RefreshFromServerAsync();
    }
    private bool IssueSourceIdentityCurrent => _issueDataRevision==JournalApiClient.CurrentDataRevision && _issueSourceGeneration==JournalApiClient.CurrentSessionGeneration
        && _issueSourceRole==AuthService.CurrentWorkRole && _issueSourceActor==AuthService.CurrentUser?.MaNguoiDung
        && AuthService.CurrentWorkRole is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;
    private bool CanDisplaySelectedIssue() => !_isLoadingIssues && _issueLoadError==null
        && (_deleteIssueInProgress ? IssueActorCurrent : IssueSourceIdentityCurrent)
        && dgvIssues.CurrentRow is {Selected:true,Tag:SoTapChi s} && _allIssuesCache.Contains(s);
    private bool CanUseSelectedIssue() => !_deleteIssueInProgress && CanDisplaySelectedIssue();
    private bool CanUseSelectedIssueArticle() => CanUseSelectedIssue()
        && dgvArticlesInIssue.CurrentRow is {Selected:true,Tag:BaiBao b}
        && b.MaSoTapChi==(dgvIssues.CurrentRow!.Tag as SoTapChi)!.MaSoTapChi && _articlesCache.Contains(b);

    private void ReleaseIssueSubscriptions()
    {
        if(_subscriptionsReleased)return;_subscriptionsReleased=true;
        ++_loadVersion;
        LanguageService.OnLanguageChanged-=ApplyLanguage;AuthService.OnRoleModeChanged-=ApplyPermissions;
        _toolTip.Dispose();
    }

    private void ConfigureReceivedIssueLayout()
    {
        ManualGridColumnSizing.Configure(dgvIssues);
        ManualGridColumnSizing.Configure(dgvArticlesInIssue);
        GridHeaderWrapping.Apply(dgvIssues);
        GridHeaderWrapping.Apply(dgvArticlesInIssue);
        pnlToolbar.AutoSize=false;Padding=Padding.Empty;
        foreach(var panel in new[]{pnlTitleRow,pnlSearchRow,pnlAdvancedFilters,pnlIssueActions,pnlSubHeader})
        {panel.AutoSize=false;panel.Dock=DockStyle.None;}
        lblTitle.AutoSize=false;lblTitle.Dock=DockStyle.None;
        lblSelectedIssueHeading.AutoSize=false;lblSelectedIssueHeading.Dock=DockStyle.None;lblSelectedIssueHeading.AutoEllipsis=false;lblSelectedIssueHeading.TextAlign=ContentAlignment.MiddleLeft;
        lblIssueArticlesTitle.AutoSize=false;lblIssueArticlesTitle.Dock=DockStyle.None;lblIssueArticlesTitle.AutoEllipsis=true;lblIssueArticlesTitle.Font=UITheme.FontBodyBold;
        flpTabs.Parent=pnlTitleRow;flpTabs.Dock=DockStyle.None;flpTabs.AutoSize=false;flpTabs.WrapContents=false;
        btnTabAllIssues.Click+=(_,_)=>UpdateTabChoiceState();btnTabPendingPublish.Click+=(_,_)=>UpdateTabChoiceState();
        btnAdd.Parent=pnlTitleRow;btnAdd.Dock=DockStyle.None;btnEdit.Parent=pnlTitleRow;btnEdit.Dock=DockStyle.None;
        txtSearch.Parent=pnlSearchRow;txtSearch.Dock=DockStyle.None;
        btnToggleFilters.Parent=pnlSearchRow;btnToggleFilters.Dock=DockStyle.None;
        btnResetFilter.Parent=pnlSearchRow;btnResetFilter.Dock=DockStyle.None;
        tlpSearch.Visible=false;
        flpActions.AutoSize=flpSubActions.AutoSize=false;
        flpActions.Dock=flpSubActions.Dock=DockStyle.None;
        pnlIssueActions.Parent=pnlTopGrid;pnlIssueActions.Dock=DockStyle.Top;
        lblSelectedIssueHeading.Visible=true;
        flpSubActions.Controls.Add(btnArticleDetail);
        flpSubActions.Controls.Add(btnArticleAdd);
        flpSubActions.Controls.Add(btnArticleEdit);
        flpSubActions.WrapContents=true;
        flpAdvancedFilters.AutoSize=false;flpAdvancedFilters.Dock=DockStyle.Fill;
        cboStatus.DrawMode=DrawMode.OwnerDrawFixed;
        cboStatus.DrawItem+=(_,e)=>
        {
            e.DrawBackground();if(e.Index>=0&&e.Index<cboStatus.Items.Count)
            {
                string value=cboStatus.Items[e.Index]?.ToString()??string.Empty;
                TextRenderer.DrawText(e.Graphics,value,cboStatus.Font,e.Bounds,e.ForeColor,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
            }
            e.DrawFocusRectangle();
        };
        _issueTools=new ModernButton{Name="btnIssueTools",Text="Thao tác với số tạp chí",Font=UITheme.FontBody};ApplySecondaryStyle(_issueTools);flpActions.Controls.Add(_issueTools);
        _issueTools.Click+=(_,_)=>{if(CanUseSelectedIssue())dgvIssues.ContextMenuStrip!.Show(_issueTools,new Point(0,_issueTools.Height));};
        btnExportCsv.Visible=false;
        foreach(var grid in new[]{dgvIssues,dgvArticlesInIssue})
        {
            grid.ColumnWidthChanged+=(_,_)=>QueueIssueRowSizing();
            grid.RowsAdded+=(_,_)=>QueueIssueRowSizing();
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);
            grid.RowsDefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);
            grid.MouseDown+=(_,e)=>
            {
                if(e.Button!=MouseButtons.Right)return;
                int row=grid.HitTest(e.X,e.Y).RowIndex;grid.ClearSelection();
                grid.CurrentCell=row<0?null:grid.Rows[row].Cells[grid==dgvIssues?"TenSo":"TieuDe"];
                if(row>=0)grid.Rows[row].Selected=true;
                UpdateControlsStateForCurrentRow();
            };
        }
        split.SplitterMoved+=(_,_)=>{if(!_arrangingReceivedIssue&&Control.MouseButtons==MouseButtons.Left)_manualIssueSplit=true;};
        VisibleChanged+=(_,_)=>{if(Visible)ArrangeReceivedIssueLayout();};
        SizeChanged+=(_,_)=>ArrangeReceivedIssueLayout();DpiChangedAfterParent+=(_,_)=>ArrangeReceivedIssueLayout();
        Disposed+=(_,_)=>ReleaseIssueSubscriptions();
        UpdateReceivedIssueColumnLabels();ArrangeReceivedIssueLayout();
    }

    private void UpdateReceivedIssueColumnLabels()
    {
        bool en=LanguageService.CurrentLanguage=="en";
        foreach(var item in new[]{("TenSo",en?"Issue / Code":"Số tạp chí / Mã số"),("TrangThai",WorkflowHandlerText.Header(en)),("SoLuongBai",en?"Articles":"Số bài"),("NgayPhatHanh",en?"Issue date":"Ngày phát hành"),("colAction",en?"Action":"Thao tác")})
            if(dgvIssues.Columns[item.Item1] is {} c)c.HeaderText=item.Item2;
        foreach(var item in new[]{("TieuDe",en?"Manuscript":"Bản thảo"),("TacGia",en?"Author / Field":"Tác giả / Chuyên ngành"),("Trang",en?"Pages":"Trang"),("DOI","DOI"),("TinhTrang",WorkflowHandlerText.Header(en)),("colAction",en?"Action":"Thao tác")})
            if(dgvArticlesInIssue.Columns[item.Item1] is {} c)c.HeaderText=item.Item2;
        NetCompatibility.SetSearchPlaceholder(txtSearch,en?"Search issue name, code, volume or year":"Tìm tên số, mã số, tập hoặc năm");
    }

    private void SelectReceivedIssueArticle(int id)
    {
        var row=dgvArticlesInIssue.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Tag is BaiBao b&&b.MaBaiBao==id);
        if(row==null)return;
        dgvArticlesInIssue.ClearSelection();dgvArticlesInIssue.CurrentCell=row.Cells["TieuDe"];row.Selected=true;
    }

    private void UpdateReceivedIssueActions()
    {
        bool en=LanguageService.CurrentLanguage=="en",editor=AuthService.CurrentWorkRole==JournalWorkRole.Editor;
        bool selected=CanDisplaySelectedIssue();var issue=selected?dgvIssues.CurrentRow!.Tag as SoTapChi:null;
        bool article=CanUseSelectedIssueArticle();
        if(article)_selectedArticleId=((BaiBao)dgvArticlesInIssue.CurrentRow!.Tag!).MaBaiBao;
        bool editable=issue!=null&&SoTapChiService.GetPermissions(issue).CanEdit;
        bool eic=AuthService.CurrentWorkRole==JournalWorkRole.EditorInChief;
        bool isPendingTab=_currentTab==IssueTabMode.PendingPublish;
        lblTitle.Text=isPendingTab
            ?(en?(eic?"Issue release approval":"Issues awaiting approval / release"):(eic?"Duyệt phát hành số":"Số tạp chí chờ duyệt / phát hành"))
            :(en?"Journal Issue Management":(LanguageService.Get("Issues_Title")??"Quản lý số tạp chí"));
        flpTabs.Visible=eic;
        btnTabAllIssues.Visible=eic;
        btnTabPendingPublish.Visible=eic;
        if(eic)
        {
            UpdateTabCounts();
            UpdateTabStyles();
            UpdateTabChoiceState();
        }
        btnAdd.Visible=editor;btnAdd.Enabled=editor&&!_isLoadingIssues;btnAdd.Text=en?"New issue":"Tạo số mới";
        pnlIssueActions.Visible=selected||editor||eic;
        foreach(var button in new[]{_btnPreparation,btnEdit,btnSubmitApproval,btnPublish,btnDelete,btnViewTOC,btnExportCsv,btnArticleAdd,btnArticleEdit,btnArticleRemove,btnArticleDetail,btnArticleExportCsv})
        {button.Visible=false;button.Enabled=false;}
        if(_issueTools!=null){_issueTools.Visible=false;_issueTools.Enabled=false;_issueTools.Text=en?"Actions for this issue":"Thao tác với số tạp chí";}
        if(issue!=null)
        {
            lblSelectedIssueHeading.Text=en?$"No. {issue.So} ({issue.Nam})":$"Số {issue.So} ({issue.Nam})";
            _toolTip.SetToolTip(lblSelectedIssueHeading,issue.HienThiTenSo);
            _btnPreparation.Visible=false;
            _btnPreparation.Enabled=false;
            _btnPreparation.Text=editable?(en?"Prepare contents":"Chuẩn bị nội dung"):(en?"View contents":"Xem nội dung số");
            btnSubmitApproval.Visible=false;btnSubmitApproval.Enabled=false;
            btnPublish.Visible=false;btnPublish.Enabled=false;
            btnPublish.Text=btnSubmitApproval.Text=en?"Release dossier":"Hồ sơ phát hành";
            if(editable)ApplyPrimaryStyle(_btnPreparation);else ApplySecondaryStyle(_btnPreparation);
            if(eic||!editable)ApplyPrimaryStyle(editor?btnSubmitApproval:btnPublish);else ApplySecondaryStyle(btnSubmitApproval);
            btnEdit.Visible=editor;btnEdit.Enabled=SoTapChiService.GetPermissions(issue).CanView;
            btnEdit.Text=editable?(en?"Edit issue information":"Sửa thông tin số"):(en?"View issue information":"Xem thông tin số");
            bool canDeleteIssue = !_deleteIssueInProgress && eic && IssueWorkflowPolicy.GetStage(issue.TrangThai) is IssueWorkflowStage.Draft or IssueWorkflowStage.Returned;
            btnDelete.Visible = eic;
            btnDelete.Enabled = canDeleteIssue;
            btnDelete.Text = en ? "Delete draft issue" : "Xóa số nháp";
            if (canDeleteIssue)
            {
                btnDelete.NormalColor = Color.FromArgb(254, 242, 242);
                btnDelete.ForeColor = Color.FromArgb(220, 38, 38);
                btnDelete.BorderColor = Color.FromArgb(254, 202, 202);
                btnDelete.HoverColor = Color.FromArgb(254, 226, 226);
                btnDelete.PressedColor = Color.FromArgb(254, 202, 202);
                _toolTip.SetToolTip(btnDelete, en ? "Delete draft issue (assigned articles will return to waiting queue)" : "Xóa số nháp (bài báo đã xếp sẽ được đưa về chờ xếp số)");
            }
            else
            {
                btnDelete.NormalColor = Color.FromArgb(248, 250, 252);
                btnDelete.ForeColor = Color.FromArgb(100, 116, 139);
                btnDelete.BorderColor = Color.FromArgb(226, 232, 240);
                btnDelete.HoverColor = Color.FromArgb(241, 245, 249);
                btnDelete.PressedColor = Color.FromArgb(226, 232, 240);
                _toolTip.SetToolTip(btnDelete, en ? "Cannot delete: issue is published or not in draft" : "Không thể xóa: số đã phát hành hoặc không phải nháp");
            }
            btnViewTOC.Enabled=true;btnExportCsv.Enabled=dgvIssues.Rows.Count>0;
            btnArticleDetail.Visible=false;btnArticleDetail.Enabled=false;btnArticleDetail.Text=en?"View manuscript":"Xem hồ sơ bài";
            // All contents changes use the versioned preparation dossier.
            btnArticleAdd.Visible=btnArticleAdd.Enabled=false;
            btnArticleEdit.Visible=btnArticleEdit.Enabled=false;
            btnArticleRemove.Visible=btnArticleRemove.Enabled=false;
            btnArticleExportCsv.Visible=false;btnArticleExportCsv.Enabled=dgvArticlesInIssue.Rows.Count>0;
            lblIssueArticlesTitle.Text=en?$"Articles · No. {issue.So} ({issue.Nam})":"Bài thuộc số "+issue.So+" ("+issue.Nam+")";
            _toolTip.SetToolTip(lblIssueArticlesTitle,issue.HienThiTenSo);
        }
        else
        {
            lblIssueArticlesTitle.Text=en?"Articles in selected issue":"Bài thuộc số đã chọn";
            lblSelectedIssueHeading.Text=en?"Select an issue above to view articles.":"Chọn số tạp chí ở bảng trên để xem bài báo.";
            _btnPreparation.Visible=false;
            _btnPreparation.Enabled=false;
            btnPublish.Visible=false;
            btnPublish.Enabled=false;
        }
        flpSubActions.Visible=selected&&article;
        ApplySecondaryStyle(btnArticleDetail);ApplySecondaryStyle(btnArticleAdd);ApplySecondaryStyle(btnArticleEdit);
        if (_deleteIssueInProgress)
        {
            foreach (var button in new[]{_btnPreparation,btnEdit,btnSubmitApproval,btnPublish,btnDelete,btnViewTOC,btnExportCsv,btnArticleAdd,btnArticleEdit,btnArticleRemove,btnArticleDetail,btnArticleExportCsv})
                button.Enabled=false;
            if (_issueTools!=null) _issueTools.Enabled=false;
            _toolTip.SetToolTip(btnDelete,en?"Deleting draft issue…":"Đang xử lý xóa số nháp…");
        }
        btnAdd.Enabled=editor&&!_isLoadingIssues&&!_deleteIssueInProgress;
        btnRefresh.Enabled=!_isLoadingIssues&&!_deleteIssueInProgress;
        pnlSearchRow.Enabled=pnlAdvancedFilters.Enabled=flpTabs.Enabled=dgvIssues.Enabled=dgvArticlesInIssue.Enabled=!_deleteIssueInProgress;
        UpdateReceivedIssueColumnLabels();ArrangeReceivedIssueLayout();
    }

    private void OpenDefaultSelectedIssue()
    {
        if(!CanUseSelectedIssue())return;
        if(AuthService.CurrentWorkRole==JournalWorkRole.Editor&&_btnPreparation.Enabled)_btnPreparation.PerformClick();
        else if(btnPublish.Enabled)btnPublish.PerformClick();
    }

    private void BindReceivedIssueMenu(DataGridView grid,bool article)
    {
        bool CanManageContents(SoTapChi issue) => AuthService.CurrentWorkRole==JournalWorkRole.Editor && SoTapChiService.GetPermissions(issue).CanEdit;
        var menu=new QL_TapChi_WinForms.UI.Components.JournalContextMenu{Font=UITheme.FontBody};grid.ContextMenuStrip=menu;
        menu.Opening+=(_,e)=>
        {
            menu.Items.Clear();
            if(article?!CanUseSelectedIssueArticle():!CanUseSelectedIssue()){e.Cancel=true;return;}
            e.Cancel=false;
            UpdateControlsStateForCurrentRow();bool en=LanguageService.CurrentLanguage=="en";
            void Add(string text,EventHandler handler,bool enabled=true)=>menu.Items.Add(new ToolStripMenuItem(text,null,handler){Enabled=enabled});
            if(article)
            {
                Add(btnArticleDetail.Text,BtnArticleDetail_Click,btnArticleDetail.Enabled);
                if (dgvArticlesInIssue.CurrentRow?.Tag is BaiBao selectedArticle
                    && WorkflowListService.IsCurrent(selectedArticle.WorkflowState)
                    && selectedArticle.WorkflowState!.Cases.Any(c => c != WorkflowListCase.Unverified))
                    Add(en ? "Open work needing attention" : "Mở việc cần xử lý", async (_, _) => await OpenSelectedIssueArticleWorkAsync());
                if(btnArticleEdit.Enabled)Add(en?"Edit pages / DOI":"Sửa trang / DOI",BtnArticleEdit_Click);
                if(btnArticleRemove.Enabled)Add(en?"Remove from issue":"Gỡ bài khỏi số",BtnArticleRemove_Click);
                var issue=(SoTapChi)dgvIssues.CurrentRow!.Tag!;
                if(CanManageContents(issue))
                    Add(en?"Manage article in contents":"Quản lý bài trong nội dung số",BtnArticleEdit_Click);
                menu.Items.Add(new ToolStripSeparator());
                Add(en?"Export this issue's articles":"Xuất danh sách bài thuộc số",(_,_)=>DataExportHelper.ExportToCsv(dgvArticlesInIssue,"JST_BaiBaoTheoSo","DANH SÁCH BÀI BÁO THEO SỐ TẠP CHÍ"),btnArticleExportCsv.Enabled);
            }
            else
            {
                if(_btnPreparation.Enabled)Add(_btnPreparation.Text,(_,_)=>_btnPreparation.PerformClick());
                Add(btnEdit.Text,BtnEdit_Click,btnEdit.Enabled);
                if(btnSubmitApproval.Enabled)Add(btnSubmitApproval.Text,BtnSubmitApproval_Click);
                if(btnPublish.Enabled)Add(btnPublish.Text,BtnPublishIssue_Click);
                Add(en?"Table of contents":"Mục lục số báo",BtnViewTOC_Click);
                Add(en?"Export issue list":"Xuất danh sách số",(_,_)=>DataExportHelper.ExportToCsv(dgvIssues,"JST_DanhSachSoTapChi","DANH SÁCH SỐ TẠP CHÍ"),btnExportCsv.Enabled);
                if(btnDelete.Enabled){menu.Items.Add(new ToolStripSeparator());Add(en?"Delete draft issue":"Xóa số nháp",BtnDeleteIssue_Click);}
            }
        };
        Disposed+=(_,_)=>menu.Dispose();
    }

    private void UpdateTabChoiceState()
    {
        ButtonPalette.SetChoice(btnTabAllIssues, _currentTab == IssueTabMode.AllIssues);
        ButtonPalette.SetChoice(btnTabPendingPublish, _currentTab == IssueTabMode.PendingPublish);
    }

    private void ArrangeReceivedIssueLayout()
    {
        if(_arrangingReceivedIssue||IsDisposed)return;
        _arrangingReceivedIssue=true;
        try
        {
            int pad=Px(16),gap=Px(8),h=Px(40),width=Math.Max(Px(340),ClientSize.Width-2*pad);
            bool compact = _advancedFiltersExpanded && ClientSize.Height < Px(600);
            pnlToolbar.Padding=Padding.Empty;
            int ButtonWidth(Button b){b.AutoSize=false;b.Font=UITheme.FontBody;b.Padding=new Padding(Px(14),0,Px(14),0);b.Size=new Size(TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+Px(20),h);return b.Width;}
            // Size the parent before positioning its right-anchored children.
            pnlTitleRow.SetBounds(pad,Px(compact?4:8),width,pnlTitleRow.Height);
            int rightX=width;
            if(btnRefresh.Visible){int rw=ButtonWidth(btnRefresh);rightX-=rw;btnRefresh.SetBounds(rightX,0,rw,h);rightX-=gap;}
            if(btnAdd.Visible){int cw=ButtonWidth(btnAdd);rightX-=cw;btnAdd.SetBounds(rightX,0,cw,h);rightX-=gap;}
            if(btnEdit.Visible){int ew=ButtonWidth(btnEdit);rightX-=ew;btnEdit.SetBounds(rightX,0,ew,h);btnEdit.BringToFront();rightX-=gap;}
            int avail=Math.Max(0,rightX);

            if(flpTabs.Visible)
            {
                UpdateTabChoiceState();
                int t1w=ButtonWidth(btnTabAllIssues),t2w=ButtonWidth(btnTabPendingPublish);
                int tabsW=t1w+gap+t2w;
                int titleW=TextRenderer.MeasureText(lblTitle.Text,lblTitle.Font).Width+Px(16);

                if(titleW+gap+tabsW<=avail)
                {
                    flpTabs.WrapContents=false;
                    flpTabs.Height=h;
                    btnTabAllIssues.Margin=new Padding(0,0,gap,0);
                    btnTabPendingPublish.Margin=Padding.Empty;
                    btnTabAllIssues.Width=t1w;
                    btnTabPendingPublish.Width=t2w;
                    pnlTitleRow.SetBounds(pad,Px(compact?4:8),width,h);
                    int tabsX=Math.Max(titleW+gap,avail-tabsW);
                    flpTabs.SetBounds(tabsX,0,tabsW,h);
                    lblTitle.SetBounds(0,0,Math.Max(Px(80),tabsX-gap),h);
                }
                else
                {
                    int row2Top=h+Px(4);
                    lblTitle.SetBounds(0,0,Math.Max(Px(80),avail),h);
                    if(tabsW>width)
                    {
                        flpTabs.WrapContents=true;
                        int tabsH=2*h+gap;
                        btnTabAllIssues.Margin=new Padding(0,0,gap,gap);
                        btnTabPendingPublish.Margin=Padding.Empty;
                        btnTabAllIssues.Width=Math.Min(t1w,width);
                        btnTabPendingPublish.Width=Math.Min(t2w,width);
                        flpTabs.SetBounds(0,row2Top,width,tabsH);
                        pnlTitleRow.SetBounds(pad,Px(compact?4:8),width,row2Top+tabsH);
                    }
                    else
                    {
                        flpTabs.WrapContents=false;
                        btnTabAllIssues.Margin=new Padding(0,0,gap,0);
                        btnTabPendingPublish.Margin=Padding.Empty;
                        btnTabAllIssues.Width=t1w;
                        btnTabPendingPublish.Width=t2w;
                        flpTabs.SetBounds(0,row2Top,tabsW,h);
                        pnlTitleRow.SetBounds(pad,Px(compact?4:8),width,row2Top+h);
                    }
                }
                flpTabs.PerformLayout();
            }
            else
            {
                pnlTitleRow.SetBounds(pad,Px(compact?4:8),width,h);
                lblTitle.SetBounds(0,0,Math.Max(1,avail>0?avail:width),h);
            }
            FilterButtonStyle.Apply(btnResetFilter);
            pnlSearchRow.Padding=Padding.Empty;pnlSearchRow.SetBounds(pad,pnlTitleRow.Bottom+gap,width,h);
            int clear=ButtonWidth(btnResetFilter),filter=ButtonWidth(btnToggleFilters);
            btnResetFilter.Location=new Point(width-clear,0);btnToggleFilters.Location=new Point(width-(btnResetFilter.Visible?clear+gap:0)-filter,0);
            int searchRight = btnToggleFilters.Left - gap;
            QL_TapChi_WinForms.UI.Components.SearchFieldLayout.Place(txtSearch,pnlSearchRow,new Rectangle(0,0,Math.Max(Px(100),searchRight),h));
            pnlAdvancedFilters.SetBounds(pad,pnlSearchRow.Bottom+gap,width,Px(38));
            int labelYear=TextRenderer.MeasureText(lblYear.Text,lblYear.Font).Width,labelStatus=TextRenderer.MeasureText(lblStatus.Text,lblStatus.Font).Width;
            cboYear.Width=Px(145);cboStatus.Width=Math.Max(Px(160),Math.Min(Px(265),width-Px(220)-labelYear-labelStatus));
            flpAdvancedFilters.WrapContents=false;
            int y=(_advancedFiltersExpanded?pnlAdvancedFilters.Bottom:pnlSearchRow.Bottom)+Px(compact ? 4 : 8);
            pnlToolbar.Height=y;
            pnlSpacer.Height = compact ? 0 : gap;
            pnlTopGrid.Padding = pnlBottomGrid.Padding = new Padding(Px(8), Px(compact ? 4 : 8), Px(8), Px(compact ? 4 : 8));
            pnlSubHeader.Dock=DockStyle.Top;
            int subWidth=Math.Max(1,pnlBottomGrid.ClientSize.Width-pnlBottomGrid.Padding.Horizontal);
            int used=0, actionRows=1;
            foreach(Control c in flpActions.Controls)
            {
                if(c is Button b)ButtonWidth(b);c.Margin=new Padding(0,0,gap,gap);
                if(!c.Visible)continue;
                if(used>0&&used+c.Width+gap>subWidth-Px(8)){actionRows++;used=0;}
                used+=c.Width+gap;
            }
            int issueWidth=Math.Max(1,pnlTopGrid.ClientSize.Width-pnlTopGrid.Padding.Horizontal);
            var visibleActions=flpActions.Controls.Cast<Control>().Where(c=>c.Visible).ToArray();
            int desiredWidth=visibleActions.Sum(c=>c.Width)+Math.Max(0,visibleActions.Length-1)*gap;
            bool stackActions=desiredWidth>0&&issueWidth-desiredWidth-gap<Px(240);
            int labelWidth=Math.Max(1,issueWidth-Px(8)-(stackActions?0:desiredWidth+(desiredWidth>0?gap:0)));
            int labelHeight=Math.Max(h,lblSelectedIssueHeading.GetPreferredSize(new Size(labelWidth,0)).Height);
            int actionWidth=Math.Min(desiredWidth,Math.Max(1,stackActions?issueWidth:issueWidth-labelWidth-gap));
            int x=0;actionRows=1;
            foreach(var c in visibleActions)
            {
                c.Margin=new Padding(0,0,c==visibleActions.Last()?0:gap,Px(4));
                if(x>0&&x+c.Width>actionWidth){actionRows++;x=0;}
                x+=c.Width+gap;
            }
            int actionHeight=visibleActions.Length>0?actionRows*(h+Px(4)):0;
            int actionTop=stackActions?labelHeight+Px(4):0;
            lblSelectedIssueHeading.SetBounds(Px(4),0,labelWidth,labelHeight);
            flpActions.Padding=Padding.Empty;flpActions.WrapContents=true;
            flpActions.SetBounds(issueWidth-actionWidth,actionTop,actionWidth,actionHeight);
            flpActions.PerformLayout();
            if(pnlIssueActions.Visible)pnlIssueActions.Height=Math.Max(labelHeight,actionTop+flpActions.Height);
            int articleWidth=0;
            foreach(Control c in flpSubActions.Controls)
            {
                if(c is Button b)ButtonWidth(b);c.Margin=new Padding(0,0,gap,0);
                if(c.Visible)articleWidth+=c.Width+gap;
            }
            int articleRows=articleWidth>subWidth-Px(170)?2:1;
            int articleActionsWidth=Math.Min(articleWidth,Math.Max(1,subWidth-Px(170)));
            flpSubActions.SetBounds(subWidth-articleActionsWidth,0,articleActionsWidth,articleRows*(h+Px(4)));
            flpSubActions.PerformLayout();
            pnlSubHeader.Height=flpSubActions.Visible?flpSubActions.Height:Px(30);
            lblIssueArticlesTitle.SetBounds(Px(4),0,Math.Max(1,subWidth-(flpSubActions.Visible?articleActionsWidth+gap:0)-Px(8)),Math.Min(h,pnlSubHeader.Height));
            split.Panel1MinSize=0;split.Panel2MinSize=0;
            if(split.Height>Px(180)&&!_manualIssueSplit)
            {
                pnlTopGrid.PerformLayout();pnlBottomGrid.PerformLayout();
                int topOverhead=split.Panel1.ClientSize.Height-dgvIssues.Height;
                int bottomOverhead=split.Panel2.ClientSize.Height-dgvArticlesInIssue.Height;
                int usable=split.Height-split.SplitterWidth;
                int distance=Math.Clamp((usable+topOverhead-bottomOverhead)/2,Px(90),Math.Max(Px(90),usable-Px(100)));
                if(Math.Abs(split.SplitterDistance-distance)>2)split.SplitterDistance=distance;
            }
            foreach(var grid in new[]{dgvIssues,dgvArticlesInIssue})
            {
                if (grid == dgvIssues) FitIssueReadingColumns();
                else if (!ManualGridColumnSizing.IsManual(grid))
                {
                    foreach(var spec in new[]{("TieuDe",240,58), ("TacGia",180,42)})
                    {
                        var column=grid.Columns[spec.Item1];
                        column.MinimumWidth=Px(spec.Item2);
                        column.FillWeight=spec.Item3;
                        column.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
                    }
                    foreach(var spec in new[]{("Trang",75), ("DOI",180), ("TinhTrang",155), ("colAction",145)})
                    {
                        var column=grid.Columns[spec.Item1];
                        column.MinimumWidth=Px(spec.Item2);
                        column.Width=Px(spec.Item2);
                        column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;
                    }
                }
                GridHeaderWrapping.Refresh(grid);
                ResizeIssueWorkspaceRows(grid);
            }
            if(_ensureSelectedIssueVisible&&dgvIssues.CurrentRow is {Selected:true} selected&&selected.Index>=0)
            {
                _ensureSelectedIssueVisible=false;
                dgvIssues.FirstDisplayedScrollingRowIndex=selected.Index;
            }
        }
        finally{_arrangingReceivedIssue=false;}
    }
}
