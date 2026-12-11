using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace BloodDonateManagement.Models
{
    public class KetQuaKham : INotifyPropertyChanged
    {
        private int _maKetQua;
        private int? _maDangKy;
        private string? _maNhanVien;
        private string? _huyetAp;
        private int? _nhipTim;
        private decimal? _hbLevel;
        private string? _ketLuan = "Đủ điều kiện";
        private DateTime _ngayKham = DateTime.Now;
        private string? _ghiChu;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int MaKetQua
        {
            get => _maKetQua;
            set { if (_maKetQua != value) { _maKetQua = value; OnPropertyChanged(); } }
        }

        public int? MaDangKy
        {
            get => _maDangKy;
            set { if (_maDangKy != value) { _maDangKy = value; OnPropertyChanged(); } }
        }

        public string? MaNhanVien
        {
            get => _maNhanVien;
            set { if (_maNhanVien != value) { _maNhanVien = value; OnPropertyChanged(); } }
        }

        public string? HuyetAp
        {
            get => _huyetAp;
            set { if (_huyetAp != value) { _huyetAp = value; OnPropertyChanged(); } }
        }

        public int? NhipTim
        {
            get => _nhipTim;
            set { if (_nhipTim != value) { _nhipTim = value; OnPropertyChanged(); } }
        }

        public decimal? HbLevel
        {
            get => _hbLevel;
            set { if (_hbLevel != value) { _hbLevel = value; OnPropertyChanged(); } }
        }

        public string? KetLuan
        {
            get => _ketLuan;
            set
            {
                if (_ketLuan != value)
                {
                    _ketLuan = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsEligibleForDonation));
                }
            }
        }

        public DateTime NgayKham
        {
            get => _ngayKham;
            set { if (_ngayKham != value) { _ngayKham = value; OnPropertyChanged(); OnPropertyChanged(nameof(NgayKhamDisplay)); } }
        }

        public string? GhiChu
        {
            get => _ghiChu;
            set { if (_ghiChu != value) { _ghiChu = value; OnPropertyChanged(); } }
        }

        // Display properties
        [NotMapped]
        public string? HoTenNhanVien { get; set; }
        
        [NotMapped]
        public string? HoTenNguoiHien { get; set; }
        
        [NotMapped]
        public string? TenDot { get; set; }

        [NotMapped]
        public string? TrangThaiDangKy { get; set; }

        [NotMapped]
        public bool IsEligibleForDonation => string.Equals(KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(TrangThaiDangKy, "Đã hiến", StringComparison.OrdinalIgnoreCase);

        [NotMapped]
        public string NgayKhamDisplay => NgayKham.ToString("dd/MM/yyyy HH:mm");

        /// <summary>
        /// Đánh giá tự động kết luận khám sàng lọc theo Thông tư 26/2013/TT-BYT
        /// </summary>
        public static (bool IsEligible, string Reason) EvaluateClinicalStandards(string? huyetAp, int? nhipTim, decimal? hbLevel)
        {
            if (string.IsNullOrWhiteSpace(huyetAp))
                return (false, "Chưa nhập chỉ số huyết áp (định dạng Tâm thu/Tâm trương, ví dụ 120/80).");

            var parts = huyetAp.Trim().Split('/');
            if (parts.Length != 2 || !int.TryParse(parts[0].Trim(), out int sys) || !int.TryParse(parts[1].Trim(), out int dia))
                return (false, "Định dạng huyết áp không hợp lệ (phải nhập dạng Tâm thu/Tâm trương, ví dụ: 120/80).");

            if (sys < 100 || sys >= 160 || dia < 60 || dia >= 100)
                return (false, $"Huyết áp {huyetAp} mmHg ngoài ngưỡng an toàn theo Thông tư 26/2013/TT-BYT (Tâm thu: 100-159 mmHg, Tâm trương: 60-99 mmHg).");

            if (!nhipTim.HasValue)
                return (false, "Chưa nhập chỉ số nhịp tim (lần/phút).");

            if (nhipTim.Value < 50 || nhipTim.Value > 100)
                return (false, $"Nhịp tim ({nhipTim.Value} lần/phút) ngoài khoảng an toàn (50 - 100 lần/phút).");

            if (!hbLevel.HasValue)
                return (false, "Chưa nhập nồng độ huyết sắc tố Hemoglobin (Hb - g/dL).");

            if (hbLevel.Value < 12.0m || hbLevel.Value > 25.0m)
                return (false, $"Nồng độ huyết sắc tố Hb ({hbLevel.Value} g/dL) dưới mức tối thiểu 12.0 g/dL (nguy cơ thiếu máu theo Thông tư 26/2013/TT-BYT).");

            return (true, "Đạt tiêu chuẩn lâm sàng");
        }

        public override string ToString() => $"KQ#{MaKetQua} - {KetLuan}";
    }
}
