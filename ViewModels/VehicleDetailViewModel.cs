using GloveBox.Converters;
using GloveBox.Models;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class VehicleDetailViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly ISettingsService _settings;

        private int _vehicleId;
        public int VehicleId { get => _vehicleId; set => SetProperty(ref _vehicleId, value); }

        private Vehicle? _vehicle;
        public Vehicle? Vehicle { get => _vehicle; set => SetProperty(ref _vehicle, value); }

        private string _errorMessage = string.Empty;
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }

        private bool _hasError;
        public bool HasError { get => _hasError; set => SetProperty(ref _hasError, value); }

        private bool _showFuel = true;
        public bool ShowFuel { get => _showFuel; set => SetProperty(ref _showFuel, value); }

        private bool _showRepairs;
        public bool ShowRepairs { get => _showRepairs; set => SetProperty(ref _showRepairs, value); }

        public string LabelFuelTab => _settings.Translate("FuelRecords");
        public string LabelRepairTab => _settings.Translate("RepairRecords");
        public string LabelAddFuel => _settings.Translate("AddFuelRecord");
        public string LabelAddRepair => _settings.Translate("AddRepairRecord");
        public string LabelEditVehicle => _settings.Translate("EditVehicleBtn");
        public string LabelNoFuel => _settings.Translate("NoFuelRecords");
        public string LabelNoRepairs => _settings.Translate("NoRepairRecords");
        public string LabelMakeField => _settings.Translate("LabelMakeField");
        public string LabelModelField => _settings.Translate("LabelModelField");
        public string LabelYearField => _settings.Translate("LabelYearField");

        public ObservableCollection<FuelRecordDisplayItem> FuelRecords { get; } = new();
        public ObservableCollection<RepairRecordDisplayItem> RepairRecords { get; } = new();

        public ICommand LoadDataCommand { get; }
        public ICommand ShowFuelTabCommand { get; }
        public ICommand ShowRepairsTabCommand { get; }
        public ICommand NavigateToEditVehicleCommand { get; }
        public ICommand NavigateToAddFuelRecordCommand { get; }
        public ICommand NavigateToAddRepairRecordCommand { get; }
        public ICommand NavigateToEditFuelRecordCommand { get; }
        public ICommand NavigateToEditRepairRecordCommand { get; }
        public ICommand ViewPhotoCommand { get; }

        public VehicleDetailViewModel(IDatabaseService databaseService, ISettingsService settings)
        {
            _databaseService = databaseService;
            _settings = settings;
            Title = "GloveBox";
            LoadDataCommand = new Command(async () => await LoadDataAsync());
            ShowFuelTabCommand = new Command(() => { ShowFuel = true; ShowRepairs = false; });
            ShowRepairsTabCommand = new Command(() => { ShowFuel = false; ShowRepairs = true; });
            NavigateToEditVehicleCommand = new Command(async () =>
                await Shell.Current.GoToAsync($"EditVehiclePage?VehicleId={VehicleId}"));
            NavigateToAddFuelRecordCommand = new Command(async () =>
                await Shell.Current.GoToAsync($"AddFuelRecordPage?VehicleId={VehicleId}"));
            NavigateToAddRepairRecordCommand = new Command(async () =>
                await Shell.Current.GoToAsync($"AddRepairRecordPage?VehicleId={VehicleId}"));
            NavigateToEditFuelRecordCommand = new Command<FuelRecordDisplayItem>(async (item) =>
            {
                if (item is null) return;
                await Shell.Current.GoToAsync($"EditFuelRecordPage?RecordId={item.Record.Id}");
            });
            NavigateToEditRepairRecordCommand = new Command<RepairRecordDisplayItem>(async (item) =>
            {
                if (item is null) return;
                await Shell.Current.GoToAsync($"EditRepairRecordPage?RecordId={item.Record.Id}");
            });
            ViewPhotoCommand = new Command<string>(async (path) =>
            {
                if (string.IsNullOrEmpty(path)) return;
                await Shell.Current.GoToAsync($"PhotoViewerPage?ImagePath={Uri.EscapeDataString(path)}");
            });
            settings.SettingsChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(LabelFuelTab));
                OnPropertyChanged(nameof(LabelRepairTab));
                OnPropertyChanged(nameof(LabelAddFuel));
                OnPropertyChanged(nameof(LabelAddRepair));
                OnPropertyChanged(nameof(LabelEditVehicle));
                OnPropertyChanged(nameof(LabelNoFuel));
                OnPropertyChanged(nameof(LabelNoRepairs));
                OnPropertyChanged(nameof(LabelMakeField));
                OnPropertyChanged(nameof(LabelModelField));
                OnPropertyChanged(nameof(LabelYearField));
                _ = LoadDataAsync();
            };
        }

        private CultureInfo GetCulture() =>
            _settings.Language == "Bulgarian"
                ? new CultureInfo("bg-BG")
                : CultureInfo.InvariantCulture;

        private async Task LoadDataAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            HasError = false;
            ErrorMessage = string.Empty;
            try
            {
                Vehicle = await _databaseService.GetVehicleByIdAsync(VehicleId);
                if (Vehicle is not null)
                    Title = $"{Vehicle.Make} {Vehicle.Model}";

                var culture = GetCulture();
                var unitKm = _settings.Translate("UnitKm");
                var unitL = _settings.Translate("UnitL");
                var unitCurrency = _settings.Translate("UnitCurrency");

                var fuelRecords = await _databaseService.GetFuelRecordsByVehicleIdAsync(VehicleId);
                FuelRecords.Clear();
                foreach (var r in fuelRecords)
                    FuelRecords.Add(new FuelRecordDisplayItem(r, unitKm, unitL, unitCurrency, culture));

                var repairRecords = await _databaseService.GetRepairRecordsByVehicleIdAsync(VehicleId);
                RepairRecords.Clear();
                foreach (var r in repairRecords)
                    RepairRecords.Add(new RepairRecordDisplayItem(r, unitCurrency, culture));
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"Failed to load vehicle data: {ex.Message}";
            }
            finally { IsBusy = false; }
        }
    }
}
