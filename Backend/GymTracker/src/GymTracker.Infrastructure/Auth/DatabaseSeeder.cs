using GymTracker.Domain.Entities;
using GymTracker.Infrastructure.Persistence;
using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymTracker.Infrastructure.Auth;

public sealed class DatabaseSeeder(
    GymTrackerDbContext dbContext,
    IPasswordHasher<UserEntity> passwordHasher,
    IOptions<OwnerAuthOptions> ownerOptions)
{
    public const string GuestEmail = "guest@gymtracker.local";
    private readonly OwnerAuthOptions _owner = ownerOptions.Value;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        var guestExists = await dbContext.Users
            .AsNoTracking()
            .AnyAsync(x => x.IsGuest || x.Email == GuestEmail, cancellationToken);

        if (!guestExists)
        {
            var guestDomain = User.CreateGuest(
                email: GuestEmail,
                displayName: "Guest Demo",
                passwordHash: "GUEST_NO_PASSWORD_LOGIN",
                createdAt: now);

            dbContext.Users.Add(UserMapper.ToEntity(guestDomain));
        }

        if (!string.IsNullOrWhiteSpace(_owner.Email) && !string.IsNullOrWhiteSpace(_owner.Password))
        {
            var normalizedOwnerEmail = _owner.Email.Trim().ToLowerInvariant();
            var ownerExists = await dbContext.Users
                .AsNoTracking()
                .AnyAsync(x => x.Email == normalizedOwnerEmail, cancellationToken);

            if (!ownerExists)
            {
                var ownerDomain = User.CreateOwner(
                    email: normalizedOwnerEmail,
                    displayName: string.IsNullOrWhiteSpace(_owner.DisplayName) ? "Owner" : _owner.DisplayName.Trim(),
                    passwordHash: "PENDING_HASH",
                    createdAt: now);

                var ownerEntity = UserMapper.ToEntity(ownerDomain);
                ownerEntity.PasswordHash = passwordHasher.HashPassword(ownerEntity, _owner.Password);

                dbContext.Users.Add(ownerEntity);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}