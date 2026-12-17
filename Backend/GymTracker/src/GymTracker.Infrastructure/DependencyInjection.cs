using GymTracker.Domain.Repositories;
using GymTracker.Infrastructure.Auth;
using GymTracker.Infrastructure.Persistence;
using GymTracker.Infrastructure.Persistence.Entities;
using GymTracker.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GymTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("GymTrackerDb")
            ?? throw new InvalidOperationException("Connection string 'GymTrackerDb' is not configured.");

        services.AddDbContext<GymTrackerDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IRoutineRepository, RoutineRepository>();
        services.AddScoped<IWorkoutSessionRepository, WorkoutSessionRepository>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<OwnerAuthOptions>(configuration.GetSection(OwnerAuthOptions.SectionName));

        services.AddSingleton<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();
        services.AddSingleton<JwtTokenService>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}