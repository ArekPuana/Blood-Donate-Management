using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface ITaiKhoanDao
    {
        Task<List<TaiKhoan>> GetAllAsync();
        Task<TaiKhoan?> GetByIdAsync(int maTaiKhoan);
        Task<TaiKhoan?> GetByUsernameAsync(string tenDangNhap);
        Task<List<TaiKhoan>> SearchAsync(string? keyword, string? vaiTro, bool? trangThai);
        Task<int> InsertAsync(TaiKhoan taiKhoan);
        Task<bool> UpdateAsync(TaiKhoan taiKhoan);
        Task<bool> UpdatePasswordAsync(int maTaiKhoan, string matKhau);
        Task<bool> DeleteAsync(int maTaiKhoan);
        Task<bool> CheckUsernameExistsAsync(string tenDangNhap, int? excludeMaTaiKhoan = null);
    }
}
