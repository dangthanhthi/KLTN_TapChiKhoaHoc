using System;

namespace QL_TapChi_WinForms.Models
{
    public class BaiBao
    {
        public int MaBaiBao { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string? TieuDeTiengAnh { get; set; }
        public string? TomTat { get; set; }
        public string? TomTatTiengAnh { get; set; }
        public string? TuKhoa { get; set; }
        public string TrangThai { get; set; } = "Chờ sơ duyệt";
        public string? ScreeningStage { get; set; }
        public string? ScreeningDecision { get; set; }
        public int? ScreeningEditorId { get; set; }
        public string? ScreeningDecisionReason { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public WorkflowListState? WorkflowState { get; set; }
        public bool HasRevisionSubmission { get; set; }
        public bool HasInitialReviewWorkflow { get; set; }
        public string? MaDOI { get; set; }
        private DateTime _ngayGui = DateTime.Now;
        public DateTime NgayGui
        {
            get => _ngayGui;
            set { _ngayGui = value; HasReceivedDate = true; }
        }
        // An omitted API field must not become a fabricated received date in intake filters.
        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasReceivedDate { get; private set; }
        private DateTime _ngayCapNhat = DateTime.Now;
        public DateTime NgayCapNhat
        {
            get => _ngayCapNhat;
            set { _ngayCapNhat = value; HasUpdatedDate = true; }
        }
        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasUpdatedDate { get; private set; }
        public int MaNguoiDung { get; set; }
        public int MaChuyenNganh { get; set; }
        public int? MaSoTapChi { get; set; }
        public int? TrangBatDau { get; set; }
        public int? TrangKetThuc { get; set; }

        // Navigation properties
        public string? TenTacGia { get; set; }
        public string? EmailTacGia { get; set; }
        public string? DonViTacGia { get; set; }
        public string? TenChuyenNganh { get; set; }
        public string? TenSoTapChi { get; set; }
        public string? TenBienTapVien { get; set; }
        public int SoPhanBienDaGiao { get; set; }
        public int SoPhanBienDaDanhGia { get; set; }

        public string MaDinhDanh => $"JST-{MaBaiBao:D4}";
        public bool DaXem { get; set; } = false;
        public bool LaBaiMoi => (TrangThai == "Chờ sơ duyệt") && !DaXem;
    }
}
