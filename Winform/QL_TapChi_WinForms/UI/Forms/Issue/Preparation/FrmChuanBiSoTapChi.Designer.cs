using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiSoTapChi
{
    private QL_TapChi_WinForms.UI.Components.ArticleProgressControl articleProgress = null!;
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        articleProgress = new QL_TapChi_WinForms.UI.Components.ArticleProgressControl();
        btnReload = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClose = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnRetry = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnMoveUp = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnMoveDown = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnRemoveFromIssue = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFileIssue = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFileIssue = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnApplyPages = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnClearPages = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnAutoFillPages = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnAddToIssue = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFileCandidate = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadFileCandidate = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnOpenFileHistory = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnDownloadHistoryFile = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnSave = new QL_TapChi_WinForms.UI.Components.ActionButton();
        btnCloseFooter = new QL_TapChi_WinForms.UI.Components.ActionButton();
        pnlHeader = new Panel();
        flpHeaderButtons = new FlowLayoutPanel();
        lblIssueMeta = new Label();
        lblIssueTitle = new Label();
        flpHeaderBadges = new TableLayoutPanel();
        lblStageBadge = new Label();
        lblStatusBadge = new Label();
        lblRoleBadge = new Label();
        pnlBanners = new Panel();
        pnlRecoveryBanner = new Panel();
        lblRecoveryMessage = new Label();
        pnlOutcomeBanner = new Panel();
        lblOutcomeMessage = new Label();
        pnlErrorBanner = new Panel();
        lblErrorMessage = new Label();
        pnlNoticeBanner = new Panel();
        lblNoticeMessage = new Label();
        pnlContent = new Panel();
        tabControl = new TabControl();
        tabComposition = new TabPage();
        pnlCompositionScroll = new Panel();
        pnlVerificationAndNoteCard = new Panel();
        pnlNoteFooter = new Panel();
        lblNoteCounter = new Label();
        txtInternalNote = new TextBox();
        lblNoteTitle = new Label();
        chkProofsChecked = new CheckBox();
        pnlCandidatesCard = new Panel();
        dgvCandidates = new DataGridView();
        colCandArtId = new DataGridViewTextBoxColumn();
        colCandArtCode = new DataGridViewTextBoxColumn();
        colCandTitle = new DataGridViewTextBoxColumn();
        colCandPdf = new DataGridViewTextBoxColumn();
        colCandDoi = new DataGridViewTextBoxColumn();
        colCandDoiState = new DataGridViewTextBoxColumn();
        colCandStatus = new DataGridViewTextBoxColumn();
        colCandFileKey = new DataGridViewTextBoxColumn();
        pnlCandidatesHeader = new Panel();
        flpCandSearch = new FlowLayoutPanel();
        txtSearchCandidate = new TextBox();
        chkFilterAvailable = new CheckBox();
        lblCandidatesTitle = new Label();
        pnlIssueArticlesCard = new Panel();
        pnlPageEditor = new Panel();
        flpPageInputs = new FlowLayoutPanel();
        lblEditPageTitle = new Label();
        lblStartPage = new Label();
        txtStartPage = new TextBox();
        lblEndPage = new Label();
        txtEndPage = new TextBox();
        dgvIssueArticles = new DataGridView();
        colIssueArtId = new DataGridViewTextBoxColumn();
        colIssueArtCode = new DataGridViewTextBoxColumn();
        colIssueArtTitle = new DataGridViewTextBoxColumn();
        colIssueStartPage = new DataGridViewTextBoxColumn();
        colIssueEndPage = new DataGridViewTextBoxColumn();
        colIssuePageCount = new DataGridViewTextBoxColumn();
        colIssueDoi = new DataGridViewTextBoxColumn();
        colIssueDoiState = new DataGridViewTextBoxColumn();
        colIssueFileKey = new DataGridViewTextBoxColumn();
        pnlIssueArticlesHeader = new Panel();
        flpIssueArtButtons = new FlowLayoutPanel();
        lblIssueArticlesTitle = new Label();
        tabVerification = new TabPage();
        pnlVerificationScroll = new Panel();
        pnlFindingsCard = new Panel();
        dgvFindings = new DataGridView();
        colFindingCode = new DataGridViewTextBoxColumn();
        colFindingArticle = new DataGridViewTextBoxColumn();
        colFindingMessage = new DataGridViewTextBoxColumn();
        pnlContentsStatus = new Panel();
        lblContentsCompleteStatus = new Label();
        lblFindingsHeader = new Label();
        tabHistory = new TabPage();
        pnlHistorySplit = new SplitContainer();
        dgvHistory = new DataGridView();
        colHistId = new DataGridViewTextBoxColumn();
        colHistVersion = new DataGridViewTextBoxColumn();
        colHistEditor = new DataGridViewTextBoxColumn();
        colHistAt = new DataGridViewTextBoxColumn();
        colHistArticlesCount = new DataGridViewTextBoxColumn();
        colHistProofsChecked = new DataGridViewTextBoxColumn();
        colHistNote = new DataGridViewTextBoxColumn();
        pnlHistoryDetailCard = new Panel();
        dgvHistoryArticles = new DataGridView();
        colHistArtCode = new DataGridViewTextBoxColumn();
        colHistArtTitle = new DataGridViewTextBoxColumn();
        colHistArtPages = new DataGridViewTextBoxColumn();
        colHistArtDoi = new DataGridViewTextBoxColumn();
        colHistArtFileKey = new DataGridViewTextBoxColumn();
        flpHistoryActions = new FlowLayoutPanel();
        lblHistNote = new Label();
        lblHistDetailTitle = new Label();
        pnlFooter = new Panel();
        flpFooterButtons = new FlowLayoutPanel();
        lblFooterHint = new Label();
        pnlHeader.SuspendLayout();
        flpHeaderButtons.SuspendLayout();
        flpHeaderBadges.SuspendLayout();
        pnlBanners.SuspendLayout();
        pnlRecoveryBanner.SuspendLayout();
        pnlOutcomeBanner.SuspendLayout();
        pnlErrorBanner.SuspendLayout();
        pnlNoticeBanner.SuspendLayout();
        pnlContent.SuspendLayout();
        tabControl.SuspendLayout();
        tabComposition.SuspendLayout();
        pnlCompositionScroll.SuspendLayout();
        pnlVerificationAndNoteCard.SuspendLayout();
        pnlNoteFooter.SuspendLayout();
        pnlCandidatesCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCandidates).BeginInit();
        pnlCandidatesHeader.SuspendLayout();
        flpCandSearch.SuspendLayout();
        pnlIssueArticlesCard.SuspendLayout();
        pnlPageEditor.SuspendLayout();
        flpPageInputs.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvIssueArticles).BeginInit();
        pnlIssueArticlesHeader.SuspendLayout();
        flpIssueArtButtons.SuspendLayout();
        tabVerification.SuspendLayout();
        pnlVerificationScroll.SuspendLayout();
        pnlFindingsCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFindings).BeginInit();
        pnlContentsStatus.SuspendLayout();
        tabHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).BeginInit();
        pnlHistorySplit.Panel1.SuspendLayout();
        pnlHistorySplit.Panel2.SuspendLayout();
        pnlHistorySplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        pnlHistoryDetailCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryArticles).BeginInit();
        flpHistoryActions.SuspendLayout();
        pnlFooter.SuspendLayout();
        flpFooterButtons.SuspendLayout();
        SuspendLayout();
        // 
        // articleProgress
        // 
        articleProgress.BackColor = Color.White;
        articleProgress.Dock = DockStyle.Top;
        articleProgress.Enabled = false;
        articleProgress.Location = new Point(0, 0);
        articleProgress.Margin = new Padding(2);
        articleProgress.Name = "articleProgress";
        articleProgress.Size = new Size(1060, 38);
        articleProgress.TabIndex = 4;
        // 
        // btnReload
        // 
        btnReload.AutoSize = true;
        btnReload.BackColor = Color.White;
        btnReload.Cursor = Cursors.Hand;
        btnReload.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReload.ForeColor = Color.FromArgb(71, 85, 105);
        btnReload.Location = new Point(0, 0);
        btnReload.Margin = new Padding(0, 0, 5, 0);
        btnReload.Name = "btnReload";
        btnReload.Padding = new Padding(8, 2, 8, 2);
        btnReload.Size = new Size(66, 31);
        btnReload.TabIndex = 1;
        btnReload.Text = "Tải lại";
        btnReload.UseConfiguredColors = false;
        btnReload.UseVisualStyleBackColor = false;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.BackColor = Color.White;
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClose.ForeColor = Color.FromArgb(71, 85, 105);
        btnClose.Location = new Point(73, 2);
        btnClose.Margin = new Padding(2);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(8, 2, 8, 2);
        btnClose.Size = new Size(65, 31);
        btnClose.TabIndex = 0;
        btnClose.Text = "Đóng";
        btnClose.UseConfiguredColors = false;
        btnClose.UseVisualStyleBackColor = false;
        // 
        // btnRetry
        // 
        btnRetry.AutoSize = true;
        btnRetry.Cursor = Cursors.Hand;
        btnRetry.Dock = DockStyle.Right;
        btnRetry.FlatAppearance.BorderSize = 0;
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRetry.ForeColor = Color.White;
        btnRetry.Location = new Point(966, 8);
        btnRetry.Margin = new Padding(2);
        btnRetry.Name = "btnRetry";
        btnRetry.Padding = new Padding(10, 2, 10, 2);
        btnRetry.Size = new Size(74, 0);
        btnRetry.TabIndex = 2;
        btnRetry.Text = "Thử lại";
        btnRetry.UseConfiguredColors = false;
        btnRetry.UseVisualStyleBackColor = false;
        // 
        // btnMoveUp
        // 
        btnMoveUp.AutoSize = true;
        btnMoveUp.BackColor = Color.White;
        btnMoveUp.Cursor = Cursors.Hand;
        btnMoveUp.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnMoveUp.FlatStyle = FlatStyle.Flat;
        btnMoveUp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnMoveUp.ForeColor = Color.FromArgb(71, 85, 105);
        btnMoveUp.Location = new Point(29, 124);
        btnMoveUp.Margin = new Padding(0);
        btnMoveUp.Name = "btnMoveUp";
        btnMoveUp.Padding = new Padding(5, 2, 5, 2);
        btnMoveUp.Size = new Size(62, 31);
        btnMoveUp.TabIndex = 4;
        btnMoveUp.Text = "▲ Lên";
        btnMoveUp.UseConfiguredColors = false;
        btnMoveUp.UseVisualStyleBackColor = false;
        // 
        // btnMoveDown
        // 
        btnMoveDown.AutoSize = true;
        btnMoveDown.BackColor = Color.White;
        btnMoveDown.Cursor = Cursors.Hand;
        btnMoveDown.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnMoveDown.FlatStyle = FlatStyle.Flat;
        btnMoveDown.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnMoveDown.ForeColor = Color.FromArgb(71, 85, 105);
        btnMoveDown.Location = new Point(13, 93);
        btnMoveDown.Margin = new Padding(3, 0, 0, 0);
        btnMoveDown.Name = "btnMoveDown";
        btnMoveDown.Padding = new Padding(5, 2, 5, 2);
        btnMoveDown.Size = new Size(78, 31);
        btnMoveDown.TabIndex = 3;
        btnMoveDown.Text = "▼ Xuống";
        btnMoveDown.UseConfiguredColors = false;
        btnMoveDown.UseVisualStyleBackColor = false;
        // 
        // btnRemoveFromIssue
        // 
        btnRemoveFromIssue.AutoSize = true;
        btnRemoveFromIssue.BackColor = Color.White;
        btnRemoveFromIssue.Cursor = Cursors.Hand;
        btnRemoveFromIssue.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
        btnRemoveFromIssue.FlatStyle = FlatStyle.Flat;
        btnRemoveFromIssue.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnRemoveFromIssue.ForeColor = Color.FromArgb(220, 38, 38);
        btnRemoveFromIssue.Location = new Point(3, 62);
        btnRemoveFromIssue.Margin = new Padding(3, 0, 0, 0);
        btnRemoveFromIssue.Name = "btnRemoveFromIssue";
        btnRemoveFromIssue.Padding = new Padding(6, 2, 6, 2);
        btnRemoveFromIssue.Size = new Size(88, 31);
        btnRemoveFromIssue.TabIndex = 2;
        btnRemoveFromIssue.Text = "Bỏ khỏi số";
        btnRemoveFromIssue.UseConfiguredColors = false;
        btnRemoveFromIssue.UseVisualStyleBackColor = false;
        // 
        // btnOpenFileIssue
        // 
        btnOpenFileIssue.AutoSize = true;
        btnOpenFileIssue.BackColor = Color.White;
        btnOpenFileIssue.Cursor = Cursors.Hand;
        btnOpenFileIssue.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFileIssue.FlatStyle = FlatStyle.Flat;
        btnOpenFileIssue.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnOpenFileIssue.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileIssue.Location = new Point(16, 31);
        btnOpenFileIssue.Margin = new Padding(3, 0, 0, 0);
        btnOpenFileIssue.Name = "btnOpenFileIssue";
        btnOpenFileIssue.Padding = new Padding(6, 2, 6, 2);
        btnOpenFileIssue.Size = new Size(75, 31);
        btnOpenFileIssue.TabIndex = 1;
        btnOpenFileIssue.Text = "Mở PDF";
        btnOpenFileIssue.UseConfiguredColors = false;
        btnOpenFileIssue.UseVisualStyleBackColor = false;
        // 
        // btnDownloadFileIssue
        // 
        btnDownloadFileIssue.AutoSize = true;
        btnDownloadFileIssue.BackColor = Color.White;
        btnDownloadFileIssue.Cursor = Cursors.Hand;
        btnDownloadFileIssue.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFileIssue.FlatStyle = FlatStyle.Flat;
        btnDownloadFileIssue.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDownloadFileIssue.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFileIssue.Location = new Point(19, 0);
        btnDownloadFileIssue.Margin = new Padding(3, 0, 0, 0);
        btnDownloadFileIssue.Name = "btnDownloadFileIssue";
        btnDownloadFileIssue.Padding = new Padding(6, 2, 6, 2);
        btnDownloadFileIssue.Size = new Size(72, 31);
        btnDownloadFileIssue.TabIndex = 0;
        btnDownloadFileIssue.Text = "Tải PDF";
        btnDownloadFileIssue.UseConfiguredColors = false;
        btnDownloadFileIssue.UseVisualStyleBackColor = false;
        // 
        // btnApplyPages
        // 
        btnApplyPages.AutoSize = true;
        btnApplyPages.BackColor = Color.White;
        btnApplyPages.Cursor = Cursors.Hand;
        btnApplyPages.FlatAppearance.BorderColor = Color.FromArgb(29, 161, 242);
        btnApplyPages.FlatStyle = FlatStyle.Flat;
        btnApplyPages.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnApplyPages.ForeColor = Color.FromArgb(29, 161, 242);
        btnApplyPages.Location = new Point(336, 2);
        btnApplyPages.Margin = new Padding(0, 2, 5, 2);
        btnApplyPages.Name = "btnApplyPages";
        btnApplyPages.Padding = new Padding(6, 2, 6, 2);
        btnApplyPages.Size = new Size(78, 31);
        btnApplyPages.TabIndex = 5;
        btnApplyPages.Text = "Áp dụng";
        btnApplyPages.UseConfiguredColors = false;
        btnApplyPages.UseVisualStyleBackColor = false;
        // 
        // btnClearPages
        // 
        btnClearPages.AutoSize = true;
        btnClearPages.BackColor = Color.White;
        btnClearPages.Cursor = Cursors.Hand;
        btnClearPages.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClearPages.FlatStyle = FlatStyle.Flat;
        btnClearPages.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnClearPages.ForeColor = Color.FromArgb(71, 85, 105);
        btnClearPages.Location = new Point(419, 2);
        btnClearPages.Margin = new Padding(0, 2, 10, 2);
        btnClearPages.Name = "btnClearPages";
        btnClearPages.Padding = new Padding(6, 2, 6, 2);
        btnClearPages.Size = new Size(85, 31);
        btnClearPages.TabIndex = 6;
        btnClearPages.Text = "Xóa trang";
        btnClearPages.UseConfiguredColors = false;
        btnClearPages.UseVisualStyleBackColor = false;
        // 
        // btnAutoFillPages
        // 
        btnAutoFillPages.AutoSize = true;
        btnAutoFillPages.BackColor = Color.White;
        btnAutoFillPages.Cursor = Cursors.Hand;
        btnAutoFillPages.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnAutoFillPages.FlatStyle = FlatStyle.Flat;
        btnAutoFillPages.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnAutoFillPages.ForeColor = Color.FromArgb(71, 85, 105);
        btnAutoFillPages.Location = new Point(514, 2);
        btnAutoFillPages.Margin = new Padding(0, 2, 0, 2);
        btnAutoFillPages.Name = "btnAutoFillPages";
        btnAutoFillPages.Padding = new Padding(6, 2, 6, 2);
        btnAutoFillPages.Size = new Size(177, 31);
        btnAutoFillPages.TabIndex = 7;
        btnAutoFillPages.Text = "Phân trang tự động…";
        btnAutoFillPages.UseConfiguredColors = false;
        btnAutoFillPages.UseVisualStyleBackColor = false;
        // 
        // btnAddToIssue
        // 
        btnAddToIssue.AutoSize = true;
        btnAddToIssue.BackColor = Color.FromArgb(29, 161, 242);
        btnAddToIssue.Cursor = Cursors.Hand;
        btnAddToIssue.FlatAppearance.BorderSize = 0;
        btnAddToIssue.FlatStyle = FlatStyle.Flat;
        btnAddToIssue.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnAddToIssue.ForeColor = Color.White;
        btnAddToIssue.Location = new Point(5, 56);
        btnAddToIssue.Margin = new Padding(5, 0, 0, 0);
        btnAddToIssue.Name = "btnAddToIssue";
        btnAddToIssue.Padding = new Padding(8, 2, 8, 2);
        btnAddToIssue.Size = new Size(103, 29);
        btnAddToIssue.TabIndex = 2;
        btnAddToIssue.Text = "Thêm vào số";
        btnAddToIssue.UseConfiguredColors = false;
        btnAddToIssue.UseVisualStyleBackColor = false;
        // 
        // btnOpenFileCandidate
        // 
        btnOpenFileCandidate.AutoSize = true;
        btnOpenFileCandidate.BackColor = Color.White;
        btnOpenFileCandidate.Cursor = Cursors.Hand;
        btnOpenFileCandidate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFileCandidate.FlatStyle = FlatStyle.Flat;
        btnOpenFileCandidate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnOpenFileCandidate.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileCandidate.Location = new Point(3, 85);
        btnOpenFileCandidate.Margin = new Padding(3, 0, 0, 0);
        btnOpenFileCandidate.Name = "btnOpenFileCandidate";
        btnOpenFileCandidate.Padding = new Padding(6, 2, 6, 2);
        btnOpenFileCandidate.Size = new Size(75, 31);
        btnOpenFileCandidate.TabIndex = 3;
        btnOpenFileCandidate.Text = "Mở PDF";
        btnOpenFileCandidate.UseConfiguredColors = false;
        btnOpenFileCandidate.UseVisualStyleBackColor = false;
        // 
        // btnDownloadFileCandidate
        // 
        btnDownloadFileCandidate.AutoSize = true;
        btnDownloadFileCandidate.BackColor = Color.White;
        btnDownloadFileCandidate.Cursor = Cursors.Hand;
        btnDownloadFileCandidate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadFileCandidate.FlatStyle = FlatStyle.Flat;
        btnDownloadFileCandidate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDownloadFileCandidate.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadFileCandidate.Location = new Point(81, 85);
        btnDownloadFileCandidate.Margin = new Padding(3, 0, 0, 0);
        btnDownloadFileCandidate.Name = "btnDownloadFileCandidate";
        btnDownloadFileCandidate.Padding = new Padding(6, 2, 6, 2);
        btnDownloadFileCandidate.Size = new Size(72, 31);
        btnDownloadFileCandidate.TabIndex = 4;
        btnDownloadFileCandidate.Text = "Tải PDF";
        btnDownloadFileCandidate.UseConfiguredColors = false;
        btnDownloadFileCandidate.UseVisualStyleBackColor = false;
        // 
        // btnOpenFileHistory
        // 
        btnOpenFileHistory.AutoSize = true;
        btnOpenFileHistory.BackColor = Color.White;
        btnOpenFileHistory.Cursor = Cursors.Hand;
        btnOpenFileHistory.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenFileHistory.FlatStyle = FlatStyle.Flat;
        btnOpenFileHistory.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnOpenFileHistory.ForeColor = Color.FromArgb(71, 85, 105);
        btnOpenFileHistory.Location = new Point(0, 4);
        btnOpenFileHistory.Margin = new Padding(0, 4, 8, 0);
        btnOpenFileHistory.Name = "btnOpenFileHistory";
        btnOpenFileHistory.Padding = new Padding(8, 2, 8, 2);
        btnOpenFileHistory.Size = new Size(194, 36);
        btnOpenFileHistory.TabIndex = 0;
        btnOpenFileHistory.Text = "Mở PDF bài được chọn";
        btnOpenFileHistory.UseConfiguredColors = false;
        btnOpenFileHistory.UseVisualStyleBackColor = false;
        // 
        // btnDownloadHistoryFile
        // 
        btnDownloadHistoryFile.AutoSize = true;
        btnDownloadHistoryFile.BackColor = Color.White;
        btnDownloadHistoryFile.Cursor = Cursors.Hand;
        btnDownloadHistoryFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDownloadHistoryFile.FlatStyle = FlatStyle.Flat;
        btnDownloadHistoryFile.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDownloadHistoryFile.ForeColor = Color.FromArgb(71, 85, 105);
        btnDownloadHistoryFile.Location = new Point(0, 44);
        btnDownloadHistoryFile.Margin = new Padding(0, 4, 0, 0);
        btnDownloadHistoryFile.Name = "btnDownloadHistoryFile";
        btnDownloadHistoryFile.Padding = new Padding(8, 2, 8, 2);
        btnDownloadHistoryFile.Size = new Size(192, 36);
        btnDownloadHistoryFile.TabIndex = 1;
        btnDownloadHistoryFile.Text = "Tải PDF bài được chọn";
        btnDownloadHistoryFile.UseConfiguredColors = false;
        btnDownloadHistoryFile.UseVisualStyleBackColor = false;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.BackColor = Color.FromArgb(29, 161, 242);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(0, 35);
        btnSave.Margin = new Padding(0);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(13, 3, 13, 3);
        btnSave.Size = new Size(132, 33);
        btnSave.TabIndex = 1;
        btnSave.Text = "Lưu số tạp chí";
        btnSave.UseConfiguredColors = false;
        btnSave.UseVisualStyleBackColor = false;
        // 
        // btnCloseFooter
        // 
        btnCloseFooter.AutoSize = true;
        btnCloseFooter.BackColor = Color.White;
        btnCloseFooter.Cursor = Cursors.Hand;
        btnCloseFooter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCloseFooter.FlatStyle = FlatStyle.Flat;
        btnCloseFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCloseFooter.ForeColor = Color.FromArgb(71, 85, 105);
        btnCloseFooter.Location = new Point(56, 0);
        btnCloseFooter.Margin = new Padding(6, 0, 0, 0);
        btnCloseFooter.Name = "btnCloseFooter";
        btnCloseFooter.Padding = new Padding(11, 3, 11, 3);
        btnCloseFooter.Size = new Size(76, 35);
        btnCloseFooter.TabIndex = 0;
        btnCloseFooter.Text = "Đóng";
        btnCloseFooter.UseConfiguredColors = false;
        btnCloseFooter.UseVisualStyleBackColor = false;
        // 
        // pnlHeader
        // 
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(flpHeaderButtons);
        pnlHeader.Controls.Add(lblIssueMeta);
        pnlHeader.Controls.Add(lblIssueTitle);
        pnlHeader.Controls.Add(flpHeaderBadges);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 38);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(20, 14, 20, 12);
        pnlHeader.Size = new Size(1060, 103);
        pnlHeader.TabIndex = 3;
        // 
        // flpHeaderButtons
        // 
        flpHeaderButtons.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        flpHeaderButtons.AutoSize = true;
        flpHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHeaderButtons.Controls.Add(btnClose);
        flpHeaderButtons.Controls.Add(btnReload);
        flpHeaderButtons.FlowDirection = FlowDirection.RightToLeft;
        flpHeaderButtons.Location = new Point(1769, 12);
        flpHeaderButtons.Name = "flpHeaderButtons";
        flpHeaderButtons.Size = new Size(140, 35);
        flpHeaderButtons.TabIndex = 0;
        // 
        // lblIssueMeta
        // 
        lblIssueMeta.AutoSize = true;
        lblIssueMeta.Dock = DockStyle.Top;
        lblIssueMeta.Font = new Font("Segoe UI", 10F);
        lblIssueMeta.ForeColor = Color.FromArgb(71, 85, 105);
        lblIssueMeta.Location = new Point(20, 72);
        lblIssueMeta.Name = "lblIssueMeta";
        lblIssueMeta.Size = new Size(122, 19);
        lblIssueMeta.TabIndex = 1;
        lblIssueMeta.Text = "Tập / Số / Năm: —";
        lblIssueMeta.UseMnemonic = false;
        // 
        // lblIssueTitle
        // 
        lblIssueTitle.AutoSize = true;
        lblIssueTitle.Dock = DockStyle.Top;
        lblIssueTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblIssueTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblIssueTitle.Location = new Point(20, 47);
        lblIssueTitle.Name = "lblIssueTitle";
        lblIssueTitle.Padding = new Padding(0, 0, 0, 4);
        lblIssueTitle.Size = new Size(109, 25);
        lblIssueTitle.TabIndex = 2;
        lblIssueTitle.Text = "Số tạp chí: —";
        lblIssueTitle.UseMnemonic = false;
        // 
        // flpHeaderBadges
        // 
        flpHeaderBadges.ColumnCount = 4;
        flpHeaderBadges.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 256F));
        flpHeaderBadges.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 256F));
        flpHeaderBadges.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 208F));
        flpHeaderBadges.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        flpHeaderBadges.Controls.Add(lblStageBadge, 0, 0);
        flpHeaderBadges.Controls.Add(lblStatusBadge, 1, 0);
        flpHeaderBadges.Controls.Add(lblRoleBadge, 2, 0);
        flpHeaderBadges.Dock = DockStyle.Top;
        flpHeaderBadges.Location = new Point(20, 14);
        flpHeaderBadges.Margin = new Padding(0);
        flpHeaderBadges.Name = "flpHeaderBadges";
        flpHeaderBadges.Padding = new Padding(0, 0, 0, 6);
        flpHeaderBadges.RowCount = 1;
        flpHeaderBadges.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        flpHeaderBadges.Size = new Size(1020, 33);
        flpHeaderBadges.TabIndex = 3;
        // 
        // lblStageBadge
        // 
        lblStageBadge.BackColor = Color.Transparent;
        lblStageBadge.Dock = DockStyle.Fill;
        lblStageBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStageBadge.ForeColor = Color.FromArgb(22, 32, 43);
        lblStageBadge.Location = new Point(0, 0);
        lblStageBadge.Margin = new Padding(0, 0, 6, 0);
        lblStageBadge.Name = "lblStageBadge";
        lblStageBadge.Padding = new Padding(8, 3, 8, 3);
        lblStageBadge.Size = new Size(250, 27);
        lblStageBadge.TabIndex = 0;
        lblStageBadge.Text = "XẾP SỐ: CẦN KIỂM TRA";
        lblStageBadge.TextAlign = ContentAlignment.MiddleLeft;
        lblStageBadge.UseMnemonic = false;
        // 
        // lblStatusBadge
        // 
        lblStatusBadge.BackColor = Color.Transparent;
        lblStatusBadge.Dock = DockStyle.Fill;
        lblStatusBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStatusBadge.ForeColor = Color.FromArgb(22, 32, 43);
        lblStatusBadge.Location = new Point(256, 0);
        lblStatusBadge.Margin = new Padding(0, 0, 6, 0);
        lblStatusBadge.Name = "lblStatusBadge";
        lblStatusBadge.Padding = new Padding(8, 3, 8, 3);
        lblStatusBadge.Size = new Size(250, 27);
        lblStatusBadge.TabIndex = 1;
        lblStatusBadge.Text = "Trạng thái số: —";
        lblStatusBadge.TextAlign = ContentAlignment.MiddleLeft;
        lblStatusBadge.UseMnemonic = false;
        // 
        // lblRoleBadge
        // 
        lblRoleBadge.BackColor = Color.Transparent;
        lblRoleBadge.Dock = DockStyle.Fill;
        lblRoleBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRoleBadge.ForeColor = Color.FromArgb(22, 32, 43);
        lblRoleBadge.Location = new Point(512, 0);
        lblRoleBadge.Margin = new Padding(0);
        lblRoleBadge.Name = "lblRoleBadge";
        lblRoleBadge.Padding = new Padding(8, 3, 8, 3);
        lblRoleBadge.Size = new Size(208, 27);
        lblRoleBadge.TabIndex = 2;
        lblRoleBadge.Text = "Vai trò: Biên tập viên";
        lblRoleBadge.TextAlign = ContentAlignment.MiddleLeft;
        lblRoleBadge.UseMnemonic = false;
        // 
        // pnlBanners
        // 
        pnlBanners.AutoSize = true;
        pnlBanners.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlBanners.Controls.Add(pnlRecoveryBanner);
        pnlBanners.Controls.Add(pnlOutcomeBanner);
        pnlBanners.Controls.Add(pnlErrorBanner);
        pnlBanners.Controls.Add(pnlNoticeBanner);
        pnlBanners.Dock = DockStyle.Top;
        pnlBanners.Location = new Point(0, 141);
        pnlBanners.Name = "pnlBanners";
        pnlBanners.Size = new Size(1060, 109);
        pnlBanners.TabIndex = 1;
        // 
        // pnlRecoveryBanner
        // 
        pnlRecoveryBanner.AutoSize = true;
        pnlRecoveryBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlRecoveryBanner.BackColor = Color.White;
        pnlRecoveryBanner.Controls.Add(lblRecoveryMessage);
        pnlRecoveryBanner.Controls.Add(btnRetry);
        pnlRecoveryBanner.Dock = DockStyle.Top;
        pnlRecoveryBanner.Location = new Point(0, 93);
        pnlRecoveryBanner.Name = "pnlRecoveryBanner";
        pnlRecoveryBanner.Padding = new Padding(20, 8, 20, 8);
        pnlRecoveryBanner.Size = new Size(1060, 16);
        pnlRecoveryBanner.TabIndex = 0;
        pnlRecoveryBanner.Visible = false;
        // 
        // lblRecoveryMessage
        // 
        lblRecoveryMessage.AutoSize = true;
        lblRecoveryMessage.Dock = DockStyle.Left;
        lblRecoveryMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRecoveryMessage.ForeColor = Color.FromArgb(22, 32, 43);
        lblRecoveryMessage.Location = new Point(20, 8);
        lblRecoveryMessage.Name = "lblRecoveryMessage";
        lblRecoveryMessage.Size = new Size(118, 15);
        lblRecoveryMessage.TabIndex = 1;
        lblRecoveryMessage.Text = "Kiểm tra lại kết quả:";
        lblRecoveryMessage.UseMnemonic = false;
        // 
        // pnlOutcomeBanner
        // 
        pnlOutcomeBanner.AutoSize = true;
        pnlOutcomeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlOutcomeBanner.BackColor = Color.White;
        pnlOutcomeBanner.Controls.Add(lblOutcomeMessage);
        pnlOutcomeBanner.Dock = DockStyle.Top;
        pnlOutcomeBanner.Location = new Point(0, 62);
        pnlOutcomeBanner.Name = "pnlOutcomeBanner";
        pnlOutcomeBanner.Padding = new Padding(20, 8, 20, 8);
        pnlOutcomeBanner.Size = new Size(1060, 31);
        pnlOutcomeBanner.TabIndex = 1;
        pnlOutcomeBanner.Visible = false;
        // 
        // lblOutcomeMessage
        // 
        lblOutcomeMessage.AutoSize = true;
        lblOutcomeMessage.Dock = DockStyle.Top;
        lblOutcomeMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOutcomeMessage.ForeColor = Color.FromArgb(22, 32, 43);
        lblOutcomeMessage.Location = new Point(20, 8);
        lblOutcomeMessage.Name = "lblOutcomeMessage";
        lblOutcomeMessage.Size = new Size(53, 15);
        lblOutcomeMessage.TabIndex = 0;
        lblOutcomeMessage.Text = "Kết quả:";
        lblOutcomeMessage.UseMnemonic = false;
        // 
        // pnlErrorBanner
        // 
        pnlErrorBanner.AutoSize = true;
        pnlErrorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlErrorBanner.BackColor = Color.FromArgb(254, 226, 226);
        pnlErrorBanner.Controls.Add(lblErrorMessage);
        pnlErrorBanner.Dock = DockStyle.Top;
        pnlErrorBanner.Location = new Point(0, 31);
        pnlErrorBanner.Name = "pnlErrorBanner";
        pnlErrorBanner.Padding = new Padding(20, 8, 20, 8);
        pnlErrorBanner.Size = new Size(1060, 31);
        pnlErrorBanner.TabIndex = 2;
        pnlErrorBanner.Visible = false;
        // 
        // lblErrorMessage
        // 
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Dock = DockStyle.Top;
        lblErrorMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblErrorMessage.ForeColor = Color.FromArgb(153, 27, 27);
        lblErrorMessage.Location = new Point(20, 8);
        lblErrorMessage.Name = "lblErrorMessage";
        lblErrorMessage.Size = new Size(26, 15);
        lblErrorMessage.TabIndex = 0;
        lblErrorMessage.Text = "Lỗi:";
        lblErrorMessage.UseMnemonic = false;
        // 
        // pnlNoticeBanner
        // 
        pnlNoticeBanner.AutoSize = true;
        pnlNoticeBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNoticeBanner.BackColor = Color.FromArgb(241, 245, 249);
        pnlNoticeBanner.Controls.Add(lblNoticeMessage);
        pnlNoticeBanner.Dock = DockStyle.Top;
        pnlNoticeBanner.Location = new Point(0, 0);
        pnlNoticeBanner.Name = "pnlNoticeBanner";
        pnlNoticeBanner.Padding = new Padding(20, 8, 20, 8);
        pnlNoticeBanner.Size = new Size(1060, 31);
        pnlNoticeBanner.TabIndex = 3;
        pnlNoticeBanner.Visible = false;
        // 
        // lblNoticeMessage
        // 
        lblNoticeMessage.AutoSize = true;
        lblNoticeMessage.Dock = DockStyle.Top;
        lblNoticeMessage.Font = new Font("Segoe UI", 9F);
        lblNoticeMessage.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoticeMessage.Location = new Point(20, 8);
        lblNoticeMessage.Name = "lblNoticeMessage";
        lblNoticeMessage.Size = new Size(39, 15);
        lblNoticeMessage.TabIndex = 0;
        lblNoticeMessage.Text = "Lưu ý:";
        lblNoticeMessage.UseMnemonic = false;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(243, 248, 253);
        pnlContent.Controls.Add(tabControl);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 250);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(16, 10, 16, 10);
        pnlContent.Size = new Size(1060, 450);
        pnlContent.TabIndex = 0;
        // 
        // tabControl
        // 
        tabControl.Controls.Add(tabComposition);
        tabControl.Controls.Add(tabVerification);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F);
        tabControl.Location = new Point(16, 10);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(1028, 430);
        tabControl.TabIndex = 0;
        // 
        // tabComposition
        // 
        tabComposition.BackColor = Color.FromArgb(243, 248, 253);
        tabComposition.Controls.Add(pnlCompositionScroll);
        tabComposition.Location = new Point(4, 26);
        tabComposition.Name = "tabComposition";
        tabComposition.Padding = new Padding(12);
        tabComposition.Size = new Size(1020, 400);
        tabComposition.TabIndex = 0;
        tabComposition.Text = "Xếp bài và Phân trang";
        // 
        // pnlCompositionScroll
        // 
        pnlCompositionScroll.AutoScroll = true;
        pnlCompositionScroll.Controls.Add(pnlVerificationAndNoteCard);
        pnlCompositionScroll.Controls.Add(pnlCandidatesCard);
        pnlCompositionScroll.Controls.Add(pnlIssueArticlesCard);
        pnlCompositionScroll.Dock = DockStyle.Fill;
        pnlCompositionScroll.Location = new Point(12, 12);
        pnlCompositionScroll.Name = "pnlCompositionScroll";
        pnlCompositionScroll.Size = new Size(996, 376);
        pnlCompositionScroll.TabIndex = 0;
        // 
        // pnlVerificationAndNoteCard
        // 
        pnlVerificationAndNoteCard.AutoSize = true;
        pnlVerificationAndNoteCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlVerificationAndNoteCard.BackColor = Color.White;
        pnlVerificationAndNoteCard.Controls.Add(pnlNoteFooter);
        pnlVerificationAndNoteCard.Controls.Add(txtInternalNote);
        pnlVerificationAndNoteCard.Controls.Add(lblNoteTitle);
        pnlVerificationAndNoteCard.Controls.Add(chkProofsChecked);
        pnlVerificationAndNoteCard.Dock = DockStyle.Top;
        pnlVerificationAndNoteCard.Location = new Point(0, 571);
        pnlVerificationAndNoteCard.Margin = new Padding(0, 12, 0, 12);
        pnlVerificationAndNoteCard.Name = "pnlVerificationAndNoteCard";
        pnlVerificationAndNoteCard.Padding = new Padding(16);
        pnlVerificationAndNoteCard.Size = new Size(979, 172);
        pnlVerificationAndNoteCard.TabIndex = 0;
        // 
        // pnlNoteFooter
        // 
        pnlNoteFooter.Controls.Add(lblNoteCounter);
        pnlNoteFooter.Dock = DockStyle.Top;
        pnlNoteFooter.Location = new Point(16, 134);
        pnlNoteFooter.Name = "pnlNoteFooter";
        pnlNoteFooter.Size = new Size(947, 22);
        pnlNoteFooter.TabIndex = 0;
        // 
        // lblNoteCounter
        // 
        lblNoteCounter.AutoSize = true;
        lblNoteCounter.Dock = DockStyle.Right;
        lblNoteCounter.Font = new Font("Segoe UI", 8.25F);
        lblNoteCounter.ForeColor = Color.FromArgb(148, 163, 184);
        lblNoteCounter.Location = new Point(872, 0);
        lblNoteCounter.Name = "lblNoteCounter";
        lblNoteCounter.Size = new Size(75, 13);
        lblNoteCounter.TabIndex = 0;
        lblNoteCounter.Text = "0 / 2000 ký tự";
        lblNoteCounter.UseMnemonic = false;
        lblNoteCounter.Visible = false;
        // 
        // txtInternalNote
        // 
        txtInternalNote.Dock = DockStyle.Top;
        txtInternalNote.Font = new Font("Segoe UI", 9F);
        txtInternalNote.ForeColor = Color.FromArgb(15, 23, 42);
        txtInternalNote.Location = new Point(16, 70);
        txtInternalNote.MaxLength = 2000;
        txtInternalNote.Multiline = true;
        txtInternalNote.Name = "txtInternalNote";
        txtInternalNote.ScrollBars = ScrollBars.Vertical;
        txtInternalNote.Size = new Size(947, 64);
        txtInternalNote.TabIndex = 1;
        // 
        // lblNoteTitle
        // 
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Dock = DockStyle.Top;
        lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNoteTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblNoteTitle.Location = new Point(16, 45);
        lblNoteTitle.Name = "lblNoteTitle";
        lblNoteTitle.Padding = new Padding(0, 6, 0, 4);
        lblNoteTitle.Size = new Size(165, 25);
        lblNoteTitle.TabIndex = 2;
        lblNoteTitle.Text = "Ghi chú nội bộ Biên tập viên:";
        lblNoteTitle.UseMnemonic = false;
        // 
        // chkProofsChecked
        // 
        chkProofsChecked.AutoSize = true;
        chkProofsChecked.Dock = DockStyle.Top;
        chkProofsChecked.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkProofsChecked.ForeColor = Color.FromArgb(15, 23, 42);
        chkProofsChecked.Location = new Point(16, 16);
        chkProofsChecked.Name = "chkProofsChecked";
        chkProofsChecked.Padding = new Padding(0, 0, 0, 8);
        chkProofsChecked.Size = new Size(947, 29);
        chkProofsChecked.TabIndex = 3;
        chkProofsChecked.Text = "Đã đối chiếu PDF và phản hồi tác giả cho các bài trong số";
        chkProofsChecked.UseVisualStyleBackColor = true;
        // 
        // pnlCandidatesCard
        // 
        pnlCandidatesCard.AutoSize = true;
        pnlCandidatesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCandidatesCard.BackColor = Color.White;
        pnlCandidatesCard.Controls.Add(dgvCandidates);
        pnlCandidatesCard.Controls.Add(pnlCandidatesHeader);
        pnlCandidatesCard.Dock = DockStyle.Top;
        pnlCandidatesCard.Location = new Point(0, 321);
        pnlCandidatesCard.Margin = new Padding(0, 12, 0, 12);
        pnlCandidatesCard.Name = "pnlCandidatesCard";
        pnlCandidatesCard.Padding = new Padding(16);
        pnlCandidatesCard.Size = new Size(979, 250);
        pnlCandidatesCard.TabIndex = 1;
        // 
        // dgvCandidates
        // 
        dgvCandidates.AllowUserToAddRows = false;
        dgvCandidates.AllowUserToDeleteRows = false;
        dgvCandidates.BackgroundColor = Color.White;
        dgvCandidates.ColumnHeadersHeight = 38;
        dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCandidates.Columns.AddRange(new DataGridViewColumn[] { colCandArtId, colCandArtCode, colCandTitle, colCandPdf, colCandDoi, colCandDoiState, colCandStatus, colCandFileKey });
        dgvCandidates.Dock = DockStyle.Top;
        dgvCandidates.Location = new Point(16, 54);
        dgvCandidates.MultiSelect = false;
        dgvCandidates.Name = "dgvCandidates";
        dgvCandidates.ReadOnly = true;
        dgvCandidates.RowHeadersWidth = 51;
        dgvCandidates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCandidates.Size = new Size(947, 180);
        dgvCandidates.TabIndex = 0;
        // 
        // colCandArtId
        // 
        colCandArtId.MinimumWidth = 6;
        colCandArtId.Name = "colCandArtId";
        colCandArtId.ReadOnly = true;
        colCandArtId.Visible = false;
        colCandArtId.Width = 125;
        // 
        // colCandArtCode
        // 
        colCandArtCode.HeaderText = "Mã bài";
        colCandArtCode.MinimumWidth = 6;
        colCandArtCode.Name = "colCandArtCode";
        colCandArtCode.ReadOnly = true;
        colCandArtCode.Width = 95;
        // 
        // colCandTitle
        // 
        colCandTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCandTitle.HeaderText = "Tiêu đề bài báo";
        colCandTitle.MinimumWidth = 6;
        colCandTitle.Name = "colCandTitle";
        colCandTitle.ReadOnly = true;
        // 
        // colCandPdf
        // 
        colCandPdf.HeaderText = "Bản in thử (PDF)";
        colCandPdf.MinimumWidth = 6;
        colCandPdf.Name = "colCandPdf";
        colCandPdf.ReadOnly = true;
        colCandPdf.Width = 125;
        // 
        // colCandDoi
        // 
        colCandDoi.HeaderText = "Mã DOI";
        colCandDoi.MinimumWidth = 6;
        colCandDoi.Name = "colCandDoi";
        colCandDoi.ReadOnly = true;
        colCandDoi.Width = 135;
        // 
        // colCandDoiState
        // 
        colCandDoiState.HeaderText = "Trạng thái DOI";
        colCandDoiState.MinimumWidth = 6;
        colCandDoiState.Name = "colCandDoiState";
        colCandDoiState.ReadOnly = true;
        colCandDoiState.Width = 115;
        // 
        // colCandStatus
        // 
        colCandStatus.HeaderText = "Tình trạng";
        colCandStatus.MinimumWidth = 6;
        colCandStatus.Name = "colCandStatus";
        colCandStatus.ReadOnly = true;
        colCandStatus.Width = 180;
        // 
        // colCandFileKey
        // 
        colCandFileKey.MinimumWidth = 6;
        colCandFileKey.Name = "colCandFileKey";
        colCandFileKey.ReadOnly = true;
        colCandFileKey.Visible = false;
        colCandFileKey.Width = 125;
        // 
        // pnlCandidatesHeader
        // 
        pnlCandidatesHeader.Controls.Add(flpCandSearch);
        pnlCandidatesHeader.Controls.Add(lblCandidatesTitle);
        pnlCandidatesHeader.Dock = DockStyle.Top;
        pnlCandidatesHeader.Location = new Point(16, 16);
        pnlCandidatesHeader.Name = "pnlCandidatesHeader";
        pnlCandidatesHeader.Size = new Size(947, 38);
        pnlCandidatesHeader.TabIndex = 1;
        // 
        // flpCandSearch
        // 
        flpCandSearch.AutoSize = true;
        flpCandSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpCandSearch.Controls.Add(txtSearchCandidate);
        flpCandSearch.Controls.Add(chkFilterAvailable);
        flpCandSearch.Controls.Add(btnAddToIssue);
        flpCandSearch.Controls.Add(btnOpenFileCandidate);
        flpCandSearch.Controls.Add(btnDownloadFileCandidate);
        flpCandSearch.Dock = DockStyle.Right;
        flpCandSearch.Location = new Point(778, 0);
        flpCandSearch.Name = "flpCandSearch";
        flpCandSearch.Size = new Size(169, 38);
        flpCandSearch.TabIndex = 0;
        // 
        // txtSearchCandidate
        // 
        txtSearchCandidate.Font = new Font("Segoe UI", 9F);
        txtSearchCandidate.Location = new Point(0, 2);
        txtSearchCandidate.Margin = new Padding(0, 2, 8, 2);
        txtSearchCandidate.Name = "txtSearchCandidate";
        txtSearchCandidate.Size = new Size(160, 23);
        txtSearchCandidate.TabIndex = 0;
        // 
        // chkFilterAvailable
        // 
        chkFilterAvailable.AutoSize = true;
        chkFilterAvailable.Font = new Font("Segoe UI", 8.5F);
        chkFilterAvailable.ForeColor = Color.FromArgb(71, 85, 105);
        chkFilterAvailable.Location = new Point(3, 30);
        chkFilterAvailable.Name = "chkFilterAvailable";
        chkFilterAvailable.Padding = new Padding(0, 4, 8, 0);
        chkFilterAvailable.Size = new Size(163, 23);
        chkFilterAvailable.TabIndex = 1;
        chkFilterAvailable.Text = "Chỉ hiện bài có thể chọn";
        chkFilterAvailable.UseVisualStyleBackColor = true;
        // 
        // lblCandidatesTitle
        // 
        lblCandidatesTitle.AutoSize = true;
        lblCandidatesTitle.Dock = DockStyle.Left;
        lblCandidatesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblCandidatesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblCandidatesTitle.Location = new Point(0, 0);
        lblCandidatesTitle.Name = "lblCandidatesTitle";
        lblCandidatesTitle.Padding = new Padding(0, 4, 0, 0);
        lblCandidatesTitle.Size = new Size(206, 23);
        lblCandidatesTitle.TabIndex = 1;
        lblCandidatesTitle.Text = "Bài đủ điều kiện thêm vào số:";
        lblCandidatesTitle.UseMnemonic = false;
        // 
        // pnlIssueArticlesCard
        // 
        pnlIssueArticlesCard.AutoSize = true;
        pnlIssueArticlesCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlIssueArticlesCard.BackColor = Color.White;
        pnlIssueArticlesCard.Controls.Add(pnlPageEditor);
        pnlIssueArticlesCard.Controls.Add(dgvIssueArticles);
        pnlIssueArticlesCard.Controls.Add(pnlIssueArticlesHeader);
        pnlIssueArticlesCard.Dock = DockStyle.Top;
        pnlIssueArticlesCard.Location = new Point(0, 0);
        pnlIssueArticlesCard.Margin = new Padding(0, 0, 0, 12);
        pnlIssueArticlesCard.Name = "pnlIssueArticlesCard";
        pnlIssueArticlesCard.Padding = new Padding(16);
        pnlIssueArticlesCard.Size = new Size(979, 321);
        pnlIssueArticlesCard.TabIndex = 2;
        // 
        // pnlPageEditor
        // 
        pnlPageEditor.AutoSize = true;
        pnlPageEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlPageEditor.BackColor = Color.FromArgb(248, 250, 252);
        pnlPageEditor.Controls.Add(flpPageInputs);
        pnlPageEditor.Dock = DockStyle.Top;
        pnlPageEditor.Location = new Point(16, 254);
        pnlPageEditor.Margin = new Padding(0, 8, 0, 0);
        pnlPageEditor.Name = "pnlPageEditor";
        pnlPageEditor.Padding = new Padding(10, 8, 10, 8);
        pnlPageEditor.Size = new Size(947, 51);
        pnlPageEditor.TabIndex = 0;
        // 
        // flpPageInputs
        // 
        flpPageInputs.AutoSize = true;
        flpPageInputs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpPageInputs.Controls.Add(lblEditPageTitle);
        flpPageInputs.Controls.Add(lblStartPage);
        flpPageInputs.Controls.Add(txtStartPage);
        flpPageInputs.Controls.Add(lblEndPage);
        flpPageInputs.Controls.Add(txtEndPage);
        flpPageInputs.Controls.Add(btnApplyPages);
        flpPageInputs.Controls.Add(btnClearPages);
        flpPageInputs.Controls.Add(btnAutoFillPages);
        flpPageInputs.Dock = DockStyle.Top;
        flpPageInputs.Location = new Point(10, 8);
        flpPageInputs.Name = "flpPageInputs";
        flpPageInputs.Size = new Size(927, 35);
        flpPageInputs.TabIndex = 0;
        // 
        // lblEditPageTitle
        // 
        lblEditPageTitle.AutoSize = true;
        lblEditPageTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEditPageTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblEditPageTitle.Location = new Point(3, 0);
        lblEditPageTitle.Name = "lblEditPageTitle";
        lblEditPageTitle.Padding = new Padding(0, 5, 8, 4);
        lblEditPageTitle.Size = new Size(99, 24);
        lblEditPageTitle.TabIndex = 0;
        lblEditPageTitle.Text = "Cập nhật trang:";
        lblEditPageTitle.UseMnemonic = false;
        // 
        // lblStartPage
        // 
        lblStartPage.AutoSize = true;
        lblStartPage.Font = new Font("Segoe UI", 9F);
        lblStartPage.ForeColor = Color.FromArgb(71, 85, 105);
        lblStartPage.Location = new Point(108, 0);
        lblStartPage.Name = "lblStartPage";
        lblStartPage.Padding = new Padding(0, 5, 2, 4);
        lblStartPage.Size = new Size(26, 24);
        lblStartPage.TabIndex = 1;
        lblStartPage.Text = "Từ:";
        lblStartPage.UseMnemonic = false;
        // 
        // txtStartPage
        // 
        txtStartPage.Font = new Font("Segoe UI", 9F);
        txtStartPage.Location = new Point(137, 3);
        txtStartPage.Margin = new Padding(0, 3, 10, 3);
        txtStartPage.Name = "txtStartPage";
        txtStartPage.Size = new Size(70, 23);
        txtStartPage.TabIndex = 2;
        // 
        // lblEndPage
        // 
        lblEndPage.AutoSize = true;
        lblEndPage.Font = new Font("Segoe UI", 9F);
        lblEndPage.ForeColor = Color.FromArgb(71, 85, 105);
        lblEndPage.Location = new Point(220, 0);
        lblEndPage.Name = "lblEndPage";
        lblEndPage.Padding = new Padding(0, 5, 2, 4);
        lblEndPage.Size = new Size(33, 24);
        lblEndPage.TabIndex = 3;
        lblEndPage.Text = "Đến:";
        lblEndPage.UseMnemonic = false;
        // 
        // txtEndPage
        // 
        txtEndPage.Font = new Font("Segoe UI", 9F);
        txtEndPage.Location = new Point(256, 3);
        txtEndPage.Margin = new Padding(0, 3, 10, 3);
        txtEndPage.Name = "txtEndPage";
        txtEndPage.Size = new Size(70, 23);
        txtEndPage.TabIndex = 4;
        // 
        // dgvIssueArticles
        // 
        dgvIssueArticles.AllowUserToAddRows = false;
        dgvIssueArticles.AllowUserToDeleteRows = false;
        dgvIssueArticles.BackgroundColor = Color.White;
        dgvIssueArticles.ColumnHeadersHeight = 38;
        dgvIssueArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvIssueArticles.Columns.AddRange(new DataGridViewColumn[] { colIssueArtId, colIssueArtCode, colIssueArtTitle, colIssueStartPage, colIssueEndPage, colIssuePageCount, colIssueDoi, colIssueDoiState, colIssueFileKey });
        dgvIssueArticles.Dock = DockStyle.Top;
        dgvIssueArticles.Location = new Point(16, 54);
        dgvIssueArticles.MultiSelect = false;
        dgvIssueArticles.Name = "dgvIssueArticles";
        dgvIssueArticles.ReadOnly = true;
        dgvIssueArticles.RowHeadersWidth = 51;
        dgvIssueArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvIssueArticles.ShowCellErrors = false;
        dgvIssueArticles.ShowRowErrors = false;
        dgvIssueArticles.Size = new Size(947, 200);
        dgvIssueArticles.TabIndex = 1;
        // 
        // colIssueArtId
        // 
        colIssueArtId.MinimumWidth = 6;
        colIssueArtId.Name = "colIssueArtId";
        colIssueArtId.ReadOnly = true;
        colIssueArtId.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueArtId.Visible = false;
        colIssueArtId.Width = 125;
        // 
        // colIssueArtCode
        // 
        colIssueArtCode.HeaderText = "Mã bài";
        colIssueArtCode.MinimumWidth = 6;
        colIssueArtCode.Name = "colIssueArtCode";
        colIssueArtCode.ReadOnly = true;
        colIssueArtCode.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueArtCode.Width = 95;
        // 
        // colIssueArtTitle
        // 
        colIssueArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colIssueArtTitle.HeaderText = "Tiêu đề bài báo";
        colIssueArtTitle.MinimumWidth = 6;
        colIssueArtTitle.Name = "colIssueArtTitle";
        colIssueArtTitle.ReadOnly = true;
        colIssueArtTitle.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colIssueStartPage
        // 
        colIssueStartPage.HeaderText = "Trang đầu";
        colIssueStartPage.MinimumWidth = 6;
        colIssueStartPage.Name = "colIssueStartPage";
        colIssueStartPage.ReadOnly = true;
        colIssueStartPage.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueStartPage.Width = 90;
        // 
        // colIssueEndPage
        // 
        colIssueEndPage.HeaderText = "Trang cuối";
        colIssueEndPage.MinimumWidth = 6;
        colIssueEndPage.Name = "colIssueEndPage";
        colIssueEndPage.ReadOnly = true;
        colIssueEndPage.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueEndPage.Width = 90;
        // 
        // colIssuePageCount
        // 
        colIssuePageCount.HeaderText = "Số trang";
        colIssuePageCount.MinimumWidth = 6;
        colIssuePageCount.Name = "colIssuePageCount";
        colIssuePageCount.ReadOnly = true;
        colIssuePageCount.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssuePageCount.Width = 80;
        // 
        // colIssueDoi
        // 
        colIssueDoi.HeaderText = "Mã DOI";
        colIssueDoi.MinimumWidth = 6;
        colIssueDoi.Name = "colIssueDoi";
        colIssueDoi.ReadOnly = true;
        colIssueDoi.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueDoi.Width = 140;
        // 
        // colIssueDoiState
        // 
        colIssueDoiState.HeaderText = "Trạng thái DOI";
        colIssueDoiState.MinimumWidth = 6;
        colIssueDoiState.Name = "colIssueDoiState";
        colIssueDoiState.ReadOnly = true;
        colIssueDoiState.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueDoiState.Width = 120;
        // 
        // colIssueFileKey
        // 
        colIssueFileKey.MinimumWidth = 6;
        colIssueFileKey.Name = "colIssueFileKey";
        colIssueFileKey.ReadOnly = true;
        colIssueFileKey.SortMode = DataGridViewColumnSortMode.NotSortable;
        colIssueFileKey.Visible = false;
        colIssueFileKey.Width = 125;
        // 
        // pnlIssueArticlesHeader
        // 
        pnlIssueArticlesHeader.Controls.Add(flpIssueArtButtons);
        pnlIssueArticlesHeader.Controls.Add(lblIssueArticlesTitle);
        pnlIssueArticlesHeader.Dock = DockStyle.Top;
        pnlIssueArticlesHeader.Location = new Point(16, 16);
        pnlIssueArticlesHeader.Name = "pnlIssueArticlesHeader";
        pnlIssueArticlesHeader.Size = new Size(947, 38);
        pnlIssueArticlesHeader.TabIndex = 2;
        // 
        // flpIssueArtButtons
        // 
        flpIssueArtButtons.AutoSize = true;
        flpIssueArtButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpIssueArtButtons.Controls.Add(btnDownloadFileIssue);
        flpIssueArtButtons.Controls.Add(btnOpenFileIssue);
        flpIssueArtButtons.Controls.Add(btnRemoveFromIssue);
        flpIssueArtButtons.Controls.Add(btnMoveDown);
        flpIssueArtButtons.Controls.Add(btnMoveUp);
        flpIssueArtButtons.Dock = DockStyle.Right;
        flpIssueArtButtons.FlowDirection = FlowDirection.RightToLeft;
        flpIssueArtButtons.Location = new Point(856, 0);
        flpIssueArtButtons.Name = "flpIssueArtButtons";
        flpIssueArtButtons.Size = new Size(91, 38);
        flpIssueArtButtons.TabIndex = 0;
        // 
        // lblIssueArticlesTitle
        // 
        lblIssueArticlesTitle.AutoSize = true;
        lblIssueArticlesTitle.Dock = DockStyle.Left;
        lblIssueArticlesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblIssueArticlesTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblIssueArticlesTitle.Location = new Point(0, 0);
        lblIssueArticlesTitle.Name = "lblIssueArticlesTitle";
        lblIssueArticlesTitle.Padding = new Padding(0, 4, 0, 0);
        lblIssueArticlesTitle.Size = new Size(124, 23);
        lblIssueArticlesTitle.TabIndex = 1;
        lblIssueArticlesTitle.Text = "Bài báo trong số:";
        lblIssueArticlesTitle.UseMnemonic = false;
        // 
        // tabVerification
        // 
        tabVerification.BackColor = Color.FromArgb(243, 248, 253);
        tabVerification.Controls.Add(pnlVerificationScroll);
        tabVerification.Location = new Point(4, 26);
        tabVerification.Name = "tabVerification";
        tabVerification.Padding = new Padding(12);
        tabVerification.Size = new Size(1020, 400);
        tabVerification.TabIndex = 1;
        tabVerification.Text = "Kiểm tra số tạp chí";
        // 
        // pnlVerificationScroll
        // 
        pnlVerificationScroll.AutoScroll = true;
        pnlVerificationScroll.Controls.Add(pnlFindingsCard);
        pnlVerificationScroll.Dock = DockStyle.Fill;
        pnlVerificationScroll.Location = new Point(12, 12);
        pnlVerificationScroll.Name = "pnlVerificationScroll";
        pnlVerificationScroll.Size = new Size(996, 376);
        pnlVerificationScroll.TabIndex = 0;
        // 
        // pnlFindingsCard
        // 
        pnlFindingsCard.AutoSize = true;
        pnlFindingsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFindingsCard.BackColor = Color.White;
        pnlFindingsCard.Controls.Add(dgvFindings);
        pnlFindingsCard.Controls.Add(pnlContentsStatus);
        pnlFindingsCard.Controls.Add(lblFindingsHeader);
        pnlFindingsCard.Dock = DockStyle.Top;
        pnlFindingsCard.Location = new Point(0, 0);
        pnlFindingsCard.Name = "pnlFindingsCard";
        pnlFindingsCard.Padding = new Padding(16);
        pnlFindingsCard.Size = new Size(979, 422);
        pnlFindingsCard.TabIndex = 0;
        // 
        // dgvFindings
        // 
        dgvFindings.AllowUserToAddRows = false;
        dgvFindings.AllowUserToDeleteRows = false;
        dgvFindings.BackgroundColor = Color.White;
        dgvFindings.ColumnHeadersHeight = 29;
        dgvFindings.Columns.AddRange(new DataGridViewColumn[] { colFindingCode, colFindingArticle, colFindingMessage });
        dgvFindings.Dock = DockStyle.Top;
        dgvFindings.Location = new Point(16, 86);
        dgvFindings.MultiSelect = false;
        dgvFindings.Name = "dgvFindings";
        dgvFindings.ReadOnly = true;
        dgvFindings.RowHeadersWidth = 51;
        dgvFindings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFindings.Size = new Size(947, 320);
        dgvFindings.TabIndex = 0;
        // 
        // colFindingCode
        // 
        colFindingCode.HeaderText = "Phân loại";
        colFindingCode.MinimumWidth = 6;
        colFindingCode.Name = "colFindingCode";
        colFindingCode.ReadOnly = true;
        colFindingCode.Width = 140;
        // 
        // colFindingArticle
        // 
        colFindingArticle.HeaderText = "Bài liên quan";
        colFindingArticle.MinimumWidth = 6;
        colFindingArticle.Name = "colFindingArticle";
        colFindingArticle.ReadOnly = true;
        colFindingArticle.Width = 120;
        // 
        // colFindingMessage
        // 
        colFindingMessage.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colFindingMessage.HeaderText = "Nội dung kiểm tra";
        colFindingMessage.MinimumWidth = 6;
        colFindingMessage.Name = "colFindingMessage";
        colFindingMessage.ReadOnly = true;
        // 
        // pnlContentsStatus
        // 
        pnlContentsStatus.AutoSize = true;
        pnlContentsStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlContentsStatus.BackColor = Color.White;
        pnlContentsStatus.Controls.Add(lblContentsCompleteStatus);
        pnlContentsStatus.Dock = DockStyle.Top;
        pnlContentsStatus.Location = new Point(16, 45);
        pnlContentsStatus.Margin = new Padding(0, 0, 0, 12);
        pnlContentsStatus.Name = "pnlContentsStatus";
        pnlContentsStatus.Padding = new Padding(12);
        pnlContentsStatus.Size = new Size(947, 41);
        pnlContentsStatus.TabIndex = 1;
        // 
        // lblContentsCompleteStatus
        // 
        lblContentsCompleteStatus.AutoSize = true;
        lblContentsCompleteStatus.Dock = DockStyle.Top;
        lblContentsCompleteStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblContentsCompleteStatus.ForeColor = Color.FromArgb(22, 32, 43);
        lblContentsCompleteStatus.Location = new Point(12, 12);
        lblContentsCompleteStatus.Name = "lblContentsCompleteStatus";
        lblContentsCompleteStatus.Size = new Size(214, 17);
        lblContentsCompleteStatus.TabIndex = 0;
        lblContentsCompleteStatus.Text = "Chưa đủ thông tin để kiểm tra số";
        lblContentsCompleteStatus.UseMnemonic = false;
        // 
        // lblFindingsHeader
        // 
        lblFindingsHeader.AutoSize = true;
        lblFindingsHeader.Dock = DockStyle.Top;
        lblFindingsHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblFindingsHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblFindingsHeader.Location = new Point(16, 16);
        lblFindingsHeader.Name = "lblFindingsHeader";
        lblFindingsHeader.Padding = new Padding(0, 0, 0, 10);
        lblFindingsHeader.Size = new Size(181, 29);
        lblFindingsHeader.TabIndex = 2;
        lblFindingsHeader.Text = "Kết quả kiểm tra và lưu ý:";
        lblFindingsHeader.UseMnemonic = false;
        // 
        // tabHistory
        // 
        tabHistory.BackColor = Color.FromArgb(243, 248, 253);
        tabHistory.Controls.Add(pnlHistorySplit);
        tabHistory.Location = new Point(0, 0);
        tabHistory.Name = "tabHistory";
        tabHistory.Padding = new Padding(12);
        tabHistory.Size = new Size(200, 100);
        tabHistory.TabIndex = 0;
        tabHistory.Text = "Lịch sử các phiên bản";
        // 
        // pnlHistorySplit
        // 
        pnlHistorySplit.Dock = DockStyle.Fill;
        pnlHistorySplit.Location = new Point(12, 12);
        pnlHistorySplit.Name = "pnlHistorySplit";
        pnlHistorySplit.Orientation = Orientation.Horizontal;
        // 
        // pnlHistorySplit.Panel1
        // 
        pnlHistorySplit.Panel1.Controls.Add(dgvHistory);
        pnlHistorySplit.Panel1MinSize = 0;
        // 
        // pnlHistorySplit.Panel2
        // 
        pnlHistorySplit.Panel2.Controls.Add(pnlHistoryDetailCard);
        pnlHistorySplit.Panel2MinSize = 0;
        pnlHistorySplit.Size = new Size(176, 76);
        pnlHistorySplit.SplitterDistance = 38;
        pnlHistorySplit.TabIndex = 0;
        // 
        // dgvHistory
        // 
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.BackgroundColor = Color.White;
        dgvHistory.ColumnHeadersHeight = 29;
        dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colHistId, colHistVersion, colHistEditor, colHistAt, colHistArticlesCount, colHistProofsChecked, colHistNote });
        dgvHistory.Dock = DockStyle.Fill;
        dgvHistory.Location = new Point(0, 0);
        dgvHistory.MultiSelect = false;
        dgvHistory.Name = "dgvHistory";
        dgvHistory.ReadOnly = true;
        dgvHistory.RowHeadersWidth = 51;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.Size = new Size(176, 38);
        dgvHistory.TabIndex = 0;
        // 
        // colHistId
        // 
        colHistId.MinimumWidth = 6;
        colHistId.Name = "colHistId";
        colHistId.ReadOnly = true;
        colHistId.Visible = false;
        colHistId.Width = 125;
        // 
        // colHistVersion
        // 
        colHistVersion.HeaderText = "Phiên bản";
        colHistVersion.MinimumWidth = 6;
        colHistVersion.Name = "colHistVersion";
        colHistVersion.ReadOnly = true;
        colHistVersion.Width = 90;
        // 
        // colHistEditor
        // 
        colHistEditor.HeaderText = "Biên tập viên";
        colHistEditor.MinimumWidth = 6;
        colHistEditor.Name = "colHistEditor";
        colHistEditor.ReadOnly = true;
        colHistEditor.Width = 140;
        // 
        // colHistAt
        // 
        colHistAt.HeaderText = "Thời điểm lưu";
        colHistAt.MinimumWidth = 6;
        colHistAt.Name = "colHistAt";
        colHistAt.ReadOnly = true;
        colHistAt.Width = 145;
        // 
        // colHistArticlesCount
        // 
        colHistArticlesCount.HeaderText = "Số bài";
        colHistArticlesCount.MinimumWidth = 6;
        colHistArticlesCount.Name = "colHistArticlesCount";
        colHistArticlesCount.ReadOnly = true;
        colHistArticlesCount.Width = 80;
        // 
        // colHistProofsChecked
        // 
        colHistProofsChecked.HeaderText = "Đối chiếu";
        colHistProofsChecked.MinimumWidth = 6;
        colHistProofsChecked.Name = "colHistProofsChecked";
        colHistProofsChecked.ReadOnly = true;
        colHistProofsChecked.Width = 125;
        // 
        // colHistNote
        // 
        colHistNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistNote.HeaderText = "Ghi chú nội bộ";
        colHistNote.MinimumWidth = 6;
        colHistNote.Name = "colHistNote";
        colHistNote.ReadOnly = true;
        // 
        // pnlHistoryDetailCard
        // 
        pnlHistoryDetailCard.AutoScroll = true;
        pnlHistoryDetailCard.BackColor = Color.White;
        pnlHistoryDetailCard.Controls.Add(dgvHistoryArticles);
        pnlHistoryDetailCard.Controls.Add(flpHistoryActions);
        pnlHistoryDetailCard.Controls.Add(lblHistNote);
        pnlHistoryDetailCard.Controls.Add(lblHistDetailTitle);
        pnlHistoryDetailCard.Dock = DockStyle.Fill;
        pnlHistoryDetailCard.Location = new Point(0, 0);
        pnlHistoryDetailCard.Name = "pnlHistoryDetailCard";
        pnlHistoryDetailCard.Padding = new Padding(14);
        pnlHistoryDetailCard.Size = new Size(176, 34);
        pnlHistoryDetailCard.TabIndex = 0;
        // 
        // dgvHistoryArticles
        // 
        dgvHistoryArticles.AllowUserToAddRows = false;
        dgvHistoryArticles.AllowUserToDeleteRows = false;
        dgvHistoryArticles.BackgroundColor = Color.White;
        dgvHistoryArticles.ColumnHeadersHeight = 29;
        dgvHistoryArticles.Columns.AddRange(new DataGridViewColumn[] { colHistArtCode, colHistArtTitle, colHistArtPages, colHistArtDoi, colHistArtFileKey });
        dgvHistoryArticles.Dock = DockStyle.Fill;
        dgvHistoryArticles.Location = new Point(14, 60);
        dgvHistoryArticles.MinimumSize = new Size(0, 150);
        dgvHistoryArticles.MultiSelect = false;
        dgvHistoryArticles.Name = "dgvHistoryArticles";
        dgvHistoryArticles.ReadOnly = true;
        dgvHistoryArticles.RowHeadersWidth = 51;
        dgvHistoryArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistoryArticles.Size = new Size(148, 150);
        dgvHistoryArticles.TabIndex = 0;
        // 
        // colHistArtCode
        // 
        colHistArtCode.HeaderText = "Mã bài";
        colHistArtCode.MinimumWidth = 6;
        colHistArtCode.Name = "colHistArtCode";
        colHistArtCode.ReadOnly = true;
        colHistArtCode.Width = 95;
        // 
        // colHistArtTitle
        // 
        colHistArtTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHistArtTitle.HeaderText = "Tiêu đề";
        colHistArtTitle.MinimumWidth = 6;
        colHistArtTitle.Name = "colHistArtTitle";
        colHistArtTitle.ReadOnly = true;
        // 
        // colHistArtPages
        // 
        colHistArtPages.HeaderText = "Khoảng trang";
        colHistArtPages.MinimumWidth = 6;
        colHistArtPages.Name = "colHistArtPages";
        colHistArtPages.ReadOnly = true;
        colHistArtPages.Width = 110;
        // 
        // colHistArtDoi
        // 
        colHistArtDoi.HeaderText = "Mã DOI";
        colHistArtDoi.MinimumWidth = 6;
        colHistArtDoi.Name = "colHistArtDoi";
        colHistArtDoi.ReadOnly = true;
        colHistArtDoi.Width = 140;
        // 
        // colHistArtFileKey
        // 
        colHistArtFileKey.MinimumWidth = 6;
        colHistArtFileKey.Name = "colHistArtFileKey";
        colHistArtFileKey.ReadOnly = true;
        colHistArtFileKey.Visible = false;
        colHistArtFileKey.Width = 125;
        // 
        // flpHistoryActions
        // 
        flpHistoryActions.AutoSize = true;
        flpHistoryActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpHistoryActions.Controls.Add(btnOpenFileHistory);
        flpHistoryActions.Controls.Add(btnDownloadHistoryFile);
        flpHistoryActions.Dock = DockStyle.Bottom;
        flpHistoryActions.Location = new Point(14, 46);
        flpHistoryActions.MinimumSize = new Size(0, 36);
        flpHistoryActions.Name = "flpHistoryActions";
        flpHistoryActions.Size = new Size(148, 80);
        flpHistoryActions.TabIndex = 1;
        // 
        // lblHistNote
        // 
        lblHistNote.AutoSize = true;
        lblHistNote.Dock = DockStyle.Top;
        lblHistNote.Font = new Font("Segoe UI", 9F);
        lblHistNote.ForeColor = Color.FromArgb(71, 85, 105);
        lblHistNote.Location = new Point(14, 37);
        lblHistNote.Name = "lblHistNote";
        lblHistNote.Padding = new Padding(0, 0, 0, 8);
        lblHistNote.Size = new Size(66, 23);
        lblHistNote.TabIndex = 2;
        lblHistNote.Text = "Ghi chú: —";
        lblHistNote.UseMnemonic = false;
        // 
        // lblHistDetailTitle
        // 
        lblHistDetailTitle.AutoSize = true;
        lblHistDetailTitle.Dock = DockStyle.Top;
        lblHistDetailTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHistDetailTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblHistDetailTitle.Location = new Point(14, 14);
        lblHistDetailTitle.Name = "lblHistDetailTitle";
        lblHistDetailTitle.Padding = new Padding(0, 0, 0, 4);
        lblHistDetailTitle.Size = new Size(282, 23);
        lblHistDetailTitle.TabIndex = 3;
        lblHistDetailTitle.Text = "Chi tiết thành phần phiên bản được chọn:";
        lblHistDetailTitle.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flpFooterButtons);
        pnlFooter.Controls.Add(lblFooterHint);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 700);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(20, 10, 20, 10);
        pnlFooter.Size = new Size(1060, 60);
        pnlFooter.TabIndex = 2;
        // 
        // flpFooterButtons
        // 
        flpFooterButtons.AutoSize = true;
        flpFooterButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Controls.Add(btnCloseFooter);
        flpFooterButtons.Controls.Add(btnSave);
        flpFooterButtons.Dock = DockStyle.Right;
        flpFooterButtons.FlowDirection = FlowDirection.RightToLeft;
        flpFooterButtons.Location = new Point(908, 10);
        flpFooterButtons.Name = "flpFooterButtons";
        flpFooterButtons.Size = new Size(132, 40);
        flpFooterButtons.TabIndex = 0;
        // 
        // lblFooterHint
        // 
        lblFooterHint.Dock = DockStyle.Fill;
        lblFooterHint.Font = new Font("Segoe UI", 9F);
        lblFooterHint.ForeColor = Color.FromArgb(71, 85, 105);
        lblFooterHint.Location = new Point(20, 10);
        lblFooterHint.Name = "lblFooterHint";
        lblFooterHint.Size = new Size(1020, 40);
        lblFooterHint.TabIndex = 1;
        lblFooterHint.TextAlign = ContentAlignment.MiddleLeft;
        lblFooterHint.UseMnemonic = false;
        // 
        // FrmChuanBiSoTapChi
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 253);
        ClientSize = new Size(1060, 760);
        Controls.Add(pnlContent);
        Controls.Add(pnlBanners);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Controls.Add(articleProgress);
        MinimumSize = new Size(979, 678);
        Name = "FrmChuanBiSoTapChi";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chuẩn bị số và phân trang";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        flpHeaderButtons.ResumeLayout(false);
        flpHeaderButtons.PerformLayout();
        flpHeaderBadges.ResumeLayout(false);
        pnlBanners.ResumeLayout(false);
        pnlBanners.PerformLayout();
        pnlRecoveryBanner.ResumeLayout(false);
        pnlRecoveryBanner.PerformLayout();
        pnlOutcomeBanner.ResumeLayout(false);
        pnlOutcomeBanner.PerformLayout();
        pnlErrorBanner.ResumeLayout(false);
        pnlErrorBanner.PerformLayout();
        pnlNoticeBanner.ResumeLayout(false);
        pnlNoticeBanner.PerformLayout();
        pnlContent.ResumeLayout(false);
        tabControl.ResumeLayout(false);
        tabComposition.ResumeLayout(false);
        pnlCompositionScroll.ResumeLayout(false);
        pnlCompositionScroll.PerformLayout();
        pnlVerificationAndNoteCard.ResumeLayout(false);
        pnlVerificationAndNoteCard.PerformLayout();
        pnlNoteFooter.ResumeLayout(false);
        pnlNoteFooter.PerformLayout();
        pnlCandidatesCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCandidates).EndInit();
        pnlCandidatesHeader.ResumeLayout(false);
        pnlCandidatesHeader.PerformLayout();
        flpCandSearch.ResumeLayout(false);
        flpCandSearch.PerformLayout();
        pnlIssueArticlesCard.ResumeLayout(false);
        pnlIssueArticlesCard.PerformLayout();
        pnlPageEditor.ResumeLayout(false);
        pnlPageEditor.PerformLayout();
        flpPageInputs.ResumeLayout(false);
        flpPageInputs.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvIssueArticles).EndInit();
        pnlIssueArticlesHeader.ResumeLayout(false);
        pnlIssueArticlesHeader.PerformLayout();
        flpIssueArtButtons.ResumeLayout(false);
        flpIssueArtButtons.PerformLayout();
        tabVerification.ResumeLayout(false);
        pnlVerificationScroll.ResumeLayout(false);
        pnlVerificationScroll.PerformLayout();
        pnlFindingsCard.ResumeLayout(false);
        pnlFindingsCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFindings).EndInit();
        pnlContentsStatus.ResumeLayout(false);
        pnlContentsStatus.PerformLayout();
        tabHistory.ResumeLayout(false);
        pnlHistorySplit.Panel1.ResumeLayout(false);
        pnlHistorySplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pnlHistorySplit).EndInit();
        pnlHistorySplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        pnlHistoryDetailCard.ResumeLayout(false);
        pnlHistoryDetailCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistoryArticles).EndInit();
        flpHistoryActions.ResumeLayout(false);
        flpHistoryActions.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        flpFooterButtons.ResumeLayout(false);
        flpFooterButtons.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private FlowLayoutPanel flpHeaderButtons;
    private TableLayoutPanel flpHeaderBadges;
    private Label lblStageBadge;
    private Label lblStatusBadge;
    private Label lblRoleBadge;
    private Label lblIssueTitle;
    private Label lblIssueMeta;

    private Panel pnlBanners;
    private Panel pnlRecoveryBanner;
    private Label lblRecoveryMessage;
    private Panel pnlOutcomeBanner;
    private Label lblOutcomeMessage;
    private Panel pnlErrorBanner;
    private Label lblErrorMessage;
    private Panel pnlNoticeBanner;
    private Label lblNoticeMessage;

    private Panel pnlContent;
    private TabControl tabControl;
    private TabPage tabComposition;
    private TabPage tabVerification;
    private TabPage tabHistory;

    // Tab 1 controls
    private Panel pnlCompositionScroll;

    private Panel pnlIssueArticlesCard;
    private Panel pnlIssueArticlesHeader;
    private Label lblIssueArticlesTitle;
    private FlowLayoutPanel flpIssueArtButtons;
    private DataGridView dgvIssueArticles;
    private DataGridViewTextBoxColumn colIssueArtId;
    private DataGridViewTextBoxColumn colIssueArtCode;
    private DataGridViewTextBoxColumn colIssueArtTitle;
    private DataGridViewTextBoxColumn colIssueStartPage;
    private DataGridViewTextBoxColumn colIssueEndPage;
    private DataGridViewTextBoxColumn colIssuePageCount;
    private DataGridViewTextBoxColumn colIssueDoi;
    private DataGridViewTextBoxColumn colIssueDoiState;
    private DataGridViewTextBoxColumn colIssueFileKey;

    private Panel pnlPageEditor;
    private FlowLayoutPanel flpPageInputs;
    private Label lblEditPageTitle;
    private Label lblStartPage;
    private TextBox txtStartPage;
    private Label lblEndPage;
    private TextBox txtEndPage;

    private Panel pnlCandidatesCard;
    private Panel pnlCandidatesHeader;
    private Label lblCandidatesTitle;
    private FlowLayoutPanel flpCandSearch;
    private TextBox txtSearchCandidate;
    private CheckBox chkFilterAvailable;
    private DataGridView dgvCandidates;
    private DataGridViewTextBoxColumn colCandArtId;
    private DataGridViewTextBoxColumn colCandArtCode;
    private DataGridViewTextBoxColumn colCandTitle;
    private DataGridViewTextBoxColumn colCandPdf;
    private DataGridViewTextBoxColumn colCandDoi;
    private DataGridViewTextBoxColumn colCandDoiState;
    private DataGridViewTextBoxColumn colCandStatus;
    private DataGridViewTextBoxColumn colCandFileKey;

    private Panel pnlVerificationAndNoteCard;
    private CheckBox chkProofsChecked;
    private Label lblNoteTitle;
    private TextBox txtInternalNote;
    private Panel pnlNoteFooter;
    private Label lblNoteCounter;

    // Tab 2 controls
    private Panel pnlVerificationScroll;
    private Panel pnlFindingsCard;
    private Label lblFindingsHeader;
    private Panel pnlContentsStatus;
    private Label lblContentsCompleteStatus;
    private DataGridView dgvFindings;
    private DataGridViewTextBoxColumn colFindingCode;
    private DataGridViewTextBoxColumn colFindingArticle;
    private DataGridViewTextBoxColumn colFindingMessage;

    // Tab 3 controls
    private SplitContainer pnlHistorySplit;
    private DataGridView dgvHistory;
    private DataGridViewTextBoxColumn colHistId;
    private DataGridViewTextBoxColumn colHistVersion;
    private DataGridViewTextBoxColumn colHistEditor;
    private DataGridViewTextBoxColumn colHistAt;
    private DataGridViewTextBoxColumn colHistArticlesCount;
    private DataGridViewTextBoxColumn colHistProofsChecked;
    private DataGridViewTextBoxColumn colHistNote;

    private Panel pnlHistoryDetailCard;
    private Label lblHistDetailTitle;
    private Label lblHistNote;
    private DataGridView dgvHistoryArticles;
    private DataGridViewTextBoxColumn colHistArtCode;
    private DataGridViewTextBoxColumn colHistArtTitle;
    private DataGridViewTextBoxColumn colHistArtPages;
    private DataGridViewTextBoxColumn colHistArtDoi;
    private DataGridViewTextBoxColumn colHistArtFileKey;
    private FlowLayoutPanel flpHistoryActions;

    // Footer
    private Panel pnlFooter;
    private Label lblFooterHint;
    private FlowLayoutPanel flpFooterButtons;
    private Components.ActionButton btnReload;
    private Components.ActionButton btnClose;
    private Components.ActionButton btnRetry;
    private Components.ActionButton btnMoveUp;
    private Components.ActionButton btnMoveDown;
    private Components.ActionButton btnRemoveFromIssue;
    private Components.ActionButton btnOpenFileIssue;
    private Components.ActionButton btnDownloadFileIssue;
    private Components.ActionButton btnApplyPages;
    private Components.ActionButton btnClearPages;
    private Components.ActionButton btnAutoFillPages;
    private Components.ActionButton btnAddToIssue;
    private Components.ActionButton btnOpenFileCandidate;
    private Components.ActionButton btnDownloadFileCandidate;
    private Components.ActionButton btnOpenFileHistory;
    private Components.ActionButton btnDownloadHistoryFile;
    private Components.ActionButton btnSave;
    private Components.ActionButton btnCloseFooter;
}
