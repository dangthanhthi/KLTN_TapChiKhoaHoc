using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace QL_TapChi_WinForms.Services;

internal static class SpreadsheetExportWriter
{
    internal sealed record Table(string[] Headers, object?[][] Rows, double[] Widths, string Title = "", string Note = "");
    private const string Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private const string Ss = "urn:schemas-microsoft-com:office:spreadsheet";
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    internal static void Write(string path, Table table, string format)
    {
        int overhead = format == ".csv" ? 1 : 4;
        int maxRows = format == ".xml" ? 65536 : 1048576, maxColumns = format == ".xml" ? 256 : 16384;
        if (table.Headers.Length == 0 || table.Headers.Length > maxColumns || table.Rows.Length + overhead > maxRows
            || table.Widths.Length != table.Headers.Length || table.Rows.Any(r => r.Length != table.Headers.Length))
            throw new InvalidOperationException("Số dòng/cột hoặc cấu trúc bảng không phù hợp định dạng xuất.");
        if (format != ".csv" && table.Rows.SelectMany(r => r).Any(v => Display(v).Length > 32767))
            throw new InvalidOperationException("Một ô vượt quá 32767 ký tự của Excel. Hãy dùng CSV để giữ toàn bộ nội dung.");
        string full = Path.GetFullPath(path);
        string temp = Path.Combine(Path.GetDirectoryName(full)!, ".export-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            switch (format) { case ".xlsx": Xlsx(temp, table); break; case ".csv": Csv(temp, table); break; case ".xml": ExcelXml(temp, table); break;
                default: throw new InvalidOperationException("Chọn định dạng .xlsx, .csv hoặc .xml."); }
            File.Move(temp, full, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    internal static string Display(object? value) => value is null or DBNull ? "" : value switch
    {
        DateTime d => d.ToString(d.TimeOfDay == TimeSpan.Zero ? "dd/MM/yyyy" : "dd/MM/yyyy HH:mm:ss", Invariant),
        DateTimeOffset d => d.ToString("dd/MM/yyyy HH:mm:ss zzz", Invariant),
        _ => Convert.ToString(value, CultureInfo.CurrentCulture) ?? ""
    };

    internal static string CsvField(string? value)
    {
        string text = (value ?? "").ReplaceLineEndings(" · ");
        string start = text.TrimStart();
        if (start.Length > 0 && (start[0] is '=' or '@' || start[0] is '+' or '-'
            && !decimal.TryParse(start, NumberStyles.Float, Invariant, out _) && !decimal.TryParse(start, NumberStyles.Float, CultureInfo.GetCultureInfo("vi-VN"), out _)))
            text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    private static void Csv(string path, Table table)
    {
        string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator == "," ? ";" : ",";
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        writer.NewLine = "\r\n";
        writer.WriteLine(string.Join(separator, table.Headers.Select(CsvField)));
        foreach (var row in table.Rows) writer.WriteLine(string.Join(separator, row.Select(v => CsvField(Display(v)))));
    }

    private static string Clean(string text)
    {
        var result = new StringBuilder(text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) result.Append(c).Append(text[++i]);
            else if (XmlConvert.IsXmlChar(c)) result.Append(c);
        }
        return result.ToString().ReplaceLineEndings("\n");
    }

    private static bool Number(object? value) => value switch
    {
        long n => n is >= -999999999999999 and <= 999999999999999,
        ulong n => n <= 999999999999999,
        decimal n => n.ToString("G29", Invariant).Replace("-", "").Replace(".", "").TrimStart('0').Length <= 15,
        byte or sbyte or short or ushort or int or uint => true,
        double n => double.IsFinite(n), float n => float.IsFinite(n), _ => false
    };
    private static bool Date(object? value) => value is DateTime d && d.Year >= 1900;
    private static string Col(int index) { string name = ""; for (index++; index > 0; index = (index - 1) / 26) name = (char)('A' + (index - 1) % 26) + name; return name; }
    private static double Width(Table table, int i) => Math.Clamp(double.IsFinite(table.Widths[i]) ? table.Widths[i] : 24, 12, 80);
    private static double Height(Table table, object?[] values)
    {
        using var font = new Font("Arial", 11);
        int pixels = 20;
        for (int i = 0; i < values.Length; i++)
            pixels = Math.Max(pixels, TextRenderer.MeasureText(Display(values[i]), font,
                new Size((int)(Width(table, i) * 7 - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + 12);
        return Math.Clamp(Math.Ceiling(pixels * .75), 22, 409);
    }

    private static void Xlsx(string path, Table table)
    {
        using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
        void Part(string name, string xml) { using var w = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false)); w.Write(xml); }
        Part("[Content_Types].xml", "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
        Part("_rels/.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
        Part("xl/workbook.xml", "<workbook xmlns=\"" + Ns + "\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Report\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
        Part("xl/_rels/workbook.xml.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
        Part("xl/styles.xml", "<styleSheet xmlns=\"" + Ns + "\"><numFmts count=\"3\"><numFmt numFmtId=\"164\" formatCode=\"dd/mm/yyyy\"/><numFmt numFmtId=\"165\" formatCode=\"dd/mm/yyyy hh:mm:ss\"/><numFmt numFmtId=\"166\" formatCode=\"General\"/></numFmts><fonts count=\"3\"><font><sz val=\"11\"/><name val=\"Arial\"/></font><font><b/><sz val=\"11\"/><name val=\"Arial\"/></font><font><b/><sz val=\"14\"/><name val=\"Arial\"/></font></fonts><fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFF1F5F9\"/><bgColor indexed=\"64\"/></patternFill></fill></fills><borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border><border><left style=\"thin\"><color rgb=\"FFCBD5E1\"/></left><right style=\"thin\"><color rgb=\"FFCBD5E1\"/></right><top style=\"thin\"><color rgb=\"FFCBD5E1\"/></top><bottom style=\"thin\"><color rgb=\"FFCBD5E1\"/></bottom><diagonal/></border></borders><cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs><cellXfs count=\"7\">" +
            string.Concat(Enumerable.Range(0, 7).Select(i => $"<xf numFmtId=\"{(i == 4 ? 166 : i == 5 ? 164 : i == 6 ? 165 : 0)}\" fontId=\"{(i == 1 ? 2 : i == 3 ? 1 : 0)}\" fillId=\"{(i == 3 ? 2 : 0)}\" borderId=\"{(i == 1 || i == 2 ? 0 : 1)}\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"{(i == 1 || i == 2 ? 0 : 1)}\" applyAlignment=\"1\"><alignment vertical=\"top\" wrapText=\"1\"/></xf>")) +
            "</cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>");
        using var xml = XmlWriter.Create(archive.CreateEntry("xl/worksheets/sheet1.xml").Open(), new XmlWriterSettings { Encoding = new UTF8Encoding(false), CloseOutput = true });
        void Start(string name) => xml.WriteStartElement(name, Ns);
        void Attr(string name, object value) => xml.WriteAttributeString(name, Convert.ToString(value, Invariant));
        Start("worksheet"); Start("sheetViews"); Start("sheetView"); Attr("workbookViewId", 0);
        Start("pane"); Attr("ySplit", 4); Attr("topLeftCell", "A5"); Attr("activePane", "bottomLeft"); Attr("state", "frozen"); xml.WriteEndElement(); xml.WriteEndElement(); xml.WriteEndElement();
        Start("cols"); for (int i = 0; i < table.Headers.Length; i++) { Start("col"); Attr("min", i + 1); Attr("max", i + 1); Attr("width", Width(table, i)); Attr("customWidth", 1); xml.WriteEndElement(); } xml.WriteEndElement();
        Start("sheetData"); int r = 0;
        void Row(object?[] values, int style, double height)
        {
            r++; Start("row"); Attr("r", r); Attr("ht", height); Attr("customHeight", 1);
            for (int i = 0; i < values.Length; i++)
            {
                object? value = values[i]; Start("c"); Attr("r", Col(i) + r);
                int cellStyle = style >= 0 ? style : Date(value) ? ((DateTime)value!).TimeOfDay == TimeSpan.Zero ? 5 : 6 : Number(value) ? 4 : 0;
                Attr("s", cellStyle);
                if (style < 0 && Number(value)) xml.WriteElementString("v", Ns, Convert.ToString(value, Invariant));
                else if (style < 0 && Date(value)) xml.WriteElementString("v", Ns, ((DateTime)value!).ToOADate().ToString("R", Invariant));
                else if (style < 0 && value is bool b) { Attr("t", "b"); xml.WriteElementString("v", Ns, b ? "1" : "0"); }
                else { Attr("t", "inlineStr"); Start("is"); Start("t"); xml.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve"); xml.WriteString(Clean(Display(value))); xml.WriteEndElement(); xml.WriteEndElement(); }
                xml.WriteEndElement();
            }
            xml.WriteEndElement();
        }
        Row([table.Title], 1, 30); Row([table.Note], 2, 32); Row([], 0, 8); Row(table.Headers, 3, Height(table, table.Headers));
        foreach (var row in table.Rows) Row(row, -1, Height(table, row)); xml.WriteEndElement();
        Start("autoFilter"); Attr("ref", "A4:" + Col(table.Headers.Length - 1) + Math.Max(4, r)); xml.WriteEndElement();
        if (table.Headers.Length > 1) { Start("mergeCells"); Attr("count", 2); foreach (int n in new[] { 1, 2 }) { Start("mergeCell"); Attr("ref", "A" + n + ":" + Col(table.Headers.Length - 1) + n); xml.WriteEndElement(); } xml.WriteEndElement(); }
        Start("pageSetup"); Attr("orientation", "landscape"); Attr("paperSize", 9); xml.WriteEndElement(); xml.WriteEndElement();
    }

    private static void ExcelXml(string path, Table table)
    {
        using var xml = XmlWriter.Create(path, new XmlWriterSettings { Encoding = new UTF8Encoding(true), Indent = true });
        void Start(string name) => xml.WriteStartElement(name, Ss);
        void Attr(string name, object value) => xml.WriteAttributeString("ss", name, Ss, Convert.ToString(value, Invariant));
        xml.WriteStartDocument(); xml.WriteProcessingInstruction("mso-application", "progid=\"Excel.Sheet\""); Start("Workbook");
        Start("Styles");
        foreach (string id in new[] { "Default", "Title", "Header", "Date", "DateTime", "Number" })
        {
            Start("Style"); Attr("ID", id); Start("Alignment"); Attr("Vertical", "Top"); Attr("WrapText", 1); xml.WriteEndElement();
            Start("Font"); Attr("FontName", "Arial"); Attr("Size", id == "Title" ? 14 : 11); if (id is "Title" or "Header") Attr("Bold", 1); xml.WriteEndElement();
            if (id is "Date" or "DateTime" or "Number") { Start("NumberFormat"); Attr("Format", id == "Date" ? "dd/mm/yyyy" : id == "DateTime" ? "dd/mm/yyyy hh:mm:ss" : "General"); xml.WriteEndElement(); } xml.WriteEndElement();
        }
        xml.WriteEndElement(); Start("Worksheet"); Attr("Name", "Report"); Start("Table");
        for (int i = 0; i < table.Headers.Length; i++) { Start("Column"); Attr("Width", Width(table, i) * 5.25); xml.WriteEndElement(); }
        void Row(object?[] values, string? style, double height, bool merge = false)
        {
            Start("Row"); Attr("Height", height);
            for (int i = 0; i < values.Length; i++)
            {
                var value = values[i]; bool number = style == null && Number(value), date = style == null && Date(value);
                Start("Cell"); Attr("StyleID", style ?? (date ? ((DateTime)value!).TimeOfDay == TimeSpan.Zero ? "Date" : "DateTime" : number ? "Number" : "Default"));
                if (merge && table.Headers.Length > 1) Attr("MergeAcross", table.Headers.Length - 1);
                Start("Data"); Attr("Type", date ? "DateTime" : number ? "Number" : "String");
                xml.WriteString(date ? ((DateTime)value!).ToString("yyyy-MM-ddTHH:mm:ss.fff", Invariant) : number ? Convert.ToString(value, Invariant) : Clean(Display(value))); xml.WriteEndElement(); xml.WriteEndElement();
            }
            xml.WriteEndElement();
        }
        Row([table.Title], "Title", 30, true); Row([table.Note], "Default", 32, true); Row([], "Default", 8); Row(table.Headers, "Header", Height(table, table.Headers));
        foreach (var row in table.Rows) Row(row, null, Height(table, row)); xml.WriteEndElement(); xml.WriteEndElement(); xml.WriteEndElement(); xml.WriteEndDocument();
    }
}
