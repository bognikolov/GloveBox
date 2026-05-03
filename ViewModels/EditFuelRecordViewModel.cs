using GloveBox.Models;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class EditFuelRecordViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly ICameraService _cameraService;
        private readonly ISettingsService _settings;
        private bool _isCalculating;

        private int _recordId;
        public int RecordId { get => _recordId; set => SetProperty(ref _recordId, value); }

        private DateTime _date = DateTime.Now;
        public DateTime Date { get => _date; set => SetProperty(ref _date, value); }

        private string _odometer = string.Empty;
        public string Odometer { get => _odometer; set => SetProperty(ref _odometer, value); }

        private string _totalCost = string.Empty;
        public string TotalCost
        {
            get => _totalCost;
            set { if (SetProperty(ref _totalCost, value)) RecalculateMagicTriangle(nameof(TotalCost)); }
        }

        private string _liters = string.Empty;
        public string Liters
        {
            get => _liters;
            set { if (SetProperty(ref _liters, value)) RecalculateMagicTriangle(nameof(Liters)); }
        }

        private string _pricePerLiter = string.Empty;
        public string PricePerLiter
        {
            get => _pricePerLiter;
            set { if (SetProperty(ref _pricePerLiter, value)) RecalculateMagicTriangle(nameof(PricePerLiter)); }
        }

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

        public string LabelTitle => _settings.Translate("EditFuelRecord");
        public string LabelDate => _settings.Translate("Date");
        public string LabelOdometer => _settings.Translate("Odometer");
        public string LabelTotalCost => _settings.Translate("TotalCost");
        public string LabelLiters => _settings.Translate("Liters");
        public string LabelPrice => _settings.Translate("PricePerLiter");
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

        public EditFuelRecordViewModel(IDatabaseService databaseService, ICameraService cameraService, ISettingsService settings)
        {
            _databaseService = databaseService;
            _cameraService = cameraService;
            _settings = settings;
            Title = settings.Translate("EditFuelRecord");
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
                Title = settings.Translate("EditFuelRecord");
                OnPropertyChanged(nameof(LabelTitle)); OnPropertyChanged(nameof(LabelDate));
                OnPropertyChanged(nameof(LabelOdometer)); OnPropertyChanged(nameof(LabelTotalCost));
                OnPropertyChanged(nameof(LabelLiters)); OnPropertyChanged(nameof(LabelPrice));
                OnPropertyChanged(nameof(LabelReceiptPhoto)); OnPropertyChanged(nameof(LabelTakePhoto));
                OnPropertyChanged(nameof(LabelNoPhoto)); OnPropertyChanged(nameof(LabelSave));
                OnPropertyChanged(nameof(LabelDelete));
            };
        }

        private void RecalculateMagicTriangle(string changedField)
        {
            if (_isCalculating) return;
            _isCalculating = true;
            try
            {
                bool hasCost = double.TryParse(TotalCost, out double cost) && cost > 0;
                bool hasLiters = double.TryParse(Liters, out double liters) && liters > 0;
                bool hasPrice = double.TryParse(PricePerLiter, out double price) && price > 0;

                if (changedField != nameof(Liters) && hasCost && hasPrice)
                {
                    _liters = Math.Round(cost / price, 2).ToString();
                    OnPropertyChanged(nameof(Liters));
                }
                else if (changedField != nameof(PricePerLiter) && hasCost && hasLiters)
                {
                    _pricePerLiter = Math.Round(cost / liters, 2).ToString();
                    OnPropertyChanged(nameof(PricePerLiter));
                }
                else if (changedField != nameof(TotalCost) && hasLiters && hasPrice)
                {
                    _totalCost = Math.Round(liters * price, 2).ToString();
                    OnPropertyChanged(nameof(TotalCost));
                }
            }
            finally { _isCalculating = false; }
        }

        private async Task LoadAsync()
        {
            var record = await _databaseService.GetFuelRecordByIdAsync(RecordId);
            if (record is null) return;
            _isCalculating = true;
            Date = record.Date;
            Odometer = record.Odometer == 0 ? string.Empty : record.Odometer.ToString();
            _totalCost = record.TotalCost == 0 ? string.Empty : record.TotalCost.ToString();
            _liters = record.Liters == 0 ? string.Empty : record.Liters.ToString();
            _pricePerLiter = record.PricePerLiter == 0 ? string.Empty : record.PricePerLiter.ToString();
            ReceiptImagePath = record.ReceiptImagePath;
            OnPropertyChanged(nameof(TotalCost));
            OnPropertyChanged(nameof(Liters));
            OnPropertyChanged(nameof(PricePerLiter));
            _isCalculating = false;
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
            double odometer = 0, liters = 0, pricePerLiter = 0, totalCost = 0;
            if (!string.IsNullOrWhiteSpace(Odometer) && (!double.TryParse(Odometer, out odometer) || odometer < 0))
            { HasError = true; ErrorMessage = "Please enter a valid odometer reading."; return; }
            if (!string.IsNullOrWhiteSpace(Liters) && (!double.TryParse(Liters, out liters) || liters < 0))
            { HasError = true; ErrorMessage = "Please enter a valid amount of liters."; return; }
            if (!string.IsNullOrWhiteSpace(PricePerLiter) && (!double.TryParse(PricePerLiter, out pricePerLiter) || pricePerLiter < 0))
            { HasError = true; ErrorMessage = "Please enter a valid price per liter."; return; }
            if (!string.IsNullOrWhiteSpace(TotalCost) && (!double.TryParse(TotalCost, out totalCost) || totalCost < 0))
            { HasError = true; ErrorMessage = "Please enter a valid total cost."; return; }
            IsBusy = true;
            try
            {
                var existing = await _databaseService.GetFuelRecordByIdAsync(RecordId);
                var record = new FuelRecord
                {
                    Id = RecordId, VehicleId = existing!.VehicleId, Date = Date,
                    Odometer = odometer, Liters = liters, PricePerLiter = pricePerLiter,
                    TotalCost = totalCost, ReceiptImagePath = ReceiptImagePath
                };
                await _databaseService.UpdateFuelRecordAsync(record);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to update fuel record: {ex.Message}"; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(_settings.Translate("DeleteRecord"), _settings.Translate("DeleteFuelConfirm"), _settings.Translate("Delete"), _settings.Translate("Cancel"));
            if (!confirm) return;
            IsBusy = true;
            try { await _databaseService.DeleteFuelRecordAsync(RecordId); await Shell.Current.GoToAsync(".."); }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to delete record: {ex.Message}"; }
            finally { IsBusy = false; }
        }
    }
}
