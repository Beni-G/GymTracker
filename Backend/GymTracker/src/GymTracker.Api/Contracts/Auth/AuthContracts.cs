namespace GymTracker.Api.Contracts.Auth;

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(
    string Token,
    DateTimeOffset ExpiresAt,
    long UserId,
    string Email,
    string DisplayName,
    string Role,
    bool IsGuest);

public sealed record CurrentUserResponse(
    long UserId,
    string Email,
    string DisplayName,
    string Role,
    bool IsGuest);
