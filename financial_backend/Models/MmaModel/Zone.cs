using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("Zone")]
    public class Zone
    {
        [Key]
        public int ZoneId { get; set; }   // NOT NULL

        [Required]
        [MaxLength(50)]
        [Column("Zone")] 
        public string ZoneName { get; set; } = null!;

        [Required]
        public int UnitId { get; set; }
       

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