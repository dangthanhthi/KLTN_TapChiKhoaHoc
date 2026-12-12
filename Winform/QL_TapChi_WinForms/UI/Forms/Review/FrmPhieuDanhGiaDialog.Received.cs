using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmPhieuDanhGiaDialog
{
    private Task _evaluationLoadTask=Task.CompletedTask;
    private CancellationTokenSource? _evaluationReadCts;
    private int _evaluationReadVersion;
    private bool _evaluationBusy,_fittingReceivedEvaluation;
    private int? _evaluationActor;
    private long _evaluationSession;
    private JournalWorkRole _evaluationRole;
    private int? _openingArticleId,_openingReviewerId,_openingRound;
    private string? _evaluationError;

    private bool EvaluationScopeCurrent()=>_evaluationActor.HasValue&&_evaluationActor==AuthService.CurrentUser?.MaNguoiDung
        &&_evaluationSession==JournalApiClient.CurrentSessionGeneration&&_evaluationRole==AuthService.CurrentWorkRole
        &&_evaluationRole is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;

    private void ConfigureReceivedEvaluation()
    {
        _openingArticleId=_pc?.MaBaiBao;_openingReviewerId=_pc?.MaNguoiDung;_openingRound=_pc?.SoVong;
        void Typography(Control root)
        {
            foreach(Control child in root.Controls)
            {
                if(child is TextBox text){text.Font=UITheme.FontBody;text.BorderStyle=BorderStyle.None;text.BackColor=Color.White;}
                else if(child is Label label&&label!=lblHeading1)label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);
                Typography(child);
            }
        }
        Typography(this);BackColor=UITheme.AppBackground;footer.BackColor=Color.White;
        SizeChanged+=(_,_)=>FitReceivedEvaluation();
        AuthService.OnRoleModeChanged+=InvalidateEvaluation;
        JournalApiClient.OnSessionExpired+=InvalidateEvaluation;
        Disposed+=(_,_)=>
        {
            CancelEvaluationRead();LanguageService.OnLanguageChanged-=OnLanguageChangedHandler;
            AuthService.OnRoleModeChanged-=InvalidateEvaluation;JournalApiClient.OnSessionExpired-=InvalidateEvaluation;
        };
    }
    private void CancelEvaluationRead()
    {var previous=_evaluationReadCts;_evaluationReadCts=null;previous?.Cancel();}
    private void InvalidateEvaluation()
    {
        if(IsDisposed)return;
        if(InvokeRequired){BeginInvoke((Action)InvalidateEvaluation);return;}
        _evaluationReadVersion++;CancelEvaluationRead();_evaluationBusy=false;_pc=null;_phieu=null;
        _evaluationError=LanguageService.CurrentLanguage=="en"?"Session or role changed. Reopen this evaluation.":"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại phiếu.";
        RenderEvaluation();
    }
    private async Task ReadEvaluationAsync()
    {
        if(IsDisposed||_maPhanCong<=0)return;
        CancelEvaluationRead();int version=++_evaluationReadVersion;
        var cts=new CancellationTokenSource();_evaluationReadCts=cts;
        _evaluationActor=AuthService.CurrentUser?.MaNguoiDung;_evaluationSession=JournalApiClient.CurrentSessionGeneration;_evaluationRole=AuthService.CurrentWorkRole;
        _evaluationBusy=true;_evaluationError=null;_pc=null;_phieu=null;RenderEvaluation();
        try
        {
            if(!EvaluationScopeCurrent())throw new InvalidOperationException("Vai trò hiện tại không được đọc phiếu phản biện.");
            string metadataPath="/api/desktop-editorial/assignments"+(_openingArticleId.HasValue?$"?maBaiBao={_openingArticleId.Value}":"");
            var metadata=await JournalApiClient.GetReadAsync(metadataPath,cts.Token);
            if(IsDisposed||version!=_evaluationReadVersion||!EvaluationScopeCurrent())return;
            if(metadata.StatusCode!=200)throw new InvalidOperationException(metadata.Error??"Chưa đọc được danh sách phân công phản biện.");
            var rows=metadata.Value?.Deserialize<List<PhanCongPhanBien>>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if(rows==null||rows.Any(row=>row==null||row.MaPhanCong<=0||_openingArticleId.HasValue&&row.MaBaiBao!=_openingArticleId.Value)
                ||rows.Select(row=>row.MaPhanCong).Distinct().Count()!=rows.Count)
                throw new InvalidOperationException(metadata.Error??"Danh sách phân công không hợp lệ hoặc sai phạm vi bài báo.");
            var pc=rows.SingleOrDefault(row=>row.MaPhanCong==_maPhanCong);
            if(metadata.StatusCode!=200||pc==null||pc.MaPhanCong!=_maPhanCong||pc.MaBaiBao<=0||pc.MaNguoiDung<=0||pc.SoVong<=0
                ||_openingArticleId.HasValue&&pc.MaBaiBao!=_openingArticleId||_openingReviewerId.HasValue&&pc.MaNguoiDung!=_openingReviewerId
                ||_openingRound.HasValue&&pc.SoVong!=_openingRound)
                throw new InvalidOperationException(metadata.Error??"Không đọc được phân công đúng bài, người và vòng phản biện.");
            var evaluation=await JournalApiClient.GetReadAsync($"/api/desktop-editorial/assignments/{_maPhanCong}/evaluation",cts.Token);
            if(IsDisposed||version!=_evaluationReadVersion||!EvaluationScopeCurrent())return;
            if(evaluation.StatusCode==404){_pc=pc;return;}
            if(evaluation.StatusCode!=200||evaluation.Value==null)throw new InvalidOperationException(evaluation.Error??"Chưa đọc được nội dung phiếu.");
            var phieu=evaluation.Value.Value.Deserialize<PhieuDanhGia>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if(phieu==null||phieu.MaPhieu<=0||phieu.MaPhanCong!=_maPhanCong)throw new InvalidOperationException("Phiếu trả về không khớp phân công phản biện.");
            _pc=pc;_phieu=phieu;
        }
        catch(OperationCanceledException)when(cts.IsCancellationRequested){}
        catch(Exception ex)when(ex is InvalidOperationException or JsonException)
        {if(!IsDisposed&&version==_evaluationReadVersion){_pc=null;_phieu=null;_evaluationError=ex is JsonException?"Dữ liệu phiếu không đúng định dạng. Đóng và mở lại phiếu.":ex.Message;}}
        finally
        {
            if(ReferenceEquals(_evaluationReadCts,cts))_evaluationReadCts=null;
            cts.Dispose();
            if(!IsDisposed&&version==_evaluationReadVersion){_evaluationBusy=false;RenderEvaluation();}
        }
    }
    private void FitReceivedEvaluation()
    {
        if(_fittingReceivedEvaluation||IsDisposed)return;_fittingReceivedEvaluation=true;
        try
        {
            int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);using var graphics=CreateGraphics();
            foreach(var button in new[]{btnRefresh,btnExportPrint,btnOpenDecision,closeButton})
            {
                if(button.Font.SizeInPoints!=11F||!button.Font.Bold)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                button.AutoSize=false;button.Padding=new Padding(Px(14),0,Px(14),0);button.Height=Px(40);button.UseCompatibleTextRendering=false;
                button.Width=TextRenderer.MeasureText(graphics,button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+button.Padding.Horizontal+Px(24);
                button.Margin=new Padding(0,0,Px(8),Px(8));button.BackColor=Color.White;button.ForeColor=UITheme.TextPrimary;button.FlatAppearance.BorderColor=UITheme.BorderColor;
            }
            btnRefresh.Enabled=!_evaluationBusy&&_maPhanCong>0&&AuthService.CurrentWorkRole is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;
            btnExportPrint.Enabled=!_evaluationBusy&&EvaluationScopeCurrent()&&_phieu!=null;
            btnOpenDecision.Enabled=!_evaluationBusy&&EvaluationScopeCurrent()&&_pc?.MaBaiBao>0;
            UseWaitCursor=_evaluationBusy;
            if(_evaluationBusy){lblStatusBadge.Text=LanguageService.CurrentLanguage=="en"?"Loading evaluation…":"Đang tải phiếu…";lblSummary.Text="";}
        }
        finally{_fittingReceivedEvaluation=false;}
    }
}
