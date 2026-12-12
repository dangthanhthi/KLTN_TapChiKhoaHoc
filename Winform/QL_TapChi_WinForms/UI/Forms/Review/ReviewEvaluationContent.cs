using System.Text.RegularExpressions;

namespace QL_TapChi_WinForms.UI.Forms
{
    internal record ReviewCommentSection(string Title, string Text);

    internal static class ReviewEvaluationContent
    {
        // Labels used by reviewer-core.js packReview on the web portal (BM-04).
        internal static readonly string[] WebLabels =
        {
            "Tiêu đề bài báo",
            "Những điểm mới trong nội dung",
            "Vấn đề đặt ra, luận cứ, luận điểm và kết luận",
            "Bố cục",
            "Trình bày hình vẽ, biểu đồ",
            "Văn phạm",
            "Vấn đề cần chỉnh sửa hoặc bổ sung về nội dung",
            "Vấn đề cần chỉnh sửa hoặc bổ sung về hình thức"
        };
        internal static readonly string[] ScoreLabels = { "Tính mới và đóng góp", "Phương pháp và dữ liệu", "Kết quả và thảo luận", "Trình bày và trích dẫn", "Điểm tổng kết" };
        internal static readonly string[] ScoreLabelsEn = { "Novelty & Contribution", "Methodology & Data", "Results & Discussion", "Presentation & Citation", "Total Score" };

        internal static string GetScoreLabel(int index, bool isEn)
        {
            if (isEn && index >= 0 && index < ScoreLabelsEn.Length) return ScoreLabelsEn[index];
            if (index >= 0 && index < ScoreLabels.Length) return ScoreLabels[index];
            return "";
        }
        private const string LegacyFormat = "[1. NHẬN XÉT ĐỊNH DẠNG và THỂ THỨC]";
        private const string LegacyContent = "[2. NHẬN XÉT CHUYÊN MÔN và ĐÓNG GÓP KHOA HỌC]";

        internal static string GetSectionTitle(string title, bool isEn)
        {
            if (!isEn) return title;
            return title switch
            {
                "Tiêu đề bài báo" => "Article Title",
                "Những điểm mới trong nội dung" => "Novelty in Content",
                "Vấn đề đặt ra, luận cứ, luận điểm và kết luận" => "Problem Formulation, Arguments & Conclusions",
                "Bố cục" => "Structure & Organization",
                "Trình bày hình vẽ, biểu đồ" => "Figures & Diagrams Presentation",
                "Văn phạm" => "Grammar & Academic Style",
                "Vấn đề cần chỉnh sửa hoặc bổ sung về nội dung" => "Content Revisions Needed",
                "Vấn đề cần chỉnh sửa hoặc bổ sung về hình thức" => "Format & Styling Revisions Needed",
                "Hình thức và định dạng" or "Thể thức và định dạng" => "Format & Styling",
                "Chuyên môn và đóng góp khoa học" => "Technical Quality & Scientific Contribution",
                "Nhận xét gửi tác giả" => "Comments for Author",
                _ => title
            };
        }

        internal static IReadOnlyList<ReviewCommentSection> Parse(string? text)
        {
            string source = (text ?? "").ReplaceLineEndings("\n").Trim();
            string markers = string.Join("|", WebLabels.Select(Regex.Escape));
            var matches = Regex.Matches(source, $@"^(?<title>{markers}):[ \t]*\n?", RegexOptions.Multiline);
            // Some older web submissions lost line breaks between all eight fields.
            // Recognize only the complete ordered form; unfamiliar free text stays intact.
            if (matches.Count < WebLabels.Length && source.StartsWith(WebLabels[0] + ":", StringComparison.Ordinal))
            {
                var inline = Regex.Matches(source, $@"(?<title>{markers}):[ \t]*\n?");
                if (inline.Count == WebLabels.Length && inline.Select(m => m.Groups["title"].Value).SequenceEqual(WebLabels))
                    matches = inline;
            }
            // Preserve free text and unfamiliar formats instead of discarding parts of a review.
            if (matches.Count > 0 && matches[0].Index == 0
                && (matches.Count > 1 || Regex.IsMatch(source, $@"^(?:{markers}):[ \t]*\n")))
            {
                var sections = new Dictionary<string, string>();
                for (int i = 0; i < matches.Count; i++)
                {
                    string title = matches[i].Groups["title"].Value;
                    if (sections.ContainsKey(title)) return new[] { new ReviewCommentSection("Nhận xét gửi tác giả", source) };
                    int start = matches[i].Index + matches[i].Length;
                    int end = i + 1 < matches.Count ? matches[i + 1].Index : source.Length;
                    sections[title] = source[start..end].Trim();
                }
                return WebLabels.Select(label => new ReviewCommentSection(label, sections.GetValueOrDefault(label, ""))).ToArray();
            }
            int formatAt = source.IndexOf(LegacyFormat, StringComparison.Ordinal);
            int contentAt = source.IndexOf(LegacyContent, StringComparison.Ordinal);
            if (formatAt >= 0 && contentAt >= 0 && Math.Min(formatAt, contentAt) == 0)
            {
                string ReadSection(int at, string marker, int other) => source[(at + marker.Length)..(other > at ? other : source.Length)].Trim();
                return new[]
                {
                    new ReviewCommentSection("Hình thức và định dạng", ReadSection(formatAt, LegacyFormat, contentAt)),
                    new ReviewCommentSection("Chuyên môn và đóng góp khoa học", ReadSection(contentAt, LegacyContent, formatAt))
                };
            }
            return new[] { new ReviewCommentSection("Nhận xét gửi tác giả", source) };
        }

        internal static string ForDisplay(string? text, bool isEn = false)
        {
            var sections = Parse(text);
            string Body(string value) => string.IsNullOrWhiteSpace(value)
                ? (isEn ? "No comments provided." : "Không có nhận xét ở mục này.")
                : value.ReplaceLineEndings("\r\n");
            if (sections.Count == 1) return Body(sections[0].Text);
            return string.Join("\r\n\r\n", sections.Select(s => GetSectionTitle(s.Title, isEn) + ":\r\n" + Body(s.Text)));
        }

        internal static string Recommendation(string? value, bool isEn = false)
        {
            if (isEn) return Services.LanguageService.TranslateRecommendation(value);
            return value?.Trim() switch
            {
                null or "" => "Chưa có kiến nghị",
                "Chấp nhận đăng" or "Được đăng (Chấp nhận đăng)" or "Chấp nhận" => "Chấp nhận đăng",
                "Từ chối đăng" or "Không được đăng (Từ chối đăng)" or "Từ chối" => "Từ chối đăng",
                "Chỉnh sửa nhỏ" or "Chỉnh sửa nhỏ không cần phản biện lại" or "Sửa lại và không cần gửi phản biện" => "Chỉnh sửa nhỏ",
                "Chỉnh sửa lớn" or "Chỉnh sửa lớn và phản biện lại" or "Chỉnh sửa lớn và phản biện lại vòng 2" or "Sửa lại để có thể đăng (Cần phản biện lại)" => "Chỉnh sửa lớn",
                _ => value!.Trim()
            };
        }
    }
}
