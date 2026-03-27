namespace garmentsiq.Models.EntryModels
{
    public class MissingExtraEntryModel
    {
        public string? OCBID { get; set; }=string.Empty;
        public string? PhysicalRemarks { get; set; } = string.Empty;
        public List<MissingExtraItemListModel>? MissingExtraItems { get; set; }
        public string? AddedBy { get; set; }= string.Empty;
        public DateTime AddedAt { get; set; }

        public class MissingExtraItemListModel
        {
            public int? SampleCheckID { get; set; }
            public int MainCatId { get; set; }
            public int SubCatId { get; set; }
            public string? color { get; set; } = string.Empty;
            public int qty { get; set; }
            public string? type { get; set; }
            public string? AddedBy { get; set; } = string.Empty;
            public DateTime? AddedAt { get; set; }
            public string? remarks { get; set; } = string.Empty;
        }
    }
    
}
