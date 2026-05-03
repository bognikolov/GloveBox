using GloveBox.Models;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class VehicleListViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly ISettingsService _settings;

        public ObservableCollection<Vehicle> Vehicles { get; } = new();

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        public string LabelTitle => _settings.Translate("MyVehicles");
        public string LabelAddVehicle => _settings.Translate("AddVehicle");
        public string LabelNoVehicles => _settings.Translate("NoVehicles");

        public ICommand LoadVehiclesCommand { get; }
        public ICommand NavigateToAddVehicleCommand { get; }
        public ICommand NavigateToVehicleDetailCommand { get; }
        public ICommand NavigateToSettingsCommand { get; }

        public VehicleListViewModel(IDatabaseService databaseService, ISettingsService settings)
        {
            _databaseService = databaseService;
            _settings = settings;
            Title = settings.Translate("MyVehicles");
            LoadVehiclesCommand = new Command(async () => await LoadVehiclesAsync());
            NavigateToAddVehicleCommand = new Command(async () => await Shell.Current.GoToAsync("AddVehiclePage"));
            NavigateToVehicleDetailCommand = new Command<Vehicle>(async (vehicle) =>
            {
                if (vehicle is null) return;
                await Shell.Current.GoToAsync($"VehicleDetailPage?VehicleId={vehicle.Id}");
            });
            NavigateToSettingsCommand = new Command(async () => await Shell.Current.GoToAsync("SettingsPage"));
            settings.SettingsChanged += (s, e) =>
            {
                Title = settings.Translate("MyVehicles");
                OnPropertyChanged(nameof(LabelTitle));
                OnPropertyChanged(nameof(LabelAddVehicle));
                OnPropertyChanged(nameof(LabelNoVehicles));
            };
        }

        private async Task LoadVehiclesAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            HasError = false;
            ErrorMessage = string.Empty;
            try
            {
                var vehicles = await _databaseService.GetAllVehiclesAsync();
                Vehicles.Clear();
                foreach (var vehicle in vehicles)
                    Vehicles.Add(vehicle);
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"Failed to load vehicles: {ex.Message}";
            }
            finally { IsBusy = false; }
        }
    }
}
