namespace GarmentsIQ.DTOs.Permissions
{
    public class ProjectDto
    {
       
         public int? Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsSelected { get; set; }

    public bool? IsDeleted { get; set; }

    public string? ShortName { get; set; }

    public string? ForeCastStartMonth { get; set; }

    public int? Flen { get; set; }

    public int? Year { get; set; }

    public int? LinkedwithRollupPlanId { get; set; }

    public int? IndustryProductTtype { get; set; }

    public string? ForeCastType { get; set; }

    public int? CreatedBy { get; set; }
    }

 

    public class MenuDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Route { get; set; }
        public string PermissionKey { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string? ParentKey { get; set; }
        public string? FunctionPermissionKeys { get; set; }
    }

    public class RoleMenuFunctionPermissionDto
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string PermissionKey { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanDelete { get; set; }
    }

     public class ProjectWithMenusDto
    {
        public ProjectDto Project { get; set; } = new ProjectDto();
        public List<MenuDto> Menus { get; set; } = new List<MenuDto>();
    }






    public class PermissionGroupDto
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = "";
        // public string CreatedAt { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public List<PermissionGroupProjectDto> Projects { get; set; } = new();
    }

    public class CreatePermissionGroupDto
{
    public string GroupName { get; set; } = string.Empty;
    public List<PermissionGroupProjectDto> Projects { get; set; } = new List<PermissionGroupProjectDto>();
}

 
    public class PermissionGroupProjectDto
{
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }
    public List<PermissionGroupMenuDto> Menus { get; set; } = new List<PermissionGroupMenuDto>();
}


    public class PermissionGroupMenuDto
    {
        public int MenuId { get; set; }
         public string? PermissionKeysText { get; set; }
        public bool IsSelected { get; set; }
        public string PermissionKeys { get; set; } = "";



    }

    public class PermissionGroupListDto
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }



    public class UpdatePermissionGroupDto
{
    public string? GroupName { get; set; }
    public List<UpdatePermissionGroupProjectDto> Projects { get; set; } = new List<UpdatePermissionGroupProjectDto>();
}


public class UpdatePermissionGroupProjectDto
{
    public int ProjectId { get; set; }
    public List<UpdatePermissionGroupMenuDto> Menus { get; set; } = new List<UpdatePermissionGroupMenuDto>();
}

public class UpdatePermissionGroupMenuDto
{
    public int MenuId { get; set; }
    public bool IsSelected { get; set; }
    public string? PermissionKeys { get; set; }
}







public class PermissionGroupDetailDto
{
    public int Id { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<GroupProjectDto> Projects { get; set; } = new List<GroupProjectDto>();
}

public class GroupProjectDto
{
    public int GroupProjectId { get; set; }  // Mapping table ID
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public List<GroupMenuDto> Menus { get; set; } = new List<GroupMenuDto>();
}

public class GroupMenuDto
{
    public int MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public string PermissionKeys { get; set; } = string.Empty;
    public string? FunctionPermissionKeys { get; set; }
}


}
