using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiTaiPhanBien
{
    private bool _readablePackageReady,_fittingPackage;
    private readonly Panel _manuscriptFrame=new(){Name="manuscriptPathFrame"},_responseFrame=new(){Name="responsePathFrame"};
    private static IEnumerable<Control> PackageControls(Control root){foreach(Control c in root.Controls){yield return c;foreach(var child in PackageControls(c))yield return child;}}
    private static string RereviewRoundCaption(RereviewPackageSnapshot s)
    {
        bool en=LanguageService.CurrentLanguage=="en";
        if(s.SourceReviewRound<=0&&s.TargetReviewRound<=0)return en?"Review round not available":"Chưa có thông tin vòng phản biện";
        if(s.SourceReviewRound<=0)return en?$"Re-review round {s.TargetReviewRound}":$"Tái phản biện vòng {s.TargetReviewRound}";
        if(s.TargetReviewRound<=0)return en?$"Source round {s.SourceReviewRound}":$"Nhận xét vòng {s.SourceReviewRound}";
        return en?$"Source round {s.SourceReviewRound} → Re-review round {s.TargetReviewRound}":$"Nhận xét vòng {s.SourceReviewRound} → Tái phản biện vòng {s.TargetReviewRound}";
    }
    private void ConfigureReadableRereviewPackage()
    {
        lblRoleNotice.Visible=false;
        WorkflowWindowLayout.Attach(this);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        foreach(var c in PackageControls(this)){if(c is Label label){label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);label.UseMnemonic=false;}else if(c is TextBox or CheckBox)c.Font=new Font("Segoe UI",11F);else if(c is DataGridView grid){grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,36);grid.RowTemplate.Height=EditorialDialogLayout.Px(this,38);grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;}}
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);foreach(var label in new[]{lblRoleNotice,lblInstructionsTime,lblPackageFilesMeta,lblSourceFilesSubtitle})label.Font=new Font("Segoe UI",11F);
        pnlHeader.AutoSize=pnlHeaderTop.AutoSize=false;pnlHeaderTop.Dock=lblArticleTitle.Dock=DockStyle.None;flpBadges.Dock=flpHeaderButtons.Dock=DockStyle.None;flpBadges.AutoSize=flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;btnClose.Visible=false;
        if(_assignmentButton!=null)_assignmentButton.Parent=flpHeaderButtons;
        lblFooterHint.Visible=false;pnlFooter.AutoSize=false;flpFooterActions.Dock=DockStyle.None;flpFooterActions.AutoSize=false;flpFooterActions.WrapContents=true;flpFooterActions.FlowDirection=FlowDirection.LeftToRight;flpFooterActions.Controls.SetChildIndex(btnCloseFooter,flpFooterActions.Controls.Count-1);
        txtInstructions.BorderStyle=BorderStyle.None;txtInstructions.BackColor=Color.White;txtInstructions.ForeColor=UITheme.TextPrimary;txtInstructions.ScrollBars=ScrollBars.None;txtInstructions.TextChanged+=(_,_)=>FitReadableRereviewPackage();txtInstructions.SizeChanged+=(_,_)=>FitReadableRereviewPackage();pnlInstructionsHeader.AutoSize=false;lblInstructionsTitle.Dock=lblInstructionsTime.Dock=DockStyle.None;
        foreach(var tuple in new[]{(pnlManuscriptPicker,txtManuscriptPath,_manuscriptFrame),(pnlResponsePicker,txtResponsePath,_responseFrame)})
        {var(panel,box,frame)=tuple;panel.AutoSize=false;panel.MinimumSize=new Size(0,EditorialDialogLayout.Px(this,52));frame.BackColor=Color.White;frame.Padding=new Padding(EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10),EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10));panel.Controls.Add(frame);box.Parent=frame;box.Dock=DockStyle.Fill;box.BorderStyle=BorderStyle.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,frame.Width-1,frame.Height-1);};panel.SizeChanged+=(_,_)=>FitReadableRereviewPackage();}
        foreach(var panel in new[]{pnlRecoveryBanner,pnlOutcomeBanner,pnlErrorBanner,pnlNoticeBanner})panel.AutoSize=false;
        FormClosing+=(_,e)=>{if(_isBusy)e.Cancel=true;};_readablePackageReady=true;Shown+=(_,_)=>FitReadableRereviewPackage();FitReadableRereviewPackage();
    }
    private void FitReadableRereviewPackage()
    {
        if(!_readablePackageReady||_fittingPackage||IsDisposed||Disposing)return;_fittingPackage=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();
            foreach(var b in PackageControls(this).OfType<Button>())
            {
                if(b.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl||b==btnRetry)continue;
                if(b.Font.SizeInPoints!=11F||!b.Font.Bold)b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=P(40);b.Padding=new Padding(P(14),0,P(14),0);b.Width=TextRenderer.MeasureText(graphics,b.Text,b.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+b.Padding.Horizontal+P(24);b.Margin=new Padding(0,0,P(8),P(8));
                bool primary=b==btnSavePackage||b==_assignmentButton&&_snapshot?.PackageCurrent==true&&AuthService.CurrentWorkRole==JournalWorkRole.Editor;Color blue=ButtonPalette.Primary;b.BackColor=primary?blue:Color.White;b.ForeColor=primary?Color.White:UITheme.TextPrimary;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=primary?blue:UITheme.BorderColor;b.FlatAppearance.MouseOverBackColor=primary?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);if(b is ModernButton modern){modern.UseConfiguredColors=true;modern.NormalColor=b.BackColor;modern.HoverColor=b.FlatAppearance.MouseOverBackColor;modern.PressedColor=b.FlatAppearance.MouseDownBackColor;modern.BorderColor=b.FlatAppearance.BorderColor;}
            }
            foreach(var b in PackageControls(this).OfType<Button>().Where(b=>!b.Enabled)){b.BackColor=Color.FromArgb(241,245,249);b.ForeColor=UITheme.TextMuted;b.FlatAppearance.BorderColor=UITheme.BorderColor;}
            int edge=pnlHeader.Padding.Left,width=Math.Max(1,pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);
            foreach(var badge in new[]{lblArticleCode,lblArticleStatus,lblRoundTransition,lblStageBadge,lblRoleNotice}){badge.AutoSize=false;badge.TextAlign=ContentAlignment.MiddleLeft;badge.Padding=new Padding(P(8),0,P(8),0);badge.Margin=new Padding(0,0,P(8),P(8));}
            btnReload.Visible=false;
            pnlHeaderTop.SetBounds(edge,pnlHeader.Padding.Top,width,pnlHeaderTop.Height);
            WorkflowActionLayout.Header(pnlHeaderTop,flpBadges,flpHeaderButtons);
            lblArticleTitle.Location=new Point(edge,pnlHeaderTop.Bottom+P(6));EditorialDialogLayout.Wrap(lblArticleTitle,width);
            lblArticleTitle.BringToFront();pnlHeader.Height=lblArticleTitle.Bottom+P(14);
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions,lblFooterHint,_snapshot!=null);
            foreach(var pair in new[]{(pnlRecoveryBanner,lblRecoveryNotice),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage),(pnlNoticeBanner,lblNoticeBannerText)}){var(panel,label)=pair;panel.SuspendLayout();try{bool retry=panel==pnlRecoveryBanner&&btnRetry.Visible;int room=Math.Max(P(80),panel.ClientSize.Width-panel.Padding.Horizontal-(retry?btnRetry.Width+P(12):0));label.Dock=DockStyle.None;label.AutoSize=false;label.MaximumSize=Size.Empty;label.Location=new Point(panel.Padding.Left,panel.Padding.Top);EditorialDialogLayout.Wrap(label,room);panel.Height=Math.Max(label.Height,retry?btnRetry.Height:0)+panel.Padding.Vertical;if(retry){btnRetry.Dock=DockStyle.None;btnRetry.Location=new Point(panel.ClientSize.Width-panel.Padding.Right-btnRetry.Width,panel.Padding.Top);}}finally{panel.ResumeLayout(true);}}
            int timeWidth=TextRenderer.MeasureText(graphics,lblInstructionsTime.Text,lblInstructionsTime.Font).Width+P(8);lblInstructionsTime.SetBounds(Math.Max(0,pnlInstructionsHeader.ClientSize.Width-timeWidth),0,timeWidth,P(30));lblInstructionsTime.TextAlign=ContentAlignment.MiddleRight;lblInstructionsTitle.Location=Point.Empty;EditorialDialogLayout.Wrap(lblInstructionsTitle,Math.Max(P(80),pnlInstructionsHeader.ClientSize.Width-timeWidth-P(12)));pnlInstructionsHeader.Height=Math.Max(lblInstructionsTitle.Height,lblInstructionsTime.Height)+P(8);
            foreach(var label in PackageControls(pnlCardsContainer).OfType<Label>().Where(l=>l.Dock==DockStyle.Top))EditorialDialogLayout.Wrap(label,Math.Max(P(80),label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal));
            int textHeight=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(txtInstructions.Text)?"—":txtInstructions.Text.TrimEnd('\r','\n'),txtInstructions.Font,new Size(Math.Max(P(80),txtInstructions.Width-P(8)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);if(txtInstructions.Height!=textHeight)txtInstructions.Height=textHeight;
            foreach(var grid in new[]{dgvSourceFiles,dgvPackageFiles}){grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;grid.ColumnHeadersHeight=P(42);grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;foreach(DataGridViewRow row in grid.Rows){int h=P(48);foreach(DataGridViewCell cell in row.Cells)if(cell.Visible){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";h=Math.Max(h,TextRenderer.MeasureText(graphics,cell.ToolTipText,grid.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}row.Height=Math.Max(row.MinimumHeight,Math.Clamp(h,P(48),P(96)));}grid.Height=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(4).Sum(r=>r.Height)+P(8);}
            if(tblFilePickers.ColumnStyles.Count!=2){tblFilePickers.ColumnStyles.Clear();tblFilePickers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,P(220)));tblFilePickers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));}else{tblFilePickers.ColumnStyles[0].SizeType=SizeType.Absolute;tblFilePickers.ColumnStyles[0].Width=P(220);tblFilePickers.ColumnStyles[1].SizeType=SizeType.Percent;tblFilePickers.ColumnStyles[1].Width=100;}while(tblFilePickers.RowStyles.Count<2)tblFilePickers.RowStyles.Add(new RowStyle(SizeType.Absolute));int pickerRow=0;
            foreach(var label in new[]{lblManuscriptLabel,lblResponseLabel}){label.AutoSize=false;label.TextAlign=ContentAlignment.MiddleLeft;int height=TextRenderer.MeasureText(graphics,label.Text,label.Font,new Size(P(210),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+label.Margin.Vertical;var row=tblFilePickers.RowStyles[pickerRow++];row.SizeType=SizeType.Absolute;row.Height=Math.Max(P(60),height);}
            foreach(var tuple in new[]{(pnlManuscriptPicker,btnBrowseManuscript,_manuscriptFrame),(pnlResponsePicker,btnBrowseResponse,_responseFrame)}){var(panel,button,frame)=tuple;button.Dock=DockStyle.None;button.SetBounds(Math.Max(0,panel.ClientSize.Width-button.Width),P(6),button.Width,P(40));frame.SetBounds(0,0,Math.Max(P(80),button.Left-P(8)),P(52));}
        }
        finally{_fittingPackage=false;}
    }
}
