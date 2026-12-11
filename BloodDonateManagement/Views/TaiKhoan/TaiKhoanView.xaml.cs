using System.Windows.Controls;
using System.Windows.Input;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement.Views.TaiKhoan
{
    public partial class TaiKhoanView : UserControl
    {
        public TaiKhoanView()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is TaiKhoanViewModel vm && vm.EditCommand.CanExecute(null))
            {
                vm.EditCommand.Execute(null);
            }
        }
    }
}
