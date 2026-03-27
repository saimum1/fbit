
using garmentsiq.Data;
using garmentsiq.Services;
using garmentsiq.Factories; // <-- ADD THIS: To use IAppDbContextFactory
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using DotNetEnv;
using garmentsiq.Extensions;
using GarmentsIQ.Services;
using garmentsiq.DapperConnection;
using garmentsiq.IdentityServices;
using garmentsiq.Interfaces;
using garmentsiq.Repositories;
using garmentsiq.Handlers;
using Serilog;
using Serilog.Events;


Env.Load();
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    // .WriteTo.File(
    //     path: "Logs/log-.txt",
    //     rollingInterval: RollingInterval.Day,
    //     retainedFileCountLimit: 7)
    .CreateLogger();


var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
builder.Services.AddMemoryCache();
// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DotNetWebapi",
        Version = "v1"
    });
});

// HttpClient
builder.Services.AddHttpClient();

// Register EF + Dapper
builder.Services.AddDatabaseConnection(builder.Configuration);



// Services

builder.Services.AddScoped<LoginService>();
builder.Services.AddSingleton<garmentsiq.IdentityServices.IdentityPasswordService>();
builder.Services.AddScoped<garmentsiq.IdentityServices.UserRegistrationService>();
builder.Services.AddScoped<garmentsiq.UserRole.RoleService>();
builder.Services.AddScoped<PermissionsService>();
builder.Services.AddScoped<PermissionGroupService>();
builder.Services.AddScoped<IMailService, MailService>();


builder.Services.AddScoped<MachineComplainService>();
builder.Services.AddScoped<UnitService>();
builder.Services.AddScoped<ZoneService>();
builder.Services.AddScoped<MachineService>();
builder.Services.AddScoped<OperatorService>();
builder.Services.AddScoped<RepairTicketInfo>();
builder.Services.AddScoped<DapperService>();
builder.Services.AddScoped<SparePartsService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<FileUploadService>();
builder.Services.AddScoped<NocPendingandStyleService>();
builder.Services.AddScoped<NocFormService>();



builder.Services.AddScoped<IStyleService, StyleService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IInfoService, InfoService>();
builder.Services.AddScoped<IMissingExtraEntryService, MissingExtraEntryService>();
builder.Services.AddScoped<DbHandler>();


// CORS - Updated configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins(
                "http://127.0.0.1:4200",
                "http://localhost:4200",
                "http://127.0.0.1:5006",
                "http://192.168.10.232:81",
                "http://192.168.10.232",
                "http://localhost:5006",
                "http://127.0.0.1:5000",  
                "http://localhost:5000" ,
                "http://localhost:59105",
                "http://192.168.10.248",
               "http://45.251.57.131"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .SetIsOriginAllowedToAllowWildcardSubdomains()
            .SetPreflightMaxAge(TimeSpan.FromSeconds(86400)); // Cache preflight for 24 hours
    });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DotNetWebapi v1"));
}

// Middleware order - IMPORTANT
app.UseStaticFiles();
app.UseSerilogRequestLogging();

app.UseRouting();
app.UseCors("AllowAngular");  // MUST be after UseRouting() and before UseAuthorization()
app.UseAuthorization();

app.MapGet("/", () => "API Running...");
app.MapControllers();

app.Run();