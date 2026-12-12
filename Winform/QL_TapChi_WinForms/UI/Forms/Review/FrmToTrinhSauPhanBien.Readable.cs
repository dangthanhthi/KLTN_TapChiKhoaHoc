using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
{
    private bool _readable19Ready, _reading19Layout;
    private void ConfigureReadableProposal()
    {
        lblRoleNotice.Visible=false;
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlNoticeBanner,lblNoticeBannerText),
            (pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage));
        foreach(var control in Descendants(this))
        {
            if(control is Label label) label.Font=new Font("Segoe UI", label.Font.SizeInPoints>=12?12.5F:11F,label.Font.Style);
            else if(control is TextBox or ComboBox or CheckBox or DateTimePicker or TabControl)control.Font=new Font("Segoe UI",11F,control.Font.Style);
            else if(control is DataGridView grid)
            {
                grid.DefaultCellStyle.Font=new Font("Segoe UI",11F);grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.RowTemplate.Height=EditorialDialogLayout.Px(this,48);
                grid.DefaultCellStyle.Padding=new Padding(8,4,8,4);ManualGridColumnSizing.Configure(grid);
            }
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);
        foreach(var label in new[]{lblDisagreementTitle,lblDisagreementResolution,lblInternalReason,lblAuthorNotice})label.ForeColor=Color.Black;
        flpFooterActions.FlowDirection=FlowDirection.LeftToRight;
        var footerOrder=new Control?[]{_supplementalButton,btnSaveProposal,btnSubmitProposal,btnDecide,btnCloseFooter};
        int footerIndex=0;foreach(var control in footerOrder)if(control!=null&&control.Parent==flpFooterActions)flpFooterActions.Controls.SetChildIndex(control,footerIndex++);
        btnClose.Visible=false;lblFooterHint.Visible=false;colRevScores.Visible=false;tblScores.Visible=false;
        foreach(var box in new[]{txtAuthorComments,txtConfidentialComments,txtProposalReadOnly,txtDecisionReadOnly,txtHistoryDetails})
        {
            box.BorderStyle=BorderStyle.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;box.ScrollBars=ScrollBars.None;
            box.TextChanged+=(_,_)=>FitReadableProposal();box.SizeChanged+=(_,_)=>FitReadableProposal();
        }
        foreach(var box in new[]{txtProposalSummary,txtDisagreementSummary,txtInternalReason,txtAuthorNotice,txtDisagreementResolution,txtRereviewInstructions})
        {
            if(box.Parent==null)continue;
            var parent=box.Parent;int index=parent.Controls.GetChildIndex(box);int tab=box.TabIndex;
            var frame=new Panel{Name=box.Name+"Frame",Dock=DockStyle.Top,Height=Math.Max(box.Height+EditorialDialogLayout.Px(this,20),EditorialDialogLayout.Px(this,144)),Padding=new Padding(EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10),EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10)),BackColor=Color.White,TabIndex=tab};
            box.BorderStyle=BorderStyle.None;box.Dock=DockStyle.Fill;frame.Controls.Add(box);parent.Controls.Add(frame);parent.Controls.SetChildIndex(frame,index);
            frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,frame.Width-1,frame.Height-1);};
        }
        FormClosing+=(_,e)=>{if(_isBusy)e.Cancel=true;};
        if(_supplementalButton!=null)_supplementalButton.Parent=flpHeaderButtons;
        ConfigureProposalDetails();
        WorkflowWindowLayout.Attach(this);
        ConfigureHistoryDetails();
        _readable19Ready=true;FitReadableProposal();
    }
    private void FitReadableProposal()
    {
        if(!_readable19Ready||_reading19Layout||IsDisposed)return;_reading19Layout=true;
        try
        {
            int Px(int v)=>EditorialDialogLayout.Px(this,v);using var graphics=CreateGraphics();
            RenderProposalDetails();
            txtHistoryDetails.Visible=false;
            colRevScores.Visible=false;tblScores.Visible=false;btnClose.Visible=false;
            foreach(var button in Descendants(this).OfType<Button>())
            {
                if(button.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl)continue;
                if(button==btnDecide)
                {
                    bool en=QL_TapChi_WinForms.Services.LanguageService.CurrentLanguage=="en";
                    button.Text=GetSelectedDecisionCode() switch{"Accept"=>en?"Accept manuscript":"Chấp nhận đăng","Reject"=>en?"Reject manuscript":"Từ chối đăng","ReturnToEditor"=>en?"Request updates":"Yêu cầu bổ sung","RequestRevision"=>en?"Request revision":"Yêu cầu sửa bản thảo",_=>en?"Confirm decision":"Xác nhận quyết định"};
                }
                if(button.Font.SizeInPoints!=11F||!button.Font.Bold)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                button.AutoSize=false;button.Height=Px(40);button.UseCompatibleTextRendering=false;button.Padding=new Padding(Px(14),0,Px(14),0);
                if(button.Parent!=flpHeaderButtons&&button.Parent!=flpFooterActions)button.Width=TextRenderer.MeasureText(graphics,button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+button.Padding.Horizontal+Px(40);
                button.Margin=new Padding(0,0,Px(8),Px(8));
                bool primary=button==btnSubmitProposal||button==btnDecide;
                Color color=ButtonPalette.Primary;
                if(button==btnDecide){string code=GetSelectedDecisionCode();if(code=="Reject")color=Color.FromArgb(220,38,38);else if(code=="Accept")color=QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;}
                button.BackColor=primary?color:Color.White;button.ForeColor=primary?Color.White:UITheme.TextPrimary;
                Color hover=primary?ControlPaint.Dark(color,0.12F):Color.FromArgb(232,243,252);
                Color pressed=primary?ControlPaint.Dark(color,0.25F):Color.FromArgb(211,232,249);
                if(button is ModernButton modern){modern.UseConfiguredColors=true;modern.NormalColor=button.BackColor;modern.HoverColor=hover;modern.PressedColor=pressed;modern.BorderColor=primary?color:UITheme.BorderColor;}
                else{button.FlatStyle=FlatStyle.Flat;button.FlatAppearance.BorderColor=primary?color:UITheme.BorderColor;button.FlatAppearance.MouseOverBackColor=hover;button.FlatAppearance.MouseDownBackColor=pressed;}
            }
            foreach(var box in new[]{txtAuthorComments,txtConfidentialComments,txtProposalReadOnly,txtDecisionReadOnly,txtHistoryDetails})
            {
                int h=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(box.Text)?"—":box.Text,box.Font,new Size(Math.Max(Px(80),box.Width-Px(12)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl).Height+Px(20);
                h=Math.Max(Px(112),h);if(box.Height!=h)box.Height=h;
            }
            foreach(var label in new[]{lblProposalSummary,lblInternalReason,lblAuthorNotice})
                if(label.Parent!=null) label.Parent.Height=Math.Max(Px(36),label.PreferredHeight+Px(8));
            foreach(var grid in new[]{dgvFiles,dgvReviews,dgvHistory})
            {
                grid.Font=new Font("Segoe UI",11F);
                grid.ColumnHeadersHeight=Px(40);
                grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;
                grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(Px(8),Px(4),Px(8),Px(4));
                foreach(DataGridViewColumn column in grid.Columns)if(column.Visible)
                {
                    int minimum=TextRenderer.MeasureText(graphics,column.HeaderText,grid.ColumnHeadersDefaultCellStyle.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+Px(40);
                    column.MinimumWidth=Math.Max(Px(90),minimum);
                }
                if(grid==dgvHistory && !ManualGridColumnSizing.IsManual(grid))
                {
                    var columns=grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).ToArray();
                    int available=grid.ClientSize.Width-SystemInformation.VerticalScrollBarWidth-Px(4);
                    int remaining=Math.Max(0,available-columns.Sum(c=>c.MinimumWidth));
                    int[] weights={0,3,2,3,2};
                    grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
                    for(int i=0;i<columns.Length;i++)
                    {
                        columns[i].AutoSizeMode=DataGridViewAutoSizeColumnMode.None;
                        columns[i].Width=columns[i].MinimumWidth+remaining*weights[i]/10;
                    }
                }
                foreach(DataGridViewRow row in grid.Rows)
                {
                    int h=Px(44);
                    foreach(DataGridViewCell cell in row.Cells)if(cell.Visible)
                        h=Math.Max(h,TextRenderer.MeasureText(graphics,Convert.ToString(cell.FormattedValue)??"",grid.Font,new Size(Math.Max(Px(40),cell.OwningColumn!.Width-Px(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+Px(12));
                    row.Height=Math.Clamp(h,Px(44),Px(96));
                }
                grid.Height=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(grid==dgvHistory?4:3).Sum(r=>r.Height)+Px(8);
            }
        }
        finally{_reading19Layout=false;}
    }
}
