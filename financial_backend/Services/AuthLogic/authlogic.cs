// using garmentsiq.DapperConnection;
// using garmentsiq.Models; // <-- Use the new UserDto
// using garmentsiq.Data;   // For DatabaseConnectionName enum
// using Microsoft.Extensions.Logging;
// using System.Linq; // <-- Required for .SingleOrDefault()
// using System.Threading.Tasks;

// namespace garmentsiq.Services
// { 
//     public class LoginService
//     {
//         private readonly DapperService _dapper;
//         private readonly ILogger<LoginService> _logger;
//          private readonly IConfiguration _config;

//         public LoginService(DapperService dapper, ILogger<LoginService> logger,IConfiguration config)
//         {
//             _dapper = dapper;
//             _logger = logger;
//             _config = config;
//         }

//       public async Task<UserLogged?> AuthenticateUserAsync(string userCode, string password)
//         {
//             try
//             {
//                 _logger.LogInformation("Authenticating user: {UserCode}", password);
//                 string sql = @"SELECT * 
//                             FROM [ProductionOven].[dbo].[tblUser] 
//                             WHERE UserCode = @UserCode AND Password = @Password";

//                 var user = await _dapper.QueryFirstOrDefaultAsync<User>(
//                     sql,
//                     DatabaseConnectionName.Woven,
//                     new { UserCode = userCode, Password = password }
//                 );

//                 if (user == null)
//                 {
//                     _logger.LogWarning("Login failed for user: {UserCode}", userCode);
//                     return null;
//                 }

//                 var jwt = new JwtTokenGenerator(_config);
//                 var token = jwt.GenerateToken(user);

//               var loggedUser = new UserLogged
//                     {
//                         User = user,   // your User object (password already excluded)
//                         Token = token  // JWT token
//                     };

//                 // _logger.LogInformation("Login successful for user: {UserCode}", data.user.UserCode);
//                 return loggedUser;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Authentication error for user: {UserCode}", userCode);
//                 return null;
//             }
//         }


//        public async Task<User?> GetUserByEmailAsync(string email)
//         {
//             string sql = "SELECT * FROM [ProductionOven].[dbo].[tblUser] WHERE Email = @Email";
//             return await _dapper.QueryFirstOrDefaultAsync<User>(sql, DatabaseConnectionName.Woven, new { Email = email });
//         }

//         public async Task UpdateUserPasswordAsync(string email, string newPassword)
//         {
//             string sql = "UPDATE [ProductionOven].[dbo].[tblUser] SET Password = @Password WHERE Email = @Email";
//             await _dapper.ExecuteAsync(sql, DatabaseConnectionName.Woven, new { Password = newPassword, Email = email });
//         }



//     }
// }










using garmentsiq.DapperConnection;
using garmentsiq.Models;
using garmentsiq.Data;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using garmentsiq.Dto.IdentityModels;
using System.Text.Json;
using System.Dynamic;

namespace garmentsiq.Services
{
    public class LoginService
    {
        private readonly DapperService _dapper;
        private readonly ILogger<LoginService> _logger;
        private readonly IConfiguration _config;
        private readonly IdentityServices.IdentityPasswordService _passwordService;

        public LoginService(DapperService dapper, ILogger<LoginService> logger, IConfiguration config, IdentityServices.IdentityPasswordService passwordService)
        {
            _dapper = dapper;
            _logger = logger;
            _config = config;
            _passwordService = passwordService;
        }

