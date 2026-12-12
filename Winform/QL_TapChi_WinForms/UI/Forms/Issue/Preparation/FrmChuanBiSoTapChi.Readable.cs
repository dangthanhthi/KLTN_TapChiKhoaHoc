using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiSoTapChi
{
    private bool _arrangingReadableIssue, _readableIssueReady;
    private readonly Button _articleToolsButton = new QL_TapChi_WinForms.UI.Components.ActionButton() { Name="btnIssueArticleTools", FlatStyle=FlatStyle.Flat };
    private readonly ContextMenuStrip _articleToolsMenu = new QL_TapChi_WinForms.UI.Components.JournalContextMenu() { Font=UITheme.FontBody };
    private void ConfigureReadableIssueLayout()
    {
        WorkflowWindowLayout.Attach(this);
        // WorkflowHeaderPresentation.Badges replaced by stable TableLayoutPanel columns
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        Font = UITheme.FontBody;
        txtSearchCandidate.PlaceholderText = LanguageService.CurrentLanguage == "en"
            ? "Search article code or title" : "Tìm mã bài hoặc tiêu đề";
        QL_TapChi_WinForms.UI.Components.SearchPlaceholderWindow.Attach(txtSearchCandidate);
        txtSearchCandidate.MinimumSize = new Size(220, 0);
        lblIssueTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);
        tabControl.Font = UITheme.FontBody;
        btnClose.Visible=false;
        flpHeaderButtons.Dock=DockStyle.None;flpHeaderButtons.AutoSize=false;
        pnlHeader.AutoSize=false;
        EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlNoticeBanner,lblNoticeMessage),(pnlRecoveryBanner,lblRecoveryMessage),
            (pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage));
        foreach(var control in new Control[]{flpHeaderBadges,lblIssueTitle,lblIssueMeta})control.Dock=DockStyle.None;
        flpFooterButtons.FlowDirection=FlowDirection.RightToLeft;
        flpIssueArtButtons.Controls.Add(_articleToolsButton);
        _articleToolsButton.Click+=(_,_)=>_articleToolsMenu.Show(_articleToolsButton,new Point(0,_articleToolsButton.Height));
        dgvIssueArticles.ContextMenuStrip=_articleToolsMenu;
        _articleToolsMenu.Opening+=(_,e)=>
        {
            _articleToolsMenu.Items.Clear();
            if(GetSelectedIssueArticleId()<=0){e.Cancel=true;return;}
            bool en=LanguageService.CurrentLanguage=="en";
            void Add(string text,EventHandler action,bool enabled)=>_articleToolsMenu.Items.Add(new ToolStripMenuItem(text,null,action){Enabled=enabled});
            Add(en?"Download PDF":"Tải về",(_,_)=>OnDownloadFileClicked(btnDownloadFileIssue,EventArgs.Empty),btnDownloadFileIssue.Enabled);
            if(Editing)
            {
                _articleToolsMenu.Items.Add(new ToolStripSeparator());
                Add(_btnManageDoi.Text,OnManageDoi,_btnManageDoi.Enabled);
                Add(_btnBatchDoi.Text,OnBatchDoiClicked,_btnBatchDoi.Enabled);
                Add(en?"Move up":"Đưa lên trên",OnMoveUpClicked,btnMoveUp.Enabled);
                Add(en?"Move down":"Đưa xuống dưới",OnMoveDownClicked,btnMoveDown.Enabled);
                _articleToolsMenu.Items.Add(new ToolStripSeparator());
                var remove=new ToolStripMenuItem(en?"Remove from issue":"Gỡ khỏi số",null,OnRemoveFromIssueClicked){Enabled=btnRemoveFromIssue.Enabled,ForeColor=UITheme.Danger};
                _articleToolsMenu.Items.Add(remove);
            }
        };
        Disposed+=(_,_)=>_articleToolsMenu.Dispose();
        FormClosing+=(_,e)=>
        {
            if(_snapshot==null||!IssuePreparationService.IsCurrent(_snapshot))return;
            if(_busy){e.Cancel=true;return;}
            if((_dirty||HasUnappliedPages())&&MessageBox.Show(this,LanguageService.CurrentLanguage=="en"
                ? "Discard unsaved changes and close?" : "Bỏ thay đổi chưa lưu và đóng hồ sơ?",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)e.Cancel=true;
        };
        foreach(var control in ReadableChildren(this))
        {
            if(control is Label label && label.Font.SizeInPoints < 11)
                label.Font = label.Font.Bold ? UITheme.FontBodyBold : UITheme.FontBody;
            if(control is TextBox or CheckBox) control.Font = UITheme.FontBody;
        }
        EditorialLayout.ShowEmptyState(dgvHistory,()=>_snapshot==null ? "" : LanguageService.CurrentLanguage=="en"
            ? "No saved issue preparation versions." : "Chưa có phiên bản hồ sơ xếp số được lưu.");
        foreach(var grid in new[]{dgvIssueArticles,dgvCandidates,dgvHistory})
        {
            ManualGridColumnSizing.Configure(grid);
            grid.DataBindingComplete+=(_,_)=>ArrangeReadableIssueLayout();
            grid.RowsAdded+=(_,_)=>QueueReadableIssueLayout();
            grid.SizeChanged+=(_,_)=>QueueReadableIssueLayout();
            grid.ColumnWidthChanged+=(_,_)=>QueueReadableIssueLayout();
            grid.ShowCellToolTips=true;
            grid.CellToolTipTextNeeded+=(_,e)=>{if(e.RowIndex>=0&&e.ColumnIndex>=0){var cell=grid.Rows[e.RowIndex].Cells[e.ColumnIndex];e.ToolTipText=cell.Value?.ToString()+(string.IsNullOrWhiteSpace(cell.ErrorText)?"":Environment.NewLine+cell.ErrorText);}};
        }
        SizeChanged+=(_,_)=>ArrangeReadableIssueLayout();
        Shown+=(_,_)=>{FitIssueWindowToScreen(center:true);ArrangeReadableIssueLayout();};
        DpiChanged+=(_,_)=>{FitIssueWindowToScreen(center:false);ArrangeReadableIssueLayout();};
        tabControl.SelectedIndexChanged+=(_,_)=>ArrangeReadableIssueLayout();
        _readableIssueReady=true;
        ArrangeReadableIssueLayout();
    }

    private void FitIssueWindowToScreen(bool center)
    {
        if (WindowState != FormWindowState.Normal) return;
        var area = Screen.FromControl(Owner ?? this).WorkingArea;
        int margin = EditorialDialogLayout.Px(this, 16);
        int width = Math.Max(1, area.Width - margin * 2), height = Math.Max(1, area.Height - margin * 2);
        MinimumSize = new Size(Math.Min(MinimumSize.Width, width), Math.Min(MinimumSize.Height, height));
        Size = new Size(Math.Min(Width, width), Math.Min(Height, height));
        Location = center
            ? new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2)
            : new Point(Math.Clamp(Left, area.Left + margin, area.Right - Width - margin),
                Math.Clamp(Top, area.Top + margin, area.Bottom - Height - margin));
    }
    private bool _readableIssueQueued;
    private void QueueReadableIssueLayout()
    {
        if(_readableIssueQueued||!IsHandleCreated||IsDisposed)return;
        _readableIssueQueued=true;BeginInvoke((Action)(()=>{_readableIssueQueued=false;if(!IsDisposed)ArrangeReadableIssueLayout();}));
    }
    private void ArrangeReadableIssueLayout()
    {
        if(!_readableIssueReady||_arrangingReadableIssue||IsDisposed)return;
        _arrangingReadableIssue=true;
        try
        {
            int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
            bool en=LanguageService.CurrentLanguage=="en";
            txtSearchCandidate.PlaceholderText = en ? "Search article code or title" : "Tìm mã bài hoặc tiêu đề";
            txtSearchCandidate.Width = Px(260);
            txtSearchCandidate.Margin = new Padding(0, Px(7), Px(8), Px(7));
            btnCloseFooter.Enabled=!_busy;
            _articleToolsButton.Text=en?"Article actions":"Xử lý bài đã chọn";
            _articleToolsButton.Enabled=GetSelectedIssueArticleId()>0&&!_busy&&_recovery==IssuePreparationRecovery.None;
            foreach(var button in ReadableChildren(this).OfType<Button>().Concat(new[]{_btnManageDoi,_btnBatchDoi}).Distinct().Where(b => !(b.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl)))
            {
                button.AutoSize=false;button.Font=UITheme.FontBodyBold;
                button.Padding=new Padding(Px(14),0,Px(14),0);
                using var graphics=button.CreateGraphics();
                int textWidth=TextRenderer.MeasureText(graphics,button.Text,button.Font,new Size(int.MaxValue,int.MaxValue),TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width;
                button.Size=new Size(Math.Max(Px(88),textWidth+button.Padding.Horizontal+Px(16)),Px(40));
                button.TextAlign=ContentAlignment.MiddleCenter;
                button.Margin=new Padding(0,0,Px(8),Px(8));
                bool primary=button==btnSave;
                bool danger=button==btnRemoveFromIssue;
                button.UseVisualStyleBackColor=false;
                button.BackColor=!button.Enabled?Color.FromArgb(238,242,246):primary?ButtonPalette.Primary:Color.White;
                button.ForeColor=!button.Enabled?UITheme.TextMuted:primary?Color.White:danger?UITheme.Danger:UITheme.TextPrimary;
                button.FlatAppearance.BorderColor=!button.Enabled?UITheme.BorderColor:danger?UITheme.Danger:primary?ButtonPalette.Primary:UITheme.BorderColorStrong;
                button.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(10,98,155):danger?UITheme.DangerBg:UITheme.Sky050;
                button.FlatAppearance.MouseDownBackColor=primary?Color.FromArgb(8,80,128):UITheme.Sky100;
            }
            foreach(var button in new[]{btnDownloadFileIssue,btnMoveUp,btnMoveDown,btnRemoveFromIssue,_btnManageDoi})button.Visible=false;
            bool editable=IssuePreparationService.GetPermissions(_snapshot).CanSave;
            _articleToolsButton.Visible=editable;
            _btnBatchDoi.Visible=editable;
            btnDownloadFileIssue.Visible=!editable;
            int headerPad=Px(20),availableHeaderWidth=Math.Max(1,pnlHeader.ClientSize.Width-2*headerPad);
            flpHeaderButtons.SetBounds(pnlHeader.ClientSize.Width-headerPad-btnReload.Width-Px(8),Px(14),btnReload.Width+Px(8),Px(48));
            int headerTextWidth=Math.Max(Px(200),availableHeaderWidth-flpHeaderButtons.Width-Px(16));
            flpHeaderBadges.AutoSize=false;
            // Reserve the same geometry for every stage, including the unsaved draft.
            // Compact windows wrap labels inside their columns instead of clipping the role.
            int statusWidth = Math.Min(headerTextWidth, Px(900));
            int stageWidth = statusWidth * 320 / 900;
            int issueStatusWidth = statusWidth * 320 / 900;
            int roleWidth = statusWidth - stageWidth - issueStatusWidth;
            if (flpHeaderBadges.ColumnStyles.Count >= 3)
            {
                flpHeaderBadges.ColumnStyles[0].Width = stageWidth;
                flpHeaderBadges.ColumnStyles[1].Width = issueStatusWidth;
                flpHeaderBadges.ColumnStyles[2].Width = roleWidth;
            }
            int LabelHeight(Label label, string text, int width) => TextRenderer.MeasureText(text, label.Font,
                new Size(Math.Max(1, width - label.Margin.Horizontal - label.Padding.Horizontal), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + label.Margin.Vertical + label.Padding.Vertical + Px(4);
            string[] stages = ["XẾP SỐ: ĐÃ KIỂM TRA ĐẦY ĐỦ", "XẾP SỐ: CẦN KIỂM TRA", "XẾP SỐ: CHỈ XEM", "NHÁP CHƯA LƯU",
                "STAGE: CONTENTS READY", "STAGE: NEEDS ATTENTION", "STAGE: READ ONLY", "UNSAVED DRAFT"];
            int badgeHeight = Math.Max(Px(36), stages.Max(text => LabelHeight(lblStageBadge, text, stageWidth)));
            badgeHeight = Math.Max(badgeHeight, LabelHeight(lblStatusBadge, lblStatusBadge.Text, issueStatusWidth));
            badgeHeight = Math.Max(badgeHeight, LabelHeight(lblRoleBadge, lblRoleBadge.Text, roleWidth));
            flpHeaderBadges.SetBounds(headerPad, Px(14), headerTextWidth, badgeHeight);
            lblIssueTitle.MaximumSize=new Size(headerTextWidth,0);lblIssueTitle.AutoSize=true;
            lblIssueTitle.Location=new Point(headerPad,flpHeaderBadges.Bottom+Px(6));
            lblIssueMeta.MaximumSize=new Size(headerTextWidth,0);lblIssueMeta.AutoSize=true;
            lblIssueMeta.Location=new Point(headerPad,lblIssueTitle.Bottom+Px(4));
            pnlHeader.Height=Math.Max(flpHeaderButtons.Bottom,lblIssueMeta.Bottom)+Px(14);
            foreach(var label in new[]{lblEditPageTitle,lblStartPage,lblEndPage})
            {
                label.Font=UITheme.FontBody;label.Padding=Padding.Empty;
                label.Margin=new Padding(0,Math.Max(0,(Px(40)-label.PreferredHeight)/2),Px(8),0);
            }
            foreach(var input in new[]{txtStartPage,txtEndPage})
            {
                input.Font=UITheme.FontBody;input.Width=Px(80);
                input.Margin=new Padding(0,Math.Max(0,(Px(40)-input.PreferredHeight)/2),Px(12),0);
            }
            foreach(DataGridViewColumn column in dgvHistory.Columns)
            {
                if(!column.Visible)continue;
                column.MinimumWidth=Math.Max(Px(70),TextRenderer.MeasureText(column.HeaderText,UITheme.FontBodyBold).Width+Px(20));
                if(!ManualGridColumnSizing.IsManual(dgvHistory)) column.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight=column==colHistNote?35:column==colHistEditor?24:column==colHistAt?24:12;
            }
            foreach(var grid in new[]{dgvIssueArticles,dgvCandidates})
            {
                // Keep readable text widths; narrow windows can scroll instead of squeezing filenames and DOI.
                foreach (var column in grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible))
                {
                    if (column == colCandTitle || column == colIssueArtTitle) column.MinimumWidth = Math.Max(column.MinimumWidth, Px(280));
                    if (column == colCandPdf) column.MinimumWidth = Math.Max(column.MinimumWidth, Px(200));
                    if (column == colCandDoi || column == colIssueDoi) column.MinimumWidth = Math.Max(column.MinimumWidth, Px(240));
                }
                using var graphics=grid.CreateGraphics();
                foreach(DataGridViewColumn column in grid.Columns)
                {
                    if(!column.Visible)continue;
                    int headerWidth=TextRenderer.MeasureText(graphics,column.HeaderText,grid.ColumnHeadersDefaultCellStyle.Font,new Size(int.MaxValue,int.MaxValue),TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+Px(22);
                    column.MinimumWidth=Math.Max(column.MinimumWidth,headerWidth);
                }
            }
            int rowHeight=Px(48);
            foreach(var grid in new[]{dgvIssueArticles,dgvCandidates})
            {
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersHeight = Px(38);
                grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
                grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells;
                foreach(DataGridViewRow row in grid.Rows)row.MinimumHeight=rowHeight;
                grid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
                int rows=grid.Rows.Count;
                int desired=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(10).Sum(row=>row.Height)+Px(6);
                grid.Height=Math.Max(grid.ColumnHeadersHeight+rowHeight*Math.Min(3,Math.Max(1,rows)),Math.Min(Px(600),desired));
            }
            string? blocked = !IssuePreparationService.GetPermissions(_snapshot).CanSave || tabControl.SelectedTab==tabHistory || _busy || _recovery!=IssuePreparationRecovery.None ? null
                : HasUnappliedPages() ? (en?"Apply pagination changes before saving.":"Áp dụng thay đổi phân trang trước khi lưu.")
                : !chkProofsChecked.Checked ? (en?"Check PDFs and author responses before saving.":"Cần đối chiếu PDF và phản hồi tác giả trước khi lưu.")
                : txtInternalNote.Text.Trim().Length<10 ? (en?"Enter an editorial note of at least 10 characters.":"Nhập ghi chú biên tập ít nhất 10 ký tự.") : null;
            lblFooterHint.Text=blocked??"";lblFooterHint.Visible=blocked!=null;
            lblFooterHint.Font=UITheme.FontBody;lblFooterHint.ForeColor=UITheme.TextSecondary;
            lblFooterHint.MaximumSize=new Size(Math.Max(1,pnlFooter.ClientSize.Width-Px(40)),0);
        }
        finally{_arrangingReadableIssue=false;}
    }
    private static IEnumerable<Control> ReadableChildren(Control root)
    {
        foreach(Control child in root.Controls){yield return child;foreach(var nested in ReadableChildren(child))yield return nested;}
    }
}
