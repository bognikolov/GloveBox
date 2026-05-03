using GloveBox.Models;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class EditVehicleViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly ISettingsService _settings;

        private int _vehicleId;
        public int VehicleId { get => _vehicleId; set => SetProperty(ref _vehicleId, value); }

        private string _make = string.Empty;
        public string Make { get => _make; set => SetProperty(ref _make, value); }

        private string _model = string.Empty;
        public string Model { get => _model; set => SetProperty(ref _model, value); }

        private string _year = string.Empty;
        public string Year { get => _year; set => SetProperty(ref _year, value); }

        private string _initialOdometer = string.Empty;
        public string InitialOdometer { get => _initialOdometer; set => SetProperty(ref _initialOdometer, value); }

        private string _errorMessage = string.Empty;
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }

        private bool _hasError;
        public bool HasError { get => _hasError; set => SetProperty(ref _hasError, value); }

        public string LabelTitle => _settings.Translate("EditVehicle");
        public string LabelMake => _settings.Translate("Make");
        public string LabelModel => _settings.Translate("Model");
        public string LabelYear => _settings.Translate("Year");
        public string LabelOdometer => _settings.Translate("InitialOdometer");
        public string LabelSave => _settings.Translate("SaveChanges");
        public string LabelDelete => _settings.Translate("DeleteVehicle");

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }

        public EditVehicleViewModel(IDatabaseService databaseService, ISettingsService settings)
        {
            _databaseService = databaseService;
            _settings = settings;
            Title = settings.Translate("EditVehicle");
            LoadCommand = new Command(async () => await LoadAsync());
            SaveCommand = new Command(async () => await SaveAsync());
            DeleteCommand = new Command(async () => await DeleteAsync());
            settings.SettingsChanged += (s, e) =>
            {
                Title = settings.Translate("EditVehicle");
                OnPropertyChanged(nameof(LabelTitle));
                OnPropertyChanged(nameof(LabelMake));
                OnPropertyChanged(nameof(LabelModel));
                OnPropertyChanged(nameof(LabelYear));
                OnPropertyChanged(nameof(LabelOdometer));
                OnPropertyChanged(nameof(LabelSave));
                OnPropertyChanged(nameof(LabelDelete));
            };
        }

        private async Task LoadAsync()
        {
            var vehicle = await _databaseService.GetVehicleByIdAsync(VehicleId);
            if (vehicle is null) return;
            Make = vehicle.Make;
            Model = vehicle.Model;
            Year = vehicle.Year.ToString();
            InitialOdometer = vehicle.InitialOdometer.ToString();
        }

        private async Task SaveAsync()
        {
            if (IsBusy) return;
            HasError = false; ErrorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(Make)) { HasError = true; ErrorMessage = "Make is required."; return; }
            if (string.IsNullOrWhiteSpace(Model)) { HasError = true; ErrorMessage = "Model is required."; return; }
            if (!int.TryParse(Year, out var year) || year < 1886 || year > DateTime.Now.Year + 1)
            { HasError = true; ErrorMessage = "Please enter a valid year."; return; }
            if (!double.TryParse(InitialOdometer, out var odometer) || odometer < 0)
            { HasError = true; ErrorMessage = "Please enter a valid odometer reading."; return; }
            IsBusy = true;
            try
            {
                var vehicle = new Vehicle { Id = VehicleId, Make = Make.Trim(), Model = Model.Trim(), Year = year, InitialOdometer = odometer };
                await _databaseService.UpdateVehicleAsync(vehicle);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to update vehicle: {ex.Message}"; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                _settings.Translate("DeleteVehicle"),
                _settings.Translate("DeleteVehicleConfirm"),
                _settings.Translate("Delete"),
                _settings.Translate("Cancel"));
            if (!confirm) return;
            IsBusy = true;
            try { await _databaseService.DeleteVehicleAsync(VehicleId); await Shell.Current.GoToAsync("../.."); }
            catch (Exception ex) { HasError = true; ErrorMessage = $"Failed to delete vehicle: {ex.Message}"; }
            finally { IsBusy = false; }
        }
    }
}
