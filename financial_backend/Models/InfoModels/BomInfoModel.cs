using System.ComponentModel;

namespace garmentsiq.Models.InfoModels
{
    public class BomInfoModel
    {
        public int MainCatId { get; set; }
        public string? MainCatName { get; set; }=string.Empty;
        public int SubCatId { get; set; }
        public string SubCat { get; set; }=string.Empty;
        public string UOM { get; set; }= string.Empty;
        public decimal ReqQty { get; set; }
        public decimal BookedQty { get; set; }
        public decimal PiValue { get; set; }
        public decimal RcvQty { get; set; }
        public decimal IssueQty { get; set; }
        public decimal BalanceToBook { get; set; }
        public decimal BalanceToRcv { get; set; }
        public decimal StockBlnc { get; set; }
    }
}
