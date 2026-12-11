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
    public class NhanVienYTeService
    {
        private readonly INhanVienYTeDao _nhanVienDao;

        public NhanVienYTeService(INhanVienYTeDao? nhanVienDao = null)
        {
            _nhanVienDao = nhanVienDao ?? new NhanVienYTeDao();
        }

        public async Task<List<NhanVienYTe>> GetAllAsync()
        {
            try
            {
                return await _nhanVienDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NhanVienYTeService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<NhanVienYTe>> SearchAsync(string? keyword, string? maCoSo)
        {
            try
            {
                return await _nhanVienDao.SearchAsync(keyword, maCoSo);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NhanVienYTeService.SearchAsync");
                throw;
            }
        }

        public async Task<(bool Success, string Message)> SaveAsync(NhanVienYTe nhanVien, bool isEdit)
        {
            if (string.IsNullOrWhiteSpace(nhanVien.MaNhanVien))
                return (false, "Mã nhân viên không được để trống.");

            if (string.IsNullOrWhiteSpace(nhanVien.HoTen))
                return (false, "Họ tên nhân viên không được để trống.");

            if (!string.IsNullOrWhiteSpace(nhanVien.SDT))
            {
                if (!Regex.IsMatch(nhanVien.SDT.Trim(), @"^(0|\+84)[0-9]{9,10}$"))
                    return (false, "Số điện thoại không đúng định dạng.");

                var sdtExists = await _nhanVienDao.CheckSdtExistsAsync(nhanVien.SDT, isEdit ? nhanVien.MaNhanVien : null);
                if (sdtExists)
                    return (false, "Số điện thoại này đã được sử dụng bởi nhân viên khác.");
            }

            if (!string.IsNullOrWhiteSpace(nhanVien.Email))
            {
                if (!Regex.IsMatch(nhanVien.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return (false, "Địa chỉ email không đúng định dạng.");
            }

            try
            {
                if (!isEdit)
                {
                    var exists = await _nhanVienDao.CheckExistsAsync(nhanVien.MaNhanVien);
                    if (exists)
                        return (false, $"Mã nhân viên '{nhanVien.MaNhanVien}' đã tồn tại.");

                    var created = await _nhanVienDao.InsertAsync(nhanVien);
                    if (created)
                    {
                        AppLogger.LogAction("CREATE", "NhanVienYTe", nhanVien.MaNhanVien, nhanVien.HoTen);
                        return (true, "Thêm nhân viên y tế thành công.");
                    }
                }
                else
                {
                    var updated = await _nhanVienDao.UpdateAsync(nhanVien);
                    if (updated)
                    {
                        AppLogger.LogAction("UPDATE", "NhanVienYTe", nhanVien.MaNhanVien, nhanVien.HoTen);
                        return (true, "Cập nhật thông tin nhân viên thành công.");
                    }
                }

                return (false, "Không thể lưu thông tin nhân viên y tế.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "NhanVienYTeService.SaveAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "nhân viên y tế"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NhanVienYTeService.SaveAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(string maNhanVien, string hoTen)
        {
            try
            {
                var deleted = await _nhanVienDao.DeleteAsync(maNhanVien);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "NhanVienYTe", maNhanVien, hoTen);
                    return (true, $"Đã xóa nhân viên \"{hoTen}\" thành công.");
                }

                return (false, "Không tìm thấy nhân viên cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "NhanVienYTeService.DeleteAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "nhân viên y tế"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "NhanVienYTeService.DeleteAsync");
                return (false, "Đã xảy ra lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
