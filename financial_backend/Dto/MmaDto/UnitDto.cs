namespace garmentsiq.Dto
{
    public class UnitDto
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; } = null!;
        public bool IsActive { get; set; }

        public DateTime CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid? EditBy { get; set; }
    }
}