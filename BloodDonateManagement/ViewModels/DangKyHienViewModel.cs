using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using BloodDonateManagement.Models;
using BloodDonateManagement.Services;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.ViewModels
{
    public class DangKyHienViewModel : BaseViewModel
    {
        private readonly DangKyHienService _dangKyService;
        private readonly NguoiHienMauService _nguoiHienService;
        private readonly DotHienMauService _dotHienService;

        private ObservableCollection<DangKyHien> _registrations = new();
        private DangKyHien? _selectedRegistration;
        private ObservableCollection<NguoiHienMau> _donorList = new();
        private ObservableCollection<DotHienMau> _campaignList = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterCampaign = "Tất cả";
        private string _selectedFilterStatus = "Tất cả";
        private string _selectedFilterBloodGroup = "Tất cả";
        private DateTime? _filterFromDate;
        private DateTime? _filterToDate;

        // Dialog state
        private DangKyHien _editingRegistration = new();
        private bool _isDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;

        public event Action<DangKyHien>? ScreeningRequested;
        public event Action<DangKyHien>? DonationRequested;

        public DangKyHienViewModel(
            DangKyHienService? dangKyService = null, 
            NguoiHienMauService? nguoiHienService = null, 
            DotHienMauService? dotHienService = null)
        {
            _dangKyService = dangKyService ?? new DangKyHienService();
            _nguoiHienService = nguoiHienService ?? new NguoiHienMauService();
            _dotHienService = dotHienService ?? new DotHienMauService();
            Title = "Quản lý Đăng ký Hiến máu";

            StatusOptions = new List<string>
            {
                "Đã đăng ký",
                "Đã hủy"
            };

            FilterStatusOptions = new List<string>
            {
                "Tất cả",
                "Đã đăng ký",
                "Đã khám",
                "Đủ điều kiện",
                "Không đủ điều kiện",
                "Đã hiến",
                "Đã hủy"
            };

            BloodGroupOptions = new List<string> { "Tất cả", "A", "B", "AB", "O" };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            ResetFilterCommand = new AsyncRelayCommand(ResetFilterAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as DangKyHien ?? SelectedRegistration) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as DangKyHien ?? SelectedRegistration) != null && !IsLoading);
            GoToScreeningCommand = new RelayCommand(GoToScreening, p =>
            {
                var r = p as DangKyHien ?? SelectedRegistration;
                return r != null && r.TrangThai != "Đã hiến" && r.TrangThai != "Đã hủy";
            });
            GoToDonationCommand = new RelayCommand(GoToDonation, p =>
            {
                var r = p as DangKyHien ?? SelectedRegistration;
                return r != null && r.IsEligibleByScreening;
            });
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
        }

        public ObservableCollection<DangKyHien> Registrations
        {
            get => _registrations;
            set => SetProperty(ref _registrations, value);
        }

        public DangKyHien? SelectedRegistration
        {
            get => _selectedRegistration;
            set => SetProperty(ref _selectedRegistration, value);
        }

        public ObservableCollection<NguoiHienMau> DonorList
        {
            get => _donorList;
            set => SetProperty(ref _donorList, value);
        }

        public ObservableCollection<DotHienMau> CampaignList
        {
            get => _campaignList;
            set => SetProperty(ref _campaignList, value);
        }

        private bool _isResettingFilters;

        public string SearchKeyword
        {
            get => _searchKeyword;
            set
            {
                if (SetProperty(ref _searchKeyword, value) && !_isResettingFilters)
                    DebounceRunAsync(SearchAsync);
            }
        }

        public string SelectedFilterCampaign
        {
            get => _selectedFilterCampaign;
            set
            {
                if (SetProperty(ref _selectedFilterCampaign, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedFilterStatus
        {
            get => _selectedFilterStatus;
            set
            {
                if (SetProperty(ref _selectedFilterStatus, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedFilterBloodGroup
        {
            get => _selectedFilterBloodGroup;
            set
            {
                if (SetProperty(ref _selectedFilterBloodGroup, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public DateTime? FilterFromDate
        {
            get => _filterFromDate;
            set
            {
                if (SetProperty(ref _filterFromDate, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public DateTime? FilterToDate
        {
            get => _filterToDate;
            set
            {
                if (SetProperty(ref _filterToDate, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public List<string> StatusOptions { get; private set; }
        public List<string> FilterStatusOptions { get; }
        public List<string> BloodGroupOptions { get; }

        public DangKyHien EditingRegistration
        {
            get => _editingRegistration;
            set => SetProperty(ref _editingRegistration, value);
        }

        public bool IsDialogOpen
        {
            get => _isDialogOpen;
            set => SetProperty(ref _isDialogOpen, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => SetProperty(ref _isEditMode, value);
        }

        public string DialogTitle
        {
            get => _dialogTitle;
            set => SetProperty(ref _dialogTitle, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ResetFilterCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand GoToScreeningCommand { get; }
        public ICommand GoToDonationCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _dangKyService.GetAllAsync();
                Registrations = new ObservableCollection<DangKyHien>(list);

                var donors = await _nguoiHienService.GetAllAsync();
                DonorList = new ObservableCollection<NguoiHienMau>(donors);

                var campaigns = await _dotHienService.GetAllAsync();
                CampaignList = new ObservableCollection<DotHienMau>(campaigns);
            }, "Đang tải danh sách đăng ký...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var maDot = SelectedFilterCampaign == "Tất cả" ? null : SelectedFilterCampaign;
                var status = SelectedFilterStatus == "Tất cả" ? null : SelectedFilterStatus;
                var blood = SelectedFilterBloodGroup == "Tất cả" ? null : SelectedFilterBloodGroup;

                var list = await _dangKyService.SearchAndFilterAsync(SearchKeyword, maDot, status, blood, FilterFromDate, FilterToDate);
                Registrations = new ObservableCollection<DangKyHien>(list);
            }, "Đang tìm kiếm...");
        }

        private async Task ResetFilterAsync()
        {
            try
            {
                _isResettingFilters = true;
                SearchKeyword = string.Empty;
                SelectedFilterCampaign = "Tất cả";
                SelectedFilterStatus = "Tất cả";
                SelectedFilterBloodGroup = "Tất cả";
                FilterFromDate = null;
                FilterToDate = null;
            }
            finally
            {
                _isResettingFilters = false;
            }
            await LoadDataAsync();
        }

        private void OpenAddNewDialog()
        {
            StatusOptions = new List<string> { "Đã đăng ký" };
            OnPropertyChanged(nameof(StatusOptions));

            EditingRegistration = new DangKyHien
            {
                NgayDangKy = DateTime.Today,
                TrangThai = "Đã đăng ký",
                MaNguoiHien = DonorList.Count > 0 ? DonorList[0].MaNguoiHien : null,
                MaDot = CampaignList.Count > 0 ? CampaignList[0].MaDot : null
            };
            IsEditMode = false;
            DialogTitle = "Đăng Ký Hiến Máu Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is DangKyHien row) SelectedRegistration = row;
            if (SelectedRegistration == null) return;

            var currentStatus = SelectedRegistration.TrangThai ?? "Đã đăng ký";
            var allowedStatuses = new List<string> { currentStatus };
            if (currentStatus != "Đã hiến" && currentStatus != "Đã hủy")
            {
                allowedStatuses.Add("Đã hủy");
            }
            StatusOptions = allowedStatuses;
            OnPropertyChanged(nameof(StatusOptions));

            EditingRegistration = new DangKyHien
            {
                MaDangKy = SelectedRegistration.MaDangKy,
                MaNguoiHien = SelectedRegistration.MaNguoiHien,
                MaDot = SelectedRegistration.MaDot,
                NgayDangKy = SelectedRegistration.NgayDangKy,
                NgayHien = SelectedRegistration.NgayHien,
                SoLuongMauHien = SelectedRegistration.SoLuongMauHien,
                TrangThai = SelectedRegistration.TrangThai,
                GhiChu = SelectedRegistration.GhiChu,
                HoTenNguoiHien = SelectedRegistration.HoTenNguoiHien,
                TenDot = SelectedRegistration.TenDot
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật Đăng ký #{SelectedRegistration.MaDangKy}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message, _) = await _dangKyService.SaveAsync(EditingRegistration, IsEditMode);
                if (success)
                {
                    IsDialogOpen = false;
                    await SearchAsync();
                    StatusMessage = message;
                }
                else
                {
                    ErrorMessage = message;
                }
            });
        }

        private async Task DeleteAsync(object? param = null)
        {
            if (param is DangKyHien row) SelectedRegistration = row;
            if (SelectedRegistration == null) return;

            var donorInfo = SelectedRegistration.HoTenNguoiHien ?? $"#{SelectedRegistration.MaDangKy}";
            var regId = SelectedRegistration.MaDangKy;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hồ sơ đăng ký của \"{donorInfo}\" (Đợt: {SelectedRegistration.TenDot})?",
                "Xác nhận xóa đăng ký",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _dangKyService.DeleteAsync(regId, donorInfo);
                if (success)
                {
                    await SearchAsync();
                    StatusMessage = message;
                }
                else
                {
                    ErrorMessage = message;
                    System.Windows.MessageBox.Show(message, "Không thể xóa", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
            });
        }

        private void GoToScreening(object? param = null)
        {
            if (param is DangKyHien row) SelectedRegistration = row;
            if (SelectedRegistration != null)
            {
                ScreeningRequested?.Invoke(SelectedRegistration);
            }
        }

        private void GoToDonation(object? param = null)
        {
            if (param is DangKyHien row) SelectedRegistration = row;
            if (SelectedRegistration != null)
            {
                DonationRequested?.Invoke(SelectedRegistration);
            }
        }
    }
}
