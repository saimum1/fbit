// using garmentsiq.DapperConnection;
// using garmentsiq.Data;

// namespace garmentsiq.Factories
// {
//     public class DapperContextFactory : IDapperContextFactory
//     {
//         private readonly IConfiguration _configuration;
//         public DapperContextFactory(IConfiguration configuration)
//         {
//             _configuration = configuration;
//             // We assume .env is loaded once at application startup (e.g., in Program.cs)
//         }

//         // public DapperContext CreateDapperContext(DatabaseConnectionName connectionName)
//         // {
//         //     // This logic maps the enum to the environment variable name
//         //     string envVarName = connectionName switch
//         //     {
//         //         DatabaseConnectionName.Planning => "DB_CONNECTION_Planning",
//         //         DatabaseConnectionName.Woven => "DB_CONNECTION_Woven",
//         //         DatabaseConnectionName.Accessify => "DB_CONNECTION_Accessify",
//         //            DatabaseConnectionName.Maintenance => "DB_CONNECTION_Maintenance",
//         //         _ => throw new ArgumentException($"Unknown connection name: {connectionName}")
//         //     };

//         //     var connectionString = Environment.GetEnvironmentVariable(envVarName)
//         //         ?? throw new InvalidOperationException($"Connection string for '{connectionName}' is missing from environment variables.");

//         //     // Return a new DapperContext configured for the requested database
//         //     return new DapperContext(connectionString);
//         // }

//                 public DapperContext CreateDapperContext(DatabaseConnectionName connectionName)
//         {
//             // Map enum → key name
//             string key = connectionName switch
//             {
//                 DatabaseConnectionName.Planning    => "Planning",
//                 DatabaseConnectionName.Woven       => "Woven",
//                 DatabaseConnectionName.Accessify   => "Accessify",
//                 DatabaseConnectionName.Maintenance => "Maintenance",
//                 _ => throw new ArgumentException($"Unknown connection name: {connectionName}")
//             };

//             // 1️⃣ Try ENV variable (IIS / Docker / .env)
//             string envVarName = $"DB_CONNECTION_{key}";
//             var connectionString = Environment.GetEnvironmentVariable(envVarName);

//             // 2️⃣ Fallback to appsettings.json
//             if (string.IsNullOrWhiteSpace(connectionString))
//             {
//                 connectionString = _configuration.GetConnectionString(key);
//             }

//             // 3️⃣ Final guard
//             if (string.IsNullOrWhiteSpace(connectionString))
//             {
//                 throw new InvalidOperationException(
//                     $"Connection string for '{key}' not found in environment variables or appsettings.json");
//             }

//             return new DapperContext(connectionString);
//         }
    
//     }
// }







using garmentsiq.DapperConnection;
using Microsoft.Extensions.Configuration;
using garmentsiq.Data;
using System;

namespace garmentsiq.Factories
{
    public class DapperContextFactory : IDapperContextFactory
    {
        private readonly IConfiguration _configuration;

        public DapperContextFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public DapperContext CreateDapperContext(DatabaseConnectionName connectionName)
        {
            // Map enum → key name (same as before)
            string key = connectionName switch
            {
                DatabaseConnectionName.Planning => "Planning",
                DatabaseConnectionName.Woven => "Woven",
                DatabaseConnectionName.Accessify => "Accessify",
                DatabaseConnectionName.Maintenance => "Maintenance",
                DatabaseConnectionName.GPQ => "GPQ",

                _ => throw new ArgumentException($"Unknown connection name: {connectionName}")
            };

            // ✅ Load only from appsettings.json
            var connectionString = _configuration.GetConnectionString(key);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string for '{key}' not found in appsettings.json");
            }

            return new DapperContext(connectionString);
        }
    }
}
