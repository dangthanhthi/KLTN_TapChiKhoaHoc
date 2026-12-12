namespace QL_TapChi_WinForms.UI.Workflow;

internal sealed class WorkflowInputDraft
{
    private readonly Dictionary<Control, object?> baseline = new();

    internal void Accept(params Control[] controls)
    {
        baseline.Clear();
        foreach (var control in controls) baseline[control] = Value(control);
    }

    internal Action CaptureChanges() => Capture(baseline.Keys.Where(c => !Equals(baseline[c], Value(c))).ToArray());

    internal static Action Capture(params Control[] controls)
    {
        var values = controls.Select(c => (Control: c, Value: Value(c))).ToArray();
        return () =>
        {
            foreach (var (control, value) in values)
            {
                if (control.IsDisposed) continue;
                switch (control)
                {
                    case TextBoxBase text: text.Text = (string?)value ?? ""; break;
                    case CheckBox check: check.CheckState = (CheckState)value!; break;
                    case RadioButton radio: radio.Checked = (bool)value!; break;
                    case DateTimePicker date when (DateTime)value! >= date.MinDate && (DateTime)value! <= date.MaxDate:
                        date.Value = (DateTime)value!; break;
                    case NumericUpDown number when (decimal)value! >= number.Minimum && (decimal)value! <= number.Maximum:
                        number.Value = (decimal)value!; break;
                    case ComboBox combo:
                        var item = combo.Items.Cast<object>().FirstOrDefault(x => x.ToString() == (string?)value);
                        if (item != null) combo.SelectedItem = item;
                        else if (value == null) combo.SelectedIndex = -1;
                        else if (combo.DropDownStyle != ComboBoxStyle.DropDownList) combo.Text = (string)value;
                        break;
                }
            }
        };
    }

    private static object? Value(Control control) => control switch
    {
        TextBoxBase text => text.Text,
        CheckBox check => check.CheckState,
        RadioButton radio => radio.Checked,
        DateTimePicker date => date.Value,
        NumericUpDown number => number.Value,
        ComboBox combo => combo.SelectedItem?.ToString() ?? (combo.DropDownStyle == ComboBoxStyle.DropDownList ? null : combo.Text),
        _ => throw new ArgumentException("Unsupported draft input.", nameof(control))
    };
}
