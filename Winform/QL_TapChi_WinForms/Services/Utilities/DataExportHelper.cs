using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QL_TapChi_WinForms.Services
{
    /// <summary>
    /// Xuất các dòng và cột đang hiển thị sang XLSX, CSV UTF-8 BOM hoặc Excel XML.
    /// </summary>
    public static class DataExportHelper
    {
        /// <summary>
        /// Xuất dữ liệu DataGridView, mặc định là sổ làm việc XLSX.
        /// </summary>
        public static void ExportData(DataGridView dgv, string defaultBaseName, string reportTitle = "")
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu trong danh sách để xuất file.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Lọc danh sách cột đang hiển thị (bỏ qua cột nút bấm, cột hình ảnh)
            var exportColumns = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && !string.IsNullOrWhiteSpace(c.HeaderText)
                            && !(c is DataGridViewButtonColumn)
                            && !(c is DataGridViewImageColumn))
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            if (exportColumns.Count == 0)
            {
                MessageBox.Show("Không có cột dữ liệu phù hợp để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cleanBaseName = string.IsNullOrWhiteSpace(defaultBaseName) ? "JST_BaoCao" : defaultBaseName;
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất dữ liệu danh sách • Tạp chí Khoa học & Công nghệ HUIT",
                FileName = $"{cleanBaseName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                Filter = "Excel (*.xlsx)|*.xlsx|CSV UTF-8 (*.csv)|*.csv|Excel XML (*.xml)|*.xml",
                FilterIndex = 1,
                DefaultExt = "xlsx",
                AddExtension = true
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            string filePath = sfd.FileName;
            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            try
            {
                int rowCount = 0;
                if (extension == ".csv")
                {
                    rowCount = ExportToCsvInternal(dgv, exportColumns, filePath, reportTitle);
                }
                else if (extension == ".xlsx")
                {
                    rowCount = ExportGrid(dgv, exportColumns, filePath, reportTitle, ".xlsx");
                }
                else if (extension == ".xml")
                {
                    rowCount = ExportToExcelXmlInternal(dgv, exportColumns, filePath, reportTitle);
                }
                else throw new InvalidOperationException("Chọn định dạng .xlsx, .csv hoặc .xml.");

                var res = MessageBox.Show(
                    $"Đã xuất thành công {rowCount} dòng dữ liệu ra file:\n{filePath}\n\nBạn muốn mở file này?",
                    "Xuất dữ liệu thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (res == DialogResult.Yes)
                {
                    OpenFileWithSpreadsheetApp(filePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file dữ liệu: {ex.Message}", "Lỗi xuất file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Mở tệp bảng tính vừa xuất bằng ứng dụng Microsoft Excel chuyên dụng hoặc trình xem bảng tính mặc định.
        /// Tuyệt đối phòng tránh trường hợp Windows liên kết nhầm tệp .xml sang trình duyệt Web (Edge/Chrome).
        /// </summary>
        public static void OpenFileWithSpreadsheetApp(string filePath)
        {
            try
            {
                string ext = Path.GetExtension(filePath).ToLowerInvariant();

                // Nếu là tệp .xml hoặc .xls, ưu tiên mở trực tiếp bằng EXCEL.EXE nếu máy tính đã cài đặt
                if (ext == ".xml" || ext == ".xls")
                {
                    string? excelExe = FindExcelExecutable();
                    if (!string.IsNullOrEmpty(excelExe) && File.Exists(excelExe))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = excelExe,
                            Arguments = $"\"{filePath}\"",
                            UseShellExecute = false
                        });
                        return;
                    }
                }

                // Với tệp .csv hoặc trường hợp thông thường, mở bằng chương trình mặc định của hệ điều hành
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tự động mở file: {ex.Message}\nĐường dẫn: {filePath}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string? FindExcelExecutable()
        {
            try
            {
                // 1. Kiểm tra Registry App Paths (chuẩn cài đặt Windows Office)
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\excel.exe"))
                {
                    var val = key?.GetValue(null)?.ToString();
                    if (!string.IsNullOrWhiteSpace(val) && File.Exists(val)) return val;
                }

                using (var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\excel.exe"))
                {
                    var val = key?.GetValue(null)?.ToString();
                    if (!string.IsNullOrWhiteSpace(val) && File.Exists(val)) return val;
                }

                // 2. Thử các đường dẫn cài đặt thông dụng của Microsoft Office
                string[] candidates = new[]
                {
                    @"C:\Program Files\Microsoft Office\root\Office16\EXCEL.EXE",
                    @"C:\Program Files (x86)\Microsoft Office\root\Office16\EXCEL.EXE",
                    @"C:\Program Files\Microsoft Office\Office16\EXCEL.EXE",
                    @"C:\Program Files (x86)\Microsoft Office\Office16\EXCEL.EXE",
                    @"C:\Program Files\Microsoft Office\Office15\EXCEL.EXE",
                    @"C:\Program Files (x86)\Microsoft Office\Office15\EXCEL.EXE"
                };
                foreach (var path in candidates)
                {
                    if (File.Exists(path)) return path;
                }
            }
            catch
            {
                // Bỏ qua lỗi truy vấn Registry nếu bị giới hạn quyền người dùng
            }
            return null;
        }

        /// <summary>
        /// Phương thức tương thích ngược với các lời gọi ExportToCsv trước đây.
        /// </summary>
        public static void ExportToCsv(DataGridView dgv, string defaultBaseName, string reportTitle = "")
        {
            ExportData(dgv, defaultBaseName, reportTitle);
        }

        public static int ExportToXlsxDirect(DataGridView dgv, string filePath, string reportTitle = "")
        {
            var columns = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible && !string.IsNullOrWhiteSpace(c.HeaderText)
                && c is not DataGridViewButtonColumn && c is not DataGridViewImageColumn).OrderBy(c => c.DisplayIndex).ToList();
            return columns.Count == 0 ? 0 : ExportGrid(dgv, columns, filePath, reportTitle, ".xlsx");
        }

        private static int ExportGrid(DataGridView grid, List<DataGridViewColumn> columns, string path, string title, string format)
        {
            if(!Path.GetExtension(path).Equals(format,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Đuôi file không khớp định dạng xuất.");
            object? Value(DataGridViewRow row, DataGridViewColumn col)
            {
                if(row.Tag is QL_TapChi_WinForms.Models.BaiBao article)
                {
                    if(col.Name=="TieuDe")return (string.IsNullOrWhiteSpace(article.MaDinhDanh)?$"JST-{article.MaBaiBao:D4}":article.MaDinhDanh)+"\n"+article.TieuDe;
                    if(col.Name=="TacGia"&&grid.Columns.Contains("ChuyenNganh")&&!grid.Columns["ChuyenNganh"].Visible)
                        return article.TenTacGia+"\n"+LanguageService.TranslateField(article.TenChuyenNganh);
                }
                if(row.Tag is QL_TapChi_WinForms.Models.SoTapChi issue)
                {
                    if(col.Name=="TenSo")return issue.HienThiTenSo+"\n"+$"#STC-{issue.MaSoTapChi:D2}";
                    if(col.Name=="SoLuongBai")return issue.SoLuongBai;
                    if(col.Name=="NgayPhatHanh")return issue.NgayPhatHanh;
                    if(col.Name=="TrangThai")return LanguageService.TranslateStatus(issue.TrangThai)+"\n"+QL_TapChi_WinForms.UI.Workflow.ThesisWorkflowText.Describe(issue.WorkflowState,LanguageService.CurrentLanguage=="en");
                }
                var cell=row.Cells[col.Index];
                if(cell.Value is DateTime or DateTimeOffset or bool or byte or short or int or long or decimal or double or float)return cell.Value;
                return cell.FormattedValue?.ToString()??cell.Value?.ToString()??"";
            }
            var rows=grid.Rows.Cast<DataGridViewRow>().Where(r=>!r.IsNewRow&&r.Visible).Select(r=>columns.Select(c=>Value(r,c)).ToArray()).ToArray();
            double[] widths=columns.Select((c,i)=>(double)Math.Clamp(Math.Max(c.HeaderText.Length+2,
                rows.Take(80).Select(r=>SpreadsheetExportWriter.Display(r[i]).ReplaceLineEndings("\n").Split('\n').Select(s=>s.Length).DefaultIfEmpty(0).Max()+2).DefaultIfEmpty(18).Max()),16,64)).ToArray();
            var table=new SpreadsheetExportWriter.Table(columns.Select(c=>c.HeaderText).ToArray(),rows,widths,
                string.IsNullOrWhiteSpace(title)?"DỮ LIỆU TÒA SOẠN JST":title,$"Thời điểm xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss} · {rows.Length} dòng");
            SpreadsheetExportWriter.Write(path,table,format);return rows.Length;
        }

        /// <summary>
        /// Xuất trực tiếp dữ liệu DataGridView ra tệp Excel XML (*.xml) tới đường dẫn chỉ định mà không qua hộp thoại hỏi.
        /// </summary>
        public static int ExportToExcelXmlDirect(DataGridView dgv, string filePath, string reportTitle = "")
        {
            if (dgv == null || dgv.Rows.Count == 0) return 0;
            var exportColumns = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && !string.IsNullOrWhiteSpace(c.HeaderText)
                            && !(c is DataGridViewButtonColumn)
                            && !(c is DataGridViewImageColumn))
                .OrderBy(c => c.DisplayIndex)
                .ToList();
            if (exportColumns.Count == 0) return 0;
            return ExportToExcelXmlInternal(dgv, exportColumns, filePath, reportTitle);
        }

        /// <summary>
        /// Xuất trực tiếp dữ liệu DataGridView ra tệp CSV (*.csv) tới đường dẫn chỉ định.
        /// </summary>
        public static int ExportToCsvDirect(DataGridView dgv, string filePath, string reportTitle = "")
        {
            if (dgv == null || dgv.Rows.Count == 0) return 0;
            var exportColumns = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && !string.IsNullOrWhiteSpace(c.HeaderText)
                            && !(c is DataGridViewButtonColumn)
                            && !(c is DataGridViewImageColumn))
                .OrderBy(c => c.DisplayIndex)
                .ToList();
            if (exportColumns.Count == 0) return 0;
            return ExportToCsvInternal(dgv, exportColumns, filePath, reportTitle);
        }

        #region Xuất XML Spreadsheet 2003 (.xml)

        private static int ExportToExcelXmlInternal(DataGridView dgv, List<DataGridViewColumn> exportColumns, string filePath, string reportTitle)
            => ExportGrid(dgv, exportColumns, filePath, reportTitle, ".xml");

        private static (string styleId, string dataType, string value) ClassifyCell(DataGridViewColumn col, object? rawVal, string strVal)
        {
            return ClassifyCell(col?.HeaderText ?? "", rawVal, strVal);
        }

        public static (string styleId, string dataType, string value) ClassifyCell(string header, object? rawVal, string strVal)
        {
            if (string.IsNullOrWhiteSpace(strVal))
            {
                return ("sData", "String", "");
            }

            header ??= "";

            // 1. Kiểm tra Ngày tháng (DateTime)
            if (rawVal is DateTime dt)
            {
                return ("sDataDate", "DateTime", dt.ToString("yyyy-MM-ddTHH:mm:ss.fff"));
            }

            if ((header.Contains("Ngày") || header.Contains("Hạn") || header.Contains("Thời gian") || header.Contains("Date"))
                && (DateTime.TryParse(strVal, CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.None, out DateTime pDt) ||
                    DateTime.TryParse(strVal, CultureInfo.InvariantCulture, DateTimeStyles.None, out pDt)))
            {
                return ("sDataDate", "DateTime", pDt.ToString("yyyy-MM-ddTHH:mm:ss.fff"));
            }

            // 2. Kiểm tra Số lượng / Điểm số (Number)
            if (rawVal is decimal d)
            {
                return ("sDataNumber", "Number", d.ToString(CultureInfo.InvariantCulture));
            }
            if (rawVal is double db)
            {
                return ("sDataNumber", "Number", db.ToString(CultureInfo.InvariantCulture));
            }
            if (rawVal is int i)
            {
                return ("sDataNumber", "Number", i.ToString(CultureInfo.InvariantCulture));
            }

            if (header.Contains("Điểm") || header.Contains("Số lượng") || header.Contains("Trang") || header.Contains("Số bài") || header.Contains("Vòng"))
            {
                // Thử parse theo văn hóa tiếng Việt (vi-VN) dùng dấu phẩy cho số thập phân: "8,2" -> 8.2
                // và InvariantCulture dùng dấu chấm: "8.2" -> 8.2. Dùng NumberStyles.Float để tránh hiểu nhầm dấu phẩy là phân cách hàng nghìn.
                if (decimal.TryParse(strVal, NumberStyles.Float, CultureInfo.GetCultureInfo("vi-VN"), out decimal pNum) ||
                    decimal.TryParse(strVal, NumberStyles.Float, CultureInfo.InvariantCulture, out pNum))
                {
                    return ("sDataNumber", "Number", pNum.ToString(CultureInfo.InvariantCulture));
                }
            }

            // 3. Kiểm tra Mã định danh / Trạng thái (Căn giữa)
            if (header.Contains("Mã") || header.Contains("Trạng thái") || header.Contains("Status") || header.Contains("ID") || header.Contains("Quyền") || header.Contains("DOI"))
            {
                return ("sDataCenter", "String", strVal);
            }

            // 4. Mặc định là Chuỗi (Căn trái)
            return ("sData", "String", strVal);
        }

        public static (string styleId, string dataType, string value) ClassifyCellValue(string header, object? rawVal)
        {
            return ClassifyCell(header, rawVal, rawVal?.ToString() ?? "");
        }

        public static string EscapeXml(string? text)
        {
            return XmlEscape(text);
        }

        public static string EscapeCsvValue(string? val) => SpreadsheetExportWriter.CsvField(val);

        private static string XmlEscape(string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return SecurityElement.Escape(text) ?? string.Empty;
        }

        #endregion

        #region CSV UTF-8 BOM

        private static int ExportToCsvInternal(DataGridView dgv, List<DataGridViewColumn> exportColumns, string filePath, string reportTitle)
            => ExportGrid(dgv, exportColumns, filePath, reportTitle, ".csv");

        #endregion
    }
}
