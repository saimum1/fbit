using garmentsiq.Models.StyleModels;

namespace garmentsiq.Interfaces
{
    public interface IStyleService
    {
        Task<List<StyleListModel>?> GetStyleList(string? Style, DateTime? PcdFrom, DateTime? PcdTo);
        Task<StyleInfoModel?> GetStyleInfo(string OCBID);
    }
}
