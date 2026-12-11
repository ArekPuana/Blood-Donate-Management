using System.Windows.Controls;
using System.Windows.Input;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement.Views.KetQuaKham
{
    public partial class KetQuaKhamView : UserControl
    {
        public KetQuaKhamView()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is KetQuaKhamViewModel vm && vm.EditCommand.CanExecute(null))
            {
                vm.EditCommand.Execute(null);
            }
        }
    }
}
