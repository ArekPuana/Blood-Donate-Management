using System.Windows;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            _viewModel.LogoutRequested += OnLogoutRequested;
            Loaded += async (s, e) => await _viewModel.InitializeAsync();
        }

        private void OnLogoutRequested()
        {
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}
