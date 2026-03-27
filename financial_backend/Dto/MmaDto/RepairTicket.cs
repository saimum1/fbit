namespace garmentsiq.Models
{
    public class RepairTicket
    {
        public int CompId { get; set; }       // Matches Angular: compId
        public string? IssueDate { get; set; }    // Matches Angular: issueDate
        public int? ZoneId { get; set; }       // Matches Angular: zoneId
        public int? MachineID { get; set; }     // Matches Angular: machineID
        public int? OperatorId { get; set; }    // Matches Angular: operatorId
        public string? Shift { get; set; }        // Matches Angular: shift
        public string? IssueType { get; set; }     // Matches Angular: issueType
        public string? IssueDescription { get; set; } // Matches Angular: issueDescription
        public string? Status { get; set; }       // Matches Angular: status
        public int? TechResponsId { get; set; } // Matches Angular: techResponsId
        public DateTime? RepairStartTime { get; set; }
        public DateTime? RepairEndTime { get; set; }
        public DateTime CrDt { get; set; }      // Matches Angular: crDt
    }
}