using System.Collections.ObjectModel;
using System.ComponentModel;

namespace QL_TapChi_WinForms.UI.Components;

/// <summary>A short, single-choice list. Keeps the original item objects and selection indices.</summary>
[DefaultEvent(nameof(SelectedIndexChanged))]
public partial class RadioChoiceGroup : UserControl
{
    private bool _ready, _refreshing, _arranging, _firstItemIsPlaceholder;
    private int _selectedIndex = -1;
    private string _designChoices = "";
    private readonly ChoiceCollection _items;
    private RadioButton[] Choices => [choice0, choice1, choice2, choice3, choice4, choice5, choice6, choice7];
    private string[] GetPreviewChoices()
    {
        if (!string.IsNullOrWhiteSpace(_designChoices))
            return _designChoices.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return ["Lựa chọn 1", "Lựa chọn 2"];
    }

    public RadioChoiceGroup()
    {
        _items = new ChoiceCollection(this);
        InitializeComponent();
        foreach (var choice in Choices) choice.CheckedChanged += ChoiceCheckedChanged;
        _ready = true;
        RefreshChoices();
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ChoiceCollection Items => _items;

    [DefaultValue("")]
    public string DesignChoices
    {
        get => _designChoices;
        set { _designChoices = value ?? ""; RefreshChoices(); }
    }

    [DefaultValue(false)]
    public bool FirstItemIsPlaceholder
    {
        get => _firstItemIsPlaceholder;
        set { _firstItemIsPlaceholder = value; RefreshChoices(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (value < -1 || value >= Items.Count) throw new ArgumentOutOfRangeException(nameof(value));
            if (_selectedIndex == value) return;
            _selectedIndex = value;
            RefreshChoices();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SelectedItem
    {
        get => _selectedIndex >= 0 && _selectedIndex < Items.Count ? Items[_selectedIndex] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Brings the group into view after a validation error without focusing a choice.
    /// Windows checks a radio button when code gives it focus, which would pick the first option for the user.
    /// </summary>
    public void ShowForCorrection()
    {
        for (Control? parent = Parent; parent != null; parent = parent.Parent)
        {
            if (parent is ScrollableControl { AutoScroll: true } scroll)
            {
                scroll.ScrollControlIntoView(this);
                break;
            }
        }
    }

    private void ChoiceCheckedChanged(object? sender, EventArgs e)
    {
        if (_refreshing || sender is not RadioButton { Checked: true } choice) return;
        int index = Array.IndexOf(Choices, choice);
        if (index >= 0 && index < Items.Count && !(FirstItemIsPlaceholder && index == 0)) SelectedIndex = index;
    }

    private void RefreshChoices()
    {
        if (!_ready || _refreshing || IsDisposed) return;
        _refreshing = true;
        try
        {
            var choices = Choices;
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive && Items.Count == 0)
            {
                var preview = GetPreviewChoices();
                for (int i = 0; i < choices.Length; i++)
                {
                    bool shown = i < preview.Length;
                    choices[i].Visible = shown;
                    choices[i].Text = shown ? preview[i] : "";
                    choices[i].Checked = i == 0;
                    choices[i].TabStop = i == 0;
                }
            }
            else
            {
                int first = FirstItemIsPlaceholder ? 1 : 0;
                for (int i = 0; i < choices.Length; i++)
                {
                    bool shown = i >= first && i < Items.Count;
                    choices[i].Visible = shown;
                    choices[i].Text = shown ? Items[i].ToString() ?? "" : "";
                    choices[i].Checked = shown && i == _selectedIndex;
                    choices[i].TabStop = shown && (i == _selectedIndex || (_selectedIndex < first && i == first));
                }
            }
        }
        finally { _refreshing = false; }
        ArrangeChoices();
        if (!QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            Parent?.PerformLayout(this, nameof(PreferredSize));
    }

    private int ChoiceHeight(string text, int width)
    {
        int P(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
        int textHeight = TextRenderer.MeasureText(text.Length == 0 ? "Ag" : text, Font,
            new Size(Math.Max(1, width - P(40)), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height;
        return Math.Max(P(40), textHeight + P(12));
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (!_ready) return base.GetPreferredSize(proposedSize);
        int width = proposedSize.Width > 0 && proposedSize.Width < int.MaxValue ? proposedSize.Width : Math.Max(1, Width);
        int height = Padding.Vertical;
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive && Items.Count == 0)
        {
            var preview = GetPreviewChoices();
            foreach (var p in preview)
                height += ChoiceHeight(p, Math.Max(1, width - Padding.Horizontal));
            return new Size(MinimumSize.Width, height);
        }
        for (int i = FirstItemIsPlaceholder ? 1 : 0; i < Items.Count; i++)
            height += ChoiceHeight(Items[i].ToString() ?? "", Math.Max(1, width - Padding.Horizontal));
        // Docked cards provide the width. Returning the last assigned width here
        // makes an AutoSize parent grow horizontally after a DPI/section change.
        return new Size(MinimumSize.Width, height);
    }

    private void ArrangeChoices()
    {
        if (!_ready || _arranging || IsDisposed || Disposing) return;
        _arranging = true;
        try
        {
            int P(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int top = Padding.Top, width = Math.Max(1, ClientSize.Width - Padding.Horizontal);
            var choices = Choices;
            if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive && Items.Count == 0)
            {
                var preview = GetPreviewChoices();
                for (int i = 0; i < Math.Min(choices.Length, preview.Length); i++)
                {
                    int height = ChoiceHeight(choices[i].Text, width);
                    choices[i].Padding = new Padding(P(8), P(6), P(8), P(6));
                    choices[i].SetBounds(Padding.Left, top, width, height);
                    top += height;
                }
                int designTarget = Math.Max(Height, top + Padding.Bottom);
                if (Height != designTarget) Height = designTarget;
                return;
            }
            for (int i = FirstItemIsPlaceholder ? 1 : 0; i < Items.Count; i++)
            {
                int height = ChoiceHeight(Items[i].ToString() ?? "", width);
                choices[i].Padding = new Padding(P(8), P(6), P(8), P(6));
                choices[i].SetBounds(Padding.Left, top, width, height);
                top += height;
            }
            int target = top + Padding.Bottom;
            if (Height != target) Height = target;
        }
        finally { _arranging = false; }
    }

    protected override void OnLayout(LayoutEventArgs e) { base.OnLayout(e); ArrangeChoices(); }
    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); ArrangeChoices(); }
    protected override void OnDpiChangedAfterParent(EventArgs e) { base.OnDpiChangedAfterParent(e); ArrangeChoices(); }

    public sealed class ChoiceCollection : Collection<object>
    {
        private readonly RadioChoiceGroup _owner;
        internal ChoiceCollection(RadioChoiceGroup owner) => _owner = owner;
        protected override void InsertItem(int index, object item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (Count >= 8) throw new InvalidOperationException("A short choice group supports at most eight items.");
            base.InsertItem(index, item);
            if (_owner._selectedIndex >= index) _owner._selectedIndex++;
            _owner.RefreshChoices();
        }
        protected override void SetItem(int index, object item) { ArgumentNullException.ThrowIfNull(item); base.SetItem(index, item); _owner.RefreshChoices(); }
        protected override void ClearItems()
        {
            bool changed = _owner._selectedIndex != -1;
            base.ClearItems(); _owner._selectedIndex = -1; _owner.RefreshChoices();
            if (changed) _owner.SelectedIndexChanged?.Invoke(_owner, EventArgs.Empty);
        }
        protected override void RemoveItem(int index)
        {
            int previous = _owner._selectedIndex;
            base.RemoveItem(index);
            if (previous == index) _owner._selectedIndex = -1;
            else if (previous > index) _owner._selectedIndex--;
            _owner.RefreshChoices();
            if (previous != _owner._selectedIndex) _owner.SelectedIndexChanged?.Invoke(_owner, EventArgs.Empty);
        }
    }
}
