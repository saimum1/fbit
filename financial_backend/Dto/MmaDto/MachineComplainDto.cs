using garmentsiq.Models;

namespace garmentsiq.Dto
{
    public class MachineComplainDto
    {
        public int CompId { get; set; }

        public DateTime? IssueDate { get; set; }
        public int? ZoneId { get; set; }
        public int? UnitId { get; set; }
        public int? MachineID { get; set; }
        public int? OperatorId { get; set; }
        public int? DisplaySlNo { get; set; }
        public string? Shift { get; set; }
        public string? OperatorName { get; set; }
        public string? IssueType { get; set; }
        public string? IssueDescription { get; set; }
        public string? Status { get; set; }

        public int? TechResponsId { get; set; }
        public int? TechInChargeId { get; set; }

        public DateTime? RepairStartTime { get; set; }
        public DateTime? RepairEndTime { get; set; }
        public TimeSpan? TotalDownTime { get; set; }

        public string? RepairRemarks { get; set; }

        public bool IsActive { get; set; }

        public DateTime CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid? EditBy { get; set; }
        public int? TechAssignedId { get; set; }
        public Guid userId { get; set; }
    }



        public class MachineComplainDtoX
    {
       
        public int CompId { get; set; }   

        public DateTime? IssueDate { get; set; }

        public int? ZoneId { get; set; }
        public int? UnitId { get; set; }
        public int? DisplaySlNo { get; set; }
        public int? MachineID { get; set; }

        public int? OperatorId { get; set; }


        public string? Shift { get; set; }
        public string? OperatorName { get; set; }

     
        public string? IssueType { get; set; }

    
        public string? IssueDescription { get; set; }

   
        public string? Status { get; set; }

        public int? TechResponsId { get; set; }

        public int? TechInChargeId { get; set; }
        public int? TechAssignedId { get; set; }

        public DateTime? RepairStartTime { get; set; }

        public DateTime? RepairEndTime { get; set; }

        public TimeSpan? TotalDownTime { get; set; }

     
        public string? RepairRemarks { get; set; }
        public string? TechInChargeName { get; set; }

     
        public bool IsActive { get; set; }

   
        public DateTime CrDt { get; set; }

        public Guid CrBy { get; set; }

        public DateTime? EditDt { get; set; }

        public Guid? EditBy { get; set; }
   
        public Machine? MachineDetails { get; set; }

    }
}