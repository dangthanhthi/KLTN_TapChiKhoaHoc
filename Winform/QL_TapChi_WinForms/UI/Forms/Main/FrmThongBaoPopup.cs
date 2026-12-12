using System.ComponentModel;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmThongBaoPopup : Form
    {
        private readonly Action<NotificationItem>? _onSelected;
        private readonly List<Panel> _cards = new();
        private List<NotificationItem> _currentItems = new();
        private readonly Font _headingFont = new("Segoe UI", 17F, FontStyle.Bold);
        private readonly Font _cardTitleFont = new("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font _bodyFont = new("Segoe UI", 11F);
        private readonly Font _timeFont = new("Segoe UI", 11F);
        private readonly ToolTip _toolTip = new();
        private bool _arranging;
        private bool _loading;
        private string? _loadError;
        private readonly NguoiDungService.SelfProfilePin _notificationPin = new();
        private bool _notificationInvalid;
        private bool _readStateError;

        private sealed record CardContent(NotificationItem Item, Label Title, Label Body, Label Time);
        private static bool IsDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        private int Px(int value) => (int)Math.Round(value * DeviceDpi / 96.0);

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                if (!IsDesignMode()) cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        public FrmThongBaoPopup() : this(null) { }
        public FrmThongBaoPopup(Action<NotificationItem>? onSelected)
        {
            _onSelected = onSelected;
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            lblTitle.Font = _headingFont;
            lblBadge.Font = _timeFont;
            lblState.Font = _bodyFont;
            UITheme.ApplySecondaryButton(btnMarkAllRead);
            UITheme.ApplySecondaryButton(btnRetry);
            if (!pnlState.Controls.Contains(btnRetry)) pnlState.Controls.Add(btnRetry);
            ConfigureNotificationFilters();
            pnlHeader.BackColor = UITheme.AppBackground;
            pnlContent.BackColor = pnlState.BackColor = UITheme.CardBackground;
            lblTitle.ForeColor = UITheme.TextPrimary;
            lblBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            lblBadge.BackColor = System.Drawing.Color.Transparent;
            pnlHeader.Paint += (_, e) =>
            {
                using var accent = new SolidBrush(UITheme.Primary);
                e.Graphics.FillRectangle(accent, 0, 0, pnlHeader.Width, Px(3));
                using var line = new Pen(UITheme.BorderColor);
                e.Graphics.DrawLine(line, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };
            btnMarkAllRead.Click += (_, _) =>
            {
                if (!NotificationCurrent() || _loading || _loadError != null || _currentItems.Count == 0) return;
                var unread = FilteredNotifications().Where(item => !item.DaDoc).ToArray();
                if (unread.Length == 0) return;
                if (!NotificationService.TryMarkSnapshotRead(_notificationPin, unread, out var error))
                { _readStateError = true; _loadError = error; ApplyLanguage(); return; }
                RenderNotifications(_currentItems);
            };
            btnRetry.Click += async (_, _) => await LoadNotificationsAsync(forceRefresh: true);
            _toolTip.SetToolTip(lblTitle, "F5: tải lại thông báo");
            pnlContent.ClientSizeChanged += (_, _) => ArrangeCards();
            SizeChanged += (_, _) => ArrangeHeader();
            DpiChanged += (_, _) => { ArrangeHeader(); ArrangeCards(); };
            Paint += (_, e) =>
            {
                using var border = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(border, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            };
            AuthService.OnRoleModeChanged += InvalidateNotifications;
            JournalApiClient.OnSessionExpired += InvalidateNotifications;
            NotificationService.OnSnapshotChanged += ApplySharedNotificationSnapshot;
            NotificationService.OnNotificationsChanged += ApplySharedNotificationSnapshot;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsDesignMode()) return;
            FitPopupToScreen();
            LanguageService.OnLanguageChanged += ApplyLanguage;
            ApplyLanguage();
            if (NotificationService.TryReadCachedSnapshot(out var snapshot))
            { _loadError = snapshot.Error; RenderNotifications(snapshot.Items); }
            else await LoadNotificationsAsync();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!IsDesignMode()) Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Close(); return true; }
            if (keyData == Keys.F5) { if (!_loading && NotificationCurrent()) _ = LoadNotificationsAsync(forceRefresh: true); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FitPopupToScreen()
        {
            var area = Screen.FromControl(Owner ?? this).WorkingArea;
            int inset = Px(8);
            Size = new Size(Math.Min(Math.Max(Width,Px(600)), area.Width - inset * 2),
                Math.Min(Math.Max(Height,Px(680)), area.Height - inset * 2));
            Location = new Point(Math.Clamp(Left, area.Left + inset, area.Right - Width - inset),
                Math.Clamp(Top, area.Top + inset, area.Bottom - Height - inset));
            ArrangeHeader();
        }

        public void ApplyLanguage()
        {
            if (IsDisposed) return;
            lblTitle.Text = LanguageService.Get("Popup_NotificationsTitle");
            Text = lblTitle.Text;
            int unreadCount = _currentItems.Count(item => !item.DaDoc);
            lblBadge.Text = LanguageService.CurrentLanguage == "en" ? $"{unreadCount} unread" : $"{unreadCount} chưa xem";
            lblBadge.Visible = unreadCount > 0 && !_loading;
            RefreshNotificationFilterChoices();
            btnMarkAllRead.Text = NotificationFilterActive
                ? (LanguageService.CurrentLanguage == "en" ? "Mark results read" : "Đánh dấu đã xem kết quả")
                : (LanguageService.CurrentLanguage == "en" ? "Mark all read" : "Đánh dấu đã xem tất cả");
            btnMarkAllRead.Enabled = NotificationCurrent() && !_loading && string.IsNullOrWhiteSpace(_loadError) && FilteredNotifications().Any(item => !item.DaDoc);
            _toolTip.SetToolTip(btnMarkAllRead, LanguageService.CurrentLanguage == "en" ? "Read status is saved on this computer." : "Trạng thái đã đọc được lưu trên máy này.");
            btnRetry.Text = LanguageService.CurrentLanguage == "en" ? "Try again" : "Thử lại";
            foreach (var card in _cards)
            {
                var data = (CardContent)card.Tag!;
                data.Title.Text = data.Item.TieuDe;
                data.Body.Text = data.Item.NoiDung;
                data.Time.Text = data.Item.DaDoc
                    ? $"{(LanguageService.CurrentLanguage == "en" ? "Read" : "Đã xem")} · {data.Item.HienThiThoiGian}"
                    : data.Item.HienThiThoiGian;
                card.BackColor = NotificationBackground(data.Item);
                _toolTip.SetToolTip(card, $"{data.Item.TieuDe}\n{data.Item.NoiDung}");
            }
            UpdateState();
            ArrangeHeader();
            ArrangeCards();
        }

        private async Task LoadNotificationsAsync(bool forceRefresh = false)
        {
            if (_loading) return;
            if (!NotificationCurrent()) { InvalidateNotifications(); return; }
            if (AuthService.ActiveRoleMode == "Admin") { RenderNotifications(new()); return; }
            _loading = true;
            _loadError = null;
            _readStateError = false;
            ApplyLanguage();
            try
            {
                var result = await Task.Run(() =>
                {
                    return NotificationService.ReadSnapshot(forceRefresh);
                });
                if (IsDisposed || Disposing) return;
                if (!NotificationCurrent()) { InvalidateNotifications(); return; }
                _loadError = result.Error;
                var items = result.Items;
                if (items.Any(item => string.IsNullOrWhiteSpace(item.Id)) || items.Select(item => item.Id).Distinct().Count() != items.Count)
                { _loadError = "Chưa đọc được thông báo. Đóng và mở lại cửa sổ."; }
                else RenderNotifications(items);
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                _loadError = ex.Message;
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    _loading = false;
                    ApplyLanguage();
                }
            }
        }

        private void RenderNotifications(List<NotificationItem> items)
        {
            int scroll = -pnlContent.AutoScrollPosition.Y;
            var anchor = scroll > 0 ? _cards.FirstOrDefault(card => card.Visible && card.Bottom > 0) : null;
            string? anchorId = anchor == null ? null : ((CardContent)anchor.Tag!).Item.Id;
            int anchorOffset = anchor == null ? 0 : -anchor.Top;
            pnlContent.SuspendLayout();
            try
            {
                var existing = _cards.ToDictionary(card => ((CardContent)card.Tag!).Item.Id);
                _cards.Clear();
                _currentItems = NotificationService.OrderForDisplay(items.Where(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesNotification));
                foreach (var item in _currentItems)
                {
                    if (existing.Remove(item.Id, out var card))
                    {
                        var content = (CardContent)card.Tag!;
                        card.Tag = content with { Item = item };
                        card.AccessibleName = item.TieuDe;
                        card.Invalidate();
                    }
                    else { card = CreateCard(item); pnlContent.Controls.Add(card); }
                    _cards.Add(card);
                }
                foreach (var removed in existing.Values) { pnlContent.Controls.Remove(removed); removed.Dispose(); }
            }
            finally { pnlContent.ResumeLayout(); }
            ApplyLanguage();
            var retainedAnchor = anchorId == null ? null : _cards.FirstOrDefault(card => ((CardContent)card.Tag!).Item.Id == anchorId);
            int currentScroll = -pnlContent.AutoScrollPosition.Y;
            pnlContent.AutoScrollPosition = new Point(0, retainedAnchor == null ? scroll : Math.Max(0, retainedAnchor.Top + currentScroll + anchorOffset));
        }

        private void ApplySharedNotificationSnapshot()
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (InvokeRequired)
            { try { BeginInvoke((Action)ApplySharedNotificationSnapshot); } catch (InvalidOperationException) { } return; }
            if (!NotificationCurrent()) { InvalidateNotifications(); return; }
            if (!NotificationService.TryReadCachedSnapshot(out var snapshot)) return;
            _loadError = snapshot.Error;
            RenderNotifications(snapshot.Items);
        }

        private static Color NotificationBackground(NotificationItem item) => item.DaDoc
            ? UITheme.CardBackground : Color.FromArgb(240, 249, 255);

        private Panel CreateCard(NotificationItem item)
        {
            var card = new Panel { BackColor = NotificationBackground(item), Cursor = Cursors.Hand, TabStop = true, AccessibleName = item.TieuDe };
            Label TextLabel(Font font, Color color) => new() { Font = font, ForeColor = color, UseMnemonic = false, AutoEllipsis = false, BackColor = Color.Transparent };
            var title = TextLabel(_cardTitleFont, UITheme.TextPrimary);
            var body = TextLabel(_bodyFont, UITheme.TextSecondary);
            var time = TextLabel(_timeFont, UITheme.TextSecondary);
            card.Tag = new CardContent(item, title, body, time);
            NotificationItem CurrentItem() => ((CardContent)card.Tag!).Item;
            card.Controls.AddRange(new Control[] { title, body, time });
            card.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                if (!CurrentItem().DaDoc)
                {
                    using var fill = new SolidBrush(UITheme.Primary);
                    e.Graphics.FillEllipse(fill, Px(10), Px(19), Px(5), Px(5));
                }
                using var line = new Pen(UITheme.BorderColor);
                e.Graphics.DrawLine(line, Px(26), card.Height - 1, card.Width - Px(12), card.Height - 1);
            };
            void SelectItem()
            {
                var item = CurrentItem();
                if (!NotificationCurrent() || _loading || _loadError != null || !MatchesNotification(item) || !_currentItems.Any(current => ReferenceEquals(current, item))) return;
                if (!NotificationService.TryMarkSnapshotRead(_notificationPin, new[] { item }, out var error)) { _readStateError = true; _loadError = error; ApplyLanguage(); return; }
                Close();
                if (_notificationPin.IsCurrent && !_notificationInvalid) _onSelected?.Invoke(item);
            }
            void Hover(bool active) => card.BackColor = active ? UITheme.PrimaryLight : NotificationBackground(CurrentItem());
            foreach (Control control in new Control[] { card, title, body, time })
            {
                control.Click += (_, _) => SelectItem();
                control.MouseEnter += (_, _) => Hover(true);
                control.MouseLeave += (_, _) => Hover(card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)));
            }
            card.Enter += (_, _) => Hover(true);
            card.Leave += (_, _) => Hover(false);
            card.KeyDown += (_, e) => { if (e.KeyCode is Keys.Enter or Keys.Space) { e.Handled = true; SelectItem(); } };
            return card;
        }

        private void ArrangeHeader()
        {
            if (pnlHeader == null) return;
            int margin = Px(16), gap = Px(8), width = Math.Max(1, ClientSize.Width - margin * 2);
            AccountDialogLayout.Button(btnMarkAllRead, true); AccountDialogLayout.Button(btnRetry, true);
            PrepareClearNotificationAction();
            var buttonSize = new Size(btnMarkAllRead.Width, btnMarkAllRead.Height);
            int actionsWidth=Math.Min(width,buttonSize.Width);
            var titleSize = lblTitle.GetPreferredSize(Size.Empty);
            var badgeSize = TextRenderer.MeasureText(lblBadge.Text, lblBadge.Font) + new Size(Px(12), Px(8));
            lblTitle.SetBounds(margin, Px(16), titleSize.Width, Math.Max(titleSize.Height, Px(26)));
            lblBadge.SetBounds(lblTitle.Right + gap, Px(17), badgeSize.Width, Math.Max(badgeSize.Height, Px(24)));
            bool sameRow = titleSize.Width + (lblBadge.Visible ? gap + badgeSize.Width : 0) + gap + actionsWidth <= width;
            int buttonY = sameRow ? Px(12) : lblTitle.Bottom + gap;
            btnMarkAllRead.SetBounds(ClientSize.Width-margin-actionsWidth, buttonY, actionsWidth, Math.Max(Px(32), buttonSize.Height));
            ArrangeNotificationFilters(Math.Max(lblTitle.Bottom, btnMarkAllRead.Bottom) + Px(12),margin,width);
            UpdateState();
        }

        private void ArrangeCards()
        {
            if (_arranging || IsDisposed || pnlContent.Width < 60) return;
            _arranging = true;
            int scroll = -pnlContent.AutoScrollPosition.Y;
            pnlContent.SuspendLayout();
            try
            {
                // Reserve scrollbar space before measuring, so the fourth and later items
                // are measured at the same final width as the first three.
                pnlContent.AutoScrollPosition = Point.Empty;
                int width = Math.Max(1, pnlContent.Width - SystemInformation.VerticalScrollBarWidth - Px(16));
                int textWidth = Math.Max(1, width - Px(40)), y = Px(4);
                int Measure(Label label) => string.IsNullOrEmpty(label.Text) ? 0 : TextRenderer.MeasureText(label.Text, label.Font,
                    new Size(textWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height + Px(3);
                foreach (var card in _cards)
                {
                    if(!card.Visible)continue;
                    var data = (CardContent)card.Tag!;
                    data.Title.SetBounds(Px(26), Px(12), textWidth, Measure(data.Title));
                    data.Body.SetBounds(Px(26), data.Title.Bottom + Px(5), textWidth, Measure(data.Body));
                    data.Time.SetBounds(Px(26), data.Body.Bottom + Px(8), textWidth, Measure(data.Time));
                    card.SetBounds(Px(8), y, width, data.Time.Bottom + Px(12));
                    y += card.Height;
                }
                pnlContent.AutoScrollMinSize = new Size(0, _cards.All(c=>!c.Visible) ? 0 : y + Px(4));
                pnlContent.AutoScrollPosition = new Point(0, scroll);
            }
            finally
            {
                pnlContent.ResumeLayout();
                // Refresh the scroll extent after all cards have their new widths.
                // A resize can otherwise retain the previous, wider display rectangle.
                pnlContent.PerformLayout();
                _arranging = false;
            }
        }

        private void UpdateState()
        {
            bool en = LanguageService.CurrentLanguage == "en";
            bool error = !string.IsNullOrWhiteSpace(_loadError);
            bool initialLoading = _loading && _currentItems.Count == 0;
            foreach (var card in _cards) card.Visible = MatchesNotification(((CardContent)card.Tag!).Item);
            bool empty=FilteredNotifications().Length==0;
            pnlState.Visible = initialLoading || empty || error;
            if (!pnlState.Visible) return;
            lblState.Text = AuthService.ActiveRoleMode == "Admin" && NotificationCurrent()
                ? (en ? "This editorial notification queue is for Editor and Editor-in-Chief roles." : "Thông báo này dành cho Biên tập viên và Tổng biên tập.")
                : initialLoading ? (en ? "Loading notifications…" : "Đang tải thông báo…")
                : error ? (_readStateError ? (en ? "The read status could not be saved on this computer. Close and reopen this window." : "Chưa lưu được trạng thái đã đọc trên máy này. Đóng và mở lại cửa sổ.")
                    : (en ? "Unable to load notifications. Please try again." : "Không tải được thông báo. Vui lòng thử lại."))
                : NotificationFilterActive ? (en?"No matching notifications.":"Không có thông báo phù hợp.")
                : $"{LanguageService.Get("Popup_EmptyTitle")}\n\n{LanguageService.Get("Popup_EmptyDesc")}";
            lblState.ForeColor = error ? UITheme.Danger : Color.FromArgb(100, 116, 139);
            btnRetry.Visible = error && !_loading && NotificationCurrent();
            pnlState.Dock = empty || initialLoading ? DockStyle.Fill : DockStyle.Top;
            pnlState.Height = Px(140);
            pnlState.BringToFront();
            int width = Math.Max(Px(120), pnlState.ClientSize.Width - Px(32));
            lblState.AutoSize = false; lblState.SetBounds(Px(16), Px(16), width, Math.Max(Px(50), TextRenderer.MeasureText(lblState.Text, lblState.Font, new Size(width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + Px(8)));
            btnRetry.Location = new Point(Px(16), lblState.Bottom + Px(8));
            pnlState.Height = btnRetry.Visible ? btnRetry.Bottom + Px(16) : lblState.Bottom + Px(16);
        }

        private bool NotificationCurrent() => !_notificationInvalid && _notificationPin.IsCurrent;
        private void InvalidateNotifications()
        {
            _notificationInvalid = true;
            void Clear() { if (IsDisposed || Disposing) return; RenderNotifications(new()); _loadError = "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại thông báo."; ApplyLanguage(); }
            if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
        }

        private void ReleaseResources()
        {
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            AuthService.OnRoleModeChanged -= InvalidateNotifications;
            JournalApiClient.OnSessionExpired -= InvalidateNotifications;
            NotificationService.OnSnapshotChanged -= ApplySharedNotificationSnapshot;
            NotificationService.OnNotificationsChanged -= ApplySharedNotificationSnapshot;
            _toolTip.Dispose();
            _headingFont.Dispose(); _cardTitleFont.Dispose(); _bodyFont.Dispose(); _timeFont.Dispose();
        }
    }
}
