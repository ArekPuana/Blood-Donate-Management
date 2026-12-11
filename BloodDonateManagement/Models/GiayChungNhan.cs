using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace BloodDonateManagement.Models
{
    public class GiayChungNhan : INotifyPropertyChanged
    {
        private int _maGiay;
        private string? _maNguoiHien;
        private string? _maDot;
        private DateTime _ngayCap = DateTime.Today;
        private int? _soLanHien = 1;
        private string? _ghiChu;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int MaGiay
        {
            get => _maGiay;
            set { if (_maGiay != value) { _maGiay = value; OnPropertyChanged(); } }
        }

        public string? MaNguoiHien
        {
            get => _maNguoiHien;
            set { if (_maNguoiHien != value) { _maNguoiHien = value; OnPropertyChanged(); } }
        }

        public string? MaDot
        {
            get => _maDot;
            set { if (_maDot != value) { _maDot = value; OnPropertyChanged(); } }
        }

        public DateTime NgayCap
        {
            get => _ngayCap;
            set { if (_ngayCap != value) { _ngayCap = value; OnPropertyChanged(); OnPropertyChanged(nameof(NgayCapDisplay)); } }
        }

        public int? SoLanHien
        {
            get => _soLanHien;
            set { if (_soLanHien != value) { _soLanHien = value; OnPropertyChanged(); } }
        }

        public string? GhiChu
        {
            get => _ghiChu;
            set { if (_ghiChu != value) { _ghiChu = value; OnPropertyChanged(); } }
        }

        // Display properties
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
        
        [NotMapped]
        public string? TenCoSo { get; set; }

        [NotMapped]
        public string NhomMauDayDu => !string.IsNullOrEmpty(NhomMauNguoiHien)
            ? $"{NhomMauNguoiHien}{RhFactorNguoiHien}"
            : "Chưa xác định";

        [NotMapped]
        public string NgayCapDisplay => NgayCap.ToString("dd/MM/yyyy");

        public override string ToString() => $"GCN#{MaGiay} - {HoTenNguoiHien}";
    }
}
