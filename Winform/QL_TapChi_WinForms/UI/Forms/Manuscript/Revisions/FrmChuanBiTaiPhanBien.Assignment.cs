using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChuanBiTaiPhanBien
{
    internal event EventHandler? AssignmentRequested;
    private ModernButton? _assignmentButton;
    private bool _assignmentNavigation = true;
    internal bool AssignmentNavigationEnabled { set { _assignmentNavigation = value; UpdateAssignmentAction(); } }
    private void ConfigureAssignmentAction()
    {
        _assignmentButton = new ModernButton { Name = "btnOpenRereviewAssignment", AutoSize = true, Margin = new Padding(0, 0, 8, 0) };
        UITheme.ApplySecondaryButton(_assignmentButton);
        _assignmentButton.Click += (_, _) => { if (_assignmentButton.Enabled) AssignmentRequested?.Invoke(this, EventArgs.Empty); };
        flpHeaderButtons.Controls.Add(_assignmentButton);
    }
    private void UpdateAssignmentAction()
    {
        if (_assignmentButton == null) return;
        bool readOnly=AuthService.CurrentWorkRole!=JournalWorkRole.Editor||_snapshot?.PackageCurrent!=true;
        _assignmentButton.Text = LanguageService.CurrentLanguage == "en" ? (readOnly?"View re-review assignments":"Assign re-reviewers") : (readOnly?"Xem phân công tái phản biện":"Phân công tái phản biện");
        _assignmentButton.Visible = _assignmentNavigation && _snapshot?.Package != null&&RereviewPackageService.GetPermissions(_snapshot).CanView;
        _assignmentButton.Enabled = !_isBusy && _recovery == Models.RereviewPackageRecovery.None && RereviewPackageService.GetPermissions(_snapshot).CanView;
    }
}
