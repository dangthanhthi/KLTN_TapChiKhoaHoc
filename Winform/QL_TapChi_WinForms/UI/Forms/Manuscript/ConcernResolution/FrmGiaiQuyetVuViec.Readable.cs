using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmGiaiQuyetVuViec
{
    private bool _resolutionLayoutReady, _fittingResolution;

    private void ConfigureReadableConcernResolution()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        pnlAuthorityCard.Visible=false;
        WorkflowWindowLayout.Attach(this);

        btnClose.Visible = lblFooterHint.Visible = false;
        int gap = EditorialDialogLayout.Px(this, 8);
        btnCloseFooter.Margin = new Padding(0, 0, gap, 0);
        btnExecute.Margin = Padding.Empty;

        foreach (var c in ControlsRecursive(this))
        {
            if (c is Label l)
            {
                l.Font = new Font("Segoe UI", 11F, l.Font.Bold ? FontStyle.Bold : FontStyle.Regular);
            }
            else if (c is TextBox or CheckBox or RadioButton or ComboBox or TabControl or ListBox)
            {
                c.Font = new Font("Segoe UI", 11F);
            }
            else if (c is Button b)
            {
                b.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                b.AutoSize = false;
                b.Height = EditorialDialogLayout.Px(this, 40);
                b.Margin = new Padding(0, 0, gap, 0);
                void SizeButton()
                {
                    b.Width = TextRenderer.MeasureText(b.Text, b.Font).Width + b.Padding.Horizontal + EditorialDialogLayout.Px(this, 24);
                    StyleResolutionButton(b);
                }
                b.TextChanged += (_, _) => { SizeButton(); FitReadableConcernResolution(); };
                b.EnabledChanged += (_, _) => StyleResolutionButton(b);
                SizeButton();
            }
        }

        ReadableTabs.Apply(this);
        lblAuthorityStatus.Visible=false;
        foreach(var box in new[]{txtProcessBasis,txtResponseNote})
        {
            box.TextChanged+=(_,_)=>FitReadableConcernResolution();
            box.SizeChanged+=(_,_)=>FitReadableConcernResolution();
        }
        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F);
        foreach (var counter in new[] { lblProcessBasisCounter, lblResponseNoteCounter, lblFindingsCounter, lblAuthorMessageCounter, lblNoteCounter })
            counter.Font = new Font("Segoe UI", 11F);

        foreach (var table in new[] { tblIntakeInfo, tblSourceMeta })
        {
            MetadataTableLayout.Configure(table);
            table.ColumnStyles[0].SizeType = SizeType.Absolute;
            table.ColumnStyles[0].Width = EditorialDialogLayout.Px(this, 220);
            foreach (var label in table.Controls.OfType<Label>())
            {
                label.Font = new Font("Segoe UI", 11F, table.GetColumn(label) == 0 ? FontStyle.Bold : FontStyle.Regular);
                label.ForeColor = Color.FromArgb(30, 41, 59);
            }
        }

        foreach (var l in new[]
        {
            lblIntakeDetailsTitle, lblSourceDetailsTitle, lblAuthorityTitle,
            lblProcessBasisCardTitle, lblFindingsCardTitle, lblEvidenceCardTitle,
            lblActionCardTitle, lblActionsHeader, lblHistDetailTitle
        })
        {
            l.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        }

        foreach (var g in new[] { dgvAuthors, dgvTasks, dgvActions })
        {
            g.Font = new Font("Segoe UI", 11F);
            g.DefaultCellStyle.Font = g.Font;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            g.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            g.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 42);
        }

        pnlHeader.AutoSize = pnlFooter.AutoSize = false;
        flpHeaderBadges.Dock = flpHeaderButtons.Dock = lblArticleTitle.Dock = lblArticleCodeAndStatus.Dock = DockStyle.None;
        flpHeaderBadges.AutoSize = flpHeaderButtons.AutoSize = false;
        flpHeaderButtons.WrapContents = false;

        flpFooterButtons.Dock = DockStyle.None;
        flpFooterButtons.AutoSize = false;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        flpFooterButtons.Controls.SetChildIndex(btnCloseFooter,flpFooterButtons.Controls.Count-1);

        EditorialNotificationLayout.Attach(this, btnRetry,
            (pnlRecoveryBanner, lblRecoveryMessage),
            (pnlErrorBanner, lblErrorMessage),
            (pnlOutcomeBanner, lblOutcomeMessage),
            (pnlNoticeBanner, lblNoticeMessage));

        _resolutionLayoutReady = true;
        Shown += (_, _) => FitReadableConcernResolution();
        Resize += (_, _) => FitReadableConcernResolution();
        lblArticleTitle.TextChanged += (_, _) => FitReadableConcernResolution();
        lblArticleCodeAndStatus.TextChanged += (_, _) => FitReadableConcernResolution();
        
        FitReadableConcernResolution();
    }

    private static string ResolutionActionCaption(string? outcome,bool en)=>outcome switch
    {
        "RejectForViolation"=>en?"Reject manuscript":"Từ chối bài",
        "CloseNoAction"=>en?"Close concern":"Kết thúc phản ánh",
        "UpholdDecision"=>en?"Uphold decision":"Giữ quyết định",
        "ReopenDecision"=>en?"Reconsider decision":"Xem xét lại quyết định",
        "ResumeAfterRemedy"=>en?"Resume processing":"Tiếp tục xử lý",
        "KeepSuspended"=>en?"Continue verification":"Tạm dừng để kiểm tra thêm",
        _=>en?"Confirm decision":"Xác nhận quyết định"
    };
    private void StyleResolutionButton(Button b)
    {
        bool primary = b == btnExecute;
        bool danger = primary && GetSelectedAction() == "Decide" && GetSelectedDecisionOutcome() == "RejectForViolation";
        bool success = false;
        Color fill = danger ? Color.FromArgb(220, 38, 38) : success ? Color.FromArgb(21, 128, 61) : ButtonPalette.Primary;
        Color hover = danger ? Color.FromArgb(185, 28, 28) : success ? Color.FromArgb(22, 101, 52) : ButtonPalette.PrimaryHover;
        Color down = danger ? Color.FromArgb(153, 27, 27) : success ? Color.FromArgb(20, 83, 45) : ButtonPalette.PrimaryPressed;

        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 1;
        b.BackColor = !b.Enabled ? Color.FromArgb(241, 245, 249) : primary ? fill : Color.White;
        b.ForeColor = !b.Enabled ? Color.FromArgb(100, 116, 139) : primary ? Color.White : Color.FromArgb(30, 41, 59);
        b.FlatAppearance.BorderColor = primary && b.Enabled ? fill : Color.FromArgb(203, 213, 225);
        b.FlatAppearance.MouseOverBackColor = primary ? hover : Color.FromArgb(232, 243, 252);
        b.FlatAppearance.MouseDownBackColor = primary ? down : Color.FromArgb(211, 232, 249);
    }

    private void FitReadableConcernResolution()
    {
        if (!_resolutionLayoutReady || _fittingResolution || IsDisposed) return;
        _fittingResolution = true;
        try
        {
            int P(int n) => EditorialDialogLayout.Px(this, n);
            foreach(var box in new[]{txtProcessBasis,txtResponseNote})
            {
                int textHeight=TextRenderer.MeasureText(string.IsNullOrEmpty(box.Text)?"Ag":box.Text,box.Font,new Size(Math.Max(P(100),box.ClientSize.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.TextBoxControl).Height+P(20);
                int height=Math.Clamp(textHeight,P(112),P(260));
                if(box.Height!=height)box.Height=height;
                box.ScrollBars=textHeight>P(260)?ScrollBars.Vertical:ScrollBars.None;
            }
            int w = Math.Max(P(300), pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal);
            flpHeaderButtons.SetBounds(pnlHeader.ClientSize.Width - pnlHeader.Padding.Right - btnReload.Width,
                pnlHeader.Padding.Top, btnReload.Width, btnReload.Height);
            flpHeaderBadges.SetBounds(pnlHeader.Padding.Left, pnlHeader.Padding.Top,
                Math.Max(P(100), w - btnReload.Width - P(12)), flpHeaderBadges.Height);
            flpHeaderBadges.Height = flpHeaderBadges.GetPreferredSize(new Size(flpHeaderBadges.Width, 0)).Height;

            lblArticleTitle.MaximumSize = Size.Empty;
            lblArticleTitle.Location = new Point(pnlHeader.Padding.Left, Math.Max(flpHeaderBadges.Bottom, flpHeaderButtons.Bottom) + P(8));
            EditorialDialogLayout.Wrap(lblArticleTitle, w);
            lblArticleCodeAndStatus.Location = new Point(pnlHeader.Padding.Left, lblArticleTitle.Bottom + P(4));
            EditorialDialogLayout.Wrap(lblArticleCodeAndStatus, w);
            pnlHeader.Height = lblArticleCodeAndStatus.Bottom + pnlHeader.Padding.Bottom;

            WorkflowActionLayout.Footer(pnlFooter,flpFooterButtons,lblFooterHint,_snapshot!=null);
        }
        finally
        {
            _fittingResolution = false;
        }
    }
}
