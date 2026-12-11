using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using BloodDonateManagement.Services;
using BloodDonateManagement.ViewModels.Common;

namespace BloodDonateManagement.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthenticationService _authService;
        private string _tenDangNhap = string.Empty;
        private string _matKhau = string.Empty;
        private bool _isPasswordVisible;
        private bool _rememberMe = true;
        private string _serverStatusText = "Sẵn sàng";

        public event Action? OnLoginSuccess;

        public LoginViewModel(AuthenticationService? authService = null)
        {
            _authService = authService ?? new AuthenticationService();
            Title = "Đăng nhập Hệ thống";

            LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync, () => !IsLoading);
            CheckConnectionCommand = new AsyncRelayCommand(ExecuteCheckConnectionAsync, () => !IsLoading);
            TogglePasswordVisibilityCommand = new RelayCommand(() => IsPasswordVisible = !IsPasswordVisible);

            LoadSavedCredentials();
        }

        public string TenDangNhap
        {
            get => _tenDangNhap;
            set => SetProperty(ref _tenDangNhap, value);
        }

        public string MatKhau
        {
            get => _matKhau;
            set => SetProperty(ref _matKhau, value);
        }

        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set => SetProperty(ref _isPasswordVisible, value);
        }

        public bool RememberMe
        {
            get => _rememberMe;
            set => SetProperty(ref _rememberMe, value);
        }

        public string ServerStatusText
        {
            get => _serverStatusText;
            set => SetProperty(ref _serverStatusText, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand CheckConnectionCommand { get; }
        public ICommand TogglePasswordVisibilityCommand { get; }

        private static string GetCredentialFilePath()
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BloodDonateManagement");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "remember_login.json");
        }

        private void LoadSavedCredentials()
        {
            try
            {
                var path = GetCredentialFilePath();
                if (!File.Exists(path)) return;

                var json = File.ReadAllText(path, Encoding.UTF8);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("RememberMe", out var remProp) && remProp.GetBoolean())
                {
                    RememberMe = true;
                    if (root.TryGetProperty("Username", out var uProp))
                        TenDangNhap = uProp.GetString() ?? string.Empty;

                    if (root.TryGetProperty("Token", out var pProp))
                    {
                        var encoded = pProp.GetString();
                        if (!string.IsNullOrEmpty(encoded))
                        {
                            MatKhau = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
                        }
                    }
                }
                else
                {
                    RememberMe = false;
                }
            }
            catch
            {
                // Ignore corrupted local preference file
            }
        }

        private void SaveOrClearCredentials()
        {
            try
            {
                var path = GetCredentialFilePath();
                if (RememberMe)
                {
                    var payload = new
                    {
                        RememberMe = true,
                        Username = TenDangNhap,
                        Token = Convert.ToBase64String(Encoding.UTF8.GetBytes(MatKhau ?? string.Empty))
                    };
                    File.WriteAllText(path, JsonSerializer.Serialize(payload), Encoding.UTF8);
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Non-fatal
            }
        }

        private async Task ExecuteLoginAsync()
        {
            ErrorMessage = null;
            await RunWithLoadingAsync(async () =>
            {
                var (success, message, user) = await _authService.LoginAsync(TenDangNhap, MatKhau);
                if (success)
                {
                    SaveOrClearCredentials();
                    OnLoginSuccess?.Invoke();
                }
                else
                {
                    ErrorMessage = message;
                }
            }, "Đang xác thực thông tin đăng nhập...");
        }

        private async Task ExecuteCheckConnectionAsync()
        {
            ServerStatusText = "Đang kiểm tra...";
            var isConnected = await Data.DbConnectionFactory.TestConnectionAsync();
            ServerStatusText = isConnected ? "Kết nối SQL Server thành công" : "Không thể kết nối SQL Server";
        }
    }
}
