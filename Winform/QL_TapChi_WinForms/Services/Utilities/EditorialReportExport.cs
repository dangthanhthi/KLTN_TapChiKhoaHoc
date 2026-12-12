using System.Drawing.Imaging;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace QL_TapChi_WinForms.Services;

internal enum ReportExportScope
{
    Manuscripts,   // Tab 1: Thống kê bản thảo (Trạng thái và Chuyên ngành)
    Reviewers,     // Reviewer invitation declines, at most 30 rows.
    Details        // Danh sách chi tiết bài báo
}

internal static class EditorialReportExport
{
    internal sealed record Table(string Title, string[] Headers, string[][] Rows, float[] Widths)
    {
        internal string? ScopeNote { get; init; }
    }

    internal static Table CreateMonthlyTable(EditorialMonthlyReportSnapshot data, bool en) => new(
        (en ? "Editorial work — " : "Công việc điều hành — ") + data.PeriodLabel(en),
        en ? ["Work recorded", "Count", "Unit", "Definition"] : ["Công việc ghi nhận", "Số lượng", "Đơn vị", "Cách tính"],
        data.Metrics.Select(m => new[] { MonthlyMetricName(m, en), m.Count.ToString(CultureInfo.InvariantCulture), MonthlyMetricUnit(m,en), MonthlyMetricDefinition(m,en) }).ToArray(),
        [300, 100, 130, 700]) { ScopeNote = MonthlyNote(data, en) };

    internal static Table CreateMonthlyReviewersTable(EditorialMonthlyReportSnapshot data, bool en)
    {
        var snapshot = new EditorialReportSnapshot([], data.TopDeclinedReviewers, data.LoadedAt);
        return CreateReviewersTable(snapshot, en) with { ScopeNote = MonthlyNote(data, en) + (en ? " Invitation cohort; response status at report time." : " Theo lời mời gửi trong tháng; trạng thái phản hồi tại lúc lập báo cáo.") };
    }

    private static string MonthlyNote(EditorialMonthlyReportSnapshot data, bool en) => data.PeriodLabel(en)
        + (en ? " · Vietnam time · recorded events; excluding withdrawn manuscripts." : " · Giờ Việt Nam · sự kiện đã ghi nhận; không gồm bài đã rút.");

    internal static string MonthlyMetricName(ReportMonthlyMetric m, bool en) => !en ? m.Name : m.Key switch
    {
        "received" => "New manuscripts received", "screening" => "Screening transitions", "decisions" => "Post-review decisions",
        "invitations" => "Reviewer invitations sent", "evaluations" => "Review reports received", "revisions" => "Author revisions submitted",
        "proofs" => "Proofs sent to authors", "issues" => "Issue publication actions", _ => m.Name
    };

    internal static string MonthlyMetricUnit(ReportMonthlyMetric m, bool en) => !en ? m.Unit : m.Key switch
    {
        "received" => "manuscripts", "screening" => "transitions", "decisions" => "decisions", "invitations" => "invitations",
        "evaluations" => "reports", "revisions" => "submissions", "proofs" => "proofs", "issues" => "actions", _ => m.Unit
    };

    internal static string MonthlyMetricDefinition(ReportMonthlyMetric m, bool en) => !en ? m.Definition : m.Key switch
    {
        "received" => "Submission date in the selected month; withdrawn manuscripts excluded.",
        "screening" => "Recorded transitions from screening to review, format revision or rejection; draft saves excluded.",
        "decisions" => "Recorded transitions out of Awaiting decision in the selected month; a manuscript may have multiple rounds.",
        "invitations" => "Activation date of reviewer invitations in the selected month; uninvited reserves excluded.",
        "evaluations" => "Official reports by evaluation date in the selected month; drafts excluded.",
        "revisions" => "Creation date of author revision submissions, independent of the original manuscript submission date.",
        "proofs" => "Creation date of author proof requests; resubmitted proof versions count separately.",
        "issues" => "Actual IssueReleaseAction/Publish audit date, independent of planned publication date.", _ => m.Definition
    };

    internal static Table CreateTable(EditorialReportSnapshot data, ReportExportScope scope, bool en) => scope switch
    {
        ReportExportScope.Reviewers => CreateReviewersTable(data, en),
        ReportExportScope.Manuscripts => CreateManuscriptsSummaryTable(data, en),
        _ => CreateDetailsTable(data, en)
    };

