using System.Globalization;
using System.Text;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmThongBaoPopup
{
    private TextBox _notificationSearch => txtNotificationSearch;
    private ComboBox _notificationType => cboNotificationType;
    private UI.Components.ModernButton _clearNotificationFilter => btnClearNotificationFilter;
    private NotificationDatePicker _notificationFrom => dtpNotificationFrom;
    private NotificationDatePicker _notificationTo => dtpNotificationTo;
    private Label _notificationFromLabel => lblNotificationFrom;
    private Label _notificationToLabel => lblNotificationTo;
    private Label _notificationDateError => lblNotificationDateError;
    private bool _updatingNotificationFilters;
    private bool _notificationFiltersExpanded;
    private sealed record NotificationFilterChoice(string Key,string Caption) { public override string ToString()=>Caption; }
    private string NotificationTypeKey => (_notificationType.SelectedItem as NotificationFilterChoice)?.Key ?? "";
    private bool NotificationFilterActive => !string.IsNullOrWhiteSpace(_notificationSearch.Text) || NotificationTypeKey.Length>0 || _notificationFrom.HasDate || _notificationTo.HasDate;
    private bool NotificationDateInvalid => _notificationFrom.HasDate&&_notificationTo.HasDate&&_notificationFrom.Value.Date>_notificationTo.Value.Date;

    public sealed class NotificationDatePicker:DateTimePicker
    {
        private bool _clearing;
        internal bool HasDate {get;private set;}
        public NotificationDatePicker(){Format=DateTimePickerFormat.Custom;ShowCheckBox=false;ClearDate();}
        internal void ClearDate()
        {
            _clearing=true;
            try{HasDate=false;CustomFormat=" ";Value=TimeZoneHelper.VietnamToday;}
            finally{_clearing=false;}
            base.OnValueChanged(EventArgs.Empty);
        }
        protected override void OnValueChanged(EventArgs e)
        {
            if(!_clearing){HasDate=true;CustomFormat="dd/MM/yyyy";}
            base.OnValueChanged(e);
        }
        protected override void OnCloseUp(EventArgs e)
        {
            if(!HasDate){HasDate=true;CustomFormat="dd/MM/yyyy";base.OnValueChanged(EventArgs.Empty);}
            base.OnCloseUp(e);
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if(e.KeyCode is Keys.Delete or Keys.Back){ClearDate();e.Handled=e.SuppressKeyPress=true;return;}
            base.OnKeyDown(e);
        }
    }

    private void ConfigureNotificationFilters()
    {
        _notificationSearch.Font=_notificationType.Font=_notificationFrom.Font=_notificationTo.Font=_notificationFromLabel.Font=_notificationToLabel.Font=_notificationDateError.Font=_bodyFont;
        _notificationDateError.ForeColor=UITheme.Danger;
        _notificationSearch.AccessibleName="Tìm thông báo";
        UI.Components.SearchPlaceholderWindow.Attach(_notificationSearch);
        _notificationType.AccessibleName="Loại thông báo";
        UITheme.ApplySecondaryButton(_clearNotificationFilter);
        foreach (var control in new Control[] { _notificationType, _notificationFromLabel, _notificationToLabel, _notificationFrom, _notificationTo, _notificationDateError }) { if (!pnlHeader.Controls.Contains(control)) pnlHeader.Controls.Add(control); }
        _notificationSearch.TextChanged+=(_,_)=>ApplyNotificationFilter();
        _notificationType.SelectedIndexChanged+=(_,_)=>ApplyNotificationFilter();
        _notificationFrom.ValueChanged+=(_,_)=>ApplyNotificationFilter();
        _notificationTo.ValueChanged+=(_,_)=>ApplyNotificationFilter();
        _clearNotificationFilter.Click+=(_,_)=>
        {
            if(!_notificationFiltersExpanded){_notificationFiltersExpanded=true;ApplyNotificationFilter();return;}
            _updatingNotificationFilters=true;
            try{_notificationSearch.Clear();_notificationType.SelectedIndex=0;_notificationFrom.ClearDate();_notificationTo.ClearDate();}
            finally{_updatingNotificationFilters=false;}
            _notificationFiltersExpanded=false;
            ApplyNotificationFilter();_notificationSearch.Focus();
        };
    }

    private static string NotificationGroup(NotificationItem item)=>item.LoaiThongBao switch
    {
        "BaiBaoMoi"=>"New",
        "ScreeningDecision"=>"Screening",
        "ReviewPreparation" or "ReviewProgress" or "PhanBienTuChoi" or "BatDongYKien" or "SupplementalReview" or "RereviewRoster"=>"Review",
        "InitialReviewDecision" or "PheDuyetQuyetDinh"=>"Decision",
        "RevisionIntake" or "RevisionProposal" or "ChoPhanHoiTacGia"=>"Revision",
        "WithdrawalDossier"=>"Withdrawal",
        "ConcernIntake" or "ConcernResolution"=>"Concern",
        "PublicationAmendment"=>"Amendment",
        "IssueRelease" or "PheDuyetXuatBanSo"=>"Issue",
        "PublicationProof" or "PublicationDossier" or "Publication"=>"Publication",
        _=>"Other"
    };
    private static string NotificationGroupCaption(string key,bool en)=>key switch
    {
        "New"=>en?"New submissions":"Bài gửi mới",
        "Screening"=>en?"Screening":"Sơ duyệt",
        "Review"=>en?"Peer review":"Phản biện",
        "Decision"=>en?"Review decisions":"Quyết định sau phản biện",
        "Revision"=>en?"Author revisions":"Bản sửa của tác giả",
        "Withdrawal"=>en?"Withdrawal":"Rút bài",
        "Concern"=>en?"Concerns":"Phản ánh",
        "Amendment"=>en?"Corrections and retractions":"Đính chính, thu hồi",
        "Issue"=>en?"Journal issues":"Số tạp chí",
        "Mail"=>en?"Mail delivery":"Thư thông báo",
        "Publication"=>en?"Publication":"Xuất bản",
        _=>en?"Other work":"Việc khác"
    };
    private void RefreshNotificationFilterChoices()
    {
        bool en=LanguageService.CurrentLanguage=="en";string selected=NotificationTypeKey;
        _updatingNotificationFilters=true;
        try
        {
            _notificationSearch.PlaceholderText=en?"Find article code or title…":"Tìm mã bài hoặc tiêu đề…";
            _notificationSearch.AccessibleName=en?"Find notifications":"Tìm thông báo";
            _notificationType.AccessibleName=en?"Notification type":"Loại thông báo";
            _notificationType.Items.Clear();_notificationType.Items.Add(new NotificationFilterChoice("",en?"All work types":"Tất cả loại việc"));
            foreach(var key in _currentItems.Select(NotificationGroup).Concat(selected.Length>0?new[]{selected}:Array.Empty<string>()).Distinct().OrderBy(k=>NotificationGroupCaption(k,en)))
                _notificationType.Items.Add(new NotificationFilterChoice(key,NotificationGroupCaption(key,en)));
            _notificationType.SelectedIndex=_notificationType.Items.Cast<NotificationFilterChoice>().ToList().FindIndex(c=>c.Key==selected);
            if(_notificationType.SelectedIndex<0)_notificationType.SelectedIndex=0;
            _clearNotificationFilter.Text=_notificationFiltersExpanded?(en?"Clear":"Bỏ lọc"):(en?"Filters":"Bộ lọc");
            _notificationFromLabel.Text=_notificationFrom.AccessibleName=en?"From date":"Từ ngày";
            _notificationToLabel.Text=_notificationTo.AccessibleName=en?"To date":"Đến ngày";
            _notificationDateError.Text=en?"The end date must be on or after the start date.":"Ngày kết thúc phải từ ngày bắt đầu trở đi.";
            _toolTip.SetToolTip(_notificationFrom,en?"Choose a start date; Delete clears it.":"Chọn ngày bắt đầu; nhấn Delete để xóa ngày.");
            _toolTip.SetToolTip(_notificationTo,en?"Choose an end date; Delete clears it.":"Chọn ngày kết thúc; nhấn Delete để xóa ngày.");
        }
        finally{_updatingNotificationFilters=false;}
    }
    private static string NormalizeNotificationQuery(string value)=>new(value.Normalize(NormalizationForm.FormD)
        .Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark)
        .Select(c=>c is 'đ'?'d':c is 'Đ'?'D':c).ToArray());
    private bool MatchesNotification(NotificationItem item)
    {
        if(NotificationTypeKey.Length>0&&NotificationTypeKey!=NotificationGroup(item))return false;
        if(NotificationDateInvalid)return false;
        if(_notificationFrom.HasDate||_notificationTo.HasDate)
        {
            if(item.ThoiGian==default)return false;
            var date=TimeZoneHelper.ToVietnamTime(item.ThoiGian).Date;
            if(_notificationFrom.HasDate&&date<_notificationFrom.Value.Date)return false;
            if(_notificationTo.HasDate&&date>_notificationTo.Value.Date)return false;
        }
        string query=NormalizeNotificationQuery(_notificationSearch.Text.Trim());
        return query.Length==0||NormalizeNotificationQuery($"{item.MaBaiBao} {item.TieuDeVi} {item.TieuDeEn}")
            .Contains(query,StringComparison.OrdinalIgnoreCase);
    }
    private NotificationItem[] FilteredNotifications()=>_currentItems.Where(MatchesNotification).ToArray();
    private void ApplyNotificationFilter()
    {
        if(_updatingNotificationFilters||IsDisposed)return;
        pnlContent.AutoScrollPosition=Point.Empty;
        ApplyLanguage();
    }
    private void PrepareClearNotificationAction()
    {
        FilterButtonStyle.ApplyToggle(_clearNotificationFilter,_notificationFiltersExpanded);
        _clearNotificationFilter.Size = new Size(TextRenderer.MeasureText(_clearNotificationFilter.Text,_clearNotificationFilter.Font).Width+Px(28),Px(40));
        _clearNotificationFilter.Visible=true;
    }
    private void ArrangeNotificationFilters(int top,int margin,int width)
    {
        int gap=Px(8);
        int searchWidth = _notificationFiltersExpanded ? width : Math.Max(Px(100),width-_clearNotificationFilter.Width-gap);
        UI.Components.SearchFieldLayout.Place(_notificationSearch,pnlHeader,new Rectangle(margin,top,searchWidth,Px(40)));
        foreach(var control in new Control[]{_notificationType,_notificationFrom,_notificationTo,_notificationFromLabel,_notificationToLabel})control.Visible=_notificationFiltersExpanded;
        if(!_notificationFiltersExpanded)
        {
            _notificationDateError.Visible=false;
            _clearNotificationFilter.Location = new Point(margin+width-_clearNotificationFilter.Width,top);
            pnlHeader.Height=top+Px(40)+Px(12);
            _notificationSearch.Enabled=NotificationCurrent()&&!_loading&&string.IsNullOrWhiteSpace(_loadError);
            return;
        }
        int next=top+Px(40)+gap;
        _notificationType.SetBounds(margin,next,width,Px(30));
        bool enabled=NotificationCurrent()&&!_loading&&string.IsNullOrWhiteSpace(_loadError);
        _notificationSearch.Enabled=_notificationType.Enabled=_notificationFrom.Enabled=_notificationTo.Enabled=enabled;
        int dateTop=_notificationType.Bottom+gap;
        int column=(width-gap)/2;
        _notificationFromLabel.SetBounds(margin,dateTop,column,Px(22));
        _notificationToLabel.SetBounds(margin+column+gap,dateTop,column,Px(22));
        _notificationFrom.SetBounds(margin,_notificationFromLabel.Bottom,column,Px(30));
        _notificationTo.SetBounds(margin+column+gap,_notificationToLabel.Bottom,column,Px(30));
        _notificationDateError.Visible=NotificationDateInvalid;
        int errorHeight=NotificationDateInvalid?TextRenderer.MeasureText(_notificationDateError.Text,_bodyFont,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+gap:0;
        _notificationDateError.SetBounds(margin,_notificationFrom.Bottom+Px(4),width,errorHeight);
        _clearNotificationFilter.Location = new Point(margin+width-_clearNotificationFilter.Width,_notificationFrom.Bottom+errorHeight+gap);
        pnlHeader.Height=_clearNotificationFilter.Bottom+Px(12);
    }
}
