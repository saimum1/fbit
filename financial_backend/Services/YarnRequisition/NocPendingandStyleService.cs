using System.Text;
using garmentsiq.DapperConnection;
using Microsoft.Extensions.Logging;

namespace garmentsiq.Services
{
    public class NocPendingandStyleService
    {
        private readonly DapperService _dapper;
        private readonly ILogger<NocPendingandStyleService> _logger;

        public NocPendingandStyleService(
            DapperService dapper,
            ILogger<NocPendingandStyleService> logger)
        {
            _dapper = dapper;
            _logger = logger;
        }




        // public async Task<IEnumerable<dynamic>> GetNocPendingListAsync(  string? approvalType = null)
        // {
        //     _logger.LogInformation("Fetching NocPendingList data");
        //     _logger.LogInformation("Fetching NocPendingList data and apporva; type {approvalType}", approvalType);

        //     string? ycstatusColumn = null;
        //     string? dgmstatusColumn = null;
        //     switch (approvalType?.ToUpper())
        //     {
        //         case "YC":
        //             ycstatusColumn = "yrm.YCapprovalStatus";
        //             break;
        //         case "DGM_TECH":
        //             dgmstatusColumn = "yrm.DGMTechapprovalStatus";
        //             break;
        //          //fall through to DGc   

        //     }

        //     var sql =new StringBuilder( @"
        //                     SELECT 
        //                         sm.StlCode, 
        //                         sm.StlDesc AS Style,
        //                         sm.PkD AS KnittStartDate,
        //                         sm.Bur_Name AS BuyerName,
        //                         sm.BuyerId,
        //                         yrm.CreatedDate as RequisitionDate, 

        //                         (SELECT ISNULL(SUM(POQty), 1) 
        //                         FROM MC01.dbo.tbl_Merstlpo
        //                         WHERE StlID = sm.StlCode
        //                         AND PONo <> '-') AS pottlqty,

        //                         (SELECT MIN(ExftyNew)
        //                         FROM MC01.dbo.tbl_Merstlpo AS tbl_Merstlpo_3
        //                         WHERE StlID = sm.StlCode
        //                         AND PONo <> '-') AS ExftyNew,

        //                         (SELECT MAX(ExftyNew)
        //                         FROM MC01.dbo.tbl_Merstlpo AS tbl_Merstlpo_2
        //                         WHERE StlID = sm.StlCode
        //                         AND PONo <> '-') AS lastExftyNew,

        //                         yrm.Status AS NocStatus,
        //                         yrm.Id as NocId


        //                     FROM [Planning_NW].[dbo].[VW_StyleMaster] sm

        //                     LEFT JOIN [Planning_NW].[dbo].[YarnNocList] yrm
        //                         ON yrm.StyleCode = sm.StlCode and yrm.BuyerCode = sm.BuyerId


        //                     ");

        //             if (!string.IsNullOrEmpty(ycstatusColumn))
        //             {
        //                 sql.Append($" AND {ycstatusColumn} IS NOT NULL ");
        //             }

        //              if (!string.IsNullOrEmpty(dgmstatusColumn))
        //             {
        //                 sql.Append($" AND {dgmstatusColumn} IS NOT NULL ");
        //             }


        //          sql.Append(" ORDER BY yrm.CreatedDate DESC");
                

        //     return await _dapper.QueryAsync<dynamic>(
        //         sql.ToString(),
        //         Data.DatabaseConnectionName.Planning

