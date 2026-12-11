using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BloodDonateManagement.Data;
using BloodDonateManagement.Helpers;
using BloodDonateManagement.Services;
using BloodDonateManagement.Views;

namespace BloodDonateManagement
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Register global real-time filtering for all editable/searchable ComboBoxes
            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(ComboBoxSearchBehavior.OnAnyComboBoxLoaded));

            // Setup global exception handling
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            // Initialize Configuration & Logger
            DbConnectionFactory.InitializeConfiguration();
            AppLogger.Initialize("Logs");

            // Open Login Window as default startup
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            AppLogger.LogException(e.Exception, "UI Dispatcher Unhandled Exception");

            MessageBox.Show(
                "Đã xảy ra lỗi không mong muốn trong ứng dụng:\n" + e.Exception.Message + "\n\nChi tiết lỗi đã được ghi vào hệ thống nhật ký (Logs).",
                "Thông báo lỗi hệ thống",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                AppLogger.LogException(ex, "AppDomain Unhandled Exception");
            }
        }
    }
}
