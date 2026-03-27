using GarmentsIQ.DTOs.Permissions;
using garmentsiq.DapperConnection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using garmentsiq.Data;

namespace GarmentsIQ.Services
{
    public class PermissionGroupService
    {
        private readonly DapperService _dapper;
        private readonly ILogger<PermissionGroupService> _logger;

        public PermissionGroupService(DapperService dapper, ILogger<PermissionGroupService> logger)
        {
            _dapper = dapper;
            _logger = logger;
        }

        // ===================== CREATE =====================
        public async Task<int> CreateAsync(CreatePermissionGroupDto dto)
        {
            try
            {
                const string createGroupSql = @"
                    INSERT INTO PermissionGroups (GroupName, CreatedAt)
                    OUTPUT INSERTED.Id
                    VALUES (@GroupName, GETDATE());";

                int groupId = await _dapper.QueryFirstOrDefaultAsync<int>(
                    createGroupSql,
                    DatabaseConnectionName.Maintenance,
                    new { dto.GroupName }
                );

                if (groupId <= 0)
                    return 0;

                foreach (var proj in dto.Projects)
                {
                    int projectMapId = await _dapper.QueryFirstOrDefaultAsync<int>(
                        @"INSERT INTO PermissionGroupProjects (PermissionGroupId, ProjectId)
                          OUTPUT INSERTED.Id
                          VALUES (@GroupId, @ProjectId);",
                        DatabaseConnectionName.Maintenance,
                        new { GroupId = groupId, ProjectId = proj.ProjectId }
                    );

                    foreach (var menu in proj.Menus)
                    {
                       await _dapper.ExecuteAsync(
                        @"INSERT INTO PermissionGroupMenus 
                        (PermissionGroupProjectId, MenuId, IsSelected, PermissionKeys)
                        VALUES (@MapId, @MenuId, @IsSelected, @PermissionKeys);",
                        DatabaseConnectionName.Maintenance,
                        new
                        {
                            MapId = projectMapId,
                            MenuId = menu.MenuId,
                            IsSelected = menu.IsSelected, // all menus coming from frontend are selected
                            PermissionKeys = menu.PermissionKeysText ?? string.Empty 
                        }
                    );


                                        }
                }

                return groupId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating permission group");
                return 0;
            }
        }

        // ===================== LIST =====================
        // public async Task<IEnumerable<PermissionGroupListDto>> GetAllAsync()
        // {
        //     try
        //     {
        //         const string sql = @"SELECT Id, GroupName, CreatedAt FROM PermissionGroups ORDER BY Id DESC;";

        //         return await _dapper.QueryAsync<PermissionGroupListDto>(
        //             sql,
        //             DatabaseConnectionName.Accessify
        //         );
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error fetching permission groups");
        //         return Enumerable.Empty<PermissionGroupListDto>();
        //     }
        // }













 

public async Task<IEnumerable<PermissionGroupDto>> GetAllAsync()
{
    try
    {
        // Fetch permission groups with their projects
        const string sql = @"
            SELECT 
                pg.Id AS PermissionGroupId,
                pg.GroupName,
                pg.CreatedAt,
                p.Id AS ProjectId,
                p.Name as ProjectName
            FROM PermissionGroups pg
            LEFT JOIN PermissionGroupProjects pgp 
                ON pg.Id = pgp.PermissionGroupId
            LEFT JOIN Projects p 
                ON p.Id = pgp.ProjectId
            ORDER BY pg.Id DESC;
        ";

        var rows = await _dapper.QueryAsync<dynamic>(sql, DatabaseConnectionName.Maintenance);

        var groupDict = new Dictionary<int, PermissionGroupDto>();

        foreach (var row in rows)
        {
            int groupId = row.PermissionGroupId;

            if (!groupDict.TryGetValue(groupId, out var group))
            {
                group = new PermissionGroupDto
                {
                    Id = row.PermissionGroupId,
                    GroupName = row.GroupName,
                    // CreatedAt = row.CreatedAt, 
                    CreatedAt = (DateTime)row.CreatedAt,

                    Projects = new List<PermissionGroupProjectDto>()
                };
                groupDict.Add(groupId, group);
            }

            if (row.ProjectId != null)
            {
                group.Projects.Add(new PermissionGroupProjectDto
                {
                    ProjectId = (int)row.ProjectId,
                    Menus = new List<PermissionGroupMenuDto>() ,
                    ProjectName = row.ProjectName,
                });
            }
        }

        _logger.LogInformation($"Fetched {groupDict.Count} permission groups with projects.");

        return groupDict.Values;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching permission groups with projects");
        return Enumerable.Empty<PermissionGroupDto>();
    }
}























