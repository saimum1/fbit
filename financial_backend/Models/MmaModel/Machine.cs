using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("Machine")]
    public class Machine
    {
        [Key]
        public int MachineId { get; set; }   // Allow nulls unchecked → NOT NULL

        [Required]
        [MaxLength(50)]
        public string MachineCode { get; set; } = null!;

        [Required]
        public int ZoneId { get; set; }

        [MaxLength(50)]
        public string? Gauge { get; set; }

        public int? InternalSlNo { get; set; }

        [MaxLength(50)]
        public string? Brand { get; set; }

        [MaxLength(50)]
        public string? Origin { get; set; }

        [MaxLength(50)]
        public string? Model { get; set; }

        [MaxLength(10)]
        public string? MachineKey { get; set; }

        public DateTime? PurchaseDate { get; set; }

        [Required]
        [Column(TypeName = "char(1)")]
        public string Status { get; set; } = null!;
        
        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime CrDt { get; set; }

        [Required]
        public Guid CrBy { get; set; }

        public DateTime? EditDt { get; set; }

        public Guid? EditBy { get; set; }
    }
}