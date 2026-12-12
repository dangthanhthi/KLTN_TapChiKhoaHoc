using System.Runtime.CompilerServices;
namespace QL_TapChi_WinForms.UI.Styles;

internal static class MetadataTableLayout
{
    private static readonly ConditionalWeakTable<TableLayoutPanel,State> Tables=new();
    internal static void Configure(TableLayoutPanel table)=>Tables.GetValue(table,t=>new State(t)).Configure();
    private sealed class State
    {
        readonly TableLayoutPanel table;
        readonly ConditionalWeakTable<Label,object> labels=new();
        bool fitting;
        internal State(TableLayoutPanel table)
        {
            this.table=table;
            table.SizeChanged+=(_,_)=>Fit();table.Layout+=(_,_)=>Fit();table.DpiChangedAfterParent+=(_,_)=>Fit();
        }
        internal void Configure()
        {
            table.AutoSize=true;table.AutoSizeMode=AutoSizeMode.GrowAndShrink;
            table.MinimumSize=table.MaximumSize=Size.Empty;
            foreach(var label in table.Controls.OfType<Label>())
            {
                label.AutoSize=false;label.AutoEllipsis=false;label.Dock=DockStyle.Fill;
                label.TextAlign=ContentAlignment.MiddleLeft;label.MaximumSize=label.MinimumSize=Size.Empty;
                label.Margin=new Padding(0,EditorialDialogLayout.Px(table,4),EditorialDialogLayout.Px(table,12),EditorialDialogLayout.Px(table,4));
                label.UseMnemonic=false;
                if(labels.TryGetValue(label,out _))continue;
                labels.Add(label,new object());label.TextChanged+=(_,_)=>Fit();label.FontChanged+=(_,_)=>Fit();
            }
            Fit();
        }
        private void Fit()
        {
            if(fitting||table.IsDisposed)return;fitting=true;
            try
            {
                int rows=table.Controls.Cast<Control>().Select(c=>table.GetRow(c)+table.GetRowSpan(c)).DefaultIfEmpty(0).Max();
                table.RowCount=rows;
                var widths=table.GetColumnWidths();
                while(table.RowStyles.Count<rows)table.RowStyles.Add(new RowStyle(SizeType.Absolute,1));
                for(int row=0;row<rows;row++)
                {
                    int height=1;
                    foreach(var label in table.Controls.OfType<Label>().Where(l=>table.GetRow(l)==row))
                    {
                        int column=table.GetColumn(label);
                        int width=column<widths.Length?widths[column]:table.ClientSize.Width;
                        width=Math.Max(1,width-label.Margin.Horizontal-label.Padding.Horizontal);
                        height=Math.Max(height,TextRenderer.MeasureText(string.IsNullOrEmpty(label.Text)?"Ag":label.Text,label.Font,
                            new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl).Height+label.Padding.Vertical+label.Margin.Vertical+EditorialDialogLayout.Px(table,2));
                    }
                    var style=table.RowStyles[row];style.SizeType=SizeType.Absolute;
                    if(Math.Abs(style.Height-height)>.5F)style.Height=height;
                }
            }
            finally{fitting=false;}
        }
    }
}
