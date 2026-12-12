using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcEicDashboard
    {
        private void BuildExecutiveLayout()
        {
            pnlUrgentQueue.Visible = false;
            pnlWorkflow.Visible = false;
            btnViewAll.Visible = false;

            lblEyebrow.Visible = false;
            lblUserGreeting.Text = "";
            lblUserGreeting.Visible = false;
            lblGridTitle.Visible = _currentSection == WorkspaceSection.EicOverview;
            lblTableCount.Visible = false;

            lblHeaderTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = UITheme.TextPrimary;
            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblUserGreeting.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            lblUserGreeting.ForeColor = UITheme.TextSecondary;

            lblGridTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblGridTitle.ForeColor = UITheme.TextPrimary;

            lblTableCount.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            lblTableCount.ForeColor = UITheme.TextSecondary;

            ConfigureLocalMetricsLayout();

            pnlTop.Resize += (_, _) => ArrangeTopHeader();
            pnlCardHeader.Resize += (_, _) => ArrangeCardHeader();
            VisibleChanged += (_, _) => { if (Visible) { ArrangeTopHeader(); ArrangeCardHeader(); } };

            ArrangeTopHeader();
            ArrangeCardHeader();
        }

        private void ConfigureLocalMetricsLayout()
        {
            bool arranging = false;
            void Arrange()
            {
                if (arranging || tblMetrics.IsDisposed) return;
                arranging = true;
                try
                {
                    int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
                    int available = tblMetrics.ClientSize.Width - tblMetrics.Padding.Horizontal;
                    int columns = available < Px(640) ? 2 : 4;
                    int rows = (4 + columns - 1) / columns;
                    tblMetrics.SuspendLayout();
                    tblMetrics.ColumnCount = columns;
                    tblMetrics.RowCount = rows;
                    tblMetrics.ColumnStyles.Clear();
                    tblMetrics.RowStyles.Clear();
                    for (int i = 0; i < columns; i++)
                        tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
                    for (int i = 0; i < rows; i++)
                        tblMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

                    var cards = new[] { cardDecisions, cardDisputes, cardPublishApproval, cardIssueRelease };
                    for (int i = 0; i < cards.Length; i++)
                    {
                        tblMetrics.SetCellPosition(cards[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
                        cards[i].AccentColor = Color.Transparent;
                        cards[i].TitleFontSize = 13F;
                        cards[i].ValueFontSize = 32F;
                        cards[i].BoldTitle = true;
                        cards[i].Margin = new Padding(
                            i % columns == 0 ? 0 : Px(4),
                            i / columns == 0 ? 0 : Px(4),
                            i % columns == columns - 1 ? 0 : Px(4),
                            i / columns == rows - 1 ? 0 : Px(4)
                        );
                    }
                    int cardH = Px(140);
                    tblMetrics.Height = rows * cardH + (rows - 1) * Px(8) + tblMetrics.Padding.Vertical;
                }
                finally
                {
                    tblMetrics.ResumeLayout(true);
                    arranging = false;
                }
            }
            tblMetrics.ClientSizeChanged += (_, _) => Arrange();
            tblMetrics.DpiChangedAfterParent += (_, _) => Arrange();
            Arrange();
        }

        private void ArrangeTopHeader()
        {
            if (pnlTop == null || pnlTop.IsDisposed) return;
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int h = Px(54);
            pnlTop.Height = h;
            int padX = Px(24);
            int availW = pnlTop.ClientSize.Width;

            btnRefresh.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            int btnH = Px(46);
            int btnW = Math.Max(Px(120), TextRenderer.MeasureText(btnRefresh.Text, btnRefresh.Font).Width + Px(36));
            btnRefresh.SetBounds(availW - padX - btnW, (h - btnH) / 2, btnW, btnH);

            int textW = Math.Max(1, availW - padX * 2 - btnW - Px(12));
            lblHeaderTitle.SetBounds(padX, 0, textW, h);
        }

        private void ArrangeCardHeader()
        {
            if (pnlCardHeader == null || pnlCardHeader.IsDisposed || lblGridTitle == null || lblTableCount == null) return;
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            bool showHeading = _currentSection == WorkspaceSection.EicOverview
                || _loadError != null
                || _loading
                || lblGridTitle.Visible
                || lblTableCount.Visible;
            int availW = pnlCardHeader.ClientSize.Width;

            int row1Y = Px(2);
            int gridTitleH = Math.Max(Px(28), lblGridTitle != null ? lblGridTitle.PreferredHeight : Px(28));
            if (lblGridTitle != null) lblGridTitle.Location = new Point(0, row1Y);
            bool hasTitle = _currentSection == WorkspaceSection.EicOverview
                || _loadError != null
                || (lblGridTitle != null && lblGridTitle.Visible);
            int countW = lblTableCount != null ? lblTableCount.PreferredWidth : 0;
            if (lblTableCount != null)
                lblTableCount.SetBounds(hasTitle && lblGridTitle != null ? lblGridTitle.Right + Px(14) : 0, row1Y + Px(4), countW, gridTitleH);

            int row2Y = showHeading ? row1Y + gridTitleH + Px(8) : Px(2);
            int ctrlH = Px(46);

            int gap = Px(10);
            int btnW = btnOpenDossier != null && btnOpenDossier.Visible ? Math.Max(Px(150), btnOpenDossier.GetPreferredSize(Size.Empty).Width + Px(24)) : 0;
            int cboW = Math.Min(availW, Px(240));
            int pillW = 0;
            if (pnlFilterPill.Visible)
            {
                lblFilterBadge.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lblFilterBadge.Location = new Point(0, Math.Max(0, (ctrlH - lblFilterBadge.PreferredHeight) / 2));
                btnResetFilter.Text = LanguageService.CurrentLanguage == "en" ? "Clear" : "Bỏ lọc";
                btnResetFilter.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                FilterButtonStyle.Apply(btnResetFilter);
                btnResetFilter.SetBounds(lblFilterBadge.Right + Px(12), 0,
                    TextRenderer.MeasureText(btnResetFilter.Text, btnResetFilter.Font).Width + Px(28), ctrlH);
                pillW = btnResetFilter.Right;
            }

            int remaining = availW - cboW - (btnW > 0 ? btnW + gap : 0) - (pillW > 0 ? pillW + gap : 0) - gap * 2;
            int searchW = Math.Min(availW, Math.Min(Px(340), Math.Max(Px(220), remaining)));
            QL_TapChi_WinForms.UI.Components.SearchFieldLayout.Place(txtSearch,
                txtSearch.Parent is Panel p && p.Name == txtSearch.Name + "SearchFrame" ? p.Parent! : txtSearch.Parent!,
                new Rectangle(0, row2Y, searchW, ctrlH));
            int curX = searchW + gap;
            int rowY = row2Y;
            void WrapIfNeeded(int width)
            {
                if (curX > 0 && curX + width > availW)
                {
                    curX = 0;
                    rowY += ctrlH + gap;
                }
            }

            if (cboTypeFilter.Visible)
            {
                WrapIfNeeded(cboW);
                cboTypeFilter.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
                ComboBoxFieldLayout.MatchHeight(cboTypeFilter, ctrlH);
                cboTypeFilter.SetBounds(curX, rowY, cboW, ctrlH);
                curX = cboTypeFilter.Right + Px(10);

                cboTypeFilter.DropDownWidth = Math.Max(cboTypeFilter.Width, cboTypeFilter.Items.Cast<object>()
                    .Select(i => TextRenderer.MeasureText(i.ToString(), cboTypeFilter.Font).Width + Px(32)).DefaultIfEmpty(0).Max());
            }
            if (pnlFilterPill.Visible)
            {
                WrapIfNeeded(pillW);
                pnlFilterPill.SetBounds(curX, rowY, pillW, ctrlH);
                curX = pnlFilterPill.Right + gap;
            }
            WrapIfNeeded(btnW);
            btnOpenDossier?.SetBounds(Math.Max(curX, availW - btnW), rowY, btnW, ctrlH);
            pnlCardHeader.Height = rowY + ctrlH + Px(4);
        }

        private void ApplyExecutiveSectionLayout()
        {
            bool overview = _currentSection == WorkspaceSection.EicOverview;
            tblMetrics.Visible = overview;
            pnlUrgentQueue.Visible = false;
            pnlWorkflow.Visible = false;
            btnViewAll.Visible = false;

            if (_currentSection == WorkspaceSection.ProductionDossiers)
            {
                _specificTypeFilter = null;
                cboTypeFilter.Visible = false;
                pnlFilterPill.Visible = false;
            }
            else
            {
                cboTypeFilter.Visible = true;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            switch (_currentSection)
            {
                case WorkspaceSection.Decisions:
                    lblEyebrow.Text = isEn
                        ? "EXECUTIVE QUEUE · DECISIONS"
                        : "HỒ SƠ TRÌNH DUYỆT · QUYẾT ĐỊNH BẢN THẢO";
                    lblHeaderTitle.Text = isEn
                        ? "Article dossier approvals"
                        : "Duyệt bài báo";
                    lblUserGreeting.Text = isEn
                        ? "Review editor proposals and issue official manuscript decisions."
                        : "Xem xét tờ trình Biên tập viên và ban hành quyết định đối với bản thảo.";
                    break;

                case WorkspaceSection.Disputes:
                    lblEyebrow.Text = isEn
                        ? "EXECUTIVE QUEUE · REVIEW DISPUTES"
                        : "HỒ SƠ TRÌNH DUYỆT · PHẢN BIỆN BẤT ĐỒNG";
                    lblHeaderTitle.Text = isEn
                        ? "Review Disputes"
                        : "Phản biện bất đồng";
                    lblUserGreeting.Text = isEn
                        ? "Review disagreements and approve requests for an additional reviewer."
                        : "Xem xét ý kiến phản biện bất đồng và duyệt đề nghị phản biện bổ sung.";
                    break;

                case WorkspaceSection.ProductionDossiers:
                    lblEyebrow.Text = isEn
                        ? "EXECUTIVE QUEUE · PRODUCTION DOSSIERS"
                        : "HỒ SƠ TRÌNH DUYỆT · TIẾN ĐỘ CHẾ BẢN";
                    lblHeaderTitle.Text = isEn
                        ? "Production Dossiers"
                        : "Hồ sơ chế bản";
                    lblUserGreeting.Text = isEn
                        ? "Review galley proofs and copyediting progress before issue compilation."
                        : "Kiểm tra bản in thử và tiến độ hồ sơ chế bản trước khi xếp số.";
                    break;

                case WorkspaceSection.IssueApproval:
                    lblEyebrow.Text = isEn
                        ? "EXECUTIVE QUEUE · ISSUE RELEASE"
                        : "HỒ SƠ TRÌNH DUYỆT · PHÁT HÀNH SỐ BÁO";
                    lblHeaderTitle.Text = isEn
                        ? "Issue Approval and Release"
                        : "Duyệt và phát hành số";
                    lblUserGreeting.Text = isEn
                        ? "Review compiled issues pending approval and approved unreleased issues."
                        : "Rà soát số báo chờ duyệt và số đã duyệt chưa công bố.";
                    break;

                default:
                    lblEyebrow.Text = isEn
                        ? "EXECUTIVE EDITORIAL BOARD · JOURNAL OF SCIENCE AND TECHNOLOGY (JST - HUIT)"
                        : "BAN LÃNH ĐẠO TÒA SOẠN · TẠP CHÍ Khoa học và Công nghệ (JST - HUIT)";
                    lblHeaderTitle.Text = isEn
                        ? "Editorial Overview"
                        : "Tổng quan điều hành";
                    break;
            }

            lblUserGreeting.Text = "";
            lblUserGreeting.Visible = false;
            UpdateGreetingAndIndicator();
            UpdateTypeFilterItems();
            ArrangeTopHeader();
            ArrangeCardHeader();
        }
    }
}
