using garmentsiq.DapperConnection;
using garmentsiq.IdentityModels;
using Microsoft.Extensions.Logging;
using Sprache;
using System.Threading.Tasks;

namespace garmentsiq.IdentityServices
{
    public class UserRegistrationService
    {
        private readonly DapperService _dapper;
        private readonly IdentityPasswordService _passwordService;
        private readonly ILogger<UserRegistrationService> _logger;
        private readonly IMailService _mailService;

        public UserRegistrationService(
            DapperService dapper,
            IdentityPasswordService passwordService,
            ILogger<UserRegistrationService> logger,
            IMailService mailService
            )
        {
            _dapper = dapper;
            _passwordService = passwordService;
            _logger = logger;
            _mailService = mailService;
        }

        // public async Task<bool> RegisterUserAsync(UserRegisterDto dto)
        // { 
        //     try
        //     {
        //         // Hash the password using Identity
        //         var hashedPassword = _passwordService.HashPassword(dto.Password);

        //         string sql = @"
        //             INSERT INTO userinfo
        //             (UserCode, Email, PasswordHash, FullName, PhotoUrl, PermissionGroupId, IsActive, CreatedAt,RoleId , ZoneId, UnitId ,UserType)
        //             VALUES
        //             (@UserCode, @Email, @PasswordHash, @FullName, @PhotoUrl, @PermissionGroupId, 1, GETDATE() ,@RoleId, @ZoneId, @UnitId,@UserType);";

        //         var result = await _dapper.ExecuteAsync(sql, 
        //             Data.DatabaseConnectionName.Maintenance,
        //             new
        //             {
        //                 dto.UserCode,
        //                 dto.Email,
        //                 PasswordHash = dto.Password,
        //                 dto.FullName,
        //                 dto.PhotoUrl,
        //                 dto.PermissionGroupId,
        //                 dto.RoleId,
        //                 dto.ZoneId,
        //                 dto.UnitId,
        //                 dto.UserType
        //             });

        //         if (result > 0)
        //         {
        //             _logger.LogInformation("User {Email} registered successfully.", dto.Email);

        //             if(dto.SendMail == true)
        //             {

        //             try
        //             {
        //                 string frontendDomain = dto.ClientDomain ?? "domain not provided"; 

        //                 string emailBody = $@"
        //                     <p>Hello {dto.FullName},</p>
        //                     <p>Your user account has been created on <b>{frontendDomain}</b>.</p>
        //                     <p><b>Temporary Password:</b> {dto.Password}</p>
        //                     <p>Please login and change your password immediately.</p>
        //                     <br/>
        //                     <p>ERP Team</p>";

        //                 await _mailService.SendEmailAsync(
        //                     dto.Email,
        //                     "ERP Account Created",
        //                     emailBody
        //                 );
        //             }
        //             catch (Exception ex)
        //             {
        //                 _logger.LogWarning(ex, "User created but email not sent to {Email}", dto.Email);
        //             }

        //             }
        //         }


        //         return result > 0;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error registering user {UserCode}", dto.UserCode);
        //         return false;
        //     }
        // }