        // public async Task<PermissionGroupDetailDto?> GetByIdAsync(int groupId)
        // {
        //     try
        //     {
        //         // 1. Get group info
        //         const string groupSql = @"SELECT Id, GroupName, CreatedAt FROM PermissionGroups WHERE Id = @Id;";
        //         var group = await _dapper.QueryFirstOrDefaultAsync<PermissionGroupDetailDto>(
        //             groupSql,
        //             DatabaseConnectionName.Accessify,
        //             new { Id = groupId }
        //         );

        //         if (group == null) return null;

        //         // 2. Get projects linked to group
        //         const string projectsSql = @"
        //             SELECT pgp.Id AS GroupProjectId, p.Id AS ProjectId, p.Name AS ProjectName
        //             FROM PermissionGroupProjects pgp
        //             INNER JOIN Projects p ON pgp.ProjectId = p.Id
        //             WHERE pgp.PermissionGroupId = @GroupId;";

        //         var projects = (await _dapper.QueryAsync<GroupProjectDto>(
        //             projectsSql,
        //             DatabaseConnectionName.Accessify,
        //             new { GroupId = groupId }
        //         )).ToList();

        //         // 3. Get menus for each project
        //         foreach (var proj in projects)
        //         {
        //             const string menusSql = @"
        //                 SELECT m.Id AS MenuId, m.Name AS MenuName, pgm.IsSelected, pgm.PermissionKeys
        //                 FROM PermissionGroupMenus pgm
        //                 INNER JOIN Menus m ON pgm.MenuId = m.Id
        //                 WHERE pgm.PermissionGroupProjectId = @GroupProjectId;";

        //             proj.Menus = (await _dapper.QueryAsync<GroupMenuDto>(
        //                 menusSql,
        //                 DatabaseConnectionName.Accessify,
        //                 new { GroupProjectId = proj.GroupProjectId }
        //             )).ToList();
        //         }

        //         group.Projects = projects;

        //         return group;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, $"Error fetching permission group {groupId}");
        //         return null;
        //     }
        // }


        // ===================== DELETE =====================
     
     
     
     
     
     public async Task<PermissionGroupDetailDto?> GetByIdAsync(int groupId)
{
    try
    {
        // 1. Get group info
        const string groupSql = @"SELECT Id, GroupName, CreatedAt FROM PermissionGroups WHERE Id = @Id;";
        var group = await _dapper.QueryFirstOrDefaultAsync<PermissionGroupDetailDto>(
            groupSql,
            DatabaseConnectionName.Maintenance,
            new { Id = groupId }
        );

        if (group == null) return null;

        // 2. Get projects linked to group
        const string projectsSql = @"
            SELECT pgp.Id AS GroupProjectId, p.Id AS ProjectId, p.Name AS ProjectName
            FROM PermissionGroupProjects pgp
            INNER JOIN Projects p ON pgp.ProjectId = p.Id
            WHERE pgp.PermissionGroupId = @GroupId;";

        var projects = (await _dapper.QueryAsync<GroupProjectDto>(
            projectsSql,
            DatabaseConnectionName.Maintenance,
            new { GroupId = groupId }
        )).ToList();

        // 3. Get menus for each project
        foreach (var proj in projects)
        {
            const string menusSql = @"
                SELECT m.Id AS MenuId, m.Name AS MenuName,m.FunctionPermissionKeys, pgm.IsSelected, pgm.PermissionKeys
                FROM PermissionGroupMenus pgm
                INNER JOIN Menus m ON pgm.MenuId = m.Id
                WHERE pgm.PermissionGroupProjectId = @GroupProjectId;";

            proj.Menus = (await _dapper.QueryAsync<GroupMenuDto>(
                menusSql,
                DatabaseConnectionName.Maintenance,
                new { GroupProjectId = proj.GroupProjectId }
            )).ToList();
        }

        group.Projects = projects;

        return group;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error fetching permission group {groupId}");
        return null;
    }
}

     
     
     
     
     
     
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                const string deleteSql = @"
                    DELETE pgm FROM PermissionGroupMenus pgm
                        INNER JOIN PermissionGroupProjects pgp ON pgm.PermissionGroupProjectId = pgp.Id
                        WHERE pgp.PermissionGroupId = @Id;

                    DELETE FROM PermissionGroupProjects WHERE PermissionGroupId = @Id;
                    DELETE FROM PermissionGroups WHERE Id = @Id;";

