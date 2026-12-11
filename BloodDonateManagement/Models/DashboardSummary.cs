using System.Collections.Generic;

namespace BloodDonateManagement.Models
{
    public class DashboardSummary
    {
        public int TongNguoiHien { get; set; }
        public int TongDotHien { get; set; }
        public int DotDangDienRa { get; set; }
        public int TongLuotDangKy { get; set; }
        public int SoNguoiDaHien { get; set; }
        public int SoNguoiDuDieuKien { get; set; }
        public int SoTuiMauDangLuuTru { get; set; }
        public int SoTuiMauHetHan { get; set; }
        public int SoTuiMauSapHetHan { get; set; }

        public List<BloodGroupStat> NhomMauStats { get; set; } = new();
        public List<StatusStat> TrangThaiDangKyStats { get; set; } = new();
        public List<StatusStat> TrangThaiTuiMauStats { get; set; } = new();
        public List<MonthlyStat> LuotHienTheoThang { get; set; } = new();
        public List<TuiMau> TuiMauSapHetHanList { get; set; } = new();
        public List<DotHienMau> DotHienDangDienRaList { get; set; } = new();
    }

    public class BloodGroupStat
    {
        public string NhomMau { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public double TiLePhanTram { get; set; }
    }

    public class StatusStat
    {
        public string TrangThai { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public class MonthlyStat
    {
        public int Nam { get; set; }
        public int Thang { get; set; }
        public int SoLuong { get; set; }
        public string Label => $"T{Thang}/{Nam}";
    }
}
