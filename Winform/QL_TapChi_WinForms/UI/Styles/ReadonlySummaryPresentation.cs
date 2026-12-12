namespace QL_TapChi_WinForms.UI.Styles;

internal static class ReadonlySummaryPresentation
{
    internal static Label Attach(TextBox source)
    {
        var parent=source.Parent!;int index=parent.Controls.GetChildIndex(source);
        var label=new Label{Name=string.IsNullOrEmpty(source.Name)?"readonlySummaryPresentation":source.Name+"Presentation",Dock=DockStyle.Top,AutoSize=false,UseMnemonic=false,
            TextAlign=ContentAlignment.MiddleLeft,Font=source.Font,ForeColor=UITheme.TextPrimary,BackColor=parent.BackColor,
            Padding=new Padding(0,EditorialDialogLayout.Px(source,6),0,EditorialDialogLayout.Px(source,6))};
        source.Visible=false;parent.Controls.Add(label);parent.Controls.SetChildIndex(label,index);
        bool fitting=false;
        void Fit()
        {
            if(fitting||label.IsDisposed)return;fitting=true;
            try
            {
                label.Text=source.Text;label.BackColor=parent.BackColor;
                int width=Math.Max(1,parent.ClientSize.Width-parent.Padding.Horizontal);
                EditorialDialogLayout.Wrap(label,width);
            }
            finally{fitting=false;}
        }
        source.TextChanged+=(_,_)=>Fit();source.FontChanged+=(_,_)=>{label.Font=source.Font;Fit();};parent.SizeChanged+=(_,_)=>Fit();parent.BackColorChanged+=(_,_)=>Fit();Fit();return label;
    }
}
