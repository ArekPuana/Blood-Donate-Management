using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface INhatKyKhoMauDao
    {
        Task<List<NhatKyKhoMau>> GetAllAsync();
        Task<List<NhatKyKhoMau>> SearchAndFilterAsync(string? keyword, string? loaiNhatKy, DateTime? fromDate, DateTime? toDate);
        Task<int> InsertAsync(NhatKyKhoMau nhatKy);
    }
}
