using System;
using System.ComponentModel.DataAnnotations.Schema;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.Models
{
    public class NhanVienYTe : ObservableObject
    {
        private string _maNhanVien = string.Empty;
        private string _hoTen = string.Empty;
        private string? _chucVu;
        private string? _maCoSo;
        private string? _email;
        private string? _sdt;
        private byte[]? _hinhAnh;
        private string? _tenCoSo;

        public string MaNhanVien
        {
            get => _maNhanVien;
            set => SetProperty(ref _maNhanVien, value);
        }

        public string HoTen
        {
            get => _hoTen;
            set => SetProperty(ref _hoTen, value);
        }

        public string? ChucVu
        {
            get => _chucVu;
            set => SetProperty(ref _chucVu, value);
        }

        public string? MaCoSo
        {
            get => _maCoSo;
            set => SetProperty(ref _maCoSo, value);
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

        // Display property (populated via JOIN in queries)
        [NotMapped]
        public string? TenCoSo
        {
            get => _tenCoSo;
            set => SetProperty(ref _tenCoSo, value);
        }

        [NotMapped]
        public string DisplayInfo => !string.IsNullOrWhiteSpace(ChucVu)
            ? $"{MaNhanVien} - {HoTen} ({ChucVu})"
            : $"{MaNhanVien} - {HoTen}";

        public override string ToString() => DisplayInfo;
    }
}
