using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmCheBanBanInThu
{
    private bool _responsiveReady, _arranging;
    private static IEnumerable<Control> Children(Control p) { foreach(Control c in p.Controls){yield return c;foreach(var n in Children(c))yield return n;} }
    private void ConfigureResponsiveLayout()
    {
        foreach(var l in Children(this).OfType<Label>()) l.UseMnemonic=false;
        foreach(var p in Children(this).OfType<Panel>().Where(p=>p.Controls.Count>0&&p.Controls.Cast<Control>().All(c=>c.Dock is DockStyle.Left or DockStyle.Right))) {
            p.AutoSize=false;p.Height=p.Controls.Cast<Control>().Max(c=>c.GetPreferredSize(Size.Empty).Height+c.Margin.Vertical)+p.Padding.Vertical+8;
        }
        pnlHeader.AutoSize=false;flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;
        lblArticleCode.Dock=lblArticleTitle.Dock=flpHeaderBadges.Dock=DockStyle.None;flpHeaderBadges.AutoSize=false;
        pnlFooter.AutoSize=false;lblFooterHint.Dock=DockStyle.None;flpFooterButtons.Dock=DockStyle.None;flpFooterButtons.AutoSize=false;flpFooterButtons.WrapContents=false;
        colFileHash.Visible=false;
        colFileSize.Width=140;
        foreach(var button in new[]{btnUploadAndSend,btnUploadFooter,btnSendFooter,btnComplete,btnSavePdf,btnSendProof}){button.BackColor=Color.FromArgb(29,161,242);button.ForeColor=Color.White;}
        lblArticleTitle.TextChanged+=(_,_)=>ArrangeResponsiveLayout();lblFooterHint.TextChanged+=(_,_)=>ArrangeResponsiveLayout();
        Shown+=(_,_)=>ArrangeResponsiveLayout();DpiChanged+=(_,_)=>ArrangeResponsiveLayout();
        _responsiveReady=true;ArrangeResponsiveLayout();
    }
    private void ArrangeResponsiveLayout()
    {
        if(!_responsiveReady||_arranging||IsDisposed)return;_arranging=true;
        try {
            int Px(int n)=>EditorialDialogLayout.Px(this,n);
            int w=Math.Max(Px(400),pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);
            var buttons=flpHeaderButtons.Controls.Cast<Control>().Where(b=>b.Visible).ToArray();int bw=buttons.Sum(b=>b.Width+b.Margin.Horizontal),bh=buttons.Select(b=>b.Height+b.Margin.Vertical).DefaultIfEmpty(Px(40)).Max();
            flpHeaderButtons.SetBounds(pnlHeader.Padding.Left+w-bw,pnlHeader.Padding.Top,bw,bh);
            lblArticleCode.Location=new Point(pnlHeader.Padding.Left,pnlHeader.Padding.Top);EditorialDialogLayout.Wrap(lblArticleCode,Math.Max(Px(200),w-bw-Px(12)));
            lblArticleTitle.Location=new Point(pnlHeader.Padding.Left,Math.Max(lblArticleCode.Bottom,flpHeaderButtons.Bottom)+Px(6));EditorialDialogLayout.Wrap(lblArticleTitle,w);
            flpHeaderBadges.SetBounds(pnlHeader.Padding.Left,lblArticleTitle.Bottom+Px(6),w,flpHeaderBadges.Height);flpHeaderBadges.Height=flpHeaderBadges.GetPreferredSize(new Size(w,0)).Height;
            pnlHeader.Height=flpHeaderBadges.Bottom+pnlHeader.Padding.Bottom;
            WorkflowActionLayout.Footer(pnlFooter,flpFooterButtons,lblFooterHint,_snapshot!=null);
        }finally{_arranging=false;}
    }
}
