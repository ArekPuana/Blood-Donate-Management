using System;
using System.Threading.Tasks;
using BloodDonateManagement.Data.Dao;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public class DashboardService
    {
        private readonly IDashboardDao _dashboardDao;

        public DashboardService(IDashboardDao? dashboardDao = null)
        {
            _dashboardDao = dashboardDao ?? new DashboardDao();
        }

        public async Task<DashboardSummary> GetDashboardSummaryAsync()
        {
            try
            {
                return await _dashboardDao.GetDashboardSummaryAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogException(ex, "DashboardService.GetDashboardSummaryAsync");
                throw;
            }
        }
    }
}
