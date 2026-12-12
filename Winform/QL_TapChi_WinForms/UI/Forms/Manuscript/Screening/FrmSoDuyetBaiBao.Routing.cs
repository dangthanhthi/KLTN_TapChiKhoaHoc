using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmSoDuyetBaiBao
{
    private readonly RadioButton _rdoRequestSupplement = new() { AutoSize = true, Name = "rdoRequestSupplement",
        Margin = new Padding(0, 4, 0, 4), Font = new Font("Segoe UI", 12F) };
    private readonly FlowLayoutPanel _routingFields = new() { Dock = DockStyle.Top, AutoSize = true,
        FlowDirection = FlowDirection.TopDown, WrapContents = false, Name = "pnlRoutingFields", Padding = new Padding(0, 4, 0, 8) };
    private readonly Label _dueLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 12F) };
    private readonly DateTimePicker _supplementDue = new() { Name = "dtpSupplementDue", Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy", Width = 180, Font = new Font("Segoe UI", 12F), Value = DateTime.Today.AddDays(7) };
    private readonly TextBox _evidencePath = new() { Name = "txtScreeningEvidencePath", Width = 300, Font = new Font("Segoe UI", 12F), ReadOnly = true };
    private readonly ModernButton _chooseEvidence = new() { Name = "btnChooseScreeningEvidence", AutoSize = true, Font = new Font("Segoe UI", 12F) };

    private void ConfigureRoutingFields()
    {
        flpRecommendations.Controls.Add(_rdoRequestSupplement);
        _routingFields.Controls.Add(_dueLabel);
        _routingFields.Controls.Add(_supplementDue);
        _routingFields.Controls.Add(_evidencePath);
        _routingFields.Controls.Add(_chooseEvidence);
        pnlStep2Proposal.Controls.Add(_routingFields);
        pnlStep2Proposal.Controls.SetChildIndex(_routingFields, pnlStep2Proposal.Controls.GetChildIndex(flpRecommendations));
        UITheme.ApplySecondaryButton(_chooseEvidence);
        _rdoRequestSupplement.CheckedChanged += OnDraftControlChanged;
        _supplementDue.ValueChanged += OnDraftControlChanged;
        _evidencePath.TextChanged += OnDraftControlChanged;
        _chooseEvidence.Click += (_, _) =>
        {
            if (_isBusy || _reloadRequired || _access?.CanEditLocalDraft != true) return;
            using var dialog = new OpenFileDialog { Filter = "Evidence (*.pdf;*.docx;*.doc)|*.pdf;*.docx;*.doc|All files (*.*)|*.*", CheckFileExists = true };
            if (dialog.ShowDialog(this) == DialogResult.OK) _evidencePath.Text = dialog.FileName;
        };
        UpdateRoutingFields();
    }

    private void UpdateRoutingFields()
    {
        bool en = Services.LanguageService.CurrentLanguage == "en";
        _rdoRequestSupplement.Text = en ? "Request author supplement" : "Yêu cầu tác giả bổ sung hồ sơ";
        _dueLabel.Text = en ? "Supplement deadline:" : "Hạn tác giả bổ sung:";
        _chooseEvidence.Text = en ? "Select evidence…" : "Chọn bằng chứng…";
        _dueLabel.Visible = _supplementDue.Visible = _rdoRequestSupplement.Checked;
        _evidencePath.Visible = _chooseEvidence.Visible = rdoRequestException.Checked;
        bool editable = !_isBusy && !_reloadRequired && _access?.CanEditLocalDraft == true;
        _rdoRequestSupplement.Enabled = _supplementDue.Enabled = _chooseEvidence.Enabled = editable;
    }

    private void ClearRoutingFields()
    {
        _rdoRequestSupplement.Checked = false;
        _supplementDue.Value = DateTime.Today.AddDays(7);
        _evidencePath.Clear();
        UpdateRoutingFields();
    }
}
