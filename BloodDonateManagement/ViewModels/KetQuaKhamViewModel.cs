using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BloodDonateManagement.Models;
using BloodDonateManagement.Services;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.ViewModels
{
    public class KetQuaKhamViewModel : BaseViewModel
    {
        private readonly KhamService _khamService;
        private readonly DangKyHienService _dangKyService;
        private readonly NhanVienYTeService _nhanVienService;

        private ObservableCollection<KetQuaKham> _examResults = new();
        private KetQuaKham? _selectedResult;
        private ObservableCollection<DangKyHien> _eligibleRegistrations = new();
        private ObservableCollection<NhanVienYTe> _staffList = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterConclusion = "Tất cả";
        private string _selectedFilterStaff = "Tất cả";
        private DateTime? _filterFromDate;
        private DateTime? _filterToDate;

        // Dialog edit state
        private KetQuaKham _editingResult = new();
        private bool _isDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;

        public event Action<KetQuaKham>? DonationRequested;

        public KetQuaKhamViewModel(
            KhamService? khamService = null, 
            DangKyHienService? dangKyService = null, 
            NhanVienYTeService? nhanVienService = null)
        {
            _khamService = khamService ?? new KhamService();
            _dangKyService = dangKyService ?? new DangKyHienService();
            _nhanVienService = nhanVienService ?? new NhanVienYTeService();
            Title = "Khám Sàng lọc & Sức khỏe";

            ConclusionOptions = new List<string> { "Đủ điều kiện", "Không đủ điều kiện" };
            FilterConclusionOptions = new List<string> { "Tất cả", "Đủ điều kiện", "Không đủ điều kiện" };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            ResetFilterCommand = new AsyncRelayCommand(ResetFilterAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as KetQuaKham ?? SelectedResult) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as KetQuaKham ?? SelectedResult) != null && !IsLoading);
            GoToDonationCommand = new RelayCommand(GoToDonation, p =>
            {
                var r = p as KetQuaKham ?? SelectedResult;
                return r != null && r.IsEligibleForDonation;
            });
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
        }

        public ObservableCollection<KetQuaKham> ExamResults
        {
            get => _examResults;
            set => SetProperty(ref _examResults, value);
        }

        public KetQuaKham? SelectedResult
        {
            get => _selectedResult;
            set => SetProperty(ref _selectedResult, value);
        }

        public ObservableCollection<DangKyHien> EligibleRegistrations
        {
            get => _eligibleRegistrations;
            set => SetProperty(ref _eligibleRegistrations, value);
        }

        public ObservableCollection<NhanVienYTe> StaffList
        {
            get => _staffList;
            set => SetProperty(ref _staffList, value);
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

        public string SelectedFilterConclusion
        {
            get => _selectedFilterConclusion;
            set
            {
                if (SetProperty(ref _selectedFilterConclusion, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedFilterStaff
        {
            get => _selectedFilterStaff;
            set
            {
                if (SetProperty(ref _selectedFilterStaff, value) && !_isResettingFilters)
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

        public List<string> ConclusionOptions { get; }
        public List<string> FilterConclusionOptions { get; }

        public KetQuaKham EditingResult
        {
            get => _editingResult;
            set
            {
                if (!ReferenceEquals(_editingResult, value))
                {
                    if (_editingResult != null)
                        _editingResult.PropertyChanged -= OnEditingResultPropertyChanged;

                    _editingResult = value;

                    if (_editingResult != null)
                        _editingResult.PropertyChanged += OnEditingResultPropertyChanged;

                    OnPropertyChanged();
                }
            }
        }

        private void OnEditingResultPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(KetQuaKham.HuyetAp) ||
                e.PropertyName == nameof(KetQuaKham.NhipTim) ||
                e.PropertyName == nameof(KetQuaKham.HbLevel))
            {
                var (isEligible, _) = KetQuaKham.EvaluateClinicalStandards(_editingResult.HuyetAp, _editingResult.NhipTim, _editingResult.HbLevel);
                _editingResult.KetLuan = isEligible ? "Đủ điều kiện" : "Không đủ điều kiện";
            }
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
        public ICommand GoToDonationCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var results = await _khamService.GetAllAsync();
                ExamResults = new ObservableCollection<KetQuaKham>(results);

                var registrations = await _dangKyService.GetEligibleForScreeningAsync();
                EligibleRegistrations = new ObservableCollection<DangKyHien>(registrations);

                var staff = await _nhanVienService.GetAllAsync();
                StaffList = new ObservableCollection<NhanVienYTe>(staff);
            }, "Đang tải kết quả khám sàng lọc...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var conclusion = SelectedFilterConclusion == "Tất cả" ? null : SelectedFilterConclusion;
                var staffId = SelectedFilterStaff == "Tất cả" ? null : SelectedFilterStaff;

                var list = await _khamService.SearchAndFilterAsync(SearchKeyword, conclusion, staffId, FilterFromDate, FilterToDate);
                ExamResults = new ObservableCollection<KetQuaKham>(list);
            }, "Đang tìm kiếm...");
        }

        private async Task ResetFilterAsync()
        {
            try
            {
                _isResettingFilters = true;
                SearchKeyword = string.Empty;
                SelectedFilterConclusion = "Tất cả";
                SelectedFilterStaff = "Tất cả";
                FilterFromDate = null;
                FilterToDate = null;
            }
            finally
            {
                _isResettingFilters = false;
            }
            await LoadDataAsync();
        }

        public void OpenForSpecificRegistration(DangKyHien registration)
        {
            if (EligibleRegistrations.All(r => r.MaDangKy != registration.MaDangKy))
            {
                EligibleRegistrations.Insert(0, registration);
            }

            var currentUserStaffId = CurrentUserSession.Instance?.MaNhanVien;

            EditingResult = new KetQuaKham
            {
                MaDangKy = registration.MaDangKy,
                MaNhanVien = !string.IsNullOrEmpty(currentUserStaffId) ? currentUserStaffId : (StaffList.Count > 0 ? StaffList[0].MaNhanVien : null),
                HuyetAp = "120/80",
                NhipTim = 75,
                HbLevel = 13.5m,
                KetLuan = "Đủ điều kiện",
                NgayKham = DateTime.Now,
                HoTenNguoiHien = registration.HoTenNguoiHien,
                TenDot = registration.TenDot
            };
            IsEditMode = false;
            DialogTitle = $"Khám Sàng Lọc: {registration.HoTenNguoiHien}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenAddNewDialog()
        {
            var currentUserStaffId = CurrentUserSession.Instance?.MaNhanVien;

            EditingResult = new KetQuaKham
            {
                MaDangKy = EligibleRegistrations.Count > 0 ? EligibleRegistrations[0].MaDangKy : (int?)null,
                MaNhanVien = !string.IsNullOrEmpty(currentUserStaffId) ? currentUserStaffId : (StaffList.Count > 0 ? StaffList[0].MaNhanVien : null),
                HuyetAp = "120/80",
                NhipTim = 75,
                HbLevel = 13.0m,
                KetLuan = "Đủ điều kiện",
                NgayKham = DateTime.Now
            };
            IsEditMode = false;
            DialogTitle = "Nhập Kết Quả Khám Sàng Lọc";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is KetQuaKham row) SelectedResult = row;
            if (SelectedResult == null) return;

            if (SelectedResult.MaDangKy.HasValue && EligibleRegistrations.All(r => r.MaDangKy != SelectedResult.MaDangKy.Value))
            {
                EligibleRegistrations.Insert(0, new DangKyHien
                {
                    MaDangKy = SelectedResult.MaDangKy.Value,
                    HoTenNguoiHien = SelectedResult.HoTenNguoiHien,
                    TenDot = SelectedResult.TenDot,
                    TrangThai = SelectedResult.KetLuan
                });
            }

            EditingResult = new KetQuaKham
            {
                MaKetQua = SelectedResult.MaKetQua,
                MaDangKy = SelectedResult.MaDangKy,
                MaNhanVien = SelectedResult.MaNhanVien,
                HuyetAp = SelectedResult.HuyetAp,
                NhipTim = SelectedResult.NhipTim,
                HbLevel = SelectedResult.HbLevel,
                KetLuan = SelectedResult.KetLuan,
                NgayKham = SelectedResult.NgayKham,
                GhiChu = SelectedResult.GhiChu,
                HoTenNhanVien = SelectedResult.HoTenNhanVien,
                HoTenNguoiHien = SelectedResult.HoTenNguoiHien,
                TenDot = SelectedResult.TenDot
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật Kết Quả Khám #{SelectedResult.MaKetQua}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message, savedId) = await _khamService.SaveExamWithTransactionAsync(EditingResult, IsEditMode);
                if (success)
                {
                    var savedExamSnapshot = new KetQuaKham
                    {
                        MaKetQua = savedId,
                        MaDangKy = EditingResult.MaDangKy,
                        KetLuan = EditingResult.KetLuan,
                        HoTenNguoiHien = EditingResult.HoTenNguoiHien,
                        TenDot = EditingResult.TenDot
                    };

                    IsDialogOpen = false;
                    await LoadDataAsync();
                    StatusMessage = message;

                    if (string.Equals(savedExamSnapshot.KetLuan, "Đủ điều kiện", StringComparison.OrdinalIgnoreCase))
                    {
                        var askDonate = System.Windows.MessageBox.Show(
                            $"{message}\n\nBạn có muốn chuyển sang bước Lấy máu (Tiếp nhận túi máu vào kho) cho hồ sơ này ngay bây giờ không?",
                            "Khám Sàng Lọc Đủ Điều Kiện",
                            System.Windows.MessageBoxButton.YesNo,
                            System.Windows.MessageBoxImage.Question);

                        if (askDonate == System.Windows.MessageBoxResult.Yes)
                        {
                            DonationRequested?.Invoke(savedExamSnapshot);
                        }
                    }
                    else
                    {
                        System.Windows.MessageBox.Show(message, "Thông báo", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    }
                }
                else
                {
                    ErrorMessage = message;
                }
            });
        }

        private void GoToDonation(object? param = null)
        {
            if (param is KetQuaKham row) SelectedResult = row;
            if (SelectedResult != null && SelectedResult.IsEligibleForDonation)
            {
                DonationRequested?.Invoke(SelectedResult);
            }
        }

        private async Task DeleteAsync(object? param = null)
        {
            if (param is KetQuaKham row) SelectedResult = row;
            if (SelectedResult == null) return;

            var examId = SelectedResult.MaKetQua;
            var donorName = SelectedResult.HoTenNguoiHien ?? $"KQ#{examId}";

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa kết quả khám của \"{donorName}\" khỏi hệ thống?",
                "Xác nhận xóa kết quả khám",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _khamService.DeleteAsync(examId);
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
    }
}
