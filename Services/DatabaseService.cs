using GloveBox.Data;
using GloveBox.Models;
using GloveBox.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GloveBox.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task InitializeAsync()
        {
            await _context.Database.EnsureCreatedAsync();
            await MigrateAddTotalCostAsync();
        }

        private async Task MigrateAddTotalCostAsync()
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "ALTER TABLE FuelRecords ADD COLUMN IF NOT EXISTS TotalCost REAL NOT NULL DEFAULT 0");
            }
            catch
            {
                // Column already exists - ignore
            }
        }

        public async Task<List<Vehicle>> GetAllVehiclesAsync()
        {
            _context.ChangeTracker.Clear();
            return await _context.Vehicles.ToListAsync();
        }

        public async Task<Vehicle?> GetVehicleByIdAsync(int id)
        {
            _context.ChangeTracker.Clear();
            return await _context.Vehicles.FindAsync(id);
        }

        public async Task<int> AddVehicleAsync(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return vehicle.Id;
        }

        public async Task UpdateVehicleAsync(Vehicle vehicle)
        {
            var existing = await _context.Vehicles.FindAsync(vehicle.Id);
            if (existing is null) return;
            existing.Make = vehicle.Make;
            existing.Model = vehicle.Model;
            existing.Year = vehicle.Year;
            existing.InitialOdometer = vehicle.InitialOdometer;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteVehicleAsync(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle is not null)
            {
                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<FuelRecord>> GetFuelRecordsByVehicleIdAsync(int vehicleId)
        {
            _context.ChangeTracker.Clear();
            return await _context.FuelRecords
                .Where(f => f.VehicleId == vehicleId)
                .OrderByDescending(f => f.Date)
                .ToListAsync();
        }

        public async Task<FuelRecord?> GetFuelRecordByIdAsync(int id)
        {
            return await _context.FuelRecords.FindAsync(id);
        }

        public async Task<int> AddFuelRecordAsync(FuelRecord record)
        {
            _context.FuelRecords.Add(record);
            await _context.SaveChangesAsync();
            return record.Id;
        }

        public async Task UpdateFuelRecordAsync(FuelRecord record)
        {
            var existing = await _context.FuelRecords.FindAsync(record.Id);
            if (existing is null) return;
            existing.Date = record.Date;
            existing.Odometer = record.Odometer;
            existing.Liters = record.Liters;
            existing.PricePerLiter = record.PricePerLiter;
            existing.TotalCost = record.TotalCost;
            existing.ReceiptImagePath = record.ReceiptImagePath;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFuelRecordAsync(int id)
        {
            var record = await _context.FuelRecords.FindAsync(id);
            if (record is not null)
            {
                _context.FuelRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<RepairRecord>> GetRepairRecordsByVehicleIdAsync(int vehicleId)
        {
            _context.ChangeTracker.Clear();
            return await _context.RepairRecords
                .Where(r => r.VehicleId == vehicleId)
                .OrderByDescending(r => r.Date)
                .ToListAsync();
        }

        public async Task<RepairRecord?> GetRepairRecordByIdAsync(int id)
        {
            return await _context.RepairRecords.FindAsync(id);
        }

        public async Task<int> AddRepairRecordAsync(RepairRecord record)
        {
            _context.RepairRecords.Add(record);
            await _context.SaveChangesAsync();
            return record.Id;
        }

        public async Task UpdateRepairRecordAsync(RepairRecord record)
        {
            var existing = await _context.RepairRecords.FindAsync(record.Id);
            if (existing is null) return;
            existing.Date = record.Date;
            existing.Description = record.Description;
            existing.Cost = record.Cost;
            existing.ReceiptImagePath = record.ReceiptImagePath;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRepairRecordAsync(int id)
        {
            var record = await _context.RepairRecords.FindAsync(id);
            if (record is not null)
            {
                _context.RepairRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}
