using garmentsiq.Handlers;
using garmentsiq.Interfaces;
using garmentsiq.Models.StyleModels;

namespace garmentsiq.Repositories
{
    public class StyleService:IStyleService
    {
        private readonly   DbHandler _dbHandler;
        public StyleService(DbHandler dbHandler)
        {
            _dbHandler = dbHandler; 
        }
        public async Task<List<StyleListModel>?> GetStyleList(string? Style, DateTime? PcdFrom, DateTime? PcdTo)
        {
            if(PcdFrom == null || PcdTo==null && Style==null)
            {
                PcdTo = DateTime.Now.AddDays(30);
                PcdFrom = DateTime.Now.AddDays(-30);
            }
            if(Style!=null)
            {
                PcdFrom = null;
                PcdTo = null;
            }
            return await _dbHandler.GetStyleList(Style, PcdFrom, PcdTo);
        }
        public async Task<StyleInfoModel?> GetStyleInfo(string OCBID)
        {
            var Data= await _dbHandler.GetStyleInfo(OCBID);
            if(Data!=null)
            {
                Data.DelLead = Data.MinExfDt.HasValue ? (Data.MinExfDt.Value.Date - DateTime.Today).Days : 0;
                Data.ProdLead = (Data.MinExfDt.HasValue && Data.PCD.HasValue) ? (Data.MinExfDt.Value.Date - Data.PCD.Value.Date).Days : 0;
                Data.OrderLead = (Data.MinExfDt.HasValue && Data.OCDate.HasValue) ? (Data.MinExfDt.Value.Date - Data.OCDate.Value.Date).Days : 0;
            }
            return Data;
        }
    }
}
