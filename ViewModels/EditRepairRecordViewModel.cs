using GloveBox.Models;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class EditRepairRecordViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly ICameraService _cameraService;
        private readonly ISettingsService _settings;

        private int _recordId;
        public int RecordId { get => _recordId; set => SetProperty(ref _recordId, value); }

        private DateTime _date = DateTime.Now;
        public DateTime Date { get => _date; set => SetProperty(ref _date, value); }

        private string _description = string.Empty;
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        private string _cost = string.Empty;
        public string Cost { get => _cost; set => SetProperty(ref _cost, value); }

        private string? _receiptImagePath;
        public string? ReceiptImagePath
        {
            get => _receiptImagePath;
            set { SetProperty(ref _receiptImagePath, value); OnPropertyChanged(nameof(HasReceiptImage)); }
        }
        public bool HasReceiptImage => !string.IsNullOrEmpty(_receiptImagePath);

        private string _errorMessage = string.Empty;
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }

        private bool _hasError;
        public bool HasError { get => _hasError; set => SetProperty(ref _hasError, value); }

        public string LabelTitle => _settings.Translate("EditRepairRecord");
        public string LabelDate => _settings.Translate("Date");
        public string LabelDescription => _settings.Translate("Description");
        public string LabelCost => _settings.Translate("Cost");
        public string LabelReceiptPhoto => _settings.Translate("ReceiptPhoto");
        public string LabelTakePhoto => _settings.Translate("TakePhoto");
        public string LabelPickPhoto => _settings.Translate("PickPhoto");
        public string LabelNoPhoto => _settings.Translate("NoPhoto");
        public string LabelSave => _settings.Translate("SaveChanges");
        public string LabelDelete => _settings.Translate("DeleteRecord");

        public ICommand LoadCommand { get; }
        public ICommand TakePhotoCommand { get; }
        public ICommand PickPhotoCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ViewPhotoCommand { get; }

        public EditRepairRecordViewModel(IDatabaseService databaseService, ICameraService cameraService, ISettingsService settings)
        {
            _databaseService = databaseService;
            _cameraService = cameraService;
            _settings = settings;
            Title = settings.Translate("EditRepairRecord");
            LoadCommand = new Command(async () => await LoadAsync());
            TakePhotoCommand = new Command(async () => await TakePhotoAsync());
            PickPhotoCommand = new Command(async () => await PickPhotoAsync());
            SaveCommand = new Command(async () => await SaveAsync());
            DeleteCommand = new Command(async () => await DeleteAsync());
            ViewPhotoCommand = new Command<string>(async (path) =>
            {
                if (string.IsNullOrEmpty(path)) return;
                await Shell.Current.GoToAsync($"PhotoViewerPage?ImagePath={Uri.EscapeDataString(path)}");
            });
            settings.SettingsChanged += (s, e) =>
            {
                Title = settings.Translate("EditRepairRecord");
                OnPropertyChanged(nameof(LabelTitle)); OnPropertyChanged(nameof(LabelDate));
                OnPropertyChanged(nameof(LabelDescription)); OnPropertyChanged(nameof(LabelCost));
                OnPropertyChanged(nameof(LabelReceiptPhoto)); OnPropertyChanged(nameof(LabelTakePhoto));
                OnPropertyChanged(nameof(LabelNoPhoto)); OnPropertyChanged(nameof(LabelSave));
                OnPropertyChanged(nameof(LabelDelete));
            };
        }

        private async Task LoadAsync()
        {
            var record = await _databaseService.GetRepairRecordByIdAsync(RecordId);
            if (record is null) return;
            Date = record.Date;
            Description = record.Description;
            Cost = record.Cost == 0 ? string.Empty : record.Cost.ToString();
            ReceiptImagePath = record.ReceiptImagePath;
        }

        private async Task TakePhotoAsync()
        {
            try
            {
                var path = await _cameraService.TakePhotoAsync();
                if (path is not null)
                    ReceiptImagePath = path;
                else
                {
                    HasError = true;
                    ErrorMessage = "Camera is not available or photo was cancelled.";
                }
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"Failed to take photo: {ex.Message}";
            }
        }

        private async Task PickPhotoAsync()
        {
            try
            {
                var path = await _cameraService.PickPhotoAsync();
                if (path is not null)
                    ReceiptImagePath = path;
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"Failed to pick photo: {ex.Message}";
            }
        }

        private async Task SaveAsync()
        {
            if (IsBusy) return;
            HasError = false; ErrorMessage = string.Empty;
            decimal cost = 0;
            if (!string.IsNullOrWhiteSpace(Cost) && (!decimal.TryParse(Cost, out cost) || cost < 0))
            { HasError = true; ErrorMessage = "Please enter a valid cost."; return; }
            IsBusy = true;
            try
            {
                var existing = await _databaseService.GetRepairRecordByIdAsync(RecordId);
                var record = new RepairRecord { Id = RecordId, VehicleId = existing!.VehicleId, Date = Date, Description = Description.Trim(), Cost = cost, ReceiptImagePath = ReceiptImagePath };
                await _databaseService.UpdateRepairRecordAsync(record);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to update repair record: {ex.Message}"; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(_settings.Translate("DeleteRecord"), _settings.Translate("DeleteRepairConfirm"), _settings.Translate("Delete"), _settings.Translate("Cancel"));
            if (!confirm) return;
            IsBusy = true;
            try { await _databaseService.DeleteRepairRecordAsync(RecordId); await Shell.Current.GoToAsync(".."); }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to delete record: {ex.Message}"; }
            finally { IsBusy = false; }
        }
    }
}