        public async Task<(bool Success, string Message)> RegisterUserAsync(UserRegisterDto dto)
        {
            try
            {
                // 1️⃣ Check if UserCode already exists
                string checkUserCodeSql = @"
            SELECT COUNT(1) 
            FROM userinfo 
            WHERE UserCode = @UserCode";

                var userCodeExists = await _dapper.QueryFirstOrDefaultAsync<int>(
                    checkUserCodeSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { dto.UserCode }
                );

                if (userCodeExists > 0)
                {
                    _logger.LogWarning("UserCode {UserCode} already exists.", dto.UserCode);
                    return (true, $"UserCode '{dto.UserCode}' already exists.");
                }

                // 2️⃣ Check if Email already exists
                string checkEmailSql = @"
            SELECT COUNT(1) 
            FROM userinfo 
            WHERE Email = @Email";

                var emailExists = await _dapper.QueryFirstOrDefaultAsync<int>(
                    checkEmailSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { dto.Email }
                );

                if (emailExists > 0)
                {
                    _logger.LogWarning("Email {Email} already exists.", dto.Email);
                    return (true, $"Email '{dto.Email}' already exists.");
                }

                // 3️⃣ Hash the password using Identity
                var hashedPassword = _passwordService.HashPassword(dto.Password);

                // 4️⃣ Insert the user
                string sql = @"
            INSERT INTO userinfo
            (UserCode, Email, PasswordHash, FullName,PhotoUrl, Phone, PermissionGroupId, IsActive, CreatedAt, RoleId , ZoneId, UnitId ,UserType,CreatedBy)
            VALUES
            (@UserCode, @Email, @PasswordHash, @FullName, @PhotoUrl, @Phone, @PermissionGroupId, 1, GETDATE() ,@RoleId, @ZoneId, @UnitId,@UserType,@CreatedBy);";

                var result = await _dapper.ExecuteAsync(sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.UserCode,
                        dto.Email,
                        PasswordHash = dto.Password,
                        dto.FullName,
                        dto.PhotoUrl,
                        dto.Phone,
                        dto.PermissionGroupId,
                        dto.RoleId,
                        dto.ZoneId,
                        dto.UnitId,
                        dto.UserType,
                        dto.CreatedBy
                    });

                if (result > 0)
                {
                    _logger.LogInformation("User {Email} registered successfully.", dto.Email);

                    if (dto.SendMail == true)
                    {
                        try
                        {
                            string frontendDomain = dto.ClientDomain ?? "domain not provided";

                            string emailBody = $@"
                        <p>Hello {dto.FullName},</p>
                        <p>Your user account has been created on <b>{frontendDomain}</b>.</p>
                        <p><b>Temporary Password:</b> {dto.Password}</p>
                        <p>Please login and change your password immediately.</p>
                        <br/>
                        <p>ERP Team</p>";

                            await _mailService.SendEmailAsync(
                                dto.Email,
                                "ERP Account Created",
                                emailBody
                            );
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "User created but email not sent to {Email}", dto.Email);
                        }
                    }

                    return (true, "User registered successfully.");
                }

