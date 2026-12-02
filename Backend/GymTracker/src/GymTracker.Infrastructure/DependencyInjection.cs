using GymTracker.Domain.Repositories;
using GymTracker.Infrastructure.Persistence;
using GymTracker.Infrastructure.Persistence.Repositories;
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

        return services;
    }
}