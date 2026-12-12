using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class RefreshActionPresentation
{
    private static readonly ConditionalWeakTable<Control,object> Applied=new();
    internal static bool IsRefresh(string? text)=>(text??"").Replace("&","").Trim() is
        "Làm mới" or "Tải lại" or "Làm mới danh sách" or "Refresh" or "Reload" or "Refresh List" or "Refresh list";
    internal static void Apply(Control root)
    {
        if(!Applied.TryGetValue(root,out _))
        {
            Applied.Add(root,new object());
            if(root is Button button)
            {
                void Hide(){if(IsRefresh(button.Text)){button.Visible=false;button.TabStop=false;}}
                button.TextChanged+=(_,_)=>Hide();button.VisibleChanged+=(_,_)=>{if(button.Visible)Hide();};Hide();
            }
            root.ControlAdded+=(_,e)=>{if(e.Control!=null)Apply(e.Control);};
        }
        foreach(Control child in root.Controls)Apply(child);
    }
}
