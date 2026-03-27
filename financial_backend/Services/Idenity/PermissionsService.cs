using GarmentsIQ.DTOs.Permissions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using garmentsiq.Data;
using garmentsiq.DapperConnection;

namespace GarmentsIQ.Services
{
    public class PermissionsService
    {
        private readonly DapperService _dapper;
        private readonly ILogger<PermissionsService> _logger;

        public PermissionsService(DapperService dapper, ILogger<PermissionsService> logger)
        {
            _dapper = dapper;
            _logger = logger;
        }

        // ---------------- Projects ----------------
        // public async Task<bool> CreateProjectAsync(ProjectDto dto)
        // {
        //     try
        //     {
        //         const string sql = @"
        //             INSERT INTO Projects (Name, Description,ShortName)
        //             VALUES (@Name, @Description, @ShortName);";

        //         int rows = await _dapper.ExecuteAsync(sql, DatabaseConnectionName.Maintenance, dto);
        //         return rows > 0;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error creating project");
        //         return false;
        //     }
        // }

        public async Task<bool> CreateProjectAsync(ProjectDto dto)
        {
            try
            {
                const string sql = @"
                INSERT INTO Projects
                (
                    Name,
                    Description,
                    CreatedAt,
                    IsSelected,
                    IsDeleted,
                    ShortName,
                    ForeCastStartMonth,
                    Flen,
                    Year,
                    LinkedwithRollupPlanId,
                    IndustryProductTtype,
                    ForeCastType,
                    CreatedBy
                )
                VALUES
                (
                    @Name,
                    @Description,
                    GETDATE(),
                    ISNULL(@IsSelected,0),
                    ISNULL(@IsDeleted,0),
                    @ShortName,
                    @ForeCastStartMonth,
                    @Flen,
                    @Year,
                    @LinkedwithRollupPlanId,
                    @IndustryProductTtype,
                    @ForeCastType,
                    @CreatedBy
                )";

                int rows = await _dapper.ExecuteAsync(sql, DatabaseConnectionName.Maintenance, dto);

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                return false;
            }
        }










          public async Task<IEnumerable<ProjectDto>> CreateProjectByFinbitAsync()
            {
                try
                {
                    const string sql = @"SELECT * FROM [MT].[dbo].[Projects] where ShortName is not null";

                    var projects = await _dapper.QueryAsync<ProjectDto>(
                        sql,
                        DatabaseConnectionName.Maintenance
                    );

                    return projects;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching projects");
                    return Enumerable.Empty<ProjectDto>();
                }
            }


       public async Task<IEnumerable<ProjectWithMenusDto>> GetProjectsAsync()
            {
                try
                {
                    const string sql = @"
                        SELECT 
                            pr.Id as ProjectId, pr.Name as ProjectName, pr.Description as ProjectDescription,
                            m.Id as MenuId, m.ProjectId as MenuProjectId, m.Name as MenuName, m.PermissionKey as MenuPermissionKey, m.FunctionPermissionKeys as MenuFunctionPermissionKeys,  m.Route as MenuRoute, m.Icon as MenuIcon, m.ParentKey as MenuParentKey
                        FROM Projects pr
                        LEFT JOIN Menus m ON m.ProjectId = pr.Id
                        where pr.IsDeleted = 0 and (m.IsDeleted = 0 or m.Id IS NULL)
                        ORDER BY pr.Id DESC;";

                    var lookup = new Dictionary<int, ProjectWithMenusDto>();

                    var rows = await _dapper.QueryAsync<dynamic>(sql, DatabaseConnectionName.Maintenance);

                    foreach (var row in rows)
                    {
                        int projectId = row.ProjectId;

                        if (!lookup.ContainsKey(projectId))
                        {
                            lookup[projectId] = new ProjectWithMenusDto
                            {
                                Project = new ProjectDto
                                {
                                    Id = row.ProjectId,
                                    Name = row.ProjectName,
                                    Description = row.ProjectDescription
                                },
                                Menus = new List<MenuDto>()
                            };
                        }

                        if (row.MenuId != null)
                        {
                            lookup[projectId].Menus.Add(new MenuDto
                            {
                                Id = row.MenuId,
                                ProjectId = row.MenuProjectId,
                                Name = row.MenuName,
                                PermissionKey = row.MenuPermissionKey,
                                Route = row.MenuRoute,
                                Icon = row.MenuIcon,
                                ParentKey = row.MenuParentKey,
                                FunctionPermissionKeys = row.MenuFunctionPermissionKeys
                            });
                        }
                    }

                    return lookup.Values;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching projects with menus");
                    return Enumerable.Empty<ProjectWithMenusDto>();
                }
            }


