using garmentsiq.Data;
using garmentsiq.Dto;
using garmentsiq.Models;
using garmentsiq.Factories;
using Microsoft.EntityFrameworkCore;
using garmentsiq.IdentityModels;
using garmentsiq.DapperConnection;

namespace garmentsiq.Services
{
    public class MachineComplainService
    {
        private readonly IAppDbContextFactory _contextFactory;
        private readonly DapperService _dapper;
        private readonly ILogger<MachineComplainService> _logger;

        public MachineComplainService(IAppDbContextFactory contextFactory, DapperService dapper, ILogger<MachineComplainService> logger)
        {
            _contextFactory = contextFactory;
            _dapper = dapper;
            _logger = logger;
        }

        private AppDBContext CreateContext()
        {
            return _contextFactory.CreateDbContext(DatabaseConnectionName.Maintenance);
        }

        public async Task<List<MachineComplain>> GetAllAsync()
        {
            using var context = CreateContext();
            return await context.MachineComplain.Where(x => x.IsActive == true).ToListAsync();
        }




            public async Task<IEnumerable<UserListDto>> GetAllByUnitAndZoneAsync(int? unitId, int? zoneId)
            {
                string sql = @"
                    SELECT Id, UserCode, FullName, UserType, ZoneId, UnitId
                    FROM userinfo
                    WHERE UserType = 'TECHNICIAN' AND IsActive = 1
                ";

                if (unitId.HasValue)
                    sql += " AND UnitId = @UnitId";
                // if (zoneId.HasValue)
                //     sql += " AND ZoneId = @ZoneId";

                // var result = await _dapper.QueryAsync<UserListDto>(
                //     sql,
                //     new { UnitId = unitId, ZoneId = zoneId },
                //     Data.DatabaseConnectionName.Maintenance
                // );

                   var result = await _dapper.QueryAsync<UserListDto>(
                        sql,
                        Data.DatabaseConnectionName.Maintenance,
                        new { UnitId = unitId, ZoneId = zoneId }
                    );  

                return result;
            }


        public async Task<IEnumerable<UserListDto>> GetAllbyUnitandZoneAsync()
        {
              
                try
                {
                    string sql = @" 
                    SELECT 
                        Id, 
                        UserCode, 
                        Email, 
                        FullName, 
                        PhotoUrl, 
                        PermissionGroupId, 
                        RoleId, 
                        IsActive, 
                        ZoneId, 
                        UnitId
                    FROM userinfo
                    WHERE IsActive = 1
                    AND UnitId IS NOT NULL
                    AND ZoneId IS NOT NULL;

                        
                   "; 

                    var result = await _dapper.QueryAsync<UserListDto>(
                        sql,
                        Data.DatabaseConnectionName.Maintenance,
                        null
                    );  

                    return result;
                } 
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching users");
                    return Enumerable.Empty<UserListDto>();
                }
            
        }
 


        public async Task<List<MachineComplain>> GetActiveAsync()
        {
            using var context = CreateContext();

            return await context.MachineComplain
                .Where(x => x.IsActive == true)
                // .OrderBy(x => x.IssueDate) // 🔁 ascending (old → new)
                .OrderByDescending(x => x.IssueDate) // 🔁 if you want newest first
                .ToListAsync();
        }





  






        public async Task<MachineComplain?> GetByIdAsync(int CompId)
        {
            using var context = CreateContext();
            return await context.MachineComplain.FindAsync(CompId);
        }














        // public async Task<List<MachineComplainViewDto>> GetActiveWithDetailsAsync()
        // {
        //     using var context = CreateContext();

        //     var data =
        //         from mc in context.MachineComplain
        //         join z in context.Zone on mc.ZoneId equals z.ZoneId
        //         join u in context.Unit on z.UnitId equals u.UnitId
        //         join m in context.Machine on mc.MachineID equals m.MachineId
        //         join o in context.Operator on mc.OperatorId equals o.OperatorId
        //         join usr in context.Userinfo on mc.TechAssignedId equals usr.Id into techGroup
        //         where mc.IsActive
        //         select new MachineComplainViewDto
        //         {
        //             CompId = mc.CompId,
        //             IssueDate = mc.IssueDate,

        //             UnitId = u.UnitId,
        //             UnitName = u.UnitName ?? string.Empty,

        //             ZoneId = z.ZoneId,
        //             ZoneName = z.ZoneName ?? string.Empty,

        //             MachineId = m.MachineId,
        //             MachineCode = m.MachineCode ?? string.Empty,

        //             OperatorId = o.OperatorId,
        //             OperatorName = o.OperatorName ?? string.Empty,
        //             TechAssignedName = techGroup.Select(t => t.FullName).FirstOrDefault() ?? string.Empty,

