using System;
using System.Threading.Tasks;
using System.Windows.Input;
using BloodDonateManagement.Models;
using BloodDonateManagement.Services;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly AuthenticationService _authService;
        private readonly TuiMauService _tuiMauService;

        private BaseViewModel _currentView;
        private string _activeMenu = "Dashboard";
        private CurrentUserSession? _currentUser;
        private int _expiringBagAlertCount;

        // Child ViewModels
        public DashboardViewModel DashboardVM { get; }
        public NguoiHienMauViewModel NguoiHienMauVM { get; }
        public CoSoTiepNhanViewModel CoSoTiepNhanVM { get; }
        public NhanVienYTeViewModel NhanVienYTeVM { get; }
        public TaiKhoanViewModel TaiKhoanVM { get; }
        public DotHienMauViewModel DotHienMauVM { get; }
        public DangKyHienViewModel DangKyHienVM { get; }
        public KetQuaKhamViewModel KetQuaKhamVM { get; }
        public TuiMauViewModel TuiMauVM { get; }
        public GiayChungNhanViewModel GiayChungNhanVM { get; }

        public event Action? LogoutRequested;

        public MainViewModel(
            AuthenticationService? authService = null, 
            TuiMauService? tuiMauService = null)
        {
            _authService = authService ?? new AuthenticationService();
            _tuiMauService = tuiMauService ?? new TuiMauService();

            CurrentUser = CurrentUserSession.Instance;
            Title = "Hệ thống Quản lý Hoạt động Hiến máu";

            // Instantiate child ViewModels
            DashboardVM = new DashboardViewModel();
            NguoiHienMauVM = new NguoiHienMauViewModel();
            CoSoTiepNhanVM = new CoSoTiepNhanViewModel();
            NhanVienYTeVM = new NhanVienYTeViewModel();
            TaiKhoanVM = new TaiKhoanViewModel();
            DotHienMauVM = new DotHienMauViewModel();
            DangKyHienVM = new DangKyHienViewModel();
            KetQuaKhamVM = new KetQuaKhamViewModel();
            TuiMauVM = new TuiMauViewModel();
            GiayChungNhanVM = new GiayChungNhanViewModel();

            // Set default view
            _currentView = DashboardVM;

            // Wire cross-module navigation events
            DashboardVM.NavigateRequested += OnDashboardNavigateRequested;
            DangKyHienVM.ScreeningRequested += OnScreeningRequested;
            DangKyHienVM.DonationRequested += OnDonationRequested;
            KetQuaKhamVM.DonationRequested += OnScreeningDonationRequested;
            TuiMauVM.CertificateCreationRequested += OnCertificateCreationRequested;

            // Commands
            NavigateCommand = new RelayCommand(param => Navigate(param?.ToString() ?? "Dashboard"));
            LogoutCommand = new RelayCommand(ExecuteLogout);
            RefreshAlertsCommand = new AsyncRelayCommand(LoadExpiringAlertsAsync);
        }

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string ActiveMenu
        {
            get => _activeMenu;
            set => SetProperty(ref _activeMenu, value);
        }

        public CurrentUserSession? CurrentUser
        {
            get => _currentUser;
            set
            {
                if (SetProperty(ref _currentUser, value))
                {
                    OnPropertyChanged(nameof(IsAdmin));
                    OnPropertyChanged(nameof(UserDisplayName));
                    OnPropertyChanged(nameof(UserRoleDisplay));
                }
            }
        }

        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;
        public string UserDisplayName => CurrentUser?.HoTenNhanVien ?? CurrentUser?.TenDangNhap ?? "Khách";
        public string UserRoleDisplay => CurrentUser?.IsAdmin == true ? "Quản trị viên (Admin)" : "Nhân viên Y tế";

        public int ExpiringBagAlertCount
        {
            get => _expiringBagAlertCount;
            set => SetProperty(ref _expiringBagAlertCount, value);
        }

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand RefreshAlertsCommand { get; }

        public async Task InitializeAsync()
        {
            CurrentUser = CurrentUserSession.Instance;
            await _tuiMauService.AutoSyncExpiredBloodBagsAsync();
            await DashboardVM.LoadDataAsync();
            await LoadExpiringAlertsAsync();
        }

        public async void Navigate(string destination)
        {
            ActiveMenu = destination;
            switch (destination)
            {
                case "Dashboard":
                    CurrentView = DashboardVM;
                    await DashboardVM.LoadDataAsync();
                    break;
                case "NguoiHienMau":
                    CurrentView = NguoiHienMauVM;
                    await NguoiHienMauVM.LoadDataAsync();
                    break;
                case "DotHienMau":
                    CurrentView = DotHienMauVM;
                    await DotHienMauVM.LoadDataAsync();
                    break;
                case "DangKyHien":
                    CurrentView = DangKyHienVM;
                    await DangKyHienVM.LoadDataAsync();
                    break;
                case "KetQuaKham":
                    CurrentView = KetQuaKhamVM;
                    await KetQuaKhamVM.LoadDataAsync();
                    break;
                case "TuiMau":
                    CurrentView = TuiMauVM;
                    await TuiMauVM.LoadDataAsync();
                    break;
                case "GiayChungNhan":
                    CurrentView = GiayChungNhanVM;
                    await GiayChungNhanVM.LoadDataAsync();
                    break;
                case "CoSoTiepNhan":
                    if (IsAdmin)
                    {
                        CurrentView = CoSoTiepNhanVM;
                        await CoSoTiepNhanVM.LoadDataAsync();
                    }
                    break;
                case "NhanVienYTe":
                    if (IsAdmin)
                    {
                        CurrentView = NhanVienYTeVM;
                        await NhanVienYTeVM.LoadDataAsync();
                    }
                    break;
                case "TaiKhoan":
                    if (IsAdmin)
                    {
                        CurrentView = TaiKhoanVM;
                        await TaiKhoanVM.LoadDataAsync();
                    }
                    break;
            }

            await LoadExpiringAlertsAsync();
        }

        private void OnDashboardNavigateRequested(string destination)
        {
            Navigate(destination);
        }

        private async void OnScreeningRequested(DangKyHien registration)
        {
            Navigate("KetQuaKham");
            await KetQuaKhamVM.LoadDataAsync();
            KetQuaKhamVM.OpenForSpecificRegistration(registration);
        }

        private async void OnDonationRequested(DangKyHien registration)
        {
            Navigate("TuiMau");
            await TuiMauVM.LoadDataAsync();
            TuiMauVM.OpenForSpecificRegistration(registration);
        }

        private async void OnScreeningDonationRequested(KetQuaKham examResult)
        {
            if (!examResult.MaDangKy.HasValue) return;

            var allRegs = await new DangKyHienService().GetAllAsync();
            var matchingReg = allRegs.Find(r => r.MaDangKy == examResult.MaDangKy.Value);
            if (matchingReg != null)
            {
                Navigate("TuiMau");
                await TuiMauVM.LoadDataAsync();
                TuiMauVM.OpenForSpecificRegistration(matchingReg);
            }
        }

        private async void OnCertificateCreationRequested(TuiMau tuiMau)
        {
            if (tuiMau.MaDangKy.HasValue)
            {
                var reg = await new DangKyHienService().GetAllAsync();
                var matchingReg = reg.Find(r => r.MaDangKy == tuiMau.MaDangKy.Value);
                if (matchingReg != null && !string.IsNullOrEmpty(matchingReg.MaNguoiHien) && !string.IsNullOrEmpty(matchingReg.MaDot))
                {
                    Navigate("GiayChungNhan");
                    await GiayChungNhanVM.LoadDataAsync();
                    await GiayChungNhanVM.OpenForDonorAndCampaignAsync(matchingReg.MaNguoiHien, matchingReg.MaDot);
                }
            }
        }

        private async Task LoadExpiringAlertsAsync()
        {
            try
            {
                var expiring = await _tuiMauService.GetExpiringSoonAsync();
                ExpiringBagAlertCount = expiring.Count;
            }
            catch
            {
                ExpiringBagAlertCount = 0;
            }
        }

        private void ExecuteLogout()
        {
            var confirm = System.Windows.MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "Đăng xuất",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm == System.Windows.MessageBoxResult.Yes)
            {
                _authService.Logout();
                LogoutRequested?.Invoke();
            }
        }
    }
}
