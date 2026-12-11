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
    public class DotHienMauViewModel : BaseViewModel
    {
        private readonly DotHienMauService _dotHienService;
        private readonly CoSoTiepNhanService _coSoService;

        private ObservableCollection<DotHienMau> _campaigns = new();
        private DotHienMau? _selectedCampaign;
        private ObservableCollection<CoSoTiepNhan> _facilityList = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterStatus = "Tất cả";
        private string _selectedFilterFacility = "Tất cả";
        private DateTime? _filterFromDate;
        private DateTime? _filterToDate;

        // Dialog edit state
        private DotHienMau _editingCampaign = new();
        private bool _isDialogOpen;
        private bool _isEditMode;
        private bool _autoCalculateStatus = true;
        private string _dialogTitle = string.Empty;

        public DotHienMauViewModel(DotHienMauService? dotHienService = null, CoSoTiepNhanService? coSoService = null)
        {
            _dotHienService = dotHienService ?? new DotHienMauService();
            _coSoService = coSoService ?? new CoSoTiepNhanService();
            Title = "Quản lý Đợt Hiến máu";

            StatusOptions = new List<string>
            {
                "Sắp diễn ra",
                "Đang diễn ra",
                "Đã kết thúc",
                "Đã hủy"
            };

            FilterStatusOptions = new List<string>
            {
                "Tất cả",
                "Sắp diễn ra",
                "Đang diễn ra",
                "Đã kết thúc",
                "Đã hủy"
            };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            ResetFilterCommand = new AsyncRelayCommand(ResetFilterAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as DotHienMau ?? SelectedCampaign) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as DotHienMau ?? SelectedCampaign) != null && !IsLoading);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
        }

        public ObservableCollection<DotHienMau> Campaigns
        {
            get => _campaigns;
            set => SetProperty(ref _campaigns, value);
        }

        public DotHienMau? SelectedCampaign
        {
            get => _selectedCampaign;
            set => SetProperty(ref _selectedCampaign, value);
        }

        public ObservableCollection<CoSoTiepNhan> FacilityList
        {
            get => _facilityList;
            set => SetProperty(ref _facilityList, value);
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

        public string SelectedFilterStatus
        {
            get => _selectedFilterStatus;
            set
            {
                if (SetProperty(ref _selectedFilterStatus, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedFilterFacility
        {
            get => _selectedFilterFacility;
            set
            {
                if (SetProperty(ref _selectedFilterFacility, value) && !_isResettingFilters)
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

        public List<string> StatusOptions { get; }
        public List<string> FilterStatusOptions { get; }

        public DotHienMau EditingCampaign
        {
            get => _editingCampaign;
            set => SetProperty(ref _editingCampaign, value);
        }

        public bool AutoCalculateStatus
        {
            get => _autoCalculateStatus;
            set => SetProperty(ref _autoCalculateStatus, value);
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
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _dotHienService.GetAllAsync();
                Campaigns = new ObservableCollection<DotHienMau>(list);

                var facilities = await _coSoService.GetAllAsync();
                FacilityList = new ObservableCollection<CoSoTiepNhan>(facilities);
            }, "Đang tải danh sách đợt hiến máu...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var status = SelectedFilterStatus == "Tất cả" ? null : SelectedFilterStatus;
                var maCoSo = SelectedFilterFacility == "Tất cả" ? null : SelectedFilterFacility;

                var list = await _dotHienService.SearchAndFilterAsync(SearchKeyword, status, maCoSo, FilterFromDate, FilterToDate);
                Campaigns = new ObservableCollection<DotHienMau>(list);
            }, "Đang tìm kiếm...");
        }

        private async Task ResetFilterAsync()
        {
            try
            {
                _isResettingFilters = true;
                SearchKeyword = string.Empty;
                SelectedFilterStatus = "Tất cả";
                SelectedFilterFacility = "Tất cả";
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
            EditingCampaign = new DotHienMau
            {
                MaDot = GenerateNextCampaignCode(),
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddDays(7),
                MaCoSo = FacilityList.Count > 0 ? FacilityList[0].MaCoSo : null,
                TrangThai = "Đang diễn ra"
            };
            AutoCalculateStatus = true;
            IsEditMode = false;
            DialogTitle = "Tạo Đợt Hiến Máu Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is DotHienMau row) SelectedCampaign = row;
            if (SelectedCampaign == null) return;

            EditingCampaign = new DotHienMau
            {
                MaDot = SelectedCampaign.MaDot,
                TenDot = SelectedCampaign.TenDot,
                NgayBatDau = SelectedCampaign.NgayBatDau,
                NgayKetThuc = SelectedCampaign.NgayKetThuc,
                MaCoSo = SelectedCampaign.MaCoSo,
                TrangThai = SelectedCampaign.TrangThai,
                TenCoSo = SelectedCampaign.TenCoSo
            };
            AutoCalculateStatus = false;
            IsEditMode = true;
            DialogTitle = $"Cập nhật Đợt: {SelectedCampaign.TenDot}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _dotHienService.SaveAsync(EditingCampaign, IsEditMode, AutoCalculateStatus);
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
            if (param is DotHienMau row) SelectedCampaign = row;
            if (SelectedCampaign == null) return;

            var campaignName = SelectedCampaign.TenDot;
            var campaignCode = SelectedCampaign.MaDot;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa đợt hiến máu \"{campaignName}\" ({campaignCode}) khỏi hệ thống?",
                "Xác nhận xóa đợt hiến",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _dotHienService.DeleteAsync(campaignCode, campaignName);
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

        private string GenerateNextCampaignCode()
        {
            var year = DateTime.Today.Year;
            var prefix = $"DOT{year}_";

            var maxNum = 0;
            if (Campaigns != null)
            {
                foreach (var c in Campaigns)
                {
                    if (c.MaDot.StartsWith(prefix) && int.TryParse(c.MaDot.Substring(prefix.Length), out var num))
                    {
                        if (num > maxNum) maxNum = num;
                    }
                }
            }

            return $"{prefix}{(maxNum + 1):D2}";
        }
    }
}
