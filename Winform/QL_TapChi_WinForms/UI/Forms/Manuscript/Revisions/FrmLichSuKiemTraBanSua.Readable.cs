using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmLichSuKiemTraBanSua
{
    private bool _fittingHistory,_readableHistoryReady;
    private void ConfigureReadableCheckHistory()
    {
        BackColor=UITheme.AppBackground;MinimumSize=new Size(620,420);pnlHeader.AutoSize=false;
        foreach(var label in new[]{lblDialogTitle,lblSubtitle,lblGridTitle,lblDetailsHeader}){label.Dock=DockStyle.None;label.AutoSize=false;label.UseMnemonic=false;label.Padding=Padding.Empty;label.ForeColor=UITheme.TextPrimary;label.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);}
        lblDialogTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblSubtitle.Font=new Font("Segoe UI",11F);lblDetailsHeader.Font=new Font("Segoe UI",11F,FontStyle.Bold);
        pnlContent.AutoScroll=true;tblSplit.Dock=DockStyle.Top;tblSplit.AutoSize=true;tblSplit.AutoSizeMode=AutoSizeMode.GrowAndShrink;tblSplit.RowStyles.Clear();tblSplit.RowStyles.Add(new RowStyle(SizeType.AutoSize));tblSplit.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        foreach(var panel in new[]{pnlTopSection,pnlBottomSection}){panel.Dock=DockStyle.Top;panel.BackColor=Color.White;panel.Margin=new Padding(0,0,0,12);}
        pnlChecklistMeta.Dock=DockStyle.None;pnlChecklistMeta.AutoSize=false;pnlChecklistMeta.WrapContents=true;pnlChecklistMeta.Padding=Padding.Empty;
        foreach(var label in new[]{lblCheckFilesStatus,lblCheckResponseStatus,lblCheckCommentsStatus}){label.Font=new Font("Segoe UI",11F);label.BackColor=Color.White;label.ForeColor=UITheme.TextPrimary;label.Padding=Padding.Empty;}
        txtFindings.Dock=DockStyle.None;txtFindings.BorderStyle=BorderStyle.None;txtFindings.Font=new Font("Segoe UI",11F);txtFindings.ScrollBars=ScrollBars.None;txtFindings.BackColor=Color.White;txtFindings.ForeColor=UITheme.TextPrimary;
        pnlBottomSection.Paint+=(_,e)=>
        {
            if(!txtFindings.Visible)return;
            int pad=EditorialDialogLayout.Px(this,8);var frame=Rectangle.Inflate(txtFindings.Bounds,pad,pad);
            using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,frame.X,frame.Y,Math.Max(0,frame.Width-1),Math.Max(0,frame.Height-1));
        };
        dgvChecks.Dock=DockStyle.None;dgvChecks.Font=new Font("Segoe UI",11F);dgvChecks.DefaultCellStyle.Font=dgvChecks.Font;dgvChecks.DefaultCellStyle.WrapMode=DataGridViewTriState.True;dgvChecks.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);dgvChecks.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;
        dgvChecks.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;dgvChecks.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;dgvChecks.AllowUserToResizeColumns=true;
        foreach(DataGridViewColumn column in dgvChecks.Columns){column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;column.Resizable=DataGridViewTriState.True;}
        colTime.Visible=colFiles.Visible=colResponse.Visible=colComments.Visible=false;ManualGridColumnSizing.Configure(dgvChecks);
        btnClose.Dock=DockStyle.None;btnClose.AutoSize=false;btnClose.Font=new Font("Segoe UI",11F,FontStyle.Bold);btnClose.BackColor=Color.White;btnClose.ForeColor=UITheme.TextPrimary;btnClose.FlatAppearance.BorderColor=UITheme.BorderColor;btnClose.FlatAppearance.MouseOverBackColor=Color.FromArgb(232,243,252);btnClose.FlatAppearance.MouseDownBackColor=Color.FromArgb(211,232,249);btnClose.DialogResult=DialogResult.Cancel;CancelButton=btnClose;
        _readableHistoryReady=true;Resize+=(_,_)=>FitReadableCheckHistory();DpiChanged+=(_,_)=>FitReadableCheckHistory();Shown+=(_,_)=>{dgvChecks.CurrentCell=null;dgvChecks.ClearSelection();RefreshCheckHistory();};
    }
    private void FitReadableCheckHistory()
    {
        if(!_readableHistoryReady||_fittingHistory||IsDisposed||Disposing)return;_fittingHistory=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();int edge=P(16),gap=P(8),width=Math.Max(P(100),ClientSize.Width-2*edge);
            lblDialogTitle.Location=new Point(edge,P(14));EditorialDialogLayout.Wrap(lblDialogTitle,width);lblSubtitle.Location=new Point(edge,lblDialogTitle.Bottom+gap);EditorialDialogLayout.Wrap(lblSubtitle,width);pnlHeader.Height=lblSubtitle.Bottom+P(14);
            pnlContent.Padding=new Padding(edge);int cardWidth=Math.Max(P(100),pnlTopSection.ClientSize.Width);
            lblGridTitle.Location=new Point(P(14),P(12));EditorialDialogLayout.Wrap(lblGridTitle,cardWidth-P(28));
            dgvChecks.SetBounds(P(14),lblGridTitle.Bottom+gap,Math.Max(P(100),cardWidth-P(28)),dgvChecks.Height);dgvChecks.ColumnHeadersHeight=P(42);
            foreach(var column in new[]{colEditor,colScope,colOutcome})column.MinimumWidth=TextRenderer.MeasureText(graphics,column.HeaderText,dgvChecks.ColumnHeadersDefaultCellStyle.Font).Width+P(24);
            if(!ManualGridColumnSizing.IsManual(dgvChecks)){int available=dgvChecks.ClientSize.Width-SystemInformation.VerticalScrollBarWidth-P(2),remaining=available-colOutcome.MinimumWidth;colEditor.Width=Math.Max(colEditor.MinimumWidth,Math.Min(P(190),remaining-colScope.MinimumWidth));colScope.Width=Math.Max(colScope.MinimumWidth,Math.Min(P(130),remaining-colEditor.Width));colOutcome.Width=Math.Max(colOutcome.MinimumWidth,available-colEditor.Width-colScope.Width);}
            foreach(DataGridViewRow row in dgvChecks.Rows)
            {
                int h=P(48);foreach(DataGridViewCell cell in row.Cells){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";if(cell.Visible)h=Math.Max(h,TextRenderer.MeasureText(graphics,cell.ToolTipText,dgvChecks.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}
                row.Height=Math.Max(row.MinimumHeight,Math.Clamp(h,P(48),P(76)));
            }
            dgvChecks.Height=dgvChecks.ColumnHeadersHeight+dgvChecks.Rows.Cast<DataGridViewRow>().Take(6).Sum(r=>r.Height)+P(8);pnlTopSection.Height=dgvChecks.Bottom+P(14);
            lblDetailsHeader.Location=new Point(P(14),P(12));EditorialDialogLayout.Wrap(lblDetailsHeader,cardWidth-P(28));
            pnlChecklistMeta.SetBounds(P(14),lblDetailsHeader.Bottom+gap,cardWidth-P(28),pnlChecklistMeta.Height);pnlChecklistMeta.PerformLayout();pnlChecklistMeta.Height=pnlChecklistMeta.Controls.Cast<Control>().Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(0).Max()+P(4);
            txtFindings.SetBounds(P(22),pnlChecklistMeta.Bottom+gap+P(8),Math.Max(P(80),cardWidth-P(44)),txtFindings.Height);txtFindings.Height=Math.Max(P(32),TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(txtFindings.Text)?"—":txtFindings.Text.TrimEnd('\r','\n'),txtFindings.Font,new Size(Math.Max(1,txtFindings.Width-P(8)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16));pnlBottomSection.Height=txtFindings.Bottom+P(22);pnlBottomSection.Invalidate();
            pnlFooter.Height=P(64);btnClose.SetBounds(ClientSize.Width-edge-P(110),P(12),P(110),P(40));
        }
        finally{_fittingHistory=false;}
    }
}
