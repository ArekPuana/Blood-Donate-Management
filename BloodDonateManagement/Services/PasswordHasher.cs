using System;
using BCrypt.Net;

namespace BloodDonateManagement.Services
{
    /// <summary>
    /// Service băm và xác thực mật khẩu sử dụng thư viện NuGet chính thức BCrypt.Net-Next.
    /// </summary>
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            // Băm mật khẩu sử dụng BCrypt chuẩn công nghiệp
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
        }

        public static bool VerifyPassword(string inputPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(inputPassword) || string.IsNullOrEmpty(storedHash))
                return false;

            // Nếu mật khẩu trong CSDL chưa băm (ví dụ dữ liệu seed mẫu '123456')
            if (!storedHash.StartsWith("$2"))
            {
                return string.Equals(inputPassword, storedHash, StringComparison.Ordinal);
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(inputPassword, storedHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
