using System.Windows.Controls;
using System.Windows.Input;
using BloodDonateManagement.ViewModels;

namespace BloodDonateManagement.Views.TuiMau
{
    public partial class TuiMauView : UserControl
    {
        public TuiMauView()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is TuiMauViewModel vm && vm.EditCommand.CanExecute(null))
            {
                vm.EditCommand.Execute(null);
            }
        }
    }
}
