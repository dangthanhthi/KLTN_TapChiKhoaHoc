using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyChuyenNganh
{
    private readonly Label _categoryNameValidation=new(){Name="categoryNameValidation",ForeColor=Color.FromArgb(190,35,35),BackColor=Color.Transparent,Font=new Font("Segoe UI",11F),Visible=false,UseMnemonic=false};
    private bool _syncCategory, _categoryDisposed, _arrangingCategory, _pendingCategorySelection;
    private int _categoryReadVersion;
    private long _categoryGeneration=-1;
    private int? _categoryActor;
    private JournalWorkRole _categoryRole;
    private string? _categoryLoadError;
    internal Func<bool>? ConfirmCategoryDiscardForTesting;
    private bool CategorySourceCurrent => _categoryGeneration==JournalApiClient.CurrentSessionGeneration
        && _categoryActor==AuthService.CurrentUser?.MaNguoiDung && _categoryRole==AuthService.CurrentWorkRole
        && WorkspaceService.CanOpen(WorkspaceSection.Categories) && !_isLoadingCategories && !IsDisposed;
    private bool CanWriteCategory => CategorySourceCurrent && _categoryLoadError==null && AuthService.IsActingAsEIC();
    private ChuyenNganh? SelectedCategory => CategorySourceCurrent ? _allCategories.SingleOrDefault(c=>c.MaChuyenNganh==_selectedId) : null;
    private string CategoryEmptyMessage => _isLoadingCategories ? (LanguageService.CurrentLanguage=="vi"?"Đang tải chuyên ngành…":"Loading subject areas…")
        : _categoryLoadError ?? (_allCategories.Count==0 ? (LanguageService.CurrentLanguage=="vi"?"Chưa có chuyên ngành.":"No subject areas yet.")
        : (LanguageService.CurrentLanguage=="vi"?"Không có chuyên ngành phù hợp.":"No matching subject areas."));

    private void ConfigureReceivedCategory()
    {
        Padding=Padding.Empty;
        pnlEditorContent.Controls.Add(_categoryNameValidation);
        txtTen.TextChanged+=(_,_)=>{_categoryNameValidation.Visible=false;ArrangeReceivedCategory();};
        txtTen.TextChanged+=(_,_)=>UpdateReceivedCategoryActions();txtMoTa.TextChanged+=(_,_)=>UpdateReceivedCategoryActions();
        dgvCategories.CurrentCellChanged+=(_,_)=>ScheduleReceivedCategorySelection();
        dgvCategories.MouseDown+=(_,e)=>
        {
            if(e.Button!=MouseButtons.Right)return;
            int i=dgvCategories.HitTest(e.X,e.Y).RowIndex;
            if(i<0){_syncCategory=true;dgvCategories.ClearSelection();dgvCategories.CurrentCell=null;_syncCategory=false;}
            else {dgvCategories.CurrentCell=dgvCategories.Rows[i].Cells["Ten"];dgvCategories.Rows[i].Selected=true;}
        };
        SizeChanged+=(_,_)=>ArrangeReceivedCategory();DpiChangedAfterParent+=(_,_)=>ArrangeReceivedCategory();
        pnlEditorContent.ClientSizeChanged+=(_,_)=>ArrangeReceivedCategory();
        pnlEditorContent.VisibleChanged+=(_,_)=>ArrangeReceivedCategory();
        foreach(var field in new Control[]{txtTen,txtMoTa,lblNotice,lblFormHeader})
            field.FontChanged+=(_,_)=>ArrangeReceivedCategory();
        HandleCreated+=(_,_)=>ArrangeReceivedCategory();
        WorkspaceRowDensity.BindTitles(dgvCategories,"Ten",r=>(r.Tag as ChuyenNganh)?.TenChuyenNganh);
        Disposed+=(_,_)=>ReleaseCategorySubscriptions();
        pnlToolbar.AutoSize=false;flpTopActions.AutoSize=false;
        foreach(var c in new Control[]{pnlTitleRow,pnlSearchRow,lblTitle,flpTopActions})c.Dock=DockStyle.None;
        lblTitle.AutoSize=false;
        txtSearch.Parent=pnlSearchRow;btnResetFilter.Parent=pnlSearchRow;
        txtSearch.Dock=btnResetFilter.Dock=DockStyle.None;tlpSearch.Visible=false;
        foreach(Control c in pnlEditorContent.Controls)c.Dock=DockStyle.None;
        foreach(var label in new[]{lblFormHeader,lblMaDisplay,lblTen,lblMoTa})label.Padding=Padding.Empty;
        flpFormActions.AutoSize=false;flpFormActions.WrapContents=true;
        foreach(var button in new[]{btnAdd,btnRefresh,btnResetFilter,btnSave,btnCancel,btnDelete})button.AutoSize=false;
        dgvCategories.DefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);
        dgvCategories.RowsDefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);
        dgvCategories.AlternatingRowsDefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);
        UpdateReceivedCategoryActions();
    }

    private void ReleaseCategorySubscriptions()
    {
        if(_categoryDisposed)return;_categoryDisposed=true;++_categoryReadVersion;
        LanguageService.OnLanguageChanged-=ApplyLanguage;AuthService.OnRoleModeChanged-=ApplyPermissions;
        dgvCategories.ContextMenuStrip?.Dispose();_toolTip.Dispose();
    }

    internal bool CanLeaveCategoryWorkspace(bool resetOnDiscard = true)
    {
        if(!HasUnsavedChanges)return true;
        bool discard=ConfirmCategoryDiscardForTesting?.Invoke() ?? MessageBox.Show(FindForm(),
            LanguageService.CurrentLanguage=="vi"?"Bỏ thay đổi chưa lưu của chuyên ngành này?":"Discard unsaved changes to this subject area?",
            LanguageService.CurrentLanguage=="vi"?"Thay đổi chưa lưu":"Unsaved changes",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
        if(discard && resetOnDiscard)ResetReceivedCategory();return discard;
    }

    private void ApplyReceivedCategoryPermissions()
    {
        if(_categoryGeneration>=0&&!CategorySourceCurrent&&!_isLoadingCategories)
        {
            ++_categoryReadVersion;_allCategories.Clear();_syncCategory=true;dgvCategories.Rows.Clear();_syncCategory=false;ResetReceivedCategory();
        }
        bool write=AuthService.IsActingAsEIC();
        _badgeReadOnly.Visible=!write;_badgeReadOnly.Text=LanguageService.CurrentLanguage=="vi"?"Chỉ xem":"Read only";
        btnAdd.Visible=write;btnSave.Visible=btnCancel.Visible=btnDelete.Visible=write;
        txtTen.ReadOnly=txtMoTa.ReadOnly=!CanWriteCategory;
        BalanceLayout();UpdateReceivedCategoryActions();
    }

    private void ApplyReceivedCategoryLanguage()
    {
        if(IsDisposed)return;bool vi=LanguageService.CurrentLanguage=="vi";
        lblTitle.Text=vi?"Chuyên ngành":"Subject areas";btnAdd.Text=vi?"Tạo chuyên ngành":"New subject area";
        btnRefresh.Text=vi?"Làm mới":"Refresh";btnResetFilter.Text=vi?"Bỏ lọc":"Clear filters";
        QL_TapChi_WinForms.UI.Styles.FilterButtonStyle.Apply(btnResetFilter);
        btnDelete.Text=vi?"Xóa chuyên ngành":"Delete subject area";lblTen.Text=vi?"Tên chuyên ngành *":"Subject area name *";lblMoTa.Text=vi?"Mô tả":"Description";
        NetCompatibility.SetSearchPlaceholder(txtSearch,vi?"Tìm tên, mô tả hoặc mã chuyên ngành":"Search name, description or code");
        SetupCategoryColumns();ApplyReceivedCategoryPermissions();RenderReceivedCategories(_selectedId);
    }

    public async Task LoadDataAsync()
    {
        if(IsDisposed||Disposing||!CanLeaveCategoryWorkspace(resetOnDiscard: false))return;
        using var fresh = JournalApiClient.FreshCollectionReads();
        int target=_selectedId,version=++_categoryReadVersion;long generation=JournalApiClient.CurrentSessionGeneration;
        var role=AuthService.CurrentWorkRole;int? actor=AuthService.CurrentUser?.MaNguoiDung;
        bool Current()=>!IsDisposed&&version==_categoryReadVersion&&generation==JournalApiClient.CurrentSessionGeneration&&role==AuthService.CurrentWorkRole&&actor==AuthService.CurrentUser?.MaNguoiDung;
        _isLoadingCategories=true;_categoryLoadError=null;UpdateReceivedCategoryActions();
        try
        {
            if(!WorkspaceService.CanOpen(WorkspaceSection.Categories))throw new InvalidOperationException("Vai trò hiện tại không được mở danh mục chuyên ngành.");
            var list=await Task.Run(()=>ChuyenNganhService.GetAllChuyenNganh(requireSuccess:true));
            if(!Current())return;
            if(list.Any(c=>c.MaChuyenNganh<=0)||list.Select(c=>c.MaChuyenNganh).Distinct().Count()!=list.Count)throw new InvalidOperationException("Không đọc được danh sách chuyên ngành. Hãy mở lại danh sách.");
            _allCategories=list;_categoryGeneration=generation;_categoryActor=actor;_categoryRole=role;
            _isLoadingCategories=false;
            ResetReceivedCategory();
            if(list.SingleOrDefault(c=>c.MaChuyenNganh==target) is {} category)BindReceivedCategory(category);
            RenderReceivedCategories(target);
        }
        catch(Exception)
        {
            if(Current())_categoryLoadError=LanguageService.CurrentLanguage=="vi"?"Chưa tải được chuyên ngành. Đóng và mở lại màn hình để thử lại.":"Unable to load subject areas. Close and reopen this view to retry.";
        }
        finally
        {
            if(!IsDisposed&&version==_categoryReadVersion){_isLoadingCategories=false;UpdateReceivedCategoryActions();dgvCategories.Invalidate();}
        }
    }

    private void RenderReceivedCategories(int target=-1)
    {
        if(_syncCategory||IsDisposed)return;
        bool keep=HasUnsavedChanges||_isCreatingNew;int id=target>=0?target:_selectedId;
        string keyword=txtSearch.Text.Trim();_syncCategory=true;
        try
        {
            dgvCategories.Rows.Clear();
            foreach(var c in _allCategories.Where(c=>keyword.Length==0||(c.TenChuyenNganh??"").Contains(keyword,StringComparison.CurrentCultureIgnoreCase)||(c.MoTa??"").Contains(keyword,StringComparison.CurrentCultureIgnoreCase)||$"CN-{c.MaChuyenNganh:D3}".Contains(keyword,StringComparison.OrdinalIgnoreCase)||c.MaChuyenNganh.ToString()==keyword))
            {
                int i=dgvCategories.Rows.Add(c.MaChuyenNganh,c.TenChuyenNganh,$"{c.SoBaiBao}",string.IsNullOrWhiteSpace(c.MoTa)?"—":c.MoTa);
                dgvCategories.Rows[i].Tag=c;
            }
            dgvCategories.ClearSelection();dgvCategories.CurrentCell=null;
            var row=dgvCategories.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Tag is ChuyenNganh c&&c.MaChuyenNganh==id);
            if(row!=null){dgvCategories.CurrentCell=row.Cells["Ten"];row.Selected=true;}
            else if(!keep)ResetReceivedCategory();
        }
        finally{_syncCategory=false;}
        UpdateReceivedCategoryActions();ResizeCategoryRows();
    }

    private void SelectReceivedCategory()
    {
        if(_syncCategory||!CategorySourceCurrent||dgvCategories.CurrentRow is not {Selected:true,Tag:ChuyenNganh category}||!_allCategories.Contains(category))return;
        if(category.MaChuyenNganh==_selectedId&&!_isCreatingNew)return;
        if(!CanLeaveCategoryWorkspace())
        {
            _syncCategory=true;dgvCategories.ClearSelection();dgvCategories.CurrentCell=null;
            var row=dgvCategories.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Tag is ChuyenNganh c&&c.MaChuyenNganh==_selectedId);
            if(row!=null){dgvCategories.CurrentCell=row.Cells["Ten"];row.Selected=true;}_syncCategory=false;return;
        }
        if(!CategorySourceCurrent||!_allCategories.Contains(category))return;
        BindReceivedCategory(category);UpdateReceivedCategoryActions();
        _syncCategory=true;
        var selected=dgvCategories.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>ReferenceEquals(r.Tag,category));
        if(selected!=null){dgvCategories.CurrentCell=selected.Cells["Ten"];selected.Selected=true;}
        _syncCategory=false;
    }

    private void ScheduleReceivedCategorySelection()
    {
        if(_syncCategory||_pendingCategorySelection||IsDisposed||!IsHandleCreated)return;
        _pendingCategorySelection=true;
        BeginInvoke((Action)(()=>{_pendingCategorySelection=false;if(!IsDisposed)SelectReceivedCategory();}));
    }

    private void BindReceivedCategory(ChuyenNganh c)
    {
        _isCreatingNew=false;_selectedId=c.MaChuyenNganh;_origTen=c.TenChuyenNganh??"";_origMoTa=c.MoTa??"";
        txtTen.Text=_origTen;txtMoTa.Text=_origMoTa;
    }
    private void StartReceivedCategory()
    {
        if(!CanWriteCategory||!CanLeaveCategoryWorkspace())return;
        ResetReceivedCategory();_isCreatingNew=true;UpdateReceivedCategoryActions();txtTen.Focus();
    }
    private void ResetReceivedCategory()
    {
        _categoryNameValidation.Visible=false;
        bool sync=_syncCategory;_syncCategory=true;
        _selectedId=0;_isCreatingNew=false;_origTen=_origMoTa="";txtTen.Clear();txtMoTa.Clear();
        dgvCategories.ClearSelection();dgvCategories.CurrentCell=null;_syncCategory=sync;UpdateReceivedCategoryActions();
    }
    private void UpdateReceivedCategoryActions()
    {
        if(_syncCategory||IsDisposed||pnlEditorContent==null)return;
        UpdateEditorPanelState();btnAdd.Enabled=CanWriteCategory;btnRefresh.Enabled=!_isLoadingCategories;
        btnResetFilter.Visible=!string.IsNullOrWhiteSpace(txtSearch.Text);btnResetFilter.Enabled=btnResetFilter.Visible;txtTen.ReadOnly=txtMoTa.ReadOnly=!CanWriteCategory;
        btnSave.Enabled=CanWriteCategory&&(_isCreatingNew||SelectedCategory!=null&&HasUnsavedChanges);
        btnDelete.Enabled=IsDeleteAllowed;
        if(SelectedCategory is {} c && dgvCategories.CurrentRow?.Tag!=c)
            lblMaDisplay.Text=$"CN-{c.MaChuyenNganh:D3} · "+(LanguageService.CurrentLanguage=="vi"?"Ngoài kết quả tìm kiếm":"Outside search results");
        ArrangeReceivedCategory();
    }

    private void ResizeCategoryRows()
    {
        if(dgvCategories.Columns["Ten"]==null)return;
        foreach(DataGridViewRow r in dgvCategories.Rows)
        {
            if(r.Tag is not ChuyenNganh c)continue;
            r.Height=WorkspaceRowDensity.TitleHeight(dgvCategories,r,"Ten",c.TenChuyenNganh);
        }
    }

    private void ArrangeReceivedCategory()
    {
        if(_arrangingCategory||IsDisposed||!IsHandleCreated)return;_arrangingCategory=true;
        Point scroll=pnlEditorContent.AutoScrollPosition;
        pnlEditorContent.SuspendLayout();
        try
        {
            pnlEditorContent.AutoScrollPosition=Point.Empty;
            int gap=Px(8),h=Px(40),pad=Px(16),w=Math.Max(Px(300),ClientSize.Width-2*pad);
            int Measure(Button b){b.Font=UITheme.FontBody;b.Padding=new Padding(Px(14),0,Px(14),0);b.Size=new Size(TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+Px(20),h);return b.Width;}
            pnlToolbar.Padding=Padding.Empty;pnlTitleRow.SetBounds(pad,Px(8),w,h);
            int aw=btnAdd.Visible?Measure(btnAdd):0;flpTopActions.SetBounds(w-aw,0,aw,h);
            btnAdd.Margin=Padding.Empty;btnRefresh.Margin=Padding.Empty;
            lblTitle.SetBounds(0,0,Math.Max(1,flpTopActions.Left-gap),h);_badgeReadOnly.Location=new Point(TextRenderer.MeasureText(lblTitle.Text,lblTitle.Font).Width+gap,Px(6));
            FilterButtonStyle.Apply(btnResetFilter);
            pnlSearchRow.SetBounds(pad,pnlTitleRow.Bottom+gap,w,h);int clear=Measure(btnResetFilter);btnResetFilter.Location=new Point(w-clear,0);QL_TapChi_WinForms.UI.Components.SearchFieldLayout.Place(txtSearch,pnlSearchRow,new Rectangle(0,0,Math.Max(1,w-(btnResetFilter.Visible?clear+gap:0)),h));
            pnlToolbar.Height=pnlSearchRow.Bottom+gap;
            // Reserve one scrollbar gutter even while the vertical scrollbar is changing.
            int x=Px(16),ew=Math.Max(1,pnlEditorContent.Width-2*x-SystemInformation.VerticalScrollBarWidth),y=Px(12);
            foreach(var b in new[]{btnSave,btnCancel,btnDelete})Measure(b);
            foreach(var b in new[]{btnSave,btnCancel})
            {
                b.Padding=new Padding(Px(8),0,Px(8),0);
                b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+Px(12);
            }
            int actionReserve=(btnSave.Width+btnCancel.Width+gap>ew?h*2+gap:h)+Px(24)+(pnlDeleteAction.Visible?h+Px(8):0);
            int noticeReserve=pnlNotice.Visible?TextRenderer.MeasureText(lblNotice.Text,lblNotice.Font,new Size(Math.Max(1,ew-Px(16)),int.MaxValue),TextFormatFlags.WordBreak).Height+Px(24):0;
            void Field(Control c,int height){c.SetBounds(x,y,ew,height);y+=height+Px(8);}
            foreach(var l in new[]{lblFormHeader,lblMaDisplay,lblTen,lblMoTa})l.AutoSize=false;
            Field(lblFormHeader,Px(30));Field(lblMaDisplay,Px(22));Field(lblTen,Px(24));Field(txtTen,Px(30));
            if(_categoryNameValidation.Visible){int eh=TextRenderer.MeasureText(_categoryNameValidation.Text,_categoryNameValidation.Font,new Size(ew,int.MaxValue),TextFormatFlags.WordBreak).Height+Px(4);Field(_categoryNameValidation,eh);}
            Field(lblMoTa,Px(24));Field(txtMoTa,Math.Clamp(pnlEditorContent.ClientSize.Height-y-actionReserve-noticeReserve,Px(104),Px(180)));
            if(pnlNotice.Visible){pnlNotice.Padding=new Padding(Px(8));int nh=TextRenderer.MeasureText(lblNotice.Text,lblNotice.Font,new Size(Math.Max(1,ew-Px(16)),int.MaxValue),TextFormatFlags.WordBreak).Height+Px(16);Field(pnlNotice,nh);}
            foreach(var b in new[]{btnSave,btnCancel,btnDelete})Measure(b);
            foreach(var b in new[]{btnSave,btnCancel})
            {
                b.Padding=new Padding(Px(8),0,Px(8),0);
                b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+Px(12);
            }
            btnSave.Margin=new Padding(0,0,gap,0);btnCancel.Margin=Padding.Empty;
            int ah=btnSave.Width+btnCancel.Width+gap>ew?h*2+gap:h;flpFormActions.SetBounds(x,y,ew,ah);
            flpFormActions.PerformLayout();y+=flpFormActions.Height+Px(16);
            pnlDeleteAction.SetBounds(x,y,ew,h+Px(8));btnDelete.Dock=DockStyle.None;btnDelete.Location=new Point(Math.Max(0,ew-btnDelete.Width),0);
            if(pnlDeleteAction.Visible)y+=pnlDeleteAction.Height;
            pnlEditorContent.AutoScrollMinSize=new Size(0,y+Px(8));
            pnlGap1.Visible=pnlGap2.Visible=pnlGap3.Visible=false;
            ResizeCategoryRows();
        }
        finally
        {
            pnlEditorContent.ResumeLayout(true);
            pnlEditorContent.AutoScrollPosition=new Point(0,Math.Max(0,-scroll.Y));
            _arrangingCategory=false;
        }
    }
}
