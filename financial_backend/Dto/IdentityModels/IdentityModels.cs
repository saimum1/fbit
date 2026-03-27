namespace garmentsiq.IdentityModels
{
    public class UserRegisterDto
    {
        public string UserCode { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Phone { get; set; }
        public int? PermissionGroupId { get; set; }
        public int? RoleId { get; set; }
        public bool? SendMail { get; set; } = false;
        public string? ClientDomain { get; set; }= string.Empty;
        public string? UserType { get; set; }= string.Empty; 
         public int? ZoneId { get; set; }= null;
        public int? CreatedBy { get; set; }= null;
        public int? UnitId { get; set; }= null;
    } 

    public class UserListDto
    {
         public int Id { get; set; }     
        public string UserCode { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Phone { get; set; }
        public int? PermissionGroupId { get; set; }
        public int? RoleId { get; set; }
        public string? ApprovalType { get; set; }
        public bool isActive { get; set; }
         public int? ZoneId { get; set; }= null;
        public int? UnitId { get; set; }= null;
        public string? UserType { get; set; }= string.Empty;
        public string? CreatedBy { get; set; }= string.Empty;

    }

    public class UserEditDto
    {
        public int Id { get; set; }     

        public string UserCode { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Phone { get; set; }
        public string? SignatureUrl { get; set; }
    
        public int? PermissionGroupId { get; set; }
        public int? RoleId { get; set; } = null;
        public bool? SendMail { get; set; } = false;
        public string? ClientDomain { get; set; }= string.Empty;
        public int? ZoneId { get; set; }= null;

        public int? UnitId { get; set; }= null;
        public string? UserType { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;   
        public int? CreatedBy { get; set; }= null;

    }

    public class UserImageUploadResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? PhotoUrl { get; set; }
    }
    

}
