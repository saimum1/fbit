// using garmentsiq.Data;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Logging;

// namespace garmentsiq.Factories
// {
//     public class AppDbContextFactory : IAppDbContextFactory
//     {
//         private readonly ILoggerFactory _loggerFactory;
//          private readonly IConfiguration _configuration;

//         // You can inject dependencies like ILoggerFactory if needed
//         public AppDbContextFactory(ILoggerFactory loggerFactory , IConfiguration configuration)
//         {
//             _loggerFactory = loggerFactory;
//             _configuration = configuration;
//         }

//         public AppDBContext CreateDbContext(DatabaseConnectionName connectionName)
//         {
//             var connectionString = GetConnectionString(connectionName);

//             var optionsBuilder = new DbContextOptionsBuilder<AppDBContext>();
//             optionsBuilder.UseSqlServer(connectionString)
//                           .EnableSensitiveDataLogging()
//                           .UseLoggerFactory(_loggerFactory); // Example of using an injected service

//             return new AppDBContext(optionsBuilder.Options);
//         }

//         // private string GetConnectionString(DatabaseConnectionName connectionName)
//         // {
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

//         //     return connectionString;
//         // }


//          private string GetConnectionString(DatabaseConnectionName connectionName)
//         {
//             // Map enum → key
//             string key = connectionName switch
//             {
//                 DatabaseConnectionName.Planning    => "Planning",
//                 DatabaseConnectionName.Woven       => "Woven",
//                 DatabaseConnectionName.Accessify   => "Accessify",
//                 DatabaseConnectionName.Maintenance => "Maintenance",
//                 _ => throw new ArgumentException($"Unknown connection name: {connectionName}")
//             };

//             // 1️⃣ Try environment variable
//             string envVarName = $"DB_CONNECTION_{key}";
//             var connectionString = Environment.GetEnvironmentVariable(envVarName);

//             // 2️⃣ Fallback to appsettings.json
//             if (string.IsNullOrWhiteSpace(connectionString))
//             {
//                 connectionString = _configuration.GetConnectionString(key);
//             }

//             // 3️⃣ Final validation
//             if (string.IsNullOrWhiteSpace(connectionString))
//             {
//                 throw new InvalidOperationException(
//                     $"Connection string for '{key}' not found in environment variables or appsettings.json");
//             }

//             return connectionString;
//         }
//     }
// }










using garmentsiq.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace garmentsiq.Factories
{
    public class AppDbContextFactory : IAppDbContextFactory
    {
        private readonly ILoggerFactory _loggerFactory;
        private readonly IConfiguration _configuration;

        // Keep existing constructor
        public AppDbContextFactory(ILoggerFactory loggerFactory, IConfiguration configuration)
        {
            _loggerFactory = loggerFactory;
            _configuration = configuration;
        }

        public AppDBContext CreateDbContext(DatabaseConnectionName connectionName)
        {
            var connectionString = GetConnectionString(connectionName);

            var optionsBuilder = new DbContextOptionsBuilder<AppDBContext>();
            optionsBuilder.UseSqlServer(connectionString)
                          .EnableSensitiveDataLogging()
                          .UseLoggerFactory(_loggerFactory); // Keep as before

            return new AppDBContext(optionsBuilder.Options);
        }

        // ✅ Load connection string only from appsettings.json
        private string GetConnectionString(DatabaseConnectionName connectionName)
        {
            string key = connectionName switch
            {
                DatabaseConnectionName.Planning => "Planning",
                DatabaseConnectionName.Woven => "Woven",
                DatabaseConnectionName.Accessify => "Accessify",
                DatabaseConnectionName.Maintenance => "Maintenance",
                DatabaseConnectionName.GPQ => "GPQ",
                _ => throw new ArgumentException($"Unknown connection name: {connectionName}")
            };

            var connectionString = _configuration.GetConnectionString(key);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string for '{key}' not found in appsettings.json");
            }

            return connectionString;
        }
    }
}
