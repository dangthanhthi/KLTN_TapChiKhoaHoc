using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private bool _loadingCategorySource;
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!DesignMode && !QL_TapChi_WinForms.UI.UiDesignMode.IsActive) LoadCategories();
    }

    private async Task LoadCategorySourceAsync()
    {
        if (_loadingCategorySource || IsDisposed || !IsHandleCreated || !AuthService.IsLoggedIn) return;
        _loadingCategorySource = true;
        var pin = new NguoiDungService.SelfProfilePin();
        try
        {
            var categories = await Task.Run(() => ChuyenNganhService.GetAllChuyenNganh(requireSuccess: true).ToArray());
            if (IsDisposed || !IsHandleCreated || !pin.IsCurrent) return;
            _categorySource = categories;
            LoadCategories();
        }
        catch (Exception)
        {
            // Do not cache a failed read as an empty catalogue. The next refresh can retry.
        }
        finally { _loadingCategorySource = false; }
    }
}
