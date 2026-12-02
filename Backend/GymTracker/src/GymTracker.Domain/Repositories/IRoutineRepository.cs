using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Repositories;

public interface IRoutineRepository
{
    Task<Routine?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Routine>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default);
    Task<Routine> AddAsync(Routine routine, CancellationToken cancellationToken = default);
    Task UpdateAsync(Routine routine, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}