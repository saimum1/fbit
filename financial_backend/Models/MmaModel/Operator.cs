using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("Operator")]
    public class Operator
    {
        [Key]
        public int OperatorId { get; set; }   // NOT NULL

        [Required]
        [MaxLength(50)]
        [Column("Operator")] 
        public string OperatorName { get; set; } = null!;

        [Required]
        public int ZoneId { get; set; }

        [MaxLength(50)]
        public string? OfficeId { get; set; }

        [MaxLength(50)]
        public string? MobileNo { get; set; }

        [MaxLength(50)]
        public string? Email { get; set; }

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