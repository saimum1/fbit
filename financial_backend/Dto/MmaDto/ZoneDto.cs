namespace garmentsiq.Dto
{
    public class ZoneDto
    {
        public int ZoneId { get; set; }
        public string ZoneName { get; set; } = null!;
        public int UnitId { get; set; }
        public string? UnitName { get; set; }
        public bool IsActive { get; set; }

        public DateTime CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid? EditBy { get; set; }
    }
}