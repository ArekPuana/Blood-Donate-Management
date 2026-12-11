using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodDonateManagement.Models
{
    public class TaiKhoan
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string? MaNhanVien { get; set; }
        public string VaiTro { get; set; } = "NhanVien";
        public bool TrangThai { get; set; } = true;

        // Display properties
        [NotMapped]
        public string? TenNhanVien { get; set; }
        
        [NotMapped]
        public string TrangThaiDisplay => TrangThai ? "Hoạt động" : "Đã khóa";

        public override string ToString() => TenDangNhap;
    }
}