        //     );
        // }





public async Task<IEnumerable<dynamic>> GetNocPendingListAsync(string? approvalType = null)
{
    _logger.LogInformation("Fetching NocPendingList data and approval type {approvalType}", approvalType);

    string? statusColumn = null;

    switch (approvalType?.ToUpper())
    {
        case "YC":
            statusColumn = "yrm.YCapprovalStatus";
            break;

        case "DGM_TECH":
            statusColumn = "yrm.DGMTechapprovalStatus";
            break;

         case "NULL":
            statusColumn = null;
            break;    
    }

    var sql = new StringBuilder(@"
        SELECT 
            sm.StlCode, 
            sm.StlDesc AS Style,
            sm.PkD AS KnittStartDate,
            sm.Bur_Name AS BuyerName,
            sm.BuyerId,
            yrm.CreatedDate as RequisitionDate, 
            yrm.YCapprovalStatus,
            yrm.YCapprvDate,
            yrm.YCappruserid,
            yrm.YCrejectdate,
            yrm.DGMTechappruserid,
            yrm.DGMTechapprovalStatus,
            yrm.DGMTechapprvDate,
            yrm.DGMTechrejectdate,

            (SELECT ISNULL(SUM(POQty), 1) 
             FROM MC01.dbo.tbl_Merstlpo
             WHERE StlID = sm.StlCode
             AND PONo <> '-') AS pottlqty,

            (SELECT MIN(ExftyNew)
             FROM MC01.dbo.tbl_Merstlpo
             WHERE StlID = sm.StlCode
             AND PONo <> '-') AS ExftyNew,

            (SELECT MAX(ExftyNew)
             FROM MC01.dbo.tbl_Merstlpo
             WHERE StlID = sm.StlCode
             AND PONo <> '-') AS lastExftyNew,

            yrm.Status AS NocStatus,
            yrm.Id as NocId

        FROM [Planning_NW].[dbo].[VW_StyleMaster] sm
        LEFT JOIN [MC02].[dbo].[YarnNocList] yrm
            ON yrm.StyleCode = sm.StlCode 
            AND yrm.BuyerCode = sm.BuyerId

        WHERE 1=1
    ");

    // 🔥 ONLY THIS PART CONTROLS FILTERING
    if (!string.IsNullOrEmpty(statusColumn) || statusColumn != null)
    {
        sql.Append($" AND {statusColumn} IS NOT NULL ");
    }

    sql.Append(" ORDER BY yrm.CreatedDate DESC");

    return await _dapper.QueryAsync<dynamic>(
        sql.ToString(),
        Data.DatabaseConnectionName.Planning
    );
}



  public async Task<dynamic?> GetNocApprovalTypeAsync(int userId)
                {
                    try
                    {
                        // Fetch the record by userId (or adjust column as needed)
                        return await _dapper.QueryFirstOrDefaultAsync<dynamic>(
                            "SELECT * FROM [MC02].[dbo].[NocApprovalSettings] WHERE USerId = @UserId",  // make sure column is correct
                            Data.DatabaseConnectionName.Planning,
                            new { UserId = userId }  
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to fetch NOC for user {UserId}", userId);
                        throw;
                    }
                }





        public async Task<IEnumerable<dynamic>> GetBuyerListAsync()
        {
            _logger.LogInformation("Fetching BuyerList data");

            string sql = @"
                    SELECT 
                        Bur_Code AS BuyerId,
                        Bur_Name AS BuyerName
                    FROM [Planning_NW].[dbo].[VW_Buyerlist]


                    ";
            return await _dapper.QueryAsync<dynamic>(
                sql,
                Data.DatabaseConnectionName.Planning

            );
        }



        public async Task<IEnumerable<dynamic>> GetBuyerWiseStyleListAsync(int buyerId)
        {
            _logger.LogInformation("Fetching BuyerList data");

            string sql = @"
                    SELECT DISTINCT 
                        BuyerId AS BuyerId,
                        Bur_Name AS BuyerName,
                        SupName as SupplierName,
                        StlCode AS StyleCode,
                        StlDesc AS StyleName,
                        StlQty as StyleQty
                    FROM [Planning_NW].[dbo].[VW_StyleMaster]
                    WHERE BuyerId = @BuyerId


                    ";
            return await _dapper.QueryAsync<dynamic>(
                sql,
                Data.DatabaseConnectionName.Planning,
                new { BuyerId = buyerId }

            );
        }




        public async Task<IEnumerable<dynamic>> GetCompanyListAsync()
        {
            _logger.LogInformation("Fetching CompanyList data");

            string sql = @"
                    SELECT DISTINCT 
                        CompID AS CompanyId,
                        Comp_Name AS CompanyName,
                        ShortForm AS ShortForm
                    FROM [Planning_NW].[dbo].[VW_Company]
                


                    ";
            return await _dapper.QueryAsync<dynamic>(
                sql,
                Data.DatabaseConnectionName.Planning, null
            );
        }

    }
}
