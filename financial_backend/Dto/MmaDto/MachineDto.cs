namespace garmentsiq.Dto
{
    public class MachineDto
    {
        public int MachineId { get; set; }
        public string MachineCode { get; set; } = null!;
        public int ZoneId { get; set; }

        public string? Gauge { get; set; }
        public int? InternalSlNo { get; set; }
        public string? Brand { get; set; }
        public string? Origin { get; set; }
        public string? Model { get; set; }
        public string? MachineKey { get; set; }
        public DateTime? PurchaseDate { get; set; }

        public string Status { get; set; } = null!;
        public bool IsActive { get; set; }

        public DateTime CrDt { get; set; }
        public Guid CrBy { get; set; }
        public DateTime? EditDt { get; set; }
        public Guid? EditBy { get; set; }
    }
}

