using System.ComponentModel;

namespace QL_TapChi_WinForms.UI.Components
{
    // Keep the field compact while allowing the native dropdown to show complete labels.
    // Measure on every opening because items, DisplayMember, language and DPI may change.
    public class ContentComboBox : ComboBox
    {
        private ToolTip? _selectionTip;

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (DroppedDown)
            {
                base.OnMouseWheel(e);
                return;
            }

            // Scrolling a form must not silently change its selected issue or category.
            if (e is HandledMouseEventArgs handled) handled.Handled = true;
            MouseWheelScrollRouter.ScrollParents(this, e.Delta);
        }

        protected override void OnDropDown(EventArgs e)
        {
            FitDropDownToContent();
            base.OnDropDown(e);
            FitDropDownToContent();
        }

        private void FitDropDownToContent()
        {
            if (IsDisposed || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            int textWidth = 0;
            foreach (var item in Items)
            {
                textWidth = Math.Max(textWidth, TextRenderer.MeasureText(GetItemText(item), Font, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Width);
            }
            int inset = (int)Math.Ceiling(20 * DeviceDpi / 96.0);
            int screenWidth = Math.Max(1, Screen.FromControl(this).WorkingArea.Width - inset);
            int desired = textWidth + inset + SystemInformation.VerticalScrollBarWidth;
            DropDownWidth = Math.Min(screenWidth, Math.Max(Width, desired));
            UpdateSelectionTip();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _selectionTip ??= new ToolTip { InitialDelay = 400, ReshowDelay = 100, AutoPopDelay = 20000, ShowAlways = true };
                UpdateSelectionTip();
            }
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            UpdateSelectionTip();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            UpdateSelectionTip();
        }

        private void UpdateSelectionTip()
        {
            _selectionTip?.SetToolTip(this, SelectedItem != null ? GetItemText(SelectedItem) : Text);
            AccessibleDescription = SelectedItem != null ? GetItemText(SelectedItem) : Text;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _selectionTip?.Dispose();
            base.Dispose(disposing);
        }
    }
}
