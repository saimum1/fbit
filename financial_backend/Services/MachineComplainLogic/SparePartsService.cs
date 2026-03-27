using Dapper;
using DocumentFormat.OpenXml.Drawing.Charts;
using garmentsiq.DapperConnection;
using garmentsiq.Dto;
using garmentsiq.Models;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Threading.Tasks;

namespace garmentsiq.Services
{
    public class SparePartsService
    {
        private readonly DapperService _dapper;
        private readonly MachineService _machineService;

        private readonly MachineComplainService _service;

        private readonly ILogger<SparePartsService> _logger;

        public SparePartsService(
            DapperService dapper,
            ILogger<SparePartsService> logger,
            MachineComplainService service,
            MachineService machineService
            )
        {
            _dapper = dapper;
            _logger = logger;
            _service = service;
            _machineService = machineService;
        }

        // 1. Get Waiting List










        public async Task<IEnumerable<SparePartsDto>> GetAllPartsAsync()
        {
            try
            {
                string sql = @"
                    SELECT 
                        PartId,
                        Parts,
                        IsActive,
                        CrDt,
                        CrBy,
                        EditDt,
                        EditBy
                    FROM SpareParts
                    WHERE IsActive = 1
                    ORDER BY Parts;
                ";

                var result = await _dapper.QueryAsync<SparePartsDto>(
                    sql,
                    Data.DatabaseConnectionName.Maintenance
                );

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching spare parts");
                return Array.Empty<SparePartsDto>();
            }
        }








