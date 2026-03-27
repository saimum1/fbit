using garmentsiq.DapperConnection;
using garmentsiq.Models; 
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace garmentsiq.Services
{
    public class RepairTicketInfo
    {
        private readonly DapperService _dapper;
        private readonly ILogger<RepairTicketInfo> _logger;

        public RepairTicketInfo(
            DapperService dapper,
            ILogger<RepairTicketInfo> logger
            )
        {
            _dapper = dapper;
            _logger = logger;
        }

        // 1. Get Waiting List










public async Task<IEnumerable<RepairTicketViewI>> GetWaitingListAsync(string status , int? areaid , string? userType)
{

    _logger.LogInformation("Fetching waiting list with status: {Status} and areaid: {AreaId} and usertype: {UserType}", status, areaid , userType );

    try
    {
          if (userType == "SUPER_ADMIN")
        {
            areaid = null;
        }
        string sql = @"
      SELECT 
    mc.CompId, 
    mc.IssueDate, 

    z.ZoneId, 
    z.Zone AS ZoneName, 

    m.MachineId, 
    m.MachineCode, 
    m.MachineKey,
    m.Gauge,
    m.InternalSlNo,
    m.Brand,
    m.Origin,
    m.Model,
    m.MachineKey,
    m.PurchaseDate,
    m.Status AS MachineStatus,

    o.OperatorId, 
    mc.OperatorName AS OperatorName,

    mc.Shift, 
    mc.IssueType, 
    mc.IssueDescription, 
    mc.Status, 
    mc.CrDt AS AssignDate,
    mc.TechResponsId, 
    mc.TechInChargeId, 
    mc.TechAssignedId,
    mc.RepairStartTime, 
    mc.RepairEndTime, 
    mc.TotalDownTime, 
    mc.RepairRemarks,
    usr2.FullName AS FixedBy,
    usr.FullName AS TechAssignedName,
    u.UnitName,
    u.UnitId

FROM MachineComplain mc
INNER JOIN Zone z 
    ON mc.ZoneId = z.ZoneId
INNER JOIN Unit u 
    ON z.UnitId = u.UnitId
INNER JOIN Machine m 
    ON mc.MachineID = m.MachineId
LEFT JOIN Operator o 
    ON mc.OperatorId = o.OperatorId
LEFT JOIN userinfo usr 
    ON mc.TechAssignedId = usr.Id
LEFT JOIN userinfo usr2 
    ON mc.TechResponsePunchOutId = usr2.Id

WHERE mc.Status = @Status 
   AND (@areaid IS NULL OR mc.UnitId = @areaid)
AND mc.IsActive = 1
ORDER BY mc.CrDt DESC;

    ";

        _logger.LogInformation("Executing query: {areaid}", areaid);
        var result = await _dapper.QueryAsync<RepairTicketViewI>(
            sql,
            Data.DatabaseConnectionName.Maintenance,
            new { Status = status, areaid = areaid }
        );

        return result;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching waiting list");
        return Enumerable.Empty<RepairTicketViewI>();
    }
}
 







public async Task<IEnumerable<RepairTicketViewI>> GetWaitingDataByIdAsync( int? CompId)
{

    _logger.LogInformation("Fetching selected data with status");

    try
    {
        string sql = @"
      SELECT 
    mc.CompId, 
    mc.IssueDate, 

    z.ZoneId, 
    z.Zone AS ZoneName, 

    m.MachineId, 
    m.MachineCode, 

   
    m.Gauge,
    m.InternalSlNo,
    m.Brand,
    m.Origin,
    m.Model,
    m.MachineKey,
    m.PurchaseDate,
    m.Status AS MachineStatus,

    o.OperatorId, 
    mc.OperatorName AS OperatorName,

    mc.Shift, 
    mc.IssueType, 
    mc.IssueDescription, 
    mc.Status, 
    mc.CrDt AS AssignDate,
    mc.TechResponsId, 
    mc.TechInChargeId, 
    mc.TechAssignedId,
    mc.RepairStartTime, 
    mc.RepairEndTime, 
    mc.TotalDownTime, 
    mc.RepairRemarks,
    usr2.FullName AS FixedBy,
    usr.FullName AS TechAssignedName,
    u.UnitName,
    u.UnitId

FROM MachineComplain mc
INNER JOIN Zone z 
    ON mc.ZoneId = z.ZoneId
INNER JOIN Unit u 
    ON z.UnitId = u.UnitId
INNER JOIN Machine m 
    ON mc.MachineID = m.MachineId
LEFT JOIN Operator o 
    ON mc.OperatorId = o.OperatorId
LEFT JOIN userinfo usr 
    ON mc.TechAssignedId = usr.Id
LEFT JOIN userinfo usr2 
    ON mc.TechResponsePunchOutId = usr2.Id

WHERE mc.CompId = @CompId 
AND mc.IsActive = 1
ORDER BY mc.CrDt DESC;

    ";

        var result = await _dapper.QueryAsync<RepairTicketViewI>(
            sql,
            Data.DatabaseConnectionName.Maintenance,
            new { CompId = CompId}
        );

        return result;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching waiting list");
        return Enumerable.Empty<RepairTicketViewI>();
    }
}
 












        // 2. Get Ticket Details by ID
        public async Task<RepairTicket?> GetByIdAsync(int compId)
{
    try
    {
        string sql = @"
            SELECT 
                CompId, IssueDate, ZoneId, MachineID, OperatorId, 
                Shift, IssueType, IssueDescription, Status, 
                TechResponsId, 
                RepairStartTime, RepairEndTime, CrDt
            FROM MachineComplain 
            WHERE CompId = @CompId";

        return await _dapper.QueryFirstOrDefaultAsync<RepairTicket>(
            sql,
            Data.DatabaseConnectionName.Maintenance,
            new { CompId = compId }
        );
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching details for ID {CompId}", compId);
        return null;
    }
}

        // public async Task<RepairTicket> GetByIdAsync(int CompId)
        // {
        //     try
        //     {
        //         string sql = @"
        //             SELECT 
                    
        //                 CompId, IssueDate, ZoneId, MachineID, OperatorId, 
        //                 Shift, IssueType, IssueDescription, Status, 
        //                 TechResponsId, 
        //                 RepairStartTime, RepairEndTime, CrDt
        //             FROM MachineComplain 
        //             WHERE CompId = @CompId";

        //         var result = await _dapper.QueryFirstOrDefaultAsync<RepairTicket>(
        //             sql,
        //             Data.DatabaseConnectionName.Maintenance,
        //             new { CompId = CompId }
        //         );

        //         return result;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error fetching details for ID {CompId}", CompId);
        //         return null;
        //     }
        // }











        // 3. Punch In
        public async Task<bool> PunchInAsync(int CompId, int TechId)
        {
            
            try
            {
                string sql = @"
                    UPDATE MachineComplain 
                    SET Status = 'InProgress', 
                        RepairStartTime = GETDATE(), 
                        TechResponsId = @TechId
                    WHERE CompId = @CompId";

                var rowsAffected = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance, 
                    new { CompId, TechId }
                );

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error punching in ID {CompId}", CompId);
                return false;
            }
        }

        // 4. Punch Out
        public async Task<bool> PunchOutAsync(int CompId , int TechId)
        {
            try
            {
                string sql = @"
                    UPDATE MachineComplain 
                    SET Status = 'Completed', 
                        TechResponsePunchOutId= @TechId,
                        RepairEndTime = GETDATE()
                    WHERE CompId = @CompId";

                var rowsAffected = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance, 
                    new { CompId , TechId }
                );

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error punching out ID {CompId}", CompId);
                return false;
            }
        }
    }
}