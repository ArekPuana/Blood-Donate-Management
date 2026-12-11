using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Data;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class AuthenticationService
    {
        private readonly ITaiKhoanDao _taiKhoanDao;
        private readonly INhanVienYTeDao _nhanVienDao;

        public AuthenticationService(ITaiKhoanDao? taiKhoanDao = null, INhanVienYTeDao? nhanVienDao = null)
        {
            _taiKhoanDao = taiKhoanDao ?? new TaiKhoanDao();
            _nhanVienDao = nhanVienDao ?? new NhanVienYTeDao();
        }

        public async Task<(bool Success, string Message, CurrentUserSession? User)> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return (false, "Vui lòng nhập tên đăng nhập.", null);
            }

            if (string.IsNullOrEmpty(password))
            {
                return (false, "Vui lòng nhập mật khẩu.", null);
            }

            try
            {
                var account = await _taiKhoanDao.GetByUsernameAsync(username.Trim());
                if (account == null)
                {
                    AppLogger.LogAction("LOGIN_FAILED", "Authentication", username, "Tài khoản không tồn tại");
                    return (false, "Tên đăng nhập hoặc mật khẩu không chính xác.", null);
                }

                if (!account.TrangThai)
                {
                    AppLogger.LogAction("LOGIN_BLOCKED", "Authentication", username, "Tài khoản bị vô hiệu hóa");
                    return (false, "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Quản trị viên.", null);
                }

                var isValid = PasswordHasher.VerifyPassword(password, account.MatKhau);
                if (!isValid)
                {
                    AppLogger.LogAction("LOGIN_FAILED", "Authentication", username, "Sai mật khẩu");
                    return (false, "Tên đăng nhập hoặc mật khẩu không chính xác.", null);
                }

                // If password was plaintext, automatically upgrade to BCrypt hash
                if (!account.MatKhau.StartsWith("$2"))
                {
                    var newHash = PasswordHasher.HashPassword(password);
                    await _taiKhoanDao.UpdatePasswordAsync(account.MaTaiKhoan, newHash);
                }

                // Load employee & facility details
                string? hoTenNhanVien = account.TenNhanVien;
                string? tenCoSo = null;

                if (!string.IsNullOrEmpty(account.MaNhanVien))
                {
                    var staff = await _nhanVienDao.GetByIdAsync(account.MaNhanVien);
                    if (staff != null)
                    {
                        hoTenNhanVien = staff.HoTen;
                        tenCoSo = staff.TenCoSo;
                    }
                }

                var session = new CurrentUserSession
                {
                    MaTaiKhoan = account.MaTaiKhoan,
                    TenDangNhap = account.TenDangNhap,
                    MaNhanVien = account.MaNhanVien,
                    HoTenNhanVien = hoTenNhanVien ?? account.TenDangNhap,
                    VaiTro = account.VaiTro,
                    TenCoSo = tenCoSo
                };

                CurrentUserSession.Instance = session;
                AppLogger.LogAction("LOGIN_SUCCESS", "Authentication", username, $"Vai trò: {account.VaiTro}");

                return (true, "Đăng nhập thành công.", session);
            }
            catch (SqlException ex)
            {
                AppLogger.LogException(ex, "AuthenticationService.LoginAsync");
                return (false, SqlExceptionMapper.GetFriendlyMessage(ex), null);
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "AuthenticationService.LoginAsync");
                return (false, "Không thể kết nối cơ sở dữ liệu. Vui lòng kiểm tra lại SQL Server.", null);
            }
        }

        public void Logout()
        {
            var user = CurrentUserSession.Instance?.TenDangNhap ?? "Unknown";
            AppLogger.LogAction("LOGOUT", "Authentication", user);
            CurrentUserSession.Clear();
        }
    }
}
