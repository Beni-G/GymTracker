using GymTracker.Infrastructure.Persistence.Entities.BaseTypes;

namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class UserEntity : DbEntity
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsGuest { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
