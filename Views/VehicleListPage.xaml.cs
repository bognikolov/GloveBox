using GloveBox.Models;
using GloveBox.ViewModels;

namespace GloveBox.Views
{
    public partial class VehicleListPage : ContentPage
    {
        private readonly VehicleListViewModel _viewModel;

        public VehicleListPage(VehicleListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.LoadVehiclesCommand.Execute(null);
        }

        private void OnVehicleTapped(object sender, TappedEventArgs e)
        {
            if (sender is Border border && border.BindingContext is Vehicle vehicle)
                _viewModel.NavigateToVehicleDetailCommand.Execute(vehicle);
        }
    }
}
