using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Views;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMain
{
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (AuthService.IsLoggedIn && _currentView is UcQuanLyChuyenNganh category && !category.CanLeaveCategoryWorkspace())
            e.Cancel = true;
        base.OnFormClosing(e);
    }
}
