using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

internal sealed class DossierSummaryView : Panel
{
    private bool arranging;
    internal DossierSummaryView()
    {
        Dock=DockStyle.Top;AutoSize=false;
        BackColor=Color.White;Margin=Padding.Empty;Padding=Padding.Empty;
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || UiDesignMode.IsActive)
        {
            Present(
                new (string Label, string? Value)[] { ("Mã bài báo", "HUIT-2026-001"), ("Trạng thái", "Đang phản biện"), ("Chuyên ngành", "Khoa học & Công nghệ") },
                new (string Heading, string? Text)[] { ("Tóm tắt", "Nội dung tóm tắt mẫu hiển thị trong Visual Studio 2022 Designer.") }
            );
        }
    }
    internal void Present(IEnumerable<(string Label,string? Value)> fields,IEnumerable<(string Heading,string? Text)> sections)
    {
        SuspendLayout();
        try
        {
            foreach(var c in Controls.Cast<Control>().ToArray())c.Dispose();
            Controls.Clear();
            int P(int n)=>EditorialDialogLayout.Px(this,n);
            void Add(Control c){c.Dock=DockStyle.None;c.Margin=new Padding(0,0,0,P(12));c.SizeChanged+=(_,_)=>ArrangeRows();Controls.Add(c);}
            var table=new TableLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=2,BackColor=Color.White};
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,P(170)));table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach(var (label,value) in fields)
            {
                int row=table.RowCount++;
                table.Controls.Add(new Label{Text=label,Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=Color.Black},0,row);
                table.Controls.Add(new Label{Text=string.IsNullOrWhiteSpace(value)?"—":value,Font=new Font("Segoe UI",11),ForeColor=Color.Black},1,row);
            }
            MetadataTableLayout.Configure(table);Add(table);
            foreach(var (heading,text) in sections)
            {
                if(string.IsNullOrWhiteSpace(text))continue;
                var panel=new Panel{AutoSize=false,Padding=new Padding(P(12)),BackColor=Color.White};
                var title=new Label{Text=heading,Dock=DockStyle.Top,AutoSize=true,Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=Color.Black,UseMnemonic=false,Padding=new Padding(0,0,0,P(8))};
                var body=new TextBox{Text=text,Dock=DockStyle.Top,AutoSize=false,Multiline=true,ReadOnly=true,WordWrap=true,ScrollBars=ScrollBars.None,BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",11),ForeColor=Color.Black,BackColor=Color.White};
                bool fitting=false;
                void Fit()
                {
                    if(fitting||panel.IsDisposed)return;fitting=true;
                    try
                    {
                        int width=Math.Max(P(50),panel.ClientSize.Width-panel.Padding.Horizontal);
                        title.Dock=body.Dock=DockStyle.None;title.AutoSize=false;title.MaximumSize=Size.Empty;
                        int titleHeight=TextRenderer.MeasureText(title.Text,title.Font,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height;
                        title.SetBounds(panel.Padding.Left,panel.Padding.Top,width,titleHeight+P(8));
                        int height=TextRenderer.MeasureText(body.Text,body.Font,new Size(Math.Max(1,width-P(4)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl).Height+P(12);
                        body.SetBounds(panel.Padding.Left,title.Bottom,width,height);
                        panel.Height=body.Bottom+panel.Padding.Bottom;
                    }
                    finally{fitting=false;}
                }
                body.SizeChanged+=(_,_)=>Fit();body.TextChanged+=(_,_)=>Fit();panel.SizeChanged+=(_,_)=>Fit();
                panel.Controls.Add(body);panel.Controls.Add(title);
                panel.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,Math.Max(0,panel.Width-1),Math.Max(0,panel.Height-1));};
                Add(panel);Fit();
            }
        }
        finally{ResumeLayout(true);}
    }
    protected override void OnLayout(LayoutEventArgs e){base.OnLayout(e);ArrangeRows();}
    private void ArrangeRows()
    {
        if(arranging||IsDisposed)return;arranging=true;
        try
        {
            int width=Math.Max(1,ClientSize.Width-Padding.Horizontal),y=Padding.Top;
            foreach(Control c in Controls)
            {
                c.Width=width;
                if(c is TableLayoutPanel table)
                {
                    table.MinimumSize=new Size(width,0);
                    table.MaximumSize=new Size(width,0);
                    table.PerformLayout();
                    table.Height=table.GetPreferredSize(new Size(width,0)).Height;
                }
                c.SetBounds(Padding.Left,y,width,c.Height);y=c.Bottom+c.Margin.Bottom;
            }
            Height=y+Padding.Bottom;
        }
        finally{arranging=false;}
    }
}
