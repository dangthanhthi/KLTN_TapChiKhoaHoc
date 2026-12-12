using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmDuyetSoDuyetBaiBao
{
    private bool _readableDecisionReady, _fittingDecision;
    private Panel? _decisionReasonFrame;

    private void ConfigureReadableDecision()
    {
        WorkflowHeaderPresentation.Reload(this, btnReload, null, () => _snapshot != null);
        void Typography(Control root)
        {
            foreach(Control control in root.Controls)
            {
                if(control is Label label && label!=lblArticleTitle)
                    label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);
                else if(control is TextBox or CheckBox or RadioButton)
                    control.Font=new Font("Segoe UI",11F,control.Font.Style);
                Typography(control);
            }
        }
        Typography(this);
        // AutoSize labels need a width constraint to grow down inside their cards.
        // Refit after binding, expanding a section, resizing, or changing language/DPI.
        foreach (var label in new[] { lblArticleTitle, lblMetaSummary, lblKeywords, lblCoauthorsList, lblHistoryList })
        {
            label.AutoSize = true;
            label.AutoEllipsis = false;
            label.UseMnemonic = false;
            label.TextChanged += (_, _) => FitReadableDecision();
            label.FontChanged += (_, _) => FitReadableDecision();
            label.Parent!.SizeChanged += (_, _) => FitReadableDecision();
            label.Parent.VisibleChanged += (_, _) => FitReadableDecision();
        }
        DpiChanged += (_, _) => FitReadableDecision();
        dgvFiles.Font=UITheme.FontBody;
        dgvFiles.DefaultCellStyle.Font=UITheme.FontBody;
        ManualGridColumnSizing.Configure(dgvFiles);
        ReadOnlyDocumentLayout.Configure(txtEditorNotes);
        ReadOnlyDocumentLayout.Configure(txtDecisionResultReason);
        foreach(var text in new[]{txtAbstract,txtEditorNotes,txtDecisionResultReason})
        {text.BorderStyle=BorderStyle.None;text.BackColor=Color.White;}
        _decisionReasonFrame=new Panel{Name="pnlDecisionReasonInput",Dock=DockStyle.Top,BackColor=Color.White};
        int index=pnlReasonBox.Controls.GetChildIndex(txtDecisionReason);
        txtDecisionReason.Parent=_decisionReasonFrame;
        txtDecisionReason.Dock=DockStyle.None;
        txtDecisionReason.BorderStyle=BorderStyle.None;
        pnlReasonBox.Controls.Add(_decisionReasonFrame);
        pnlReasonBox.Controls.SetChildIndex(_decisionReasonFrame,index);
        _decisionReasonFrame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColorStrong);e.Graphics.DrawRectangle(pen,0,0,Math.Max(0,_decisionReasonFrame.Width-1),Math.Max(0,_decisionReasonFrame.Height-1));};
        _decisionReasonFrame.SizeChanged+=(_,_)=>FitReadableDecision();
        _readableDecisionReady=true;
        SizeChanged+=(_,_)=>FitReadableDecision();
        pnlAbstractHeader.SizeChanged+=(_,_)=>FitReadableDecision();
        pnlDecisionChoices.SizeChanged+=(_,_)=>FitReadableDecision();
        Shown+=(_,_)=>FitReadableDecision();
    }

    private void FitReadableDecision()
    {
        if(!_readableDecisionReady||_fittingDecision||IsDisposed)return;
        _fittingDecision=true;
        try
        {
            int Px(int value)=>(int)Math.Round(value*DeviceDpi/96.0);
            using var graphics=CreateGraphics();
            bool en=LanguageService.CurrentLanguage=="en";
            Color blue=ButtonPalette.Primary;
            foreach(var label in new[]{lblArticleCode,lblStage,lblReceivedAt})
            {
                bool bold=label!=lblReceivedAt;
                if(label.Font.SizeInPoints!=11F||label.Font.Bold!=bold)label.Font=new Font("Segoe UI",11F,bold?FontStyle.Bold:FontStyle.Regular);
                label.AutoSize=false;label.TextAlign=ContentAlignment.MiddleLeft;
                label.Padding=label==lblStage?new Padding(Px(8),0,Px(8),0):Padding.Empty;
                label.Margin=new Padding(0,Px(4),Px(12),Px(4));
                label.Size=new Size(TextRenderer.MeasureText(graphics,label.Text,label.Font).Width+label.Padding.Horizontal,Px(32));
            }
            pnlHeaderTop.WrapContents=true;
            foreach(var button in new[]{btnReload,btnClose,btnConfirm,btnOpenFile,btnDownloadFile,btnAbstractVi,btnAbstractEn,btnToggleAbstract,btnToggleCoauthors,btnToggleHistory,btnToggleReason})
            {
                if(button.Font.SizeInPoints!=11F||!button.Font.Bold)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                button.AutoSize=false;button.Padding=new Padding(Px(14),0,Px(14),0);
                button.Height=Px(40);if(button.Dock==DockStyle.None&&button.Parent!=flpDecisionActions&&button.Parent!=flpDecisionLeading)button.Width=TextRenderer.MeasureText(graphics,button.Text,button.Font).Width+Px(28);
                button.Margin=new Padding(0,0,Px(8),Px(8));
                button.UseConfiguredColors=true;button.NormalColor=Color.White;button.ForeColor=UITheme.TextPrimary;
                button.HoverColor=UITheme.Sky050;button.PressedColor=UITheme.Sky100;button.BorderColor=UITheme.BorderColor;
            }
            btnConfirm.Text=DecisionCode switch
            {
                "ApproveReview"=>en?"Approve peer review":"Duyệt chuyển phản biện",
                "Reject"=>en?"Reject manuscript":"Từ chối bản thảo",
                "ReturnToEditor"=>en?"Return to editor for re-checking":"Trả Biên tập viên kiểm tra lại",
                "ContinueVerification"=>en?"Hold for further checks":"Tạm dừng để kiểm tra thêm",
                _=>en?"Confirm decision":"Xác nhận quyết định"
            };
            
            var primary=DecisionCode=="Reject"?Color.FromArgb(220,38,38):DecisionCode=="ApproveReview"?QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary:blue;
            btnConfirm.NormalColor=primary;btnConfirm.BorderColor=primary;btnConfirm.ForeColor=Color.White;
            btnConfirm.HoverColor=ControlPaint.Dark(primary);btnConfirm.PressedColor=ControlPaint.Dark(primary,0.2f);
            pnlFooter.Padding=new Padding(Px(16),Px(12),Px(16),Px(12));
            foreach(var button in new[]{btnReload,btnClose,btnConfirm})button.Dock=DockStyle.None;
            bool editableDecision=!_isDecided&&HasDecisionChoices;
            lblDecisionHeader.Visible=pnlDecisionChoices.Visible=btnToggleReason.Visible=btnConfirm.Visible=editableDecision;
            pnlReasonBox.Visible=editableDecision&&_isReasonExpanded;
            pnlDecisionChoices.AccessibleName = en ? "Editor-in-Chief decision" : "Quyết định của Tổng biên tập";
            foreach (var choice in DecisionChoices)
            {
                choice.Padding = new Padding(Px(8), Px(6), Px(8), Px(6));
                int textWidth = Math.Max(1, choice.ClientSize.Width - choice.Padding.Horizontal - Px(24));
                int textHeight = TextRenderer.MeasureText(graphics, choice.Text, choice.Font,
                    new Size(textWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                choice.Height = Math.Max(Px(40), textHeight + choice.Padding.Vertical);
            }
            foreach(var button in new[]{btnAbstractVi,btnAbstractEn,btnToggleAbstract})button.Dock=DockStyle.None;
            bool stack=btnToggleAbstract.Width+btnAbstractVi.Width+btnAbstractEn.Width+Px(24)>pnlAbstractHeader.ClientSize.Width;
            pnlAbstractHeader.Height=Px(stack?96:48);
            btnToggleAbstract.Location=Point.Empty;
            btnAbstractEn.Location=new Point(pnlAbstractHeader.ClientSize.Width-btnAbstractEn.Width,stack?Px(48):0);
            btnAbstractVi.Location=new Point(btnAbstractEn.Left-Px(8)-btnAbstractVi.Width,stack?Px(48):0);
            foreach(var button in new[]{btnAbstractVi,btnAbstractEn})
            {
                bool active=button==(_currentAbstractLang=="vi"?btnAbstractVi:btnAbstractEn);
                QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(button, active);button.NormalColor=active?UITheme.Sky100:Color.White;button.BorderColor=active?blue:UITheme.BorderColor;button.ForeColor=active?blue:UITheme.TextPrimary;
            }
            foreach(var check in new[]{chkMetadataReviewed,chkOriginalFileReviewed,chkAttachmentsReviewed})
            {
                check.Appearance=Appearance.Normal;check.FlatStyle=FlatStyle.Standard;check.AutoCheck=false;check.TabStop=false;
                check.Font=UITheme.FontBody;check.Padding=new Padding(Px(10),Px(4),Px(10),Px(4));
                check.Height=Math.Max(Px(44),TextRenderer.MeasureText(graphics,check.Text,check.Font,new Size(Math.Max(1,check.ClientSize.Width-check.Padding.Horizontal),0),TextFormatFlags.WordBreak).Height+check.Padding.Vertical+Px(4));
                check.BackColor=Color.White;check.ForeColor=UITheme.TextPrimary;check.FlatAppearance.BorderColor=UITheme.BorderColor;
            }
            int fileRows=dgvFiles.Rows.Count==0?Px(44):dgvFiles.Rows.Cast<DataGridViewRow>().Take(4).Sum(row=>row.Height);
            dgvFiles.Height=dgvFiles.ColumnHeadersHeight+fileRows+Px(4);
            if(_decisionReasonFrame!=null)
            {
                _decisionReasonFrame.Height=Px(120);
                txtDecisionReason.SetBounds(Px(12),Px(10),Math.Max(1,_decisionReasonFrame.ClientSize.Width-Px(24)),Px(100));
            }
            foreach(var label in new[]{lblArticleTitle,lblMetaSummary,lblKeywords,lblCoauthorsList,lblHistoryList,lblEditorRecommendation,lblSimilarityPercent,lblSimilarityChecker,lblSimilarityReport,lblDecisionOutcome,lblErrorMessage})
            { label.AutoSize=true;label.MaximumSize=new Size(Math.Max(Px(100),label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal-Px(4)),0); }
            WorkflowActionLayout.Footer(pnlFooter,flpDecisionActions,flpDecisionLeading);
        }
        finally{_fittingDecision=false;}
    }
}
