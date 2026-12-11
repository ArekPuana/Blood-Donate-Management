using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface IGiayChungNhanDao
    {
        Task<List<GiayChungNhan>> GetAllAsync();
        Task<GiayChungNhan?> GetByIdAsync(int maGiay);
        Task<List<GiayChungNhan>> SearchAndFilterAsync(string? keyword, string? maDot, DateTime? fromDate, DateTime? toDate);
        Task<int> InsertAsync(GiayChungNhan giayChungNhan);
        Task<bool> UpdateAsync(GiayChungNhan giayChungNhan);
        Task<bool> DeleteAsync(int maGiay);
        Task<int> CountDonationsByDonorAsync(string maNguoiHien);
    }
}
