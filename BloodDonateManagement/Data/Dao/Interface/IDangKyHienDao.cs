using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface IDangKyHienDao
    {
        Task<List<DangKyHien>> GetAllAsync();
        Task<DangKyHien?> GetByIdAsync(int maDangKy);
        Task<List<DangKyHien>> SearchAndFilterAsync(string? keyword, string? maDot, string? trangThai, string? nhomMau, DateTime? fromDate, DateTime? toDate);
        Task<List<DangKyHien>> GetEligibleForScreeningAsync();
        Task<List<DangKyHien>> GetEligibleForDonationAsync();
        Task<int> InsertAsync(DangKyHien dangKy);
        Task<bool> UpdateAsync(DangKyHien dangKy);
        Task<bool> UpdateStatusAsync(int maDangKy, string trangThai);
        Task<bool> DeleteAsync(int maDangKy);
        Task<bool> CheckRegistrationExistsAsync(string maNguoiHien, string maDot, int? excludeMaDangKy = null);
    }
}