        public async Task<bool> SaveRepairInfoAsync(RepairInfoDto dto)
        {
            try
            {
                // Insert into RepairInfo table and get the inserted RepairId
                string repairSql = @"
            INSERT INTO RepairInfo
                (CompId, DamagePart, ProblemDescription, AvailableInHouse, RepairableInHouse, PurchaseNew, PartsPriority, RootCause, ReqDate, IsActive, CrDt, CrBy,Status ,DGMApvStatus,PMApvStatus,TechnicalManagerAppStatus,TechInChargeAppStatus,TechnicalOfficerAppStatus ,MachineID)
            OUTPUT INSERTED.RepairId
            VALUES 
                (@CompId, @DamagePart, @ProblemDescription, @AvailableInHouse, @RepairableInHouse, @PurchaseNew, @PartsPriority, @RootCause, GETDATE(), 1, GETDATE(), @UserId,@Status,'PENDING','PENDING','PENDING','PENDING','PENDING',@MachineID);
        ";

                // This will return the generated RepairId

                var repairId = await _dapper.QueryFirstOrDefaultAsync<int>(
                    repairSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.CompId,
                        dto.DamagePart,
                        dto.ProblemDescription,
                        dto.AvailableInHouse,
                        dto.RepairableInHouse,
                        dto.PurchaseNew,
                        dto.PartsPriority,
                        dto.RootCause,
                        UserId = dto.UserId,
                        Status = "Waiting",
                        MachineID = dto.MachineID
                    }
                );

                // Insert spare parts with the correct RepairId
                if (dto.SpareParts != null && dto.SpareParts.Count > 0)
                {
                    string spareSql = @"
                INSERT INTO SparePartsInfo
                    (RepairId, PartId, PartName, Quantity, IsActive, CrDt, CrBy)
                VALUES
                    (@RepairId, @PartId, (SELECT Parts FROM SpareParts WHERE PartId=@PartId), @Qty, 1, GETDATE(), @UserId);
            ";

                    foreach (var sp in dto.SpareParts)
                    {
                        await _dapper.ExecuteAsync(
                            spareSql,
                            Data.DatabaseConnectionName.Maintenance,
                            new { RepairId = repairId, sp.PartId, Qty = sp.Qty, UserId = dto.UserId }
                        );
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving repair info for CompId {CompId}", dto.CompId);
                return false;
            }
        }




        public async Task<bool> UpdateRepairInfoAsync(int repairId, RepairInfoDto dto)
        {
            try
            {
                // 1️⃣ Update RepairInfo table
                string updateRepairSql = @"
            UPDATE RepairInfo
            SET 
                CompId = @CompId,
                DamagePart = @DamagePart,
                ProblemDescription = @ProblemDescription,
                AvailableInHouse = @AvailableInHouse,
                RepairableInHouse = @RepairableInHouse,
                PurchaseNew = @PurchaseNew,
                PartsPriority = @PartsPriority,
                RootCause = @RootCause,
                EditDt = GETDATE(),
                EditBy = @UserId
            WHERE RepairId = @RepairId;
        ";

                await _dapper.ExecuteAsync(
                    updateRepairSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.CompId,
                        dto.DamagePart,
                        dto.ProblemDescription,
                        dto.AvailableInHouse,
                        dto.RepairableInHouse,
                        dto.PurchaseNew,
                        dto.PartsPriority,
                        dto.RootCause,
                        UserId = dto.UserId,
                        RepairId = repairId
                    }
                );

                // 2️⃣ Delete existing spare parts for this RepairId
                string deleteSpareSql = "DELETE FROM SparePartsInfo WHERE RepairId = @RepairId;";
                await _dapper.ExecuteAsync(
                    deleteSpareSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { RepairId = repairId }
                );

                // 3️⃣ Insert updated spare parts
                if (dto.SpareParts != null && dto.SpareParts.Count > 0)
                {
                    string insertSpareSql = @"
                INSERT INTO SparePartsInfo
                    (RepairId, PartId, PartName, Quantity, IsActive, CrDt, CrBy)
                VALUES
                    (@RepairId, @PartId, (SELECT Parts FROM SpareParts WHERE PartId=@PartId), @Qty, 1, GETDATE(), @UserId);
            ";

                    foreach (var sp in dto.SpareParts)
                    {
                        await _dapper.ExecuteAsync(
                            insertSpareSql,
                            Data.DatabaseConnectionName.Maintenance,
                            new { RepairId = repairId, sp.PartId, Qty = sp.Qty, UserId = dto.UserId }
                        );
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating repair info for RepairId {RepairId}", repairId);
                return false;
            }
        }




        public async Task<bool> SoftDeleteRepairInfoAsync(int repairid)
        {
            try
            {
                // Soft delete RepairInfo
                string repairSql = @"
            UPDATE RepairInfo
            SET IsActive = 0, EditDt = GETDATE()
            WHERE RepairId = @repairid;
        ";

                // Soft delete related SparePartsInfo
                string spareSql = @"
            UPDATE SparePartsInfo
            SET IsActive = 0, EditDt = GETDATE()
            WHERE RepairId = @repairid;
        ";

                await _dapper.ExecuteAsync(repairSql, Data.DatabaseConnectionName.Maintenance, new { RepairId = repairid });
                await _dapper.ExecuteAsync(spareSql, Data.DatabaseConnectionName.Maintenance, new { RepairId = repairid });
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error soft deleting RepairInfo RepairId {RepairId}", repairid);
                return false;
            }
        }




        public async Task<List<RepairInfoDto>> GetRepairsWithSparePartsAsync(int compId)
        {
            try
            {
                // Get all repair info for this CompId
                string repairSql = @"
            SELECT 
              RepairId,
    CompId,
    DamagePart,
    ProblemDescription,
    AvailableInHouse,
    RepairableInHouse,
    PurchaseNew,
    PartsPriority,
    RootCause,
    PMApvStatus,
    PMApvDt,
    PMUserId,
    DGMApvStatus,
    DGMApvDt,
    DGMUserId,
    IsReceived,
    RecvDt,
    TechInChargeId,
    Status,
    TechInChargeAppStatus,
    TechInChargeAppDate,

 TechnicalOfficerAppStatus,
                TechnicalOfficerAppDate,
                TechnicalOfficerAppId,
                TechnicalManagerAppStatus,
                TechnicalManagerAppDate,
                TechnicalManagerAppId,
    CrDt,
                CrBy,
                EditDt,
                EditBy,
                StoreDeliveryChallanNo, 
                StoreDeliveryDate,
                StoreSPIssuedPerson,
                StoreissueCreatedById,
                 IsReceived ,
                RecvDt ,
                RecvPersonId ,
                DGMRejectDate ,
                DGMremarks ,

                PMRejectDate ,
                PMremarks ,

                TechnicalOfficerRejectDate ,
                TechnicalOfficerremarks ,

                TechnicalManagerRejectDate ,
                TechnicalManagerremarks,

                TechInChargeRejectDate ,
                TechInChargeremarks 
            FROM RepairInfo
            WHERE CompId = @CompId AND IsActive = 1
            ORDER BY ReqDate DESC
        ";

                var repairs = await _dapper.QueryAsync<RepairInfoDto>(
                    repairSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { CompId = compId }
                );

                var repairList = repairs.ToList();
                if (!repairList.Any()) return repairList;

                // Get all spare parts for these repairs 
                var repairIds = repairList.Select(r => r.RepairId).ToList();

                string spareSql = @"
            SELECT 
                s.RepairId,
                s.PartId,
                s.Quantity AS Qty,
                sp.Parts AS PartsName
            FROM SparePartsInfo s
            INNER JOIN SpareParts sp ON s.PartId = sp.PartId
            WHERE s.RepairId IN @RepairIds AND s.IsActive = 1
        ";


                _logger.LogInformation("Fetching spare parts for RepairIds: {RepairIds}", string.Join(", ", repairIds));
                var spareParts = await _dapper.QueryAsync<SparePartDto>(
                    spareSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { RepairIds = repairIds }
                );



                // Map spare parts to the corresponding RepairInfoDto
                foreach (var repair in repairList)
                {
                    repair.SpareParts = spareParts
                        .Where(sp => sp.RepairId == repair.RepairId)
                        .Select(sp => new SparePartDto
                        {
                            PartId = sp.PartId,
                            Qty = sp.Qty,
                            PartsName = sp.PartsName
                        })
                        .ToList();

                }








                return repairList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching repair info with spare parts for CompId {CompId}", compId);
                return new List<RepairInfoDto>();
            }
        }







        // public async Task<List<RepairInfoDto>> GetRepairsWithSparePartsAllAsync()
        // {
        //     try
        //     {
        //         // Get all repair info for this CompId
        //         string repairSql = @"
        //             SELECT 
        //               RepairId,
        //     CompId,
        //     DamagePart,
        //     ProblemDescription,
        //     AvailableInHouse,
        //     RepairableInHouse,
        //     PurchaseNew,
        //     PartsPriority,
        //     RootCause,
        //     PMApvStatus,
        //     PMApvDt,
        //     PMUserId,
        //     DGMApvStatus,
        //     DGMApvDt,
        //     DGMUserId,
        //     IsReceived,
        //     RecvDt,
        //     TechInChargeId,
        //     Status,
        //     TechInChargeAppStatus,

        //     TechInChargeAppDate,
        //     TechnicalOfficerAppStatus,
        //     TechnicalOfficerAppDate,
        //     TechnicalOfficerAppId,
        //     TechnicalManagerAppStatus,
        //     TechnicalManagerAppDate,
        //     TechnicalManagerAppId
        //             FROM RepairInfo
        //             WHERE  IsActive = 1
        //             ORDER BY ReqDate DESC
        //         ";

        //         var repairs = await _dapper.QueryAsync<RepairInfoDto>(
        //             repairSql,
        //             Data.DatabaseConnectionName.Maintenance

        //         );

        //         var repairList = repairs.ToList();
        //         if (!repairList.Any()) return repairList;

        //         // Get all spare parts for these repairs 
        //         var repairIds = repairList.Select(r => r.RepairId).ToList();

        //         string spareSql = @"
        //             SELECT 
        //                 s.RepairId,
        //                 s.PartId,
        //                 s.Quantity AS Qty,
        //                 sp.Parts AS PartsName
        //             FROM SparePartsInfo s
        //             INNER JOIN SpareParts sp ON s.PartId = sp.PartId
        //             WHERE s.RepairId IN @RepairIds AND s.IsActive = 1
        //         ";


        //         _logger.LogInformation("Fetching spare parts for RepairIds: {RepairIds}", string.Join(", ", repairIds));
        //         var spareParts = await _dapper.QueryAsync<SparePartDto>(
        //             spareSql,
        //             Data.DatabaseConnectionName.Maintenance,
        //             new { RepairIds = repairIds } 
        //         );

        //         // Map spare parts to the corresponding RepairInfoDto
        //         foreach (var repair in repairList)
        //         {
        //             repair.SpareParts = spareParts
        //                 .Where(sp => sp.RepairId == repair.RepairId)
        //                 .Select(sp => new SparePartDto
        //                 {
        //                     PartId = sp.PartId,
        //                     Qty = sp.Qty,
        //                     PartsName = sp.PartsName
        //                 })
        //                 .ToList();
        //         }


        //         var complainData = await _service.GetAllAsync();

        //         var machieneDetails = await _machineService.GetActiveAsync();

        //          _logger.LogInformation("Mapping complain data to repair info for CompId {CompId}", complainData.Count);
        //            foreach (var repair in repairList)
        //         {
        //             var complain = complainData.FirstOrDefault(c => c.CompId == repair.CompId);
        //             if (complain != null)
        //             {
        //                 repair.compliandetails= complain;
        //             }
        //         }


        //             foreach (var machinedetailsx in machieneDetails)
        //         {

        //             foreach(var complain in complainData)
        //                     {

        //                         if (machinedetailsx.MachineId == complain.MachineID)
        //                         {
        //                             complain.MachineDetails = machinedetailsx;
        //                         }

        //                     }

        //         }

        //         return repairList;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error fetching repair info with spare parts for CompId");
        //         return new List<RepairInfoDto>();
        //     }
        // }


        // public async Task<List<RepairInfoDto>> GetRepairsWithSparePartsAllAsync(
        //     RepairApprovalFilterDto dto)
        // {

        //     _logger.LogInformation(
        //         "Fetching repair info with spare parts. ApprovalType: {ApprovalType}",
        //         dto.ApprovalType
        //     );
        //     try
        //     {
        //         // =========================
        //         // 1. Resolve optional filter
        //         // =========================
        //         string? statusColumn = null;

        //         switch (dto.ApprovalType?.ToUpper())
        //         {
        //             case "PM":
        //                 statusColumn = "PMApvStatus";
        //                 break;

        //             case "DGM":
        //                 statusColumn = "DGMApvStatus";
        //                 break;

        //             case "TECHNICAL_MANAGER":
        //                 statusColumn = "TechnicalManagerAppStatus";
        //                 break;
        //         }

        //         // =========================
        //         // 2. Base Repair query
        //         // =========================
        //         var repairSql = new StringBuilder(@"
        //             SELECT 
        //                 RepairId,
        //                 CompId,
        //                 DamagePart,
        //                 ProblemDescription,
        //                 AvailableInHouse,
        //                 RepairableInHouse,
        //                 PurchaseNew,
        //                 PartsPriority,
        //                 RootCause,
        //                 PMApvStatus,
        //                 PMApvDt,
        //                 PMUserId,
        //                 DGMApvStatus,
        //                 DGMApvDt,
        //                 DGMUserId,
        //                 IsReceived,
        //                 RecvDt,
        //                 TechInChargeId,
        //                 Status,
        //                 TechInChargeAppStatus,
        //                 TechInChargeAppDate,
        //                 TechnicalOfficerAppStatus,
        //                 TechnicalOfficerAppDate,
        //                 TechnicalOfficerAppId,
        //                 TechnicalManagerAppStatus,
        //                 TechnicalManagerAppDate,
        //                 TechnicalManagerAppId
        //             FROM RepairInfo
        //             WHERE IsActive = 1
        //         ");

        //         // ✅ Apply filter ONLY if ApprovalType matched
        //         if (!string.IsNullOrEmpty(statusColumn))
        //         {
        //             // repairSql.Append($" AND {statusColumn} = 'PENDING'");
        //              repairSql.Append($" AND {statusColumn} IN ('PENDING', 'APPROVED', 'REJECTED')");
        //         }

        //         repairSql.Append(" ORDER BY ReqDate DESC;");

        //         var repairs = await _dapper.QueryAsync<RepairInfoDto>(
        //             repairSql.ToString(),
        //             Data.DatabaseConnectionName.Maintenance
        //         );

        //         var repairList = repairs.ToList();
        //         if (!repairList.Any())
        //             return repairList; 

        //         // =========================
        //         // 3. Load Spare Parts
        //         // =========================
        //         var repairIds = repairList.Select(r => r.RepairId).ToList();

        //         string spareSql = @"
        //             SELECT 
        //                 s.RepairId,
        //                 s.PartId,
        //                 s.Quantity AS Qty,
        //                 sp.Parts AS PartsName
        //             FROM SparePartsInfo s
        //             INNER JOIN SpareParts sp ON s.PartId = sp.PartId
        //             WHERE s.RepairId IN @RepairIds
        //               AND s.IsActive = 1
        //         ";

        //         _logger.LogInformation(
        //             "Fetching spare parts for RepairIds: {RepairIds}",
        //             string.Join(", ", repairIds)
        //         );

        //         var spareParts = await _dapper.QueryAsync<SparePartDto>(
        //             spareSql,
        //             Data.DatabaseConnectionName.Maintenance,
        //             new { RepairIds = repairIds }
        //         );

        //         foreach (var repair in repairList)
        //         {
        //             repair.SpareParts = spareParts
        //                 .Where(sp => sp.RepairId == repair.RepairId)
        //                 .Select(sp => new SparePartDto
        //                 {
        //                     PartId = sp.PartId,
        //                     Qty = sp.Qty,
        //                     PartsName = sp.PartsName
        //                 })
        //                 .ToList();
        //         }

        //         // =========================
        //         // 4. Load Complain + Machine data
        //         // =========================
        //         var complainData = await _service.GetAllAsync();
        //         var machineDetails = await _machineService.GetActiveAsync();

        //         _logger.LogInformation(
        //             "Mapping complain data to repair info. Count: {Count}",
        //             complainData.Count
        //         );

        //         foreach (var repair in repairList)
        //         {
        //             var complain = complainData.FirstOrDefault(c => c.CompId == repair.CompId);
        //             if (complain != null)
        //             {
        //                 repair.compliandetails = complain;
        //             }
        //         }

        //         foreach (var complain in complainData)
        //         {
        //             complain.MachineDetails = machineDetails
        //                 .FirstOrDefault(m => m.MachineId == complain.MachineID);
        //         }

        //         return repairList;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(
        //             ex,
        //             "Error fetching repair info with spare parts. ApprovalType: {ApprovalType}",
        //             dto.ApprovalType
        //         );
        //         return new List<RepairInfoDto>();
        //     }
        // }



        public async Task<List<RepairInfoDto>> GetRepairsWithSparePartsAllAsync(
            RepairApprovalFilterDto dto)
        {
            _logger.LogInformation(
                "Fetching repair info with spare parts. ApprovalType: {ApprovalType}",
                dto.ApprovalType
            );

            try
            {
                // ========================
                // 1. Resolve optional filter
                // ========================
                string? statusColumn = null;
                bool isStoreOfficer = false;
                bool isTechOfficer = false;
                bool isPM = false;
                bool isTechDGM = false;
                bool isTechManager = false;
                bool sprecieving = false;
                bool dashboard = false;


                switch (dto.ApprovalType?.ToUpper())
                {


                    case "PM":
                        statusColumn = "PMApvStatus";
                        isPM = true;
                        break;

                    case "DGM":
                        statusColumn = "DGMApvStatus";
                        isTechDGM = true;
                        break;

                    case "TECHNICAL_MANAGER":
                        statusColumn = "TechnicalManagerAppStatus";
                        isTechManager = true;
                        break;

                    case "STORE_OFFICER":
                        isStoreOfficer = true;
                        break;

                    case "TECHNICAL_OFFICER":
                        isTechOfficer = true;
                        break;

                    case "SP_RECEIVING_OFFICER":
                        sprecieving = true;
                        break;

                    case "DASHBOARD":
                        dashboard = true;
                        break;

                }

                // =========================
                // 2. Base Repair query
                // =========================
                //         var repairSql = new StringBuilder(@"
                //     SELECT 
                //         RepairId,
                //         CompId,
                //         DamagePart,
                //         ProblemDescription,
                //         AvailableInHouse,
                //         RepairableInHouse,
                //         PurchaseNew,
                //         PartsPriority,
                //         RootCause,
                //         PMApvStatus,
                //         PMApvDt,
                //         PMUserId,
                //         DGMApvStatus,
                //         DGMApvDt,
                //         DGMUserId,
                //         IsReceived,
                //         RecvDt,
                //         TechInChargeId,
                //         Status,
                //         TechInChargeAppStatus,
                //         TechInChargeAppDate,
                //         TechnicalOfficerAppStatus,
                //         TechnicalOfficerAppDate,
                //         TechnicalOfficerAppId,
                //         TechnicalManagerAppStatus,
                //         TechnicalManagerAppDate,
                //         TechnicalManagerAppId,
                //         CrDt,
                //         CrBy,
                //         EditDt,
                //         EditBy,
                //         StoreDeliveryChallanNo, 
                //         StoreDeliveryDate,
                //         StoreSPIssuedPerson,
                //         StoreissueCreatedById,
                //          IsReceived ,
                //         RecvDt ,
                //         RecvPersonId ,
                //         DGMRejectDate ,
                //         DGMremarks ,

                //         PMRejectDate ,
                //         PMremarks ,

                //         TechnicalOfficerRejectDate ,
                //         TechnicalOfficerremarks ,

                //         TechnicalManagerRejectDate ,
                //         TechnicalManagerremarks,

                //         TechInChargeRejectDate ,
                //         TechInChargeremarks ,
                //         machineID
                //     FROM RepairInfo
                //     WHERE IsActive = 1
                // ");



                var repairSql = new StringBuilder(@"
                                    SELECT 
                                r.RepairId,
                                r.CompId,
                                r.DamagePart,
                                r.ProblemDescription,
                                r.AvailableInHouse,
                                r.RepairableInHouse,
                                r.PurchaseNew,
                                r.PartsPriority,
                                r.RootCause,
                                r.PMApvStatus,
                                r.PMApvDt,
                                r.PMUserId,
                                r.DGMApvStatus,
                                r.DGMApvDt,
                                r.DGMUserId,
                                r.IsReceived,
                                r.RecvDt,
                                r.TechInChargeId,
                                r.Status,
                                r.TechInChargeAppStatus,
                                r.TechInChargeAppDate,
                                r.TechnicalOfficerAppStatus,
                                r.TechnicalOfficerAppDate,
                                r.TechnicalOfficerAppId,
                                r.TechnicalManagerAppStatus,
                                r.TechnicalManagerAppDate,
                                r.TechnicalManagerAppId,
                                r.CrDt,
                                r.CrBy,
                                r.EditDt,
                                r.EditBy,
                                r.StoreDeliveryChallanNo, 
                                r.StoreDeliveryDate,
                                r.StoreSPIssuedPerson,
                                r.StoreissueCreatedById,
                                r.RecvPersonId,
                                r.DGMRejectDate,
                                r.DGMremarks,
                                r.PMRejectDate,
                                r.PMremarks,
                                r.TechnicalOfficerRejectDate,
                                r.TechnicalOfficerremarks,
                                r.TechnicalManagerRejectDate,
                                r.TechnicalManagerremarks,
                                r.TechInChargeRejectDate,
                                r.TechInChargeremarks,
                                r.MachineID,
                                m.MachineCode,
                                mc.TechResponsId as TechResponsId,
                                u.FullName as TechResponsName,
                                u.Phone as TechResponsPhone,
                                ut.UnitName as UnitName

                            FROM RepairInfo r
                            Left join Machine m on r.MachineID = m.MachineID
                            Left join MachineComplain mc on r.CompId = mc.CompId
                            Left join userinfo u on mc.TechResponsId = u.Id
                            Left join Unit ut on ut.UnitId = mc.UnitId

                            WHERE r.IsActive = 1
                             AND (@unitId IS NULL OR mc.UnitId = @unitId)

                                    ");

                // =========================
                // 3. Apply filter if ApprovalType matched
                // =========================


                var parameters = new DynamicParameters();
                if (!string.IsNullOrEmpty(statusColumn))
                {
                    repairSql.Append($" AND {statusColumn} IN ('PENDING', 'APPROVED', 'REJECTED')");
                }

                // =========================
                // 4. Special STORE_OFFICER logic
                // =========================
                if (isStoreOfficer)
                {
                    // Only include rows where all required approvals are approved
                    repairSql.Append(@"
                AND (
                    (PMApvStatus IS NULL OR PMApvStatus = 'APPROVED')
                    AND
                    (DGMApvStatus IS NULL OR DGMApvStatus = 'APPROVED')
                    AND
                    (TechnicalManagerAppStatus IS NULL OR TechnicalManagerAppStatus = 'APPROVED')
                )
            ");
                }

                // =========================
                // 5. Special OFFICER logic
                // =========================

                if (sprecieving) repairSql.Append(@" AND StoreDeliveryDate IS NOT NULL ");
                if (isTechOfficer) repairSql.Append(@" AND (TechInChargeAppStatus = 'APPROVED' ) ");

                if (isTechManager)
                {
                    repairSql.Append(@" AND (TechnicalManagerAppStatus IS NOT NULL AND TechnicalOfficerAppStatus = 'APPROVED')
                    and (PMApvStatus IS NULL OR PMApvStatus = 'APPROVED')");
                }

                if (isPM)
                {
                    // AND (TechnicalManagerAppStatus IS NULL OR TechnicalManagerAppStatus = 'APPROVED')
                    repairSql.Append(@"
                      
                        AND PMApvStatus IS NOT NULL AND TechnicalOfficerAppStatus = 'APPROVED'
                    ");
                }

                if (isTechDGM)
                {
                    repairSql.Append(@"
                        AND (TechnicalManagerAppStatus IS NULL OR TechnicalManagerAppStatus = 'APPROVED')
                        AND (PMApvStatus IS NULL OR PMApvStatus = 'APPROVED')
                        AND DGMApvStatus IS NOT NULL AND TechnicalOfficerAppStatus = 'APPROVED'
                    ");
                }



                _logger.LogInformation($"copmid -----> {dto.CompId}");
                if (dashboard)
                {
                    repairSql.Append(@"
                        AND 
                        (TechInChargeAppStatus = 'PENDING'
                        or TechnicalOfficerAppStatus = 'PENDING'
                        or TechnicalManagerAppStatus = 'PENDING' 
                        or PMApvStatus = 'PENDING'
                        or DGMApvStatus = 'PENDING')
                    ");

                    if (!string.IsNullOrWhiteSpace(dto.CompId) &&
                         !dto.CompId.Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        repairSql.Append(" AND CAST(CompId AS NVARCHAR(50)) = @CompId ");
                        parameters.Add("@CompId", dto.CompId);

                    }
                }


                repairSql.Append(" ORDER BY ReqDate DESC;");
                parameters.Add("@unitId", dto.UnitId);
                // =========================
                // 5. Execute query
                // =========================
                var repairs = await _dapper.QueryAsync<RepairInfoDto>(
                    repairSql.ToString(),
                    Data.DatabaseConnectionName.Maintenance,
                    parameters
                );

                var repairList = repairs.ToList();
                if (!repairList.Any())
                    return repairList;

                // =========================
                // 6. Load Spare Parts
                // =========================
                var repairIds = repairList.Select(r => r.RepairId).ToList();

                string spareSql = @"
            SELECT 
                s.SparePartId,
                s.RepairId,
                s.PartId,
                s.AvailableINStore,
                s.PartsAvailableStore,
                s.Remarks,
                s.RevisedRemarkedby,
                u.FullName as RevisedRemarkedbyName ,
                s.Quantity AS Qty,
                sp.Parts AS PartsName,
                ut.UnitName as PartsAvailableStoreName
            FROM SparePartsInfo s
            INNER JOIN SpareParts sp ON s.PartId = sp.PartId
            Left join userinfo u  on u.id = s.RevisedRemarkedby
            Left join Unit ut  on ut.UnitId = s.PartsAvailableStore
            WHERE s.RepairId IN @RepairIds
              AND s.IsActive = 1
        ";

                _logger.LogInformation(
                    "Fetching spare parts for RepairIds: {RepairIds}",
                    string.Join(", ", repairIds)
                );

                var spareParts = await _dapper.QueryAsync<SparePartDto>(
                    spareSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { RepairIds = repairIds }
                );

                foreach (var repair in repairList)
                {
                    repair.SpareParts = spareParts
                        .Where(sp => sp.RepairId == repair.RepairId)
                        .Select(sp => new SparePartDto
                        {
                            PartId = sp.PartId,
                            Qty = sp.Qty,
                            PartsName = sp.PartsName,
                            RepairId = sp.RepairId,
                            SparePartId = sp.SparePartId,
                            AvailableINStore = sp.AvailableINStore,
                            PartsAvailableStore = sp.PartsAvailableStore,
                            Remarks = sp.Remarks,
                            RevisedRemarkedby = sp.RevisedRemarkedby,
                            RevisedRemarkedbyName = sp.RevisedRemarkedbyName,
                            PartsAvailableStoreName = sp.PartsAvailableStoreName
                        })
                        .ToList();
                }

                // =========================
                // 7. Load Complain + Machine data
                // =========================
                var complainData = await _service.GetAllAsync();
                var machineDetails = await _machineService.GetActiveAsync();

                _logger.LogInformation(
                    "Mapping complain data to repair info. Count: {Count}",
                    complainData.Count
                );

                // Map complain details to repair
                foreach (var repair in repairList)
                {
                    var complain = complainData.FirstOrDefault(c => c.CompId == repair.CompId);
                    if (complain != null)
                    {
                        repair.compliandetails = complain;
                    }
                }

                // Map machine details to complain
                foreach (var complain in complainData)
                {
                    complain.MachineDetails = machineDetails
                        .FirstOrDefault(m => m.MachineId == complain.MachineID);
                }

                return repairList;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error fetching repair info with spare parts. ApprovalType: {ApprovalType}",
                    dto.ApprovalType
                );
                return new List<RepairInfoDto>();
            }
        }




        public async Task<bool> UpdateApprovalStatusAsync(RepairApprovalDto dto)
        {
            try
            {
                string statusColumn;
                string dateColumn;
                string userColumn;

                switch (dto.ApprovalType.ToUpper())
                {
                    case "PM":
                        statusColumn = "PMApvStatus";
                        dateColumn = "PMApvDt";
                        userColumn = "PMUserId";
                        break;

                    case "DGM":
                        statusColumn = "DGMApvStatus";
                        dateColumn = "DGMApvDt";
                        userColumn = "DGMUserId";
                        break;

                    case "TECH_IN_CHARGE":
                        statusColumn = "TechInChargeAppStatus";
                        dateColumn = "TechInChargeAppDate";
                        userColumn = "TechInChargeId";
                        break;

                    case "TECHNICAL_OFFICER":
                        statusColumn = "TechnicalOfficerAppStatus";
                        dateColumn = "TechnicalOfficerAppDate";
                        userColumn = "TechnicalOfficerAppId";
                        break;


                    case "TECHNICAL_MANAGER":
                        statusColumn = "TechnicalManagerAppStatus";
                        dateColumn = "TechnicalManagerAppDate";
                        userColumn = "TechnicalManagerAppId";
                        break;

                    default:
                        _logger.LogWarning("Invalid ApprovalType {ApprovalType}", dto.ApprovalType);
                        return false;
                }

                string sql = $@"
            UPDATE RepairInfo
            SET
                {statusColumn} = @Status,
                {dateColumn} = GETDATE(),
                {userColumn} = @UserId,
                EditDt = GETDATE(),
                EditBy = @UserId
            WHERE RepairId = @RepairId
              AND IsActive = 1;
        ";

                var rows = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        RepairId = dto.RepairId,
                        Status = dto.ApprovalStatus,
                        UserId = dto.ApprovalEmpId
                    });

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating approval {ApprovalType} for RepairId {RepairId}",
                    dto.ApprovalType,
                    dto.RepairId
                );
                return false;
            }
        }
        public async Task<bool> RejectApprovalAsync(RepairApprovalRejectDto dto)
        {
            try
            {
                string statusColumn;
                string rejectDateColumn;
                string remarksColumn;
                string userColumn;

                switch (dto.ApprovalType.ToUpper())
                {
                    case "PM":
                        statusColumn = "PMApvStatus";
                        rejectDateColumn = "PMRejectDate";
                        remarksColumn = "PMremarks";
                        userColumn = "PMUserId";
                        break;

                    case "DGM":
                        statusColumn = "DGMApvStatus";
                        rejectDateColumn = "DGMRejectDate";
                        remarksColumn = "DGMremarks";
                        userColumn = "DGMUserId";
                        break;

                    case "TECH_IN_CHARGE":
                        statusColumn = "TechInChargeAppStatus";
                        rejectDateColumn = "TechInChargeRejectDate";
                        remarksColumn = "TechInChargeremarks";
                        userColumn = "TechInChargeId";
                        break;

                    case "TECHNICAL_OFFICER":
                        statusColumn = "TechnicalOfficerAppStatus";
                        rejectDateColumn = "TechnicalOfficerRejectDate";
                        remarksColumn = "TechnicalOfficerremarks";
                        userColumn = "TechnicalOfficerAppId";
                        break;

                    case "TECHNICAL_MANAGER":
                        statusColumn = "TechnicalManagerAppStatus";
                        rejectDateColumn = "TechnicalManagerRejectDate";
                        remarksColumn = "TechnicalManagerremarks";
                        userColumn = "TechnicalManagerAppId";
                        break;

                    default:
                        _logger.LogWarning("Invalid ApprovalType {ApprovalType}", dto.ApprovalType);
                        return false;
                }

                string sql = $@"
            UPDATE RepairInfo
            SET
                {statusColumn} = @Status,
                {rejectDateColumn} = GETDATE(),
                {remarksColumn} = @Remarks,
                {userColumn} = @UserId,
                EditDt = GETDATE(),
                EditBy = @UserId
            WHERE RepairId = @RepairId
              AND IsActive = 1;
        ";

                var rows = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        RepairId = dto.RepairId,
                        UserId = dto.ApprovalEmpId,
                        Remarks = dto.Remarks,
                        Status = "REJECTED"
                    });

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error rejecting approval {ApprovalType} for RepairId {RepairId}",
                    dto.ApprovalType,
                    dto.RepairId
                );
                return false;
            }
        }


        public async Task<bool> SetApprovalWaitingAsync(RepairApprovalWaitingDto dto)
        {
            try
            {
                _logger.LogInformation(
                    "Setting WAITING status for RepairId {RepairId}, ApprovalType {ApprovalType}",
                    dto.RepairId,
                    dto.ApprovalType
                );
                string statusColumn;

                switch (dto.ApprovalType.ToUpper())
                {
                    case "PM":
                        statusColumn = "PMApvStatus";
                        break;

                    case "DGM":
                        statusColumn = "DGMApvStatus";
                        break;

                    case "TECHNICAL_MANAGER":
                        statusColumn = "TechnicalManagerAppStatus";
                        break;

                    default:
                        _logger.LogWarning(
                            "Invalid ApprovalType {ApprovalType}",
                            dto.ApprovalType
                        );
                        return false;
                }

                string sql = $@"
            UPDATE RepairInfo
            SET {statusColumn} = @Status,
                EditDt = GETDATE()
            WHERE RepairId = @RepairId
              AND IsActive = 1;
        ";

                var rows = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        RepairId = dto.RepairId,
                        Status = dto.Status
                    }
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error setting WAITING status for RepairId {RepairId}",
                    dto.RepairId
                );
                return false;
            }
        }




