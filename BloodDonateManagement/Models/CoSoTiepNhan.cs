using System;

namespace BloodDonateManagement.Models
{
    public class CoSoTiepNhan
    {
        public string MaCoSo { get; set; } = string.Empty;
        public string TenCoSo { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public string? LoaiCoSo { get; set; }

        public string DisplayInfo => $"{MaCoSo} - {TenCoSo}";

        public override string ToString() => DisplayInfo;
    }
}