        //             IssueType = mc.IssueType ?? string.Empty,
        //             Shift = mc.Shift ?? string.Empty,
        //             IssueDescription = mc.IssueDescription ?? string.Empty,
        //             Status = mc.Status ?? string.Empty,
        //             TechAssignedId = mc.TechAssignedId ?? null,
        //             RepairStartTime = mc.RepairStartTime,
        //             RepairEndTime = mc.RepairEndTime,
        //             TotalDownTime = mc.TotalDownTime,
        //             RepairRemarks = mc.RepairRemarks ?? string.Empty,

        //             CreatedBy = techGroup.Select(t => t.FullName).FirstOrDefault() ?? string.Empty,
        //             EditedBy = techGroup.Select(t => t.FullName).FirstOrDefault() ?? string.Empty,
        //             CreatedDate = mc.CrDt,
        //             EditedDate = mc.EditDt,
        //             DisplaySlNo = mc.DisplaySlNo

        //         };

        //     return await data
        //         .OrderByDescending(x => x.IssueDate)
        //         .ToListAsync();
        // }
















public async Task<List<MachineComplainViewDto>> GetActiveWithDetailsAsync()
{
    try
    {
        string sql = @"
            SELECT 
                mc.CompId,
                mc.IssueDate,
                mc.DisplaySlNo,
                
                mc.UnitId,
                u.UnitName,
                mc.ZoneId,
                z.Zone as ZoneName,
                mc.MachineID AS MachineId,
                m.MachineCode,
                
                mc.OperatorId,
                mc.OperatorName AS OperatorName,
                
                mc.TechAssignedId,
                tech.FullName AS TechAssignedName,
                mc.TechResponsId,
                techResp.FullName AS TechResponsName,
                mc.TechInChargeId,
                techInCharge.FullName AS TechInChargeName,

                mc.Shift,
                mc.IssueType,
                mc.IssueDescription,
                mc.Status,
                mc.RepairStartTime,
                mc.RepairEndTime,
                mc.TotalDownTime,
                mc.RepairRemarks,

                crUser.FullName AS CreatedBy,
                edUser.FullName AS EditedBy,
                mc.CrDt AS CreatedDate,
                mc.EditDt AS EditedDate

            FROM MachineComplain mc
            INNER JOIN Unit u ON mc.UnitId = u.UnitId
            INNER JOIN Zone z ON mc.ZoneId = z.ZoneId
            INNER JOIN Machine m ON mc.MachineID = m.MachineId
            LEFT JOIN Userinfo tech ON mc.TechAssignedId = tech.Id
            LEFT JOIN Userinfo techResp ON mc.TechResponsId = techResp.Id
            LEFT JOIN Userinfo techInCharge ON mc.TechInChargeId = techInCharge.Id
            LEFT JOIN Userinfo crUser ON mc.CrBy = crUser.Guid
            LEFT JOIN Userinfo edUser ON mc.EditBy = edUser.Guid
            WHERE mc.IsActive = 1
            ORDER BY mc.IssueDate DESC;
        ";

        var result = await _dapper.QueryAsync<MachineComplainViewDto>(
            sql,
            Data.DatabaseConnectionName.Maintenance
        );

        // Ensure EF-like null-handling
        var list = result.Select(x => {
            x.UnitName ??= string.Empty;
            x.ZoneName ??= string.Empty;
            x.MachineCode ??= string.Empty;
            x.OperatorName ??= string.Empty;
            x.TechAssignedName ??= string.Empty;
            x.RepairRemarks ??= string.Empty;
            x.CreatedBy ??= string.Empty;
            x.EditedBy ??= string.Empty;
            x.IssueType ??= string.Empty;
            x.Shift ??= string.Empty;
            x.IssueDescription ??= string.Empty;
            return x;
        }).ToList();

        return list;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching MachineComplain details via Dapper");
        return new List<MachineComplainViewDto>();
    }
}














        // [HttpGet("{CompId:int}")]
        // public async Task<IActionResult> GetById(int CompId)
        // {
        //     var compalin = await _service.GetByIdAsync(CompId);
        //     if (compalin == null)
        //         return NotFound(new { success = false, message = "Record not found." });

        //     return Ok(compalin);
        // }

        public async Task<MachineComplain> CreateAsync(MachineComplainDto dto)
        {
            using var context = CreateContext();

            var entity = MapDtoToEntity(dto);

            //entity.CompId ??= Guid.NewGuid().ToString();
            // optional default
            //entity.CrDt ??= DateTime.Now;

            var maxDisplayNo = await context.MachineComplain.CountAsync() + 1;

            entity.DisplaySlNo = maxDisplayNo;
 
            entity.CrDt = DateTime.Now;
            entity.CrBy = dto.userId;
 
            context.MachineComplain.Add(entity);
            await context.SaveChangesAsync();

            return entity;
        }

