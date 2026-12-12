using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Editorial;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmChiTietBaiBao : Form
    {
        private readonly int _maBaiBao;
        private readonly int _initialTabIndex;
        private BaiBao? _baiBao;
        private List<PhanCongPhanBien> _reviewers = new();
        private ModernButton? _btnPlagTab1 = null;

        public FrmChiTietBaiBao() : this(0)
        {
        }

        public FrmChiTietBaiBao(int maBaiBao) : this(maBaiBao, -1)
        {
        }

        public FrmChiTietBaiBao(int maBaiBao, int initialTabIndex)
        {
            _maBaiBao = maBaiBao;
            _initialTabIndex = initialTabIndex;
            InitializeComponent();
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);
            SetupCustomGrids();
            SetupCustomEvents();
            BuildScrollablePublicationLayout();
            BuildScrollableContentLayout();
            BuildHeaderLayout();
            BuildReviewTopLayout();
            Shown += (s, e) => AdjustActionAreaLayout();
            VisibleChanged += (s, e) => { if (Visible) AdjustActionAreaLayout(); };
            ConfigureReceivedDossier();
            ApplyLanguage();
            if (UiDesignMode.IsActive || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            LanguageService.OnLanguageChanged += ApplyLanguage;
            AuthService.OnRoleModeChanged += HandleRoleModeChanged;

            this.Load += (s, e) =>
            {
                AdjustFormToScreenSize();
                if (tabDetails != null && _initialTabIndex >= 0 && _initialTabIndex < tabDetails.TabPages.Count)
                {
                    tabDetails.SelectedIndex = _initialTabIndex;
                }
            };

            if (!DesignMode && _maBaiBao > 0)
            {
                Shown += async (_, _) => await ReloadDossierAsync();
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            base.OnHandleDestroyed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (ParentRefreshRequired && DialogResult == DialogResult.Cancel)
            {
                DialogResult = DialogResult.OK;
            }
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void HandleRoleModeChanged() => InvalidateDossier();

        private void ApplyLanguage() => ApplyDossierLanguage();

        private void RefreshLocalizedDynamicContent() => RenderDossier();

        private void AdjustFormToScreenSize()
        {
            try
            {
                var workArea = Screen.FromControl(this).WorkingArea;
                int maxW = Math.Min(1280, (int)(workArea.Width * 0.95));
                int maxH = Math.Min(780, (int)(workArea.Height * 0.92));
                this.Size = new Size(maxW, maxH);
                this.CenterToScreen();
            }
            catch { }
        }

        private void SetupCustomGrids() => ConfigureDossierGrids();

        private void SetupCustomEvents() => ConfigureDossierEvents();

        private void OpenPlagiarismDialog() => _ = OpenDossierActionAsync("Screening");

        private void LoadArticleDetails() => _ = ReloadDossierAsync();

        private void UpdateAuthorRevisionDisplay(bool isEn, List<LichSuTrangThai>? history = null, List<TapTinBaiBao>? files = null)
        {
            _authorRevisionHeading.Visible = _authorRevisionTextBox.Visible = _grpRevisionChecklist.Visible = false;
        }

        private int GetCurrentRound()
        {
            return (_reviewers != null && _reviewers.Count > 0) ? _reviewers.Max(r => r.SoVong) : 1;
        }

        private int GetFileRound()
        {
            int fileRound = 1;
            if (dgvFiles != null)
            {
                foreach (DataGridViewRow row in dgvFiles.Rows)
                {
                    if (row.Tag is TapTinBaiBao file && file.SoVong > fileRound)
                    {
                        fileRound = file.SoVong;
                    }
                }
            }
            return fileRound;
        }

        internal void SetBaiBaoForTesting(BaiBao b)
        {
            _baiBao = b;
            UpdateActionState();
        }

        private void UpdateActionState() => ApplyDossierActions();

        private void AdjustActionAreaLayout() => ArrangeDossierActions();

        private void BtnViewScore_Click(object? sender, EventArgs e) => _ = OpenSelectedEvaluationAsync();
        private void BtnPublish_Click(object? sender, EventArgs e) => _ = OpenDossierActionAsync("Release");

        private void DownloadManuscriptFile(TapTinBaiBao? file) => _ = OpenDossierFileAsync(file, save: true);
        private void OpenFileOrPreview(TapTinBaiBao? file) => _ = OpenDossierFileAsync(file, save: false);
    }
}
