using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmGiaHanPhanBienDialog
{
    private bool IsOverdueExtendable(ReviewMonitoringAssignment a)=>a.Access.CanExtendReview&&!a.HasEvaluation
        &&a.Status is "Đồng ý phản biện" or "Đang đánh giá"&&a.CompletionDue.HasValue&&a.CompletionDue.Value.Date<TimeZoneHelper.VietnamToday;
    private void ConfigureBatchExtensionControls()
    {
        _overdueGrid.Name="overdueAssignments";_overdueGrid.AllowUserToAddRows=_overdueGrid.AllowUserToDeleteRows=false;
        _overdueGrid.RowHeadersVisible=false;_overdueGrid.AllowUserToResizeRows=false;_overdueGrid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
        _overdueGrid.BackgroundColor=Color.White;_overdueGrid.BorderStyle=BorderStyle.None;_overdueGrid.AutoGenerateColumns=false;
        _overdueGrid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;_overdueGrid.MultiSelect=false;
        _overdueGrid.DefaultCellStyle.Font=new Font("Segoe UI",11F);_overdueGrid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);
        _overdueGrid.DefaultCellStyle.Padding=new Padding(P(8),P(4),P(8),P(4));_overdueGrid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
        _overdueGrid.EnableHeadersVisualStyles=false;_overdueGrid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(247,249,252);_overdueGrid.ColumnHeadersDefaultCellStyle.ForeColor=UITheme.TextPrimary;
        _overdueGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor=_overdueGrid.ColumnHeadersDefaultCellStyle.BackColor;
        _overdueGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor=_overdueGrid.ColumnHeadersDefaultCellStyle.ForeColor;
        _overdueGrid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;
        _overdueGrid.ColumnHeadersDefaultCellStyle.Padding=new Padding(P(8),P(4),P(8),P(4));
        _overdueGrid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(228,239,250);_overdueGrid.DefaultCellStyle.SelectionForeColor=UITheme.TextPrimary;
        _overdueGrid.Columns.Add(new DataGridViewCheckBoxColumn{Name="choose",Width=P(64),MinimumWidth=P(56),AutoSizeMode=DataGridViewAutoSizeColumnMode.None,Resizable=DataGridViewTriState.False});
        _overdueGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="reviewer",SortMode=DataGridViewColumnSortMode.Automatic,MinimumWidth=P(220),AutoSizeMode=DataGridViewAutoSizeColumnMode.None,ReadOnly=true});
        _overdueGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="due",SortMode=DataGridViewColumnSortMode.Automatic,Width=P(145),MinimumWidth=P(125),AutoSizeMode=DataGridViewAutoSizeColumnMode.None,ReadOnly=true});
        _overdueGrid.Columns.Add(new DataGridViewTextBoxColumn{Name="late",SortMode=DataGridViewColumnSortMode.Automatic,Width=P(110),MinimumWidth=P(90),AutoSizeMode=DataGridViewAutoSizeColumnMode.None,ReadOnly=true});
        foreach(DataGridViewColumn col in _overdueGrid.Columns)col.SortMode=col is DataGridViewCheckBoxColumn?DataGridViewColumnSortMode.NotSortable:DataGridViewColumnSortMode.Automatic;
        ManualGridColumnSizing.Configure(_overdueGrid);GridSortDefaults.Configure(_overdueGrid);
        _chooseAllOverdue.Name="chooseAllOverdue";_chooseAllOverdue.Font=new Font("Segoe UI",11F);_chooseAllOverdue.AutoSize=true;
        _overdueGrid.CurrentCellDirtyStateChanged+=(_,_)=>{if(_overdueGrid.IsCurrentCellDirty)_overdueGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);};
        _overdueGrid.CellValueChanged+=(_,e)=>
        {
            if(_bindingExtensionList||e.RowIndex<0||e.ColumnIndex!=0)return;
            if(_overdueGrid.Rows[e.RowIndex].Tag is not ReviewMonitoringAssignment assignment)return;
            if(_overdueGrid.Rows[e.RowIndex].Cells[0].Value is true)_selectedExtensionIds.Add(assignment.AssignmentId);else _selectedExtensionIds.Remove(assignment.AssignmentId);
            UpdateSelectionSummary();
        };
        _chooseAllOverdue.CheckedChanged+=(_,_)=>
        {
            if(_bindingExtensionList)return;
            _bindingExtensionList=true;
            try{_selectedExtensionIds.Clear();foreach(DataGridViewRow row in _overdueGrid.Rows){row.Cells[0].Value=_chooseAllOverdue.Checked;if(_chooseAllOverdue.Checked&&row.Tag is ReviewMonitoringAssignment a)_selectedExtensionIds.Add(a.AssignmentId);}}
            finally{_bindingExtensionList=false;}
            UpdateSelectionSummary();
        };
        Controls.Add(_chooseAllOverdue);Controls.Add(_overdueGrid);LocalizeExtensionGrid();
    }
    private void BindOverdueAssignments()
    {
        _bindingExtensionList=true;
        try
        {
            _overdueGrid.Rows.Clear();
            var rows=_monitoringSnapshot?.Assignments.Where(IsOverdueExtendable).OrderBy(a=>a.Name).ThenBy(a=>a.AssignmentId).ToArray()??[];
            _selectedExtensionIds.IntersectWith(rows.Select(a=>a.AssignmentId));
            foreach(var item in rows)
            {
                int index=_overdueGrid.Rows.Add(_selectedExtensionIds.Contains(item.AssignmentId),item.Name,item.CompletionDue!.Value.ToString("dd/MM/yyyy"),(TimeZoneHelper.VietnamToday-item.CompletionDue.Value.Date).Days);
                var row=_overdueGrid.Rows[index];row.Tag=item;row.Height=P(48);row.Cells[1].ToolTipText=$"{item.Name}\n#{item.AssignmentId} · {item.Affiliation}";
            }
            _overdueGrid.ColumnHeadersHeight=P(40);_overdueGrid.ClearSelection();_overdueGrid.CurrentCell=null;
            _chooseAllOverdue.Checked=rows.Length>0&&_selectedExtensionIds.Count==rows.Length;
        }
        finally{_bindingExtensionList=false;}
        UpdateSelectionSummary();ArrangeDialog();
    }
    private void UpdateSelectionSummary()
    {
        _bindingExtensionList=true;
        try{_chooseAllOverdue.Checked=_overdueGrid.Rows.Count>0&&_selectedExtensionIds.Count==_overdueGrid.Rows.Count;}
        finally{_bindingExtensionList=false;}
        RenderAssignmentInfo();UpdateDaysAddedLabel();
    }
    private void LocalizeExtensionGrid()
    {
        if(_overdueGrid.Columns.Count==0)return;
        bool en=LanguageService.CurrentLanguage=="en";
        _chooseAllOverdue.Text=en?"Select all overdue reviewers":"Chọn tất cả chuyên gia quá hạn";
        _overdueGrid.Columns["choose"].HeaderText=en?"Select":"Chọn";_overdueGrid.Columns["reviewer"].HeaderText=en?"Reviewer":"Chuyên gia phản biện";
        _overdueGrid.Columns["due"].HeaderText=en?"Due date":"Hạn hiện tại";_overdueGrid.Columns["late"].HeaderText=en?"Late (days)":"Quá hạn";
        _overdueGrid.Columns["late"].ToolTipText=en?"Number of days overdue":"Số ngày quá hạn nộp phiếu";
        _overdueGrid.Invalidate();
    }
    private void FitExtensionColumnHeaders()
    {
        using var graphics=_overdueGrid.CreateGraphics();
        foreach(DataGridViewColumn column in _overdueGrid.Columns)
        {
            int text=TextRenderer.MeasureText(graphics,column.HeaderText,_overdueGrid.ColumnHeadersDefaultCellStyle.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width;
            int minimum=text+_overdueGrid.ColumnHeadersDefaultCellStyle.Padding.Horizontal+P(24);
            int baseline=column.Name switch{"choose"=>P(80),"reviewer"=>P(220),"due"=>P(145),_=>P(110)};
            if(!ManualGridColumnSizing.IsManual(_overdueGrid))
            {column.MinimumWidth=Math.Max(baseline,minimum);column.Width=column.MinimumWidth;}
        }
    }
}
