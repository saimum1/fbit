namespace garmentsiq.Models.StyleModels
{
    public class StyleInfoModel
    {
        public string? OCBID { get; set; }
        public string? BuyerStyleName { get; set; }
        public DateTime? OCDate { get; set; }
        public string? Merchant { get; set; }
        public string? Department { get; set; }
        public string? Season { get; set; }
        public string? ContactName { get; set; }
        public DateTime? MinExfDt { get; set; }
        public DateTime? PCD { get; set; }
        public int OrderQty { get; set; }
        public string? StyleDescription { get; set; }
        public int? DelLead { get; set; }
        public int? OrderLead { get; set; }
        public int? ProdLead { get; set; }
        public string? PhysicalRemarks { get; set; } = string.Empty;
    }
}
