using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class NguoiHienMauService
    {
        private readonly INguoiHienMauDao _nguoiHienDao;

        public NguoiHienMauService(INguoiHienMauDao? nguoiHienDao = null)
        {
            _nguoiHienDao = nguoiHienDao ?? new NguoiHienMauDao();
        }

        public async Task<List<NguoiHienMau>> GetAllAsync()
        {
            try
            {
                return await _nguoiHienDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<NguoiHienMau>> SearchAndFilterAsync(string? keyword, string? nhomMau, string? rhFactor, string? gioiTinh)
        {
            try
            {
                return await _nguoiHienDao.SearchAndFilterAsync(keyword, nhomMau, rhFactor, gioiTinh);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.SearchAndFilterAsync");
                throw;
            }
        }

        public async Task<List<DangKyHien>> GetHistoryAsync(string maNguoiHien)
        {
            try
            {
                return await _nguoiHienDao.GetHistoryByNguoiHienAsync(maNguoiHien);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.GetHistoryAsync");
                throw;
            }
        }

        public async Task<(bool Success, string Message)> SaveAsync(NguoiHienMau nguoiHien, bool isEdit)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(nguoiHien.MaNguoiHien))
                return (false, "Mã người hiến không được để trống.");

            if (string.IsNullOrWhiteSpace(nguoiHien.HoTen))
                return (false, "Họ tên người hiến không được để trống.");

            if (nguoiHien.NgaySinh.HasValue)
            {
                if (nguoiHien.NgaySinh.Value.Date > DateTime.Today)
                    return (false, "Ngày sinh không được lớn hơn ngày hiện tại.");

                // Check age requirement: 18 - 65 according to Circular 26/2013/TT-BYT
                var birthDate = nguoiHien.NgaySinh.Value.Date;
                var today = DateTime.Today;
                var age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age)) age--;

                if (age < 18)
                    return (false, $"Người hiến máu chưa đủ 18 tuổi ({age} tuổi). Theo Thông tư 26/2013/TT-BYT của Bộ Y tế, người hiến máu phải từ đủ 18 tuổi trở lên.");

                if (age > 65)
                    return (false, $"Người hiến máu vượt quá độ tuổi quy định ({age} tuổi). Độ tuổi tối đa tham gia hiến máu là 65 tuổi.");
            }

            if (!string.IsNullOrWhiteSpace(nguoiHien.CCCD))
            {
                var cccdClean = nguoiHien.CCCD.Trim();
                if (!Regex.IsMatch(cccdClean, @"^[0-9]{9}$|^[0-9]{12}$"))
                    return (false, "Số CCCD/CMND không hợp lệ (CCCD phải gồm 12 chữ số hoặc CMND 9 chữ số).");

                var cccdExists = await _nguoiHienDao.CheckCccdExistsAsync(cccdClean, isEdit ? nguoiHien.MaNguoiHien : null);
                if (cccdExists)
                    return (false, $"Số CCCD/CMND '{cccdClean}' đã được đăng ký bởi người hiến khác trong hệ thống.");
            }

            if (!string.IsNullOrWhiteSpace(nguoiHien.SDT))
            {
                if (!Regex.IsMatch(nguoiHien.SDT.Trim(), @"^(0|\+84)[0-9]{9,10}$"))
                    return (false, "Số điện thoại không đúng định dạng (Ví dụ: 0912345678).");

                var sdtExists = await _nguoiHienDao.CheckSdtExistsAsync(nguoiHien.SDT, isEdit ? nguoiHien.MaNguoiHien : null);
                if (sdtExists)
                    return (false, "Số điện thoại này đã được sử dụng bởi người hiến khác.");
            }

            if (!string.IsNullOrWhiteSpace(nguoiHien.Email))
            {
                if (!Regex.IsMatch(nguoiHien.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return (false, "Địa chỉ email không đúng định dạng.");
            }

            try
            {
                if (!isEdit)
                {
                    var exists = await _nguoiHienDao.CheckExistsAsync(nguoiHien.MaNguoiHien);
                    if (exists)
                        return (false, $"Mã người hiến '{nguoiHien.MaNguoiHien}' đã tồn tại.");

                    var created = await _nguoiHienDao.InsertAsync(nguoiHien);
                    if (created)
                    {
                        AppLogger.LogAction("CREATE", "NguoiHienMau", nguoiHien.MaNguoiHien, nguoiHien.HoTen);
                        return (true, "Thêm người hiến máu thành công.");
                    }
                }
                else
                {
                    var updated = await _nguoiHienDao.UpdateAsync(nguoiHien);
                    if (updated)
                    {
                        AppLogger.LogAction("UPDATE", "NguoiHienMau", nguoiHien.MaNguoiHien, nguoiHien.HoTen);
                        return (true, "Cập nhật thông tin người hiến máu thành công.");
                    }
                }

                return (false, "Không thể lưu thông tin người hiến máu.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.SaveAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "người hiến máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.SaveAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(string maNguoiHien, string hoTen)
        {
            try
            {
                var deleted = await _nguoiHienDao.DeleteAsync(maNguoiHien);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "NguoiHienMau", maNguoiHien, hoTen);
                    return (true, $"Đã xóa người hiến \"{hoTen}\" thành công.");
                }

                return (false, "Không tìm thấy người hiến cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "người hiến máu"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NguoiHienMauService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