    internal static Table CreateTable(EditorialReportSnapshot data, bool summary, bool en) =>
        CreateTable(data, summary ? ReportExportScope.Manuscripts : ReportExportScope.Details, en);

    private static Table CreateReviewersTable(EditorialReportSnapshot data, bool en)
    {
        if (!data.ReviewerStatisticsAvailable) throw new InvalidOperationException(en ? "Reviewer data could not be loaded. Refresh before exporting." : "Chưa tải được dữ liệu phản biện. Làm mới trước khi xuất báo cáo.");
        int rank = 1;
        var rows = data.TopDeclinedReviewers.Select(r => new[]
        {
            (rank++).ToString(CultureInfo.InvariantCulture),
            r.Name,
            string.IsNullOrWhiteSpace(r.Institution) ? (en ? "Not updated" : "Chưa cập nhật") : r.Institution,
            r.TotalInvitations.ToString(CultureInfo.InvariantCulture),
            r.DeclinedCount.ToString(CultureInfo.InvariantCulture),
            r.DeclineRate.ToString("0.#", CultureInfo.InvariantCulture) + "%"
        }).ToArray();

        return new(
            en ? "Top 30 reviewers declining invitations" : "Top 30 người phản biện từ chối lời mời nhiều nhất",
            en ? ["#", "Reviewer", "Affiliation", "Invitations", "Declined", "Decline rate"]
               : ["STT", "Người phản biện", "Đơn vị", "Số lần mời", "Số lần từ chối", "Tỉ lệ từ chối"],
            rows,
            [70, 240, 520, 130, 130, 140]
        );
    }

    private static Table CreateManuscriptsSummaryTable(EditorialReportSnapshot data, bool en)
    {
        var rows = data.Statuses.Select(x => new[] { en ? "Status" : "Trạng thái", LanguageStatus(x.Name, en), x.Count.ToString(CultureInfo.InvariantCulture) })
            .Concat(data.Categories.Select(x => new[] { en ? "Research field" : "Chuyên ngành", FieldName(x.Name, en), x.Count.ToString(CultureInfo.InvariantCulture) })).ToArray();
        return new(
            en ? "Manuscript summary statistics" : "Báo cáo thống kê bản thảo",
            en ? ["Group", "Name", "Articles"] : ["Nhóm", "Tên", "Số bài"],
            rows,
            [260, 540, 180]
        );
    }

    private static Table CreateDetailsTable(EditorialReportSnapshot data, bool en)
    {
        return new(
            en ? "Detailed manuscript list" : "Danh sách bài báo",
            en ? ["Code", "Title", "Author", "Research field", "Status", "Issue", "DOI", "Submitted"]
               : ["Mã bài", "Tiêu đề", "Tác giả", "Chuyên ngành", "Trạng thái", "Số tạp chí", "DOI", "Ngày gửi"],
            data.Articles.Select(a => new[]
            {
                $"JST-{a.Id:D4}",
                a.Title,
                a.Author,
                FieldName(a.Category, en),
                LanguageStatus(a.Status, en),
                a.Issue,
                a.Doi,
                a.Received?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? ""
            }).ToArray(),
            [110, 410, 200, 220, 180, 130, 230, 130]
        );
    }

    private static string LanguageStatus(string text, bool en) => en ? LanguageService.TranslateStatus(text) : text;
    private static string FieldName(string text, bool en) => !en ? text : text == "Chưa ghi nhận chuyên ngành" ? "Research field not recorded" : LanguageService.TranslateField(text);

