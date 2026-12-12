using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmSoTapChiDialog
{
    private bool _metadataReady,_metadataSaving,_metadataLoading;
    private int? _metadataActor;
    private long _metadataSession;
    private JournalWorkRole _metadataRole;
    private readonly Button _metadataRetry=new QL_TapChi_WinForms.UI.Components.ActionButton(){AutoSize=true,Text="Thử lại"};


    private readonly QL_TapChi_WinForms.UI.Workflow.WorkflowInputDraft _metadataDraft = new();
    private bool _metadataHasSource;
    private bool MetadataSessionCurrent()=>!IsDisposed&&!Disposing&&AuthService.IsLoggedIn
        &&_metadataActor==AuthService.CurrentUser?.MaNguoiDung&&_metadataSession==JournalApiClient.CurrentSessionGeneration&&_metadataRole==AuthService.CurrentWorkRole;
    private bool CanEditMetadata=>!_loadFailed&&!_metadataLoading&&!_metadataSaving&&MetadataSessionCurrent()
        &&(_issue.MaSoTapChi<=0?SoTapChiService.GetPermissions(null).CanCreate:SoTapChiService.GetPermissions(_issue).CanEdit);
    private void InitializeMetadataLifecycle()
    {
        _metadataActor=AuthService.CurrentUser?.MaNguoiDung;_metadataSession=JournalApiClient.CurrentSessionGeneration;_metadataRole=AuthService.CurrentWorkRole;
        Shown+=async(_,_)=>{ if(!WorkspaceMetadataMode) await LoadMetadataAsync(); };
        _metadataRetry.Click+=async(_,_)=>await LoadMetadataAsync();
        FormClosing+=(_,e)=>{if(_metadataSaving&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
        void Invalidate(){void Clear(){if(IsDisposed||Disposing)return;_loadFailed=true;_metadataLoading=false;_selectedCoverPath=null;txtTenSo.Clear();lblTenAnhBia.Text = string.Empty;picBiaPreview.Image?.Dispose();picBiaPreview.Image=null;_coverCts?.Cancel();ShowMetadataNotice("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại cửa sổ.",false);ApplyPermissions();}if(InvokeRequired){try{BeginInvoke((Action)Clear);}catch(InvalidOperationException){}}else Clear();}
        AuthService.OnRoleModeChanged+=Invalidate;JournalApiClient.OnSessionExpired+=Invalidate;
        Disposed+=(_,_)=>{AuthService.OnRoleModeChanged-=Invalidate;JournalApiClient.OnSessionExpired-=Invalidate;LanguageService.OnLanguageChanged-=ApplyLanguage;_coverCts?.Cancel();_coverCts?.Dispose();_coverCts=null;picBiaPreview.Image?.Dispose();};
        ApplyPermissions();
    }
    private async Task LoadMetadataAsync()
    {
        if(_metadataLoading||_metadataSaving||!MetadataSessionCurrent())return;
        var restoreDraft = _metadataDraft.CaptureChanges();
        bool coverChanged = _metadataHasSource && _selectedCoverPath != (_issue.HinhAnhBia ?? _issue.AnhBiaUrl);
        string? pendingCover = _selectedCoverPath;
        string pendingCoverLabel = lblTenAnhBia.Text;
        _metadataLoading=true;_loadFailed=true;_metadataBody.Visible=_metadataHasSource;ApplyPermissions();ShowMetadataNotice(LanguageService.CurrentLanguage=="en"?"Loading issue…":"Đang tải thông tin số…",false);
        int id=_issue.MaSoTapChi;
        try
        {
            var result=await Task.Run(()=>{
                if(id>0){var fresh=JournalApiClient.Read<SoTapChi>($"/api/desktop-editorial/issues/{id}");if(fresh==null||fresh.MaSoTapChi!=id||fresh.So<=0||fresh.Tap<=0||fresh.Nam<1||string.IsNullOrWhiteSpace(fresh.TrangThai))throw new InvalidOperationException(JournalApiClient.LastError??"Không đọc được đúng số tạp chí.");return fresh;}
                int next=SoTapChiService.GetNextSoTapChi(out int volume);return new SoTapChi{Tap=volume,So=next,Nam=TimeZoneHelper.VietnamToday.Year,TenSo=$"Tạp chí Khoa học và Công nghệ - Số {next}",TrangThai="Đang biên tập"};
            });
            if(!MetadataSessionCurrent())return;
            _issue=result;_selectedCoverPath=result.HinhAnhBia??result.AnhBiaUrl;_loadFailed=false;BindData();
            _metadataHasSource = true;
            _workspaceMetadata.Accept(MetadataDraft);
            _metadataDraft.Accept(txtTenSo, numTap, numNam, chkCoPhatHanh, dtpPhatHanh);
            restoreDraft();
            if (coverChanged)
            {
                _selectedCoverPath = pendingCover;
                lblTenAnhBia.Text = pendingCoverLabel;
                LoadCoverImage(pendingCover);
            }
            _metadataBody.Visible=true;ShowMetadataNotice(null,false);
        }
        catch(Exception ex){if(MetadataSessionCurrent()){_loadFailed=true;ShowMetadataNotice(ex.Message,true);}}
        finally{if(!IsDisposed&&!Disposing){_metadataLoading=false;ApplyPermissions();}}
    }
    private void ShowMetadataNotice(string? message,bool retry)
    {lblSub.Text=message??"";lblSub.Visible=!string.IsNullOrWhiteSpace(message);_metadataRetry.Visible=retry;ArrangeMetadataLayout();}
    private void ConfigureMetadataLayout()
    {
        int P(int n)=>(int)Math.Round(n*DeviceDpi/96f);
        SuspendLayout();FormBorderStyle=FormBorderStyle.Sizable;MinimumSize=new Size(P(580),P(520));ClientSize=new Size(P(680),P(650));
        _metadataScroll.Padding=new Padding(P(20),P(12),P(20),P(12));
        if (!_metadataScroll.Controls.Contains(_metadataBody))
        {
            _metadataBody.AutoSize = true;
            _metadataBody.BackColor = Color.White;
            _metadataBody.ColumnCount = 3;
            _metadataBody.ColumnStyles.Clear();
            _metadataBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            _metadataBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            _metadataBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            _metadataBody.Dock = DockStyle.Top;
            _metadataBody.RowCount = 10;
            _metadataBody.RowStyles.Clear();
            for (int r = 0; r < 10; r++) _metadataBody.RowStyles.Add(new RowStyle());
            _metadataScroll.Controls.Add(_metadataBody);
        }
        if (!pnlBiaButtons.Controls.Contains(btnChonBia)) { btnChonBia.Dock = DockStyle.None; pnlBiaButtons.Controls.Add(btnChonBia); }
        if (!pnlBiaButtons.Controls.Contains(btnXoaBia)) { btnXoaBia.Dock = DockStyle.None; pnlBiaButtons.Controls.Add(btnXoaBia); }
        if (!pnlFooter.Controls.Contains(pnlFooterActions)) pnlFooter.Controls.Add(pnlFooterActions);
        if (!pnlFooterActions.Controls.Contains(btnCancel)) { btnCancel.Dock = DockStyle.None; pnlFooterActions.Controls.Add(btnCancel); }
        if (!pnlFooterActions.Controls.Contains(btnSave)) { btnSave.Dock = DockStyle.None; pnlFooterActions.Controls.Add(btnSave); }
        if (!pnlHeader.Controls.Contains(lblSub)) pnlHeader.Controls.Add(lblSub);


        void Add(Control c,int col,int row,int span=1){c.Parent=_metadataBody;c.Margin=new Padding(0,P(4),P(12),P(8));c.Dock=DockStyle.Fill;_metadataBody.SetCellPosition(c,new TableLayoutPanelCellPosition(col,row));_metadataBody.SetColumnSpan(c,span);}


        foreach(var l in new[]{lblTen,lblTap,lblSo,lblNam,lblTrangThai,lblBia}){l.Font=new Font("Segoe UI",11F,FontStyle.Bold);l.AutoSize=true;}
        foreach(var c in new Control[]{txtTenSo,lblTenAnhBia,numTap,numSo,numNam,cboTrangThai,dtpPhatHanh,chkCoPhatHanh})c.Font=new Font("Segoe UI",11F);
        txtTenSo.MaxLength=300;chkCoPhatHanh.AutoSize=true;
        lblTenAnhBia.Height=P(28);
        lblTenAnhBia.TextChanged+=(_,_)=>lblTenAnhBia.Visible=!string.IsNullOrWhiteSpace(lblTenAnhBia.Text);
        numTap.Minimum=1;numTap.Maximum=int.MaxValue;numNam.Minimum=1;numNam.Maximum=9999;numSo.Minimum=0;numSo.Maximum=int.MaxValue;
        Add(lblTen,0,0,3);Add(txtTenSo,0,1,3);Add(lblTap,0,2);Add(lblSo,1,2);Add(lblNam,2,2);Add(numTap,0,3);Add(numSo,1,3);Add(numNam,2,3);
        Add(chkCoPhatHanh,0,4,2);Add(lblTrangThai,2,4);Add(dtpPhatHanh,0,5,2);Add(cboTrangThai,2,5);Add(lblBia,0,6,3);Add(lblTenAnhBia,0,7,3);Add(pnlBiaButtons,0,8,3);Add(picBiaPreview,0,9,3);
        TextInputLayout.WrapCell(txtTenSo,_metadataBody);
        pnlBiaButtons.AutoSize=true;pnlBiaButtons.WrapContents=true;picBiaPreview.Height=P(300);picBiaPreview.SizeMode=PictureBoxSizeMode.Zoom;
        pnlFooterActions.AutoSize=true;pnlFooterActions.WrapContents=false;pnlFooterActions.Dock=DockStyle.Right;pnlFooterActions.FlowDirection=FlowDirection.LeftToRight;pnlFooterActions.Controls.SetChildIndex(btnCancel,0);
        foreach(var b in new Button[]{btnChonBia,btnXoaBia,btnSave,btnCancel,_metadataRetry}){b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=true;b.MinimumSize=new Size(P(90),P(40));b.Padding=new Padding(P(12),P(4),P(12),P(4));if(b is ModernButton modern){modern.UseConfiguredColors=true;modern.NormalColor=b==btnSave?ButtonPalette.Primary:Color.White;modern.HoverColor=b==btnSave?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);modern.PressedColor=b==btnSave?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);modern.ForeColor=b==btnSave?Color.White:Color.FromArgb(30,41,59);}}
        pnlHeader.BackColor=Color.White;lblTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblTitle.ForeColor=Color.FromArgb(15,23,42);lblTitle.AutoSize=false;lblSub.Font=new Font("Segoe UI",11F);lblSub.ForeColor=Color.FromArgb(185,28,28);lblSub.AutoSize=false;lblSub.Text="";lblSub.Visible=false;pnlHeader.Controls.Add(_metadataRetry);_metadataRetry.Visible=false;
        _metadataReady=true;SizeChanged+=(_,_)=>ArrangeMetadataLayout();ArrangeMetadataLayout();ResumeLayout(true);
    }
    private void ArrangeMetadataLayout()
    {
        if(!_metadataReady||IsDisposed)return;int P(int n)=>(int)Math.Round(n*DeviceDpi/96f);int w=Math.Max(P(100),ClientSize.Width-P(40));
        int title=TextRenderer.MeasureText(lblTitle.Text,lblTitle.Font,new Size(w,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height;
        lblTitle.SetBounds(P(20),P(14),w,title);int next=lblTitle.Bottom+P(8);
        if(lblSub.Visible){int available=Math.Max(P(100),w-(_metadataRetry.Visible?_metadataRetry.PreferredSize.Width+P(12):0));lblSub.SetBounds(P(20),next,available,TextRenderer.MeasureText(lblSub.Text,lblSub.Font,new Size(available,int.MaxValue),TextFormatFlags.WordBreak).Height+P(8));next=lblSub.Bottom+P(8);}
        if(_metadataRetry.Visible){_metadataRetry.Location=new Point(ClientSize.Width-P(20)-_metadataRetry.PreferredSize.Width,lblTitle.Bottom+P(8));next=Math.Max(next,_metadataRetry.Bottom+P(8));}
        pnlHeader.Height=next;pnlFooter.Height=Math.Max(P(64),pnlFooterActions.PreferredSize.Height+P(8));
    }
}
