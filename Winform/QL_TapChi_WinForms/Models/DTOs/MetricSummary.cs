using System;

namespace QL_TapChi_WinForms.Models
{
    public class MetricSummary
    {
        public int TongBaiBao { get; set; }
        public int ChoSoDuyet { get; set; }
        public int DangPhanBien { get; set; }
        public int CanChinhSua { get; set; }
        public int ChoQuyetDinh { get; set; }
        public int DaXuatBan { get; set; }
        public int TongNguoiDung { get; set; }
        public int TongPhanBien { get; set; }
        public int TongSoTapChi { get; set; }
    }
}

namespace QL_TapChi_WinForms.Services
{
    public class MetricSummary : QL_TapChi_WinForms.Models.MetricSummary { }
}
