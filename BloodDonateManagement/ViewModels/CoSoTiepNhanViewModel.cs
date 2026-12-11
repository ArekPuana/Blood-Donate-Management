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
    public class CoSoTiepNhanViewModel : BaseViewModel
    {
        private readonly CoSoTiepNhanService _coSoService;
        private ObservableCollection<CoSoTiepNhan> _facilities = new();
        private CoSoTiepNhan? _selectedFacility;
        private string _searchKeyword = string.Empty;

        // Dialog edit state
        private CoSoTiepNhan _editingFacility = new();
        private bool _isDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;

        public CoSoTiepNhanViewModel(CoSoTiepNhanService? service = null)
        {
            _coSoService = service ?? new CoSoTiepNhanService();
            Title = "Quản lý Cơ sở Tiếp nhận Máu";

            LoaiCoSoOptions = new List<string>
            {
                "Bệnh viện tuyến TW",
                "Bệnh viện chuyên khoa",
                "Bệnh viện Đa khoa TW",
                "Bệnh viện Đa khoa Tỉnh/TP",
                "Trung tâm Y tế Quận/Huyện",
                "Điểm hiến máu cố định"
            };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as CoSoTiepNhan ?? SelectedFacility) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as CoSoTiepNhan ?? SelectedFacility) != null && !IsLoading);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
        }

        public ObservableCollection<CoSoTiepNhan> Facilities
        {
            get => _facilities;
            set => SetProperty(ref _facilities, value);
        }

        public CoSoTiepNhan? SelectedFacility
        {
            get => _selectedFacility;
            set => SetProperty(ref _selectedFacility, value);
        }

        public string SearchKeyword
        {
            get => _searchKeyword;
            set
            {
                if (SetProperty(ref _searchKeyword, value))
                    DebounceRunAsync(SearchAsync);
            }
        }

        public List<string> LoaiCoSoOptions { get; }

        public CoSoTiepNhan EditingFacility
        {
            get => _editingFacility;
            set => SetProperty(ref _editingFacility, value);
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
        public ICommand AddNewCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _coSoService.GetAllAsync();
                Facilities = new ObservableCollection<CoSoTiepNhan>(list);
            }, "Đang tải danh sách cơ sở tiếp nhận...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _coSoService.SearchAsync(SearchKeyword);
                Facilities = new ObservableCollection<CoSoTiepNhan>(list);
            }, "Đang tìm kiếm...");
        }

        private void OpenAddNewDialog()
        {
            EditingFacility = new CoSoTiepNhan
            {
                MaCoSo = GenerateNextFacilityCode(),
                LoaiCoSo = LoaiCoSoOptions[0]
            };
            IsEditMode = false;
            DialogTitle = "Thêm Cơ Sở Tiếp Nhận Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is CoSoTiepNhan row) SelectedFacility = row;
            if (SelectedFacility == null) return;

            EditingFacility = new CoSoTiepNhan
            {
                MaCoSo = SelectedFacility.MaCoSo,
                TenCoSo = SelectedFacility.TenCoSo,
                DiaChi = SelectedFacility.DiaChi,
                SDT = SelectedFacility.SDT,
                Email = SelectedFacility.Email,
                LoaiCoSo = SelectedFacility.LoaiCoSo
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật: {SelectedFacility.TenCoSo}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _coSoService.SaveAsync(EditingFacility, IsEditMode);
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
            if (param is CoSoTiepNhan row) SelectedFacility = row;
            if (SelectedFacility == null) return;

            var facilityName = SelectedFacility.TenCoSo;
            var facilityCode = SelectedFacility.MaCoSo;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa cơ sở tiếp nhận \"{facilityName}\" ({facilityCode}) khỏi hệ thống?",
                "Xác nhận xóa",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _coSoService.DeleteAsync(facilityCode, facilityName);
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

        private string GenerateNextFacilityCode()
        {
            if (Facilities == null || Facilities.Count == 0)
                return "CS01";

            var maxNum = 0;
            foreach (var f in Facilities)
            {
                if (f.MaCoSo.StartsWith("CS") && int.TryParse(f.MaCoSo.Substring(2), out var num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }

            return $"CS{(maxNum + 1):D2}";
        }
    }
}
