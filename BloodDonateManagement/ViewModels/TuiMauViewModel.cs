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
    public class TuiMauViewModel : BaseViewModel
    {
        private readonly TuiMauService _tuiMauService;
        private readonly DangKyHienService _dangKyService;

        private int _selectedTabIndex = 0;

        // --- TAB 1: KHO TÚI MÁU ---
        private ObservableCollection<TuiMau> _bloodBags = new();
        private TuiMau? _selectedBloodBag;
        private ObservableCollection<DangKyHien> _eligibleRegistrations = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterBloodGroup = "Tất cả";
        private string _selectedFilterRh = "Tất cả";
        private string _selectedFilterStatus = "Tất cả";
        private bool _filterExpiringSoonOnly;
        private DateTime? _filterFromDate;
        private DateTime? _filterToDate;

        // Dialog edit state
        private TuiMau _editingBloodBag = new();
        private bool _isDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;
        private string _selectedScreeningSummary = string.Empty;
        private bool _isInternalUpdating;

        // Action Modal (Xuất sử dụng / Tiêu hủy)
        private bool _isActionDialogOpen;
        private string _actionDialogTitle = string.Empty;
        private string _actionType = string.Empty; // "USE" or "DISPOSE"
        private string _actionReason = string.Empty;
        private string _actionNotes = string.Empty;
        private TuiMau? _targetBloodBag;

        // --- TAB 2: NHẬT KÝ BIẾN ĐỘNG (LOGS) ---
        private ObservableCollection<NhatKyKhoMau> _inventoryLogs = new();
        private string _logSearchKeyword = string.Empty;
        private string _selectedFilterLogType = "Tất cả";
        private DateTime? _logFilterFromDate;
        private DateTime? _logFilterToDate;

        public event Action<TuiMau>? CertificateCreationRequested;

        public TuiMauViewModel(TuiMauService? tuiMauService = null, DangKyHienService? dangKyService = null)
        {
            _tuiMauService = tuiMauService ?? new TuiMauService();
            _dangKyService = dangKyService ?? new DangKyHienService();
            Title = "Quản lý Kho Lưu trữ & Nhật ký Máu";

            BloodGroupOptions = new List<string> { "A", "B", "AB", "O" };
            FilterBloodGroupOptions = new List<string> { "Tất cả", "A", "B", "AB", "O" };
            RhOptions = new List<string> { "+", "-" };
            FilterRhOptions = new List<string> { "Tất cả", "+", "-" };

            BloodTypeOptions = new List<string>
            {
                "Máu toàn phần",
                "Khối hồng cầu",
                "Hồng cầu lắng",
                "Huyết tương tươi đông lạnh",
                "Khối tiểu cầu",
                "Tủa lạnh yếu tố VIII"
            };

            VolumeOptions = new List<int> { 250, 350, 450 };

            StatusOptions = new List<string>
            {
                "Đang lưu trữ",
                "Đã sử dụng",
                "Hết hạn",
                "Đã hủy"
            };

            FilterStatusOptions = new List<string>
            {
                "Tất cả",
                "Đang lưu trữ",
                "Đã sử dụng",
                "Hết hạn",
                "Đã hủy"
            };

            FilterLogTypeOptions = new List<string>
            {
                "Tất cả",
                "Nhập kho",
                "Xuất sử dụng",
                "Quá hạn",
                "Tiêu hủy",
                "Cảnh báo cận hạn"
            };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            ResetFilterCommand = new AsyncRelayCommand(ResetFilterAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as TuiMau ?? SelectedBloodBag) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as TuiMau ?? SelectedBloodBag) != null && !IsLoading);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
            IssueCertificateCommand = new RelayCommand(IssueCertificate, p => (p as TuiMau ?? SelectedBloodBag) != null);

            // Log & Action Commands
            SearchLogsCommand = new AsyncRelayCommand(SearchLogsAsync, () => !IsLoading);
            ResetLogFilterCommand = new AsyncRelayCommand(ResetLogFilterAsync, () => !IsLoading);
            OpenUseDialogCommand = new RelayCommand(OpenUseDialog, p =>
            {
                var b = p as TuiMau ?? SelectedBloodBag;
                return b != null && b.CanUse;
            });
            OpenDisposeDialogCommand = new RelayCommand(OpenDisposeDialog, p =>
            {
                var b = p as TuiMau ?? SelectedBloodBag;
                return b != null && b.CanDispose;
            });
            ConfirmActionCommand = new AsyncRelayCommand(ConfirmActionAsync, () => !IsLoading);
            CloseActionDialogCommand = new RelayCommand(() => IsActionDialogOpen = false);
            AutoSyncStatusCommand = new AsyncRelayCommand(ExecuteAutoSyncStatusAsync, () => !IsLoading);
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set => SetProperty(ref _selectedTabIndex, value);
        }

        public ObservableCollection<TuiMau> BloodBags
        {
            get => _bloodBags;
            set => SetProperty(ref _bloodBags, value);
        }

        public TuiMau? SelectedBloodBag
        {
            get => _selectedBloodBag;
            set => SetProperty(ref _selectedBloodBag, value);
        }

        public ObservableCollection<DangKyHien> EligibleRegistrations
        {
            get => _eligibleRegistrations;
            set => SetProperty(ref _eligibleRegistrations, value);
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

        public string SelectedFilterBloodGroup
        {
            get => _selectedFilterBloodGroup;
            set
            {
                if (SetProperty(ref _selectedFilterBloodGroup, value) && !_isResettingFilters)
                    _ = SearchAsync();
            }
        }

        public string SelectedFilterRh
        {
            get => _selectedFilterRh;
            set
            {
                if (SetProperty(ref _selectedFilterRh, value) && !_isResettingFilters)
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

        public bool FilterExpiringSoonOnly
        {
            get => _filterExpiringSoonOnly;
            set
            {
                if (SetProperty(ref _filterExpiringSoonOnly, value) && !_isResettingFilters)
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

        public List<string> BloodGroupOptions { get; }
        public List<string> FilterBloodGroupOptions { get; }
        public List<string> RhOptions { get; }
        public List<string> FilterRhOptions { get; }
        public List<string> BloodTypeOptions { get; }
        public List<int> VolumeOptions { get; }
        public List<string> StatusOptions { get; }
        public List<string> FilterStatusOptions { get; }
        public List<string> FilterLogTypeOptions { get; }

        public TuiMau EditingBloodBag
        {
            get => _editingBloodBag;
            set
            {
                if (!ReferenceEquals(_editingBloodBag, value))
                {
                    if (_editingBloodBag != null)
                        _editingBloodBag.PropertyChanged -= OnEditingBloodBagPropertyChanged;

                    _editingBloodBag = value;

                    if (_editingBloodBag != null)
                        _editingBloodBag.PropertyChanged += OnEditingBloodBagPropertyChanged;

                    OnPropertyChanged();
                }
            }
        }

        public string SelectedScreeningSummary
        {
            get => _selectedScreeningSummary;
            set => SetProperty(ref _selectedScreeningSummary, value);
        }

        private void OnEditingBloodBagPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (_isInternalUpdating || _editingBloodBag == null) return;

            try
            {
                _isInternalUpdating = true;

                if (e.PropertyName == nameof(TuiMau.MaDangKy))
                {
                    ApplyRegistrationAndScreeningInfo(_editingBloodBag.MaDangKy);
                }
                else if (e.PropertyName == nameof(TuiMau.TheLoaiMau) || e.PropertyName == nameof(TuiMau.NgayLay))
                {
                    _editingBloodBag.HanSuDung = TuiMau.ComputeExpiryDate(_editingBloodBag.TheLoaiMau, _editingBloodBag.NgayLay);
                    _editingBloodBag.RawTrangThai = TuiMau.ComputeAutoStatus(_editingBloodBag.HanSuDung, _editingBloodBag.RawTrangThai);
                }
                else if (e.PropertyName == nameof(TuiMau.HanSuDung))
                {
                    _editingBloodBag.RawTrangThai = TuiMau.ComputeAutoStatus(_editingBloodBag.HanSuDung, _editingBloodBag.RawTrangThai);
                }
            }
            finally
            {
                _isInternalUpdating = false;
            }
        }

        private void ApplyRegistrationAndScreeningInfo(int? maDangKy)
        {
            if (!maDangKy.HasValue)
            {
                SelectedScreeningSummary = "Chưa chọn hồ sơ khám sàng lọc.";
                return;
            }

            var reg = EligibleRegistrations.FirstOrDefault(r => r.MaDangKy == maDangKy.Value);
            if (reg != null)
            {
                if (!string.IsNullOrWhiteSpace(reg.NhomMauNguoiHien))
                    _editingBloodBag.NhomMau = reg.NhomMauNguoiHien;

                if (!string.IsNullOrWhiteSpace(reg.RhFactorNguoiHien))
                    _editingBloodBag.RhFactor = reg.RhFactorNguoiHien;

                if (reg.SoLuongMauHien.HasValue && reg.SoLuongMauHien.Value > 0)
                    _editingBloodBag.TheTich = reg.SoLuongMauHien.Value;

                _editingBloodBag.HoTenNguoiHien = reg.HoTenNguoiHien;
                _editingBloodBag.TenDot = reg.TenDot;
                SelectedScreeningSummary = reg.ScreeningSummaryDisplay;
            }
            else
            {
                SelectedScreeningSummary = $"Hồ sơ ĐK#{maDangKy.Value} (Đã qua khám sàng lọc)";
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

        // --- Action Dialog State ---
        public bool IsActionDialogOpen
        {
            get => _isActionDialogOpen;
            set => SetProperty(ref _isActionDialogOpen, value);
        }

        public string ActionDialogTitle
        {
            get => _actionDialogTitle;
            set => SetProperty(ref _actionDialogTitle, value);
        }

        public string ActionReason
        {
            get => _actionReason;
            set => SetProperty(ref _actionReason, value);
        }

        public string ActionNotes
        {
            get => _actionNotes;
            set => SetProperty(ref _actionNotes, value);
        }

        // --- TAB 2 LOGS STATE ---
        public ObservableCollection<NhatKyKhoMau> InventoryLogs
        {
            get => _inventoryLogs;
            set => SetProperty(ref _inventoryLogs, value);
        }

        public string LogSearchKeyword
        {
            get => _logSearchKeyword;
            set
            {
                if (SetProperty(ref _logSearchKeyword, value) && !_isResettingFilters)
                    DebounceRunAsync(SearchLogsAsync);
            }
        }

        public string SelectedFilterLogType
        {
            get => _selectedFilterLogType;
            set
            {
                if (SetProperty(ref _selectedFilterLogType, value) && !_isResettingFilters)
                    _ = SearchLogsAsync();
            }
        }

        public DateTime? LogFilterFromDate
        {
            get => _logFilterFromDate;
            set
            {
                if (SetProperty(ref _logFilterFromDate, value) && !_isResettingFilters)
                    _ = SearchLogsAsync();
            }
        }

        public DateTime? LogFilterToDate
        {
            get => _logFilterToDate;
            set
            {
                if (SetProperty(ref _logFilterToDate, value) && !_isResettingFilters)
                    _ = SearchLogsAsync();
            }
        }

        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ResetFilterCommand { get; }
        public ICommand AddNewCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }
        public ICommand IssueCertificateCommand { get; }

        public ICommand SearchLogsCommand { get; }
        public ICommand ResetLogFilterCommand { get; }
        public ICommand OpenUseDialogCommand { get; }
        public ICommand OpenDisposeDialogCommand { get; }
        public ICommand ConfirmActionCommand { get; }
        public ICommand CloseActionDialogCommand { get; }
        public ICommand AutoSyncStatusCommand { get; }

        private async Task ExecuteAutoSyncStatusAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var updatedCount = await _tuiMauService.AutoSyncExpiredBloodBagsAsync();
                await LoadDataAsync();
                var msg = updatedCount > 0
                    ? $"Đã tự động chuyển trạng thái {updatedCount} túi máu quá hạn sang 'Hết hạn' và ghi nhận vào nhật ký kho."
                    : "Tất cả túi máu trong kho đã được đồng bộ trạng thái chính xác theo hạn sử dụng.";
                StatusMessage = msg;
                System.Windows.MessageBox.Show(msg, "Đồng bộ trạng thái túi máu", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }, "Đang quét hạn sử dụng và tự chuyển trạng thái túi máu...");
        }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _tuiMauService.GetAllAsync();
                BloodBags = new ObservableCollection<TuiMau>(list);

                var eligible = await _dangKyService.GetEligibleForDonationAsync();
                EligibleRegistrations = new ObservableCollection<DangKyHien>(eligible);

                var logs = await _tuiMauService.GetAllLogsAsync();
                InventoryLogs = new ObservableCollection<NhatKyKhoMau>(logs);
            }, "Đang tải dữ liệu kho máu & nhật ký...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var blood = SelectedFilterBloodGroup == "Tất cả" ? null : SelectedFilterBloodGroup;
                var rh = SelectedFilterRh == "Tất cả" ? null : SelectedFilterRh;
                var status = SelectedFilterStatus == "Tất cả" ? null : SelectedFilterStatus;
                bool? expiring = FilterExpiringSoonOnly ? true : null;

                var list = await _tuiMauService.SearchAndFilterAsync(SearchKeyword, blood, rh, status, FilterFromDate, FilterToDate, expiring);
                BloodBags = new ObservableCollection<TuiMau>(list);
            }, "Đang tìm kiếm kho máu...");
        }

        private async Task ResetFilterAsync()
        {
            try
            {
                _isResettingFilters = true;
                SearchKeyword = string.Empty;
                SelectedFilterBloodGroup = "Tất cả";
                SelectedFilterRh = "Tất cả";
                SelectedFilterStatus = "Tất cả";
                FilterExpiringSoonOnly = false;
                FilterFromDate = null;
                FilterToDate = null;
            }
            finally
            {
                _isResettingFilters = false;
            }
            await LoadDataAsync();
        }

        public async Task SearchLogsAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var logType = SelectedFilterLogType == "Tất cả" ? null : SelectedFilterLogType;
                var logs = await _tuiMauService.SearchLogsAsync(LogSearchKeyword, logType, LogFilterFromDate, LogFilterToDate);
                InventoryLogs = new ObservableCollection<NhatKyKhoMau>(logs);
            }, "Đang tra cứu nhật ký...");
        }

        private async Task ResetLogFilterAsync()
        {
            LogSearchKeyword = string.Empty;
            SelectedFilterLogType = "Tất cả";
            LogFilterFromDate = null;
            LogFilterToDate = null;
            var logs = await _tuiMauService.GetAllLogsAsync();
            InventoryLogs = new ObservableCollection<NhatKyKhoMau>(logs);
        }

        public void OpenForSpecificRegistration(DangKyHien registration)
        {
            if (EligibleRegistrations.All(r => r.MaDangKy != registration.MaDangKy))
            {
                EligibleRegistrations.Insert(0, registration);
            }

            var takeDate = DateTime.Today;
            var defaultType = "Máu toàn phần";
            var expiryDate = TuiMau.ComputeExpiryDate(defaultType, takeDate);

            EditingBloodBag = new TuiMau
            {
                MaTui = GenerateNextBagCode(),
                MaDangKy = registration.MaDangKy,
                NhomMau = !string.IsNullOrEmpty(registration.NhomMauNguoiHien) ? registration.NhomMauNguoiHien : "O",
                RhFactor = !string.IsNullOrEmpty(registration.RhFactorNguoiHien) ? registration.RhFactorNguoiHien : "+",
                TheLoaiMau = defaultType,
                TheTich = registration.SoLuongMauHien ?? 350,
                NgayLay = takeDate,
                HanSuDung = expiryDate,
                TrangThai = TuiMau.ComputeAutoStatus(expiryDate, "Đang lưu trữ"),
                HoTenNguoiHien = registration.HoTenNguoiHien,
                TenDot = registration.TenDot
            };
            SelectedScreeningSummary = registration.ScreeningSummaryDisplay;
            IsEditMode = false;
            DialogTitle = $"Tạo Túi Máu (Theo Khám Sàng Lọc): {registration.HoTenNguoiHien}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenAddNewDialog()
        {
            var takeDate = DateTime.Today;
            var defaultType = "Máu toàn phần";
            var expiryDate = TuiMau.ComputeExpiryDate(defaultType, takeDate);
            var firstReg = EligibleRegistrations.Count > 0 ? EligibleRegistrations[0] : null;

            EditingBloodBag = new TuiMau
            {
                MaTui = GenerateNextBagCode(),
                MaDangKy = firstReg?.MaDangKy,
                NhomMau = !string.IsNullOrEmpty(firstReg?.NhomMauNguoiHien) ? firstReg!.NhomMauNguoiHien : "O",
                RhFactor = !string.IsNullOrEmpty(firstReg?.RhFactorNguoiHien) ? firstReg!.RhFactorNguoiHien : "+",
                TheLoaiMau = defaultType,
                TheTich = firstReg?.SoLuongMauHien ?? 350,
                NgayLay = takeDate,
                HanSuDung = expiryDate,
                TrangThai = TuiMau.ComputeAutoStatus(expiryDate, "Đang lưu trữ"),
                HoTenNguoiHien = firstReg?.HoTenNguoiHien,
                TenDot = firstReg?.TenDot
            };
            SelectedScreeningSummary = firstReg != null
                ? firstReg.ScreeningSummaryDisplay
                : "Hiện chưa có hồ sơ nào có kết quả Khám sàng lọc 'Đủ điều kiện' chờ lấy máu.";
            IsEditMode = false;
            DialogTitle = "Tiếp Nhận Túi Máu Mới (Theo Khám Sàng Lọc)";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is TuiMau row) SelectedBloodBag = row;
            if (SelectedBloodBag == null) return;

            if (SelectedBloodBag.MaDangKy.HasValue && EligibleRegistrations.All(r => r.MaDangKy != SelectedBloodBag.MaDangKy.Value))
            {
                EligibleRegistrations.Insert(0, new DangKyHien
                {
                    MaDangKy = SelectedBloodBag.MaDangKy.Value,
                    HoTenNguoiHien = SelectedBloodBag.HoTenNguoiHien,
                    NhomMauNguoiHien = SelectedBloodBag.NhomMau,
                    RhFactorNguoiHien = SelectedBloodBag.RhFactor,
                    TenDot = SelectedBloodBag.TenDot,
                    KetLuanKham = "Đủ điều kiện",
                    TrangThai = "Đã hiến"
                });
            }

            EditingBloodBag = new TuiMau
            {
                MaTui = SelectedBloodBag.MaTui,
                MaDangKy = SelectedBloodBag.MaDangKy,
                NhomMau = SelectedBloodBag.NhomMau,
                RhFactor = SelectedBloodBag.RhFactor,
                TheLoaiMau = SelectedBloodBag.TheLoaiMau,
                TheTich = SelectedBloodBag.TheTich,
                NgayLay = SelectedBloodBag.NgayLay,
                HanSuDung = SelectedBloodBag.HanSuDung,
                RawTrangThai = SelectedBloodBag.TrangThai,
                HoTenNguoiHien = SelectedBloodBag.HoTenNguoiHien,
                TenDot = SelectedBloodBag.TenDot
            };
            ApplyRegistrationAndScreeningInfo(SelectedBloodBag.MaDangKy);
            IsEditMode = true;
            DialogTitle = $"Cập nhật Túi Máu: {SelectedBloodBag.MaTui}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenUseDialog(object? param = null)
        {
            if (param is TuiMau row) SelectedBloodBag = row;
            if (SelectedBloodBag == null) return;
            _targetBloodBag = SelectedBloodBag;
            _actionType = "USE";
            ActionDialogTitle = $"Xuất Sử Dụng Túi Máu: {_targetBloodBag.MaTui}";
            ActionReason = "Cấp phát cho bệnh nhân phẫu thuật / cấp cứu";
            ActionNotes = $"Nhóm máu: {_targetBloodBag.NhomMauDayDu}, Thể tích: {_targetBloodBag.TheTich}ml";
            ErrorMessage = null;
            IsActionDialogOpen = true;
        }

        private void OpenDisposeDialog(object? param = null)
        {
            if (param is TuiMau row) SelectedBloodBag = row;
            if (SelectedBloodBag == null) return;
            _targetBloodBag = SelectedBloodBag;
            _actionType = "DISPOSE";
            ActionDialogTitle = $"Tiêu Hủy Túi Máu: {_targetBloodBag.MaTui}";
            ActionReason = _targetBloodBag.TrangThai == "Hết hạn" ? "Túi máu quá hạn sử dụng" : "Mẫu máu hỏng / xét nghiệm sàng lọc bất thường";
            ActionNotes = "Niêm phong và tiêu hủy chất thải y tế đặc biệt theo quy chuẩn";
            ErrorMessage = null;
            IsActionDialogOpen = true;
        }

        private async Task ConfirmActionAsync()
        {
            if (_targetBloodBag == null) return;

            await RunWithLoadingAsync(async () =>
            {
                bool success;
                string message;

                if (_actionType == "USE")
                {
                    (success, message) = await _tuiMauService.UseBloodBagAsync(_targetBloodBag.MaTui, ActionReason, ActionNotes);
                }
                else
                {
                    (success, message) = await _tuiMauService.DisposeBloodBagAsync(_targetBloodBag.MaTui, ActionReason, ActionNotes);
                }

                if (success)
                {
                    IsActionDialogOpen = false;
                    await LoadDataAsync();
                    StatusMessage = message;
                    System.Windows.MessageBox.Show(message, "Thành công", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                else
                {
                    ErrorMessage = message;
                }
            });
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                if (!IsEditMode)
                {
                    var (success, message) = await _tuiMauService.CreateBloodBagWithTransactionAsync(EditingBloodBag);
                    if (success)
                    {
                        var createdBagSnapshot = new TuiMau
                        {
                            MaTui = EditingBloodBag.MaTui,
                            MaDangKy = EditingBloodBag.MaDangKy,
                            HoTenNguoiHien = EditingBloodBag.HoTenNguoiHien,
                            TenDot = EditingBloodBag.TenDot
                        };

                        IsDialogOpen = false;
                        await LoadDataAsync();
                        StatusMessage = message;

                        var askCert = System.Windows.MessageBox.Show(
                            $"{message}\n\nBạn có muốn chuyển sang bước Cấp Giấy Chứng Nhận Hiến Máu cho người hiến ngay bây giờ không?",
                            "Tiếp Nhận Túi Máu Thành Công",
                            System.Windows.MessageBoxButton.YesNo,
                            System.Windows.MessageBoxImage.Question);

                        if (askCert == System.Windows.MessageBoxResult.Yes)
                        {
                            CertificateCreationRequested?.Invoke(createdBagSnapshot);
                        }
                    }
                    else
                    {
                        ErrorMessage = message;
                    }
                }
                else
                {
                    var (success, message) = await _tuiMauService.UpdateAsync(EditingBloodBag);
                    if (success)
                    {
                        IsDialogOpen = false;
                        await LoadDataAsync();
                        StatusMessage = message;
                    }
                    else
                    {
                        ErrorMessage = message;
                    }
                }
            });
        }

        private async Task DeleteAsync(object? param = null)
        {
            if (param is TuiMau row) SelectedBloodBag = row;
            if (SelectedBloodBag == null) return;

            var bagCode = SelectedBloodBag.MaTui;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa túi máu \"{bagCode}\" khỏi kho lưu trữ?",
                "Xác nhận xóa túi máu",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _tuiMauService.DeleteAsync(bagCode);
                if (success)
                {
                    await LoadDataAsync();
                    StatusMessage = message;
                }
                else
                {
                    ErrorMessage = message;
                    System.Windows.MessageBox.Show(message, "Không thể xóa", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
            });
        }

        private void IssueCertificate(object? param = null)
        {
            if (param is TuiMau row) SelectedBloodBag = row;
            if (SelectedBloodBag != null)
            {
                CertificateCreationRequested?.Invoke(SelectedBloodBag);
            }
        }

        private string GenerateNextBagCode()
        {
            var year = DateTime.Today.Year;
            var prefix = $"TM{year}-";

            var maxNum = 0;
            if (BloodBags != null)
            {
                foreach (var b in BloodBags)
                {
                    if (b.MaTui.StartsWith(prefix) && int.TryParse(b.MaTui.Substring(prefix.Length), out var num))
                    {
                        if (num > maxNum) maxNum = num;
                    }
                }
            }

            return $"{prefix}{(maxNum + 1):D3}";
        }
    }
}
