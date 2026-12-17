using GymTracker.Domain.Entities.BaseTypes;

namespace GymTracker.Domain.Entities;

public sealed class User : Entity
{
    private User(
        long id,
        string email,
        string displayName,
        string passwordHash,
        string role,
        bool isGuest,
        DateTimeOffset createdAt) : base(id)
    {
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        Role = role;
        IsGuest = isGuest;
        CreatedAt = createdAt;
    }

    public string Email { get; private set; }
    public string DisplayName { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }
    public bool IsGuest { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static User CreateOwner(
        string email,
        string displayName,
        string passwordHash,
        DateTimeOffset createdAt)
    {
        const string ownerRole = "Owner";
        var normalizedEmail = NormalizeEmail(email);
        var cleanName = NormalizeDisplayName(displayName);
        var cleanRole = EnsureRequiredText("Owner", nameof(ownerRole), "Role is required.");
        RequirePasswordHash(passwordHash);

        return new User(0, normalizedEmail, cleanName, passwordHash, cleanRole, isGuest: false, createdAt);
    }

    public static User CreateGuest(
        string email,
        string displayName,
        string passwordHash,
        DateTimeOffset createdAt)
    {
        const string guestRole = "Guest";
        var normalizedEmail = NormalizeEmail(email);
        var cleanName = NormalizeDisplayName(displayName);
        var cleanRole = EnsureRequiredText("Guest", nameof(guestRole), "Role is required.");
        RequirePasswordHash(passwordHash);

        return new User(0, normalizedEmail, cleanName, passwordHash, cleanRole, isGuest: true, createdAt);
    }

    public static User Reconstitute(
        long id,
        string email,
        string displayName,
        string passwordHash,
        string role,
        bool isGuest,
        DateTimeOffset createdAt)
    {
        var validId = EnsureValidPersistedId(id, nameof(id));
        var cleanRole = EnsureRequiredText(role, nameof(role), "Role is required.");
        var normalizedEmail = NormalizeEmail(email);
        var cleanName = NormalizeDisplayName(displayName);
        RequirePasswordHash(passwordHash);

        return new User(validId, normalizedEmail, cleanName, passwordHash, cleanRole, isGuest, createdAt);
    }

    public void UpdatePasswordHash(string newPasswordHash)
    {
        RequirePasswordHash(newPasswordHash);
        PasswordHash = newPasswordHash;
    }

    public void Rename(string displayName)
    {
        DisplayName = NormalizeDisplayName(displayName);
    }

    private static string NormalizeEmail(string email)
    {
        var normalized = EnsureRequiredText(email, nameof(email), "Email is required.");
        return normalized.ToLowerInvariant();
    }

    private static string NormalizeDisplayName(string displayName)
    {
        return EnsureRequiredText(displayName, nameof(displayName), "Display name is required.");
    }

    private static void RequirePasswordHash(string passwordHash)
    {
        _ = EnsureRequiredText(passwordHash, nameof(passwordHash), "Password hash is required.");
    }
}