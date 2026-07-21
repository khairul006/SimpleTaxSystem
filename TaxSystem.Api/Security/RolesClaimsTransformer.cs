// TaxSystem.Api/Security/RolesClaimsTransformer.cs
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text.Json;

namespace TaxSystem.Api.Security;

public class RolesClaimsTransformer : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var identity = principal.Identity as ClaimsIdentity;
        if (identity is null || !identity.IsAuthenticated)
            return Task.FromResult(principal);

        if (identity.HasClaim(c => c.Type == ClaimTypes.Role))
            return Task.FromResult(principal);

        // The token's "roles" array becomes multiple individual claims,
        // all named "roles", each valued as one array element's JSON object
        // (NOT one claim with an array value) — so use FindAll, not FindFirst.
        var rolesClaims = identity.FindAll("roles").ToList();

        foreach (var rc in rolesClaims)
        {
            try
            {
                Console.WriteLine($"[DEBUG] raw roles claim: {rc.Value}");
                using var doc = JsonDocument.Parse(rc.Value);
                var tag = doc.RootElement
                    .GetProperty("role")
                    .GetProperty("tag")
                    .GetString();

                if (!string.IsNullOrWhiteSpace(tag))
                {
                    identity.AddClaim(new Claim(ClaimTypes.Role, tag));
                }
            }
            catch (JsonException)
            {
                // Malformed entry — skip it rather than failing the whole request
            }
        }

        return Task.FromResult(principal);
    }
}