using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmGiaHanPhanBienDialog
{
    private Panel? _reasonFrame;
    private Panel? _extensionBody;
    private bool _arranging18;
    private readonly Label _extensionInputError=new(){Name="extensionInputValidation",ForeColor=Color.FromArgb(190,35,35),BackColor=Color.Transparent,Visible=false,Font=new Font("Segoe UI",11F),UseMnemonic=false};
    private Control? _extensionErrorField;
    private void ClearExtensionInputError(){_extensionInputError.Visible=false;_extensionErrorField=null;ArrangeDialog();}
    private void ShowExtensionInputError(Control field,string message)
    {
        _error=null;_extensionErrorField=field;_extensionInputError.Text=message;_extensionInputError.Visible=true;ArrangeDialog();
        _extensionBody!.ScrollControlIntoView(_extensionInputError);field.Focus();
    }
    private int ExtensionErrorBottom(Control field,int bottom,int width)
    {
        if(!_extensionInputError.Visible||_extensionErrorField!=field)return bottom;
        _extensionInputError.Location=new Point(P(20),bottom+P(4));EditorialDialogLayout.Wrap(_extensionInputError,width);
        return _extensionInputError.Bottom;
    }
    private void ConfigureDialogLayout()
    {
        foreach(var label in new[]{lblSub,lblArticleInfo,lblReviewerInfo,lblCurrentDeadline,lblDaysAdded,lblReason,lblQuickChoice,lblNewDeadline})label.Font=new Font("Segoe UI",11F,label.Font.Style);
        lblTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblTitle.ForeColor=UITheme.TextPrimary;
        txtReason.Font=dtpNewDeadline.Font=new Font("Segoe UI",11F);txtReason.BorderStyle=BorderStyle.None;txtReason.BackColor=Color.White;
        _reasonFrame=new Panel{Name="reasonFrame",BackColor=Color.White,Padding=new Padding(P(12),P(10),P(12),P(10))};
        _reasonFrame.Controls.Add(txtReason);txtReason.Dock=DockStyle.Fill;Controls.Add(_reasonFrame);
        _extensionBody=new Panel{Name="extensionBody",AutoScroll=true,BackColor=Color.FromArgb(243,248,253)};
        Controls.Add(_extensionBody);_extensionBody.Controls.Add(_extensionInputError);
        txtReason.TextChanged+=(_,_)=>{if(_extensionErrorField==txtReason)ClearExtensionInputError();};
        dtpNewDeadline.ValueChanged+=(_,_)=>{if(_extensionErrorField==dtpNewDeadline)ClearExtensionInputError();};
        _overdueGrid.CellValueChanged+=(_,_)=>{if(_extensionErrorField==_overdueGrid)ClearExtensionInputError();};
        _chooseAllOverdue.CheckedChanged+=(_,_)=>{if(_extensionErrorField==_overdueGrid)ClearExtensionInputError();};
        foreach(var control in new Control[]{pnlCard,_chooseAllOverdue,_overdueGrid,lblQuickChoice,pnlQuickButtons,lblNewDeadline,dtpNewDeadline,lblDaysAdded,lblReason,_reasonFrame})
        {control.Dock=DockStyle.None;control.Parent=_extensionBody;}
        _reasonFrame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,_reasonFrame.Width-1,_reasonFrame.Height-1);};
        pnlHeader.BackColor=Color.White;lblTitle.BackColor=lblSub.BackColor=Color.Transparent;
        pnlFooter.BackColor=Color.White;pnlFooter.BringToFront();
        MinimumSize=new Size(P(720),P(520));Size=new Size(P(840),P(760));
        UITheme.ApplySecondaryButton(btnCancel);
        EditorialDialogLayout.Watch(this,ArrangeDialog,840,760,lblTitle,lblSub,lblArticleInfo,lblReviewerInfo,lblCurrentDeadline,lblDaysAdded);
        ArrangeDialog();
    }
    private int P(int n)=>EditorialDialogLayout.Px(this,n);
    private void ArrangeDialog()
    {
        if(_arranging18||IsDisposed)return;_arranging18=true;
        try
        {
            using var graphics=CreateGraphics();
            foreach(var button in new[]{btnConfirm,btnCancel,btnPlus7,btnPlus15,btnPlus30,_reloadExtension,_retryExtension})
            {
                if(button.Font.SizeInPoints!=11F||!button.Font.Bold)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                button.AutoSize=false;button.Height=P(40);button.Padding=new Padding(P(14),0,P(14),0);
                button.Width=TextRenderer.MeasureText(graphics,button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+button.Padding.Horizontal+P(32);
                button.Margin=new Padding(0,0,P(8),P(8));button.UseConfiguredColors=true;
                bool primary=button==btnConfirm;button.NormalColor=primary?ButtonPalette.Primary:Color.White;button.BackColor=button.NormalColor;button.ForeColor=primary?Color.White:UITheme.TextPrimary;button.BorderColor=primary?button.NormalColor:UITheme.BorderColor;
                button.HoverColor=primary?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);
                button.PressedColor=primary?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);
            }
            pnlFooter.Height=P(64);btnConfirm.Dock=btnCancel.Dock=DockStyle.None;
            btnCancel.Location=new Point(ClientSize.Width-P(20)-btnCancel.Width,P(12));btnConfirm.Location=new Point(btnCancel.Left-P(8)-btnConfirm.Width,P(12));
            _reloadExtension.Location=new Point(P(20),P(12));_retryExtension.Location=new Point(P(20),P(12));
            int left=P(20),gap=P(10);
            EditorialDialogLayout.Header(pnlHeader,lblTitle,lblSub);
            if(_extensionBody==null)return;
            var scroll=_extensionBody.AutoScrollPosition;
            _extensionBody.AutoScrollPosition=Point.Empty;
            _extensionBody.SetBounds(0,pnlHeader.Bottom,ClientSize.Width,Math.Max(1,pnlFooter.Top-pnlHeader.Bottom));
            int width=Math.Max(1,_extensionBody.ClientSize.Width-left*2-SystemInformation.VerticalScrollBarWidth);
            pnlCard.SetBounds(left,gap,width,pnlCard.Height);EditorialDialogLayout.ArticleCard(pnlCard,lblArticleInfo,lblReviewerInfo,lblCurrentDeadline);
            _chooseAllOverdue.Location=new Point(left,pnlCard.Bottom+gap);
            _overdueGrid.SetBounds(left,_chooseAllOverdue.Bottom+P(5),width,P(40)+Math.Clamp(_overdueGrid.Rows.Count,1,3)*P(48)+P(4));
            FitExtensionColumnHeaders();
            if(!ManualGridColumnSizing.IsManual(_overdueGrid)&&_overdueGrid.Columns.Count==4)
                _overdueGrid.Columns["reviewer"].Width=Math.Max(P(220),_overdueGrid.ClientSize.Width-_overdueGrid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Name!="reviewer").Sum(c=>c.Width)-P(4));
            lblQuickChoice.Location=new Point(left,ExtensionErrorBottom(_overdueGrid,_overdueGrid.Bottom,width)+gap);EditorialDialogLayout.Wrap(lblQuickChoice,width);
            pnlQuickButtons.SetBounds(left,lblQuickChoice.Bottom+P(5),width,P(50));pnlQuickButtons.PerformLayout();
            pnlQuickButtons.Height=pnlQuickButtons.Controls.Cast<Control>().Select(c=>c.Bottom+c.Margin.Bottom).DefaultIfEmpty(P(48)).Max();
            lblNewDeadline.Location=new Point(left,pnlQuickButtons.Bottom+P(5));EditorialDialogLayout.Wrap(lblNewDeadline,width);
            dtpNewDeadline.SetBounds(left,lblNewDeadline.Bottom+P(5),Math.Min(P(210),width),dtpNewDeadline.PreferredHeight);
            int remaining=width-dtpNewDeadline.Width-gap;
            bool stackCount=remaining<P(180);
            lblDaysAdded.Location=stackCount?new Point(left,dtpNewDeadline.Bottom+P(5)):new Point(dtpNewDeadline.Right+gap,dtpNewDeadline.Top);
            EditorialDialogLayout.Wrap(lblDaysAdded,stackCount?width:remaining);
            lblReason.Location=new Point(left,ExtensionErrorBottom(dtpNewDeadline,Math.Max(dtpNewDeadline.Bottom,lblDaysAdded.Bottom),width)+gap);EditorialDialogLayout.Wrap(lblReason,width);
            if(_reasonFrame!=null)_reasonFrame.SetBounds(left,lblReason.Bottom+P(5),width,P(112));
            _extensionBody.AutoScrollMinSize=new Size(0,ExtensionErrorBottom(txtReason,(_reasonFrame?.Bottom??lblReason.Bottom),width)+P(20));
            _extensionBody.AutoScrollPosition=new Point(-scroll.X,-scroll.Y);
        }
        finally{_arranging18=false;}
    }
}
