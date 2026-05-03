using GloveBox.ViewModels;

namespace GloveBox.Views
{
    [QueryProperty(nameof(VehicleId), "VehicleId")]
    public partial class EditVehiclePage : ContentPage
    {
        private readonly EditVehicleViewModel _viewModel;

        public int VehicleId
        {
            set
            {
                _viewModel.VehicleId = value;
                _viewModel.LoadCommand.Execute(null);
            }
        }

        public EditVehiclePage(EditVehicleViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }
    }
}
