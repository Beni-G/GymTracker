using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;
using GymTracker.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Persistence.Repositories;

public sealed class RoutineRepository(GymTrackerDbContext dbContext) : IRoutineRepository
{
    public async Task<Routine?> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Routines
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

        return entity?.ToDomain();
    }

    public async Task<IReadOnlyList<Routine>> GetAllAsync(
        long userId,
        bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Routines
            .AsNoTracking()
            .Include(x => x.Items)
            .Where(x => x.UserId == userId);

        if (!includeArchived)
        {
            query = query.Where(x => !x.IsArchived);
        }

        var entities = await query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(x => x.ToDomain())];
    }

    public async Task<Routine> AddAsync(Routine routine, CancellationToken cancellationToken = default)
    {
        var entity = routine.ToEntity();
        await dbContext.Routines.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.ToDomain();
    }

    public async Task UpdateAsync(Routine routine, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Routines
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.UserId == routine.UserId && x.Id == routine.Id, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Routine with ID {routine.Id} for user {routine.UserId} was not found.");

        entity.Name = routine.Name;
        entity.IsArchived = routine.IsArchived;

        var incomingIds = routine.Items
            .Where(x => x.Id > 0)
            .Select(x => x.Id)
            .ToHashSet();

        entity.Items.RemoveAll(existing => !incomingIds.Contains(existing.Id));

        foreach (var item in routine.Items)
        {
            var existingItem = item.Id > 0
                ? entity.Items.FirstOrDefault(x => x.Id == item.Id)
                : null;

            if (existingItem is null)
            {
                entity.Items.Add(item.ToEntity(entity.Id));
            }
            else
            {
                existingItem.ExerciseId = item.ExerciseId;
                existingItem.Order = item.Order;
                existingItem.TargetSets = item.TargetSets;
                existingItem.TargetWeightKg = item.TargetWeightKg;
                existingItem.TargetReps = item.TargetReps;
                existingItem.TargetDurationSeconds = item.TargetDurationSeconds;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        await dbContext.Routines
            .Where(x => x.UserId == userId && x.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}