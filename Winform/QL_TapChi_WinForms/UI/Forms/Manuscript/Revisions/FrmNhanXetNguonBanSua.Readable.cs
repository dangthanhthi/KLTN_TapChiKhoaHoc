using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmNhanXetNguonBanSua
{
    private bool _fittingComments;
    private void ConfigureReadableSourceComments()
    {
        BackColor=UITheme.AppBackground;MinimumSize=new Size(500,400);
        pnlHeader.AutoSize=false;pnlHeader.BackColor=Color.White;
        foreach(var label in new[]{lblDialogTitle,lblReviewerMeta,lblRecommendationBadge,lblAuthorHeader,lblConfidentialHeader})
        {label.Dock=DockStyle.None;label.AutoSize=false;label.UseMnemonic=false;label.Padding=Padding.Empty;label.ForeColor=UITheme.TextPrimary;}
        lblDialogTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblReviewerMeta.Font=new Font("Segoe UI",11F);
        lblRecommendationBadge.Font=new Font("Segoe UI",11F,FontStyle.Bold);lblRecommendationBadge.BackColor = System.Drawing.Color.Transparent;
        foreach(var label in new[]{lblAuthorHeader,lblConfidentialHeader})label.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);
        pnlContent.AutoScroll=true;tblComments.Dock=DockStyle.Top;tblComments.AutoSize=true;tblComments.AutoSizeMode=AutoSizeMode.GrowAndShrink;
        tblComments.RowStyles.Clear();tblComments.RowStyles.Add(new RowStyle(SizeType.AutoSize));tblComments.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        foreach(var panel in new[]{pnlAuthorSection,pnlConfidentialSection}){panel.Dock=DockStyle.Top;panel.BackColor=Color.White;panel.Margin=new Padding(0,0,0,12);}
        foreach(var box in new[]{txtAuthorComments,txtConfidentialComments}){box.Dock=DockStyle.None;box.BorderStyle=BorderStyle.None;box.ReadOnly=true;box.ScrollBars=ScrollBars.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;box.Font=new Font("Segoe UI",11F);}
        btnClose.Dock=DockStyle.None;btnClose.AutoSize=false;btnClose.Font=new Font("Segoe UI",11F,FontStyle.Bold);btnClose.BackColor=Color.White;btnClose.ForeColor=UITheme.TextPrimary;btnClose.FlatAppearance.BorderColor=UITheme.BorderColor;btnClose.FlatAppearance.MouseOverBackColor=Color.FromArgb(232,243,252);btnClose.FlatAppearance.MouseDownBackColor=Color.FromArgb(211,232,249);btnClose.DialogResult=DialogResult.Cancel;CancelButton=btnClose;
        Resize+=(_,_)=>FitReadableSourceComments();DpiChanged+=(_,_)=>FitReadableSourceComments();Shown+=(_,_)=>FitReadableSourceComments();
    }
    private void FitReadableSourceComments()
    {
        if(_fittingComments||IsDisposed||Disposing)return;_fittingComments=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);int edge=P(16),gap=P(8),top=P(14),width=Math.Max(P(100),ClientSize.Width-2*edge);
            foreach(var label in new[]{lblDialogTitle,lblReviewerMeta,lblRecommendationBadge}){label.Location=new Point(edge,top);EditorialDialogLayout.Wrap(label,width);top=label.Bottom+gap;}
            pnlHeader.Height=top+P(6);pnlContent.Padding=new Padding(edge);
            int cardWidth=tblComments.Width;
            foreach(var pair in new[]{(pnlAuthorSection,lblAuthorHeader,txtAuthorComments),(pnlConfidentialSection,lblConfidentialHeader,txtConfidentialComments)})
            {
                var(panel,label,box)=pair;cardWidth=Math.Max(P(100),panel.ClientSize.Width);label.Location=new Point(P(14),P(12));EditorialDialogLayout.Wrap(label,cardWidth-P(28));
                box.SetBounds(P(14),label.Bottom+gap,Math.Max(P(80),cardWidth-P(28)),box.Height);
                int h=TextRenderer.MeasureText(string.IsNullOrEmpty(box.Text)?"—":box.Text.TrimEnd('\r','\n'),box.Font,new Size(Math.Max(1,box.Width-P(8)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);
                box.Height=Math.Max(P(32),h);panel.Height=box.Bottom+P(14);
            }
            pnlFooter.Height=P(64);btnClose.SetBounds(ClientSize.Width-edge-P(110),P(12),P(110),P(40));
        }
        finally{_fittingComments=false;}
    }
}
