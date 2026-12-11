using System;
using System.Threading.Tasks;
using System.Windows.Input;
using BloodDonateManagement.Models;
using BloodDonateManagement.Services;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly DashboardService _dashboardService;
        private DashboardSummary _summary = new();

        public event Action<string>? NavigateRequested;

        public DashboardViewModel(DashboardService? dashboardService = null)
        {
            _dashboardService = dashboardService ?? new DashboardService();
            Title = "Tổng quan Hoạt động Hiến máu";

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            NavigateCommand = new RelayCommand(param =>
            {
                if (param is string destination)
                {
                    NavigateRequested?.Invoke(destination);
                }
            });
        }

        public DashboardSummary Summary
        {
            get => _summary;
            set => SetProperty(ref _summary, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand NavigateCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                Summary = await _dashboardService.GetDashboardSummaryAsync();
            }, "Đang tải dữ liệu tổng quan...");
        }
    }
}
