using GymTracker.Domain.Entities;
using GymTracker.Infrastructure.Persistence.Entities;

namespace GymTracker.Infrastructure.Persistence;

public static class UserMapper
{
    public static User ToDomain(UserEntity entity) =>
        User.Reconstitute(
            entity.Id,
            entity.Email,
            entity.DisplayName,
            entity.PasswordHash,
            entity.Role,
            entity.IsGuest,
            entity.CreatedAt);

    public static UserEntity ToEntity(User user) =>
        new()
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            PasswordHash = user.PasswordHash,
            Role = user.Role,
            IsGuest = user.IsGuest,
            CreatedAt = user.CreatedAt,
        };

    public static void ApplyToEntity(User user, UserEntity entity)
    {
        entity.Email = user.Email;
        entity.DisplayName = user.DisplayName;
        entity.PasswordHash = user.PasswordHash;
        entity.Role = user.Role;
        entity.IsGuest = user.IsGuest;
        entity.CreatedAt = user.CreatedAt;
    }
}