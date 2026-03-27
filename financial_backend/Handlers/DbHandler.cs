using DocumentFormat.OpenXml.Drawing.ChartDrawing;
using garmentsiq.DapperConnection;
using garmentsiq.Data;
using garmentsiq.Factories;
using garmentsiq.Logger;
using garmentsiq.Models.EntryModels;
using garmentsiq.Models.InfoModels;
using garmentsiq.Models.StyleModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace garmentsiq.Handlers
{
    public class DbHandler
    {
        private readonly DapperService _dp;
        private readonly IDapperContextFactory _dapperFactory;

        public DbHandler( DapperService dapperService, IDapperContextFactory dapperContextFactory)
        {
            _dp = dapperService;
            _dapperFactory = dapperContextFactory;
        }

        #region Style
        public async Task<List<StyleListModel>?> GetStyleList(string? style, DateTime? pcdFrom, DateTime? pcdTo)
        {
            try
            {
                List<StyleListModel> Result = new List<StyleListModel>();
                const string Query = @"
                    SELECT 
                        ocb.OCBID,
                        ocb.BuyerStyleName,
                        dates.MinExfDt,
                        dates.PCD,
                        cm.ContactName
                    FROM tblOrderCapacityBooking ocb
                    LEFT JOIN (
                        SELECT 
                            MIN(pob.Exfydate) AS MinExfDt,
                            MIN(pob.PCD) AS PCD,
                            pob.OCBID
                        FROM tblPOBreakDown pob
                        GROUP BY pob.OCBID
                    ) dates ON ocb.OCBID = dates.OCBID
                    LEFT JOIN StyleMaster sm ON sm.StyleID = ocb.StyleID
                    LEFT JOIN Contact_Master cm ON cm.ContactID = sm.ContactID
                    WHERE
                        (ocb.BuyerStyleName = @Style)
                    OR ( dates.PCD >= @PcdFrom AND  dates.PCD <= @PcdTo);";
                var data = await _dp.QueryAsync<StyleListModel>(Query, DatabaseConnectionName.Woven, new { Style = style, PcdFrom = pcdFrom, PcdTo = pcdTo });
                return data.ToList();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }

        public async Task<StyleInfoModel?> GetStyleInfo(string OCBID)
        {
            try
            {
                StyleInfoModel Data = new StyleInfoModel();
                const string Query = @"
                                        select 
                                            ocb.OCBID,
                                            ocb.BuyerStyleName,
                                            ocb.OCDate,
                                            ocb.AddedBy as Merchant,
                                            ocb.Department,
                                            ocb.Season,
                                            cm.ContactName,
                                            podata.MinExfDt,
                                            podata.PCD,
                                            podata.OrderQty,
                                            sm.StyleDescription,
	                                        remarksData.PhysicalRemarks
                                            from tblOrderCapacityBooking ocb
                                            left join StyleMaster sm on sm.StyleID=ocb.StyleID
                                            left join Contact_Master cm on cm.ContactID=sm.ContactID
                                            left join 
                                                (
                                                    SELECT 
                                                        MIN(pob.Exfydate) AS MinExfDt,
                                                        MIN(pob.PCD) AS PCD,
                                                        sum(pob.[OrderQty]) as OrderQty,
                                                        pob.OCBID
                                                    FROM tblPOBreakDown pob
                                                    GROUP BY pob.OCBID
                                                ) podata on podata.OCBID= ocb.OCBID
	                                        left join
	                                        (
		                                        select top 1
			                                        OCBID,
			                                        PhysicalRemarks
			                                        from SampleCheckMaster 
			                                        where OCBID=@ocbid
			                                        order  by AddedAt desc
	                                        ) remarksData on remarksData.OCBID= ocb.OCBID
                                            where ocb.OCBID= @ocbid;";
                var data = await _dp.QueryAsync<StyleInfoModel>(Query, DatabaseConnectionName.Woven, new { ocbid = OCBID });
                return data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }
        #endregion

        #region Category
        public async Task<List<CategoryModel>?> AllCategoryList()
        {
            try
            {
                const string Query = @"
                   select distinct
	                    ac.CommonEventCatID ID,
	                    ac.CommonEventCatName Name,
	                    'MainCat' type
	                    from tblAmanCostingItem ac
	                    where ac.CommonEventCatID is not null
                    union all

                    select distinct 
	                    ac.ItemGroupId  ID,
	                    ac.ItemGroupName Name,
	                    'SubCat' type
	                    from tblAmanCostingItem ac
	                    where ac.ItemGroupId is not null;";
                var Data = await _dp.QueryAsync<CategoryModel>(Query, DatabaseConnectionName.Woven);

                return Data.ToList();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }
        #endregion

        #region Info
        public async Task<List<BomInfoModel>?> GetBomInfosAsync(string OCBID)
        {
            try
            {
                const string Query = @"
                   select
	                    bm.BOMID,
	                    aci.CommonEventCatID as MainCatId,
	                    aci.CommonEventCatName as MainCatName,
	                    aci.ItemGroupId SubCatId,
	                    aci.ItemGroupName SubCat,
	                    bd.UOM,
	                    sum(bd.RequiredQty) as ReqQty,
	                    sum(wd.BookedQty) as BookedQty,
	                    sum(pd.PIValue) as PiValue,
	                    sum(gd.total) as RcvQty,
	                    sum(id.IssueQty) as IssueQty
	                    from tblBOMMaster bm
	                    left join tblBOMDetails bd on bd.BOMID=bm.BOMID
	                    left join tblAmanCostingItem aci on aci.ItemGroupId= bd.ItemGroupId
	                    left join workOrderDetail wd on wd.BOMID= bd.BOMID and wd.ItemGroupId=bd.ItemGroupId
	                    left join PIdetails pd on pd.BOMID=bd.BOMID and pd.ItemGroupId= bd.ItemGroupId
	                    left join AmanInventory.dbo.GRNDetails gd on gd.OCBID=bm.OCBID and gd.ItemGroupId= bd.ItemGroupId
	                    left join AmanInventory.dbo.IssueDetails id on id.OCBID=bm.OCBID and id.ItemGroupId= bd.ItemGroupId
	                    where bm.OCBID=@ocbid and aci.ItemCategoryID <>4
	                    group by
		                    bm.OCBID,
		                    aci.ItemGroupId,
		                    aci.ItemGroupName,
		                    bd.UOM,
		                    aci.CommonEventCatID,
		                    aci.CommonEventCatName,
		                    bm.BOMID;";
                var Data = await _dp.QueryAsync<BomInfoModel>(Query, DatabaseConnectionName.Woven, new { ocbid = OCBID });

                return Data.ToList();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }

        public async Task<List<BomRawInfoModel>?> GetBomAsync(string OCBID)
        {
            try
            {
                const string Query = @"
                   select
	                    bm.OCBID,
	                    aci.CommonEventCatName as MainCat,
	                    aci.ItemGroupName as SubCat,
	                    bd.Color,
	                    bd.Size,
	                    bd.GarmentsQty,
	                    (select Fabric_Details from tblFabricDetail where bd.Construction=Fabric_ID) as Construction,
	                    (select Fabric_Details from tblFabricDetail where bd.Compusition=Fabric_ID) as Compusition,
	                    bd.Height,
	                    bd.Shade,
	                    bd.Line,
	                    bd.Ply,
	                    bd.RequiredQty,
	                    bd.RequiredQtyWO,
	                    (select Fabric_Details from tblFabricDetail where bd.FabricWeaving=Fabric_ID) as Weaving,
	                    bd.GSMBW,
	                    bd.FabricBWGSM,
	                    bd.Cutablewidth as CWidth,
	                    bd.ShrinkageLength

	                    from tblBOMMaster bm
	                    left join tblBOMDetails bd on bm.BOMID= bd.BOMID
	                    left join tblAmanCostingItem aci on aci.ItemGroupId= bd.ItemGroupId
	                    where bm.OCBID=@ocbid;";
                var Data = await _dp.QueryAsync<BomRawInfoModel>(Query, DatabaseConnectionName.Woven, new { ocbid = OCBID });

                return Data.ToList();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }

        public async Task<ImageDescriptionModel?> GetImageNameAsync(string OCBID)
        {
            try
            {
                const string Query = @"
                   select
	                    ocb.StyleID,
	                    bsuh.FileName,
	                    bsuh.HistoryDate
	                    from tblOrderCapacityBooking ocb
	                    left join BriefSheetUploadHistory bsuh on bsuh.StyleID= ocb.StyleID
	                    where bsuh.FileType='Image' and ocb.OCBID=@ocbid";
                var Data = await _dp.QueryAsync<ImageDescriptionModel>(Query, DatabaseConnectionName.Woven, new { ocbid = OCBID });
                Data=Data.OrderByDescending(x=> x.HistoryDate).ToList();
                return Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }

        public async Task<List<PoMOdel>?> GetPoAsync(string OCBID)
        {
            try
            {
                const string Query = @"
                                select 
	                                pob.POName,
	                                pob.Exfydate,
	                                pob.OrderQty
	                                from tblPOBreakDown pob
	                                where pob.OCBID=@ocbid";
                var Data = await _dp.QueryAsync<PoMOdel>(Query, DatabaseConnectionName.Woven, new { ocbid = OCBID });
                return Data.ToList();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }

        public async Task<ConsumptionModel?> GetConsumptionAsync(string OCBID)
        {
            try
            {
                const string Query = @"
                               select	
	                                ocb.OCBID,
	                                ocb.StyleID,
	                                ccm.ConsumptionID,
	                                ccm.AddedDate
	                                from tblOrderCapacityBooking ocb
	                                left join tblCADConsumptionMst ccm on ccm.StyleID= ocb.StyleID
	                                where ocb.OCBID= @ocbid;";
                var Data = await _dp.QueryAsync<ConsumptionModel>(Query, DatabaseConnectionName.Woven, new { ocbid = OCBID });
                return Data.OrderByDescending(x=> x.AddedDate).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }
        #endregion

        #region MissingExtraEntry

        public async Task<int?> GetSampleCheckId()
        {
            try
            {
                const string Query = @"
                      select max(id) from SampleCheckMaster;";
                var data = await _dp.QueryAsync<int>(Query, DatabaseConnectionName.Woven, new { });
                return data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);   
                return null;
            }
        }

        public async Task<bool> InsertMissingExtraItem(MissingExtraEntryModel missingExtraEntryModel)
        {

            try
            {
                string query2 = @"
                     INSERT INTO SampleCheckMaster
                    (OCBID, PhysicalRemarks, AddedBy, AddedAt)
                    VALUES (@ocbid, @PhysicalRemarks, @AddedBy, @AddedAt );";

                var result2 = await _dp.ExecuteAsync(query2,
                    Data.DatabaseConnectionName.Woven,
                    new
                    {
                        ocbid = missingExtraEntryModel.OCBID,
                        PhysicalRemarks = missingExtraEntryModel.PhysicalRemarks,
                        AddedBy = missingExtraEntryModel.AddedBy,
                        AddedAt = DateTime.Now
                    });
                int SampleCheckId = await GetSampleCheckId() ?? 0;

                if (missingExtraEntryModel.MissingExtraItems != null)
                {
                    foreach (var item in missingExtraEntryModel.MissingExtraItems) 
                    {
                    string query = @"
                   INSERT INTO SampleCheckDetails
                    (SampleCheckId, MainCatId, SubCatId, Remarks, Color, CheckType, Qty, AddedBy, AddedAt)
                    VALUES (@sampleCheckId, @MainCatId, @SubCatId, @Remarks, @Color,  @CheckType,@Qty, @AddedBy, @AddedAt );";

                    var result = await _dp.ExecuteAsync(query,
                        Data.DatabaseConnectionName.Woven,
                        new
                        {
                            sampleCheckId = SampleCheckId,
                            MainCatId = item.MainCatId,
                            SubCatId = item.SubCatId,
                            Remarks = item.remarks,
                            Color=item.color,
                            CheckType= item.type,
                            Qty=item.qty,
                            AddedBy= item.AddedBy,
                            AddedAt= DateTime.Now
                        });
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return false;
            }
        }

        public async Task<List<MissingExtraItemHistoryModel>?> GetMissingExtraItemHistory(string OCBID)
        {
            try
            {
                const string Query = @"select 
	                                    sm.OCBID,
                                        sm.Id,
	                                    sm.PhysicalRemarks,
	                                    sm.AddedAt,
	                                    sm.AddedBy,
	                                    sd.MainCatId,
	                                    aci.CommonEventCatName as MainCat,
	                                    sd.SubCatId,
	                                    aci.ItemGroupName  as SubCat,
	                                    sd.Color,
	                                    sd.Qty,
	                                    sd.Remarks,
	                                    sd.CheckType
	                                    from SampleCheckMaster SM
	                                    left join SampleCheckDetails sd on sm.Id= sd.SampleCheckId
	                                    left join tblAmanCostingItem aci on aci.ItemGroupId= sd.SubCatId 
	                                    where sm.OCBID=@ocbid";
                var data = await _dp.QueryAsync<MissingExtraItemHistoryModel>(Query, DatabaseConnectionName.Woven, new { ocbid=OCBID });
                return data.ToList();
            }
            catch (Exception ex)
            {
                LogHandler.WriteErrorLog(ex);
                return null;
            }
        }
        #endregion
    }
}