        public async Task<MachineComplain?> UpdateAsync(int CompId, MachineComplainDto dto)
        {
            using var context = CreateContext();

            var entity = await context.MachineComplain.FindAsync(CompId);
            if (entity == null) return null;

            // Audit fields (server-controlled)
            // entity.EditDt = DateTime.Now;
            // entity.EditBy = dto.userId;

            UpdateEntity(entity, dto);
            await context.SaveChangesAsync();

            return entity;
        }

        // soft delete
        public async Task<bool> DeleteAsync(int CompId)
        {
            using var context = CreateContext();

            var entity = await context.MachineComplain.FindAsync(CompId);
            if (entity == null) return false;

            entity.IsActive = false;       
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(int CompId)
        {
            using var context = CreateContext();

            var entity = await context.MachineComplain.FindAsync(CompId);
            if (entity == null) return false;

            context.MachineComplain.Remove(entity);
            await context.SaveChangesAsync();

            return true;
        }


        // -----------------------
        // Mapping Methods
        // -----------------------

        private MachineComplain MapDtoToEntity(MachineComplainDto dto)
        {
            return new MachineComplain
            {
                CompId = dto.CompId,

                IssueDate = dto.IssueDate,
                ZoneId = dto.ZoneId,
                UnitId = dto.UnitId,
                MachineID = dto.MachineID,
                OperatorId = dto.OperatorId,
                OperatorName = dto.OperatorName,

                Shift = dto.Shift,
                IssueType = dto.IssueType,
                IssueDescription = dto.IssueDescription,
                Status = dto.Status,

                TechResponsId = dto.TechResponsId,
                TechInChargeId = dto.TechInChargeId,
                TechAssignedId = dto.TechAssignedId,
                RepairStartTime = dto.RepairStartTime,
                RepairEndTime = dto.RepairEndTime,
                TotalDownTime = dto.TotalDownTime,

                RepairRemarks = dto.RepairRemarks,

                IsActive = true,

                CrDt = dto.CrDt,
                CrBy = dto.CrBy,
                EditDt = dto.EditDt,
                EditBy = dto.EditBy
            };
        }

        private void UpdateEntity(MachineComplain entity, MachineComplainDto dto)
        {
            entity.IssueDate = dto.IssueDate;
            entity.ZoneId = dto.ZoneId;
            entity.UnitId = dto.UnitId;
            entity.MachineID = dto.MachineID;
            entity.OperatorId = dto.OperatorId;
            entity.OperatorName = dto.OperatorName;

            entity.Shift = dto.Shift;
            entity.IssueType = dto.IssueType;
            entity.IssueDescription = dto.IssueDescription;
            entity.Status = dto.Status;

            entity.TechResponsId = dto.TechResponsId;
            entity.TechInChargeId = dto.TechInChargeId;
            entity.TechAssignedId = dto.TechAssignedId;

            // entity.RepairStartTime = dto.RepairStartTime;
            // entity.RepairEndTime = dto.RepairEndTime;
            // entity.TotalDownTime = dto.TotalDownTime;

            entity.RepairRemarks = dto.RepairRemarks;

            entity.IsActive = true;

               entity.EditDt = DateTime.Now;
            entity.EditBy = dto.userId;
        }


// Add to MachineComplainService.cs

public async Task<bool> PunchInAsync(int CompId, int TechId)
{
    using var context = CreateContext();

    var entity = await context.MachineComplain.FindAsync(CompId);
    if (entity == null) return false;

    // Update fields
    entity.Status = "InProgress"; 
    entity.RepairStartTime = DateTime.Now;
    entity.TechResponsId = TechId; // Save who accepted the job
    
    // Audit fields
    entity.EditDt = DateTime.Now;
    entity.EditBy = Guid.NewGuid(); // In real app, use CurrentUser ID

    await context.SaveChangesAsync();
    return true;
}

public async Task<bool> PunchOutAsync(int CompId)
{
    using var context = CreateContext();

    var entity = await context.MachineComplain.FindAsync(CompId);
    if (entity == null) return false;

    // Update fields
    entity.Status = "Completed"; // Or "Closed"
    entity.RepairEndTime = DateTime.Now;

    // Calculate Total Downtime if start time exists
    if (entity.RepairStartTime.HasValue)
    {
        var duration = entity.RepairEndTime.Value - entity.RepairStartTime.Value;
        entity.TotalDownTime = duration;
    }

    entity.EditDt = DateTime.Now;
    entity.EditBy = Guid.NewGuid();

    await context.SaveChangesAsync();
    return true;
}













    }














    
}