        public async Task<bool> UpdateStorePartsDetailsAsync(StoreDetailsPartsDto dto)
        {
            _logger.LogInformation("Updating SparePartId {SparePartId}", dto.SparePartId);
            try
            {
                string sql = @"
                UPDATE SparePartsInfo
                SET 
                    AvailableINStore = @AvailableINStore,
                    PartsAvailableStore = CASE WHEN @AvailableINStore = 1 THEN @PartsAvailableStore ELSE NULL END,
                    Remarks = CASE WHEN @AvailableINStore = 0 THEN @Remarks ELSE NULL END,
                    RevisedRemarkedby = @UserId,
                    EditDt = GETDATE()
                WHERE SparePartId = @SparePartId
                  AND IsActive = 1;
            ";

                int rows = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.SparePartId,
                        dto.AvailableINStore,
                        dto.PartsAvailableStore,
                        dto.Remarks,
                        dto.UserId
                    }
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating SparePartId {SparePartId}", dto.SparePartId);
                return false;
            }
        }


        public async Task<bool> UpdateStoreDetailsAsync(StoreDetailsDto dto)
        {
            try
            {
                string sql = @"
                UPDATE RepairInfo
                SET 
                    StoreDeliveryChallanNo = @SpChallanNo,
                    StoreDeliveryDate = GETDATE(),
                    StoreSPIssuedPerson = @SpIssuedBy,
                    StoreissueCreatedById = @UserId
                WHERE RepairId = @RepairId
                  AND IsActive = 1;
            ";

                // Replace with actual current user ID if available
                int currentUserId = 1; // Example, you can inject user context

                var rows = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.RepairId,
                        dto.SpChallanNo,
                        dto.SpIssuedBy,
                        UserId = currentUserId
                    }
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating store details for RepairId {RepairId}", dto.RepairId);
                return false;
            }
        }



        public async Task<bool> UpdateSpReceiveCategoryAsync(SpReceiveCategoryDto dto)
        {
            const string sql = @"
            UPDATE RepairInfo
            SET
                IsReceived = @SpReceiveCategory,
                RecvDt = GETDATE(),
                RecvPersonId = @UserId
                WHERE RepairId = @RepairId
              AND IsActive = 1
        ";

            var rows = await _dapper.ExecuteAsync(
                  sql,
                  Data.DatabaseConnectionName.Maintenance,
                  new
                  {
                      dto.SpReceiveCategory,
                      dto.UserId,
                      dto.RepairId
                  }
              );

            return rows > 0;
        }


    }
}