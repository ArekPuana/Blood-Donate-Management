using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class TaiKhoanService
    {
        private readonly ITaiKhoanDao _taiKhoanDao;

        public TaiKhoanService(ITaiKhoanDao? taiKhoanDao = null)
        {
            _taiKhoanDao = taiKhoanDao ?? new TaiKhoanDao();
        }

        public async Task<List<TaiKhoan>> GetAllAsync()
        {
            try
            {
                return await _taiKhoanDao.GetAllAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.GetAllAsync");
                throw;
            }
        }

        public async Task<List<TaiKhoan>> SearchAsync(string? keyword, string? vaiTro, bool? trangThai)
        {
            try
            {
                return await _taiKhoanDao.SearchAsync(keyword, vaiTro, trangThai);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.SearchAsync");
                throw;
            }
        }

        public async Task<(bool Success, string Message)> CreateAccountAsync(TaiKhoan taiKhoan, string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(taiKhoan.TenDangNhap))
                return (false, "Tên đăng nhập không được để trống.");

            if (string.IsNullOrEmpty(plainPassword))
                return (false, "Mật khẩu không được để trống.");

            if (plainPassword.Length < 6)
                return (false, "Mật khẩu phải có độ dài tối thiểu 6 ký tự.");

            try
            {
                var usernameExists = await _taiKhoanDao.CheckUsernameExistsAsync(taiKhoan.TenDangNhap);
                if (usernameExists)
                    return (false, "Tên đăng nhập này đã tồn tại.");

                taiKhoan.MatKhau = PasswordHasher.HashPassword(plainPassword);
                var newId = await _taiKhoanDao.InsertAsync(taiKhoan);

                if (newId > 0)
                {
                    AppLogger.LogAction("CREATE", "TaiKhoan", taiKhoan.TenDangNhap, $"Vai trò: {taiKhoan.VaiTro}");
                    return (true, "Tạo tài khoản mới thành công.");
                }

                return (false, "Không thể tạo tài khoản.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.CreateAccountAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "tài khoản"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.CreateAccountAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> UpdateAccountAsync(TaiKhoan taiKhoan)
        {
            if (string.IsNullOrWhiteSpace(taiKhoan.TenDangNhap))
                return (false, "Tên đăng nhập không được để trống.");

            try
            {
                var usernameExists = await _taiKhoanDao.CheckUsernameExistsAsync(taiKhoan.TenDangNhap, taiKhoan.MaTaiKhoan);
                if (usernameExists)
                    return (false, "Tên đăng nhập này đã tồn tại trên tài khoản khác.");

                var updated = await _taiKhoanDao.UpdateAsync(taiKhoan);
                if (updated)
                {
                    AppLogger.LogAction("UPDATE", "TaiKhoan", taiKhoan.TenDangNhap, $"Vai trò: {taiKhoan.VaiTro}, Trạng thái: {taiKhoan.TrangThai}");
                    return (true, "Cập nhật tài khoản thành công.");
                }

                return (false, "Không thể cập nhật tài khoản.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.UpdateAccountAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "tài khoản"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.UpdateAccountAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> ResetPasswordAsync(int maTaiKhoan, string newPassword, string username)
        {
            if (string.IsNullOrEmpty(newPassword))
                return (false, "Mật khẩu mới không được để trống.");

            if (newPassword.Length < 6)
                return (false, "Mật khẩu mới phải có tối thiểu 6 ký tự.");

            try
            {
                var hashedPassword = PasswordHasher.HashPassword(newPassword);
                var updated = await _taiKhoanDao.UpdatePasswordAsync(maTaiKhoan, hashedPassword);

                if (updated)
                {
                    AppLogger.LogAction("RESET_PASSWORD", "TaiKhoan", username);
                    return (true, "Đổi mật khẩu thành công.");
                }

                return (false, "Không thể đổi mật khẩu.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.ResetPasswordAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "tài khoản"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.ResetPasswordAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAccountAsync(int maTaiKhoan, string username)
        {
            if (CurrentUserSession.Instance != null && CurrentUserSession.Instance.MaTaiKhoan == maTaiKhoan)
            {
                return (false, "Không thể tự xóa tài khoản đang đăng nhập hiện tại.");
            }

            try
            {
                var deleted = await _taiKhoanDao.DeleteAsync(maTaiKhoan);
                if (deleted)
                {
                    AppLogger.LogAction("DELETE", "TaiKhoan", username);
                    return (true, $"Đã xóa tài khoản \"{username}\" thành công.");
                }

                return (false, "Không tìm thấy tài khoản cần xóa.");
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.DeleteAccountAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex, "tài khoản"));
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "TaiKhoanService.DeleteAccountAsync");
                return (false, "Đã xảy ra lỗi: " + ex.Message);
            }
        }
    }
}
