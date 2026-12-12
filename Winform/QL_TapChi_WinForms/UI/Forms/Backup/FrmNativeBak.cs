using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmNativeBak : Form
{
    private readonly NativeBackupClient? api;
    private readonly bool recoveryMode;
    private NativeBakState? state;
    private Guid? currentJob;
    private bool busy,polling,keySaved=true;
    private string? generatedKey;
    public bool RestoreCompleted { get; private set; }
    public FrmNativeBak() : this(false) { }
    public FrmNativeBak(bool recoveryMode)
    {
        InitializeComponent();
        if(UiDesignMode.IsActive) return;
        this.recoveryMode=recoveryMode;api=new NativeBackupClient();
        foreach(var button in new[]{btnConnect,btnSetupKey,btnSaveKey,btnRefresh,btnBackup,btnResume,btnAutomation,btnRestore,btnClose})
        {
            button.Font=new Font("Segoe UI",13F);button.FlatStyle=FlatStyle.Flat;button.FlatAppearance.BorderColor=UITheme.BorderColorStrong;
            button.BackColor=UITheme.PrimaryLight;button.ForeColor=UITheme.PrimaryDark;button.Padding=new Padding(12,4,12,4);button.Margin=new Padding(0,0,12,6);
        }
        btnRestore.BackColor=UITheme.Danger;btnRestore.ForeColor=Color.White;btnRestore.FlatAppearance.BorderColor=UITheme.Danger;
        grid.EnableHeadersVisualStyles=false;grid.ColumnHeadersDefaultCellStyle.BackColor=UITheme.PrimaryLight;
        grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",13F,FontStyle.Bold);
        grid.DefaultCellStyle.Font=new Font("Segoe UI",13F);grid.DefaultCellStyle.SelectionBackColor=UITheme.SidebarActive;
        grid.DefaultCellStyle.SelectionForeColor=UITheme.TextPrimary;grid.AlternatingRowsDefaultCellStyle.BackColor=UITheme.PrimaryLight;
        lblKey.Visible=txtKey.Visible=btnConnect.Visible=recoveryMode;btnSetupKey.Visible=!recoveryMode;btnSaveKey.Visible=false;
        btnConnect.Click+=async(_,_)=>await Run(async()=>{api!.UseRecoveryKey(txtKey.Text);await RefreshState();});
        btnRefresh.Click+=async(_,_)=>await Run(RefreshState);
        btnBackup.Click+=async(_,_)=>await Run(async()=>{currentJob=Guid.NewGuid();await api!.BackupAsync(currentJob.Value);timerPoll.Start();await PollJob();});
        btnRestore.Click+=async(_,_)=>await Run(Restore);
        btnSetupKey.Click+=async(_,_)=>await Run(SetupKey);
        btnSaveKey.Click+=(_,_)=>SaveKey();
        btnResume.Click+=async(_,_)=>await Run(async()=>{if(state is null)return;await api!.ResumeAsync(state.Database,false);await RefreshState();});
        btnAutomation.Click+=async(_,_)=>await Run(async()=>{
            if(state is null)return;
            if(MessageBox.Show(this,"Đã kiểm tra hàng đợi email và các lịch phát hành sau khôi phục? Các tác vụ này sẽ được phép chạy lại.","Cho phép tác vụ tự động",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            await api!.ResumeAsync(state.Database,true);await RefreshState();
        });
        btnClose.Click+=(_,_)=>Close();timerPoll.Tick+=async(_,_)=>await PollJob();
        grid.SelectionChanged+=(_,_)=>UpdateButtons();
        Shown+=async(_,_)=>{
            // Apply fill proportions after layout; early minimum widths otherwise redistribute them.
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            colCreated.FillWeight=21F;colName.FillWeight=48F;colKind.FillWeight=19F;colState.FillWeight=12F;
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            if(!recoveryMode)await Run(async()=>{await api!.ConnectAdminAsync();await RefreshState();});
        };
        FormClosing+=OnClosing;
        UpdateButtons();
    }
    private async Task Run(Func<Task> action)
    {
        if(busy || api is null)return;busy=true;UpdateButtons();
        try{await action();}
        catch(Exception error) when(error is HttpRequestException or TaskCanceledException or InvalidOperationException or IOException)
        {
            if(IsDisposed)return;
            if(error is NativeBakApiException {StatusCode: >=400 and <500}){currentJob=null;timerPoll.Stop();}
            lblStatus.Text=error is TaskCanceledException?"Chưa nhận được phản hồi. Bấm Làm mới để kiểm tra tác vụ, không tạo yêu cầu khôi phục mới.":error.Message;
            if(currentJob.HasValue)timerPoll.Start();
        }
        finally{if(!IsDisposed){busy=false;UpdateButtons();}}
    }
    private async Task RefreshState()
    {
        state=await api!.StateAsync();if(IsDisposed)return;
        lblTitle.Text="Sao lưu và khôi phục BAK — "+state.Database;
        var selected=(grid.CurrentRow?.Tag as NativeBakEntry)?.Id;grid.Rows.Clear();
        foreach(var item in state.Backups)
        {
            int index=grid.Rows.Add(item.CreatedUtc.ToOffset(TimeSpan.FromHours(7)).ToString("dd/MM/yyyy HH:mm:ss"),item.FileName.Replace("_huit_","_huit_"+Environment.NewLine),
                item.Kind=="BeforeRestore"?"Trước khôi phục":"Theo yêu cầu",item.Status=="Ready"?"Sẵn sàng":item.Status=="Creating"?"Đang tạo":"Không thành công");
            grid.Rows[index].Tag=item;if(item.Id==selected)grid.CurrentCell=grid.Rows[index].Cells[0];
        }
        grid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
        var running=state.Jobs.FirstOrDefault(j=>j.Status=="Running");
        if(currentJob.HasValue)
        {
            var known=state.Jobs.FirstOrDefault(j=>j.Id==currentJob.Value);
            if(known is not null && known.Status!="Running")
            { if(known.Kind=="Restore" && known.Status=="Succeeded")RestoreCompleted=true;currentJob=null;timerPoll.Stop();lblStatus.Text=known.Message; }
        }
        if(running is not null){currentJob=running.Id;lblStatus.Text=running.Message;timerPoll.Start();}
        else if(!currentJob.HasValue)lblStatus.Text=state.Gate.Maintenance?"Hệ thống đang tạm dừng. Kiểm tra database trước khi mở lại.":state.Gate.AutomationPaused?"Database sẵn sàng. Tác vụ gửi thư và phát hành tự động đang tạm dừng.":state.Backups.Count==0?"Chưa có bản BAK do ứng dụng tạo. Bấm Tạo bản BAK để lưu mốc dữ liệu hiện tại.":"Chọn bản sao lưu để khôi phục. Ngày giờ hiển thị theo giờ Việt Nam.";
        UpdateButtons();
    }
    private async Task Restore()
    {
        if(grid.CurrentRow?.Tag is not NativeBakEntry entry || entry.Status!="Ready")return;
        var plan=await api!.PrepareAsync(entry.Id);
        string detail=$"Database: {plan.Database}\r\nBản sao lưu: {plan.BackupCreatedUtc.ToOffset(TimeSpan.FromHours(7)):dd/MM/yyyy HH:mm:ss}\r\n\r\nToàn bộ dữ liệu phát sinh sau mốc này sẽ bị thay thế. File đính kèm trên máy chủ được giữ nguyên.\r\n"+
            (chkBroken.Checked?"Bạn đã chọn chế độ database hỏng: có thể không tạo được bản dự phòng hiện trạng.":"Hệ thống phải tạo bản dự phòng hiện trạng trước khi khôi phục.");
        if(MessageBox.Show(this,detail,"Bước 1 — Xem trước khôi phục BAK",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.OK)return;
        using var confirm=new FrmXacNhanKhoiPhucDialog(plan.Challenge,$"Database: {plan.Database}\r\nBản sao lưu: {plan.BackupCreatedUtc.ToOffset(TimeSpan.FromHours(7)):dd/MM/yyyy HH:mm:ss}\r\n\r\nKhôi phục sẽ thay thế toàn bộ dữ liệu sau mốc sao lưu. Chỉ tiếp tục khi bạn đã kiểm tra đúng database và bản sao lưu.");
        if(confirm.ShowDialog(this)!=DialogResult.OK)return;
        currentJob=Guid.NewGuid();lblStatus.Text="Đang gửi yêu cầu khôi phục...";
        await api.RestoreAsync(currentJob.Value,plan,chkBroken.Checked);timerPoll.Start();await PollJob();
    }
    private async Task PollJob()
    {
        if(polling || api is null || !currentJob.HasValue || IsDisposed)return;polling=true;
        try
        {
            var job=await api.JobAsync(currentJob.Value);if(IsDisposed)return;
            lblStatus.Text=job.Message+" (Mã tác vụ: "+job.Id+")";
            if(job.Status!="Running")
            {
                timerPoll.Stop();currentJob=null;
                if(job.Kind=="Restore" && job.Status=="Succeeded")RestoreCompleted=true;
                await RefreshState();lblStatus.Text=job.Message;
            }
        }
        catch(Exception error) when(error is HttpRequestException or TaskCanceledException or InvalidOperationException or IOException)
        {if(!IsDisposed){timerPoll.Stop();lblStatus.Text="Chưa xác minh được tác vụ. Bấm Làm mới trước khi thực hiện tiếp. "+error.Message;}}
        finally{polling=false;if(!IsDisposed)UpdateButtons();}
    }
    private async Task SetupKey()
    {
        bool replace=state?.RecoveryKeyConfigured==true;
        string notice=replace?"Tạo mã phục hồi mới sẽ làm mã cũ mất hiệu lực. Chỉ tiếp tục nếu bạn sẽ lưu mã mới ở nơi riêng.":"Mã phục hồi cho phép khôi phục database khi không đăng nhập được. Hãy lưu mã ở nơi riêng, chỉ giao cho người quản trị.";
        if(MessageBox.Show(this,notice,"Thiết lập mã phục hồi",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.OK)return;
        generatedKey=await api!.SetupKeyAsync(replace);keySaved=false;
        lblKey.Visible=txtKey.Visible=btnSaveKey.Visible=true;lblKey.Text="Mã vừa tạo:";txtKey.ReadOnly=true;txtKey.UseSystemPasswordChar=false;txtKey.Text=generatedKey;
        lblStatus.Text="Lưu mã phục hồi ngay. Máy chủ chỉ lưu mã băm và không thể hiển thị lại mã gốc.";
        await RefreshState();SaveKey();
    }
    private void SaveKey()
    {
        if(generatedKey is null)return;
        using var dialog=new SaveFileDialog { Filter="File văn bản (*.txt)|*.txt",FileName="MaPhucHoiBAK_"+DateTime.Now.ToString("yyyyMMdd")+".txt" };
        if(dialog.ShowDialog(this)!=DialogResult.OK)return;
        try
        {
            File.WriteAllText(dialog.FileName,"MÃ PHỤC HỒI DATABASE BAK\r\nAPI: "+AppConfig.ApiBaseUrl+"\r\nDatabase: "+state?.Database+"\r\nMã phục hồi: "+generatedKey+"\r\n\r\nMở WinForms > Phục hồi BAK khi không đăng nhập được > nhập mã này. Không gửi mã cho người không quản trị hệ thống.\r\n");
            keySaved=true;lblStatus.Text="Đã lưu mã phục hồi vào file bạn chọn.";
        }
        catch(Exception error) when(error is IOException or UnauthorizedAccessException){lblStatus.Text="Chưa lưu được mã: "+error.Message;}
    }
    private void UpdateButtons()
    {
        bool connected=state is not null;bool running=currentJob.HasValue;
        btnConnect.Enabled=!busy;btnRefresh.Enabled=!busy && (connected || !recoveryMode);
        btnBackup.Enabled=!busy && connected && !running && state?.Gate.Maintenance!=true;
        btnRestore.Enabled=!busy && connected && !running && grid.CurrentRow?.Tag is NativeBakEntry {Status:"Ready"};
        btnSetupKey.Enabled=!busy && connected && !running && !RestoreCompleted;
        btnResume.Visible=state?.Gate.Maintenance==true;btnResume.Enabled=!busy && !running;
        btnAutomation.Visible=state?.Gate.AutomationPaused==true && state?.Gate.Maintenance!=true;btnAutomation.Enabled=!busy && !running;
        chkBroken.Enabled=!busy && !running;
    }
    private void OnClosing(object? sender,FormClosingEventArgs e)
    {
        if(!keySaved && MessageBox.Show(this,"Mã phục hồi mới chưa được lưu ra file. Bạn đã chép mã ở nơi an toàn và muốn đóng?","Mã phục hồi",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){e.Cancel=true;return;}
        if(currentJob.HasValue && MessageBox.Show(this,"Tác vụ trên máy chủ có thể vẫn đang chạy. Đóng cửa sổ không hủy tác vụ. Bạn vẫn muốn đóng?","Tác vụ đang chạy",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)e.Cancel=true;
        if(!e.Cancel)timerPoll.Stop();
    }
}
