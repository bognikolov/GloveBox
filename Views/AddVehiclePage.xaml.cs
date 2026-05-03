using GloveBox.ViewModels;

namespace GloveBox.Views
{
    public partial class AddVehiclePage : ContentPage
    {
        public AddVehiclePage(AddVehicleViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
