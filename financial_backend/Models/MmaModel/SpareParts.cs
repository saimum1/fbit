using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("SpareParts")]
    public class SpareParts
    {
        [Key]
        public int PartId { get; set; }   // NOT NULL

        [MaxLength(200)]
        public string? Parts { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public DateTime? CrDt { get; set; }

        public Guid? CrBy { get; set; }

        public DateTime? EditDt { get; set; }

        public Guid? EditBy { get; set; }
    }





   

}