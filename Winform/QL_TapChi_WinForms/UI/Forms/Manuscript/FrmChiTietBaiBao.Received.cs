using System.Diagnostics;
using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChiTietBaiBao
{
    public bool ParentRefreshRequired {get;private set;}
    private static readonly JsonSerializerOptions DossierJson = new(JsonSerializerDefaults.Web);
    private List<TapTinBaiBao> _dossierFiles = new();
    private List<LichSuTrangThai> _dossierHistory = new();
    private List<DongTacGia> _dossierCoauthors = new();
    private SoTapChi? _dossierIssue;
    private readonly Dictionary<string,string> _dossierErrors = new();
    private readonly HashSet<string> _dossierActions = new();
    private readonly Label _dossierPages = new() { Name="lblSavedPages", AutoSize=true, Font=UITheme.FontBody };
    private CancellationTokenSource? _dossierCts;
    private long _dossierSession;
    private int? _dossierActor;
    private JournalWorkRole _dossierRole;
    private int _dossierVersion, _evaluationVersion;
    private bool _dossierLoading, _bindingDossier, _openingDossier, _arrangingDossier, _dossierReleased;
    private string? _dossierError, _evaluationError;
    private PhieuDanhGia? _selectedEvaluation;
    private (PhanCongPhanBien First,PhanCongPhanBien Second)? _comparisonPair;
    private bool DossierEn => LanguageService.CurrentLanguage=="en";
    private bool DossierRoleAllowed => AuthService.IsLoggedIn && (AuthService.IsActingAsEditor() || AuthService.CurrentWorkRole==JournalWorkRole.EditorInChief);
    private bool DossierCurrent => !IsDisposed&&!Disposing&&!_dossierLoading&&_dossierError==null&&DossierRoleAllowed&&_baiBao?.MaBaiBao==_maBaiBao
        &&_dossierActor==AuthService.CurrentUser?.MaNguoiDung&&_dossierSession==JournalApiClient.CurrentSessionGeneration&&_dossierRole==AuthService.CurrentWorkRole;
    private int DPx(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
    private static string DossierStamp(DateTime? value)=>value is { Year:>1 } v?v.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"):"—";

    private void ConfigureDossierGrids()
    {
        void Grid(DataGridView grid,(string Name,float Weight)[] columns)
        {
            UITheme.ApplyModernGridStyle(grid,enableContentSizing:false);grid.Columns.Clear();grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            grid.MultiSelect=false;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.ReadOnly=true;
            grid.DefaultCellStyle.Font=UITheme.FontBody;grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.RowTemplate.Height=DPx(44);
            foreach(var c in columns)grid.Columns.Add(new DataGridViewTextBoxColumn{Name=c.Name,HeaderText=c.Name,FillWeight=c.Weight,MinimumWidth=30,SortMode=DataGridViewColumnSortMode.Automatic});
            grid.DefaultCellStyle.SelectionBackColor=UITheme.Sky100;grid.DefaultCellStyle.SelectionForeColor=UITheme.TextPrimary;
            grid.CellToolTipTextNeeded+=(_,e)=>{if(e.RowIndex>=0&&e.ColumnIndex>=0)e.ToolTipText=grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();};
            EditorialLayout.ShowEmptyState(grid,()=>_dossierLoading?(DossierEn?"Loading…":"Đang tải…"):_dossierError??(_dossierErrors.TryGetValue(grid.Name,out var error)?error:(DossierEn?"No records.":"Chưa có dữ liệu.")));
            bool scheduled=false;void Fit(){if(scheduled||grid.IsDisposed||!grid.IsHandleCreated)return;scheduled=true;grid.BeginInvoke((Action)(()=>{scheduled=false;if(!grid.IsDisposed)foreach(DataGridViewRow row in grid.Rows)WorkspaceRowDensity.FitReviewRow(grid,row);}));}
            grid.ColumnWidthChanged+=(_,_)=>Fit();grid.RowsAdded+=(_,_)=>Fit();grid.SizeChanged+=(_,_)=>Fit();
        }
        Grid(dgvFiles,new[]{("Ten",44f),("Loai",25f),("Vong",11f),("Ngay",20f)});
        Grid(dgvReviewers,new[]{("Ten",34f),("DonVi",18f),("Vong",7f),("HanHoanThanh",18f),("TrangThai",19f),("Diem",8f),("KienNghi",12f),("VaiTro",22f)});
        foreach(string column in new[]{"DonVi","Diem","KienNghi"})dgvReviewers.Columns[column].Visible=false;
        dgvReviewers.Columns["VaiTro"].DisplayIndex=1;
        Grid(dgvHistory,new[]{("ThoiGian",17f),("TuTrangThai",15f),("SangTrangThai",15f),("NguoiThucHien",18f),("GhiChu",35f)});
    }

    private void ConfigureDossierEvents()
    {
        tabDetails.Selecting+=(_,e)=>
        {
            if(e.TabPage!=tabReview||dgvReviewers.CurrentCell!=null||!IsHandleCreated)return;
            _enteringReviewerTab=true;
            BeginInvoke((Action)(()=>
            {
                try{if(!IsDisposed&&tabDetails.SelectedTab==tabReview){dgvReviewers.ClearSelection();dgvReviewers.CurrentCell=null;}}
                finally{_enteringReviewerTab=false;}
            }));
        };
        if(!pnlReviewTop.Controls.Contains(_btnCompareReviews))pnlReviewTop.Controls.Add(_btnCompareReviews);
        _btnCompareReviews.Click+=async(_,_)=>await OpenComparisonAsync();btnViewScore.Click+=BtnViewScore_Click;
        btnPreviewFile.Click+=async(_,_)=>await OpenDossierFileAsync(dgvFiles.CurrentRow?.Tag as TapTinBaiBao,false);
        btnDownloadFile.Click+=async(_,_)=>await OpenDossierFileAsync(dgvFiles.CurrentRow?.Tag as TapTinBaiBao,true);
        dgvFiles.SelectionChanged+=(_,_)=>ApplyFileActions();dgvFiles.CurrentCellChanged+=(_,_)=>ApplyFileActions();
        dgvReviewers.SelectionChanged+=(_,_)=>BeginReadSelectedEvaluation();dgvReviewers.CurrentCellChanged+=(_,_)=>BeginReadSelectedEvaluation();
        dgvFiles.CellDoubleClick+=async(_,e)=>{if(e.RowIndex>=0)await OpenDossierFileAsync(dgvFiles.Rows[e.RowIndex].Tag as TapTinBaiBao,false);};
        dgvReviewers.CellDoubleClick+=async(_,e)=>{if(e.RowIndex>=0)await OpenSelectedEvaluationAsync();};
        foreach(var grid in new[]{dgvFiles,dgvReviewers})grid.MouseDown+=(_,e)=>{if(e.Button==MouseButtons.Right&&grid.HitTest(e.X,e.Y).RowIndex<0){grid.ClearSelection();grid.CurrentCell=null;}};
    }

    private void ConfigureReceivedDossier()
    {
        ConfigureReviewerRoleNotice();
        ReadableTabs.Apply(tabDetails);
        MinimumSize=new Size(640,420);stepper.Visible=false;
        lblTitleVn.Font=UITheme.FontTitle;lblTitleVn.AutoSize=true;lblTitleVn.Height=DPx(60);lblTitleVn.AutoEllipsis=true;
        lblTitleEn.Font=UITheme.FontBody;lblTitleEn.AutoSize=true;lblTitleEn.Height=DPx(26);lblTitleEn.AutoEllipsis=true;
        lblAuthor.Font=UITheme.FontBody;lblAuthor.AutoSize=true;lblAuthor.Height=DPx(27);lblAuthor.AutoEllipsis=true;
        lblStatusBadge.Font=UITheme.FontBodyBold;
        foreach(var control in new Control[]{cboIssues,numPageStart,numPageEnd,txtDoi})control.Enabled=false;
        txtDoi.ReadOnly=true;cboIssues.DropDownStyle=ComboBoxStyle.DropDownList;
        txtDoi.Enabled=true;txtDoi.BackColor=Color.White;txtDoi.TabStop=false;cboIssues.Visible=false;
        numPageStart.Minimum=numPageEnd.Minimum=0;numPageStart.Visible=numPageEnd.Visible=lblPageEnd.Visible=false;
        _authorRevisionHeading.Visible=_authorRevisionTextBox.Visible=_grpRevisionChecklist.Visible=false;
        var publication=tabPublish.Controls.OfType<TableLayoutPanel>().Single();
        _dossierPages.Dock=DockStyle.Top;_dossierPages.Margin=new Padding(0,0,0,16);publication.Controls.Add(_dossierPages,0,publication.RowCount++);
        publication.SetRow(numPageStart,publication.RowCount++);publication.SetRow(_dossierPages,5);
        foreach(var pair in new[]{("Screening",btnCheckPlagiarism),("Preparation",btnAssignNewReviewer),("Initial",btnAccept),("Revision",btnRequestRevision),("RevisionDecision",btnPreRevision),("Proof",btnSendToGalley),("Supplemental",btnReviewer3)})
        {string key=pair.Item1;pair.Item2.Click+=async(_,_)=>await OpenDossierActionAsync(key);}
        btnAssignPbTab.Click+=async(_,_)=>await OpenDossierActionAsync("Monitoring");
        btnPublish.Click+=BtnPublish_Click;
        publication.Controls.Add(btnSendProof,0,publication.RowCount++);
        var publicationActions=new FlowLayoutPanel{Name="publicationDossierActions",Dock=DockStyle.Top,AutoSize=true,WrapContents=true};
        publicationActions.Controls.Add(btnSendProof);publicationActions.Controls.Add(btnPublish);publication.Controls.Add(publicationActions,0,publication.RowCount++);
        foreach(var button in new[]{btnSendProof,btnPublish}){button.Dock=DockStyle.None;button.AutoSize=false;button.Height=DPx(40);button.Margin=new Padding(0,0,DPx(8),DPx(8));}
        btnSendProof.Click+=async(_,_)=>await OpenDossierActionAsync("Issue");
        WorkflowHeaderPresentation.RemoveReload(_reloadDossier);
        UITheme.ApplySecondaryButton(_reloadDossier);UITheme.ApplySecondaryButton(_closeDossier);
        if(!flpActions.Controls.Contains(_reloadDossier))flpActions.Controls.Add(_reloadDossier);
        if(!Controls.Contains(pnlDossierFooter)){Controls.Add(pnlDossierFooter);pnlDossierFooter.SendToBack();}
        if(!pnlDossierFooter.Controls.Contains(_closeDossier))pnlDossierFooter.Controls.Add(_closeDossier);
        var footer=pnlDossierFooter;
        void FitClose(){_closeDossier.AutoSize=false;_closeDossier.Font=UITheme.FontBodyBold;_closeDossier.Size=new Size(TextRenderer.MeasureText(_closeDossier.Text,_closeDossier.Font).Width+DPx(32),DPx(40));_closeDossier.Location=new Point(Math.Max(DPx(16),footer.ClientSize.Width-DPx(16)-_closeDossier.Width),DPx(12));footer.Height=DPx(64);}
        footer.SizeChanged+=(_,_)=>FitClose();_closeDossier.TextChanged+=(_,_)=>FitClose();DpiChanged+=(_,_)=>FitClose();FitClose();
        _reloadDossier.Click+=async(_,_)=>await ReloadDossierAsync();_closeDossier.Click+=(_,_)=>Close();
        tabDetails.SelectedIndexChanged+=(_,_)=>{ApplyDossierActions();ArrangeReviewTopButtons();};
        SizeChanged+=(_,_)=>ArrangeDossierActions();DpiChanged+=(_,_)=>ArrangeDossierActions();
        JournalApiClient.OnSessionExpired+=InvalidateDossier;
        Disposed+=(_,_)=>{if(_dossierReleased)return;_dossierReleased=true;CancelDossierRead();++_evaluationVersion;LanguageService.OnLanguageChanged-=ApplyLanguage;AuthService.OnRoleModeChanged-=HandleRoleModeChanged;JournalApiClient.OnSessionExpired-=InvalidateDossier;_authorToolTip.Dispose();};
        ClearDossier();
    }

    private void CancelDossierRead(){var old=_dossierCts;_dossierCts=null;old?.Cancel();}
    private void InvalidateDossier()
    {
        if(IsDisposed)return;if(InvokeRequired){BeginInvoke((Action)InvalidateDossier);return;}
        foreach(var child in OwnedForms)child.Close();
        CancelDossierRead();++_dossierVersion;++_evaluationVersion;_dossierLoading=false;ClearDossier();
        _dossierError=DossierEn?"Session or role changed. Close and reopen the article.":"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Đóng và mở lại bài báo.";ApplyDossierActions();
    }
    private void ClearDossier()
    {
        articleProgress.Clear();
        _bindingDossier=true;++_evaluationVersion;_baiBao=null;_reviewers.Clear();_dossierFiles.Clear();_dossierHistory.Clear();_dossierCoauthors.Clear();_dossierIssue=null;
        _dossierActions.Clear();_dossierErrors.Clear();_selectedEvaluation=null;_comparisonPair=null;_evaluationError=null;ClearReviewerRoles();
        foreach(var grid in new[]{dgvFiles,dgvReviewers,dgvHistory}){grid.Rows.Clear();grid.CurrentCell=null;}
        cboIssues.Items.Clear();txtDoi.Clear();numPageStart.Value=numPageEnd.Value=0;
        foreach(var label in new[]{lblTitleVn,lblTitleEn,lblCode,lblAuthor,lblCategory,lblDoi,lblStatusBadge})label.Text="";
        txtAbstract.Clear();_englishAbstract.Clear();txtKeywords.Clear();_dossierPages.Text="—";_bindingDossier=false;
        ApplyDossierActions();
    }

    private sealed record DossierRows<T>(List<T> Rows,string? Error);
    private async Task<DossierRows<T>> DossierList<T>(string path,Func<T,(int Id,int Article)> key,CancellationToken token) where T:class
    {
        var read=await JournalApiClient.GetReadAsync(path,token);
        if(read.Value is not JsonElement array||array.ValueKind!=JsonValueKind.Array||read.Error!=null)return new(new(),DossierEn?"Unable to load this section. Refresh to retry.":"Chưa tải được phần này. Đóng và mở lại bài báo để thử lại.");
        try
        {
            var rows=new List<T>();foreach(var item in array.EnumerateArray())
            {
                var row=item.Deserialize<T>(DossierJson)??throw new JsonException();
                if(row is PhanCongPhanBien assignment&&(assignment.MaNguoiDung<=0||assignment.SoVong<=0||!item.TryGetProperty("soVong",out _)))throw new JsonException();
                if(row is TapTinBaiBao versionedFile&&!item.TryGetProperty("soVong",out _))versionedFile.SoVong=0;
                if(row is TapTinBaiBao file&&(!item.TryGetProperty("ngayTaiLen",out var date)||date.ValueKind==JsonValueKind.Null))file.NgayTaiLen=default;
                if(row is LichSuTrangThai history&&(!item.TryGetProperty("ngayChuyen",out var when)||when.ValueKind==JsonValueKind.Null))history.NgayChuyen=default;
                rows.Add(row);
            }
            if(rows.Any(r=>key(r).Id<=0||key(r).Article!=_maBaiBao)||rows.Select(r=>key(r).Id).Distinct().Count()!=rows.Count)throw new JsonException();
            return new(rows,null);
        }
        catch(JsonException){return new(new(),DossierEn?"Section identity/data mismatch.":"Dữ liệu phần này không khớp bài báo.");}
    }
    private readonly WorkspaceListRead _dossierReads = new();
    internal Task ReloadDossierAsync() => _dossierReads.RunAsync(true, async () =>
    {
        await ReloadDossierCoreAsync();
        return DossierCurrent;
    });

    private async Task ReloadDossierCoreAsync()
    {
        if(IsDisposed||Disposing||_openingDossier)return;
        int fileId=(dgvFiles.CurrentRow?.Tag as TapTinBaiBao)?.MaTapTin??0,assignmentId=(dgvReviewers.CurrentRow?.Tag as PhanCongPhanBien)?.MaPhanCong??0;
        CancelDossierRead();var source=new CancellationTokenSource();_dossierCts=source;int version=++_dossierVersion;
        var role=AuthService.CurrentWorkRole;long session=JournalApiClient.CurrentSessionGeneration;int? actor=AuthService.CurrentUser?.MaNguoiDung;
        var pin=new NguoiDungService.SelfProfilePin();
        bool Current()=>!IsDisposed&&!Disposing&&pin.IsCurrent&&!source.IsCancellationRequested&&version==_dossierVersion&&role==AuthService.CurrentWorkRole&&session==JournalApiClient.CurrentSessionGeneration&&actor==AuthService.CurrentUser?.MaNguoiDung&&DossierRoleAllowed;
        bool preserve=_dossierReads.HasSource&&_baiBao?.MaBaiBao==_maBaiBao;
        if(!preserve)ClearDossier();
        else{_dossierErrors.Clear();_dossierActions.Clear();_dossierIssue=null;_selectedEvaluation=null;_comparisonPair=null;_evaluationError=null;ClearReviewerRoles();}
        _dossierError=null;_dossierLoading=true;ApplyDossierActions();
        try
        {
            if(!DossierRoleAllowed||_maBaiBao<=0){_dossierError=DossierEn?"This role or manuscript ID cannot open the article details.":"Vai trò hoặc mã bài không được mở bài báo này.";return;}
            var root=$"/api/desktop-editorial/articles/{_maBaiBao}";var read=await JournalApiClient.GetReadAsync(root,source.Token);if(!Current())return;
            BaiBao? article=null;try{article=read.Value?.Deserialize<BaiBao>(DossierJson);}catch(JsonException){}
            if(read.Error!=null||article?.MaBaiBao!=_maBaiBao||read.Value?.TryGetProperty("trangThai",out var status)!=true||status.ValueKind!=JsonValueKind.String||string.IsNullOrWhiteSpace(status.GetString())){_dossierError=read.StatusCode==404?(DossierEn?"Manuscript no longer available.":"Không tìm thấy bài báo."):(DossierEn?"Unable to load manuscript. Refresh to retry.":"Chưa tải được bài báo. Đóng và mở lại bài báo để thử lại.");return;}
            var files=DossierList<TapTinBaiBao>(root+"/files",f=>(f.MaTapTin,f.MaBaiBao),source.Token);
            var history=DossierList<LichSuTrangThai>(root+"/history",h=>(h.MaLichSu,h.MaBaiBao),source.Token);
            var coauthors=DossierList<DongTacGia>(root+"/coauthors",c=>(c.MaDongTacGia,c.MaBaiBao),source.Token);
            var assignments=DossierList<PhanCongPhanBien>($"/api/desktop-editorial/assignments?maBaiBao={_maBaiBao}",r=>(r.MaPhanCong,r.MaBaiBao),source.Token);
            await Task.WhenAll(files,history,coauthors,assignments);if(!Current())return;
            _dossierFiles=files.Result.Rows;_dossierHistory=history.Result.Rows;_dossierCoauthors=coauthors.Result.Rows;_reviewers=assignments.Result.Rows;
            foreach(var pair in new[]{(dgvFiles.Name,files.Result.Error),(dgvHistory.Name,history.Result.Error),(dgvReviewers.Name,assignments.Result.Error),("authors",coauthors.Result.Error)})if(pair.Item2!=null)_dossierErrors[pair.Item1]=pair.Item2;
            if(article.MaSoTapChi is >0)
            {
                var issue=await JournalApiClient.GetReadAsync("/api/desktop-editorial/issues",source.Token);if(!Current())return;
                try
                {
                    var rows=issue.Value?.Deserialize<List<SoTapChi>>(DossierJson);
                    if(rows!=null&&rows.All(r=>r.MaSoTapChi>0)&&rows.Select(r=>r.MaSoTapChi).Distinct().Count()==rows.Count)_dossierIssue=rows.SingleOrDefault(r=>r.MaSoTapChi==article.MaSoTapChi);
                }
                catch(JsonException){}
                if(issue.Error!=null||_dossierIssue?.MaSoTapChi!=article.MaSoTapChi){_dossierIssue=null;_dossierErrors["issue"]=DossierEn?"Unable to load the assigned issue.":"Chưa tải được số đã gán.";}
            }
            _baiBao=article;_dossierActor=actor;_dossierSession=session;_dossierRole=role;_dossierLoading=false;
            BaiBaoService.MarkArticleAsViewed(_maBaiBao); // Local read marker only; no server command.
            RenderDossier(fileId,assignmentId,refreshEvaluation:true);
            await ReadDossierActionsAsync(source.Token);if(Current())ApplyDossierActions();
        }
        catch(OperationCanceledException){}
        catch(Exception){if(Current())_dossierError=DossierEn?"Unable to load article. Refresh to retry.":"Chưa tải được dữ liệu bài báo. Đóng và mở lại để thử lại.";}
        finally{if(!IsDisposed&&version==_dossierVersion){_dossierLoading=false;ApplyDossierActions();}if(ReferenceEquals(_dossierCts,source))_dossierCts=null;source.Dispose();}
    }

    private void ApplyDossierLanguage()
    {
        Text=DossierEn?"Manuscript details":"Chi tiết bài báo";
        tabContent.Text=DossierEn?"Content and files":"Nội dung và file";tabReview.Text=DossierEn?"Peer review":"Phản biện";tabHistory.Text=DossierEn?"History":"Lịch sử";tabPublish.Text=DossierEn?"Publication":"Thông tin xuất bản";
        lblAbstractHead.Text=DossierEn?"Abstract":"Tóm tắt";_englishAbstractHeading.Text=DossierEn?"English abstract":"Tóm tắt tiếng Anh";lblKwHead.Text=DossierEn?"Keywords":"Từ khóa";lblFilesHead.Text=DossierEn?"Attached files":"File đính kèm";
        lblReviewList.Text=DossierEn?"Reviewer assignments":"Phân công phản biện";lblPubTitle.Text=DossierEn?"Saved publication information":"Thông tin xuất bản đã lưu";
        lblIssueSelect.Text=DossierEn?"Assigned issue":"Số tạp chí đã gán";lblPageStart.Text=DossierEn?"Pages":"Trang";lblDoiInput.Text="DOI";
        string[][] headers=DossierEn?new[]{new[]{"File name","File type","Round","Uploaded"},new[]{"Reviewer","Affiliation","Round","Deadline","Status","Score","Recommendation","Assignment role"},new[]{"Time","From","To","Actor","Notes"}}:new[]{new[]{"Tên file","Loại file","Vòng","Ngày tải"},new[]{"Người phản biện","Đơn vị","Vòng","Hạn","Trạng thái","Điểm","Kiến nghị","Vai trò phân công"},new[]{"Thời gian","Từ trạng thái","Đến trạng thái","Người thực hiện","Nội dung"}};
        int gridIndex=0;foreach(var grid in new[]{dgvFiles,dgvReviewers,dgvHistory}){for(int i=0;i<grid.Columns.Count;i++)grid.Columns[i].HeaderText=headers[gridIndex][i];gridIndex++;}
        btnPreviewFile.Text=DossierEn?"View file":"Xem file";btnDownloadFile.Text=DossierEn?"Download":"Tải xuống";
        RenderDossier();ApplyDossierActions();
    }

    private void RenderDossier(int? keepFile=null,int? keepAssignment=null,bool refreshEvaluation=false)
    {
        if(_bindingDossier||_baiBao==null)return;
        int file=keepFile??(dgvFiles.CurrentRow?.Tag as TapTinBaiBao)?.MaTapTin??0,assignment=keepAssignment??(dgvReviewers.CurrentRow?.Tag as PhanCongPhanBien)?.MaPhanCong??0;
        _bindingDossier=true;
        try
        {
            var b=_baiBao;articleProgress.Bind(b.MaBaiBao,b.TrangThai);lblCode.Text=b.MaDinhDanh;lblTitleVn.Text=b.TieuDe;lblTitleEn.Text=b.TieuDeTiengAnh;lblTitleEn.Visible=!string.IsNullOrWhiteSpace(b.TieuDeTiengAnh);
            lblAuthor.Text=(DossierEn?"Author: ":"Tác giả: ")+(b.TenTacGia??"—");
            _authorToolTip.SetToolTip(lblAuthor,string.Join("\n",new[]{b.TenTacGia,b.DonViTacGia,b.EmailTacGia}.Concat(_dossierCoauthors.Select(c=>c.HoTen+" · "+c.DonVi))));
            _authorToolTip.SetToolTip(lblTitleVn,b.TieuDe);lblStatusBadge.Text=DossierEn?LanguageService.TranslateStatus(b.TrangThai):b.TrangThai;
            lblStatusBadge.BackColor = System.Drawing.Color.Transparent;lblStatusBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;lblCategory.Text=(DossierEn?"Field: ":"Chuyên ngành: ")+(b.TenChuyenNganh??"—");
            lblDoi.Text="DOI: "+(string.IsNullOrWhiteSpace(b.MaDOI)?"—":b.MaDOI);
            txtAbstract.Text=string.IsNullOrWhiteSpace(b.TomTat)?(DossierEn?"Not provided":"Chưa có"):HuitJournal.Shared.RichTextPlain.ToPlainText(b.TomTat,Environment.NewLine);
            _englishAbstract.Text=string.IsNullOrWhiteSpace(b.TomTatTiengAnh)?(DossierEn?"Not provided":"Chưa có"):HuitJournal.Shared.RichTextPlain.ToPlainText(b.TomTatTiengAnh,Environment.NewLine);txtKeywords.Text=b.TuKhoa;
            using var filesDelta=new GridDeltaUpdate(dgvFiles,true,r=>(r.Tag as TapTinBaiBao)?.MaTapTin.ToString());
            foreach(var f in _dossierFiles)filesDelta.Row(f.MaTapTin.ToString(),f,f.TenTapTin,LanguageService.TranslateFileType(f.LoaiTapTin),f.SoVong>0?f.SoVong.ToString():"—",DossierStamp(f.NgayTaiLen));
            filesDelta.Complete();
            using var reviewsDelta=new GridDeltaUpdate(dgvReviewers,true,r=>(r.Tag as PhanCongPhanBien)?.MaPhanCong.ToString());
            foreach(var r in _reviewers)
            {
                string due=r.TrangThai=="Chờ phản hồi"?(r.HanPhanHoi is {} reply?DossierStamp(reply)+(DossierEn?" · reply":" · trả lời"):"—"):(r.HanHoanThanh is {} date?DossierStamp(date)+(DossierEn?" · evaluation":" · nộp phiếu"):"—");
                int i=reviewsDelta.Row(r.MaPhanCong.ToString(),r,r.TenPhanBien+(string.IsNullOrWhiteSpace(r.DonViPhanBien)?"":"\n"+r.DonViPhanBien),r.DonViPhanBien,r.SoVong,due,EditorialUiText.ReviewStatus(r.TrangThai,DossierEn),r.DiemTongKet?.ToString("0.0")??"—",DossierEn?LanguageService.TranslateRecommendation(r.KienNghi):r.KienNghi??"—",ReviewerRoleText(r));
                dgvReviewers.Rows[i].Cells["VaiTro"].ToolTipText=ReviewerRoleDetail(r);
            }
            reviewsDelta.Complete();
            RenderReviewerRoleNotice();
            using var historyDelta=new GridDeltaUpdate(dgvHistory,true,r=>(r.Tag as LichSuTrangThai)?.MaLichSu.ToString());
            foreach(var h in _dossierHistory.OrderByDescending(h=>h.NgayChuyen).ThenByDescending(h=>h.MaLichSu))historyDelta.Row(h.MaLichSu.ToString(),h,DossierStamp(h.NgayChuyen),DossierEn?LanguageService.TranslateStatus(h.TrangThaiCu??"—"):h.TrangThaiCu??"—",DossierEn?LanguageService.TranslateStatus(h.TrangThaiMoi):h.TrangThaiMoi,h.TenNguoiThucHien,h.GhiChu);
            historyDelta.Complete();
            foreach(var grid in new[]{dgvFiles,dgvReviewers,dgvHistory}){grid.ClearSelection();grid.CurrentCell=null;}
            void Restore(DataGridView grid,Func<object?,bool> predicate){var row=grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>predicate(r.Tag));if(row!=null){grid.CurrentCell=row.Cells[0];row.Selected=true;}}
            if(file>0)Restore(dgvFiles,x=>x is TapTinBaiBao f&&f.MaTapTin==file);if(assignment>0)Restore(dgvReviewers,x=>x is PhanCongPhanBien r&&r.MaPhanCong==assignment);
            cboIssues.Items.Clear();if(_dossierIssue!=null){cboIssues.Items.Add(_dossierIssue.HienThiTenSo);cboIssues.SelectedIndex=0;}else{cboIssues.Items.Add(_dossierErrors.GetValueOrDefault("issue")??(DossierEn?"Unassigned":"Chưa gán"));cboIssues.SelectedIndex=0;}
            txtDoi.Text=string.IsNullOrWhiteSpace(b.MaDOI)?"—":b.MaDOI;
            _dossierPages.Text=(b.TrangBatDau?.ToString()??"—")+" – "+(b.TrangKetThuc?.ToString()??"—");
        }
        finally{_bindingDossier=false;if(_initialTabIndex<0&&_baiBao!=null&&tabDetails!=null&&tabReview!=null&&(_baiBao.TrangThai is "Đang phản biện" or "Chờ phản hồi" or "Reviewing" or "Under Review"||_reviewers.Count>0&&_baiBao.TrangThai!="Chờ sơ duyệt")){if(tabDetails.SelectedTab!=tabReview)tabDetails.SelectedTab=tabReview;}ApplyFileActions();ApplyDossierActions();if(refreshEvaluation)BeginReadSelectedEvaluation();}
    }

    private async Task ReadDossierActionsAsync(CancellationToken token)
    {
        if(_baiBao==null)return;int version=_dossierVersion;var b=_baiBao;
        async Task Probe(string key,Func<(bool View,string? Error)> read)
        {
            if(token.IsCancellationRequested)return;
            var result=await Task.Run(read,token);if(token.IsCancellationRequested||!DossierCurrent||version!=_dossierVersion)return;
            if(result.View)_dossierActions.Add(key);else if(result.Error!=null)_dossierErrors[key]=DossierEn?"Unable to check a workflow status. Refresh to retry.":"Chưa kiểm tra được tiến trình xử lý bài. Đóng và mở lại bài báo để thử lại.";
        }
        var probes=new List<Task>();
        if(IntakeListService.GetGroupForStatus(b.TrangThai)!=null)probes.Add(Probe("Screening",()=>{var s=AuthService.CurrentWorkRole==JournalWorkRole.Editor?ScreeningDossierService.Load(_maBaiBao):ScreeningDossierService.LoadForEic(_maBaiBao);return(ScreeningDossierService.GetPermissions(s).CanView,s.Error);}));
        if(b.HasInitialReviewWorkflow)
        {
            probes.Add(ReadInitialDossierContextAsync(version,token));
        }
        if(ReviewPreparationService.CanOpen&&(b.HasInitialReviewWorkflow||b.TrangThai=="Đang phản biện"))probes.Add(Probe("Preparation",()=>{var r=ReviewPreparationService.Read(_maBaiBao);return(ReviewPreparationService.GetPermissions(r.Snapshot).CanView,r.Error);}));
        if(_reviewers.Count>0)probes.Add(Probe("Monitoring",()=>{var r=ReviewMonitoringService.Read(_maBaiBao);return(ReviewMonitoringService.GetPermissions(r.Snapshot).CanView,r.Error);}));
        if(_reviewers.Count>0||b.HasInitialReviewWorkflow)probes.Add(ReadReviewerRolesAsync(version,token));
        if(b.HasRevisionSubmission)
        {
            probes.Add(Probe("Revision",()=>{var r=RevisionIntakeService.Read(_maBaiBao);return(RevisionIntakeService.GetPermissions(r.Snapshot).CanView,r.Error);}));
            probes.Add(Probe("RevisionDecision",()=>{var r=RevisionDecisionService.Read(_maBaiBao);return(RevisionDecisionService.GetPermissions(r.Snapshot).CanView,r.Error);}));
        }
        if(b.TrangThai is "Chấp nhận đăng" or "Đã chấp nhận" or "Đang chế bản" or "Sẵn sàng xuất bản" or "Đã xuất bản")probes.Add(Probe("Proof",()=>{var r=ProofProductionService.Read(_maBaiBao);return(ProofProductionService.GetPermissions(r.Snapshot).CanView,r.Error);}));
        if(_dossierIssue!=null)
        {
            int issue=_dossierIssue.MaSoTapChi;
            probes.Add(Probe("Issue",()=>{var r=IssuePreparationService.Read(issue);return(IssuePreparationService.GetPermissions(r.Snapshot).CanView,r.Error);}));
            probes.Add(Probe("Release",()=>{var r=IssueReleaseService.Read(issue);return(IssueReleaseService.GetPermissions(r.Snapshot).CanView,r.Error);}));
        }
        await Task.WhenAll(probes);
    }

    private void ApplyDossierActions()
    {
        if(IsDisposed||_bindingDossier)return;
        bool show(string key)=>DossierCurrent&&!_openingDossier&&_dossierActions.Contains(key)&&(key switch
        { "Preparation" or "Initial" or "Monitoring" or "Supplemental" => tabDetails.SelectedTab==tabReview,
          "Issue" or "Release" => tabDetails.SelectedTab==tabPublish,
          _ => tabDetails.SelectedTab==tabContent });
        foreach(var pair in new[]{("Screening",btnCheckPlagiarism),("Preparation",btnAssignNewReviewer),("Initial",btnAccept),("Revision",btnRequestRevision),("RevisionDecision",btnPreRevision),("Proof",btnSendToGalley),("Issue",btnSendProof),("Release",btnPublish),("Monitoring",btnAssignPbTab),("Supplemental",btnReviewer3)}){pair.Item2.Visible=show(pair.Item1);pair.Item2.Enabled=show(pair.Item1);ApplySecondaryStyle(pair.Item2);}
        btnCheckPlagiarism.Text=DossierEn?"Screening":"Sơ duyệt bài báo";btnAssignNewReviewer.Text=DossierEn?"Review preparation":"Chọn và mời phản biện";
        btnAccept.Text=AuthService.CurrentWorkRole==JournalWorkRole.EditorInChief?(DossierEn?"Post-review decision":"Quyết định sau phản biện"):(DossierEn?"Post-review proposal":"Tờ trình sau phản biện");btnRequestRevision.Text=DossierEn?"Revision submission":"Kiểm tra bản sửa";
        btnPreRevision.Text=AuthService.CurrentWorkRole==JournalWorkRole.EditorInChief?(DossierEn?"Revision decision dossier":"Quyết định bản sửa"):(DossierEn?"Revision proposal":"Tờ trình bản sửa");btnSendToGalley.Text=DossierEn?"Production and proofs":"Chế bản và Bản in thử";
        btnAssignPbTab.Text=DossierEn?"Review monitoring":"Theo dõi phản biện";btnSendProof.Text=DossierEn?"Issue preparation":"Xếp số xuất bản";btnPublish.Text=DossierEn?"Issue release":"Phát hành số tạp chí";
        btnReviewer3.Text=DossierEn?"Supplemental review":"Phản biện bổ sung";
        foreach(var control in new Control?[]{btnApproveInitial,btnReject,btnUploadNewRevision,_btnPlagTab1})if(control!=null){control.Visible=false;control.Enabled=false;}
        _reloadDossier.Text=DossierEn?"Refresh":"Làm mới";_closeDossier.Text=DossierEn?"Close":"Đóng";_reloadDossier.Enabled=!_dossierLoading&&!_openingDossier&&DossierRoleAllowed;
        foreach(var b in new[]{btnSendProof,btnPublish,btnPreviewFile,btnDownloadFile}){b.AutoSize=false;b.Font=UITheme.FontBody;b.Padding=new Padding(DPx(14),0,DPx(14),0);b.Size=new Size(TextRenderer.MeasureText(b.Text,b.Font).Width+DPx(28),DPx(40));}
        _closeDossier.Enabled=!_openingDossier;flpActions.Visible=true;
        string? error=_dossierError??_evaluationError??_dossierErrors.Values.FirstOrDefault();
        lblActionHint.Text=_dossierLoading&&!_dossierReads.HasSource?(DossierEn?"Loading manuscript…":"Đang tải dữ liệu bài báo…"):error??"";pnlHintBanner.Visible=!string.IsNullOrWhiteSpace(lblActionHint.Text);
        foreach(var grid in new[]{dgvFiles,dgvReviewers,dgvHistory})grid.Invalidate();ApplyFileActions();ArrangeDossierActions();ArrangeReviewTopButtons();
    }

    private void ArrangeDossierActions()
    {
        if(_arrangingDossier||IsDisposed||pnlActions==null)return;_arrangingDossier=true;
        try
        {
            pnlActions.AutoSize=false;flpActions.AutoSize=false;flpActions.Dock=DockStyle.None;flpActions.Padding=Padding.Empty;flpActions.WrapContents=true;
            int pad=DPx(16),gap=DPx(8),h=DPx(40),width=Math.Max(1,pnlActions.ClientSize.Width-pad*2),used=0,rows=1;
            foreach(Control c in flpActions.Controls){if(c is not Button b||!b.Visible)continue;b.AutoSize=false;b.Font=UITheme.FontBody;b.Padding=new Padding(DPx(14),0,DPx(14),0);b.Size=new Size(TextRenderer.MeasureText(b.Text,b.Font).Width+DPx(28),h);b.Margin=new Padding(0,0,gap,gap);if(used>0&&used+b.Width+gap>width){rows++;used=0;}used+=b.Width+gap;}
            pnlHintBanner.Dock=DockStyle.None;int notice=pnlHintBanner.Visible?Math.Max(DPx(38),TextRenderer.MeasureText(lblActionHint.Text,lblActionHint.Font,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+DPx(12)):0;pnlHintBanner.SetBounds(pad,DPx(4),width,notice);lblActionHint.Dock=DockStyle.Fill;
            bool any=flpActions.Controls.OfType<Button>().Any(b=>b.Visible);flpActions.SetBounds(pad,notice+DPx(8),width,any?rows*(h+gap):0);pnlActions.Height=any?flpActions.Bottom+DPx(4):notice>0?notice+DPx(8):0;
        }
        finally{_arrangingDossier=false;}
    }

    private bool ValidDossierFile(TapTinBaiBao? file)=>DossierCurrent&&!_openingDossier&&file is {MaTapTin:>0}&&file.MaBaiBao==_maBaiBao&&_dossierFiles.Any(f=>ReferenceEquals(f,file));
    private void ApplyFileActions()
    {
        if(_bindingDossier||IsDisposed)return;bool valid=dgvFiles.CurrentRow is {Selected:true,Tag:TapTinBaiBao file}&&ValidDossierFile(file);
        btnPreviewFile.Enabled=btnDownloadFile.Enabled=valid;btnPreviewFile.Visible=btnDownloadFile.Visible=true;
    }
    internal async Task<string?> DownloadDossierFileAsync(TapTinBaiBao? file)
    {
        if(!ValidDossierFile(file))return null;long session=_dossierSession;int? actor=_dossierActor;var role=_dossierRole;
        string directory=Path.Combine(Path.GetTempPath(),"JST_Manuscripts",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
        string name=Path.GetFileName(file!.TenTapTin);if(string.IsNullOrWhiteSpace(name))name="manuscript.bin";string path=Path.Combine(directory,name);
        bool success=await JournalApiClient.DownloadFileAsync($"/api/desktop-editorial/files/{file.MaTapTin}/download",path);
        bool current=ValidDossierFile(file)&&session==JournalApiClient.CurrentSessionGeneration&&actor==AuthService.CurrentUser?.MaNguoiDung&&role==AuthService.CurrentWorkRole;
        if(!success||!current||!File.Exists(path)||new FileInfo(path).Length==0){if(File.Exists(path))File.Delete(path);return null;}
        using var stream=File.OpenRead(path);byte[] prefix=new byte[8];int read=await stream.ReadAsync(prefix);
        if(Path.GetExtension(path).Equals(".pdf",StringComparison.OrdinalIgnoreCase)&&(read<5||System.Text.Encoding.ASCII.GetString(prefix,0,5)!="%PDF-")){stream.Close();File.Delete(path);return null;}
        return path;
    }
    private async Task OpenDossierFileAsync(TapTinBaiBao? file,bool save)
    {
        if(!ValidDossierFile(file))return;var path=await DownloadDossierFileAsync(file);if(IsDisposed||!DossierCurrent)return;
        if(path==null){MessageBox.Show(this,DossierEn?"Unable to retrieve this file. Refresh and retry.":"Chưa tải được file. Làm mới bài báo và thử lại.",Text);return;}
        if(save){using var dialog=new SaveFileDialog{FileName=Path.GetFileName(file!.TenTapTin),Filter="All files (*.*)|*.*"};if(dialog.ShowDialog(this)==DialogResult.OK&&ValidDossierFile(file))File.Copy(path,dialog.FileName,true);}
        else if(new[]{".pdf",".doc",".docx",".odt",".rtf",".txt"}.Contains(Path.GetExtension(path),StringComparer.OrdinalIgnoreCase))Process.Start(new ProcessStartInfo(path){UseShellExecute=true});
        else MessageBox.Show(this,DossierEn?"Use Download to save this file type.":"Dùng Tải xuống để lưu loại file này.",Text);
    }

    private async void BeginReadSelectedEvaluation()
        => await ReadDossierEvaluationsAsync();

    internal async Task ReadDossierEvaluationsAsync()
    {
        if(_bindingDossier||_enteringReviewerTab||IsDisposed)return;int version=++_evaluationVersion;_selectedEvaluation=null;_comparisonPair=null;_evaluationError=null;
        btnViewScore.Visible=btnViewScore.Enabled=false;if(_btnCompareReviews!=null)_btnCompareReviews.Visible=false;
        if(!DossierCurrent)return;
        PhanCongPhanBien? Selected()=>dgvReviewers.CurrentRow is {Selected:true,Tag:PhanCongPhanBien row}?row:null;
        var selected=Selected();var assignment=selected;
        PhanCongPhanBien[]? automaticPair=null;
        if(assignment==null)
        {
            int round=_reviewers.Select(r=>r.SoVong).DefaultIfEmpty(0).Max();
            automaticPair=_reviewers.Where(r=>r.SoVong==round).GroupBy(r=>r.MaNguoiDung)
                .Select(g=>g.OrderByDescending(r=>r.MaPhanCong).First())
                .Where(r=>!ReviewQueueHelper.IsCancelled(r)&&!ReviewQueueHelper.IsDeclined(r)
                    &&(r.DaDanhGia||PhanBienService.IsReviewCompleted(r))).ToArray();
            if(automaticPair.Length!=2)return;
            assignment=automaticPair[0];
        }
        bool Current()=>DossierCurrent&&version==_evaluationVersion&&ReferenceEquals(Selected(),selected);
        try
        {
            async Task<PhieuDanhGia?> Read(int id)
            {
                var response=await JournalApiClient.GetReadAsync($"/api/desktop-editorial/assignments/{id}/evaluation",CancellationToken.None);if(!Current())return null;
                if(response.StatusCode==404)return null;
                if(response.Error!=null||response.Value==null)throw new InvalidOperationException();
                var value=response.Value.Value.Deserialize<PhieuDanhGia>(DossierJson);if(value is not {MaPhieu:>0}||value.MaPhanCong!=id)throw new InvalidOperationException();return value;
            }
            var first=await Read(assignment.MaPhanCong);if(!Current()||first==null)return;
            if(selected!=null)_selectedEvaluation=first;
            foreach(var peer in (automaticPair??_reviewers.ToArray()).Where(r=>r.SoVong==assignment.SoVong&&r.MaNguoiDung!=assignment.MaNguoiDung&&r.MaPhanCong!=assignment.MaPhanCong))
            {var evaluation=await Read(peer.MaPhanCong);if(!Current())return;if(evaluation!=null&&evaluation.MaPhieu!=first.MaPhieu){_comparisonPair=(assignment,peer);break;}}
        }
        catch(Exception){if(Current())_evaluationError=DossierEn?"Unable to check submitted evaluations. Refresh to retry.":"Chưa kiểm tra được phiếu đã nộp. Đóng và mở lại bài báo để thử lại.";}
        finally{if(Current()){btnViewScore.Visible=btnViewScore.Enabled=_selectedEvaluation!=null;btnViewScore.Text=DossierEn?"View review report":"Xem phiếu phản biện";if(_btnCompareReviews!=null){_btnCompareReviews.Visible=_comparisonPair!=null;_btnCompareReviews.Text=DossierEn?"Compare review reports":"Đối chiếu phiếu phản biện";}ApplyDossierActions();}}
    }
    private async Task OpenSelectedEvaluationAsync()
    {
        if(!DossierCurrent||_openingDossier||_selectedEvaluation==null||dgvReviewers.CurrentRow?.Tag is not PhanCongPhanBien selected||_selectedEvaluation.MaPhanCong!=selected.MaPhanCong)return;
        using var dialog=new FrmPhieuDanhGiaDialog(selected.MaPhanCong,selected);if(dialog.ShowDialog(this)==DialogResult.OK){ParentRefreshRequired=true;await ReloadDossierAsync();}
    }
    private Task OpenComparisonAsync()
    {
        if(!DossierCurrent||_openingDossier||_comparisonPair is not {} pair)return Task.CompletedTask;
        using var dialog=new FrmSoSanhPhanBienDialog(_maBaiBao,pair.First.SoVong,new[]{pair.First.MaPhanCong,pair.Second.MaPhanCong});dialog.ShowDialog(this);return Task.CompletedTask;
    }

    private async Task OpenDossierActionAsync(string action)
    {
        if(!DossierCurrent||_openingDossier||!_dossierActions.Contains(action))return;_openingDossier=true;ApplyDossierActions();
        bool reloadAfterAction=false;
        try
        {
            switch(action)
            {
                case "Screening":
                    if(AuthService.CurrentWorkRole==JournalWorkRole.Editor){using var f=new FrmSoDuyetBaiBao();using var p=new ScreeningDossierPresenter(f,_maBaiBao);f.Shown+=async(_,_)=>await p.LoadAsync();f.ShowDialog(this);reloadAfterAction=p.ParentRefreshRequired;}
                    else{using var f=new FrmDuyetSoDuyetBaiBao();using var p=new ScreeningDecisionPresenter(f,_maBaiBao);f.Shown+=async(_,_)=>await p.LoadAsync();f.ShowDialog(this);reloadAfterAction=p.ParentRefreshRequired;}break;
                case "Preparation":{using var f=new FrmChuanBiPhanBien();using var p=new ReviewPreparationPresenter(f,_maBaiBao);f.Shown+=async(_,_)=>await p.LoadAsync();f.ShowDialog(this);reloadAfterAction=p.ParentRefreshRequired;break;}
                case "Initial":await InitialReviewDecisionHost.OpenAsync(this,_maBaiBao,()=>reloadAfterAction=true);break;
                case "Supplemental":await SupplementalReviewHost.OpenAsync(this,_maBaiBao,false,()=>reloadAfterAction=true);break;
                case "Monitoring":{using var f=new FrmTheoDoiPhanBien();using var p=new ReviewMonitoringPresenter(f,_maBaiBao);int? assignment=(dgvReviewers.CurrentRow?.Tag as PhanCongPhanBien)?.MaPhanCong;f.Shown+=async(_,_)=>{await p.LoadAsync();if(assignment>0&&!f.IsDisposed)f.SelectAssignment(assignment.Value);};f.ShowDialog(this);reloadAfterAction=p.ParentRefreshRequired;break;}
                case "Revision":await RevisionWorkspaceHost.OpenAsync(this,_maBaiBao,false,()=>reloadAfterAction=true);break;
                case "RevisionDecision":await RevisionWorkspaceHost.OpenAsync(this,_maBaiBao,true,()=>reloadAfterAction=true);break;
                case "Proof":await ProofProductionHost.OpenAsync(this,_maBaiBao,()=>reloadAfterAction=true);break;
                case "Issue" when _dossierIssue!=null:await IssuePreparationHost.OpenAsync(this,_dossierIssue.MaSoTapChi,_maBaiBao,()=>reloadAfterAction=true);break;
                case "Release" when _dossierIssue!=null:await IssueReleaseHost.OpenAsync(this,_dossierIssue.MaSoTapChi,()=>reloadAfterAction=true);break;
            }
        }
        finally{_openingDossier=false;ParentRefreshRequired|=reloadAfterAction;if(!IsDisposed&&reloadAfterAction)await ReloadDossierAsync();else if(!IsDisposed)ApplyDossierActions();}
    }
}
