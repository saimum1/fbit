using garmentsiq.Dto.SampleCheckDtos;
using garmentsiq.Models.EntryModels;
using garmentsiq.Models.InfoModels;

namespace garmentsiq.Interfaces
{
    public interface IMissingExtraEntryService
    {
        Task<bool> MissingExtraEntry(MissingExtraEntryModel Data);
        Task<List<HistoryGroupDto>?> MissingExtraItemHistory(string OCBID);
    }
}
