namespace garmentsiq.Dto.SampleCheckDtos
{
    public class MissingAndExtraItemHistoryDto
    {
        public int SampleCheckId { get; set; }
        public string? PhysicalRemarks { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; }
        public string? MissingItem { get; set; } = string.Empty;
        public string? ExtraItem { get; set; } = string.Empty;

        public string? AddedBy { get; set; } = string.Empty;
        public string? Color { get; set; } = string.Empty;
        public string? Remarks { get; set; } = string.Empty;
        public int? Qty { get; set; }
    }

    public class HistoryGroupDto
    {
        public int SampleCheckId  {get; set;}
        public int SampleIcheckCount { get; set; }
        public DateTime AddedDate { get; set; }
        public string? PhysicalRemarks { get; set; } = string.Empty;
        public List<MissingAndExtraItemHistoryDto>? Items { get; set; }
    }
}
