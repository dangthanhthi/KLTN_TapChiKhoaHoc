using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public class ThongKeService
    {
        public static MetricSummary GetDashboardMetrics()
        {
            var apiMetrics = JournalApiClient.Read<MetricSummary>("/api/desktop-editorial/metrics");
            if (apiMetrics != null)
            {
                var allArticles = BaiBaoService.GetAllBaiBao();
                int liveScreening = allArticles.FindAll(b => b.TrangThai == "Chờ sơ duyệt" || b.TrangThai == "Chờ sửa hình thức" || b.TrangThai == "Mới nộp").Count;
                if (liveScreening > apiMetrics.ChoSoDuyet)
                {
                    apiMetrics.ChoSoDuyet = liveScreening;
                }
                return apiMetrics;
            }

            return new MetricSummary();
        }

        public static Dictionary<string, int> GetCountByTrangThai()
        {
            var dict = JournalApiClient.Read<Dictionary<string, int>>("/api/desktop-editorial/metrics/by-status");
            return dict ?? new Dictionary<string, int>();
        }

        public static Dictionary<string, int> GetCountByChuyenNganh()
        {
            var dict = JournalApiClient.Read<Dictionary<string, int>>("/api/desktop-editorial/metrics/by-category");
            if (dict != null && dict.Count > 0) return dict;

            // Fallback: Tự động tổng hợp trực tiếp từ danh sách bản thảo thực tế nếu API chuyên biệt chưa có
            try
            {
                var articles = BaiBaoService.GetAllBaiBao();
                if (articles != null && articles.Count > 0)
                {
                    var fallback = new Dictionary<string, int>();
                    foreach (var a in articles)
                    {
                        string field = string.IsNullOrWhiteSpace(a.TenChuyenNganh) ? "Khoa học và Kỹ thuật" : a.TenChuyenNganh.Trim();
                        fallback[field] = fallback.TryGetValue(field, out int cnt) ? cnt + 1 : 1;
                    }
                    if (fallback.Count > 0) return fallback;
                }
            }
            catch { }

            return dict ?? new Dictionary<string, int>();
        }

        private static SpreadsheetExportWriter.Table ExportTable(DataTable data,string title)
        {
            var headers=data.Columns.Cast<DataColumn>().Select(c=>c.ColumnName).ToArray();
            var rows=data.Rows.Cast<DataRow>().Where(r=>r.RowState!=DataRowState.Deleted).Select(r=>r.ItemArray.Select(v=>v==DBNull.Value?null:v).ToArray()).ToArray();
            return new(headers,rows,headers.Select(h=>(double)Math.Clamp(h.Length+12,20,60)).ToArray(),title,$"Thời điểm xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss} · {rows.Length} dòng");
        }
        public static bool ExportToCsv(string filePath,DataTable dt,string tieuDeBaoCao)
        {
            try { if(!Path.GetExtension(filePath).Equals(".csv",StringComparison.OrdinalIgnoreCase))return false; SpreadsheetExportWriter.Write(filePath,ExportTable(dt,tieuDeBaoCao),".csv");return true; }
            catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}catch(InvalidOperationException){return false;}
        }
        public static bool ExportToExcelXml(string filePath,DataTable dt,string tieuDeBaoCao)
        {
            try { string format=Path.GetExtension(filePath).ToLowerInvariant();if(format is not (".xml" or ".xlsx"))return false;SpreadsheetExportWriter.Write(filePath,ExportTable(dt,tieuDeBaoCao),format);return true; }
            catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}catch(InvalidOperationException){return false;}
        }
        public static bool ExportToHtmlReport(string filePath, DataTable dt, string tieuDeBaoCao)
        {
            try
            {
                using var sw = new StreamWriter(filePath, false, new UTF8Encoding(true));
                sw.WriteLine("<!DOCTYPE html>");
                sw.WriteLine("<html lang=\"vi\">");
                sw.WriteLine("<head>");
                sw.WriteLine("<meta charset=\"utf-8\">");
                sw.WriteLine($"<title>{tieuDeBaoCao}</title>");
                sw.WriteLine("<style>");
                sw.WriteLine("body { font-family: 'Times New Roman', Times, serif; font-size: 13pt; line-height: 1.4; color: #111; margin: 15mm 20mm; }");
                sw.WriteLine(".header-table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }");
                sw.WriteLine(".header-table td { vertical-align: top; border: none; }");
                sw.WriteLine(".inst-title { font-size: 11pt; font-weight: bold; text-align: center; text-transform: uppercase; }");
                sw.WriteLine(".inst-sub { font-size: 10.5pt; text-align: center; border-bottom: 1px solid #333; display: inline-block; padding-bottom: 2px; }");
                sw.WriteLine(".nation-title { font-size: 11pt; font-weight: bold; text-align: center; text-transform: uppercase; }");
                sw.WriteLine(".nation-sub { font-size: 11pt; font-weight: bold; text-align: center; border-bottom: 1px solid #333; display: inline-block; padding-bottom: 2px; }");
                sw.WriteLine("h1 { text-align: center; font-size: 16pt; font-weight: bold; text-transform: uppercase; margin: 25px 0 6px 0; color: #0f172a; }");
                sw.WriteLine(".report-meta { text-align: center; font-style: italic; font-size: 11pt; color: #475569; margin-bottom: 20px; }");
                sw.WriteLine("table.data-table { width: 100%; border-collapse: collapse; margin-top: 15px; font-size: 11pt; }");
                sw.WriteLine("table.data-table th { background: #f1f5f9; color: #0f172a; border: 1px solid #94a3b8; padding: 8px 10px; font-weight: bold; text-align: center; }");
                sw.WriteLine("table.data-table td { border: 1px solid #cbd5e1; padding: 7px 10px; }");
                sw.WriteLine("table.data-table tr:nth-child(even) { background: #f8fafc; }");
                sw.WriteLine(".sign-block { width: 100%; margin-top: 35px; border-collapse: collapse; }");
                sw.WriteLine(".sign-block td { border: none; width: 50%; text-align: center; vertical-align: top; }");
                sw.WriteLine(".sign-role { font-weight: bold; font-size: 12pt; text-transform: uppercase; }");
                sw.WriteLine(".sign-note { font-style: italic; font-size: 10.5pt; color: #64748b; margin-top: 3px; }");
                sw.WriteLine("@media print { body { margin: 10mm; } .no-print { display: none; } }");
                sw.WriteLine("</style>");
                sw.WriteLine("</head>");
                sw.WriteLine("<body>");

                // Print button banner
                sw.WriteLine("<div class=\"no-print\" style=\"background:#e0f2fe;border:1px solid #7dd3fc;padding:10px 16px;border-radius:4px;margin-bottom:20px;display:flex;justify-content:space-between;align-items:center;\">");
                sw.WriteLine("<span style=\"font-family:sans-serif;font-size:13px;color:#0369a1;font-weight:600;\">Mẫu báo cáo chính thức · Có thể in trực tiếp ra giấy hoặc lưu thành file PDF chuẩn A4</span>");
                sw.WriteLine("<button onclick=\"window.print()\" style=\"background:#0284c7;color:#fff;border:none;padding:6px 16px;border-radius:4px;cursor:pointer;font-weight:bold;font-family:sans-serif;\">In báo cáo / Lưu PDF (Ctrl+P)</button>");
                sw.WriteLine("</div>");

                // Formal header
                sw.WriteLine("<table class=\"header-table\">");
                sw.WriteLine("<tr>");
                sw.WriteLine("<td style=\"width:50%;\">");
                sw.WriteLine("<div class=\"inst-title\">TRƯỜNG ĐẠI HỌC CÔNG THƯƠNG Thành phố Hồ Chí Minh</div>");
                sw.WriteLine("<div style=\"text-align:center;\"><span class=\"inst-sub\">TÒA SOẠN TẠP CHÍ KHOA HỌC & CÔNG NGHỆ</span></div>");
                sw.WriteLine("</td>");
                sw.WriteLine("<td style=\"width:50%;\">");
                sw.WriteLine("<div class=\"nation-title\">CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</div>");
                sw.WriteLine("<div style=\"text-align:center;\"><span class=\"nation-sub\">Độc lập - Tự do - Hạnh phúc</span></div>");
                sw.WriteLine("</td>");
                sw.WriteLine("</tr>");
                sw.WriteLine("</table>");

                // Title
                sw.WriteLine($"<h1>{tieuDeBaoCao}</h1>");
                sw.WriteLine($"<div class=\"report-meta\">Thời điểm kết xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss} · Đơn vị quản lý: Ban Thư ký & Biên tập JST</div>");

                // Data table
                sw.WriteLine("<table class=\"data-table\">");
                sw.WriteLine("<thead><tr>");
                sw.WriteLine("<th style=\"width:90px;\">Số thứ tự</th>");
                foreach (DataColumn col in dt.Columns)
                {
                    sw.WriteLine($"<th>{System.Net.WebUtility.HtmlEncode(col.ColumnName)}</th>");
                }
                sw.WriteLine("</tr></thead>");
                sw.WriteLine("<tbody>");

                int rowStt = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sw.WriteLine("<tr>");
                    sw.WriteLine($"<td style=\"text-align:center;\">{rowStt++}</td>");
                    foreach (DataColumn col in dt.Columns)
                    {
                        string val = System.Net.WebUtility.HtmlEncode(row[col]?.ToString() ?? "");
                        string align = col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.ColumnName.Contains("Số lượng") || col.ColumnName.Contains("Mã") ? "text-align:center;" : "";
                        sw.WriteLine($"<td style=\"{align}\">{val}</td>");
                    }
                    sw.WriteLine("</tr>");
                }

                sw.WriteLine("</tbody></table>");

                // Signature block
                sw.WriteLine("<table class=\"sign-block\">");
                sw.WriteLine("<tr>");
                sw.WriteLine("<td>");
                sw.WriteLine("<div class=\"sign-role\">NGƯỜI LẬP BÁO CÁO</div>");
                sw.WriteLine("<div class=\"sign-note\">(Ký và ghi rõ họ tên)</div>");
                sw.WriteLine("<div style=\"height:65px;\"></div>");
                sw.WriteLine($"<div style=\"font-weight:bold;\">{AuthService.CurrentUser?.HoTen ?? "Ban Biên tập"}</div>");
                sw.WriteLine("</td>");
                sw.WriteLine("<td>");
                sw.WriteLine($"<div class=\"sign-note\">Thành phố Hồ Chí Minh, ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}</div>");
                sw.WriteLine("<div class=\"sign-role\" style=\"margin-top:4px;\">TỔNG BIÊN TẬP / THƯ KÝ TÒA SOẠN</div>");
                sw.WriteLine("<div class=\"sign-note\">(Ký, đóng dấu và xác nhận)</div>");
                sw.WriteLine("<div style=\"height:65px;\"></div>");
                string eicName = (AuthService.ActiveRoleMode == "EIC" && AuthService.CurrentUser != null) ? AuthService.CurrentUser.HoTen : "(Ký và ghi rõ họ tên)";
                sw.WriteLine($"<div style=\"font-weight:bold;\">{eicName}</div>");
                sw.WriteLine("</td>");
                sw.WriteLine("</tr>");
                sw.WriteLine("</table>");

                sw.WriteLine("</body></html>");
                return true;
            }
            catch (Exception) { return false; }
        }


    }
}
