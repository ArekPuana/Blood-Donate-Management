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
    public class NhanVienYTeViewModel : BaseViewModel
    {
        private readonly NhanVienYTeService _nhanVienService;
        private readonly CoSoTiepNhanService _coSoService;

        private ObservableCollection<NhanVienYTe> _staffList = new();
        private NhanVienYTe? _selectedStaff;
        private ObservableCollection<CoSoTiepNhan> _facilityList = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterFacility = "Tất cả";

        // Dialog edit state
        private NhanVienYTe _editingStaff = new();
        private bool _isDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;

        public NhanVienYTeViewModel(NhanVienYTeService? nhanVienService = null, CoSoTiepNhanService? coSoService = null)
        {
            _nhanVienService = nhanVienService ?? new NhanVienYTeService();
            _coSoService = coSoService ?? new CoSoTiepNhanService();
            Title = "Quản lý Nhân viên Y tế";

            ChucVuOptions = new List<string>
            {
                "Trưởng khoa Tiếp nhận máu",
                "Bác sĩ Sàng lọc",
                "Bác sĩ Khám & Tư vấn",
                "Điều dưỡng viên",
                "Kỹ thuật viên Lưu trữ",
                "Kỹ thuật viên Xét nghiệm",
                "Cán bộ Quản trị"
            };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as NhanVienYTe ?? SelectedStaff) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as NhanVienYTe ?? SelectedStaff) != null && !IsLoading);
            UploadPhotoCommand = new RelayCommand(UploadPhoto);
            RemovePhotoCommand = new RelayCommand(RemovePhoto);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
        }

        public ObservableCollection<NhanVienYTe> StaffList
        {
            get => _staffList;
            set => SetProperty(ref _staffList, value);
        }

        public NhanVienYTe? SelectedStaff
        {
            get => _selectedStaff;
            set => SetProperty(ref _selectedStaff, value);
        }

        public ObservableCollection<CoSoTiepNhan> FacilityList
        {
            get => _facilityList;
            set => SetProperty(ref _facilityList, value);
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

        public string SelectedFilterFacility
        {
            get => _selectedFilterFacility;
            set
            {
                if (SetProperty(ref _selectedFilterFacility, value))
                    _ = SearchAsync();
            }
        }

        public List<string> ChucVuOptions { get; }

        public NhanVienYTe EditingStaff
        {
            get => _editingStaff;
            set => SetProperty(ref _editingStaff, value);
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
        public ICommand UploadPhotoCommand { get; }
        public ICommand RemovePhotoCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var staff = await _nhanVienService.GetAllAsync();
                StaffList = new ObservableCollection<NhanVienYTe>(staff);

                var facilities = await _coSoService.GetAllAsync();
                FacilityList = new ObservableCollection<CoSoTiepNhan>(facilities);
            }, "Đang tải danh sách nhân viên y tế...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var maCoSo = SelectedFilterFacility == "Tất cả" ? null : SelectedFilterFacility;
                var list = await _nhanVienService.SearchAsync(SearchKeyword, maCoSo);
                StaffList = new ObservableCollection<NhanVienYTe>(list);
            }, "Đang tìm kiếm...");
        }

        private void OpenAddNewDialog()
        {
            EditingStaff = new NhanVienYTe
            {
                MaNhanVien = GenerateNextStaffCode(),
                ChucVu = ChucVuOptions[1],
                MaCoSo = FacilityList.Count > 0 ? FacilityList[0].MaCoSo : null,
                HinhAnh = null
            };
            IsEditMode = false;
            DialogTitle = "Thêm Nhân Viên Y Tế Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is NhanVienYTe row) SelectedStaff = row;
            if (SelectedStaff == null) return;

            EditingStaff = new NhanVienYTe
            {
                MaNhanVien = SelectedStaff.MaNhanVien,
                HoTen = SelectedStaff.HoTen,
                ChucVu = SelectedStaff.ChucVu,
                MaCoSo = SelectedStaff.MaCoSo,
                Email = SelectedStaff.Email,
                SDT = SelectedStaff.SDT,
                TenCoSo = SelectedStaff.TenCoSo,
                HinhAnh = SelectedStaff.HinhAnh != null ? (byte[])SelectedStaff.HinhAnh.Clone() : null
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật: {SelectedStaff.HoTen}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void UploadPhoto()
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Chọn ảnh nhân viên y tế",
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
                    EditingStaff.HinhAnh = bytes;
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Không thể đọc tệp hình ảnh: " + ex.Message, "Lỗi", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private void RemovePhoto()
        {
            EditingStaff.HinhAnh = null;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _nhanVienService.SaveAsync(EditingStaff, IsEditMode);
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
            if (param is NhanVienYTe row) SelectedStaff = row;
            if (SelectedStaff == null) return;

            var staffName = SelectedStaff.HoTen;
            var staffCode = SelectedStaff.MaNhanVien;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhân viên \"{staffName}\" ({staffCode}) khỏi hệ thống?",
                "Xác nhận xóa",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _nhanVienService.DeleteAsync(staffCode, staffName);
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

        private string GenerateNextStaffCode()
        {
            if (StaffList == null || StaffList.Count == 0)
                return "NV01";

            var maxNum = 0;
            foreach (var s in StaffList)
            {
                if (s.MaNhanVien.StartsWith("NV") && int.TryParse(s.MaNhanVien.Substring(2), out var num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }

            return $"NV{(maxNum + 1):D2}";
        }
    }
}
