using garmentsiq.DapperConnection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace garmentsiq.Services
{
    public class NocFormService
    {
        private readonly DapperService _dapper;
        private readonly ILogger<NocFormService> _logger;

        public NocFormService(
            DapperService dapper,
            ILogger<NocFormService> logger)
        {
            _dapper = dapper;
            _logger = logger;
        }
        public async Task<IEnumerable<dynamic>> GetSubCategoryListAsync(
            int? stlid = null)
        {
            _logger.LogInformation("Fetching NocPendingList data");

            string sql = @"
                     Select 
                    cst.StlID as styleid, cst.AdditInfo as usefor, cst.TotalReqqty as consumption_lbs,
                    sb.Sbcat_Desc as subcatname,cst.SbCatID as subcatid,cst.slno as constslid,
                    clr.Clr_Desc as colorname,clr.Clr_Code as colorid,
                        ISNULL(grn.RecvQty, 0) AS TotalRcvQty,
                        ISNULL(grn.FocQty, 0) AS totalFocQty

                    FROM [MC01].[dbo].[tbConsItem] cst
                    LEFT JOIN [MC01].[dbo].[Set_Sbcat] sb
                        ON sb.Sbcat_Code = cst.SbCatID
                    LEFT JOIN [MC01].[dbo].[Set_Color] clr
                     ON clr.Clr_Code = cst.ColorID
                    Left join [MC01].[dbo].[Set_Mcat] smcat
                     on smcat.Mcat_Code = sb.Mcat_Id
                    LEFT JOIN (
                        select SbCatID,
                        ISNULL(SUM(RcvQty), 0) as RecvQty,
                        ISNULL(SUM(FocQty), 0) as FocQty
                        FROM [Planning_NW].[dbo].[VW_GRN]
                        where stlcod = @stlid
                        group by SbCatID
                    ) grn
                    ON grn.SbCatID = cst.SbCatID
                    where cst.StlID = @stlid and smcat.MstCatid = 1 


                    ";


            return await _dapper.QueryAsync<dynamic>(
                sql,
                Data.DatabaseConnectionName.Planning,
                new
                {
                    stlid = stlid
                }

            );
        }








        public async Task<IEnumerable<dynamic>> GetSizeWisePcsAsync(
                   int? stlid = null)
        {
            _logger.LogInformation("Fetching size wise pcs by style data");


            string sql = @"
              select cnh.Slno,cnh.SizCod, cnh.StlCod ,cnh.ColorCod,cnh.TTlQty as total_qty, sz.Siz_Desc as size_name, sc.Clr_Desc as color_name
  from [MC01].[dbo].[tbConsSiz] cnh
  left join [MC01].[dbo].[Set_Size] sz on sz.Siz_Code = cnh.SizCod
  left join [MC01].[dbo].[Set_Color] sc on sc.Clr_Code  = cnh.ColorCod
  where cnh.StlCod =@stlid";

            return await _dapper.QueryAsync<dynamic>(
                sql,
                Data.DatabaseConnectionName.Planning,
                new
                {
                    stlid = stlid
                }

            );
        }


        public async Task<IEnumerable<dynamic>> GetPartsAndProcessWastageAsync()
        {
            _logger.LogInformation("Fetching both PartsList and ProcessWastage");

            try
            {

                string sql1 = @"
                SELECT PartID AS ID,
                   PartName AS Name,
                   Value AS Qty
            FROM [MC02].[dbo].[GMTPartsList]";

                var partsname = await _dapper.QueryAsync<dynamic>(
                    sql1,
                    Data.DatabaseConnectionName.Planning);

                // Get Process Wastage
                string sql2 = @"
                SELECT ProcessWastageID AS ID,
                   ProcessWastageName AS Name,
                   PercentValue, 
                   Lot
               FROM [MC02].[dbo].[GMTProcessWastage]
            ";

                var wastagename = await _dapper.QueryAsync<dynamic>(
                    sql2,
                    Data.DatabaseConnectionName.Planning);



                return new List<dynamic> { new { Parts = partsname.ToList(), Processes = wastagename.ToList() } };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch parts and process wastage");
                throw;
            }
        }












        public async Task SaveNocFormDataAsync(
            int styleId,
            int colorId,
            JsonElement sizeWisePcs,
            JsonElement partsList,
            JsonElement processWastage,
            int buyerid,
            int createdBy,
            JsonElement noclbs)
        {
            try
            {



                string noclist = @"
                                INSERT INTO [MC02].[dbo].[YarnNocList]
                                (StyleCode, BuyerCode, status, CreatedDate, CreatedBy ,YCapprovalStatus, YCapprvDate)
                                VALUES (@StyleID, @BuyerID, @Value, GETDATE(), @CreatedBy, 'PENDING', GETDATE());
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int nocid = await _dapper.QueryFirstOrDefaultAsync<int>(
                     noclist,
                     Data.DatabaseConnectionName.Planning,
                     new
                     {
                         StyleID = styleId,
                         BuyerID = buyerid,
                         Value = "PENDING",
                         CreatedBy = createdBy
                     });




                // ===============================
                // 1️⃣ INSERT NOC LBS
                // ===============================
                var dataList = noclbs.EnumerateArray().Select(noc => new
                {
                    StyleID = styleId,
                    BuyerId = buyerid,
                    SubcatId = noc.GetProperty("subcatid").GetInt32(),
                    colorid = noc.GetProperty("colorid").GetInt32(),
                    ConsumptionId = noc.GetProperty("constslid").GetInt32(),
                    NocLbsQty = noc.TryGetProperty("noc_lbs", out var lbs) ? lbs.GetDecimal() : 0m,
                    CreatedBy = createdBy,
                    YarnNocListId = nocid
                }).ToList();


                string noclbsze = @"
                            INSERT INTO [MC02].[dbo].[NocYarnLbs]
                            (StyleID, BuyerId, SubcatId, ConsumptionId,ColorId,NocLbsQty, CreatedDate, CreatedBy,YarnNocListId)
                            VALUES (@StyleID, @BuyerId, @SubcatId, @ConsumptionId,@colorid, @NocLbsQty, GETDATE(), @CreatedBy,@YarnNocListId);";

                await _dapper.ExecuteAsync(noclbsze, Data.DatabaseConnectionName.Planning, dataList);



                // ===============================
                // 1️⃣ INSERT SIZE WISE PCS
                // ===============================
                foreach (var size in sizeWisePcs.EnumerateArray())
                {
                    int sizeId = size.GetProperty("SizCod").GetInt32();

                    decimal dzwt = size.TryGetProperty("dzwt", out var dzwtProp)
                        ? dzwtProp.GetDecimal()
                        : 0;

                    string sqlSize = @"
                                INSERT INTO [MC02].[dbo].[NocSizeWisePcs]
                                (StyleID, ColorId, SizeNameId, DzWt, CreatedDate, CreatedBy,YarnNocListId)
                                VALUES (@StyleID, @ColorId, @SizeNameId, @DzWt, GETDATE(), @CreatedBy,@YarnNocListId);";

                    await _dapper.ExecuteAsync(
                        sqlSize,
                        Data.DatabaseConnectionName.Planning,
                        new
                        {
                            StyleID = styleId,
                            ColorId = colorId,
                            SizeNameId = sizeId,
                            DzWt = dzwt,
                            CreatedBy = createdBy,
                            YarnNocListId = nocid
                        }
                    );
                }

                // ===============================
                // 2️⃣ INSERT PARTS LIST
                // ===============================
                foreach (var part in partsList.EnumerateArray())
                {
                    int partId = part.GetProperty("id").GetInt32();

                    decimal value = part.TryGetProperty("value", out var valueProp)
                        ? valueProp.GetDecimal()
                        : 0;

                    string sqlPart = @"
                                INSERT INTO [MC02].[dbo].[NocPartsList]
                                (StyleID, PartID, Value, CreatedDate, CreatedBy,YarnNocListId)
                                VALUES (@StyleID, @PartID, @Value, GETDATE(), @CreatedBy,@YarnNocListId);";

                    await _dapper.ExecuteAsync(
                        sqlPart,
                        Data.DatabaseConnectionName.Planning,
                        new
                        {
                            StyleID = styleId,
                            PartID = partId,
                            Value = value,
                            CreatedBy = createdBy,
                            YarnNocListId = nocid
                        }
                    );
                }

                // ===============================
                // 3️⃣ INSERT PROCESS WASTAGE
                // ===============================
                foreach (var proc in processWastage.EnumerateArray())
                {
                    int processId = proc.GetProperty("id").GetInt32();

                    decimal? percent = proc.TryGetProperty("percent", out var percentProp)
                        && percentProp.ValueKind != JsonValueKind.Null
                            ? percentProp.GetDecimal()
                            : (decimal?)null;

                    int? lot = proc.TryGetProperty("lot", out var lotProp)
                        && lotProp.ValueKind != JsonValueKind.Null
                            ? lotProp.GetInt32()
                            : (int?)null;

                    string sqlProc = @"
                                INSERT INTO [MC02].[dbo].[NocProcessWastage]
                                (StyleID, ProcessWastageID, PercentValue, Lot, CreatedDate, CreatedBy,YarnNocListId)
                                VALUES (@StyleID, @ProcessWastageID, @PercentValue, @Lot, GETDATE(), @CreatedBy,@YarnNocListId);";

                    await _dapper.ExecuteAsync(
                        sqlProc,
                        Data.DatabaseConnectionName.Planning,
                        new
                        {
                            StyleID = styleId,
                            ProcessWastageID = processId,
                            PercentValue = percent,
                            Lot = lot,
                            CreatedBy = createdBy,
                            YarnNocListId = nocid
                        }
                    );
                }

                _logger.LogInformation(
                    "NOC form data saved successfully for StyleID {StyleID}",
                    styleId
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to save NOC form data for StyleID {StyleID}",
                    styleId
                );
                throw;
            }
        }





        public async Task UpdateNocFormDataAsync(
            int styleId,
            int colorId,
            JsonElement sizeWisePcs,
            JsonElement partsList,
            JsonElement processWastage,
            int buyerid,
            int createdBy,
            JsonElement noclbs,
            int nocid)  // <-- pass existing nocid here
        {
            try
            {
                // ===============================
                // DELETE OLD DATA (if any)
                // ===============================
                string deleteQueries = @"
            DELETE FROM [MC02].[dbo].[NocYarnLbs] WHERE YarnNocListId = @NocId;
            DELETE FROM [MC02].[dbo].[NocSizeWisePcs] WHERE YarnNocListId = @NocId;
            DELETE FROM [MC02].[dbo].[NocPartsList] WHERE YarnNocListId = @NocId;
            DELETE FROM [MC02].[dbo].[NocProcessWastage] WHERE YarnNocListId = @NocId;
        ";

                await _dapper.ExecuteAsync(
                    deleteQueries,
                    Data.DatabaseConnectionName.Planning,
                    new { NocId = nocid }
                );

                // ===============================
                // INSERT NOC LBS
                // ===============================
                var dataList = noclbs.EnumerateArray().Select(noc => new
                {
                    StyleID = styleId,
                    BuyerId = buyerid,
                    SubcatId = noc.GetProperty("subcatid").GetInt32(),
                    ColorId = noc.GetProperty("colorid").GetInt32(),
                    ConsumptionId = noc.GetProperty("constslid").GetInt32(),
                    NocLbsQty = noc.TryGetProperty("noc_lbs", out var lbs) ? lbs.GetDecimal() : 0m,
                    CreatedBy = createdBy,
                    YarnNocListId = nocid
                }).ToList();

                string noclbsze = @"
            INSERT INTO [MC02].[dbo].[NocYarnLbs]
            (StyleID, BuyerId, SubcatId, ConsumptionId, ColorId, NocLbsQty, CreatedDate, CreatedBy, YarnNocListId)
            VALUES (@StyleID, @BuyerId, @SubcatId, @ConsumptionId, @ColorId, @NocLbsQty, GETDATE(), @CreatedBy, @YarnNocListId);";

                await _dapper.ExecuteAsync(noclbsze, Data.DatabaseConnectionName.Planning, dataList);

                // ===============================
                // INSERT SIZE WISE PCS
                // ===============================
                foreach (var size in sizeWisePcs.EnumerateArray())
                {
                    int sizeId = size.GetProperty("SizCod").GetInt32();
                    decimal dzwt = size.TryGetProperty("dzwt", out var dzwtProp) ? dzwtProp.GetDecimal() : 0;

                    string sqlSize = @"
                INSERT INTO [MC02].[dbo].[NocSizeWisePcs]
                (StyleID, ColorId, SizeNameId, DzWt, CreatedDate, CreatedBy, YarnNocListId)
                VALUES (@StyleID, @ColorId, @SizeNameId, @DzWt, GETDATE(), @CreatedBy, @YarnNocListId);";

                    await _dapper.ExecuteAsync(sqlSize, Data.DatabaseConnectionName.Planning, new
                    {
                        StyleID = styleId,
                        ColorId = colorId,
                        SizeNameId = sizeId,
                        DzWt = dzwt,
                        CreatedBy = createdBy,
                        YarnNocListId = nocid
                    });
                }

                // ===============================
                // INSERT PARTS LIST
                // ===============================
                foreach (var part in partsList.EnumerateArray())
                {
                    int partId = part.GetProperty("id").GetInt32();
                    decimal value = part.TryGetProperty("value", out var valueProp) ? valueProp.GetDecimal() : 0;

                    string sqlPart = @"
                INSERT INTO [MC02].[dbo].[NocPartsList]
                (StyleID, PartID, Value, CreatedDate, CreatedBy, YarnNocListId)
                VALUES (@StyleID, @PartID, @Value, GETDATE(), @CreatedBy, @YarnNocListId);";

                    await _dapper.ExecuteAsync(sqlPart, Data.DatabaseConnectionName.Planning, new
                    {
                        StyleID = styleId,
                        PartID = partId,
                        Value = value,
                        CreatedBy = createdBy,
                        YarnNocListId = nocid
                    });
                }

                // ===============================
                // INSERT PROCESS WASTAGE
                // ===============================
                foreach (var proc in processWastage.EnumerateArray())
                {
                    int processId = proc.GetProperty("id").GetInt32();
                    decimal? percent = proc.TryGetProperty("percent", out var percentProp) && percentProp.ValueKind != JsonValueKind.Null
                                        ? percentProp.GetDecimal() : (decimal?)null;
                    int? lot = proc.TryGetProperty("lot", out var lotProp) && lotProp.ValueKind != JsonValueKind.Null
                               ? lotProp.GetInt32() : (int?)null;

                    string sqlProc = @"
                INSERT INTO [MC02].[dbo].[NocProcessWastage]
                (StyleID, ProcessWastageID, PercentValue, Lot, CreatedDate, CreatedBy, YarnNocListId)
                VALUES (@StyleID, @ProcessWastageID, @PercentValue, @Lot, GETDATE(), @CreatedBy, @YarnNocListId);";

                    await _dapper.ExecuteAsync(sqlProc, Data.DatabaseConnectionName.Planning, new
                    {
                        StyleID = styleId,
                        ProcessWastageID = processId,
                        PercentValue = percent,
                        Lot = lot,
                        CreatedBy = createdBy,
                        YarnNocListId = nocid
                    });
                }

                _logger.LogInformation(
                    "NOC form data updated successfully for StyleID {StyleID}, NocID {NocID}",
                    styleId,
                    nocid
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to update NOC form data for StyleID {StyleID}, NocID {NocID}",
                    styleId,
                    nocid
                );
                throw;
            }
        }












        public async Task UpdateApprovalSystem(int createdBy, int userId, string? approvalType)
        {
            try
            {
                // Ensure ApprovalType is not null (fallback to empty string or default value)
                var safeApprovalType = approvalType ?? string.Empty;

                _logger.LogInformation(
                    "Updating approval settings for user {UserId} with ApprovalType {ApprovalType}",
                    userId,
                    safeApprovalType
                );

                // Upsert query using MERGE (SQL Server)
                string sql = @"
                        MERGE [MC02].[dbo].[NocApprovalSettings] AS target
                        USING (SELECT @UserId AS UserId) AS source
                        ON target.UserId = source.UserId
                        WHEN MATCHED THEN 
                            UPDATE SET 
                                ApprovalType = @ApprovalType,
                                CreatedDate = GETDATE(),
                                CreatedBy = @CreatedBy
                        WHEN NOT MATCHED THEN
                            INSERT (UserId, ApprovalType, CreatedDate, CreatedBy)
                            VALUES (@UserId, @ApprovalType, GETDATE(), @CreatedBy);
                    ";

                await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Planning,
                    new
                    {
                        UserId = userId,
                        ApprovalType = safeApprovalType,
                        CreatedBy = createdBy
                    }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to update approval settings for user {UserId}",
                    userId
                );
                throw;
            }
        }





      public async Task<string> NocApprovalChangeAsync(
    int createdBy,
    string? approvalType,
    int? nocid,
    string? usertype)
{
    if (string.IsNullOrEmpty(approvalType))
        return "Approval status is required.";

    if (string.IsNullOrEmpty(usertype))
        return "User type is required.";

    // 🔹 Get current approval state
    var current = await _dapper.QueryFirstOrDefaultAsync<dynamic>(
        @"SELECT YCapprovalStatus, DGMTechapprovalStatus 
          FROM [MC02].[dbo].[YarnNocList]
          WHERE Id = @NocId",
        Data.DatabaseConnectionName.Planning,
        new { NocId = nocid }
    );

    if (current == null)
        return "NOC record not found.";

    string ycStatus = current.YCapprovalStatus ?? "PENDING";
    string dgmStatus = current.DGMTechapprovalStatus ?? "PENDING";

    string sql = "";
    string message = "";

    // ====================================================
    // 🔹 YC LEVEL
    // ====================================================
    if (usertype.ToUpper() == "YC")
    {
        sql = @"
        UPDATE [MC02].[dbo].[YarnNocList]
        SET 
            YCapprovalStatus = @ApprovalType,
            YCappruserid = @CreatedBy,
            YCapprvDate = CASE WHEN @ApprovalType = 'APPROVED' THEN GETDATE() ELSE NULL END,
            YCrejectdate = CASE WHEN @ApprovalType = 'REJECTED' THEN GETDATE() ELSE NULL END,

            DGMTechapprovalStatus = 'PENDING',
            DGMTechappruserid = NULL,
            DGMTechapprvDate = NULL,
            DGMTechrejectdate = NULL

        WHERE Id = @NocId
        ";

        message = approvalType == "APPROVED"
            ? "YC approved successfully. Waiting for DGM approval."
            : "YC rejected. Approval cycle reset.";
    }

    // ====================================================
    // 🔹 DGM LEVEL
    // ====================================================
    else if (usertype.ToUpper() == "DGM_TECH")
    {
        // 🚫 If YC not approved yet
        if (ycStatus != "APPROVED")
            return "Waiting for YC approval.";

        sql = @"
        UPDATE [MC02].[dbo].[YarnNocList]
        SET 
            DGMTechapprovalStatus = @ApprovalType,
            DGMTechappruserid = @CreatedBy,
            DGMTechapprvDate = CASE WHEN @ApprovalType = 'APPROVED' THEN GETDATE() ELSE NULL END,
            DGMTechrejectdate = CASE WHEN @ApprovalType = 'REJECTED' THEN GETDATE() ELSE NULL END,

            YCapprovalStatus = CASE 
                WHEN @ApprovalType = 'REJECTED' THEN 'PENDING'
                ELSE YCapprovalStatus
            END,
            YCappruserid = CASE 
                WHEN @ApprovalType = 'REJECTED' THEN NULL
                ELSE YCappruserid
            END,
            YCapprvDate = CASE 
                WHEN @ApprovalType = 'REJECTED' THEN NULL
                ELSE YCapprvDate
            END,
            YCrejectdate = CASE 
                WHEN @ApprovalType = 'REJECTED' THEN NULL
                ELSE YCrejectdate
            END

        WHERE Id = @NocId
        ";

        message = approvalType == "APPROVED"
            ? "DGM approved successfully. Process completed."
            : "DGM rejected. Sent back to YC for re-approval.";
    }
    else
    {
        return "Invalid user type.";
    }

    await _dapper.ExecuteAsync(
        sql,
        Data.DatabaseConnectionName.Planning,
        new
        {
            CreatedBy = createdBy,
            ApprovalType = approvalType,
            NocId = nocid
        }
    );

    return message;
}






        public async Task<object> GetNocByIdAsync(int nocId)
        {
            try
            {
                // 1️⃣ Fetch header
                var header = await _dapper.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT * FROM YarnNocList WHERE Id = @NocId",
                    Data.DatabaseConnectionName.Planning,
                    new { NocId = nocId }
                );

                if (header == null) throw new Exception("Header is null");
                // Or throw an exception if not found

                // 2️⃣ Fetch Yarn LBS
                var yarn = await _dapper.QueryAsync<dynamic>(
                    "SELECT * FROM NocYarnLbs WHERE YarnNocListId = @NocId",
                    Data.DatabaseConnectionName.Planning,
                    new { NocId = nocId }
                );

                // 3️⃣ Fetch Size-wise PCS
                var size = await _dapper.QueryAsync<dynamic>(
                    "SELECT * FROM NocSizeWisePcs WHERE YarnNocListId = @NocId",
                    Data.DatabaseConnectionName.Planning,
                    new { NocId = nocId }
                );

                // 4️⃣ Fetch Parts List
                var parts = await _dapper.QueryAsync<dynamic>(
                    "SELECT * FROM NocPartsList WHERE YarnNocListId = @NocId",
                    Data.DatabaseConnectionName.Planning,
                    new { NocId = nocId }
                );

                // 5️⃣ Fetch Process Wastage
                var process = await _dapper.QueryAsync<dynamic>(
                    "SELECT * FROM NocProcessWastage WHERE YarnNocListId = @NocId",
                    Data.DatabaseConnectionName.Planning,
                    new { NocId = nocId }
                );



                // 6️⃣ Combine into single object
                return new
                {
                    header,
                    yarn,
                    size,
                    parts,
                    process
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch NOC by ID {NocId}", nocId);
                throw;
            }
        }













    }
}
