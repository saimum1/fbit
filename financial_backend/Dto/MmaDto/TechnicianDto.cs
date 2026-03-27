namespace garmentsiq.Dto
{
    public class TechnicianDto
    {
        public int TechnicianId { get; set; }
        public string TechnicianName { get; set; } = null!;
        public int ZoneId { get; set; }

        public int? TechInChargeId { get; set; }
        public bool? IsInCharge { get; set; }

        public string? OfficeId { get; set; }
        public string? MobileNo { get; set; }

        public bool IsActive { get; set; }

        public DateTime CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid? EditBy { get; set; }
    }











    
}