using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class AccountDialogLayout
{
    internal static TableLayoutPanel Stack(Control owner)
    {
        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1, RowCount = 0, Padding = new Padding(12), Margin = new Padding(0, 0, 8, 0),
            BackColor = Color.White
        };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return stack;
    }

    internal static void Add(TableLayoutPanel stack, Control child)
    {
        int row = stack.RowCount++;
        stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        child.Dock = DockStyle.Top;
        stack.Controls.Add(child, 0, row);
    }

    internal static Control Field(Label caption, Control editor)
    {
        var field = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, RowCount = 2, Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 12) };
        field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        field.RowStyles.Add(new RowStyle(SizeType.AutoSize)); field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        caption.AutoSize = true; caption.Dock = DockStyle.Fill; caption.MaximumSize = Size.Empty;
        caption.Font = new Font("Segoe UI", 11F); caption.ForeColor = Color.FromArgb(30, 41, 59);
        caption.Margin = new Padding(0, 0, 0, 6); caption.UseMnemonic = false;
        editor.Font = new Font("Segoe UI", 11F); editor.Margin = Padding.Empty;
        if (editor is TextBox text && !text.Multiline)
        {
            var frame = new Panel { Name = text.Name + "Frame", Dock = DockStyle.Top,
                Height = Math.Max(40, text.Font.Height + 18), BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10, 8, 10, 8), Margin = Padding.Empty, BackColor = Color.White };
            text.BorderStyle = BorderStyle.None; text.Dock = DockStyle.Fill;
            void Colors() { frame.BackColor = text.ReadOnly ? Color.FromArgb(241, 245, 249) : Color.White; text.BackColor = frame.BackColor; }
            text.ReadOnlyChanged += (_, _) => Colors(); Colors(); frame.Controls.Add(text);
            field.Controls.Add(frame, 0, 1);
        }
        else
        {
            if (editor is ComboBox combo) FitCombo(combo);
            editor.Dock = DockStyle.Top;
            field.Controls.Add(editor, 0, 1);
        }
        field.Controls.Add(caption, 0, 0);
        return field;
    }

    private static void FitCombo(ComboBox combo)
    {
        combo.DrawMode = DrawMode.OwnerDrawFixed;
        void SizeItems()
        {
            combo.ItemHeight = Math.Max(EditorialDialogLayout.Px(combo, 30),
                combo.Font.Height + EditorialDialogLayout.Px(combo, 12));
        }
        combo.FontChanged += (_, _) => SizeItems();
        combo.HandleCreated += (_, _) => SizeItems();
        combo.DpiChangedAfterParent += (_, _) => SizeItems();
        combo.DrawItem += (_, e) =>
        {
            e.DrawBackground();
            if (e.Index >= 0 && e.Index < combo.Items.Count)
            {
                int inset = EditorialDialogLayout.Px(combo, 6);
                var bounds = new Rectangle(e.Bounds.Left + inset, e.Bounds.Top,
                    Math.Max(0, e.Bounds.Width - inset * 2), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font,
                    bounds, combo.Enabled ? e.ForeColor : SystemColors.GrayText,
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            e.DrawFocusRectangle();
        };
        SizeItems();
    }

    internal static void Heading(Label label)
    {
        label.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold); label.ForeColor = Color.FromArgb(30, 41, 59);
        label.AutoSize = true; label.MaximumSize = Size.Empty; label.Margin = new Padding(0, 4, 0, 12);
    }

    internal static void Button(Button button, bool primary = false, bool danger = false, bool success = false)
    {
        button.Font = new Font("Segoe UI", 11F, FontStyle.Bold); button.AutoSize = false;
        button.Height = EditorialDialogLayout.Px(button, 40);
        button.Width = TextRenderer.MeasureText(button.Text, button.Font).Width + button.Padding.Horizontal + EditorialDialogLayout.Px(button, 36);
        var fill = !button.Enabled ? Color.FromArgb(241, 245, 249) : danger ? Color.FromArgb(220, 38, 38) : success ? Color.FromArgb(21, 128, 61) : primary ? ButtonPalette.Primary : Color.White;
        var ink = !button.Enabled ? Color.FromArgb(100, 116, 139) : primary || danger || success ? Color.White : Color.FromArgb(30, 41, 59);
        button.BackColor = fill; button.ForeColor = ink;
        button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = primary && button.Enabled ? fill : Color.FromArgb(203, 213, 225);
        button.FlatAppearance.MouseOverBackColor=danger?Color.FromArgb(185,28,28):success?Color.FromArgb(22,101,52):primary?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);
        button.FlatAppearance.MouseDownBackColor=danger?Color.FromArgb(153,27,27):success?Color.FromArgb(20,83,45):primary?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);
        if(button is ActionButton action)action.UseConfiguredColors=true;
        if (button is ModernButton modern)
        {
            modern.UseConfiguredColors = true; modern.NormalColor = fill; modern.ForeColor = ink;
            modern.HoverColor = button.FlatAppearance.MouseOverBackColor;
            modern.PressedColor = button.FlatAppearance.MouseDownBackColor;
            modern.BorderColor = primary && button.Enabled ? fill : Color.FromArgb(203, 213, 225);
        }
    }

    internal static void Shell(Form form, Panel header, Label title, Label status, Panel footer, Button save, Button close, Button? leading = null)
    {
        bool fitting = false;
        UITheme.ArrangeFooterButtons(footer, leading == null ? new[] { close, save } : new[] { leading, close, save });
        title.Font = new Font("Segoe UI", 17F, FontStyle.Bold); title.ForeColor = Color.FromArgb(30, 41, 59);
        status.Font = new Font("Segoe UI", 11F); status.ForeColor = Color.FromArgb(100, 116, 139);
        header.BackColor = footer.BackColor = Color.White;
        void Fit()
        {
            if (form.IsDisposed || fitting) return;
            fitting = true;
            try
            {
                int P(int value) => EditorialDialogLayout.Px(form, value);
                title.Location = new Point(P(20), P(14)); EditorialDialogLayout.Wrap(title, Math.Max(P(200), header.Width - P(40)));
                status.Location = new Point(P(20), title.Bottom + P(4));
                if (status.Visible) EditorialDialogLayout.Wrap(status, Math.Max(P(200), header.Width - P(40)));
                header.Height = (status.Visible ? status.Bottom : title.Bottom) + P(14);
                Button(save, true); Button(close); if (leading != null) Button(leading);
                footer.PerformLayout();
            }
            finally { fitting = false; }
        }
        form.Resize += (_, _) => Fit(); form.Shown += (_, _) => Fit();
        foreach (Control control in new Control[] { title, status, save, close }.Concat(leading == null ? Array.Empty<Control>() : new[] { leading }))
        { control.TextChanged += (_, _) => Fit(); control.EnabledChanged += (_, _) => Fit(); }
        status.VisibleChanged += (_, _) => Fit(); Fit();
    }
}
