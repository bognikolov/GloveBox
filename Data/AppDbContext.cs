using GloveBox.Models;
using Microsoft.EntityFrameworkCore;

namespace GloveBox.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<FuelRecord> FuelRecords => Set<FuelRecord>();
        public DbSet<RepairRecord> RepairRecords => Set<RepairRecord>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(v => v.Id);
                entity.Property(v => v.Make).IsRequired().HasMaxLength(100);
                entity.Property(v => v.Model).IsRequired().HasMaxLength(100);
                entity.Property(v => v.Year).IsRequired();
                entity.Property(v => v.InitialOdometer).IsRequired();
            });

            modelBuilder.Entity<FuelRecord>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Date).IsRequired();
                entity.Property(f => f.Odometer).IsRequired();
                entity.Property(f => f.Liters).IsRequired();
                entity.Property(f => f.PricePerLiter).IsRequired();
                entity.Property(f => f.ReceiptImagePath).HasMaxLength(500);

                entity.HasOne(f => f.Vehicle)
                      .WithMany(v => v.FuelRecords)
                      .HasForeignKey(f => f.VehicleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RepairRecord>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Date).IsRequired();
                entity.Property(r => r.Description).IsRequired().HasMaxLength(1000);
                entity.Property(r => r.Cost).HasColumnType("decimal(18,2)");
                entity.Property(r => r.ReceiptImagePath).HasMaxLength(500);

                entity.HasOne(r => r.Vehicle)
                      .WithMany(v => v.RepairRecords)
                      .HasForeignKey(r => r.VehicleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
