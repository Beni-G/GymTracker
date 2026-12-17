namespace GymTracker.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "GymTracker.Api";
    public string Audience { get; set; } = "GymTracker.Client";
    public int OwnerTokenDays { get; set; } = 30;
    public int GuestTokenHours { get; set; } = 24;
}