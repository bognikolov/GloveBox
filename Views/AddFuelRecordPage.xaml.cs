using GloveBox.ViewModels;

namespace GloveBox.Views
{
    [QueryProperty(nameof(VehicleId), "VehicleId")]
    public partial class AddFuelRecordPage : ContentPage
    {
        private readonly AddFuelRecordViewModel _viewModel;

        public int VehicleId
        {
            set => _viewModel.VehicleId = value;
        }

        public AddFuelRecordPage(AddFuelRecordViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }
    }
}
