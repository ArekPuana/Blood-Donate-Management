using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface ITuiMauDao
    {
        Task<List<TuiMau>> GetAllAsync();
        Task<TuiMau?> GetByIdAsync(string maTui);
        Task<List<TuiMau>> SearchAndFilterAsync(string? keyword, string? nhomMau, string? rhFactor, string? trangThai, DateTime? fromDate, DateTime? toDate, bool? isExpiringSoon);
        Task<List<TuiMau>> GetExpiringSoonAsync();
        Task<bool> InsertAsync(TuiMau tuiMau, SqlConnection? externalConn = null, SqlTransaction? externalTran = null);
        Task<bool> UpdateAsync(TuiMau tuiMau);
        Task<bool> UpdateStatusAsync(string maTui, string trangThai);
        Task<bool> DeleteAsync(string maTui);
        Task<bool> CheckExistsAsync(string maTui);
        Task<bool> HasBloodBagForRegistrationAsync(int maDangKy, string? excludeMaTui = null);
        Task<int> AutoSyncExpiredBloodBagsAsync(string? performerName = null);
    }
}
