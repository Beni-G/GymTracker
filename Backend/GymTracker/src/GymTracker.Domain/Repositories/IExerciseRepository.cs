using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Repositories;

public interface IExerciseRepository
{
    Task<Exercise?> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Exercise>> GetByIdsAsync(long userId, IEnumerable<long> ids, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Exercise>> GetAllAsync(long userId, long? categoryId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<Exercise> AddAsync(Exercise exercise, CancellationToken cancellationToken = default);
    Task UpdateAsync(Exercise exercise, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}