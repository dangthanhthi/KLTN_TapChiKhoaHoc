using System;

namespace QL_TapChi_WinForms.Models
{
    public class SoTapChi
    {
        [System.Text.Json.Serialization.JsonIgnore]
        public IssueListState? WorkflowState { get; set; }
        public bool HasIssuePreparationWorkflow {get;set;}
        public int MaSoTapChi { get; set; }
        public string TenSo { get; set; } = string.Empty;
        public int Tap { get; set; }
        public int So { get; set; }
        public int Nam { get; set; }
        public DateTime? NgayPhatHanh { get; set; }
        public string TrangThai { get; set; } = "Đang biên tập";
        public int SoLuongBai { get; set; } = 0;
        private string? _anhBia;
        public string? HinhAnhBia
        {
            get => _anhBia;
            set => _anhBia = value;
        }

        public string? AnhBia
        {
            get => _anhBia;
            set => _anhBia = value;
        }

        public string? AnhBiaUrl
        {
            get => _anhBia;
            set => _anhBia = value;
        }

        public string TenSoSach
        {
            get
            {
                if (string.IsNullOrWhiteSpace(TenSo)) return string.Empty;
                string clean = TenSo.Trim();
                if (clean.StartsWith("[TEST-WF]", StringComparison.OrdinalIgnoreCase))
                    clean = clean.Substring("[TEST-WF]".Length).Trim();
                else if (clean.StartsWith("[TEST]", StringComparison.OrdinalIgnoreCase))
                    clean = clean.Substring("[TEST]".Length).Trim();
                else if (clean.StartsWith("[DEMO-TEST]", StringComparison.OrdinalIgnoreCase))
                    clean = clean.Substring("[DEMO-TEST]".Length).Trim();

                return clean.TrimStart('-', ':', ' ');
            }
        }

        public string HienThiTenSo => $"Tập {Tap}, Số {So} ({Nam}) - {TenSoSach}";
    }
}
