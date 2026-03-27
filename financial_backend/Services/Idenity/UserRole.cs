using garmentsiq.DTOs.UserRoles;
using garmentsiq.DapperConnection;
using Microsoft.Extensions.Logging;
using garmentsiq.Data;
using System.Dynamic;

namespace garmentsiq.UserRole
{
    public class RoleService
    {
        private readonly DapperService _dapper;
        private readonly ILogger<RoleService> _logger;

        public RoleService(DapperService dapper, ILogger<RoleService> logger)
        {
            _dapper = dapper;
            _logger = logger;
        }

        // CREATE ROLE
        public async Task<bool> CreateRoleAsync(UserRoleCreateDto dto)
        {
            try
            {
                const string sql = @"
                    INSERT INTO UserRoles (Guid, RoleName, ShortName, Description, CreatedAt,PermissionGroupId)
                    VALUES (NEWID(), @RoleName, @ShortName, @Description, GETDATE() , @PermissionGroupId);";

                int rows = await _dapper.ExecuteAsync(
                    sql,
                    DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.RoleName,
                        dto.ShortName,
                        dto.Description,
                        dto.PermissionGroupId
                    }
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user role");
                return false;
            }
        }








 



        // GET ALL ROLES
        // public async Task<IEnumerable<UserRoleResponseDto>> GetAllRolesAsync()
        // {
        //     try
        //     {
        //         const string sql = @"
        //             SELECT 
        //                 Id,
        //                 Guid,
        //                 RoleName,
        //                 ShortName,
        //                 PermissionGroupId,
        //                 Description,
        //                 CreatedAt
        //             FROM UserRoles
        //             ORDER BY Id DESC;";

        //         return await _dapper.QueryAsync<UserRoleResponseDto>(
        //             sql,
        //             DatabaseConnectionName.Maintenance
        //         );
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error fetching user roles");
        //         return Enumerable.Empty<UserRoleResponseDto>();
        //     }
        // }



// Service method
public async Task<IEnumerable<UserRoleResponseDto>> GetAllRolesAsync()
{
    try
    {
        const string sql = @"
            SELECT 
                ur.Id AS RoleId,
                ur.Guid,
                ur.RoleName,
                ur.ShortName,
                ur.PermissionGroupId,
                ur.Description,
                ur.CreatedAt,
                pgp.ProjectId,
                p.Name AS ProjectName
            FROM UserRoles ur
            LEFT JOIN PermissionGroupProjects pgp
                ON ur.PermissionGroupId = pgp.PermissionGroupId
            LEFT JOIN Projects p
                ON p.Id = pgp.ProjectId
            ORDER BY ur.Id DESC;";

        // Query Dapper dynamically
        var rows = await _dapper.QueryAsync<dynamic>(
            sql,
            DatabaseConnectionName.Maintenance
        );

        var roleDict = new Dictionary<int, UserRoleResponseDto>();

        foreach (var row in rows)
        {
            // Cast dynamic properties explicitly
            int roleId = (int)row.RoleId;

            if (!roleDict.TryGetValue(roleId, out var role))
            {
                role = new UserRoleResponseDto
                {
                    Id = roleId,
                    Guid = (Guid)row.Guid,
                    RoleName = row.RoleName?.ToString() ?? string.Empty,
                    ShortName = row.ShortName?.ToString() ?? string.Empty,
                    PermissionGroupId = ((int)row.PermissionGroupId).ToString(),
                    Description = row.Description?.ToString() ?? string.Empty,
                    CreatedAt = (DateTime)row.CreatedAt,
                    Projects = new List<PermissionProjectDto>()
                };

                roleDict.Add(roleId, role);
            }

            // Add project if exists
            if (row.ProjectId != null)
            {
                role.Projects.Add(new PermissionProjectDto
                {
                    ProjectId = (int)row.ProjectId,
                    ProjectName = row.ProjectName?.ToString()
                });
            }
        }

        return roleDict.Values;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching user roles");
        return Enumerable.Empty<UserRoleResponseDto>();
    }
}
 




// public class ProjectDtox
// {
//     public int ProjectId { get; set; }
//     public string ProjectName { get; set; } = string.Empty;
// }

// // Updated UserRoleResponseDto to include typed Projects list
// public class UserRoleResponseDtox
// {
//     public int Id { get; set; }
//     public Guid Guid { get; set; }
//     public string RoleName { get; set; } = string.Empty;
//     public string ShortName { get; set; } = string.Empty;
//     public int PermissionGroupId { get; set; }
//     public string Description { get; set; } = string.Empty;
//     public DateTime CreatedAt { get; set; }
//     public List<ProjectDtox> Projects { get; set; } = new List<ProjectDtox>();
// }



// public async Task<IEnumerable<UserRoleResponseDtox>> GetAllRolesAsync()
// {
//     try
//     {
//         // Single query fetching roles with their projects
//         const string sql = @"
//             SELECT 
//                 ur.Id AS RoleId,
//                 ur.Guid,
//                 ur.RoleName,
//                 ur.ShortName,
//                 ur.PermissionGroupId,
//                 ur.Description,
//                 ur.CreatedAt,
//                 p.Id AS ProjectId,
//                 p.Name AS ProjectName
//             FROM UserRoles ur
//             LEFT JOIN PermissionGroupProjects pgp 
//                 ON ur.PermissionGroupId = pgp.PermissionGroupId
//             LEFT JOIN Projects p 
//                 ON p.Id = pgp.ProjectId
//             ORDER BY ur.Id DESC;
//         ";

//         // Fetch rows dynamically
//         var rows = await _dapper.QueryAsync<dynamic>(sql, DatabaseConnectionName.Accessify);

//         var roleDict = new Dictionary<int, UserRoleResponseDtox>();

//         foreach (var row in rows)
//         {
//             int roleId = row.RoleId;

//             // If the role is not yet in the dictionary, create it
//             if (!roleDict.TryGetValue(roleId, out var role))
//             {
//                 role = new UserRoleResponseDtox
//                 {
//                     Id = row.RoleId,
//                     Guid = row.Guid,
//                     RoleName = row.RoleName,
//                     ShortName = row.ShortName,
//                     PermissionGroupId = row.PermissionGroupId,
//                     Description = row.Description,
//                     CreatedAt = row.CreatedAt,
//                     Projects = new List<ProjectDtox>()
//                 };
//                 roleDict.Add(roleId, role);
//             }

//             // If the project exists, add it to the role's Projects list
//             if (row.ProjectId != null)
//             {
//                 role.Projects.Add(new ProjectDtox
//                 {
//                     ProjectId = (int)row.ProjectId,
//                     ProjectName = row.ProjectName?.ToString() ?? string.Empty
//                 });
//             }
//         }

//         _logger.LogInformation($"Fetched {roleDict.Count} roles with projects.");

//         return roleDict.Values;
//     }
//     catch (Exception ex)
//     {
//         _logger.LogError(ex, "Error fetching user roles with projects");
//         return Enumerable.Empty<UserRoleResponseDtox>();
//     }
// }
 







