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
    public class TaiKhoanViewModel : BaseViewModel
    {
        private readonly TaiKhoanService _taiKhoanService;
        private readonly NhanVienYTeService _nhanVienService;

        private ObservableCollection<TaiKhoan> _accounts = new();
        private TaiKhoan? _selectedAccount;
        private ObservableCollection<NhanVienYTe> _staffList = new();

        private string _searchKeyword = string.Empty;
        private string _selectedFilterRole = "Tất cả";
        private string _selectedFilterStatus = "Tất cả";

        // Dialog state
        private TaiKhoan _editingAccount = new();
        private string _plainPassword = string.Empty;
        private bool _isDialogOpen;
        private bool _isPasswordResetDialogOpen;
        private bool _isEditMode;
        private string _dialogTitle = string.Empty;
        private string _newResetPassword = string.Empty;

        public TaiKhoanViewModel(TaiKhoanService? taiKhoanService = null, NhanVienYTeService? nhanVienService = null)
        {
            _taiKhoanService = taiKhoanService ?? new TaiKhoanService();
            _nhanVienService = nhanVienService ?? new NhanVienYTeService();
            Title = "Quản lý Tài khoản & Phân quyền";

            RoleOptions = new List<string> { "Admin", "NhanVien" };
            FilterRoleOptions = new List<string> { "Tất cả", "Admin", "NhanVien" };
            FilterStatusOptions = new List<string> { "Tất cả", "Hoạt động", "Đã khóa" };

            RefreshCommand = new AsyncRelayCommand(LoadDataAsync, () => !IsLoading);
            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsLoading);
            AddNewCommand = new RelayCommand(OpenAddNewDialog);
            EditCommand = new RelayCommand(OpenEditDialog, p => (p as TaiKhoan ?? SelectedAccount) != null);
            ResetPasswordDialogCommand = new RelayCommand(OpenResetPasswordDialog, p => (p as TaiKhoan ?? SelectedAccount) != null);
            DeleteCommand = new AsyncRelayCommand(DeleteAsync, p => (p as TaiKhoan ?? SelectedAccount) != null && !IsLoading);
            SaveDialogCommand = new AsyncRelayCommand(SaveDialogAsync, () => !IsLoading);
            SaveResetPasswordCommand = new AsyncRelayCommand(SaveResetPasswordAsync, () => !IsLoading);
            CloseDialogCommand = new RelayCommand(() => IsDialogOpen = false);
            CloseResetPasswordDialogCommand = new RelayCommand(() => IsPasswordResetDialogOpen = false);
        }

        public ObservableCollection<TaiKhoan> Accounts
        {
            get => _accounts;
            set => SetProperty(ref _accounts, value);
        }

        public TaiKhoan? SelectedAccount
        {
            get => _selectedAccount;
            set => SetProperty(ref _selectedAccount, value);
        }

        public ObservableCollection<NhanVienYTe> StaffList
        {
            get => _staffList;
            set => SetProperty(ref _staffList, value);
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

        public string SelectedFilterRole
        {
            get => _selectedFilterRole;
            set
            {
                if (SetProperty(ref _selectedFilterRole, value))
                    _ = SearchAsync();
            }
        }

        public string SelectedFilterStatus
        {
            get => _selectedFilterStatus;
            set
            {
                if (SetProperty(ref _selectedFilterStatus, value))
                    _ = SearchAsync();
            }
        }

        public List<string> RoleOptions { get; }
        public List<string> FilterRoleOptions { get; }
        public List<string> FilterStatusOptions { get; }

        public TaiKhoan EditingAccount
        {
            get => _editingAccount;
            set => SetProperty(ref _editingAccount, value);
        }

        public string PlainPassword
        {
            get => _plainPassword;
            set => SetProperty(ref _plainPassword, value);
        }

        public string NewResetPassword
        {
            get => _newResetPassword;
            set => SetProperty(ref _newResetPassword, value);
        }

        public bool IsDialogOpen
        {
            get => _isDialogOpen;
            set => SetProperty(ref _isDialogOpen, value);
        }

        public bool IsPasswordResetDialogOpen
        {
            get => _isPasswordResetDialogOpen;
            set => SetProperty(ref _isPasswordResetDialogOpen, value);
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
        public ICommand ResetPasswordDialogCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveDialogCommand { get; }
        public ICommand SaveResetPasswordCommand { get; }
        public ICommand CloseDialogCommand { get; }
        public ICommand CloseResetPasswordDialogCommand { get; }

        public async Task LoadDataAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var accounts = await _taiKhoanService.GetAllAsync();
                Accounts = new ObservableCollection<TaiKhoan>(accounts);

                var staff = await _nhanVienService.GetAllAsync();
                StaffList = new ObservableCollection<NhanVienYTe>(staff);
            }, "Đang tải danh sách tài khoản...");
        }

        public async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var role = SelectedFilterRole == "Tất cả" ? null : SelectedFilterRole;
                bool? status = SelectedFilterStatus switch
                {
                    "Hoạt động" => true,
                    "Đã khóa" => false,
                    _ => null
                };

                var list = await _taiKhoanService.SearchAsync(SearchKeyword, role, status);
                Accounts = new ObservableCollection<TaiKhoan>(list);
            }, "Đang tìm kiếm...");
        }

        private void OpenAddNewDialog()
        {
            EditingAccount = new TaiKhoan
            {
                VaiTro = "NhanVien",
                TrangThai = true,
                MaNhanVien = StaffList.Count > 0 ? StaffList[0].MaNhanVien : null
            };
            PlainPassword = string.Empty;
            IsEditMode = false;
            DialogTitle = "Tạo Tài Khoản Mới";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenEditDialog(object? param = null)
        {
            if (param is TaiKhoan row) SelectedAccount = row;
            if (SelectedAccount == null) return;

            EditingAccount = new TaiKhoan
            {
                MaTaiKhoan = SelectedAccount.MaTaiKhoan,
                TenDangNhap = SelectedAccount.TenDangNhap,
                MaNhanVien = SelectedAccount.MaNhanVien,
                VaiTro = SelectedAccount.VaiTro,
                TrangThai = SelectedAccount.TrangThai,
                TenNhanVien = SelectedAccount.TenNhanVien
            };
            IsEditMode = true;
            DialogTitle = $"Cập nhật Tài khoản: {SelectedAccount.TenDangNhap}";
            ErrorMessage = null;
            IsDialogOpen = true;
        }

        private void OpenResetPasswordDialog(object? param = null)
        {
            if (param is TaiKhoan row) SelectedAccount = row;
            if (SelectedAccount == null) return;
            NewResetPassword = string.Empty;
            ErrorMessage = null;
            IsPasswordResetDialogOpen = true;
        }

        private async Task SaveDialogAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                if (!IsEditMode)
                {
                    var (success, message) = await _taiKhoanService.CreateAccountAsync(EditingAccount, PlainPassword);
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
                }
                else
                {
                    var (success, message) = await _taiKhoanService.UpdateAccountAsync(EditingAccount);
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
                }
            });
        }

        private async Task SaveResetPasswordAsync()
        {
            if (SelectedAccount == null) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _taiKhoanService.ResetPasswordAsync(
                    SelectedAccount.MaTaiKhoan, 
                    NewResetPassword, 
                    SelectedAccount.TenDangNhap);

                if (success)
                {
                    IsPasswordResetDialogOpen = false;
                    StatusMessage = message;
                    System.Windows.MessageBox.Show(message, "Thành công", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                else
                {
                    ErrorMessage = message;
                }
            });
        }

        private async Task DeleteAsync(object? param = null)
        {
            if (param is TaiKhoan row) SelectedAccount = row;
            if (SelectedAccount == null) return;

            var username = SelectedAccount.TenDangNhap;
            var accountId = SelectedAccount.MaTaiKhoan;

            var confirm = System.Windows.MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản \"{username}\" khỏi hệ thống?",
                "Xác nhận xóa tài khoản",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm != System.Windows.MessageBoxResult.Yes) return;

            await RunWithLoadingAsync(async () =>
            {
                var (success, message) = await _taiKhoanService.DeleteAccountAsync(accountId, username);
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
