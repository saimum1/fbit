using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("Unit")]
    public class Unit
    {
        [Key]
        public int UnitId { get; set; }   // NOT NULL

        [Required]
        [MaxLength(50)]
        public string UnitName { get; set; } = null!;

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