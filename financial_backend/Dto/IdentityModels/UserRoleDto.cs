
namespace garmentsiq.DTOs.UserRoles

{
    // For creating a new role
    public class UserRoleCreateDto
    {
        public string RoleName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PermissionGroupId { get; set; } = string.Empty;
    }

    // For updating an existing role
    public class UserRoleUpdateDto
    {
        public string RoleName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PermissionGroupId { get; set; } = string.Empty;
    }

    // For returning role data from the database
    public class UserRoleResponseDto
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }       // Matches DB column `Guid`
        public string RoleName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string PermissionGroupId { get; set; } = string.Empty;
  
    public List<PermissionProjectDto> Projects { get; set; } = new();

    }



    public class PermissionProjectDto
{
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }
}
}
