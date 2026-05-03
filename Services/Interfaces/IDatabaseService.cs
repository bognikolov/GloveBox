using GloveBox.Models;

namespace GloveBox.Services.Interfaces
{
    public interface IDatabaseService
    {
        Task InitializeAsync();

        Task<List<Vehicle>> GetAllVehiclesAsync();
        Task<Vehicle?> GetVehicleByIdAsync(int id);
        Task<int> AddVehicleAsync(Vehicle vehicle);
        Task UpdateVehicleAsync(Vehicle vehicle);
        Task DeleteVehicleAsync(int id);

        Task<List<FuelRecord>> GetFuelRecordsByVehicleIdAsync(int vehicleId);
        Task<FuelRecord?> GetFuelRecordByIdAsync(int id);
        Task<int> AddFuelRecordAsync(FuelRecord record);
        Task UpdateFuelRecordAsync(FuelRecord record);
        Task DeleteFuelRecordAsync(int id);

        Task<List<RepairRecord>> GetRepairRecordsByVehicleIdAsync(int vehicleId);
        Task<RepairRecord?> GetRepairRecordByIdAsync(int id);
        Task<int> AddRepairRecordAsync(RepairRecord record);
        Task UpdateRepairRecordAsync(RepairRecord record);
        Task DeleteRepairRecordAsync(int id);
    }
}
