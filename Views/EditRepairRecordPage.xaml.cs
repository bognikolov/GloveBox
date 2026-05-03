using GloveBox.ViewModels;

namespace GloveBox.Views
{
    [QueryProperty(nameof(RecordId), "RecordId")]
    public partial class EditRepairRecordPage : ContentPage
    {
        private readonly EditRepairRecordViewModel _viewModel;

        public int RecordId
        {
            set
            {
                _viewModel.RecordId = value;
                _viewModel.LoadCommand.Execute(null);
            }
        }

        public EditRepairRecordPage(EditRepairRecordViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }
    }
}
