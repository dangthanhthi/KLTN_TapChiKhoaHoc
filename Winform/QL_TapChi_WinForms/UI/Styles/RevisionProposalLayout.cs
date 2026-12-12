using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class RevisionProposalLayout
{
    internal static void Configure(Form form, Panel headerTop, FlowLayoutPanel badges, FlowLayoutPanel buttons)
    {
        headerTop.Controls.Clear();
        headerTop.AutoSize = false;
        badges.Dock = buttons.Dock = DockStyle.None;
        badges.AutoSize = buttons.AutoSize = false;
        buttons.WrapContents = false;
        headerTop.Controls.AddRange(new Control[] { badges, buttons });
        bool arranging = false;
        void Arrange()
        {
            if (arranging || form.IsDisposed) return;
            arranging = true;
            try
            {
                int Px(int n) => EditorialDialogLayout.Px(form, n);
                int actionWidth = 0, actionHeight = 0;
                foreach (Control button in buttons.Controls)
                {
                    button.AutoSize = false;
                    var text = TextRenderer.MeasureText(button.Text, button.Font);
                    button.Size = new Size(text.Width + button.Padding.Horizontal + Px(20),
                        Math.Max(Px(38), text.Height + button.Padding.Vertical + Px(12)));
                    actionWidth += button.Width + button.Margin.Horizontal;
                    actionHeight = Math.Max(actionHeight, button.Height + button.Margin.Vertical);
                }
                buttons.Bounds = new Rectangle(Math.Max(0, headerTop.ClientSize.Width - actionWidth), 0, actionWidth, actionHeight);
                int width = Math.Max(Px(180), buttons.Left - Px(8)), used = 0, rowHeight = 0, total = 0;
                foreach (Control badge in badges.Controls)
                {
                    if (!badge.Visible) continue;
                    int w = badge.GetPreferredSize(Size.Empty).Width + badge.Margin.Horizontal;
                    int h = TextRenderer.MeasureText(badge.Text, badge.Font).Height + badge.Padding.Vertical + badge.Margin.Vertical;
                    if (used > 0 && used + w > width) { total += rowHeight; used = 0; rowHeight = 0; }
                    used += w; rowHeight = Math.Max(rowHeight, h);
                }
                int height = Math.Max(actionHeight, total + rowHeight + Px(4));
                badges.Bounds = new Rectangle(0, 0, width, height);
                headerTop.Height = height;
            }
            finally { arranging = false; }
        }
        headerTop.SizeChanged += (_, _) => Arrange();
        foreach (Control control in badges.Controls.Cast<Control>().Concat(buttons.Controls.Cast<Control>()))
            control.TextChanged += (_, _) => Arrange();
        form.Shown += (_, _) => Arrange(); form.DpiChanged += (_, _) => Arrange();
        RevisionDialogLayout.Configure(form, 1240, 780);
        Arrange();
    }

    internal static void Files(DataGridView grid, DataGridViewColumn name, DataGridViewColumn group,
        DataGridViewColumn kind, DataGridViewColumn size)
    {
        name.Name = "RevisionFileName"; group.Name = "RevisionFileGroup"; size.Name = "RevisionFileSize";
        kind.Visible = false;
        IntakeGridColumnLayout.Configure(grid, name.Name, 220, (group.Name, 145), (size.Name, 110));
        grid.Height = EditorialDialogLayout.Px(grid, 230);
    }
    internal static void Reviews(DataGridView grid, DataGridViewColumn name, DataGridViewColumn date, DataGridViewColumn recommendation)
    {
        name.Name = "RevisionReviewer"; date.Name = "RevisionReviewDate"; recommendation.Name = "RevisionRecommendation";
        IntakeGridColumnLayout.Configure(grid, name.Name, 200, (date.Name, 125), (recommendation.Name, 150));
        grid.Height = EditorialDialogLayout.Px(grid, 185);
    }

    internal static void ScrollableNotice(Panel panel, Label label)
    {
        panel.AutoSize = false;
        panel.Height = EditorialDialogLayout.Px(panel, 110);
        var text = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.None, Font = label.Font,
            BackColor = panel.BackColor, ForeColor = label.ForeColor, Text = label.Text };
        label.Visible = false; panel.Controls.Add(text); text.BringToFront();
        label.TextChanged += (_, _) => text.Text = label.Text;
    }

    internal static string State(string state)
    {
        bool en = LanguageService.CurrentLanguage == "en";
        return state switch {
            "Editing" or "None" => en ? "Draft" : "Nháp tờ trình",
            "PendingEic" => en ? "Pending Editor-in-Chief" : "Chờ Tổng biên tập quyết định",
            "Returned" => en ? "Returned to editor" : "Yêu cầu bổ sung",
            "Accepted" => en ? "Accepted" : "Đã chấp nhận đăng",
            "Rejected" => en ? "Rejected" : "Đã từ chối",
            "RevisionRequested" => en ? "Author revision requested" : "Đã yêu cầu tác giả sửa",
            "AdditionalReviewRequired" => en ? "Supplemental review required" : "Chờ phản biện bổ sung",
            "RereviewRequired" => en ? "Re-review required" : "Chờ tổ chức tái phản biện",
            "Stale" => en ? "Evidence changed" : "Hồ sơ đã thay đổi",
            _ => state };
    }
}
