using GymTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Persistence;

public sealed class GymTrackerDbContext(DbContextOptions<GymTrackerDbContext> options) : DbContext(options)
{
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<ExerciseEntity> Exercises => Set<ExerciseEntity>();
    public DbSet<RoutineEntity> Routines => Set<RoutineEntity>();
    public DbSet<RoutineItemEntity> RoutineItems => Set<RoutineItemEntity>();
    public DbSet<WorkoutSessionEntity> WorkoutSessions => Set<WorkoutSessionEntity>();
    public DbSet<WorkoutSetEntity> WorkoutSets => Set<WorkoutSetEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymTrackerDbContext).Assembly);
    }
}
