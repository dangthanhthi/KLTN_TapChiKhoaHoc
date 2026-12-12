namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkflowActionLayout
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<FlowLayoutPanel,Reflow> Reflows=new();
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Panel,RowLayoutState> Rows=new();
    private sealed class RowLayoutState { internal bool Running; }

    internal static void Header(Panel row,FlowLayoutPanel badges,FlowLayoutPanel actions)
        => Watch(row,actions,()=>ArrangeHeader(row,badges,actions));

    private static void ArrangeHeader(Panel row,FlowLayoutPanel badges,FlowLayoutPanel actions)
    {
        int P(int n)=>EditorialDialogLayout.Px(row,n);
        int available=Math.Max(1,row.ClientSize.Width-row.Padding.Horizontal);
        Prepare(actions);
        foreach(var b in actions.Controls.OfType<Button>().Where(b=>b.Enabled&&b.BackColor==Color.White&&!ButtonPalette.IsDismiss(b.Text)))b.ForeColor=ButtonPalette.Primary;
        int desired=actions.Controls.Cast<Control>().Where(c=>c.Visible).Sum(c=>c.Width+c.Margin.Horizontal)+P(2);
        bool stacked=desired>0&&available-desired<P(400);
        int badgeWidth=stacked?available:Math.Max(1,available-desired-P(12));
        badges.Dock=DockStyle.None;badges.AutoSize=false;badges.WrapContents=true;
        badges.SetBounds(row.Padding.Left,row.Padding.Top,badgeWidth,badges.GetPreferredSize(new Size(badgeWidth,0)).Height);
        badges.PerformLayout();
        badges.Height=badges.Controls.Cast<Control>().Where(c=>c.Visible).Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(0).Max();
        int actionWidth=Math.Min(available,desired);
        actions.SetBounds(row.ClientSize.Width-row.Padding.Right-actionWidth,stacked?badges.Bottom+P(8):row.Padding.Top,actionWidth,actions.GetPreferredSize(new Size(actionWidth,0)).Height);
        actions.PerformLayout();
        UI.Components.RightAlignedFlowLayoutPanel.AlignRows(actions);
        actions.Height=Math.Max(actions.GetPreferredSize(new Size(actionWidth,0)).Height,
            actions.Controls.Cast<Control>().Where(c=>c.Visible).Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(0).Max());
        row.Height=Math.Max(badges.Bottom,actions.Bottom)+row.Padding.Bottom+P(4);
    }

    internal static void Footer(Panel footer,FlowLayoutPanel actions)
        => Watch(footer,actions,()=>ArrangeFooter(footer,actions));

    // Keep the existing hint and action groups in their footer. Only stack when needed.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Label,object> HintObservers=new();
    internal static void Footer(Panel footer,FlowLayoutPanel actions,Label hint,bool hasSource=true)
    {
        if(!HintObservers.TryGetValue(hint,out _))
        {
            HintObservers.Add(hint,new object());
            hint.TextChanged+=(_,_)=>{if(Reflows.TryGetValue(actions,out var flow))flow.Run();};
            hint.FontChanged+=(_,_)=>{if(Reflows.TryGetValue(actions,out var flow))flow.Run();};
        }
        Watch(footer,actions,()=>
        {
            int P(int n)=>EditorialDialogLayout.Px(footer,n);
            footer.SuspendLayout();
            try
            {
            footer.AutoSize=false;
            hint.AutoSize=false;hint.Dock=DockStyle.None;hint.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            ArrangeFooter(footer,actions,false);
            hint.UseMnemonic=false;
            hint.Visible=hasSource&&!string.IsNullOrWhiteSpace(hint.Text);
            if(!hint.Visible){footer.Height=actions.Bottom+footer.Padding.Bottom;return;}
            int available=Math.Max(1,footer.ClientSize.Width-footer.Padding.Horizontal);
            bool stacked=available-actions.Width-P(12)<P(300);
            int width=stacked?available:Math.Max(1,available-actions.Width-P(12));
            int height=Math.Max(hint.GetPreferredSize(new Size(width,0)).Height,
                TextRenderer.MeasureText(hint.Text,hint.Font,new Size(Math.Max(1,width-hint.Padding.Horizontal),int.MaxValue),
                TextFormatFlags.WordBreak|TextFormatFlags.TextBoxControl|TextFormatFlags.NoPrefix).Height+hint.Padding.Vertical)+P(4);
            hint.SetBounds(footer.Padding.Left,footer.Padding.Top,width,height);
            if(stacked)actions.Top=hint.Bottom+P(8);
            footer.Height=Math.Max(hint.Bottom,actions.Bottom)+footer.Padding.Bottom;
            }
            finally{footer.ResumeLayout(false);}
        });
    }

    internal static void Footer(Panel footer,FlowLayoutPanel actions,FlowLayoutPanel leading)
    {
        void Arrange()
        {
            int P(int n)=>EditorialDialogLayout.Px(footer,n);
            Prepare(leading);Prepare(actions);
            int available=Math.Max(1,footer.ClientSize.Width-footer.Padding.Horizontal);
            int Desired(FlowLayoutPanel flow)=>flow.Controls.Cast<Control>().Where(c=>c.Visible).Sum(c=>c.Width+c.Margin.Horizontal);
            int left=Desired(leading),right=Desired(actions);
            bool stacked=left>0&&right>0&&left+right+P(12)>available;
            void Fit(FlowLayoutPanel flow,int x,int y,int desired)
            {
                int width=Math.Min(available,desired);
                flow.SetBounds(x,y,width,desired==0?0:flow.GetPreferredSize(new Size(width,0)).Height);flow.PerformLayout();
                if(ReferenceEquals(flow,actions))UI.Components.RightAlignedFlowLayoutPanel.AlignRows(flow);
                flow.Height=desired==0?0:Math.Max(flow.GetPreferredSize(new Size(width,0)).Height,
                    flow.Controls.Cast<Control>().Where(c=>c.Visible).Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(0).Max());
            }
            Fit(leading,footer.Padding.Left,footer.Padding.Top,left);
            Fit(actions,footer.ClientSize.Width-footer.Padding.Right-Math.Min(available,right),stacked?leading.Bottom+P(4):footer.Padding.Top,right);
            footer.Height=Math.Max(leading.Bottom,actions.Bottom)+footer.Padding.Bottom;
        }
        Watch(footer,actions,Arrange);
        Watch(footer,leading,Arrange);
    }

    private static void ArrangeFooter(Panel footer,FlowLayoutPanel actions,bool sizeFooter=true)
    {
        int P(int n)=>EditorialDialogLayout.Px(footer,n);
        Prepare(actions);
        int available=Math.Max(1,footer.ClientSize.Width-footer.Padding.Horizontal);
        int desired=actions.Controls.Cast<Control>().Where(c=>c.Visible).Sum(c=>c.Width+c.Margin.Horizontal)+P(2);
        int width=Math.Min(available,desired);
        actions.SetBounds(footer.ClientSize.Width-footer.Padding.Right-width,footer.Padding.Top,width,actions.GetPreferredSize(new Size(width,0)).Height);
        actions.PerformLayout();
        UI.Components.RightAlignedFlowLayoutPanel.AlignRows(actions);
        actions.Height=Math.Max(actions.GetPreferredSize(new Size(width,0)).Height,
            actions.Controls.Cast<Control>().Where(c=>c.Visible).Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(P(40)).Max());
        if(sizeFooter)footer.Height=actions.Bottom+footer.Padding.Bottom;
    }

    private static void Watch(Panel row,FlowLayoutPanel actions,Action arrange)
    {
        var reflow=Reflows.GetValue(actions,flow=>new Reflow(row,flow));
        reflow.Arrange=arrange;
        reflow.Run();
    }

    // Captions and available actions can change after binding or switching language.
    // Observe the existing controls so their geometry stays current without moving them
    // or changing their access state. The guard also absorbs layout events from Prepare.
    private sealed class Reflow
    {
        private readonly Panel row;
        private readonly FlowLayoutPanel actions;
        private readonly HashSet<Control> observed=new();
        private bool running;
        internal Action? Arrange;

        internal Reflow(Panel row,FlowLayoutPanel actions)
        {
            this.row=row;this.actions=actions;
            foreach(Control control in actions.Controls)Observe(control);
            actions.ControlAdded+=(_,e)=>{if(e.Control!=null)Observe(e.Control);Run();};
            actions.ControlRemoved+=(_,e)=>{if(e.Control!=null)Forget(e.Control);Run();};
            actions.Layout+=(_,_)=>Run();
            row.ClientSizeChanged+=(_,_)=>Run();
            actions.DpiChangedAfterParent+=(_,_)=>Run();
        }

        private void Changed(object? sender,EventArgs e)=>Run();
        private void Observe(Control control)
        {
            if(!observed.Add(control))return;
            control.TextChanged+=Changed;
            control.FontChanged+=Changed;
            control.VisibleChanged+=Changed;
        }
        private void Forget(Control control)
        {
            if(!observed.Remove(control))return;
            control.TextChanged-=Changed;
            control.FontChanged-=Changed;
            control.VisibleChanged-=Changed;
        }
        internal void Run()
        {
            if(running||row.IsDisposed||actions.IsDisposed||Arrange==null)return;
            var state=Rows.GetValue(row,_=>new RowLayoutState());
            if(state.Running)return;
            state.Running=true;
            running=true;
            var before=row.Size;
            try{Arrange();if(row.Size!=before)WorkflowDockLayout.Request(row.FindForm());}
            finally{running=false;state.Running=false;}
        }
    }

    private static void Prepare(FlowLayoutPanel actions)
    {
        int P(int n)=>EditorialDialogLayout.Px(actions,n);
        actions.AutoSize=false;actions.Dock=DockStyle.None;actions.Padding=Padding.Empty;
        actions.FlowDirection=FlowDirection.LeftToRight;actions.WrapContents=true;
        foreach(var button in actions.Controls.OfType<Button>())
        {
            if(button is UI.Components.ActionButton action)action.UseConfiguredColors=true;
            if(button is UI.Components.ModernButton modern)modern.UseConfiguredColors=true;
            if(!button.Font.Bold||button.Font.SizeInPoints!=11F)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
            button.AutoSize=false;button.Height=P(40);
            button.Width=TextRenderer.MeasureText(button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+button.Padding.Horizontal+P(24);
            button.Margin=new Padding(0,0,P(8),P(8));
        }
    }
}
