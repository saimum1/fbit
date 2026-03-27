namespace garmentsiq.Dto
{
    public class OperatorDto
    {
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = null!;
        public int ZoneId { get; set; }

        public string? OfficeId { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public DateTime CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid? EditBy { get; set; }
    }
}