        // ---------------- Menus ----------------
        public async Task<bool> CreateMenusAsync(IEnumerable<MenuDto> menus)
        {
            try
            {
                foreach(var menu in menus)
                {
                    const string sql = @"
                        INSERT INTO Menus (ProjectName, Name, PermissionKey, Route, Icon, ParentKey, CreatedAt , FunctionPermissionKeys)
                        VALUES (@ProjectName, @Name, @PermissionKey, @Route, @Icon, @ParentKey, GETDATE(), @FunctionPermissionKeys);";

                    await _dapper.ExecuteAsync(sql, DatabaseConnectionName.Maintenance, menu);
                }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error creating menus");
                return false;
            }
        }


        public async Task<IEnumerable<MenuDto>> GetMenusAsync()
        {
            try
            {
                const string sql = @"
                    SELECT Id, ProjectId, Name, Route, PermissionKey, Icon, ParentKey, FunctionPermissionKeys
                    FROM Menus
                    where IsDeleted = 0
                    ORDER BY Id DESC;";
                return await _dapper.QueryAsync<MenuDto>(sql, DatabaseConnectionName.Maintenance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching menus");
                return Enumerable.Empty<MenuDto>();
            }
        }

        // ---------------- Role Menu Function Permissions ----------------
        public async Task<bool> CreateRoleMenuPermissionAsync(RoleMenuFunctionPermissionDto dto)
        {
            try
            {
                const string sql = @"
                    INSERT INTO RoleMenuFunctionPermissions
                    (RoleId, PermissionKey, CanView, CanCreate, CanUpdate, CanDelete)
                    VALUES (@RoleId, @PermissionKey, @CanView, @CanCreate, @CanUpdate, @CanDelete);";

                int rows = await _dapper.ExecuteAsync(sql, DatabaseConnectionName.Maintenance, dto);
                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role menu function permission");
                return false;
            }
        }

        public async Task<IEnumerable<RoleMenuFunctionPermissionDto>> GetRoleMenuPermissionsAsync(int roleId)
        {
            try
            {
                const string sql = @"
                    SELECT Id, RoleId, PermissionKey, CanView, CanCreate, CanUpdate, CanDelete
                    FROM RoleMenuFunctionPermissions
                    WHERE RoleId = @RoleId;";

                return await _dapper.QueryAsync<RoleMenuFunctionPermissionDto>(sql, DatabaseConnectionName.Maintenance, new { RoleId = roleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching role menu function permissions for RoleId {roleId}");
                return Enumerable.Empty<RoleMenuFunctionPermissionDto>();
            }
        }



        public async Task<bool> CreateProjectWithMenusAsync(ProjectWithMenusDto dto)
        {
            try
            {
                // 1. Insert Project and get its Id
                const string projectSql = @"
                    INSERT INTO Projects (Name, Description, CreatedAt)
                    OUTPUT INSERTED.Id
                    VALUES (@Name, @Description, GETDATE());";

                var projectId = await _dapper.QueryFirstOrDefaultAsync<int>(
                    projectSql,
                    DatabaseConnectionName.Maintenance,
                    new { Name = dto.Project.Name, Description = dto.Project.Description }
                );

                if (projectId <= 0)
                {
                    _logger.LogError("Failed to insert project");
                    return false;
                }

                // 2. Insert Menus for the project
                const string menuSql = @"
                    INSERT INTO Menus (ProjectId, Name, PermissionKey, Route, Icon, ParentKey, FunctionPermissionKeys, CreatedAt)
                    VALUES (@ProjectId, @Name, @PermissionKey, @Route, @Icon, @ParentKey, @FunctionPermissionKeys, GETDATE());";

                foreach (var menu in dto.Menus)
                {
                    await _dapper.ExecuteAsync(
                        menuSql,
                        DatabaseConnectionName.Maintenance,
                        new
                        {
                            ProjectId = projectId,
                            Name = menu.Name,
                            PermissionKey = menu.PermissionKey,
                            Route = menu.Route,
                            Icon = menu.Icon,
                            ParentKey = menu.ParentKey
                            ,FunctionPermissionKeys = menu.FunctionPermissionKeys
                        }
                    );
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project with menus");
                return false;
            }
        }


    //   public async Task<bool> UpdateProjectWithMenusAsync(int projectId, ProjectWithMenusDto dto)
    //     {
    //         try
    //         {
    //             // 1. UPDATE PROJECT
    //             const string updateProjectSql = @"
    //                 UPDATE Projects
    //                 SET Name = @Name,
    //                     Description = @Description
    //                 WHERE Id = @Id;";

    //             await _dapper.ExecuteAsync(
    //                 updateProjectSql,
    //                 DatabaseConnectionName.Accessify,
    //                 new
    //                 {
    //                     Id = projectId,
    //                     Name = dto.Project.Name,
    //                     Description = dto.Project.Description
    //                 }
    //             );

    //             // 2. DELETE OLD MENUS
    //             const string deleteMenuSql = @"DELETE FROM Menus WHERE ProjectId = @ProjectId;";

    //             await _dapper.ExecuteAsync(
    //                 deleteMenuSql,
    //                 DatabaseConnectionName.Accessify,
    //                 new { ProjectId = projectId }
    //             );

    //             // 3. INSERT NEW MENUS
    //             const string insertMenuSql = @"
    //                 INSERT INTO Menus (ProjectId, Name, PermissionKey, Route, Icon, ParentKey, CreatedAt)
    //                 VALUES (@ProjectId, @Name, @PermissionKey, @Route, @Icon, @ParentKey, GETDATE());";

    //             foreach (var menu in dto.Menus)
    //             {
    //                 await _dapper.ExecuteAsync(
    //                     insertMenuSql,
    //                     DatabaseConnectionName.Accessify,
    //                     new
    //                     {
    //                         ProjectId = projectId,
    //                         menu.Name,
    //                         menu.PermissionKey,
    //                         menu.Route,
    //                         menu.Icon,
    //                         menu.ParentKey
    //                     }
    //                 );
    //             }

    //             return true;
    //         }
    //         catch (Exception ex)
    //         {
    //             _logger.LogError(ex, "Error updating project with menus");
    //             return false;
    //         }
    //     }
        





public async Task<bool> UpdateProjectWithMenusAsync(int projectId, ProjectWithMenusDto dto)
{
    try
    {
        // 1️⃣ UPDATE PROJECT
        const string updateProjectSql = @"
            UPDATE Projects
            SET Name = @Name,
                Description = @Description
            WHERE Id = @Id;";

        await _dapper.ExecuteAsync(
            updateProjectSql,
            DatabaseConnectionName.Maintenance,
            new
            {
                Id = projectId,
                Name = dto.Project.Name,
                Description = dto.Project.Description
            }
        );

        // 2️⃣ SOFT-DESELECT ALL EXISTING MENUS
        const string unselectMenusSql = @"
            UPDATE Menus
            SET IsDeleted = 1
            WHERE ProjectId = @ProjectId;";

        await _dapper.ExecuteAsync(
            unselectMenusSql,
            DatabaseConnectionName.Maintenance,
            new { ProjectId = projectId }
        );

        // 3️⃣ UPSERT MENUS (RE-ACTIVATE OR INSERT)
        const string upsertMenuSql = @"
            IF EXISTS (
                SELECT 1 FROM Menus
                WHERE ProjectId = @ProjectId
                  AND PermissionKey = @PermissionKey
            )
            BEGIN
                UPDATE Menus
                SET Name = @Name,
                    Route = @Route,
                    Icon = @Icon,
                    ParentKey = @ParentKey,
                    FunctionPermissionKeys = @FunctionPermissionKeys,
                    IsDeleted = 0
                WHERE ProjectId = @ProjectId
                  AND PermissionKey = @PermissionKey;
            END
            ELSE
            BEGIN
                INSERT INTO Menus
                (
                    ProjectId, Name, PermissionKey, Route,
                    Icon, ParentKey, FunctionPermissionKeys, IsDeleted, CreatedAt
                )
                VALUES
                (
                    @ProjectId, @Name, @PermissionKey, @Route,
                    @Icon, @ParentKey, @FunctionPermissionKeys, 0, GETDATE()
                );
            END";

        foreach (var menu in dto.Menus)
        {
            await _dapper.ExecuteAsync(
                upsertMenuSql,
                DatabaseConnectionName.Maintenance,
                new
                {
                    ProjectId = projectId,
                    menu.Name,
                    menu.PermissionKey,
                    menu.Route,
                    menu.Icon,
                    menu.ParentKey
                    ,menu.FunctionPermissionKeys
                }
            );
        }

        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating project with menus (soft delete)");
        return false;
    }
}



        //          public async Task<bool> DeleteProjectAsync(int projectId)
        // {
        //     try
        //     {
        //         // 1. Delete menus for the project
        //         const string deleteMenusSql = @"DELETE FROM Menus WHERE ProjectId = @ProjectId;";
        //         await _dapper.ExecuteAsync(deleteMenusSql, DatabaseConnectionName.Accessify, new { ProjectId = projectId });

        //         // 2. Delete the project
        //         const string deleteProjectSql = @"DELETE FROM Projects WHERE Id = @Id;";
        //         int rows = await _dapper.ExecuteAsync(deleteProjectSql, DatabaseConnectionName.Accessify, new { Id = projectId });

        //         return rows > 0;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, $"Error deleting project with Id {projectId}");
        //         return false;
        //     }
        // }



                     public async Task<bool> DeleteProjectAsync(int projectId)
        {
            try
            {
                // 1. Delete menus for the project
                const string deleteMenusSql = @"Update Menus SET IsDeleted = 1  WHERE ProjectId = @ProjectId;";
                await _dapper.ExecuteAsync(deleteMenusSql, DatabaseConnectionName.Maintenance, new { ProjectId = projectId });

                // 2. Delete the project
                const string deleteProjectSql = @"Update Projects SET IsDeleted = 1  WHERE Id = @Id;";
                int rows = await _dapper.ExecuteAsync(deleteProjectSql, DatabaseConnectionName.Maintenance, new { Id = projectId });

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting project with Id {projectId}");
                return false;
            }
        }


    }
}