                await _dapper.ExecuteAsync(deleteSql, DatabaseConnectionName.Maintenance, new { Id = id });

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting permission group");
                return false;
            }
        }





        public async Task<bool> UpdateAsync(int groupId, UpdatePermissionGroupDto dto)
        {
            try
            {
                // 1️⃣ Update group name
                const string updateGroupSql = @"
                    UPDATE PermissionGroups
                    SET GroupName = @GroupName
                    WHERE Id = @Id;
                ";
                await _dapper.ExecuteAsync(updateGroupSql, DatabaseConnectionName.Maintenance,
                    new { GroupName = dto.GroupName, Id = groupId });

                // 2️⃣ Get existing project mappings
                const string existingProjectsSql = @"
                    SELECT Id AS ProjectMapId, ProjectId
                    FROM PermissionGroupProjects
                    WHERE PermissionGroupId = @GroupId;
                ";
                var existingProjects = (await _dapper.QueryAsync<(int ProjectMapId, int ProjectId)>(
                    existingProjectsSql, DatabaseConnectionName.Maintenance, new { GroupId = groupId }
                )).ToList();

                var incomingProjectIds = dto.Projects.Select(p => p.ProjectId).ToList();

                // 3️⃣ Handle deleted projects
                foreach (var existingProject in existingProjects)
                {
                    if (!incomingProjectIds.Contains(existingProject.ProjectId))
                    {
                        await _dapper.ExecuteAsync(@"
                            DELETE FROM PermissionGroupMenus WHERE PermissionGroupProjectId = @ProjectMapId;
                            DELETE FROM PermissionGroupProjects WHERE Id = @ProjectMapId;
                        ", DatabaseConnectionName.Maintenance, new { ProjectMapId = existingProject.ProjectMapId });
                    }
                }

                // 4️⃣ Insert/update projects and menus
                foreach (var proj in dto.Projects)
                {
                    // Check if project mapping exists
                    var existingProject = existingProjects.FirstOrDefault(ep => ep.ProjectId == proj.ProjectId);
                    int projectMapId;

                    if (existingProject.ProjectMapId > 0)
                    {
                        projectMapId = existingProject.ProjectMapId;
                    }
                    else
                    {
                        // Insert new project mapping
                        const string insertProjectSql = @"
                            INSERT INTO PermissionGroupProjects (PermissionGroupId, ProjectId)
                            OUTPUT INSERTED.Id
                            VALUES (@GroupId, @ProjectId);
                        ";
                        projectMapId = await _dapper.QueryFirstOrDefaultAsync<int>(
                            insertProjectSql, DatabaseConnectionName.Maintenance,
                            new { GroupId = groupId, ProjectId = proj.ProjectId }
                        );
                    }

                    // Get existing menus for this project mapping
                    const string existingMenusSql = @"
                        SELECT Id AS MenuMapId, MenuId
                        FROM PermissionGroupMenus
                        WHERE PermissionGroupProjectId = @ProjectMapId;
                    ";
                    var existingMenus = (await _dapper.QueryAsync<(int MenuMapId, int MenuId)>(
                        existingMenusSql, DatabaseConnectionName.Maintenance, new { ProjectMapId = projectMapId }
                    )).ToList();

                    foreach (var menu in proj.Menus)
                    {
                        var existingMenu = existingMenus.FirstOrDefault(m => m.MenuId == menu.MenuId);

                        if (existingMenu.MenuMapId > 0)
                        {
                            // Update existing menu
                            const string updateMenuSql = @"
                                UPDATE PermissionGroupMenus
                                SET IsSelected = @IsSelected,
                                    PermissionKeys = @PermissionKeys
                                WHERE Id = @MenuMapId;
                            ";
                            await _dapper.ExecuteAsync(updateMenuSql, DatabaseConnectionName.Maintenance, new
                            {
                                IsSelected = menu.IsSelected,
                                PermissionKeys = menu.PermissionKeys ?? string.Empty,
                                MenuMapId = existingMenu.MenuMapId
                            });
                        }
                        else
                        {
                            // Insert new menu
                            const string insertMenuSql = @"
                                INSERT INTO PermissionGroupMenus
                                    (PermissionGroupProjectId, MenuId, IsSelected, PermissionKeys)
                                VALUES
                                    (@ProjectMapId, @MenuId, @IsSelected, @PermissionKeys);
                            ";
                            await _dapper.ExecuteAsync(insertMenuSql, DatabaseConnectionName.Maintenance, new
                            {
                                ProjectMapId = projectMapId,
                                MenuId = menu.MenuId,
                                IsSelected = menu.IsSelected,
                                PermissionKeys = menu.PermissionKeys ?? string.Empty
                            });
                        }
                    }

                    // Remove menus that are no longer in incoming list
                    var incomingMenuIds = proj.Menus.Select(m => m.MenuId).ToList();
                    var menusToDelete = existingMenus.Where(m => !incomingMenuIds.Contains(m.MenuId)).ToList();
                    foreach (var delMenu in menusToDelete)
                    {
                        await _dapper.ExecuteAsync(@"
                            DELETE FROM PermissionGroupMenus WHERE Id = @MenuMapId;
                        ", DatabaseConnectionName.Maintenance, new { MenuMapId = delMenu.MenuMapId });
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating permission group {groupId}");
                return false;
            }
        }

 



       


    }
}