                return (false, "User registration failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user {UserCode}", dto.UserCode);
                return (false, "An error occurred while registering the user.");
            }
        }






        //   public async Task<IEnumerable<UserListDto>> GetListOfUser()
        //         {
        //             try
        //             {
        //                 string sql = @" SELECT 
        //                     Id, 
        //                     UserCode, 
        //                     Email, 
        //                     FullName, 
        //                     PasswordHash as Password, 
        //                     PhotoUrl, 
        //                     PermissionGroupId , RoleId ,isActive, ZoneId, UnitId, UserType
        //                 FROM userinfo"; 

        //                 var result = await _dapper.QueryAsync<UserListDto>(
        //                     sql,
        //                     Data.DatabaseConnectionName.Maintenance,
        //                     null
        //                 );  

        //                 return result;
        //             } 
        //             catch (Exception ex)
        //             {
        //                 _logger.LogError(ex, "Error fetching users");
        //                 return Enumerable.Empty<UserListDto>();
        //             }
        //         }



        public async Task<IEnumerable<dynamic>> GetListOfUser(string userType, int roleId)
        {
            try
            {
                _logger.LogInformation("Fetching users for UserType: {UserType}, RoleId: {RoleId}", userType, roleId);
                string sql;

                if (!string.IsNullOrEmpty(userType) && userType == "SUPER_ADMIN")
                {
                    sql = @"SELECT 
                        Id,
                        UserCode,
                        Email,
                        FullName,
                        PasswordHash as Password,
                        PhotoUrl,
                        Phone,
                        PermissionGroupId,
                        RoleId,
                        IsActive,
                        ZoneId,
                        UnitId,
                        UserType
                    FROM userinfo";

                    return await _dapper.QueryAsync<UserListDto>(
                        sql,
                        Data.DatabaseConnectionName.Maintenance, null
                    );
                }

                // 🔹 Non-superadmin → only project-based users
                sql = @"
        
SELECT DISTINCT
    u.Id,
    u.Guid,
    u.UserCode,
    u.Email,
    u.FullName,
    u.PasswordHash as Password,
    u.PhotoUrl,
    u.Phone,
    u.PermissionGroupId,
    u.RoleId,
    u.UnitId,
    u.ZoneId,
    u.IsActive,
    u.UserType
FROM userinfo u
INNER JOIN UserRoles ur
    ON ur.Id = u.RoleId
INNER JOIN PermissionGroupProjects pgp
    ON pgp.PermissionGroupId = ur.PermissionGroupId
WHERE pgp.ProjectId IN
(
    SELECT pgp2.ProjectId
    FROM UserRoles ur2
    INNER JOIN PermissionGroupProjects pgp2
        ON pgp2.PermissionGroupId = ur2.PermissionGroupId
    WHERE ur2.Id   = @CurrentUserRoleId
    and u.UserType != 'SUPER_ADMIN'
);


                ";

                return await _dapper.QueryAsync<UserListDto>(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { CurrentUserRoleId = roleId }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users");
                return Enumerable.Empty<UserListDto>();
            }
        }









   public async Task<IEnumerable<dynamic>> GetListOfUserByProduct(string? productCode)
        {
            try
            {
                _logger.LogInformation("Fetching users for UserType: {UserType}, RoleId: {RoleId}", productCode);
                string sql;

                sql = @"
                                    
                            SELECT DISTINCT
                                u.Id,
                                u.Guid,
                                u.UserCode,
                                u.Email,
                                u.FullName,
                                u.PasswordHash as Password,
                                u.PhotoUrl,
                                u.Phone,
                                u.PermissionGroupId,
                                u.RoleId,
                                u.UnitId,
                                u.ZoneId,
                                u.IsActive,
                                u.UserType,
                                nas.ApprovalType
                            FROM userinfo u
                            INNER JOIN UserRoles ur
                                ON ur.Id = u.RoleId
                            INNER JOIN [Planning_NW].[dbo].[NocApprovalSettings] nas
                                ON nas.UserId = u.Id    
                            INNER JOIN PermissionGroupProjects pgp
                                ON pgp.PermissionGroupId = ur.PermissionGroupId
                            WHERE pgp.ProjectId = @projectid


                ";



                int productTypeCOde = 0;
                if (!int.TryParse(productCode, out productTypeCOde))
                {
                    // Handle conversion failure if needed
                    throw new ArgumentException("Invalid productType value, must be an integer.");
                }


                return await _dapper.QueryAsync<UserListDto>(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { projectid = productTypeCOde }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users");
                return Enumerable.Empty<UserListDto>();
            }
        }


        public async Task<IEnumerable<UserListDto>> GetUsersByProjectId(int projectId)
        {
            try
            {
                _logger.LogInformation(
                    "Fetching users for ProjectId: {ProjectId}", projectId
                );

                const string sql = @"
            SELECT DISTINCT
                u.Id,
                u.Guid,
                u.UserCode,
                u.Email,
                u.FullName,
                u.PasswordHash AS Password,
                u.PhotoUrl,
                u.Phone,
                u.PermissionGroupId,
                u.RoleId,
                u.UnitId,
                u.ZoneId,
                u.IsActive,
                u.UserType
            FROM userinfo u
            INNER JOIN UserRoles ur
                ON ur.Id = u.RoleId
            INNER JOIN PermissionGroupProjects pgp
                ON pgp.PermissionGroupId = ur.PermissionGroupId
            WHERE pgp.ProjectId = @ProjectId
              AND u.IsActive = 1
              AND u.UserType != 'SUPER_ADMIN';
        ";

                return await _dapper.QueryAsync<UserListDto>(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { ProjectId = projectId }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error fetching users for ProjectId: {ProjectId}", projectId
                );
                return Enumerable.Empty<UserListDto>();
            }
        }




        public async Task<bool> DeleteUserByCodeAsync(string userCode)
        {
            if (string.IsNullOrWhiteSpace(userCode))
            {
                _logger.LogWarning("DeleteUserByCodeAsync called with an empty userCode.");
                return false;
            }

            try
            {
                const string sql = @"
                    UPDATE userinfo
                    SET IsActive = CASE 
                                    WHEN IsActive = 1 THEN 0 
                                    ELSE 1 
                                END
                    WHERE Id = @UserCode;
                ";

                var rowsAffected = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { UserCode = userCode }
                );

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error toggling active state for UserCode: {UserCode}",
                    userCode);
                return false;
            }
        }









        // public async Task<bool> UpdateUserAsync(UserEditDto dto)
        // {
        //     if (string.IsNullOrWhiteSpace(dto.UserCode))
        //     {
        //         _logger.LogWarning("UpdateUserAsync called with an empty UserCode. ",dto);
        //         return false;
        //     }

        //     try
        //     {
        //         string sql = @"
        //             UPDATE userinfo
        //             SET 
        //                 UserCode = ISNULL(@UserCode, UserCode),
        //                 Email = ISNULL(@Email, Email),
        //                 FullName = ISNULL(@FullName, FullName),
        //                 PhotoUrl = ISNULL(@PhotoUrl, PhotoUrl),
        //                 PermissionGroupId = ISNULL(@PermissionGroupId, PermissionGroupId),
        //                 UpdatedAt = GETDATE(),
        //                 RoleId = ISNULL(@RoleId, RoleId)
        //             WHERE Id = @Id";

        //         var rowsAffected = await _dapper.ExecuteAsync(
        //             sql,
        //             Data.DatabaseConnectionName.Accessify, 
        //             new
        //             {
        //                 dto.Id,
        //                 dto.UserCode,
        //                 dto.Email,
        //                 dto.FullName,
        //                 dto.PhotoUrl,
        //                 dto.PermissionGroupId,
        //                 dto.RoleId
        //             });

        //         return rowsAffected > 0;
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error updating user {UserCode}", dto.UserCode);
        //         return false;
        //     }
        // }


        public async Task<(bool Success, string Message)> UpdateUserAsync(UserEditDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserCode))
            {
                _logger.LogWarning("UpdateUserAsync called with an empty UserCode.", dto);
                return (false, "UserCode cannot be empty.");
            }

            try
            {
                // 1️⃣ Check if UserCode already exists for another user
                string checkUserCodeSql = @"
            SELECT COUNT(1) 
            FROM userinfo 
            WHERE UserCode = @UserCode AND Id <> @Id";

                var userCodeExists = await _dapper.QueryFirstOrDefaultAsync<int>(
                    checkUserCodeSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { dto.UserCode, dto.Id }
                );

                if (userCodeExists > 0)
                {
                    return (false, $"UserCode '{dto.UserCode}' is already taken.");
                }

                // 2️⃣ Check if Email already exists for another user
                string checkEmailSql = @"
            SELECT COUNT(1) 
            FROM userinfo 
            WHERE Email = @Email AND Id <> @Id";

                var emailExists = await _dapper.QueryFirstOrDefaultAsync<int>(
                    checkEmailSql,
                    Data.DatabaseConnectionName.Maintenance,
                    new { dto.Email, dto.Id }
                );

                if (emailExists > 0)
                {
                    return (false, $"Email '{dto.Email}' is already taken.");
                }






                // 3️⃣ Perform the update
                string sql = @"
            UPDATE userinfo
            SET 
                UserCode = ISNULL(@UserCode, UserCode),
                Email = ISNULL(@Email, Email),
                FullName = ISNULL(@FullName, FullName),
                PhotoUrl = ISNULL(@PhotoUrl, PhotoUrl),
                Phone = ISNULL(@Phone, Phone),
                Passwordhash = @Password,    
                PermissionGroupId = ISNULL(@PermissionGroupId, PermissionGroupId),
                UpdatedAt = GETDATE(),
                SignatureUrl = ISNULL(@SignatureUrl, SignatureUrl),
                RoleId = @RoleId,
                ZoneId = @ZoneId,
                UnitId = @UnitId,
                UserType = @UserType,
                UpdatedBy = @UpdatedBy
            WHERE Id = @Id";

                var rowsAffected = await _dapper.ExecuteAsync(
                    sql,
                    Data.DatabaseConnectionName.Maintenance,
                    new
                    {
                        dto.Id,
                        dto.UserCode,
                        dto.Email,
                        dto.FullName,
                        dto.Phone,
                        dto.PhotoUrl,
                        dto.Password,
                        dto.PermissionGroupId,
                        dto.RoleId,
                        dto.ZoneId,
                        dto.UnitId,
                        dto.UserType,
                        dto.SignatureUrl,
                        UpdatedBy = dto.CreatedBy

                    });

                if (rowsAffected == 0)
                    return (false, $"User '{dto.UserCode}' not found or could not be updated.");

                return (true, $"User '{dto.UserCode}' updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserCode}", dto.UserCode);
                return (false, "An unexpected error occurred while updating the user.");
            }
        }



    }
}
