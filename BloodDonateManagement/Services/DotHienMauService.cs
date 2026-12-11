using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class DotHienMauService
    {
        private readonly IDotHienMauDao _dotHienDao;

        public DotHienMauService(IDotHienMauDao? dotHienDao = null)
        {
            _dotHienDao = dotHienDao ?? new DotHienMauDao();
        }

        public async Task<List<DotHienMau>> GetAllAsync()
        {
            try
            {
                return await _dotHienDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<DotHienMau>> SearchAndFilterAsync(string? keyword, string? trangThai, string? maCoSo, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                return await _dotHienDao.SearchAndFilterAsync(keyword, trangThai, maCoSo, fromDate, toDate);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.SearchAndFilterAsync");
                throw;
            }
        }

        public async Task<List<DotHienMau>> GetActiveAndUpcomingAsync()
        {
            try
            {
                return await _dotHienDao.GetActiveAndUpcomingAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.GetActiveAndUpcomingAsync");
                throw;
            }
        }

        public static string ComputeAutoStatus(DateTime ngayBatDau, DateTime? ngayKetThuc, string? currentStatus)
        {
            // If already cancelled, preserve 'Đã hủy'
            if (string.Equals(currentStatus, "Đã hủy", StringComparison.OrdinalIgnoreCase))
            {
                return "Đã hủy";
            }

            var today = DateTime.Today;
            if (today < ngayBatDau.Date)
            {
                return "Sắp diễn ra";
            }

            if (ngayKetThuc.HasValue && today > ngayKetThuc.Value.Date)
            {
                return "Đã kết thúc";
            }

            return "Đang diễn ra";
        }

        public async Task<(bool Success, string Message)> SaveAsync(DotHienMau dotHien, bool isEdit, bool autoCalculateStatus = false)
        {
            if (string.IsNullOrWhiteSpace(dotHien.MaDot))
                return (false, "Mã đợt hiến máu không được để trống.");

            if (string.IsNullOrWhiteSpace(dotHien.TenDot))
                return (false, "Tên đợt hiến máu không được để trống.");

            if (dotHien.NgayKetThuc.HasValue && dotHien.NgayKetThuc.Value.Date < dotHien.NgayBatDau.Date)
                return (false, "Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");

            if (autoCalculateStatus)
            {
                dotHien.TrangThai = ComputeAutoStatus(dotHien.NgayBatDau, dotHien.NgayKetThuc, dotHien.TrangThai);
            }

            try
            {
                if (!isEdit)
                {
                    var exists = await _dotHienDao.CheckExistsAsync(dotHien.MaDot);
                    if (exists)
                        return (false, $"Mã đợt '{dotHien.MaDot}' đã tồn tại.");

                    var created = await _dotHienDao.InsertAsync(dotHien);
                    if (created)
                    {
                        AppLogger.LogAction("CREATE", "DotHienMau", dotHien.MaDot, dotHien.TenDot);
                        return (true, "Tạo đợt hiến máu mới thành công.");
                    }
                }
                else
                {
                    var updated = await _dotHienDao.UpdateAsync(dotHien);
                    if (updated)
                    {
                        AppLogger.LogAction("UPDATE", "DotHienMau", dotHien.MaDot, dotHien.TenDot);
                        return (true, "Cập nhật đợt hiến máu thành công.");
                    }
                }

                return (false, "Không thể lưu đợt hiến máu.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.SaveAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "đợt hiến máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.SaveAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(string maDot, string tenDot)
        {
            try
            {
                var deleted = await _dotHienDao.DeleteAsync(maDot);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "DotHienMau", maDot, tenDot);
                    return (true, $"Đã xóa đợt hiến máu \"{tenDot}\" thành công.");
                }

                return (false, "Không tìm thấy đợt hiến cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "đợt hiến máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DotHienMauService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
