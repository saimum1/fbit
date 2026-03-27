using garmentsiq.Data;
using garmentsiq.Dto;
using garmentsiq.Models;
using garmentsiq.Factories;
using Microsoft.EntityFrameworkCore;
using garmentsiq.IdentityModels;
using garmentsiq.DapperConnection;
using System.Text;

namespace garmentsiq.Services
{
    public class DashboardService
    {
        private readonly IAppDbContextFactory _contextFactory;
        private readonly DapperService _dapper;
        private readonly MachineComplainService _machinecomplainservice;
        private readonly MachineService _machineService;


        private readonly ILogger<DashboardService> _logger;

        public DashboardService(IAppDbContextFactory contextFactory, DapperService dapper,
         ILogger<DashboardService> logger, MachineComplainService machinecomplainservice, MachineService machineService)
        {
            _contextFactory = contextFactory;
            _dapper = dapper;
            _logger = logger;
            _machinecomplainservice = machinecomplainservice;
            _machineService = machineService;
        }

        private AppDBContext CreateContext()
        {
            return _contextFactory.CreateDbContext(DatabaseConnectionName.Maintenance);
        }


        public async Task<IEnumerable<dynamic>> GetDownMachineAllRawAsync(int? unitId = null)
        {
            string sql;

            if (unitId.HasValue)
            {
                // Get only machines for the specific unit
                sql = @"
            SELECT 
                m.CompId,
                m.IssueDate,
                m.MachineID,
                m.OperatorId,
                m.Shift,
                m.IssueType,
                m.IssueDescription,
                m.Status,
                m.TechResponsId,
                m.TechInChargeId,
                m.RepairStartTime,
                m.RepairEndTime,
                m.TotalDownTime,
                m.RepairRemarks,
                m.IsActive AS MachineIsActive,
                m.CrDt AS MachineCrDt,
                m.CrBy AS MachineCrBy,
                m.EditDt AS MachineEditDt,
                m.EditBy AS MachineEditBy,
                m.TechAssignedId,
                m.TechResponsePunchOutId,
                m.UnitId,
                u.UnitName,
                m.ZoneId,
                z.Zone AS ZoneName,
                m.DisplaySlNo,
                m.OperatorName,
                u2.FullName AS OperatorNameFull,
                mc.MachineCode,
                u3.FullName AS TechResponsName,
                u4.FullName AS CreatedByName,
                mc.InternalSlNo
            FROM MachineComplain m
            LEFT JOIN Zone z ON z.ZoneId = m.ZoneId
            LEFT JOIN Unit u ON u.UnitId = m.UnitId
            LEFT JOIN Machine mc ON mc.MachineID = m.MachineID
            LEFT JOIN userinfo u2 ON u2.Id = m.OperatorId
            LEFT JOIN userinfo u3 ON u3.Id = m.TechResponsId
            LEFT JOIN userinfo u4 ON u4.Guid = m.CrBy
            WHERE m.RepairEndTime IS NULL
                  AND m.IsActive = 1
                  AND m.UnitId = @UnitId
            ORDER BY m.IssueDate DESC
        ";

                return await _dapper.QueryAsync<dynamic>(sql, Data.DatabaseConnectionName.Maintenance, new { UnitId = unitId });
            }

            // If no unitId, return all data (for unit summary)
            sql = @"
        SELECT 
            u.UnitId,
            u.UnitName,
            COUNT(m.MachineID) AS MachineCount,
              SUM(DATEDIFF(MINUTE, m.CrDt, ISNULL(m.RepairEndTime, GETDATE()))) AS TotalDownTimeMinutes
        FROM MachineComplain m
        LEFT JOIN Unit u ON u.UnitId = m.UnitId
        WHERE m.RepairEndTime IS NULL
              AND m.IsActive = 1
        GROUP BY u.UnitId, u.UnitName
        ORDER BY u.UnitName
    ";

            return await _dapper.QueryAsync<dynamic>(sql, Data.DatabaseConnectionName.Maintenance);
        }















