using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GloveBox.Models
{
    public class FuelRecord
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public double Odometer { get; set; }

        public double Liters { get; set; }

        public double PricePerLiter { get; set; }

        public double TotalCost { get; set; }

        [MaxLength(500)]
        public string? ReceiptImagePath { get; set; }

        [ForeignKey(nameof(VehicleId))]
        public Vehicle Vehicle { get; set; } = null!;
    }
}
