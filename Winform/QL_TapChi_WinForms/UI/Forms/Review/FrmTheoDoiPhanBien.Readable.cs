using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTheoDoiPhanBien
{
    private bool _monitoringReadableReady, _fittingMonitoring;
    private bool _monitoringRowsQueued;
    private Panel _monitoringDetailsScroll = null!;
    private Panel _monitoringListScroll = null!;
    private Panel _monitoringFooter = null!;
    private FlowLayoutPanel _monitoringFooterActions = null!;
    private readonly Button _addReservesEntry = new QL_TapChi_WinForms.UI.Components.ActionButton { Name="btnOpenReserves", Visible=false };
    private readonly Dictionary<TextBox,Panel> _monitoringInputs=new();
    private void ConfigureReadableMonitoring()
    {
        void Typography(Control root)
        {
            foreach(Control control in root.Controls)
            {
                if(control is Label label&&label!=lblArticleTitle)
                    label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);
                else if(control is TextBox or DateTimePicker)control.Font=UITheme.FontBody;
                Typography(control);
            }
        }
        Typography(this);
        _monitoringFooter = new Panel { Name="monitoringFooter", Dock=DockStyle.Bottom, BackColor=Color.White, Padding=new Padding(EditorialDialogLayout.Px(this,16),EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,16),EditorialDialogLayout.Px(this,12)), Height=EditorialDialogLayout.Px(this,64) };
        _monitoringFooterActions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel { Name="monitoringFooterActions", AutoSize=false, WrapContents=false, BackColor=Color.White };
        Controls.Add(_monitoringFooter);
        Controls.SetChildIndex(_monitoringFooter,1);
        _monitoringFooter.Controls.Add(_monitoringFooterActions);
        _monitoringFooterActions.Controls.Add(btnReload);
        _monitoringFooterActions.Controls.Add(_addReservesEntry);
        _monitoringFooterActions.Controls.Add(btnClose);
        _addReservesEntry.Click+=(_,_)=>
        {
            var source=_snapshot;
            if(source==null||!_addReservesEntry.Enabled||!ReviewMonitoringService.IsCurrent(source))return;
            using var dialog=new FrmChiDinhTrucTiepDialog(source.ArticleId,source.Round);
            dialog.ShowDialog(this);
            if(dialog.ParentRefreshRequired){ParentRefreshRequired=true;if(!IsDisposed&&ReviewMonitoringService.IsCurrent(source))ReloadRequested?.Invoke(this,EventArgs.Empty);}
        };
        btnClose.Dock=btnReload.Dock=DockStyle.None;
        flpHeaderButtons.Visible=false;
        _monitoringFooter.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawLine(pen,0,0,_monitoringFooter.ClientSize.Width,0);};
        // Keep the assignment list visible while only the details/actions pane scrolls.
        pnlScrollContainer.AutoScrollPosition = Point.Empty;
        pnlScrollContainer.AutoScroll = false;
        tblContent.AutoSize = false;
        tblContent.Dock = DockStyle.Fill;
        tblContent.RowStyles.Clear();
        tblContent.RowStyles.Add(new RowStyle(SizeType.Percent,100F));
        _monitoringDetailsScroll = new Panel { Name="monitoringDetailsScroll", Dock=DockStyle.Fill, AutoScroll=true, Margin=new Padding(8,0,0,0), BackColor=pnlScrollContainer.BackColor };
        tblContent.Controls.Remove(pnlRightCard);
        tblContent.Controls.Add(_monitoringDetailsScroll,1,0);
        _monitoringDetailsScroll.Controls.Add(pnlRightCard);
        pnlRightCard.Margin = Padding.Empty;
        _monitoringListScroll = new Panel { Name="monitoringListScroll", Dock=DockStyle.Fill, AutoScroll=true, Margin=new Padding(0,0,8,0), BackColor=pnlScrollContainer.BackColor };
        tblContent.Controls.Remove(pnlLeftCard);
        tblContent.Controls.Add(_monitoringListScroll,0,0);
        _monitoringListScroll.Controls.Add(pnlLeftCard);
        pnlLeftCard.Margin = Padding.Empty;
        pnlLeftCard.Dock = DockStyle.Top;
        pnlLeftCard.AutoSize = true;
        QL_TapChi_WinForms.UI.Components.SearchPlaceholderWindow.Attach(txtSearch);
        EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage));
        // Keep one status badge; explain a blocked workspace below the title.
        lblRoleNotice.Parent=pnlHeader;
        lblRoleNotice.Dock=DockStyle.Top;
        pnlHeader.Controls.SetChildIndex(lblRoleNotice,pnlHeader.Controls.GetChildIndex(lblArticleTitle));
        lblRoleNotice.Font=UITheme.FontBody;
        lblRoleNotice.Padding=new Padding(0,0,0,8);
        lblRoleNotice.Margin=Padding.Empty;
        WorkflowHeaderPresentation.Badges(this,flpBadges);
        foreach(var input in new[]{txtSearch,txtActionReason})
        {
            var parent=input.Parent!;int index=parent.Controls.GetChildIndex(input);
            var frame=new Panel{Name=input.Name+"Frame",Dock=input==txtSearch?DockStyle.Fill:DockStyle.Top,BackColor=Color.White};
            parent.Controls.Add(frame);input.Parent=frame;parent.Controls.SetChildIndex(frame,index);
            input.Dock=DockStyle.None;input.Anchor=AnchorStyles.Left|AnchorStyles.Top;input.BorderStyle=BorderStyle.None;
            frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColorStrong);e.Graphics.DrawRectangle(pen,0,0,Math.Max(0,frame.Width-1),Math.Max(0,frame.Height-1));};
            frame.SizeChanged+=(_,_)=>FitReadableMonitoring();_monitoringInputs.Add(input,frame);
        }
        foreach(var grid in new[]{dgvAssignments,dgvHistory})
        {grid.Font=UITheme.FontBody;grid.DefaultCellStyle.Font=UITheme.FontBody;ManualGridColumnSizing.Configure(grid);}
        _monitoringReadableReady=true;
        SizeChanged+=(_,_)=>{FitReadableMonitoring();RevealMonitoringAction();};Shown+=(_,_)=>FitReadableMonitoring();
        txtActionReason.TextChanged+=(_,_)=>FitReadableMonitoring();
        dgvAssignments.ColumnWidthChanged+=(_,_)=>QueueMonitoringRows();
        dgvAssignments.RowsAdded+=(_,_)=>QueueMonitoringRows();
    }

    internal void ConfigureLiveRefresh(Func<Task> refresh)
    {
        var timer = new System.Windows.Forms.Timer { Interval = 20000 };
        DateTime lastRefresh = DateTime.MinValue;
        async Task RefreshWhenIdle()
        {
            if (IsDisposed || !Visible || _snapshot == null || _isBusy
                || _activeAction != MonitoringActionType.None || _recovery != ReviewMonitoringRecovery.None
                || DateTime.UtcNow - lastRefresh < TimeSpan.FromSeconds(2)) return;
            lastRefresh = DateTime.UtcNow;
            await refresh();
        }
        timer.Tick += async (_, _) => { if (ActiveForm == this) await RefreshWhenIdle(); };
        Activated += async (_, _) => await RefreshWhenIdle();
        Shown += (_, _) => timer.Start();
        FormClosed += (_, _) => timer.Stop();
        Disposed += (_, _) => timer.Dispose();
        KeyPreview = true;
        KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.F5) return;
            e.Handled = e.SuppressKeyPress = true;
            await RefreshWhenIdle();
        };
    }
    private void UpdateMonitoringReadOnlyReason()
    {
        var access=ReviewMonitoringService.GetPermissions(_snapshot);
        bool show=_snapshot!=null&&!access.CanManage;
        bool en=LanguageService.CurrentLanguage=="en";
        string reason=access.BlockReason?.Trim()??"";
        if(en)reason=reason switch
        {
            "Bài không còn ở bước phản biện." => "The article is no longer at the peer-review step.",
            "Tổng biên tập xem tiến độ; Biên tập viên thực hiện theo dõi phản biện." or "TBT xem tiến độ; BTV thực hiện theo dõi phản biện." => "The Editor-in-Chief views progress; the Editor manages peer review.",
            "Cần hồ sơ chuẩn bị phản biện của bản thảo hiện tại." => "A review preparation dossier for the current manuscript is required.",
            "Bài tạm dừng do yêu cầu rút hoặc phản ánh cần thẩm tra." => "The article is paused for a withdrawal request or an investigation.",
            "Chưa xác minh gói tệp và phân công của vòng hiện tại." or "Chưa xác minh gói file và phân công của vòng hiện tại." => "The files and assignments for the current round have not been verified.",
            "Chưa tạo lời mời phản biện." => "No review invitations have been created.",
            _ => reason
        };
        if (!en && reason is "TBT xem tiến độ; BTV thực hiện theo dõi phản biện.")
            reason = "Tổng biên tập xem tiến độ; Biên tập viên thực hiện theo dõi phản biện.";
        if (!en && reason is "Chưa xác minh gói tệp và phân công của vòng hiện tại." or "Chưa xác minh gói file và phân công của vòng hiện tại.")
            reason = "Chưa kiểm tra được các file và phân công ở vòng này.";
        if(string.IsNullOrWhiteSpace(reason))reason=en?"No actions are permitted at this time.":"Hiện không có thao tác khả dụng.";
        lblRoleNotice.Text=show?(en?"Actions unavailable: ":"Không thể thao tác: ")+reason:string.Empty;
        lblRoleNotice.Visible=show;
        FitReadableMonitoring();
    }
    private void QueueMonitoringRows()
    {
        if(!_monitoringReadableReady||_monitoringRowsQueued||!IsHandleCreated||IsDisposed)return;
        _monitoringRowsQueued=true;
        BeginInvoke((Action)(()=>{_monitoringRowsQueued=false;if(!IsDisposed)FitReadableMonitoring();}));
    }
    private void FitReadableMonitoring()
    {
        if(!_monitoringReadableReady||_fittingMonitoring||IsDisposed)return;
        _fittingMonitoring=true;
        try
        {
            int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
            using var graphics=CreateGraphics();Color blue=ButtonPalette.Primary;
            FitMonitoringAssignmentColumns(graphics);
            colReviewerName.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
            colReviewerName.DefaultCellStyle.Padding=new Padding(Px(10),Px(4),Px(10),Px(4));
            dgvAssignments.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;
            foreach(DataGridViewRow row in dgvAssignments.Rows)
            {
                row.Cells[colReviewerName.Index].Style.WrapMode=DataGridViewTriState.True;
                row.Cells[colReviewerName.Index].Style.Padding=colReviewerName.DefaultCellStyle.Padding;
                foreach(var column in new[]{colRole,colStatus})
                {
                    row.Cells[column.Index].Style.WrapMode=DataGridViewTriState.True;
                    row.Cells[column.Index].Style.Padding=new Padding(Px(4),Px(4),Px(4),Px(4));
                    row.Cells[column.Index].ToolTipText=row.Cells[column.Index].Value?.ToString()??"";
                }
                int textHeight=new[]{colReviewerName,colRole,colStatus}.Max(column=>TextRenderer.MeasureText(graphics,row.Cells[column.Index].Value?.ToString()??"",row.Cells[column.Index].InheritedStyle.Font,
                    new Size(Math.Max(1,column.Width-row.Cells[column.Index].InheritedStyle.Padding.Horizontal-Px(4)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height);
                row.Height=Math.Max(dgvAssignments.RowTemplate.MinimumHeight,Math.Min(Px(96),Math.Max(Px(52),textHeight+Px(12))));
            }
            UpdateBatchExtensionEntry();
            foreach(var button in new[]{btnReload,btnClose,btnRetry,btnFilterAll,btnFilterWaiting,btnFilterReviewing,btnFilterCompleted,btnFilterReserve,btnActionRemind,btnActionExtendResponse,btnActionExtendReview,btnActionReplace,btnConfirmAction,btnCancelAction,btnToggleHistory,_batchExtendButton})
            {
                if(button.Font.SizeInPoints!=11F||!button.Font.Bold)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                button.AutoSize=false;button.Padding=new Padding(Px(14),0,Px(14),0);button.Height=Px(40);
                button.UseCompatibleTextRendering=false;button.UseMnemonic=false;
                int textWidth=TextRenderer.MeasureText(graphics,button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width;
                button.Width=Math.Max(textWidth+button.Padding.Horizontal+Px(24),button.GetPreferredSize(Size.Empty).Width);
                button.Margin=new Padding(0,0,Px(8),Px(8));button.UseVisualStyleBackColor=false;
                button.BackColor=Color.White;button.ForeColor=UITheme.TextPrimary;button.FlatStyle=FlatStyle.Flat;button.FlatAppearance.BorderSize=1;button.FlatAppearance.BorderColor=UITheme.BorderColor;
            }
            foreach(var pair in new[]{(btnFilterAll,"All"),(btnFilterWaiting,"Waiting"),(btnFilterReviewing,"Reviewing"),(btnFilterCompleted,"Completed"),(btnFilterReserve,"Reserve")})
            {bool active=pair.Item2==_currentFilter;QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(pair.Item1, active);pair.Item1.BackColor=active?UITheme.Sky100:Color.White;pair.Item1.ForeColor=active?blue:UITheme.TextPrimary;pair.Item1.FlatAppearance.BorderColor=active?blue:UITheme.BorderColor;}
            btnClose.Margin=Padding.Empty;
            btnReload.Margin=new Padding(0,0,Px(8),0);
            _addReservesEntry.Text=LanguageService.CurrentLanguage=="en"?"Add reviewers":"Bổ sung phản biện";
            _addReservesEntry.Visible=_snapshot is {Stage:"NeedsReviewer",Round:1}&&ReviewMonitoringService.GetPermissions(_snapshot).CanManage
                &&!_snapshot.Assignments.Any(a=>ReviewMonitoringService.GetAssignmentPermissions(_snapshot,a.AssignmentId).CanReplaceWithReserve);
            _addReservesEntry.Enabled=!_isBusy&&_recovery==ReviewMonitoringRecovery.None;
            WorkflowActionLayout.Footer(_monitoringFooter,_monitoringFooterActions);
            btnConfirmAction.BackColor=blue;btnConfirmAction.ForeColor=Color.White;btnConfirmAction.FlatAppearance.BorderColor=blue;
            flpFilters.WrapContents=flpActionButtons.WrapContents=flpActionFormFooter.WrapContents=true;
            pnlHeaderTop.Height=Px(48);flpHeaderButtons.MinimumSize=new Size(0,Px(48));pnlSearchRow.Height=Px(48);
            lblArticleTitle.AutoSize=true;
            lblArticleTitle.MaximumSize=new Size(Math.Max(1,pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal),0);
            foreach(var pair in _monitoringInputs)
            {
                bool reason=pair.Key==txtActionReason;
                if(reason)pair.Value.Height=Px(112);
                int height=reason?Px(92):pair.Key.PreferredHeight;
                pair.Key.SetBounds(Px(12),reason?Px(10):Math.Max(0,(pair.Value.Height-height)/2),Math.Max(1,pair.Value.Width-Px(24)),height);
            }
            foreach(var label in new[]{lblDetailName,lblDetailAffiliation,lblActionsHeader,lblActionFormTitle,lblActionFormDesc,lblRoleNotice})
            {label.AutoSize=true;label.MaximumSize=new Size(Math.Max(Px(100),label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal-Px(4)),0);}
            tblDetailMeta.ColumnStyles[0].Width=new[]{lblMetaRoleTitle,lblMetaStatusTitle,lblMetaResponseTitle,lblMetaCompletionTitle,lblMetaEvaluationTitle,lblMetaRecTitle,lblMetaReminderTitle}.Max(label=>TextRenderer.MeasureText(graphics,label.Text,label.Font).Width)+Px(12);
            FitMonitoringDateInputs(graphics);
            if(pnlActionForm.Visible)
            {
                int actionWidth=Math.Max(1,pnlActionForm.ClientSize.Width-pnlActionForm.Padding.Horizontal);
                flpActionFormFooter.AutoSize=false;
                foreach(var button in new[]{btnConfirmAction,btnCancelAction})button.Width=Math.Min(button.Width,actionWidth);
                flpActionFormFooter.Width=actionWidth;
                flpActionFormFooter.PerformLayout();
                flpActionFormFooter.Height=Math.Max(flpActionFormFooter.GetPreferredSize(new Size(actionWidth,0)).Height,
                    flpActionFormFooter.Controls.Cast<Control>().Where(c=>c.Visible).Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(0).Max());
                pnlActionForm.AutoSize=false;
                pnlActionForm.Height=pnlActionForm.Padding.Vertical+pnlActionForm.Controls.Cast<Control>().Where(c=>c.Visible&&c.Dock==DockStyle.Top).Sum(c=>c.Height);
            }
            flpFilters.MaximumSize=new Size(Math.Max(1,flpFilters.Parent!.ClientSize.Width-flpFilters.Parent.Padding.Horizontal),0);
            if(_activeAction!=MonitoringActionType.None)
                btnConfirmAction.Enabled=!_isBusy&&_recovery==ReviewMonitoringRecovery.None&&_snapshot!=null&&_selectedAssignmentId is int selectedId&&(_activeAction switch
                {MonitoringActionType.ExtendResponse=>ReviewMonitoringService.GetAssignmentPermissions(_snapshot,selectedId).CanExtendResponse,
                 MonitoringActionType.ExtendReview=>ReviewMonitoringService.GetAssignmentPermissions(_snapshot,selectedId).CanExtendReview,
                 MonitoringActionType.ReplaceWithReserve=>ReviewMonitoringService.GetAssignmentPermissions(_snapshot,selectedId).CanReplaceWithReserve,_=>false});
        }
        finally{_fittingMonitoring=false;}
    }
    private void FitMonitoringAssignmentColumns(Graphics graphics)
    {
        int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
        float leftShare=tblContent.ClientSize.Width<Px(1120)?65F:57F;
        int leftWidth=(int)Math.Round(tblContent.ClientSize.Width*leftShare/100F);
        if(tblContent.ColumnStyles[0].SizeType!=SizeType.Absolute||Math.Abs(tblContent.ColumnStyles[0].Width-leftWidth)>.1F)
        {
            tblContent.ColumnStyles[0].SizeType=SizeType.Absolute;tblContent.ColumnStyles[0].Width=leftWidth;
            tblContent.ColumnStyles[1].SizeType=SizeType.Percent;tblContent.ColumnStyles[1].Width=100F;
            tblContent.PerformLayout();pnlLeftCard.PerformLayout();
        }
        dgvAssignments.ColumnHeadersDefaultCellStyle.Font=UITheme.FontBodyBold;
        dgvAssignments.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.True;
        dgvAssignments.ColumnHeadersHeight=Px(52);
        dgvAssignments.RowTemplate.MinimumHeight=Px(52);
        if(ManualGridColumnSizing.IsManual(dgvAssignments))return;
        foreach(DataGridViewColumn column in dgvAssignments.Columns)column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;
        colReviewerName.MinimumWidth=Px(130);colRole.MinimumWidth=Px(90);colStatus.MinimumWidth=Px(90);
        dgvAssignments.RowsDefaultCellStyle.Font=UITheme.FontBody;
        dgvAssignments.AlternatingRowsDefaultCellStyle.Font=UITheme.FontBody;
        colCompletionDue.DefaultCellStyle.Font=UITheme.FontBody;
        colCompletionDue.DefaultCellStyle.Padding=new Padding(Px(4),Px(4),Px(4),Px(4));
        colCompletionDue.MinimumWidth=TextRenderer.MeasureText(graphics,"31/12/2026",UITheme.FontBody).Width+colCompletionDue.DefaultCellStyle.Padding.Horizontal+Px(8);
        int roleWidth=Px(100),statusWidth=Px(110),dateWidth=Math.Max(colCompletionDue.MinimumWidth,colCompletionDue.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells,true)+Px(4));
        int available=dgvAssignments.ClientSize.Width-(dgvAssignments.RowHeadersVisible?dgvAssignments.RowHeadersWidth:0)-SystemInformation.VerticalScrollBarWidth-Px(2);
        int deficit=Math.Max(0,roleWidth+statusWidth+dateWidth+colReviewerName.MinimumWidth-available);
        int roleShrink=Math.Min(deficit,roleWidth-colRole.MinimumWidth);roleWidth-=roleShrink;deficit-=roleShrink;
        statusWidth-=Math.Min(deficit,statusWidth-colStatus.MinimumWidth);
        colRole.Width=roleWidth;colStatus.Width=statusWidth;colCompletionDue.Width=dateWidth;
        colReviewerName.Width=Math.Max(colReviewerName.MinimumWidth,available-roleWidth-statusWidth-dateWidth);
    }
    private void FitMonitoringDateInputs(Graphics graphics)
    {
        int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
        int captionWidth=new[]{lblNewResponseDue,lblNewCompletionDue}.Max(label=>TextRenderer.MeasureText(graphics,label.Text,label.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width)+Px(12);
        int dateWidth=Math.Max(Px(180),TextRenderer.MeasureText(graphics,"31/12/2026",dtpNewResponseDue.Font).Width+Px(48));
        bool stacked=tblActionDates.ClientSize.Width-tblActionDates.Padding.Horizontal<captionWidth+dateWidth;
        tblActionDates.SuspendLayout();
        try
        {
            tblActionDates.ColumnStyles.Clear();
            tblActionDates.ColumnStyles.Add(new ColumnStyle(stacked?SizeType.Percent:SizeType.Absolute,stacked?50:captionWidth));
            tblActionDates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,stacked?50:100));
            var fields=new Control[]{lblNewResponseDue,dtpNewResponseDue,lblNewCompletionDue,dtpNewCompletionDue};
            for(int i=0;i<fields.Length;i++)
            {
                var field=fields[i];
                tblActionDates.SetColumnSpan(field,stacked?2:1);
                tblActionDates.SetCellPosition(field,new TableLayoutPanelCellPosition(stacked?0:i%2,stacked?i:i/2));
                field.Margin=stacked?new Padding(0,0,0,Px(field is Label?4:12)):new Padding(0,Px(2),field is Label?Px(12):0,Px(6));
                if(field is Label label){label.AutoSize=true;label.TextAlign=ContentAlignment.MiddleLeft;}
            }
            tblActionDates.RowCount=stacked?4:2;
            tblActionDates.RowStyles.Clear();
            for(int i=0;i<tblActionDates.RowCount;i++)tblActionDates.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        finally{tblActionDates.ResumeLayout(true);}
    }

}
