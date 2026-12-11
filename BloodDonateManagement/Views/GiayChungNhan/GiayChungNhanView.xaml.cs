using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement.Views.GiayChungNhan
{
    public partial class GiayChungNhanView : UserControl
    {
        public GiayChungNhanView()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GiayChungNhanViewModel vm && vm.EditCommand.CanExecute(null))
            {
                vm.EditCommand.Execute(null);
            }
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(CertificatePrintArea, "GiayChungNhanHienMau");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi lệnh in: " + ex.Message, "Lỗi in ấn", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
