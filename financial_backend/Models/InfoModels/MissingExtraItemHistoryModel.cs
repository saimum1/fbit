namespace garmentsiq.Models.InfoModels
{
    public class MissingExtraItemHistoryModel
    {
        public int Id { get; set; }
        public string? PhysicalRemarks { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; }
        public string? AddedBy { get; set; }=string.Empty;
        public string? MainCat { get; set; }=string.Empty;
        public string? SubCat { get; set; } = string.Empty;
        public string? Color { get; set; } = string.Empty;
        public string? Remarks { get; set; } = string.Empty;
        public string? CheckType { get; set; } = string.Empty;
        public int? Qty { get; set; }

    }
}
