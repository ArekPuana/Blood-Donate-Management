using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface IDotHienMauDao
    {
        Task<List<DotHienMau>> GetAllAsync();
        Task<DotHienMau?> GetByIdAsync(string maDot);
        Task<List<DotHienMau>> SearchAndFilterAsync(string? keyword, string? trangThai, string? maCoSo, DateTime? fromDate, DateTime? toDate);
        Task<List<DotHienMau>> GetActiveAndUpcomingAsync();
        Task<bool> InsertAsync(DotHienMau dotHien);
        Task<bool> UpdateAsync(DotHienMau dotHien);
        Task<bool> DeleteAsync(string maDot);
        Task<bool> CheckExistsAsync(string maDot);
    }
}
