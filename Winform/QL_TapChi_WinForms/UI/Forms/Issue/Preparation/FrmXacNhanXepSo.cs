using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanXepSo : Form
{
    private readonly IssuePreparationSnapshot? _snapshot;
    private readonly IssuePreparationDraft? _draft;
    private readonly IssuePreparationDraft? _sourceDraft;
    private Action? _languageChangedHandler;

    public FrmXacNhanXepSo() : this(null, null) { }

    public FrmXacNhanXepSo(IssuePreparationSnapshot? snapshot, IssuePreparationDraft? draft)
    {
        InitializeComponent();
        _sourceDraft = draft;
        _snapshot = snapshot == null ? null : snapshot with { Rows = snapshot.Rows?.ToArray() ?? [], Candidates = snapshot.Candidates?.ToArray() ?? [] };
        _draft = draft == null ? null : draft with { Rows = draft.Rows?.ToArray() ?? [] };

        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureIssueConfirmationLayout(); ConfigureIssueConfirmationGuard();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConfirmation();
    }

    private void SetupLanguageSubscription()
    {
        _languageChangedHandler = () =>
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(ApplyLocalizedTexts)); }
                catch (InvalidOperationException) { }
            }
            else
            {
                ApplyLocalizedTexts();
            }
        };

        LanguageService.OnLanguageChanged += _languageChangedHandler;

        Disposed += (s, e) =>
        {
            if (_languageChangedHandler != null)
            {
                LanguageService.OnLanguageChanged -= _languageChangedHandler;
                _languageChangedHandler = null;
            }
        };
    }

    private void ApplyLocalizedTexts()
    {
        if (!CanConfirmIssue()) { InvalidateIssue(); return; }
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn ? "Confirm Save Issue Preparation Draft" : "Xác nhận lưu hồ sơ xếp số";
        lblDialogTitle.Text = isEn
            ? "Save issue draft"
            : "Lưu danh sách bài và phân trang";
        lblActionBadge.Text = isEn ? "SAVE ISSUE DRAFT" : "LƯU HỒ SƠ XẾP SỐ";
        lblSummaryTitle.Text = isEn
            ? "Issue Composition and Pagination Summary:"
            : "Thông tin thành phần số báo:";

        lblMetaArticleCountTitle.Text = isEn ? "Total Articles:" : "Số lượng bài trong số:";
        lblMetaPageRangeTitle.Text = isEn ? "Issue Page Range:" : "Khoảng trang số báo:";
        lblMetaProofCheckTitle.Text = isEn ? "PDF and author response check:" : "Kiểm tra PDF và phản hồi tác giả:";
        lblMetaChangesTitle.Text = isEn ? "Article list changes:" : "Thay đổi danh sách bài:";

        lblArticlesListTitle.Text = isEn
            ? "Articles, pages and DOI:"
            : "Danh sách bài, trang và DOI:";

        colArtCode.HeaderText = isEn ? "Code" : "Mã bài";
        colArtTitle.HeaderText = isEn ? "Title" : "Tiêu đề";
        colArtPages.HeaderText = isEn ? "Pages" : "Trang";
        colArtDoi.HeaderText = isEn ? "DOI / Status" : "DOI / Trạng thái";
        colArtChange.HeaderText = isEn ? "Change" : "Thay đổi";

        lblNoteTitle.Text = isEn ? "Editor Internal Note:" : "Ghi chú nội bộ Biên tập viên:";
        lblNotice.Text = isEn
            ? "Notice: This action saves the issue composition and pagination as an internal draft. The issue has NOT been submitted for Editor-in-Chief review or published."
            : "Lưu danh sách bài và phân trang thành bản nháp. Chưa trình Tổng biên tập duyệt hoặc phát hành số báo.";

        btnConfirm.Text = isEn ? "Save draft" : "Lưu nháp";
        btnCancelAction.Text = isEn ? "Back" : "Quay lại";

        if (_snapshot != null)
        {
            lblIssueTitle.Text = isEn
                ? $"Journal Issue: {_snapshot.Title}"
                : $"Số tạp chí: {_snapshot.Title}";

            string plannedStr = _snapshot.PlannedDate.HasValue
                ? (isEn ? $" · Planned: {_snapshot.PlannedDate:dd/MM/yyyy}" : $" · Ngày dự kiến: {_snapshot.PlannedDate:dd/MM/yyyy}")
                : "";

            lblIssueMeta.Text = isEn
                ? $"Volume {_snapshot.Volume}, Issue {_snapshot.Number} (Year {_snapshot.Year}){plannedStr}"
                : $"Tập {_snapshot.Volume}, Số {_snapshot.Number} (Năm {_snapshot.Year}){plannedStr}";

            string status = (_snapshot.Status, isEn) switch { ("Draft", false) => "Bản nháp", ("Draft", true) => "Draft", _ => LanguageService.TranslateStatus(_snapshot.Status) };
            lblIssueStatus.Text = isEn ? $"Issue status: {status}" : $"Trạng thái số: {status}";
        }

        if (_draft != null && _snapshot != null)
        {
            int minArticles = SoTapChiService.GetMinimumArticles();
            string articleNotice = _draft.Rows.Count < minArticles
                ? (isEn ? $" (below {minArticles} minimum quota)" : $" (chưa đủ định mức {minArticles} bài để trình duyệt)")
                : (isEn ? " (quota satisfied)" : " (đủ định mức)");

            lblMetaArticleCountValue.Text = isEn
                ? $"{_draft.Rows.Count} articles{articleNotice}"
                : $"{_draft.Rows.Count} bài{articleNotice}";

            var pagedRows = _draft.Rows.Where(r => r.StartPage.HasValue && r.EndPage.HasValue).ToList();
            int unpagedCount = _draft.Rows.Count - pagedRows.Count;
            if (pagedRows.Count == 0)
            {
                lblMetaPageRangeValue.Text = isEn
                    ? "Unpaged (all articles have blank pages)"
                    : "Chưa phân trang (tất cả để trống)";
            }
            else
            {
                int minPage = pagedRows.Min(r => r.StartPage!.Value);
                int maxPage = pagedRows.Max(r => r.EndPage!.Value);
                if (unpagedCount > 0)
                {
                    lblMetaPageRangeValue.Text = isEn
                        ? $"{minPage} – {maxPage} ({unpagedCount} articles unpaged)"
                        : $"{minPage} – {maxPage} ({unpagedCount} bài chưa phân trang)";
                }
                else
                {
                    lblMetaPageRangeValue.Text = isEn
                        ? $"{minPage} – {maxPage} (all {_draft.Rows.Count} articles paged)"
                        : $"{minPage} – {maxPage} (đã phân trang đủ {_draft.Rows.Count} bài)";
                }
            }

            lblMetaProofCheckValue.Text = _draft.ProofsChecked
                ? (isEn ? "Verified against PDF and author feedback" : "Đã đối chiếu PDF và phản hồi tác giả")
                : (isEn ? "Not verified" : "Chưa đối chiếu");

            var oldIds = _snapshot.Rows.Select(r => r.ArticleId).ToHashSet();
            var newIds = _draft.Rows.Select(r => r.ArticleId).ToHashSet();
            int addedCount = newIds.Count(id => !oldIds.Contains(id));
            int removedCount = oldIds.Count(id => !newIds.Contains(id));

            if (addedCount == 0 && removedCount == 0)
            {
                lblMetaChangesValue.Text = isEn ? "No composition changes" : "Không có thay đổi thành phần bài";
            }
            else
            {
                lblMetaChangesValue.Text = isEn
                    ? $"+{addedCount} added, -{removedCount} removed"
                    : $"+{addedCount} bài thêm mới, -{removedCount} bài gỡ khỏi số";
            }

            txtNote.Text = _draft.Note ?? string.Empty;

            var removed=_snapshot.Candidates.Where(c=>oldIds.Contains(c.ArticleId)&&!newIds.Contains(c.ArticleId));
            lblMetaChangesValue.Text += string.Concat(removed.Select(c=>"\n− "+c.ArticleCode+": "+c.Title));
            // Render table
            dgvDraftArticles.Rows.Clear();
            foreach (var r in _draft.Rows)
            {
                var candidate = _snapshot.Candidates.FirstOrDefault(c => c.ArticleId == r.ArticleId);
                string code = candidate?.ArticleCode ?? "—";
                string title = candidate?.Title ?? "—";
                string pageStr = r.StartPage.HasValue && r.EndPage.HasValue
                    ? $"{r.StartPage} – {r.EndPage}"
                    : (isEn ? "Not paged" : "Chưa phân trang");

                string doiStr;
                if (!string.IsNullOrWhiteSpace(candidate?.Doi))
                {
                    string stateDesc = candidate.DoiState switch
                    {
                        "Verified" => isEn ? "Verified" : "Đã xác thực",
                        "Pending" => isEn ? "Pending" : "Chờ xác thực",
                        "Failed" => isEn ? "Failed" : "Lỗi xác thực",
                        "Superseded" => isEn ? "Superseded" : "Đã thay thế",
                        _ => candidate.DoiState
                    };
                    doiStr = $"{candidate.Doi} [{stateDesc}]";
                }
                else
                {
                    doiStr = isEn ? "(No DOI)" : "(Chưa có DOI)";
                }

                bool isAdded = !oldIds.Contains(r.ArticleId);
                string changeStr = isAdded
                    ? (isEn ? "+ Added" : "+ Thêm mới")
                    : (isEn ? "Retained" : "Giữ nguyên");

                int idx = dgvDraftArticles.Rows.Add(code, title, pageStr, doiStr, changeStr);
                if (isAdded)
                {
                    dgvDraftArticles.Rows[idx].DefaultCellStyle.BackColor = System.Drawing.Color.White;
                }
            }
        }
        dgvDraftArticles.ClearSelection(); dgvDraftArticles.CurrentCell = null;
        btnConfirm.Enabled = true; ConfigureReadableConfirmation(); FitIssueContent();
    }

    private void ConfigureReadableConfirmation()
    {
        AccountDialogLayout.Button(btnConfirm, true); AccountDialogLayout.Button(btnCancelAction);
    }

}