        // MAIN LOGIN (Frontend still sends password)
        public async Task<UserLogged?> AuthenticateUserAsync(string username, string password , int projectId)
        {
            try
            {
                _logger.LogInformation("Authenticating user: {Username}", username);

                const string sql = @"
                    SELECT 
                        Id, Guid, UserCode, Email, PasswordHash, FullName,
                        RoleId, ProjectListId, PhotoUrl,Phone, PermissionGroupId,
                        IsActive, CreatedAt, UpdatedAt, ZoneId, UnitId,UserType,SignatureUrl
                    FROM UserInfo
                    WHERE Email = @UserCode OR UserCode = @UserCode 
                ";

                var user = await _dapper.QueryFirstOrDefaultAsync<User>(
                    sql,
                    DatabaseConnectionName.Maintenance,
                    new { UserCode = username }
                );

                if (user == null)
                {
                    _logger.LogWarning("User not found: {Username}", username);
                    return null;
                }

                if (!user.IsActive)
                {
                    _logger.LogWarning("Inactive user login attempt: {Username}", username);
                    return null;
                }

                // ✅ DO NOT LOG PASSWORDS
                // if (!_passwordService.VerifyPassword(user.PasswordHash, password))
                // {
                //     _logger.LogWarning("Password mismatch for user: {Username}", username);
                //     return null;
                // }

                _logger.LogInformation("Login  for user from db", user.PasswordHash, password); 
                _logger.LogInformation("Login  for user from user", password); 

                  if (!(user.PasswordHash.ToString() == password.ToString()))   
                {
                    _logger.LogWarning("Password mismatch for user: {Username}", username);
                    return null;
                } 

                 var userContext = await GetUserContextAsync(user.Id, projectId); 

                var token = new JwtTokenGenerator(_config).GenerateToken(user);

                return new UserLogged
                { 
                    User = user,
                    Token = token,
                    UserContext = userContext 
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication error for user: {Username}", username);
                return null;
            }
        }







        public async Task<UserLogged?> AuthenticateMEUserAsync(string username, string password , int projectId)
        {
            try
            {
                _logger.LogInformation("Refreshing user: {Username}", username);

                const string sql = @"
                    SELECT 
                        Id, Guid, UserCode, Email, PasswordHash, FullName,
                        RoleId, ProjectListId, PhotoUrl,Phone, PermissionGroupId,
                        IsActive, CreatedAt, UpdatedAt, ZoneId, UnitId,UserType,SignatureUrl
                    FROM UserInfo
                    WHERE Email = @UserCode OR UserCode = @UserCode 
                ";

                var user = await _dapper.QueryFirstOrDefaultAsync<User>(
                    sql,
                    DatabaseConnectionName.Maintenance,
                    new { UserCode = username }
                );

                if (user == null)
                {
                    _logger.LogWarning("User not found: {Username}", username);
                    return null;
                }

                if (!user.IsActive)
                {
                    _logger.LogWarning("Inactive user Refreshing attempt: {Username}", username);
                    return null;
                }

                _logger.LogInformation("Refreshing  for user from db", user.PasswordHash, password); 
                _logger.LogInformation("Refreshing  for user from user", password); 

                  if (!(user.PasswordHash.ToString() == password.ToString()))   
                {
                    _logger.LogWarning("Password mismatch for user: {Username}", username);
                    return null;
                } 

                 var userContext = await GetUserContextAsync(user.Id, projectId); 

                return new UserLogged
                { 
                    User = user,
                    Token = "",
                    UserContext = userContext 
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication error for user: {Username}", username);
                return null;
            }
        }




public async Task<dynamic?> GetUserContextAsync(int userId , int projectId)
{
    try
    {
        // 1️⃣ Fetch user and role info
        const string userSql = @"
            SELECT 
                u.Id AS UserId,
                u.UserCode,
                u.Email,
                u.FullName,
                r.Id AS RoleId,
                r.RoleName,
                r.PermissionGroupId
            FROM UserInfo u
            INNER JOIN UserRoles r ON u.RoleId = r.Id
            WHERE u.Id = @UserId;
        ";

        var userRow = await _dapper.QueryFirstOrDefaultAsync<dynamic>(
            userSql,
            DatabaseConnectionName.Maintenance,
            new { UserId = userId }
        );

        if (userRow == null) return null;

        dynamic result = new ExpandoObject();
        result.Role = new ExpandoObject();
        result.PermissionGroup = new ExpandoObject();
        result.Projects = new List<dynamic>();

        result.Role.Id = userRow.RoleId;
        result.Role.RoleName = userRow.RoleName;

        if (userRow.PermissionGroupId == null)
        {
            result.PermissionGroup.Id = null;
            result.PermissionGroup.GroupName = null;
            return result; // No group assigned
        }

        // 2️⃣ Fetch group info
        const string groupSql = @"
            SELECT Id, GroupName 
            FROM PermissionGroups 
            WHERE Id = @GroupId;
        ";

        var groupRow = await _dapper.QueryFirstOrDefaultAsync<dynamic>(
            groupSql,
            DatabaseConnectionName.Maintenance,
            new { GroupId = (int)userRow.PermissionGroupId }
        );

        result.PermissionGroup.Id = groupRow?.Id;
        result.PermissionGroup.GroupName = groupRow?.GroupName;

        // 3️⃣ Fetch projects and menus
        const string projectsSql = @"
            SELECT 
                pgp.ProjectId,
                p.Name AS ProjectName,
                m.Id AS MenuId,
                m.Name AS MenuName,
                m.PermissionKey AS MenuPermissionKey,       
                pgm.PermissionKeys AS FunctionPermissionKeys 
            FROM PermissionGroupProjects pgp
            INNER JOIN Projects p ON pgp.ProjectId = p.Id
            LEFT JOIN PermissionGroupMenus pgm ON pgp.Id = pgm.PermissionGroupProjectId
            LEFT JOIN Menus m ON pgm.MenuId = m.Id
            WHERE pgp.PermissionGroupId = @GroupId  and pgm.isSelected=1
            ORDER BY p.Id, m.Id ;
        ";

        var projectRows = (await _dapper.QueryAsync<dynamic>(
            projectsSql,
            DatabaseConnectionName.Maintenance,
            new { GroupId = (int)userRow.PermissionGroupId , ProjectId = projectId }
        )).ToList();

        // 4️⃣ Build hierarchical structure
        var projectsDict = new Dictionary<int, dynamic>();

        foreach (var row in projectRows)
        {
            if (!projectsDict.ContainsKey((int)row.ProjectId))
            {
                dynamic project = new ExpandoObject();
                project.Id = row.ProjectId;
                project.ProjectName = row.ProjectName;
                project.Menus = new List<dynamic>();
                projectsDict[(int)row.ProjectId] = project;
            }

            if (row.MenuId != null)
            {
                dynamic menu = new ExpandoObject();
                menu.Id = row.MenuId;
                menu.MenuName = row.MenuName;
                menu.MenuPermissionKey = row.MenuPermissionKey;
                menu.FunctionPermissionKeys = row.FunctionPermissionKeys;
                projectsDict[(int)row.ProjectId].Menus.Add(menu);
            }
        }

        result.Projects.AddRange(projectsDict.Values);

        return result;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching user context for UserId: {UserId}", userId);
        return null;
    }
}


 
 








        // -----------------------------
        // PASSWORD HASHING UTILITIES
        // -----------------------------

        public static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            var salt = Convert.FromBase64String(parts[0]);
            var stored = parts[1];
            string computedHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32
            ));

            return computedHash == stored;
        }

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            string hash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32
            ));

            return $"{Convert.ToBase64String(salt)}:{hash}";
        }


        public async Task<User?> GetUserByEmailAsync(string email)
        {
            string sql = "SELECT * FROM userinfo WHERE Email = @Email";
            return await _dapper.QueryFirstOrDefaultAsync<User>(sql, DatabaseConnectionName.Maintenance, new { Email = email });
        }

        public async Task UpdateUserPasswordAsync(string email, string newPassword)
        {
            // Hash the new password using IdentityPasswordService
            string hashedPassword = _passwordService.HashPassword(newPassword);

            string sql = "UPDATE userinfo SET PasswordHash = @PasswordHash WHERE Email = @Email";

            await _dapper.ExecuteAsync(sql, DatabaseConnectionName.Maintenance,
                new { PasswordHash = hashedPassword, Email = email });

            _logger.LogInformation("Password updated (hashed) for user: {Email}", email);
        }

    }
}
