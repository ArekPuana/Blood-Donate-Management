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
    public class GiayChungNhanViewModel : BaseViewModel
    {
        private readonly GiayChungNhanService _giayService;
        private readonly NguoiHienMauService _nguoiHienService;
        private readonly DotHienMauService _dotHienService;
        private readonly DangKyHienService _dangKyService;

        private ObservableCollection<GiayChungNhan> _certificates = new();
        private GiayChungNhan? _selectedCertificate;
        private ObservableCollection<NguoiHienMau> _donorList = new();
        private ObservableCollection<DotHienMau> _campaignList = new();
        private ObservableCollection<DotHienMau> _filterCampaignList = new();
        private List<DangKyHien> _completedDonations = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterCampaign = "Tất cả";
        private DateTime? _filterFromDate;
        private DateTime? _filterToDate;

        // Dialog edit state
        private GiayChungNhan _editingCertificate = new();
        private bool _isDialogOpen;
        private bool _isPrintPreviewOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;

        public GiayChungNhanViewModel(
            GiayChungNhanService? giayService = null, 
            NguoiHienMauService? nguoiHienService = null, 
            DotHienMauService? dotHienService = null,
            DangKyHienService? dangKyService = null)
        {
            _giayService = giayService ?? new GiayChungNhanService();
            _nguoiHienService = nguoiHienService ?? new NguoiHienMauService();
            _dotHienService = dotHienService ?? new DotHienMauService();
            _dangKyService = dangKyService ?? new DangKyHienService();
            Title = "Giấy Chứng nhận Hiến máu Tình nguyện";

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            ResetFilterCommand = new AsyncRelayCommand(ResetFilterAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as GiayChungNhan ?? SelectedCertificate) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as GiayChungNhan ?? SelectedCertificate) != null && !IsLoading);
            PrintPreviewCommand = new RelayCommand(OpenPrintPreview, p => (p as GiayChungNhan ?? SelectedCertificate) != null);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
            ClosePrintPreviewCommand = new RelayCommand(() => IsPrintPreviewOpen = false);
        }

        public ObservableCollection<GiayChungNhan> Certificates
        {
            get => _certificates;
            set => SetProperty(ref _certificates, value);
        }

        public GiayChungNhan? SelectedCertificate
        {
            get => _selectedCertificate;
            set => SetProperty(ref _selectedCertificate, value);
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

        public ObservableCollection<DotHienMau> FilterCampaignList
        {
            get => _filterCampaignList;
            set => SetProperty(ref _filterCampaignList, value);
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

        public GiayChungNhan EditingCertificate
        {
            get => _editingCertificate;
            set
            {
                if (!ReferenceEquals(_editingCertificate, value))
                {
                    if (_editingCertificate != null)
                        _editingCertificate.PropertyChanged -= OnEditingCertificatePropertyChanged;

                    _editingCertificate = value;

                    if (_editingCertificate != null)
                        _editingCertificate.PropertyChanged += OnEditingCertificatePropertyChanged;

                    OnPropertyChanged();
                }
            }
        }

        private async void OnEditingCertificatePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GiayChungNhan.MaNguoiHien) && _editingCertificate != null && !string.IsNullOrEmpty(_editingCertificate.MaNguoiHien))
            {
                var donorId = _editingCertificate.MaNguoiHien;
                var count = await _giayService.GetDonationCountAsync(donorId);
                _editingCertificate.SoLanHien = count;
                if (!IsEditMode)
                {
                    _editingCertificate.GhiChu = $"Cấp giấy chứng nhận hiến máu lần thứ {count}";
                    var completedForDonor = _completedDonations.FirstOrDefault(d => d.MaNguoiHien == donorId);
                    if (completedForDonor != null && !string.IsNullOrEmpty(completedForDonor.MaDot))
                    {
                        _editingCertificate.MaDot = completedForDonor.MaDot;
                    }
                }
            }
        }

        public bool IsDialogOpen
        {
            get => _isDialogOpen;
            set => SetProperty(ref _isDialogOpen, value);
        }

        public bool IsPrintPreviewOpen
        {
            get => _isPrintPreviewOpen;
            set => SetProperty(ref _isPrintPreviewOpen, value);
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
        public ICommand PrintPreviewCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand CloseDialogCommand { get; }
        public ICommand ClosePrintPreviewCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var list = await _giayService.GetAllAsync();
                Certificates = new ObservableCollection<GiayChungNhan>(list);

                var donors = await _nguoiHienService.GetAllAsync();
                DonorList = new ObservableCollection<NguoiHienMau>(donors);

                var campaigns = await _dotHienService.GetAllAsync();
                CampaignList = new ObservableCollection<DotHienMau>(campaigns);

                var allRegs = await _dangKyService.GetAllAsync();
                _completedDonations = allRegs
                    .Where(r => string.Equals(r.TrangThai, "Đã hiến", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var filterCampaigns = new List<DotHienMau>
                {
                    new DotHienMau { MaDot = "Tất cả", TenDot = "Tất cả đợt hiến" }
                };
                filterCampaigns.AddRange(campaigns);
                FilterCampaignList = new ObservableCollection<DotHienMau>(filterCampaigns);
            }, "Đang tải danh sách giấy chứng nhận...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var maDot = (SelectedFilterCampaign == "Tất cả" || string.IsNullOrWhiteSpace(SelectedFilterCampaign)) ? null : SelectedFilterCampaign;
                var list = await _giayService.SearchAndFilterAsync(SearchKeyword, maDot, FilterFromDate, FilterToDate);
                Certificates = new ObservableCollection<GiayChungNhan>(list);
            }, "Đang tìm kiếm...");
        }

        private async Task ResetFilterAsync()
        {
            try
            {
                _isResettingFilters = true;
                SearchKeyword = string.Empty;
                SelectedFilterCampaign = "Tất cả";
                FilterFromDate = null;
                FilterToDate = null;
            }
            finally
            {
                _isResettingFilters = false;
            }
            await LoadDataAsync();
        }

        public async Task OpenForDonorAndCampaignAsync(string maNguoiHien, string maDot)
        {
            var donationCount = await _giayService.GetDonationCountAsync(maNguoiHien);

            EditingCertificate = new GiayChungNhan
            {
                MaNguoiHien = maNguoiHien,
                MaDot = maDot,
                NgayCap = DateTime.Today,
                SoLanHien = donationCount,
                GhiChu = $"Cấp giấy chứng nhận hiến máu lần thứ {donationCount}"
            };
            IsEditMode = false;
            DialogTitle = "Cấp Giấy Chứng Nhận Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private async void OpenAddNewDialog()
        {
            // Ưu tiên chọn hồ sơ đã hoàn tất khám sàng lọc và hiến máu ('Đã hiến') chưa được cấp GCN trong đợt đó
            var uncertifiedDonation = _completedDonations.FirstOrDefault(d =>
                !string.IsNullOrEmpty(d.MaNguoiHien) &&
                !string.IsNullOrEmpty(d.MaDot) &&
                !Certificates.Any(c => c.MaNguoiHien == d.MaNguoiHien && c.MaDot == d.MaDot))
                ?? _completedDonations.FirstOrDefault();

            var initialDonor = uncertifiedDonation?.MaNguoiHien ?? (DonorList.Count > 0 ? DonorList[0].MaNguoiHien : null);
            var initialCampaign = uncertifiedDonation?.MaDot ?? (CampaignList.Count > 0 ? CampaignList[0].MaDot : null);

            var donationCount = 1;
            if (!string.IsNullOrEmpty(initialDonor))
            {
                donationCount = await _giayService.GetDonationCountAsync(initialDonor);
            }

            EditingCertificate = new GiayChungNhan
            {
                MaNguoiHien = initialDonor,
                MaDot = initialCampaign,
                NgayCap = DateTime.Today,
                SoLanHien = donationCount,
                GhiChu = $"Cấp giấy chứng nhận hiến máu lần thứ {donationCount}"
            };
            IsEditMode = false;
            DialogTitle = "Cấp Giấy Chứng Nhận Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is GiayChungNhan row) SelectedCertificate = row;
            if (SelectedCertificate == null) return;

            EditingCertificate = new GiayChungNhan
            {
                MaGiay = SelectedCertificate.MaGiay,
                MaNguoiHien = SelectedCertificate.MaNguoiHien,
                MaDot = SelectedCertificate.MaDot,
                NgayCap = SelectedCertificate.NgayCap,
                SoLanHien = SelectedCertificate.SoLanHien,
                GhiChu = SelectedCertificate.GhiChu,
                HoTenNguoiHien = SelectedCertificate.HoTenNguoiHien,
                TenDot = SelectedCertificate.TenDot,
                TenCoSo = SelectedCertificate.TenCoSo
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật Giấy Chứng Nhận #{SelectedCertificate.MaGiay}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenPrintPreview(object? param = null)
        {
            if (param is GiayChungNhan row) SelectedCertificate = row;
            if (SelectedCertificate != null)
            {
                IsPrintPreviewOpen = true;
            }
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var (success, message, newId) = await _giayService.SaveAsync(EditingCertificate, IsEditMode);
                if (success)
                {
                    IsDialogOpen = false;
                    
                    // Reset filters so the newly created certificate is guaranteed to be visible
                    SearchKeyword = string.Empty;
                    SelectedFilterCampaign = "Tất cả";
                    FilterFromDate = null;
                    FilterToDate = null;
                    
                    await LoadDataAsync();
                    StatusMessage = message;

                    var targetId = IsEditMode ? EditingCertificate.MaGiay : newId;
                    SelectedCertificate = Certificates.FirstOrDefault(c => c.MaGiay == targetId) ?? (Certificates.Count > 0 ? Certificates[0] : null);

                    var askPreview = System.Windows.MessageBox.Show(
                        $"{message}\n\nBạn có muốn xem trước và in giấy chứng nhận ngay bây giờ không?",
                        "Cấp Giấy Chứng Nhận Thành Công",
                        System.Windows.MessageBoxButton.YesNo,
                        System.Windows.MessageBoxImage.Information);

                    if (askPreview == System.Windows.MessageBoxResult.Yes && SelectedCertificate != null)
                    {
                        IsPrintPreviewOpen = true;
                    }
                }
                else
                {
                    ErrorMessage = message;
                }
            });
        }

        private async Task DeleteAsync(object? param = null)
        {
            if (param is GiayChungNhan row) SelectedCertificate = row;
            if (SelectedCertificate == null) return;

            var certId = SelectedCertificate.MaGiay;
            var donorName = SelectedCertificate.HoTenNguoiHien ?? $"GCN#{certId}";

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa giấy chứng nhận của \"{donorName}\" khỏi hệ thống?",
                "Xác nhận xóa giấy chứng nhận",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _giayService.DeleteAsync(certId, donorName);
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
    }
}
