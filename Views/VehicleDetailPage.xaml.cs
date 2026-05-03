using GloveBox.ViewModels;

namespace GloveBox.Views
{
    [QueryProperty(nameof(VehicleId), "VehicleId")]
    public partial class VehicleDetailPage : ContentPage
    {
        private readonly VehicleDetailViewModel _viewModel;

        public int VehicleId
        {
            set => _viewModel.VehicleId = value;
        }

        public VehicleDetailPage(VehicleDetailViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.LoadDataCommand.Execute(null);
        }

        private void OnEditFuelClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is FuelRecordDisplayItem item)
                _viewModel.NavigateToEditFuelRecordCommand.Execute(item);
        }

        private void OnEditRepairClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is RepairRecordDisplayItem item)
                _viewModel.NavigateToEditRepairRecordCommand.Execute(item);
        }

        private void OnViewFuelReceiptClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is FuelRecordDisplayItem item)
                _viewModel.ViewPhotoCommand.Execute(item.ReceiptImagePath);
        }

        private void OnViewRepairReceiptClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is RepairRecordDisplayItem item)
                _viewModel.ViewPhotoCommand.Execute(item.ReceiptImagePath);
        }
    }
}