using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodDonateManagement.Models
{
    [Table("NhatKyKhoMau")]
    public class NhatKyKhoMau
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNhatKy { get; set; }

        [StringLength(15)]
        public string? MaTui { get; set; }

        [Required]
        [StringLength(50)]
        public string LoaiNhatKy { get; set; } = "Nhập kho";

        [StringLength(10)]
        public string? NhomMau { get; set; }

        public int? TheTich { get; set; }

        [StringLength(100)]
        public string? NguoiThucHien { get; set; }

        public DateTime NgayThucHien { get; set; } = DateTime.Now;

        [StringLength(300)]
        public string? LyDo { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        // ====================================================================
        // UI DISPLAY & CONVENIENCE PROPERTIES
        // ====================================================================
        [NotMapped]
        public string NgayThucHienDisplay => NgayThucHien.ToString("dd/MM/yyyy HH:mm");

        [NotMapped]
        public string TheTichDisplay => TheTich.HasValue ? $"{TheTich.Value} ml" : "---";

        [NotMapped]
        public string LoaiNhatKyColor
        {
            get
            {
                return LoaiNhatKy switch
                {
                    "Nhập kho" => "#10B981",       // Emerald Green
                    "Xuất sử dụng" => "#3B82F6",   // Blue
                    "Quá hạn" => "#EF4444",        // Red
                    "Tiêu hủy" => "#8B5CF6",       // Purple
                    "Cảnh báo cận hạn" => "#F59E0B",// Amber
                    _ => "#64748B"
                };
            }
        }
    }
}
