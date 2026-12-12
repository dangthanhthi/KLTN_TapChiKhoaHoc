using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Components;

internal static class InlineFieldErrors
{
    sealed class Entry
    {
        internal readonly Label Label;
        internal Entry(Control field,Control anchor)
        {
            Label=new Label{Name=field.Name+"Validation",AutoSize=true,Dock=DockStyle.Top,
                Font=new Font("Segoe UI",11F),ForeColor=Color.FromArgb(190,35,35),BackColor=Color.Transparent,
                Padding=new Padding(0,4,0,6),Visible=false,UseMnemonic=false};
            var parent=anchor.Parent!;int index=parent.Controls.GetChildIndex(anchor);
            parent.Controls.Add(Label);parent.Controls.SetChildIndex(Label,index);
            int originalHeight=parent.Height;bool fitting=false;
            void FitParent()
            {
                if(fitting||parent.IsDisposed||parent.AutoSize||parent.Dock!=DockStyle.Top)return;
                fitting=true;
                try
                {
                    int content=parent.Controls.Cast<Control>().Where(c=>c.Visible&&c.Dock==DockStyle.Top).Sum(c=>c.Height)+parent.Padding.Vertical;
                    parent.Height=Math.Max(originalHeight,content);
                }
                finally{fitting=false;}
            }
            Label.VisibleChanged+=(_,_)=>FitParent();Label.SizeChanged+=(_,_)=>FitParent();
            field.TextChanged+=(_,_)=>{Label.Text="";Label.Visible=false;};
            if(field is CheckBox check)check.CheckedChanged+=(_,_)=>{Label.Text="";Label.Visible=false;};
            if(field is DateTimePicker date)date.ValueChanged+=(_,_)=>{Label.Text="";Label.Visible=false;};
            field.Disposed+=(_,_)=>Label.Dispose();
            parent.SizeChanged+=(_,_)=>Label.MaximumSize=new Size(Math.Max(100,parent.ClientSize.Width-parent.Padding.Horizontal),0);
        }
    }
    static readonly ConditionalWeakTable<Control,Entry> entries=new();
    static readonly ConditionalWeakTable<Form,object> owners=new();
    internal static bool Show(Form form,Control field,string message)
    {
        if(form.IsDisposed||!form.Visible||field.IsDisposed||field.Parent==null)return false;
        // Reveal the actual field before focusing; a validation on another tab must not become a popup.
        var pages=new List<TabPage>();
        for(Control? ancestor=field.Parent;ancestor!=null;ancestor=ancestor.Parent)if(ancestor is TabPage page)pages.Add(page);
        foreach(var page in pages.AsEnumerable().Reverse())if(page.Parent is TabControl tabs)tabs.SelectedTab=page;
        Control anchor=field;
        if(anchor.Dock!=DockStyle.Top && field.Parent is Panel frame && frame.Dock==DockStyle.Top && field.Dock==DockStyle.Fill)anchor=frame;
        while(anchor.Dock!=DockStyle.Top && anchor.Parent is Control parent && parent is not Form && parent is not TabPage && parent is not ScrollableControl { AutoScroll:true })
            anchor=parent;
        if(!field.Visible||anchor.Parent==null||anchor.Dock!=DockStyle.Top)return false;
        if(string.IsNullOrWhiteSpace(field.Name))
            field.Name=form.GetType().GetFields(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public)
                .FirstOrDefault(info=>typeof(Control).IsAssignableFrom(info.FieldType)&&ReferenceEquals(info.GetValue(form),field))?.Name
                ?? "input"+System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(field);
        if(!owners.TryGetValue(form,out _))
        {
            owners.Add(form,new object());
            void Changed()=>Clear(form);
            QL_TapChi_WinForms.Services.LanguageService.OnLanguageChanged+=Changed;
            form.Disposed+=(_,_)=>QL_TapChi_WinForms.Services.LanguageService.OnLanguageChanged-=Changed;
        }
        var entry=entries.GetValue(field,f=>new Entry(f,anchor));
        entry.Label.MaximumSize=new Size(Math.Max(1,anchor.Parent.ClientSize.Width-anchor.Parent.Padding.Horizontal),0);
        entry.Label.Text=message;entry.Label.Visible=true;
        field.Focus();
        var caption=anchor.Parent.Controls.OfType<Label>().Where(label=>label!=entry.Label&&label.Visible&&label.Bottom<=anchor.Top)
            .OrderByDescending(label=>label.Bottom).FirstOrDefault();
        for(Control? ancestor=entry.Label.Parent;ancestor!=null;ancestor=ancestor.Parent)
            if(ancestor is ScrollableControl scroll&&scroll.AutoScroll)
            {
                scroll.ScrollControlIntoView(entry.Label);
                // Keep the caption, field and error together when they fit in the viewport.
                var top=scroll.PointToClient((caption??anchor).PointToScreen(Point.Empty)).Y;
                var bottom=scroll.PointToClient(entry.Label.PointToScreen(new Point(0,entry.Label.Height))).Y;
                if(top<0 && bottom-top<=scroll.ClientSize.Height)
                    scroll.AutoScrollPosition=new Point(Math.Max(0,-scroll.AutoScrollPosition.X),Math.Max(0,-scroll.AutoScrollPosition.Y+top));
            }
        return true;
    }
    internal static bool TryShow(Form form,string message)
    {
        string? name=null;
        // Exact field association; never attach an API/source/permission error to an unrelated input.
        if(form.GetType().Name=="FrmSoDuyetBaiBao" && (message.Contains("nhận xét/lý do đề xuất")||message.Contains("recommendation reason")))name="txtProposalNotes";
        bool lengthError=message.Contains("ký tự",StringComparison.OrdinalIgnoreCase)||message.Contains("characters",StringComparison.OrdinalIgnoreCase);
        if(lengthError)
        {
            string type=form.GetType().Name;string text=message.ToLowerInvariant();
            if(type=="FrmDuyetSoDuyetBaiBao"&&(text.Contains("lý do quyết định")||text.Contains("decision reason")))name="txtDecisionReason";
            if(type=="FrmTheoDoiPhanBien"&&(text.Contains("lý do")||text.Contains("reason")))name="txtActionReason";
            if(type=="FrmKiemTraBanSua"&&(text.Contains("nhận xét đối chiếu")||text.Contains("findings")))name="txtFindings";
            if(type=="FrmToTrinhBanSua"&&(text.Contains("tổng hợp")||text.Contains("summary")))name="txtProposalSummary";
            if(type=="FrmQuyetDinhBanSua")
            {
                if(text.Contains("ý kiến nội bộ")||text.Contains("căn cứ nội bộ")||text.Contains("internal basis"))name="txtInternalReason";
                else if(text.Contains("gửi tác giả")||text.Contains("notification letter"))name="txtAuthorNotice";
                else if(text.Contains("chỉ đạo tái phản biện")||text.Contains("re-review instructions")||text.Contains("re-review scope"))name="txtRereviewInstructions";
            }
            if(type=="FrmPhanCongTaiPhanBien"&&(text.Contains("lý do")||text.Contains("reason")))name="txtReason";
        }
        if(name==null)return false;
        var field=form.Controls.Find(name,true).FirstOrDefault();
        return field!=null&&Show(form,field,message);
    }
    internal static void Clear(Form form)
    {
        foreach(var field in All(form))if(entries.TryGetValue(field,out var entry)){entry.Label.Text="";entry.Label.Visible=false;}
    }
    static IEnumerable<Control> All(Control p){foreach(Control c in p.Controls){yield return c;foreach(var d in All(c))yield return d;}}
}
