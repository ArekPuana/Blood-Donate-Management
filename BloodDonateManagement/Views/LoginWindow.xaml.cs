using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;
        private bool _isSyncingPassword;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;

            // Load initial remembered password into PasswordBox
            if (!string.IsNullOrEmpty(_viewModel.MatKhau))
            {
                _isSyncingPassword = true;
                TxtPassword.Password = _viewModel.MatKhau;
                _isSyncingPassword = false;
            }

            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            _viewModel.OnLoginSuccess += OnLoginSuccess;
            _viewModel.CheckConnectionCommand.Execute(null);
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(LoginViewModel.IsPasswordVisible))
            {
                if (_viewModel.IsPasswordVisible)
                {
                    TxtPasswordPlain.Focus();
                    TxtPasswordPlain.CaretIndex = TxtPasswordPlain.Text.Length;
                }
                else
                {
                    _isSyncingPassword = true;
                    TxtPassword.Password = _viewModel.MatKhau ?? string.Empty;
                    _isSyncingPassword = false;
                    TxtPassword.Focus();
                }
            }
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_isSyncingPassword) return;
            if (DataContext is LoginViewModel vm)
            {
                _isSyncingPassword = true;
                vm.MatKhau = TxtPassword.Password;
                _isSyncingPassword = false;
            }
        }

        private void TxtPasswordPlain_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isSyncingPassword) return;
            if (DataContext is LoginViewModel vm)
            {
                _isSyncingPassword = true;
                if (TxtPassword.Password != vm.MatKhau)
                {
                    TxtPassword.Password = vm.MatKhau ?? string.Empty;
                }
                _isSyncingPassword = false;
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void OnLoginSuccess()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
