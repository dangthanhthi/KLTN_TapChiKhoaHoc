using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmKiemTraBanSua
{
    private bool _readable21Ready,_fitting21;
    private bool? _stacked21;
    private void ConfigureReadableRevisionIntake()
    {
        WorkflowWindowLayout.Attach(this);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpPinnedBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        foreach(var c in RevisionControls(this))
        {
            if(c is Label label){label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);label.UseMnemonic=false;}
            else if(c is TextBox or ComboBox or CheckBox)c.Font=new Font("Segoe UI",11F);
            else if(c is DataGridView grid){grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,36);grid.RowTemplate.Height=EditorialDialogLayout.Px(this,38);grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;}
        }
        foreach(var badge in new[]{lblArticleCode,lblArticleStatus,lblRevisionRound})badge.Font=new Font("Segoe UI",11F,FontStyle.Bold);
        foreach(var label in new[]{lblReceivedAt,lblRoleNotice,lblPinnedClean,lblPinnedResponse,lblPinnedTracked,lblPinnedPrevious,lblFindingsCounter})label.Font=new Font("Segoe UI",11F);
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);
        pnlHeader.AutoSize=pnlHeaderTop.AutoSize=false;pnlHeaderTop.Dock=DockStyle.None;lblArticleTitle.Dock=DockStyle.None;
        flpHeaderButtons.Dock=flpBadges.Dock=DockStyle.None;flpHeaderButtons.AutoSize=flpBadges.AutoSize=false;flpHeaderButtons.WrapContents=false;
        btnViewHistory.Parent=flpHeaderButtons;
        pnlFooter.AutoSize=false;btnViewHistory.Dock=DockStyle.None;flpFooterActions.Dock=DockStyle.None;flpFooterActions.AutoSize=false;flpFooterActions.WrapContents=true;
        btnClose.Parent=flpFooterActions;flpFooterActions.Controls.SetChildIndex(btnClose,flpFooterActions.Controls.Count-1);
        foreach(var box in new[]{txtAuthorSummary,txtDecisions}){box.BorderStyle=BorderStyle.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;box.ScrollBars=ScrollBars.None;box.TextChanged+=(_,_)=>FitReadableRevisionIntake();box.SizeChanged+=(_,_)=>FitReadableRevisionIntake();}
        var parent=txtFindings.Parent!;int index=parent.Controls.GetChildIndex(txtFindings);
        var frame=new Panel{Name="findingsFrame",Dock=DockStyle.Top,BackColor=Color.White,Height=EditorialDialogLayout.Px(this,112),Padding=new Padding(EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10),EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10))};
        txtFindings.BorderStyle=BorderStyle.None;frame.Controls.Add(txtFindings);txtFindings.Dock=DockStyle.Fill;parent.Controls.Add(frame);parent.Controls.SetChildIndex(frame,index);frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,frame.Width-1,frame.Height-1);};
        FormClosing+=(_,e)=>{if(_isBusy)e.Cancel=true;};_readable21Ready=true;FitReadableRevisionIntake();
    }
    private static IEnumerable<Control> RevisionControls(Control root){foreach(Control child in root.Controls){yield return child;foreach(var c in RevisionControls(child))yield return c;}}
    private void FitReadableRevisionIntake()
    {
        if(!_readable21Ready||_fitting21||IsDisposed||Disposing)return;_fitting21=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();
            foreach(var b in RevisionControls(this).OfType<Button>())
            {
                if(b.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl||b==btnRetry)continue;
                if(b.Font.SizeInPoints!=11F||!b.Font.Bold)b.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                if(b.Parent==flpFileFilters){b.AutoSize=false;b.Height=P(34);b.Padding=new Padding(P(10),0,P(10),0);b.Width=TextRenderer.MeasureText(graphics,b.Text,b.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+b.Padding.Horizontal+P(12);b.Margin=new Padding(0,0,P(6),0);}
                else{b.AutoSize=false;b.Height=P(40);b.Padding=new Padding(P(14),0,P(14),0);if(b.Parent!=flpHeaderButtons&&b.Parent!=flpFooterActions)b.Width=TextRenderer.MeasureText(graphics,b.Text,b.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+b.Padding.Horizontal+P(32);b.Margin=new Padding(0,0,P(8),P(8));}
                bool primary=b==btnSaveAndOpenProposal;bool active=b==btnFileFilterCurrent&&_activeFileFilter=="Current"||b==btnFileFilterAll&&_activeFileFilter=="All"||b==btnFileFilterHistory&&_activeFileFilter=="History";
                if(b==btnFileFilterCurrent||b==btnFileFilterAll||b==btnFileFilterHistory)QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(b,active);
                Color blue=ButtonPalette.Primary;b.BackColor=primary?blue:active?Color.FromArgb(228,239,250):Color.White;b.ForeColor=primary?Color.White:active?blue:UITheme.TextPrimary;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=primary||active?blue:UITheme.BorderColor;b.FlatAppearance.MouseOverBackColor=primary?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);
            }
            int edge=pnlHeader.Padding.Left,width=Math.Max(1,pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);
            btnReload.Visible=false;
            pnlHeaderTop.SetBounds(edge,pnlHeader.Padding.Top,width,pnlHeaderTop.Height);
            WorkflowActionLayout.Header(pnlHeaderTop,flpBadges,flpHeaderButtons);
            lblArticleTitle.Location=new Point(edge,pnlHeaderTop.Bottom+P(6));EditorialDialogLayout.Wrap(lblArticleTitle,width);
            lblArticleTitle.BringToFront();pnlHeader.Height=lblArticleTitle.Bottom+P(14);
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions);
            bool stacked=pnlScrollContainer.ClientSize.Width<P(1100);
            if(_stacked21!=stacked)
            {
                tblContent.SuspendLayout();try{tblContent.Controls.Clear();tblContent.ColumnStyles.Clear();tblContent.RowStyles.Clear();tblContent.ColumnCount=stacked?1:2;tblContent.RowCount=stacked?2:1;tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,stacked?100:51));if(!stacked)tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,49));tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));if(stacked)tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));tblContent.Controls.Add(pnlLeftCard,0,0);tblContent.Controls.Add(pnlRightCard,stacked?0:1,stacked?1:0);pnlLeftCard.Margin=stacked?new Padding(0,0,0,P(12)):new Padding(0,0,P(8),0);_stacked21=stacked;}finally{tblContent.ResumeLayout(true);}
            }
            foreach(var box in new[]{txtAuthorSummary,txtDecisions}){string text=string.IsNullOrEmpty(box.Text)?"—":box.Text.TrimEnd('\r','\n');int h=TextRenderer.MeasureText(graphics,text,box.Font,new Size(Math.Max(P(80),box.Width-P(12)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);if(box.Height!=h)box.Height=h;}
            foreach(var grid in new[]{dgvFiles,dgvSourceReviews})
            {grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;grid.ColumnHeadersHeight=P(42);grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;foreach(DataGridViewRow row in grid.Rows){int h=P(48);foreach(DataGridViewCell cell in row.Cells)if(cell.Visible){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";h=Math.Max(h,TextRenderer.MeasureText(graphics,cell.ToolTipText,grid.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}row.Height=Math.Max(row.MinimumHeight,Math.Clamp(h,P(48),P(96)));}grid.Height=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(grid==dgvFiles?5:3).Sum(r=>r.Height)+P(8);}
            pnlPinnedSummary.AutoSize=false;flpPinnedBadges.AutoSize=false;flpPinnedBadges.WrapContents=true;
            flpPinnedBadges.Width=Math.Max(P(100),pnlPinnedSummary.ClientSize.Width-pnlPinnedSummary.Padding.Horizontal);
            flpPinnedBadges.PerformLayout();
            int pinnedH=flpPinnedBadges.Controls.Cast<Control>().Where(x=>x.Visible).Select(x=>x.Bottom+x.Margin.Bottom).DefaultIfEmpty(0).Max();
            flpPinnedBadges.Height=pinnedH;pnlPinnedSummary.Height=flpPinnedBadges.Bottom+pnlPinnedSummary.Padding.Bottom+P(4);
            flpFileFilters.WrapContents=false;flpFileFilters.PerformLayout();
        }
        finally{_fitting21=false;}
    }
}
