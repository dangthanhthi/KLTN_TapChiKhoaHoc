namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiSoTapChi
{
    // Paint the whole window off-screen first so scrolling the long issue page does not tear.
    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
            return parameters;
        }
    }

    private void ConfigureSmoothScrolling() =>
        QL_TapChi_WinForms.UI.Styles.ScrollSmoothing.Attach(pnlCompositionScroll, pnlVerificationScroll);
}
