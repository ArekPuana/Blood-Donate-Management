using System.Collections.Generic;
using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface ICoSoTiepNhanDao
    {
        Task<List<CoSoTiepNhan>> GetAllAsync();
        Task<CoSoTiepNhan?> GetByIdAsync(string maCoSo);
        Task<List<CoSoTiepNhan>> SearchAsync(string keyword);
        Task<bool> InsertAsync(CoSoTiepNhan coSo);
        Task<bool> UpdateAsync(CoSoTiepNhan coSo);
        Task<bool> DeleteAsync(string maCoSo);
        Task<bool> CheckExistsAsync(string maCoSo);
        Task<bool> CheckSdtExistsAsync(string sdt, string? excludeMaCoSo = null);
    }
}