        public async Task<IEnumerable<dynamic>> GetMonthWiseDowntimeData()
        {
            // string sql = @"
            //                         SELECT
            //             FORMAT(mc.CrDt, 'MMM') AS MonthName,
            //             YEAR(mc.CrDt) AS YearNo,
            //             SUM(
            //                 DATEDIFF(
            //                     MINUTE,
            //                     mc.CrDt,
            //                     ISNULL(mc.RepairEndTime, GETDATE())
            //                 )
            //             ) AS TotalDownTimeMinutes
            //         FROM MT.dbo.MachineComplain mc
            //         WHERE
            //             mc.CrDt >= DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            //             AND mc.IsActive = 1
            //         GROUP BY
            //             YEAR(mc.CrDt),
            //             MONTH(mc.CrDt),
            //             FORMAT(mc.CrDt, 'MMM')
            //         ORDER BY
            //             YearNo,
            //             MONTH(mc.CrDt);

            //     ";

            string sql = @"
SELECT
    FORMAT(mc.CrDt, 'MMM') AS MonthName,
    YEAR(mc.CrDt) AS YearNo,

    -- ✅ All unit names (single column)
    STUFF((
        SELECT DISTINCT ', ' + ISNULL(u2.UnitName, 'Unknown')
        FROM MachineComplain mc2
        LEFT JOIN Unit u2 ON u2.UnitId = mc2.UnitId
        WHERE
            mc2.IsActive = 1
            AND mc2.CrDt >= DATEADD(
                MONTH,
                -11,
                DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
            )
            AND YEAR(mc2.CrDt) = YEAR(mc.CrDt)
            AND MONTH(mc2.CrDt) = MONTH(mc.CrDt)
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS UnitNames,

    -- ✅ NEW ATTRIBUTE: distinct unit count
    COUNT(DISTINCT mc.UnitId) AS UnitCount,

    -- ✅ Existing metric untouched
    SUM(
        DATEDIFF(
            MINUTE,
            mc.CrDt,
            ISNULL(mc.RepairEndTime, GETDATE())
        )
    ) AS TotalDownTimeMinutes

FROM MachineComplain mc
WHERE
    mc.CrDt >= DATEADD(
        MONTH,
        -11,
        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
    )
    AND mc.IsActive = 1

GROUP BY
    YEAR(mc.CrDt),
    MONTH(mc.CrDt),
    FORMAT(mc.CrDt, 'MMM')

ORDER BY
    YearNo,
    MONTH(mc.CrDt);

     
            ";
 

            var result = await _dapper.QueryAsync<dynamic>(
                 sql,
                 Data.DatabaseConnectionName.Maintenance
             );

            return result;
        }







        public async Task<IEnumerable<dynamic>> GetReportInfoAsync(int? compId)
        {
            _logger.LogInformation(
                "Fetching report info with spare parts.: {compId}",
               compId
            );

            try
            {
                
                var repairSql = new StringBuilder(@"
          SELECT 
                m.CompId,
                m.IssueDate,
                m.MachineID,
                m.OperatorId,
                m.Shift,
                m.IssueType,
                m.IssueDescription,
                m.Status,
                m.TechResponsId,
                m.TechInChargeId,
                m.RepairStartTime,
                m.RepairEndTime,
                m.TotalDownTime,
                m.RepairRemarks,
                m.IsActive AS MachineIsActive,
                m.CrDt AS MachineCrDt,
                m.CrBy AS MachineCrBy,
                m.EditDt AS MachineEditDt,
                m.EditBy AS MachineEditBy,
                m.TechAssignedId,
                m.TechResponsePunchOutId,
                m.UnitId,
                u.UnitName,
                m.ZoneId,
                z.Zone AS ZoneName,
                m.DisplaySlNo,
                m.OperatorName,
                u2.FullName AS OperatorNameFull,
                mc.MachineCode,
                u3.FullName AS TechResponsName,
                u4.FullName AS CreatedByName,
                ri.RepairId,
                u5.FullName As TechInChargeName,
                u6.SignatureUrl As PMUserSignature,
                u7.SignatureUrl As TechnicalManagerAppSignature,
                u8.SignatureUrl As DGMUserSignature
            FROM MachineComplain m
            LEFT JOIN Zone z ON z.ZoneId = m.ZoneId
            LEFT JOIN RepairInfo ri ON ri.CompId = m.CompId
            LEFT JOIN Unit u ON u.UnitId = m.UnitId
            LEFT JOIN Machine mc ON mc.MachineID = m.MachineID
            LEFT JOIN userinfo u2 ON u2.Id = m.OperatorId
            LEFT JOIN userinfo u3 ON u3.Id = m.TechResponsId
            LEFT JOIN userinfo u4 ON u4.Guid = m.CrBy
            LEFT JOIN userinfo u5 ON u5.Id = ri.TechInChargeId
            LEFT JOIN userinfo u6 ON u6.Id = ri.PMUserId
            LEFT JOIN userinfo u7 ON u7.Id = ri.TechnicalManagerAppId
            LEFT JOIN userinfo u8 ON u8.Id = ri.DGMUserId

            WHERE m.RepairEndTime IS NULL
                  AND m.IsActive = 1
                  AND m.CompId = @compId
            ORDER BY m.IssueDate DESC
        ");

       
            
                var repairs = await _dapper.QueryAsync<dynamic>(
                    repairSql.ToString(),
                    Data.DatabaseConnectionName.Maintenance,
                    new { compId = compId }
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
                var complainData = await _machinecomplainservice.GetAllAsync();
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
                    "Error fetching report info with spare parts. : {compId}",
                          compId
                );
                return new List<dynamic>();
            }
        }






    }

}
