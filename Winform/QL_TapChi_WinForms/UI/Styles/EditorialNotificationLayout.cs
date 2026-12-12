using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Styles;

/// <summary>Sizes only explicitly registered editorial notifications.</summary>
internal static class EditorialNotificationLayout
{
    internal static void Attach(Form form, Button retry, params (Panel Panel, Label Message)[] notices)
    {
        foreach (var (panel, message) in notices)
        {
            bool styling = false;
            void PlainText()
            {
                if (styling || panel.IsDisposed || message.IsDisposed) return;
                styling = true;
                try { panel.BackColor = Color.White; message.BackColor = Color.White; message.ForeColor = Color.Black; }
                finally { styling = false; }
            }
            panel.BackColorChanged += (_, _) => PlainText();
            message.ForeColorChanged += (_, _) => PlainText();
            message.BackColorChanged += (_, _) => PlainText();
            PlainText();
        }
        bool arranging=false;
        void Arrange()
        {
            if(arranging||form.IsDisposed||form.Disposing)return;
            arranging=true;
            try
            {
                int P(int n)=>EditorialDialogLayout.Px(form,n);
                foreach(var (panel,message) in notices)
                {
                    if(panel.IsDisposed)continue;
                    panel.SuspendLayout();
                    try
                    {
                    panel.AutoSize=false;
                    bool hasRetry=retry.Parent==panel&&retry.Visible;
                    if(hasRetry)
                    {
                        retry.Dock=DockStyle.None;retry.AutoSize=false;
                        if(retry.Font.Name!="Segoe UI"||retry.Font.SizeInPoints!=11F||retry.Font.Style!=FontStyle.Bold)retry.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                        retry.Height=P(40);retry.Width=TextRenderer.MeasureText(retry.Text,retry.Font).Width+P(40);
                        retry.BackColor=Color.White;retry.ForeColor=Color.FromArgb(30,41,59);
                        retry.FlatStyle=FlatStyle.Flat;retry.FlatAppearance.BorderSize=1;retry.FlatAppearance.BorderColor=Color.FromArgb(203,213,225);
                        retry.FlatAppearance.MouseOverBackColor=Color.FromArgb(232,243,252);retry.FlatAppearance.MouseDownBackColor=Color.FromArgb(211,232,249);
                    }
                    int width=Math.Max(1,panel.ClientSize.Width-panel.Padding.Horizontal-(hasRetry?retry.Width+P(12):0));
                    message.Dock=DockStyle.None;message.AutoSize=false;message.MaximumSize=Size.Empty;
                    if(message.Font.Name!="Segoe UI"||message.Font.SizeInPoints!=11F||message.Font.Style!=FontStyle.Regular)message.Font=new Font("Segoe UI",11F);
                    message.TextAlign=ContentAlignment.MiddleLeft;
                    message.Location=new Point(panel.Padding.Left,panel.Padding.Top);
                    EditorialDialogLayout.Wrap(message,width);
                    panel.Height=Math.Max(message.Height,hasRetry?retry.Height:0)+panel.Padding.Vertical;
                    if(hasRetry){retry.Location=new Point(panel.ClientSize.Width-panel.Padding.Right-retry.Width,panel.Padding.Top);retry.BringToFront();}
                    }
                    finally { panel.ResumeLayout(true); }
                }
            }
            finally{arranging=false;}
        }
        foreach(var(panel,message) in notices){panel.SizeChanged+=(_,_)=>Arrange();panel.VisibleChanged+=(_,_)=>Arrange();message.TextChanged+=(_,_)=>Arrange();message.SizeChanged+=(_,_)=>Arrange();message.LocationChanged+=(_,_)=>Arrange();}
        retry.VisibleChanged+=(_,_)=>Arrange();retry.TextChanged+=(_,_)=>Arrange();
        form.Shown+=(_,_)=>Arrange();form.Resize+=(_,_)=>Arrange();form.DpiChanged+=(_,_)=>Arrange();
        Arrange();
    }
}