        // GET ROLE BY ID
        public async Task<UserRoleResponseDto?> GetRoleByIdAsync(int id)
        {
            try
            {
                const string sql = @"
                    SELECT 
                        Id,
                        Guid,
                        RoleName,
                        ShortName,
                        Description,
                        PermissionGroupId,
                        CreatedAt
                    FROM UserRoles
                    WHERE Id = @Id;";

                return await _dapper.QueryFirstOrDefaultAsync<UserRoleResponseDto>(
                    sql,
                    DatabaseConnectionName.Maintenance,
                    new { Id = id }
                );



             
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching role by Id: {id}");
                return null;
            }
        }











        // UPDATE ROLE
        public async Task<bool> UpdateRoleAsync(int id, UserRoleUpdateDto dto)
        {
            try
            {
                _logger.LogInformation($"Updating role Id: {id} with PermissionGroupId: {dto.PermissionGroupId}");
                const string sql = @"
                    UPDATE UserRoles 
                    SET 
                        RoleName = @RoleName,
                        ShortName = @ShortName,
                        Description = @Description,
                        PermissionGroupId = @PermissionGroupId 

                    WHERE Id = @Id;";

                int rows = await _dapper.ExecuteAsync(
                    sql,
                    DatabaseConnectionName.Maintenance,
                    new
                    {
                        Id = id,
                        dto.RoleName,
                        dto.ShortName,
                        dto.Description,
                        dto.PermissionGroupId
                    }
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating role Id: {id}");
                return false;
            }
        }

        // DELETE ROLE
        public async Task<bool> DeleteRoleAsync(int id)
        {
            try
            {
                const string sql = @"DELETE FROM UserRoles WHERE Id = @Id;";

                int rows = await _dapper.ExecuteAsync(
                    sql,
                    DatabaseConnectionName.Maintenance,
                    new { Id = id }
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting role Id: {id}");
                return false;
            }
        }
    }
}
