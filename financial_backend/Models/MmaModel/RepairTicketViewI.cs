// namespace garmentsiq.Models
// {
//     public class RepairTicketViewI
//     {
//         public int CompId { get; set; }
//         public string? IssueDate { get; set; }
        
//         public int ZoneId { get; set; }
//         public string? ZoneName { get; set; } // Joined from Zone Table
        
//         public int MachineId { get; set; }
//         public string? MachineCode { get; set; } // Joined from Machine Table
        
//         public int OperatorId { get; set; }
//         public string? OperatorName { get; set; } // Joined from Operator Table
        
//         public string? Shift { get; set; }
//         public string? IssueType { get; set; }
//         public string? IssueDescription { get; set; }
//         public string? Status { get; set; }
//         public int? TechResponsId { get; set; }
//         public int? TechInChargeId { get; set; }
//         public int? TechAssignedId { get; set; }
//         public string? TechAssignedName { get; set; }
//         public string? AssignDate { get; set; }
//         public string? RepairStartTime { get; set; }
//         public string? RepairEndTime { get; set; }
//         public string? TotalDownTime { get; set; }
//         public string? RepairRemarks { get; set; }
//     }
// }




namespace garmentsiq.Models
{
    public class RepairTicketViewI
    {
        public int CompId { get; set; }
        public string? IssueDate { get; set; }
    
        public int ZoneId { get; set; }
        public string? ZoneName { get; set; }

        public int MachineId { get; set; }
        public string? MachineCode { get; set; }

        // 🔹 NEW Machine fields (ADDED ONLY)
        public string? Gauge { get; set; }
        public string? InternalSlNo { get; set; }
        public string? Brand { get; set; }
        public string? Origin { get; set; }
        public string? Model { get; set; }
        public string? MachineKey { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? MachineStatus { get; set; }

        public int OperatorId { get; set; }
        public string? OperatorName { get; set; }

        public string? Shift { get; set; }
        public string? IssueType { get; set; }
        public string? IssueDescription { get; set; }
        public string? Status { get; set; }

        public int? TechResponsId { get; set; }
        public int? TechInChargeId { get; set; }
        public int? TechAssignedId { get; set; }
        public string? TechAssignedName { get; set; }

        public string? AssignDate { get; set; }
        public string? RepairStartTime { get; set; }
        public string? RepairEndTime { get; set; }
        public string? TotalDownTime { get; set; }
        public string? RepairRemarks { get; set; }
        public string? FixedBy  { get; set; }
        public string? UnitName  { get; set; }
        public int? UnitId  { get; set; }
    }
}
