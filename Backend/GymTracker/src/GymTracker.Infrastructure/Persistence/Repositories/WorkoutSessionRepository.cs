using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;
using GymTracker.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Persistence.Repositories;

public sealed class WorkoutSessionRepository(GymTrackerDbContext dbContext) : IWorkoutSessionRepository
{
    public async Task<WorkoutSession?> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Sets)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

        return entity?.ToDomain();
    }

    public async Task<IReadOnlyList<WorkoutSession>> GetByDateRangeAsync(
        long userId,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Persistence.Entities.WorkoutSessionEntity> query = dbContext.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Sets)
            .Where(x => x.UserId == userId);

        if (fromDate.HasValue)
        {
            query = query.Where(x => x.WorkoutDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x => x.WorkoutDate <= toDate.Value);
        }

        var entities = await query
            .OrderByDescending(x => x.WorkoutDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(x => x.ToDomain())];
    }

    public async Task<WorkoutSession> AddAsync(WorkoutSession session, CancellationToken cancellationToken = default)
    {
        var entity = session.ToEntity();
        await dbContext.WorkoutSessions.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.ToDomain();
    }

    public async Task UpdateAsync(WorkoutSession session, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.WorkoutSessions
            .Include(x => x.Sets)
            .FirstOrDefaultAsync(x => x.UserId == session.UserId && x.Id == session.Id, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Workout session with ID {session.Id} for user {session.UserId} was not found.");

        entity.WorkoutDate = session.WorkoutDate;
        entity.RoutineId = session.RoutineId;
        entity.Notes = session.Notes;

        var incomingIds = session.Sets
            .Where(x => x.Id > 0)
            .Select(x => x.Id)
            .ToHashSet();

        entity.Sets.RemoveAll(existing => !incomingIds.Contains(existing.Id));

        foreach (var set in session.Sets)
        {
            var existingSet = set.Id > 0
                ? entity.Sets.FirstOrDefault(x => x.Id == set.Id)
                : null;

            if (existingSet is null)
            {
                var newSetEntity = set.ToEntity(entity.Id);
                newSetEntity.Id = 0;
                entity.Sets.Add(newSetEntity);
            }
            else
            {
                existingSet.ExerciseId = set.ExerciseId;
                existingSet.SetNumber = set.SetNumber;
                existingSet.WeightKg = set.WeightKg;
                existingSet.Reps = set.Reps;
                existingSet.DurationSeconds = set.DurationSeconds;
                existingSet.Notes = set.Notes;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        await dbContext.WorkoutSessions
            .Where(x => x.UserId == userId && x.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}