// TaxSystem.Api/Configs/ConfigureJwtBearerOptions.cs
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

namespace TaxSystem.Api.Configs;

public class ConfigureJwtBearerOptions : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly JwtSettings _jwtSettings;

    public ConfigureJwtBearerOptions(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme)
            return;

        Configure(options);
    }

    public void Configure(JwtBearerOptions options)
    {
        // Keep claim types exactly as they appear in the JWT (no renaming to
        // long Microsoft ClaimTypes URIs) — NestJS tokens use short names
        // like "id", "roles", "username", and we want to match those exactly.
        options.MapInboundClaims = false;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ValidateIssuer = _jwtSettings.ValidateIssuer,
            ValidIssuer = _jwtSettings.ValidIssuer,
            ValidateAudience = _jwtSettings.ValidateAudience,
            ValidAudience = _jwtSettings.ValidAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(_jwtSettings.ClockSkewSeconds),
            NameClaimType = "id",
            // Don't set RoleClaimType here — the transformer above adds real
            // ClaimTypes.Role claims, so the default RoleClaimType (ClaimTypes.Role) applies.
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = ctx =>
            {
                var claims = ctx.Principal?.Claims.Select(c => new { c.Type, c.Value });
                Log.Information("JWT validated. Claims: {@Claims}", claims);
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = ctx =>
            {
                Log.Warning(ctx.Exception, "JWT validation failed");
                return Task.CompletedTask;
            }
        };
    }
}