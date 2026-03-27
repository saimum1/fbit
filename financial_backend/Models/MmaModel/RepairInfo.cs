using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("RepairInfo")]
    public class RepairInfo
    {
        [Key]
        public int RepairId { get; set; }   // NOT NULL

        [Required]
        public int CompId { get; set; }

        [Required]
        public DateTime ReqDate { get; set; }

        [MaxLength(50)]
        public string? DamagePart { get; set; }

        [Required]
        public int PartId { get; set; }

        [Required]
        public int PartsQty { get; set; }

        [MaxLength(10)]
        public string? PartsPriority { get; set; }

        [MaxLength(50)]
        public string? PMApvStatus { get; set; }

        public DateTime? PMApvDt { get; set; }

        public Guid? PMUserId { get; set; }

        [MaxLength(50)]
        public string? DGMApvStatus { get; set; }

        public DateTime? DGMApvDt { get; set; }

        public Guid? DGMUserId { get; set; }

        public bool? IsReceived { get; set; }

        public DateTime? RecvDt { get; set; }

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