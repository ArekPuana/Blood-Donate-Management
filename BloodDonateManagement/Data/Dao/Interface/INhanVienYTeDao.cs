using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface INhanVienYTeDao
    {
        Task<List<NhanVienYTe>> GetAllAsync();
        Task<NhanVienYTe?> GetByIdAsync(string maNhanVien);
        Task<List<NhanVienYTe>> SearchAsync(string? keyword, string? maCoSo);
        Task<bool> InsertAsync(NhanVienYTe nhanVien);
        Task<bool> UpdateAsync(NhanVienYTe nhanVien);
        Task<bool> DeleteAsync(string maNhanVien);
        Task<bool> CheckExistsAsync(string maNhanVien);
        Task<bool> CheckSdtExistsAsync(string sdt, string? excludeMaNhanVien = null);
    }
}
