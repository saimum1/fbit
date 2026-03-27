using garmentsiq.Models.InfoModels;

namespace garmentsiq.Interfaces
{
    public interface IInfoService
    {
        Task<List<BomInfoModel>?> GetBomInfosAsync(string OCBID);
        Task<List<BomRawInfoModel>?> GetBomAsync(string OCBID);
        Task<ImageDescriptionModel?> GetImageNameAsync(string OCBID);
        Task<List<PoMOdel>?> GetPOAsync(string OCBID);
        Task<ConsumptionModel?> GetConsumptionAsync(string OCBID);
    }
}
