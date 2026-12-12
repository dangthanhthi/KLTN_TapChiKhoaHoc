using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmCatAnhDaiDienDialog
{
    private void ConfigureCropLayout()
    {
        FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimumSize = new Size(680, 600); Size = new Size(820, 760);
        tbZoom.Minimum = 100; tbZoom.Maximum = 400; tbZoom.Value = 100; tbZoom.TickFrequency = 50; tbZoom.SmallChange = 5; tbZoom.LargeChange = 25;
        AccountDialogLayout.Shell(this, pnlHeader, lblTitle, lblSubtitle, pnlFooter, btnSave, btnCancel);
        pnlToolbar.SizeChanged += (_, _) => LayoutCropToolbar();
        pbCanvas.MouseCaptureChanged += (_, _) => { if (!pbCanvas.Capture) _isDragging = false; };
        LayoutCropToolbar();
    }
    private void LayoutCropToolbar()
    {
        if (IsDisposed) return;
        int P(int size) => EditorialDialogLayout.Px(this, size);
        foreach (var button in new[] { btnZoomOut, btnZoomIn, btnRotate, btnCenter }) AccountDialogLayout.Button(button);
        pnlToolbar.Height = P(64);
        btnZoomOut.Width = btnZoomIn.Width = P(44);
        btnZoomOut.Location = new Point(P(12), P(12));
        btnCenter.Location = new Point(pnlToolbar.ClientSize.Width - P(12) - btnCenter.Width, P(12));
        btnRotate.Location = new Point(btnCenter.Left - P(8) - btnRotate.Width, P(12));
        btnZoomIn.Location = new Point(btnRotate.Left - P(12) - btnZoomIn.Width, P(12));
        tbZoom.SetBounds(btnZoomOut.Right + P(8), P(14), Math.Max(P(100), btnZoomIn.Left - btnZoomOut.Right - P(16)), P(40));
    }
}
