using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;
using GymTracker.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Persistence.Repositories;

public sealed class ExerciseRepository(GymTrackerDbContext dbContext) : IExerciseRepository
{
    public async Task<Exercise?> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Exercises
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

        return entity?.ToDomain();
    }

    public async Task<IReadOnlyList<Exercise>> GetByIdsAsync(
        long userId,
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default)
    {
        var distinctIds = ids.Distinct().ToList();

        if (distinctIds.Count == 0)
        {
            return [];
        }

        var entities = await dbContext.Exercises
            .AsNoTracking()
            .Where(e => e.UserId == userId && distinctIds.Contains(e.Id))
            .ToListAsync(cancellationToken);

        return [.. entities.Select(e => e.ToDomain())];
    }

    public async Task<IReadOnlyList<Exercise>> GetAllAsync(
        long userId,
        long? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Exercises
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        var entities = await query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(x => x.ToDomain())];
    }

    public async Task<bool> ExistsAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Exercises
            .AsNoTracking()
            .AnyAsync(x => x.UserId == userId && x.Id == id, cancellationToken);
    }

    public async Task<Exercise> AddAsync(Exercise exercise, CancellationToken cancellationToken = default)
    {
        var entity = exercise.ToEntity();
        await dbContext.Exercises.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.ToDomain();
    }

    public async Task UpdateAsync(Exercise exercise, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Exercises
            .FirstOrDefaultAsync(x => x.UserId == exercise.UserId && x.Id == exercise.Id, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Exercise with ID {exercise.Id} for user {exercise.UserId} was not found.");

        entity.Name = exercise.Name;
        entity.CategoryId = exercise.CategoryId;
        entity.TrackingType = exercise.TrackingType;
        entity.DefaultNotes = exercise.DefaultNotes;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        await dbContext.Exercises
            .Where(x => x.UserId == userId && x.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}