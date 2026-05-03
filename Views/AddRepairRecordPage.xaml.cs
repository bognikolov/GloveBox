using GloveBox.ViewModels;

namespace GloveBox.Views
{
    [QueryProperty(nameof(VehicleId), "VehicleId")]
    public partial class AddRepairRecordPage : ContentPage
    {
        private readonly AddRepairRecordViewModel _viewModel;

        public int VehicleId
        {
            set => _viewModel.VehicleId = value;
        }

        public AddRepairRecordPage(AddRepairRecordViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }
    }
}
