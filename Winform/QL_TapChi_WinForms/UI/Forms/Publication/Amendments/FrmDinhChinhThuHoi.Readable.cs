using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmDinhChinhThuHoi
{
    private bool _amendmentLayoutReady, _fittingAmendment;
    private Button? _viewDossierButton;
    private Panel? _amendmentActionRow;

    private void ConfigureReadablePublicationAmendment()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        pnlAuthorityCard.Visible=false;
        WorkflowWindowLayout.Attach(this);
        pnlPublishedScroll.Padding = new Padding(EditorialDialogLayout.Px(this, 12));
        pnlPublishedCard.Padding = pnlAuthorsCard.Padding = new Padding(EditorialDialogLayout.Px(this, 16));
        pnlOriginalPdfRow.AutoSize = false;
        flpOriginalPdfButtons.Dock = lblOriginalPdfInfo.Dock = DockStyle.None;
        flpOriginalPdfButtons.AutoSize = false;
        flpOriginalPdfButtons.WrapContents = false;
        btnOpenOriginalPdf.Margin = new Padding(0, 0, EditorialDialogLayout.Px(this, 8), 0);
        btnDownloadOriginalPdf.Margin = Padding.Empty;
        pnlOriginalPdfRow.SizeChanged += (_, _) => FitReadablePublicationAmendment();
        pnlOriginalPdfRow.VisibleChanged += (_, _) => FitReadablePublicationAmendment();

        btnClose.Visible = lblFooterHint.Visible = false;
        int gap = EditorialDialogLayout.Px(this, 8);
        btnCloseFooter.Margin = new Padding(0, 0, gap, 0);
        btnNewDossier.Margin = new Padding(0, 0, gap, 0);
        btnExecute.Margin = Padding.Empty;
        _viewDossierButton = new QL_TapChi_WinForms.UI.Components.ActionButton
        {
            Name = "btnViewDossier", Text = "Mở hồ sơ xử lý", BackColor = ButtonPalette.Primary,
            ForeColor = Color.White, Margin = Padding.Empty, Visible = false
        };
        _viewDossierButton.Click += (_, _) => tabControl.SelectedTab = tabDossier;
        _amendmentActionRow=new Panel{Name="pnlAmendmentActionRow",BackColor=Color.White};
        pnlHeader.Controls.Add(_amendmentActionRow);
        flpHeaderButtons.Parent=flpHeaderBadges.Parent=_amendmentActionRow;
        flpHeaderButtons.Controls.Add(_viewDossierButton);
        foreach (var card in new[] { pnlKindCard, pnlAuthorityCard, pnlProcessBasisCard, pnlFindingsCard,
            pnlEvidenceCard, pnlPublicBlockCard, pnlAuthorMessageCard, pnlActionCard })
        {
            card.Padding = new Padding(EditorialDialogLayout.Px(this, 12));
            card.Margin = new Padding(0, 0, 0, EditorialDialogLayout.Px(this, 8));
        }

        foreach (var c in ControlsRecursive(this))
        {
            if (c is Label l)
            {
                l.UseMnemonic = false;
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
                    StyleAmendmentButton(b);
                }
                b.TextChanged += (_, _) => { SizeButton(); FitReadablePublicationAmendment(); };
                b.EnabledChanged += (_, _) => StyleAmendmentButton(b);
                b.VisibleChanged += (_, _) => FitReadablePublicationAmendment();
                SizeButton();
            }
        }

        ReadableTabs.Apply(tabControl);

        lblArticleTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblArticleTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        foreach (var table in new[] { tblPublishedMeta, tblHistoryMeta })
        {
            MetadataTableLayout.Configure(table);
        }

        if (tblPublishedMeta != null)
        {
            tblPublishedMeta.ColumnStyles[0].SizeType = SizeType.Absolute;
            tblPublishedMeta.ColumnStyles[0].Width = EditorialDialogLayout.Px(this, 170);
            foreach (var label in tblPublishedMeta.Controls.OfType<Label>())
            {
                label.Font = new Font("Segoe UI", 11F, tblPublishedMeta.GetColumn(label) == 0 ? FontStyle.Bold : FontStyle.Regular);
                label.ForeColor = Color.FromArgb(30, 41, 59);
            }
        }

        if (tblHistoryMeta != null)
        {
            tblHistoryMeta.ColumnStyles[0].SizeType = SizeType.Absolute;
            tblHistoryMeta.ColumnStyles[0].Width = EditorialDialogLayout.Px(this, 220);
            foreach (var label in tblHistoryMeta.Controls.OfType<Label>())
            {
                label.Font = new Font("Segoe UI", 11F, tblHistoryMeta.GetColumn(label) == 0 ? FontStyle.Bold : FontStyle.Regular);
                label.ForeColor = Color.FromArgb(30, 41, 59);
            }
        }

        foreach (var l in new Control?[]
        {
            lblPublishedBasisTitle, lblOriginalPdfSectionTitle, lblAuthorsTitle,
            lblAuthorityTitle, lblProcessBasisCardTitle, lblFindingsCardTitle,
            lblEvidenceTitle, lblAuthorMessageCardTitle, lblActionCardTitle,
            lblHistoryDetailTitle
        }.OfType<Label>())
        {
            l.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        }

        foreach (var g in new[] { dgvAuthors, dgvActions })
        {
            if (g == null) continue;
            g.Font = new Font("Segoe UI", 11F);
            g.DefaultCellStyle.Font = g.Font;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            g.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            g.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 42);
        }

        pnlHeader.AutoSize = pnlFooter.AutoSize = false;
        flpHeaderBadges.Dock = flpHeaderButtons.Dock = lblArticleTitle.Dock = lblArticleCodeAndStatus.Dock = DockStyle.None;
        flpHeaderBadges.AutoSize = flpHeaderButtons.AutoSize = false;
        flpHeaderBadges.WrapContents = true;
        flpHeaderButtons.WrapContents = false;

        flpFooterButtons.Dock = DockStyle.None;
        flpFooterButtons.AutoSize = false;
        flpFooterButtons.Padding = Padding.Empty;
        flpFooterButtons.WrapContents = false;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        flpFooterButtons.Controls.SetChildIndex(btnCloseFooter,flpFooterButtons.Controls.Count-1);
        pnlFooter.AutoSize=false;

        EditorialNotificationLayout.Attach(this, btnRetry,
            (pnlRecoveryBanner, lblRecoveryMessage),
            (pnlErrorBanner, lblErrorMessage),
            (pnlOutcomeBanner, lblOutcomeMessage),
            (pnlNoticeBanner, lblNoticeMessage));

        foreach(var title in pnlHistoryDetailCard.Controls.OfType<Label>())
        {
            title.AutoSize=false;title.TextAlign=ContentAlignment.MiddleLeft;
            void FitTitle(){EditorialDialogLayout.Wrap(title,Math.Max(1,pnlHistoryDetailCard.ClientSize.Width-pnlHistoryDetailCard.Padding.Horizontal));}
            pnlHistoryDetailCard.SizeChanged+=(_,_)=>FitTitle();title.TextChanged+=(_,_)=>FitTitle();FitTitle();
        }
        _amendmentLayoutReady = true;
        Shown += (_, _) => FitReadablePublicationAmendment();
        Resize += (_, _) => FitReadablePublicationAmendment();
        lblArticleTitle.TextChanged += (_, _) => FitReadablePublicationAmendment();
        lblArticleCodeAndStatus.TextChanged += (_, _) => FitReadablePublicationAmendment();
    }

    private void StyleAmendmentButton(Button b)
    {
        if (b == null) return;
        if(b is UI.Components.ActionButton actionButton)actionButton.UseConfiguredColors=true;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 1;

        if (!b.Enabled)
        {
            b.BackColor = Color.FromArgb(241, 245, 249);
            b.ForeColor = Color.FromArgb(100, 116, 139);
            b.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            return;
        }

        if (b == btnExecute)
        {
            string action = GetSelectedAction();
            string kind = GetSelectedKind();
            if (kind == "Retraction" && (action == "Approve" || action == "Publish"))
            {
                // Destructive / Retraction / Return: Danger Red
                b.BackColor = Color.FromArgb(220, 38, 38);
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            }
            else if (action == "Approve" || action == "Publish")
            {
                // Positive finalize: Green
                b.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
                b.FlatAppearance.MouseOverBackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
                b.FlatAppearance.MouseDownBackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryPressed;
            }
            else
            {
                // Normal Save / Submit: Blue
                b.BackColor = ButtonPalette.Primary;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = ButtonPalette.PrimaryHover;
                b.FlatAppearance.MouseOverBackColor = ButtonPalette.PrimaryHover;
                b.FlatAppearance.MouseDownBackColor = ButtonPalette.PrimaryPressed;
            }
        }
        else if (b == btnCloseFooter || b == btnClose || b == _viewDossierButton)
        {
            b.BackColor = Color.White;
            b.ForeColor = Color.FromArgb(30, 41, 59);
            b.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
        }
        else
        {
            b.BackColor = Color.White;
            b.ForeColor = ButtonPalette.Primary;
            b.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 249, 255);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 242, 254);
        }
    }

    private void FitReadablePublicationAmendment()
    {
        if (!_amendmentLayoutReady || _fittingAmendment || IsDisposed) return;
        _fittingAmendment = true;
        try
        {
            int pad = EditorialDialogLayout.Px(this, 16);
            int clientW = ClientSize.Width;
            int availW = Math.Max(100, clientW - pad * 2);
            if (pnlOriginalPdfRow.Visible)
            {
            int pdfGap = EditorialDialogLayout.Px(this, 8);
            int pdfButtonsWidth = btnOpenOriginalPdf.Width + btnDownloadOriginalPdf.Width + pdfGap;
            int pdfHeight = Math.Max(btnOpenOriginalPdf.Height, btnDownloadOriginalPdf.Height);
            pnlOriginalPdfRow.Height = pdfHeight + pdfGap * 2;
            flpOriginalPdfButtons.SetBounds(Math.Max(pdfGap, pnlOriginalPdfRow.ClientSize.Width - pdfButtonsWidth - pdfGap), pdfGap, pdfButtonsWidth, pdfHeight);
            lblOriginalPdfInfo.SetBounds(pdfGap, pdfGap, Math.Max(1, flpOriginalPdfButtons.Left - pdfGap * 2), pdfHeight);
            flpOriginalPdfButtons.BringToFront();
            }

            // Position header elements
            pnlHeader.Padding = new Padding(pad, pad, pad, EditorialDialogLayout.Px(this, 8));
            _amendmentActionRow!.SetBounds(pad,pad,availW,_amendmentActionRow.Height);
            WorkflowActionLayout.Header(_amendmentActionRow,flpHeaderBadges,flpHeaderButtons);
            int titleY=_amendmentActionRow.Bottom+EditorialDialogLayout.Px(this,6);
            lblArticleTitle.MaximumSize = lblArticleCodeAndStatus.MaximumSize = Size.Empty;
            int titleH = TextRenderer.MeasureText(lblArticleTitle.Text, lblArticleTitle.Font, new Size(availW, int.MaxValue), TextFormatFlags.WordBreak).Height;
            lblArticleTitle.Bounds = new Rectangle(pad, titleY, availW, Math.Max(EditorialDialogLayout.Px(this, 28), titleH));

            int codeY = lblArticleTitle.Bottom + EditorialDialogLayout.Px(this, 4);
            int codeH = TextRenderer.MeasureText(lblArticleCodeAndStatus.Text, lblArticleCodeAndStatus.Font, new Size(availW, int.MaxValue), TextFormatFlags.WordBreak).Height;
            lblArticleCodeAndStatus.Bounds = new Rectangle(pad, codeY, availW, Math.Max(EditorialDialogLayout.Px(this, 20), codeH));

            pnlHeader.Height = lblArticleCodeAndStatus.Bottom + EditorialDialogLayout.Px(this, 8);

            // Footer layout
            pnlFooter.Padding = new Padding(pad, EditorialDialogLayout.Px(this, 12), pad, EditorialDialogLayout.Px(this, 12));
            WorkflowActionLayout.Footer(pnlFooter,flpFooterButtons,lblFooterHint,_snapshot!=null);
        }
        finally
        {
            _fittingAmendment = false;
        }
    }

    private static System.Collections.Generic.IEnumerable<Control> ControlsRecursive(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            yield return c;
            foreach (Control child in ControlsRecursive(c))
                yield return child;
        }
    }
}
