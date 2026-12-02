using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Repositories;

public interface IExerciseRepository
{
    Task<Exercise?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Exercise>> GetByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Exercise>> GetAllAsync(long? categoryId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(long id, CancellationToken cancellationToken = default);
    Task<Exercise> AddAsync(Exercise exercise, CancellationToken cancellationToken = default);
    Task UpdateAsync(Exercise exercise, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}