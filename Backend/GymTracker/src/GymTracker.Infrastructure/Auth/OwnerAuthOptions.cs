namespace GymTracker.Infrastructure.Auth;

public sealed class OwnerAuthOptions
{
    public const string SectionName = "OwnerAuth";
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = "Owner";
    public string Password { get; set; } = string.Empty;
}