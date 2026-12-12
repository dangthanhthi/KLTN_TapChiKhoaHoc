using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private bool _arrangingArticleWorkspace;
    private long _articleSourceGeneration = -1;
    private long _articleDataRevision = -1;
    private JournalWorkRole _articleSourceRole;
    private int? _articleSourceUser;
    private WorkspaceSection _articleSourceSection;

    private bool CanUseSelectedArticle() => !_loadingArticles && !_articleLoadFailed && !IsDisposed
        && _articleSourceGeneration == JournalApiClient.CurrentSessionGeneration
        && _articleDataRevision == JournalApiClient.CurrentDataRevision
        && _articleSourceRole == AuthService.CurrentWorkRole && _articleSourceUser == AuthService.CurrentUser?.MaNguoiDung
        && _articleSourceSection == _currentSection && WorkspaceService.CanOpen(_articleSourceSection)
        && dgvArticles.CurrentRow is { Selected: true, Tag: BaiBao { MaBaiBao: > 0 } };

    private void SetupReceivedArticleLayout()
    {
        ManualGridColumnSizing.Configure(dgvArticles);
        BindArticleCaseRows();
        pnlToolbar.AutoSize = false;
        pnlHeader.Dock = pnlSearchRow.Dock = pnlAdvancedFilters.Dock = DockStyle.None;
        flpPipelineTabs.Dock = DockStyle.None;
        lblTitle.AutoSize = false; lblTitle.Dock = DockStyle.None;
        flpActions.Dock = DockStyle.None; flpActions.WrapContents = false;
        txtSearch.Font = UITheme.FontBody;
        txtSearch.Dock = DockStyle.None;
        txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Margin = Padding.Empty;
        BackColor = Color.FromArgb(243, 248, 253);
        dgvArticles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 239, 250);
        dgvArticles.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 239, 250);
        dgvArticles.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 239, 250);
        dgvArticles.SelectionChanged += (_, _) => UpdateSectionPresentation();
        SizeChanged += (_, _) => ArrangeReceivedArticleLayout();
        DpiChangedAfterParent += (_, _) => ArrangeReceivedArticleLayout();
        HandleCreated += (_, _) => ArrangeReceivedArticleLayout();
        foreach (var button in new[] {btnRefresh,btnToggleFilters,btnResetFilter}) button.AutoSize = false;
        foreach (var btn in new[] { btnTab0, btnTab1 })
        {
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(Px(14), Px(4), Px(14), Px(4));
            btn.Height = Px(34);
        }
        ArrangeReceivedArticleLayout();
    }

    private void ArrangeReceivedArticleLayout()
    {
        if (_arrangingArticleWorkspace || IsDisposed || pnlHeader == null) return;
        _arrangingArticleWorkspace = true;
        try
        {
            int pad = Px(16), gap = Px(8), height = Px(40);
            int width = Math.Max(Px(360), ClientSize.Width - 2 * pad);
            pnlToolbar.Padding = Padding.Empty;
            btnRefresh.Visible = false;
            btnRefresh.TabStop = false;
            flpActions.Controls.SetChildIndex(btnDetail, 0);
            int mainHeight = ArrangeActionRow(flpActions, 0, 0, width);
            int desired = flpActions.Controls.Cast<Control>().Where(c=>c.Visible).Sum(c=>c.Width+c.Margin.Horizontal);
            int actionWidth = Math.Min(width, desired);
            bool stacked = desired>0 && width-actionWidth-gap<Px(300);
            int titleWidth = stacked || desired==0 ? width : Math.Max(1,width-actionWidth-gap);
            int titleHeight = Math.Max(height,TextRenderer.MeasureText(lblTitle.Text,lblTitle.Font,new Size(titleWidth,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height);
            lblTitle.SetBounds(0,0,titleWidth,titleHeight);
            mainHeight = ArrangeActionRow(flpActions, 0, 0, Math.Max(1,actionWidth));
            int noticeWidth = Math.Max(Px(320), actionWidth);
            int noticeHeight = !string.IsNullOrWhiteSpace(_articleContextNotice?.Text) ? TextRenderer.MeasureText(_articleContextNotice.Text,_articleContextNotice.Font,new Size(noticeWidth,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+Px(6) : 0;
            if(_articleContextNotice!=null)_articleContextNotice.SetBounds(0,mainHeight+gap,noticeWidth,noticeHeight);
            pnlFooter.Padding=Padding.Empty;
            int footerWidth = Math.Max(actionWidth, noticeHeight > 0 ? noticeWidth : 0);
            pnlFooter.SetBounds(width-footerWidth,stacked?titleHeight+gap:0,footerWidth,desired>0?mainHeight+(noticeHeight>0?gap+noticeHeight:0):0);
            pnlHeader.SetBounds(pad,Px(10),width,Math.Max(titleHeight,pnlFooter.Bottom)+gap);
            pnlSearchRow.Padding = Padding.Empty;
            tlpSearch.Padding = Padding.Empty;
            QL_TapChi_WinForms.UI.Components.SearchFieldLayout.AttachCell(txtSearch,tlpSearch);
            pnlSearchRow.SetBounds(pad, pnlHeader.Bottom, width, height);
            foreach (var button in new[] { btnToggleFilters, btnResetFilter })
            {
                button.AutoSize = false;
                button.MinimumSize = new Size(0, height);
                button.Size = new Size(TextRenderer.MeasureText(button.Text, button.Font).Width + Px(28), height);
                button.Margin = new Padding(gap, 0, 0, 0);
            }
            tlpSearch.ColumnStyles[2].SizeType=SizeType.AutoSize;
            flpAdvancedFilters.SuspendLayout();
            int x = 0, y = 0, filterHeight = height + gap;
            foreach (var pair in new[] { (lblCategory, cboCategory), (lblArticleStatus, cboArticleStatus), (lblSpecialFilter, cboSpecialFilter) })
            {
                if (pair.Item1 == lblSpecialFilter && cboSpecialFilter.Items.Count <= 1) continue;
                var label = pair.Item1;
                var combo = pair.Item2;
                int labelWidth = TextRenderer.MeasureText(label.Text, label.Font).Width;
                int comboWidth = Math.Min(width - Px(16) - labelWidth - gap, Px(combo == cboSpecialFilter ? 260 : 220));
                int groupWidth = labelWidth + gap + comboWidth + Px(16);
                if (x > 0 && x + groupWidth > width - Px(16)) { x = 0; y += filterHeight; }
                label.AutoSize = false;
                label.SetBounds(x, y, labelWidth, height);
                label.TextAlign = ContentAlignment.MiddleLeft;
                combo.Margin = Padding.Empty;
                ComboBoxFieldLayout.MatchHeight(combo, height);
                combo.SetBounds(x + labelWidth + gap, y, Math.Max(Px(100), comboWidth), height);
                x += groupWidth;
            }
            flpAdvancedFilters.ResumeLayout(false);
            pnlAdvancedFilters.SetBounds(pad, pnlSearchRow.Bottom + gap, width, y + filterHeight);
            int filterBottom = _advancedFiltersExpanded ? pnlAdvancedFilters.Bottom : pnlSearchRow.Bottom;
            int tabsHeight = flpPipelineTabs.Visible ? Math.Max(height, flpPipelineTabs.GetPreferredSize(new Size(width, 0)).Height) : 0;
            flpPipelineTabs.SetBounds(pad, filterBottom + gap, width, tabsHeight);
            pnlToolbar.Height = (tabsHeight > 0 ? flpPipelineTabs.Bottom : filterBottom) + gap;

        }
        finally { _arrangingArticleWorkspace = false; }
    }

    private int ArrangeActionRow(FlowLayoutPanel flow, int left, int top, int availableWidth)
    {
        flow.AutoSize = false; flow.Dock = DockStyle.None; flow.WrapContents = true;
        flow.Padding = Padding.Empty; flow.Margin = Padding.Empty;
        if (!flow.Controls.Cast<Control>().Any(c => c.Visible)) { flow.SetBounds(left, top, availableWidth, 0); return 0; }
        int gap=Px(8),height=Px(40),x=0,y=0;
        foreach (Control action in flow.Controls)
        {
            if (!action.Visible) continue;
            action.AutoSize=false; action.Font=UITheme.FontBody;
            int width=TextRenderer.MeasureText(action.Text,action.Font).Width+Px(28);
            action.Margin=new Padding(gap,0,0,gap);
            action.Padding=new Padding(Px(14),0,Px(14),0);
            action.Size=new Size(width,height);
            if(x>0&&x+width+gap>availableWidth){x=0;y+=height+gap;}
            x+=width+gap;
        }
        int total=y+height;
        flow.SetBounds(left,top,availableWidth,total+gap);
        return total;
    }
}
