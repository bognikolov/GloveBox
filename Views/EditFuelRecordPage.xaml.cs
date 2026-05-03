using GloveBox.ViewModels;

namespace GloveBox.Views
{
    [QueryProperty(nameof(RecordId), "RecordId")]
    public partial class EditFuelRecordPage : ContentPage
    {
        private readonly EditFuelRecordViewModel _viewModel;

        public int RecordId
        {
            set
            {
                _viewModel.RecordId = value;
                _viewModel.LoadCommand.Execute(null);
            }
        }

        public EditFuelRecordPage(EditFuelRecordViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }
    }
}
