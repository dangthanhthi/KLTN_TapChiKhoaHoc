using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmSoDuyetBaiBao
{
    private bool _fitting;
    private bool _fitQueued;
    private bool _showScreeningRequirements;
    private Panel? _similarityPercentFrame;
    private Panel? _similarityReportFrame;

    private Panel FrameSimilarityInput(TextBox input)
    {
        var parent = input.Parent!;
        int index = parent.Controls.GetChildIndex(input);
        var frame = new Panel { Name = input.Name + "Frame", BackColor = input.BackColor };
        parent.Controls.Add(frame);
        input.Parent = frame;
        parent.Controls.SetChildIndex(frame, index);
        input.BorderStyle = BorderStyle.None;
        input.Dock = DockStyle.None;
        input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        input.Margin = Padding.Empty;
        frame.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.BorderColorStrong);
            e.Graphics.DrawRectangle(pen, 0, 0, Math.Max(0, frame.Width - 1), Math.Max(0, frame.Height - 1));
        };
        frame.SizeChanged += (_, _) => FitSimilarityInput(frame, input);
        return frame;
    }

    private void FitSimilarityInput(Panel frame, TextBox input)
    {
        int inset = (int)Math.Round(12 * DeviceDpi / 96.0);
        input.SetBounds(inset, Math.Max(0, (frame.ClientSize.Height - input.PreferredHeight) / 2),
            Math.Max(1, frame.ClientSize.Width - inset * 2), input.PreferredHeight);
    }

    private void ConfigureReadableTypography(Control root)
    {
        foreach (Control control in root.Controls)
        {
            if (control is Label label && label != lblTitleVi && label != lblTitleEn
                && label != lblArticleCode && label != lblArticleStatus && label.Font.SizeInPoints >= 12)
                label.Font = new Font("Segoe UI", label.Font.Bold ? 12.5F : 11F, label.Font.Style);
            else if (control is TextBox or CheckBox or RadioButton or DateTimePicker)
                control.Font = new Font("Segoe UI", 11F, control.Font.Style);
            ConfigureReadableTypography(control);
        }
    }

    private void ConfigureResponsiveDossier()
    {
        lblSimilarityCheckerTitle.Visible = txtSimilarityCheckerName.Visible = false;
        _similarityPercentFrame = FrameSimilarityInput(txtSimilarityPercent);
        _similarityReportFrame = FrameSimilarityInput(txtSimilarityReportPath);
        tlpReportRow.Controls.Add(_similarityReportFrame, 0, 0);
        tlpReportRow.RowCount = 1;
        _similarityReportFrame.Dock = DockStyle.Fill;
        pnlPercentRow.WrapContents = true;
        lblStep3Desc.Visible = false;
        lblStep3Notice.Font = new Font("Segoe UI", 11F);
        lblStep3Notice.ForeColor = ButtonPalette.Primary;
        pnlStep3Notice.BackColor = Color.White;
        lblStep3Notice.Cursor = Cursors.Hand;
        lblStep3Notice.TabStop = true;
        lblStep3Notice.AccessibleRole = AccessibleRole.Link;
        lblStep3Notice.Click += (_, _) => { _showScreeningRequirements = !_showScreeningRequirements; UpdateStep3Summary(); QueueDossierLayout(); };
        lblStep3Notice.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
            { _showScreeningRequirements = !_showScreeningRequirements; UpdateStep3Summary(); QueueDossierLayout(); e.Handled = true; }
        };
        ReadOnlyDocumentLayout.Configure(txtAbstract);
        // Article progress is shared by all dossiers at the form root.
        flpHeaderRight.Controls.Remove(stepperControl);
        stepperControl.Visible = false;
        lblWorkflowStageTitle.Visible = false;

        pnlHeader.Controls.Clear();
        foreach (Control control in new Control[] { lblLoadError, stepperControl, lblWorkflowStageTitle, tlpHeaderMeta,
            lblTitleEn, lblTitleVi, tlpHeaderTop }) pnlHeader.Controls.Add(control);
        tlpHeaderTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpHeaderTop.MinimumSize = Size.Empty;
        flpHeaderRight.WrapContents = false;
        flpBadges.WrapContents = true;
        foreach (var label in new[] { lblTitleVi, lblTitleEn, lblSubmitter, lblField, lblLoadError,
            lblWorkflowStageTitle, lblKeywords, lblCoauthorsList, lblHistoryList, lblActionAvailability,
            lblStep0Title, lblStep0Desc, lblStep0Notice, lblStep1Title, lblStep1Desc,
            lblOpenSimilarityDesc, lblSimilarityCheckerTitle, lblSimilarityPercentTitle, lblPercentHint,
            lblSimilarityReportTitle, lblManualSimilarityResult, lblSaveSimilarityHint,
            lblSimilarityStatus, lblSimilarityNote, lblStep2Title, lblStep2Desc,
            lblStep3Title, lblStep3Desc, lblStep3Notice
            })
        { label.AutoSize = true; label.AutoEllipsis = false; }

        // The footer structure is owned by InitializeComponent.
        foreach (var button in new[] { btnClose, btnBack, btnNext, btnSubmit, btnRequestSupplement,
            btnReload, btnOpenFile, btnDownloadFile, btnAbstractVi, btnAbstractEn,
            btnOpenSimilarityWebsite, btnSelectSimilarityReport, btnSaveSimilarity })
        { button.AutoSize = false; button.Height = 38; }
        foreach (var header in new[] { tlpFilesHeader, tlpAbstractHeader })
        { header.AutoSize = true; header.AutoSizeMode = AutoSizeMode.GrowAndShrink; }
        flpFilesActions.WrapContents = false;
        flpAbstractToggles.WrapContents = false;
        tlpFilesHeader.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);
        tlpFilesHeader.ColumnStyles[1] = new ColumnStyle(SizeType.Absolute, 250);
        tlpAbstractHeader.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);
        tlpAbstractHeader.ColumnStyles[1] = new ColumnStyle(SizeType.Absolute, 190);
        tlpFilesHeader.MinimumSize = new Size(0, 46);
        tlpAbstractHeader.MinimumSize = new Size(0, 46);
        lblFilesCardTitle.AutoSize = true;
        lblAbstractCardTitle.AutoSize = true;
        IntakeGridColumnLayout.Configure(dgvDossierFiles, "colFileName", 220,
            ("colFileType", 125), ("colFileRound", 85), ("colFileSize", 100));
        SizeChanged += (_, _) => FitDossierLayout();
        pnlLeftDossier.SizeChanged += (_, _) => FitDossierLayout();
        pnlRightScreening.SizeChanged += (_, _) => FitDossierLayout();
        pnlStepsTabBar.SizeChanged += (_, _) => QueueDossierLayout();
        foreach(var step in new[] { btnStepProfile, btnStepSimilarity, btnStepProposal })
        {
            step.TextChanged += (_, _) => QueueDossierLayout();
            step.FontChanged += (_, _) => QueueDossierLayout();
        }
        DpiChanged += (_, _) => QueueDossierLayout();
        flpRecommendations.SizeChanged += (_, _) => QueueDossierLayout();
        foreach (var panel in new Control[] { pnlStep0Profile, pnlStep1Similarity, pnlStep2Proposal,
            pnlStep3Submit, pnlFilesCard, pnlAbstractCard, pnlHeader })
            panel.SizeChanged += (_, _) => QueueDossierLayout();
        Shown += (_, _) => FitDossierLayout();
    }

    private void FitDossierLayout()
    {
        if (_fitting || IsDisposed) return;
        _fitting = true;
        try
        {
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            using var graphics = CreateGraphics();
            foreach (var label in new[] { lblArticleCode, lblArticleStatus, lblReceivedAt })
            {
                bool bold = label != lblReceivedAt;
                if (label.Font.Name != "Segoe UI" || label.Font.SizeInPoints != 11F || label.Font.Bold != bold)
                    label.Font = new Font("Segoe UI", 11F, bold ? FontStyle.Bold : FontStyle.Regular);
                label.AutoSize = false;
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.Padding = label == lblArticleStatus ? new Padding(Px(8), 0, Px(8), 0) : Padding.Empty;
                label.Margin = new Padding(0, Px(4), label == lblReceivedAt ? 0 : Px(12), Px(4));
                label.Size = new Size(TextRenderer.MeasureText(graphics, label.Text, label.Font).Width + label.Padding.Horizontal, Px(32));
            }
            var buttons = new List<Button> { btnClose, btnBack, btnNext, btnSubmit, btnRequestSupplement,
                btnReload, btnOpenFile, btnDownloadFile, btnAbstractVi, btnAbstractEn,
                btnOpenSimilarityWebsite, btnSelectSimilarityReport, btnSaveSimilarity };
            if (_chooseEvidence != null) buttons.Add(_chooseEvidence);
            foreach (var button in buttons)
            {
                if (button.Font.SizeInPoints != 11F || !button.Font.Bold)
                    button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                button.AutoSize = false;
                button.Padding = new Padding(Px(14), 0, Px(14), 0);
                button.Margin = new Padding(Px(4), 0, Px(4), 0);
                button.Size = new Size(TextRenderer.MeasureText(button.Text, button.Font, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + button.Padding.Horizontal + Px(8), Px(40));
                if (button is ModernButton modern)
                {
                    modern.UseConfiguredColors = true;
                    bool primary = button == btnNext || button == btnSubmit || button == btnSaveSimilarity;
                    modern.NormalColor = primary ? ButtonPalette.Primary : Color.White;
                    modern.HoverColor = primary ? Color.FromArgb(10, 96, 151) : UITheme.Sky050;
                    modern.PressedColor = primary ? Color.FromArgb(8, 78, 123) : UITheme.Sky100;
                    modern.BorderColor = primary ? ButtonPalette.Primary : UITheme.BorderColor;
                    modern.ForeColor = primary ? Color.White : UITheme.TextPrimary;
                }
            }
            UpdateAbstractButtons();
            int chooseWidth = TextRenderer.MeasureText(btnSelectSimilarityReport.Text,
                btnSelectSimilarityReport.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width
                + btnSelectSimilarityReport.Padding.Horizontal + Px(16);
            btnSelectSimilarityReport.Margin = new Padding(Px(4), Px(4), Px(8), Px(4));
            tlpReportRow.AutoSize = false;
            tlpReportRow.Padding = new Padding(0, 0, Px(12), 0);
            tlpReportRow.Height = Px(48);
            tlpReportRow.RowStyles[0].SizeType = SizeType.Absolute;
            tlpReportRow.RowStyles[0].Height = Px(48);
            tlpReportRow.ColumnStyles[1].SizeType = SizeType.Absolute;
            tlpReportRow.ColumnStyles[1].Width = chooseWidth + btnSelectSimilarityReport.Margin.Horizontal + Px(2);
            btnSelectSimilarityReport.MinimumSize = new Size(chooseWidth, Px(40));
            btnSelectSimilarityReport.Width = chooseWidth;
            btnSelectSimilarityReport.Dock = DockStyle.None;
            btnSelectSimilarityReport.Anchor = AnchorStyles.None;
            txtSimilarityReportPath.Dock = DockStyle.None;
            if (_similarityPercentFrame != null && _similarityReportFrame != null)
            {
                _similarityPercentFrame.Size = new Size(Px(120), Px(40));
                _similarityPercentFrame.Margin = new Padding(0, Px(4), Px(8), Px(4));
                _similarityReportFrame.Margin = new Padding(0, Px(4), Px(8), Px(4));
                _similarityReportFrame.MinimumSize = new Size(0, Px(40));
                FitSimilarityInput(_similarityPercentFrame, txtSimilarityPercent);
                FitSimilarityInput(_similarityReportFrame, txtSimilarityReportPath);
                lblPercentHint.Margin = new Padding(0, Math.Max(0, (Px(48) - lblPercentHint.Height) / 2), 0, 0);
            }

            foreach (var root in new Control[] { pnlHeader, pnlLeftDossier, pnlRightScreening, pnlFooter })
                WrapLabels(root);

            // Compute dynamic header height to prevent metadata clipping
            pnlHeader.AutoSize = false;
            pnlHeader.PerformLayout();
            int maxHeaderBottom = 0;
            foreach (Control c in pnlHeader.Controls)
            {
                if (c.Visible)
                {
                    int preferredH = c.GetPreferredSize(new Size(Math.Max(100, pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal), 0)).Height;
                    int bottom = c.Top + Math.Max(c.Height, preferredH) + c.Margin.Bottom;
                    if (bottom > maxHeaderBottom) maxHeaderBottom = bottom;
                }
            }
            pnlHeader.Height = Math.Max(130, maxHeaderBottom + pnlHeader.Padding.Bottom + 6);

            // Keep full labels at projector/laptop widths; do not shrink their font.
            var steps = new[] { btnStepProfile, btnStepSimilarity, btnStepProposal };
            foreach (var step in steps) step.Margin = new Padding(Px(2), Px(2), Px(6), Px(6));
            // Equal columns must each fit the longest caption, including the painter's inset.
            int cellWidth = steps.Max(b => TextRenderer.MeasureText(graphics, b.Text, b.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width
                + 2 * Math.Max(b.Padding.Left, Px(12)) + b.Margin.Horizontal + Px(4));
            int columns = Math.Clamp((pnlStepsTabBar.ClientSize.Width - pnlStepsTabBar.Padding.Horizontal) / Math.Max(1, cellWidth), 1, steps.Length);
            if (pnlStepsTabBar.ColumnCount != columns || pnlStepsTabBar.RowCount != (int)Math.Ceiling(3.0 / columns))
            {
                pnlStepsTabBar.SuspendLayout();
                try
                {
                    pnlStepsTabBar.Controls.Clear();
                    pnlStepsTabBar.ColumnStyles.Clear(); pnlStepsTabBar.RowStyles.Clear();
                    pnlStepsTabBar.ColumnCount = columns; pnlStepsTabBar.RowCount = (int)Math.Ceiling(3.0 / columns);
                    for (int i = 0; i < columns; i++) pnlStepsTabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
                    for (int i = 0; i < (int)Math.Ceiling(3.0 / columns); i++) pnlStepsTabBar.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(48)));
                    for (int i = 0; i < steps.Length; i++)
                    { steps[i].AutoSize = false; steps[i].Dock = DockStyle.Fill; pnlStepsTabBar.Controls.Add(steps[i], i % columns, i / columns); }
                }
                finally { pnlStepsTabBar.ResumeLayout(true); }
            }
            int tabRowHeight = Math.Max(Px(48), steps.Max(b => TextRenderer.MeasureText(graphics, b.Text, b.Font).Height + b.Margin.Vertical + Px(12)));
            foreach (RowStyle row in pnlStepsTabBar.RowStyles) row.Height = tabRowHeight;
            pnlStepsTabBar.Height = ((int)Math.Ceiling(3.0 / columns)) * tabRowHeight;
            foreach(var choice in flpRecommendations.Controls.OfType<RadioButton>())
            {
                choice.AutoSize = false;
                int width = Math.Max(Px(40), flpRecommendations.ClientSize.Width - flpRecommendations.Padding.Horizontal
                    - choice.Margin.Horizontal - Px(4));
                int textWidth = Math.Max(1, width - choice.Padding.Horizontal - Px(24));
                int textHeight = TextRenderer.MeasureText(graphics, choice.Text, choice.Font,
                    new Size(textWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                choice.Size = new Size(width, Math.Max(Px(32), textHeight + choice.Padding.Vertical + Px(8)));
            }
            foreach (var check in new[] { chkMetadataReviewed, chkOriginalFileReviewed, chkAttachmentsReviewed })
            {
                check.AutoSize = false;
                check.Dock = DockStyle.Top;
                check.Padding = new Padding(0, 4, 0, 4);
                check.Margin = new Padding(0, 2, 0, 6);
                check.Height = Math.Max(40, check.Font.Height + check.Padding.Vertical + 12);
                check.TextAlign = ContentAlignment.MiddleLeft;
            }

            // Compact file grid height according to row count
            dgvDossierFiles.ColumnHeadersHeight = Px(40);
            dgvDossierFiles.RowTemplate.Height = Px(40);
            dgvDossierFiles.RowTemplate.MinimumHeight = Px(38);
            foreach (DataGridViewRow r in dgvDossierFiles.Rows) if (r.Height < Px(38)) r.Height = Px(40);
            int rowHeight = dgvDossierFiles.Rows.Count == 0 ? dgvDossierFiles.RowTemplate.Height
                : dgvDossierFiles.Rows.Cast<DataGridViewRow>().Take(3).Sum(r => r.Height);
            bool hscroll = dgvDossierFiles.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Sum(c => c.Width)
                > dgvDossierFiles.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            int targetGridH = dgvDossierFiles.ColumnHeadersHeight + rowHeight + 4
                + (hscroll ? SystemInformation.HorizontalScrollBarHeight : 0);
            dgvDossierFiles.Height = targetGridH;

            tlpFilesHeader.ColumnStyles[1].Width = btnOpenFile.Width + btnOpenFile.Margin.Horizontal
                + btnDownloadFile.Width + btnDownloadFile.Margin.Horizontal + flpFilesActions.Padding.Horizontal + Px(2);
            tlpAbstractHeader.ColumnStyles[1].Width = btnAbstractVi.Width + btnAbstractVi.Margin.Horizontal
                + btnAbstractEn.Width + btnAbstractEn.Margin.Horizontal + flpAbstractToggles.Padding.Horizontal + Px(2);
            lblFilesCardTitle.MaximumSize = new Size(Math.Max(80, tlpFilesHeader.Width - (int)tlpFilesHeader.ColumnStyles[1].Width), 0);
            lblAbstractCardTitle.MaximumSize = new Size(Math.Max(80, tlpAbstractHeader.Width - (int)tlpAbstractHeader.ColumnStyles[1].Width), 0);

            int actionsHeight = flpFooterActions.Controls.Cast<Control>().Where(c => c.Visible)
                .Select(c => c.Height + c.Margin.Vertical).DefaultIfEmpty(0).Max()
                + flpFooterActions.Padding.Vertical;
            tlpFooter.RowStyles[1].Height = Math.Max(tlpFooter.RowStyles[1].Height, actionsHeight);
            tlpFooter.PerformLayout();
            pnlFooter.Height = Math.Max(tlpFooter.GetPreferredSize(new Size(tlpFooter.ClientSize.Width, 0)).Height,
                tlpFooter.GetRowHeights().Sum()) + pnlFooter.Padding.Vertical;
        }
        finally { _fitting = false; }
    }
    private void QueueDossierLayout()
    {
        if (_fitQueued || IsDisposed || !IsHandleCreated) return;
        _fitQueued = true;
        try { BeginInvoke(new Action(() => { _fitQueued = false; if (!IsDisposed) FitDossierLayout(); })); }
        catch (InvalidOperationException) { _fitQueued = false; }
    }
    private static void WrapLabels(Control root)
    {
        foreach (Control child in root.Controls)
        {
            if (child is Label label && label.AutoSize)
                label.MaximumSize = new Size(Math.Max(80, root.ClientSize.Width - root.Padding.Horizontal - 18), 0);
            WrapLabels(child);
        }
    }
}
