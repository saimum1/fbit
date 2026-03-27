public class MachineComplainViewDto
{
    public int CompId { get; set; }
    public DateTime? IssueDate { get; set; }
    public int? DisplaySlNo { get; set; }

    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;

    public int ZoneId { get; set; }
    public string ZoneName { get; set; } = string.Empty;

    public int MachineId { get; set; }
    public string MachineCode { get; set; } = string.Empty;

    public int? OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;

    public string Shift { get; set; } = string.Empty;
    public string IssueType { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int? TechAssignedId { get; set; }
    public string TechAssignedName { get; set; } = string.Empty;
    public DateTime? RepairStartTime { get; set; }
    public DateTime? RepairEndTime { get; set; }
    public TimeSpan? TotalDownTime { get; set; }
    public string RepairRemarks { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public string EditedBy { get; set; } = string.Empty;

    public DateTime? CreatedDate { get; set; }
    public DateTime? EditedDate { get; set; }

}
