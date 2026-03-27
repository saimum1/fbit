using garmentsiq.DTOs.UserRoles;
using GarmentsIQ.DTOs.Permissions;

namespace garmentsiq.Dto.IdentityModels
{
    public class UserInfo
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string UserCode { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";   // <-- REQUIRED
        public string? FullName { get; set; } 

        public int? RoleId { get; set; }
        public Guid? ProjectListId { get; set; }

        public string? PhotoUrl { get; set; } 
        public int? PermissionGroupId { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }




       public class UserContextDto
    {
        // Core user info
        public UserInfo User { get; set; } = default!;

        // Role info (optional)
        public UserRoleResponseDto? Role { get; set; }

        // Permission group (optional)
        public PermissionGroupDetailDto? PermissionGroup { get; set; }

        // Accessible projects + menus
        public List<ProjectWithMenusDto> Projects { get; set; } = new();
    }
}
