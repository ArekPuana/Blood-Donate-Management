using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class KhamService
    {
        private readonly IKetQuaKhamDao _khamDao;
        private readonly IDangKyHienDao _dangKyDao;

        public KhamService(IKetQuaKhamDao? khamDao = null, IDangKyHienDao? dangKyDao = null)
        {
            _khamDao = khamDao ?? new KetQuaKhamDao();
            _dangKyDao = dangKyDao ?? new DangKyHienDao();
        }

        public async Task<List<KetQuaKham>> GetAllAsync()
        {
            try
            {
                return await _khamDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "KhamService.GetAllAsync");
                throw;
            }
        }

        public async Task<KetQuaKham?> GetByIdAsync(int maKetQua)
        {
            try
            {
                return await _khamDao.GetByIdAsync(maKetQua);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "KhamService.GetByIdAsync");
                throw;
            }
        }

        public async Task<KetQuaKham?> GetByDangKyIdAsync(int maDangKy)
        {
            try
            {
                return await _khamDao.GetByDangKyIdAsync(maDangKy);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "KhamService.GetByDangKyIdAsync");
                throw;
            }
        }

        public async Task<List<KetQuaKham>> SearchAndFilterAsync(string? keyword, string? ketLuan, string? maNhanVien, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                return await _khamDao.SearchAndFilterAsync(keyword, ketLuan, maNhanVien, fromDate, toDate);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "KhamService.SearchAndFilterAsync");
                throw;
            }
        }

        /// <summary>
        /// Saves physical examination result and updates registration status atomically using SQL Stored Procedure sp_KhamSangLoc.
        /// </summary>
        public async Task<(bool Success, string Message, int Id)> SaveExamWithTransactionAsync(KetQuaKham ketQua, bool isEdit)
        {
            if (!ketQua.MaDangKy.HasValue || ketQua.MaDangKy.Value <= 0)
                return (false, "Vui lòng chọn hồ sơ đăng ký hiến máu.", 0);

            if (string.IsNullOrWhiteSpace(ketQua.MaNhanVien))
                return (false, "Vui lòng chọn nhân viên/bác sĩ khám sàng lọc.", 0);

            if (string.IsNullOrWhiteSpace(ketQua.KetLuan))
                return (false, "Vui lòng chọn kết luận khám sàng lọc.", 0);

            if (ketQua.NgayKham > DateTime.Now)
                return (false, "Ngày giờ khám sàng lọc không được lớn hơn thời điểm hiện tại.", 0);

            // Kiểm tra hồ sơ đăng ký hợp lệ
            var registration = await _dangKyDao.GetByIdAsync(ketQua.MaDangKy.Value);
            if (registration == null)
                return (false, "Không tìm thấy hồ sơ đăng ký hiến máu.", 0);

            if (string.Equals(registration.TrangThai, "Đã hủy", StringComparison.OrdinalIgnoreCase))
                return (false, "Hồ sơ đăng ký này đã bị hủy, không thể khám sàng lọc.", 0);

            if (string.Equals(registration.TrangThai, "Đã hiến", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(ketQua.KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Hồ sơ này đã hoàn tất lấy máu ('Đã hiến'), không thể đổi kết luận khám sàng lọc sang 'Không đủ điều kiện'.", 0);
            }

            // Validate Clinical Screening Standard (Thông tư 26/2013/TT-BYT của Bộ Y tế)
            if (ketQua.NhipTim.HasValue && (ketQua.NhipTim.Value < 40 || ketQua.NhipTim.Value > 200))
            {
                return (false, "Chỉ số nhịp tim không hợp lệ (phải từ 40 đến 200 lần/phút).", 0);
            }

            if (ketQua.HbLevel.HasValue && (ketQua.HbLevel.Value < 5 || ketQua.HbLevel.Value > 25))
            {
                return (false, "Nồng độ huyết sắc tố Hb không hợp lệ (phải từ 5.0 đến 25.0 g/dL).", 0);
            }

            if (!string.IsNullOrWhiteSpace(ketQua.HuyetAp))
            {
                var parts = ketQua.HuyetAp.Trim().Split('/');
                if (parts.Length != 2 || !int.TryParse(parts[0].Trim(), out int sysCheck) || !int.TryParse(parts[1].Trim(), out int diaCheck) || sysCheck <= diaCheck || sysCheck < 50 || sysCheck > 250 || diaCheck < 30 || diaCheck > 150)
                {
                    return (false, "Định dạng hoặc giá trị huyết áp không hợp lệ (ví dụ hợp lệ: 120/80).", 0);
                }
            }

            // Nếu bác sĩ kết luận 'Đủ điều kiện', bắt buộc phải nhập đầy đủ cả 3 chỉ số sinh hiệu và đạt ngưỡng an toàn
            if (string.Equals(ketQua.KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase))
            {
                var (isEligible, reason) = KetQuaKham.EvaluateClinicalStandards(ketQua.HuyetAp, ketQua.NhipTim, ketQua.HbLevel);
                if (!isEligible)
                {
                    return (false, $"{reason} Không thể kết luận 'Đủ điều kiện'.", 0);
                }
            }
            else if (string.Equals(ketQua.KetLuan, "Không đủ điều kiện", StringComparison.OrdinalIgnoreCase))
            {
                // Nếu các chỉ số đều đạt chuẩn mà chọn 'Không đủ điều kiện', yêu cầu ghi chú lý do lâm sàng
                var (isEligible, _) = KetQuaKham.EvaluateClinicalStandards(ketQua.HuyetAp, ketQua.NhipTim, ketQua.HbLevel);
                if (isEligible && string.IsNullOrWhiteSpace(ketQua.GhiChu))
                {
                    return (false, "Các chỉ số sinh hiệu nằm trong ngưỡng bình thường. Vui lòng nhập lý do lâm sàng vào mục Ghi chú khi kết luận 'Không đủ điều kiện'.", 0);
                }
            }

            try
            {
                await using var context = new BloodDonateDbContext();

                var maDangKyParam = new SqlParameter("@MaDangKy", ketQua.MaDangKy.Value);
                var maNhanVienParam = new SqlParameter("@MaNhanVien", ketQua.MaNhanVien);
                var huyetApParam = new SqlParameter("@HuyetAp", (object?)ketQua.HuyetAp ?? DBNull.Value);
                var nhipTimParam = new SqlParameter("@NhipTim", (object?)ketQua.NhipTim ?? DBNull.Value);
                var hbLevelParam = new SqlParameter("@HbLevel", (object?)ketQua.HbLevel ?? DBNull.Value);
                var ketLuanParam = new SqlParameter("@KetLuan", ketQua.KetLuan);
                var ngayKhamParam = new SqlParameter("@NgayKham", ketQua.NgayKham);
                var ghiChuParam = new SqlParameter("@GhiChu", (object?)ketQua.GhiChu ?? DBNull.Value);

                await context.Database.ExecuteSqlRawAsync(
                    "EXEC dbo.sp_KhamSangLoc @MaDangKy, @MaNhanVien, @HuyetAp, @NhipTim, @HbLevel, @KetLuan, @NgayKham, @GhiChu",
                    maDangKyParam, maNhanVienParam, huyetApParam, nhipTimParam, hbLevelParam, ketLuanParam, ngayKhamParam, ghiChuParam);

                var savedRecord = await context.KetQuaKhams.FirstOrDefaultAsync(k => k.MaDangKy == ketQua.MaDangKy.Value);
                var ketQuaId = savedRecord?.MaKetQua ?? ketQua.MaKetQua;

                var targetStatus = ketQua.KetLuan == "Đủ điều kiện" ? "Đủ điều kiện" : "Không đủ điều kiện";
                AppLogger.LogAction(isEdit ? "UPDATE_EXAM" : "CREATE_EXAM", "KetQuaKham", $"KQ#{ketQuaId}", $"ĐK: #{ketQua.MaDangKy}, Kết luận: {ketQua.KetLuan}");
                return (true, $"Đã lưu kết quả khám thành công. Hồ sơ chuyển sang trạng thái '{targetStatus}'.", ketQuaId);
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "KhamService.SaveExamWithTransactionAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "kết quả khám"), 0);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "KhamService.SaveExamWithTransactionAsync");
                return (false, "Lỗi khi lưu kết quả khám: " + ex.Message, 0);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int maKetQua)
        {
            try
            {
                var deleted = await _khamDao.DeleteAsync(maKetQua);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "KetQuaKham", $"KQ#{maKetQua}");
                    return (true, "Đã xóa kết quả khám thành công.");
                }

                return (false, "Không tìm thấy kết quả khám cần xóa.");
            }
            catch (InvalidOperationException ex)
            {
                return (false, ex.Message);
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "KhamService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "kết quả khám"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "KhamService.DeleteAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }
    }
}
