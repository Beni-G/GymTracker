using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Repositories;

public interface IWorkoutSessionRepository
{
    Task<WorkoutSession?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkoutSession>> GetByDateRangeAsync(
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default);
    Task<WorkoutSession> AddAsync(WorkoutSession session, CancellationToken cancellationToken = default);
    Task UpdateAsync(WorkoutSession session, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}