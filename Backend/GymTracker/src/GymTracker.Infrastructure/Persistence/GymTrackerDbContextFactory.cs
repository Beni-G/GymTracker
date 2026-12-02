using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GymTracker.Infrastructure.Persistence;

public sealed class GymTrackerDbContextFactory : IDesignTimeDbContextFactory<GymTrackerDbContext>
{
    public GymTrackerDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("GYMTRACKER_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "Set the GYMTRACKER_CONNECTION_STRING environment variable before running EF Core commands.");

        var optionsBuilder = new DbContextOptionsBuilder<GymTrackerDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new GymTrackerDbContext(optionsBuilder.Options);
    }
}