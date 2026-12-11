using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodDonateManagement.Models
{
    public class DangKyHien
    {
        public int MaDangKy { get; set; }
        public string? MaNguoiHien { get; set; }
        public string? MaDot { get; set; }
        public DateTime NgayDangKy { get; set; } = DateTime.Today;
        public DateTime? NgayHien { get; set; }
        public int? SoLuongMauHien { get; set; }
        public string? TrangThai { get; set; } = "Đã đăng ký";
        public string? GhiChu { get; set; }

        // Display properties via JOIN
        [NotMapped]
        public string? HoTenNguoiHien { get; set; }
        
        [NotMapped]
        public string? SDTNguoiHien { get; set; }
        
        [NotMapped]
        public string? NhomMauNguoiHien { get; set; }
        
        [NotMapped]
        public string? RhFactorNguoiHien { get; set; }
        
        [NotMapped]
        public string? TenDot { get; set; }

        // Screening examination properties via JOIN with KetQuaKham
        [NotMapped]
        public int? MaKetQua { get; set; }

        [NotMapped]
        public string? HuyetApKham { get; set; }

        [NotMapped]
        public int? NhipTimKham { get; set; }

        [NotMapped]
        public decimal? HbLevelKham { get; set; }

        [NotMapped]
        public string? KetLuanKham { get; set; }

        [NotMapped]
        public DateTime? NgayKham { get; set; }

        [NotMapped]
        public string? HoTenBacSiKham { get; set; }

        [NotMapped]
        public bool HasScreeningResult => MaKetQua.HasValue && !string.IsNullOrWhiteSpace(KetLuanKham);

        [NotMapped]
        public bool IsEligibleByScreening => HasScreeningResult 
            && string.Equals(KetLuanKham, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase)
            && string.Equals(TrangThai, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase);

        [NotMapped]
        public string NhomMauDayDu => !string.IsNullOrEmpty(NhomMauNguoiHien)
            ? $"{NhomMauNguoiHien}{RhFactorNguoiHien}"
            : "Chưa xác định";

        [NotMapped]
        public string NgayDangKyDisplay => NgayDangKy.ToString("dd/MM/yyyy");

        [NotMapped]
        public string NgayHienDisplay => NgayHien?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;

        [NotMapped]
        public string ScreeningSummaryDisplay => HasScreeningResult
            ? $"KQ#{MaKetQua} ({KetLuanKham}) | HA: {HuyetApKham ?? "---"} mmHg | Mạch: {(NhipTimKham.HasValue ? $"{NhipTimKham} bpm" : "---")} | Hb: {(HbLevelKham.HasValue ? $"{HbLevelKham:0.0} g/dL" : "---")}"
            : "Chưa khám sàng lọc";

        [NotMapped]
        public string DisplayInfo => HasScreeningResult
            ? $"ĐK#{MaDangKy} - {HoTenNguoiHien} ({NhomMauDayDu}) - KQ Khám: {KetLuanKham} [HA: {HuyetApKham}, Hb: {HbLevelKham:0.0}]"
            : $"ĐK#{MaDangKy} - {HoTenNguoiHien} ({NhomMauDayDu}) - {TenDot}";

        public override string ToString() => DisplayInfo;
    }
}
