namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkspaceRowDensity
{
    internal static void BindTitles(DataGridView grid,string column,Func<DataGridViewRow,string?> title)
        => BindRows(grid, row => TitleHeight(grid, row, column, title(row)));

    internal static void BindRows(DataGridView grid, Func<DataGridViewRow, int> measure)
    {
        bool resizing=false,scheduled=false;
        void Resize()
        {
            if(resizing||grid.IsDisposed||!grid.IsHandleCreated)return;
            resizing=true;
            try
            {
                foreach(DataGridViewRow row in grid.Rows)
                {
                    try
                    {
                        int height=measure(row);
                        if(row.Height!=height)row.Height=height;
                    }
                    catch (InvalidOperationException)
                    {
                        // Grid is resizing auto-filled columns; defer row resizing to next pump
                        Schedule();
                        break;
                    }
                }
            }
            finally{resizing=false;}
        }
        void Schedule()
        {
            if(scheduled||grid.IsDisposed||!grid.IsHandleCreated)return;scheduled=true;
            try { grid.BeginInvoke((Action)(()=>{scheduled=false;if(!grid.IsDisposed && grid.IsHandleCreated)Resize();})); }
            catch (InvalidOperationException) { scheduled=false; }
        }
        grid.ColumnWidthChanged+=(_,_)=>Schedule();grid.DataBindingComplete+=(_,_)=>Schedule();grid.SizeChanged+=(_,_)=>Schedule();
        grid.RowsAdded+=(_,_)=>Schedule();grid.CellValueChanged+=(_,_)=>Schedule();
        grid.HandleCreated+=(_,_)=>Schedule();grid.HandleDestroyed+=(_,_)=>scheduled=false;
        grid.FontChanged+=(_,_)=>Schedule();grid.DpiChangedAfterParent+=(_,_)=>Schedule();
    }
    internal static int TitleHeight(DataGridView grid, DataGridViewRow row, string column, string? title)
    {
        int Px(int value)=>(int)Math.Round(value*grid.DeviceDpi/96.0);
        int available=Math.Max(1,grid.Columns[column].Width-Px(20));
        using var graphics=grid.CreateGraphics();
        var flags=TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl;
        int line=TextRenderer.MeasureText(graphics,"Ag",UITheme.FontBody,new Size(available,int.MaxValue),flags).Height;
        int text=TextRenderer.MeasureText(graphics,title??"",UITheme.FontBody,new Size(available,int.MaxValue),flags).Height;
        int height=Math.Min(line*4,Math.Max(line,text))+TextRenderer.MeasureText(graphics,"JST",UITheme.FontSmall).Height+Px(16);
        row.MinimumHeight=Px(52);
        return Math.Clamp(height,Px(56),Px(120));
    }

    internal static void FitReviewRow(DataGridView grid,DataGridViewRow row)
    {
        int Px(int n)=>(int)Math.Round(n*grid.DeviceDpi/96.0);
        using var graphics=grid.CreateGraphics();
        int height=Px(42);
        foreach(DataGridViewCell cell in row.Cells)
        {
            if(!cell.Visible)continue;
            string value=cell.Value?.ToString()??"";
            int measured=TextRenderer.MeasureText(graphics,value,UITheme.FontBody,new Size(Math.Max(1,cell.OwningColumn!.Width-Px(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+Px(12);
            height=Math.Max(height,Math.Min(measured,Px(100)));
        }
        row.MinimumHeight=Px(42);row.Height=height;
    }
}
