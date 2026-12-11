using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class GiayChungNhanService
    {
        private readonly IGiayChungNhanDao _giayDao;

        public GiayChungNhanService(IGiayChungNhanDao? giayDao = null)
        {
            _giayDao = giayDao ?? new GiayChungNhanDao();
        }

        public async Task<List<GiayChungNhan>> GetAllAsync()
        {
            try
            {
                return await _giayDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<GiayChungNhan>> SearchAndFilterAsync(string? keyword, string? maDot, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                return await _giayDao.SearchAndFilterAsync(keyword, maDot, fromDate, toDate);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.SearchAndFilterAsync");
                throw;
            }
        }

        public async Task<int> GetDonationCountAsync(string maNguoiHien)
        {
            try
            {
                var count = await _giayDao.CountDonationsByDonorAsync(maNguoiHien);
                return count > 0 ? count : 1;
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.GetDonationCountAsync");
                return 1;
            }
        }

        public async Task<(bool Success, string Message, int Id)> SaveAsync(GiayChungNhan giay, bool isEdit)
        {
            if (string.IsNullOrWhiteSpace(giay.MaNguoiHien))
                return (false, "Vui lòng chọn người hiến máu.", 0);

            if (string.IsNullOrWhiteSpace(giay.MaDot))
                return (false, "Vui lòng chọn đợt hiến máu.", 0);

            if (giay.SoLanHien.HasValue && giay.SoLanHien.Value < 1)
                return (false, "Số lần hiến máu phải lớn hơn hoặc bằng 1.", 0);

            if (giay.NgayCap.Date > DateTime.Today)
                return (false, "Ngày cấp giấy chứng nhận không được lớn hơn ngày hiện tại.", 0);

            try
            {
                // Kiểm tra luồng nghiệp vụ: Người hiến phải thực sự đã hoàn tất khám sàng lọc ('Đủ điều kiện')
                // và đã hiến máu thành công ('Đã hiến') trong đợt hiến máu này mới được cấp Giấy chứng nhận
                await using (var context = new BloodDonateDbContext())
                {
                    var matchingReg = await context.DangKyHiens
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.MaNguoiHien == giay.MaNguoiHien && d.MaDot == giay.MaDot);

                    if (matchingReg == null)
                    {
                        return (false, "Người hiến này không có hồ sơ đăng ký và khám sàng lọc trong đợt hiến máu đã chọn.", 0);
                    }

                    if (!string.Equals(matchingReg.TrangThai, "Đã hiến", StringComparison.OrdinalIgnoreCase))
                    {
                        return (false, $"Chỉ được cấp giấy chứng nhận cho hồ sơ đã qua khám sàng lọc và hoàn tất hiến máu ('Đã hiến'). Trạng thái hồ sơ hiện tại: '{matchingReg.TrangThai}'.", 0);
                    }

                    var exam = await context.KetQuaKhams
                        .AsNoTracking()
                        .FirstOrDefaultAsync(k => k.MaDangKy == matchingReg.MaDangKy);

                    if (exam != null && !string.Equals(exam.KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase))
                    {
                        return (false, $"Hồ sơ khám sàng lọc của người hiến có kết luận '{exam.KetLuan}', không đủ điều kiện cấp giấy chứng nhận.", 0);
                    }
                }

                if (!isEdit)
                {
                    var newId = await _giayDao.InsertAsync(giay);
                    if (newId > 0)
                    {
                        AppLogger.LogAction("CREATE_CERTIFICATE", "GiayChungNhan", $"GCN#{newId}", $"Người hiến: {giay.MaNguoiHien}, Lần hiến: {giay.SoLanHien}");
                        return (true, "Cấp giấy chứng nhận thành công.", newId);
                    }
                }
                else
                {
                    var updated = await _giayDao.UpdateAsync(giay);
                    if (updated)
                    {
                        AppLogger.LogAction("UPDATE_CERTIFICATE", "GiayChungNhan", $"GCN#{giay.MaGiay}", $"Lần hiến: {giay.SoLanHien}");
                        return (true, "Cập nhật giấy chứng nhận thành công.", giay.MaGiay);
                    }
                }

                return (false, "Không thể lưu giấy chứng nhận.", 0);
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.SaveAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "giấy chứng nhận"), 0);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.SaveAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message, 0);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int maGiay, string donorInfo)
        {
            try
            {
                var deleted = await _giayDao.DeleteAsync(maGiay);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE_CERTIFICATE", "GiayChungNhan", $"GCN#{maGiay}", donorInfo);
                    return (true, $"Đã xóa giấy chứng nhận của \"{donorInfo}\" thành công.");
                }

                return (false, "Không tìm thấy giấy chứng nhận cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "giấy chứng nhận"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "GiayChungNhanService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
