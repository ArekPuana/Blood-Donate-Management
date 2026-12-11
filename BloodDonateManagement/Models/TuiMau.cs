using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace BloodDonateManagement.Models
{
    public class TuiMau : INotifyPropertyChanged
    {
        private string _maTui = string.Empty;
        private int? _maDangKy;
        private string? _nhomMau;
        private string? _rhFactor;
        private string? _theLoaiMau = "Máu toàn phần";
        private int? _theTich = 350;
        private DateTime _ngayLay = DateTime.Today;
        private DateTime? _hanSuDung;
        private string? _trangThai = "Đang lưu trữ";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string MaTui
        {
            get => _maTui;
            set { if (_maTui != value) { _maTui = value; OnPropertyChanged(); } }
        }

        public int? MaDangKy
        {
            get => _maDangKy;
            set { if (_maDangKy != value) { _maDangKy = value; OnPropertyChanged(); } }
        }

        public string? NhomMau
        {
            get => _nhomMau;
            set
            {
                if (_nhomMau != value)
                {
                    _nhomMau = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NhomMauDayDu));
                }
            }
        }

        public string? RhFactor
        {
            get => _rhFactor;
            set
            {
                if (_rhFactor != value)
                {
                    _rhFactor = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NhomMauDayDu));
                }
            }
        }

        public string? TheLoaiMau
        {
            get => _theLoaiMau;
            set { if (_theLoaiMau != value) { _theLoaiMau = value; OnPropertyChanged(); } }
        }

        public int? TheTich
        {
            get => _theTich;
            set { if (_theTich != value) { _theTich = value; OnPropertyChanged(); } }
        }

        public DateTime NgayLay
        {
            get => _ngayLay;
            set
            {
                if (_ngayLay != value)
                {
                    _ngayLay = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NgayLayDisplay));
                }
            }
        }

        public DateTime? HanSuDung
        {
            get => _hanSuDung;
            set
            {
                if (_hanSuDung != value)
                {
                    _hanSuDung = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HanSuDungDisplay));
                    OnPropertyChanged(nameof(TrangThai));
                    OnPropertyChanged(nameof(IsExpiringSoon));
                    OnPropertyChanged(nameof(IsExpired));
                }
            }
        }

        public string? TrangThai
        {
            get => ComputeAutoStatus(_hanSuDung, _trangThai);
            set
            {
                if (_trangThai != value)
                {
                    _trangThai = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RawTrangThai));
                    OnPropertyChanged(nameof(IsExpiringSoon));
                    OnPropertyChanged(nameof(IsExpired));
                    OnPropertyChanged(nameof(CanUse));
                    OnPropertyChanged(nameof(CanDispose));
                }
            }
        }

        [NotMapped]
        public string? RawTrangThai
        {
            get => _trangThai;
            set
            {
                if (_trangThai != value)
                {
                    _trangThai = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TrangThai));
                    OnPropertyChanged(nameof(IsExpiringSoon));
                    OnPropertyChanged(nameof(IsExpired));
                    OnPropertyChanged(nameof(CanUse));
                    OnPropertyChanged(nameof(CanDispose));
                }
            }
        }

        // Display properties (populated via JOIN or view)
        [NotMapped]
        public string? HoTenNguoiHien { get; set; }
        
        [NotMapped]
        public string? TenDot { get; set; }

        [NotMapped]
        public string NhomMauDayDu => !string.IsNullOrEmpty(NhomMau)
            ? $"{NhomMau}{RhFactor}"
            : "Chưa xác định";

        [NotMapped]
        public string NgayLayDisplay => NgayLay.ToString("dd/MM/yyyy");

        [NotMapped]
        public string HanSuDungDisplay => HanSuDung?.ToString("dd/MM/yyyy") ?? string.Empty;

        [NotMapped]
        public bool IsExpiringSoon => HanSuDung.HasValue 
            && HanSuDung.Value.Date <= DateTime.Today.AddDays(7) 
            && HanSuDung.Value.Date >= DateTime.Today 
            && TrangThai == "Đang lưu trữ";

        [NotMapped]
        public bool IsExpired => HanSuDung.HasValue 
            && HanSuDung.Value.Date < DateTime.Today 
            && _trangThai != "Đã sử dụng" 
            && _trangThai != "Đã hủy";

        [NotMapped]
        public bool CanUse => TrangThai == "Đang lưu trữ" && !IsExpired;

        [NotMapped]
        public bool CanDispose => TrangThai == "Đang lưu trữ" || TrangThai == "Hết hạn";

        /// <summary>
        /// Tự động tính Hạn sử dụng theo loại chế phẩm máu (Thông tư 26/2013/TT-BYT)
        /// </summary>
        public static DateTime ComputeExpiryDate(string? theLoaiMau, DateTime ngayLay)
        {
            var baseDate = ngayLay.Date;
            if (string.IsNullOrWhiteSpace(theLoaiMau))
                return baseDate.AddDays(42);

            var lower = theLoaiMau.ToLowerInvariant();
            if (lower.Contains("tiểu cầu"))
                return baseDate.AddDays(5);

            if (lower.Contains("huyết tương") || lower.Contains("tủa lạnh"))
                return baseDate.AddDays(365);

            return baseDate.AddDays(42);
        }

        /// <summary>
        /// Tự động tính và chuyển trạng thái túi máu theo hạn sử dụng và trạng thái hiện tại
        /// </summary>
        public static string ComputeAutoStatus(DateTime? hanSuDung, string? currentStatus)
        {
            if (string.Equals(currentStatus, "Đã sử dụng", StringComparison.OrdinalIgnoreCase))
                return "Đã sử dụng";

            if (string.Equals(currentStatus, "Đã hủy", StringComparison.OrdinalIgnoreCase))
                return "Đã hủy";

            if (hanSuDung.HasValue && hanSuDung.Value.Date < DateTime.Today)
                return "Hết hạn";

            return "Đang lưu trữ";
        }

        public override string ToString() => $"{MaTui} ({NhomMauDayDu})";
    }
}
