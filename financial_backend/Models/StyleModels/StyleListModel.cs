using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace garmentsiq.Models.StyleModels
{
    [Keyless]
    public class StyleListModel
    {
        public string? OCBID { get; set; }
        public DateTime? PCD { get; set; }
        public string? BuyerStyleName { get; set; } 
        public DateTime? MinExfDt { get; set; }
        public string? ContactName { get; set; } 
    }
}
