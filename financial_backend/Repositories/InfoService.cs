using garmentsiq.Handlers;
using garmentsiq.Interfaces;
using garmentsiq.Logger;
using garmentsiq.Models.InfoModels;

namespace garmentsiq.Repositories
{
    public class InfoService : IInfoService
    {
        private readonly DbHandler _dbHandler;
        public InfoService(DbHandler dbHandler) 
        {
            _dbHandler = dbHandler;
        }

        public async Task<List<BomInfoModel>?> GetBomInfosAsync(string OCBID)
        {
            try
            {
                var Data =  await _dbHandler.GetBomInfosAsync(OCBID);
                if (Data != null)
                {
                    foreach(var x in Data)
                    {
                        x.BalanceToBook = x.ReqQty - x.BookedQty;
                        x.BalanceToRcv = x.BookedQty - x.RcvQty;
                        x.StockBlnc = x.RcvQty - x.IssueQty;
                    }
                }
                return Data;
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
            
        }

        public async Task<List<BomRawInfoModel>?> GetBomAsync(string OCBID)
        {
            return await _dbHandler.GetBomAsync(OCBID);
        }

        public async Task<ImageDescriptionModel?> GetImageNameAsync(string OCBID)
        {
            return await _dbHandler.GetImageNameAsync(OCBID);
        }

        public async Task<List<PoMOdel>?> GetPOAsync(string OCBID)
        {
            try
            {
                var Data = await _dbHandler.GetPoAsync(OCBID);
                if (Data != null)
                {
                    foreach(var x in Data)
                    {
                        x.DeliveryLead = x.Exfydate.HasValue ? (x.Exfydate.Value - DateTime.Now).Days : 0;
                    }
                }
                return Data;
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }
        public async Task<ConsumptionModel?> GetConsumptionAsync(string OCBID)
        {
            return await _dbHandler.GetConsumptionAsync(OCBID);
        }
    }
}
