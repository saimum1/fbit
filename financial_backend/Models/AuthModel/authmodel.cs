using garmentsiq.Dto.IdentityModels;

namespace garmentsiq.Models
{
    public class User
    {
        // public int UserId { get; set; }
        // public string? UserCode { get; set; }
        // public string? UserName { get; set; }
        // public string? EmpCode { get; set; }
        // public string? Email { get; set; }
        // public string? AddBy { get; set; }
        // public DateTime? AddDate { get; set; }
        // public string? UpdateBy { get; set; }
        // public DateTime? UpdateDate { get; set; }
        // // public string? Password { get; set; } 
        // public string? UserType { get; set; }
        // public bool? Active { get; set; }
        // public string? Permissions { get; set; }
        // public string? Department { get; set; }
        // public string? Section { get; set; }
        // public string? Dashboard { get; set; }
        // public string? PIApproval { get; set; }


        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string UserCode { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";   // <-- REQUIRED
        public string? FullName { get; set; } 

        public int? RoleId { get; set; }
        public Guid? ProjectListId { get; set; }

        public string? PhotoUrl { get; set; } 
        public string? Phone { get; set; } 
        public string? SignatureUrl { get; set; }
        public string? UserType { get; set; } 
        public int? PermissionGroupId { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? ZoneId { get; set; }
        public int? UnitId { get; set; }

    }




     public class UserLogged
    {
        public User? User { get; set; }  
        public string? Token { get; set; } 
        public dynamic? UserContext { get; set; }
       
    }
}
