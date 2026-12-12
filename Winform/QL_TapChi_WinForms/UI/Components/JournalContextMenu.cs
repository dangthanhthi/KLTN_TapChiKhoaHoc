using System.ComponentModel;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

public class JournalContextMenu : ContextMenuStrip
{
    private static readonly Font MenuFont = new("Segoe UI",13F);
    private static readonly Font PrimaryFont = new("Segoe UI",13F,FontStyle.Bold);
    public JournalContextMenu() { }
    public JournalContextMenu(IContainer container) : base(container) { }

    protected override void OnOpening(CancelEventArgs e)
    {
        foreach(var item in Items.Cast<ToolStripItem>().Where(i=>RefreshActionPresentation.IsRefresh(i.Text)).ToArray())
        {Items.Remove(item);item.Dispose();}
        if(!Items.Cast<ToolStripItem>().Any(i=>i.Available && i is not ToolStripSeparator))e.Cancel=true;
        Renderer = new MenuRenderer();
        Normalize(this);
        var primary = Items.OfType<ToolStripMenuItem>().FirstOrDefault(i => i.Available && i.Enabled);
        if(primary != null) primary.Font = PrimaryFont;
        base.OnOpening(e);
    }

    private void Normalize(ToolStrip menu)
    {
        menu.BackColor=Color.White;menu.ForeColor=Color.Black;menu.Font=MenuFont;
        CollapseSeparators(menu);
        menu.Renderer=Renderer;
        foreach(ToolStripItem item in menu.Items)
        {
            item.Font=MenuFont;
            string caption=(item.Text??"").Replace("&","").Trim();
            item.ForeColor = caption.StartsWith("Khóa tài khoản") || caption.StartsWith("Lock account") || caption.StartsWith("Xóa ") || caption.StartsWith("Delete ") || caption.StartsWith("Từ chối") || caption.StartsWith("Reject ") ? Color.FromArgb(185,28,28) : Color.Black;
            if(item is ToolStripMenuItem child)
            {
                item.Padding=new Padding(8,5,8,5);
                Normalize(child.DropDown);
            }
        }
    }
    private static void CollapseSeparators(ToolStrip menu)
    {
        ToolStripSeparator? pending=null;bool hasItem=false;
        foreach(ToolStripItem item in menu.Items)
        {
            if(item is ToolStripSeparator separator)
            {
                separator.Available=false;
                if(hasItem && pending==null)pending=separator;
            }
            else if(item.Available)
            {
                if(pending!=null){pending.Available=true;pending=null;}
                hasItem=true;
            }
        }
    }
    private sealed class MenuRenderer : ToolStripProfessionalRenderer
    {
        internal MenuRenderer() : base(new MenuColors()) { RoundedEdges=false; }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor=e.Item.Enabled?e.Item.ForeColor:Color.FromArgb(100,116,139);
            base.OnRenderItemText(e);
        }
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using var line=new Pen(Color.FromArgb(203,213,225));
            e.Graphics.DrawLine(line,4,e.Item.Height/2,e.Item.Width-4,e.Item.Height/2);
        }
    }
    private sealed class MenuColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground=>Color.White;
        public override Color ImageMarginGradientBegin=>Color.White;
        public override Color ImageMarginGradientMiddle=>Color.White;
        public override Color ImageMarginGradientEnd=>Color.White;
        public override Color MenuItemSelected=>UITheme.Sky100;
        public override Color MenuItemSelectedGradientBegin=>UITheme.Sky100;
        public override Color MenuItemSelectedGradientEnd=>UITheme.Sky100;
        public override Color MenuItemBorder=>UITheme.BorderColorStrong;
        public override Color MenuBorder=>Color.FromArgb(203,213,225);
    }
}
