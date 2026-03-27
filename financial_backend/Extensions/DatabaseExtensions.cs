// using garmentsiq.DapperConnection;
// using garmentsiq.Data;
// using Microsoft.EntityFrameworkCore;

// namespace garmentsiq.Extensions
// {
//     public static class DatabaseExtensions
//     {
//         public static IServiceCollection AddDatabaseConnection(
//             this IServiceCollection services,
//             IConfiguration config)
//         {
//             // Load .env
//             DotNetEnv.Env.Load();

//             string connectionString =
//                 Environment.GetEnvironmentVariable("DB_CONNECTION_Planning")
//                 ?? throw new Exception("DB_CONNECTION is missing from .env");

//             if (string.IsNullOrWhiteSpace(connectionString))
//                 throw new Exception("DB_CONNECTION is missing from .env");

//             // EF Core
//             services.AddDbContext<AppDBContext>(options =>
//             {
//                 options.UseSqlServer(connectionString)
//                        .EnableSensitiveDataLogging();
//             });

//             // Dapper
//             services.AddSingleton(new DapperContext(connectionString));
//             services.AddScoped<DapperService>();

//             return services;
//         }
//     }
// }

using garmentsiq.DapperConnection;
using garmentsiq.Data;
using garmentsiq.Factories; // <-- Make sure this using is present
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace garmentsiq.Extensions
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabaseConnection(
            this IServiceCollection services,
            IConfiguration config)
        {
            // Load .env
            DotNetEnv.Env.Load();
 
          
            // 1. Register the Dapper Factory and Service
            services.AddSingleton<IDapperContextFactory, DapperContextFactory>();
            services.AddScoped<DapperService>();

            // 2. Register the EF Core Factory
            services.AddSingleton<IAppDbContextFactory, AppDbContextFactory>();

            // -------------------------------------------------

            return services;
        }
    }
}