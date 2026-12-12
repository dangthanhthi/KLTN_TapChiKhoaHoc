namespace QL_TapChi_WinForms.UI.Styles;
internal static class WorkflowFileActionsLayout
{
 internal static void Configure(FlowLayoutPanel flow,bool sizeRow=true)
 {
  if(flow.Parent is not Panel row)return;
  bool arranging=false;
  void Arrange()
  {
   if(arranging||flow.IsDisposed)return;arranging=true;
   try
   {
    int width=flow.Padding.Horizontal,height=0;
    int P(int n)=>EditorialDialogLayout.Px(flow,n);
    foreach(Control button in flow.Controls)
    {
     var text=TextRenderer.MeasureText(button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
     button.AutoSize=false;button.Margin=new Padding(0,0,P(8),0);
     button.Size=new Size(Math.Max(70,text.Width+button.Padding.Horizontal+24),Math.Max(button.Height,Math.Max(32*flow.DeviceDpi/96,text.Height+button.Padding.Vertical+12)));
     width+=button.Width+button.Margin.Horizontal;height=Math.Max(height,button.Height+button.Margin.Vertical);
    }
    flow.AutoSize=false;flow.WrapContents=true;flow.Dock=sizeRow?DockStyle.Right:DockStyle.Top;flow.Width=Math.Min(width,Math.Max(1,row.ClientSize.Width-row.Padding.Horizontal));
    flow.PerformLayout();height=flow.Controls.Cast<Control>().Where(c=>c.Visible).Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(height).Max();
    if(sizeRow){row.AutoSize=false;row.Height=height+row.Padding.Vertical+flow.Padding.Vertical;}
    else flow.Height=height+flow.Padding.Vertical;
   }
   finally{arranging=false;}
  }
  row.SizeChanged+=(_,_)=>Arrange();flow.Layout+=(_,_)=>Arrange();
  foreach(Control button in flow.Controls)button.TextChanged+=(_,_)=>Arrange();
  Arrange();
 }
}
