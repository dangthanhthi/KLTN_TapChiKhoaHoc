using System.Runtime.CompilerServices;
namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkflowWindowLayout
{
    private static readonly ConditionalWeakTable<Form,object> Applied=new();
    internal static void Attach(Form form)
    {
        if(Applied.TryGetValue(form,out _))return;Applied.Add(form,new object());
        form.Load+=(_,_)=>Fit(form,Screen.FromControl(form.Owner??form).WorkingArea,true);
        form.DpiChanged+=(_,_)=>Fit(form,Screen.FromControl(form.Owner??form).WorkingArea,false);
    }
    internal static void Fit(Form form,Rectangle area,bool opening)
    {
        if(form.IsDisposed||form.WindowState!=FormWindowState.Normal)return;
        int P(int n)=>EditorialDialogLayout.Px(form,n);
        int margin=Math.Min(P(16),Math.Max(0,Math.Min(area.Width,area.Height)/20));
        var room=new Size(Math.Max(1,area.Width-margin*2),Math.Max(1,area.Height-margin*2));
        form.MinimumSize=new Size(Math.Min(form.MinimumSize.Width,room.Width),Math.Min(form.MinimumSize.Height,room.Height));
        int width=Math.Min(room.Width,opening?Math.Max(form.Width,Math.Max(P(1100),(int)(area.Width*.90))):form.Width);
        // Open tall enough that decision options and required fields are visible without scrolling on common screens.
        int height=Math.Min(room.Height,opening?Math.Max(form.Height,Math.Max(P(720),(int)(area.Height*.92))):form.Height);
        form.Size=new Size(width,height);
        form.Location=opening
            ?new Point(area.Left+Math.Max(margin,(area.Width-form.Width)/2),area.Top+Math.Max(margin,(area.Height-form.Height)/2))
            :new Point(Math.Clamp(form.Left,area.Left+margin,Math.Max(area.Left+margin,area.Right-margin-form.Width)),Math.Clamp(form.Top,area.Top+margin,Math.Max(area.Top+margin,area.Bottom-margin-form.Height)));
    }
}
