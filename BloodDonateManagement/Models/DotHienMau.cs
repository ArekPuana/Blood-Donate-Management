using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodDonateManagement.Models
{
    public class DotHienMau
    {
        public string MaDot { get; set; } = string.Empty;
        public string TenDot { get; set; } = string.Empty;
        public DateTime NgayBatDau { get; set; } = DateTime.Today;
        public DateTime? NgayKetThuc { get; set; }
        public string? MaCoSo { get; set; }
        public string? TrangThai { get; set; }

        // Display properties
        [NotMapped]
        public string? TenCoSo { get; set; }
        
        [NotMapped]
        public string ThoiGianDisplay => NgayKetThuc.HasValue
            ? $"{NgayBatDau:dd/MM/yyyy} - {NgayKetThuc.Value:dd/MM/yyyy}"
            : $"Từ {NgayBatDau:dd/MM/yyyy}";

        [NotMapped]
        public string DisplayInfo => !string.IsNullOrWhiteSpace(TrangThai)
            ? $"{MaDot} - {TenDot} ({TrangThai})"
            : $"{MaDot} - {TenDot}";

        public override string ToString() => DisplayInfo;
    }
}
