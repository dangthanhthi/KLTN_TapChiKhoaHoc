namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmCheBanBanInThu
{
    // Paint the whole window off-screen before showing it, so scrolling the long proof page does not leave
    // half-drawn cards and text behind.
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
        QL_TapChi_WinForms.UI.Styles.ScrollSmoothing.Attach(pnlDossierScroll, pnlProductionScroll);
}
