using System;
using System.ComponentModel.DataAnnotations.Schema;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.Models
{
    public class NguoiHienMau : ObservableObject
    {
        private string _maNguoiHien = string.Empty;
        private string _hoTen = string.Empty;
        private string? _cccd;
        private DateTime? _ngaySinh;
        private string? _gioiTinh;
        private string? _diaChi;
        private string? _email;
        private string? _sdt;
        private string? _nhomMau;
        private string? _rhFactor;
        private byte[]? _hinhAnh;

        public string MaNguoiHien
        {
            get => _maNguoiHien;
            set => SetProperty(ref _maNguoiHien, value);
        }

        public string HoTen
        {
            get => _hoTen;
            set => SetProperty(ref _hoTen, value);
        }

        public string? CCCD
        {
            get => _cccd;
            set => SetProperty(ref _cccd, value);
        }

        public DateTime? NgaySinh
        {
            get => _ngaySinh;
            set
            {
                if (SetProperty(ref _ngaySinh, value))
                {
                    OnPropertyChanged(nameof(NgaySinhDisplay));
                }
            }
        }

        public string? GioiTinh
        {
            get => _gioiTinh;
            set => SetProperty(ref _gioiTinh, value);
        }

        public string? DiaChi
        {
            get => _diaChi;
            set => SetProperty(ref _diaChi, value);
        }

        public string? Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string? SDT
        {
            get => _sdt;
            set => SetProperty(ref _sdt, value);
        }

        public string? NhomMau
        {
            get => _nhomMau;
            set
            {
                if (SetProperty(ref _nhomMau, value))
                {
                    OnPropertyChanged(nameof(NhomMauDayDu));
                }
            }
        }

        public string? RhFactor
        {
            get => _rhFactor;
            set
            {
                if (SetProperty(ref _rhFactor, value))
                {
                    OnPropertyChanged(nameof(NhomMauDayDu));
                }
            }
        }

        public byte[]? HinhAnh
        {
            get => _hinhAnh;
            set
            {
                if (SetProperty(ref _hinhAnh, value))
                {
                    OnPropertyChanged(nameof(HasImage));
                }
            }
        }

        [NotMapped]
        public bool HasImage => _hinhAnh != null && _hinhAnh.Length > 0;

        [NotMapped]
        public string NhomMauDayDu => !string.IsNullOrEmpty(NhomMau) 
            ? $"{NhomMau}{RhFactor}" 
            : "Chưa xác định";

        [NotMapped]
        public string NgaySinhDisplay => NgaySinh?.ToString("dd/MM/yyyy") ?? string.Empty;

        [NotMapped]
        public string DisplayInfo => !string.IsNullOrWhiteSpace(SDT)
            ? $"{MaNguoiHien} - {HoTen} ({NhomMauDayDu}) - SĐT: {SDT}"
            : $"{MaNguoiHien} - {HoTen} ({NhomMauDayDu})";

        public override string ToString() => DisplayInfo;
    }
}
