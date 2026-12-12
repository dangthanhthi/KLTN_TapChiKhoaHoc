using System.Runtime.CompilerServices;
namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkflowDockLayout
{
    private static readonly ConditionalWeakTable<Form,State> Forms=new();
    internal static void Request(Form? form)
    {
        if(form==null||form.IsDisposed||!form.IsHandleCreated)return;
        Forms.GetValue(form,f=>new State(f)).Queue();
    }
    private sealed class State
    {
        readonly Form form;
        internal State(Form form)
        {
            this.form=form;form.Layout+=(_,_)=>Queue();
            foreach(var tabs in Children(form).OfType<TabControl>()){tabs.SelectedIndexChanged+=(_,_)=>Queue();tabs.SizeChanged+=(_,_)=>Queue();}
        }
        static IEnumerable<Control> Children(Control root){foreach(Control child in root.Controls){yield return child;foreach(var nested in Children(child))yield return nested;}}
        static void LayoutTree(Control root){root.PerformLayout();foreach(Control child in root.Controls)if(child.Visible)LayoutTree(child);root.PerformLayout();}
        bool queued,running;
        internal void Queue()
        {
            if(queued||running||form.IsDisposed||!form.IsHandleCreated)return;queued=true;
            form.BeginInvoke(new Action(()=>
            {
                queued=false;if(form.IsDisposed)return;running=true;
                try{LayoutTree(form);LayoutTree(form);}
                finally{running=false;}
            }));
        }
    }
}
