// TaxSystem.Api/Program.cs
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TaxSystem.Core.Interfaces;
using TaxSystem.Infrastructure.Persistence;
using TaxSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    IdentityModelEventSource.ShowPII = true;
}

// 1. Services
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

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");


        var secretKey = jwt["SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is missing");

        Console.WriteLine($"[{secretKey}] len={secretKey.Length} bytes={Convert.ToHexString(Encoding.UTF8.GetBytes(secretKey))}");

        // Plain SymmetricSecurityKey - no custom crypto provider needed.
        // HMACSHA256 handles any key length internally.
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,

            // NestJS default is HS256 - lock this down explicitly so a token
            // signed with "none" or a different alg can't sneak through.
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

            // Flip these to true once you know the issuer/audience your
            // user-service sets (jwt.sign({...}, secret, { issuer, audience }))
            ValidateIssuer = false,
            ValidateAudience = false,
            // ValidIssuer = "user-service",
            // ValidAudience = "tax-system-api",

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            // NestJS/jsonwebtoken payloads typically use "sub" for user id
            // and a custom "roles" claim rather than the long Microsoft URIs.
            // Map them so [Authorize(Roles = "...")] and User.Identity.Name work.
            NameClaimType = "sub",
            RoleClaimType = "roles"
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                var logger = ctx.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("JwtAuth");
                logger.LogWarning(ctx.Exception, "JWT validation failed");
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// 2. App services
builder.Services.AddScoped<ITaxLedger, FileTaxLedger>();
builder.Services.AddScoped<ITaxService, TaxService>();

var app = builder.Build();

// 3. Pipeline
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