using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BloodDonateManagement.Models;
using BloodDonateManagement.Services;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.ViewModels
{
    public class NguoiHienMauViewModel : BaseViewModel
    {
        private readonly NguoiHienMauService _nguoiHienService;
        private ObservableCollection<NguoiHienMau> _donors = new();
        private NguoiHienMau? _selectedDonor;
        private ObservableCollection<DangKyHien> _donorHistory = new();

        private string _searchKeyword = string.Empty;
        private string _selectedNhomMau = "Tất cả";
        private string _selectedRhFactor = "Tất cả";
        private string _selectedGioiTinh = "Tất cả";

        // Dialog edit model
        private NguoiHienMau _editingDonor = new();
        private bool _isDialogOpen;
        private bool _isHistoryDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;

        public NguoiHienMauViewModel(NguoiHienMauService? service = null)
        {
            _nguoiHienService = service ?? new NguoiHienMauService();
            Title = "Quản lý Người hiến máu";

            NhomMauOptions = new List<string> { "Tất cả", "A", "B", "AB", "O" };
            RhFactorOptions = new List<string> { "Tất cả", "+", "-" };
            GioiTinhOptions = new List<string> { "Tất cả", "Nam", "Nữ", "Khác" };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            ResetFilterCommand = new AsyncRelayCommand(ResetFilterAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as NguoiHienMau ?? SelectedDonor) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as NguoiHienMau ?? SelectedDonor) != null && !IsLoading);
            ViewHistoryCommand = new AsyncRelayCommand(OpenHistoryDialogAsync, p => (p as NguoiHienMau ?? SelectedDonor) != null && !IsLoading);
            UploadPhotoCommand = new RelayCommand(UploadPhoto);
            RemovePhotoCommand = new RelayCommand(RemovePhoto);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
            CloseHistoryDialogCommand = new RelayCommand(() => IsHistoryDialogOpen = false);
        }

        public ObservableCollection<NguoiHienMau> Donors
        {
            get => _donors;
            set => SetProperty(ref _donors, value);
        }

        public NguoiHienMau? SelectedDonor
        {
            get => _selectedDonor;
            set => SetProperty(ref _selectedDonor, value);
        }

        public ObservableCollection<DangKyHien> DonorHistory
        {
            get => _donorHistory;
            set => SetProperty(ref _donorHistory, value);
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

        public string SelectedNhomMau
        {
            get => _selectedNhomMau;
            set
            {
                if (SetProperty(ref _selectedNhomMau, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedRhFactor
        {
            get => _selectedRhFactor;
            set
            {
                if (SetProperty(ref _selectedRhFactor, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedGioiTinh
        {
            get => _selectedGioiTinh;
            set
            {
                if (SetProperty(ref _selectedGioiTinh, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public List<string> NhomMauOptions { get; }
        public List<string> RhFactorOptions { get; }
        public List<string> GioiTinhOptions { get; }

        public NguoiHienMau EditingDonor
        {
            get => _editingDonor;
            set => SetProperty(ref _editingDonor, value);
        }

        public bool IsDialogOpen
        {
            get => _isDialogOpen;
            set => SetProperty(ref _isDialogOpen, value);
        }

        public bool IsHistoryDialogOpen
        {
            get => _isHistoryDialogOpen;
            set => SetProperty(ref _isHistoryDialogOpen, value);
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
        public ICommand ViewHistoryCommand { get; }
        public ICommand UploadPhotoCommand { get; }
        public ICommand RemovePhotoCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }
        public ICommand CloseHistoryDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _nguoiHienService.GetAllAsync();
                Donors = new ObservableCollection<NguoiHienMau>(list);
            }, "Đang tải danh sách người hiến máu...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _nguoiHienService.SearchAndFilterAsync(SearchKeyword, SelectedNhomMau, SelectedRhFactor, SelectedGioiTinh);
                Donors = new ObservableCollection<NguoiHienMau>(list);
            }, "Đang tìm kiếm...");
        }

        private async Task ResetFilterAsync()
        {
            try
            {
                _isResettingFilters = true;
                SearchKeyword = string.Empty;
                SelectedNhomMau = "Tất cả";
                SelectedRhFactor = "Tất cả";
                SelectedGioiTinh = "Tất cả";
            }
            finally
            {
                _isResettingFilters = false;
            }
            await LoadDataAsync();
        }

        private void OpenAddNewDialog()
        {
            EditingDonor = new NguoiHienMau
            {
                MaNguoiHien = GenerateNextDonorCode(),
                GioiTinh = "Nam",
                NhomMau = "O",
                RhFactor = "+",
                NgaySinh = new DateTime(1995, 1, 1),
                HinhAnh = null
            };
            IsEditMode = false;
            DialogTitle = "Thêm Người Hiến Máu Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is NguoiHienMau row) SelectedDonor = row;
            if (SelectedDonor == null) return;

            EditingDonor = new NguoiHienMau
            {
                MaNguoiHien = SelectedDonor.MaNguoiHien,
                HoTen = SelectedDonor.HoTen,
                CCCD = SelectedDonor.CCCD,
                NgaySinh = SelectedDonor.NgaySinh,
                GioiTinh = SelectedDonor.GioiTinh,
                DiaChi = SelectedDonor.DiaChi,
                Email = SelectedDonor.Email,
                SDT = SelectedDonor.SDT,
                NhomMau = SelectedDonor.NhomMau,
                RhFactor = SelectedDonor.RhFactor,
                HinhAnh = SelectedDonor.HinhAnh != null ? (byte[])SelectedDonor.HinhAnh.Clone() : null
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật: {SelectedDonor.HoTen}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void UploadPhoto()
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Chọn ảnh người hiến máu",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tất cả tệp (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var fileInfo = new System.IO.FileInfo(openFileDialog.FileName);
                    if (fileInfo.Length > 5 * 1024 * 1024)
                    {
                        System.Windows.MessageBox.Show("Dung lượng hình ảnh quá lớn (tối đa 5MB). Vui lòng chọn ảnh khác.", "Cảnh báo", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                        return;
                    }

                    var bytes = System.IO.File.ReadAllBytes(openFileDialog.FileName);
                    EditingDonor.HinhAnh = bytes;
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Không thể đọc tệp hình ảnh: " + ex.Message, "Lỗi", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private void RemovePhoto()
        {
            EditingDonor.HinhAnh = null;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _nguoiHienService.SaveAsync(EditingDonor, IsEditMode);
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
            if (param is NguoiHienMau row) SelectedDonor = row;
            if (SelectedDonor == null) return;

            var donorName = SelectedDonor.HoTen;
            var donorCode = SelectedDonor.MaNguoiHien;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa người hiến \"{donorName}\" ({donorCode}) khỏi hệ thống?",
                "Xác nhận xóa",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _nguoiHienService.DeleteAsync(donorCode, donorName);
                if (success)
                {
                    await SearchAsync();
                    StatusMessage = message;
                }
                else
                {
                    ErrorMessage = message;
                    System.Windows.MessageBox.Show(message, "Thông báo lỗi", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
            });
        }

        private async Task OpenHistoryDialogAsync(object? param = null)
        {
            if (param is NguoiHienMau row) SelectedDonor = row;
            if (SelectedDonor == null) return;

            await RunWithLoadingAsync(async () =>
            {
                var history = await _nguoiHienService.GetHistoryAsync(SelectedDonor.MaNguoiHien);
                DonorHistory = new ObservableCollection<DangKyHien>(history);
                IsHistoryDialogOpen = true;
            }, "Đang tải lịch sử hiến máu...");
        }

        private string GenerateNextDonorCode()
        {
            if (Donors == null || Donors.Count == 0)
                return "NH001";

            var maxNumber = 0;
            foreach (var d in Donors)
            {
                if (d.MaNguoiHien.StartsWith("NH") && int.TryParse(d.MaNguoiHien.Substring(2), out var num))
                {
                    if (num > maxNumber) maxNumber = num;
                }
            }

            return $"NH{(maxNumber + 1):D3}";
        }
    }
}
