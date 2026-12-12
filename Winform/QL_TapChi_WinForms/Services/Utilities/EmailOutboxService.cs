using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services.Utilities
{
    /// <summary>
    /// Nhật ký lưu trữ và kiểm toán toàn bộ thư điện tử của Tòa soạn (Email Outbox Audit Trail).
    /// Tuân thủ quy chuẩn bảo toàn hồ sơ trao đổi học thuật (Elsevier/COPE Audit Trail).
    /// </summary>
    public static class EmailOutboxService
    {
        private static readonly object _syncLock = new();
        private static readonly string _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "email_outbox_history.json");
        private static List<EmailLogEntry> _cachedEntries = new();
        private static bool _isLoaded = false;

        public class EmailLogEntry
        {
            public string Id { get; set; } = Guid.NewGuid().ToString("N");
            public DateTime ThoiGianGui { get; set; } = DateTime.Now;
            public int? MaBaiBao { get; set; }
            public string MaDinhDanh { get; set; } = "JST-HUIT";
            public string TieuDeBaiBao { get; set; } = string.Empty;
            public string LoaiThu { get; set; } = "Thông báo tòa soạn";
            public string NguoiNhan { get; set; } = string.Empty;
            public string EmailNhan { get; set; } = string.Empty;
            public string TieuDeThu { get; set; } = string.Empty;
            public string NoiDungThu { get; set; } = string.Empty;
            public bool GuiBanSaoBaoMat { get; set; } = true;
            public string TrangThai { get; set; } = "Đã gửi thành công"; // "Đã gửi thành công", "Mô phỏng (Sandbox)", "Thất bại", "Đang chờ phát"
            public string? GhiChuLoi { get; set; }
            public string NguoiThucHien { get; set; } = "Hệ thống Tòa soạn";
        }

        public class OutboxStatistics
        {
            public int TongSoThu { get; set; }
            public int GuiThanhCong { get; set; }
            public int MoPhongSandbox { get; set; }
            public int GuiThatBai { get; set; }
            public int ThuDonDoc { get; set; }
            public int ThuMoiPhanBien { get; set; }
        }

        static EmailOutboxService()
        {
            EnsureLoaded();
        }

        private static void EnsureLoaded()
        {
            lock (_syncLock)
            {
                if (_isLoaded) return;
                try
                {
                    if (File.Exists(_logFilePath))
                    {
                        string json = File.ReadAllText(_logFilePath);
                        var loaded = JsonSerializer.Deserialize<List<EmailLogEntry>>(json);
                        if (loaded != null)
                        {
                            // Nhận diện và thanh lọc triệt để các bản ghi mẫu tĩnh từng bị sinh từ các phiên bản thử nghiệm trước
                            int removed = loaded.RemoveAll(e =>
                                e.NguoiThucHien == "ThS. Hoàng Văn B (BTV Chuyên mục)" ||
                                (e.EmailNhan == "nam.tv@huit.edu.vn" && e.NguoiThucHien == "Hệ thống tự động") ||
                                (e.EmailNhan == "thi.dt@huit.edu.vn" && e.MaDinhDanh == "JST-0001" && e.TrangThai == "Đã gửi thành công"));

                            _cachedEntries = loaded;
                            _isLoaded = true;
                            if (removed > 0)
                            {
                                SaveToFileUnsafe();
                            }
                            return;
                        }
                    }
                }
                catch
                {
                    _cachedEntries = new List<EmailLogEntry>();
                }

                _cachedEntries = new List<EmailLogEntry>();
                _isLoaded = true;
            }
        }

        private static void SaveToFileUnsafe()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_cachedEntries, options);
                File.WriteAllText(_logFilePath, json);
            }
            catch { }
        }

        /// <summary>
        /// Ghi nhận thư vào nhật ký lưu trữ
        /// </summary>
        public static void LogEmail(EmailLogEntry entry)
        {
            if (entry == null) return;
            lock (_syncLock)
            {
                EnsureLoaded();
                _cachedEntries.Insert(0, entry);
                SaveToFileUnsafe();
            }
        }

        /// <summary>
        /// Lấy toàn bộ danh sách nhật ký thư từ (mới nhất xếp trước)
        /// </summary>
        public static List<EmailLogEntry> GetAll()
        {
            lock (_syncLock)
            {
                EnsureLoaded();
                return _cachedEntries.ToList();
            }
        }

        /// <summary>
        /// Lấy danh sách thư của một bài báo cụ thể
        /// </summary>
        public static List<EmailLogEntry> GetByArticle(int maBaiBao)
        {
            lock (_syncLock)
            {
                EnsureLoaded();
                return _cachedEntries.Where(e => e.MaBaiBao == maBaiBao).ToList();
            }
        }

        /// <summary>
        /// Cập nhật trạng thái phát thư
        /// </summary>
        public static bool UpdateStatus(string id, string trangThai, string? ghiChuLoi = null)
        {
            lock (_syncLock)
            {
                EnsureLoaded();
                var item = _cachedEntries.FirstOrDefault(e => e.Id == id);
                if (item != null)
                {
                    item.TrangThai = trangThai;
                    item.GhiChuLoi = ghiChuLoi;
                    SaveToFileUnsafe();
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Thống kê chỉ số thư từ tòa soạn
        /// </summary>
        public static OutboxStatistics GetStatistics()
        {
            lock (_syncLock)
            {
                EnsureLoaded();
                return new OutboxStatistics
                {
                    TongSoThu = _cachedEntries.Count,
                    GuiThanhCong = _cachedEntries.Count(e => e.TrangThai == "Đã gửi thành công"),
                    MoPhongSandbox = _cachedEntries.Count(e => e.TrangThai.Contains("Mô phỏng")),
                    GuiThatBai = _cachedEntries.Count(e => e.TrangThai == "Thất bại"),
                    ThuDonDoc = _cachedEntries.Count(e => e.LoaiThu.Contains("Đôn đốc")),
                    ThuMoiPhanBien = _cachedEntries.Count(e => e.LoaiThu.Contains("Mời phản biện"))
                };
            }
        }

        /// <summary>
        /// Xóa toàn bộ nhật ký (dành cho mục đích kiểm thử)
        /// </summary>
        public static void Clear()
        {
            lock (_syncLock)
            {
                _cachedEntries.Clear();
                SaveToFileUnsafe();
            }
        }
    }
}