    internal static void Write(string path, Table table, DateTimeOffset loadedAt, int total, bool en, Func<bool> stillAllowed)
    {
        string extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension is not (".xlsx" or ".pdf" or ".csv"))
            throw new InvalidOperationException(en ? "Choose an Excel, CSV, or PDF file." : "Chọn file Excel, CSV hoặc PDF.");
        if (!stillAllowed()) throw new InvalidOperationException(en ? "Your session has changed." : "Thông tin đăng nhập đã thay đổi.");
        string temp = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, ".report-" + Guid.NewGuid().ToString("N") + ".tmp");

        string note = table.ScopeNote ?? (table.Headers.Length == 6
            ? (en ? $"Reviewer invitation declines. {table.Rows.Length} reviewers. Loaded {loadedAt:dd/MM/yyyy HH:mm:ss zzz}."
                  : $"Thống kê từ chối lời mời phản biện. {table.Rows.Length} chuyên gia. Tải lúc {loadedAt:dd/MM/yyyy HH:mm:ss zzz}.")
            : (en ? $"Entire journal, excluding withdrawn manuscripts. {total} articles. Loaded {loadedAt:dd/MM/yyyy HH:mm:ss zzz}."
                  : $"Toàn tạp chí, không gồm bài đã rút. {total} bài. Tải lúc {loadedAt:dd/MM/yyyy HH:mm:ss zzz}."));

        try
        {
            if (extension == ".xlsx") WriteExcel(temp, table, note);
            else if (extension == ".csv") WriteCsv(temp, table, note, en);
            else WritePdf(temp, table, note, en);

            if (!stillAllowed()) throw new InvalidOperationException(en ? "Your session has changed. File was not saved." : "Thông tin đăng nhập đã thay đổi. Chưa lưu file.");
            File.Move(temp, path, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    private static object? MapCellValue(Table table, string value, int index)
    {
        if (table.Headers.Length == 4 && index == 1 && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var monthlyCount))
            return monthlyCount;
        if (table.Headers.Length == 3 && index == 2 && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var c))
            return c;
        if (table.Headers.Length == 6 && (index == 0 || index == 3 || index == 4) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
            return n;
        if (table.Headers[index] is "Ngày gửi" or "Submitted" && DateTime.TryParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;
        return value;
    }

    private static void WriteExcel(string path, Table table, string note)
    {
        var rows = table.Rows.Select(r => r.Select((v, i) => MapCellValue(table, v, i)).ToArray()).ToArray();
        SpreadsheetExportWriter.Write(path, new(table.Headers, rows, table.Widths.Select(w => (double)w / 9).ToArray(), table.Title, note), ".xlsx");
    }

    private static void WriteCsv(string path, Table table, string note, bool en)
    {
        var rows = table.Rows.Select(r => r.Select((v, i) => MapCellValue(table, v, i)).ToArray()).ToArray();
        // CSV has no title/note section; retain the selected month in a regular scope column.
        if (table.ScopeNote is not null)
        {
            var headers = new[] { en ? "Report scope" : "Phạm vi báo cáo" }.Concat(table.Headers).ToArray();
            var scopedRows = rows.Select(r => new object?[] { note }.Concat(r).ToArray()).ToArray();
            SpreadsheetExportWriter.Write(path, new(headers, scopedRows, new[] { 48d }.Concat(table.Widths.Select(w => (double)w / 9)).ToArray(), table.Title, note), ".csv");
        }
        else SpreadsheetExportWriter.Write(path, new(table.Headers, rows, table.Widths.Select(w => (double)w / 9).ToArray(), table.Title, note), ".csv");
    }

    private static void WritePdf(string path, Table table, string note, bool en)
    {
        using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        var offsets = new SortedDictionary<int, long>();
        var pages = new List<int>();
        void Raw(string s) => output.Write(Encoding.ASCII.GetBytes(s));
        void Obj(int id, string body) { offsets[id] = output.Position; Raw($"{id} 0 obj\n{body}\nendobj\n"); }
        Raw("%PDF-1.4\n");
        using var image = new Bitmap(1754, 1240);
        using var g = Graphics.FromImage(image);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using var font = new Font("Segoe UI", 18, FontStyle.Regular, GraphicsUnit.Pixel);
        using var bold = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Pixel);
        using var heading = new Font("Segoe UI", 28, FontStyle.Bold, GraphicsUnit.Pixel);
        float[] widths = table.Widths.Select(w => w * 1634 / table.Widths.Sum()).ToArray();
        const float line = 27, bottom = 1155;
        float y = 0;
        void BeginPage()
        {
            g.Clear(Color.White); g.DrawString(table.Title, heading, Brushes.Black, 60, 35);
            g.DrawString(note, font, Brushes.DimGray, new RectangleF(60, 85, 1634, 58));
            y = 153; float x = 60;
            for (int c = 0; c < widths.Length; c++)
            {
                g.FillRectangle(Brushes.AliceBlue, x, y, widths[c], 66);
                g.DrawRectangle(Pens.LightGray, x, y, widths[c], 66);
                g.DrawString(table.Headers[c], bold, Brushes.Black, new RectangleF(x + 7, y + 5, widths[c] - 14, 58));
                x += widths[c];
            }
            y += 66;
        }
        void EndPage()
        {
            int n = pages.Count; g.DrawString((en ? "Page " : "Trang ") + (n + 1), font, Brushes.DimGray, 60, 1185);
            using var jpeg = new MemoryStream(); image.Save(jpeg, ImageFormat.Jpeg); byte[] bytes = jpeg.ToArray();
            int page = 3 + n * 3, content = page + 1, pic = page + 2; pages.Add(page);
            Obj(page, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 842 595] /Resources << /XObject << /Im0 {pic} 0 R >> >> /Contents {content} 0 R >>");
            string command = "q 842 0 0 595 0 0 cm /Im0 Do Q\n";
            Obj(content, $"<< /Length {command.Length} >>\nstream\n{command}endstream");
            offsets[pic] = output.Position; Raw($"{pic} 0 obj\n<< /Type /XObject /Subtype /Image /Width 1754 /Height 1240 /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {bytes.Length} >>\nstream\n");
            output.Write(bytes); Raw("\nendstream\nendobj\n");
        }
        string[] Wrap(string value, float width)
        {
            if (width <= 10) width = 10;
            var result = new List<string>();
            foreach (string paragraph in value.Replace("\r", "").Split('\n'))
            {
                string remaining = paragraph;
                while (remaining.Length > 0)
                {
                    int lo = 1, hi = remaining.Length;
                    while (lo < hi) { int mid = (lo + hi + 1) / 2; if (g.MeasureString(remaining[..mid], font).Width <= width) lo = mid; else hi = mid - 1; }
                    int take = lo;
                    if (take < remaining.Length) { int space = remaining.LastIndexOf(' ', take - 1, take); if (space > take / 2) take = space + 1; }
                    result.Add(remaining[..take]); remaining = remaining[take..];
                }
                if (paragraph.Length == 0) result.Add("");
            }
            return result.ToArray();
        }
        BeginPage();
        if (table.Rows.Length == 0) g.DrawString(en ? "No data available." : "Chưa có dữ liệu.", font, Brushes.Black, 67, y + 15);
        foreach (var row in table.Rows)
        {
            var cells = row.Select((s, i) => Wrap(s, widths[i] - 18)).ToArray();
            int lines = cells.Max(c => c.Length), offset = 0;
            while (offset < lines)
            {
                if (y + line + 12 > bottom) { EndPage(); BeginPage(); }
                int take = Math.Min(lines - offset, (int)((bottom - y - 12) / line));
                float height = take * line + 12, x = 60;
                for (int c = 0; c < cells.Length; c++)
                {
                    g.DrawRectangle(Pens.LightGray, x, y, widths[c], height);
                    for (int l = 0; l < take && offset + l < cells[c].Length; l++)
                        g.DrawString(cells[c][offset + l], font, Brushes.Black, x + 7, y + 6 + l * line);
                    if (c == 0 && offset >= cells[c].Length)
                        g.DrawString(row[0], font, Brushes.Black, new RectangleF(x + 7, y + 6, widths[c] - 14, height - 12));
                    x += widths[c];
                }
                y += height; offset += take;
            }
        }
        EndPage();
        Obj(1, "<< /Type /Catalog /Pages 2 0 R >>"); Obj(2, $"<< /Type /Pages /Count {pages.Count} /Kids [{string.Join(" ", pages.Select(p => $"{p} 0 R"))}] >>");
        long start = output.Position; int count = offsets.Keys.Max() + 1;
        Raw($"xref\n0 {count}\n0000000000 65535 f \n");
        for (int id = 1; id < count; id++) Raw(offsets[id].ToString("D10", CultureInfo.InvariantCulture) + " 00000 n \n");
        Raw($"trailer\n<< /Size {count} /Root 1 0 R >>\nstartxref\n{start}\n%%EOF\n");
    }
}
