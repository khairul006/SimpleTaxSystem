namespace TaxSystem.Api.Configs
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";
        public required string SecretKey { get; init; }
        public string? ValidIssuer { get; init; }
        public string? ValidAudience { get; init; }
        public bool ValidateIssuer { get; init; } = false;
        public bool ValidateAudience { get; init; } = false;
        public int ClockSkewSeconds { get; init; } = 30;
    }
}
