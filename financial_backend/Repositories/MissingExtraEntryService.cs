using garmentsiq.Dto.SampleCheckDtos;
using garmentsiq.Handlers;
using garmentsiq.Interfaces;
using garmentsiq.Logger;
using garmentsiq.Models.EntryModels;
using garmentsiq.Models.InfoModels;

namespace garmentsiq.Repositories
{
    public class MissingExtraEntryService : IMissingExtraEntryService
    {
        private readonly DbHandler _dbHandler;
        public MissingExtraEntryService(DbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }
        public async Task<bool> MissingExtraEntry(MissingExtraEntryModel Data)
        {
            try
            {
                bool Result = false;
                Result = await _dbHandler.InsertMissingExtraItem(Data);
                return Result;
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return false;
            }
        }
        // public async Task<List<HistoryGroupDto>?> MissingExtraItemHistory(string OCBID)
        // {
        //     try
        //     {
        //         List<MissingExtraItemHistoryModel>? Data = await _dbHandler.GetMissingExtraItemHistory(OCBID);
        //         List<MissingAndExtraItemHistoryDto> missingAndExtraItemHistoryDtos = Data.OrderBy(x => x.Id).Select(x => new MissingAndExtraItemHistoryDto
        //         {
        //             SampleCheckId = x.Id,
        //             PhysicalRemarks = x.PhysicalRemarks,
        //             AddedAt = x.AddedAt,
        //             AddedBy = x.AddedBy,
        //             Color = x.Color,
        //             Remarks = x.Remarks,
        //             Qty = x.Qty,
        //             MissingItem = string.Equals(x.CheckType, "missing") ? x.SubCat : string.Empty,
        //             ExtraItem = string.Equals(x.CheckType, "extra") ? x.SubCat : string.Empty
        //         }).ToList();

        //         var result = missingAndExtraItemHistoryDtos
        //                     .GroupBy(x => x.SampleCheckId) // Group by the Date property
        //                     .Select(g => new HistoryGroupDto
        //                     {
        //                         SampleCheckId = g.Key, // The date used for grouping
        //                         SampleIcheckCount = g.Count(), // The count of items in this group
        //                         AddedDate = g.First().AddedAt,
        //                         PhysicalRemarks = g.First().PhysicalRemarks,
        //                         Items = g.ToList() // The list of items for this group
        //                     })
        //                     .OrderByDescending(x => x.SampleCheckId) // Ensure the groups themselves are sorted by date
        //                     .ToList();
        //         return result;
        //     }
        //     catch (Exception ex)
        //     {
        //         LogHandler.WriteErrorLog(ex);
        //         return null;
        //     }
           
        // }

          public async Task<List<HistoryGroupDto>?> MissingExtraItemHistory(string OCBID)
        {
            try
            {
                List<MissingExtraItemHistoryModel>? Data = await _dbHandler.GetMissingExtraItemHistory(OCBID);
                if (Data == null)
                    return null;
                List<MissingAndExtraItemHistoryDto> missingAndExtraItemHistoryDtos = Data.OrderBy(x => x.Id).Select(x => new MissingAndExtraItemHistoryDto
                {
                    SampleCheckId = x.Id,
                    PhysicalRemarks = x.PhysicalRemarks,
                    AddedAt = x.AddedAt,
                    AddedBy = x.AddedBy,
                    Color = x.Color,
                    Remarks = x.Remarks,
                    Qty = x.Qty,
                    MissingItem = string.Equals(x.CheckType, "missing") ? x.SubCat : string.Empty,
                    ExtraItem = string.Equals(x.CheckType, "extra") ? x.SubCat : string.Empty
                }).ToList();

                var result = missingAndExtraItemHistoryDtos
                            .GroupBy(x => x.SampleCheckId) // Group by the SampleCheckId property
                            .Select(g => new HistoryGroupDto
                            {
                                SampleCheckId = g.Key, // The SampleCheckId used for grouping
                                SampleIcheckCount = g.Count(), // The count of items in this group
                                AddedDate = g.First().AddedAt,
                                PhysicalRemarks = g.First().PhysicalRemarks,
                                Items = g.ToList() // The list of items for this group
                            })
                            .OrderByDescending(x => x.SampleCheckId) // Ensure the groups themselves are sorted by SampleCheckId
                            .ToList();
                return result;
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
           
        }
    }
}
