using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GymTracker.Api.Contracts.Auth;
using GymTracker.Infrastructure.Auth;
using GymTracker.Infrastructure.Persistence;
using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(
    GymTrackerDbContext dbContext,
    IPasswordHasher<UserEntity> passwordHasher,
    JwtTokenService jwtTokenService) : ControllerBase
{
    

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Email and password are required." });
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var entity = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        if (entity is null || entity.IsGuest)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var verification = passwordHasher.VerifyHashedPassword(entity, entity.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            var domainUser = UserMapper.ToDomain(entity);
            domainUser.UpdatePasswordHash(passwordHasher.HashPassword(entity, request.Password));
            UserMapper.ApplyToEntity(domainUser, entity);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var user = UserMapper.ToDomain(entity);
        var (token, expiresAt) = jwtTokenService.CreateToken(user);

        return Ok(new AuthResponse(
            token,
            expiresAt,
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role,
            user.IsGuest));
    }

    [AllowAnonymous]
    [HttpPost("guest")]
    public async Task<ActionResult<AuthResponse>> Guest(CancellationToken cancellationToken)
    {
        var entity = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IsGuest || x.Email == DatabaseSeeder.GuestEmail, cancellationToken);

        if (entity is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Guest account is not seeded." });
        }

        var user = UserMapper.ToDomain(entity);
        var (token, expiresAt) = jwtTokenService.CreateToken(user);

        return Ok(new AuthResponse(
            token,
            expiresAt,
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role,
            user.IsGuest));
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<CurrentUserResponse> Me()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!long.TryParse(idValue, out var userId) || userId <= 0)
        {
            return Unauthorized();
        }

        var email = User.FindFirstValue(JwtRegisteredClaimNames.Email)
            ?? User.FindFirstValue(ClaimTypes.Email)
            ?? string.Empty;
        var displayName = User.FindFirstValue(JwtRegisteredClaimNames.Name)
            ?? User.FindFirstValue(ClaimTypes.Name)
            ?? string.Empty;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var isGuest = string.Equals(User.FindFirstValue("is_guest"), "true", StringComparison.OrdinalIgnoreCase);

        return Ok(new CurrentUserResponse(userId, email, displayName, role, isGuest));
    }
}