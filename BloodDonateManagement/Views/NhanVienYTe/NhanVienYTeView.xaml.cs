using System.Windows.Controls;
using System.Windows.Input;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement.Views.NhanVienYTe
{
    public partial class NhanVienYTeView : UserControl
    {
        public NhanVienYTeView()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is NhanVienYTeViewModel vm && vm.EditCommand.CanExecute(null))
            {
                vm.EditCommand.Execute(null);
            }
        }
    }
}
