using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface INguoiHienMauDao
    {
        Task<List<NguoiHienMau>> GetAllAsync();
        Task<NguoiHienMau?> GetByIdAsync(string maNguoiHien);
        Task<List<NguoiHienMau>> SearchAndFilterAsync(string? keyword, string? nhomMau, string? rhFactor, string? gioiTinh);
        Task<bool> InsertAsync(NguoiHienMau nguoiHien);
        Task<bool> UpdateAsync(NguoiHienMau nguoiHien);
        Task<bool> DeleteAsync(string maNguoiHien);
        Task<bool> CheckExistsAsync(string maNguoiHien);
        Task<bool> CheckSdtExistsAsync(string sdt, string? excludeMaNguoiHien = null);
        Task<bool> CheckCccdExistsAsync(string cccd, string? excludeMaNguoiHien = null);
        Task<List<DangKyHien>> GetHistoryByNguoiHienAsync(string maNguoiHien);
    }
}
