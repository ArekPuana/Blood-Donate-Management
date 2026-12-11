namespace BloodDonateManagement.Models
{
    public class CurrentUserSession
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string? MaNhanVien { get; set; }
        public string? HoTenNhanVien { get; set; }
        public string VaiTro { get; set; } = "NhanVien";
        public string? TenCoSo { get; set; }

        public bool IsAdmin => string.Equals(VaiTro, "Admin", System.StringComparison.OrdinalIgnoreCase);
        public bool IsNhanVien => string.Equals(VaiTro, "NhanVien", System.StringComparison.OrdinalIgnoreCase);

        private static CurrentUserSession? _instance;
        public static CurrentUserSession? Instance
        {
            get => _instance;
            set => _instance = value;
        }

        public static void Clear()
        {
            _instance = null;
        }
    }
}
