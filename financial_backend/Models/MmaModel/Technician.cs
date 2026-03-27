using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("Technician")]
    public class Technician
    {
        [Key]
        public int TechnicianId { get; set; }   // NOT NULL

        [Required]
        [MaxLength(50)]
        public string TechnicianName { get; set; } = null!;

        public int? TechInChargeId { get; set; }

        public bool? IsInCharge { get; set; }

        [Required]
        public int ZoneId { get; set; }

        [MaxLength(50)]
        public string? OfficeId { get; set; }

        [MaxLength(50)]
        public string? MobileNo { get; set; }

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