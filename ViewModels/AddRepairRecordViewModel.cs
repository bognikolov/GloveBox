using GloveBox.Models;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class AddRepairRecordViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly ICameraService _cameraService;
        private readonly ISettingsService _settings;

        private int _vehicleId;
        public int VehicleId { get => _vehicleId; set => SetProperty(ref _vehicleId, value); }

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

        public string LabelTitle => _settings.Translate("RepairDetails");
        public string LabelDate => _settings.Translate("Date");
        public string LabelDescription => _settings.Translate("Description");
        public string LabelCost => _settings.Translate("Cost");
        public string LabelReceiptPhoto => _settings.Translate("ReceiptPhoto");
        public string LabelTakePhoto => _settings.Translate("TakePhoto");
        public string LabelPickPhoto => _settings.Translate("PickPhoto");
        public string LabelNoPhoto => _settings.Translate("NoPhoto");
        public string LabelSave => _settings.Translate("SaveRepairRecord");

        public ICommand TakePhotoCommand { get; }
        public ICommand PickPhotoCommand { get; }
        public ICommand SaveCommand { get; }

        public AddRepairRecordViewModel(IDatabaseService databaseService, ICameraService cameraService, ISettingsService settings)
        {
            _databaseService = databaseService;
            _cameraService = cameraService;
            _settings = settings;
            Title = settings.Translate("RepairDetails");
            TakePhotoCommand = new Command(async () => await TakePhotoAsync());
            PickPhotoCommand = new Command(async () => await PickPhotoAsync());
            SaveCommand = new Command(async () => await SaveAsync());
            settings.SettingsChanged += (s, e) =>
            {
                Title = settings.Translate("RepairDetails");
                OnPropertyChanged(nameof(LabelTitle)); OnPropertyChanged(nameof(LabelDate));
                OnPropertyChanged(nameof(LabelDescription)); OnPropertyChanged(nameof(LabelCost));
                OnPropertyChanged(nameof(LabelReceiptPhoto)); OnPropertyChanged(nameof(LabelTakePhoto));
                OnPropertyChanged(nameof(LabelNoPhoto)); OnPropertyChanged(nameof(LabelSave));
            };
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
                var record = new RepairRecord { VehicleId = VehicleId, Date = Date, Description = string.IsNullOrWhiteSpace(Description) ? string.Empty : Description.Trim(), Cost = cost, ReceiptImagePath = ReceiptImagePath };
                await _databaseService.AddRepairRecordAsync(record);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to save repair record: {ex.Message}"; }
            finally { IsBusy = false; }
        }
    }
}
