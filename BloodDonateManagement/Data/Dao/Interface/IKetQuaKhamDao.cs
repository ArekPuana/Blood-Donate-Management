using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface IKetQuaKhamDao
    {
        Task<List<KetQuaKham>> GetAllAsync();
        Task<KetQuaKham?> GetByIdAsync(int maKetQua);
        Task<KetQuaKham?> GetByDangKyIdAsync(int maDangKy);
        Task<List<KetQuaKham>> SearchAndFilterAsync(string? keyword, string? ketLuan, string? maNhanVien, DateTime? fromDate, DateTime? toDate);
        Task<int> InsertAsync(KetQuaKham ketQua, SqlConnection? externalConn = null, SqlTransaction? externalTran = null);
        Task<bool> UpdateAsync(KetQuaKham ketQua);
        Task<bool> DeleteAsync(int maKetQua);
    }
}
