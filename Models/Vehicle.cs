using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GloveBox.Models
{
    public class Vehicle
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Make { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public double InitialOdometer { get; set; }

        public ICollection<FuelRecord> FuelRecords { get; set; } = new List<FuelRecord>();

        public ICollection<RepairRecord> RepairRecords { get; set; } = new List<RepairRecord>();
    }
}
