// TaxSystem.Api/Program.cs
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Text;
using TaxSystem.Api.Configs;
using TaxSystem.Api.Security;
using TaxSystem.Core.Interfaces;
using TaxSystem.Infrastructure.Persistence;
using TaxSystem.Infrastructure.Services;

// Config file path by priority: 1) /app/config/appsettings.json (Azure) 2) local (on-prem)
string configPath = File.Exists("/app/config/appsettings.json")
    ? "/app/config/appsettings.json"
    : Path.Combine(AppContext.BaseDirectory, "appsettings.json");

if (File.Exists(configPath))
{
    var fi = new FileInfo(configPath);
    Console.WriteLine($"[BOOT] Using file: {fi.FullName}, Size={fi.Length} bytes, LastWriteTimeUtc={fi.LastWriteTimeUtc}");
}
else
{
    Console.WriteLine($"[BOOT-FATAL] configPath resolved to {configPath} but file does not exist!");
}

// Bootstrap logger so startup failures (before host is built) are still captured
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile(configPath, optional: false, reloadOnChange: true)
        .Build())
    .CreateLogger();

try
{
    var assembly = Assembly.GetEntryAssembly();
    Log.Information("Starting service {ServiceName}, version {Version}",
        assembly?.GetName().Name, assembly?.GetName().Version);
    Log.Information("Using config file: {ConfigPath}", configPath);

    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.Sources.Clear();
    builder.Configuration
        .AddJsonFile(configPath, optional: false, reloadOnChange: true)
        .AddEnvironmentVariables();

    builder.Host.UseSerilog();

    if (builder.Environment.IsDevelopment())
    {
        IdentityModelEventSource.ShowPII = true;
    }

    // ---- Controllers / Swagger ----
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT token"
        });
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // ---- Authentication ----
    builder.Services
        .AddOptions<JwtSettings>()
        .Bind(builder.Configuration.GetSection(JwtSettings.SectionName));

    builder.Services.ConfigureOptions<ConfigureJwtBearerOptions>();
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer();


    // ---- Authorization ----
    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("SuperAdminOnly", policy =>
            policy.RequireRole(Roles.SuperAdmin));

        options.AddPolicy("AdminOrAbove", policy =>
            policy.RequireRole(Roles.Admin, Roles.SuperAdmin));

        // Example of a custom claims-based policy, not just role-based
        options.AddPolicy("CanManageTax", policy =>
            policy.RequireAssertion(ctx =>
                ctx.User.IsInRole(Roles.Admin) || ctx.User.IsInRole(Roles.SuperAdmin)));
    });

    // ---- App services ----
    builder.Services.AddTransient<IClaimsTransformation, RolesClaimsTransformer>();
    builder.Services.AddScoped<ITaxLedger, FileTaxLedger>();
    builder.Services.AddScoped<ITaxService, TaxService>();

    var app = builder.Build();

    app.UseSerilogRequestLogging(); // structured request/response logging

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start correctly.");
}
finally
{
    Log.CloseAndFlush();
}