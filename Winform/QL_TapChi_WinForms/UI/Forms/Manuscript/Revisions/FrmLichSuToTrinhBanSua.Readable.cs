namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmLichSuToTrinhBanSua
{
    private bool _readableHistoryReady,_fittingHistory;
    private bool? _historyStacked;
    private readonly Label _internalHistoryHeader=new(){AutoSize=false,UseMnemonic=false};
    private readonly UI.Components.DossierSummaryView _revisionHistoryDetails=new(){Name="revisionHistoryDetails",Dock=DockStyle.None};
    private void ConfigureReadableProposalHistory()
    {
        BackColor=UI.Styles.UITheme.AppBackground;MinimumSize=new Size(620,420);pnlHeader.AutoSize=false;
        foreach(var label in new[]{lblDialogTitle,lblSubtitle,lblGridTitle,lblDetailTitle,lblSummaryTitle,lblDecisionHeader,lblDecisionMeta,lblAuthorNoticeHeader}){label.Dock=DockStyle.None;label.AutoSize=false;label.UseMnemonic=false;label.Padding=Padding.Empty;label.ForeColor=UI.Styles.UITheme.TextPrimary;label.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);}
        lblDialogTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblSubtitle.Font=lblDecisionMeta.Font=new Font("Segoe UI",11F);lblSubtitle.ForeColor=lblDecisionMeta.ForeColor=UI.Styles.UITheme.TextSecondary;
        foreach(var label in new[]{lblMetaStateTitle,lblMetaRecTitle,lblMetaEditorTitle,lblMetaState,lblMetaRec,lblMetaEditor}){label.AutoSize=false;label.Dock=DockStyle.Top;label.UseMnemonic=false;label.Font=new Font("Segoe UI",11F);label.ForeColor=UI.Styles.UITheme.TextPrimary;label.BackColor=Color.White;}
        pnlContent.AutoScroll=true;tblSplit.Dock=DockStyle.Top;tblSplit.AutoSize=true;tblSplit.AutoSizeMode=AutoSizeMode.GrowAndShrink;
        foreach(var panel in new[]{pnlLeft,pnlRight}){panel.Dock=DockStyle.Top;panel.AutoSize=false;panel.BackColor=Color.White;}
        pnlDecisionBox.Dock=DockStyle.None;pnlDecisionBox.AutoSize=false;pnlDecisionBox.BackColor=Color.White;tblDetailMeta.Dock=DockStyle.None;tblDetailMeta.AutoSize=false;
        _internalHistoryHeader.Font=new Font("Segoe UI",11F,FontStyle.Bold);_internalHistoryHeader.ForeColor=UI.Styles.UITheme.TextPrimary;pnlDecisionBox.Controls.Add(_internalHistoryHeader);
        pnlDecisionBox.Controls.Add(_revisionHistoryDetails);
        foreach(var box in new[]{txtSummary,txtInternalReason,txtAuthorNotice}){box.Dock=DockStyle.None;box.BorderStyle=BorderStyle.None;box.ReadOnly=true;box.ScrollBars=ScrollBars.None;box.Font=new Font("Segoe UI",11F);box.BackColor=Color.White;box.ForeColor=UI.Styles.UITheme.TextPrimary;}
        foreach(var title in new[]{lblMetaStateTitle,lblMetaRecTitle,lblMetaEditorTitle})title.Font=new Font("Segoe UI",11F,FontStyle.Bold);
        foreach(var parent in new[]{pnlRight,pnlDecisionBox})parent.Paint+=(_,e)=>
        {
            using var pen=new Pen(UI.Styles.UITheme.BorderColor);
            int inset=UI.Styles.EditorialDialogLayout.Px(this,8);
            foreach(var box in parent.Controls.OfType<TextBox>().Where(b=>b.Visible))
            {
                var frame=Rectangle.Inflate(box.Bounds,inset,inset);
                e.Graphics.DrawRectangle(pen,frame.X,frame.Y,Math.Max(0,frame.Width-1),Math.Max(0,frame.Height-1));
            }
        };
        dgvProposals.Dock=DockStyle.None;dgvProposals.Font=new Font("Segoe UI",11F);dgvProposals.DefaultCellStyle.Font=dgvProposals.Font;dgvProposals.DefaultCellStyle.WrapMode=DataGridViewTriState.True;dgvProposals.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);dgvProposals.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;dgvProposals.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;dgvProposals.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;dgvProposals.AllowUserToResizeColumns=true;
        foreach(DataGridViewColumn column in dgvProposals.Columns){column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;column.Resizable=DataGridViewTriState.True;}colTime.Visible=colRecommendation.Visible=false;UI.Styles.ManualGridColumnSizing.Configure(dgvProposals);
        btnClose.Dock=DockStyle.None;btnClose.AutoSize=false;btnClose.Font=new Font("Segoe UI",11F,FontStyle.Bold);btnClose.BackColor=Color.White;btnClose.ForeColor=UI.Styles.UITheme.TextPrimary;btnClose.FlatAppearance.BorderColor=UI.Styles.UITheme.BorderColor;btnClose.FlatAppearance.MouseOverBackColor=Color.FromArgb(232,243,252);btnClose.FlatAppearance.MouseDownBackColor=Color.FromArgb(211,232,249);btnClose.DialogResult=DialogResult.Cancel;CancelButton=btnClose;
        _readableHistoryReady=true;Resize+=(_,_)=>FitReadableProposalHistory();DpiChanged+=(_,_)=>FitReadableProposalHistory();pnlLeft.SizeChanged+=(_,_)=>FitReadableProposalHistory();pnlRight.SizeChanged+=(_,_)=>FitReadableProposalHistory();
    }
    private void FitReadableProposalHistory()
    {
        if(!_readableHistoryReady||_fittingHistory||IsDisposed||Disposing)return;_fittingHistory=true;
        try
        {
            int P(int n)=>UI.Styles.EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();int edge=P(16),gap=P(8),width=Math.Max(P(100),ClientSize.Width-2*edge);
            lblDialogTitle.Location=new Point(edge,P(14));UI.Styles.EditorialDialogLayout.Wrap(lblDialogTitle,width);lblSubtitle.Location=new Point(edge,lblDialogTitle.Bottom+gap);UI.Styles.EditorialDialogLayout.Wrap(lblSubtitle,width);pnlHeader.Height=lblSubtitle.Bottom+P(14);
            pnlContent.Padding=new Padding(edge);bool stacked=pnlContent.ClientSize.Width<P(1100);
            if(_historyStacked!=stacked){tblSplit.SuspendLayout();try{tblSplit.Controls.Clear();tblSplit.ColumnStyles.Clear();tblSplit.RowStyles.Clear();tblSplit.ColumnCount=stacked?1:2;tblSplit.RowCount=stacked?2:1;tblSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,stacked?100:48));if(!stacked)tblSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,52));tblSplit.RowStyles.Add(new RowStyle(SizeType.AutoSize));if(stacked)tblSplit.RowStyles.Add(new RowStyle(SizeType.AutoSize));tblSplit.Controls.Add(pnlLeft,0,0);tblSplit.Controls.Add(pnlRight,stacked?0:1,stacked?1:0);pnlLeft.Margin=stacked?new Padding(0,0,0,P(12)):new Padding(0,0,P(12),0);_historyStacked=stacked;}finally{tblSplit.ResumeLayout(true);}}
            int leftWidth=Math.Max(P(100),pnlLeft.ClientSize.Width-P(28));lblGridTitle.Location=new Point(P(14),P(12));UI.Styles.EditorialDialogLayout.Wrap(lblGridTitle,leftWidth);dgvProposals.SetBounds(P(14),lblGridTitle.Bottom+gap,leftWidth,dgvProposals.Height);dgvProposals.ColumnHeadersHeight=P(42);
            foreach(var column in new[]{colEditor,colState,colDecision})column.MinimumWidth=TextRenderer.MeasureText(graphics,column.HeaderText,dgvProposals.ColumnHeadersDefaultCellStyle.Font).Width+P(24);
            if(!UI.Styles.ManualGridColumnSizing.IsManual(dgvProposals)){int available=dgvProposals.ClientSize.Width-SystemInformation.VerticalScrollBarWidth-P(2),remaining=available-colDecision.MinimumWidth;colEditor.Width=Math.Max(colEditor.MinimumWidth,Math.Min(P(190),remaining-colState.MinimumWidth));colState.Width=Math.Max(colState.MinimumWidth,Math.Min(P(150),remaining-colEditor.Width));colDecision.Width=Math.Max(colDecision.MinimumWidth,available-colEditor.Width-colState.Width);}
            foreach(DataGridViewRow row in dgvProposals.Rows){int h=P(48);foreach(DataGridViewCell cell in row.Cells){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";if(cell.Visible)h=Math.Max(h,TextRenderer.MeasureText(graphics,cell.ToolTipText,dgvProposals.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}row.Height=Math.Max(row.MinimumHeight,Math.Clamp(h,P(48),P(76)));}dgvProposals.Height=dgvProposals.ColumnHeadersHeight+dgvProposals.Rows.Cast<DataGridViewRow>().Take(6).Sum(r=>r.Height)+P(8);pnlLeft.Height=dgvProposals.Bottom+P(14);
            int x=P(14),y=P(12),rightWidth=Math.Max(P(100),pnlRight.ClientSize.Width-P(28)),layoutWidth=rightWidth;
            void LabelAt(Label label){label.Location=new Point(x,y);UI.Styles.EditorialDialogLayout.Wrap(label,layoutWidth);y=label.Bottom+gap;}
            int BoxAt(TextBox box,int boxX,int boxY,int boxWidth){box.SetBounds(boxX+P(8),boxY+P(8),Math.Max(P(40),boxWidth-P(16)),Math.Max(P(32),TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(box.Text)?"—":box.Text.TrimEnd('\r','\n'),box.Font,new Size(Math.Max(1,boxWidth-P(24)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16)));box.Parent?.Invalidate();return box.Bottom+P(16);}
            LabelAt(lblDetailTitle);var selected=dgvProposals.CurrentRow?.Tag as Models.RevisionProposal;tblDetailMeta.Visible=lblSummaryTitle.Visible=selected!=null;txtSummary.Visible=selected!=null||_history?.Length==0;
            if(selected!=null)
            {
                int first=P(120),second=Math.Max(P(80),rightWidth-first);tblDetailMeta.ColumnStyles.Clear();tblDetailMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,first));tblDetailMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));tblDetailMeta.RowStyles.Clear();int mh=0;
                foreach(var pair in new[]{(lblMetaStateTitle,lblMetaState),(lblMetaRecTitle,lblMetaRec),(lblMetaEditorTitle,lblMetaEditor)}){UI.Styles.EditorialDialogLayout.Wrap(pair.Item1,first-pair.Item1.Margin.Horizontal);UI.Styles.EditorialDialogLayout.Wrap(pair.Item2,second-pair.Item2.Margin.Horizontal);int h=Math.Max(pair.Item1.Height+pair.Item1.Margin.Vertical,pair.Item2.Height+pair.Item2.Margin.Vertical)+P(4);tblDetailMeta.RowStyles.Add(new RowStyle(SizeType.Absolute,h));mh+=h;}tblDetailMeta.SetBounds(x,y,rightWidth,mh);y=tblDetailMeta.Bottom+gap;LabelAt(lblSummaryTitle);
            }
            if(selected!=null||_history?.Length==0)y=BoxAt(txtSummary,x,y,rightWidth);
            bool hasDecision=selected?.Decision!=null;pnlDecisionBox.Visible=hasDecision;
            if(hasDecision)
            {
                int decisionTop=y;y=P(12);layoutWidth=Math.Max(P(80),rightWidth-P(28));
                LabelAt(lblDecisionHeader);LabelAt(lblDecisionMeta);
                _revisionHistoryDetails.SetBounds(x,y,layoutWidth,_revisionHistoryDetails.Height);
                _revisionHistoryDetails.PerformLayout();y=_revisionHistoryDetails.Bottom+gap;
                _internalHistoryHeader.Text=Services.LanguageService.CurrentLanguage=="en"?"Internal comments":"Ý kiến xử lý nội bộ";
                LabelAt(_internalHistoryHeader);y=BoxAt(txtInternalReason,x,y,layoutWidth);
                bool author=!string.IsNullOrWhiteSpace(selected!.Decision!.Draft.AuthorNotice);
                lblAuthorNoticeHeader.Visible=txtAuthorNotice.Visible=author;
                if(author){LabelAt(lblAuthorNoticeHeader);y=BoxAt(txtAuthorNotice,x,y,layoutWidth);}
                int decisionHeight=y+P(4);pnlDecisionBox.SetBounds(x,decisionTop,rightWidth,decisionHeight);y=pnlDecisionBox.Bottom+gap;
            }
            pnlRight.Height=y+P(14);pnlFooter.Height=P(64);btnClose.SetBounds(ClientSize.Width-edge-P(110),P(12),P(110),P(40));
        }
        finally{_fittingHistory=false;}
    }
}
