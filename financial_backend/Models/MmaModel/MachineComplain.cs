using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace garmentsiq.Models
{
    [Table("MachineComplain")]
    public class MachineComplain
    {
        [Key]
        public int CompId { get; set; }   // NOT NULL

        public DateTime? IssueDate { get; set; }

        public int? ZoneId { get; set; }
        public int? UnitId { get; set; }
        public int? DisplaySlNo { get; set; }
        public int? MachineID { get; set; }

        public int? OperatorId { get; set; }

        [MaxLength(10)]
        public string? Shift { get; set; }
        public string? OperatorName { get; set; }

        [MaxLength(20)]
        public string? IssueType { get; set; }

        [MaxLength(500)]
        public string? IssueDescription { get; set; }

        [MaxLength(10)]
        public string? Status { get; set; }

        public int? TechResponsId { get; set; }

        public int? TechInChargeId { get; set; }
        public int? TechAssignedId { get; set; }

        public DateTime? RepairStartTime { get; set; }

        public DateTime? RepairEndTime { get; set; }

        public TimeSpan? TotalDownTime { get; set; }

        [MaxLength(500)]
        public string? RepairRemarks { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime CrDt { get; set; }

        [Required]
        public Guid CrBy { get; set; }

        public DateTime? EditDt { get; set; }

        public Guid? EditBy { get; set; }
   
        public Machine? MachineDetails { get; set; }

    }
}