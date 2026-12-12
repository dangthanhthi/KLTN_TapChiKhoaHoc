using System.Net.Mail;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXemTruocEmailDialog : Form
{
    private readonly EmailTemplateHelper.EmailMessage _emailMessage;
    private readonly NguoiDungService.SelfProfilePin _previewPin = new();
    private bool _invalid, _arranging;
    private readonly bool _hasSource;
    public string FinalSubject => Current() ? _emailMessage.Subject : "";
    public string FinalBodyText => Current() ? _emailMessage.BodyText : "";
    public bool SendCopy => false;

    public FrmXemTruocEmailDialog() : this(new EmailTemplateHelper.EmailMessage()) { }
    public FrmXemTruocEmailDialog(EmailTemplateHelper.EmailMessage emailMessage)
    {
        ArgumentNullException.ThrowIfNull(emailMessage);
        _emailMessage = new()
        {
            Type=emailMessage.Type, Subject=emailMessage.Subject ?? "", BodyText=emailMessage.BodyText ?? "",
            RecipientName=emailMessage.RecipientName ?? "", RecipientEmail=emailMessage.RecipientEmail ?? "",
            GeneratedAt=emailMessage.GeneratedAt
        };
        _hasSource = !string.IsNullOrWhiteSpace(_emailMessage.Subject) && !string.IsNullOrWhiteSpace(_emailMessage.BodyText)
            && MailAddress.TryCreate(_emailMessage.RecipientEmail, out var address) && address.Address == _emailMessage.RecipientEmail;
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigurePreview();
        LanguageService.OnLanguageChanged += ApplyLanguage;
        AuthService.OnRoleModeChanged += InvalidatePreview;
        JournalApiClient.OnSessionExpired += InvalidatePreview;
        Disposed += (_, _) =>
        {
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            AuthService.OnRoleModeChanged -= InvalidatePreview;
            JournalApiClient.OnSessionExpired -= InvalidatePreview;
        };
        ApplyLanguage(); LoadData();
    }
    private bool Current() => !_invalid && _previewPin.IsCurrent && (AuthService.IsActingAsEditor() || AuthService.IsActingAsEIC());
    private void InvalidatePreview()
    {
        _invalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtSubject.Clear(); txtBody.Clear(); lblRecipient.Text = ""; ApplyLanguage();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void ConfigurePreview()
    {
        MinimumSize = new Size(650,560); Size = new Size(920,740);
        Font = new Font("Segoe UI",11F); lblTitle.Font = new Font("Segoe UI",17F,FontStyle.Bold);
        lblTitle.ForeColor = UITheme.TextPrimary;
        foreach(var label in new[]{lblSubtitle,lblRecipient,lblSubjHeader,lblBodyHeader})
        {label.Font=new Font("Segoe UI",11F);label.UseMnemonic=false;label.AutoSize=false;label.Dock=DockStyle.None;label.ForeColor=UITheme.TextPrimary;}
        lblRecipient.Font=new Font("Segoe UI",11F,FontStyle.Bold);lblTitle.AutoSize=false;lblTitle.Dock=DockStyle.None;
        foreach(var text in new[]{txtSubject,txtBody})
        {text.Font=new Font("Segoe UI",11F);text.ReadOnly=true;text.BackColor=Color.White;text.Multiline=true;text.WordWrap=true;text.Dock=DockStyle.None;text.ScrollBars=ScrollBars.None;}
        // Delivery belongs to the parent workflow; this helper displays a template only.
        chkSendCopy.Checked=false;chkSendCopy.Visible=false;btnOutbox.Visible=false;
        btnSend.DialogResult=DialogResult.None;AcceptButton=null;btnSend.Click+=(_,_)=>ConfirmPreview();
        btnCopy.Click+=(_,_)=>
        {
            if(!Current()||!_hasSource)return;
            try{Clipboard.SetText(FinalSubject+"\r\n\r\n"+FinalBodyText);}
            catch{lblSubtitle.Visible=true;lblSubtitle.Text=LanguageService.CurrentLanguage=="en"?"Unable to copy. Try again.":"Chưa sao chép được. Vui lòng thử lại.";ArrangePreview();}
        };
        btnCancel.DialogResult=DialogResult.Cancel;
        pnlBody.AutoScroll=true;
        pnlBody.ClientSizeChanged+=(_,_)=>ArrangePreview();
        SizeChanged+=(_,_)=>ArrangePreview();Shown+=(_,_)=>{LoadData();ArrangePreview();btnCancel.Focus();};
    }
    private void ConfirmPreview()
    {
        if(!Current()||!_hasSource){if(!Current())InvalidatePreview();return;}
        DialogResult=DialogResult.OK;Close();
    }
    private void LoadData()
    {
        if(!Current()){InvalidatePreview();return;}
        txtSubject.Text=_emailMessage.Subject;txtBody.Text=_emailMessage.BodyText.ReplaceLineEndings("\r\n");txtBody.Select(0,0);
    }
    public void ApplyLanguage()
    {
        if(IsDisposed)return;bool en=LanguageService.CurrentLanguage=="en";
        Text=lblTitle.Text=en?"Email template preview":"Xem trước mẫu thư";
        lblSubtitle.Text=!Current()?(en?"Your session or role changed. Reopen this preview from the dossier.":"Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại phần xem thư từ hồ sơ.")
            :!_hasSource?(en?"No valid email template is available. Return to the dossier.":"Chưa có mẫu thư hợp lệ. Vui lòng quay lại hồ sơ.")
            :"";
        lblSubtitle.Visible=!string.IsNullOrWhiteSpace(lblSubtitle.Text);
        lblRecipient.Text=Current()&&_hasSource?(en?"Recipient: ":"Người nhận: ")+_emailMessage.RecipientName+" <"+_emailMessage.RecipientEmail+">":"";
        lblSubjHeader.Text=en?"Subject":"Tiêu đề thư";lblBodyHeader.Text=en?"Message":"Nội dung thư";
        btnSend.Text=en?"Continue":"Tiếp tục";btnCancel.Text=en?"Back":"Quay lại";btnCopy.Text=en?"Copy content":"Sao chép nội dung";
        btnSend.Enabled=btnCopy.Enabled=Current()&&_hasSource;ArrangePreview();
    }
    private void ArrangePreview()
    {
        if(_arranging||IsDisposed||pnlHeader==null)return;_arranging=true;
        try
        {
            int P(int v)=>EditorialDialogLayout.Px(this,v);int w=Math.Max(1,ClientSize.Width-P(40));
            int Height(Label label,int width)=>TextRenderer.MeasureText(label.Text,label.Font,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(6);
            pnlHeader.Padding=Padding.Empty;lblTitle.SetBounds(P(20),P(14),w,Height(lblTitle,w));
            lblSubtitle.SetBounds(P(20),lblTitle.Bottom+P(4),w,Height(lblSubtitle,w));pnlHeader.Height=(!string.IsNullOrWhiteSpace(lblSubtitle.Text)?lblSubtitle.Bottom:lblTitle.Bottom)+P(12);
            AccountDialogLayout.Button(btnSend,true);AccountDialogLayout.Button(btnCopy,true);AccountDialogLayout.Button(btnCancel);
            pnlFooter.Height=P(64);int right=pnlFooter.ClientSize.Width-P(20);
            foreach(var b in new Button[]{btnSend,btnCancel,btnCopy}){b.Anchor=AnchorStyles.Top|AnchorStyles.Left;right-=b.Width;b.Location=new Point(right,P(12));right-=P(8);}
            if(right<P(12)){pnlFooter.Height=P(112);btnCopy.Location=new Point(P(20),P(60));}
            int scroll=-pnlBody.AutoScrollPosition.Y;
            pnlBody.AutoScrollPosition=Point.Empty;
            int contentWidth=Math.Max(1,pnlBody.Width-P(40)-SystemInformation.VerticalScrollBarWidth);
            pnlBody.Padding=Padding.Empty;pnlMeta.Dock=DockStyle.None;
            pnlMeta.SetBounds(P(20),P(12),contentWidth,pnlMeta.Height);
            lblRecipient.SetBounds(0,0,contentWidth,Height(lblRecipient,contentWidth));
            lblSubjHeader.SetBounds(0,lblRecipient.Bottom+P(10),contentWidth,Height(lblSubjHeader,contentWidth));
            int TextHeight(TextBox text)=>TextRenderer.MeasureText(text.Text,text.Font,new Size(Math.Max(1,contentWidth-P(16)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl).Height+P(20);
            int subjectHeight=Math.Clamp(TextHeight(txtSubject),P(56),P(800));
            txtSubject.ScrollBars=TextHeight(txtSubject)>subjectHeight?ScrollBars.Vertical:ScrollBars.None;
            txtSubject.SetBounds(0,lblSubjHeader.Bottom+P(4),contentWidth,subjectHeight);
            lblBodyHeader.SetBounds(0,txtSubject.Bottom+P(10),contentWidth,Height(lblBodyHeader,contentWidth));pnlMeta.Height=lblBodyHeader.Bottom+P(6);
            txtBody.Dock=DockStyle.None;
            int bodyHeight=Math.Clamp(TextHeight(txtBody),P(180),P(24000));
            txtBody.ScrollBars=TextHeight(txtBody)>bodyHeight?ScrollBars.Vertical:ScrollBars.None;
            txtBody.SetBounds(P(20),pnlMeta.Bottom,contentWidth,bodyHeight);
            pnlBody.AutoScrollMinSize=new Size(0,txtBody.Bottom+P(16));
            pnlBody.PerformLayout();pnlBody.AutoScrollPosition=new Point(0,scroll);
        }
        finally{_arranging=false;}
    }
}
