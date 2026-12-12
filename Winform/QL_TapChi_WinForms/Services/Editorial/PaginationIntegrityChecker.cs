using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services.Editorial
{
    public enum PaginationIssueSeverity
    {
        Info,
        Warning,
        Error
    }

    public enum PaginationIssueType
    {
        MissingPages,
        InvalidPageRange,
        PageOverlap,
        PageGap,
        MissingDOI,
        UnapprovedProof,
        DuplicateDOI,
        InsufficientArticles
    }

    public class PaginationIssueItem
    {
        public PaginationIssueSeverity Severity { get; set; }
        public PaginationIssueType Type { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public BaiBao? PrimaryArticle { get; set; }
        public BaiBao? SecondaryArticle { get; set; }
        public int? PageStart { get; set; }
        public int? PageEnd { get; set; }
        public int? GapStart { get; set; }
        public int? GapEnd { get; set; }
    }

    public class PaginationIntegrityReport
    {
        public bool IsValid => Issues.All(i => i.Severity != PaginationIssueSeverity.Error);
        public bool HasWarnings => Issues.Any(i => i.Severity == PaginationIssueSeverity.Warning);
        public int TotalArticles { get; set; }
        public int AssignedArticlesCount { get; set; }
        public int UnassignedArticlesCount { get; set; }
        public int MinPage { get; set; }
        public int MaxPage { get; set; }
        public int TotalPagesSpan => (MaxPage >= MinPage && MinPage > 0) ? (MaxPage - MinPage + 1) : 0;
        public int OverlapCount => Issues.Count(i => i.Type == PaginationIssueType.PageOverlap);
        public int GapCount => Issues.Count(i => i.Type == PaginationIssueType.PageGap);
        public int MissingDoiCount => Issues.Count(i => i.Type == PaginationIssueType.MissingDOI);
        public int UnapprovedProofCount => Issues.Count(i => i.Type == PaginationIssueType.UnapprovedProof);
        public int DuplicateDoiCount => Issues.Count(i => i.Type == PaginationIssueType.DuplicateDOI);
        public int InsufficientArticlesCount => Issues.Count(i => i.Type == PaginationIssueType.InsufficientArticles);

        public List<PaginationIssueItem> Issues { get; } = new();

        public Color StatusBadgeBgColor
        {
            get
            {
                if (!IsValid) return Color.FromArgb(254, 242, 242);
                if (HasWarnings) return Color.FromArgb(254, 243, 199);
                return Color.FromArgb(240, 253, 244);
            }
        }

        public Color StatusBadgeTextColor
        {
            get
            {
                if (!IsValid) return Color.FromArgb(185, 28, 28);
                if (HasWarnings) return Color.FromArgb(180, 83, 9);
                return Color.FromArgb(21, 128, 61);
            }
        }

        public Color StatusBadgeBorderColor
        {
            get
            {
                if (!IsValid) return Color.FromArgb(252, 165, 165);
                if (HasWarnings) return Color.FromArgb(252, 211, 77);
                return Color.FromArgb(134, 239, 172);
            }
        }

        public string GetStatusSummary(bool isEn = false)
        {
            if (TotalArticles == 0)
            {
                return isEn ? "No articles assigned to this issue." : "Số tạp chí chưa có bài báo nào.";
            }

            if (!IsValid)
            {
                int errCount = Issues.Count(i => i.Severity == PaginationIssueSeverity.Error);
                return isEn
                    ? $"Found {errCount} pagination/metadata error(s) (overlaps, unassigned pages, or duplicate DOIs). Fix required before publication."
                    : $"Phát hiện {errCount} lỗi về mục lục, số trang hoặc DOI. Cần sửa trước khi duyệt phát hành.";
            }

            if (HasWarnings)
            {
                var parts = new List<string>();
                if (InsufficientArticlesCount > 0) parts.Add(isEn
                    ? $"{TotalArticles}/{SoTapChiService.GetMinimumArticles()} minimum articles"
                    : $"{TotalArticles}/{SoTapChiService.GetMinimumArticles()} bài tối thiểu");
                if (GapCount > 0) parts.Add(isEn ? $"{GapCount} page gap(s)" : $"{GapCount} khoảng thiếu số trang");
                if (MissingDoiCount > 0) parts.Add(isEn ? $"{MissingDoiCount} missing DOI(s)" : $"{MissingDoiCount} bài chưa cấp DOI");
                if (UnapprovedProofCount > 0) parts.Add(isEn ? $"{UnapprovedProofCount} unapproved proof(s)" : $"{UnapprovedProofCount} bài chưa duyệt in thử");

                return isEn
                    ? $"Pagination valid, with warnings: {string.Join(", ", parts)}."
                    : $"Mục lục hợp lệ, có lưu ý: {string.Join(", ", parts)}.";
            }

            return isEn
                ? $"Continuous pagination verified (pp. {MinPage} - {MaxPage}, {TotalArticles} articles, 100% DOI & proofs ready)."
                : $"Mục lục và dãy trang hoàn toàn liền mạch (trang {MinPage} - {MaxPage}, {TotalArticles} bài báo, 100% đủ DOI và duyệt in thử).";
        }
    }

    public static class PaginationIntegrityChecker
    {
        public static PaginationIntegrityReport Check(int maSoTapChi)
        {
            var articles = SoTapChiService.GetDanhSachBaiBaoTrongSo(maSoTapChi);
            return Check(articles);
        }

        public static PaginationIntegrityReport Check(List<BaiBao> articles)
        {
            var report = new PaginationIntegrityReport
            {
                TotalArticles = articles?.Count ?? 0
            };

            if (articles == null || articles.Count == 0)
                return report;

            var assigned = new List<BaiBao>();

            // 1. Kiểm tra từng bài báo: Trang bắt đầu, kết thúc, DOI, Trạng thái proof
            foreach (var art in articles)
            {
                bool hasStart = art.TrangBatDau.HasValue && art.TrangBatDau.Value > 0;
                bool hasEnd = art.TrangKetThuc.HasValue && art.TrangKetThuc.Value > 0;

                if (!hasStart || !hasEnd)
                {
                    report.Issues.Add(new PaginationIssueItem
                    {
                        Severity = PaginationIssueSeverity.Error,
                        Type = PaginationIssueType.MissingPages,
                        PrimaryArticle = art,
                        Message = $"Bài báo #{art.MaDinhDanh} ({art.TieuDe}) chưa được gán số trang bắt đầu/kết thúc.",
                        Details = $"Mã bài: {art.MaBaiBao}, Tác giả: {art.TenTacGia}"
                    });
                }
                else if (art.TrangKetThuc!.Value < art.TrangBatDau!.Value)
                {
                    report.Issues.Add(new PaginationIssueItem
                    {
                        Severity = PaginationIssueSeverity.Error,
                        Type = PaginationIssueType.InvalidPageRange,
                        PrimaryArticle = art,
                        PageStart = art.TrangBatDau.Value,
                        PageEnd = art.TrangKetThuc.Value,
                        Message = $"Bài báo #{art.MaDinhDanh} có khoảng trang không hợp lệ ({art.TrangBatDau} - {art.TrangKetThuc}).",
                        Details = "Trang kết thúc nhỏ hơn trang bắt đầu."
                    });
                }
                else
                {
                    assigned.Add(art);
                }

                // Cảnh báo DOI
                if (string.IsNullOrWhiteSpace(art.MaDOI))
                {
                    report.Issues.Add(new PaginationIssueItem
                    {
                        Severity = PaginationIssueSeverity.Warning,
                        Type = PaginationIssueType.MissingDOI,
                        PrimaryArticle = art,
                        Message = $"Bài báo #{art.MaDinhDanh} chưa được cấp mã định danh số (DOI).",
                        Details = "Nên cấp đủ DOI trước khi phát hành để bạn đọc có thể trích dẫn bài."
                    });
                }

                // Cảnh báo tình trạng duyệt in thử (Proofreading)
                if (art.TrangThai != "Sẵn sàng xuất bản" && art.TrangThai != "Đã xuất bản" && art.TrangThai != "Chờ xuất bản")
                {
                    report.Issues.Add(new PaginationIssueItem
                    {
                        Severity = PaginationIssueSeverity.Warning,
                        Type = PaginationIssueType.UnapprovedProof,
                        PrimaryArticle = art,
                        Message = $"Bài báo #{art.MaDinhDanh} đang ở trạng thái '{art.TrangThai}', chưa qua bước 'Sẵn sàng xuất bản'.",
                        Details = "Cần có xác nhận của tác giả cho bản in thử cuối cùng."
                    });
                }
            }

            // 1b. Kiểm tra trùng lặp DOI giữa các bài trong số tạp chí (CrossRef uniqueness)
            var articlesWithDoi = articles.Where(a => !string.IsNullOrWhiteSpace(a.MaDOI)).ToList();
            var duplicateDoiGroups = articlesWithDoi
                .GroupBy(a => a.MaDOI!.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1);

            foreach (var grp in duplicateDoiGroups)
            {
                var groupedArticles = grp.ToList();
                for (int i = 0; i < groupedArticles.Count - 1; i++)
                {
                    for (int j = i + 1; j < groupedArticles.Count; j++)
                    {
                        var a1 = groupedArticles[i];
                        var a2 = groupedArticles[j];
                        report.Issues.Add(new PaginationIssueItem
                        {
                            Severity = PaginationIssueSeverity.Error,
                            Type = PaginationIssueType.DuplicateDOI,
                            PrimaryArticle = a1,
                            SecondaryArticle = a2,
                            Message = $"Trùng lặp mã DOI '{grp.Key}' giữa bài #{a1.MaDinhDanh} ('{a1.TieuDe}') và bài #{a2.MaDinhDanh} ('{a2.TieuDe}').",
                            Details = "Mỗi bài phải có một DOI riêng, không trùng bài khác."
                        });
                    }
                }
            }

            int minArticles = SoTapChiService.GetMinimumArticles();
            if (articles.Count > 0 && articles.Count < minArticles)
            {
                report.Issues.Add(new PaginationIssueItem
                {
                    Severity = PaginationIssueSeverity.Warning,
                    Type = PaginationIssueType.InsufficientArticles,
                    Message = LanguageService.CurrentLanguage == "en"
                        ? $"The issue contains only {articles.Count}/{minArticles} articles ({minArticles - articles.Count} more required to meet the publication threshold of {minArticles} articles)."
                        : $"Số tạp chí mới có {articles.Count}/{minArticles} bài báo (cần bổ sung thêm {minArticles - articles.Count} bài để đạt định mức tối thiểu {minArticles} bài để phát hành).",
                    Details = LanguageService.CurrentLanguage == "en"
                        ? $"According to publication regulations, an issue must contain at least {minArticles} articles before submission and release."
                        : $"Theo quy chế xuất bản ấn phẩm, một số tạp chí phải có tối thiểu {minArticles} bài báo trước khi trình Tổng biên tập duyệt và phát hành."
                });
            }

            report.AssignedArticlesCount = assigned.Count;
            report.UnassignedArticlesCount = report.TotalArticles - assigned.Count;

            // 2. Sắp xếp các bài đã gán trang theo TrangBatDau tăng dần
            assigned.Sort((a, b) =>
            {
                int startA = a.TrangBatDau ?? 0;
                int startB = b.TrangBatDau ?? 0;
                int cmp = startA.CompareTo(startB);
                if (cmp != 0) return cmp;
                return (a.TrangKetThuc ?? 0).CompareTo(b.TrangKetThuc ?? 0);
            });

            if (assigned.Count > 0)
            {
                report.MinPage = assigned.Min(a => a.TrangBatDau!.Value);
                report.MaxPage = assigned.Max(a => a.TrangKetThuc!.Value);
            }

            // 3. Kiểm tra Trùng lặp / Chồng chéo trang (Page Overlap)
            for (int i = 0; i < assigned.Count; i++)
            {
                var a1 = assigned[i];
                for (int j = i + 1; j < assigned.Count; j++)
                {
                    var a2 = assigned[j];
                    if (a1.TrangBatDau!.Value <= a2.TrangKetThuc!.Value && a1.TrangKetThuc!.Value >= a2.TrangBatDau!.Value)
                    {
                        report.Issues.Add(new PaginationIssueItem
                        {
                            Severity = PaginationIssueSeverity.Error,
                            Type = PaginationIssueType.PageOverlap,
                            PrimaryArticle = a1,
                            SecondaryArticle = a2,
                            PageStart = Math.Max(a1.TrangBatDau.Value, a2.TrangBatDau.Value),
                            PageEnd = Math.Min(a1.TrangKetThuc.Value, a2.TrangKetThuc.Value),
                            Message = $"Trùng lặp khoảng trang giữa bài #{a1.MaDinhDanh} (trang {a1.TrangBatDau}-{a1.TrangKetThuc}) và bài #{a2.MaDinhDanh} (trang {a2.TrangBatDau}-{a2.TrangKetThuc}).",
                            Details = $"Các bài trùng nhau ở trang {Math.Max(a1.TrangBatDau.Value, a2.TrangBatDau.Value)} đến {Math.Min(a1.TrangKetThuc.Value, a2.TrangKetThuc.Value)}."
                        });
                    }
                }
            }

            // 4. Kiểm tra Khoảng khuyết trang (Page Gaps)
            // Kiểm tra xem số báo có bắt đầu từ trang 1 không
            if (assigned.Count > 0 && report.MinPage > 1)
            {
                report.Issues.Add(new PaginationIssueItem
                {
                    Severity = PaginationIssueSeverity.Warning,
                    Type = PaginationIssueType.PageGap,
                    GapStart = 1,
                    GapEnd = report.MinPage - 1,
                    Message = $"Số báo bắt đầu từ trang {report.MinPage} thay vì trang 1 (Khoảng trống trang 1 đến {report.MinPage - 1}).",
                    Details = "Nếu các trang đầu dành cho Lời tựa/Mục lục/Hội đồng biên tập thì có thể bỏ qua cảnh báo này."
                });
            }

            // Kiểm tra khuyết trang giữa các bài kế tiếp nhau
            for (int i = 0; i < assigned.Count - 1; i++)
            {
                var cur = assigned[i];
                var next = assigned[i + 1];

                if (cur.TrangKetThuc!.Value + 1 < next.TrangBatDau!.Value)
                {
                    int gapFrom = cur.TrangKetThuc.Value + 1;
                    int gapTo = next.TrangBatDau.Value - 1;
                    report.Issues.Add(new PaginationIssueItem
                    {
                        Severity = PaginationIssueSeverity.Warning,
                        Type = PaginationIssueType.PageGap,
                        PrimaryArticle = cur,
                        SecondaryArticle = next,
                        GapStart = gapFrom,
                        GapEnd = gapTo,
                        Message = $"Khoảng trống {gapTo - gapFrom + 1} trang (trang {gapFrom} - {gapTo}) giữa bài #{cur.MaDinhDanh} (kết thúc trang {cur.TrangKetThuc}) và bài #{next.MaDinhDanh} (bắt đầu trang {next.TrangBatDau}).",
                        Details = "Vui lòng kiểm tra lại dàn trang để tránh bỏ sót bài hoặc đánh số trang sai lệch."
                    });
                }
            }

            return report;
        }

        /// <summary>
        /// Tính toán khoảng trang kế tiếp khả dụng cho bài báo mới gán vào số tạp chí
        /// </summary>
        public static (int SuggestedStart, int SuggestedEnd) GetNextAvailablePageRange(int maSoTapChi, int defaultLength = 10, int? excludeArticleId = null)
        {
            var articles = SoTapChiService.GetDanhSachBaiBaoTrongSo(maSoTapChi);
            if (excludeArticleId.HasValue)
            {
                articles = articles.Where(a => a.MaBaiBao != excludeArticleId.Value).ToList();
            }

            var assigned = articles.Where(a => a.TrangKetThuc.HasValue && a.TrangKetThuc.Value > 0).ToList();
            if (assigned.Count == 0)
            {
                return (1, defaultLength);
            }

            int maxEnd = assigned.Max(a => a.TrangKetThuc!.Value);
            int nextStart = maxEnd + 1;
            int nextEnd = nextStart + Math.Max(1, defaultLength) - 1;
            return (nextStart, nextEnd);
        }

        /// <summary>
        /// Kiểm tra xung đột trang nhanh cho 1 bài báo trước khi lưu vào số tạp chí
        /// </summary>
        public static (bool HasConflict, string? ConflictDetails) CheckSingleArticlePageConflict(int maSoTapChi, int articleId, int startPage, int endPage)
        {
            if (startPage <= 0 || endPage < startPage)
            {
                return (true, "Số trang phải lớn hơn 0; trang cuối không được nhỏ hơn trang đầu.");
            }

            List<BaiBao> articles;
            try
            {
                articles = BaiBaoService.GetAllBaiBao(requireSuccess: true)
                    .Where(a => a.MaSoTapChi == maSoTapChi).ToList();
            }
            catch (InvalidOperationException)
            {
                return (true, "Không tải được danh sách bài để kiểm tra trùng trang. Vui lòng thử lại.");
            }
            foreach (var a in articles)
            {
                if (a.MaBaiBao == articleId) continue;
                if (!a.TrangBatDau.HasValue || !a.TrangKetThuc.HasValue) continue;

                if (startPage <= a.TrangKetThuc.Value && endPage >= a.TrangBatDau.Value)
                {
                    return (true, $"Trùng số trang ({startPage}-{endPage}) với bài #{a.MaDinhDanh}: '{a.TieuDe}' (trang {a.TrangBatDau}-{a.TrangKetThuc}).");
                }
            }

            return (false, null);
        }
    }
}
