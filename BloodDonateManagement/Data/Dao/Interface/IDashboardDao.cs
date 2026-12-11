using System.Threading.Tasks;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Data.Dao
{
    public interface IDashboardDao
    {
        Task<DashboardSummary> GetDashboardSummaryAsync();
    }
}
